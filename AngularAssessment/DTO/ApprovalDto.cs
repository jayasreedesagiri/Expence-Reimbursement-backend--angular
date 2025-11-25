namespace AngularAssessment.DTO
{
    public class ApprovalDto
    {
        public int ApprovalId { get; set; }
        public int ClaimId { get; set; }
        public string Status { get; set; }
        public string Comments { get; set; }
        public DateTime ApprovalDate { get; set; }
        public string ApprovedByName { get; set; }
    }

    public class CreateApprovalDto
    {
        public int ClaimId { get; set; }
        public string Status { get; set; }
        public string Comments { get; set; }
    }

}
