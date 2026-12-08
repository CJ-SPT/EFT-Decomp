// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using EFT;
using EFT.InventoryLogic;
using Il2CppDummyDll;

[Token(Token = "0x20008E3")]
[Obfuscation(Exclude = true)]
public class FirearmsAnimator : ObjectInHandsAnimator
{
    [Token(Token = "0x20008E4")]
    public enum EGrenadeFire
    {
        [Token(Token = "0x400342B")]
        Idle,

        [Token(Token = "0x400342C")]
        Hold,

        [Token(Token = "0x400342D")]
        Throw,
    }

    [Token(Token = "0x4003407")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private Action<bool> m_SetPatronInWeaponVisibleEvent;

    [Token(Token = "0x4003408")]
    public const int UTILITY_LAYER_INDEX = 2;

    [Token(Token = "0x4003409")]
    public const string JAM_STATE_NAME = "JAM";

    [Token(Token = "0x400340A")]
    public const string FIRE_STATE_NAME = "FIRE";

    [Token(Token = "0x400340B")]
    public const string SEMIFIRE_STATE_NAME = "SA FIRE";

    [Token(Token = "0x400340C")]
    public const string DOUBLE_ACTION_FIRE_STATE_NAME = "DOUBLE_ACTION_FIRE";

    [Token(Token = "0x400340D")]
    public const string MISFIRE_STATE_NAME = "MISFIRE";

    [Token(Token = "0x400340E")]
    public const string SOFT_SLIDE_STATE_NAME = "SOFT_SLIDE";

    [Token(Token = "0x400340F")]
    public const string HARD_SLIDE_STATE_NAME = "HARD_SLIDE";

    [Token(Token = "0x4003410")]
    public const string FEED_STATE_NAME = "FEED";

    [Token(Token = "0x4003411")]
    public const string IDLE_STATE_NAME = "IDLE";

    [Token(Token = "0x4003412")]
    public const string IDLE_PLANT_STATE_NAME = "IDLE PLANT";

    [Token(Token = "0x4003413")]
    public const string IDLE_UNDERBARREL_NAME = "IDLE WEAPON";

    [Token(Token = "0x4003414")]
    public const string SPAWN_STATE_NAME = "SPAWN";

    [Token(Token = "0x4003415")]
    public const string PATROL_STATE_NAME = "PATROL";

    [Token(Token = "0x4003416")]
    public const string DRY_FIRE_STATE_NAME = "DRY FIRE";

    [Token(Token = "0x4003417")]
    public const string DRY_FIRE_DISARMED_STATE_NAME = "Hands.DRY FIRE DISARMED";

    [Token(Token = "0x4003418")]
    public const string OPEN_INVENTORY_STATE_NAME = "OPEN INVENTORY";

    [Token(Token = "0x4003419")]
    public const string IN_INVENTORY_STATE_NAME = "IN INVENTORY";

    [Token(Token = "0x400341A")]
    public const int HANDS_LAYER_INDEX = 0;

    [Token(Token = "0x400341B")]
    public const string HANDS_LAYER_NAME = "Hands";

    [Token(Token = "0x400341C")]
    public const string BOLT_CATCH_LAYER_NAME = "Catch";

    [Token(Token = "0x400341D")]
    public const string HAMMER_LAYER_NAME = "Hammer";

    [Token(Token = "0x400341E")]
    public const string ADDITIONAL_HANDS_LAYER_NAME = "Additional_Hands";

    [Token(Token = "0x400341F")]
    public const string STOCK_LAYER = "Stock";

    [Token(Token = "0x4003420")]
    public const string MALFUNCTION_LAYER = "Malfunction";

    [Token(Token = "0x4003421")]
    [FieldOffset(Offset = "0x40")]
    public int ADDITIONAL_HANDS_LAYER_INDEX;

    [Token(Token = "0x4003422")]
    [FieldOffset(Offset = "0x44")]
    public int BOLT_CATCH_LAYER_INDEX;

    [Token(Token = "0x4003423")]
    [FieldOffset(Offset = "0x48")]
    public int HAMMER_LAYER_INDEX;

    [Token(Token = "0x4003424")]
    [FieldOffset(Offset = "0x4C")]
    public int STOCK_LAYER_INDEX;

    [Token(Token = "0x4003425")]
    [FieldOffset(Offset = "0x50")]
    public int MALFUNCTION_LAYER_INDEX;

    [Token(Token = "0x4003426")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private string FullFireStateName__BackingField;

    [Token(Token = "0x4003427")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private string FullSemiFireStateName__BackingField;

    [Token(Token = "0x4003428")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private string FullDoubleActionFireStateName__BackingField;

    [Token(Token = "0x4003429")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private string FullIdleStateName__BackingField;

    [Token(Token = "0x17000A0E")]
    public string FullFireStateName
    {
        [Token(Token = "0x6003FE6")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06003FE6 nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FullFireStateName__BackingField;
        }
        [Token(Token = "0x6003FE7")]
        [Address(RVA = "0x722760", Offset = "0x721160", VA = "0x180722760")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003FE7 token=0x6003FE7 RVA=0x722760"); }
    }

    [Token(Token = "0x17000A0F")]
    public string FullSemiFireStateName
    {
        [Token(Token = "0x6003FE8")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06003FE8 nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FullSemiFireStateName__BackingField;
        }
        [Token(Token = "0x6003FE9")]
        [Address(RVA = "0x7227D0", Offset = "0x7211D0", VA = "0x1807227D0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003FE9 token=0x6003FE9 RVA=0x7227D0"); }
    }

    [Token(Token = "0x17000A10")]
    public string FullDoubleActionFireStateName
    {
        [Token(Token = "0x6003FEA")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06003FEA nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FullDoubleActionFireStateName__BackingField;
        }
        [Token(Token = "0x6003FEB")]
        [Address(RVA = "0x722840", Offset = "0x721240", VA = "0x180722840")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003FEB token=0x6003FEB RVA=0x722840"); }
    }

    [Token(Token = "0x17000A11")]
    public string FullIdleStateName
    {
        [Token(Token = "0x6003FEC")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06003FEC nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FullIdleStateName__BackingField;
        }
        [Token(Token = "0x6003FED")]
        [Address(RVA = "0x7228A0", Offset = "0x7212A0", VA = "0x1807228A0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003FED token=0x6003FED RVA=0x7228A0"); }
    }

    [Token(Token = "0x140000AF")]
    public event Action<bool> SetPatronInWeaponVisibleEvent
    {
        [Token(Token = "0x6003FE2")]
        [Address(RVA = "0x1D2F0F0", Offset = "0x1D2DAF0", VA = "0x181D2F0F0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003FE2 token=0x6003FE2 RVA=0x1D2F0F0"); }
        [Token(Token = "0x6003FE3")]
        [Address(RVA = "0x1D2F200", Offset = "0x1D2DC00", VA = "0x181D2F200")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003FE3 token=0x6003FE3 RVA=0x1D2F200"); }
    }

    [Token(Token = "0x6003FE4")]
    [Address(RVA = "0x1D2F310", Offset = "0x1D2DD10", VA = "0x181D2F310")]
    public void SetHammerArmed(bool isTriggerArmed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003FE4 token=0x6003FE4 RVA=0x1D2F310");
    }

    [Token(Token = "0x6003FE5")]
    [Address(RVA = "0x1D2F470", Offset = "0x1D2DE70", VA = "0x181D2F470")]
    public void SetPatronInWeaponVisible(bool visible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003FE5 token=0x6003FE5 RVA=0x1D2F470");
    }

    [Token(Token = "0x6003FEE")]
    [Address(RVA = "0x1D2F490", Offset = "0x1D2DE90", VA = "0x181D2F490", Slot = "5")]
    public override void SetAnimatorGetter(Func<IAnimator> getter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003FEE token=0x6003FEE RVA=0x1D2F490");
    }

    [Token(Token = "0x6003FEF")]
    [Address(RVA = "0x1D2F940", Offset = "0x1D2E340", VA = "0x181D2F940")]
    internal void Reload(int currentMagType, int nextMagType, bool isFast)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003FEF token=0x6003FEF RVA=0x1D2F940");
    }

    [Token(Token = "0x6003FF0")]
    [Address(RVA = "0x1D2F9B0", Offset = "0x1D2E3B0", VA = "0x181D2F9B0")]
    public bool IsIdling()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003FF0 token=0x6003FF0 RVA=0x1D2F9B0");
    }

    [Token(Token = "0x6003FF1")]
    [Address(RVA = "0x1D2FA70", Offset = "0x1D2E470", VA = "0x181D2FA70")]
    public bool IsHandsProcessing()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003FF1 token=0x6003FF1 RVA=0x1D2FA70");
    }

    [Token(Token = "0x6003FF2")]
    [Address(RVA = "0x1D2FB50", Offset = "0x1D2E550", VA = "0x181D2FB50")]
    internal void SetSpeedParameters(float reload = 1f, float draw = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003FF2 token=0x6003FF2 RVA=0x1D2FB50");
    }

    [Token(Token = "0x6003FF3")]
    [Address(RVA = "0x1D2FD00", Offset = "0x1D2E700", VA = "0x181D2FD00")]
    internal void SetMalfRepairSpeed(float fix = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003FF3 token=0x6003FF3 RVA=0x1D2FD00");
    }

    [Token(Token = "0x6003FF4")]
    [Address(RVA = "0x1D2FE00", Offset = "0x1D2E800", VA = "0x181D2FE00")]
    internal void Idle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003FF4 token=0x6003FF4 RVA=0x1D2FE00");
    }

    [Token(Token = "0x6003FF5")]
    [Address(RVA = "0x1D2FEE0", Offset = "0x1D2E8E0", VA = "0x181D2FEE0")]
    public void SetIsExternalMag(bool isExternalMag)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003FF5 token=0x6003FF5 RVA=0x1D2FEE0");
    }

    [Token(Token = "0x6003FF6")]
    [Address(RVA = "0x1D30050", Offset = "0x1D2EA50", VA = "0x181D30050")]
    internal void SetMagFull(bool b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003FF6 token=0x6003FF6 RVA=0x1D30050");
    }

    [Token(Token = "0x6003FF7")]
    [Address(RVA = "0x1D30140", Offset = "0x1D2EB40", VA = "0x181D30140")]
    public void SetFire(bool fire)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003FF7 token=0x6003FF7 RVA=0x1D30140");
    }

    [Token(Token = "0x6003FF8")]
    [Address(RVA = "0x1D30240", Offset = "0x1D2EC40", VA = "0x181D30240")]
    public void SetSprint(bool sprint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003FF8 token=0x6003FF8 RVA=0x1D30240");
    }

    [Token(Token = "0x6003FF9")]
    [Address(RVA = "0x1D30330", Offset = "0x1D2ED30", VA = "0x181D30330")]
    public void SetGrenadeFire(EGrenadeFire fire)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003FF9 token=0x6003FF9 RVA=0x1D30330");
    }

    [Token(Token = "0x6003FFA")]
    [Address(RVA = "0x1D30430", Offset = "0x1D2EE30", VA = "0x181D30430")]
    public void SetAlternativeFire(bool fire)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003FFA token=0x6003FFA RVA=0x1D30430");
    }

    [Token(Token = "0x6003FFB")]
    [Address(RVA = "0x1D30530", Offset = "0x1D2EF30", VA = "0x181D30530")]
    public void SetGrenadeAltFire(EGrenadeFire fire)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003FFB token=0x6003FFB RVA=0x1D30530");
    }

    [Token(Token = "0x6003FFC")]
    [Address(RVA = "0x1D30630", Offset = "0x1D2F030", VA = "0x181D30630")]
    public void SetMagInWeapon(bool ok)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003FFC token=0x6003FFC RVA=0x1D30630");
    }

    [Token(Token = "0x6003FFD")]
    [Address(RVA = "0x1D307E0", Offset = "0x1D2F1E0", VA = "0x181D307E0")]
    public void SetMagOutWeapon(bool ok)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003FFD token=0x6003FFD RVA=0x1D307E0");
    }

    [Token(Token = "0x6003FFE")]
    [Address(RVA = "0x1D308D0", Offset = "0x1D2F2D0", VA = "0x181D308D0")]
    public void SetBoltActionReload(bool boltActionReload)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003FFE token=0x6003FFE RVA=0x1D308D0");
    }

    [Token(Token = "0x6003FFF")]
    [Address(RVA = "0x1D30A40", Offset = "0x1D2F440", VA = "0x181D30A40")]
    public void SetBoltCatch(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003FFF token=0x6003FFF RVA=0x1D30A40");
    }

    [Token(Token = "0x6004000")]
    [Address(RVA = "0x1D30D60", Offset = "0x1D2F760", VA = "0x181D30D60")]
    public bool GetBoltCatch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004000 token=0x6004000 RVA=0x1D30D60");
    }

    [Token(Token = "0x6004001")]
    [Address(RVA = "0x1D30EC0", Offset = "0x1D2F8C0", VA = "0x181D30EC0")]
    public void SetCanReload(bool canReload)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004001 token=0x6004001 RVA=0x1D30EC0");
    }

    [Token(Token = "0x6004002")]
    [Address(RVA = "0x1D30FB0", Offset = "0x1D2F9B0", VA = "0x181D30FB0")]
    public void SetAimAngle(float playerPitch)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004002 token=0x6004002 RVA=0x1D30FB0");
    }

    [Token(Token = "0x6004003")]
    [Address(RVA = "0x1D31120", Offset = "0x1D2FB20", VA = "0x181D31120")]
    public void SetAiming(bool isAiming)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004003 token=0x6004003 RVA=0x1D31120");
    }

    [Token(Token = "0x6004004")]
    [Address(RVA = "0x1D31230", Offset = "0x1D2FC30", VA = "0x181D31230")]
    public void SetAimingFloat(float aiming)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004004 token=0x6004004 RVA=0x1D31230");
    }

    [Token(Token = "0x6004005")]
    [Address(RVA = "0x1D31330", Offset = "0x1D2FD30", VA = "0x181D31330")]
    public void SetAimingIn(bool aimingIn)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004005 token=0x6004005 RVA=0x1D31330");
    }

    [Token(Token = "0x6004006")]
    [Address(RVA = "0x1D314B0", Offset = "0x1D2FEB0", VA = "0x181D314B0")]
    public void SetAimingOut(bool aimingOut)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004006 token=0x6004006 RVA=0x1D314B0");
    }

    [Token(Token = "0x6004007")]
    [Address(RVA = "0x1D31630", Offset = "0x1D30030", VA = "0x181D31630")]
    public void SetPrevAimingFloat(bool isAiming)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004007 token=0x6004007 RVA=0x1D31630");
    }

    [Token(Token = "0x6004008")]
    [Address(RVA = "0x1D31740", Offset = "0x1D30140", VA = "0x181D31740")]
    public void Malfunction(int val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004008 token=0x6004008 RVA=0x1D31740");
    }

    [Token(Token = "0x6004009")]
    [Address(RVA = "0x1D31880", Offset = "0x1D30280", VA = "0x181D31880")]
    public void MalfunctionRepair(bool val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004009 token=0x6004009 RVA=0x1D31880");
    }

    [Token(Token = "0x600400A")]
    [Address(RVA = "0x1D31970", Offset = "0x1D30370", VA = "0x181D31970")]
    public void MisfireSlideUnknown(bool val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600400A token=0x600400A RVA=0x1D31970");
    }

    [Token(Token = "0x600400B")]
    [Address(RVA = "0x1D31A60", Offset = "0x1D30460", VA = "0x181D31A60")]
    public void Rechamber(bool val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600400B token=0x600400B RVA=0x1D31A60");
    }

    [Token(Token = "0x600400C")]
    [Address(RVA = "0x1D31B50", Offset = "0x1D30550", VA = "0x181D31B50")]
    public void SetAmmoOnMag(int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600400C token=0x600400C RVA=0x1D31B50");
    }

    [Token(Token = "0x600400D")]
    [Address(RVA = "0x1D31C50", Offset = "0x1D30650", VA = "0x181D31C50")]
    public void SetMasteringReloadAborted(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600400D token=0x600400D RVA=0x1D31C50");
    }

    [Token(Token = "0x600400E")]
    [Address(RVA = "0x1D31D40", Offset = "0x1D30740", VA = "0x181D31D40")]
    public void SetAmmoCountForRemove(int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600400E token=0x600400E RVA=0x1D31D40");
    }

    [Token(Token = "0x600400F")]
    [Address(RVA = "0x1D31E40", Offset = "0x1D30840", VA = "0x181D31E40")]
    public void SetCamoraIndex(int camoraIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600400F token=0x600400F RVA=0x1D31E40");
    }

    [Token(Token = "0x6004010")]
    [Address(RVA = "0x1D31F40", Offset = "0x1D30940", VA = "0x181D31F40")]
    public void SetCamoraFireIndex(int camoraFireIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004010 token=0x6004010 RVA=0x1D31F40");
    }

    [Token(Token = "0x6004011")]
    [Address(RVA = "0x1D32040", Offset = "0x1D30A40", VA = "0x181D32040")]
    public void SetDoubleAction(float doubleAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004011 token=0x6004011 RVA=0x1D32040");
    }

    [Token(Token = "0x6004012")]
    [Address(RVA = "0x1D32140", Offset = "0x1D30B40", VA = "0x181D32140")]
    public void SetCamoraIndexForLoadAmmo(int camoraIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004012 token=0x6004012 RVA=0x1D32140");
    }

    [Token(Token = "0x6004013")]
    [Address(RVA = "0x1D32240", Offset = "0x1D30C40", VA = "0x181D32240")]
    public void SetCamoraIndexWithShellForRemove(int camoraIdnex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004013 token=0x6004013 RVA=0x1D32240");
    }

    [Token(Token = "0x6004014")]
    [Address(RVA = "0x1D32340", Offset = "0x1D30D40", VA = "0x181D32340")]
    public void SetCamoraIndexForUnloadAmmo(int camoraIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004014 token=0x6004014 RVA=0x1D32340");
    }

    [Token(Token = "0x6004015")]
    [Address(RVA = "0x1D32440", Offset = "0x1D30E40", VA = "0x181D32440")]
    public void SetAmmoInChamber(float count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004015 token=0x6004015 RVA=0x1D32440");
    }

    [Token(Token = "0x6004016")]
    [Address(RVA = "0x1D32540", Offset = "0x1D30F40", VA = "0x181D32540")]
    public void SetShellsInWeapon(int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004016 token=0x6004016 RVA=0x1D32540");
    }

    [Token(Token = "0x6004017")]
    [Address(RVA = "0x1D32640", Offset = "0x1D31040", VA = "0x181D32640")]
    public void SetUnderbarrelSightingRange(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004017 token=0x6004017 RVA=0x1D32640");
    }

    [Token(Token = "0x6004018")]
    [Address(RVA = "0x1D32740", Offset = "0x1D31140", VA = "0x181D32740")]
    public int GetSightingRange()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004018 token=0x6004018 RVA=0x1D32740");
    }

    [Token(Token = "0x6004019")]
    [Address(RVA = "0x1D32820", Offset = "0x1D31220", VA = "0x181D32820")]
    public void SetFireMode(Weapon.EFireMode fireMode, bool skipAnimation = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004019 token=0x6004019 RVA=0x1D32820");
    }

    [Token(Token = "0x600401A")]
    [Address(RVA = "0x1D329F0", Offset = "0x1D313F0", VA = "0x181D329F0")]
    public void TriggerFiremodeCheck()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600401A token=0x600401A RVA=0x1D329F0");
    }

    [Token(Token = "0x600401B")]
    [Address(RVA = "0x1D32AD0", Offset = "0x1D314D0", VA = "0x181D32AD0")]
    public void SetMagTypeCurrent(int magType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600401B token=0x600401B RVA=0x1D32AD0");
    }

    [Token(Token = "0x600401C")]
    [Address(RVA = "0x1D32BD0", Offset = "0x1D315D0", VA = "0x181D32BD0")]
    public void SetUniqueAnimationModId(int id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600401C token=0x600401C RVA=0x1D32BD0");
    }

    [Token(Token = "0x600401D")]
    [Address(RVA = "0x1D32D00", Offset = "0x1D31700", VA = "0x181D32D00")]
    public void SetMagTypeNew(int magType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600401D token=0x600401D RVA=0x1D32D00");
    }

    [Token(Token = "0x600401E")]
    [Address(RVA = "0x1D32E00", Offset = "0x1D31800", VA = "0x181D32E00")]
    public void SetWeaponLevel(float weaponLevel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600401E token=0x600401E RVA=0x1D32E00");
    }

    [Token(Token = "0x600401F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void SetPickup(bool p)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600401F token=0x600401F RVA=0x6C2000");
    }

    [Token(Token = "0x6004020")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void SetInteract(bool p, int actionIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004020 token=0x6004020 RVA=0x6C2000");
    }

    [Token(Token = "0x6004021")]
    [Address(RVA = "0x1D32F00", Offset = "0x1D31900", VA = "0x181D32F00")]
    internal void WatchClock(EPlayerSide playerSide)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004021 token=0x6004021 RVA=0x1D32F00");
    }

    [Token(Token = "0x6004022")]
    [Address(RVA = "0x1D33050", Offset = "0x1D31A50", VA = "0x181D33050")]
    public void Fold(bool folded)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004022 token=0x6004022 RVA=0x1D33050");
    }

    [Token(Token = "0x6004023")]
    [Address(RVA = "0x1D331B0", Offset = "0x1D31BB0", VA = "0x181D331B0")]
    public void SetAmmoCompatible(bool compatible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004023 token=0x6004023 RVA=0x1D331B0");
    }

    [Token(Token = "0x6004024")]
    [Address(RVA = "0x1D33320", Offset = "0x1D31D20", VA = "0x181D33320")]
    public void SetAnimationVariant(int animationVariant)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004024 token=0x6004024 RVA=0x1D33320");
    }

    [Token(Token = "0x6004025")]
    [Address(RVA = "0x1D33490", Offset = "0x1D31E90", VA = "0x181D33490")]
    public void SetNextLimb(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004025 token=0x6004025 RVA=0x1D33490");
    }

    [Token(Token = "0x6004026")]
    [Address(RVA = "0x1D33600", Offset = "0x1D32000", VA = "0x181D33600")]
    public bool HasNextLimb()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004026 token=0x6004026 RVA=0x1D33600");
    }

    [Token(Token = "0x6004027")]
    [Address(RVA = "0x1D336B0", Offset = "0x1D320B0", VA = "0x181D336B0")]
    public void SetUseTimeMultiplier(float speed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004027 token=0x6004027 RVA=0x1D336B0");
    }

    [Token(Token = "0x6004028")]
    [Address(RVA = "0x1D33820", Offset = "0x1D32220", VA = "0x181D33820")]
    public void SetLooting(bool b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004028 token=0x6004028 RVA=0x1D33820");
    }

    [Token(Token = "0x6004029")]
    [Address(RVA = "0x1D33920", Offset = "0x1D32320", VA = "0x181D33920")]
    public void ReloadFast(bool b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004029 token=0x6004029 RVA=0x1D33920");
    }

    [Token(Token = "0x600402A")]
    [Address(RVA = "0x1D33A10", Offset = "0x1D32410", VA = "0x181D33A10")]
    public void RollToZeroCamora(bool roll)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600402A token=0x600402A RVA=0x1D33A10");
    }

    [Token(Token = "0x600402B")]
    [Address(RVA = "0x1D33B10", Offset = "0x1D32510", VA = "0x181D33B10")]
    public void SetRollCylinder(bool roll)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600402B token=0x600402B RVA=0x1D33B10");
    }

    [Token(Token = "0x600402C")]
    [Address(RVA = "0x1D33C10", Offset = "0x1D32610", VA = "0x181D33C10")]
    public void LoadOneTrigger(bool loadOne)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600402C token=0x600402C RVA=0x1D33C10");
    }

    [Token(Token = "0x600402D")]
    [Address(RVA = "0x1D33D10", Offset = "0x1D32710", VA = "0x181D33D10")]
    public void HammerArmed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600402D token=0x600402D RVA=0x1D33D10");
    }

    [Token(Token = "0x600402E")]
    [Address(RVA = "0x1D33E00", Offset = "0x1D32800", VA = "0x181D33E00")]
    public void SetChamberIndexForLoadUnloadAmmo(float chamberIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600402E token=0x600402E RVA=0x1D33E00");
    }

    [Token(Token = "0x600402F")]
    [Address(RVA = "0x1D33F00", Offset = "0x1D32900", VA = "0x181D33F00")]
    public void SetChamberIndexWithShell(float chamberIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600402F token=0x600402F RVA=0x1D33F00");
    }

    [Token(Token = "0x6004030")]
    [Address(RVA = "0x1D34000", Offset = "0x1D32A00", VA = "0x181D34000")]
    public void Reload(bool b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004030 token=0x6004030 RVA=0x1D34000");
    }

    [Token(Token = "0x6004031")]
    [Address(RVA = "0x1D340F0", Offset = "0x1D32AF0", VA = "0x181D340F0")]
    public void ResetReload()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004031 token=0x6004031 RVA=0x1D340F0");
    }

    [Token(Token = "0x6004032")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void SetButterFingers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004032 token=0x6004032 RVA=0x6C2000");
    }

    [Token(Token = "0x6004033")]
    [Address(RVA = "0x1D341E0", Offset = "0x1D32BE0", VA = "0x181D341E0")]
    public void TriggerFold()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004033 token=0x6004033 RVA=0x1D341E0");
    }

    [Token(Token = "0x6004034")]
    [Address(RVA = "0x1D342C0", Offset = "0x1D32CC0", VA = "0x181D342C0")]
    public void LookTrigger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004034 token=0x6004034 RVA=0x1D342C0");
    }

    [Token(Token = "0x6004035")]
    [Address(RVA = "0x1D343A0", Offset = "0x1D32DA0", VA = "0x181D343A0")]
    public void InsertMagInInventoryMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004035 token=0x6004035 RVA=0x1D343A0");
    }

    [Token(Token = "0x6004036")]
    [Address(RVA = "0x1D34480", Offset = "0x1D32E80", VA = "0x181D34480")]
    public void ResetInsertMagInInventoryMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004036 token=0x6004036 RVA=0x1D34480");
    }

    [Token(Token = "0x6004037")]
    [Address(RVA = "0x1D34560", Offset = "0x1D32F60", VA = "0x181D34560")]
    public void ResetGestureTrigger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004037 token=0x6004037 RVA=0x1D34560");
    }

    [Token(Token = "0x6004038")]
    [Address(RVA = "0x1D34640", Offset = "0x1D33040", VA = "0x181D34640")]
    public void ResetHandReadyTrigger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004038 token=0x6004038 RVA=0x1D34640");
    }

    [Token(Token = "0x6004039")]
    [Address(RVA = "0x1D34720", Offset = "0x1D33120", VA = "0x181D34720")]
    public void PullOutMagInInventoryMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004039 token=0x6004039 RVA=0x1D34720");
    }

    [Token(Token = "0x600403A")]
    [Address(RVA = "0x1D34800", Offset = "0x1D33200", VA = "0x181D34800")]
    public void SetupMod(bool modSet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600403A token=0x600403A RVA=0x1D34800");
    }

    [Token(Token = "0x600403B")]
    [Address(RVA = "0x1D348F0", Offset = "0x1D332F0", VA = "0x181D348F0")]
    public void CheckAmmo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600403B token=0x600403B RVA=0x1D348F0");
    }

    [Token(Token = "0x600403C")]
    [Address(RVA = "0x1D349D0", Offset = "0x1D333D0", VA = "0x181D349D0")]
    public void CheckChamber()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600403C token=0x600403C RVA=0x1D349D0");
    }

    [Token(Token = "0x600403D")]
    [Address(RVA = "0x1D34AB0", Offset = "0x1D334B0", VA = "0x181D34AB0")]
    public void ResetCheckChamberTrigger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600403D token=0x600403D RVA=0x1D34AB0");
    }

    [Token(Token = "0x600403E")]
    [Address(RVA = "0x1D34B90", Offset = "0x1D33590", VA = "0x181D34B90")]
    public void SetLauncher(bool isLauncherEnabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600403E token=0x600403E RVA=0x1D34B90");
    }

    [Token(Token = "0x600403F")]
    [Address(RVA = "0x1D34D70", Offset = "0x1D33770", VA = "0x181D34D70")]
    public void SetLauncherId(int launcherId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600403F token=0x600403F RVA=0x1D34D70");
    }

    [Token(Token = "0x6004040")]
    [Address(RVA = "0x1D34E70", Offset = "0x1D33870", VA = "0x181D34E70")]
    public void Discharge(bool discharge)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004040 token=0x6004040 RVA=0x1D34E70");
    }

    [Token(Token = "0x6004041")]
    [Address(RVA = "0x1D34F60", Offset = "0x1D33960", VA = "0x181D34F60")]
    public void ModToggleTrigger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004041 token=0x6004041 RVA=0x1D34F60");
    }

    [Token(Token = "0x6004042")]
    [Address(RVA = "0x1D35040", Offset = "0x1D33A40", VA = "0x181D35040")]
    public void SetBipod(bool open)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004042 token=0x6004042 RVA=0x1D35040");
    }

    [Token(Token = "0x6004043")]
    [Address(RVA = "0x1D35130", Offset = "0x1D33B30", VA = "0x181D35130")]
    public void SetMounted(bool mounted)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004043 token=0x6004043 RVA=0x1D35130");
    }

    [Token(Token = "0x6004044")]
    [Address(RVA = "0x1D35220", Offset = "0x1D33C20", VA = "0x181D35220")]
    public FirearmsAnimator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004044 token=0x6004044 RVA=0x1D35220");
    }
}
