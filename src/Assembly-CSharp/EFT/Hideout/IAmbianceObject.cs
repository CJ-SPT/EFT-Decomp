// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Threading.Tasks;
using Il2CppDummyDll;

namespace EFT.Hideout;

[Token(Token = "0x20024A5")]
public interface IAmbianceObject
{
    [Token(Token = "0x1700215F")]
    EAreaType AreaType
    {
        [Token(Token = "0x600E6ED")]
        get;
    }

    [Token(Token = "0x600E6EE")]
    void Init(AreaTemplate areaTemplate);

    [Token(Token = "0x600E6EF")]
    Task<bool> PerformInteraction(ELightStatus status);
}
