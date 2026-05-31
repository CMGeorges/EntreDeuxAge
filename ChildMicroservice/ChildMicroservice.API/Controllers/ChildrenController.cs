using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mime;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ChildMicroservice.Domain.Models;
using ChildMicroservice.EntityFramework;
using Microsoft.AspNetCore.Http;

namespace ChildMicroservice.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Produces(MediaTypeNames.Application.Json)]
    [Consumes(MediaTypeNames.Application.Json)]
    public class ChildrenController : ControllerBase
    {
        private readonly ChildDbContextFactory _contextFactory;

        public ChildrenController(ChildDbContextFactory contextFactory)
        {
            _contextFactory = contextFactory;
        }

        // GET: api/Children
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<Child>>> GetAll()
        {
            var context = _contextFactory.CreateDbContext();
            return await context.Children.ToListAsync();
        }

        // GET: api/Children/5
        [HttpGet("{id:Guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Child>> Get(Guid id)
        {
            var context = _contextFactory.CreateDbContext();
            var child = await context.Children.FindAsync(id);

            if (child == null)
            {
                return NotFound();
            }

            return child;
        }

        // GET: api/Children/parent/{parentId}
        [HttpGet("parent/{parentId:Guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<Child>>> GetByParent(Guid parentId)
        {
            var context = _contextFactory.CreateDbContext();
            return await context.Children.Where(c => c.ParentId == parentId).ToListAsync();
        }

        // PUT: api/Children/5
        [HttpPut("{id:Guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(Guid id, Child childUpdate)
        {
            if (id != childUpdate.Id)
            {
                return BadRequest();
            }

            var context = _contextFactory.CreateDbContext();
            var child = await context.Children.FindAsync(id);

            if (child == null)
            {
                return NotFound();
            }

            child.ParentId = childUpdate.ParentId;
            child.FirstName = childUpdate.FirstName;
            child.LastName = childUpdate.LastName;
            child.DateOfBirth = childUpdate.DateOfBirth;
            child.Allergies = childUpdate.Allergies;
            child.SpecialNeeds = childUpdate.SpecialNeeds;
            child.MedicalNotes = childUpdate.MedicalNotes;
            child.EmergencyContactName = childUpdate.EmergencyContactName;
            child.EmergencyContactPhone = childUpdate.EmergencyContactPhone;
            child.DoctorName = childUpdate.DoctorName;
            child.DoctorPhone = childUpdate.DoctorPhone;
            child.HealthCardNumber = childUpdate.HealthCardNumber;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ChildExists(id))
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

        // POST: api/Children
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Child>> Post(Child child)
        {
            var newChild = new Child()
            {
                ParentId = child.ParentId,
                FirstName = child.FirstName,
                LastName = child.LastName,
                DateOfBirth = child.DateOfBirth,
                Allergies = child.Allergies,
                SpecialNeeds = child.SpecialNeeds,
                MedicalNotes = child.MedicalNotes,
                EmergencyContactName = child.EmergencyContactName,
                EmergencyContactPhone = child.EmergencyContactPhone,
                DoctorName = child.DoctorName,
                DoctorPhone = child.DoctorPhone,
                HealthCardNumber = child.HealthCardNumber
            };

            var context = _contextFactory.CreateDbContext();
            context.Children.Add(newChild);
            await context.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = newChild.Id }, newChild);
        }

        // DELETE: api/Children/5
        [HttpDelete("{id:Guid}")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Delete(Guid id)
        {
            var context = _contextFactory.CreateDbContext();
            var child = await context.Children.FindAsync(id);
            if (child == null)
            {
                return NotFound();
            }

            context.Children.Remove(child);
            await context.SaveChangesAsync();

            return NoContent();
        }

        private bool ChildExists(Guid id)
        {
            var context = _contextFactory.CreateDbContext();
            return context.Children.Any(c => c.Id == id);
        }
    }
}
