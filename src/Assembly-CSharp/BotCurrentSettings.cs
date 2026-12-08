// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

[Token(Token = "0x2000624")]
public class BotCurrentSettings
{
    [Token(Token = "0x2000625")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass59_0
    {
        [Token(Token = "0x4002214")]
        [FieldOffset(Offset = "0x10")]
        public BotCurrentSettings _003C_003E4__this;

        [Token(Token = "0x4002215")]
        [FieldOffset(Offset = "0x18")]
        public BotSettingsInGameModif modif;

        [Token(Token = "0x6002F66")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass59_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F66 token=0x6002F66 RVA=0x6C2000");
        }

        [Token(Token = "0x6002F67")]
        [Address(RVA = "0x1BA4060", Offset = "0x1BA2A60", VA = "0x181BA4060")]
        internal void _003CApply_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F67 token=0x6002F67 RVA=0x1BA4060");
        }
    }

    [Token(Token = "0x4002208")]
    [FieldOffset(Offset = "0x10")]
    public float _precicingSpeedCoef;

    [Token(Token = "0x4002209")]
    [FieldOffset(Offset = "0x14")]
    public float _accuratySpeedCoef;

    [Token(Token = "0x400220A")]
    [FieldOffset(Offset = "0x18")]
    public float _layChanceDangerCoef;

    [Token(Token = "0x400220B")]
    [FieldOffset(Offset = "0x1C")]
    public float _visibleDistCoef;

    [Token(Token = "0x400220C")]
    [FieldOffset(Offset = "0x20")]
    public float _runtimeVisionEffectK;

    [Token(Token = "0x400220D")]
    [FieldOffset(Offset = "0x24")]
    public float _scatteringCoef;

    [Token(Token = "0x400220E")]
    [FieldOffset(Offset = "0x28")]
    public float _priorityScatteringCoef;

    [Token(Token = "0x400220F")]
    [FieldOffset(Offset = "0x2C")]
    public float _hearingDistCoef;

    [Token(Token = "0x4002210")]
    [FieldOffset(Offset = "0x30")]
    public float _waitInCoverCoef;

    [Token(Token = "0x4002211")]
    [FieldOffset(Offset = "0x34")]
    public float _triggerDownDelay;

    [Token(Token = "0x4002212")]
    [FieldOffset(Offset = "0x38")]
    private readonly BotCurrentScatteringSetting _scatteringSettingSettings;

    [Token(Token = "0x4002213")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private readonly BotSettingsComponents FileSettings__BackingField;

    [Token(Token = "0x170007CA")]
    private BotSettingsComponents FileSettings
    {
        [Token(Token = "0x6002F4B")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002F4B nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FileSettings__BackingField;
        }
    }

    [Token(Token = "0x170007CB")]
    public float PriorityScatter1meter
    {
        [Token(Token = "0x6002F4C")]
        [Address(RVA = "0x1BA3770", Offset = "0x1BA2170", VA = "0x181BA3770")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F4C token=0x6002F4C RVA=0x1BA3770"); }
    }

    [Token(Token = "0x170007CC")]
    public float PriorityScatter10meter
    {
        [Token(Token = "0x6002F4D")]
        [Address(RVA = "0x1BA37A0", Offset = "0x1BA21A0", VA = "0x181BA37A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F4D token=0x6002F4D RVA=0x1BA37A0"); }
    }

    [Token(Token = "0x170007CD")]
    public float PriorityScatter100meter
    {
        [Token(Token = "0x6002F4E")]
        [Address(RVA = "0x1BA37D0", Offset = "0x1BA21D0", VA = "0x181BA37D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F4E token=0x6002F4E RVA=0x1BA37D0"); }
    }

    [Token(Token = "0x170007CE")]
    public float CurrentMaxScatter
    {
        [Token(Token = "0x6002F4F")]
        [Address(RVA = "0x1BA3800", Offset = "0x1BA2200", VA = "0x181BA3800")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F4F token=0x6002F4F RVA=0x1BA3800"); }
    }

    [Token(Token = "0x170007CF")]
    public float CurrentWorkingScatter
    {
        [Token(Token = "0x6002F50")]
        [Address(RVA = "0x1BA3830", Offset = "0x1BA2230", VA = "0x181BA3830")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F50 token=0x6002F50 RVA=0x1BA3830"); }
    }

    [Token(Token = "0x170007D0")]
    public float CurrentMinScatter
    {
        [Token(Token = "0x6002F51")]
        [Address(RVA = "0x1BA3860", Offset = "0x1BA2260", VA = "0x181BA3860")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F51 token=0x6002F51 RVA=0x1BA3860"); }
    }

    [Token(Token = "0x170007D1")]
    public float CurrentPrecicingSpeed
    {
        [Token(Token = "0x6002F52")]
        [Address(RVA = "0x1BA3890", Offset = "0x1BA2290", VA = "0x181BA3890")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F52 token=0x6002F52 RVA=0x1BA3890"); }
    }

    [Token(Token = "0x170007D2")]
    public float CurrentScatteringUp
    {
        [Token(Token = "0x6002F53")]
        [Address(RVA = "0x1BA38C0", Offset = "0x1BA22C0", VA = "0x181BA38C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F53 token=0x6002F53 RVA=0x1BA38C0"); }
    }

    [Token(Token = "0x170007D3")]
    public float CurrentAccuratySpeed
    {
        [Token(Token = "0x6002F54")]
        [Address(RVA = "0x1BA38F0", Offset = "0x1BA22F0", VA = "0x181BA38F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F54 token=0x6002F54 RVA=0x1BA38F0"); }
    }

    [Token(Token = "0x170007D4")]
    public float CurrentLayChance
    {
        [Token(Token = "0x6002F55")]
        [Address(RVA = "0x1BA3920", Offset = "0x1BA2320", VA = "0x181BA3920")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F55 token=0x6002F55 RVA=0x1BA3920"); }
    }

    [Token(Token = "0x170007D5")]
    public float CurrentVisibleDistance
    {
        [Token(Token = "0x6002F56")]
        [Address(RVA = "0x1BA3950", Offset = "0x1BA2350", VA = "0x181BA3950")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F56 token=0x6002F56 RVA=0x1BA3950"); }
    }

    [Token(Token = "0x170007D6")]
    public float RuntimeVisionEffectsK
    {
        [Token(Token = "0x6002F57")]
        [Address(RVA = "0x1BA3980", Offset = "0x1BA2380", VA = "0x181BA3980")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F57 token=0x6002F57 RVA=0x1BA3980"); }
    }

    [Token(Token = "0x170007D7")]
    public float CurrentScattering
    {
        [Token(Token = "0x6002F58")]
        [Address(RVA = "0x1BA39B0", Offset = "0x1BA23B0", VA = "0x181BA39B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F58 token=0x6002F58 RVA=0x1BA39B0"); }
    }

    [Token(Token = "0x170007D8")]
    public float CurrentScatteringClose
    {
        [Token(Token = "0x6002F59")]
        [Address(RVA = "0x1BA39E0", Offset = "0x1BA23E0", VA = "0x181BA39E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F59 token=0x6002F59 RVA=0x1BA39E0"); }
    }

    [Token(Token = "0x170007D9")]
    public float CurrentHearingSense
    {
        [Token(Token = "0x6002F5A")]
        [Address(RVA = "0x1BA3A10", Offset = "0x1BA2410", VA = "0x181BA3A10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F5A token=0x6002F5A RVA=0x1BA3A10"); }
    }

    [Token(Token = "0x170007DA")]
    public float CurrentHoldDownAutoFire
    {
        [Token(Token = "0x6002F5B")]
        [Address(RVA = "0x1BA3A40", Offset = "0x1BA2440", VA = "0x181BA3A40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F5B token=0x6002F5B RVA=0x1BA3A40"); }
    }

    [Token(Token = "0x170007DB")]
    public float CurrentHoldDownSingleShot
    {
        [Token(Token = "0x6002F5C")]
        [Address(RVA = "0x1BA3A70", Offset = "0x1BA2470", VA = "0x181BA3A70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F5C token=0x6002F5C RVA=0x1BA3A70"); }
    }

    [Token(Token = "0x170007DC")]
    public float CurrentHoldDownStationaryBullet
    {
        [Token(Token = "0x6002F5D")]
        [Address(RVA = "0x1BA3AA0", Offset = "0x1BA24A0", VA = "0x181BA3AA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F5D token=0x6002F5D RVA=0x1BA3AA0"); }
    }

    [Token(Token = "0x170007DD")]
    public float CurrentHoldDownStationaryGrenade
    {
        [Token(Token = "0x6002F5E")]
        [Address(RVA = "0x1BA3AD0", Offset = "0x1BA24D0", VA = "0x181BA3AD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F5E token=0x6002F5E RVA=0x1BA3AD0"); }
    }

    [Token(Token = "0x170007DE")]
    public float CloseHearingSense
    {
        [Token(Token = "0x6002F5F")]
        [Address(RVA = "0x1BA3B00", Offset = "0x1BA2500", VA = "0x181BA3B00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F5F token=0x6002F5F RVA=0x1BA3B00"); }
    }

    [Token(Token = "0x170007DF")]
    public float FarHearingSense
    {
        [Token(Token = "0x6002F60")]
        [Address(RVA = "0x1BA3B30", Offset = "0x1BA2530", VA = "0x181BA3B30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F60 token=0x6002F60 RVA=0x1BA3B30"); }
    }

    [Token(Token = "0x170007E0")]
    public float WaitInCoverBetweenShotsSecCurrent
    {
        [Token(Token = "0x6002F61")]
        [Address(RVA = "0x1BA3B60", Offset = "0x1BA2560", VA = "0x181BA3B60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F61 token=0x6002F61 RVA=0x1BA3B60"); }
    }

    [Token(Token = "0x6002F62")]
    [Address(RVA = "0x1BA3B90", Offset = "0x1BA2590", VA = "0x181BA3B90")]
    public BotCurrentSettings(BotSettingsComponents mainSettings, BotCurrentScatteringSetting scatteringSettingSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F62 token=0x6002F62 RVA=0x1BA3B90");
    }

    [Token(Token = "0x6002F63")]
    [Address(RVA = "0x1BA3C90", Offset = "0x1BA2690", VA = "0x181BA3C90")]
    public void Apply(BotSettingsInGameModif modif, float duractionSec = -1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F63 token=0x6002F63 RVA=0x1BA3C90");
    }

    [Token(Token = "0x6002F64")]
    [Address(RVA = "0x1BA3F50", Offset = "0x1BA2950", VA = "0x181BA3F50")]
    public void Dismiss(BotSettingsInGameModif modif)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F64 token=0x6002F64 RVA=0x1BA3F50");
    }

    [Token(Token = "0x6002F65")]
    [Address(RVA = "0x1BA4010", Offset = "0x1BA2A10", VA = "0x181BA4010")]
    public bool IsParametersChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F65 token=0x6002F65 RVA=0x1BA4010");
    }
}
