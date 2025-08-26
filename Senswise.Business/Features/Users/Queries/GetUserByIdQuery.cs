using AutoMapper;
using MediatR;
using Senswise.Business.DTOs;
using Senswise.Infrastructure.Data;

namespace Senswise.Business.Features.Users.Queries;

public record GetUserByIdQuery(int Id) : IRequest<UserDto?>;

public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, UserDto?>
{
  private readonly SenswiseDbContext _context;
  private readonly IMapper _mapper;

  public GetUserByIdQueryHandler(SenswiseDbContext context, IMapper mapper)
  {
    _context = context;
    _mapper = mapper;
  }

  public async Task<UserDto?> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
  {
    var user = await _context.Users.FindAsync(request.Id);

    if (user == null)
      return null;

    return _mapper.Map<UserDto>(user);
  }
}
