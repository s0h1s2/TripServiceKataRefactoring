using TripServiceKata.Trip;
using TripServiceKata.User;

namespace TripServiceKata.Tests;

public class FakeUserSession: IUserSession
{
    private readonly User.User _user;

    public FakeUserSession(User.User? user)
    {
        _user = user;
    }
    public IUserSession GetInstance()
    {
        return new FakeUserSession(_user);
    }

    public bool IsUserLoggedIn(User.User user)
    {
        return false;
    }

    public User.User GetLoggedUser()
    {
        return _user;
    }
}