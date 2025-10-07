using AudioToText.Model;
using AutioToText.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AutioToText.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AudioController : ControllerBase
    {
        [HttpPost]
        public async Task<RecognitionResult> toText(IFormCollection form)
        {
            

            if(form != null)
            {
                if(form.Files.Count > 0)
                {
                    var file = form.Files.First();

                    TextRecognition textRecognition = new TextRecognition();

                    using(var c = new ConverterAudio())
                    {
                        var o = c.ConvertToWav(file.OpenReadStream(), file.ContentType);

                        var text = await textRecognition.AutioToTextAsync(o);

                        return new RecognitionResult { state = "Ok", text = text };

                    }
                }
            }

            return new RecognitionResult {state = "Error" };
        }
    }
}
