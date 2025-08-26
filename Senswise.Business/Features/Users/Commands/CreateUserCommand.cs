using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Senswise.Business.DTOs;
using Senswise.Domain.Entities;
using Senswise.Infrastructure.Data;

namespace Senswise.Business.Features.Users.Commands;

public record CreateUserCommand(CreateUserDto UserDto) : IRequest<UserDto>;

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, UserDto>
{
  private readonly SenswiseDbContext _context;
  private readonly IMapper _mapper;

  public CreateUserCommandHandler(SenswiseDbContext context, IMapper mapper)
  {
    _context = context;
    _mapper = mapper;
  }

  public async Task<UserDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
  {
    var user = _mapper.Map<User>(request.UserDto);

    _context.Users.Add(user);
    await _context.SaveChangesAsync(cancellationToken);

    return _mapper.Map<UserDto>(user);
  }
}
