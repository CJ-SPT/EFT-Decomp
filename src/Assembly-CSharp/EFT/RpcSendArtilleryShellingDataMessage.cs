// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT;

[Token(Token = "0x2001701")]
public sealed class RpcSendArtilleryShellingDataMessage : ISerializableMessage
{
    [Token(Token = "0x400892B")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private int ShellingFinished__BackingField;

    [Token(Token = "0x400892C")]
    [FieldOffset(Offset = "0x14")]
    [CompilerGenerated]
    private int TimeToNextShelling__BackingField;

    [Token(Token = "0x17001665")]
    public int ShellingFinished
    {
        [Token(Token = "0x60095F5")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060095F5 nativeRVA=0x804E20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ShellingFinished__BackingField;
        }
        [Token(Token = "0x60095F6")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060095F6 nativeRVA=0x6C2010.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ShellingFinished__BackingField = value;
        }
    }

    [Token(Token = "0x17001666")]
    public int TimeToNextShelling
    {
        [Token(Token = "0x60095F7")]
        [Address(RVA = "0x871A20", Offset = "0x870420", VA = "0x180871A20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060095F7 nativeRVA=0x871A20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TimeToNextShelling__BackingField;
        }
        [Token(Token = "0x60095F8")]
        [Address(RVA = "0x871A30", Offset = "0x870430", VA = "0x180871A30")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060095F8 nativeRVA=0x871A30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.TimeToNextShelling__BackingField = value;
        }
    }

    [Token(Token = "0x60095F9")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public RpcSendArtilleryShellingDataMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095F9 token=0x60095F9 RVA=0x6C2000");
    }

    [Token(Token = "0x60095FA")]
    [Address(RVA = "0xCE50F0", Offset = "0xCE3AF0", VA = "0x180CE50F0")]
    public RpcSendArtilleryShellingDataMessage(int shellingFinished, int timeToNextShelling)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095FA token=0x60095FA RVA=0xCE50F0");
    }

    [Token(Token = "0x60095FB")]
    [Address(RVA = "0xF39E40", Offset = "0xF38840", VA = "0x180F39E40", Slot = "4")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095FB token=0x60095FB RVA=0xF39E40");
    }

    [Token(Token = "0x60095FC")]
    [Address(RVA = "0xF39F20", Offset = "0xF38920", VA = "0x180F39F20", Slot = "5")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095FC token=0x60095FC RVA=0xF39F20");
    }
}
