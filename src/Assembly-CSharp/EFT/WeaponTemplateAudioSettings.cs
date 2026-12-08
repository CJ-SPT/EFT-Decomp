// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT;

[Serializable]
[Token(Token = "0x20017F1")]
public class WeaponTemplateAudioSettings
{
    [Token(Token = "0x4008FEF")]
    [FieldOffset(Offset = "0x10")]
    public WeaponEmitterConfig IndoorConfig;

    [Token(Token = "0x4008FF0")]
    [FieldOffset(Offset = "0x18")]
    public WeaponEmitterConfig OutdoorConfig;

    [Token(Token = "0x4008FF1")]
    [FieldOffset(Offset = "0x20")]
    public WeaponEmitterConfig IndoorSilencedConfig;

    [Token(Token = "0x4008FF2")]
    [FieldOffset(Offset = "0x28")]
    public WeaponEmitterConfig OutdoorSilencedConfig;

    [Token(Token = "0x60099BC")]
    [Address(RVA = "0x2536380", Offset = "0x2534D80", VA = "0x182536380")]
    public WeaponEmitterConfig GetConfig(EnvironmentType environmentType, bool isSilenced)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099BC token=0x60099BC RVA=0x2536380");
    }

    [Token(Token = "0x60099BD")]
    [Address(RVA = "0x25363B0", Offset = "0x2534DB0", VA = "0x1825363B0")]
    public WeaponTemplateAudioSettings Copy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099BD token=0x60099BD RVA=0x25363B0");
    }

    [Token(Token = "0x60099BE")]
    [Address(RVA = "0x25366C0", Offset = "0x25350C0", VA = "0x1825366C0")]
    public WeaponTemplateAudioSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099BE token=0x60099BE RVA=0x25366C0");
    }
}
