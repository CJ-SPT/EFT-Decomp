// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using EFT.Ballistics;
using Il2CppDummyDll;
using UnityEngine;

namespace AbsolutDecals;

[Token(Token = "0x2000F65")]
[ExecuteInEditMode]
[Obfuscation(Exclude = true)]
public class DecalProjector : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x2000F66")]
    public enum ProjectionDirections
    {
        [Token(Token = "0x4005FDA")]
        PositiveX,

        [Token(Token = "0x4005FDB")]
        NegativeX,

        [Token(Token = "0x4005FDC")]
        PositiveY,

        [Token(Token = "0x4005FDD")]
        NegativeY,

        [Token(Token = "0x4005FDE")]
        PositiveZ,

        [Token(Token = "0x4005FDF")]
        NegativeZ,
    }

    [Token(Token = "0x2000F67")]
    public enum ProjectorState
    {
        [Token(Token = "0x4005FE1")]
        Unbaked,

        [Token(Token = "0x4005FE2")]
        BakedToUniqueMesh,

        [Token(Token = "0x4005FE3")]
        BakedToCommonMesh,

        [Token(Token = "0x4005FE4")]
        BakedInProjectorSpace,

        [Token(Token = "0x4005FE5")]
        WaitingForSaveOnDisc,
    }

    [Token(Token = "0x2000F68")]
    [CompilerGenerated]
    private sealed class _003CWaitAndBake_003Ed__48 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4005FE6")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4005FE7")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4005FE8")]
        [FieldOffset(Offset = "0x20")]
        public bool isStaic;

        [Token(Token = "0x4005FE9")]
        [FieldOffset(Offset = "0x28")]
        public DecalProjector _003C_003E4__this;

        [Token(Token = "0x17001022")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6006833")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006833 token=0x6006833 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001023")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6006835")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006835 token=0x6006835 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6006830")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CWaitAndBake_003Ed__48(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006830 token=0x6006830 RVA=0x6C2010");
        }

        [Token(Token = "0x6006831")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006831 token=0x6006831 RVA=0x6C2000");
        }

        [Token(Token = "0x6006832")]
        [Address(RVA = "0x20EB990", Offset = "0x20EA390", VA = "0x1820EB990", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006832 token=0x6006832 RVA=0x20EB990");
        }

        [Token(Token = "0x6006834")]
        [Address(RVA = "0x20EBA70", Offset = "0x20EA470", VA = "0x1820EBA70", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006834 token=0x6006834 RVA=0x20EBA70");
        }
    }

    [Token(Token = "0x4005FCA")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    public DecalSystem.SingleDecal Decal;

    [Token(Token = "0x4005FCB")]
    [FieldOffset(Offset = "0x28")]
    private ProjectionDirections _projectionDirection;

    [Token(Token = "0x4005FCC")]
    [FieldOffset(Offset = "0x2C")]
    [SerializeField]
    public bool ShowSelf;

    [Token(Token = "0x4005FCD")]
    [FieldOffset(Offset = "0x2D")]
    [SerializeField]
    private bool _updateOnlyWhenChange;

    [Token(Token = "0x4005FCE")]
    [FieldOffset(Offset = "0x2E")]
    [SerializeField]
    private bool _bakeToReusableMesh;

    [Token(Token = "0x4005FCF")]
    [FieldOffset(Offset = "0x2F")]
    [CompilerGenerated]
    private bool DontBakeInEditor__BackingField;

    [Token(Token = "0x4005FD0")]
    [FieldOffset(Offset = "0x30")]
    private Vector3 _bakedPosition;

    [Token(Token = "0x4005FD1")]
    [FieldOffset(Offset = "0x40")]
    private MeshRenderer _meshRenderer;

    [Token(Token = "0x4005FD2")]
    [FieldOffset(Offset = "0x48")]
    private MeshFilter _meshFilter;

    [Token(Token = "0x4005FD3")]
    [FieldOffset(Offset = "0x50")]
    private Vector3 _prevPosition;

    [Token(Token = "0x4005FD4")]
    [FieldOffset(Offset = "0x5C")]
    private Vector3 _prevRotation;

    [Token(Token = "0x4005FD5")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private Transform Transform__BackingField;

    [Token(Token = "0x4005FD6")]
    [FieldOffset(Offset = "0x70")]
    [HideInInspector]
    public ProjectorState CurrentState;

    [Token(Token = "0x4005FD7")]
    [FieldOffset(Offset = "0x0")]
    private static int _index;

    [Token(Token = "0x4005FD8")]
    [FieldOffset(Offset = "0x4")]
    private static bool _locked;

    [Token(Token = "0x1700101C")]
    public bool DontBakeInEditor
    {
        [Token(Token = "0x6006812")]
        [Address(RVA = "0x20E8D20", Offset = "0x20E7720", VA = "0x1820E8D20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006812 nativeRVA=0x20E8D20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DontBakeInEditor__BackingField;
        }
        [Token(Token = "0x6006813")]
        [Address(RVA = "0x20E8D30", Offset = "0x20E7730", VA = "0x1820E8D30")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06006813 nativeRVA=0x20E8D30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.DontBakeInEditor__BackingField = value;
        }
    }

    [Token(Token = "0x1700101D")]
    public Transform Transform
    {
        [Token(Token = "0x6006814")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006814 nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Transform__BackingField;
        }
        [Token(Token = "0x6006815")]
        [Address(RVA = "0x722840", Offset = "0x721240", VA = "0x180722840")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006815 token=0x6006815 RVA=0x722840"); }
    }

    [Token(Token = "0x1700101E")]
    public ProjectionDirections ProjectionDirection
    {
        [Token(Token = "0x6006817")]
        [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90")]
        get
        {
            // Reimplemented token=0x06006817 nativeRVA=0x75EB90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._projectionDirection;
        }
        [Token(Token = "0x6006816")]
        [Address(RVA = "0x75EBA0", Offset = "0x75D5A0", VA = "0x18075EBA0")]
        set
        {
            // Reimplemented token=0x06006816 nativeRVA=0x75EBA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._projectionDirection = value;
        }
    }

    [Token(Token = "0x1700101F")]
    public bool BakedInReusableMesh
    {
        [Token(Token = "0x6006819")]
        [Address(RVA = "0x20E8D50", Offset = "0x20E7750", VA = "0x1820E8D50")]
        get
        {
            // Reimplemented token=0x06006819 nativeRVA=0x20E8D50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._bakeToReusableMesh;
        }
        [Token(Token = "0x6006818")]
        [Address(RVA = "0x20E8D40", Offset = "0x20E7740", VA = "0x1820E8D40")]
        set
        {
            // Reimplemented token=0x06006818 nativeRVA=0x20E8D40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._bakeToReusableMesh = value;
        }
    }

    [Token(Token = "0x17001020")]
    public Vector3 ProjectionDirectionVector
    {
        [Token(Token = "0x600681A")]
        [Address(RVA = "0x20E8D60", Offset = "0x20E7760", VA = "0x1820E8D60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600681A token=0x600681A RVA=0x20E8D60"); }
    }

    [Token(Token = "0x17001021")]
    public Vector3 ProjectionDirectionVectorLocal
    {
        [Token(Token = "0x600681B")]
        [Address(RVA = "0x20E8DC0", Offset = "0x20E77C0", VA = "0x1820E8DC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600681B token=0x600681B RVA=0x20E8DC0"); }
    }

    [Token(Token = "0x600681C")]
    [Address(RVA = "0x20E8E30", Offset = "0x20E7830", VA = "0x1820E8E30")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600681C token=0x600681C RVA=0x20E8E30");
    }

    [Token(Token = "0x600681D")]
    [Address(RVA = "0x20E9400", Offset = "0x20E7E00", VA = "0x1820E9400")]
    private void DrawGizmo(bool selected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600681D token=0x600681D RVA=0x20E9400");
    }

    [Token(Token = "0x600681E")]
    [Address(RVA = "0x20E9910", Offset = "0x20E8310", VA = "0x1820E9910")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600681E token=0x600681E RVA=0x20E9910");
    }

    [Token(Token = "0x600681F")]
    [Address(RVA = "0x20E9B90", Offset = "0x20E8590", VA = "0x1820E9B90")]
    private void InitializeMesh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600681F token=0x600681F RVA=0x20E9B90");
    }

    [Token(Token = "0x6006820")]
    [Address(RVA = "0x20E9ED0", Offset = "0x20E88D0", VA = "0x1820E9ED0")]
    public void OnDrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006820 token=0x6006820 RVA=0x20E9ED0");
    }

    [Token(Token = "0x6006821")]
    [Address(RVA = "0x20E9EE0", Offset = "0x20E88E0", VA = "0x1820E9EE0")]
    public void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006821 token=0x6006821 RVA=0x20E9EE0");
    }

    [Token(Token = "0x6006822")]
    [Address(RVA = "0x20E9EF0", Offset = "0x20E88F0", VA = "0x1820E9EF0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006822 token=0x6006822 RVA=0x20E9EF0");
    }

    [Token(Token = "0x6006823")]
    [Address(RVA = "0x20EA110", Offset = "0x20E8B10", VA = "0x1820EA110")]
    public void BakeToMesh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006823 token=0x6006823 RVA=0x20EA110");
    }

    [Token(Token = "0x6006824")]
    [Address(RVA = "0x20EA3A0", Offset = "0x20E8DA0", VA = "0x1820EA3A0")]
    public void BakeToUniqueMesh(bool inProjectorSpace = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006824 token=0x6006824 RVA=0x20EA3A0");
    }

    [Token(Token = "0x6006825")]
    [Address(RVA = "0x20EA830", Offset = "0x20E9230", VA = "0x1820EA830")]
    public void ResetState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006825 token=0x6006825 RVA=0x20EA830");
    }

    [Token(Token = "0x6006826")]
    [Address(RVA = "0x20EA840", Offset = "0x20E9240", VA = "0x1820EA840")]
    public void UnbakeFromMesh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006826 token=0x6006826 RVA=0x20EA840");
    }

    [Token(Token = "0x6006827")]
    [Address(RVA = "0x20EA970", Offset = "0x20E9370", VA = "0x1820EA970")]
    public static void CreateAndBakeProjector(Shot hit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006827 token=0x6006827 RVA=0x20EA970");
    }

    [Token(Token = "0x6006828")]
    [Address(RVA = "0x20EADE0", Offset = "0x20E97E0", VA = "0x1820EADE0")]
    private static void DrawBloodOnWall(RaycastHit hit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006828 token=0x6006828 RVA=0x20EADE0");
    }

    [Token(Token = "0x6006829")]
    [Address(RVA = "0x20EAE80", Offset = "0x20E9880", VA = "0x1820EAE80")]
    private static void BakeDecal(Vector3 hitPoint, Vector3 hitNormal, Collider hitCollider, DecalSystem.SingleDecal decal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006829 token=0x6006829 RVA=0x20EAE80");
    }

    [Token(Token = "0x600682A")]
    [Address(RVA = "0x20EB610", Offset = "0x20EA010", VA = "0x1820EB610")]
    private static void BakeDecal(Shot hit, DecalSystem.SingleDecal decal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600682A token=0x600682A RVA=0x20EB610");
    }

    [Token(Token = "0x600682B")]
    [Address(RVA = "0x20EB700", Offset = "0x20EA100", VA = "0x1820EB700")]
    private void BakeDelayed(bool isStatic)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600682B token=0x600682B RVA=0x20EB700");
    }

    [Token(Token = "0x600682C")]
    [Address(RVA = "0x20EB800", Offset = "0x20EA200", VA = "0x1820EB800")]
    private void Unlock()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600682C token=0x600682C RVA=0x20EB800");
    }

    [Token(Token = "0x600682D")]
    [Address(RVA = "0x20EB840", Offset = "0x20EA240", VA = "0x1820EB840")]
    [IteratorStateMachine(typeof(_003CWaitAndBake_003Ed__48))]
    private IEnumerator WaitAndBake(bool isStaic)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600682D token=0x600682D RVA=0x20EB840");
    }

    [Token(Token = "0x600682E")]
    [Address(RVA = "0x20EB8F0", Offset = "0x20EA2F0", VA = "0x1820EB8F0")]
    public DecalProjector()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600682E token=0x600682E RVA=0x20EB8F0");
    }

    [Token(Token = "0x600682F")]
    [Address(RVA = "0x20EB940", Offset = "0x20EA340", VA = "0x1820EB940")]
    [CompilerGenerated]
    private void _003CStart_003Eb__31_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600682F token=0x600682F RVA=0x20EB940");
    }
}
