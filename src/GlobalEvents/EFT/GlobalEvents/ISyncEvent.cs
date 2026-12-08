using BitPacking;

namespace EFT.GlobalEvents;

public interface ISyncEvent : IEvent
{
    void Serialize(ref IBitWriterStream writerStream);
    void Deserialize(ref IBitReaderStream readerStream);
}
