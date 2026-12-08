// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Audio.AmbientSubsystem.Data;
using Il2CppDummyDll;

namespace EFT.GlobalEvents.AudioEvents;

[Token(Token = "0x20032D9")]
public class DayTimeSoundBlendEvent : BaseEvent
{
    [Token(Token = "0x4010623")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private EDayTimeBlendState DayTimeBlendState__BackingField;

    [Token(Token = "0x1700319E")]
    public EDayTimeBlendState DayTimeBlendState
    {
        [Token(Token = "0x6013472")]
        [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013472 nativeRVA=0x8BBC40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DayTimeBlendState__BackingField;
        }
        [Token(Token = "0x6013473")]
        [Address(RVA = "0x9624D0", Offset = "0x960ED0", VA = "0x1809624D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013473 nativeRVA=0x9624D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.DayTimeBlendState__BackingField = value;
        }
    }

    [Token(Token = "0x6013474")]
    [Address(RVA = "0x121EF40", Offset = "0x121D940", VA = "0x18121EF40")]
    public void Invoke(EDayTimeBlendState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013474 token=0x6013474 RVA=0x121EF40");
    }

    [Token(Token = "0x6013475")]
    [Address(RVA = "0x8BC6C0", Offset = "0x8BB0C0", VA = "0x1808BC6C0", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013475 token=0x6013475 RVA=0x8BC6C0");
    }

    [Token(Token = "0x6013476")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public DayTimeSoundBlendEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013476 token=0x6013476 RVA=0x6C2000");
    }
}
