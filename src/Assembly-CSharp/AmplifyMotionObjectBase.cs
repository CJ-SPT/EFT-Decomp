// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using AmplifyMotion;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x200006D")]
[AddComponentMenu("")]
public class AmplifyMotionObjectBase : MonoBehaviour
{
    [Token(Token = "0x200006E")]
    public enum MinMaxCurveState
    {
        [Token(Token = "0x400016E")]
        Scalar,

        [Token(Token = "0x400016F")]
        Curve,

        [Token(Token = "0x4000170")]
        TwoCurves,

        [Token(Token = "0x4000171")]
        TwoScalars,
    }

    [Token(Token = "0x4000165")]
    [FieldOffset(Offset = "0x0")]
    internal static bool ApplyToChildren;

    [Token(Token = "0x4000166")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private bool m_applyToChildren;

    [Token(Token = "0x4000167")]
    [FieldOffset(Offset = "0x24")]
    private ObjectType m_type;

    [Token(Token = "0x4000168")]
    [FieldOffset(Offset = "0x28")]
    private Dictionary<Camera, MotionState> m_states;

    [Token(Token = "0x4000169")]
    [FieldOffset(Offset = "0x30")]
    private bool m_fixedStep;

    [Token(Token = "0x400016A")]
    [FieldOffset(Offset = "0x34")]
    private int m_objectId;

    [Token(Token = "0x400016B")]
    [FieldOffset(Offset = "0x38")]
    private Vector3 m_lastPosition;

    [Token(Token = "0x400016C")]
    [FieldOffset(Offset = "0x44")]
    private int m_resetAtFrame;

    [Token(Token = "0x17000123")]
    internal bool FixedStep
    {
        [Token(Token = "0x6000301")]
        [Address(RVA = "0x70EAC0", Offset = "0x70D4C0", VA = "0x18070EAC0")]
        get
        {
            // Reimplemented token=0x06000301 nativeRVA=0x70EAC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_fixedStep;
        }
    }

    [Token(Token = "0x17000124")]
    internal int ObjectId
    {
        [Token(Token = "0x6000302")]
        [Address(RVA = "0x70EAD0", Offset = "0x70D4D0", VA = "0x18070EAD0")]
        get
        {
            // Reimplemented token=0x06000302 nativeRVA=0x70EAD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_objectId;
        }
    }

    [Token(Token = "0x17000125")]
    public ObjectType Type
    {
        [Token(Token = "0x6000303")]
        [Address(RVA = "0x70EAE0", Offset = "0x70D4E0", VA = "0x18070EAE0")]
        get
        {
            // Reimplemented token=0x06000303 nativeRVA=0x70EAE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_type;
        }
    }

    [Token(Token = "0x6000304")]
    [Address(RVA = "0x70EAF0", Offset = "0x70D4F0", VA = "0x18070EAF0")]
    internal void RegisterCamera(AmplifyMotionCamera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000304 token=0x6000304 RVA=0x70EAF0");
    }

    [Token(Token = "0x6000305")]
    [Address(RVA = "0x70F100", Offset = "0x70DB00", VA = "0x18070F100")]
    internal void UnregisterCamera(AmplifyMotionCamera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000305 token=0x6000305 RVA=0x70F100");
    }

    [Token(Token = "0x6000306")]
    [Address(RVA = "0x70F260", Offset = "0x70DC60", VA = "0x18070F260")]
    private bool InitializeType()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000306 token=0x6000306 RVA=0x70F260");
    }

    [Token(Token = "0x6000307")]
    [Address(RVA = "0x70F630", Offset = "0x70E030", VA = "0x18070F630")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000307 token=0x6000307 RVA=0x70F630");
    }

    [Token(Token = "0x6000308")]
    [Address(RVA = "0x70FA90", Offset = "0x70E490", VA = "0x18070FA90")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000308 token=0x6000308 RVA=0x70FA90");
    }

    [Token(Token = "0x6000309")]
    [Address(RVA = "0x70FAE0", Offset = "0x70E4E0", VA = "0x18070FAE0")]
    private void TryInitializeStates()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000309 token=0x6000309 RVA=0x70FAE0");
    }

    [Token(Token = "0x600030A")]
    [Address(RVA = "0x70FC60", Offset = "0x70E660", VA = "0x18070FC60")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600030A token=0x600030A RVA=0x70FC60");
    }

    [Token(Token = "0x600030B")]
    [Address(RVA = "0x70FE60", Offset = "0x70E860", VA = "0x18070FE60")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600030B token=0x600030B RVA=0x70FE60");
    }

    [Token(Token = "0x600030C")]
    [Address(RVA = "0x70FFA0", Offset = "0x70E9A0", VA = "0x18070FFA0")]
    private static void RecursiveResetMotionAtFrame(Transform transform, AmplifyMotionObjectBase obj, int frame)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600030C token=0x600030C RVA=0x70FFA0");
    }

    [Token(Token = "0x600030D")]
    [Address(RVA = "0x7102E0", Offset = "0x70ECE0", VA = "0x1807102E0")]
    public void ResetMotionNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600030D token=0x600030D RVA=0x7102E0");
    }

    [Token(Token = "0x600030E")]
    [Address(RVA = "0x7103A0", Offset = "0x70EDA0", VA = "0x1807103A0")]
    public void ResetMotionAtFrame(int frame)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600030E token=0x600030E RVA=0x7103A0");
    }

    [Token(Token = "0x600030F")]
    [Address(RVA = "0x710420", Offset = "0x70EE20", VA = "0x180710420")]
    private void CheckTeleportReset(AmplifyMotionEffectBase inst)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600030F token=0x600030F RVA=0x710420");
    }

    [Token(Token = "0x6000310")]
    [Address(RVA = "0x7105E0", Offset = "0x70EFE0", VA = "0x1807105E0")]
    internal void OnUpdateTransform(AmplifyMotionEffectBase inst, Camera camera, CommandBuffer updateCB, bool starting)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000310 token=0x6000310 RVA=0x7105E0");
    }

    [Token(Token = "0x6000311")]
    [Address(RVA = "0x710780", Offset = "0x70F180", VA = "0x180710780")]
    internal void OnRenderVectors(Camera camera, CommandBuffer renderCB, float scale, Quality quality)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000311 token=0x6000311 RVA=0x710780");
    }

    [Token(Token = "0x6000312")]
    [Address(RVA = "0x710860", Offset = "0x70F260", VA = "0x180710860")]
    public AmplifyMotionObjectBase()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000312 token=0x6000312 RVA=0x710860");
    }

    [Token(Token = "0x6000313")]
    [Address(RVA = "0x7109D0", Offset = "0x70F3D0", VA = "0x1807109D0")]
    static AmplifyMotionObjectBase()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000313 token=0x6000313 RVA=0x7109D0");
    }
}
