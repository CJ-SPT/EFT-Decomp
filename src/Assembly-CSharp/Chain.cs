// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

[Serializable]
[Token(Token = "0x200098D")]
public class Chain
{
    [Token(Token = "0x200098E")]
    public enum ESpeaker
    {
        [Token(Token = "0x400380E")]
        Self,

        [Token(Token = "0x400380F")]
        Group,

        [Token(Token = "0x4003810")]
        Other,
    }

    [Token(Token = "0x400380A")]
    [FieldOffset(Offset = "0x10")]
    public EPhraseTrigger Event;

    [Token(Token = "0x400380B")]
    [FieldOffset(Offset = "0x14")]
    public int Probability;

    [Token(Token = "0x400380C")]
    [FieldOffset(Offset = "0x18")]
    public ESpeaker Who;

    [Token(Token = "0x6004515")]
    [Address(RVA = "0x1D944F0", Offset = "0x1D92EF0", VA = "0x181D944F0")]
    public Chain()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004515 token=0x6004515 RVA=0x1D944F0");
    }
}
