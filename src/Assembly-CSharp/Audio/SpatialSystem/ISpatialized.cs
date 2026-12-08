// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace Audio.SpatialSystem;

[Token(Token = "0x2001185")]
public interface ISpatialized
{
    [Token(Token = "0x1700118F")]
    bool EnableSpatialization
    {
        [Token(Token = "0x60073C4")]
        get;
        [Token(Token = "0x60073C5")]
        set;
    }

    [Token(Token = "0x17001190")]
    float HrtfIntensity
    {
        [Token(Token = "0x60073C6")]
        get;
        [Token(Token = "0x60073C7")]
        set;
    }

    [Token(Token = "0x17001191")]
    float DirectivityIntensity
    {
        [Token(Token = "0x60073C8")]
        get;
        [Token(Token = "0x60073C9")]
        set;
    }
}
