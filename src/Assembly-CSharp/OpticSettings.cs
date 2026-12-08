// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.CameraControl;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using RenderStackStructure.ImageEffects.PhotographicTonemapperStructure;
using UnityEngine;

[Token(Token = "0x2000DF0")]
public sealed class OpticSettings : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x2000DF1")]
    public sealed class AimModule
    {
        [Token(Token = "0x40054E3")]
        [FieldOffset(Offset = "0x10")]
        [SerializeField]
        private Mesh _mesh;

        [Token(Token = "0x40054E4")]
        [FieldOffset(Offset = "0x18")]
        [SerializeField]
        private Vector3 _position;

        [Token(Token = "0x40054E5")]
        [FieldOffset(Offset = "0x24")]
        [SerializeField]
        private Vector3 _rotation;

        [Token(Token = "0x40054E6")]
        [FieldOffset(Offset = "0x30")]
        [SerializeField]
        private float _scale;

        [Token(Token = "0x17000E62")]
        public Mesh Mesh
        {
            [Token(Token = "0x6005EDF")]
            [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
            get
            {
                // Reimplemented token=0x06005EDF nativeRVA=0x747140.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._mesh;
            }
        }

        [Token(Token = "0x17000E63")]
        public Vector3 Position
        {
            [Token(Token = "0x6005EE0")]
            [Address(RVA = "0xE833D0", Offset = "0xE81DD0", VA = "0x180E833D0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005EE0 token=0x6005EE0 RVA=0xE833D0"); }
        }

        [Token(Token = "0x17000E64")]
        public Vector3 Rotation
        {
            [Token(Token = "0x6005EE1")]
            [Address(RVA = "0x75CC30", Offset = "0x75B630", VA = "0x18075CC30")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005EE1 token=0x6005EE1 RVA=0x75CC30"); }
        }

        [Token(Token = "0x17000E65")]
        public float Scale
        {
            [Token(Token = "0x6005EE2")]
            [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510")]
            get
            {
                // Reimplemented token=0x06005EE2 nativeRVA=0x8AF510.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._scale;
            }
        }

        [Token(Token = "0x6005EE3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public AimModule()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005EE3 token=0x6005EE3 RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x2000DF2")]
    public sealed class CameraModule : IScopeCameraData, IAdjustableOpticData
    {
        [Serializable]
        [Token(Token = "0x2000DF3")]
        public sealed class Discrete
        {
            [Token(Token = "0x40054F1")]
            [FieldOffset(Offset = "0x10")]
            [SerializeField]
            private float _fieldOfView;

            [Token(Token = "0x17000E74")]
            public float FieldOfView
            {
                [Token(Token = "0x6005EFC")]
                [Address(RVA = "0x7262B0", Offset = "0x724CB0", VA = "0x1807262B0")]
                get
                {
                    // Reimplemented token=0x06005EFC nativeRVA=0x7262B0.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this._fieldOfView;
                }
                [Token(Token = "0x6005EFD")]
                [Address(RVA = "0x7262C0", Offset = "0x724CC0", VA = "0x1807262C0")]
                internal set
                {
                    // Reimplemented token=0x06005EFD nativeRVA=0x7262C0.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    this._fieldOfView = value;
                }
            }

            [Token(Token = "0x6005EFE")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public Discrete()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005EFE token=0x6005EFE RVA=0x6C2000");
            }
        }

        [Serializable]
        [Token(Token = "0x2000DF4")]
        public sealed class Adjustable
        {
            [Token(Token = "0x40054F2")]
            [FieldOffset(Offset = "0x10")]
            [SerializeField]
            private Vector3 _minMaxFieldOfView;

            [Token(Token = "0x40054F3")]
            [FieldOffset(Offset = "0x20")]
            [SerializeField]
            private AnimationCurve _fieldOfViewCurve;

            [Token(Token = "0x40054F4")]
            [FieldOffset(Offset = "0x28")]
            [SerializeField]
            private AnimationCurve _reticleBlendCurve;

            [Token(Token = "0x40054F5")]
            [FieldOffset(Offset = "0x30")]
            [SerializeField]
            private float _zoomSensitivity;

            [Token(Token = "0x40054F6")]
            [FieldOffset(Offset = "0x34")]
            [SerializeField]
            private float _adjustableOpticSensitivity;

            [Token(Token = "0x40054F7")]
            [FieldOffset(Offset = "0x38")]
            [SerializeField]
            private float _adjustableOpticSensitivityMax;

            [Token(Token = "0x40054F8")]
            [FieldOffset(Offset = "0x40")]
            [SerializeField]
            private ScopeZoomHandler _scopeZoomHandler;

            [Token(Token = "0x17000E75")]
            public Vector3 MinMaxFieldOfView
            {
                [Token(Token = "0x6005EFF")]
                [Address(RVA = "0xBDCA10", Offset = "0xBDB410", VA = "0x180BDCA10")]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005EFF token=0x6005EFF RVA=0xBDCA10"); }
                [Token(Token = "0x6005F00")]
                [Address(RVA = "0x8220F0", Offset = "0x820AF0", VA = "0x1808220F0")]
                internal set
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F00 token=0x6005F00 RVA=0x8220F0");
                }
            }

            [Token(Token = "0x17000E76")]
            public AnimationCurve FieldOfViewCurve
            {
                [Token(Token = "0x6005F01")]
                [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
                get
                {
                    // Reimplemented token=0x06005F01 nativeRVA=0x710A10.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this._fieldOfViewCurve;
                }
                [Token(Token = "0x6005F02")]
                [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
                internal set
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F02 token=0x6005F02 RVA=0x710A20");
                }
            }

            [Token(Token = "0x17000E77")]
            public AnimationCurve ReticleBlendCurve
            {
                [Token(Token = "0x6005F03")]
                [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
                get
                {
                    // Reimplemented token=0x06005F03 nativeRVA=0x7246A0.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this._reticleBlendCurve;
                }
                [Token(Token = "0x6005F04")]
                [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
                internal set
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F04 token=0x6005F04 RVA=0x7246B0");
                }
            }

            [Token(Token = "0x17000E78")]
            public float ZoomSensitivity
            {
                [Token(Token = "0x6005F05")]
                [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510")]
                get
                {
                    // Reimplemented token=0x06005F05 nativeRVA=0x8AF510.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this._zoomSensitivity;
                }
                [Token(Token = "0x6005F06")]
                [Address(RVA = "0x8AF520", Offset = "0x8ADF20", VA = "0x1808AF520")]
                internal set
                {
                    // Reimplemented token=0x06005F06 nativeRVA=0x8AF520.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    this._zoomSensitivity = value;
                }
            }

            [Token(Token = "0x17000E79")]
            public float AdjustableOpticSensitivity
            {
                [Token(Token = "0x6005F07")]
                [Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970")]
                get
                {
                    // Reimplemented token=0x06005F07 nativeRVA=0xCE5970.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this._adjustableOpticSensitivity;
                }
                [Token(Token = "0x6005F08")]
                [Address(RVA = "0xE7E640", Offset = "0xE7D040", VA = "0x180E7E640")]
                internal set
                {
                    // Reimplemented token=0x06005F08 nativeRVA=0xE7E640.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    this._adjustableOpticSensitivity = value;
                }
            }

            [Token(Token = "0x17000E7A")]
            public float AdjustableOpticSensitivityMax
            {
                [Token(Token = "0x6005F09")]
                [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
                get
                {
                    // Reimplemented token=0x06005F09 nativeRVA=0x715F00.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this._adjustableOpticSensitivityMax;
                }
                [Token(Token = "0x6005F0A")]
                [Address(RVA = "0x715F10", Offset = "0x714910", VA = "0x180715F10")]
                internal set
                {
                    // Reimplemented token=0x06005F0A nativeRVA=0x715F10.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    this._adjustableOpticSensitivityMax = value;
                }
            }

            [Token(Token = "0x17000E7B")]
            public ScopeZoomHandler ScopeZoomHandler
            {
                [Token(Token = "0x6005F0B")]
                [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
                get
                {
                    // Reimplemented token=0x06005F0B nativeRVA=0x7397A0.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this._scopeZoomHandler;
                }
                [Token(Token = "0x6005F0C")]
                [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0")]
                internal set
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F0C token=0x6005F0C RVA=0x7397B0");
                }
            }

            [Token(Token = "0x6005F0D")]
            [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0")]
            public void SetHandler(ScopeZoomHandler handler)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F0D token=0x6005F0D RVA=0x7397B0");
            }

            [Token(Token = "0x6005F0E")]
            [Address(RVA = "0x1FFB5D0", Offset = "0x1FF9FD0", VA = "0x181FFB5D0")]
            public Adjustable()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F0E token=0x6005F0E RVA=0x1FFB5D0");
            }
        }

        [Token(Token = "0x40054E7")]
        [FieldOffset(Offset = "0x10")]
        [SerializeField]
        private bool _isAdjustableOptic;

        [Token(Token = "0x40054E8")]
        [FieldOffset(Offset = "0x14")]
        [SerializeField]
        private float _nearClipPlane;

        [Token(Token = "0x40054E9")]
        [FieldOffset(Offset = "0x18")]
        [SerializeField]
        private float _farClipPlane;

        [Token(Token = "0x40054EA")]
        [FieldOffset(Offset = "0x1C")]
        [SerializeField]
        private bool _opticCullingMask;

        [Token(Token = "0x40054EB")]
        [FieldOffset(Offset = "0x20")]
        [SerializeField]
        private float _opticCullingMaskScale;

        [Token(Token = "0x40054EC")]
        [FieldOffset(Offset = "0x24")]
        [SerializeField]
        private bool _cameraLodBiasController;

        [Token(Token = "0x40054ED")]
        [FieldOffset(Offset = "0x28")]
        [SerializeField]
        private float _lodBiasFactor;

        [Token(Token = "0x40054EE")]
        [FieldOffset(Offset = "0x2C")]
        [SerializeField]
        [Range(0f, 1f)]
        private float _depthBias;

        [Token(Token = "0x40054EF")]
        [FieldOffset(Offset = "0x30")]
        [SerializeField]
        private Discrete _discrete;

        [Token(Token = "0x40054F0")]
        [FieldOffset(Offset = "0x38")]
        [SerializeField]
        private Adjustable _adjustable;

        [Token(Token = "0x17000E66")]
        public bool IsAdjustableOptic
        {
            [Token(Token = "0x6005EE4")]
            [Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030", Slot = "12")]
            get
            {
                // Reimplemented token=0x06005EE4 nativeRVA=0x805030.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._isAdjustableOptic;
            }
            [Token(Token = "0x6005EE5")]
            [Address(RVA = "0x805040", Offset = "0x803A40", VA = "0x180805040")]
            private set
            {
                // Reimplemented token=0x06005EE5 nativeRVA=0x805040.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this._isAdjustableOptic = value;
            }
        }

        [Token(Token = "0x17000E67")]
        public float NearClipPlane
        {
            [Token(Token = "0x6005EE6")]
            [Address(RVA = "0xA52A40", Offset = "0xA51440", VA = "0x180A52A40", Slot = "5")]
            get
            {
                // Reimplemented token=0x06005EE6 nativeRVA=0xA52A40.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._nearClipPlane;
            }
            [Token(Token = "0x6005EE7")]
            [Address(RVA = "0xA52A50", Offset = "0xA51450", VA = "0x180A52A50")]
            private set
            {
                // Reimplemented token=0x06005EE7 nativeRVA=0xA52A50.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this._nearClipPlane = value;
            }
        }

        [Token(Token = "0x17000E68")]
        public float FarClipPlane
        {
            [Token(Token = "0x6005EE8")]
            [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90", Slot = "6")]
            get
            {
                // Reimplemented token=0x06005EE8 nativeRVA=0x8B9A90.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._farClipPlane;
            }
            [Token(Token = "0x6005EE9")]
            [Address(RVA = "0x8B9AA0", Offset = "0x8B84A0", VA = "0x1808B9AA0")]
            private set
            {
                // Reimplemented token=0x06005EE9 nativeRVA=0x8B9AA0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this._farClipPlane = value;
            }
        }

        [Token(Token = "0x17000E69")]
        public bool OpticCullingMask
        {
            [Token(Token = "0x6005EEA")]
            [Address(RVA = "0x804E80", Offset = "0x803880", VA = "0x180804E80", Slot = "7")]
            get
            {
                // Reimplemented token=0x06005EEA nativeRVA=0x804E80.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._opticCullingMask;
            }
            [Token(Token = "0x6005EEB")]
            [Address(RVA = "0x804E90", Offset = "0x803890", VA = "0x180804E90")]
            private set
            {
                // Reimplemented token=0x06005EEB nativeRVA=0x804E90.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this._opticCullingMask = value;
            }
        }

        [Token(Token = "0x17000E6A")]
        public float OpticCullingMaskScale
        {
            [Token(Token = "0x6005EEC")]
            [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0", Slot = "8")]
            get
            {
                // Reimplemented token=0x06005EEC nativeRVA=0x7D5CA0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._opticCullingMaskScale;
            }
            [Token(Token = "0x6005EED")]
            [Address(RVA = "0x7D5CB0", Offset = "0x7D46B0", VA = "0x1807D5CB0")]
            private set
            {
                // Reimplemented token=0x06005EED nativeRVA=0x7D5CB0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this._opticCullingMaskScale = value;
            }
        }

        [Token(Token = "0x17000E6B")]
        public bool CameraLodBiasController
        {
            [Token(Token = "0x6005EEE")]
            [Address(RVA = "0x6C3560", Offset = "0x6C1F60", VA = "0x1806C3560", Slot = "9")]
            get
            {
                // Reimplemented token=0x06005EEE nativeRVA=0x6C3560.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._cameraLodBiasController;
            }
            [Token(Token = "0x6005EEF")]
            [Address(RVA = "0x6C3570", Offset = "0x6C1F70", VA = "0x1806C3570")]
            private set
            {
                // Reimplemented token=0x06005EEF nativeRVA=0x6C3570.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this._cameraLodBiasController = value;
            }
        }

        [Token(Token = "0x17000E6C")]
        public float LodBiasFactor
        {
            [Token(Token = "0x6005EF0")]
            [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50", Slot = "10")]
            get
            {
                // Reimplemented token=0x06005EF0 nativeRVA=0x8BCB50.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._lodBiasFactor;
            }
            [Token(Token = "0x6005EF1")]
            [Address(RVA = "0x8BCB60", Offset = "0x8BB560", VA = "0x1808BCB60")]
            private set
            {
                // Reimplemented token=0x06005EF1 nativeRVA=0x8BCB60.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this._lodBiasFactor = value;
            }
        }

        [Token(Token = "0x17000E6D")]
        public float DepthBias
        {
            [Token(Token = "0x6005EF2")]
            [Address(RVA = "0x8E9200", Offset = "0x8E7C00", VA = "0x1808E9200", Slot = "11")]
            get
            {
                // Reimplemented token=0x06005EF2 nativeRVA=0x8E9200.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._depthBias;
            }
            [Token(Token = "0x6005EF3")]
            [Address(RVA = "0x8E9210", Offset = "0x8E7C10", VA = "0x1808E9210")]
            set
            {
                // Reimplemented token=0x06005EF3 nativeRVA=0x8E9210.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this._depthBias = value;
            }
        }

        [Token(Token = "0x17000E6E")]
        public Discrete DiscreteSettings
        {
            [Token(Token = "0x6005EF4")]
            [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
            get
            {
                // Reimplemented token=0x06005EF4 nativeRVA=0x78C440.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._discrete;
            }
        }

        [Token(Token = "0x17000E6F")]
        public Adjustable AdjustableSettings
        {
            [Token(Token = "0x6005EF5")]
            [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
            get
            {
                // Reimplemented token=0x06005EF5 nativeRVA=0x72C150.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._adjustable;
            }
        }

        [Token(Token = "0x17000E70")]
        private Vector3 EFT_002EInventoryLogic_002EIAdjustableOpticData_002EMinMaxFov
        {
            [Token(Token = "0x6005EF6")]
            [Address(RVA = "0x1FFB0C0", Offset = "0x1FF9AC0", VA = "0x181FFB0C0", Slot = "13")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005EF6 token=0x6005EF6 RVA=0x1FFB0C0"); }
        }

        [Token(Token = "0x17000E71")]
        private float EFT_002EInventoryLogic_002EIAdjustableOpticData_002EZoomSensitivity
        {
            [Token(Token = "0x6005EF7")]
            [Address(RVA = "0x1FFB0F0", Offset = "0x1FF9AF0", VA = "0x181FFB0F0", Slot = "14")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005EF7 token=0x6005EF7 RVA=0x1FFB0F0"); }
        }

        [Token(Token = "0x17000E72")]
        private float EFT_002EInventoryLogic_002EIAdjustableOpticData_002EAdjustableOpticSensitivity
        {
            [Token(Token = "0x6005EF8")]
            [Address(RVA = "0x1FFB110", Offset = "0x1FF9B10", VA = "0x181FFB110", Slot = "15")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005EF8 token=0x6005EF8 RVA=0x1FFB110"); }
        }

        [Token(Token = "0x17000E73")]
        private float EFT_002EInventoryLogic_002EIAdjustableOpticData_002EAdjustableOpticSensitivityMax
        {
            [Token(Token = "0x6005EF9")]
            [Address(RVA = "0x1FFB130", Offset = "0x1FF9B30", VA = "0x181FFB130", Slot = "16")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005EF9 token=0x6005EF9 RVA=0x1FFB130"); }
        }

        [Token(Token = "0x6005EFA")]
        [Address(RVA = "0x1FFB150", Offset = "0x1FF9B50", VA = "0x181FFB150")]
        public void Bind(CameraModule module)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005EFA token=0x6005EFA RVA=0x1FFB150");
        }

        [Token(Token = "0x6005EFB")]
        [Address(RVA = "0x1FFB3A0", Offset = "0x1FF9DA0", VA = "0x181FFB3A0")]
        public CameraModule()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005EFB token=0x6005EFB RVA=0x1FFB3A0");
        }
    }

    [Serializable]
    [Token(Token = "0x2000DF5")]
    public sealed class NightVisionModule : INightVisionComponentTemplate
    {
        [Token(Token = "0x40054F9")]
        [FieldOffset(Offset = "0x10")]
        [SerializeField]
        private bool _isEnabled;

        [Token(Token = "0x40054FA")]
        [FieldOffset(Offset = "0x14")]
        [SerializeField]
        private float _intensity;

        [Token(Token = "0x40054FB")]
        [FieldOffset(Offset = "0x18")]
        [SerializeField]
        private float _noiseIntensity;

        [Token(Token = "0x40054FC")]
        [FieldOffset(Offset = "0x1C")]
        [SerializeField]
        private float _noiseScale;

        [Token(Token = "0x40054FD")]
        [FieldOffset(Offset = "0x20")]
        [SerializeField]
        private Color _color;

        [Token(Token = "0x40054FE")]
        [FieldOffset(Offset = "0x30")]
        [SerializeField]
        private float _diffuseIntensity;

        [Token(Token = "0x17000E7C")]
        public bool IsEnabled
        {
            [Token(Token = "0x6005F0F")]
            [Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030")]
            get
            {
                // Reimplemented token=0x06005F0F nativeRVA=0x805030.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._isEnabled;
            }
        }

        [Token(Token = "0x17000E7D")]
        private float EFT_002EInventoryLogic_002EINightVisionComponentTemplate_002EIntensity
        {
            [Token(Token = "0x6005F10")]
            [Address(RVA = "0xA52A40", Offset = "0xA51440", VA = "0x180A52A40", Slot = "4")]
            get
            {
                // Reimplemented token=0x06005F10 nativeRVA=0xA52A40.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._intensity;
            }
        }

        [Token(Token = "0x17000E7E")]
        private NightVisionComponent.EMask EFT_002EInventoryLogic_002EINightVisionComponentTemplate_002EMask
        {
            [Token(Token = "0x6005F11")]
            [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "5")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F11 token=0x6005F11 RVA=0x6C36F0"); }
        }

        [Token(Token = "0x17000E7F")]
        private float EFT_002EInventoryLogic_002EINightVisionComponentTemplate_002EMaskSize
        {
            [Token(Token = "0x6005F12")]
            [Address(RVA = "0x13775C0", Offset = "0x1375FC0", VA = "0x1813775C0", Slot = "6")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F12 token=0x6005F12 RVA=0x13775C0"); }
        }

        [Token(Token = "0x17000E80")]
        private float EFT_002EInventoryLogic_002EINightVisionComponentTemplate_002ENoiseIntensity
        {
            [Token(Token = "0x6005F13")]
            [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90", Slot = "7")]
            get
            {
                // Reimplemented token=0x06005F13 nativeRVA=0x8B9A90.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._noiseIntensity;
            }
        }

        [Token(Token = "0x17000E81")]
        private float EFT_002EInventoryLogic_002EINightVisionComponentTemplate_002ENoiseScale
        {
            [Token(Token = "0x6005F14")]
            [Address(RVA = "0x8ADD10", Offset = "0x8AC710", VA = "0x1808ADD10", Slot = "8")]
            get
            {
                // Reimplemented token=0x06005F14 nativeRVA=0x8ADD10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._noiseScale;
            }
        }

        [Token(Token = "0x17000E82")]
        private Color32 EFT_002EInventoryLogic_002EINightVisionComponentTemplate_002EColor
        {
            [Token(Token = "0x6005F15")]
            [Address(RVA = "0x1FFB700", Offset = "0x1FFA100", VA = "0x181FFB700", Slot = "9")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F15 token=0x6005F15 RVA=0x1FFB700"); }
        }

        [Token(Token = "0x17000E83")]
        private float EFT_002EInventoryLogic_002EINightVisionComponentTemplate_002EDiffuseIntensity
        {
            [Token(Token = "0x6005F16")]
            [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510", Slot = "10")]
            get
            {
                // Reimplemented token=0x06005F16 nativeRVA=0x8AF510.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._diffuseIntensity;
            }
        }

        [Token(Token = "0x6005F17")]
        [Address(RVA = "0x1FFB720", Offset = "0x1FFA120", VA = "0x181FFB720")]
        public NightVisionModule()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F17 token=0x6005F17 RVA=0x1FFB720");
        }
    }

    [Serializable]
    [Token(Token = "0x2000DF6")]
    public sealed class ThermalVisionModule : IThermalVisionComponentTemplate
    {
        [Serializable]
        [Token(Token = "0x2000DF7")]
        public sealed class RampPaletteSettings
        {
            [Token(Token = "0x4005512")]
            [FieldOffset(Offset = "0x10")]
            [SerializeField]
            private List<RampTexPalletteConnector> _connectors;

            [Token(Token = "0x17000E9B")]
            public IReadOnlyList<RampTexPalletteConnector> Connectors
            {
                [Token(Token = "0x6005F30")]
                [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F30 token=0x6005F30 RVA=0x747140"); }
            }

            [Token(Token = "0x6005F31")]
            [Address(RVA = "0x1FFBB00", Offset = "0x1FFA500", VA = "0x181FFBB00")]
            public RampPaletteSettings()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F31 token=0x6005F31 RVA=0x1FFBB00");
            }
        }

        [Serializable]
        [Token(Token = "0x2000DF8")]
        public sealed class StuckFpsSettings
        {
            [Token(Token = "0x4005513")]
            [FieldOffset(Offset = "0x10")]
            [SerializeField]
            [Min(1f)]
            private int _minFramerate;

            [Token(Token = "0x4005514")]
            [FieldOffset(Offset = "0x14")]
            [SerializeField]
            [Min(1f)]
            private int _maxFramerate;

            [Token(Token = "0x17000E9C")]
            public int MinFramerate
            {
                [Token(Token = "0x6005F32")]
                [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
                get
                {
                    // Reimplemented token=0x06005F32 nativeRVA=0x804E20.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this._minFramerate;
                }
            }

            [Token(Token = "0x17000E9D")]
            public int MaxFramerate
            {
                [Token(Token = "0x6005F33")]
                [Address(RVA = "0x871A20", Offset = "0x870420", VA = "0x180871A20")]
                get
                {
                    // Reimplemented token=0x06005F33 nativeRVA=0x871A20.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this._maxFramerate;
                }
            }

            [Token(Token = "0x6005F34")]
            [Address(RVA = "0x1FFBBC0", Offset = "0x1FFA5C0", VA = "0x181FFBBC0")]
            public StuckFpsSettings()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F34 token=0x6005F34 RVA=0x1FFBBC0");
            }
        }

        [Serializable]
        [Token(Token = "0x2000DF9")]
        public sealed class MotionBlurSettings
        {
            [Token(Token = "0x4005515")]
            [FieldOffset(Offset = "0x10")]
            [SerializeField]
            [Range(0f, 0.92f)]
            private float _blurAmount;

            [Token(Token = "0x17000E9E")]
            public float BlurAmount
            {
                [Token(Token = "0x6005F35")]
                [Address(RVA = "0x7262B0", Offset = "0x724CB0", VA = "0x1807262B0")]
                get
                {
                    // Reimplemented token=0x06005F35 nativeRVA=0x7262B0.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this._blurAmount;
                }
            }

            [Token(Token = "0x6005F36")]
            [Address(RVA = "0x1FFBBD0", Offset = "0x1FFA5D0", VA = "0x181FFBBD0")]
            public MotionBlurSettings()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F36 token=0x6005F36 RVA=0x1FFBBD0");
            }
        }

        [Serializable]
        [Token(Token = "0x2000DFA")]
        public sealed class UnsharpSettings
        {
            [Token(Token = "0x4005516")]
            [FieldOffset(Offset = "0x10")]
            [SerializeField]
            private float _radiusBlur;

            [Token(Token = "0x4005517")]
            [FieldOffset(Offset = "0x14")]
            [SerializeField]
            [Min(0f)]
            private float _bias;

            [Token(Token = "0x17000E9F")]
            public float RadiusBlur
            {
                [Token(Token = "0x6005F37")]
                [Address(RVA = "0x7262B0", Offset = "0x724CB0", VA = "0x1807262B0")]
                get
                {
                    // Reimplemented token=0x06005F37 nativeRVA=0x7262B0.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this._radiusBlur;
                }
            }

            [Token(Token = "0x17000EA0")]
            public float Bias
            {
                [Token(Token = "0x6005F38")]
                [Address(RVA = "0xA52A40", Offset = "0xA51440", VA = "0x180A52A40")]
                get
                {
                    // Reimplemented token=0x06005F38 nativeRVA=0xA52A40.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this._bias;
                }
            }

            [Token(Token = "0x6005F39")]
            [Address(RVA = "0x1FFBBE0", Offset = "0x1FFA5E0", VA = "0x181FFBBE0")]
            public UnsharpSettings()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F39 token=0x6005F39 RVA=0x1FFBBE0");
            }
        }

        [Serializable]
        [Token(Token = "0x2000DFB")]
        public sealed class GlitchSettings
        {
            [Token(Token = "0x4005518")]
            [FieldOffset(Offset = "0x10")]
            [Header("Digital Mistake")]
            [SerializeField]
            [Range(0f, 1f)]
            private float _digitalMistakeIntensity;

            [Token(Token = "0x4005519")]
            [FieldOffset(Offset = "0x14")]
            [SerializeField]
            [Range(0f, 1f)]
            private float _digitalMistakeFrequency;

            [Token(Token = "0x400551A")]
            [FieldOffset(Offset = "0x18")]
            [Header("Vertical Flip")]
            [SerializeField]
            [Range(0f, 1f)]
            private float _verticalFlipIntensity;

            [Token(Token = "0x400551B")]
            [FieldOffset(Offset = "0x1C")]
            [SerializeField]
            [Range(0f, 1f)]
            private float _verticalFlipFrequency;

            [Token(Token = "0x400551C")]
            [FieldOffset(Offset = "0x20")]
            [Header("Color Switch")]
            [SerializeField]
            [Range(0f, 1f)]
            private float _colorSwitchIntensity;

            [Token(Token = "0x400551D")]
            [FieldOffset(Offset = "0x24")]
            [SerializeField]
            [Range(0f, 1f)]
            private float _colorSwitchFrequency;

            [Token(Token = "0x400551E")]
            [FieldOffset(Offset = "0x28")]
            [Header("Vertical Jump")]
            [SerializeField]
            [Range(0f, 1f)]
            private float _verticalJumpCoef;

            [Token(Token = "0x400551F")]
            [FieldOffset(Offset = "0x2C")]
            [SerializeField]
            [Range(0f, 1f)]
            private float _verticalJumpFrequency;

            [Token(Token = "0x4005520")]
            [FieldOffset(Offset = "0x30")]
            [SerializeField]
            private float _verticalJumpTimeScale;

            [Token(Token = "0x4005521")]
            [FieldOffset(Offset = "0x34")]
            [Header("Scan Line Jitter")]
            [SerializeField]
            [Range(0f, 1f)]
            private float _scanLineJitterCoef;

            [Token(Token = "0x4005522")]
            [FieldOffset(Offset = "0x38")]
            [SerializeField]
            [Range(0f, 1f)]
            private float _scanLineJitterFrequency;

            [Token(Token = "0x4005523")]
            [FieldOffset(Offset = "0x3C")]
            [Header("Horizontal Shake")]
            [SerializeField]
            [Range(0f, 1f)]
            private float _horizontalShake;

            [Token(Token = "0x4005524")]
            [FieldOffset(Offset = "0x40")]
            [SerializeField]
            [Range(0f, 1f)]
            private float _horizontalShakeFrequency;

            [Token(Token = "0x4005525")]
            [FieldOffset(Offset = "0x44")]
            [Header("Color Drift")]
            [SerializeField]
            [Range(0f, 1f)]
            private float _colorDriftCoef;

            [Token(Token = "0x4005526")]
            [FieldOffset(Offset = "0x48")]
            [SerializeField]
            [Range(0f, 1f)]
            private float _colorDriftFrequency;

            [Token(Token = "0x4005527")]
            [FieldOffset(Offset = "0x4C")]
            [SerializeField]
            private float _maxColorDrift;

            [Token(Token = "0x17000EA1")]
            public float DigitalMistakeIntensity
            {
                [Token(Token = "0x6005F3A")]
                [Address(RVA = "0x7262B0", Offset = "0x724CB0", VA = "0x1807262B0")]
                get
                {
                    // Reimplemented token=0x06005F3A nativeRVA=0x7262B0.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this._digitalMistakeIntensity;
                }
            }

            [Token(Token = "0x17000EA2")]
            public float DigitalMistakeFrequency
            {
                [Token(Token = "0x6005F3B")]
                [Address(RVA = "0xA52A40", Offset = "0xA51440", VA = "0x180A52A40")]
                get
                {
                    // Reimplemented token=0x06005F3B nativeRVA=0xA52A40.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this._digitalMistakeFrequency;
                }
            }

            [Token(Token = "0x17000EA3")]
            public float VerticalFlipIntensity
            {
                [Token(Token = "0x6005F3C")]
                [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90")]
                get
                {
                    // Reimplemented token=0x06005F3C nativeRVA=0x8B9A90.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this._verticalFlipIntensity;
                }
            }

            [Token(Token = "0x17000EA4")]
            public float VerticalFlipFrequency
            {
                [Token(Token = "0x6005F3D")]
                [Address(RVA = "0x8ADD10", Offset = "0x8AC710", VA = "0x1808ADD10")]
                get
                {
                    // Reimplemented token=0x06005F3D nativeRVA=0x8ADD10.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this._verticalFlipFrequency;
                }
            }

            [Token(Token = "0x17000EA5")]
            public float ColorSwitchIntensity
            {
                [Token(Token = "0x6005F3E")]
                [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0")]
                get
                {
                    // Reimplemented token=0x06005F3E nativeRVA=0x7D5CA0.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this._colorSwitchIntensity;
                }
            }

            [Token(Token = "0x17000EA6")]
            public float ColorSwitchFrequency
            {
                [Token(Token = "0x6005F3F")]
                [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0")]
                get
                {
                    // Reimplemented token=0x06005F3F nativeRVA=0x8CD1E0.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this._colorSwitchFrequency;
                }
            }

            [Token(Token = "0x17000EA7")]
            public float VerticalJumpCoef
            {
                [Token(Token = "0x6005F40")]
                [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50")]
                get
                {
                    // Reimplemented token=0x06005F40 nativeRVA=0x8BCB50.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this._verticalJumpCoef;
                }
            }

            [Token(Token = "0x17000EA8")]
            public float VerticalJumpFrequency
            {
                [Token(Token = "0x6005F41")]
                [Address(RVA = "0x8E9200", Offset = "0x8E7C00", VA = "0x1808E9200")]
                get
                {
                    // Reimplemented token=0x06005F41 nativeRVA=0x8E9200.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this._verticalJumpFrequency;
                }
            }

            [Token(Token = "0x17000EA9")]
            public float VerticalJumpTimeScale
            {
                [Token(Token = "0x6005F42")]
                [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510")]
                get
                {
                    // Reimplemented token=0x06005F42 nativeRVA=0x8AF510.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this._verticalJumpTimeScale;
                }
            }

            [Token(Token = "0x17000EAA")]
            public float ScanLineJitterCoef
            {
                [Token(Token = "0x6005F43")]
                [Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970")]
                get
                {
                    // Reimplemented token=0x06005F43 nativeRVA=0xCE5970.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this._scanLineJitterCoef;
                }
            }

            [Token(Token = "0x17000EAB")]
            public float ScanLineJitterFrequency
            {
                [Token(Token = "0x6005F44")]
                [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
                get
                {
                    // Reimplemented token=0x06005F44 nativeRVA=0x715F00.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this._scanLineJitterFrequency;
                }
            }

            [Token(Token = "0x17000EAC")]
            public float HorizontalShake
            {
                [Token(Token = "0x6005F45")]
                [Address(RVA = "0x715F20", Offset = "0x714920", VA = "0x180715F20")]
                get
                {
                    // Reimplemented token=0x06005F45 nativeRVA=0x715F20.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this._horizontalShake;
                }
            }

            [Token(Token = "0x17000EAD")]
            public float HorizontalShakeFrequency
            {
                [Token(Token = "0x6005F46")]
                [Address(RVA = "0x715F40", Offset = "0x714940", VA = "0x180715F40")]
                get
                {
                    // Reimplemented token=0x06005F46 nativeRVA=0x715F40.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this._horizontalShakeFrequency;
                }
            }

            [Token(Token = "0x17000EAE")]
            public float ColorDriftCoef
            {
                [Token(Token = "0x6005F47")]
                [Address(RVA = "0xE16DA0", Offset = "0xE157A0", VA = "0x180E16DA0")]
                get
                {
                    // Reimplemented token=0x06005F47 nativeRVA=0xE16DA0.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this._colorDriftCoef;
                }
            }

            [Token(Token = "0x17000EAF")]
            public float ColorDriftFrequency
            {
                [Token(Token = "0x6005F48")]
                [Address(RVA = "0xCCD1F0", Offset = "0xCCBBF0", VA = "0x180CCD1F0")]
                get
                {
                    // Reimplemented token=0x06005F48 nativeRVA=0xCCD1F0.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this._colorDriftFrequency;
                }
            }

            [Token(Token = "0x17000EB0")]
            public float MaxColorDrift
            {
                [Token(Token = "0x6005F49")]
                [Address(RVA = "0xE486D0", Offset = "0xE470D0", VA = "0x180E486D0")]
                get
                {
                    // Reimplemented token=0x06005F49 nativeRVA=0xE486D0.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this._maxColorDrift;
                }
            }

            [Token(Token = "0x6005F4A")]
            [Address(RVA = "0x1FFBBF0", Offset = "0x1FFA5F0", VA = "0x181FFBBF0")]
            public GlitchSettings()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F4A token=0x6005F4A RVA=0x1FFBBF0");
            }
        }

        [Token(Token = "0x40054FF")]
        [FieldOffset(Offset = "0x10")]
        [SerializeField]
        private bool _isEnabled;

        [Token(Token = "0x4005500")]
        [FieldOffset(Offset = "0x14")]
        [Space]
        [SerializeField]
        private ThermalVisionComponent.SelectablePalette _rampPalette;

        [Token(Token = "0x4005501")]
        [FieldOffset(Offset = "0x18")]
        [SerializeField]
        private RampPaletteSettings _rampPaletteSettings;

        [Token(Token = "0x4005502")]
        [FieldOffset(Offset = "0x20")]
        [Space]
        [SerializeField]
        private float _depthFade;

        [Token(Token = "0x4005503")]
        [FieldOffset(Offset = "0x24")]
        [SerializeField]
        private float _mainTexColorCoef;

        [Token(Token = "0x4005504")]
        [FieldOffset(Offset = "0x28")]
        [SerializeField]
        private float _minimumTemperatureValue;

        [Token(Token = "0x4005505")]
        [FieldOffset(Offset = "0x2C")]
        [SerializeField]
        private float _rampShift;

        [Token(Token = "0x4005506")]
        [FieldOffset(Offset = "0x30")]
        [Space]
        [SerializeField]
        private bool _isNoisy;

        [Token(Token = "0x4005507")]
        [FieldOffset(Offset = "0x34")]
        [SerializeField]
        private float _noiseIntensity;

        [Token(Token = "0x4005508")]
        [FieldOffset(Offset = "0x38")]
        [Space]
        [SerializeField]
        private bool _isFpsStuck;

        [Token(Token = "0x4005509")]
        [FieldOffset(Offset = "0x40")]
        [SerializeField]
        private StuckFpsSettings _stuckFpsSettings;

        [Token(Token = "0x400550A")]
        [FieldOffset(Offset = "0x48")]
        [Space]
        [SerializeField]
        private bool _isGlitch;

        [Token(Token = "0x400550B")]
        [FieldOffset(Offset = "0x50")]
        [SerializeField]
        private GlitchSettings _glitchSettings;

        [Token(Token = "0x400550C")]
        [FieldOffset(Offset = "0x58")]
        [Space]
        [SerializeField]
        private bool _isMotionBlurred;

        [Token(Token = "0x400550D")]
        [FieldOffset(Offset = "0x60")]
        [SerializeField]
        private MotionBlurSettings _motionBlurSettings;

        [Token(Token = "0x400550E")]
        [FieldOffset(Offset = "0x68")]
        [Space]
        [SerializeField]
        private bool _isPixelated;

        [Token(Token = "0x400550F")]
        [FieldOffset(Offset = "0x6C")]
        [SerializeField]
        private int _pixelationBlockCount;

        [Token(Token = "0x4005510")]
        [FieldOffset(Offset = "0x70")]
        [SerializeField]
        [Range(0f, 1f)]
        private float _pixelationAlpha;

        [Token(Token = "0x4005511")]
        [FieldOffset(Offset = "0x78")]
        [Space]
        [SerializeField]
        private UnsharpSettings _unsharpSettings;

        [Token(Token = "0x17000E84")]
        public bool IsEnabled
        {
            [Token(Token = "0x6005F18")]
            [Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030")]
            get
            {
                // Reimplemented token=0x06005F18 nativeRVA=0x805030.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._isEnabled;
            }
        }

        [Token(Token = "0x17000E85")]
        public RampPaletteSettings RampPaletteOverrides
        {
            [Token(Token = "0x6005F19")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
            get
            {
                // Reimplemented token=0x06005F19 nativeRVA=0x765DD0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._rampPaletteSettings;
            }
        }

        [Token(Token = "0x17000E86")]
        public StuckFpsSettings StuckFpsOverrides
        {
            [Token(Token = "0x6005F1A")]
            [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
            get
            {
                // Reimplemented token=0x06005F1A nativeRVA=0x7397A0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._stuckFpsSettings;
            }
        }

        [Token(Token = "0x17000E87")]
        public GlitchSettings GlitchOverrides
        {
            [Token(Token = "0x6005F1B")]
            [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
            get
            {
                // Reimplemented token=0x06005F1B nativeRVA=0x7226E0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._glitchSettings;
            }
        }

        [Token(Token = "0x17000E88")]
        public MotionBlurSettings MotionBlurOverrides
        {
            [Token(Token = "0x6005F1C")]
            [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
            get
            {
                // Reimplemented token=0x06005F1C nativeRVA=0x7227C0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._motionBlurSettings;
            }
        }

        [Token(Token = "0x17000E89")]
        public UnsharpSettings UnsharpOverrides
        {
            [Token(Token = "0x6005F1D")]
            [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
            get
            {
                // Reimplemented token=0x06005F1D nativeRVA=0x722900.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._unsharpSettings;
            }
        }

        [Token(Token = "0x17000E8A")]
        public float PixelationAlpha
        {
            [Token(Token = "0x6005F1E")]
            [Address(RVA = "0xA6F990", Offset = "0xA6E390", VA = "0x180A6F990")]
            get
            {
                // Reimplemented token=0x06005F1E nativeRVA=0xA6F990.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._pixelationAlpha;
            }
        }

        [Token(Token = "0x17000E8B")]
        private ThermalVisionComponent.SelectablePalette EFT_002EInventoryLogic_002EIThermalVisionComponentTemplate_002ERampPalette
        {
            [Token(Token = "0x6005F1F")]
            [Address(RVA = "0x871A20", Offset = "0x870420", VA = "0x180871A20", Slot = "4")]
            get
            {
                // Reimplemented token=0x06005F1F nativeRVA=0x871A20.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._rampPalette;
            }
        }

        [Token(Token = "0x17000E8C")]
        private float EFT_002EInventoryLogic_002EIThermalVisionComponentTemplate_002EDepthFade
        {
            [Token(Token = "0x6005F20")]
            [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0", Slot = "5")]
            get
            {
                // Reimplemented token=0x06005F20 nativeRVA=0x7D5CA0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._depthFade;
            }
        }

        [Token(Token = "0x17000E8D")]
        private float EFT_002EInventoryLogic_002EIThermalVisionComponentTemplate_002EMainTexColorCoef
        {
            [Token(Token = "0x6005F21")]
            [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0", Slot = "6")]
            get
            {
                // Reimplemented token=0x06005F21 nativeRVA=0x8CD1E0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._mainTexColorCoef;
            }
        }

        [Token(Token = "0x17000E8E")]
        private float EFT_002EInventoryLogic_002EIThermalVisionComponentTemplate_002EMinimumTemperatureValue
        {
            [Token(Token = "0x6005F22")]
            [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50", Slot = "7")]
            get
            {
                // Reimplemented token=0x06005F22 nativeRVA=0x8BCB50.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._minimumTemperatureValue;
            }
        }

        [Token(Token = "0x17000E8F")]
        private float EFT_002EInventoryLogic_002EIThermalVisionComponentTemplate_002ERampShift
        {
            [Token(Token = "0x6005F23")]
            [Address(RVA = "0x8E9200", Offset = "0x8E7C00", VA = "0x1808E9200", Slot = "8")]
            get
            {
                // Reimplemented token=0x06005F23 nativeRVA=0x8E9200.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._rampShift;
            }
        }

        [Token(Token = "0x17000E90")]
        private float EFT_002EInventoryLogic_002EIThermalVisionComponentTemplate_002EHeatMin
        {
            [Token(Token = "0x6005F24")]
            [Address(RVA = "0x7D5FC0", Offset = "0x7D49C0", VA = "0x1807D5FC0", Slot = "9")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F24 token=0x6005F24 RVA=0x7D5FC0"); }
        }

        [Token(Token = "0x17000E91")]
        private float EFT_002EInventoryLogic_002EIThermalVisionComponentTemplate_002EColdMax
        {
            [Token(Token = "0x6005F25")]
            [Address(RVA = "0x7D5FC0", Offset = "0x7D49C0", VA = "0x1807D5FC0", Slot = "10")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F25 token=0x6005F25 RVA=0x7D5FC0"); }
        }

        [Token(Token = "0x17000E92")]
        private bool EFT_002EInventoryLogic_002EIThermalVisionComponentTemplate_002EIsNoisy
        {
            [Token(Token = "0x6005F26")]
            [Address(RVA = "0x70EAC0", Offset = "0x70D4C0", VA = "0x18070EAC0", Slot = "11")]
            get
            {
                // Reimplemented token=0x06005F26 nativeRVA=0x70EAC0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._isNoisy;
            }
        }

        [Token(Token = "0x17000E93")]
        private float EFT_002EInventoryLogic_002EIThermalVisionComponentTemplate_002ENoiseInstensity
        {
            [Token(Token = "0x6005F27")]
            [Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970", Slot = "12")]
            get
            {
                // Reimplemented token=0x06005F27 nativeRVA=0xCE5970.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._noiseIntensity;
            }
        }

        [Token(Token = "0x17000E94")]
        private bool EFT_002EInventoryLogic_002EIThermalVisionComponentTemplate_002EIsFpsStuck
        {
            [Token(Token = "0x6005F28")]
            [Address(RVA = "0x73CB70", Offset = "0x73B570", VA = "0x18073CB70", Slot = "13")]
            get
            {
                // Reimplemented token=0x06005F28 nativeRVA=0x73CB70.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._isFpsStuck;
            }
        }

        [Token(Token = "0x17000E95")]
        private bool EFT_002EInventoryLogic_002EIThermalVisionComponentTemplate_002EIsGlitch
        {
            [Token(Token = "0x6005F29")]
            [Address(RVA = "0x751BB0", Offset = "0x7505B0", VA = "0x180751BB0", Slot = "14")]
            get
            {
                // Reimplemented token=0x06005F29 nativeRVA=0x751BB0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._isGlitch;
            }
        }

        [Token(Token = "0x17000E96")]
        private bool EFT_002EInventoryLogic_002EIThermalVisionComponentTemplate_002EIsMotionBlurred
        {
            [Token(Token = "0x6005F2A")]
            [Address(RVA = "0xC20910", Offset = "0xC1F310", VA = "0x180C20910", Slot = "15")]
            get
            {
                // Reimplemented token=0x06005F2A nativeRVA=0xC20910.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._isMotionBlurred;
            }
        }

        [Token(Token = "0x17000E97")]
        private NightVisionComponent.EMask EFT_002EInventoryLogic_002EIThermalVisionComponentTemplate_002EMask
        {
            [Token(Token = "0x6005F2B")]
            [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "16")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F2B token=0x6005F2B RVA=0x6C36F0"); }
        }

        [Token(Token = "0x17000E98")]
        private float EFT_002EInventoryLogic_002EIThermalVisionComponentTemplate_002EMaskSize
        {
            [Token(Token = "0x6005F2C")]
            [Address(RVA = "0x13775C0", Offset = "0x1375FC0", VA = "0x1813775C0", Slot = "17")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F2C token=0x6005F2C RVA=0x13775C0"); }
        }

        [Token(Token = "0x17000E99")]
        private bool EFT_002EInventoryLogic_002EIThermalVisionComponentTemplate_002EIsPixelated
        {
            [Token(Token = "0x6005F2D")]
            [Address(RVA = "0x714AA0", Offset = "0x7134A0", VA = "0x180714AA0", Slot = "18")]
            get
            {
                // Reimplemented token=0x06005F2D nativeRVA=0x714AA0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._isPixelated;
            }
        }

        [Token(Token = "0x17000E9A")]
        private int EFT_002EInventoryLogic_002EIThermalVisionComponentTemplate_002EPixelationBlockCount
        {
            [Token(Token = "0x6005F2E")]
            [Address(RVA = "0xCC4400", Offset = "0xCC2E00", VA = "0x180CC4400", Slot = "19")]
            get
            {
                // Reimplemented token=0x06005F2E nativeRVA=0xCC4400.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._pixelationBlockCount;
            }
        }

        [Token(Token = "0x6005F2F")]
        [Address(RVA = "0x1FFB750", Offset = "0x1FFA150", VA = "0x181FFB750")]
        public ThermalVisionModule()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F2F token=0x6005F2F RVA=0x1FFB750");
        }
    }

    [Serializable]
    [Token(Token = "0x2000DFC")]
    public sealed class PostEffectsModule
    {
        [Serializable]
        [Token(Token = "0x2000DFD")]
        public sealed class ChromaticAberrationSettings : IChromaticAberrationSettings
        {
            [Token(Token = "0x400552E")]
            [FieldOffset(Offset = "0x10")]
            [SerializeField]
            private bool _isEnabled;

            [Token(Token = "0x400552F")]
            [FieldOffset(Offset = "0x14")]
            [SerializeField]
            private int _aniso;

            [Token(Token = "0x4005530")]
            [FieldOffset(Offset = "0x18")]
            [SerializeField]
            private float _shift;

            [Token(Token = "0x17000EB7")]
            public bool IsEnabled
            {
                [Token(Token = "0x6005F52")]
                [Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030", Slot = "4")]
                get
                {
                    // Reimplemented token=0x06005F52 nativeRVA=0x805030.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this._isEnabled;
                }
            }

            [Token(Token = "0x17000EB8")]
            public int Aniso
            {
                [Token(Token = "0x6005F53")]
                [Address(RVA = "0x871A20", Offset = "0x870420", VA = "0x180871A20", Slot = "5")]
                get
                {
                    // Reimplemented token=0x06005F53 nativeRVA=0x871A20.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this._aniso;
                }
            }

            [Token(Token = "0x17000EB9")]
            public float Shift
            {
                [Token(Token = "0x6005F54")]
                [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90", Slot = "6")]
                get
                {
                    // Reimplemented token=0x06005F54 nativeRVA=0x8B9A90.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this._shift;
                }
            }

            [Token(Token = "0x6005F55")]
            [Address(RVA = "0x1FFBF90", Offset = "0x1FFA990", VA = "0x181FFBF90")]
            public ChromaticAberrationSettings()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F55 token=0x6005F55 RVA=0x1FFBF90");
            }
        }

        [Serializable]
        [Token(Token = "0x2000DFE")]
        public sealed class FastBloomSettings : IFastBloomSettings
        {
            [Token(Token = "0x4005531")]
            [FieldOffset(Offset = "0x10")]
            [SerializeField]
            private bool _isEnabled;

            [Token(Token = "0x4005532")]
            [FieldOffset(Offset = "0x14")]
            [SerializeField]
            private float _intensity;

            [Token(Token = "0x4005533")]
            [FieldOffset(Offset = "0x18")]
            [SerializeField]
            private float _threshold;

            [Token(Token = "0x4005534")]
            [FieldOffset(Offset = "0x1C")]
            [SerializeField]
            private float _blurSize;

            [Token(Token = "0x4005535")]
            [FieldOffset(Offset = "0x20")]
            [SerializeField]
            private int _iterations;

            [Token(Token = "0x17000EBA")]
            public bool IsEnabled
            {
                [Token(Token = "0x6005F56")]
                [Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030", Slot = "4")]
                get
                {
                    // Reimplemented token=0x06005F56 nativeRVA=0x805030.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this._isEnabled;
                }
            }

            [Token(Token = "0x17000EBB")]
            public float Intensity
            {
                [Token(Token = "0x6005F57")]
                [Address(RVA = "0xA52A40", Offset = "0xA51440", VA = "0x180A52A40", Slot = "5")]
                get
                {
                    // Reimplemented token=0x06005F57 nativeRVA=0xA52A40.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this._intensity;
                }
            }

            [Token(Token = "0x17000EBC")]
            public float Threshold
            {
                [Token(Token = "0x6005F58")]
                [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90", Slot = "6")]
                get
                {
                    // Reimplemented token=0x06005F58 nativeRVA=0x8B9A90.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this._threshold;
                }
            }

            [Token(Token = "0x17000EBD")]
            public float BlurSize
            {
                [Token(Token = "0x6005F59")]
                [Address(RVA = "0x8ADD10", Offset = "0x8AC710", VA = "0x1808ADD10", Slot = "7")]
                get
                {
                    // Reimplemented token=0x06005F59 nativeRVA=0x8ADD10.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this._blurSize;
                }
            }

            [Token(Token = "0x17000EBE")]
            public int BlurIterations
            {
                [Token(Token = "0x6005F5A")]
                [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0", Slot = "8")]
                get
                {
                    // Reimplemented token=0x06005F5A nativeRVA=0x8093C0.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this._iterations;
                }
            }

            [Token(Token = "0x6005F5B")]
            [Address(RVA = "0x1FFBFA0", Offset = "0x1FFA9A0", VA = "0x181FFBFA0")]
            public FastBloomSettings()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F5B token=0x6005F5B RVA=0x1FFBFA0");
            }
        }

        [Serializable]
        [Token(Token = "0x2000DFF")]
        public sealed class UltimateBloomSettings : IUltimateBloomSettings
        {
            [Token(Token = "0x4005536")]
            [FieldOffset(Offset = "0x10")]
            [SerializeField]
            private bool _isEnabled;

            [Token(Token = "0x17000EBF")]
            public bool IsEnabled
            {
                [Token(Token = "0x6005F5C")]
                [Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030", Slot = "4")]
                get
                {
                    // Reimplemented token=0x06005F5C nativeRVA=0x805030.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this._isEnabled;
                }
            }

            [Token(Token = "0x6005F5D")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public UltimateBloomSettings()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F5D token=0x6005F5D RVA=0x6C2000");
            }
        }

        [Serializable]
        [Token(Token = "0x2000E00")]
        public sealed class FastVignetteSettings : IFastVignetteSettings
        {
            [Token(Token = "0x4005537")]
            [FieldOffset(Offset = "0x10")]
            [SerializeField]
            private bool _isEnabled;

            [Token(Token = "0x4005538")]
            [FieldOffset(Offset = "0x14")]
            [SerializeField]
            private Vector2 _center;

            [Token(Token = "0x4005539")]
            [FieldOffset(Offset = "0x1C")]
            [SerializeField]
            private float _sharpness;

            [Token(Token = "0x400553A")]
            [FieldOffset(Offset = "0x20")]
            [SerializeField]
            private float _darkness;

            [Token(Token = "0x400553B")]
            [FieldOffset(Offset = "0x24")]
            [SerializeField]
            private bool _desaturate;

            [Token(Token = "0x17000EC0")]
            public bool IsEnabled
            {
                [Token(Token = "0x6005F5E")]
                [Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030", Slot = "4")]
                get
                {
                    // Reimplemented token=0x06005F5E nativeRVA=0x805030.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this._isEnabled;
                }
            }

            [Token(Token = "0x17000EC1")]
            public Vector2 Center
            {
                [Token(Token = "0x6005F5F")]
                [Address(RVA = "0xE17110", Offset = "0xE15B10", VA = "0x180E17110", Slot = "5")]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F5F token=0x6005F5F RVA=0xE17110"); }
            }

            [Token(Token = "0x17000EC2")]
            public float Sharpness
            {
                [Token(Token = "0x6005F60")]
                [Address(RVA = "0x8ADD10", Offset = "0x8AC710", VA = "0x1808ADD10", Slot = "6")]
                get
                {
                    // Reimplemented token=0x06005F60 nativeRVA=0x8ADD10.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this._sharpness;
                }
            }

            [Token(Token = "0x17000EC3")]
            public float Darkness
            {
                [Token(Token = "0x6005F61")]
                [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0", Slot = "7")]
                get
                {
                    // Reimplemented token=0x06005F61 nativeRVA=0x7D5CA0.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this._darkness;
                }
            }

            [Token(Token = "0x17000EC4")]
            public bool Desaturate
            {
                [Token(Token = "0x6005F62")]
                [Address(RVA = "0x6C3560", Offset = "0x6C1F60", VA = "0x1806C3560", Slot = "8")]
                get
                {
                    // Reimplemented token=0x06005F62 nativeRVA=0x6C3560.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this._desaturate;
                }
            }

            [Token(Token = "0x6005F63")]
            [Address(RVA = "0x1FFBFC0", Offset = "0x1FFA9C0", VA = "0x181FFBFC0")]
            public FastVignetteSettings()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F63 token=0x6005F63 RVA=0x1FFBFC0");
            }
        }

        [Serializable]
        [Token(Token = "0x2000E01")]
        public sealed class FisheyeSettings : IFisheyeSettings
        {
            [Token(Token = "0x400553C")]
            [FieldOffset(Offset = "0x10")]
            [SerializeField]
            private bool _isEnabled;

            [Token(Token = "0x400553D")]
            [FieldOffset(Offset = "0x14")]
            [SerializeField]
            private float _strengthX;

            [Token(Token = "0x400553E")]
            [FieldOffset(Offset = "0x18")]
            [SerializeField]
            private float _strengthY;

            [Token(Token = "0x17000EC5")]
            public bool IsEnabled
            {
                [Token(Token = "0x6005F64")]
                [Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030", Slot = "4")]
                get
                {
                    // Reimplemented token=0x06005F64 nativeRVA=0x805030.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this._isEnabled;
                }
            }

            [Token(Token = "0x17000EC6")]
            public float StrengthX
            {
                [Token(Token = "0x6005F65")]
                [Address(RVA = "0xA52A40", Offset = "0xA51440", VA = "0x180A52A40", Slot = "5")]
                get
                {
                    // Reimplemented token=0x06005F65 nativeRVA=0xA52A40.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this._strengthX;
                }
            }

            [Token(Token = "0x17000EC7")]
            public float StrengthY
            {
                [Token(Token = "0x6005F66")]
                [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90", Slot = "6")]
                get
                {
                    // Reimplemented token=0x06005F66 nativeRVA=0x8B9A90.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this._strengthY;
                }
            }

            [Token(Token = "0x6005F67")]
            [Address(RVA = "0x1FFBFE0", Offset = "0x1FFA9E0", VA = "0x181FFBFE0")]
            public FisheyeSettings()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F67 token=0x6005F67 RVA=0x1FFBFE0");
            }
        }

        [Serializable]
        [Token(Token = "0x2000E02")]
        public sealed class TonemappingSettings : ITonemappingSettings
        {
            [Token(Token = "0x400553F")]
            [FieldOffset(Offset = "0x10")]
            [SerializeField]
            private bool _isEnabled;

            [Token(Token = "0x4005540")]
            [FieldOffset(Offset = "0x14")]
            [SerializeField]
            private float _white;

            [Token(Token = "0x4005541")]
            [FieldOffset(Offset = "0x18")]
            [SerializeField]
            private float _adaptionSpeed;

            [Token(Token = "0x4005542")]
            [FieldOffset(Offset = "0x1C")]
            [SerializeField]
            private float _exposureAdjustment;

            [Token(Token = "0x4005543")]
            [FieldOffset(Offset = "0x20")]
            [SerializeField]
            private float _middleGrey;

            [Token(Token = "0x4005544")]
            [FieldOffset(Offset = "0x24")]
            [SerializeField]
            private AdaptiveTexSize _adaptiveTextureSize;

            [Token(Token = "0x4005545")]
            [FieldOffset(Offset = "0x28")]
            [SerializeField]
            private Mode _type;

            [Token(Token = "0x17000EC8")]
            public bool IsEnabled
            {
                [Token(Token = "0x6005F68")]
                [Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030", Slot = "4")]
                get
                {
                    // Reimplemented token=0x06005F68 nativeRVA=0x805030.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this._isEnabled;
                }
            }

            [Token(Token = "0x17000EC9")]
            public float White
            {
                [Token(Token = "0x6005F69")]
                [Address(RVA = "0xA52A40", Offset = "0xA51440", VA = "0x180A52A40", Slot = "5")]
                get
                {
                    // Reimplemented token=0x06005F69 nativeRVA=0xA52A40.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this._white;
                }
            }

            [Token(Token = "0x17000ECA")]
            public float AdaptionSpeed
            {
                [Token(Token = "0x6005F6A")]
                [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90", Slot = "6")]
                get
                {
                    // Reimplemented token=0x06005F6A nativeRVA=0x8B9A90.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this._adaptionSpeed;
                }
            }

            [Token(Token = "0x17000ECB")]
            public float ExposureAdjustment
            {
                [Token(Token = "0x6005F6B")]
                [Address(RVA = "0x8ADD10", Offset = "0x8AC710", VA = "0x1808ADD10", Slot = "7")]
                get
                {
                    // Reimplemented token=0x06005F6B nativeRVA=0x8ADD10.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this._exposureAdjustment;
                }
            }

            [Token(Token = "0x17000ECC")]
            public float MiddleGrey
            {
                [Token(Token = "0x6005F6C")]
                [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0", Slot = "8")]
                get
                {
                    // Reimplemented token=0x06005F6C nativeRVA=0x7D5CA0.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this._middleGrey;
                }
            }

            [Token(Token = "0x17000ECD")]
            public AdaptiveTexSize AdaptiveTextureSize
            {
                [Token(Token = "0x6005F6D")]
                [Address(RVA = "0x70EAE0", Offset = "0x70D4E0", VA = "0x18070EAE0", Slot = "9")]
                get
                {
                    // Reimplemented token=0x06005F6D nativeRVA=0x70EAE0.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this._adaptiveTextureSize;
                }
            }

            [Token(Token = "0x17000ECE")]
            public Mode Type
            {
                [Token(Token = "0x6005F6E")]
                [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90", Slot = "10")]
                get
                {
                    // Reimplemented token=0x06005F6E nativeRVA=0x75EB90.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this._type;
                }
            }

            [Token(Token = "0x6005F6F")]
            [Address(RVA = "0x1FFBFF0", Offset = "0x1FFA9F0", VA = "0x181FFBFF0")]
            public TonemappingSettings()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F6F token=0x6005F6F RVA=0x1FFBFF0");
            }
        }

        [Token(Token = "0x4005528")]
        [FieldOffset(Offset = "0x10")]
        [SerializeField]
        private ChromaticAberrationSettings _chromaticAberrationSettings;

        [Token(Token = "0x4005529")]
        [FieldOffset(Offset = "0x18")]
        [SerializeField]
        private FastBloomSettings _fastBloomSettings;

        [Token(Token = "0x400552A")]
        [FieldOffset(Offset = "0x20")]
        [SerializeField]
        private UltimateBloomSettings _ultimateBloomSettings;

        [Token(Token = "0x400552B")]
        [FieldOffset(Offset = "0x28")]
        [SerializeField]
        private FastVignetteSettings _fastVignetteSettings;

        [Token(Token = "0x400552C")]
        [FieldOffset(Offset = "0x30")]
        [SerializeField]
        private FisheyeSettings _fisheyeSettings;

        [Token(Token = "0x400552D")]
        [FieldOffset(Offset = "0x38")]
        [SerializeField]
        private TonemappingSettings _tonemappingSettings;

        [Token(Token = "0x17000EB1")]
        public IChromaticAberrationSettings ChromaticAberration
        {
            [Token(Token = "0x6005F4B")]
            [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F4B token=0x6005F4B RVA=0x747140"); }
        }

        [Token(Token = "0x17000EB2")]
        public IFastBloomSettings FastBloom
        {
            [Token(Token = "0x6005F4C")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F4C token=0x6005F4C RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000EB3")]
        public IUltimateBloomSettings UltimateBloom
        {
            [Token(Token = "0x6005F4D")]
            [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F4D token=0x6005F4D RVA=0x710A10"); }
        }

        [Token(Token = "0x17000EB4")]
        public IFastVignetteSettings FastVignette
        {
            [Token(Token = "0x6005F4E")]
            [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F4E token=0x6005F4E RVA=0x7246A0"); }
        }

        [Token(Token = "0x17000EB5")]
        public IFisheyeSettings Fisheye
        {
            [Token(Token = "0x6005F4F")]
            [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F4F token=0x6005F4F RVA=0x78C440"); }
        }

        [Token(Token = "0x17000EB6")]
        public ITonemappingSettings Tonemapping
        {
            [Token(Token = "0x6005F50")]
            [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F50 token=0x6005F50 RVA=0x72C150"); }
        }

        [Token(Token = "0x6005F51")]
        [Address(RVA = "0x1FFBC30", Offset = "0x1FFA630", VA = "0x181FFBC30")]
        public PostEffectsModule()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F51 token=0x6005F51 RVA=0x1FFBC30");
        }
    }

    [Token(Token = "0x40054DE")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private AimModule _aimModule;

    [Token(Token = "0x40054DF")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private CameraModule _camera;

    [Token(Token = "0x40054E0")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private NightVisionModule _nightVision;

    [Token(Token = "0x40054E1")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private ThermalVisionModule _thermalVision;

    [Token(Token = "0x40054E2")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private PostEffectsModule _postEffects;

    [Token(Token = "0x17000E5D")]
    public AimModule Aim
    {
        [Token(Token = "0x6005ED9")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06005ED9 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._aimModule;
        }
    }

    [Token(Token = "0x17000E5E")]
    public CameraModule Camera
    {
        [Token(Token = "0x6005EDA")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06005EDA nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._camera;
        }
    }

    [Token(Token = "0x17000E5F")]
    public NightVisionModule NightVision
    {
        [Token(Token = "0x6005EDB")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06005EDB nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._nightVision;
        }
    }

    [Token(Token = "0x17000E60")]
    public ThermalVisionModule ThermalVision
    {
        [Token(Token = "0x6005EDC")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x06005EDC nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._thermalVision;
        }
    }

    [Token(Token = "0x17000E61")]
    public PostEffectsModule PostEffects
    {
        [Token(Token = "0x6005EDD")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get
        {
            // Reimplemented token=0x06005EDD nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._postEffects;
        }
    }

    [Token(Token = "0x6005EDE")]
    [Address(RVA = "0x1FFADC0", Offset = "0x1FF97C0", VA = "0x181FFADC0")]
    public OpticSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005EDE token=0x6005EDE RVA=0x1FFADC0");
    }
}
