using Microsoft.AspNetCore.Mvc;
using RESTWITHASPNET10.Services;
using RESTWITHASPNET10.Utils;

namespace RESTWITHASPNET10.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MathController : ControllerBase
    {
        private readonly MathService _service;

        public MathController(MathService service)
        {
            _service = service;
        }

        [HttpGet("sum/{firstNumber}/{secondNumber}")]
        public IActionResult Sum(string firstNumber, string secondNumber)
        {
            if (NumberHelp.IsNumeric(firstNumber) && NumberHelp.IsNumeric(secondNumber))
            {
                var result = _service.Sum(
                    NumberHelp.ConvertDecimal(firstNumber),
                    NumberHelp.ConvertDecimal(secondNumber));
                return Ok(result);
            }

            return BadRequest("Invalid Input");
        }

        [HttpGet("subtraction/{firstNumber}/{secondNumber}")]
        public IActionResult Subtraction(string firstNumber, string secondNumber)
        {
            if (NumberHelp.IsNumeric(firstNumber) && NumberHelp.IsNumeric(secondNumber))
            {
                var result = _service.Subtraction(
                    NumberHelp.ConvertDecimal(firstNumber),
                    NumberHelp.ConvertDecimal(secondNumber));
                return Ok(result);
            }

            return BadRequest("Invalid Input");
        }

        [HttpGet("multiplication/{firstNumber}/{secondNumber}")]
        public IActionResult Multiplication(string firstNumber, string secondNumber)
        {
            if (NumberHelp.IsNumeric(firstNumber) && NumberHelp.IsNumeric(secondNumber))
            {
                var result = _service.Multiplication(
                    NumberHelp.ConvertDecimal(firstNumber),
                    NumberHelp.ConvertDecimal(secondNumber));
                return Ok(result);
            }

            return BadRequest("Invalid Input");
        }

        [HttpGet("division/{firstNumber}/{secondNumber}")]
        public IActionResult Division(string firstNumber, string secondNumber)
        {
            if (NumberHelp.IsNumeric(firstNumber) && NumberHelp.IsNumeric(secondNumber))
            {
                try
                {
                    var result = _service.Division(
                        NumberHelp.ConvertDecimal(firstNumber),
                        NumberHelp.ConvertDecimal(secondNumber));
                    return Ok(result);
                }
                catch (DivideByZeroException ex)
                {
                    return BadRequest(ex.Message);
                }
            }

            return BadRequest("Invalid Input");
        }

        [HttpGet("square-root/{number}")]
        public IActionResult SquareRoot(string number)
        {
            if (NumberHelp.IsNumeric(number))
            {
                try
                {
                    var result = _service.SquareRoot(NumberHelp.ConvertDecimal(number));
                    return Ok(result);
                }
                catch (ArgumentOutOfRangeException ex)
                {
                    return BadRequest(ex.Message);
                }
            }

            return BadRequest("Invalid Input");
        }
    }
}
