// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.GlobalEvents;
using Il2CppDummyDll;

namespace CommonAssets.Scripts.GlobalEventsSystem;

[Token(Token = "0x200155E")]
public class RainIntensityChangedEvent : BaseEvent
{
    [Token(Token = "0x40081E3")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private ERainIntensity RainIntensity__BackingField;

    [Token(Token = "0x17001436")]
    public ERainIntensity RainIntensity
    {
        [Token(Token = "0x6008A6B")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008A6B nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.RainIntensity__BackingField;
        }
        [Token(Token = "0x6008A6C")]
        [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06008A6C nativeRVA=0x7D6760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.RainIntensity__BackingField = value;
        }
    }

    [Token(Token = "0x6008A6D")]
    [Address(RVA = "0x121E840", Offset = "0x121D240", VA = "0x18121E840")]
    public void Invoke(ERainIntensity rainIntensity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A6D token=0x6008A6D RVA=0x121E840");
    }

    [Token(Token = "0x6008A6E")]
    [Address(RVA = "0x121E910", Offset = "0x121D310", VA = "0x18121E910", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A6E token=0x6008A6E RVA=0x121E910");
    }

    [Token(Token = "0x6008A6F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public RainIntensityChangedEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A6F token=0x6008A6F RVA=0x6C2000");
    }
}
