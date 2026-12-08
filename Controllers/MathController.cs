using Microsoft.AspNetCore.Mvc;

namespace RESTWITHASPNET10.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MathController : ControllerBase
    {

        [HttpGet("sum/{firstNumber}/{secondNumber}")]
        public ActionResult Get(string firstNumber, string secondNumber)
        {
            if (isNumeric(firstNumber) && isNumeric(secondNumber))
            {
                var sum = convertDecimal(firstNumber) + convertDecimal(secondNumber);
                return Ok(sum);
            }
           
            return BadRequest("Invalid Input");
           
                
        }

        private bool isNumeric(string firstNumber)
        {
            decimal edecimal;

            bool isNumber = decimal.TryParse(firstNumber, 
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture,
                out edecimal);

            return isNumber;
        }

        private decimal convertDecimal(string Number)
        {
            decimal edecimal;

            if(decimal.TryParse(Number,
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture,
                out edecimal))
            {
                return edecimal;
            }
            return 0;
        }
    }
}

      