// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x2000D5C")]
public class TextureDecalsPainter : MonoBehaviour
{
    [Token(Token = "0x2000D5D")]
    public struct DecalDescription
    {
        [Token(Token = "0x4004FBE")]
        [FieldOffset(Offset = "0x0")]
        public Renderer Renderer;

        [Token(Token = "0x4004FBF")]
        [FieldOffset(Offset = "0x8")]
        public Vector3 Point;

        [Token(Token = "0x4004FC0")]
        [FieldOffset(Offset = "0x14")]
        public Vector3 Normal;

        [Token(Token = "0x4004FC1")]
        [FieldOffset(Offset = "0x20")]
        public Texture2D Texture;

        [Token(Token = "0x4004FC2")]
        [FieldOffset(Offset = "0x28")]
        public bool HasToSetShaderVars;

        [Token(Token = "0x4004FC3")]
        [FieldOffset(Offset = "0x29")]
        public bool HasToSetTexture;
    }

    [Token(Token = "0x4004FA2")]
    [FieldOffset(Offset = "0x20")]
    [Header("Render textures settings")]
    [SerializeField]
    private PowOfTwoDimensions _renderTexDimension;

    [Token(Token = "0x4004FA3")]
    [FieldOffset(Offset = "0x24")]
    [SerializeField]
    private DepthSize _renderTexDepthSize;

    [Token(Token = "0x4004FA4")]
    [FieldOffset(Offset = "0x28")]
    [Header("Shaders")]
    [SerializeField]
    private Shader _drawInterceptionShader;

    [Token(Token = "0x4004FA5")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Shader _blitShader;

    [Token(Token = "0x4004FA6")]
    [FieldOffset(Offset = "0x38")]
    [Header("Textures")]
    [SerializeField]
    private Texture2D _bloodDecalTexture;

    [Token(Token = "0x4004FA7")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private Texture2D _vestDecalTexture;

    [Token(Token = "0x4004FA8")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private Texture2D _backDecalTexture;

    [Token(Token = "0x4004FA9")]
    [FieldOffset(Offset = "0x50")]
    [Header("Decal settings")]
    [SerializeField]
    private float _projectorHeight;

    [Token(Token = "0x4004FAA")]
    [FieldOffset(Offset = "0x54")]
    [SerializeField]
    [MinMaxVec2(0f, 0.5f, -1f)]
    private Vector2 _decalSize;

    [Token(Token = "0x4004FAB")]
    [FieldOffset(Offset = "0x60")]
    private Material _drawInterceptionMaterial;

    [Token(Token = "0x4004FAC")]
    [FieldOffset(Offset = "0x68")]
    private Material _screenToTexMaterial;

    [Token(Token = "0x4004FAD")]
    [FieldOffset(Offset = "0x70")]
    private RenderTexture _renderTargetTex;

    [Token(Token = "0x4004FAE")]
    [FieldOffset(Offset = "0x78")]
    private RenderTexture _tmpTex;

    [Token(Token = "0x4004FAF")]
    [FieldOffset(Offset = "0x80")]
    private CommandBuffer _buffer;

    [Token(Token = "0x4004FB0")]
    [FieldOffset(Offset = "0x88")]
    private Dictionary<Renderer, RenderTexture> _renderers;

    [Token(Token = "0x4004FB1")]
    [FieldOffset(Offset = "0x90")]
    private List<DecalDescription> _decalDescriptions;

    [Token(Token = "0x4004FB2")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int MAXDECALSPERFRAME;

    [Token(Token = "0x4004FB3")]
    [FieldOffset(Offset = "0x4")]
    private static int _textureIdCounter;

    [Token(Token = "0x4004FB4")]
    private const int _maxTexturePoolSize = 128;

    [Token(Token = "0x4004FB5")]
    [FieldOffset(Offset = "0x98")]
    private ObjectPool<RenderTexture> _texturesPool;

    [Token(Token = "0x4004FB6")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _decal;

    [Token(Token = "0x4004FB7")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _decalsTex;

    [Token(Token = "0x4004FB8")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _decalPower;

    [Token(Token = "0x4004FB9")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int _objectDecalTexture;

    [Token(Token = "0x4004FBA")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int _right;

    [Token(Token = "0x4004FBB")]
    [FieldOffset(Offset = "0x1C")]
    private static readonly int _up;

    [Token(Token = "0x4004FBC")]
    [FieldOffset(Offset = "0x20")]
    private static readonly int _fwd;

    [Token(Token = "0x4004FBD")]
    [FieldOffset(Offset = "0x24")]
    private static readonly int _point;

    [Token(Token = "0x6005B70")]
    [Address(RVA = "0x1F77120", Offset = "0x1F75B20", VA = "0x181F77120")]
    public void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B70 token=0x6005B70 RVA=0x1F77120");
    }

    [Token(Token = "0x6005B71")]
    [Address(RVA = "0x1F77680", Offset = "0x1F76080", VA = "0x181F77680")]
    private RenderTexture CreateDecalTexture()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B71 token=0x6005B71 RVA=0x1F77680");
    }

    [Token(Token = "0x6005B72")]
    [Address(RVA = "0x1F77890", Offset = "0x1F76290", VA = "0x181F77890")]
    private void DestroyDecalTexture(RenderTexture rendererDecalTex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B72 token=0x6005B72 RVA=0x1F77890");
    }

    [Token(Token = "0x6005B73")]
    [Address(RVA = "0x1F77940", Offset = "0x1F76340", VA = "0x181F77940")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B73 token=0x6005B73 RVA=0x1F77940");
    }

    [Token(Token = "0x6005B74")]
    [Address(RVA = "0x1F77D60", Offset = "0x1F76760", VA = "0x181F77D60")]
    public void DrawDecal(Renderer objRenderer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B74 token=0x6005B74 RVA=0x1F77D60");
    }

    [Token(Token = "0x6005B75")]
    [Address(RVA = "0x1F78330", Offset = "0x1F76D30", VA = "0x181F78330")]
    private void SetShaderVars(Vector3 point, Vector3 normal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B75 token=0x6005B75 RVA=0x1F78330");
    }

    [Token(Token = "0x6005B76")]
    [Address(RVA = "0x1F78810", Offset = "0x1F77210", VA = "0x181F78810")]
    private Texture2D GetTextureByType(EDecalTextureType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B76 token=0x6005B76 RVA=0x1F78810");
    }

    [Token(Token = "0x6005B77")]
    [Address(RVA = "0x1F78830", Offset = "0x1F77230", VA = "0x181F78830")]
    public void DrawDecal(List<BodyRenderer> renderers, Vector3 point, Vector3 normal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B77 token=0x6005B77 RVA=0x1F78830");
    }

    [Token(Token = "0x6005B78")]
    [Address(RVA = "0x1F78AA0", Offset = "0x1F774A0", VA = "0x181F78AA0")]
    private void AddDecalDescription(
        Renderer objRenderer,
        Vector3 point,
        Vector3 normal,
        Texture2D texture,
        bool hasToSetShaderVars,
        bool hasToSetTexture
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B78 token=0x6005B78 RVA=0x1F78AA0");
    }

    [Token(Token = "0x6005B79")]
    [Address(RVA = "0x1F78C50", Offset = "0x1F77650", VA = "0x181F78C50")]
    private bool IsCorrectRenderer(Renderer objRenderer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B79 token=0x6005B79 RVA=0x1F78C50");
    }

    [Token(Token = "0x6005B7A")]
    [Address(RVA = "0x1F78DB0", Offset = "0x1F777B0", VA = "0x181F78DB0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B7A token=0x6005B7A RVA=0x1F78DB0");
    }

    [Token(Token = "0x6005B7B")]
    [Address(RVA = "0x1F79430", Offset = "0x1F77E30", VA = "0x181F79430")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B7B token=0x6005B7B RVA=0x1F79430");
    }

    [Token(Token = "0x6005B7C")]
    [Address(RVA = "0x1F794A0", Offset = "0x1F77EA0", VA = "0x181F794A0")]
    public TextureDecalsPainter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B7C token=0x6005B7C RVA=0x1F794A0");
    }

    [Token(Token = "0x6005B7D")]
    [Address(RVA = "0x1F79750", Offset = "0x1F78150", VA = "0x181F79750")]
    static TextureDecalsPainter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B7D token=0x6005B7D RVA=0x1F79750");
    }
}
