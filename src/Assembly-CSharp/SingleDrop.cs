// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000E97")]
public class SingleDrop
{
    [Token(Token = "0x4005A7B")]
    [FieldOffset(Offset = "0x10")]
    public AnimationCurve ScaleCurve;

    [Token(Token = "0x4005A7C")]
    [FieldOffset(Offset = "0x18")]
    public float Lifetime;

    [Token(Token = "0x4005A7D")]
    [FieldOffset(Offset = "0x1C")]
    private float _scaleTimer;

    [Token(Token = "0x4005A7E")]
    [FieldOffset(Offset = "0x20")]
    private Action<SingleDrop> _callback;

    [Token(Token = "0x4005A7F")]
    [FieldOffset(Offset = "0x0")]
    public static float _maxScale;

    [Token(Token = "0x4005A80")]
    [FieldOffset(Offset = "0x28")]
    public float _initialScale;

    [Token(Token = "0x4005A81")]
    [FieldOffset(Offset = "0x2C")]
    [CompilerGenerated]
    private Vector3 CurrentScale__BackingField;

    [Token(Token = "0x4005A82")]
    [FieldOffset(Offset = "0x38")]
    public bool _isActive;

    [Token(Token = "0x4005A83")]
    [FieldOffset(Offset = "0x3C")]
    public Vector2 Scale;

    [Token(Token = "0x4005A84")]
    [FieldOffset(Offset = "0x44")]
    private bool _move;

    [Token(Token = "0x4005A85")]
    [FieldOffset(Offset = "0x48")]
    private float _amount;

    [Token(Token = "0x4005A86")]
    [FieldOffset(Offset = "0x4C")]
    private float _intensity;

    [Token(Token = "0x4005A87")]
    [FieldOffset(Offset = "0x50")]
    private Material _dropMaterial;

    [Token(Token = "0x4005A88")]
    [FieldOffset(Offset = "0x58")]
    private float _invAspect;

    [Token(Token = "0x4005A89")]
    [FieldOffset(Offset = "0x5C")]
    [CompilerGenerated]
    private Vector3 CurrentPosition__BackingField;

    [Token(Token = "0x4005A8A")]
    [FieldOffset(Offset = "0x4")]
    [CompilerGenerated]
    private static bool IsDropsShouldMove__BackingField;

    [Token(Token = "0x17000F56")]
    public Vector3 CurrentScale
    {
        [Token(Token = "0x6006343")]
        [Address(RVA = "0xE3D2E0", Offset = "0xE3BCE0", VA = "0x180E3D2E0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006343 token=0x6006343 RVA=0xE3D2E0"); }
        [Token(Token = "0x6006344")]
        [Address(RVA = "0x1228610", Offset = "0x1227010", VA = "0x181228610")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006344 token=0x6006344 RVA=0x1228610"); }
    }

    [Token(Token = "0x17000F57")]
    public Vector3 CurrentPosition
    {
        [Token(Token = "0x6006345")]
        [Address(RVA = "0xEDC830", Offset = "0xEDB230", VA = "0x180EDC830")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006345 token=0x6006345 RVA=0xEDC830"); }
        [Token(Token = "0x6006346")]
        [Address(RVA = "0x11F2140", Offset = "0x11F0B40", VA = "0x1811F2140")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006346 token=0x6006346 RVA=0x11F2140"); }
    }

    [Token(Token = "0x17000F58")]
    public static bool IsDropsShouldMove
    {
        [Token(Token = "0x6006347")]
        [Address(RVA = "0x20627D0", Offset = "0x20611D0", VA = "0x1820627D0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006347 token=0x6006347 RVA=0x20627D0"); }
        [Token(Token = "0x6006348")]
        [Address(RVA = "0x2062830", Offset = "0x2061230", VA = "0x182062830")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006348 token=0x6006348 RVA=0x2062830"); }
    }

    [Token(Token = "0x6006349")]
    [Address(RVA = "0x2062890", Offset = "0x2061290", VA = "0x182062890")]
    public SingleDrop(AnimationCurve scaleCurve, Action<SingleDrop> callback, Material dropMateral, float aspect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006349 token=0x6006349 RVA=0x2062890");
    }

    [Token(Token = "0x600634A")]
    [Address(RVA = "0x20629C0", Offset = "0x20613C0", VA = "0x1820629C0")]
    public void Use(float amount, float intensity, Vector3 localPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600634A token=0x600634A RVA=0x20629C0");
    }

    [Token(Token = "0x600634B")]
    [Address(RVA = "0x2062B20", Offset = "0x2061520", VA = "0x182062B20")]
    public void UpdateDrop(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600634B token=0x600634B RVA=0x2062B20");
    }

    [Token(Token = "0x600634C")]
    [Address(RVA = "0x2062DD0", Offset = "0x20617D0", VA = "0x182062DD0")]
    public void Draw()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600634C token=0x600634C RVA=0x2062DD0");
    }

    [Token(Token = "0x600634D")]
    [Address(RVA = "0x2063030", Offset = "0x2061A30", VA = "0x182063030")]
    static SingleDrop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600634D token=0x600634D RVA=0x2063030");
    }
}
