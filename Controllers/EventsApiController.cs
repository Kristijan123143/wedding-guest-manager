using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using WebApplication1.Data;

namespace WebApplication1.Controllers
{
	[ApiController]
	[Route("api/events")]
	public class EventsApiController : Controller
	{
		private readonly ApplicationDbContext _context;

		public EventsApiController(ApplicationDbContext context)
		{
			_context = context;
		}

		[HttpGet]
		public async Task<IActionResult> GetEvents()
		{
			var events = await _context.Events.AsNoTracking().OrderBy(e => e.Title).Select(e => new
			{
				e.Id,
				e.Title,
				e.Date,
				e.Location,
			}).ToListAsync();

			return Ok(events);
		}

		[HttpGet("{id:int}")]
		public async Task<IActionResult> GetEvent(int id)
		{
			var eventInfo = await _context.Events.AsNoTracking().Where(e => e.Id == id).Select(e => new
			{
				e.Id,
				e.Title,
				e.Date,
				e.Location,
			}).FirstOrDefaultAsync();

			if(eventInfo == null)
			{
				return NotFound();
			}

			return Ok(eventInfo);
		}

	}
}
