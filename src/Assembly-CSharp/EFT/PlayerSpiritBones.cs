// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.MovingPlatforms;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001C08")]
public class PlayerSpiritBones : MonoBehaviour, MovingPlatform.IPlatformTransportee
{
    [Token(Token = "0x2001C09")]
    public enum PoseType : byte
    {
        [Token(Token = "0x400A3E3")]
        None,

        [Token(Token = "0x400A3E4")]
        Stand,

        [Token(Token = "0x400A3E5")]
        Crouch,

        [Token(Token = "0x400A3E6")]
        Prone,

        [Token(Token = "0x400A3E7")]
        TiltLeft,

        [Token(Token = "0x400A3E8")]
        TiltRight,

        [Token(Token = "0x400A3E9")]
        SideStepLeft,

        [Token(Token = "0x400A3EA")]
        SideStepRight,

        [Token(Token = "0x400A3EB")]
        ProneSideStepLeft,

        [Token(Token = "0x400A3EC")]
        ProneSideStepRight,

        [Token(Token = "0x400A3ED")]
        ProneTiltLeft,

        [Token(Token = "0x400A3EE")]
        ProneTiltRight,

        [Token(Token = "0x400A3EF")]
        CrouchTiltLeft,

        [Token(Token = "0x400A3F0")]
        CrouchTiltRight,

        [Token(Token = "0x400A3F1")]
        CrouchSideStepLeft,

        [Token(Token = "0x400A3F2")]
        CrouchSideStepRight,
    }

    [Serializable]
    [Token(Token = "0x2001C0A")]
    public struct BonePosition
    {
        [Token(Token = "0x400A3F3")]
        [FieldOffset(Offset = "0x0")]
        public PlayerBoneType type;

        [Token(Token = "0x400A3F4")]
        [FieldOffset(Offset = "0x4")]
        public Vector3 position;
    }

    [Serializable]
    [Token(Token = "0x2001C0B")]
    public struct PoseSkeleton
    {
        [Token(Token = "0x400A3F5")]
        [FieldOffset(Offset = "0x0")]
        public PoseType type;

        [Token(Token = "0x400A3F6")]
        [FieldOffset(Offset = "0x8")]
        public BonePosition[] bones;
    }

    [Serializable]
    [Token(Token = "0x2001C0C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400A3F7")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400A3F8")]
        [FieldOffset(Offset = "0x8")]
        public static Action<Vector3> _003C_003E9__38_1;

        [Token(Token = "0x400A3F9")]
        [FieldOffset(Offset = "0x10")]
        public static Action<Quaternion> _003C_003E9__38_3;

        [Token(Token = "0x400A3FA")]
        [FieldOffset(Offset = "0x18")]
        public static Action<Vector3, Quaternion> _003C_003E9__38_4;

        [Token(Token = "0x400A3FB")]
        [FieldOffset(Offset = "0x20")]
        public static Action<Vector3> _003C_003E9__38_6;

        [Token(Token = "0x400A3FC")]
        [FieldOffset(Offset = "0x28")]
        public static Action<Quaternion> _003C_003E9__38_8;

        [Token(Token = "0x400A3FD")]
        [FieldOffset(Offset = "0x30")]
        public static Action<Vector3, Vector3> _003C_003E9__38_17;

        [Token(Token = "0x600BAB6")]
        [Address(RVA = "0x8E21B0", Offset = "0x8E0BB0", VA = "0x1808E21B0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAB6 token=0x600BAB6 RVA=0x8E21B0");
        }

        [Token(Token = "0x600BAB7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAB7 token=0x600BAB7 RVA=0x6C2000");
        }

        [Token(Token = "0x600BAB8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CSetupBone_003Eb__38_1(Vector3 value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAB8 token=0x600BAB8 RVA=0x6C2000");
        }

        [Token(Token = "0x600BAB9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CSetupBone_003Eb__38_3(Quaternion value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAB9 token=0x600BAB9 RVA=0x6C2000");
        }

        [Token(Token = "0x600BABA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CSetupBone_003Eb__38_4(Vector3 pos, Quaternion rot)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BABA token=0x600BABA RVA=0x6C2000");
        }

        [Token(Token = "0x600BABB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CSetupBone_003Eb__38_6(Vector3 value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BABB token=0x600BABB RVA=0x6C2000");
        }

        [Token(Token = "0x600BABC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CSetupBone_003Eb__38_8(Quaternion value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BABC token=0x600BABC RVA=0x6C2000");
        }

        [Token(Token = "0x600BABD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CSetupBone_003Eb__38_17(Vector3 v1, Vector3 v2)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BABD token=0x600BABD RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2001C0D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass38_0
    {
        [Token(Token = "0x400A3FE")]
        [FieldOffset(Offset = "0x10")]
        public PlayerSpiritBones _003C_003E4__this;

        [Token(Token = "0x400A3FF")]
        [FieldOffset(Offset = "0x18")]
        public PlayerBoneType boneType;

        [Token(Token = "0x600BABE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass38_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BABE token=0x600BABE RVA=0x6C2000");
        }

        [Token(Token = "0x600BABF")]
        [Address(RVA = "0x8E2250", Offset = "0x8E0C50", VA = "0x1808E2250")]
        internal Vector3 _003CSetupBone_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BABF token=0x600BABF RVA=0x8E2250");
        }

        [Token(Token = "0x600BAC0")]
        [Address(RVA = "0x8E22A0", Offset = "0x8E0CA0", VA = "0x1808E22A0")]
        internal Quaternion _003CSetupBone_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAC0 token=0x600BAC0 RVA=0x8E22A0");
        }

        [Token(Token = "0x600BAC1")]
        [Address(RVA = "0x8E2250", Offset = "0x8E0C50", VA = "0x1808E2250")]
        internal Vector3 _003CSetupBone_003Eb__5()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAC1 token=0x600BAC1 RVA=0x8E2250");
        }

        [Token(Token = "0x600BAC2")]
        [Address(RVA = "0x8E22E0", Offset = "0x8E0CE0", VA = "0x1808E22E0")]
        internal Quaternion _003CSetupBone_003Eb__7()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAC2 token=0x600BAC2 RVA=0x8E22E0");
        }

        [Token(Token = "0x600BAC3")]
        [Address(RVA = "0x8E23C0", Offset = "0x8E0DC0", VA = "0x1808E23C0")]
        internal Vector3 _003CSetupBone_003Eb__9()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAC3 token=0x600BAC3 RVA=0x8E23C0");
        }

        [Token(Token = "0x600BAC4")]
        [Address(RVA = "0x8E2410", Offset = "0x8E0E10", VA = "0x1808E2410")]
        internal Vector3 _003CSetupBone_003Eb__10()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAC4 token=0x600BAC4 RVA=0x8E2410");
        }

        [Token(Token = "0x600BAC5")]
        [Address(RVA = "0x8E2460", Offset = "0x8E0E60", VA = "0x1808E2460")]
        internal Vector3 _003CSetupBone_003Eb__11()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAC5 token=0x600BAC5 RVA=0x8E2460");
        }

        [Token(Token = "0x600BAC6")]
        [Address(RVA = "0x8E24B0", Offset = "0x8E0EB0", VA = "0x1808E24B0")]
        internal Vector3 _003CSetupBone_003Eb__12()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAC6 token=0x600BAC6 RVA=0x8E24B0");
        }

        [Token(Token = "0x600BAC7")]
        [Address(RVA = "0x8E2500", Offset = "0x8E0F00", VA = "0x1808E2500")]
        internal Vector3 _003CSetupBone_003Eb__13(Vector3 value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAC7 token=0x600BAC7 RVA=0x8E2500");
        }

        [Token(Token = "0x600BAC8")]
        [Address(RVA = "0x8E2600", Offset = "0x8E1000", VA = "0x1808E2600")]
        internal Vector3 _003CSetupBone_003Eb__14(Vector3 value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAC8 token=0x600BAC8 RVA=0x8E2600");
        }

        [Token(Token = "0x600BAC9")]
        [Address(RVA = "0x8E2700", Offset = "0x8E1100", VA = "0x1808E2700")]
        internal Vector3 _003CSetupBone_003Eb__15(Vector3 value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAC9 token=0x600BAC9 RVA=0x8E2700");
        }

        [Token(Token = "0x600BACA")]
        [Address(RVA = "0x8E2800", Offset = "0x8E1200", VA = "0x1808E2800")]
        internal Vector3 _003CSetupBone_003Eb__16(Vector3 value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BACA token=0x600BACA RVA=0x8E2800");
        }
    }

    [Token(Token = "0x400A3D5")]
    [FieldOffset(Offset = "0x20")]
    private ICharacterController _characterController;

    [Token(Token = "0x400A3D6")]
    [FieldOffset(Offset = "0x28")]
    public List<PlayerBoneType> SimpleBones;

    [Token(Token = "0x400A3D7")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private PoseType _currentPose;

    [Token(Token = "0x400A3D8")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Transform _vaultingGridRoot;

    [Token(Token = "0x400A3D9")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private bool _isAiming;

    [Token(Token = "0x400A3DA")]
    [FieldOffset(Offset = "0x44")]
    [SerializeField]
    private Vector3 aimingOffsetLocal;

    [Token(Token = "0x400A3DB")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private Quaternion aimingRotationLocal;

    [Token(Token = "0x400A3DC")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private PoseSkeleton[] _posesConfig;

    [Token(Token = "0x400A3DD")]
    [FieldOffset(Offset = "0x68")]
    private Dictionary<PlayerBoneType, Vector3>[] _poses;

    [Token(Token = "0x400A3DE")]
    [FieldOffset(Offset = "0x70")]
    private PlayerSpiritBase _spirit;

    [Token(Token = "0x400A3DF")]
    [FieldOffset(Offset = "0x78")]
    private Quaternion _cachedFromSurfaceRotation;

    [Token(Token = "0x400A3E0")]
    [FieldOffset(Offset = "0x88")]
    private int _lastCachedFrameForSurfaceRotation;

    [Token(Token = "0x400A3E1")]
    [FieldOffset(Offset = "0x90")]
    private readonly Dictionary<PlayerBoneType, BifacialTransform> _bones;

    [Token(Token = "0x17001C04")]
    public Vector3 Center
    {
        [Token(Token = "0x600BA9B")]
        [Address(RVA = "0x8DF6D0", Offset = "0x8DE0D0", VA = "0x1808DF6D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA9B token=0x600BA9B RVA=0x8DF6D0"); }
    }

    [Token(Token = "0x17001C05")]
    public float Height
    {
        [Token(Token = "0x600BA9C")]
        [Address(RVA = "0x8DF750", Offset = "0x8DE150", VA = "0x1808DF750")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA9C token=0x600BA9C RVA=0x8DF750"); }
    }

    [Token(Token = "0x17001C06")]
    public float Tilt
    {
        [Token(Token = "0x600BA9D")]
        [Address(RVA = "0x8DF7A0", Offset = "0x8DE1A0", VA = "0x1808DF7A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA9D token=0x600BA9D RVA=0x8DF7A0"); }
    }

    [Token(Token = "0x17001C07")]
    public float Step
    {
        [Token(Token = "0x600BA9E")]
        [Address(RVA = "0x8DF7E0", Offset = "0x8DE1E0", VA = "0x1808DF7E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA9E token=0x600BA9E RVA=0x8DF7E0"); }
    }

    [Token(Token = "0x17001C08")]
    public float Radius
    {
        [Token(Token = "0x600BA9F")]
        [Address(RVA = "0x8DF820", Offset = "0x8DE220", VA = "0x1808DF820")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA9F token=0x600BA9F RVA=0x8DF820"); }
    }

    [Token(Token = "0x17001C09")]
    public float SkinWidth
    {
        [Token(Token = "0x600BAA0")]
        [Address(RVA = "0x8DF870", Offset = "0x8DE270", VA = "0x1808DF870")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAA0 token=0x600BAA0 RVA=0x8DF870"); }
    }

    [Token(Token = "0x17001C0A")]
    public PoseType Pose
    {
        [Token(Token = "0x600BAA1")]
        [Address(RVA = "0x70EAC0", Offset = "0x70D4C0", VA = "0x18070EAC0")]
        get
        {
            // Reimplemented token=0x0600BAA1 nativeRVA=0x70EAC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._currentPose;
        }
    }

    [Token(Token = "0x17001C0B")]
    public Transform VaultingGridRoot
    {
        [Token(Token = "0x600BAA2")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x0600BAA2 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._vaultingGridRoot;
        }
    }

    [Token(Token = "0x17001C0C")]
    public PoseType CurrentPose
    {
        [Token(Token = "0x600BAA3")]
        [Address(RVA = "0x70EAC0", Offset = "0x70D4C0", VA = "0x18070EAC0")]
        get
        {
            // Reimplemented token=0x0600BAA3 nativeRVA=0x70EAC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._currentPose;
        }
    }

    [Token(Token = "0x600BAA4")]
    [Address(RVA = "0x8DF8C0", Offset = "0x8DE2C0", VA = "0x1808DF8C0")]
    [ContextMenu("AWAKE")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAA4 token=0x600BAA4 RVA=0x8DF8C0");
    }

    [Token(Token = "0x600BAA5")]
    [Address(RVA = "0x8DF8D0", Offset = "0x8DE2D0", VA = "0x1808DF8D0")]
    private void PreparePoseConfigs()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAA5 token=0x600BAA5 RVA=0x8DF8D0");
    }

    [Token(Token = "0x600BAA6")]
    [Address(RVA = "0x8DFC20", Offset = "0x8DE620", VA = "0x1808DFC20")]
    public void Init(PlayerSpiritBase spirit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAA6 token=0x600BAA6 RVA=0x8DFC20");
    }

    [Token(Token = "0x600BAA7")]
    [Address(RVA = "0x8DFD00", Offset = "0x8DE700", VA = "0x1808DFD00")]
    public void SetupSimpleBones(Dictionary<PlayerBoneType, BifacialTransform> originalBones)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAA7 token=0x600BAA7 RVA=0x8DFD00");
    }

    [Token(Token = "0x600BAA8")]
    [Address(RVA = "0x8DFF30", Offset = "0x8DE930", VA = "0x1808DFF30")]
    public void SetupBone(BifacialTransform bone, PlayerBoneType boneType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAA8 token=0x600BAA8 RVA=0x8DFF30");
    }

    [Token(Token = "0x600BAA9")]
    [Address(RVA = "0x8E0A20", Offset = "0x8DF420", VA = "0x1808E0A20")]
    private Vector3 GetImitatorPosition(PlayerBoneType boneType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAA9 token=0x600BAA9 RVA=0x8E0A20");
    }

    [Token(Token = "0x600BAAA")]
    [Address(RVA = "0x8E0D70", Offset = "0x8DF770", VA = "0x1808E0D70")]
    private Quaternion GetImitatorRotation(PlayerBoneType boneType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAAA token=0x600BAAA RVA=0x8E0D70");
    }

    [Token(Token = "0x600BAAB")]
    [Address(RVA = "0x8E1080", Offset = "0x8DFA80", VA = "0x1808E1080")]
    public Vector3 GetImitatorPositionLocal(Vector3 relativePoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAAB token=0x600BAAB RVA=0x8E1080");
    }

    [Token(Token = "0x600BAAC")]
    [Address(RVA = "0x8E1230", Offset = "0x8DFC30", VA = "0x1808E1230")]
    private void ModifyPointBySmoothTilt(PlayerBoneType boneType, ref Vector3 relativePoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAAC token=0x600BAAC RVA=0x8E1230");
    }

    [Token(Token = "0x600BAAD")]
    [Address(RVA = "0x8E1490", Offset = "0x8DFE90", VA = "0x1808E1490")]
    private void ModifyPointBySurfaceAngle(ref Vector3 relativePoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAAD token=0x600BAAD RVA=0x8E1490");
    }

    [Token(Token = "0x600BAAE")]
    [Address(RVA = "0x75CC60", Offset = "0x75B660", VA = "0x18075CC60")]
    public void SetPose(PoseType poseType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAAE token=0x600BAAE RVA=0x75CC60");
    }

    [Token(Token = "0x600BAAF")]
    [Address(RVA = "0x756840", Offset = "0x755240", VA = "0x180756840")]
    public void SetAimingState(bool aiming)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAAF token=0x600BAAF RVA=0x756840");
    }

    [Token(Token = "0x600BAB0")]
    [Address(RVA = "0x8E1880", Offset = "0x8E0280", VA = "0x1808E1880")]
    public BifacialTransform GetBone(PlayerBoneType boneType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAB0 token=0x600BAB0 RVA=0x8E1880");
    }

    [Token(Token = "0x600BAB1")]
    [Address(RVA = "0x8E18E0", Offset = "0x8E02E0", VA = "0x1808E18E0")]
    public void SetPoseConfig(PoseSkeleton poseSkeleton)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAB1 token=0x600BAB1 RVA=0x8E18E0");
    }

    [Token(Token = "0x600BAB2")]
    [Address(RVA = "0x8E1B70", Offset = "0x8E0570", VA = "0x1808E1B70")]
    public Bounds GetLocalBounds()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAB2 token=0x600BAB2 RVA=0x8E1B70");
    }

    [Token(Token = "0x600BAB3")]
    [Address(RVA = "0x8E1FC0", Offset = "0x8E09C0", VA = "0x1808E1FC0", Slot = "4")]
    public void Board(MovingPlatform platform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAB3 token=0x600BAB3 RVA=0x8E1FC0");
    }

    [Token(Token = "0x600BAB4")]
    [Address(RVA = "0x8E1FF0", Offset = "0x8E09F0", VA = "0x1808E1FF0", Slot = "5")]
    public void GetOff(MovingPlatform platform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAB4 token=0x600BAB4 RVA=0x8E1FF0");
    }

    [Token(Token = "0x600BAB5")]
    [Address(RVA = "0x8E2020", Offset = "0x8E0A20", VA = "0x1808E2020")]
    public PlayerSpiritBones()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAB5 token=0x600BAB5 RVA=0x8E2020");
    }
}
