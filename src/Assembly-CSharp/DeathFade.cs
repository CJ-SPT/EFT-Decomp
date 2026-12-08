// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000D3E")]
[ExecuteInEditMode]
[DisallowMultipleComponent]
[RequireComponent(typeof(Camera))]
public class DeathFade : MonoBehaviour
{
    [Token(Token = "0x4004EA6")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Material _deathFade;

    [Token(Token = "0x4004EA7")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Material _deathColorFade;

    [Token(Token = "0x4004EA8")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Color _color;

    [Token(Token = "0x4004EA9")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private float _closeEyesTime;

    [Token(Token = "0x4004EAA")]
    [FieldOffset(Offset = "0x44")]
    [SerializeField]
    private float _closeEyesDelay;

    [Token(Token = "0x4004EAB")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private float _disableTime;

    [Token(Token = "0x4004EAC")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private AnimationCurve _enableCurve;

    [Token(Token = "0x4004EAD")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private AnimationCurve _disableCurve;

    [Token(Token = "0x4004EAE")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private bool _debug;

    [Token(Token = "0x4004EAF")]
    [FieldOffset(Offset = "0x64")]
    private float _time;

    [Token(Token = "0x4004EB0")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _closeEyesValue;

    [Token(Token = "0x4004EB1")]
    [FieldOffset(Offset = "0x6C")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _fadeValue;

    [Token(Token = "0x4004EB2")]
    [FieldOffset(Offset = "0x70")]
    private bool _isDead;

    [Token(Token = "0x4004EB3")]
    [FieldOffset(Offset = "0x74")]
    private float _closeEyesTimer;

    [Token(Token = "0x4004EB4")]
    [FieldOffset(Offset = "0x78")]
    private float _fadeTimer;

    [Token(Token = "0x4004EB5")]
    [FieldOffset(Offset = "0x80")]
    private AnimationCurve _currentCurve;

    [Token(Token = "0x4004EB6")]
    [FieldOffset(Offset = "0x88")]
    private Material _deathFadeCopy;

    [Token(Token = "0x4004EB7")]
    [FieldOffset(Offset = "0x90")]
    private Material _deathColorFadeCopy;

    [Token(Token = "0x4004EB8")]
    [FieldOffset(Offset = "0x98")]
    private SSAAPropagator _ssaaPropagator;

    [Token(Token = "0x4004EB9")]
    [FieldOffset(Offset = "0xA0")]
    private float _deathTimer;

    [Token(Token = "0x4004EBA")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _value;

    [Token(Token = "0x4004EBB")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _color1;

    [Token(Token = "0x6005A7D")]
    [Address(RVA = "0x1F5B550", Offset = "0x1F59F50", VA = "0x181F5B550")]
    public void EnableEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A7D token=0x6005A7D RVA=0x1F5B550");
    }

    [Token(Token = "0x6005A7E")]
    [Address(RVA = "0x1F5B5C0", Offset = "0x1F59FC0", VA = "0x181F5B5C0")]
    public void DisableEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A7E token=0x6005A7E RVA=0x1F5B5C0");
    }

    [Token(Token = "0x6005A7F")]
    [Address(RVA = "0x1F5B630", Offset = "0x1F5A030", VA = "0x181F5B630")]
    public void DisableEffectInstant()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A7F token=0x6005A7F RVA=0x1F5B630");
    }

    [Token(Token = "0x6005A80")]
    [Address(RVA = "0x1F5B6A0", Offset = "0x1F5A0A0", VA = "0x181F5B6A0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A80 token=0x6005A80 RVA=0x1F5B6A0");
    }

    [Token(Token = "0x6005A81")]
    [Address(RVA = "0x1F5B800", Offset = "0x1F5A200", VA = "0x181F5B800")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A81 token=0x6005A81 RVA=0x1F5B800");
    }

    [Token(Token = "0x6005A82")]
    [Address(RVA = "0x1F5BA20", Offset = "0x1F5A420", VA = "0x181F5BA20")]
    protected void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A82 token=0x6005A82 RVA=0x1F5BA20");
    }

    [Token(Token = "0x6005A83")]
    [Address(RVA = "0x1F5BC00", Offset = "0x1F5A600", VA = "0x181F5BC00")]
    private void OnRenderImageInternal(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A83 token=0x6005A83 RVA=0x1F5BC00");
    }

    [Token(Token = "0x6005A84")]
    [Address(RVA = "0x1F5BF60", Offset = "0x1F5A960", VA = "0x181F5BF60")]
    public DeathFade()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A84 token=0x6005A84 RVA=0x1F5BF60");
    }

    [Token(Token = "0x6005A85")]
    [Address(RVA = "0x1F5BFD0", Offset = "0x1F5A9D0", VA = "0x181F5BFD0")]
    static DeathFade()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A85 token=0x6005A85 RVA=0x1F5BFD0");
    }
}
