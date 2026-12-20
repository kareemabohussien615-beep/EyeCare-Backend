namespace EyeCare.Api.Services.Activity;

public interface IActivityLogService
{
    /// <summary>
    /// Records what a user did. Call it after the change is saved. It never throws:
    /// a logging failure must not break the request.
    /// </summary>
    /// <param name="userId">Who did it (for admin decisions, the admin).</param>
    /// <param name="action">One of <see cref="Common.Constants.ActivityActions"/>.</param>
    Task LogAsync(int userId, string action);
}
