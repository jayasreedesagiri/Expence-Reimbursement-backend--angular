using AngularAssessment.DTO;
using AngularAssessment.Interface;
using AngularAssessment.Models;

namespace AngularAssessment.Services
{
    public class ApprovalService
    {
        private readonly IApprovalRepository _approvalRepository;
        private readonly IClaimRepository _claimRepository;

        public ApprovalService(IApprovalRepository approvalRepository, IClaimRepository claimRepository)
        {
            _approvalRepository = approvalRepository;
            _claimRepository = claimRepository;
        }

        public async Task<List<ApprovalDto>> GetAllApprovalsAsync()
        {
            var approvals = await _approvalRepository.GetAllAsync();
            return approvals.Select(a => MapToDto(a)).ToList();
        }

        public async Task<ApprovalDto> GetApprovalByClaimIdAsync(int claimId)
        {
            var approval = await _approvalRepository.GetByClaimIdAsync(claimId);
            return approval != null ? MapToDto(approval) : null;
        }

        public async Task<ApprovalDto> CreateApprovalAsync(CreateApprovalDto createApprovalDto, int approvedBy)
        {
            var claim = await _claimRepository.GetByIdAsync(createApprovalDto.ClaimId);
            if (claim == null)
                return null;

            claim.Status = createApprovalDto.Status; // "Approved" or "Rejected"
            await _claimRepository.UpdateAsync(claim);

            var approval = new Approval
            {
                ClaimId = createApprovalDto.ClaimId,
                ApprovedBy = approvedBy,
                Status = createApprovalDto.Status,
                Comments = createApprovalDto.Comments,
                ApprovalDate = DateTime.Now
            };

            var createdApproval = await _approvalRepository.CreateAsync(approval);
            return MapToDto(createdApproval);
        }

        public async Task<ApprovalDto> UpdateApprovalAsync(int approvalId, string status, string comments)
        {
            var approval = await _approvalRepository.GetByIdAsync(approvalId);
            if (approval == null)
                return null;

            approval.Status = status;
            approval.Comments = comments;
            approval.ApprovalDate = DateTime.Now;

            var claim = await _claimRepository.GetByIdAsync(approval.ClaimId);
            if (claim != null)
            {
                claim.Status = status;
                await _claimRepository.UpdateAsync(claim);
            }

            var updatedApproval = await _approvalRepository.UpdateAsync(approval);
            return MapToDto(updatedApproval);
        }

        private ApprovalDto MapToDto(Approval approval)
        {
            return new ApprovalDto
            {
                ApprovalId = approval.ApprovalId,
                ClaimId = approval.ClaimId,
                Status = approval.Status,
                Comments = approval.Comments,
                ApprovalDate = approval.ApprovalDate,
                ApprovedByName = approval.ApprovedByUser?.Name
            };
        }
    }
}