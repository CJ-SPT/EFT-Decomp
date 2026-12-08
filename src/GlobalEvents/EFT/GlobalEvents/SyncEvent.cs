using System.Reflection;
using BitPacking;

namespace EFT.GlobalEvents;

[Obfuscation(Exclude = true)]
public abstract class SyncEvent : BaseEvent, ISyncEvent, IEvent
{
    public abstract void Serialize(ref IBitWriterStream writerStream);
    public abstract void Deserialize(ref IBitReaderStream readerStream);

    protected SyncEvent() { }
}
