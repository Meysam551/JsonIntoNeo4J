
using AMP.Domain.Contracts;
using AMP.Domain.Entities;
using Neo4j.Driver;

namespace AMP.Intrustructure;

public class AmpEventRepository : IAmpEventRepository
{
    private readonly IDriver _driver;
    private readonly string _databaseName = "AmpEventDB";

    public AmpEventRepository(IDriver driver)
    {
        this._driver = driver;
    }

    public async Task CreateEventAsync(AMPEvent model)
    {
        var query = @"
                MERGE (c:Client {id: $clientId})
                MERGE (f:Connection {chainId: $fromChainId})
                MERGE (t:Process {chainId: $toChainId})
                MERGE (c)-[:TRIGGERED {event: $event, trigger: $trigger}]->(f)
                MERGE (f)-[:CONNECTS_TO]->(t);
            ";

        var parameters = new
        {
            clientId = model.ClientId,
            @event = model.Event,
            trigger = model.Trigger,
            fromChainId = model.FromChainId,
            toChainId = model.ToChainId
        };

        await using var session = _driver.AsyncSession(o => o.WithDatabase(_databaseName));
        await session.ExecuteWriteAsync(tx => tx.RunAsync(query, parameters));
    }
}
