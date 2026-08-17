using HotelListing.Api.Data;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace HotelListing.Api.Controllers
{
   

    [Route("api/[controller]")]
    [ApiController]
    public class HotelController : ControllerBase
    {
        private static List<Hotel> hotels = new List<Hotel>()
        {
            new Hotel() { Id = 1, Name = "Sheraton", Address = "Amman", Rating = 5.0 },
            new Hotel() { Id = 2, Name = "Sammar", Address = "Zarqa", Rating = 4.0 }
        };


       // GET: api/<ValuesController>
       [HttpGet]
        public ActionResult<IEnumerable<Hotel>> Get()
        {
            return Ok(hotels);

        }

        // GET api/<ValuesController>/5
        [HttpGet("{id}")]
        public ActionResult<Hotel> Get(int id)
        {
            var hotel = hotels.FirstOrDefault(h => h.Id == id);

            if (hotel == null)
                return NotFound();
            
            return Ok(hotel);
        }

        // POST api/<ValuesController>
        [HttpPost]
        public ActionResult<Hotel> Post([FromBody] Hotel newHotel)
        {
            if (hotels.Any(h => h.Id == newHotel.Id))
            {
                return BadRequest("this hotel id is for another hotel");
            }

            hotels.Add(newHotel);
            return CreatedAtAction(nameof(Get), new { id = newHotel.Id}, newHotel);
        }

        // PUT api/<ValuesController>/5
        [HttpPut("{id}")]
        public ActionResult Put(int id, [FromBody] Hotel newHotel)
        {
            var hotel = hotels.FirstOrDefault(h => h.Id == id);

            if (hotel == null)
                return NotFound();

            hotel.Id = newHotel.Id;
            hotel.Name = newHotel.Name;
            hotel.Address = newHotel.Address;
            hotel.Rating = newHotel.Rating;

            return NoContent();
            
            
        }

        // DELETE api/<ValuesController>/5
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var hotel = hotels.FirstOrDefault(h => h.Id == id);

            if (hotel == null)
                return NotFound(new { message = "Hotel not found" });

            hotels.Remove(hotel);
            return NoContent();

        }
    }
}