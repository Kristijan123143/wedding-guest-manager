using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
	public class EventController : Controller
	{
		private readonly ApplicationDbContext _context;

		public EventController(ApplicationDbContext context)
		{
			_context = context;
		}
		public async Task<IActionResult> Index()
		{
			var eventInfo = await _context.Events.AsNoTracking().FirstOrDefaultAsync(e => e.Id == 1);

			if(eventInfo == null)
			{
				return NotFound();
			}

			return View(eventInfo);
		}
	}
}
