using AngularAssessment.DTO;
using AngularAssessment.Interface;
using AngularAssessment.Models;
using Microsoft.EntityFrameworkCore;

namespace AngularAssessment.Services
{
    public class ClaimService
    {
        private readonly IClaimRepository _claimRepository;

        public ClaimService(IClaimRepository claimRepository)
        {
            _claimRepository = claimRepository;
        }

        public async Task<List<ClaimDto>> GetClaimsByUserIdAsync(int userId)
        {
            var claims = await _claimRepository.GetByUserIdAsync(userId);
            return claims.Select(c => MapToDto(c)).ToList();
        }

        public async Task<List<ClaimDto>> GetPendingClaimsAsync()
        {
            var claims = await _claimRepository.GetPendingClaimsAsync();
            return claims.Select(c => MapToDto(c)).ToList();
        }

        public async Task<List<ClaimDto>> GetApprovedClaimsAsync()
        {
            var claims = await _claimRepository.GetApprovedClaimsAsync();
            return claims.Select(c => MapToDto(c)).ToList();
        }

        public async Task<ClaimDto> CreateClaimAsync(CreateClaimDto createClaimDto, int userId)
        {
            var claim = new Claim
            {
                UserId = userId,
                Title = createClaimDto.Title,
                Description = createClaimDto.Description,
                Category = createClaimDto.Category,
                Amount = createClaimDto.Amount,
                ExpenseDate = createClaimDto.ExpenseDate,
                ReceiptImage = createClaimDto.ReceiptImage,
                Status = "Submitted"
            };

            var createdClaim = await _claimRepository.CreateAsync(claim);
            return MapToDto(createdClaim);
        }

        public async Task<ClaimDto> UpdateClaimStatusAsync(int claimId, string status)
        {
            var claim = await _claimRepository.GetByIdAsync(claimId);
            if (claim == null) return null;

            claim.Status = status;
            var updatedClaim = await _claimRepository.UpdateAsync(claim);
            return MapToDto(updatedClaim);
        }

        private ClaimDto MapToDto(Claim claim)
        {
            return new ClaimDto
            {
                ClaimId = claim.ClaimId,
                UserId = claim.UserId,
                UserName = claim.User?.Name,
                Title = claim.Title,
                Description = claim.Description,
                Category = claim.Category,
                Amount = claim.Amount,
                ExpenseDate = claim.ExpenseDate,
                Status = claim.Status,
                ReceiptImage = claim.ReceiptImage,
                SubmittedDate = claim.SubmittedDate
            };
        }
        public async Task<List<ClaimDto>> GetAllClaimsAsync()
        {
            var claims = await _claimRepository.GetAllClaimsAsync();
            return claims.Select(c => new ClaimDto
            {
                ClaimId = c.ClaimId,
                UserId = c.UserId,
                UserName = c.User.Name,
                Title = c.Title,
                Description = c.Description,
                Category = c.Category,
                Amount = c.Amount,
                ExpenseDate = c.ExpenseDate,
                Status = c.Status,
                ReceiptImage = c.ReceiptImage,
                SubmittedDate = c.SubmittedDate
            }).ToList();
        }
        public async Task<ClaimDto?> UpdateClaimAsync(int claimId, CreateClaimDto updateClaimDto, int userId)
        {
            var claim = await _claimRepository.UpdateClaimAsync(claimId, updateClaimDto, userId);
            if (claim == null) return null;

            return new ClaimDto
            {
                ClaimId = claim.ClaimId,
                UserId = claim.UserId,
                UserName = claim.User.Name,
                Title = claim.Title,
                Description = claim.Description,
                Category = claim.Category,
                Amount = claim.Amount,
                ExpenseDate = claim.ExpenseDate,
                Status = claim.Status,
                ReceiptImage = claim.ReceiptImage,
                SubmittedDate = claim.SubmittedDate
            };
        }

        public async Task<bool> DeleteClaimAsync(int claimId, int userId)
        {
            return await _claimRepository.DeleteClaimAsync(claimId, userId);
        }


    }
}