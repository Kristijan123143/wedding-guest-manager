using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
	public class GalleryController : Controller
	{
		public IActionResult Index()
		{
			var images = new List<string>
			{
				"/images/wedding1.jpg",
				"/images/wedding2.jpg",
				"/images/wedding3.jpg"
			};

			return View(images);
		}
	}
}
