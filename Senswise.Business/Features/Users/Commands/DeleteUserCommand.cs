using MediatR;
using Senswise.Infrastructure.Data;

namespace Senswise.Business.Features.Users.Commands;

public record DeleteUserCommand(int Id) : IRequest<bool>;

public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, bool>
{
  private readonly SenswiseDbContext _context;

  public DeleteUserCommandHandler(SenswiseDbContext context)
  {
    _context = context;
  }

  public async Task<bool> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
  {
    var user = await _context.Users.FindAsync(request.Id);

    if (user == null)
      return false;

    _context.Users.Remove(user);
    await _context.SaveChangesAsync(cancellationToken);

    return true;
  }
}
