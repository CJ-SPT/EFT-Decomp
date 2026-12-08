// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x20006E5")]
public class WeaponRecoil
{
    [Token(Token = "0x400295D")]
    [FieldOffset(Offset = "0x10")]
    public bool Enable;

    [Token(Token = "0x400295E")]
    [FieldOffset(Offset = "0x18")]
    public WeaponRecoilValue[] Values;

    [Token(Token = "0x400295F")]
    [FieldOffset(Offset = "0x20")]
    private bool _isAiming;

    [Token(Token = "0x6003346")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public WeaponRecoil()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003346 token=0x6003346 RVA=0x6C2000");
    }

    [Token(Token = "0x6003347")]
    [Address(RVA = "0x805040", Offset = "0x803A40", VA = "0x180805040")]
    public WeaponRecoil(bool enable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003347 token=0x6003347 RVA=0x805040");
    }

    [Token(Token = "0x6003348")]
    [Address(RVA = "0x1C03C10", Offset = "0x1C02610", VA = "0x181C03C10")]
    public void Initialize(WeaponRecoilValue[] values)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003348 token=0x6003348 RVA=0x1C03C10");
    }

    [Token(Token = "0x6003349")]
    [Address(RVA = "0x1C04000", Offset = "0x1C02A00", VA = "0x181C04000")]
    public void OnShoot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003349 token=0x6003349 RVA=0x1C04000");
    }

    [Token(Token = "0x600334A")]
    [Address(RVA = "0x6C3760", Offset = "0x6C2160", VA = "0x1806C3760")]
    public void SetAiming(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600334A token=0x600334A RVA=0x6C3760");
    }

    [Token(Token = "0x600334B")]
    [Address(RVA = "0x1C04070", Offset = "0x1C02A70", VA = "0x181C04070")]
    public void CalculateRecoil(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600334B token=0x600334B RVA=0x1C04070");
    }

    [Token(Token = "0x600334C")]
    [Address(RVA = "0x1C04110", Offset = "0x1C02B10", VA = "0x181C04110")]
    public Vector3 GetPositionRecoil()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600334C token=0x600334C RVA=0x1C04110");
    }

    [Token(Token = "0x600334D")]
    [Address(RVA = "0x1C04210", Offset = "0x1C02C10", VA = "0x181C04210")]
    public Vector3 GetRotationRecoil()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600334D token=0x600334D RVA=0x1C04210");
    }

    [Token(Token = "0x600334E")]
    [Address(RVA = "0x1C04310", Offset = "0x1C02D10", VA = "0x181C04310")]
    public Vector3 GetCameraRotationRecoil()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600334E token=0x600334E RVA=0x1C04310");
    }
}
