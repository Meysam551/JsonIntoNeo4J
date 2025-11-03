
using AMP.Domain.Contracts;
using AMP.Domain.Entities;
using MediatR;
using System.Text.Json;

namespace AMP.Application.Events;

public sealed record CreateEventCommand(string Json) : IRequest<bool>;

public sealed class CreateEventCommandHandler : IRequestHandler<CreateEventCommand, bool>
{
    private readonly IAmpEventRepository _ampEventRepository;

    public CreateEventCommandHandler(IAmpEventRepository ampEventRepository)
    {
        _ampEventRepository = ampEventRepository;
    }

    public async Task<bool> Handle(CreateEventCommand request, CancellationToken cancellationToken)
    {
        //تبدیل رشته به آرایه
        using var document = JsonDocument.Parse(request.Json);

        var root = document.RootElement;

        // بررسی اینکه آیا رشته بدرستی به آرایه تبدیل شده است
        if (root.ValueKind != JsonValueKind.Array)
            throw new InvalidOperationException("Input JSON must be an array of events.");

        // پیمایش آرایه
        foreach (var item in root.EnumerateArray())
        {
            var source = item.GetProperty("source");

            //ایجاد مدل
            var model = new AMPEvent(
                clientId: source.GetProperty("Client").GetProperty("ID").GetString(),
                @event: source.GetProperty("Event").GetString(),
                trigger: source.GetProperty("Trigger").GetString(),
                fromChainId: source.GetProperty("FromChainId").GetString(),
                toChainId: source.GetProperty("ToChainId").GetString()
            );

            // فراخوانی ریپازیتوری درج در دیتابیس
            await _ampEventRepository.CreateEventAsync(model);
        }

        return true;
    }
}
