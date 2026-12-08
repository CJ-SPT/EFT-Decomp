namespace EFT.GlobalEvents;

public interface ISyncFromClientEvent : ISyncEvent, IEvent
{
    int OriginPlayerRaidId { get; set; }
}
