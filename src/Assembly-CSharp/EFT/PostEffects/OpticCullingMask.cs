// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace EFT.PostEffects;

[Token(Token = "0x2002242")]
[RequireComponent(typeof(Camera))]
[DisallowMultipleComponent]
public class OpticCullingMask : MonoBehaviour
{
    [Token(Token = "0x400C548")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Shader _cullingMaskShader;

    [Token(Token = "0x400C549")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    [Range(0f, 2f)]
    public float _maskScale;

    [Token(Token = "0x400C54A")]
    [FieldOffset(Offset = "0x0")]
    private static Mesh _quadMesh;

    [Token(Token = "0x400C54B")]
    [FieldOffset(Offset = "0x8")]
    private static readonly Matrix4x4 MatrixIdentity;

    [Token(Token = "0x400C54C")]
    [FieldOffset(Offset = "0x30")]
    private Camera _camera;

    [Token(Token = "0x400C54D")]
    [FieldOffset(Offset = "0x38")]
    private Material _material;

    [Token(Token = "0x400C54E")]
    [FieldOffset(Offset = "0x40")]
    private CameraEvent _cameraEvent;

    [Token(Token = "0x400C54F")]
    [FieldOffset(Offset = "0x48")]
    private CommandBuffer _commandBuffer;

    [Token(Token = "0x400C550")]
    [FieldOffset(Offset = "0x50")]
    private int _maskScaleId;

    [Token(Token = "0x600DC87")]
    [Address(RVA = "0xC01900", Offset = "0xC00300", VA = "0x180C01900")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC87 token=0x600DC87 RVA=0xC01900");
    }

    [Token(Token = "0x600DC88")]
    [Address(RVA = "0xC01F10", Offset = "0xC00910", VA = "0x180C01F10")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC88 token=0x600DC88 RVA=0xC01F10");
    }

    [Token(Token = "0x600DC89")]
    [Address(RVA = "0xC01F30", Offset = "0xC00930", VA = "0x180C01F30")]
    public void UpdateParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC89 token=0x600DC89 RVA=0xC01F30");
    }

    [Token(Token = "0x600DC8A")]
    [Address(RVA = "0xC02020", Offset = "0xC00A20", VA = "0x180C02020")]
    public OpticCullingMask()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC8A token=0x600DC8A RVA=0xC02020");
    }

    [Token(Token = "0x600DC8B")]
    [Address(RVA = "0xC02080", Offset = "0xC00A80", VA = "0x180C02080")]
    static OpticCullingMask()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC8B token=0x600DC8B RVA=0xC02080");
    }
}
