// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Weather;
using Il2CppDummyDll;

namespace EFT.GlobalEvents.AudioEvents;

[Token(Token = "0x20032D6")]
public class AudioWindSpeedChangedEvent : BaseEvent
{
    [Token(Token = "0x401061D")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private EWindSpeed WindSpeed__BackingField;

    [Token(Token = "0x17003198")]
    public EWindSpeed WindSpeed
    {
        [Token(Token = "0x601345B")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601345B nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.WindSpeed__BackingField;
        }
        [Token(Token = "0x601345C")]
        [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0601345C nativeRVA=0x7D6760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.WindSpeed__BackingField = value;
        }
    }

    [Token(Token = "0x601345D")]
    [Address(RVA = "0x121E840", Offset = "0x121D240", VA = "0x18121E840")]
    public void Invoke(EWindSpeed windSpeed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601345D token=0x601345D RVA=0x121E840");
    }

    [Token(Token = "0x601345E")]
    [Address(RVA = "0x121E910", Offset = "0x121D310", VA = "0x18121E910", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601345E token=0x601345E RVA=0x121E910");
    }

    [Token(Token = "0x601345F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public AudioWindSpeedChangedEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601345F token=0x601345F RVA=0x6C2000");
    }
}
