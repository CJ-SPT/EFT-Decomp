// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x20006E1")]
public class WeaponAiming
{
    [Token(Token = "0x4002946")]
    [FieldOffset(Offset = "0x10")]
    public bool Enable;

    [Token(Token = "0x4002947")]
    [FieldOffset(Offset = "0x14")]
    public float InSpeedMultiplier;

    [Token(Token = "0x4002948")]
    [FieldOffset(Offset = "0x18")]
    public float OutSpeedMultiplier;

    [Token(Token = "0x4002949")]
    [FieldOffset(Offset = "0x20")]
    public WeaponAimValue[] ValuesIn;

    [Token(Token = "0x400294A")]
    [FieldOffset(Offset = "0x28")]
    public WeaponAimValue[] ValuesOut;

    [Token(Token = "0x400294B")]
    private const float _epsilon = 0.999f;

    [Token(Token = "0x400294C")]
    [FieldOffset(Offset = "0x30")]
    private bool _prevAiming;

    [Token(Token = "0x400294D")]
    [FieldOffset(Offset = "0x31")]
    private bool _isAiming;

    [Token(Token = "0x400294E")]
    [FieldOffset(Offset = "0x38")]
    private Func<float> _aimingLerpSpeed;

    [Token(Token = "0x17000887")]
    public Func<float> InSpeed
    {
        [Token(Token = "0x6003332")]
        [Address(RVA = "0x1C02B60", Offset = "0x1C01560", VA = "0x181C02B60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003332 token=0x6003332 RVA=0x1C02B60"); }
    }

    [Token(Token = "0x17000888")]
    public Func<float> OutSpeed
    {
        [Token(Token = "0x6003333")]
        [Address(RVA = "0x1C02BD0", Offset = "0x1C015D0", VA = "0x181C02BD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003333 token=0x6003333 RVA=0x1C02BD0"); }
    }

    [Token(Token = "0x6003330")]
    [Address(RVA = "0x1C02830", Offset = "0x1C01230", VA = "0x181C02830")]
    public WeaponAiming()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003330 token=0x6003330 RVA=0x1C02830");
    }

    [Token(Token = "0x6003331")]
    [Address(RVA = "0x1C029B0", Offset = "0x1C013B0", VA = "0x181C029B0")]
    public WeaponAiming(bool enable, float inSpeedMult, float outSpeedMult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003331 token=0x6003331 RVA=0x1C029B0");
    }

    [Token(Token = "0x6003334")]
    [Address(RVA = "0x1C02C40", Offset = "0x1C01640", VA = "0x181C02C40")]
    public void Initialize(WeaponAimValue[] valuesIn, WeaponAimValue[] valuesOut)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003334 token=0x6003334 RVA=0x1C02C40");
    }

    [Token(Token = "0x6003335")]
    [Address(RVA = "0x72C160", Offset = "0x72AB60", VA = "0x18072C160")]
    public void SetAimingLerpSpeed(Func<float> aimingLerpSpeed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003335 token=0x6003335 RVA=0x72C160");
    }

    [Token(Token = "0x6003336")]
    [Address(RVA = "0x1C03330", Offset = "0x1C01D30", VA = "0x181C03330")]
    public void OnAim(bool isAiming)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003336 token=0x6003336 RVA=0x1C03330");
    }

    [Token(Token = "0x6003337")]
    [Address(RVA = "0x1C03400", Offset = "0x1C01E00", VA = "0x181C03400")]
    public void CalculateAim(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003337 token=0x6003337 RVA=0x1C03400");
    }

    [Token(Token = "0x6003338")]
    [Address(RVA = "0x1C034B0", Offset = "0x1C01EB0", VA = "0x181C034B0")]
    public Vector3 GetPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003338 token=0x6003338 RVA=0x1C034B0");
    }

    [Token(Token = "0x6003339")]
    [Address(RVA = "0x1C035C0", Offset = "0x1C01FC0", VA = "0x181C035C0")]
    public Vector3 GetRotation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003339 token=0x6003339 RVA=0x1C035C0");
    }

    [Token(Token = "0x600333A")]
    [Address(RVA = "0x1C036D0", Offset = "0x1C020D0", VA = "0x181C036D0")]
    public Vector3 GetCameraRotation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600333A token=0x600333A RVA=0x1C036D0");
    }

    [Token(Token = "0x600333B")]
    [Address(RVA = "0x1C037E0", Offset = "0x1C021E0", VA = "0x181C037E0")]
    private float CalculateAimingTime(float speed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600333B token=0x600333B RVA=0x1C037E0");
    }

    [Token(Token = "0x600333C")]
    [Address(RVA = "0x1C03810", Offset = "0x1C02210", VA = "0x181C03810")]
    [CompilerGenerated]
    private float _003Cget_InSpeed_003Eb__8_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600333C token=0x600333C RVA=0x1C03810");
    }

    [Token(Token = "0x600333D")]
    [Address(RVA = "0x1C03830", Offset = "0x1C02230", VA = "0x181C03830")]
    [CompilerGenerated]
    private float _003Cget_OutSpeed_003Eb__10_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600333D token=0x600333D RVA=0x1C03830");
    }
}
