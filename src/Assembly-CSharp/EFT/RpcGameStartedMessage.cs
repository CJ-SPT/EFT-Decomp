// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT;

[Token(Token = "0x20016EE")]
public sealed class RpcGameStartedMessage : ISerializableMessage
{
    [Token(Token = "0x400890A")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private float PastTime__BackingField;

    [Token(Token = "0x400890B")]
    [FieldOffset(Offset = "0x14")]
    [CompilerGenerated]
    private int SessionSeconds__BackingField;

    [Token(Token = "0x17001646")]
    public float PastTime
    {
        [Token(Token = "0x600956E")]
        [Address(RVA = "0x7262B0", Offset = "0x724CB0", VA = "0x1807262B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600956E nativeRVA=0x7262B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PastTime__BackingField;
        }
        [Token(Token = "0x600956F")]
        [Address(RVA = "0x7262C0", Offset = "0x724CC0", VA = "0x1807262C0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600956F nativeRVA=0x7262C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PastTime__BackingField = value;
        }
    }

    [Token(Token = "0x17001647")]
    public int SessionSeconds
    {
        [Token(Token = "0x6009570")]
        [Address(RVA = "0x871A20", Offset = "0x870420", VA = "0x180871A20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009570 nativeRVA=0x871A20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SessionSeconds__BackingField;
        }
        [Token(Token = "0x6009571")]
        [Address(RVA = "0x871A30", Offset = "0x870430", VA = "0x180871A30")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06009571 nativeRVA=0x871A30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SessionSeconds__BackingField = value;
        }
    }

    [Token(Token = "0x6009572")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public RpcGameStartedMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009572 token=0x6009572 RVA=0x6C2000");
    }

    [Token(Token = "0x6009573")]
    [Address(RVA = "0x1B58DD0", Offset = "0x1B577D0", VA = "0x181B58DD0")]
    public RpcGameStartedMessage(float pastTime, int sessionSeconds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009573 token=0x6009573 RVA=0x1B58DD0");
    }

    [Token(Token = "0x6009574")]
    [Address(RVA = "0xF14460", Offset = "0xF12E60", VA = "0x180F14460", Slot = "4")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009574 token=0x6009574 RVA=0xF14460");
    }

    [Token(Token = "0x6009575")]
    [Address(RVA = "0xF14540", Offset = "0xF12F40", VA = "0x180F14540", Slot = "5")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009575 token=0x6009575 RVA=0xF14540");
    }
}
