// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

[Token(Token = "0x2000398")]
public class WeaponAIPreset
{
    [Token(Token = "0x40012D2")]
    [FieldOffset(Offset = "0x10")]
    public float BaseShift;

    [Token(Token = "0x40012D3")]
    [FieldOffset(Offset = "0x14")]
    public float XZ_COEF;

    [Token(Token = "0x40012D4")]
    [FieldOffset(Offset = "0x18")]
    public Func<float> TriggerDownTime;

    [Token(Token = "0x40012D5")]
    [FieldOffset(Offset = "0x20")]
    public Func<float> HoldTriggerUpTime;

    [Token(Token = "0x40012D6")]
    [FieldOffset(Offset = "0x28")]
    public EWeaponAIPresetType WeaponAIPresetType;

    [Token(Token = "0x60017D8")]
    [Address(RVA = "0xDAFF60", Offset = "0xDAE960", VA = "0x180DAFF60")]
    public WeaponAIPreset(
        float baseShift,
        float xzCoef,
        Func<float> triggerDownTime,
        Func<float> holdTriggerUpTime,
        EWeaponAIPresetType weaponAIPresetType
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017D8 token=0x60017D8 RVA=0xDAFF60");
    }
}
