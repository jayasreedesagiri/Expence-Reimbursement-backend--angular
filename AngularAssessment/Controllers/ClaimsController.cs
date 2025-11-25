using AngularAssessment.DTO;
using AngularAssessment.Models;
using AngularAssessment.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AngularAssessment.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ClaimsController : ControllerBase
    {
        private readonly ClaimService _claimService;
        private readonly AuthService _authService;

        public ClaimsController(ClaimService claimService, AuthService authService)
        {
            _claimService = claimService;
            _authService = authService;
        }

        [HttpGet("my-claims")]
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> GetMyClaims()
        {
            var userId = _authService.GetCurrentUserId(User);
            var claims = await _claimService.GetClaimsByUserIdAsync(userId);
            return Ok(claims);
        }

        [HttpGet("pending-approval")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> GetPendingClaims()
        {
            var claims = await _claimService.GetPendingClaimsAsync();
            return Ok(claims);
        }

        [HttpGet("approved")]
        [Authorize(Roles = "Finance")]
        public async Task<IActionResult> GetApprovedClaims()
        {
            var claims = await _claimService.GetApprovedClaimsAsync();
            return Ok(claims);
        }

        [HttpPost]
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> CreateClaim(CreateClaimDto createClaimDto)
        {
            var userId = _authService.GetCurrentUserId(User);
            var claim = await _claimService.CreateClaimAsync(createClaimDto, userId);
            return Ok(claim);
        }

        [HttpPut("{id}/status")]
        [Authorize(Roles = "Manager,Finance")]
        public async Task<IActionResult> UpdateClaimStatus(int id, [FromBody] string status)
        {
            var userRole = _authService.GetCurrentUserRole(User);

            // Managers can only approve/reject, Finance can only mark as paid
            if (userRole == "Manager" && (status != "Approved" && status != "Rejected"))
                return Forbid("Managers can only approve or reject claims");

            if (userRole == "Finance" && status != "Paid")
                return Forbid("Finance can only mark claims as paid");

            var claim = await _claimService.UpdateClaimStatusAsync(id, status);
            if (claim == null)
                return NotFound();

            return Ok(claim);
        }
        [HttpGet("approved-for-manager")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> GetApprovedClaimsForManager()
        {
            var claims = await _claimService.GetApprovedClaimsAsync();
            return Ok(claims);
        }
        [HttpGet("all-for-manager")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> GetAllClaimsForManager()
        {
            var claims = await _claimService.GetAllClaimsAsync(); 
            return Ok(claims);
        }
        [HttpGet("all-claims-for-finance")]
        [Authorize(Roles = "Finance")]
        public async Task<IActionResult> GetAllClaimsForFinance()
        {
            var claims = await _claimService.GetAllClaimsAsync();
            return Ok(claims);
        }
        [HttpPut("{id}")]
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> UpdateClaim(int id, CreateClaimDto updateClaimDto)
        {
            var userId = _authService.GetCurrentUserId(User);
            var claim = await _claimService.UpdateClaimAsync(id, updateClaimDto, userId);
            if (claim == null) return NotFound();
            return Ok(claim);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> DeleteClaim(int id)
        {
            var userId = _authService.GetCurrentUserId(User);
            var success = await _claimService.DeleteClaimAsync(id, userId);
            if (!success) return NotFound();
            return NoContent();
        }


    }
}