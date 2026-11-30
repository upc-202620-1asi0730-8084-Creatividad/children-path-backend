using ChildrenPath.Platform.Routes.Domain.Model.Aggregate;
using ChildrenPath.Platform.Routes.Domain.Model.Commands;
using ChildrenPath.Platform.Shared.Domain;

namespace ChildrenPath.Platform.Routes.Application.CommandServices;

public interface IRouteCommandService
{
    Task<Result<SchoolRoute>> Handle(CreateRouteCommand command, CancellationToken ct);
    Task<Result<SchoolRoute>> Handle(UpdateRouteCommand command, CancellationToken ct);
    Task<Result<bool>> Handle(DeleteRouteCommand command, CancellationToken ct);
}