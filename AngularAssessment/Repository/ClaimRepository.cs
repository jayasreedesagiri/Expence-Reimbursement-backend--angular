using AngularAssessment.DTO;
using AngularAssessment.Interface;
using AngularAssessment.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace AngularAssessment.Repository
{
    public class ClaimRepository : IClaimRepository
    {
        private readonly ExpenseDbContext _context;

        public ClaimRepository(ExpenseDbContext context)
        {
            _context = context;
        }

        public async Task<Claim> GetByIdAsync(int id)
        {
            return await _context.Claims
                .Include(c => c.User)
                .Include(c => c.Approval)
                .Include(c => c.Reimbursement)
                .FirstOrDefaultAsync(c => c.ClaimId == id);
        }

        public async Task<List<Claim>> GetByUserIdAsync(int userId)
        {
            return await _context.Claims
                .Include(c => c.User)
                .Where(c => c.UserId == userId)
                .OrderByDescending(c => c.CreatedDate)
                .ToListAsync();
        }

        public async Task<List<Claim>> GetAllAsync()
        {
            return await _context.Claims
                .Include(c => c.User)
                .OrderByDescending(c => c.CreatedDate)
                .ToListAsync();
        }

        public async Task<List<Claim>> GetPendingClaimsAsync()
        {
            return await _context.Claims
                .Include(c => c.User)
                .Where(c => c.Status == "Submitted")
                .OrderBy(c => c.SubmittedDate)
                .ToListAsync();
        }

        public async Task<List<Claim>> GetApprovedClaimsAsync()
        {
            return await _context.Claims
                .Include(c => c.User)
                .Where(c => c.Status == "Approved")
                .OrderBy(c => c.SubmittedDate)
                .ToListAsync();
        }

        public async Task<Claim> CreateAsync(Claim claim)
        {
            _context.Claims.Add(claim);
            await _context.SaveChangesAsync();
            return claim;
        }

        public async Task<Claim> UpdateAsync(Claim claim)
        {
            _context.Entry(claim).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return claim;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var claim = await GetByIdAsync(id);
            if (claim == null) return false;

            _context.Claims.Remove(claim);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<List<Claim>> GetAllClaimsAsync()
        {
            return await _context.Claims
                .Include(c => c.User)
                .ToListAsync();
        }
        public async Task<Claim?> UpdateClaimAsync(int claimId, CreateClaimDto updateClaimDto, int userId)
        {
            var claim = await _context.Claims
                .Include(c => c.User) 
                .FirstOrDefaultAsync(c => c.ClaimId == claimId && c.UserId == userId && c.Status == "Submitted");
            if (claim == null) return null;

            claim.Title = updateClaimDto.Title;
            claim.Description = updateClaimDto.Description;
            claim.Category = updateClaimDto.Category;
            claim.Amount = updateClaimDto.Amount;
            claim.ExpenseDate = updateClaimDto.ExpenseDate;
            claim.ReceiptImage = updateClaimDto.ReceiptImage;

            await _context.SaveChangesAsync();
            return claim;
        }

        public async Task<bool> DeleteClaimAsync(int claimId, int userId)
        {
            var claim = await _context.Claims.FirstOrDefaultAsync(c => c.ClaimId == claimId && c.UserId == userId && c.Status == "Submitted");
            if (claim == null) return false;

            _context.Claims.Remove(claim);
            await _context.SaveChangesAsync();
            return true;
        }


    }

}