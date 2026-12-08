// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Data;
using RenderStackStructure.ImageEffects.DepthOfFieldStructure;
using UnityEngine;

[Token(Token = "0x2000A58")]
public class DepthOfFieldController : IDepthOfField, IDisposable
{
    [Serializable]
    [Token(Token = "0x2000A59")]
    public class Settings
    {
        [Token(Token = "0x4003D16")]
        [FieldOffset(Offset = "0x10")]
        [SerializeField]
        private bool _enabled;

        [Token(Token = "0x4003D17")]
        [FieldOffset(Offset = "0x11")]
        [SerializeField]
        private bool _overrideFromGraphics;

        [Token(Token = "0x4003D18")]
        [FieldOffset(Offset = "0x14")]
        [SerializeField]
        private float _focalDistance;

        [Token(Token = "0x4003D19")]
        [FieldOffset(Offset = "0x18")]
        [SerializeField]
        private float _focalSize;

        [Token(Token = "0x4003D1A")]
        [FieldOffset(Offset = "0x1C")]
        [SerializeField]
        private float _aperture;

        [Token(Token = "0x4003D1B")]
        [FieldOffset(Offset = "0x20")]
        [SerializeField]
        private EBlurType _defocusType;

        [Token(Token = "0x4003D1C")]
        [FieldOffset(Offset = "0x24")]
        [SerializeField]
        private EBlurSampleCount _sampleCount;

        [Token(Token = "0x4003D1D")]
        [FieldOffset(Offset = "0x28")]
        [SerializeField]
        private float _maxBlurDistance;

        [Token(Token = "0x4003D1E")]
        [FieldOffset(Offset = "0x2C")]
        [SerializeField]
        private bool _highResolution;

        [Token(Token = "0x4003D1F")]
        [FieldOffset(Offset = "0x2D")]
        [SerializeField]
        private bool _nearBlur;

        [Token(Token = "0x4003D20")]
        [FieldOffset(Offset = "0x30")]
        [SerializeField]
        private float _overlapSize;

        [Token(Token = "0x17000B74")]
        public bool Enabled
        {
            [Token(Token = "0x6004952")]
            [Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030")]
            get
            {
                // Reimplemented token=0x06004952 nativeRVA=0x805030.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._enabled;
            }
            [Token(Token = "0x6004953")]
            [Address(RVA = "0x805040", Offset = "0x803A40", VA = "0x180805040")]
            set
            {
                // Reimplemented token=0x06004953 nativeRVA=0x805040.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this._enabled = value;
            }
        }

        [Token(Token = "0x17000B75")]
        public bool OverrideFromGraphics
        {
            [Token(Token = "0x6004954")]
            [Address(RVA = "0xDBB600", Offset = "0xDBA000", VA = "0x180DBB600")]
            get
            {
                // Reimplemented token=0x06004954 nativeRVA=0xDBB600.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._overrideFromGraphics;
            }
            [Token(Token = "0x6004955")]
            [Address(RVA = "0xF0A6B0", Offset = "0xF090B0", VA = "0x180F0A6B0")]
            set
            {
                // Reimplemented token=0x06004955 nativeRVA=0xF0A6B0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this._overrideFromGraphics = value;
            }
        }

        [Token(Token = "0x17000B76")]
        public float FocalDistance
        {
            [Token(Token = "0x6004956")]
            [Address(RVA = "0xA52A40", Offset = "0xA51440", VA = "0x180A52A40")]
            get
            {
                // Reimplemented token=0x06004956 nativeRVA=0xA52A40.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._focalDistance;
            }
            [Token(Token = "0x6004957")]
            [Address(RVA = "0xA52A50", Offset = "0xA51450", VA = "0x180A52A50")]
            set
            {
                // Reimplemented token=0x06004957 nativeRVA=0xA52A50.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this._focalDistance = value;
            }
        }

        [Token(Token = "0x17000B77")]
        public float FocalSize
        {
            [Token(Token = "0x6004958")]
            [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90")]
            get
            {
                // Reimplemented token=0x06004958 nativeRVA=0x8B9A90.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._focalSize;
            }
            [Token(Token = "0x6004959")]
            [Address(RVA = "0x8B9AA0", Offset = "0x8B84A0", VA = "0x1808B9AA0")]
            set
            {
                // Reimplemented token=0x06004959 nativeRVA=0x8B9AA0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this._focalSize = value;
            }
        }

        [Token(Token = "0x17000B78")]
        public float Aperture
        {
            [Token(Token = "0x600495A")]
            [Address(RVA = "0x8ADD10", Offset = "0x8AC710", VA = "0x1808ADD10")]
            get
            {
                // Reimplemented token=0x0600495A nativeRVA=0x8ADD10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._aperture;
            }
            [Token(Token = "0x600495B")]
            [Address(RVA = "0xE16D00", Offset = "0xE15700", VA = "0x180E16D00")]
            set
            {
                // Reimplemented token=0x0600495B nativeRVA=0xE16D00.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this._aperture = value;
            }
        }

        [Token(Token = "0x17000B79")]
        public EBlurType DefocusType
        {
            [Token(Token = "0x600495C")]
            [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
            get
            {
                // Reimplemented token=0x0600495C nativeRVA=0x8093C0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._defocusType;
            }
            [Token(Token = "0x600495D")]
            [Address(RVA = "0x8093D0", Offset = "0x807DD0", VA = "0x1808093D0")]
            set
            {
                // Reimplemented token=0x0600495D nativeRVA=0x8093D0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this._defocusType = value;
            }
        }

        [Token(Token = "0x17000B7A")]
        public EBlurSampleCount SampleCount
        {
            [Token(Token = "0x600495E")]
            [Address(RVA = "0x70EAE0", Offset = "0x70D4E0", VA = "0x18070EAE0")]
            get
            {
                // Reimplemented token=0x0600495E nativeRVA=0x70EAE0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._sampleCount;
            }
            [Token(Token = "0x600495F")]
            [Address(RVA = "0x871A40", Offset = "0x870440", VA = "0x180871A40")]
            set
            {
                // Reimplemented token=0x0600495F nativeRVA=0x871A40.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this._sampleCount = value;
            }
        }

        [Token(Token = "0x17000B7B")]
        public float MaxBlurDistance
        {
            [Token(Token = "0x6004960")]
            [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50")]
            get
            {
                // Reimplemented token=0x06004960 nativeRVA=0x8BCB50.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._maxBlurDistance;
            }
            [Token(Token = "0x6004961")]
            [Address(RVA = "0x8BCB60", Offset = "0x8BB560", VA = "0x1808BCB60")]
            set
            {
                // Reimplemented token=0x06004961 nativeRVA=0x8BCB60.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this._maxBlurDistance = value;
            }
        }

        [Token(Token = "0x17000B7C")]
        public bool HighResolution
        {
            [Token(Token = "0x6004962")]
            [Address(RVA = "0xDACED0", Offset = "0xDAB8D0", VA = "0x180DACED0")]
            get
            {
                // Reimplemented token=0x06004962 nativeRVA=0xDACED0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._highResolution;
            }
            [Token(Token = "0x6004963")]
            [Address(RVA = "0xE2FEF0", Offset = "0xE2E8F0", VA = "0x180E2FEF0")]
            set
            {
                // Reimplemented token=0x06004963 nativeRVA=0xE2FEF0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this._highResolution = value;
            }
        }

        [Token(Token = "0x17000B7D")]
        public bool NearBlur
        {
            [Token(Token = "0x6004964")]
            [Address(RVA = "0x1BD01C0", Offset = "0x1BCEBC0", VA = "0x181BD01C0")]
            get
            {
                // Reimplemented token=0x06004964 nativeRVA=0x1BD01C0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._nearBlur;
            }
            [Token(Token = "0x6004965")]
            [Address(RVA = "0x1DD7B30", Offset = "0x1DD6530", VA = "0x181DD7B30")]
            set
            {
                // Reimplemented token=0x06004965 nativeRVA=0x1DD7B30.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this._nearBlur = value;
            }
        }

        [Token(Token = "0x17000B7E")]
        public float OverlapSize
        {
            [Token(Token = "0x6004966")]
            [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510")]
            get
            {
                // Reimplemented token=0x06004966 nativeRVA=0x8AF510.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._overlapSize;
            }
            [Token(Token = "0x6004967")]
            [Address(RVA = "0x8AF520", Offset = "0x8ADF20", VA = "0x1808AF520")]
            set
            {
                // Reimplemented token=0x06004967 nativeRVA=0x8AF520.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this._overlapSize = value;
            }
        }

        [Token(Token = "0x6004968")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Settings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004968 token=0x6004968 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x4003D12")]
    [FieldOffset(Offset = "0x10")]
    private readonly RenderStackStructure.Data.CameraType _cameraType;

    [Token(Token = "0x4003D13")]
    [FieldOffset(Offset = "0x18")]
    private readonly Settings _settings;

    [Token(Token = "0x4003D14")]
    [FieldOffset(Offset = "0x20")]
    private DepthOfField _effect;

    [Token(Token = "0x4003D15")]
    [FieldOffset(Offset = "0x28")]
    private bool _enabled;

    [Token(Token = "0x17000B73")]
    public bool Enabled
    {
        [Token(Token = "0x6004948")]
        [Address(RVA = "0x1DD7190", Offset = "0x1DD5B90", VA = "0x181DD7190", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004948 token=0x6004948 RVA=0x1DD7190"); }
        [Token(Token = "0x6004949")]
        [Address(RVA = "0x1DD71E0", Offset = "0x1DD5BE0", VA = "0x181DD71E0", Slot = "5")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004949 token=0x6004949 RVA=0x1DD71E0"); }
    }

    [Token(Token = "0x600494A")]
    [Address(RVA = "0x1DD7200", Offset = "0x1DD5C00", VA = "0x181DD7200")]
    public DepthOfFieldController(Settings settings, RenderStackStructure.Data.CameraType cameraType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600494A token=0x600494A RVA=0x1DD7200");
    }

    [Token(Token = "0x600494B")]
    [Address(RVA = "0x1DD73E0", Offset = "0x1DD5DE0", VA = "0x181DD73E0", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600494B token=0x600494B RVA=0x1DD73E0");
    }

    [Token(Token = "0x600494C")]
    [Address(RVA = "0x1DD74D0", Offset = "0x1DD5ED0", VA = "0x181DD74D0")]
    public void Initialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600494C token=0x600494C RVA=0x1DD74D0");
    }

    [Token(Token = "0x600494D")]
    [Address(RVA = "0x1DD7580", Offset = "0x1DD5F80", VA = "0x181DD7580", Slot = "6")]
    public void SetFocalLength(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600494D token=0x600494D RVA=0x1DD7580");
    }

    [Token(Token = "0x600494E")]
    [Address(RVA = "0x1DD7630", Offset = "0x1DD6030", VA = "0x181DD7630")]
    public void Apply(bool isOn)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600494E token=0x600494E RVA=0x1DD7630");
    }

    [Token(Token = "0x600494F")]
    [Address(RVA = "0x1DD7770", Offset = "0x1DD6170", VA = "0x181DD7770")]
    private void OnDepthOfFieldChanged(bool enabled, bool nightVisionEnabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600494F token=0x600494F RVA=0x1DD7770");
    }

    [Token(Token = "0x6004950")]
    [Address(RVA = "0x1DD7790", Offset = "0x1DD6190", VA = "0x181DD7790")]
    private void ApplyProperties(bool enabled, bool applied)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004950 token=0x6004950 RVA=0x1DD7790");
    }

    [Token(Token = "0x6004951")]
    [Address(RVA = "0x1DD79F0", Offset = "0x1DD63F0", VA = "0x181DD79F0")]
    private void Apply(Settings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004951 token=0x6004951 RVA=0x1DD79F0");
    }
}
