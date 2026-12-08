// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.GlobalEvents.AudioEvents;

[Token(Token = "0x20032D8")]
public class ClientSeasonChangedEvent : BaseEvent
{
    [Token(Token = "0x4010622")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private ESeasonStatus SeasonStatus__BackingField;

    [Token(Token = "0x1700319D")]
    public ESeasonStatus SeasonStatus
    {
        [Token(Token = "0x601346D")]
        [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601346D nativeRVA=0x8BBC40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SeasonStatus__BackingField;
        }
        [Token(Token = "0x601346E")]
        [Address(RVA = "0x9624D0", Offset = "0x960ED0", VA = "0x1809624D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0601346E nativeRVA=0x9624D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SeasonStatus__BackingField = value;
        }
    }

    [Token(Token = "0x601346F")]
    [Address(RVA = "0x121EF40", Offset = "0x121D940", VA = "0x18121EF40")]
    public void Invoke(ESeasonStatus newSeasonStatus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601346F token=0x601346F RVA=0x121EF40");
    }

    [Token(Token = "0x6013470")]
    [Address(RVA = "0x8BC6C0", Offset = "0x8BB0C0", VA = "0x1808BC6C0", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013470 token=0x6013470 RVA=0x8BC6C0");
    }

    [Token(Token = "0x6013471")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ClientSeasonChangedEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013471 token=0x6013471 RVA=0x6C2000");
    }
}
