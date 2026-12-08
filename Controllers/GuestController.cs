using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;

namespace WebApplication1.Controllers
{
	[Authorize(Roles = "Admin")]
	public class GuestController : Controller
	{
		private readonly ApplicationDbContext _context;

		public GuestController(ApplicationDbContext context)
		{
			_context = context;
		}

		/// <summary>
		/// The index action method is for displaying the list of guests. 
		/// It has functionality to filter the guests based on their attendance status (attending, not attending, or all).
		/// </summary>
		/// <param name="filter"></param>
		/// <returns></returns>
		public async Task<IActionResult> Index(string? filter, string sortOrder = "name_asc")
		{
			IQueryable<Guest> guestsQuery = _context.Guests.AsNoTracking();

			if (filter == "attending")
			{
				guestsQuery = guestsQuery.Where(guest => guest.WillAttend == true);
			}
			else if (filter == "not-attending")
			{
				guestsQuery = guestsQuery.Where(guest => guest.WillAttend == false);
			}

			// Apply the selected sorting order to the filtered query.
			switch (sortOrder)
			{
				case "name_desc":
					guestsQuery = guestsQuery.OrderByDescending(guest => guest.Name);
					break;

				case "date_desc":
					guestsQuery = guestsQuery.OrderByDescending(guest => guest.CreatedAt);
					break;

				case "date_asc":
					guestsQuery = guestsQuery.OrderBy(guest => guest.CreatedAt);
					break;

				default:
					sortOrder = "name_asc";
					guestsQuery = guestsQuery.OrderBy(guest => guest.Name);
					break;
			}

			var viewModel = new GuestListViewModel
			{
				Guests = await guestsQuery.ToListAsync(),

				CurrentFilter = filter,
				CurrentSort = sortOrder,

				TotalGuests = await _context.Guests.CountAsync(),
				AttendingGuests = await _context.Guests
					.CountAsync(guest => guest.WillAttend == true),
				NotAttendingGuests = await _context.Guests
					.CountAsync(guest => guest.WillAttend == false)
			};

			return View(viewModel);

		}

		/// <summary>
		/// The details action method is for displaying the details of a specific guest based on their ID.
		/// </summary>
		/// <param name="id"></param>
		/// <returns></returns>
		public async Task<IActionResult> Details(int id)
		{
			var guest = await _context.Guests
								.AsNoTracking()
								.FirstOrDefaultAsync(g => g.Id == id);

			if(guest == null)
			{
				return NotFound();
			}

			return View(guest);
		}

		/// <summary>
		/// The edit action method is for displaying the edit form for a specific guest based on their ID.
		/// </summary>
		/// <param name="id"></param>
		/// <returns></returns>
		public async Task<IActionResult> Edit(int id)
		{
			var guest = await _context.Guests.FindAsync(id);
			
			if(guest == null)
			{
				return NotFound();
			}
			return View(guest);
		}

		/// <summary>
		/// The edit action method is for handling the submission of the edit form for a specific guest based on their ID.
		/// </summary>
		/// <param name="id"></param>
		/// <param name="formGuest"></param>
		/// <returns></returns>
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit(int id, Guest formGuest)
		{
			var guest = await _context.Guests.FindAsync(id);

			if(guest == null)
			{
				return NotFound();
			}

			if(!ModelState.IsValid)
			{
				return View(formGuest);
			}

			guest.Name = formGuest.Name;
			guest.Email = formGuest.Email;
			guest.PhoneNumber = formGuest.PhoneNumber;
			guest.WillAttend = formGuest.WillAttend;
			guest.NumberOfAttendants = formGuest.NumberOfAttendants;
			guest.Message = formGuest.Message;

			await _context.SaveChangesAsync();

			return RedirectToAction(nameof(Details), new { id = guest.Id });
		}

		/// <summary>
		/// The delete action method is for displaying the delete confirmation page for a specific guest based on their ID.
		/// </summary>
		/// <param name="id"></param>
		/// <returns></returns>
		public async Task<IActionResult> Delete(int id)
		{
			var guest = await _context.Guests.FindAsync(id);
			if(guest == null)
			{
				return NotFound();
			}
			return View(guest);
		}

		/// <summary>
		/// The delete action method is for handling the deletion of a specific guest based on their ID after confirmation.
		/// </summary>
		/// <param name="id"></param>
		/// <returns></returns>
		[HttpPost, ActionName("Delete")]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> DeleteConfirmed(int id)
		{
			var guest = await _context.Guests.FindAsync(id);

			if(guest == null)
			{
				return NotFound();
			}

			_context.Guests.Remove(guest);
			await _context.SaveChangesAsync();

			return RedirectToAction(nameof(Index));
		}

		// Allow visitors to register as wedding guests without a user account.
		[AllowAnonymous]
		public IActionResult Create()
		{
			return View(new Guest());
		}

		/// <summary>
		/// The rsvp action method is for displaying the RSVP form for a specific guest based on their ID.
		/// </summary>
		/// <param name="id"></param>
		/// <returns></returns>
		public async Task<IActionResult> Rsvp(int id)
		{
			var guest = await _context.Guests.FindAsync(id);

			if(guest == null)
			{
				return NotFound();
			}
			return View(guest);
		}
		
		/// <summary>
		/// The rsvp action method is for handling the submission of the RSVP form for a specific guest based on their ID.
		/// </summary>
		/// <param name="id"></param>
		/// <param name="formGuest"></param>
		/// <returns></returns>
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Rsvp(int id, Guest formGuest)
		{
			var guest = await _context.Guests.FindAsync(id);

			if (guest == null)
			{
				return NotFound();
			}

			if (!ModelState.IsValid)
			{
				return View(guest);
			}

			guest.Name = formGuest.Name;
			guest.Email = formGuest.Email;
			guest.PhoneNumber = formGuest.PhoneNumber;
			guest.WillAttend = formGuest.WillAttend;
			guest.NumberOfAttendants = formGuest.NumberOfAttendants;
			guest.Message = formGuest.Message;

			await _context.SaveChangesAsync();

			return RedirectToAction(nameof(Confirmation), new { id = guest.Id });
		}
		
		/// <summary>
		/// The confirmation action method is for displaying the confirmation page for a specific guest based on their ID.
		/// </summary>
		/// <param name="id"></param>
		/// <returns></returns>
		public async Task<IActionResult> Confirmation(int id)
		{
			var guest = await _context.Guests
								.AsNoTracking()
								.FirstOrDefaultAsync(g => g.Id == id);
			
			if(guest == null)
			{
				return NotFound();
			}

			return View(guest);
		}

		/// <summary>
		/// The create action method is for handling the submission of the create form for a new guest.
		/// </summary>
		/// <param name="guest"></param>
		/// <returns></returns>
		[AllowAnonymous]
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create([Bind("Name,Email,PhoneNumber")] Guest guest)
		{
			if (!ModelState.IsValid)
			{
				return View(guest);
			}

			_context.Guests.Add(guest);
			await _context.SaveChangesAsync();

			TempData["StatusMessage"] = "The guest registration has been saved.";

			if (User.IsInRole("Admin"))
			{
				return RedirectToAction(nameof(Index));
			}

			return RedirectToAction(nameof(Create));
		}
	}
}
