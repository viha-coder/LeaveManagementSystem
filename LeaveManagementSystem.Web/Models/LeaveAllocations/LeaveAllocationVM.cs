namespace LeaveManagementSystem.Web.Models.LeaveAllocations
{
    public class LeaveAllocationVM
    {
        public int Id { get; set; }
        [Display(Name = "Number of Days")]
        public int Days { get; set; }
        [Display(Name = "Allocation Period")]
        public PeriodReadOnlyVM Period { get; set; } = new PeriodReadOnlyVM();
        public LeaveTypeReadOnlyVM LeaveType { get; set; } = new LeaveTypeReadOnlyVM();
    }
}
