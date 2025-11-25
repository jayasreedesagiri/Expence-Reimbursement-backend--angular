using System.ComponentModel.DataAnnotations;

namespace AngularAssessment.Models
{
    public class Claim
    {
        public int ClaimId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        public string Description { get; set; }

        [Required]
        public string Category { get; set; } 

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Amount { get; set; }

        [Required]
        public DateTime ExpenseDate { get; set; }

        [Required]
        public string Status { get; set; } = "Submitted"; 

        public string ReceiptImage { get; set; }

        public DateTime SubmittedDate { get; set; } = DateTime.Now;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public virtual User User { get; set; }
        public virtual Approval Approval { get; set; }
        public virtual Reimbursement Reimbursement { get; set; }
    }
}


