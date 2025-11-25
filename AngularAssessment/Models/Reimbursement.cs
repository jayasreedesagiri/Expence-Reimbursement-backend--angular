using System.ComponentModel.DataAnnotations;

namespace AngularAssessment.Models
{
    public class Reimbursement
    {
        public int ReimbursementId { get; set; }

        [Required]
        public int ClaimId { get; set; }

        [Required]
        public int ProcessedBy { get; set; }

        [Required]
        public string PaymentMethod { get; set; } 

        public DateTime PaymentDate { get; set; } = DateTime.Now;

        public string TransactionReference { get; set; }

        [Required]
        public decimal Amount { get; set; }

        [Required]
        public string Status { get; set; } = "Processed"; 

        public virtual Claim Claim { get; set; }
        public virtual User ProcessedByUser { get; set; }
    }
}


