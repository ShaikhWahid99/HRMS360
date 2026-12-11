namespace HRMS.Models
{
    public class BankDetail
    {
        public int BankDetailId { get; set; }
        public string BankName { get; set; }
        public string AccountNumber { get; set; }
        public string IFSCCode { get; set; }
        public string BranchName { get; set; }
        public int UserId { get; set; }
    }
}