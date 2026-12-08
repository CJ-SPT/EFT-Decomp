// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029E1")]
public class ScopeModeToggleCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E7AE")]
    [FieldOffset(Offset = "0x10")]
    public string ID;

    [Token(Token = "0x400E7AF")]
    [FieldOffset(Offset = "0x18")]
    public bool SetSilently;

    [Token(Token = "0x400E7B0")]
    [FieldOffset(Offset = "0x1C")]
    public int ScopeMode;

    [Token(Token = "0x400E7B1")]
    [FieldOffset(Offset = "0x20")]
    public int ScopeIndexInsideSight;

    [Token(Token = "0x400E7B2")]
    [FieldOffset(Offset = "0x24")]
    public int ScopeCalibrationIndex;

    [Token(Token = "0x1700279D")]
    public CommandMessageType Type
    {
        [Token(Token = "0x6010548")]
        [Address(RVA = "0xF11920", Offset = "0xF10320", VA = "0x180F11920", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010548 token=0x6010548 RVA=0xF11920"); }
    }

    [Token(Token = "0x6010547")]
    [Address(RVA = "0xF118E0", Offset = "0xF102E0", VA = "0x180F118E0")]
    public static ScopeModeToggleCommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010547 token=0x6010547 RVA=0xF118E0");
    }

    [Token(Token = "0x6010549")]
    [Address(RVA = "0xF11930", Offset = "0xF10330", VA = "0x180F11930", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010549 token=0x6010549 RVA=0xF11930");
    }

    [Token(Token = "0x601054A")]
    [Address(RVA = "0xF11AC0", Offset = "0xF104C0", VA = "0x180F11AC0", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601054A token=0x601054A RVA=0xF11AC0");
    }

    [Token(Token = "0x601054B")]
    [Address(RVA = "0xF11C10", Offset = "0xF10610", VA = "0x180F11C10", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601054B token=0x601054B RVA=0xF11C10");
    }

    [Token(Token = "0x601054C")]
    [Address(RVA = "0xF11CD0", Offset = "0xF106D0", VA = "0x180F11CD0", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601054C token=0x601054C RVA=0xF11CD0");
    }

    [Token(Token = "0x601054D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ScopeModeToggleCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601054D token=0x601054D RVA=0x6C2000");
    }
}
