using DatabaseLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using DatabaseLibrary.Storage;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;


using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MyTripTrackerLibrary.Model;
using MyTripTrackerLibrary.Service;
using System.Collections.Generic;

namespace MyTripTrackerLibraryTest
{
	[TestClass]
	public class TripManagerTests
	{
		[TestMethod]
		public void AddTrip_ShouldAddTripToDatabase()
		{
			// Arrange
			string userId = "123";
			Trip trip = new Trip
			{
				Destination = "New York",
				Hotel = "Hotel XYZ",
				Rating = 5,
				Timestamp = "202305221035249869"
			};

			var tripRepositoryMock = new Mock<TripRepository>();
			var databaseManagerMock = new Mock<IStorageManager>();
			databaseManagerMock.Setup(dm => dm.GetTripRepository()).Returns(tripRepositoryMock.Object);

			var landmarkManagerMock = new Mock<LandmarkManager>();
			var tripProcessorMock = new Mock<TripProcessor>();

			var tripManager = new TripManager(databaseManagerMock.Object, landmarkManagerMock.Object, tripProcessorMock.Object);

			// Act
			var result = tripManager.AddTrip(userId, trip);

			// Assert
			tripRepositoryMock.Verify(tr => tr.Create(It.IsAny<Dictionary<string, string>>()), Times.Once);
			databaseManagerMock.Verify(dm => dm.GetTripRepository(), Times.Once);
			Assert.AreEqual(trip, result);
		}

		[TestMethod]
		public void DeleteTrip_ShouldDeleteTripFromDatabase()
		{
			// Arrange
			int tripId = 1;

			var tripRepositoryMock = new Mock<TripRepository>();
			var databaseManagerMock = new Mock<IStorageManager>();
			databaseManagerMock.Setup(dm => dm.GetTripRepository()).Returns(tripRepositoryMock.Object);

			var landmarkManagerMock = new Mock<LandmarkManager>();
			var tripProcessorMock = new Mock<TripProcessor>();

			var tripManager = new TripManager(databaseManagerMock.Object, landmarkManagerMock.Object, tripProcessorMock.Object);

			// Act
			tripManager.DeleteTrip(tripId);

			// Assert
			tripRepositoryMock.Verify(tr => tr.Delete(tripId), Times.Once);
		}
	}
}
