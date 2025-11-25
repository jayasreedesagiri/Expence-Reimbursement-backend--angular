namespace AngularAssessment.DTO
{
    public class ClaimDto
    {
        public int ClaimId { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public decimal Amount { get; set; }
        public DateTime ExpenseDate { get; set; }
        public string Status { get; set; }
        public string ReceiptImage { get; set; }
        public DateTime SubmittedDate { get; set; }
    }

    public class CreateClaimDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public decimal Amount { get; set; }
        public DateTime ExpenseDate { get; set; }
        public string ReceiptImage { get; set; }
    }
}
