using BuildingBlocks.Exceptions;

namespace Application.Authentication.Exceptions
{
    public class IdentityBadRequestException(string message) : BadRequestException(message)
    {
    }
}
