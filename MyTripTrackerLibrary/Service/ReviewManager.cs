using DatabaseLibrary.Interfaces;
using DatabaseLibrary.Storage;
//using MyTripTrackerLibrary.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyTripTrackerLibrary.Service
{
	public class ReviewManager
	{
		/*IStorageManager databaseManager;

		public ReviewManager(IStorageManager databaseManager)
		{
			this.databaseManager = databaseManager;
		}

		public Review AddReview(string description, int rating, int tripId)
		{
			Review review = new Review(null, description, rating, tripId);
			ReviewRepository reviewRepository = databaseManager.GetReviewRepository();
			Dictionary<string, string> data = new Dictionary<string, string> {
				{"description", description },
				{"rating", rating.ToString() },
				{"tripId", tripId.ToString() }
			};
			reviewRepository.CreateReview(data);
			return review;
		}*/
	}
}
