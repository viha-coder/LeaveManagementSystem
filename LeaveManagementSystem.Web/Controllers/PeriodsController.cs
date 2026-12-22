namespace LeaveManagementSystem.Web.Controllers
{

    [Authorize(Roles = Roles.Administrator)]
    public class PeriodsController (IPeriodsServices _periodsServices) : Controller
    {
        // GET: PERIODS
        public async Task<IActionResult> Index()
        {
            var model = await _periodsServices.GetAll();
            return View(model);
        }

        // GET: PERIODS/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var period = await _periodsServices.Get<PeriodReadOnlyVM>(id.Value);
            if (period == null)
            {
                return NotFound();
            }

            return View(period);
        }

        // GET: PERIODS/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: PERIODS/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PeriodCreateVM periodCreate)
        {
            if (ModelState.IsValid)
            {
                await _periodsServices.Create(periodCreate);
                return RedirectToAction(nameof(Index));
            }
            return View(periodCreate);
        }

        // GET: PERIODS/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var period = await _periodsServices.Get<PeriodEditVM>(id.Value);
            if (period == null)
            {
                return NotFound();
            }
            return View(period);
        }

        // POST: PERIODS/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PeriodEditVM periodEdit)
        {
            if (id != periodEdit.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await _periodsServices.Edit(periodEdit);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_periodsServices.PeriodExists(periodEdit.Id))
                    {
                        return NotFound();
                    }                
                    
                  throw;
                    
                }
                return RedirectToAction(nameof(Index));
            }
            return View(periodEdit);
        }

        // GET: PERIODS/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var period = await _periodsServices.Get<PeriodReadOnlyVM>(id.Value);
            if (period == null)
            {
                return NotFound();
            }

            return View(period);
        }

        // POST: PERIODS/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _periodsServices.Remove(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
