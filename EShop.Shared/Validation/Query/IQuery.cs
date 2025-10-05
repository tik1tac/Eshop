using MediatR;

namespace EShop.Shared.Validation.Query;

public interface IQuery<out TResponse> : IRequest<TResponse>
{
}
