using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Api.Models;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserAddressesController : ControllerBase
    {
        private readonly TehnicalShopContext _context;

        public UserAddressesController(TehnicalShopContext context)
        {
            _context = context;
        }

        // GET: api/UserAddresses
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserAddress>>> GetUserAddresses()
        {
            return await _context.UserAddresses.ToListAsync();
        }

        // GET: api/UserAddresses/5
        [HttpGet("{id}")]
        public async Task<ActionResult<UserAddress>> GetUserAddress(int id)
        {
            var userAddress = await _context.UserAddresses.FindAsync(id);

            if (userAddress == null)
            {
                return NotFound();
            }

            return userAddress;
        }

        // DELETE: api/UserAddresses/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUserAddress(int id)
        {
            var userAddress = await _context.UserAddresses.FindAsync(id);
            if (userAddress == null)
            {
                return NotFound();
            }

            _context.UserAddresses.Remove(userAddress);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool UserAddressExists(int id)
        {
            return _context.UserAddresses.Any(e => e.IdAddress == id);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutUserAddress(int id, [FromBody] UserAddress dto)
        {
            var address = await _context.UserAddresses.FindAsync(id);
            if (address == null)
                return NotFound();

            address.City = dto.City;
            address.Street = dto.Street;
            address.House = dto.House;
            address.Apartament = dto.Apartament;
            address.CourierComment = dto.CourierComment;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPost]
        public async Task<ActionResult<UserAddress>> PostUserAddress(UserAddressDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (dto.UserId <= 0)
                return BadRequest("UserId обязателен");

            var entity = new UserAddress
            {
                UserId = dto.UserId,
                City = dto.City,
                Street = dto.Street,
                House = dto.House,
                Apartament = dto.Apartament,
                CourierComment = dto.CourierComment,
                Deleted = false
            };

            _context.UserAddresses.Add(entity);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetUserAddress", new { id = entity.IdAddress }, entity);
        }

        public class UserAddressDto
        {
            public int IdAddress { get; set; }
            public string City { get; set; } = null!;
            public string Street { get; set; } = null!;
            public string House { get; set; } = null!;
            public string? Apartament { get; set; }
            public string? CourierComment { get; set; }
            public int UserId { get; set; }
        }
    }
}