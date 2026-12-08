// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Serialization;

[Token(Token = "0x2000E62")]
[RequireComponent(typeof(Camera))]
public class VisorEffect : MonoBehaviour, IVisorEffect
{
    [Token(Token = "0x2000E63")]
    public enum EMask
    {
        [Token(Token = "0x400589D")]
        NoMask,

        [Token(Token = "0x400589E")]
        Narrow,

        [Token(Token = "0x400589F")]
        Wide,
    }

    [Serializable]
    [Token(Token = "0x2000E64")]
    public class VisorMask
    {
        [Token(Token = "0x40058A0")]
        [FieldOffset(Offset = "0x10")]
        public EMask EMask;

        [Token(Token = "0x40058A1")]
        [FieldOffset(Offset = "0x18")]
        public Texture Texture;

        [Token(Token = "0x60061C8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public VisorMask()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061C8 token=0x60061C8 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2000E65")]
    [CompilerGenerated]
    private sealed class _003CHitSwing_003Ed__88 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40058A2")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40058A3")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x40058A4")]
        [FieldOffset(Offset = "0x20")]
        public VisorEffect _003C_003E4__this;

        [Token(Token = "0x40058A5")]
        [FieldOffset(Offset = "0x28")]
        private float _003CrndX_003E5__2;

        [Token(Token = "0x40058A6")]
        [FieldOffset(Offset = "0x2C")]
        private float _003CrndY_003E5__3;

        [Token(Token = "0x40058A7")]
        [FieldOffset(Offset = "0x30")]
        private float _003Ci_003E5__4;

        [Token(Token = "0x17000F0A")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60061CC")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061CC token=0x60061CC RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000F0B")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60061CE")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061CE token=0x60061CE RVA=0x765DD0"); }
        }

        [Token(Token = "0x60061C9")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CHitSwing_003Ed__88(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061C9 token=0x60061C9 RVA=0x6C2010");
        }

        [Token(Token = "0x60061CA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061CA token=0x60061CA RVA=0x6C2000");
        }

        [Token(Token = "0x60061CB")]
        [Address(RVA = "0x203CC90", Offset = "0x203B690", VA = "0x18203CC90", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061CB token=0x60061CB RVA=0x203CC90");
        }

        [Token(Token = "0x60061CD")]
        [Address(RVA = "0x203CF40", Offset = "0x203B940", VA = "0x18203CF40", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061CD token=0x60061CD RVA=0x203CF40");
        }
    }

    [Token(Token = "0x4005864")]
    private const string MASK = "_Mask";

    [Token(Token = "0x4005865")]
    private const string PARAMETER = "_Parameter";

    [Token(Token = "0x4005866")]
    private const string SWINGVALUE = "_SwingValue";

    [Token(Token = "0x4005867")]
    private const string HITZOOMVALUE = "_HitZoomValue";

    [Token(Token = "0x4005868")]
    private const string SCRATCHESTEX = "_ScratchesTex";

    [Token(Token = "0x4005869")]
    private const string SCRATCHESINTENSITY = "_ScratcesIntensity";

    [Token(Token = "0x400586A")]
    private const string BLURMASK = "_BlurMask";

    [Token(Token = "0x400586B")]
    private const string DISTORTMASK = "_DistortMask";

    [Token(Token = "0x400586C")]
    private const string GLASSDAMAGETEX = "_GlassDamageTex";

    [Token(Token = "0x400586D")]
    private const string ROTATION = "_Rotation";

    [Token(Token = "0x400586E")]
    private const string DISTORTINTENSITY = "_DistortIntensity";

    [Token(Token = "0x400586F")]
    private const string INTENSITY = "_Intensity";

    [Token(Token = "0x4005870")]
    private const string EDGEFADE = "_EdgeFade";

    [Token(Token = "0x4005871")]
    private const string BLURTEX = "_BlurTex";

    [Token(Token = "0x4005872")]
    private const string MINLIGHTVALUE = "_MinLightValue";

    [Token(Token = "0x4005873")]
    private const string ISAFFECTEDBYLIGHT = "_IsAffectedByLight";

    [Token(Token = "0x4005874")]
    [FieldOffset(Offset = "0x20")]
    [Range(0f, 1f)]
    public float Intensity;

    [Token(Token = "0x4005875")]
    [FieldOffset(Offset = "0x28")]
    public AnimationCurve EdgeFadeCurve;

    [Token(Token = "0x4005876")]
    [FieldOffset(Offset = "0x30")]
    public Shader VisorShader;

    [Token(Token = "0x4005877")]
    [FieldOffset(Offset = "0x38")]
    public List<VisorMask> VisorMasks;

    [Token(Token = "0x4005878")]
    [FieldOffset(Offset = "0x40")]
    public Texture Mask;

    [Token(Token = "0x4005879")]
    [FieldOffset(Offset = "0x48")]
    public Texture Scratches;

    [Token(Token = "0x400587A")]
    [FieldOffset(Offset = "0x50")]
    [Range(0f, 1f)]
    public float ScratcesIntensity;

    [Token(Token = "0x400587B")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private Material _glassDamageMaterial;

    [Token(Token = "0x400587C")]
    [FieldOffset(Offset = "0x60")]
    [Range(0f, 1f)]
    public float MinLightValue;

    [Token(Token = "0x400587D")]
    [FieldOffset(Offset = "0x64")]
    public bool IsAffectedByLight;

    [Token(Token = "0x400587E")]
    [FieldOffset(Offset = "0x68")]
    private RenderTexture _glassDamageRenderTexture;

    [Token(Token = "0x400587F")]
    [FieldOffset(Offset = "0x70")]
    public GameObject VisorEffectPrefab;

    [Token(Token = "0x4005880")]
    [FieldOffset(Offset = "0x78")]
    [Header("Blur")]
    public Texture BlurMask;

    [Token(Token = "0x4005881")]
    [FieldOffset(Offset = "0x80")]
    [Range(0f, 2f)]
    public int downsample;

    [Token(Token = "0x4005882")]
    [FieldOffset(Offset = "0x84")]
    [Range(0f, 10f)]
    public float blurSize;

    [Token(Token = "0x4005883")]
    [FieldOffset(Offset = "0x88")]
    [Range(1f, 4f)]
    public int blurIterations;

    [Token(Token = "0x4005884")]
    [FieldOffset(Offset = "0x90")]
    [Header("Distort")]
    public Texture DistortMask;

    [Token(Token = "0x4005885")]
    [FieldOffset(Offset = "0x98")]
    public float DistortIntensity;

    [Token(Token = "0x4005886")]
    [FieldOffset(Offset = "0x9C")]
    [Header("Swing")]
    [Range(-1f, 1f)]
    public float SwingValue;

    [Token(Token = "0x4005887")]
    [FieldOffset(Offset = "0xA0")]
    public AnimationCurve DX;

    [Token(Token = "0x4005888")]
    [FieldOffset(Offset = "0xA8")]
    public AnimationCurve DY;

    [Token(Token = "0x4005889")]
    [FieldOffset(Offset = "0xB0")]
    public AnimationCurve HitSwingCurve;

    [Token(Token = "0x400588A")]
    [FieldOffset(Offset = "0xB8")]
    public AnimationCurve WalkRotation;

    [Token(Token = "0x400588B")]
    [FieldOffset(Offset = "0xC0")]
    public float HitZoomMultiply;

    [Token(Token = "0x400588C")]
    [FieldOffset(Offset = "0xC4")]
    private bool _couldBeSwinged;

    [Token(Token = "0x400588D")]
    [FieldOffset(Offset = "0xC8")]
    private float _curveTime;

    [Token(Token = "0x400588E")]
    [FieldOffset(Offset = "0xCC")]
    private Vector2 _swingValue;

    [Token(Token = "0x400588F")]
    [FieldOffset(Offset = "0xD4")]
    private float _currentWalkRotation;

    [Token(Token = "0x4005890")]
    [FieldOffset(Offset = "0xD8")]
    private Vector2 _currentHitdir;

    [Token(Token = "0x4005891")]
    [FieldOffset(Offset = "0xE0")]
    private float _currentHitZoom;

    [Token(Token = "0x4005892")]
    [FieldOffset(Offset = "0xE4")]
    private bool _visible;

    [Token(Token = "0x4005893")]
    [FieldOffset(Offset = "0xE8")]
    protected SSAAPropagator _ssaaPropagator;

    [Token(Token = "0x4005894")]
    [FieldOffset(Offset = "0xF0")]
    [HideInInspector]
    [SerializeField]
    [FormerlySerializedAs("StepFrequency")]
    private float _stepFrequency;

    [Token(Token = "0x4005895")]
    [FieldOffset(Offset = "0xF4")]
    [HideInInspector]
    [SerializeField]
    [FormerlySerializedAs("Velocity")]
    private float _velocity;

    [Token(Token = "0x4005896")]
    [FieldOffset(Offset = "0xF8")]
    private Material _material;

    [Token(Token = "0x4005897")]
    [FieldOffset(Offset = "0x100")]
    private Material _materialUnlit;

    [Token(Token = "0x4005898")]
    [FieldOffset(Offset = "0x108")]
    private Dictionary<EMask, Texture> _visorMaskDictionary;

    [Token(Token = "0x4005899")]
    [FieldOffset(Offset = "0x110")]
    [SerializeField]
    private Shader _blurShader;

    [Token(Token = "0x400589A")]
    [FieldOffset(Offset = "0x118")]
    private Material _blurMaterial;

    [Token(Token = "0x400589B")]
    [FieldOffset(Offset = "0x120")]
    private GameObject _visorPoint;

    [Token(Token = "0x17000F06")]
    public bool IsEnabled
    {
        [Token(Token = "0x60061A9")]
        [Address(RVA = "0x8209B0", Offset = "0x81F3B0", VA = "0x1808209B0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061A9 token=0x60061A9 RVA=0x8209B0"); }
        [Token(Token = "0x60061AA")]
        [Address(RVA = "0x820A50", Offset = "0x81F450", VA = "0x180820A50", Slot = "5")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061AA token=0x60061AA RVA=0x820A50"); }
    }

    [Token(Token = "0x17000F07")]
    public bool Visible
    {
        [Token(Token = "0x60061AB")]
        [Address(RVA = "0x1CF4400", Offset = "0x1CF2E00", VA = "0x181CF4400", Slot = "6")]
        get
        {
            // Reimplemented token=0x060061AB nativeRVA=0x1CF4400.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._visible;
        }
        [Token(Token = "0x60061AC")]
        [Address(RVA = "0x2038980", Offset = "0x2037380", VA = "0x182038980", Slot = "7")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061AC token=0x60061AC RVA=0x2038980"); }
    }

    [Token(Token = "0x17000F08")]
    public float StepFrequency
    {
        [Token(Token = "0x60061AD")]
        [Address(RVA = "0xFCDB50", Offset = "0xFCC550", VA = "0x180FCDB50", Slot = "8")]
        get
        {
            // Reimplemented token=0x060061AD nativeRVA=0xFCDB50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._stepFrequency;
        }
        [Token(Token = "0x60061AE")]
        [Address(RVA = "0x20389B0", Offset = "0x20373B0", VA = "0x1820389B0", Slot = "9")]
        set
        {
            // Reimplemented token=0x060061AE nativeRVA=0x20389B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._stepFrequency = value;
        }
    }

    [Token(Token = "0x17000F09")]
    public float Velocity
    {
        [Token(Token = "0x60061AF")]
        [Address(RVA = "0x1D42270", Offset = "0x1D40C70", VA = "0x181D42270", Slot = "10")]
        get
        {
            // Reimplemented token=0x060061AF nativeRVA=0x1D42270.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._velocity;
        }
        [Token(Token = "0x60061B0")]
        [Address(RVA = "0x1DE74F0", Offset = "0x1DE5EF0", VA = "0x181DE74F0", Slot = "11")]
        set
        {
            // Reimplemented token=0x060061B0 nativeRVA=0x1DE74F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._velocity = value;
        }
    }

    [Token(Token = "0x60061B1")]
    [Address(RVA = "0x20389C0", Offset = "0x20373C0", VA = "0x1820389C0")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061B1 token=0x60061B1 RVA=0x20389C0");
    }

    [Token(Token = "0x60061B2")]
    [Address(RVA = "0x20389D0", Offset = "0x20373D0", VA = "0x1820389D0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061B2 token=0x60061B2 RVA=0x20389D0");
    }

    [Token(Token = "0x60061B3")]
    [Address(RVA = "0x2038A70", Offset = "0x2037470", VA = "0x182038A70")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061B3 token=0x60061B3 RVA=0x2038A70");
    }

    [Token(Token = "0x60061B4")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061B4 token=0x60061B4 RVA=0x6C2000");
    }

    [Token(Token = "0x60061B5")]
    [Address(RVA = "0x2038C00", Offset = "0x2037600", VA = "0x182038C00")]
    private RenderTexture GetOrCreateGlassRenderTexture()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061B5 token=0x60061B5 RVA=0x2038C00");
    }

    [Token(Token = "0x60061B6")]
    [Address(RVA = "0x2038E60", Offset = "0x2037860", VA = "0x182038E60", Slot = "15")]
    public void SetIntensity(float intensity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061B6 token=0x60061B6 RVA=0x2038E60");
    }

    [Token(Token = "0x60061B7")]
    [Address(RVA = "0x2038E90", Offset = "0x2037890", VA = "0x182038E90", Slot = "13")]
    public void SetMask(EMask mask)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061B7 token=0x60061B7 RVA=0x2038E90");
    }

    [Token(Token = "0x60061B8")]
    [Address(RVA = "0x20391F0", Offset = "0x2037BF0", VA = "0x1820391F0", Slot = "14")]
    public void DrawScratches(byte seed, int hitCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061B8 token=0x60061B8 RVA=0x20391F0");
    }

    [Token(Token = "0x60061B9")]
    [Address(RVA = "0x2039750", Offset = "0x2038150", VA = "0x182039750", Slot = "12")]
    public void BreakCompletely(byte seed, bool isBroken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061B9 token=0x60061B9 RVA=0x2039750");
    }

    [Token(Token = "0x60061BA")]
    [Address(RVA = "0x203A550", Offset = "0x2038F50", VA = "0x18203A550")]
    public void Draw(Vector3 position, Vector3 scale, float rotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061BA token=0x60061BA RVA=0x203A550");
    }

    [Token(Token = "0x60061BB")]
    [Address(RVA = "0x2038A70", Offset = "0x2037470", VA = "0x182038A70")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061BB token=0x60061BB RVA=0x2038A70");
    }

    [Token(Token = "0x60061BC")]
    [Address(RVA = "0x203A7E0", Offset = "0x20391E0", VA = "0x18203A7E0")]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061BC token=0x60061BC RVA=0x203A7E0");
    }

    [Token(Token = "0x60061BD")]
    [Address(RVA = "0x203A9C0", Offset = "0x20393C0", VA = "0x18203A9C0")]
    private void OnRenderImageImpl(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061BD token=0x60061BD RVA=0x203A9C0");
    }

    [Token(Token = "0x60061BE")]
    [Address(RVA = "0x203B260", Offset = "0x2039C60", VA = "0x18203B260")]
    public void Modify(ref RenderTexture source, ref RenderTexture myTex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061BE token=0x60061BE RVA=0x203B260");
    }

    [Token(Token = "0x60061BF")]
    [Address(RVA = "0x203B990", Offset = "0x203A390", VA = "0x18203B990")]
    private void SetDefault()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061BF token=0x60061BF RVA=0x203B990");
    }

    [Token(Token = "0x60061C0")]
    [Address(RVA = "0x203BAF0", Offset = "0x203A4F0", VA = "0x18203BAF0")]
    private void ClearAllTextures()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061C0 token=0x60061C0 RVA=0x203BAF0");
    }

    [Token(Token = "0x60061C1")]
    [Address(RVA = "0x203BC20", Offset = "0x203A620", VA = "0x18203BC20")]
    private Material GetMaterial()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061C1 token=0x60061C1 RVA=0x203BC20");
    }

    [Token(Token = "0x60061C2")]
    [Address(RVA = "0x203BDA0", Offset = "0x203A7A0", VA = "0x18203BDA0")]
    private Material GetBlurMaterial()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061C2 token=0x60061C2 RVA=0x203BDA0");
    }

    [Token(Token = "0x60061C3")]
    [Address(RVA = "0x203C150", Offset = "0x203AB50", VA = "0x18203C150")]
    private void SetSwing(Material material)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061C3 token=0x60061C3 RVA=0x203C150");
    }

    [Token(Token = "0x60061C4")]
    [Address(RVA = "0x203C620", Offset = "0x203B020", VA = "0x18203C620")]
    [IteratorStateMachine(typeof(_003CHitSwing_003Ed__88))]
    private IEnumerator HitSwing()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061C4 token=0x60061C4 RVA=0x203C620");
    }

    [Token(Token = "0x60061C5")]
    [Address(RVA = "0x203C6C0", Offset = "0x203B0C0", VA = "0x18203C6C0")]
    private void CreateVisorPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061C5 token=0x60061C5 RVA=0x203C6C0");
    }

    [Token(Token = "0x60061C6")]
    [Address(RVA = "0x203C910", Offset = "0x203B310", VA = "0x18203C910")]
    private void CreateVisorMaskDictionary()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061C6 token=0x60061C6 RVA=0x203C910");
    }

    [Token(Token = "0x60061C7")]
    [Address(RVA = "0x203CAB0", Offset = "0x203B4B0", VA = "0x18203CAB0")]
    public VisorEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060061C7 token=0x60061C7 RVA=0x203CAB0");
    }
}
