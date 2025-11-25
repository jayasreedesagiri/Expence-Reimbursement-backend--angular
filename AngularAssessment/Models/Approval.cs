using System.ComponentModel.DataAnnotations;

namespace AngularAssessment.Models
{
    public class Approval
    {
        public int ApprovalId { get; set; }

        [Required]
        public int ClaimId { get; set; }

        [Required]
        public int ApprovedBy { get; set; }

        [Required]
        public string Status { get; set; } 

        public string Comments { get; set; }

        public DateTime ApprovalDate { get; set; } = DateTime.Now;

        public virtual Claim Claim { get; set; }
        public virtual User ApprovedByUser { get; set; }
    }

}
