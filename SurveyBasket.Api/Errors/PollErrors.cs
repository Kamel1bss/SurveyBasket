namespace SurveyBasket.Api.Errors;

public static class PollErrors
{
    public static Error PollNotFound => new("POLL.NotFound", "The specified poll was not found.");
    public static Error InvalidPollData => new("POLL.InvalidData", "The provided poll data is invalid.");
    public static Error UnauthorizedAccess => new("POLL.UnauthorizedAccess", "You do not have permission to access this poll.");
}
