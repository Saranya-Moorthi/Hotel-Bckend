using Microsoft.AspNetCore.Mvc;

namespace HotelDashboard.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HotelsController : ControllerBase
    {
        [HttpGet]
        public ActionResult<object> GetHotels()
        {
            var hotels = new[]
            {
                new { Id = 1, Name = "Grand Hotel", Location = "New York", Stars = 5 },
                new { Id = 2, Name = "City Inn", Location = "Los Angeles", Stars = 3 }
            };
            return Ok(hotels);
        }

        [HttpGet("{id}")]
        public ActionResult<object> GetHotel(int id)
        {
            var hotel = new { Id = id, Name = "Grand Hotel", Location = "New York", Stars = 5 };
            return Ok(hotel);
        }
    }
}