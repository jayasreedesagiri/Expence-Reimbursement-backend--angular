using AngularAssessment.Models;

namespace AngularAssessment.Interface
{
    public interface IReimbursementRepository
    {
        Task<Reimbursement> GetByIdAsync(int id);
        Task<Reimbursement> GetByClaimIdAsync(int claimId);
        Task<List<Reimbursement>> GetAllAsync();
        Task<Reimbursement> CreateAsync(Reimbursement reimbursement);
        Task<Reimbursement> UpdateAsync(Reimbursement reimbursement);
    }

}
