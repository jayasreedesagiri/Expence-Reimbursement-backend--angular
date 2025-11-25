using AngularAssessment.Interface;
using AngularAssessment.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace AngularAssessment.Repository
{
    public class ReimbursementRepository : IReimbursementRepository
    {
        private readonly ExpenseDbContext _context;

        public ReimbursementRepository(ExpenseDbContext context)
        {
            _context = context;
        }

        public async Task<Reimbursement> GetByIdAsync(int id)
        {
            return await _context.Reimbursements
                .Include(r => r.Claim)
                .Include(r => r.ProcessedByUser)
                .FirstOrDefaultAsync(r => r.ReimbursementId == id);
        }

        public async Task<Reimbursement> GetByClaimIdAsync(int claimId)
        {
            return await _context.Reimbursements
                .Include(r => r.ProcessedByUser)
                .FirstOrDefaultAsync(r => r.ClaimId == claimId);
        }

        public async Task<List<Reimbursement>> GetAllAsync()
        {
            return await _context.Reimbursements
                .Include(r => r.Claim)
                .Include(r => r.ProcessedByUser)
                .OrderByDescending(r => r.PaymentDate)
                .ToListAsync();
        }

        public async Task<Reimbursement> CreateAsync(Reimbursement reimbursement)
        {
            _context.Reimbursements.Add(reimbursement);
            await _context.SaveChangesAsync();
            return reimbursement;
        }

        public async Task<Reimbursement> UpdateAsync(Reimbursement reimbursement)
        {
            _context.Entry(reimbursement).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return reimbursement;
        }
    }
}