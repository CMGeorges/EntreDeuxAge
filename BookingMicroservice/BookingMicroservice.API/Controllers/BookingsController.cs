using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mime;
using System.Threading.Tasks;
using BookingMicroservice.Domain.Models;
using BookingMicroservice.EntityFramework;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookingMicroservice.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Produces(MediaTypeNames.Application.Json)]
    [Consumes(MediaTypeNames.Application.Json)]
    public class BookingsController : ControllerBase
    {
        private readonly BookingDbContextFactory _contextFactory;

        public BookingsController(BookingDbContextFactory contextFactory)
        {
            _contextFactory = contextFactory;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<Booking>>> GetAll()
        {
            var context = _contextFactory.CreateDbContext();
            return await context.Bookings.ToListAsync();
        }

        [HttpGet("{id:Guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Booking>> Get(Guid id)
        {
            var context = _contextFactory.CreateDbContext();
            var booking = await context.Bookings.FindAsync(id);
            if (booking == null) return NotFound();
            return booking;
        }

        [HttpGet("parent/{parentId:Guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<Booking>>> GetByParent(Guid parentId)
        {
            var context = _contextFactory.CreateDbContext();
            return await context.Bookings.Where(b => b.ParentId == parentId).ToListAsync();
        }

        [HttpGet("caregiver/{caregiverId:Guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<Booking>>> GetByCaregiver(Guid caregiverId)
        {
            var context = _contextFactory.CreateDbContext();
            return await context.Bookings.Where(b => b.CaregiverId == caregiverId).ToListAsync();
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Booking>> Post(Booking booking)
        {
            var newBooking = new Booking
            {
                ParentId = booking.ParentId,
                CaregiverId = booking.CaregiverId,
                ChildId = booking.ChildId,
                StartTime = booking.StartTime,
                EndTime = booking.EndTime,
                ServiceType = booking.ServiceType,
                Status = BookingStatus.Pending,
                PickupAddress = booking.PickupAddress,
                DropoffAddress = booking.DropoffAddress,
                ParentNotes = booking.ParentNotes,
                TotalAmount = booking.TotalAmount,
                IsEmergencyBooking = booking.IsEmergencyBooking,
                CreatedAt = DateTime.UtcNow
            };
            var context = _contextFactory.CreateDbContext();
            context.Bookings.Add(newBooking);
            await context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = newBooking.Id }, newBooking);
        }

        [HttpPut("{id:Guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(Guid id, Booking update)
        {
            if (id != update.Id) return BadRequest();
            var context = _contextFactory.CreateDbContext();
            var booking = await context.Bookings.FindAsync(id);
            if (booking == null) return NotFound();
            booking.StartTime = update.StartTime;
            booking.EndTime = update.EndTime;
            booking.ServiceType = update.ServiceType;
            booking.Status = update.Status;
            booking.PickupAddress = update.PickupAddress;
            booking.DropoffAddress = update.DropoffAddress;
            booking.ParentNotes = update.ParentNotes;
            booking.CaregiverNotes = update.CaregiverNotes;
            booking.TotalAmount = update.TotalAmount;
            booking.IsEmergencyBooking = update.IsEmergencyBooking;
            await context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPut("{id:Guid}/status")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] BookingStatus status)
        {
            var context = _contextFactory.CreateDbContext();
            var booking = await context.Bookings.FindAsync(id);
            if (booking == null) return NotFound();
            booking.Status = status;
            await context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:Guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(Guid id)
        {
            var context = _contextFactory.CreateDbContext();
            var booking = await context.Bookings.FindAsync(id);
            if (booking == null) return NotFound();
            context.Bookings.Remove(booking);
            await context.SaveChangesAsync();
            return NoContent();
        }
    }
}
