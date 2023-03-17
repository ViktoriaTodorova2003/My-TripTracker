using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MyTripTrackerLibrary.Model;

namespace MyTripTracker.Pages
{
    public class AddTripModel : PageModel
    {
        [BindProperty]
        public Trip Trip { get; set; }

        public void OnGet()
        {

        }

		public void OnPost()
		{
            if (ModelState.IsValid)
            {
                System.Console.WriteLine(this.Trip.Destination);
                System.Console.WriteLine(this.Trip.Hotel);
			    System.Console.WriteLine(this.Trip.Landmarks);
			    System.Console.WriteLine(this.Trip.Rating);
			}
		}
	}
}
