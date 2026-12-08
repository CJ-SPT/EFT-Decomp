// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.CloudsStructure.CloudSystem.CloudLayer;
using RenderStackStructure.PbrSkyStructure;
using UnityEngine;

namespace RenderStackStructure.CloudsStructure.CloudSystem;

[Token(Token = "0x200035E")]
internal sealed class CloudsResources : IDisposable
{
    [Token(Token = "0x200035F")]
    private sealed class PrecomputationData
    {
        [Token(Token = "0x4001688")]
        [FieldOffset(Offset = "0x10")]
        public readonly int ResourceHash;

        [Token(Token = "0x4001689")]
        [FieldOffset(Offset = "0x14")]
        public int TextureHash;

        [Token(Token = "0x400168A")]
        [FieldOffset(Offset = "0x18")]
        public int ShadowHash;

        [Token(Token = "0x400168B")]
        [FieldOffset(Offset = "0x1C")]
        public bool TextureReady;

        [Token(Token = "0x400168C")]
        [FieldOffset(Offset = "0x1D")]
        public bool ShadowReady;

        [Token(Token = "0x400168D")]
        [FieldOffset(Offset = "0x20")]
        [CompilerGenerated]
        private int CloudTextureWidth__BackingField;

        [Token(Token = "0x400168E")]
        [FieldOffset(Offset = "0x24")]
        [CompilerGenerated]
        private int CloudTextureHeight__BackingField;

        [Token(Token = "0x400168F")]
        [FieldOffset(Offset = "0x28")]
        [CompilerGenerated]
        private int CloudShadowsResolution__BackingField;

        [Token(Token = "0x4001690")]
        [FieldOffset(Offset = "0x30")]
        [CompilerGenerated]
        private RenderTexture CloudTexture__BackingField;

        [Token(Token = "0x4001691")]
        [FieldOffset(Offset = "0x38")]
        [CompilerGenerated]
        private RenderTexture CloudShadows__BackingField;

        [Token(Token = "0x1700086B")]
        public int CloudTextureWidth
        {
            [Token(Token = "0x60016C6")]
            [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060016C6 nativeRVA=0x8093C0.
                // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
                return this.CloudTextureWidth__BackingField;
            }
            [Token(Token = "0x60016C7")]
            [Address(RVA = "0x8093D0", Offset = "0x807DD0", VA = "0x1808093D0")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x060016C7 nativeRVA=0x8093D0.
                // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
                this.CloudTextureWidth__BackingField = value;
            }
        }

        [Token(Token = "0x1700086C")]
        public int CloudTextureHeight
        {
            [Token(Token = "0x60016C8")]
            [Address(RVA = "0x70EAE0", Offset = "0x70D4E0", VA = "0x18070EAE0")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060016C8 nativeRVA=0x70EAE0.
                // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
                return this.CloudTextureHeight__BackingField;
            }
            [Token(Token = "0x60016C9")]
            [Address(RVA = "0x871A40", Offset = "0x870440", VA = "0x180871A40")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x060016C9 nativeRVA=0x871A40.
                // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
                this.CloudTextureHeight__BackingField = value;
            }
        }

        [Token(Token = "0x1700086D")]
        public int CloudShadowsResolution
        {
            [Token(Token = "0x60016CA")]
            [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060016CA nativeRVA=0x75EB90.
                // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
                return this.CloudShadowsResolution__BackingField;
            }
            [Token(Token = "0x60016CB")]
            [Address(RVA = "0x75EBA0", Offset = "0x75D5A0", VA = "0x18075EBA0")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x060016CB nativeRVA=0x75EBA0.
                // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
                this.CloudShadowsResolution__BackingField = value;
            }
        }

        [Token(Token = "0x1700086E")]
        public RenderTexture CloudTexture
        {
            [Token(Token = "0x60016CC")]
            [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060016CC nativeRVA=0x78C440.
                // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
                return this.CloudTexture__BackingField;
            }
            [Token(Token = "0x60016CD")]
            [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016CD token=0x60016CD RVA=0x7D5EE0"); }
        }

        [Token(Token = "0x1700086F")]
        public RenderTexture CloudShadows
        {
            [Token(Token = "0x60016CE")]
            [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060016CE nativeRVA=0x72C150.
                // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
                return this.CloudShadows__BackingField;
            }
            [Token(Token = "0x60016CF")]
            [Address(RVA = "0x72C160", Offset = "0x72AB60", VA = "0x18072C160")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016CF token=0x60016CF RVA=0x72C160"); }
        }

        [Token(Token = "0x60016D0")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        public PrecomputationData(int resourceHash)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016D0 token=0x60016D0 RVA=0x6C2010");
        }

        [Token(Token = "0x60016D1")]
        [Address(RVA = "0x4A53F80", Offset = "0x4A52980", VA = "0x184A53F80")]
        public void Allocate(RenderStackStructure.CloudsStructure.CloudSystem.CloudLayer.CloudLayer cloudLayer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016D1 token=0x60016D1 RVA=0x4A53F80");
        }

        [Token(Token = "0x60016D2")]
        [Address(RVA = "0x4A54870", Offset = "0x4A53270", VA = "0x184A54870")]
        public void Release()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016D2 token=0x60016D2 RVA=0x4A54870");
        }
    }

    [Token(Token = "0x400166B")]
    [FieldOffset(Offset = "0x10")]
    private readonly Material _cloudLayerMaterial;

    [Token(Token = "0x400166C")]
    [FieldOffset(Offset = "0x18")]
    private readonly AmbientBuffer _ambientBuffer;

    [Token(Token = "0x400166D")]
    [FieldOffset(Offset = "0x20")]
    private readonly CloudMaterialCache _material;

    [Token(Token = "0x400166E")]
    [FieldOffset(Offset = "0x28")]
    private PrecomputationData _precomputedData;

    [Token(Token = "0x400166F")]
    [FieldOffset(Offset = "0x30")]
    private RenderStackStructure.CloudsStructure.CloudSystem.CloudLayer.CloudLayer _settings;

    [Token(Token = "0x4001670")]
    [FieldOffset(Offset = "0x38")]
    private Light _sun;

    [Token(Token = "0x4001671")]
    [FieldOffset(Offset = "0x40")]
    private bool _hasSun;

    [Token(Token = "0x4001672")]
    [FieldOffset(Offset = "0x41")]
    private bool _canContribute;

    [Token(Token = "0x4001673")]
    [FieldOffset(Offset = "0x44")]
    private float _lastTime;

    [Token(Token = "0x4001674")]
    [FieldOffset(Offset = "0x48")]
    private float _scrollFactor;

    [Token(Token = "0x4001675")]
    [FieldOffset(Offset = "0x50")]
    private Texture _cloudMap;

    [Token(Token = "0x4001676")]
    [FieldOffset(Offset = "0x58")]
    private Vector4 _flowParameters;

    [Token(Token = "0x4001677")]
    [FieldOffset(Offset = "0x68")]
    private Vector4 _textureBakeParams;

    [Token(Token = "0x4001678")]
    [FieldOffset(Offset = "0x78")]
    private Vector4 _textureBakeOpacities;

    [Token(Token = "0x4001679")]
    [FieldOffset(Offset = "0x88")]
    private Vector4 _textureBakeLayerParams;

    [Token(Token = "0x400167A")]
    [FieldOffset(Offset = "0x98")]
    private Vector4 _shadowParams;

    [Token(Token = "0x400167B")]
    [FieldOffset(Offset = "0xA8")]
    private Vector4 _shadowSunRight;

    [Token(Token = "0x400167C")]
    [FieldOffset(Offset = "0xB8")]
    private Vector4 _materialParams1;

    [Token(Token = "0x400167D")]
    [FieldOffset(Offset = "0xC8")]
    private Vector4 _materialParams2;

    [Token(Token = "0x400167E")]
    [FieldOffset(Offset = "0xD8")]
    private Vector4 _materialParams4;

    [Token(Token = "0x400167F")]
    [FieldOffset(Offset = "0xE8")]
    private Vector4 _planetCenterRadius;

    [Token(Token = "0x4001680")]
    [FieldOffset(Offset = "0xF8")]
    private Vector3 _sunDirection;

    [Token(Token = "0x4001681")]
    [FieldOffset(Offset = "0x104")]
    private Vector3 _sunUp;

    [Token(Token = "0x4001682")]
    [FieldOffset(Offset = "0x110")]
    private int _resourceHash;

    [Token(Token = "0x4001683")]
    [FieldOffset(Offset = "0x114")]
    private int _textureHash;

    [Token(Token = "0x4001684")]
    [FieldOffset(Offset = "0x118")]
    private int _shadowHash;

    [Token(Token = "0x4001685")]
    [FieldOffset(Offset = "0x11C")]
    private int _materialHash;

    [Token(Token = "0x4001686")]
    [FieldOffset(Offset = "0x120")]
    private int _flowHash;

    [Token(Token = "0x4001687")]
    [FieldOffset(Offset = "0x124")]
    private int _cameraCommandHash;

    [Token(Token = "0x17000847")]
    public AmbientBuffer AmbientBuffer
    {
        [Token(Token = "0x6001698")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06001698 nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._ambientBuffer;
        }
    }

    [Token(Token = "0x17000848")]
    public RenderStackStructure.CloudsStructure.CloudSystem.CloudLayer.CloudLayer Settings
    {
        [Token(Token = "0x6001699")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06001699 nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._settings;
        }
    }

    [Token(Token = "0x17000849")]
    public Light Sun
    {
        [Token(Token = "0x600169A")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x0600169A nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._sun;
        }
    }

    [Token(Token = "0x1700084A")]
    public bool HasSun
    {
        [Token(Token = "0x600169B")]
        [Address(RVA = "0x756830", Offset = "0x755230", VA = "0x180756830")]
        get
        {
            // Reimplemented token=0x0600169B nativeRVA=0x756830.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._hasSun;
        }
    }

    [Token(Token = "0x1700084B")]
    public bool CanContribute
    {
        [Token(Token = "0x600169C")]
        [Address(RVA = "0x8AB140", Offset = "0x8A9B40", VA = "0x1808AB140")]
        get
        {
            // Reimplemented token=0x0600169C nativeRVA=0x8AB140.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._canContribute;
        }
    }

    [Token(Token = "0x1700084C")]
    public float ScrollFactor
    {
        [Token(Token = "0x600169D")]
        [Address(RVA = "0xCCD1F0", Offset = "0xCCBBF0", VA = "0x180CCD1F0")]
        get
        {
            // Reimplemented token=0x0600169D nativeRVA=0xCCD1F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._scrollFactor;
        }
    }

    [Token(Token = "0x1700084D")]
    public Texture CloudMap
    {
        [Token(Token = "0x600169E")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        get
        {
            // Reimplemented token=0x0600169E nativeRVA=0x7226E0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._cloudMap;
        }
    }

    [Token(Token = "0x1700084E")]
    public Vector4 FlowParameters
    {
        [Token(Token = "0x600169F")]
        [Address(RVA = "0x1AAC9C0", Offset = "0x1AAB3C0", VA = "0x181AAC9C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600169F token=0x600169F RVA=0x1AAC9C0"); }
    }

    [Token(Token = "0x1700084F")]
    public Vector4 TextureBakeParams
    {
        [Token(Token = "0x60016A0")]
        [Address(RVA = "0x2221380", Offset = "0x221FD80", VA = "0x182221380")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016A0 token=0x60016A0 RVA=0x2221380"); }
    }

    [Token(Token = "0x17000850")]
    public Vector4 TextureBakeOpacities
    {
        [Token(Token = "0x60016A1")]
        [Address(RVA = "0x2057BE0", Offset = "0x20565E0", VA = "0x182057BE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016A1 token=0x60016A1 RVA=0x2057BE0"); }
    }

    [Token(Token = "0x17000851")]
    public Vector4 TextureBakeLayerParams
    {
        [Token(Token = "0x60016A2")]
        [Address(RVA = "0x2057C00", Offset = "0x2056600", VA = "0x182057C00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016A2 token=0x60016A2 RVA=0x2057C00"); }
    }

    [Token(Token = "0x17000852")]
    public Vector4 ShadowParams
    {
        [Token(Token = "0x60016A3")]
        [Address(RVA = "0x21E9CF0", Offset = "0x21E86F0", VA = "0x1821E9CF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016A3 token=0x60016A3 RVA=0x21E9CF0"); }
    }

    [Token(Token = "0x17000853")]
    public Vector4 ShadowSunRight
    {
        [Token(Token = "0x60016A4")]
        [Address(RVA = "0x2879620", Offset = "0x2878020", VA = "0x182879620")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016A4 token=0x60016A4 RVA=0x2879620"); }
    }

    [Token(Token = "0x17000854")]
    public Vector4 MaterialParams1
    {
        [Token(Token = "0x60016A5")]
        [Address(RVA = "0x4A52AB0", Offset = "0x4A514B0", VA = "0x184A52AB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016A5 token=0x60016A5 RVA=0x4A52AB0"); }
    }

    [Token(Token = "0x17000855")]
    public Vector4 MaterialParams2
    {
        [Token(Token = "0x60016A6")]
        [Address(RVA = "0x4A52AC0", Offset = "0x4A514C0", VA = "0x184A52AC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016A6 token=0x60016A6 RVA=0x4A52AC0"); }
    }

    [Token(Token = "0x17000856")]
    public Vector4 MaterialParams4
    {
        [Token(Token = "0x60016A7")]
        [Address(RVA = "0x2057CC0", Offset = "0x20566C0", VA = "0x182057CC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016A7 token=0x60016A7 RVA=0x2057CC0"); }
    }

    [Token(Token = "0x17000857")]
    public Vector4 PlanetCenterRadius
    {
        [Token(Token = "0x60016A8")]
        [Address(RVA = "0x2057CF0", Offset = "0x20566F0", VA = "0x182057CF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016A8 token=0x60016A8 RVA=0x2057CF0"); }
    }

    [Token(Token = "0x17000858")]
    public Vector3 SunDirection
    {
        [Token(Token = "0x60016A9")]
        [Address(RVA = "0x72C700", Offset = "0x72B100", VA = "0x18072C700")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016A9 token=0x60016A9 RVA=0x72C700"); }
    }

    [Token(Token = "0x17000859")]
    public Vector3 SunUp
    {
        [Token(Token = "0x60016AA")]
        [Address(RVA = "0x72C740", Offset = "0x72B140", VA = "0x18072C740")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016AA token=0x60016AA RVA=0x72C740"); }
    }

    [Token(Token = "0x1700085A")]
    public int ResourceHash
    {
        [Token(Token = "0x60016AB")]
        [Address(RVA = "0x729C30", Offset = "0x728630", VA = "0x180729C30")]
        get
        {
            // Reimplemented token=0x060016AB nativeRVA=0x729C30.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._resourceHash;
        }
    }

    [Token(Token = "0x1700085B")]
    public int TextureHash
    {
        [Token(Token = "0x60016AC")]
        [Address(RVA = "0x729C50", Offset = "0x728650", VA = "0x180729C50")]
        get
        {
            // Reimplemented token=0x060016AC nativeRVA=0x729C50.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._textureHash;
        }
    }

    [Token(Token = "0x1700085C")]
    public int ShadowHash
    {
        [Token(Token = "0x60016AD")]
        [Address(RVA = "0x729C70", Offset = "0x728670", VA = "0x180729C70")]
        get
        {
            // Reimplemented token=0x060016AD nativeRVA=0x729C70.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shadowHash;
        }
    }

    [Token(Token = "0x1700085D")]
    public int MaterialHash
    {
        [Token(Token = "0x60016AE")]
        [Address(RVA = "0x729C90", Offset = "0x728690", VA = "0x180729C90")]
        get
        {
            // Reimplemented token=0x060016AE nativeRVA=0x729C90.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._materialHash;
        }
    }

    [Token(Token = "0x1700085E")]
    public int FlowHash
    {
        [Token(Token = "0x60016AF")]
        [Address(RVA = "0x729CB0", Offset = "0x7286B0", VA = "0x180729CB0")]
        get
        {
            // Reimplemented token=0x060016AF nativeRVA=0x729CB0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._flowHash;
        }
    }

    [Token(Token = "0x1700085F")]
    public int CameraCommandHash
    {
        [Token(Token = "0x60016B0")]
        [Address(RVA = "0x729CD0", Offset = "0x7286D0", VA = "0x180729CD0")]
        get
        {
            // Reimplemented token=0x060016B0 nativeRVA=0x729CD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._cameraCommandHash;
        }
    }

    [Token(Token = "0x17000860")]
    public bool CanRender
    {
        [Token(Token = "0x60016B1")]
        [Address(RVA = "0x4A52AD0", Offset = "0x4A514D0", VA = "0x184A52AD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016B1 token=0x60016B1 RVA=0x4A52AD0"); }
    }

    [Token(Token = "0x17000861")]
    public bool IsTextureReady
    {
        [Token(Token = "0x60016B2")]
        [Address(RVA = "0x4A52C60", Offset = "0x4A51660", VA = "0x184A52C60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016B2 token=0x60016B2 RVA=0x4A52C60"); }
    }

    [Token(Token = "0x17000862")]
    public bool IsShadowReady
    {
        [Token(Token = "0x60016B3")]
        [Address(RVA = "0x4A52C90", Offset = "0x4A51690", VA = "0x184A52C90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016B3 token=0x60016B3 RVA=0x4A52C90"); }
    }

    [Token(Token = "0x17000863")]
    public RenderTexture CloudTexture
    {
        [Token(Token = "0x60016B4")]
        [Address(RVA = "0x4A52CC0", Offset = "0x4A516C0", VA = "0x184A52CC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016B4 token=0x60016B4 RVA=0x4A52CC0"); }
    }

    [Token(Token = "0x17000864")]
    public RenderTexture CloudShadows
    {
        [Token(Token = "0x60016B5")]
        [Address(RVA = "0x4A52CD0", Offset = "0x4A516D0", VA = "0x184A52CD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016B5 token=0x60016B5 RVA=0x4A52CD0"); }
    }

    [Token(Token = "0x17000865")]
    public int CloudTextureWidth
    {
        [Token(Token = "0x60016B6")]
        [Address(RVA = "0x4A52CE0", Offset = "0x4A516E0", VA = "0x184A52CE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016B6 token=0x60016B6 RVA=0x4A52CE0"); }
    }

    [Token(Token = "0x17000866")]
    public int CloudTextureHeight
    {
        [Token(Token = "0x60016B7")]
        [Address(RVA = "0x4A52CF0", Offset = "0x4A516F0", VA = "0x184A52CF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016B7 token=0x60016B7 RVA=0x4A52CF0"); }
    }

    [Token(Token = "0x17000867")]
    public int CloudShadowsResolution
    {
        [Token(Token = "0x60016B8")]
        [Address(RVA = "0x4A52D00", Offset = "0x4A51700", VA = "0x184A52D00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016B8 token=0x60016B8 RVA=0x4A52D00"); }
    }

    [Token(Token = "0x17000868")]
    public Material Material
    {
        [Token(Token = "0x60016B9")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x060016B9 nativeRVA=0x747140.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._cloudLayerMaterial;
        }
    }

    [Token(Token = "0x17000869")]
    public Texture CookieTexture
    {
        [Token(Token = "0x60016BA")]
        [Address(RVA = "0x4A52D10", Offset = "0x4A51710", VA = "0x184A52D10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016BA token=0x60016BA RVA=0x4A52D10"); }
    }

    [Token(Token = "0x1700086A")]
    public float CookieSize
    {
        [Token(Token = "0x60016BB")]
        [Address(RVA = "0x4A52E20", Offset = "0x4A51820", VA = "0x184A52E20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016BB token=0x60016BB RVA=0x4A52E20"); }
    }

    [Token(Token = "0x60016BC")]
    [Address(RVA = "0x4A52E40", Offset = "0x4A51840", VA = "0x184A52E40")]
    public CloudsResources()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016BC token=0x60016BC RVA=0x4A52E40");
    }

    [Token(Token = "0x60016BD")]
    [Address(RVA = "0x4A53140", Offset = "0x4A51B40", VA = "0x184A53140")]
    public void Prepare(
        RenderStackStructure.CloudsStructure.CloudSystem.CloudLayer.CloudLayer settings,
        ISky sky,
        Gradient ambientGradient,
        float time
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016BD token=0x60016BD RVA=0x4A53140");
    }

    [Token(Token = "0x60016BE")]
    [Address(RVA = "0x4A53380", Offset = "0x4A51D80", VA = "0x184A53380")]
    private void PrepareFrame(
        RenderStackStructure.CloudsStructure.CloudSystem.CloudLayer.CloudLayer settings,
        in CloudSunState sun,
        float time
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016BE token=0x60016BE RVA=0x4A53380");
    }

    [Token(Token = "0x60016BF")]
    [Address(RVA = "0x4A53A20", Offset = "0x4A52420", VA = "0x184A53A20")]
    private float AdvanceScroll(
        RenderStackStructure.CloudsStructure.CloudSystem.CloudLayer.CloudLayer settings,
        float time,
        bool canContribute
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016BF token=0x60016BF RVA=0x4A53A20");
    }

    [Token(Token = "0x60016C0")]
    [Address(RVA = "0x4A53AE0", Offset = "0x4A524E0", VA = "0x184A53AE0")]
    private bool EnsurePrecomputedData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016C0 token=0x60016C0 RVA=0x4A53AE0");
    }

    [Token(Token = "0x60016C1")]
    [Address(RVA = "0x4A53C20", Offset = "0x4A52620", VA = "0x184A53C20")]
    public void MarkTextureReady()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016C1 token=0x60016C1 RVA=0x4A53C20");
    }

    [Token(Token = "0x60016C2")]
    [Address(RVA = "0x4A53C50", Offset = "0x4A52650", VA = "0x184A53C50")]
    public void MarkShadowReady()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016C2 token=0x60016C2 RVA=0x4A53C50");
    }

    [Token(Token = "0x60016C3")]
    [Address(RVA = "0x4A53D70", Offset = "0x4A52770", VA = "0x184A53D70", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016C3 token=0x60016C3 RVA=0x4A53D70");
    }

    [Token(Token = "0x60016C4")]
    [Address(RVA = "0x4A53E20", Offset = "0x4A52820", VA = "0x184A53E20")]
    private static Material CreateMaterial()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016C4 token=0x60016C4 RVA=0x4A53E20");
    }

    [Token(Token = "0x60016C5")]
    [Address(RVA = "0x4A53F00", Offset = "0x4A52900", VA = "0x184A53F00")]
    private void ReleasePrecomputedData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016C5 token=0x60016C5 RVA=0x4A53F00");
    }
}
