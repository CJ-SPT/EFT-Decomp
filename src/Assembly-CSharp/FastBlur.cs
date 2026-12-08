// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000D71")]
[RequireComponent(typeof(Camera))]
public class FastBlur : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x2000D72")]
    public enum Dimensions
    {
        [Token(Token = "0x400508F")]
        _128 = 0x80,

        [Token(Token = "0x4005090")]
        _256 = 0x100,

        [Token(Token = "0x4005091")]
        _512 = 0x200,

        [Token(Token = "0x4005092")]
        _1024 = 0x400,

        [Token(Token = "0x4005093")]
        _2048 = 0x800,
    }

    [Token(Token = "0x400507D")]
    [FieldOffset(Offset = "0x20")]
    [Header("Blur Setup")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _value;

    [Token(Token = "0x400507E")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Material _material;

    [Token(Token = "0x400507F")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Dimensions _upsampleTexDimension;

    [Token(Token = "0x4005080")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    private Dimensions _downsampleTexDimension;

    [Token(Token = "0x4005081")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    [Range(1f, 8f)]
    private int _blurCount;

    [Token(Token = "0x4005082")]
    [FieldOffset(Offset = "0x3C")]
    [Header("Hit")]
    [SerializeField]
    private float _hitTime;

    [Token(Token = "0x4005083")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private AnimationCurve _hitCurve;

    [Token(Token = "0x4005084")]
    [FieldOffset(Offset = "0x48")]
    [Header("Death")]
    [SerializeField]
    private float _deathTime;

    [Token(Token = "0x4005085")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private AnimationCurve _deathCurve;

    [Token(Token = "0x4005086")]
    [FieldOffset(Offset = "0x58")]
    private SSAAPropagator _ssaaPropagator;

    [Token(Token = "0x4005087")]
    [FieldOffset(Offset = "0x60")]
    private float _currentTime;

    [Token(Token = "0x4005088")]
    [FieldOffset(Offset = "0x64")]
    private float _timer;

    [Token(Token = "0x4005089")]
    [FieldOffset(Offset = "0x68")]
    private AnimationCurve _currentCurve;

    [Token(Token = "0x400508A")]
    [FieldOffset(Offset = "0x70")]
    private bool _isDead;

    [Token(Token = "0x400508B")]
    [FieldOffset(Offset = "0x74")]
    private float _power;

    [Token(Token = "0x400508C")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _blurTex;

    [Token(Token = "0x400508D")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _value1;

    [Token(Token = "0x6005C48")]
    [Address(RVA = "0x1F8B9C0", Offset = "0x1F8A3C0", VA = "0x181F8B9C0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C48 token=0x6005C48 RVA=0x1F8B9C0");
    }

    [Token(Token = "0x6005C49")]
    [Address(RVA = "0x1F8BA50", Offset = "0x1F8A450", VA = "0x181F8BA50")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C49 token=0x6005C49 RVA=0x1F8BA50");
    }

    [Token(Token = "0x6005C4A")]
    [Address(RVA = "0x1F8BAB0", Offset = "0x1F8A4B0", VA = "0x181F8BAB0")]
    public void Hit(float power)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C4A token=0x6005C4A RVA=0x1F8BAB0");
    }

    [Token(Token = "0x6005C4B")]
    [Address(RVA = "0x1F8BB20", Offset = "0x1F8A520", VA = "0x181F8BB20")]
    public void Die()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C4B token=0x6005C4B RVA=0x1F8BB20");
    }

    [Token(Token = "0x6005C4C")]
    [Address(RVA = "0x1F8BB90", Offset = "0x1F8A590", VA = "0x181F8BB90")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C4C token=0x6005C4C RVA=0x1F8BB90");
    }

    [Token(Token = "0x6005C4D")]
    [Address(RVA = "0x1F8BC00", Offset = "0x1F8A600", VA = "0x181F8BC00")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C4D token=0x6005C4D RVA=0x1F8BC00");
    }

    [Token(Token = "0x6005C4E")]
    [Address(RVA = "0x1F8BD40", Offset = "0x1F8A740", VA = "0x181F8BD40")]
    protected void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C4E token=0x6005C4E RVA=0x1F8BD40");
    }

    [Token(Token = "0x6005C4F")]
    [Address(RVA = "0x1F8BF10", Offset = "0x1F8A910", VA = "0x181F8BF10")]
    protected void OnRenderImageImpl(RenderTexture source, RenderTexture destanation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C4F token=0x6005C4F RVA=0x1F8BF10");
    }

    [Token(Token = "0x6005C50")]
    [Address(RVA = "0x1F8C270", Offset = "0x1F8AC70", VA = "0x181F8C270")]
    public FastBlur()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C50 token=0x6005C50 RVA=0x1F8C270");
    }

    [Token(Token = "0x6005C51")]
    [Address(RVA = "0x1F8C2F0", Offset = "0x1F8ACF0", VA = "0x181F8C2F0")]
    static FastBlur()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C51 token=0x6005C51 RVA=0x1F8C2F0");
    }
}
