// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using Il2CppDummyDll;
using JsonType;

[Token(Token = "0x200065B")]
public class BotSettingsController : Singleton<BotSettingsController>
{
    [Token(Token = "0x200065C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass3_0
    {
        [Token(Token = "0x40023A8")]
        [FieldOffset(Offset = "0x10")]
        public WildSpawnType role;

        [Token(Token = "0x600309C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass3_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600309C token=0x600309C RVA=0x6C2000");
        }
    }

    [Token(Token = "0x200065D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass3_1
    {
        [Token(Token = "0x40023A9")]
        [FieldOffset(Offset = "0x10")]
        public BotDifficulty difficulty;

        [Token(Token = "0x40023AA")]
        [FieldOffset(Offset = "0x18")]
        public _003C_003Ec__DisplayClass3_0 CS_0024_003C_003E8__locals1;

        [Token(Token = "0x600309D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass3_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600309D token=0x600309D RVA=0x6C2000");
        }

        [Token(Token = "0x600309E")]
        [Address(RVA = "0x1BBE4D0", Offset = "0x1BBCED0", VA = "0x181BBE4D0")]
        internal bool _003CSetSettings_003Eb__0(BotPreset x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600309E token=0x600309E RVA=0x1BBE4D0");
        }
    }

    [Token(Token = "0x40023A5")]
    [FieldOffset(Offset = "0x10")]
    public BotLocationModifier BotLocationModifier;

    [Token(Token = "0x40023A6")]
    [FieldOffset(Offset = "0x18")]
    public BotCurvSettings _CurvSettings;

    [Token(Token = "0x40023A7")]
    [FieldOffset(Offset = "0x20")]
    private readonly TwoDimensionalDictionary<BotDifficulty, WildSpawnType, BotSettings> SettingsExample;

    [Token(Token = "0x6003099")]
    [Address(RVA = "0x1BBD930", Offset = "0x1BBC330", VA = "0x181BBD930")]
    public void SetSettings(
        BotPreset[] botPresets,
        BotWeaponScattering[] botScatterings,
        BotLocationModifier botLocationModifier,
        bool isPve
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003099 token=0x6003099 RVA=0x1BBD930");
    }

    [Token(Token = "0x600309A")]
    [Address(RVA = "0x1BBE1D0", Offset = "0x1BBCBD0", VA = "0x181BBE1D0")]
    public BotSettings GetSettings(BotDifficulty difficulty, WildSpawnType role, bool isPve)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600309A token=0x600309A RVA=0x1BBE1D0");
    }

    [Token(Token = "0x600309B")]
    [Address(RVA = "0x1BBE400", Offset = "0x1BBCE00", VA = "0x181BBE400")]
    public BotSettingsController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600309B token=0x600309B RVA=0x1BBE400");
    }
}
