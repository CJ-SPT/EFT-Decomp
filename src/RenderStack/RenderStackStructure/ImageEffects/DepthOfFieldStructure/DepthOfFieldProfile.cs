// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.DepthOfFieldStructure;

[Token(Token = "0x20000A6")]
[CreateAssetMenu(menuName = "RenderStack/Image Effects/Depth Of Field")]
public class DepthOfFieldProfile : ImageEffectProfile<DepthOfField>
{
    [Serializable]
    [Token(Token = "0x20000A7")]
    public struct Settings
    {
        [Token(Token = "0x4000535")]
        [FieldOffset(Offset = "0x0")]
        [SerializeField]
        private float _focalLength;

        [Token(Token = "0x4000536")]
        [FieldOffset(Offset = "0x4")]
        [SerializeField]
        private float _focalSize;

        [Token(Token = "0x4000537")]
        [FieldOffset(Offset = "0x8")]
        [SerializeField]
        private float _aperture;

        [Token(Token = "0x4000538")]
        [FieldOffset(Offset = "0xC")]
        [SerializeField]
        private float _maxBlurSize;

        [Token(Token = "0x4000539")]
        [FieldOffset(Offset = "0x10")]
        [SerializeField]
        private bool _highResolution;

        [Token(Token = "0x400053A")]
        [FieldOffset(Offset = "0x14")]
        [SerializeField]
        private EBlurType _blurType;

        [Token(Token = "0x400053B")]
        [FieldOffset(Offset = "0x18")]
        [SerializeField]
        private EBlurSampleCount _blurSampleCount;

        [Token(Token = "0x400053C")]
        [FieldOffset(Offset = "0x1C")]
        [SerializeField]
        private bool _nearBlur;

        [Token(Token = "0x400053D")]
        [FieldOffset(Offset = "0x20")]
        [SerializeField]
        private float _foregroundOverlap;

        [Token(Token = "0x400053E")]
        [FieldOffset(Offset = "0x24")]
        [SerializeField]
        private float _dx11BokehThreshold;

        [Token(Token = "0x400053F")]
        [FieldOffset(Offset = "0x28")]
        [SerializeField]
        private float _dx11SpawnHeuristic;

        [Token(Token = "0x4000540")]
        [FieldOffset(Offset = "0x30")]
        [SerializeField]
        private Texture2D _dx11BokehTexture;

        [Token(Token = "0x4000541")]
        [FieldOffset(Offset = "0x38")]
        [SerializeField]
        private float _dx11BokehScale;

        [Token(Token = "0x4000542")]
        [FieldOffset(Offset = "0x3C")]
        [SerializeField]
        private float _dx11BokehIntensity;

        [Token(Token = "0x170001FC")]
        public static Settings Default
        {
            [Token(Token = "0x6000498")]
            [Address(RVA = "0x4A9EFB0", Offset = "0x4A9D9B0", VA = "0x184A9EFB0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000498 token=0x6000498 RVA=0x4A9EFB0"); }
        }

        [Token(Token = "0x170001FD")]
        public float FocalLength
        {
            [Token(Token = "0x6000499")]
            [Address(RVA = "0xEAEAF0", Offset = "0xEAD4F0", VA = "0x180EAEAF0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000499 token=0x6000499 RVA=0xEAEAF0"); }
        }

        [Token(Token = "0x170001FE")]
        public float FocalSize
        {
            [Token(Token = "0x600049A")]
            [Address(RVA = "0xEAEB10", Offset = "0xEAD510", VA = "0x180EAEB10")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600049A token=0x600049A RVA=0xEAEB10"); }
        }

        [Token(Token = "0x170001FF")]
        public float Aperture
        {
            [Token(Token = "0x600049B")]
            [Address(RVA = "0xD6F200", Offset = "0xD6DC00", VA = "0x180D6F200")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600049B token=0x600049B RVA=0xD6F200"); }
        }

        [Token(Token = "0x17000200")]
        public float MaxBlurSize
        {
            [Token(Token = "0x600049C")]
            [Address(RVA = "0xBE4050", Offset = "0xBE2A50", VA = "0x180BE4050")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600049C token=0x600049C RVA=0xBE4050"); }
        }

        [Token(Token = "0x17000201")]
        public bool HighResolution
        {
            [Token(Token = "0x600049D")]
            [Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600049D token=0x600049D RVA=0x805030"); }
        }

        [Token(Token = "0x17000202")]
        public EBlurType EBlurType
        {
            [Token(Token = "0x600049E")]
            [Address(RVA = "0x871A20", Offset = "0x870420", VA = "0x180871A20")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600049E token=0x600049E RVA=0x871A20"); }
        }

        [Token(Token = "0x17000203")]
        public EBlurSampleCount EBlurSampleCount
        {
            [Token(Token = "0x600049F")]
            [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600049F token=0x600049F RVA=0x78F5F0"); }
        }

        [Token(Token = "0x17000204")]
        public bool NearBlur
        {
            [Token(Token = "0x60004A0")]
            [Address(RVA = "0x804E80", Offset = "0x803880", VA = "0x180804E80")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004A0 token=0x60004A0 RVA=0x804E80"); }
        }

        [Token(Token = "0x17000205")]
        public float ForegroundOverlap
        {
            [Token(Token = "0x60004A1")]
            [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004A1 token=0x60004A1 RVA=0x7D5CA0"); }
        }

        [Token(Token = "0x17000206")]
        public float Dx11BokehThreshold
        {
            [Token(Token = "0x60004A2")]
            [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004A2 token=0x60004A2 RVA=0x8CD1E0"); }
        }

        [Token(Token = "0x17000207")]
        public float Dx11SpawnHeuristic
        {
            [Token(Token = "0x60004A3")]
            [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004A3 token=0x60004A3 RVA=0x8BCB50"); }
        }

        [Token(Token = "0x17000208")]
        public Texture2D Dx11BokehTexture
        {
            [Token(Token = "0x60004A4")]
            [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004A4 token=0x60004A4 RVA=0x78C440"); }
        }

        [Token(Token = "0x17000209")]
        public float Dx11BokehScale
        {
            [Token(Token = "0x60004A5")]
            [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004A5 token=0x60004A5 RVA=0x715F00"); }
        }

        [Token(Token = "0x1700020A")]
        public float Dx11BokehIntensity
        {
            [Token(Token = "0x60004A6")]
            [Address(RVA = "0x715F20", Offset = "0x714920", VA = "0x180715F20")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004A6 token=0x60004A6 RVA=0x715F20"); }
        }
    }

    [Token(Token = "0x4000532")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Shader _dofHdrShader;

    [Token(Token = "0x4000533")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Shader _dx11BokehShader;

    [Token(Token = "0x4000534")]
    [FieldOffset(Offset = "0x38")]
    [Space]
    [SerializeField]
    private Settings _settings;

    [Token(Token = "0x170001F9")]
    public Shader DofHdrShader
    {
        [Token(Token = "0x6000493")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000493 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._dofHdrShader;
        }
    }

    [Token(Token = "0x170001FA")]
    public Shader Dx11BokehShader
    {
        [Token(Token = "0x6000494")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06000494 nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._dx11BokehShader;
        }
    }

    [Token(Token = "0x170001FB")]
    public Settings GetSettings
    {
        [Token(Token = "0x6000495")]
        [Address(RVA = "0x4A9EE00", Offset = "0x4A9D800", VA = "0x184A9EE00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000495 token=0x6000495 RVA=0x4A9EE00"); }
    }

    [Token(Token = "0x6000496")]
    [Address(RVA = "0x4A9EE30", Offset = "0x4A9D830", VA = "0x184A9EE30", Slot = "6")]
    protected override DepthOfField CreateInternal(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000496 token=0x6000496 RVA=0x4A9EE30");
    }

    [Token(Token = "0x6000497")]
    [Address(RVA = "0x4A9EEA0", Offset = "0x4A9D8A0", VA = "0x184A9EEA0")]
    public DepthOfFieldProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000497 token=0x6000497 RVA=0x4A9EEA0");
    }
}
