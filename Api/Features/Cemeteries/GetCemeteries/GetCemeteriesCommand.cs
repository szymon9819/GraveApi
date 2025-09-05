using MediatR;

namespace Api.Features.Cemeteries.GetCemeteries;

public class GetCemeteriesCommand: IRequest<List<CemeteryDetailsWithGraveAmountDto>>
{
}
