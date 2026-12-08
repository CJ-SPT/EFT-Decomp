// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using RenderStackStructure.Core;

namespace RenderStackStructure.WettingStructure;

[Token(Token = "0x20000D5")]
public interface IWetting : IFeature
{
    [Token(Token = "0x17000293")]
    VolumeValue<WettingSettings> VolumeValue
    {
        [Token(Token = "0x60005D8")]
        get;
    }

    [Token(Token = "0x17000294")]
    bool WetOffMaskUsed
    {
        [Token(Token = "0x60005D9")]
        get;
        [Token(Token = "0x60005DA")]
        set;
    }
}
