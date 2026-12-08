// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Ballistics;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

[Token(Token = "0x2000606")]
public class BotTargeting : BotData, IBotAiming
{
    [Token(Token = "0x400210C")]
    [FieldOffset(Offset = "0x18")]
    public bool _alwaysTurnOnLight;

    [Token(Token = "0x400210D")]
    [FieldOffset(Offset = "0x1C")]
    private float _goodScattering;

    [Token(Token = "0x400210E")]
    [FieldOffset(Offset = "0x20")]
    private bool _isBadDist;

    [Token(Token = "0x400210F")]
    [FieldOffset(Offset = "0x21")]
    private bool _isTooClose;

    [Token(Token = "0x4002110")]
    [FieldOffset(Offset = "0x22")]
    private bool _aimingOnWay;

    [Token(Token = "0x4002111")]
    [FieldOffset(Offset = "0x24")]
    private Vector3 _dirToRealTargetNorm;

    [Token(Token = "0x4002112")]
    [FieldOffset(Offset = "0x30")]
    private BotSettingsInGameModif _ammoCaution;

    [Token(Token = "0x4002113")]
    [FieldOffset(Offset = "0x38")]
    private IFirearmHandsController _handsController;

    [Token(Token = "0x4002114")]
    [FieldOffset(Offset = "0x40")]
    private AimStatus _aimStatus;

    [Token(Token = "0x4002115")]
    [FieldOffset(Offset = "0x44")]
    private float _time;

    [Token(Token = "0x4002116")]
    [FieldOffset(Offset = "0x48")]
    private bool _revers;

    [Token(Token = "0x4002117")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private Action<Vector3> m_OnSettingsTarget;

    [Token(Token = "0x4002118")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private bool HardAim__BackingField;

    [Token(Token = "0x4002119")]
    [FieldOffset(Offset = "0x5C")]
    [CompilerGenerated]
    private Vector3 From__BackingField;

    [Token(Token = "0x400211A")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private float SinDist__BackingField;

    [Token(Token = "0x400211B")]
    [FieldOffset(Offset = "0x6C")]
    [CompilerGenerated]
    private Vector3 To__BackingField;

    [Token(Token = "0x400211C")]
    [FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private Vector3 TargetToLook__BackingField;

    [Token(Token = "0x400211D")]
    [FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private readonly BotScatteringData ScatteringData__BackingField;

    [Token(Token = "0x400211E")]
    [FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private Vector3 RealTargetPoint__BackingField;

    [Token(Token = "0x400211F")]
    [FieldOffset(Offset = "0x9C")]
    [CompilerGenerated]
    private float LastDist2Target__BackingField;

    [Token(Token = "0x17000792")]
    public bool HardAim
    {
        [Token(Token = "0x6002E0B")]
        [Address(RVA = "0xC20910", Offset = "0xC1F310", VA = "0x180C20910", Slot = "9")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002E0B nativeRVA=0xC20910.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HardAim__BackingField;
        }
        [Token(Token = "0x6002E0C")]
        [Address(RVA = "0xC20920", Offset = "0xC1F320", VA = "0x180C20920")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002E0C nativeRVA=0xC20920.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.HardAim__BackingField = value;
        }
    }

    [Token(Token = "0x17000793")]
    public Vector3 From
    {
        [Token(Token = "0x6002E0D")]
        [Address(RVA = "0xEDC830", Offset = "0xEDB230", VA = "0x180EDC830")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E0D token=0x6002E0D RVA=0xEDC830"); }
        [Token(Token = "0x6002E0E")]
        [Address(RVA = "0x11F2140", Offset = "0x11F0B40", VA = "0x1811F2140")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E0E token=0x6002E0E RVA=0x11F2140"); }
    }

    [Token(Token = "0x17000794")]
    public float SinDist
    {
        [Token(Token = "0x6002E0F")]
        [Address(RVA = "0xBE6AB0", Offset = "0xBE54B0", VA = "0x180BE6AB0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002E0F nativeRVA=0xBE6AB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SinDist__BackingField;
        }
        [Token(Token = "0x6002E10")]
        [Address(RVA = "0xFBB7F0", Offset = "0xFBA1F0", VA = "0x180FBB7F0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002E10 nativeRVA=0xFBB7F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SinDist__BackingField = value;
        }
    }

    [Token(Token = "0x17000795")]
    public Vector3 To
    {
        [Token(Token = "0x6002E11")]
        [Address(RVA = "0x12EF890", Offset = "0x12EE290", VA = "0x1812EF890")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E11 token=0x6002E11 RVA=0x12EF890"); }
        [Token(Token = "0x6002E12")]
        [Address(RVA = "0x1B8CF80", Offset = "0x1B8B980", VA = "0x181B8CF80")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E12 token=0x6002E12 RVA=0x1B8CF80"); }
    }

    [Token(Token = "0x17000796")]
    public Vector3 TargetToLook
    {
        [Token(Token = "0x6002E13")]
        [Address(RVA = "0x1B8CF90", Offset = "0x1B8B990", VA = "0x181B8CF90")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E13 token=0x6002E13 RVA=0x1B8CF90"); }
        [Token(Token = "0x6002E14")]
        [Address(RVA = "0x1B8CFB0", Offset = "0x1B8B9B0", VA = "0x181B8CFB0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E14 token=0x6002E14 RVA=0x1B8CFB0"); }
    }

    [Token(Token = "0x17000797")]
    public BotScatteringData ScatteringData
    {
        [Token(Token = "0x6002E15")]
        [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002E15 nativeRVA=0x7229D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ScatteringData__BackingField;
        }
    }

    [Token(Token = "0x17000798")]
    public Vector3 EndTargetPoint
    {
        [Token(Token = "0x6002E16")]
        [Address(RVA = "0x1B8CF90", Offset = "0x1B8B990", VA = "0x181B8CF90", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E16 token=0x6002E16 RVA=0x1B8CF90"); }
    }

    [Token(Token = "0x17000799")]
    public bool AlwaysTurnOnLight
    {
        [Token(Token = "0x6002E17")]
        [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40", Slot = "6")]
        get
        {
            // Reimplemented token=0x06002E17 nativeRVA=0x8BBC40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._alwaysTurnOnLight;
        }
    }

    [Token(Token = "0x1700079A")]
    public bool IsReady
    {
        [Token(Token = "0x6002E18")]
        [Address(RVA = "0x1B8CFD0", Offset = "0x1B8B9D0", VA = "0x181B8CFD0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E18 token=0x6002E18 RVA=0x1B8CFD0"); }
    }

    [Token(Token = "0x1700079B")]
    public Vector3 RealTargetPoint
    {
        [Token(Token = "0x6002E19")]
        [Address(RVA = "0x1AB2430", Offset = "0x1AB0E30", VA = "0x181AB2430", Slot = "7")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E19 token=0x6002E19 RVA=0x1AB2430"); }
        [Token(Token = "0x6002E1A")]
        [Address(RVA = "0x1AB2450", Offset = "0x1AB0E50", VA = "0x181AB2450")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E1A token=0x6002E1A RVA=0x1AB2450"); }
    }

    [Token(Token = "0x1700079C")]
    public float LastDist2Target
    {
        [Token(Token = "0x6002E1B")]
        [Address(RVA = "0x8813E0", Offset = "0x87FDE0", VA = "0x1808813E0", Slot = "8")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002E1B nativeRVA=0x8813E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastDist2Target__BackingField;
        }
        [Token(Token = "0x6002E1C")]
        [Address(RVA = "0x1B8D020", Offset = "0x1B8BA20", VA = "0x181B8D020")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002E1C nativeRVA=0x1B8D020.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LastDist2Target__BackingField = value;
        }
    }

    [Token(Token = "0x14000066")]
    public event Action<Vector3> OnSettingsTarget
    {
        [Token(Token = "0x6002E09")]
        [Address(RVA = "0x1B8CD60", Offset = "0x1B8B760", VA = "0x181B8CD60", Slot = "29")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E09 token=0x6002E09 RVA=0x1B8CD60"); }
        [Token(Token = "0x6002E0A")]
        [Address(RVA = "0x1B8CE70", Offset = "0x1B8B870", VA = "0x181B8CE70", Slot = "30")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E0A token=0x6002E0A RVA=0x1B8CE70"); }
    }

    [Token(Token = "0x6002E1D")]
    [Address(RVA = "0x1B8D030", Offset = "0x1B8BA30", VA = "0x181B8D030")]
    public BotTargeting([NotNull] BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E1D token=0x6002E1D RVA=0x1B8D030");
    }

    [Token(Token = "0x6002E1E")]
    [Address(RVA = "0x1B8D190", Offset = "0x1B8BB90", VA = "0x181B8D190", Slot = "17")]
    public void GetHit(DamageInfo damageInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E1E token=0x6002E1E RVA=0x1B8D190");
    }

    [Token(Token = "0x6002E1F")]
    [Address(RVA = "0x1B8D240", Offset = "0x1B8BC40", VA = "0x181B8D240", Slot = "16")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E1F token=0x6002E1F RVA=0x1B8D240");
    }

    [Token(Token = "0x6002E20")]
    [Address(RVA = "0x1B8D7B0", Offset = "0x1B8C1B0", VA = "0x181B8D7B0", Slot = "15")]
    public void NodeUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E20 token=0x6002E20 RVA=0x1B8D7B0");
    }

    [Token(Token = "0x6002E21")]
    [Address(RVA = "0x1B8D850", Offset = "0x1B8C250", VA = "0x181B8D850", Slot = "10")]
    public void LoseTarget()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E21 token=0x6002E21 RVA=0x1B8D850");
    }

    [Token(Token = "0x6002E22")]
    [Address(RVA = "0x1B8D8C0", Offset = "0x1B8C2C0", VA = "0x181B8D8C0", Slot = "11")]
    public void SetTarget(BotAimTarget trg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E22 token=0x6002E22 RVA=0x1B8D8C0");
    }

    [Token(Token = "0x6002E23")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    public void SetNextAimingDelay(float nextAimingDelay)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E23 token=0x6002E23 RVA=0x6C2000");
    }

    [Token(Token = "0x6002E24")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "13")]
    public void TriggerPressedDone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E24 token=0x6002E24 RVA=0x6C2000");
    }

    [Token(Token = "0x6002E25")]
    [Address(RVA = "0x1B8D960", Offset = "0x1B8C360", VA = "0x181B8D960", Slot = "14")]
    public void ShootDone(Weapon weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E25 token=0x6002E25 RVA=0x1B8D960");
    }

    [Token(Token = "0x6002E26")]
    [Address(RVA = "0x1B8D990", Offset = "0x1B8C390", VA = "0x181B8D990", Slot = "18")]
    public void DrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E26 token=0x6002E26 RVA=0x1B8D990");
    }

    [Token(Token = "0x6002E27")]
    [Address(RVA = "0x1B8DEF0", Offset = "0x1B8C8F0", VA = "0x181B8DEF0", Slot = "19")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E27 token=0x6002E27 RVA=0x1B8DEF0");
    }

    [Token(Token = "0x6002E28")]
    [Address(RVA = "0x1B8DFE0", Offset = "0x1B8C9E0", VA = "0x181B8DFE0", Slot = "20")]
    public void RotateX(float angToRotate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E28 token=0x6002E28 RVA=0x1B8DFE0");
    }

    [Token(Token = "0x6002E29")]
    [Address(RVA = "0x1B8E0B0", Offset = "0x1B8CAB0", VA = "0x181B8E0B0", Slot = "21")]
    public void RotateY(float deltaAngle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E29 token=0x6002E29 RVA=0x1B8E0B0");
    }

    [Token(Token = "0x6002E2A")]
    [Address(RVA = "0x1B8E0D0", Offset = "0x1B8CAD0", VA = "0x181B8E0D0", Slot = "22")]
    public void SetWeapon(Weapon weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E2A token=0x6002E2A RVA=0x1B8E0D0");
    }

    [Token(Token = "0x6002E2B")]
    [Address(RVA = "0x1B8E3B0", Offset = "0x1B8CDB0", VA = "0x181B8E3B0", Slot = "23")]
    public void SetTracers(bool isTracers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E2B token=0x6002E2B RVA=0x1B8E3B0");
    }

    [Token(Token = "0x6002E2C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "24")]
    public void Move(float delta = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E2C token=0x6002E2C RVA=0x6C2000");
    }

    [Token(Token = "0x6002E2D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "25")]
    public void NextShotMiss(int missCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E2D token=0x6002E2D RVA=0x6C2000");
    }

    [Token(Token = "0x6002E2E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "26")]
    public void OnDrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E2E token=0x6002E2E RVA=0x6C2000");
    }

    [Token(Token = "0x6002E2F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "27")]
    public void DebugDraw()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E2F token=0x6002E2F RVA=0x6C2000");
    }

    [Token(Token = "0x6002E30")]
    [Address(RVA = "0x1B8E3D0", Offset = "0x1B8CDD0", VA = "0x181B8E3D0")]
    private void CheckHardAim()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E30 token=0x6002E30 RVA=0x1B8E3D0");
    }

    [Token(Token = "0x6002E31")]
    [Address(RVA = "0x1B8E4A0", Offset = "0x1B8CEA0", VA = "0x181B8E4A0")]
    private void OnLay(bool obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E31 token=0x6002E31 RVA=0x1B8E4A0");
    }

    [Token(Token = "0x6002E32")]
    [Address(RVA = "0x1B8E4F0", Offset = "0x1B8CEF0", VA = "0x181B8E4F0")]
    private void OnPoseChange(float obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E32 token=0x6002E32 RVA=0x1B8E4F0");
    }

    [Token(Token = "0x6002E33")]
    [Address(RVA = "0x1B8E540", Offset = "0x1B8CF40", VA = "0x181B8E540")]
    private void OnTriggerPressed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E33 token=0x6002E33 RVA=0x1B8E540");
    }

    [Token(Token = "0x6002E34")]
    [Address(RVA = "0x1B8E670", Offset = "0x1B8D070", VA = "0x181B8E670")]
    private float GoodScattering(float dist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E34 token=0x6002E34 RVA=0x1B8E670");
    }

    [Token(Token = "0x6002E35")]
    [Address(RVA = "0x1B8E840", Offset = "0x1B8D240", VA = "0x181B8E840")]
    private float PriorityScatter(float cur, float min, float max, float lowVal, float hightVal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E35 token=0x6002E35 RVA=0x1B8E840");
    }

    [Token(Token = "0x6002E36")]
    [Address(RVA = "0x1B8E870", Offset = "0x1B8D270", VA = "0x181B8E870")]
    private void MoveTarget(Vector3 trg, Vector3 center)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E36 token=0x6002E36 RVA=0x1B8E870");
    }

    [Token(Token = "0x6002E37")]
    [Address(RVA = "0x1B8ECD0", Offset = "0x1B8D6D0", VA = "0x181B8ECD0")]
    private void UpdateLerp()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E37 token=0x6002E37 RVA=0x1B8ECD0");
    }

    [Token(Token = "0x6002E38")]
    [Address(RVA = "0x1B8EE70", Offset = "0x1B8D870", VA = "0x181B8EE70")]
    private void LookTo(Vector3 dir)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E38 token=0x6002E38 RVA=0x1B8EE70");
    }

    [Token(Token = "0x6002E39")]
    [Address(RVA = "0x1B8EF40", Offset = "0x1B8D940", VA = "0x181B8EF40", Slot = "28")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E39 token=0x6002E39 RVA=0x1B8EF40");
    }
}
