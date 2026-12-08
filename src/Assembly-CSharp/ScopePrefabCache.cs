// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.CameraControl;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

[Token(Token = "0x2000BD2")]
public class ScopePrefabCache : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x2000BD3")]
    public class ScopeModeInfo
    {
        [Token(Token = "0x40046F1")]
        [FieldOffset(Offset = "0x10")]
        public GameObject ModeGameObject;

        [Token(Token = "0x40046F2")]
        [FieldOffset(Offset = "0x18")]
        public CollimatorSight CollimatorSight;

        [Token(Token = "0x40046F3")]
        [FieldOffset(Offset = "0x20")]
        public OpticSight OpticSight;

        [Token(Token = "0x40046F4")]
        [FieldOffset(Offset = "0x28")]
        public bool IgnoreOpticsForCameraPlane;

        [Token(Token = "0x600540B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ScopeModeInfo()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600540B token=0x600540B RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x2000BD4")]
    public struct DistaneAngle
    {
        [Token(Token = "0x40046F5")]
        [FieldOffset(Offset = "0x0")]
        public float Distance;

        [Token(Token = "0x40046F6")]
        [FieldOffset(Offset = "0x4")]
        public float Angle;
    }

    [Serializable]
    [Token(Token = "0x2000BD5")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40046F7")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40046F8")]
        [FieldOffset(Offset = "0x8")]
        public static Func<ScopeModeInfo, bool> _003C_003E9__32_0;

        [Token(Token = "0x40046F9")]
        [FieldOffset(Offset = "0x10")]
        public static Func<ScopeModeInfo, bool> _003C_003E9__32_1;

        [Token(Token = "0x600540C")]
        [Address(RVA = "0x1EC3EB0", Offset = "0x1EC28B0", VA = "0x181EC3EB0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600540C token=0x600540C RVA=0x1EC3EB0");
        }

        [Token(Token = "0x600540D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600540D token=0x600540D RVA=0x6C2000");
        }

        [Token(Token = "0x600540E")]
        [Address(RVA = "0x1EC3F50", Offset = "0x1EC2950", VA = "0x181EC3F50")]
        internal bool _003CAwake_003Eb__32_0(ScopeModeInfo sm)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600540E token=0x600540E RVA=0x1EC3F50");
        }

        [Token(Token = "0x600540F")]
        [Address(RVA = "0x1EC4030", Offset = "0x1EC2A30", VA = "0x181EC4030")]
        internal bool _003CAwake_003Eb__32_1(ScopeModeInfo sm)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600540F token=0x600540F RVA=0x1EC4030");
        }
    }

    [Token(Token = "0x40046E9")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    public bool CanChangeAngleByDistance;

    [Token(Token = "0x40046EA")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    public Transform WeaponScopeAxis;

    [Token(Token = "0x40046EB")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    public DistaneAngle[] AngleByRange;

    [Token(Token = "0x40046EC")]
    private const string MODE_TRANSFORM_NAME = "mode_";

    [Token(Token = "0x40046ED")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private ScopeModeInfo[] _scopeModeInfos;

    [Token(Token = "0x40046EE")]
    [FieldOffset(Offset = "0x40")]
    private int _currentModeId;

    [Token(Token = "0x40046EF")]
    [FieldOffset(Offset = "0x44")]
    [CompilerGenerated]
    private bool HasOptics__BackingField;

    [Token(Token = "0x40046F0")]
    [FieldOffset(Offset = "0x45")]
    [CompilerGenerated]
    private bool HasCollimators__BackingField;

    [Token(Token = "0x17000CF1")]
    public bool HasOptics
    {
        [Token(Token = "0x60053EF")]
        [Address(RVA = "0x8A8D90", Offset = "0x8A7790", VA = "0x1808A8D90")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060053EF nativeRVA=0x8A8D90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HasOptics__BackingField;
        }
        [Token(Token = "0x60053F0")]
        [Address(RVA = "0x8A8DA0", Offset = "0x8A77A0", VA = "0x1808A8DA0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060053F0 nativeRVA=0x8A8DA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.HasOptics__BackingField = value;
        }
    }

    [Token(Token = "0x17000CF2")]
    public bool CurrentModHasOptics
    {
        [Token(Token = "0x60053F1")]
        [Address(RVA = "0x1EC2480", Offset = "0x1EC0E80", VA = "0x181EC2480")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053F1 token=0x60053F1 RVA=0x1EC2480"); }
    }

    [Token(Token = "0x17000CF3")]
    public bool CurrentModIgnoreOpticsForCameraPlane
    {
        [Token(Token = "0x60053F2")]
        [Address(RVA = "0x1EC2580", Offset = "0x1EC0F80", VA = "0x181EC2580")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053F2 token=0x60053F2 RVA=0x1EC2580"); }
    }

    [Token(Token = "0x17000CF4")]
    public OpticSight CurrentModOpticSight
    {
        [Token(Token = "0x60053F3")]
        [Address(RVA = "0x1EC25C0", Offset = "0x1EC0FC0", VA = "0x181EC25C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053F3 token=0x60053F3 RVA=0x1EC25C0"); }
    }

    [Token(Token = "0x17000CF5")]
    public bool HasCollimators
    {
        [Token(Token = "0x60053F6")]
        [Address(RVA = "0x8A8DB0", Offset = "0x8A77B0", VA = "0x1808A8DB0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060053F6 nativeRVA=0x8A8DB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HasCollimators__BackingField;
        }
        [Token(Token = "0x60053F7")]
        [Address(RVA = "0x8A8DC0", Offset = "0x8A77C0", VA = "0x1808A8DC0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060053F7 nativeRVA=0x8A8DC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.HasCollimators__BackingField = value;
        }
    }

    [Token(Token = "0x17000CF6")]
    public int ModesCount
    {
        [Token(Token = "0x60053F8")]
        [Address(RVA = "0xFBFA10", Offset = "0xFBE410", VA = "0x180FBFA10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053F8 token=0x60053F8 RVA=0xFBFA10"); }
    }

    [Token(Token = "0x17000CF7")]
    public OpticSight FirstOptic
    {
        [Token(Token = "0x60053F9")]
        [Address(RVA = "0x1EC2670", Offset = "0x1EC1070", VA = "0x181EC2670")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053F9 token=0x60053F9 RVA=0x1EC2670"); }
    }

    [Token(Token = "0x17000CF8")]
    public CollimatorSight FirstCollimator
    {
        [Token(Token = "0x60053FA")]
        [Address(RVA = "0x1EC2800", Offset = "0x1EC1200", VA = "0x181EC2800")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053FA token=0x60053FA RVA=0x1EC2800"); }
    }

    [Token(Token = "0x17000CF9")]
    public int CurrentModeId
    {
        [Token(Token = "0x60053FB")]
        [Address(RVA = "0x759E00", Offset = "0x758800", VA = "0x180759E00")]
        get
        {
            // Reimplemented token=0x060053FB nativeRVA=0x759E00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._currentModeId;
        }
    }

    [Token(Token = "0x60053F4")]
    [Address(RVA = "0x1EC2600", Offset = "0x1EC1000", VA = "0x181EC2600")]
    [CanBeNull]
    public OpticSight GetOpticSight(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053F4 token=0x60053F4 RVA=0x1EC2600");
    }

    [Token(Token = "0x60053F5")]
    [Address(RVA = "0x1EC2640", Offset = "0x1EC1040", VA = "0x181EC2640")]
    public ScopeModeInfo GetScopeModeInfo(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053F5 token=0x60053F5 RVA=0x1EC2640");
    }

    [Token(Token = "0x60053FC")]
    [Address(RVA = "0x1EC2990", Offset = "0x1EC1390", VA = "0x181EC2990")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053FC token=0x60053FC RVA=0x1EC2990");
    }

    [Token(Token = "0x60053FD")]
    [Address(RVA = "0x1EC2C30", Offset = "0x1EC1630", VA = "0x181EC2C30")]
    public void RotateToAngleByDistance(float distance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053FD token=0x60053FD RVA=0x1EC2C30");
    }

    [Token(Token = "0x60053FE")]
    [Address(RVA = "0x1EC2EF0", Offset = "0x1EC18F0", VA = "0x181EC2EF0")]
    private bool HasAngleForDistance(float distance, out float angle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053FE token=0x60053FE RVA=0x1EC2EF0");
    }

    [Token(Token = "0x60053FF")]
    [Address(RVA = "0x1EC2F50", Offset = "0x1EC1950", VA = "0x181EC2F50")]
    public bool IsOpticBone(Transform bone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053FF token=0x60053FF RVA=0x1EC2F50");
    }

    [Token(Token = "0x6005400")]
    [Address(RVA = "0x1EC3180", Offset = "0x1EC1B80", VA = "0x181EC3180")]
    public void SetMode(int modeId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005400 token=0x6005400 RVA=0x1EC3180");
    }

    [Token(Token = "0x6005401")]
    [Address(RVA = "0x1EC3380", Offset = "0x1EC1D80", VA = "0x181EC3380")]
    public void LookAt(Vector3 point, Vector3 worldUp)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005401 token=0x6005401 RVA=0x1EC3380");
    }

    [Token(Token = "0x6005402")]
    [Address(RVA = "0x1EC3610", Offset = "0x1EC2010", VA = "0x181EC3610")]
    public void LookAtCollimatorOnly(Vector3 point, Vector3 worldUp)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005402 token=0x6005402 RVA=0x1EC3610");
    }

    [Token(Token = "0x6005403")]
    [Address(RVA = "0x1EC37B0", Offset = "0x1EC21B0", VA = "0x181EC37B0")]
    public Transform GetLensCenter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005403 token=0x6005403 RVA=0x1EC37B0");
    }

    [Token(Token = "0x6005404")]
    [Address(RVA = "0x1EC37E0", Offset = "0x1EC21E0", VA = "0x181EC37E0")]
    public Vector3 GetLocalCollimatorCameraTarget(Vector3 worldCameraTarget)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005404 token=0x6005404 RVA=0x1EC37E0");
    }

    [Token(Token = "0x6005405")]
    [Address(RVA = "0x1EC38F0", Offset = "0x1EC22F0", VA = "0x181EC38F0")]
    public Vector3 GetLocalOpticCameraTarget(Vector3 worldCameraTarget)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005405 token=0x6005405 RVA=0x1EC38F0");
    }

    [Token(Token = "0x6005406")]
    [Address(RVA = "0x1EC3A00", Offset = "0x1EC2400", VA = "0x181EC3A00")]
    public Vector3 GetLensTransformForward()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005406 token=0x6005406 RVA=0x1EC3A00");
    }

    [Token(Token = "0x6005407")]
    [Address(RVA = "0x1EC3A60", Offset = "0x1EC2460", VA = "0x181EC3A60")]
    public Vector3 GetCollimatorWorldCameraPosition(Vector3 localCameraTarget)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005407 token=0x6005407 RVA=0x1EC3A60");
    }

    [Token(Token = "0x6005408")]
    [Address(RVA = "0x1EC3B90", Offset = "0x1EC2590", VA = "0x181EC3B90")]
    public Vector3 GetOpticsWorldCameraPosition(Vector3 localCameraTarget)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005408 token=0x6005408 RVA=0x1EC3B90");
    }

    [Token(Token = "0x6005409")]
    [Address(RVA = "0x1EC3CA0", Offset = "0x1EC26A0", VA = "0x181EC3CA0")]
    public float GetAnyOpticsDistanceToCamera()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005409 token=0x6005409 RVA=0x1EC3CA0");
    }

    [Token(Token = "0x600540A")]
    [Address(RVA = "0x1EC3DE0", Offset = "0x1EC27E0", VA = "0x181EC3DE0")]
    public ScopePrefabCache()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600540A token=0x600540A RVA=0x1EC3DE0");
    }
}
