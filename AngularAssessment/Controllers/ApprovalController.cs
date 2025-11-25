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
    [Authorize(Roles = "Manager")]
    public class ApprovalsController : ControllerBase
    {
        private readonly ApprovalService _approvalService;
        private readonly AuthService _authService;

        public ApprovalsController(ApprovalService approvalService, AuthService authService)
        {
            _approvalService = approvalService;
            _authService = authService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllApprovals()
        {
            var approvals = await _approvalService.GetAllApprovalsAsync();
            return Ok(approvals);
        }

        [HttpGet("claim/{claimId}")]
        public async Task<IActionResult> GetApprovalByClaimId(int claimId)
        {
            var approval = await _approvalService.GetApprovalByClaimIdAsync(claimId);
            if (approval == null)
                return NotFound("Approval not found for this claim");

            return Ok(approval);
        }

        [HttpPost]
        public async Task<IActionResult> CreateApproval(CreateApprovalDto createApprovalDto)
        {
            var approvedBy = _authService.GetCurrentUserId(User);
            var approval = await _approvalService.CreateApprovalAsync(createApprovalDto, approvedBy);
            if (approval == null)
                return BadRequest("Claim not found or already processed");

            return Ok(approval);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateApproval(int id, [FromBody] UpdateApprovalRequest request)
        {
            var approval = await _approvalService.UpdateApprovalAsync(id, request.Status, request.Comments);
            if (approval == null)
                return NotFound("Approval not found");

            return Ok(approval);
        }
    }

    public class UpdateApprovalRequest
    {
        public string Status { get; set; }
        public string Comments { get; set; }
    }
}