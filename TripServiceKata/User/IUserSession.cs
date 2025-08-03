using System;
using System.IO.Pipes;
using TripServiceKata.User;

namespace TripServiceKata.Trip;

public interface IUserSession
{
    public IUserSession GetInstance();

    public bool IsUserLoggedIn(User.User user);

    public User.User GetLoggedUser();

}