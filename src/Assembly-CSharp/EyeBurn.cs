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

[Token(Token = "0x2000D6D")]
public class EyeBurn : MonoBehaviour
{
    [Token(Token = "0x2000D6E")]
    private class EyeBurnSpot
    {
        [Token(Token = "0x4005062")]
        [FieldOffset(Offset = "0x10")]
        public Vector3 ScreenPosition;

        [Token(Token = "0x4005063")]
        [FieldOffset(Offset = "0x20")]
        public Material Material;

        [Token(Token = "0x4005064")]
        [FieldOffset(Offset = "0x28")]
        public float Rotation;

        [Token(Token = "0x4005065")]
        [FieldOffset(Offset = "0x2C")]
        public Vector3 Scale;

        [Token(Token = "0x4005066")]
        [FieldOffset(Offset = "0x38")]
        public float StartTime;

        [Token(Token = "0x4005067")]
        [FieldOffset(Offset = "0x3C")]
        public float MaxTime;

        [Token(Token = "0x6005C3A")]
        [Address(RVA = "0x1F8AF80", Offset = "0x1F89980", VA = "0x181F8AF80")]
        public EyeBurnSpot(Vector3 screenPosition, Material material, float rotation, Vector3 scale, float startTime, float maxTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C3A token=0x6005C3A RVA=0x1F8AF80");
        }
    }

    [Token(Token = "0x2000D6F")]
    [CompilerGenerated]
    private sealed class _003CTimeDisable_003Ed__35 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4005068")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4005069")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400506A")]
        [FieldOffset(Offset = "0x20")]
        public EyeBurn _003C_003E4__this;

        [Token(Token = "0x400506B")]
        [FieldOffset(Offset = "0x28")]
        public float t;

        [Token(Token = "0x400506C")]
        [FieldOffset(Offset = "0x2C")]
        private float _003CnormalizedTime_003E5__2;

        [Token(Token = "0x17000DE9")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6005C3E")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C3E token=0x6005C3E RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000DEA")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6005C40")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C40 token=0x6005C40 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6005C3B")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CTimeDisable_003Ed__35(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C3B token=0x6005C3B RVA=0x6C2010");
        }

        [Token(Token = "0x6005C3C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C3C token=0x6005C3C RVA=0x6C2000");
        }

        [Token(Token = "0x6005C3D")]
        [Address(RVA = "0x1F8B010", Offset = "0x1F89A10", VA = "0x181F8B010", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C3D token=0x6005C3D RVA=0x1F8B010");
        }

        [Token(Token = "0x6005C3F")]
        [Address(RVA = "0x1F8B0F0", Offset = "0x1F89AF0", VA = "0x181F8B0F0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C3F token=0x6005C3F RVA=0x1F8B0F0");
        }
    }

    [Token(Token = "0x400504D")]
    [FieldOffset(Offset = "0x20")]
    public Material EyeBurnScreenEffect;

    [Token(Token = "0x400504E")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Material[] _eyeBurnEffectMaterial;

    [Token(Token = "0x400504F")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Material[] _eyeBurnTrailMaterial;

    [Token(Token = "0x4005050")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Vector2 _scaleMinMax;

    [Token(Token = "0x4005051")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private float _eyeBurnMaxTime;

    [Token(Token = "0x4005052")]
    [FieldOffset(Offset = "0x44")]
    [SerializeField]
    private float TrailSpotEvery;

    [Token(Token = "0x4005053")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private float TrailSpotShift;

    [Token(Token = "0x4005054")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private AnimationCurve trailDecreaseCurve;

    [Token(Token = "0x4005055")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private int MaxTrailLength;

    [Token(Token = "0x4005056")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private AnimationCurve _scaleCoefCurve;

    [Token(Token = "0x4005057")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private bool EyesBurn__BackingField;

    [Token(Token = "0x4005058")]
    [FieldOffset(Offset = "0x69")]
    public bool IsPaused;

    [Token(Token = "0x4005059")]
    private const string ROTATION = "_Rotation";

    [Token(Token = "0x400505A")]
    private const string COEF = "_Coef";

    [Token(Token = "0x400505B")]
    [FieldOffset(Offset = "0x70")]
    private RenderTexture _eyeBurnRT;

    [Token(Token = "0x400505C")]
    [FieldOffset(Offset = "0x78")]
    private Coroutine _disableCoroutine;

    [Token(Token = "0x400505D")]
    [FieldOffset(Offset = "0x80")]
    private List<EyeBurnSpot> _flashes;

    [Token(Token = "0x400505E")]
    [FieldOffset(Offset = "0x88")]
    private int _currentTexture;

    [Token(Token = "0x400505F")]
    [FieldOffset(Offset = "0x8C")]
    private Vector3 _initialBurnPosition;

    [Token(Token = "0x4005060")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _eyeBurnTex;

    [Token(Token = "0x4005061")]
    [FieldOffset(Offset = "0x98")]
    protected SSAAPropagator _ssaaPropagator;

    [Token(Token = "0x17000DE8")]
    public bool EyesBurn
    {
        [Token(Token = "0x6005C23")]
        [Address(RVA = "0x714AA0", Offset = "0x7134A0", VA = "0x180714AA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06005C23 nativeRVA=0x714AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EyesBurn__BackingField;
        }
        [Token(Token = "0x6005C24")]
        [Address(RVA = "0x10C6AA0", Offset = "0x10C54A0", VA = "0x1810C6AA0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06005C24 nativeRVA=0x10C6AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.EyesBurn__BackingField = value;
        }
    }

    [Token(Token = "0x6005C25")]
    [Address(RVA = "0x1F88D50", Offset = "0x1F87750", VA = "0x181F88D50")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C25 token=0x6005C25 RVA=0x1F88D50");
    }

    [Token(Token = "0x6005C26")]
    [Address(RVA = "0x1F88D50", Offset = "0x1F87750", VA = "0x181F88D50")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C26 token=0x6005C26 RVA=0x1F88D50");
    }

    [Token(Token = "0x6005C27")]
    [Address(RVA = "0x1F88E90", Offset = "0x1F87890", VA = "0x181F88E90")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C27 token=0x6005C27 RVA=0x1F88E90");
    }

    [Token(Token = "0x6005C28")]
    [Address(RVA = "0x1F88F00", Offset = "0x1F87900", VA = "0x181F88F00")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C28 token=0x6005C28 RVA=0x1F88F00");
    }

    [Token(Token = "0x6005C29")]
    [Address(RVA = "0x1F893A0", Offset = "0x1F87DA0", VA = "0x181F893A0")]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C29 token=0x6005C29 RVA=0x1F893A0");
    }

    [Token(Token = "0x6005C2A")]
    [Address(RVA = "0x1F895B0", Offset = "0x1F87FB0", VA = "0x181F895B0")]
    public bool Burn(Vector3 position, float stregnth, Vector2 deltaRotation, out Vector2 viewportUv)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C2A token=0x6005C2A RVA=0x1F895B0");
    }

    [Token(Token = "0x6005C2B")]
    [Address(RVA = "0x1F899A0", Offset = "0x1F883A0", VA = "0x181F899A0")]
    public void BurnMainSpot(Vector3 position, float strength, float elapsedTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C2B token=0x6005C2B RVA=0x1F899A0");
    }

    [Token(Token = "0x6005C2C")]
    [Address(RVA = "0x1F89B80", Offset = "0x1F88580", VA = "0x181F89B80")]
    public void BurnMainSpotAtViewport(Vector2 viewportUv, float strength, float elapsedTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C2C token=0x6005C2C RVA=0x1F89B80");
    }

    [Token(Token = "0x6005C2D")]
    [Address(RVA = "0x1F89BE0", Offset = "0x1F885E0", VA = "0x181F89BE0")]
    private void AddMainSpot(Vector3 screenPosition, float strength, float time, float elapsedTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C2D token=0x6005C2D RVA=0x1F89BE0");
    }

    [Token(Token = "0x6005C2E")]
    [Address(RVA = "0x1F89DE0", Offset = "0x1F887E0", VA = "0x181F89DE0")]
    public void Draw(Vector3 position, Vector3 scale, float rotation, Material material, float coef, float scaleCoef)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C2E token=0x6005C2E RVA=0x1F89DE0");
    }

    [Token(Token = "0x6005C2F")]
    [Address(RVA = "0x1F8A0C0", Offset = "0x1F88AC0", VA = "0x181F8A0C0")]
    private RenderTexture GetOrCreateEyeBurnRenderTexture()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C2F token=0x6005C2F RVA=0x1F8A0C0");
    }

    [Token(Token = "0x6005C30")]
    [Address(RVA = "0x1F8A310", Offset = "0x1F88D10", VA = "0x181F8A310")]
    [IteratorStateMachine(typeof(_003CTimeDisable_003Ed__35))]
    private IEnumerator TimeDisable(float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C30 token=0x6005C30 RVA=0x1F8A310");
    }

    [Token(Token = "0x6005C31")]
    [Address(RVA = "0x1F8A3D0", Offset = "0x1F88DD0", VA = "0x181F8A3D0")]
    private void AddEyeBurn(Vector3 screenPosition, Vector3 scale, float eyeBurnTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C31 token=0x6005C31 RVA=0x1F8A3D0");
    }

    [Token(Token = "0x6005C32")]
    [Address(RVA = "0x1F8A420", Offset = "0x1F88E20", VA = "0x181F8A420")]
    private void AddEyeBurn(Vector3 screenPosition, Vector3 scale, float eyeBurnTime, float elapsedTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C32 token=0x6005C32 RVA=0x1F8A420");
    }

    [Token(Token = "0x6005C33")]
    [Address(RVA = "0x1F8A6A0", Offset = "0x1F890A0", VA = "0x181F8A6A0")]
    private void AddTrailEyeburn(Vector3 direction, Vector3 scale, float eyeBurnTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C33 token=0x6005C33 RVA=0x1F8A6A0");
    }

    [Token(Token = "0x6005C34")]
    [Address(RVA = "0x1F8AB60", Offset = "0x1F89560", VA = "0x181F8AB60")]
    private bool IsScreenPositionCorrect(Vector3 screenPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C34 token=0x6005C34 RVA=0x1F8AB60");
    }

    [Token(Token = "0x6005C35")]
    [Address(RVA = "0x1F8ABA0", Offset = "0x1F895A0", VA = "0x181F8ABA0")]
    private Vector3 ScreenPositionToUV(Vector3 screenPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C35 token=0x6005C35 RVA=0x1F8ABA0");
    }

    [Token(Token = "0x6005C36")]
    [Address(RVA = "0x1F8ABE0", Offset = "0x1F895E0", VA = "0x181F8ABE0")]
    public void ClearEyeBurnRT()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C36 token=0x6005C36 RVA=0x1F8ABE0");
    }

    [Token(Token = "0x6005C37")]
    [Address(RVA = "0x1F8AD30", Offset = "0x1F89730", VA = "0x181F8AD30")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C37 token=0x6005C37 RVA=0x1F8AD30");
    }

    [Token(Token = "0x6005C38")]
    [Address(RVA = "0x1F8AE10", Offset = "0x1F89810", VA = "0x181F8AE10")]
    public EyeBurn()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C38 token=0x6005C38 RVA=0x1F8AE10");
    }

    [Token(Token = "0x6005C39")]
    [Address(RVA = "0x1F8AF20", Offset = "0x1F89920", VA = "0x181F8AF20")]
    static EyeBurn()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C39 token=0x6005C39 RVA=0x1F8AF20");
    }
}
