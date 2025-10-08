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
    public class AudioDevicesController : ControllerBase
    {
        private readonly TehnicalShopContext _context;

        public AudioDevicesController(TehnicalShopContext context)
        {
            _context = context;
        }

        // GET: api/AudioDevices
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AudioDevice>>> GetAudioDevices()
        {
            return await _context.AudioDevices.ToListAsync();
        }

        // GET: api/AudioDevices/5
        [HttpGet("{id}")]
        public async Task<ActionResult<AudioDevice>> GetAudioDevice(int id)
        {
            var audioDevice = await _context.AudioDevices.FindAsync(id);

            if (audioDevice == null)
            {
                return NotFound();
            }

            return audioDevice;
        }

        // PUT: api/AudioDevices/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutAudioDevice(int id, AudioDevice audioDevice)
        {
            if (id != audioDevice.IdAudioDevice)
            {
                return BadRequest();
            }

            _context.Entry(audioDevice).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AudioDeviceExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/AudioDevices
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<AudioDevice>> PostAudioDevice(AudioDevice audioDevice)
        {
            _context.AudioDevices.Add(audioDevice);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetAudioDevice", new { id = audioDevice.IdAudioDevice }, audioDevice);
        }

        // DELETE: api/AudioDevices/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAudioDevice(int id)
        {
            var audioDevice = await _context.AudioDevices.FindAsync(id);
            if (audioDevice == null)
            {
                return NotFound();
            }

            _context.AudioDevices.Remove(audioDevice);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool AudioDeviceExists(int id)
        {
            return _context.AudioDevices.Any(e => e.IdAudioDevice == id);
        }
    }
}
