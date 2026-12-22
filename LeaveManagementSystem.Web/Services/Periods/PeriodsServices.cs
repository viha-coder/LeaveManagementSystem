namespace LeaveManagementSystem.Web.Services.Periods
{
    public class PeriodsServices(ApplicationDbContext _context, IMapper _mapper) : IPeriodsServices
    {
        public async Task<List<PeriodReadOnlyVM>> GetAll()
        {
            var data = await _context.Periods.ToListAsync();
            return _mapper.Map<List<PeriodReadOnlyVM>>(data);
        }
        public async Task<T?> Get<T>(int id) where T : class
        {
            var data = await _context.Periods.FirstOrDefaultAsync(p => p.Id == id);
            if (data == null)
            {
                return null;
            }
            return _mapper.Map<T?>(data);
        }
        public async Task Create(PeriodCreateVM model)
        {
            var period = _mapper.Map<Period>(model);
            _context.Periods.Add(period);
            await _context.SaveChangesAsync();
        }
        public async Task Edit(PeriodEditVM model)
        {
            var period = await _context.Periods.FindAsync(model.Id);
            if (period != null)
            {
                _mapper.Map(model, period);
                await _context.SaveChangesAsync();
            }
        }
        public async Task Remove(int id)
        {
            var data = await _context.Periods.FirstOrDefaultAsync(p => p.Id == id);
            if (data != null)
            {
                _context.Periods.Remove(data);
                await _context.SaveChangesAsync();
            }
        }
        public bool PeriodExists(int id)
        {
            return _context.Periods.Any(e => e.Id == id);
        }
    }
}
