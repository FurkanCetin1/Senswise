using MediatR;
using Microsoft.AspNetCore.Mvc;
using Senswise.Business.DTOs;
using Senswise.Business.Features.Users.Commands;
using Senswise.Business.Features.Users.Queries;
using Senswise.Business.Validators;

namespace Senswise.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
  private readonly IMediator _mediator;

  public UsersController(IMediator mediator)
  {
    _mediator = mediator;
  }

  [HttpGet]
  public async Task<ActionResult<List<UserDto>>> GetAllUsers()
  {
    var users = await _mediator.Send(new GetAllUsersQuery());
    return Ok(users);
  }

  [HttpGet("{id}")]
  public async Task<ActionResult<UserDto>> GetUserById(int id)
  {
    var user = await _mediator.Send(new GetUserByIdQuery(id));

    if (user == null)
      return NotFound($"User with id {id} not found");

    return Ok(user);
  }

  [HttpPost]
  public async Task<ActionResult<UserDto>> CreateUser([FromBody] CreateUserDto createUserDto)
  {
    var validator = new CreateUserDtoValidator();
    var validationResult = await validator.ValidateAsync(createUserDto);

    if (!validationResult.IsValid)
    {
      return BadRequest(validationResult.Errors.Select(e => e.ErrorMessage));
    }

    var user = await _mediator.Send(new CreateUserCommand(createUserDto));
    return CreatedAtAction(nameof(GetUserById), new { id = user.Id }, user);
  }

  [HttpPut("{id}")]
  public async Task<ActionResult<UserDto>> UpdateUser(int id, [FromBody] UpdateUserDto updateUserDto)
  {
    var validator = new UpdateUserDtoValidator();
    var validationResult = await validator.ValidateAsync(updateUserDto);

    if (!validationResult.IsValid)
    {
      return BadRequest(validationResult.Errors.Select(e => e.ErrorMessage));
    }

    try
    {
      var user = await _mediator.Send(new UpdateUserCommand(id, updateUserDto));
      return Ok(user);
    }
    catch (ArgumentException ex)
    {
      return NotFound(ex.Message);
    }
  }

  [HttpDelete("{id}")]
  public async Task<ActionResult> DeleteUser(int id)
  {
    var result = await _mediator.Send(new DeleteUserCommand(id));

    if (!result)
      return NotFound($"User with id {id} not found");

    return NoContent();
  }
}
