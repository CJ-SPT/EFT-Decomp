// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Bsg.GameSettings;
using Il2CppDummyDll;

namespace EFT.Settings.PostFx;

[Token(Token = "0x2002273")]
public sealed class PostFxSettingsGroup : SettingsGroup<PostFxSettingsGroup>
{
    [Token(Token = "0x2002274")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x400C647")]
        [FieldOffset(Offset = "0x0")]
        public static Func<int, int> _003C0_003E__ClampTwoSide;

        [Token(Token = "0x400C648")]
        [FieldOffset(Offset = "0x8")]
        public static Func<int, int> _003C1_003E__ClampOneSide;
    }

    [Token(Token = "0x400C63C")]
    [FieldOffset(Offset = "0x18")]
    public readonly GameSetting<bool> EnablePostFx;

    [Token(Token = "0x400C63D")]
    [FieldOffset(Offset = "0x20")]
    public readonly GameSetting<int> Brightness;

    [Token(Token = "0x400C63E")]
    [FieldOffset(Offset = "0x28")]
    public readonly GameSetting<int> Saturation;

    [Token(Token = "0x400C63F")]
    [FieldOffset(Offset = "0x30")]
    public readonly GameSetting<int> Clarity;

    [Token(Token = "0x400C640")]
    [FieldOffset(Offset = "0x38")]
    public readonly GameSetting<int> Colorfulness;

    [Token(Token = "0x400C641")]
    [FieldOffset(Offset = "0x40")]
    public readonly GameSetting<int> LumaSharpen;

    [Token(Token = "0x400C642")]
    [FieldOffset(Offset = "0x48")]
    public readonly GameSetting<int> AdaptiveSharpen;

    [Token(Token = "0x400C643")]
    [FieldOffset(Offset = "0x50")]
    public readonly GameSetting<CC_Vintage.Filter> ColorFilterType;

    [Token(Token = "0x400C644")]
    [FieldOffset(Offset = "0x58")]
    public readonly GameSetting<int> Intensity;

    [Token(Token = "0x400C645")]
    [FieldOffset(Offset = "0x60")]
    public readonly GameSetting<GradingPostFX.ColorBlindMode> ColorBlindnessType;

    [Token(Token = "0x400C646")]
    [FieldOffset(Offset = "0x68")]
    public readonly GameSetting<int> ColorBlindnessIntensity;

    [Token(Token = "0x600DD70")]
    [Address(RVA = "0xC33A70", Offset = "0xC32470", VA = "0x180C33A70")]
    public PostFxSettingsGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD70 token=0x600DD70 RVA=0xC33A70");
    }

    [Token(Token = "0x600DD71")]
    [Address(RVA = "0xC34690", Offset = "0xC33090", VA = "0x180C34690")]
    private static int ClampTwoSide(int value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD71 token=0x600DD71 RVA=0xC34690");
    }

    [Token(Token = "0x600DD72")]
    [Address(RVA = "0xC346B0", Offset = "0xC330B0", VA = "0x180C346B0")]
    private static int ClampOneSide(int value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD72 token=0x600DD72 RVA=0xC346B0");
    }

    [Token(Token = "0x600DD73")]
    [Address(RVA = "0xC346D0", Offset = "0xC330D0", VA = "0x180C346D0", Slot = "4")]
    public override PostFxSettingsGroup Clone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD73 token=0x600DD73 RVA=0xC346D0");
    }
}
