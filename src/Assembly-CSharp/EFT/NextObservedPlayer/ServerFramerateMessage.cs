// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A54")]
public struct ServerFramerateMessage : ISerializableMessage
{
    [Token(Token = "0x400E945")]
    [FieldOffset(Offset = "0x0")]
    public float Framerate;

    [Token(Token = "0x400E946")]
    [FieldOffset(Offset = "0x4")]
    public float FixedFramerate;

    [Token(Token = "0x601082A")]
    [Address(RVA = "0x8AEBF0", Offset = "0x8AD5F0", VA = "0x1808AEBF0", Slot = "4")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601082A token=0x601082A RVA=0x8AEBF0");
    }

    [Token(Token = "0x601082B")]
    [Address(RVA = "0x8AECD0", Offset = "0x8AD6D0", VA = "0x1808AECD0", Slot = "5")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601082B token=0x601082B RVA=0x8AECD0");
    }
}
