namespace LeaveManagementSystem.Web.Models.Periods
{
    public class PeriodEditVM : BasePeriodVM
    {
        [Required]
        [Length(3, 150, ErrorMessage = "Not Enough characters, minimum 3 and maximum 150")]
        public string Name { get; set; } = string.Empty;
        [Required]
        [Display(Name = "Start Date")]
        public DateOnly StartDate { get; set; }
        [Required]
        [Display(Name = "End Date")]
        public DateOnly EndDate { get; set; }
    }
}
