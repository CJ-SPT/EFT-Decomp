// Original NewAssembly declaration; native contract: evidence/data-provider-native.json.

using BitPacking;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.DataProviding;

[Token(Token = "0x2000008")]
public interface ISyncDataContainer : IDataContainer
{
    [Token(Token = "0x17000005")]
    [JsonIgnore]
    bool IsUpdated
    {
        [Token(Token = "0x600001C")]
        get;
        [Token(Token = "0x600001D")]
        set;
    }

    [Token(Token = "0x600001E")]
    void Serialize(ref IBitWriterStream writerStream, bool isFullUpdate = false);

    [Token(Token = "0x600001F")]
    void Deserialize(ref IBitReaderStream readerStream, int sourcePlayerRaideId);
}
