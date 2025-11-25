using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace AngularAssessment.Models
{
    public class User
    {
        public int UserId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        [Required]
        public string Role { get; set; } 
        public string Department { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public virtual ICollection<Claim> Claims { get; set; }
        public virtual ICollection<Approval> Approvals { get; set; }
        public virtual ICollection<Reimbursement> Reimbursements { get; set; }
    }

    }

