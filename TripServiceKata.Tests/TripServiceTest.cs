using System.Collections.Generic;
using Moq;
using TripServiceKata.Exception;
using TripServiceKata.Tests;
using TripServiceKata.Trip;
using TripServiceKata.User;
using Xunit;

public class TripServiceTests
{
    [Fact]
    public void GetTripsByUser_ShouldThrow_WhenUserNotLoggedIn()
    {
        // Arrange
        var tripRepositoryMock = new Mock<ITripRepository>();
        var tripService = new TripService(new FakeUserSession(null), tripRepositoryMock.Object);
        var targetUser = new User();

        // Act & Assert
        Assert.Throws<UserNotLoggedInException>(() => tripService.GetTripsByUser(targetUser));
    }

    [Fact]
    public void GetTripsByUser_ShouldReturnTrips_WhenLoggedInUserIsFriend()
    {
        // Arrange
        var loggedInUser = new User();
        var targetUser = new User();
        targetUser.AddFriend(loggedInUser);
        var trip = new Trip();
        targetUser.AddTrip(trip);

        var tripRepositoryMock = new Mock<ITripRepository>();
        tripRepositoryMock.Setup(repo => repo.FindTripsByUser(targetUser))
                          .Returns(new List<Trip> { trip });

        var tripService = new TripService(new FakeUserSession(loggedInUser), tripRepositoryMock.Object);

        // Act
        var trips = tripService.GetTripsByUser(targetUser);

        // Assert
        Assert.NotEmpty(trips);
        Assert.Contains(trip, trips);
    }

    [Fact]
    public void GetTripsByUser_ShouldReturnEmpty_WhenLoggedInUserIsNotFriend()
    {
        // Arrange
        var loggedInUser = new User();
        var targetUser = new User();
        var trip = new Trip();
        targetUser.AddTrip(trip);

        var tripRepositoryMock = new Mock<ITripRepository>();
        tripRepositoryMock.Setup(repo => repo.FindTripsByUser(targetUser))
                          .Returns(new List<Trip> { trip });

        var tripService = new TripService(new FakeUserSession(loggedInUser), tripRepositoryMock.Object);

        // Act
        var trips = tripService.GetTripsByUser(targetUser);

        // Assert
        Assert.Empty(trips);
    }
}
