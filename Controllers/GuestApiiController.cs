using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using Microsoft.AspNetCore.Authorization;

namespace WebApplication1.Controllers
{
	[ApiController]
	[Route("api/guests")]
	[Authorize(Roles = "Admin")]
	public class GuestApiiController : Controller
	{
		private readonly ApplicationDbContext _context;

		public GuestApiiController(ApplicationDbContext context)
		{
			_context = context;
		}

		[HttpGet]
		public async Task<IActionResult> GetGuests([FromQuery] bool? attending = null, [FromQuery] string sortOrder = "name_asc")
		{
			var query = _context.Guests.AsNoTracking();

			if (attending.HasValue)
			{
				query = query.Where(g => g.WillAttend == attending.Value);
			}

			// Apply the sorting option supplied through the query string.
			switch (sortOrder)
			{
				case "name_desc":
					query = query.OrderByDescending(g => g.Name);
					break;

				case "date_desc":
					query = query.OrderByDescending(g => g.CreatedAt);
					break;

				case "date_asc":
					query = query.OrderBy(g => g.CreatedAt);
					break;

				default:
					query = query.OrderBy(g => g.Name);
					break;
			}

			// Return selected fields without exposing contact details.
			var guests = await query
				.Select(g => new
				{
					g.Id,
					g.Name,
					g.WillAttend
				})
				.ToListAsync();

			return Ok(guests);
		}
	}
}
