// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Interactive;
using EFT.MovingPlatforms;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.WeaponMounting;

[Token(Token = "0x2002836")]
public class PlayerMountingPointData
{
    [Token(Token = "0x400E0C5")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private MountPointData MountPointData__BackingField;

    [Token(Token = "0x400E0C6")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Vector3 PlayerTargetPos__BackingField;

    [Token(Token = "0x400E0C7")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private float TargetHandsRotation__BackingField;

    [Token(Token = "0x400E0C8")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Quaternion TargetBodyRotation__BackingField;

    [Token(Token = "0x400E0C9")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private Vector2 PoseLimit__BackingField;

    [Token(Token = "0x400E0CA")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private Vector2 PitchLimit__BackingField;

    [Token(Token = "0x400E0CB")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private Vector2 YawLimit__BackingField;

    [Token(Token = "0x400E0CC")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private float TargetPoseLevel__BackingField;

    [Token(Token = "0x400E0CD")]
    [FieldOffset(Offset = "0x54")]
    [CompilerGenerated]
    private float CurrentApproachTime__BackingField;

    [Token(Token = "0x400E0CE")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private float CurrentMountingPointVerticalOffset__BackingField;

    [Token(Token = "0x400E0CF")]
    [FieldOffset(Offset = "0x5C")]
    [CompilerGenerated]
    private bool TransitionMounting__BackingField;

    [Token(Token = "0x400E0D0")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private float TransitionProgress__BackingField;

    [Token(Token = "0x400E0D1")]
    [FieldOffset(Offset = "0x64")]
    [CompilerGenerated]
    private Vector3 WeaponMountingPos__BackingField;

    [Token(Token = "0x400E0D2")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private Action m_OnMountedStateChanged;

    [Token(Token = "0x400E0D3")]
    [FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private Action m_OnStartExitMountedState;

    [Token(Token = "0x400E0D4")]
    [FieldOffset(Offset = "0x80")]
    public Action<float> OnEnterMountedState;

    [Token(Token = "0x400E0D5")]
    [FieldOffset(Offset = "0x88")]
    public Action<float> OnExitMountedState;

    [Token(Token = "0x400E0D6")]
    [FieldOffset(Offset = "0x90")]
    private WorldInteractiveObject _interactive;

    [Token(Token = "0x400E0D7")]
    [FieldOffset(Offset = "0x98")]
    private MovingPlatform _movingPlatform;

    [Token(Token = "0x17002513")]
    public MountPointData MountPointData
    {
        [Token(Token = "0x600FB6E")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FB6E nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MountPointData__BackingField;
        }
        [Token(Token = "0x600FB6F")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB6F token=0x600FB6F RVA=0x700780"); }
    }

    [Token(Token = "0x17002514")]
    public Vector3 PlayerTargetPos
    {
        [Token(Token = "0x600FB70")]
        [Address(RVA = "0xE833D0", Offset = "0xE81DD0", VA = "0x180E833D0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB70 token=0x600FB70 RVA=0xE833D0"); }
        [Token(Token = "0x600FB71")]
        [Address(RVA = "0xE833F0", Offset = "0xE81DF0", VA = "0x180E833F0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB71 token=0x600FB71 RVA=0xE833F0"); }
    }

    [Token(Token = "0x17002515")]
    public float TargetHandsRotation
    {
        [Token(Token = "0x600FB72")]
        [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FB72 nativeRVA=0x8CD1E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TargetHandsRotation__BackingField;
        }
        [Token(Token = "0x600FB73")]
        [Address(RVA = "0x8CD380", Offset = "0x8CBD80", VA = "0x1808CD380")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600FB73 nativeRVA=0x8CD380.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.TargetHandsRotation__BackingField = value;
        }
    }

    [Token(Token = "0x17002516")]
    public Quaternion TargetBodyRotation
    {
        [Token(Token = "0x600FB74")]
        [Address(RVA = "0xCE8870", Offset = "0xCE7270", VA = "0x180CE8870")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB74 token=0x600FB74 RVA=0xCE8870"); }
        [Token(Token = "0x600FB75")]
        [Address(RVA = "0xE83400", Offset = "0xE81E00", VA = "0x180E83400")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB75 token=0x600FB75 RVA=0xE83400"); }
    }

    [Token(Token = "0x17002517")]
    public Vector2 PoseLimit
    {
        [Token(Token = "0x600FB76")]
        [Address(RVA = "0xE83410", Offset = "0xE81E10", VA = "0x180E83410")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB76 token=0x600FB76 RVA=0xE83410"); }
        [Token(Token = "0x600FB77")]
        [Address(RVA = "0xE83430", Offset = "0xE81E30", VA = "0x180E83430")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB77 token=0x600FB77 RVA=0xE83430"); }
    }

    [Token(Token = "0x17002518")]
    public Vector2 PitchLimit
    {
        [Token(Token = "0x600FB78")]
        [Address(RVA = "0xE83440", Offset = "0xE81E40", VA = "0x180E83440")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB78 token=0x600FB78 RVA=0xE83440"); }
        [Token(Token = "0x600FB79")]
        [Address(RVA = "0xE83460", Offset = "0xE81E60", VA = "0x180E83460")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB79 token=0x600FB79 RVA=0xE83460"); }
    }

    [Token(Token = "0x17002519")]
    public Vector2 YawLimit
    {
        [Token(Token = "0x600FB7A")]
        [Address(RVA = "0xE83470", Offset = "0xE81E70", VA = "0x180E83470")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB7A token=0x600FB7A RVA=0xE83470"); }
        [Token(Token = "0x600FB7B")]
        [Address(RVA = "0x73CBE0", Offset = "0x73B5E0", VA = "0x18073CBE0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB7B token=0x600FB7B RVA=0x73CBE0"); }
    }

    [Token(Token = "0x1700251A")]
    public float TargetPoseLevel
    {
        [Token(Token = "0x600FB7C")]
        [Address(RVA = "0x8613C0", Offset = "0x85FDC0", VA = "0x1808613C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FB7C nativeRVA=0x8613C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TargetPoseLevel__BackingField;
        }
        [Token(Token = "0x600FB7D")]
        [Address(RVA = "0x8A9140", Offset = "0x8A7B40", VA = "0x1808A9140")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600FB7D nativeRVA=0x8A9140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.TargetPoseLevel__BackingField = value;
        }
    }

    [Token(Token = "0x1700251B")]
    public float CurrentApproachTime
    {
        [Token(Token = "0x600FB7E")]
        [Address(RVA = "0x927B30", Offset = "0x926530", VA = "0x180927B30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FB7E nativeRVA=0x927B30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentApproachTime__BackingField;
        }
        [Token(Token = "0x600FB7F")]
        [Address(RVA = "0xE7E6E0", Offset = "0xE7D0E0", VA = "0x180E7E6E0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600FB7F nativeRVA=0xE7E6E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CurrentApproachTime__BackingField = value;
        }
    }

    [Token(Token = "0x1700251C")]
    public float CurrentMountingPointVerticalOffset
    {
        [Token(Token = "0x600FB80")]
        [Address(RVA = "0x927B40", Offset = "0x926540", VA = "0x180927B40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FB80 nativeRVA=0x927B40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentMountingPointVerticalOffset__BackingField;
        }
        [Token(Token = "0x600FB81")]
        [Address(RVA = "0xE83490", Offset = "0xE81E90", VA = "0x180E83490")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FB81 nativeRVA=0xE83490.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CurrentMountingPointVerticalOffset__BackingField = value;
        }
    }

    [Token(Token = "0x1700251D")]
    public bool TransitionMounting
    {
        [Token(Token = "0x600FB82")]
        [Address(RVA = "0x72A890", Offset = "0x729290", VA = "0x18072A890")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FB82 nativeRVA=0x72A890.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TransitionMounting__BackingField;
        }
        [Token(Token = "0x600FB83")]
        [Address(RVA = "0x8CF080", Offset = "0x8CDA80", VA = "0x1808CF080")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FB83 nativeRVA=0x8CF080.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.TransitionMounting__BackingField = value;
        }
    }

    [Token(Token = "0x1700251E")]
    public float TransitionProgress
    {
        [Token(Token = "0x600FB84")]
        [Address(RVA = "0xBE6AA0", Offset = "0xBE54A0", VA = "0x180BE6AA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FB84 nativeRVA=0xBE6AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TransitionProgress__BackingField;
        }
        [Token(Token = "0x600FB85")]
        [Address(RVA = "0xE7E6F0", Offset = "0xE7D0F0", VA = "0x180E7E6F0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FB85 nativeRVA=0xE7E6F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.TransitionProgress__BackingField = value;
        }
    }

    [Token(Token = "0x1700251F")]
    public Vector3 WeaponMountingPos
    {
        [Token(Token = "0x600FB86")]
        [Address(RVA = "0xE834A0", Offset = "0xE81EA0", VA = "0x180E834A0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB86 token=0x600FB86 RVA=0xE834A0"); }
        [Token(Token = "0x600FB87")]
        [Address(RVA = "0xE834C0", Offset = "0xE81EC0", VA = "0x180E834C0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB87 token=0x600FB87 RVA=0xE834C0"); }
    }

    [Token(Token = "0x140002EF")]
    public event Action OnMountedStateChanged
    {
        [Token(Token = "0x600FB88")]
        [Address(RVA = "0xE834D0", Offset = "0xE81ED0", VA = "0x180E834D0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB88 token=0x600FB88 RVA=0xE834D0"); }
        [Token(Token = "0x600FB89")]
        [Address(RVA = "0xE835C0", Offset = "0xE81FC0", VA = "0x180E835C0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB89 token=0x600FB89 RVA=0xE835C0"); }
    }

    [Token(Token = "0x140002F0")]
    public event Action OnStartExitMountedState
    {
        [Token(Token = "0x600FB8A")]
        [Address(RVA = "0xE836B0", Offset = "0xE820B0", VA = "0x180E836B0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB8A token=0x600FB8A RVA=0xE836B0"); }
        [Token(Token = "0x600FB8B")]
        [Address(RVA = "0xE837A0", Offset = "0xE821A0", VA = "0x180E837A0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB8B token=0x600FB8B RVA=0xE837A0"); }
    }

    [Token(Token = "0x600FB6C")]
    [Address(RVA = "0xE83140", Offset = "0xE81B40", VA = "0x180E83140")]
    public void SetData(
        MountPointData mountPointData,
        Vector3 playerTargetPos,
        float targetPoseLevel,
        float targetHandsRotation,
        float currentApproachTime,
        Quaternion targetBodyRotation,
        Vector2 poseLimit,
        Vector2 pitchLimit,
        Vector2 yawLimit
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB6C token=0x600FB6C RVA=0xE83140");
    }

    [Token(Token = "0x600FB6D")]
    [Address(RVA = "0xE83220", Offset = "0xE81C20", VA = "0x180E83220")]
    public void ClearData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB6D token=0x600FB6D RVA=0xE83220");
    }

    [Token(Token = "0x600FB8C")]
    [Address(RVA = "0xE83890", Offset = "0xE82290", VA = "0x180E83890")]
    public void SetCurrentInteractive(WorldInteractiveObject interactive)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB8C token=0x600FB8C RVA=0xE83890");
    }

    [Token(Token = "0x600FB8D")]
    [Address(RVA = "0xE83990", Offset = "0xE82390", VA = "0x180E83990")]
    private void CheckChanges(WorldInteractiveObject obj, EDoorState prevState, EDoorState nextState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB8D token=0x600FB8D RVA=0xE83990");
    }

    [Token(Token = "0x600FB8E")]
    [Address(RVA = "0xE839B0", Offset = "0xE823B0", VA = "0x180E839B0")]
    public void SetMovingPlatform(MovingPlatform movingPlatform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB8E token=0x600FB8E RVA=0xE839B0");
    }

    [Token(Token = "0x600FB8F")]
    [Address(RVA = "0xE83A40", Offset = "0xE82440", VA = "0x180E83A40")]
    private void Unsubscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB8F token=0x600FB8F RVA=0xE83A40");
    }

    [Token(Token = "0x600FB90")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public PlayerMountingPointData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB90 token=0x600FB90 RVA=0x6C2000");
    }
}
