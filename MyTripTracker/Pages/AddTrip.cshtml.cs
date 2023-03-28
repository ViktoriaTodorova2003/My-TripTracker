using DatabaseLibrary.Interfaces;
using DatabaseLibrary.Storage;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MyTripTrackerLibrary.Model;
using MyTripTrackerLibrary.Service;
using Microsoft.AspNetCore.Authorization;

namespace MyTripTracker.Pages
{
    [Authorize]
    public class AddTripModel : PageModel
    {

        [BindProperty]
        public Trip Trip { get; set; }
        public string Destination { get; set; }
        public string Hotel { get; set; }
        public string Landmarks { get; set; }
        public int Rating { get; set; }

        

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
