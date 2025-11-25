using AngularAssessment.Interface;
using AngularAssessment.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace AngularAssessment.Repository
{
    public class ApprovalRepository : IApprovalRepository
    {
        private readonly ExpenseDbContext _context;

        public ApprovalRepository(ExpenseDbContext context)
        {
            _context = context;
        }

        public async Task<Approval> GetByIdAsync(int id)
        {
            return await _context.Approvals
                .Include(a => a.Claim)
                .Include(a => a.ApprovedByUser)
                .FirstOrDefaultAsync(a => a.ApprovalId == id);
        }

        public async Task<Approval> GetByClaimIdAsync(int claimId)
        {
            return await _context.Approvals
                .Include(a => a.ApprovedByUser)
                .FirstOrDefaultAsync(a => a.ClaimId == claimId);
        }

        public async Task<List<Approval>> GetAllAsync()
        {
            return await _context.Approvals
                .Include(a => a.Claim)
                .Include(a => a.ApprovedByUser)
                .OrderByDescending(a => a.ApprovalDate)
                .ToListAsync();
        }

        public async Task<Approval> CreateAsync(Approval approval)
        {
            _context.Approvals.Add(approval);
            await _context.SaveChangesAsync();
            return approval;
        }

        public async Task<Approval> UpdateAsync(Approval approval)
        {
            _context.Entry(approval).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return approval;
        }
    }
}
