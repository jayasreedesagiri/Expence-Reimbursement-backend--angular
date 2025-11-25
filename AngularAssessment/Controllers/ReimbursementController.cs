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
    [Authorize(Roles = "Finance")]
    public class ReimbursementsController : ControllerBase
    {
        private readonly ReimbursementService _reimbursementService;
        private readonly AuthService _authService;

        public ReimbursementsController(ReimbursementService reimbursementService, AuthService authService)
        {
            _reimbursementService = reimbursementService;
            _authService = authService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllReimbursements()
        {
            var reimbursements = await _reimbursementService.GetAllReimbursementsAsync();
            return Ok(reimbursements);
        }

        [HttpGet("claim/{claimId}")]
        public async Task<IActionResult> GetReimbursementByClaimId(int claimId)
        {
            var reimbursement = await _reimbursementService.GetReimbursementByClaimIdAsync(claimId);
            if (reimbursement == null)
                return NotFound("Reimbursement not found for this claim");

            return Ok(reimbursement);
        }

        [HttpPost]
        public async Task<IActionResult> CreateReimbursement(CreateReimbursementDto createReimbursementDto)
        {
            var processedBy = _authService.GetCurrentUserId(User);
            var reimbursement = await _reimbursementService.CreateReimbursementAsync(createReimbursementDto, processedBy);
            if (reimbursement == null)
                return BadRequest("Claim not found or not approved yet");

            return Ok(reimbursement);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateReimbursement(int id, [FromBody] UpdateReimbursementRequest request)
        {
            var reimbursement = await _reimbursementService.UpdateReimbursementAsync(id, request.Status, request.TransactionReference);
            if (reimbursement == null)
                return NotFound("Reimbursement not found");

            return Ok(reimbursement);
        }
    }

    public class UpdateReimbursementRequest
    {
        public string Status { get; set; }
        public string TransactionReference { get; set; }
    }
}