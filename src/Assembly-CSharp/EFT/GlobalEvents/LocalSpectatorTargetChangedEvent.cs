// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x20032BF")]
[Obfuscation(Exclude = true)]
public class LocalSpectatorTargetChangedEvent : BaseEvent
{
    [Token(Token = "0x40105E1")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private int TargetRaidId__BackingField;

    [Token(Token = "0x40105E2")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private int TargetPlayerId__BackingField;

    [Token(Token = "0x17003176")]
    public int TargetRaidId
    {
        [Token(Token = "0x60133C4")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060133C4 nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TargetRaidId__BackingField;
        }
        [Token(Token = "0x60133C5")]
        [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060133C5 nativeRVA=0x7D6760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.TargetRaidId__BackingField = value;
        }
    }

    [Token(Token = "0x17003177")]
    public int TargetPlayerId
    {
        [Token(Token = "0x60133C6")]
        [Address(RVA = "0x7DDD20", Offset = "0x7DC720", VA = "0x1807DDD20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060133C6 nativeRVA=0x7DDD20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TargetPlayerId__BackingField;
        }
        [Token(Token = "0x60133C7")]
        [Address(RVA = "0x7DDD30", Offset = "0x7DC730", VA = "0x1807DDD30")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060133C7 nativeRVA=0x7DDD30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.TargetPlayerId__BackingField = value;
        }
    }

    [Token(Token = "0x60133C8")]
    [Address(RVA = "0x9598B0", Offset = "0x9582B0", VA = "0x1809598B0")]
    public void Invoke(int targetRaidId, int targetPlayerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133C8 token=0x60133C8 RVA=0x9598B0");
    }

    [Token(Token = "0x60133C9")]
    [Address(RVA = "0x9599E0", Offset = "0x9583E0", VA = "0x1809599E0", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133C9 token=0x60133C9 RVA=0x9599E0");
    }

    [Token(Token = "0x60133CA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public LocalSpectatorTargetChangedEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133CA token=0x60133CA RVA=0x6C2000");
    }
}
