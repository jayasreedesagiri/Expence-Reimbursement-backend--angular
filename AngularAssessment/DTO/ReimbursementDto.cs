namespace AngularAssessment.DTO
{
    public class ReimbursementDto
    {
        public int ReimbursementId { get; set; }
        public int ClaimId { get; set; }
        public string PaymentMethod { get; set; }
        public DateTime PaymentDate { get; set; }
        public string TransactionReference { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; }
        public string ProcessedByName { get; set; }
    }

    public class CreateReimbursementDto
    {
        public int ClaimId { get; set; }
        public string PaymentMethod { get; set; }
        public string TransactionReference { get; set; }
        public decimal Amount { get; set; }
    }

}
