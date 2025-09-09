using Microsoft.AspNetCore.Mvc;
using TimeExpired.Exceptions;
using TimeExpired.Extensions;
using TimeExpired.Models;

namespace TimeExpired.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TimeLicensingController : ControllerBase
    {

        private readonly ILogger<TimeLicensingController> _logger;

        public TimeLicensingController(ILogger<TimeLicensingController> logger)
        {
            _logger = logger;
        }

        [HttpPost]
        public IActionResult WriteLog([FromBody] DateLoggerRequest request)
        {
            try
            {
                FileLoggerExtension.WriteDateTime(request.SelectedDate);
                return Ok($"Datetime logged: {request.SelectedDate:yyyy-MM-dd HH:mm:ss}");
            }
            catch (TimeExpirationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        //TODO: Retrieve expiration date from file
        [Route("getexp")]
        [HttpGet]
        public DateTime GetExpirationDate()
        {
            try
            {
                var ExpireDate = FileLoggerExtension.ReadLastDateTime();
                if (ExpireDate == null)
                    return default; // returns DateTime.MinValue if no log found


                return ExpireDate.Value;
            }
            catch (TimeExpirationException)
            {
                return default;
            }
        }
    }
}