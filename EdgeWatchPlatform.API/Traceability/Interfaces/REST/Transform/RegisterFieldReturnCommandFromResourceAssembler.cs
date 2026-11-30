using EdgeWatchPlatform.API.Traceability.Domain.Model.Commands;
using EdgeWatchPlatform.API.Traceability.Interfaces.REST.Resources;

namespace EdgeWatchPlatform.API.Traceability.Interfaces.REST.Transform;

public static class RegisterFieldReturnCommandFromResourceAssembler
{
    public static RegisterFieldReturnCommand ToCommandFromResource(int componentId, int userId, int organizationId, RegisterFieldReturnResource resource) =>
        new(componentId, userId, organizationId, resource.HourmeterAtReturn, resource.ReturnedAt, resource.Reason);
}
