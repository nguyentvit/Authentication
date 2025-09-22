using BuildingBlocks.Exceptions;

namespace Application.UserAccess.Exceptions
{
    public class UserNotFoundException(Guid Id) : NotFoundException("UserId not found with id: ", Id)
    {
    }
}
