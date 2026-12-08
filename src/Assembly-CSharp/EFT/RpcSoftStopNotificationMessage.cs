// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT;

[Token(Token = "0x20016F6")]
public sealed class RpcSoftStopNotificationMessage : ISerializableMessage
{
    [Token(Token = "0x400891D")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private int SessionSeconds__BackingField;

    [Token(Token = "0x17001659")]
    public int SessionSeconds
    {
        [Token(Token = "0x60095B4")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060095B4 nativeRVA=0x804E20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SessionSeconds__BackingField;
        }
        [Token(Token = "0x60095B5")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060095B5 nativeRVA=0x6C2010.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SessionSeconds__BackingField = value;
        }
    }

    [Token(Token = "0x60095B6")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public RpcSoftStopNotificationMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095B6 token=0x60095B6 RVA=0x6C2000");
    }

    [Token(Token = "0x60095B7")]
    [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
    public RpcSoftStopNotificationMessage(int sessionSeconds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095B7 token=0x60095B7 RVA=0x6C2010");
    }

    [Token(Token = "0x60095B8")]
    [Address(RVA = "0x24F3CE0", Offset = "0x24F26E0", VA = "0x1824F3CE0", Slot = "4")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095B8 token=0x60095B8 RVA=0x24F3CE0");
    }

    [Token(Token = "0x60095B9")]
    [Address(RVA = "0x24F3C80", Offset = "0x24F2680", VA = "0x1824F3C80", Slot = "5")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095B9 token=0x60095B9 RVA=0x24F3C80");
    }
}
