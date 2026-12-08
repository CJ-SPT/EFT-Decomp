// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.RainScreenDropsStructure;

[Token(Token = "0x200005B")]
public class SingleDrop
{
    [Token(Token = "0x40002B7")]
    [FieldOffset(Offset = "0x10")]
    public AnimationCurve ScaleCurve;

    [Token(Token = "0x40002B8")]
    [FieldOffset(Offset = "0x18")]
    public float Lifetime;

    [Token(Token = "0x40002B9")]
    [FieldOffset(Offset = "0x1C")]
    private float _scaleTimer;

    [Token(Token = "0x40002BA")]
    [FieldOffset(Offset = "0x20")]
    private Action<SingleDrop> _callback;

    [Token(Token = "0x40002BB")]
    [FieldOffset(Offset = "0x0")]
    public static float _maxScale;

    [Token(Token = "0x40002BC")]
    [FieldOffset(Offset = "0x28")]
    public float _initialScale;

    [Token(Token = "0x40002BD")]
    [FieldOffset(Offset = "0x2C")]
    [CompilerGenerated]
    private Vector3 CurrentScale__BackingField;

    [Token(Token = "0x40002BE")]
    [FieldOffset(Offset = "0x38")]
    public bool _isActive;

    [Token(Token = "0x40002BF")]
    [FieldOffset(Offset = "0x3C")]
    public Vector2 Scale;

    [Token(Token = "0x40002C0")]
    [FieldOffset(Offset = "0x44")]
    private bool _move;

    [Token(Token = "0x40002C1")]
    [FieldOffset(Offset = "0x48")]
    private float _amount;

    [Token(Token = "0x40002C2")]
    [FieldOffset(Offset = "0x4C")]
    private float _intensity;

    [Token(Token = "0x40002C3")]
    [FieldOffset(Offset = "0x50")]
    private Material _dropMaterial;

    [Token(Token = "0x40002C4")]
    [FieldOffset(Offset = "0x58")]
    private float _invAspect;

    [Token(Token = "0x40002C5")]
    [FieldOffset(Offset = "0x5C")]
    [CompilerGenerated]
    private Vector3 CurrentPosition__BackingField;

    [Token(Token = "0x40002C6")]
    [FieldOffset(Offset = "0x4")]
    [CompilerGenerated]
    private static bool IsDropsShouldMove__BackingField;

    [Token(Token = "0x170000F4")]
    public Vector3 CurrentScale
    {
        [Token(Token = "0x6000230")]
        [Address(RVA = "0xE3D2E0", Offset = "0xE3BCE0", VA = "0x180E3D2E0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000230 token=0x6000230 RVA=0xE3D2E0"); }
        [Token(Token = "0x6000231")]
        [Address(RVA = "0x1228610", Offset = "0x1227010", VA = "0x181228610")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000231 token=0x6000231 RVA=0x1228610"); }
    }

    [Token(Token = "0x170000F5")]
    public Vector3 CurrentPosition
    {
        [Token(Token = "0x6000232")]
        [Address(RVA = "0xEDC830", Offset = "0xEDB230", VA = "0x180EDC830")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000232 token=0x6000232 RVA=0xEDC830"); }
        [Token(Token = "0x6000233")]
        [Address(RVA = "0x11F2140", Offset = "0x11F0B40", VA = "0x1811F2140")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000233 token=0x6000233 RVA=0x11F2140"); }
    }

    [Token(Token = "0x170000F6")]
    public static bool IsDropsShouldMove
    {
        [Token(Token = "0x6000234")]
        [Address(RVA = "0x4A11290", Offset = "0x4A0FC90", VA = "0x184A11290")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000234 token=0x6000234 RVA=0x4A11290"); }
        [Token(Token = "0x6000235")]
        [Address(RVA = "0x4A112F0", Offset = "0x4A0FCF0", VA = "0x184A112F0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000235 token=0x6000235 RVA=0x4A112F0"); }
    }

    [Token(Token = "0x6000236")]
    [Address(RVA = "0x2062890", Offset = "0x2061290", VA = "0x182062890")]
    public SingleDrop(AnimationCurve scaleCurve, Action<SingleDrop> callback, Material dropMateral, float aspect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000236 token=0x6000236 RVA=0x2062890");
    }

    [Token(Token = "0x6000237")]
    [Address(RVA = "0x4A11350", Offset = "0x4A0FD50", VA = "0x184A11350")]
    public void Use(float amount, float intensity, Vector3 localPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000237 token=0x6000237 RVA=0x4A11350");
    }

    [Token(Token = "0x6000238")]
    [Address(RVA = "0x2062B20", Offset = "0x2061520", VA = "0x182062B20")]
    public void UpdateDrop(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000238 token=0x6000238 RVA=0x2062B20");
    }

    [Token(Token = "0x6000239")]
    [Address(RVA = "0x2062DD0", Offset = "0x20617D0", VA = "0x182062DD0")]
    public void Draw()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000239 token=0x6000239 RVA=0x2062DD0");
    }

    [Token(Token = "0x600023A")]
    [Address(RVA = "0x4A114B0", Offset = "0x4A0FEB0", VA = "0x184A114B0")]
    static SingleDrop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600023A token=0x600023A RVA=0x4A114B0");
    }
}
