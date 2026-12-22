using LeaveManagementSystem.Web.Models.LeaveAllocations;
namespace LeaveManagementSystem.Web.Services.LeaveAllocations
{
    public class LeaveAllocationService(ApplicationDbContext _context,
        ILogger<LeaveAllocationService> _logger,
        IHttpContextAccessor _httpContextAccessor,
        UserManager<ApplicationUser> _userManager,
        IMapper _mapper) : ILeaveAllocationService
    {
        public async Task<bool> AllocateLeave(string EmployeeId)
        {
            //GET ALL LEAVE TYPES
            var leaveTypes = await _context.LeaveTypes
                .Where(q => !q.LeaveAllocations.Any(x => x.EmployeeId == EmployeeId))
                .ToListAsync();

            //GET THE CURRENT PERIOD BASED ON THE YEAR
            var currentDate = DateTime.Now;
            var period = await _context.Periods.FirstOrDefaultAsync(q => q.EndDate.Year == currentDate.Year);
            if (period == null)
            {
                _logger.LogWarning("Automatic leave allocation ignored for the user {EmployeeId} because there is no period defined for the current year {Year}.",
                    EmployeeId,
                    currentDate.Year);
                return false;
            }
            var monthsRemaining = period.EndDate.Month - currentDate.Month;

            //FOR EACH LEAVE TYPE, CREATE AN ALLOCATION ENTRY
            foreach (var leaveType in leaveTypes)
            {
                var accuralRate = decimal.Divide(leaveType.NumberOfDays, 12);
                var leaveAllocation = new LeaveAllocation
                {
                    EmployeeId = EmployeeId,
                    LeaveTypeId = leaveType.Id,
                    PeriodId = period.Id,
                    Days = (int)Math.Ceiling(accuralRate * monthsRemaining)
                };

                _context.Add(leaveAllocation);
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<ApplicationUser> GetCurrentUserAsync()
        {
            var principal = _httpContextAccessor.HttpContext?.User ?? throw new InvalidOperationException("HttpContext or User is Unavailable");
            return await _userManager.GetUserAsync(principal) ?? throw new InvalidOperationException("Current user Not Found");
        }

        public async Task<EmployeeAllocationVM> GetEmployeeAllocations(string? userId)
        {
            var user = string.IsNullOrEmpty(userId)
                ? await GetCurrentUserAsync()
                : await _userManager.FindByIdAsync(userId) 
                ?? throw new InvalidOperationException("Employee Not Found.");

            var allocations = await GetAllocations(user.Id);
            var allocationsVmList = _mapper.Map<List<LeaveAllocation>, List<LeaveAllocationVM>>(allocations);
            var leaveTypesCount = await _context.LeaveTypes.CountAsync();
            var period = _mapper.Map<PeriodReadOnlyVM>(allocations.FirstOrDefault()?.Period ?? new Period());

            var employeeVm = new EmployeeAllocationVM
            {
                DateOfBirth = user.DateOfBirth,
                Email = user.Email ?? string.Empty,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Id = user.Id,
                LeaveAllocations = allocationsVmList,
                Period = period,
                IsCompletedAllocation = leaveTypesCount == allocations.Count 
            };

            return employeeVm;
        }

        public async Task<List<EmployeeListVM>> GetEmployees()
        {
            var users = await _userManager.GetUsersInRoleAsync(Roles.Employee);
            var employees= _mapper.Map<List<ApplicationUser>, List<EmployeeListVM>>(users.ToList());

            return employees;
        }

        public async Task<LeaveAllocationEditVM> GetEmployeeAllocation(int allocationId)
        {
            var allocation = await _context.LeaveAllocations
                .Include(q => q.LeaveType)
                .Include(q => q.Employee)
                .FirstOrDefaultAsync(q => q.Id == allocationId);

            if (allocation == null)
            {
                throw new InvalidOperationException("Allocation Not Found.");
            }

            var model = _mapper.Map<LeaveAllocationEditVM>(allocation);
            return model;
        }

        public async Task EditAllocation(LeaveAllocationEditVM allocationEditVm)
        {
           await _context.LeaveAllocations
                .Where(q => q.Id == allocationEditVm.Id)
                .ExecuteUpdateAsync(s => s.SetProperty(e => e.Days, allocationEditVm.Days));
        }

        private async Task<List<LeaveAllocation>> GetAllocations(string? userId)
        {
            var currentDate = DateTime.Now;
            var leaveAllocations = await _context.LeaveAllocations
                .Include(q => q.LeaveType)
                .Include(q => q.Period)
                .Where(q => q.EmployeeId == userId && q.Period != null && q.Period.EndDate.Year == currentDate.Year)
                .ToListAsync();

            return leaveAllocations;
        }

        private async Task<bool> AllocationExists(string userId, int periodId, int leaveTypeId)
        {
            var exists = await _context.LeaveAllocations.AnyAsync(q =>
            q.EmployeeId == userId 
            && q.PeriodId == periodId 
            && q.LeaveTypeId == leaveTypeId
            );

            return exists;
        }

    }

}