using System.Collections.Generic;
using TripServiceKata.Exception;
using TripServiceKata.User;

namespace TripServiceKata.Trip
{
    public class TripService
    {
        private readonly IUserSession _userSession;
        private readonly ITripRepository _tripRepository;

        public TripService(IUserSession userSession, ITripRepository tripRepository)
        {
            _userSession = userSession;
            _tripRepository = tripRepository;
        }

        public List<Trip> GetTripsByUser(User.User user)
        {
            var loggedUser = _userSession.GetInstance().GetLoggedUser();
            if (loggedUser == null) throw new UserNotLoggedInException();
            var trips = new List<Trip>();
            if (user.IsFriendWith(loggedUser))
            {
                trips = _tripRepository.FindTripsByUser(user);
            }
            return trips;
        }
    }
}