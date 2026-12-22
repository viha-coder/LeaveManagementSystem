namespace LeaveManagementSystem.Web.Data
{
    public class LeaveType : BaseEntity
    {
        [Column(TypeName = "nvarchar(150)")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Number Of Days")]
        public int NumberOfDays { get; set; }
        public List<LeaveAllocation> LeaveAllocations { get; set; } = [];
    }
}
