// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.Animations;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Serialization;

namespace EFT.Interactive;

[Token(Token = "0x200359A")]
public class StationaryWeapon : InteractableObject, IStaticLoot, IMapEditable
{
    [Token(Token = "0x200359B")]
    public enum EStationaryAnimationType
    {
        [Token(Token = "0x4011291")]
        UtesSit,

        [Token(Token = "0x4011292")]
        UtesStand,

        [Token(Token = "0x4011293")]
        AGS_17,
    }

    [Token(Token = "0x200359C")]
    [CompilerGenerated]
    private sealed class _003CResetCoroutine_003Ed__81 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4011294")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4011295")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4011296")]
        [FieldOffset(Offset = "0x20")]
        public StationaryWeapon _003C_003E4__this;

        [Token(Token = "0x4011297")]
        [FieldOffset(Offset = "0x28")]
        private float _003Ct_003E5__2;

        [Token(Token = "0x4011298")]
        [FieldOffset(Offset = "0x2C")]
        private Vector3 _003CdropPosition_003E5__3;

        [Token(Token = "0x4011299")]
        [FieldOffset(Offset = "0x38")]
        private Quaternion _003CdropRotation_003E5__4;

        [Token(Token = "0x170035C2")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x601490E")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601490E token=0x601490E RVA=0x765DD0"); }
        }

        [Token(Token = "0x170035C3")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6014910")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014910 token=0x6014910 RVA=0x765DD0"); }
        }

        [Token(Token = "0x601490B")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CResetCoroutine_003Ed__81(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601490B token=0x601490B RVA=0x6C2010");
        }

        [Token(Token = "0x601490C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601490C token=0x601490C RVA=0x6C2000");
        }

        [Token(Token = "0x601490D")]
        [Address(RVA = "0x13A5850", Offset = "0x13A4250", VA = "0x1813A5850", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601490D token=0x601490D RVA=0x13A5850");
        }

        [Token(Token = "0x601490F")]
        [Address(RVA = "0x13A5D10", Offset = "0x13A4710", VA = "0x1813A5D10", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601490F token=0x601490F RVA=0x13A5D10");
        }
    }

    [Token(Token = "0x401126E")]
    private const int BREAK_CHAIN_AMOUNT = 20;

    [Token(Token = "0x401126F")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private string _id;

    [Token(Token = "0x4011270")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private GameObject[] _gameObjectsWithRenderers;

    [Token(Token = "0x4011271")]
    [FieldOffset(Offset = "0x68")]
    [FormerlySerializedAs("BeltPivotChamber")]
    [SerializeField]
    private Transform _beltPivotChamber;

    [Token(Token = "0x4011272")]
    [FieldOffset(Offset = "0x70")]
    [FormerlySerializedAs("BetlPivotMagazine")]
    [SerializeField]
    private Transform _beltPivotMagazine;

    [Token(Token = "0x4011273")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Transform _beltEmptyPivotChamber;

    [Token(Token = "0x4011274")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Vector2 _initialOrientation;

    [Token(Token = "0x4011275")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Vector2 _pitchLimit;

    [Token(Token = "0x4011276")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Vector2 _yawLimit;

    [Token(Token = "0x4011277")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private MagVisualController _magController;

    [Token(Token = "0x4011278")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private Transform _debugViews;

    [Token(Token = "0x4011279")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private Transform _collidersToCut;

    [Token(Token = "0x401127A")]
    [FieldOffset(Offset = "0xB0")]
    public string Template;

    [Token(Token = "0x401127B")]
    [FieldOffset(Offset = "0xB8")]
    public EStationaryAnimationType Animation;

    [Token(Token = "0x401127C")]
    [FieldOffset(Offset = "0xC0")]
    public Transform OperatorTransform;

    [Token(Token = "0x401127D")]
    [FieldOffset(Offset = "0xC8")]
    public Transform Hinge;

    [Token(Token = "0x401127E")]
    [FieldOffset(Offset = "0xD0")]
    public Transform TripodView;

    [Token(Token = "0x401127F")]
    [FieldOffset(Offset = "0xD8")]
    public Transform TripodAnchor;

    [Token(Token = "0x4011280")]
    [FieldOffset(Offset = "0xE0")]
    public Transform WeaponTransform;

    [Token(Token = "0x4011281")]
    [FieldOffset(Offset = "0xE8")]
    public float PitchToleranceUp;

    [Token(Token = "0x4011282")]
    [FieldOffset(Offset = "0xEC")]
    public float PitchToleranceDown;

    [Token(Token = "0x4011283")]
    [FieldOffset(Offset = "0xF0")]
    public float YawTolerance;

    [Token(Token = "0x4011284")]
    [FieldOffset(Offset = "0xF8")]
    public ItemController ItemController;

    [Token(Token = "0x4011285")]
    [FieldOffset(Offset = "0x100")]
    public WeaponMachinery Machinery;

    [Token(Token = "0x4011286")]
    [FieldOffset(Offset = "0x108")]
    public MgBelt Belt;

    [Token(Token = "0x4011287")]
    [FieldOffset(Offset = "0x110")]
    public MgBelt BeltEmpty;

    [Token(Token = "0x4011288")]
    [FieldOffset(Offset = "0x118")]
    private Coroutine _resetCoroutine;

    [Token(Token = "0x4011289")]
    [FieldOffset(Offset = "0x120")]
    private Transform _cachedTransform;

    [Token(Token = "0x401128A")]
    [FieldOffset(Offset = "0x128")]
    [SerializeField]
    private FollowerCullingObject _cullingObject;

    [Token(Token = "0x401128B")]
    [FieldOffset(Offset = "0x130")]
    private string _operatorId;

    [Token(Token = "0x401128C")]
    [FieldOffset(Offset = "0x138")]
    private Vector3 _initialWeaponPosition;

    [Token(Token = "0x401128D")]
    [FieldOffset(Offset = "0x144")]
    private Quaternion _initialWeaponRotation;

    [Token(Token = "0x401128E")]
    [FieldOffset(Offset = "0x154")]
    [CompilerGenerated]
    private int ObserverMagazineAmmoCount__BackingField;

    [Token(Token = "0x401128F")]
    [FieldOffset(Offset = "0x158")]
    [CompilerGenerated]
    private bool Locked__BackingField;

    [Token(Token = "0x170035B2")]
    public string OperatorId
    {
        [Token(Token = "0x60148DE")]
        [Address(RVA = "0x723290", Offset = "0x721C90", VA = "0x180723290")]
        get
        {
            // Reimplemented token=0x060148DE nativeRVA=0x723290.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._operatorId;
        }
    }

    [Token(Token = "0x170035B3")]
    public string IdEditable
    {
        [Token(Token = "0x60148DF")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750", Slot = "21")]
        get
        {
            // Reimplemented token=0x060148DF nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._id;
        }
        [Token(Token = "0x60148E0")]
        [Address(RVA = "0x722760", Offset = "0x721160", VA = "0x180722760", Slot = "22")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148E0 token=0x60148E0 RVA=0x722760"); }
    }

    [Token(Token = "0x170035B4")]
    public GameObject GameObject
    {
        [Token(Token = "0x60148E1")]
        [Address(RVA = "0x1229920", Offset = "0x1228320", VA = "0x181229920", Slot = "23")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148E1 token=0x60148E1 RVA=0x1229920"); }
    }

    [Token(Token = "0x170035B5")]
    public string TypeKey
    {
        [Token(Token = "0x60148E2")]
        [Address(RVA = "0x13A0D70", Offset = "0x139F770", VA = "0x1813A0D70", Slot = "24")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148E2 token=0x60148E2 RVA=0x13A0D70"); }
    }

    [Token(Token = "0x170035B6")]
    public string Id
    {
        [Token(Token = "0x60148E3")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750", Slot = "20")]
        get
        {
            // Reimplemented token=0x060148E3 nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._id;
        }
    }

    [Token(Token = "0x170035B7")]
    public Item Item
    {
        [Token(Token = "0x60148E4")]
        [Address(RVA = "0x13A0DB0", Offset = "0x139F7B0", VA = "0x1813A0DB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148E4 token=0x60148E4 RVA=0x13A0DB0"); }
    }

    [Token(Token = "0x170035B8")]
    public float Pitch
    {
        [Token(Token = "0x60148E5")]
        [Address(RVA = "0x13A0DE0", Offset = "0x139F7E0", VA = "0x1813A0DE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148E5 token=0x60148E5 RVA=0x13A0DE0"); }
    }

    [Token(Token = "0x170035B9")]
    public Vector2 InitialOrientation
    {
        [Token(Token = "0x60148E6")]
        [Address(RVA = "0x13A0EF0", Offset = "0x139F8F0", VA = "0x1813A0EF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148E6 token=0x60148E6 RVA=0x13A0EF0"); }
    }

    [Token(Token = "0x170035BA")]
    public float Yaw
    {
        [Token(Token = "0x60148E7")]
        [Address(RVA = "0x13A0F10", Offset = "0x139F910", VA = "0x1813A0F10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148E7 token=0x60148E7 RVA=0x13A0F10"); }
    }

    [Token(Token = "0x170035BB")]
    public Vector2 Orientation
    {
        [Token(Token = "0x60148E8")]
        [Address(RVA = "0x13A0FE0", Offset = "0x139F9E0", VA = "0x1813A0FE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148E8 token=0x60148E8 RVA=0x13A0FE0"); }
    }

    [Token(Token = "0x170035BC")]
    public Vector2 PitchLimit
    {
        [Token(Token = "0x60148E9")]
        [Address(RVA = "0x13A1020", Offset = "0x139FA20", VA = "0x1813A1020")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148E9 token=0x60148E9 RVA=0x13A1020"); }
    }

    [Token(Token = "0x170035BD")]
    public Vector2 YawLimit
    {
        [Token(Token = "0x60148EA")]
        [Address(RVA = "0x13A1040", Offset = "0x139FA40", VA = "0x1813A1040")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148EA token=0x60148EA RVA=0x13A1040"); }
    }

    [Token(Token = "0x170035BE")]
    public Vector3 OperatorPosition
    {
        [Token(Token = "0x60148EB")]
        [Address(RVA = "0x13A1060", Offset = "0x139FA60", VA = "0x1813A1060")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148EB token=0x60148EB RVA=0x13A1060"); }
    }

    [Token(Token = "0x170035BF")]
    public int ObserverMagazineAmmoCount
    {
        [Token(Token = "0x60148EC")]
        [Address(RVA = "0x13A1140", Offset = "0x139FB40", VA = "0x1813A1140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060148EC nativeRVA=0x13A1140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ObserverMagazineAmmoCount__BackingField;
        }
        [Token(Token = "0x60148ED")]
        [Address(RVA = "0x13A1150", Offset = "0x139FB50", VA = "0x1813A1150")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060148ED nativeRVA=0x13A1150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ObserverMagazineAmmoCount__BackingField = value;
        }
    }

    [Token(Token = "0x170035C0")]
    public bool Locked
    {
        [Token(Token = "0x60148EE")]
        [Address(RVA = "0xD4A270", Offset = "0xD48C70", VA = "0x180D4A270")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060148EE nativeRVA=0xD4A270.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Locked__BackingField;
        }
        [Token(Token = "0x60148EF")]
        [Address(RVA = "0x13A1160", Offset = "0x139FB60", VA = "0x1813A1160")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060148EF nativeRVA=0x13A1160.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Locked__BackingField = value;
        }
    }

    [Token(Token = "0x170035C1")]
    public EDoorState State
    {
        [Token(Token = "0x60148F0")]
        [Address(RVA = "0x13A1170", Offset = "0x139FB70", VA = "0x1813A1170")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148F0 token=0x60148F0 RVA=0x13A1170"); }
    }

    [Token(Token = "0x60148F1")]
    [Address(RVA = "0x13A1190", Offset = "0x139FB90", VA = "0x1813A1190")]
    public LootPointParameters AsLootPointParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148F1 token=0x60148F1 RVA=0x13A1190");
    }

    [Token(Token = "0x60148F2")]
    [Address(RVA = "0x13A1310", Offset = "0x139FD10", VA = "0x1813A1310")]
    public void Init(ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148F2 token=0x60148F2 RVA=0x13A1310");
    }

    [Token(Token = "0x60148F3")]
    [Address(RVA = "0x13A1F10", Offset = "0x13A0910", VA = "0x1813A1F10")]
    public void ManualUpdate(Vector3 position, Quaternion rotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148F3 token=0x60148F3 RVA=0x13A1F10");
    }

    [Token(Token = "0x60148F4")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void UpdateJoints()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148F4 token=0x60148F4 RVA=0x6C2000");
    }

    [Token(Token = "0x60148F5")]
    [Address(RVA = "0x13A2200", Offset = "0x13A0C00", VA = "0x1813A2200")]
    public void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148F5 token=0x60148F5 RVA=0x13A2200");
    }

    [Token(Token = "0x60148F6")]
    [Address(RVA = "0x13A2440", Offset = "0x13A0E40", VA = "0x1813A2440")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148F6 token=0x60148F6 RVA=0x13A2440");
    }

    [Token(Token = "0x60148F7")]
    [Address(RVA = "0x13A2660", Offset = "0x13A1060", VA = "0x1813A2660")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148F7 token=0x60148F7 RVA=0x13A2660");
    }

    [Token(Token = "0x60148F8")]
    [Address(RVA = "0x13A28A0", Offset = "0x13A12A0", VA = "0x1813A28A0")]
    private void VisibilityChanged(bool isVisible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148F8 token=0x60148F8 RVA=0x13A28A0");
    }

    [Token(Token = "0x60148F9")]
    [Address(RVA = "0x13A2A60", Offset = "0x13A1460", VA = "0x1813A2A60")]
    public WorldInteractiveObject.InteractionParameters GetInteractionParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148F9 token=0x60148F9 RVA=0x13A2A60");
    }

    [Token(Token = "0x60148FA")]
    [Address(RVA = "0x13A2B00", Offset = "0x13A1500", VA = "0x1813A2B00")]
    public void Hide(bool isAI)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148FA token=0x60148FA RVA=0x13A2B00");
    }

    [Token(Token = "0x60148FB")]
    [Address(RVA = "0x13A2FA0", Offset = "0x13A19A0", VA = "0x1813A2FA0")]
    public void Show()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148FB token=0x60148FB RVA=0x13A2FA0");
    }

    [Token(Token = "0x60148FC")]
    [Address(RVA = "0x13A37A0", Offset = "0x13A21A0", VA = "0x1813A37A0")]
    [IteratorStateMachine(typeof(_003CResetCoroutine_003Ed__81))]
    private IEnumerator ResetCoroutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148FC token=0x60148FC RVA=0x13A37A0");
    }

    [Token(Token = "0x60148FD")]
    [Address(RVA = "0x13A3840", Offset = "0x13A2240", VA = "0x1813A3840")]
    [ContextMenu("Align to ground")]
    public void AlignToGround()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148FD token=0x60148FD RVA=0x13A3840");
    }

    [Token(Token = "0x60148FE")]
    [Address(RVA = "0x13A3CD0", Offset = "0x13A26D0", VA = "0x1813A3CD0")]
    public void ObservedShot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148FE token=0x60148FE RVA=0x13A3CD0");
    }

    [Token(Token = "0x60148FF")]
    [Address(RVA = "0x13A3FF0", Offset = "0x13A29F0", VA = "0x1813A3FF0")]
    public void InitMagazine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148FF token=0x60148FF RVA=0x13A3FF0");
    }

    [Token(Token = "0x6014900")]
    [Address(RVA = "0x13A4140", Offset = "0x13A2B40", VA = "0x1813A4140")]
    public void Shot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014900 token=0x6014900 RVA=0x13A4140");
    }

    [Token(Token = "0x6014901")]
    [Address(RVA = "0x13A4490", Offset = "0x13A2E90", VA = "0x1813A4490")]
    public void Unlock(string profileId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014901 token=0x6014901 RVA=0x13A4490");
    }

    [Token(Token = "0x6014902")]
    [Address(RVA = "0x13A4500", Offset = "0x13A2F00", VA = "0x1813A4500")]
    public void SetOperator(string visitorId, bool isAI = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014902 token=0x6014902 RVA=0x13A4500");
    }

    [Token(Token = "0x6014903")]
    [Address(RVA = "0x13A4570", Offset = "0x13A2F70", VA = "0x1813A4570")]
    public bool IsOperator(string profileId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014903 token=0x6014903 RVA=0x13A4570");
    }

    [Token(Token = "0x6014904")]
    [Address(RVA = "0x13A45B0", Offset = "0x13A2FB0", VA = "0x1813A45B0")]
    public bool IsAvailable(string profileId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014904 token=0x6014904 RVA=0x13A45B0");
    }

    [Token(Token = "0x6014905")]
    [Address(RVA = "0x13A4600", Offset = "0x13A3000", VA = "0x1813A4600", Slot = "19")]
    public override void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014905 token=0x6014905 RVA=0x13A4600");
    }

    [Token(Token = "0x6014906")]
    [Address(RVA = "0x13A53E0", Offset = "0x13A3DE0", VA = "0x1813A53E0")]
    public void SetPivots(TransformLinks hierarchy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014906 token=0x6014906 RVA=0x13A53E0");
    }

    [Token(Token = "0x6014907")]
    [Address(RVA = "0x13A5770", Offset = "0x13A4170", VA = "0x1813A5770")]
    public void OnRotation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014907 token=0x6014907 RVA=0x13A5770");
    }

    [Token(Token = "0x6014908")]
    [Address(RVA = "0x13A57A0", Offset = "0x13A41A0", VA = "0x1813A57A0")]
    public int GetMagazineCount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014908 token=0x6014908 RVA=0x13A57A0");
    }

    [Token(Token = "0x6014909")]
    [Address(RVA = "0x13A5800", Offset = "0x13A4200", VA = "0x1813A5800")]
    public StationaryWeapon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014909 token=0x6014909 RVA=0x13A5800");
    }

    [Token(Token = "0x601490A")]
    [Address(RVA = "0x7231B0", Offset = "0x721BB0", VA = "0x1807231B0")]
    [CompilerGenerated]
    private Transform _003CAwake_003Eb__75_0()
    {
        // Reimplemented token=0x0601490A nativeRVA=0x7231B0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._cachedTransform;
    }
}
