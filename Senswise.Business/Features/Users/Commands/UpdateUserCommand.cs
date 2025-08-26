using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Senswise.Business.DTOs;
using Senswise.Infrastructure.Data;

namespace Senswise.Business.Features.Users.Commands;

public record UpdateUserCommand(int Id, UpdateUserDto UserDto) : IRequest<UserDto>;

public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, UserDto>
{
  private readonly SenswiseDbContext _context;
  private readonly IMapper _mapper;

  public UpdateUserCommandHandler(SenswiseDbContext context, IMapper mapper)
  {
    _context = context;
    _mapper = mapper;
  }

  public async Task<UserDto> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
  {
    var user = await _context.Users.FindAsync(request.Id);

    if (user == null)
      throw new ArgumentException($"User with id {request.Id} not found");

    _mapper.Map(request.UserDto, user);
    user.UpdatedAt = DateTime.UtcNow;

    await _context.SaveChangesAsync(cancellationToken);

    return _mapper.Map<UserDto>(user);
  }
}
