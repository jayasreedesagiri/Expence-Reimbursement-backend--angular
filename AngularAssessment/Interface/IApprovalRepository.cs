using AngularAssessment.Models;

namespace AngularAssessment.Interface
{
    public interface IApprovalRepository
    {
        Task<Approval> GetByIdAsync(int id);
        Task<Approval> GetByClaimIdAsync(int claimId);
        Task<List<Approval>> GetAllAsync();
        Task<Approval> CreateAsync(Approval approval);
        Task<Approval> UpdateAsync(Approval approval);
    }

}
