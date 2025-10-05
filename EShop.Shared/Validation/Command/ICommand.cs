using MediatR;

namespace EShop.Shared.Validation.Command;

public interface ICommand<out TResponse> : IRequest<TResponse>
{
}
