// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029F2")]
public sealed class SpectatorScopeZoomStatusCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x20029F3")]
    public enum EChangeType
    {
        [Token(Token = "0x400E7FB")]
        Discrete,

        [Token(Token = "0x400E7FC")]
        Smooth,
    }

    [Token(Token = "0x400E7F3")]
    [FieldOffset(Offset = "0x10")]
    public string SightId;

    [Token(Token = "0x400E7F4")]
    [FieldOffset(Offset = "0x18")]
    public EChangeType ChangeType;

    [Token(Token = "0x400E7F5")]
    [FieldOffset(Offset = "0x1C")]
    public int ScopeMode;

    [Token(Token = "0x400E7F6")]
    [FieldOffset(Offset = "0x20")]
    public int ScopeIndexInsideSight;

    [Token(Token = "0x400E7F7")]
    [FieldOffset(Offset = "0x24")]
    public int ScopeCalibrationIndex;

    [Token(Token = "0x400E7F8")]
    [FieldOffset(Offset = "0x28")]
    public float ScopeZoomValue;

    [Token(Token = "0x400E7F9")]
    [FieldOffset(Offset = "0x2C")]
    public float InterpolationDuration;

    [Token(Token = "0x170027AF")]
    public CommandMessageType Type
    {
        [Token(Token = "0x60105B4")]
        [Address(RVA = "0xF16100", Offset = "0xF14B00", VA = "0x180F16100", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105B4 token=0x60105B4 RVA=0xF16100"); }
    }

    [Token(Token = "0x60105B5")]
    [Address(RVA = "0xF16110", Offset = "0xF14B10", VA = "0x180F16110")]
    public static SpectatorScopeZoomStatusCommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105B5 token=0x60105B5 RVA=0xF16110");
    }

    [Token(Token = "0x60105B6")]
    [Address(RVA = "0xF16150", Offset = "0xF14B50", VA = "0x180F16150", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105B6 token=0x60105B6 RVA=0xF16150");
    }

    [Token(Token = "0x60105B7")]
    [Address(RVA = "0xF16220", Offset = "0xF14C20", VA = "0x180F16220", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105B7 token=0x60105B7 RVA=0xF16220");
    }

    [Token(Token = "0x60105B8")]
    [Address(RVA = "0xF16420", Offset = "0xF14E20", VA = "0x180F16420", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105B8 token=0x60105B8 RVA=0xF16420");
    }

    [Token(Token = "0x60105B9")]
    [Address(RVA = "0xF165E0", Offset = "0xF14FE0", VA = "0x180F165E0", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105B9 token=0x60105B9 RVA=0xF165E0");
    }

    [Token(Token = "0x60105BA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SpectatorScopeZoomStatusCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105BA token=0x60105BA RVA=0x6C2000");
    }
}
