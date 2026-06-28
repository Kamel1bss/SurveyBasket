namespace SurveyBasket.Api.Errors;

public static class UserErrors
{
    public static Error UserNotFound => new("USER.NotFound", "The specified user was not found.");
    public static Error InvalidCredentials => new("USER.InvalidCredentials", "The provided credentials are invalid.");
    public static Error EmailAlreadyInUse => new("USER.EmailAlreadyInUse", "The email address is already in use.");

}
