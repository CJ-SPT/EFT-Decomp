// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

[Token(Token = "0x2000609")]
public class ShootData
{
    [Token(Token = "0x4002127")]
    [FieldOffset(Offset = "0x10")]
    private readonly BotOwner _owner;

    [Token(Token = "0x4002128")]
    [FieldOffset(Offset = "0x18")]
    private readonly Player _player;

    [Token(Token = "0x4002129")]
    [FieldOffset(Offset = "0x20")]
    private float nextFingerUpTime;

    [Token(Token = "0x400212A")]
    [FieldOffset(Offset = "0x24")]
    private float timeFingerDown;

    [Token(Token = "0x400212B")]
    [FieldOffset(Offset = "0x28")]
    private readonly float _triggersTimeToRun;

    [Token(Token = "0x400212C")]
    [FieldOffset(Offset = "0x2C")]
    private float _triggersDownBetweenStops;

    [Token(Token = "0x400212D")]
    [FieldOffset(Offset = "0x30")]
    private float nextFingerDownCan;

    [Token(Token = "0x400212E")]
    [FieldOffset(Offset = "0x38")]
    private readonly RecoilData _recoilData;

    [Token(Token = "0x400212F")]
    [FieldOffset(Offset = "0x40")]
    private readonly GameWorld _gameWorld;

    [Token(Token = "0x4002130")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private Action m_OnTriggerPressed;

    [Token(Token = "0x4002131")]
    [FieldOffset(Offset = "0x50")]
    private Vector3 _weaponRootOffset;

    [Token(Token = "0x4002132")]
    [FieldOffset(Offset = "0x5C")]
    private float _nextLongWaitBegin;

    [Token(Token = "0x4002133")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private float LastTriggerPressd__BackingField;

    [Token(Token = "0x4002134")]
    [FieldOffset(Offset = "0x64")]
    [CompilerGenerated]
    private bool Shooting__BackingField;

    [Token(Token = "0x4002135")]
    [FieldOffset(Offset = "0x65")]
    [CompilerGenerated]
    private bool CanShootByState__BackingField;

    [Token(Token = "0x170007A4")]
    public Vector3 WeaponRootOffset
    {
        [Token(Token = "0x6002E5D")]
        [Address(RVA = "0xA6F590", Offset = "0xA6DF90", VA = "0x180A6F590")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E5D token=0x6002E5D RVA=0xA6F590"); }
    }

    [Token(Token = "0x170007A5")]
    public float LastTriggerPressd
    {
        [Token(Token = "0x6002E5E")]
        [Address(RVA = "0xBE6AA0", Offset = "0xBE54A0", VA = "0x180BE6AA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002E5E nativeRVA=0xBE6AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastTriggerPressd__BackingField;
        }
        [Token(Token = "0x6002E5F")]
        [Address(RVA = "0xE7E6F0", Offset = "0xE7D0F0", VA = "0x180E7E6F0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002E5F nativeRVA=0xE7E6F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LastTriggerPressd__BackingField = value;
        }
    }

    [Token(Token = "0x170007A6")]
    public IFirearmHandsController ShootController
    {
        [Token(Token = "0x6002E60")]
        [Address(RVA = "0xC22EB0", Offset = "0xC218B0", VA = "0x180C22EB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E60 token=0x6002E60 RVA=0xC22EB0"); }
    }

    [Token(Token = "0x170007A7")]
    public bool Shooting
    {
        [Token(Token = "0x6002E61")]
        [Address(RVA = "0xD004F0", Offset = "0xCFEEF0", VA = "0x180D004F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002E61 nativeRVA=0xD004F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Shooting__BackingField;
        }
        [Token(Token = "0x6002E62")]
        [Address(RVA = "0xDACE60", Offset = "0xDAB860", VA = "0x180DACE60")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002E62 nativeRVA=0xDACE60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Shooting__BackingField = value;
        }
    }

    [Token(Token = "0x170007A8")]
    private BotGlobalAimingSettings _settings
    {
        [Token(Token = "0x6002E63")]
        [Address(RVA = "0x1B8FB20", Offset = "0x1B8E520", VA = "0x181B8FB20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E63 token=0x6002E63 RVA=0x1B8FB20"); }
    }

    [Token(Token = "0x170007A9")]
    public bool CanShootByState
    {
        [Token(Token = "0x6002E68")]
        [Address(RVA = "0xDACE70", Offset = "0xDAB870", VA = "0x180DACE70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002E68 nativeRVA=0xDACE70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CanShootByState__BackingField;
        }
        [Token(Token = "0x6002E69")]
        [Address(RVA = "0xDACE80", Offset = "0xDAB880", VA = "0x180DACE80")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002E69 nativeRVA=0xDACE80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CanShootByState__BackingField = value;
        }
    }

    [Token(Token = "0x14000068")]
    public event Action OnTriggerPressed
    {
        [Token(Token = "0x6002E5B")]
        [Address(RVA = "0x1B8F940", Offset = "0x1B8E340", VA = "0x181B8F940")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E5B token=0x6002E5B RVA=0x1B8F940"); }
        [Token(Token = "0x6002E5C")]
        [Address(RVA = "0x1B8FA30", Offset = "0x1B8E430", VA = "0x181B8FA30")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E5C token=0x6002E5C RVA=0x1B8FA30"); }
    }

    [Token(Token = "0x6002E64")]
    [Address(RVA = "0x1B8FB50", Offset = "0x1B8E550", VA = "0x181B8FB50")]
    public ShootData(BotOwner owner, RecoilData recoilData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E64 token=0x6002E64 RVA=0x1B8FB50");
    }

    [Token(Token = "0x6002E65")]
    [Address(RVA = "0x1B8FDC0", Offset = "0x1B8E7C0", VA = "0x181B8FDC0")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E65 token=0x6002E65 RVA=0x1B8FDC0");
    }

    [Token(Token = "0x6002E66")]
    [Address(RVA = "0xDACE80", Offset = "0xDAB880", VA = "0x180DACE80")]
    public void SetCanShootByState(bool state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E66 token=0x6002E66 RVA=0xDACE80");
    }

    [Token(Token = "0x6002E67")]
    [Address(RVA = "0x1B90010", Offset = "0x1B8EA10", VA = "0x181B90010")]
    private void RecacheOffset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E67 token=0x6002E67 RVA=0x1B90010");
    }

    [Token(Token = "0x6002E6A")]
    [Address(RVA = "0x1B90100", Offset = "0x1B8EB00", VA = "0x181B90100")]
    private void OnMoveStateChanged(EPlayerState previousstate, EPlayerState nextstate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E6A token=0x6002E6A RVA=0x1B90100");
    }

    [Token(Token = "0x6002E6B")]
    [Address(RVA = "0xB3F7D0", Offset = "0xB3E1D0", VA = "0x180B3F7D0")]
    public void NullShootsBetween()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E6B token=0x6002E6B RVA=0xB3F7D0");
    }

    [Token(Token = "0x6002E6C")]
    [Address(RVA = "0x1B901D0", Offset = "0x1B8EBD0", VA = "0x181B901D0")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E6C token=0x6002E6C RVA=0x1B901D0");
    }

    [Token(Token = "0x6002E6D")]
    [Address(RVA = "0x1B90380", Offset = "0x1B8ED80", VA = "0x181B90380")]
    public bool CheckFriendlyFire(Vector3 from, Vector3 to)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E6D token=0x6002E6D RVA=0x1B90380");
    }

    [Token(Token = "0x6002E6E")]
    [Address(RVA = "0x1B90560", Offset = "0x1B8EF60", VA = "0x181B90560")]
    public bool Shoot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E6E token=0x6002E6E RVA=0x1B90560");
    }

    [Token(Token = "0x6002E6F")]
    [Address(RVA = "0x1B90CC0", Offset = "0x1B8F6C0", VA = "0x181B90CC0")]
    public void ShootDoneWeapon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E6F token=0x6002E6F RVA=0x1B90CC0");
    }

    [Token(Token = "0x6002E70")]
    [Address(RVA = "0x1B90F30", Offset = "0x1B8F930", VA = "0x181B90F30")]
    public void EndShoot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E70 token=0x6002E70 RVA=0x1B90F30");
    }

    [Token(Token = "0x6002E71")]
    [Address(RVA = "0x1B90FC0", Offset = "0x1B8F9C0", VA = "0x181B90FC0")]
    public bool IsManySHootsOnAttack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E71 token=0x6002E71 RVA=0x1B90FC0");
    }

    [Token(Token = "0x6002E72")]
    [Address(RVA = "0x1B90FD0", Offset = "0x1B8F9D0", VA = "0x181B90FD0")]
    private void RecoilCheck()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E72 token=0x6002E72 RVA=0x1B90FD0");
    }

    [Token(Token = "0x6002E73")]
    [Address(RVA = "0x1B910B0", Offset = "0x1B8FAB0", VA = "0x181B910B0")]
    [CanBeNull]
    private Player GetHittedPlayer(Vector3 weaponRootPos, Vector3 aimTo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E73 token=0x6002E73 RVA=0x1B910B0");
    }

    [Token(Token = "0x6002E74")]
    [Address(RVA = "0x1B917C0", Offset = "0x1B901C0", VA = "0x181B917C0")]
    [CanBeNull]
    private Player GetPlayerByCollider(Collider collider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E74 token=0x6002E74 RVA=0x1B917C0");
    }

    [Token(Token = "0x6002E75")]
    [Address(RVA = "0x1B917E0", Offset = "0x1B901E0", VA = "0x181B917E0")]
    private void UpdNextFingerDown()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E75 token=0x6002E75 RVA=0x1B917E0");
    }

    [Token(Token = "0x6002E76")]
    [Address(RVA = "0x1B91D80", Offset = "0x1B90780", VA = "0x181B91D80")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E76 token=0x6002E76 RVA=0x1B91D80");
    }

    [Token(Token = "0x6002E77")]
    [Address(RVA = "0x1B91E30", Offset = "0x1B90830", VA = "0x181B91E30")]
    private void UpdNextFingerUp()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E77 token=0x6002E77 RVA=0x1B91E30");
    }

    [Token(Token = "0x6002E78")]
    [Address(RVA = "0x1B91EE0", Offset = "0x1B908E0", VA = "0x181B91EE0")]
    public void BlockFor(float period)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E78 token=0x6002E78 RVA=0x1B91EE0");
    }
}
