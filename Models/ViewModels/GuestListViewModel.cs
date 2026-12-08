namespace WebApplication1.Models.ViewModels
{
	public class GuestListViewModel
	{
		public List<Guest> Guests { get; set; } = new();
		public string? CurrentFilter { get; set; }

		public string CurrentSort { get; set; } = "name_asc";

		public int TotalGuests { get; set; }

		public int AttendingGuests { get; set; }

		public int NotAttendingGuests { get; set; }
	}
}
