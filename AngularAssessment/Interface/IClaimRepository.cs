using AngularAssessment.DTO;
using AngularAssessment.Models;

namespace AngularAssessment.Interface
{
    public interface IClaimRepository
    {
        Task<Claim> GetByIdAsync(int id);
        Task<List<Claim>> GetByUserIdAsync(int userId);
        Task<List<Claim>> GetAllAsync();
        Task<List<Claim>> GetPendingClaimsAsync();
        Task<List<Claim>> GetApprovedClaimsAsync();
        Task<Claim> CreateAsync(Claim claim);
        Task<Claim> UpdateAsync(Claim claim);
        Task<bool> DeleteAsync(int id);
        Task<List<Claim>> GetAllClaimsAsync();
        Task<Claim?> UpdateClaimAsync(int claimId, CreateClaimDto updateClaimDto, int userId);
        Task<bool> DeleteClaimAsync(int claimId, int userId);
      
    }
}

