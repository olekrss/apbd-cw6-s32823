using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using apbd_cw6_s32823.Models;

namespace apbd_cw6_s32823.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoomsController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetRooms([FromQuery] int? minCapacity, [FromQuery] bool? hasProjector, [FromQuery] bool? activeOnly)
        {
            var query = Data.Data.Rooms.AsQueryable();

            if (minCapacity.HasValue)
                query = query.Where(r => r.Capacity >= minCapacity.Value);
            
            if (hasProjector.HasValue)
                query = query.Where(r => r.HasProjector == hasProjector.Value);
            
            if (activeOnly.HasValue && activeOnly.Value)
                query = query.Where(r => r.IsActive);

            return Ok(query.ToList());
        }

        [HttpGet("{id}")]
        public IActionResult GetRoom(int id)
        {
            var room = Data.Data.Rooms.FirstOrDefault(r => r.Id == id);
            if (room == null)
            {
                return NotFound(new { message = $"Room with ID {id} not found." });
            }
            return Ok(room);
        }

        [HttpGet("building/{buildingCode}")]
        public IActionResult GetRoomByBuilding(string buildingCode)
        {
            var rooms = Data.Data.Rooms
                .Where(r => r.BuildingCode.Equals(buildingCode, StringComparison.OrdinalIgnoreCase))
                .ToList();
            
            return Ok(rooms);
        }

        [HttpPost]
        public IActionResult CreateRoom([FromBody] Room room)
        {
            room.Id = Data.Data.Rooms.Any() ? Data.Data.Rooms.Max(r => r.Id) + 1 : 1;
            Data.Data.Rooms.Add(room);
            
            return CreatedAtAction(nameof(GetRoom), new { id = room.Id }, room);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateRoom(int id, [FromBody] Room updatedRoom)
        {
            var existingRoom = Data.Data.Rooms.FirstOrDefault(r => r.Id == id);
            if (existingRoom == null)
            {
                return NotFound(new { message = $"Room with ID {id} not found." });
            }
            
            existingRoom.Name = updatedRoom.Name;
            existingRoom.BuildingCode = updatedRoom.BuildingCode;
            existingRoom.Floor = updatedRoom.Floor;
            existingRoom.Capacity = updatedRoom.Capacity;
            existingRoom.HasProjector = updatedRoom.HasProjector;
            existingRoom.IsActive = updatedRoom.IsActive;

            return Ok(existingRoom);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteRoom(int id)
        {
            var room = Data.Data.Rooms.FirstOrDefault(r => r.Id == id);
            if (room == null)
            {
                return NotFound(new { message = $"Room with ID {id} not found." });
            }
            
            bool hasReservation = Data.Data.Rooms.Any(res => res.Id == id);
            if (hasReservation)
            {
                return Conflict(new { message = "Cannot delete room because it has existing reservations" });
            }
            
            Data.Data.Rooms.Remove(room);
            return NoContent();
        }
    }
}
