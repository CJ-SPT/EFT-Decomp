// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT;

[Token(Token = "0x20016EB")]
public sealed class RpcGameMatchingMessage : ISerializableMessage
{
    [Token(Token = "0x4008902")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private ushort PlayersReady__BackingField;

    [Token(Token = "0x4008903")]
    [FieldOffset(Offset = "0x12")]
    [CompilerGenerated]
    private ushort PlayersToWait__BackingField;

    [Token(Token = "0x4008904")]
    [FieldOffset(Offset = "0x14")]
    [CompilerGenerated]
    private ushort SecondsLeftToStart__BackingField;

    [Token(Token = "0x4008905")]
    [FieldOffset(Offset = "0x16")]
    [CompilerGenerated]
    private ushort MaxWaitSeconds__BackingField;

    [Token(Token = "0x1700163E")]
    public ushort PlayersReady
    {
        [Token(Token = "0x6009552")]
        [Address(RVA = "0x760300", Offset = "0x75ED00", VA = "0x180760300")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009552 nativeRVA=0x760300.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayersReady__BackingField;
        }
        [Token(Token = "0x6009553")]
        [Address(RVA = "0x760310", Offset = "0x75ED10", VA = "0x180760310")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009553 token=0x6009553 RVA=0x760310"); }
    }

    [Token(Token = "0x1700163F")]
    public ushort PlayersToWait
    {
        [Token(Token = "0x6009554")]
        [Address(RVA = "0x24F5C40", Offset = "0x24F4640", VA = "0x1824F5C40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009554 nativeRVA=0x24F5C40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayersToWait__BackingField;
        }
        [Token(Token = "0x6009555")]
        [Address(RVA = "0x24F5C50", Offset = "0x24F4650", VA = "0x1824F5C50")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009555 token=0x6009555 RVA=0x24F5C50"); }
    }

    [Token(Token = "0x17001640")]
    public ushort SecondsLeftToStart
    {
        [Token(Token = "0x6009556")]
        [Address(RVA = "0x10613A0", Offset = "0x105FDA0", VA = "0x1810613A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009556 nativeRVA=0x10613A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SecondsLeftToStart__BackingField;
        }
        [Token(Token = "0x6009557")]
        [Address(RVA = "0x24F5C60", Offset = "0x24F4660", VA = "0x1824F5C60")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009557 token=0x6009557 RVA=0x24F5C60"); }
    }

    [Token(Token = "0x17001641")]
    public ushort MaxWaitSeconds
    {
        [Token(Token = "0x6009558")]
        [Address(RVA = "0x24F5C70", Offset = "0x24F4670", VA = "0x1824F5C70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009558 nativeRVA=0x24F5C70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxWaitSeconds__BackingField;
        }
        [Token(Token = "0x6009559")]
        [Address(RVA = "0x24F5C80", Offset = "0x24F4680", VA = "0x1824F5C80")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009559 token=0x6009559 RVA=0x24F5C80"); }
    }

    [Token(Token = "0x600955A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public RpcGameMatchingMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600955A token=0x600955A RVA=0x6C2000");
    }

    [Token(Token = "0x600955B")]
    [Address(RVA = "0x24F5C90", Offset = "0x24F4690", VA = "0x1824F5C90")]
    public RpcGameMatchingMessage(ushort playersReady, ushort playersToWait, ushort secondsLeftToStart, ushort maxWaitSeconds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600955B token=0x600955B RVA=0x24F5C90");
    }

    [Token(Token = "0x600955C")]
    [Address(RVA = "0x24F5CB0", Offset = "0x24F46B0", VA = "0x1824F5CB0", Slot = "4")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600955C token=0x600955C RVA=0x24F5CB0");
    }

    [Token(Token = "0x600955D")]
    [Address(RVA = "0x24F5E40", Offset = "0x24F4840", VA = "0x1824F5E40", Slot = "5")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600955D token=0x600955D RVA=0x24F5E40");
    }
}
