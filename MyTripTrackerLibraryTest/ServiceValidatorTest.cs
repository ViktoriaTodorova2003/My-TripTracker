using MyTripTrackerLibrary.Service;

namespace MyTripTrackerLibraryTest
{
	[TestClass]
	public class ServiceValidatorTest
	{
		[TestMethod]
		public void TestValidatePassword()
		{
			// Arrange
			string password = "12345";
			ServiceValidator serviceValidator = new ServiceValidator();

			// Act
			var result = serviceValidator.ValidatePassword(password);

			// Assert
			Assert.AreEqual(result, true);
		}

		[TestMethod]
		public void PasswordSpecialSymbols()
		{
			// Arrange
			string password = "1a@3F?";
			ServiceValidator serviceValidator = new ServiceValidator();

			// Act
			var result = serviceValidator.ValidatePassword(password);

			// Assert
			Assert.AreEqual(result, true);
		}

		[TestMethod]
		[ExpectedException(typeof(InvalidDataException))]
		public void TestIncorrectPassword()
		{
			// Arrange
			string password = "1234";
			ServiceValidator serviceValidator = new ServiceValidator();

			// Act
			var result = serviceValidator.ValidatePassword(password);
		}
	}
}