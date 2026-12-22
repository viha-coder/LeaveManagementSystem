namespace LeaveManagementSystem.Web.Services.Periods
{
    public interface IPeriodsServices
    {
        Task<List<PeriodReadOnlyVM>> GetAll();
        Task<T?> Get<T>(int id) where T : class;
        Task Create(PeriodCreateVM model);
        Task Edit(PeriodEditVM model);
        Task Remove(int id);
        bool PeriodExists(int id);
    }
}
