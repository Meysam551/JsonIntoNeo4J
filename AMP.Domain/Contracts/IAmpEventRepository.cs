
using AMP.Domain.Entities;

namespace AMP.Domain.Contracts;

public interface IAmpEventRepository
{
    Task CreateEventAsync(AMPEvent model);
}