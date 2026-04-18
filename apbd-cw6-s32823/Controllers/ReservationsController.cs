using apbd_cw6_s32823.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace apbd_cw6_s32823.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReservationsController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetReservations([FromQuery] DateTime? date, [FromQuery] string status,
            [FromQuery] int? roomId)
        {
            var query = Data.Data.Reservations.AsQueryable();
            
            if (date.HasValue)
                query = query.Where(r => r.Date.Date == date.Value.Date);

            if (!string.IsNullOrEmpty(status))
                query = query.Where(r => r.Status.Equals(status, StringComparison.OrdinalIgnoreCase));

            if (roomId.HasValue)
                query = query.Where(r => r.RoomId == roomId.Value);

            return Ok(query.ToList());
        }

        [HttpGet("{id}")]
        public IActionResult GetReservation(int id)
        {
            var reservation = Data.Data.Reservations.FirstOrDefault(r => r.Id == id);

            if (reservation == null)
            {
                return NotFound(new { message = $"Reservation with ID {id} not found" });
            }
            return Ok(reservation);
        }

        [HttpPost]
        public IActionResult CreateReservation([FromBody] Reservation reservation)
        {
            var validationResult = ValidateReservation(reservation);

            if (validationResult != null) return validationResult;
            
            reservation.Id = Data.Data.Reservations.Any() ? Data.Data.Reservations.Max(r => r.Id) + 1 : 1;
            Data.Data.Reservations.Add(reservation);
            
            return CreatedAtAction(nameof(GetReservation), new { id = reservation.Id }, reservation);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateReservation(int id, [FromBody] Reservation updatedReservation)
        {
            var existingReservation = Data.Data.Reservations.FirstOrDefault(r => r.Id == id);
            if (existingReservation == null) return NotFound(new { message = $"Reservation with ID {id} not found" });
            
            updatedReservation.Id = id; 
            
            var validationResult = ValidateReservation(updatedReservation, isUpdate: true);
            if (validationResult != null) return validationResult;

            existingReservation.RoomId = updatedReservation.RoomId;
            existingReservation.OrganizerName = updatedReservation.OrganizerName;
            existingReservation.Topic = updatedReservation.Topic;
            existingReservation.Date = updatedReservation.Date;
            existingReservation.StartTime = updatedReservation.StartTime;
            existingReservation.EndTime = updatedReservation.EndTime;
            existingReservation.Status = updatedReservation.Status;

            return Ok(existingReservation);
        }
        
        [HttpDelete("{id}")]
        public IActionResult DeleteReservation(int id)
        {
            var reservation = Data.Data.Reservations.FirstOrDefault(r => r.Id == id);
            if (reservation == null)
                return NotFound(new { message = $"Reservation with ID {id} not found" });

            Data.Data.Reservations.Remove(reservation);
            return NoContent();
        }

        private IActionResult ValidateReservation(Reservation reservation, bool isUpdate = false)
        {
            var room = Data.Data.Rooms.FirstOrDefault(r => r.Id == reservation.RoomId);
            
            if (room == null) 
                return NotFound(new { message = $"Cannot create reservation, room ID {reservation.RoomId} does not exist" });

            if (!room.IsActive)
                return BadRequest(new { message = "Cannot create reservation, the selected room is inactive" });
            
            bool hasOverlap = Data.Data.Reservations.Any(r =>
                (!isUpdate || r.Id != reservation.Id) &&
                r.RoomId == reservation.RoomId &&
                r.Date.Date == reservation.Date.Date &&
                r.StartTime < reservation.EndTime && 
                r.EndTime > reservation.StartTime); 

            if (hasOverlap)
                return Conflict(new { message = "The room is already booked for the selected time" });

            return null;
        }
    }
}
