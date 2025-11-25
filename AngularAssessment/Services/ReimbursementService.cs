using AngularAssessment.DTO;
using AngularAssessment.Interface;
using AngularAssessment.Models;

namespace AngularAssessment.Services
{
    public class ReimbursementService
    {
        private readonly IReimbursementRepository _reimbursementRepository;
        private readonly IClaimRepository _claimRepository;

        public ReimbursementService(IReimbursementRepository reimbursementRepository, IClaimRepository claimRepository)
        {
            _reimbursementRepository = reimbursementRepository;
            _claimRepository = claimRepository;
        }

        public async Task<List<ReimbursementDto>> GetAllReimbursementsAsync()
        {
            var reimbursements = await _reimbursementRepository.GetAllAsync();
            return reimbursements.Select(r => MapToDto(r)).ToList();
        }

        public async Task<ReimbursementDto> GetReimbursementByClaimIdAsync(int claimId)
        {
            var reimbursement = await _reimbursementRepository.GetByClaimIdAsync(claimId);
            return reimbursement != null ? MapToDto(reimbursement) : null;
        }

        public async Task<ReimbursementDto> CreateReimbursementAsync(CreateReimbursementDto createReimbursementDto, int processedBy)
        {
            var claim = await _claimRepository.GetByIdAsync(createReimbursementDto.ClaimId);
            if (claim == null || claim.Status != "Approved")
                return null;

            claim.Status = "Paid";
            await _claimRepository.UpdateAsync(claim);

            var reimbursement = new Reimbursement
            {
                ClaimId = createReimbursementDto.ClaimId,
                ProcessedBy = processedBy,
                PaymentMethod = createReimbursementDto.PaymentMethod,
                TransactionReference = createReimbursementDto.TransactionReference,
                Amount = createReimbursementDto.Amount,
                PaymentDate = DateTime.Now,
                Status = "Processed"
            };

            var createdReimbursement = await _reimbursementRepository.CreateAsync(reimbursement);
            return MapToDto(createdReimbursement);
        }

        public async Task<ReimbursementDto> UpdateReimbursementAsync(int reimbursementId, string status, string transactionReference)
        {
            var reimbursement = await _reimbursementRepository.GetByIdAsync(reimbursementId);
            if (reimbursement == null)
                return null;

            reimbursement.Status = status;
            reimbursement.TransactionReference = transactionReference;

            var updatedReimbursement = await _reimbursementRepository.UpdateAsync(reimbursement);
            return MapToDto(updatedReimbursement);
        }

        private ReimbursementDto MapToDto(Reimbursement reimbursement)
        {
            return new ReimbursementDto
            {
                ReimbursementId = reimbursement.ReimbursementId,
                ClaimId = reimbursement.ClaimId,
                PaymentMethod = reimbursement.PaymentMethod,
                PaymentDate = reimbursement.PaymentDate,
                TransactionReference = reimbursement.TransactionReference,
                Amount = reimbursement.Amount,
                Status = reimbursement.Status,
                ProcessedByName = reimbursement.ProcessedByUser?.Name
            };
        }
    }
}