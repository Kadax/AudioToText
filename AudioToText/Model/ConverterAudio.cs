using FFMpegCore;
using FFMpegCore.Pipes;
using Microsoft.Extensions.Options;

namespace AudioToText.Model
{
    public class ConverterAudio  : IDisposable
    {

        public Stream ConvertToWav(Stream input, string typeFile)
        {

            MemoryStream output = new MemoryStream();

            FFMpegArguments
                .FromPipeInput(new StreamPipeSource(input))
                .OutputToPipe(new StreamPipeSink(output), options =>
                    options
                        .ForceFormat("wav")
                        .WithAudioSamplingRate(16000)
                    )
                .ProcessSynchronously();

            output.Position = 0;

            return output;
        }

        public void Dispose()
        {
            
        }
    }
}
