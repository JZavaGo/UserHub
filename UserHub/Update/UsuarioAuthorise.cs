using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace UserHub.Update;

public class UsuarioAuthorise
{
    public record UpdateUserProfileRequest(
        string DisplayName,
        string Username,
        string PhoneNumber,
        DateTime? BirthDate,
        string Country,
        string Bio
    );

    public record UpdateUserProfileCommand(
        Guid UserId,
        string DisplayName,
        string Username,
        string PhoneNumber,
        DateTime? BirthDate,
        string Country,
        string Bio
    );

    public class UpdateUserProfileHandler
    {
        
        private readonly UserHub _context;

        public UpdateUserProfileHandler(UserHub context)
        {
            _context = context;
        }

        public async Task<bool> HandleAsync(UpdateUserProfileCommand command, CancellationToken cancellationToken)
        {
            var user = await _context.Set<Username>().FindAsync(new object[] { command.UserId }, cancellationToken);

            if (user == null) return false;

            
            user.DisplayName = command.DisplayName;
            user.Username = command.Username;
            user.PhoneNumber = command.PhoneNumber;
            user.BirthDate = command.BirthDate;
            user.Country = command.Country;
            user.Bio = command.Bio;

            

            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
    }

/
    public static class UpdateUserProfileEndpoint
    {
        public static void MapUpdateUserProfileEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapPut("/api/User", [Authorize] async (
                    UpdateUserProfileRequest request,
                    ClaimsPrincipal userClaims,
                    UpdateUserProfileHandler handler,
                    CancellationToken cancellationToken) =>
                {
                    
                    var userIdClaim = userClaims.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                    if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
                        return Results.Unauthorized();

                    
                    var command = new UpdateUserProfileCommand(
                        userId,
                        request.DisplayName,
                        request.Username,
                        request.PhoneNumber,
                        request.BirthDate,
                        request.Country,
                        request.Bio
                    );

                   
                    var updated = await handler.HandleAsync(command, cancellationToken);

                    return updated ? Results.NoContent() : Results.NotFound();
                })
                .WithName("UpdateUserProfile")
                .WithTags("Users");
        }
    }