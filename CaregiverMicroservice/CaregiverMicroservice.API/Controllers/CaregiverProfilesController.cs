using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mime;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CaregiverMicroservice.Domain.Models;
using CaregiverMicroservice.EntityFramework;
using Microsoft.AspNetCore.Http;

namespace CaregiverMicroservice.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Produces(MediaTypeNames.Application.Json)]
    [Consumes(MediaTypeNames.Application.Json)]
    public class CaregiverProfilesController : ControllerBase
    {
        private readonly CaregiverDbContextFactory _contextFactory;

        public CaregiverProfilesController(CaregiverDbContextFactory contextFactory)
        {
            _contextFactory = contextFactory;
        }

        // GET: api/CaregiverProfiles
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<CaregiverProfile>>> GetAll()
        {
            var context = _contextFactory.CreateDbContext();
            return await context.CaregiverProfiles.ToListAsync();
        }

        // GET: api/CaregiverProfiles/{id}
        [HttpGet("{id:Guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CaregiverProfile>> Get(Guid id)
        {
            var context = _contextFactory.CreateDbContext();
            var profile = await context.CaregiverProfiles.FindAsync(id);

            if (profile == null)
            {
                return NotFound();
            }

            return profile;
        }

        // GET: api/CaregiverProfiles/user/{userId}
        [HttpGet("user/{userId:Guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<CaregiverProfile>> GetByUser(Guid userId)
        {
            var context = _contextFactory.CreateDbContext();
            var profile = await context.CaregiverProfiles
                .FirstOrDefaultAsync(p => p.UserId == userId);

            if (profile == null)
            {
                return NotFound();
            }

            return profile;
        }

        // GET: api/CaregiverProfiles/approved
        [HttpGet("approved")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<CaregiverProfile>>> GetApproved()
        {
            var context = _contextFactory.CreateDbContext();
            return await context.CaregiverProfiles
                .Where(p => p.BackgroundCheckStatus == VerificationStatus.Approved && p.IsActive)
                .ToListAsync();
        }

        // PUT: api/CaregiverProfiles/{id}
        [HttpPut("{id:Guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(Guid id, CaregiverProfile profileUpdate)
        {
            if (id != profileUpdate.Id)
            {
                return BadRequest();
            }

            var context = _contextFactory.CreateDbContext();
            var profile = await context.CaregiverProfiles.FindAsync(id);

            if (profile == null)
            {
                return NotFound();
            }

            profile.UserId = profileUpdate.UserId;
            profile.BackgroundCheckStatus = profileUpdate.BackgroundCheckStatus;
            profile.BackgroundCheckDate = profileUpdate.BackgroundCheckDate;
            profile.RcpCertified = profileUpdate.RcpCertified;
            profile.RcpExpiryDate = profileUpdate.RcpExpiryDate;
            profile.FirstAidCertified = profileUpdate.FirstAidCertified;
            profile.FirstAidExpiryDate = profileUpdate.FirstAidExpiryDate;
            profile.ChildcareCertified = profileUpdate.ChildcareCertified;
            profile.HourlyRate = profileUpdate.HourlyRate;
            profile.OfferedServices = profileUpdate.OfferedServices;
            profile.Availability = profileUpdate.Availability;
            profile.Bio = profileUpdate.Bio;
            profile.Languages = profileUpdate.Languages;
            profile.Rating = profileUpdate.Rating;
            profile.ReviewCount = profileUpdate.ReviewCount;
            profile.HasVehicle = profileUpdate.HasVehicle;
            profile.CoverageArea = profileUpdate.CoverageArea;
            profile.ProfilePhotoUrl = profileUpdate.ProfilePhotoUrl;
            profile.IsActive = profileUpdate.IsActive;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CaregiverProfileExists(id))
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

        // PUT: api/CaregiverProfiles/{id}/verify
        [HttpPut("{id:Guid}/verify")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Verify(Guid id, [FromBody] VerificationStatus status)
        {
            var context = _contextFactory.CreateDbContext();
            var profile = await context.CaregiverProfiles.FindAsync(id);

            if (profile == null)
            {
                return NotFound();
            }

            profile.BackgroundCheckStatus = status;
            if (status == VerificationStatus.Approved)
            {
                profile.BackgroundCheckDate = DateTime.UtcNow;
            }

            await context.SaveChangesAsync();

            return NoContent();
        }

        // POST: api/CaregiverProfiles
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<CaregiverProfile>> Post(CaregiverProfile profile)
        {
            var newProfile = new CaregiverProfile()
            {
                UserId = profile.UserId,
                BackgroundCheckStatus = profile.BackgroundCheckStatus,
                BackgroundCheckDate = profile.BackgroundCheckDate,
                RcpCertified = profile.RcpCertified,
                RcpExpiryDate = profile.RcpExpiryDate,
                FirstAidCertified = profile.FirstAidCertified,
                FirstAidExpiryDate = profile.FirstAidExpiryDate,
                ChildcareCertified = profile.ChildcareCertified,
                HourlyRate = profile.HourlyRate,
                OfferedServices = profile.OfferedServices,
                Availability = profile.Availability,
                Bio = profile.Bio,
                Languages = profile.Languages,
                Rating = profile.Rating,
                ReviewCount = profile.ReviewCount,
                HasVehicle = profile.HasVehicle,
                CoverageArea = profile.CoverageArea,
                ProfilePhotoUrl = profile.ProfilePhotoUrl,
                IsActive = profile.IsActive,
                CreatedAt = DateTime.UtcNow
            };

            var context = _contextFactory.CreateDbContext();
            context.CaregiverProfiles.Add(newProfile);
            await context.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = newProfile.Id }, newProfile);
        }

        // DELETE: api/CaregiverProfiles/{id}
        [HttpDelete("{id:Guid}")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Delete(Guid id)
        {
            var context = _contextFactory.CreateDbContext();
            var profile = await context.CaregiverProfiles.FindAsync(id);
            if (profile == null)
            {
                return NotFound();
            }

            context.CaregiverProfiles.Remove(profile);
            await context.SaveChangesAsync();

            return NoContent();
        }

        private bool CaregiverProfileExists(Guid id)
        {
            var context = _contextFactory.CreateDbContext();
            return context.CaregiverProfiles.Any(p => p.Id == id);
        }
    }
}
