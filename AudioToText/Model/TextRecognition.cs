namespace AutioToText.Model
{
    using System.IO;
    using System.Reflection;
    using Whisper.net;
    using Whisper.net.Ggml;
    using Whisper.net.Logger;

    public class TextRecognition
    {
        private GgmlType ggmlType = GgmlType.Base;

        private string modelFileName = "ggml-base.bin";

        private string path = string.Empty;


        public TextRecognition()
        {

            Assembly currentAssembly = Assembly.GetExecutingAssembly();

            // Get the full path of the assembly
            string assemblyLocation = currentAssembly.Location;

            // Get just the directory path of the assembly
            // 
            path = Path.GetDirectoryName(assemblyLocation) + '/' + modelFileName;

            

        }

        public async Task<string> AutioToTextAsync(Stream fileStream)
        {

            if (!File.Exists(path))
            {
                await DownloadModel(path, ggmlType);
            }

            using var whisperLogger = LogProvider.AddConsoleLogging(WhisperLogLevel.Debug);

            // This section creates the whisperFactory object which is used to create the processor object.
            using var whisperFactory = WhisperFactory.FromPath(path);

            // This section creates the processor object which is used to process the audio file, it uses language `auto` to detect the language of the audio file.
            using var processor = whisperFactory.CreateBuilder()
                .WithLanguage("auto")
                .Build();

            var text = string.Empty;

            await foreach (var result in processor.ProcessAsync(fileStream))
            {
                text += result.Text;
                //Console.WriteLine($"{result.Start}->{result.End}: {result.Text}");
            }


            return text;

        }

        async Task DownloadModel(string fileName, GgmlType ggmlType)
        {
            Console.WriteLine($"Downloading Model {fileName}");

            using var modelStream = await WhisperGgmlDownloader.Default.GetGgmlModelAsync(ggmlType);
            using var fileWriter = File.OpenWrite(fileName);
            await modelStream.CopyToAsync(fileWriter);
        }

    }
}
