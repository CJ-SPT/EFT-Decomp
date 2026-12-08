// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000D74")]
[RequireComponent(typeof(Camera))]
public class InventoryBlur : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x2000D75")]
    public enum Dimensions
    {
        [Token(Token = "0x40050A1")]
        _128 = 0x80,

        [Token(Token = "0x40050A2")]
        _256 = 0x100,

        [Token(Token = "0x40050A3")]
        _512 = 0x200,

        [Token(Token = "0x40050A4")]
        _1024 = 0x400,

        [Token(Token = "0x40050A5")]
        _2048 = 0x800,
    }

    [Token(Token = "0x4005096")]
    [FieldOffset(Offset = "0x20")]
    [Header("Blur Setup")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _value;

    [Token(Token = "0x4005097")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Material _material;

    [Token(Token = "0x4005098")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Dimensions _upsampleTexDimension;

    [Token(Token = "0x4005099")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    private Dimensions _downsampleTexDimension;

    [Token(Token = "0x400509A")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    [Range(1f, 8f)]
    private int _blurCount;

    [Token(Token = "0x400509B")]
    [FieldOffset(Offset = "0x3C")]
    private float _time;

    [Token(Token = "0x400509C")]
    [FieldOffset(Offset = "0x40")]
    private bool _enabling;

    [Token(Token = "0x400509D")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _blurTex;

    [Token(Token = "0x400509E")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _value1;

    [Token(Token = "0x400509F")]
    [FieldOffset(Offset = "0x48")]
    private SSAAPropagator _ssaaPropagator;

    [Token(Token = "0x6005C56")]
    [Address(RVA = "0x1F8C700", Offset = "0x1F8B100", VA = "0x181F8C700")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C56 token=0x6005C56 RVA=0x1F8C700");
    }

    [Token(Token = "0x6005C57")]
    [Address(RVA = "0x1F8C7A0", Offset = "0x1F8B1A0", VA = "0x181F8C7A0")]
    public void Enable(float time = 0.5f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C57 token=0x6005C57 RVA=0x1F8C7A0");
    }

    [Token(Token = "0x6005C58")]
    [Address(RVA = "0x1F8C7B0", Offset = "0x1F8B1B0", VA = "0x181F8C7B0")]
    public void Disable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C58 token=0x6005C58 RVA=0x1F8C7B0");
    }

    [Token(Token = "0x6005C59")]
    [Address(RVA = "0x1F8C7C0", Offset = "0x1F8B1C0", VA = "0x181F8C7C0")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C59 token=0x6005C59 RVA=0x1F8C7C0");
    }

    [Token(Token = "0x6005C5A")]
    [Address(RVA = "0x1F8C900", Offset = "0x1F8B300", VA = "0x181F8C900")]
    protected void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C5A token=0x6005C5A RVA=0x1F8C900");
    }

    [Token(Token = "0x6005C5B")]
    [Address(RVA = "0x1F8CEA0", Offset = "0x1F8B8A0", VA = "0x181F8CEA0")]
    public InventoryBlur()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C5B token=0x6005C5B RVA=0x1F8CEA0");
    }

    [Token(Token = "0x6005C5C")]
    [Address(RVA = "0x1F8CF00", Offset = "0x1F8B900", VA = "0x181F8CF00")]
    static InventoryBlur()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C5C token=0x6005C5C RVA=0x1F8CF00");
    }
}
