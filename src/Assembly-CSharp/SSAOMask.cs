// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x2000E38")]
[RequireComponent(typeof(Camera))]
[ExecuteAlways]
[DisallowMultipleComponent]
public class SSAOMask : MonoBehaviour
{
    [Token(Token = "0x40056B7")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Shader _maskShader;

    [Token(Token = "0x40056B8")]
    [FieldOffset(Offset = "0x0")]
    private static Mesh _quadMesh;

    [Token(Token = "0x40056B9")]
    [FieldOffset(Offset = "0x8")]
    private static readonly Matrix4x4 MatrixIdentity;

    [Token(Token = "0x40056BA")]
    [FieldOffset(Offset = "0x28")]
    private Camera _camera;

    [Token(Token = "0x40056BB")]
    [FieldOffset(Offset = "0x30")]
    private SSAA _ssaa;

    [Token(Token = "0x40056BC")]
    [FieldOffset(Offset = "0x38")]
    private CameraEvent _cameraEvent;

    [Token(Token = "0x40056BD")]
    [FieldOffset(Offset = "0x40")]
    private CommandBuffer _commandBuffer;

    [Token(Token = "0x40056BE")]
    [FieldOffset(Offset = "0x48")]
    private RenderTexture _maskTexture;

    [Token(Token = "0x40056BF")]
    [FieldOffset(Offset = "0x50")]
    private Material _material;

    [Token(Token = "0x40056C0")]
    [FieldOffset(Offset = "0x58")]
    private int _prevPixelHeight;

    [Token(Token = "0x40056C1")]
    [FieldOffset(Offset = "0x5C")]
    private int _prevPixelWidth;

    [Token(Token = "0x40056C2")]
    [FieldOffset(Offset = "0x48")]
    private static readonly int _ssaoMask;

    [Token(Token = "0x60060BB")]
    [Address(RVA = "0x201D200", Offset = "0x201BC00", VA = "0x18201D200")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060BB token=0x60060BB RVA=0x201D200");
    }

    [Token(Token = "0x60060BC")]
    [Address(RVA = "0x201D950", Offset = "0x201C350", VA = "0x18201D950")]
    private void SetupBuffer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060BC token=0x60060BC RVA=0x201D950");
    }

    [Token(Token = "0x60060BD")]
    [Address(RVA = "0x201E030", Offset = "0x201CA30", VA = "0x18201E030")]
    private void OnPreCull()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060BD token=0x60060BD RVA=0x201E030");
    }

    [Token(Token = "0x60060BE")]
    [Address(RVA = "0x201E310", Offset = "0x201CD10", VA = "0x18201E310")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060BE token=0x60060BE RVA=0x201E310");
    }

    [Token(Token = "0x60060BF")]
    [Address(RVA = "0x201E460", Offset = "0x201CE60", VA = "0x18201E460")]
    public static Mesh GetQuadMesh(float z = 0.1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060BF token=0x60060BF RVA=0x201E460");
    }

    [Token(Token = "0x60060C0")]
    [Address(RVA = "0x201E700", Offset = "0x201D100", VA = "0x18201E700")]
    public SSAOMask()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060C0 token=0x60060C0 RVA=0x201E700");
    }

    [Token(Token = "0x60060C1")]
    [Address(RVA = "0x201E750", Offset = "0x201D150", VA = "0x18201E750")]
    static SSAOMask()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060C1 token=0x60060C1 RVA=0x201E750");
    }
}
