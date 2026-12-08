// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.GlobalEvents.AudioEvents;

[Token(Token = "0x20032D3")]
public class AudioEngineResetEvent : BaseEvent
{
    [Token(Token = "0x4010613")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private double DspOffset__BackingField;

    [Token(Token = "0x1700318E")]
    public double DspOffset
    {
        [Token(Token = "0x601343E")]
        [Address(RVA = "0xD45D70", Offset = "0xD44770", VA = "0x180D45D70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601343E nativeRVA=0xD45D70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DspOffset__BackingField;
        }
        [Token(Token = "0x601343F")]
        [Address(RVA = "0xD45D80", Offset = "0xD44780", VA = "0x180D45D80")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0601343F nativeRVA=0xD45D80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.DspOffset__BackingField = value;
        }
    }

    [Token(Token = "0x6013440")]
    [Address(RVA = "0x12269C0", Offset = "0x12253C0", VA = "0x1812269C0")]
    public void Invoke(double dspOffset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013440 token=0x6013440 RVA=0x12269C0");
    }

    [Token(Token = "0x6013441")]
    [Address(RVA = "0xFC9F10", Offset = "0xFC8910", VA = "0x180FC9F10", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013441 token=0x6013441 RVA=0xFC9F10");
    }

    [Token(Token = "0x6013442")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public AudioEngineResetEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013442 token=0x6013442 RVA=0x6C2000");
    }
}
