using Common.Application;
using MediatR;
using UserModule.Core.Commands.Roles.Create;
using UserModule.Core.Commands.Roles.Delete;
using UserModule.Core.Commands.Roles.Edit;
using UserModule.Data.Entities.Roles;

namespace UserModule.Core.Services;

public interface IRoleFacade
{
    Task<OperationResult> Create(CreateRoleCommand command);
    Task<OperationResult> Edit(EditRoleCommand command);
    Task<OperationResult> Delete(Guid id);
}

class RoleFacade : IRoleFacade
{
    private readonly IMediator _mediator;

    public RoleFacade(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<OperationResult> Create(CreateRoleCommand command)
    {
        return await _mediator.Send(command);
    }

    public async Task<OperationResult> Edit(EditRoleCommand command)
    {
        return await _mediator.Send(command);

    }

    public async Task<OperationResult> Delete(Guid id)
    {
        return await _mediator.Send(new DeleteRoleCommand(id));

    }

  
}