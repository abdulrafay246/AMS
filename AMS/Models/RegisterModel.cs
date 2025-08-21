namespace AMS.Models
{
    public class RegisterModel
    {
        public string UserCode { get; set; }
        public int? EmployeeId { get; set; }
        public string LocationId { get; set; }
        public bool IsActive { get; set; }
        public long? BranchCode { get; set; }
        public int? CounterID { get; set; }
        public string Team { get; set; }
        public string ECPDivision { get; set; }
        public string Designation { get; set; }
        public string Question { get; set; }
        public string Answer { get; set; }
        public string InspCode { get; set; }
        public string Image { get; set; }
        public string Filename { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
