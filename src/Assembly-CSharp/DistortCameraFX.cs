// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x2000D63")]
public class DistortCameraFX : MonoBehaviour
{
    [Token(Token = "0x400500E")]
    [FieldOffset(Offset = "0x0")]
    private static readonly List<DistortRenderer> DistortNBlurRenderers;

    [Token(Token = "0x400500F")]
    [FieldOffset(Offset = "0x20")]
    public Shader Shader;

    [Token(Token = "0x4005010")]
    [FieldOffset(Offset = "0x28")]
    public float Distortion;

    [Token(Token = "0x4005011")]
    [FieldOffset(Offset = "0x2C")]
    [Range(1f, 4f)]
    public int BlurIterations;

    [Token(Token = "0x4005012")]
    [FieldOffset(Offset = "0x30")]
    private Material _material;

    [Token(Token = "0x4005013")]
    [FieldOffset(Offset = "0x38")]
    private Camera _camera;

    [Token(Token = "0x4005014")]
    [FieldOffset(Offset = "0x40")]
    private SSAA _ssaa;

    [Token(Token = "0x4005015")]
    [FieldOffset(Offset = "0x48")]
    private SSAAPropagator _ssaaPropagator;

    [Token(Token = "0x4005016")]
    [FieldOffset(Offset = "0x50")]
    private CommandBuffer _renderersBuffer;

    [Token(Token = "0x4005017")]
    [FieldOffset(Offset = "0x58")]
    private RenderTexture _distortTexture;

    [Token(Token = "0x4005018")]
    [FieldOffset(Offset = "0x60")]
    private RenderTexture _blurTexture;

    [Token(Token = "0x4005019")]
    [FieldOffset(Offset = "0x68")]
    private bool _doNotRender;

    [Token(Token = "0x400501A")]
    [FieldOffset(Offset = "0x6C")]
    private Vector2 _distortion;

    [Token(Token = "0x400501B")]
    [FieldOffset(Offset = "0x74")]
    private int _prevPixelHeight;

    [Token(Token = "0x400501C")]
    [FieldOffset(Offset = "0x78")]
    private int _prevPixelWidth;

    [Token(Token = "0x400501D")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _distortionID;

    [Token(Token = "0x400501E")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _distortValuesTex;

    [Token(Token = "0x400501F")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _blurTextureID;

    [Token(Token = "0x4005020")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int _blurOffsets;

    [Token(Token = "0x17000DE1")]
    private Material Material
    {
        [Token(Token = "0x6005BCC")]
        [Address(RVA = "0x1F7E760", Offset = "0x1F7D160", VA = "0x181F7E760")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005BCC token=0x6005BCC RVA=0x1F7E760"); }
    }

    [Token(Token = "0x6005BCD")]
    [Address(RVA = "0x1F7E8D0", Offset = "0x1F7D2D0", VA = "0x181F7E8D0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005BCD token=0x6005BCD RVA=0x1F7E8D0");
    }

    [Token(Token = "0x6005BCE")]
    [Address(RVA = "0x1F7E970", Offset = "0x1F7D370", VA = "0x181F7E970")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005BCE token=0x6005BCE RVA=0x1F7E970");
    }

    [Token(Token = "0x6005BCF")]
    [Address(RVA = "0x1F7E980", Offset = "0x1F7D380", VA = "0x181F7E980")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005BCF token=0x6005BCF RVA=0x1F7E980");
    }

    [Token(Token = "0x6005BD0")]
    [Address(RVA = "0x1F7EAC0", Offset = "0x1F7D4C0", VA = "0x181F7EAC0")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005BD0 token=0x6005BD0 RVA=0x1F7EAC0");
    }

    [Token(Token = "0x6005BD1")]
    [Address(RVA = "0x1F7EB00", Offset = "0x1F7D500", VA = "0x181F7EB00")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005BD1 token=0x6005BD1 RVA=0x1F7EB00");
    }

    [Token(Token = "0x6005BD2")]
    [Address(RVA = "0x1F7ED20", Offset = "0x1F7D720", VA = "0x181F7ED20")]
    private int GetPixelWidth()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005BD2 token=0x6005BD2 RVA=0x1F7ED20");
    }

    [Token(Token = "0x6005BD3")]
    [Address(RVA = "0x1F7EF80", Offset = "0x1F7D980", VA = "0x181F7EF80")]
    private int GetPixelHeight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005BD3 token=0x6005BD3 RVA=0x1F7EF80");
    }

    [Token(Token = "0x6005BD4")]
    [Address(RVA = "0x1F7F1E0", Offset = "0x1F7DBE0", VA = "0x181F7F1E0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005BD4 token=0x6005BD4 RVA=0x1F7F1E0");
    }

    [Token(Token = "0x6005BD5")]
    [Address(RVA = "0x1F7F2F0", Offset = "0x1F7DCF0", VA = "0x181F7F2F0")]
    private void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005BD5 token=0x6005BD5 RVA=0x1F7F2F0");
    }

    [Token(Token = "0x6005BD6")]
    [Address(RVA = "0x1F7F670", Offset = "0x1F7E070", VA = "0x181F7F670")]
    private void OnPreCull()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005BD6 token=0x6005BD6 RVA=0x1F7F670");
    }

    [Token(Token = "0x6005BD7")]
    [Address(RVA = "0x1F7F850", Offset = "0x1F7E250", VA = "0x181F7F850")]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005BD7 token=0x6005BD7 RVA=0x1F7F850");
    }

    [Token(Token = "0x6005BD8")]
    [Address(RVA = "0x1F7FAA0", Offset = "0x1F7E4A0", VA = "0x181F7FAA0")]
    private void OnRenderImageInternal(RenderTexture src, RenderTexture dest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005BD8 token=0x6005BD8 RVA=0x1F7FAA0");
    }

    [Token(Token = "0x6005BD9")]
    [Address(RVA = "0x1F7FB60", Offset = "0x1F7E560", VA = "0x181F7FB60")]
    private bool DrawRenderers(CommandBuffer buffer, Camera currentCamera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005BD9 token=0x6005BD9 RVA=0x1F7FB60");
    }

    [Token(Token = "0x6005BDA")]
    [Address(RVA = "0x1F80130", Offset = "0x1F7EB30", VA = "0x181F80130")]
    private void CreateDistortTexture()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005BDA token=0x6005BDA RVA=0x1F80130");
    }

    [Token(Token = "0x6005BDB")]
    [Address(RVA = "0x1F80340", Offset = "0x1F7ED40", VA = "0x181F80340")]
    private void CreateBlurTexture()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005BDB token=0x6005BDB RVA=0x1F80340");
    }

    [Token(Token = "0x6005BDC")]
    [Address(RVA = "0x1F80500", Offset = "0x1F7EF00", VA = "0x181F80500")]
    private void SetDistortion()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005BDC token=0x6005BDC RVA=0x1F80500");
    }

    [Token(Token = "0x6005BDD")]
    [Address(RVA = "0x1F80620", Offset = "0x1F7F020", VA = "0x181F80620")]
    private void MakeBlurTexture(RenderTexture src)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005BDD token=0x6005BDD RVA=0x1F80620");
    }

    [Token(Token = "0x6005BDE")]
    [Address(RVA = "0x1F80B10", Offset = "0x1F7F510", VA = "0x181F80B10")]
    public static void AddRenderer(DistortRenderer renderer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005BDE token=0x6005BDE RVA=0x1F80B10");
    }

    [Token(Token = "0x6005BDF")]
    [Address(RVA = "0x1F80C30", Offset = "0x1F7F630", VA = "0x181F80C30")]
    public static void RemoveRenderer(DistortRenderer renderer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005BDF token=0x6005BDF RVA=0x1F80C30");
    }

    [Token(Token = "0x6005BE0")]
    [Address(RVA = "0x1F80D10", Offset = "0x1F7F710", VA = "0x181F80D10")]
    public DistortCameraFX()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005BE0 token=0x6005BE0 RVA=0x1F80D10");
    }

    [Token(Token = "0x6005BE1")]
    [Address(RVA = "0x1F80D70", Offset = "0x1F7F770", VA = "0x181F80D70")]
    static DistortCameraFX()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005BE1 token=0x6005BE1 RVA=0x1F80D70");
    }
}
