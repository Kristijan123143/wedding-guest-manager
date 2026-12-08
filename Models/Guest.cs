using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
	public class Guest
	{
		public int Id { get; set; }

		[Required(ErrorMessage = "Name is required")]
		[StringLength(100, ErrorMessage = "Name can be maximum 100 characters")]
		public string Name { get; set; } = string.Empty;

		[Required(ErrorMessage = "Email is required")]
		[EmailAddress(ErrorMessage = "Invalid Email Address")]
		[StringLength(150, ErrorMessage = "Email can be maximum 150 characters")]
		public string Email { get; set; } = string.Empty;

		[StringLength(30, ErrorMessage = "Phone number can be maximum 30 characters")]
		public string? PhoneNumber { get; set; }

		public bool? WillAttend { get; set; }

		[Range(0, 20, ErrorMessage = "Number of attendants must be between 0 and 20")]
		public int? NumberOfAttendants { get; set; }

		[MaxLength(200, ErrorMessage = "Message can be maximum 200 characters")]
		public string Message { get; set; } = string.Empty;

		public DateTime CreatedAt { get; set; } = DateTime.Now;
	}
}
