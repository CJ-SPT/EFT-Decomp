// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using EFT.GlobalEvents;
using Il2CppDummyDll;

namespace EFT.GameTriggers;

[Token(Token = "0x2003383")]
[Obfuscation(Exclude = true)]
public class TriggerEvent : BaseEvent
{
    [Token(Token = "0x4010880")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private int TriggerId__BackingField;

    [Token(Token = "0x4010881")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private int OriginPlayerRaidId__BackingField;

    [Token(Token = "0x170032AB")]
    public int TriggerId
    {
        [Token(Token = "0x6013875")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013875 nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TriggerId__BackingField;
        }
        [Token(Token = "0x6013876")]
        [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06013876 nativeRVA=0x7D6760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.TriggerId__BackingField = value;
        }
    }

    [Token(Token = "0x170032AC")]
    public int OriginPlayerRaidId
    {
        [Token(Token = "0x6013877")]
        [Address(RVA = "0x7DDD20", Offset = "0x7DC720", VA = "0x1807DDD20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013877 nativeRVA=0x7DDD20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.OriginPlayerRaidId__BackingField;
        }
        [Token(Token = "0x6013878")]
        [Address(RVA = "0x7DDD30", Offset = "0x7DC730", VA = "0x1807DDD30")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06013878 nativeRVA=0x7DDD30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.OriginPlayerRaidId__BackingField = value;
        }
    }

    [Token(Token = "0x6013879")]
    [Address(RVA = "0x9599E0", Offset = "0x9583E0", VA = "0x1809599E0", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013879 token=0x6013879 RVA=0x9599E0");
    }

    [Token(Token = "0x601387A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public TriggerEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601387A token=0x601387A RVA=0x6C2000");
    }
}
