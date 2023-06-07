using Microsoft.AspNetCore.Mvc;
//using MyTripTrackerLibrary.Model;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MyTripTrackerLibrary.Service;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using DatabaseLibrary.Models;

namespace MyTripTracker.Pages
{
    public class LogInModel : PageModel
    {
        UserManager userManager;
        public LogInModel(UserManager userManager) 
        { 
            this.userManager = userManager;
        }
        
        [BindProperty]
        public User User { get; set; }

        public void OnGet()
        {
        }
        public IActionResult OnPost()
        {
            User? loggedinUser  = this.userManager.AuthenticateUser(this.User.Email, this.User.Password);
            if (loggedinUser != null)
            {
                Console.WriteLine($"You have logged in as {User.Email}");

                List<Claim> claims = new List<Claim>();
                claims.Add(new Claim(ClaimTypes.Name, loggedinUser.Email));
				claims.Add(new Claim("id", loggedinUser.Id.ToString()));

				var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                HttpContext.SignInAsync(new ClaimsPrincipal(claimsIdentity));
                return new RedirectToPageResult("/ReviewTrips");

            } else
            {
                Console.WriteLine("Unsuccesful log in");
				return new RedirectToPageResult("/LogIn");
			}
        }
    }
}
