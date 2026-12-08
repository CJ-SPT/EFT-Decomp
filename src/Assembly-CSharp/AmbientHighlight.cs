// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x2000D29")]
[ScriptOrder(19100)]
public class AmbientHighlight : OnRenderObjectConnector
{
    [Serializable]
    [Token(Token = "0x2000D2A")]
    private struct AmbientDirectionalLight
    {
        [Token(Token = "0x4004DC1")]
        [FieldOffset(Offset = "0x0")]
        public Transform LightTransform;

        [Token(Token = "0x4004DC2")]
        [FieldOffset(Offset = "0x8")]
        public Color Color;

        [Token(Token = "0x4004DC3")]
        [FieldOffset(Offset = "0x18")]
        public float Intensity;
    }

    [Token(Token = "0x2000D2B")]
    public enum StencilType
    {
        [Token(Token = "0x4004DC5")]
        Static,

        [Token(Token = "0x4004DC6")]
        Characters,

        [Token(Token = "0x4004DC7")]
        Hands,
    }

    [Serializable]
    [Token(Token = "0x2000D2C")]
    private class HighlightSettings
    {
        [Token(Token = "0x4004DC8")]
        [FieldOffset(Offset = "0x10")]
        public float HighlightMinMultiplier;

        [Token(Token = "0x4004DC9")]
        [FieldOffset(Offset = "0x14")]
        public float HighlightMaxMultiplier;

        [Token(Token = "0x4004DCA")]
        [FieldOffset(Offset = "0x18")]
        public AnimationCurve HighlightIntensityCurve;

        [Token(Token = "0x4004DCB")]
        [FieldOffset(Offset = "0x20")]
        public StencilType StencilTypeToUse;

        [Token(Token = "0x6005A10")]
        [Address(RVA = "0x1F4F320", Offset = "0x1F4DD20", VA = "0x181F4F320")]
        public HighlightSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A10 token=0x6005A10 RVA=0x1F4F320");
        }
    }

    [Token(Token = "0x4004DB1")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private float AmbientBlur;

    [Token(Token = "0x4004DB2")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Material AmbientMaterial;

    [Token(Token = "0x4004DB3")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private HighlightSettings[] _highlightSettings;

    [Token(Token = "0x4004DB4")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private AmbientDirectionalLight[] _additionalLights;

    [Token(Token = "0x4004DB5")]
    [FieldOffset(Offset = "0x40")]
    private CommandBufferManager _ambientBufferManager;

    [Token(Token = "0x4004DB6")]
    [FieldOffset(Offset = "0x0")]
    private static Mesh _quadMesh;

    [Token(Token = "0x4004DB7")]
    [FieldOffset(Offset = "0x8")]
    private static readonly Matrix4x4 MatrixIdentity;

    [Token(Token = "0x4004DB8")]
    [FieldOffset(Offset = "0x48")]
    private static readonly int _srcBlendID;

    [Token(Token = "0x4004DB9")]
    [FieldOffset(Offset = "0x4C")]
    private static readonly int _dstBlendID;

    [Token(Token = "0x4004DBA")]
    [FieldOffset(Offset = "0x50")]
    private static readonly int[] _idSha;

    [Token(Token = "0x4004DBB")]
    [FieldOffset(Offset = "0x58")]
    private static readonly int[] _idShb;

    [Token(Token = "0x4004DBC")]
    [FieldOffset(Offset = "0x60")]
    private static readonly int _idShc;

    [Token(Token = "0x4004DBD")]
    [FieldOffset(Offset = "0x64")]
    private static readonly int _stencilId;

    [Token(Token = "0x4004DBE")]
    [FieldOffset(Offset = "0x68")]
    private static readonly int _highlightMultiplier;

    [Token(Token = "0x4004DBF")]
    [FieldOffset(Offset = "0x6C")]
    private static readonly int _ambientBlur;

    [Token(Token = "0x4004DC0")]
    [FieldOffset(Offset = "0x48")]
    private MaterialPropertyBlock _mpb;

    [Token(Token = "0x6005A08")]
    [Address(RVA = "0x1F4D820", Offset = "0x1F4C220", VA = "0x181F4D820", Slot = "4")]
    protected override void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A08 token=0x6005A08 RVA=0x1F4D820");
    }

    [Token(Token = "0x6005A09")]
    [Address(RVA = "0x1F4D950", Offset = "0x1F4C350", VA = "0x181F4D950", Slot = "6")]
    public override void ManualOnRenderObject(Camera currentCamera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A09 token=0x6005A09 RVA=0x1F4D950");
    }

    [Token(Token = "0x6005A0A")]
    [Address(RVA = "0x1F4DB50", Offset = "0x1F4C550", VA = "0x181F4DB50")]
    private void UpdateAmbientBuffer(CommandBuffer ambientBuffer, Camera currentCamera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A0A token=0x6005A0A RVA=0x1F4DB50");
    }

    [Token(Token = "0x6005A0B")]
    [Address(RVA = "0x1F4E3B0", Offset = "0x1F4CDB0", VA = "0x181F4E3B0")]
    private new void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A0B token=0x6005A0B RVA=0x1F4E3B0");
    }

    [Token(Token = "0x6005A0C")]
    [Address(RVA = "0x1F4E3D0", Offset = "0x1F4CDD0", VA = "0x181F4E3D0")]
    public void SetSH(SphericalHarmonicsL2 sh)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A0C token=0x6005A0C RVA=0x1F4E3D0");
    }

    [Token(Token = "0x6005A0D")]
    [Address(RVA = "0x1F4EAE0", Offset = "0x1F4D4E0", VA = "0x181F4EAE0")]
    public static Mesh GetQuadMesh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A0D token=0x6005A0D RVA=0x1F4EAE0");
    }

    [Token(Token = "0x6005A0E")]
    [Address(RVA = "0x1F4EDA0", Offset = "0x1F4D7A0", VA = "0x181F4EDA0")]
    public AmbientHighlight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A0E token=0x6005A0E RVA=0x1F4EDA0");
    }

    [Token(Token = "0x6005A0F")]
    [Address(RVA = "0x1F4EF20", Offset = "0x1F4D920", VA = "0x181F4EF20")]
    static AmbientHighlight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A0F token=0x6005A0F RVA=0x1F4EF20");
    }
}
