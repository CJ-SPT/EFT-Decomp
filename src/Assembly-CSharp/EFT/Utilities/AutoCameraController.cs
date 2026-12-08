// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cinemachine;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Utilities;

[Token(Token = "0x20027B8")]
[RequireComponent(typeof(CinemachinePathBase))]
public class AutoCameraController : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x20027B9")]
    public enum EAction
    {
        [Token(Token = "0x400DE5C")]
        None,

        [Token(Token = "0x400DE5D")]
        AimObject,

        [Token(Token = "0x400DE5E")]
        AimPoint,

        [Token(Token = "0x400DE5F")]
        AimForward,

        [Token(Token = "0x400DE60")]
        Wait,
    }

    [Serializable]
    [Token(Token = "0x20027BA")]
    public struct PointAction
    {
        [Token(Token = "0x400DE61")]
        [FieldOffset(Offset = "0x0")]
        public float Index;

        [Token(Token = "0x400DE62")]
        [FieldOffset(Offset = "0x4")]
        public EAction Action;

        [Token(Token = "0x400DE63")]
        [FieldOffset(Offset = "0x8")]
        public string StringValue;

        [Token(Token = "0x400DE64")]
        [FieldOffset(Offset = "0x10")]
        public float FloatValue;

        [Token(Token = "0x400DE65")]
        [FieldOffset(Offset = "0x14")]
        public Vector3 VectorValue;
    }

    [Serializable]
    [Token(Token = "0x20027BB")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400DE66")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400DE67")]
        [FieldOffset(Offset = "0x8")]
        public static Func<PointAction, float> _003C_003E9__57_1;

        [Token(Token = "0x600F862")]
        [Address(RVA = "0xE4A7A0", Offset = "0xE491A0", VA = "0x180E4A7A0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F862 token=0x600F862 RVA=0xE4A7A0");
        }

        [Token(Token = "0x600F863")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F863 token=0x600F863 RVA=0x6C2000");
        }

        [Token(Token = "0x600F864")]
        [Address(RVA = "0xE4A840", Offset = "0xE49240", VA = "0x180E4A840")]
        internal float _003CSetup_003Eb__57_1(PointAction o)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F864 token=0x600F864 RVA=0xE4A840");
        }
    }

    [Token(Token = "0x400DE43")]
    private const string AUTO_CAMERA_PREFAB_PATH = "Debug/AutoCamera";

    [Token(Token = "0x400DE44")]
    [FieldOffset(Offset = "0x20")]
    public CinemachineVirtualCamera CamVM;

    [Token(Token = "0x400DE45")]
    [FieldOffset(Offset = "0x28")]
    public float Speed;

    [Token(Token = "0x400DE46")]
    [FieldOffset(Offset = "0x30")]
    public PointAction[] Points;

    [Token(Token = "0x400DE47")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private Action m_OnComplete;

    [Token(Token = "0x400DE48")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private float CurrentWaypointIndex__BackingField;

    [Token(Token = "0x400DE49")]
    [FieldOffset(Offset = "0x44")]
    [CompilerGenerated]
    private bool IsFpsIndependent__BackingField;

    [Token(Token = "0x400DE4A")]
    [FieldOffset(Offset = "0x45")]
    [CompilerGenerated]
    private bool WaitStableFPS__BackingField;

    [Token(Token = "0x400DE4B")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private int WaitStableFPSSampleCount__BackingField;

    [Token(Token = "0x400DE4C")]
    [FieldOffset(Offset = "0x4C")]
    [CompilerGenerated]
    private float WaitStableFPSDeltaThreshold__BackingField;

    [Token(Token = "0x400DE4D")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private int IdleFrameCount__BackingField;

    [Token(Token = "0x400DE4E")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private Action m_OnSampleFrameUpdate;

    [Token(Token = "0x400DE4F")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private Action m_OnSampleFrameEnd;

    [Token(Token = "0x400DE50")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private Action m_OnPrematureEvacuation;

    [Token(Token = "0x400DE51")]
    [FieldOffset(Offset = "0x70")]
    private CinemachineTrackedDolly _camTrack;

    [Token(Token = "0x400DE52")]
    [FieldOffset(Offset = "0x78")]
    private Queue<(PointAction, Transform)> _processActions;

    [Token(Token = "0x400DE53")]
    [FieldOffset(Offset = "0x80")]
    private float _waitSeconds;

    [Token(Token = "0x400DE54")]
    [FieldOffset(Offset = "0x84")]
    private bool _isComplete;

    [Token(Token = "0x400DE55")]
    [FieldOffset(Offset = "0x85")]
    private bool _isProcess;

    [Token(Token = "0x400DE56")]
    [FieldOffset(Offset = "0x88")]
    private GameObject _tempObject;

    [Token(Token = "0x400DE57")]
    [FieldOffset(Offset = "0x90")]
    private PointAction _currentAction;

    [Token(Token = "0x400DE58")]
    [FieldOffset(Offset = "0xB0")]
    private double[] _waitStableFPSSamples;

    [Token(Token = "0x400DE59")]
    [FieldOffset(Offset = "0xB8")]
    private int _waitStableFPSSamplesIndex;

    [Token(Token = "0x400DE5A")]
    [FieldOffset(Offset = "0xBC")]
    private int _idleFrameAccumulator;

    [Token(Token = "0x17002441")]
    public bool IsComplete
    {
        [Token(Token = "0x600F844")]
        [Address(RVA = "0xE486A0", Offset = "0xE470A0", VA = "0x180E486A0")]
        get
        {
            // Reimplemented token=0x0600F844 nativeRVA=0xE486A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isComplete;
        }
    }

    [Token(Token = "0x17002442")]
    public bool IsProcess
    {
        [Token(Token = "0x600F845")]
        [Address(RVA = "0xE486B0", Offset = "0xE470B0", VA = "0x180E486B0")]
        get
        {
            // Reimplemented token=0x0600F845 nativeRVA=0xE486B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isProcess;
        }
    }

    [Token(Token = "0x17002443")]
    public float CurrentWaypointIndex
    {
        [Token(Token = "0x600F846")]
        [Address(RVA = "0x715F40", Offset = "0x714940", VA = "0x180715F40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F846 nativeRVA=0x715F40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentWaypointIndex__BackingField;
        }
        [Token(Token = "0x600F847")]
        [Address(RVA = "0x715F50", Offset = "0x714950", VA = "0x180715F50")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600F847 nativeRVA=0x715F50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CurrentWaypointIndex__BackingField = value;
        }
    }

    [Token(Token = "0x17002444")]
    public bool IsFpsIndependent
    {
        [Token(Token = "0x600F848")]
        [Address(RVA = "0x8A8D90", Offset = "0x8A7790", VA = "0x1808A8D90")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F848 nativeRVA=0x8A8D90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsFpsIndependent__BackingField;
        }
        [Token(Token = "0x600F849")]
        [Address(RVA = "0x8A8DA0", Offset = "0x8A77A0", VA = "0x1808A8DA0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600F849 nativeRVA=0x8A8DA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsFpsIndependent__BackingField = value;
        }
    }

    [Token(Token = "0x17002445")]
    public bool WaitStableFPS
    {
        [Token(Token = "0x600F84A")]
        [Address(RVA = "0x8A8DB0", Offset = "0x8A77B0", VA = "0x1808A8DB0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F84A nativeRVA=0x8A8DB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.WaitStableFPS__BackingField;
        }
        [Token(Token = "0x600F84B")]
        [Address(RVA = "0x8A8DC0", Offset = "0x8A77C0", VA = "0x1808A8DC0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600F84B nativeRVA=0x8A8DC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.WaitStableFPS__BackingField = value;
        }
    }

    [Token(Token = "0x17002446")]
    public int WaitStableFPSSampleCount
    {
        [Token(Token = "0x600F84C")]
        [Address(RVA = "0xBE6A50", Offset = "0xBE5450", VA = "0x180BE6A50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F84C nativeRVA=0xBE6A50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.WaitStableFPSSampleCount__BackingField;
        }
        [Token(Token = "0x600F84D")]
        [Address(RVA = "0xE486C0", Offset = "0xE470C0", VA = "0x180E486C0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600F84D nativeRVA=0xE486C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.WaitStableFPSSampleCount__BackingField = value;
        }
    }

    [Token(Token = "0x17002447")]
    public float WaitStableFPSDeltaThreshold
    {
        [Token(Token = "0x600F84E")]
        [Address(RVA = "0xE486D0", Offset = "0xE470D0", VA = "0x180E486D0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F84E nativeRVA=0xE486D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.WaitStableFPSDeltaThreshold__BackingField;
        }
        [Token(Token = "0x600F84F")]
        [Address(RVA = "0xE486E0", Offset = "0xE470E0", VA = "0x180E486E0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600F84F nativeRVA=0xE486E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.WaitStableFPSDeltaThreshold__BackingField = value;
        }
    }

    [Token(Token = "0x17002448")]
    public int IdleFrameCount
    {
        [Token(Token = "0x600F850")]
        [Address(RVA = "0x73EC80", Offset = "0x73D680", VA = "0x18073EC80")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F850 nativeRVA=0x73EC80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IdleFrameCount__BackingField;
        }
        [Token(Token = "0x600F851")]
        [Address(RVA = "0x8F0E30", Offset = "0x8EF830", VA = "0x1808F0E30")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600F851 nativeRVA=0x8F0E30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IdleFrameCount__BackingField = value;
        }
    }

    [Token(Token = "0x140002E8")]
    public event Action OnComplete
    {
        [Token(Token = "0x600F842")]
        [Address(RVA = "0xE484C0", Offset = "0xE46EC0", VA = "0x180E484C0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F842 token=0x600F842 RVA=0xE484C0"); }
        [Token(Token = "0x600F843")]
        [Address(RVA = "0xE485B0", Offset = "0xE46FB0", VA = "0x180E485B0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F843 token=0x600F843 RVA=0xE485B0"); }
    }

    [Token(Token = "0x140002E9")]
    public event Action OnSampleFrameUpdate
    {
        [Token(Token = "0x600F852")]
        [Address(RVA = "0xE486F0", Offset = "0xE470F0", VA = "0x180E486F0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F852 token=0x600F852 RVA=0xE486F0"); }
        [Token(Token = "0x600F853")]
        [Address(RVA = "0xE487E0", Offset = "0xE471E0", VA = "0x180E487E0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F853 token=0x600F853 RVA=0xE487E0"); }
    }

    [Token(Token = "0x140002EA")]
    public event Action OnSampleFrameEnd
    {
        [Token(Token = "0x600F854")]
        [Address(RVA = "0xE488D0", Offset = "0xE472D0", VA = "0x180E488D0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F854 token=0x600F854 RVA=0xE488D0"); }
        [Token(Token = "0x600F855")]
        [Address(RVA = "0xE489C0", Offset = "0xE473C0", VA = "0x180E489C0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F855 token=0x600F855 RVA=0xE489C0"); }
    }

    [Token(Token = "0x140002EB")]
    public event Action OnPrematureEvacuation
    {
        [Token(Token = "0x600F856")]
        [Address(RVA = "0xE48AB0", Offset = "0xE474B0", VA = "0x180E48AB0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F856 token=0x600F856 RVA=0xE48AB0"); }
        [Token(Token = "0x600F857")]
        [Address(RVA = "0xE48BA0", Offset = "0xE475A0", VA = "0x180E48BA0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F857 token=0x600F857 RVA=0xE48BA0"); }
    }

    [Token(Token = "0x600F858")]
    [Address(RVA = "0xA88930", Offset = "0xA87330", VA = "0x180A88930")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F858 token=0x600F858 RVA=0xA88930");
    }

    [Token(Token = "0x600F859")]
    [Address(RVA = "0xE48C90", Offset = "0xE47690", VA = "0x180E48C90")]
    public void Setup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F859 token=0x600F859 RVA=0xE48C90");
    }

    [Token(Token = "0x600F85A")]
    [Address(RVA = "0xE498A0", Offset = "0xE482A0", VA = "0x180E498A0")]
    public void ManualUpdate(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F85A token=0x600F85A RVA=0xE498A0");
    }

    [Token(Token = "0x600F85B")]
    [Address(RVA = "0xE4A140", Offset = "0xE48B40", VA = "0x180E4A140")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F85B token=0x600F85B RVA=0xE4A140");
    }

    [Token(Token = "0x600F85C")]
    [Address(RVA = "0xE4A230", Offset = "0xE48C30", VA = "0x180E4A230")]
    private bool IsFpsStabilized()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F85C token=0x600F85C RVA=0xE4A230");
    }

    [Token(Token = "0x600F85D")]
    [Address(RVA = "0xE4A530", Offset = "0xE48F30", VA = "0x180E4A530")]
    private void DoComplete()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F85D token=0x600F85D RVA=0xE4A530");
    }

    [Token(Token = "0x600F85E")]
    [Address(RVA = "0xE4A590", Offset = "0xE48F90", VA = "0x180E4A590")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F85E token=0x600F85E RVA=0xE4A590");
    }

    [Token(Token = "0x600F85F")]
    [Address(RVA = "0xE4A5F0", Offset = "0xE48FF0", VA = "0x180E4A5F0")]
    public AutoCameraController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F85F token=0x600F85F RVA=0xE4A5F0");
    }

    [Token(Token = "0x600F860")]
    [Address(RVA = "0xE4A650", Offset = "0xE49050", VA = "0x180E4A650")]
    [CompilerGenerated]
    private void _003CSetup_003Eg__OnRaidEnd_007C57_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F860 token=0x600F860 RVA=0xE4A650");
    }

    [Token(Token = "0x600F861")]
    [Address(RVA = "0xE4A710", Offset = "0xE49110", VA = "0x180E4A710")]
    [CompilerGenerated]
    private void _003CManualUpdate_003Eg__AtEndOfFrame_007C58_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F861 token=0x600F861 RVA=0xE4A710");
    }
}
