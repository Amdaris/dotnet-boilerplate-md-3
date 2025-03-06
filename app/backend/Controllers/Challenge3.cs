using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    [ApiController]
    public class Challenge3 : ControllerBase
    {
        [HttpPost("challenge-3")]
        public bool Implementation([FromBody] int[] array)
        {
            // Write the code for Challenge 3 here

            return true;
        }
    }
}
