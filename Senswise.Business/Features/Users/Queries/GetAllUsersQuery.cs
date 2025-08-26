using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Senswise.Business.DTOs;
using Senswise.Infrastructure.Data;

namespace Senswise.Business.Features.Users.Queries;

public record GetAllUsersQuery() : IRequest<List<UserDto>>;

public class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, List<UserDto>>
{
  private readonly SenswiseDbContext _context;
  private readonly IMapper _mapper;

  public GetAllUsersQueryHandler(SenswiseDbContext context, IMapper mapper)
  {
    _context = context;
    _mapper = mapper;
  }

  public async Task<List<UserDto>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
  {
    var users = await _context.Users.ToListAsync(cancellationToken);
    return _mapper.Map<List<UserDto>>(users);
  }
}
