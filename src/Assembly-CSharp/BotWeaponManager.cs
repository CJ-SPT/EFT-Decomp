// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Ballistics;
using EFT.Interactive;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

[Token(Token = "0x2000390")]
public class BotWeaponManager : BotData
{
    [Token(Token = "0x4001298")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Action<IFirearmHandsController> m_WeaponHandsChangedEvent;

    [Token(Token = "0x4001299")]
    [FieldOffset(Offset = "0x20")]
    private readonly BotWeaponPresetCollection _presetCollection;

    [Token(Token = "0x400129A")]
    [FieldOffset(Offset = "0x28")]
    private Dictionary<EquipmentSlot, BotWeaponInfo> info;

    [Token(Token = "0x400129B")]
    [FieldOffset(Offset = "0x30")]
    private BotWeaponInfo _currentWeaponInfo;

    [Token(Token = "0x400129C")]
    [FieldOffset(Offset = "0x38")]
    private AIPeriodAction _periodCheckAutoFire;

    [Token(Token = "0x400129D")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private BotWeaponSelector Selector__BackingField;

    [Token(Token = "0x400129E")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private BotMeleeWeaponData Melee__BackingField;

    [Token(Token = "0x400129F")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private BotStationaryWeaponData Stationary__BackingField;

    [Token(Token = "0x40012A0")]
    private const float BLOCK_AUTO_FIRE_PERIOD = 60f;

    [Token(Token = "0x40012A1")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private BotGrenadeController Grenades__BackingField;

    [Token(Token = "0x40012A2")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private readonly BotUnderbarrelLauncherController UnderbarrelLauncherController__BackingField;

    [Token(Token = "0x40012A3")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private BotMalfunctionData Malfunctions__BackingField;

    [Token(Token = "0x40012A4")]
    [FieldOffset(Offset = "0x70")]
    private bool _canBeAutomatic;

    [Token(Token = "0x40012A5")]
    [FieldOffset(Offset = "0x71")]
    private bool _isScatteringFixed;

    [Token(Token = "0x40012A6")]
    [FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private IFirearmHandsController ShootController__BackingField;

    [Token(Token = "0x40012A7")]
    [FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private bool IsReady__BackingField;

    [Token(Token = "0x40012A8")]
    [FieldOffset(Offset = "0x84")]
    public float CriticalBulletCount;

    [Token(Token = "0x40012A9")]
    [FieldOffset(Offset = "0x88")]
    private float _blockAutoFireUntil;

    [Token(Token = "0x40012AA")]
    [FieldOffset(Offset = "0x8C")]
    private bool _disposed;

    [Token(Token = "0x40012AB")]
    [FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private float AmbushDistance__BackingField;

    [Token(Token = "0x40012AC")]
    [FieldOffset(Offset = "0x94")]
    [CompilerGenerated]
    private bool IsCloseWeapon__BackingField;

    [Token(Token = "0x17000517")]
    public WeaponAIPreset WeaponAIPreset
    {
        [Token(Token = "0x6001762")]
        [Address(RVA = "0xDA7E60", Offset = "0xDA6860", VA = "0x180DA7E60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001762 token=0x6001762 RVA=0xDA7E60"); }
    }

    [Token(Token = "0x17000518")]
    public BotWeaponSelector Selector
    {
        [Token(Token = "0x6001763")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001763 nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Selector__BackingField;
        }
        [Token(Token = "0x6001764")]
        [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001764 token=0x6001764 RVA=0x7397B0"); }
    }

    [Token(Token = "0x17000519")]
    public BotMeleeWeaponData Melee
    {
        [Token(Token = "0x6001765")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001765 nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Melee__BackingField;
        }
        [Token(Token = "0x6001766")]
        [Address(RVA = "0x718790", Offset = "0x717190", VA = "0x180718790")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001766 token=0x6001766 RVA=0x718790"); }
    }

    [Token(Token = "0x1700051A")]
    public BotStationaryWeaponData Stationary
    {
        [Token(Token = "0x6001767")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001767 nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Stationary__BackingField;
        }
        [Token(Token = "0x6001768")]
        [Address(RVA = "0x7226F0", Offset = "0x7210F0", VA = "0x1807226F0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001768 token=0x6001768 RVA=0x7226F0"); }
    }

    [Token(Token = "0x1700051B")]
    public BotGrenadeController Grenades
    {
        [Token(Token = "0x6001769")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001769 nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Grenades__BackingField;
        }
        [Token(Token = "0x600176A")]
        [Address(RVA = "0x722760", Offset = "0x721160", VA = "0x180722760")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600176A token=0x600176A RVA=0x722760"); }
    }

    [Token(Token = "0x1700051C")]
    private float distanceToOffAutomaticFire
    {
        [Token(Token = "0x600176B")]
        [Address(RVA = "0xDA7E80", Offset = "0xDA6880", VA = "0x180DA7E80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600176B token=0x600176B RVA=0xDA7E80"); }
    }

    [Token(Token = "0x1700051D")]
    private float distanceToOnAutomaticFire
    {
        [Token(Token = "0x600176C")]
        [Address(RVA = "0xDA7EC0", Offset = "0xDA68C0", VA = "0x180DA7EC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600176C token=0x600176C RVA=0xDA7EC0"); }
    }

    [Token(Token = "0x1700051E")]
    public BotUnderbarrelLauncherController UnderbarrelLauncherController
    {
        [Token(Token = "0x600176D")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600176D nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.UnderbarrelLauncherController__BackingField;
        }
    }

    [Token(Token = "0x1700051F")]
    public BotMalfunctionData Malfunctions
    {
        [Token(Token = "0x600176E")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600176E nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Malfunctions__BackingField;
        }
        [Token(Token = "0x600176F")]
        [Address(RVA = "0x722840", Offset = "0x721240", VA = "0x180722840")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600176F token=0x600176F RVA=0x722840"); }
    }

    [Token(Token = "0x17000520")]
    public bool IsMelee
    {
        [Token(Token = "0x6001770")]
        [Address(RVA = "0xDA7F00", Offset = "0xDA6900", VA = "0x180DA7F00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001770 token=0x6001770 RVA=0xDA7F00"); }
    }

    [Token(Token = "0x17000521")]
    public IFirearmHandsController ShootController
    {
        [Token(Token = "0x6001771")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001771 nativeRVA=0x722900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ShootController__BackingField;
        }
        [Token(Token = "0x6001772")]
        [Address(RVA = "0x722910", Offset = "0x721310", VA = "0x180722910")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001772 token=0x6001772 RVA=0x722910"); }
    }

    [Token(Token = "0x17000522")]
    public BotReload Reload
    {
        [Token(Token = "0x6001773")]
        [Address(RVA = "0xDA7F20", Offset = "0xDA6920", VA = "0x180DA7F20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001773 token=0x6001773 RVA=0xDA7F20"); }
    }

    [Token(Token = "0x17000523")]
    public BotWeaponInfo PistolWeaponInfo
    {
        [Token(Token = "0x6001774")]
        [Address(RVA = "0xDA7F40", Offset = "0xDA6940", VA = "0x180DA7F40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001774 token=0x6001774 RVA=0xDA7F40"); }
    }

    [Token(Token = "0x17000524")]
    public BotWeaponInfo MainWeaponInfo
    {
        [Token(Token = "0x6001775")]
        [Address(RVA = "0xDA7FC0", Offset = "0xDA69C0", VA = "0x180DA7FC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001775 token=0x6001775 RVA=0xDA7FC0"); }
    }

    [Token(Token = "0x17000525")]
    public BotWeaponInfo SecondWeaponInfo
    {
        [Token(Token = "0x6001776")]
        [Address(RVA = "0xDA8030", Offset = "0xDA6A30", VA = "0x180DA8030")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001776 token=0x6001776 RVA=0xDA8030"); }
    }

    [Token(Token = "0x17000526")]
    public BotWeaponInfo MeleeWeaponInfo
    {
        [Token(Token = "0x6001777")]
        [Address(RVA = "0xDA80B0", Offset = "0xDA6AB0", VA = "0x180DA80B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001777 token=0x6001777 RVA=0xDA80B0"); }
    }

    [Token(Token = "0x17000527")]
    public bool IsReady
    {
        [Token(Token = "0x6001778")]
        [Address(RVA = "0xA53B50", Offset = "0xA52550", VA = "0x180A53B50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001778 nativeRVA=0xA53B50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsReady__BackingField;
        }
        [Token(Token = "0x6001779")]
        [Address(RVA = "0xA53B60", Offset = "0xA52560", VA = "0x180A53B60")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06001779 nativeRVA=0xA53B60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsReady__BackingField = value;
        }
    }

    [Token(Token = "0x17000528")]
    public bool HaveBullets
    {
        [Token(Token = "0x600177A")]
        [Address(RVA = "0xDA8130", Offset = "0xDA6B30", VA = "0x180DA8130")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600177A token=0x600177A RVA=0xDA8130"); }
    }

    [Token(Token = "0x17000529")]
    public Weapon CurrentWeapon
    {
        [Token(Token = "0x600177B")]
        [Address(RVA = "0xDA8170", Offset = "0xDA6B70", VA = "0x180DA8170")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600177B token=0x600177B RVA=0xDA8170"); }
    }

    [Token(Token = "0x1700052A")]
    public bool IsNowAutomatic
    {
        [Token(Token = "0x600177D")]
        [Address(RVA = "0xDA82B0", Offset = "0xDA6CB0", VA = "0x180DA82B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600177D token=0x600177D RVA=0xDA82B0"); }
    }

    [Token(Token = "0x1700052B")]
    public float AmbushDistance
    {
        [Token(Token = "0x600177E")]
        [Address(RVA = "0x87D750", Offset = "0x87C150", VA = "0x18087D750")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600177E nativeRVA=0x87D750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AmbushDistance__BackingField;
        }
        [Token(Token = "0x600177F")]
        [Address(RVA = "0xDA82F0", Offset = "0xDA6CF0", VA = "0x180DA82F0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600177F nativeRVA=0xDA82F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.AmbushDistance__BackingField = value;
        }
    }

    [Token(Token = "0x1700052C")]
    public bool IsCloseWeapon
    {
        [Token(Token = "0x6001780")]
        [Address(RVA = "0xDA8300", Offset = "0xDA6D00", VA = "0x180DA8300")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001780 nativeRVA=0xDA8300.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsCloseWeapon__BackingField;
        }
        [Token(Token = "0x6001781")]
        [Address(RVA = "0xDA8310", Offset = "0xDA6D10", VA = "0x180DA8310")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06001781 nativeRVA=0xDA8310.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsCloseWeapon__BackingField = value;
        }
    }

    [Token(Token = "0x1700052D")]
    public bool IsWeaponReady
    {
        [Token(Token = "0x6001782")]
        [Address(RVA = "0xDA8320", Offset = "0xDA6D20", VA = "0x180DA8320")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001782 token=0x6001782 RVA=0xDA8320"); }
    }

    [Token(Token = "0x1700052E")]
    public bool IsHandsNull
    {
        [Token(Token = "0x6001796")]
        [Address(RVA = "0xDAB970", Offset = "0xDAA370", VA = "0x180DAB970")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001796 token=0x6001796 RVA=0xDAB970"); }
    }

    [Token(Token = "0x1700052F")]
    public bool IsChangingWeapon
    {
        [Token(Token = "0x6001797")]
        [Address(RVA = "0xDABA70", Offset = "0xDAA470", VA = "0x180DABA70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001797 token=0x6001797 RVA=0xDABA70"); }
    }

    [Token(Token = "0x17000530")]
    public bool StateIsSuitableForHandInput
    {
        [Token(Token = "0x6001798")]
        [Address(RVA = "0xDABAC0", Offset = "0xDAA4C0", VA = "0x180DABAC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001798 token=0x6001798 RVA=0xDABAC0"); }
    }

    [Token(Token = "0x17000531")]
    public bool IsInInteractionStrictCheck
    {
        [Token(Token = "0x6001799")]
        [Address(RVA = "0xDABAF0", Offset = "0xDAA4F0", VA = "0x180DABAF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001799 token=0x6001799 RVA=0xDABAF0"); }
    }

    [Token(Token = "0x17000532")]
    public bool HandsControllerCanRemove
    {
        [Token(Token = "0x600179A")]
        [Address(RVA = "0xDABB50", Offset = "0xDAA550", VA = "0x180DABB50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600179A token=0x600179A RVA=0xDABB50"); }
    }

    [Token(Token = "0x1400003E")]
    public event Action<IFirearmHandsController> WeaponHandsChangedEvent
    {
        [Token(Token = "0x6001760")]
        [Address(RVA = "0xDA7C40", Offset = "0xDA6640", VA = "0x180DA7C40")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001760 token=0x6001760 RVA=0xDA7C40"); }
        [Token(Token = "0x6001761")]
        [Address(RVA = "0xDA7D50", Offset = "0xDA6750", VA = "0x180DA7D50")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001761 token=0x6001761 RVA=0xDA7D50"); }
    }

    [Token(Token = "0x600177C")]
    [Address(RVA = "0xDA81F0", Offset = "0xDA6BF0", VA = "0x180DA81F0")]
    private void CacheActiveEquipmentSlot(EquipmentSlot slot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600177C token=0x600177C RVA=0xDA81F0");
    }

    [Token(Token = "0x6001783")]
    [Address(RVA = "0xDA8340", Offset = "0xDA6D40", VA = "0x180DA8340")]
    public BotWeaponManager(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001783 token=0x6001783 RVA=0xDA8340");
    }

    [Token(Token = "0x6001784")]
    [Address(RVA = "0xDA8EE0", Offset = "0xDA78E0", VA = "0x180DA8EE0", Slot = "4")]
    public virtual void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001784 token=0x6001784 RVA=0xDA8EE0");
    }

    [Token(Token = "0x6001785")]
    [Address(RVA = "0xDA9130", Offset = "0xDA7B30", VA = "0x180DA9130")]
    private void OnBulletNear(BotOwner arg1, IPlayer source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001785 token=0x6001785 RVA=0xDA9130");
    }

    [Token(Token = "0x6001786")]
    [Address(RVA = "0xDA91B0", Offset = "0xDA7BB0", VA = "0x180DA91B0")]
    private void OnGetHit(DamageInfo arg1, EBodyPart arg2, float arg3)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001786 token=0x6001786 RVA=0xDA91B0");
    }

    [Token(Token = "0x6001787")]
    [Address(RVA = "0xDA9380", Offset = "0xDA7D80", VA = "0x180DA9380")]
    private void ChecnBlockAuto(Vector3 from)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001787 token=0x6001787 RVA=0xDA9380");
    }

    [Token(Token = "0x6001788")]
    [Address(RVA = "0xDA9530", Offset = "0xDA7F30", VA = "0x180DA9530")]
    public void PreActivate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001788 token=0x6001788 RVA=0xDA9530");
    }

    [Token(Token = "0x6001789")]
    [Address(RVA = "0xDA95B0", Offset = "0xDA7FB0", VA = "0x180DA95B0")]
    public void StationaryTaken(IFirearmHandsController fireArms, StationaryWeapon stationaryWeapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001789 token=0x6001789 RVA=0xDA95B0");
    }

    [Token(Token = "0x600178A")]
    [Address(RVA = "0xDA95C0", Offset = "0xDA7FC0", VA = "0x180DA95C0", Slot = "5")]
    public virtual void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600178A token=0x600178A RVA=0xDA95C0");
    }

    [Token(Token = "0x600178B")]
    [Address(RVA = "0xDA9660", Offset = "0xDA8060", VA = "0x180DA9660")]
    public void CheckCurMainWeapon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600178B token=0x600178B RVA=0xDA9660");
    }

    [Token(Token = "0x600178C")]
    [Address(RVA = "0xDA9980", Offset = "0xDA8380", VA = "0x180DA9980")]
    public void UpdateWeaponsList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600178C token=0x600178C RVA=0xDA9980");
    }

    [Token(Token = "0x600178D")]
    [Address(RVA = "0xDA99B0", Offset = "0xDA83B0", VA = "0x180DA99B0")]
    public void CheckWeaponReady()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600178D token=0x600178D RVA=0xDA99B0");
    }

    [Token(Token = "0x600178E")]
    [Address(RVA = "0xDA9A50", Offset = "0xDA8450", VA = "0x180DA9A50")]
    public bool InIdleState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600178E token=0x600178E RVA=0xDA9A50");
    }

    [Token(Token = "0x600178F")]
    [Address(RVA = "0xDA9BA0", Offset = "0xDA85A0", VA = "0x180DA9BA0")]
    public void UpdateHandsController(IHandsController handsController, out bool allFine)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600178F token=0x600178F RVA=0xDA9BA0");
    }

    [Token(Token = "0x6001790")]
    [Address(RVA = "0xDA9F80", Offset = "0xDA8980", VA = "0x180DA9F80")]
    private void UpdateFirearmsController(IFirearmHandsController firearmHandsController, [CanBeNull] StationaryWeapon stationaryWeapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001790 token=0x6001790 RVA=0xDA9F80");
    }

    [Token(Token = "0x6001791")]
    [Address(RVA = "0xDAABD0", Offset = "0xDA95D0", VA = "0x180DAABD0")]
    private bool ChangeToMode(Weapon.EFireMode obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001791 token=0x6001791 RVA=0xDAABD0");
    }

    [Token(Token = "0x6001792")]
    [Address(RVA = "0xDAAC30", Offset = "0xDA9630", VA = "0x180DAAC30")]
    private void CheckAutomaticFire()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001792 token=0x6001792 RVA=0xDAAC30");
    }

    [Token(Token = "0x6001793")]
    [Address(RVA = "0xDAAC90", Offset = "0xDA9690", VA = "0x180DAAC90")]
    private void CheckOnAutomaticFire(Weapon weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001793 token=0x6001793 RVA=0xDAAC90");
    }

    [Token(Token = "0x6001794")]
    [Address(RVA = "0xDAB060", Offset = "0xDA9A60", VA = "0x180DAB060")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001794 token=0x6001794 RVA=0xDAB060");
    }

    [Token(Token = "0x6001795")]
    [Address(RVA = "0xDAB8A0", Offset = "0xDAA2A0", VA = "0x180DAB8A0")]
    public void TryReloadWeaponOrUnderbarrelLauncher()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001795 token=0x6001795 RVA=0xDAB8A0");
    }

    [Token(Token = "0x600179B")]
    [Address(RVA = "0xDABBB0", Offset = "0xDAA5B0", VA = "0x180DABBB0")]
    public string GetCurrentHandsControllerState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600179B token=0x600179B RVA=0xDABBB0");
    }

    [Token(Token = "0x600179C")]
    [Address(RVA = "0xDABEC0", Offset = "0xDAA8C0", VA = "0x180DABEC0")]
    public bool CanChangeHands()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600179C token=0x600179C RVA=0xDABEC0");
    }

    [Token(Token = "0x600179D")]
    [Address(RVA = "0xDAC060", Offset = "0xDAAA60", VA = "0x180DAC060")]
    public string GetCurrentHandsItemTemplateId()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600179D token=0x600179D RVA=0xDAC060");
    }
}
