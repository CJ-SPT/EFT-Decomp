// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT.AssetsManager;
using EFT.InventoryLogic;
using EFT.MovingPlatforms;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Rendering;

namespace EFT.Interactive;

[Token(Token = "0x2003569")]
public class LootItem : InteractableObject, MovingPlatform.IPlatformTransportee
{
    [Token(Token = "0x200356A")]
    [CompilerGenerated]
    private sealed class _003CMakeVisibleTimer_003Ed__97 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40111B4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40111B5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x40111B6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public float delay;

        [Token(Token = "0x40111B7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public LootItem _003C_003E4__this;

        [Token(Token = "0x17003589")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60147F4")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147F4 token=0x60147F4 RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700358A")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60147F6")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147F6 token=0x60147F6 RVA=0x765DD0"); }
        }

        [Token(Token = "0x60147F1")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CMakeVisibleTimer_003Ed__97(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147F1 token=0x60147F1 RVA=0x6C2010");
        }

        [Token(Token = "0x60147F2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147F2 token=0x60147F2 RVA=0x6C2000");
        }

        [Token(Token = "0x60147F3")]
        [Address(RVA = "0x1392A30", Offset = "0x1391430", VA = "0x181392A30", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147F3 token=0x60147F3 RVA=0x1392A30");
        }

        [Token(Token = "0x60147F5")]
        [Address(RVA = "0x1392B10", Offset = "0x1391510", VA = "0x181392B10", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147F5 token=0x60147F5 RVA=0x1392B10");
        }
    }

    [Token(Token = "0x200356B")]
    [CompilerGenerated]
    private sealed class _003CPhysicsStopWorker_003Ed__77 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40111B8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40111B9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x40111BA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public LootItem _003C_003E4__this;

        [Token(Token = "0x1700358B")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60147FA")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147FA token=0x60147FA RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700358C")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60147FC")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147FC token=0x60147FC RVA=0x765DD0"); }
        }

        [Token(Token = "0x60147F7")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CPhysicsStopWorker_003Ed__77(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147F7 token=0x60147F7 RVA=0x6C2010");
        }

        [Token(Token = "0x60147F8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147F8 token=0x60147F8 RVA=0x6C2000");
        }

        [Token(Token = "0x60147F9")]
        [Address(RVA = "0x1392B50", Offset = "0x1391550", VA = "0x181392B50", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147F9 token=0x60147F9 RVA=0x1392B50");
        }

        [Token(Token = "0x60147FB")]
        [Address(RVA = "0x1392D50", Offset = "0x1391750", VA = "0x181392D50", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147FB token=0x60147FB RVA=0x1392D50");
        }
    }

    [Token(Token = "0x4011193")]
    protected const float _maxPhysicsTime = 15f;

    [Token(Token = "0x4011194")]
    protected const float _maxPhysicsTimeForContinuousDetectionMode = 7.5f;

    [Token(Token = "0x4011195")]
    protected const float _sqrSpeedToStopContinuousDetectionMode = 0.008f;

    [Token(Token = "0x4011196")]
    protected const float DELAY_NEXT_CHECK_COLLISION = 0.5f;

    [Token(Token = "0x4011197")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    public Vector3 Shift;

    [Token(Token = "0x4011198")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    public ItemController ItemOwner;

    [Token(Token = "0x4011199")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private MovingPlatform Platform__BackingField;

    [Token(Token = "0x401119A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    public string Name;

    [Token(Token = "0x401119B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    public string StaticId;

    [Token(Token = "0x401119C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    public string ItemId;

    [Token(Token = "0x401119D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    public string TemplateId;

    [Token(Token = "0x401119E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    public bool RandomRotation;

    [Token(Token = "0x401119F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    public MongoID[] ValidProfiles;

    [Token(Token = "0x40111A0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private IPlayer LastOwner__BackingField;

    [Token(Token = "0x40111A1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [CompilerGenerated]
    private bool PerformPickUpValidation__BackingField;

    [Token(Token = "0x40111A2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    protected Rigidbody _rigidBody;

    [Token(Token = "0x40111A3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    protected float _currentPhysicsTime;

    [Token(Token = "0x40111A4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC4")]
    protected float _cullingRegisterRadius;

    [Token(Token = "0x40111A5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    protected BaseBallistic.ESurfaceSound _currentSurface;

    [Token(Token = "0x40111A6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    [ClassStateStorageIgnore]
    private List<Renderer> _renderers;

    [Token(Token = "0x40111A7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [SerializeField]
    [ClassStateStorageIgnore]
    private List<LODGroup> _lodGroups;

    [Token(Token = "0x40111A8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [SerializeField]
    [ClassStateStorageIgnore]
    private List<ShadowCastingMode> _renderersShadowCastingMode;

    [Token(Token = "0x40111A9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [SerializeField]
    [ClassStateStorageIgnore]
    private BoxCollider _boundCollider;

    [Token(Token = "0x40111AA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    public DisablerCullingObject CullingObject;

    [Token(Token = "0x40111AB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [ClassStateStorageIgnore]
    private static Collider[] _castColliders;

    [Token(Token = "0x40111AC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    [ClassStateStorageIgnore]
    private static Collider[] _castCollidersTempBuffer;

    [Token(Token = "0x40111AD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    private float _nextSurfaceCheck;

    [Token(Token = "0x40111AE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    private Item _item;

    [Token(Token = "0x40111AF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    private bool _isWorkCollisionEnter;

    [Token(Token = "0x40111B0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    private IEnumerator _physicsStopWorker;

    [Token(Token = "0x40111B1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    private bool _startPhysicsOnEnable;

    [Token(Token = "0x40111B2")]
    private const int _preallocatedRendersSize = 8;

    [Token(Token = "0x40111B3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x11C")]
    private Vector3 _startPosition;

    [Token(Token = "0x1700357F")]
    public Item Item
    {
        [Token(Token = "0x60147B2")]
        [Address(RVA = "0x723010", Offset = "0x721A10", VA = "0x180723010")]
        get
        {
            // Reimplemented token=0x060147B2 nativeRVA=0x723010.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._item;
        }
    }

    [Token(Token = "0x17003580")]
    public MovingPlatform Platform
    {
        [Token(Token = "0x60147B3")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060147B3 nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Platform__BackingField;
        }
        [Token(Token = "0x60147B4")]
        [Address(RVA = "0x7228A0", Offset = "0x7212A0", VA = "0x1807228A0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147B4 token=0x60147B4 RVA=0x7228A0"); }
    }

    [Token(Token = "0x17003581")]
    public Rigidbody RigidBody
    {
        [Token(Token = "0x60147B5")]
        [Address(RVA = "0x722C30", Offset = "0x721630", VA = "0x180722C30")]
        get
        {
            // Reimplemented token=0x060147B5 nativeRVA=0x722C30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._rigidBody;
        }
    }

    [Token(Token = "0x17003582")]
    public IPlayer LastOwner
    {
        [Token(Token = "0x60147B6")]
        [Address(RVA = "0x702D20", Offset = "0x701720", VA = "0x180702D20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060147B6 nativeRVA=0x702D20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastOwner__BackingField;
        }
        [Token(Token = "0x60147B7")]
        [Address(RVA = "0x722B60", Offset = "0x721560", VA = "0x180722B60")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147B7 token=0x60147B7 RVA=0x722B60"); }
    }

    [Token(Token = "0x17003583")]
    public bool IsPhysicsOn
    {
        [Token(Token = "0x60147B8")]
        [Address(RVA = "0x138BBA0", Offset = "0x138A5A0", VA = "0x18138BBA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147B8 token=0x60147B8 RVA=0x138BBA0"); }
    }

    [Token(Token = "0x17003584")]
    public bool PerformPickUpValidation
    {
        [Token(Token = "0x60147B9")]
        [Address(RVA = "0xBD0070", Offset = "0xBCEA70", VA = "0x180BD0070")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060147B9 nativeRVA=0xBD0070.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PerformPickUpValidation__BackingField;
        }
        [Token(Token = "0x60147BA")]
        [Address(RVA = "0xBD0080", Offset = "0xBCEA80", VA = "0x180BD0080")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060147BA nativeRVA=0xBD0080.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PerformPickUpValidation__BackingField = value;
        }
    }

    [Token(Token = "0x17003585")]
    public BoxCollider BoundCollider
    {
        [Token(Token = "0x60147BB")]
        [Address(RVA = "0x722EC0", Offset = "0x7218C0", VA = "0x180722EC0")]
        get
        {
            // Reimplemented token=0x060147BB nativeRVA=0x722EC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._boundCollider;
        }
    }

    [Token(Token = "0x17003586")]
    private LayerMask _surfaceCollisionLayerMask
    {
        [Token(Token = "0x60147BC")]
        [Address(RVA = "0x138BBB0", Offset = "0x138A5B0", VA = "0x18138BBB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147BC token=0x60147BC RVA=0x138BBB0"); }
    }

    [Token(Token = "0x17003587")]
    public virtual float PhysicsQuality
    {
        [Token(Token = "0x60147CF")]
        [Address(RVA = "0x7D5FC0", Offset = "0x7D49C0", VA = "0x1807D5FC0", Slot = "24")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147CF token=0x60147CF RVA=0x7D5FC0"); }
    }

    [Token(Token = "0x17003588")]
    public bool IsVisibilityEnabled
    {
        [Token(Token = "0x60147D8")]
        [Address(RVA = "0x138FDB0", Offset = "0x138E7B0", VA = "0x18138FDB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147D8 token=0x60147D8 RVA=0x138FDB0"); }
    }

    [Token(Token = "0x60147BD")]
    [Address(RVA = "0x138BC10", Offset = "0x138A610", VA = "0x18138BC10")]
    public bool IsValidForProfile(string profileId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147BD token=0x60147BD RVA=0x138BC10");
    }

    [Token(Token = "0x60147BE")]
    public static T CreateStaticLoot<T>(
        GameObject gameObject,
        Item item,
        string name,
        GameWorld gameWorld,
        bool randomRotation,
        [CanBeNull] MongoID[] validProfiles,
        [Optional] string staticId,
        [Optional] [DefaultParameterValue(true)] bool performPickUpValidation,
        [Optional] Vector3 shift
    )
        where T : LootItem
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147BE token=0x60147BE RVA=unavailable");
    }

    [Token(Token = "0x60147BF")]
    private static T CreateLoot<T>(
        GameObject gameObject,
        Item item,
        string name,
        GameWorld gameWorld,
        bool randomRotation,
        [CanBeNull] MongoID[] validProfiles,
        [Optional] string staticId,
        bool performPickUpValidation = true
    )
        where T : LootItem
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147BF token=0x60147BF RVA=unavailable");
    }

    [Token(Token = "0x60147C0")]
    [Address(RVA = "0x138BCE0", Offset = "0x138A6E0", VA = "0x18138BCE0")]
    protected LootItem Init(
        Item item,
        string itemName,
        GameWorld gameWorld,
        bool randomRotation,
        [CanBeNull] MongoID[] validProfiles,
        [Optional] string staticId,
        bool performPickUpValidation = true
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147C0 token=0x60147C0 RVA=0x138BCE0");
    }

    [Token(Token = "0x60147C1")]
    [Address(RVA = "0x138C770", Offset = "0x138B170", VA = "0x18138C770", Slot = "11")]
    public override void OnCreatePoolRoleModel(AssetPoolObject assetPoolObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147C1 token=0x60147C1 RVA=0x138C770");
    }

    [Token(Token = "0x60147C2")]
    [Address(RVA = "0x138C960", Offset = "0x138B360", VA = "0x18138C960", Slot = "14")]
    public override void OnReturnToPool(AssetPoolObject assetPoolObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147C2 token=0x60147C2 RVA=0x138C960");
    }

    [Token(Token = "0x60147C3")]
    [Address(RVA = "0x138C9B0", Offset = "0x138B3B0", VA = "0x18138C9B0")]
    public void CacheParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147C3 token=0x60147C3 RVA=0x138C9B0");
    }

    [Token(Token = "0x60147C4")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "22")]
    protected virtual void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147C4 token=0x60147C4 RVA=0x6C2000");
    }

    [Token(Token = "0x60147C5")]
    [Address(RVA = "0x138CA90", Offset = "0x138B490", VA = "0x18138CA90", Slot = "23")]
    protected virtual void CacheComponents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147C5 token=0x60147C5 RVA=0x138CA90");
    }

    [Token(Token = "0x60147C6")]
    [Address(RVA = "0x138CB10", Offset = "0x138B510", VA = "0x18138CB10")]
    protected void AddCacheComponents(IEnumerable<Renderer> renderers, IEnumerable<LODGroup> lodGroups)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147C6 token=0x60147C6 RVA=0x138CB10");
    }

    [Token(Token = "0x60147C7")]
    [Address(RVA = "0x138CED0", Offset = "0x138B8D0", VA = "0x18138CED0")]
    protected void RemoveCacheComponents(IEnumerable<Renderer> renderers, IEnumerable<LODGroup> lodGroups)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147C7 token=0x60147C7 RVA=0x138CED0");
    }

    [Token(Token = "0x60147C8")]
    [Address(RVA = "0x138D3E0", Offset = "0x138BDE0", VA = "0x18138D3E0")]
    public static void CreateLootContainer(LootableContainer lc, Item item, string name, GameWorld gameWorld, [Optional] string staticId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147C8 token=0x60147C8 RVA=0x138D3E0");
    }

    [Token(Token = "0x60147C9")]
    [Address(RVA = "0x138D890", Offset = "0x138C290", VA = "0x18138D890")]
    public static void CreateStationaryWeapon(
        StationaryWeapon stationaryWeapon,
        Item item,
        string name,
        GameWorld gameWorld,
        [Optional] string staticId
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147C9 token=0x60147C9 RVA=0x138D890");
    }

    [Token(Token = "0x60147CA")]
    [Address(RVA = "0x138D970", Offset = "0x138C370", VA = "0x18138D970")]
    private static Bounds SetupBoundingCollider(GameObject lootItemGameobject, IEnumerable<Collider> colliders, BoxCollider resultCollider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147CA token=0x60147CA RVA=0x138D970");
    }

    [Token(Token = "0x60147CB")]
    public static T CreateLootWithRigidbody<T>(
        GameObject gameObject,
        Item item,
        string name,
        GameWorld gameWorld,
        bool randomRotation,
        [CanBeNull] MongoID[] validProfiles,
        out BoxCollider collider,
        bool performPickUpValidation = true,
        float makeVisibleAfterDelay = 0f
    )
        where T : LootItem
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147CB token=0x60147CB RVA=unavailable");
    }

    [Token(Token = "0x60147CC")]
    [Address(RVA = "0x138E400", Offset = "0x138CE00", VA = "0x18138E400")]
    private void SetShift(Vector3 shift)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147CC token=0x60147CC RVA=0x138E400");
    }

    [Token(Token = "0x60147CD")]
    [Address(RVA = "0x138E820", Offset = "0x138D220", VA = "0x18138E820")]
    private void ResetShift()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147CD token=0x60147CD RVA=0x138E820");
    }

    [Token(Token = "0x60147CE")]
    [Address(RVA = "0x138EC80", Offset = "0x138D680", VA = "0x18138EC80")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147CE token=0x60147CE RVA=0x138EC80");
    }

    [Token(Token = "0x60147D0")]
    [Address(RVA = "0x138ECB0", Offset = "0x138D6B0", VA = "0x18138ECB0")]
    private void StartPhysics()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147D0 token=0x60147D0 RVA=0x138ECB0");
    }

    [Token(Token = "0x60147D1")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "25")]
    protected virtual ObjectVisibility GetVisibilityChecker()
    {
        // Reimplemented token=0x060147D1 nativeRVA=0x6C36F0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return null;
    }

    [Token(Token = "0x60147D2")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "26")]
    protected virtual void OnRigidbodyStarted()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147D2 token=0x60147D2 RVA=0x6C2000");
    }

    [Token(Token = "0x60147D3")]
    [Address(RVA = "0x138EF20", Offset = "0x138D920", VA = "0x18138EF20", Slot = "27")]
    protected virtual void OnRigidbodyStopped()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147D3 token=0x60147D3 RVA=0x138EF20");
    }

    [Token(Token = "0x60147D4")]
    [Address(RVA = "0x138EF50", Offset = "0x138D950", VA = "0x18138EF50", Slot = "28")]
    protected virtual void RemoveLootItem(RemoveItemEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147D4 token=0x60147D4 RVA=0x138EF50");
    }

    [Token(Token = "0x60147D5")]
    [Address(RVA = "0x138F340", Offset = "0x138DD40", VA = "0x18138F340")]
    [IteratorStateMachine(typeof(_003CPhysicsStopWorker_003Ed__77))]
    private IEnumerator PhysicsStopWorker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147D5 token=0x60147D5 RVA=0x138F340");
    }

    [Token(Token = "0x60147D6")]
    [Address(RVA = "0x138F3E0", Offset = "0x138DDE0", VA = "0x18138F3E0")]
    private void RegisterInCullingObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147D6 token=0x60147D6 RVA=0x138F3E0");
    }

    [Token(Token = "0x60147D7")]
    [Address(RVA = "0x138FB30", Offset = "0x138E530", VA = "0x18138FB30")]
    protected void RegisterInCullingObject(IEnumerable<Renderer> renderers, IEnumerable<LODGroup> lodGroups)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147D7 token=0x60147D7 RVA=0x138FB30");
    }

    [Token(Token = "0x60147D9")]
    [Address(RVA = "0x138FEB0", Offset = "0x138E8B0", VA = "0x18138FEB0", Slot = "29")]
    protected virtual bool IsRigidbodyDone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147D9 token=0x60147D9 RVA=0x138FEB0");
    }

    [Token(Token = "0x60147DA")]
    [Address(RVA = "0x13900B0", Offset = "0x138EAB0", VA = "0x1813900B0")]
    protected void StopPhysics()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147DA token=0x60147DA RVA=0x13900B0");
    }

    [Token(Token = "0x60147DB")]
    [Address(RVA = "0x13902E0", Offset = "0x138ECE0", VA = "0x1813902E0", Slot = "18")]
    public override void Kill()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147DB token=0x60147DB RVA=0x13902E0");
    }

    [Token(Token = "0x60147DC")]
    [Address(RVA = "0x1390480", Offset = "0x138EE80", VA = "0x181390480")]
    private void UnregisterFromCullingObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147DC token=0x60147DC RVA=0x1390480");
    }

    [Token(Token = "0x60147DD")]
    [Address(RVA = "0x13904A0", Offset = "0x138EEA0", VA = "0x1813904A0")]
    protected void UnregisterFromCullingObject(IEnumerable<Renderer> renderers, IEnumerable<LODGroup> lodGroups)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147DD token=0x60147DD RVA=0x13904A0");
    }

    [Token(Token = "0x60147DE")]
    [Address(RVA = "0x1390AC0", Offset = "0x138F4C0", VA = "0x181390AC0")]
    private void TryDisableShadow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147DE token=0x60147DE RVA=0x1390AC0");
    }

    [Token(Token = "0x60147DF")]
    [Address(RVA = "0x1390B90", Offset = "0x138F590", VA = "0x181390B90")]
    protected void TryDisableShadow(IEnumerable<Renderer> renderers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147DF token=0x60147DF RVA=0x1390B90");
    }

    [Token(Token = "0x60147E0")]
    [Address(RVA = "0x1390C60", Offset = "0x138F660", VA = "0x181390C60")]
    private void DisableShadow(IEnumerable<Renderer> renderers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147E0 token=0x60147E0 RVA=0x1390C60");
    }

    [Token(Token = "0x60147E1")]
    [Address(RVA = "0x1390EE0", Offset = "0x138F8E0", VA = "0x181390EE0")]
    private void RestoreShadows()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147E1 token=0x60147E1 RVA=0x1390EE0");
    }

    [Token(Token = "0x60147E2")]
    [Address(RVA = "0x1390EF0", Offset = "0x138F8F0", VA = "0x181390EF0")]
    protected void RestoreShadows(IEnumerable<Renderer> renderers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147E2 token=0x60147E2 RVA=0x1390EF0");
    }

    [Token(Token = "0x60147E3")]
    [Address(RVA = "0x1391190", Offset = "0x138FB90", VA = "0x181391190")]
    public int GetNetId()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147E3 token=0x60147E3 RVA=0x1391190");
    }

    [Token(Token = "0x60147E4")]
    [Address(RVA = "0x13911D0", Offset = "0x138FBD0", VA = "0x1813911D0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147E4 token=0x60147E4 RVA=0x13911D0");
    }

    [Token(Token = "0x60147E5")]
    [Address(RVA = "0x1391290", Offset = "0x138FC90", VA = "0x181391290", Slot = "30")]
    public virtual void Board(MovingPlatform platform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147E5 token=0x60147E5 RVA=0x1391290");
    }

    [Token(Token = "0x60147E6")]
    [Address(RVA = "0x1391330", Offset = "0x138FD30", VA = "0x181391330", Slot = "31")]
    public virtual void GetOff(MovingPlatform platform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147E6 token=0x60147E6 RVA=0x1391330");
    }

    [Token(Token = "0x60147E7")]
    [Address(RVA = "0x13914D0", Offset = "0x138FED0", VA = "0x1813914D0")]
    private void MakeVisible(bool isVisible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147E7 token=0x60147E7 RVA=0x13914D0");
    }

    [Token(Token = "0x60147E8")]
    [Address(RVA = "0x13918D0", Offset = "0x13902D0", VA = "0x1813918D0")]
    [IteratorStateMachine(typeof(_003CMakeVisibleTimer_003Ed__97))]
    private IEnumerator MakeVisibleTimer(float delay)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147E8 token=0x60147E8 RVA=0x13918D0");
    }

    [Token(Token = "0x60147E9")]
    [Address(RVA = "0x1391990", Offset = "0x1390390", VA = "0x181391990")]
    public void SetItemAndRigidbody(Item item, Rigidbody rigidbody)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147E9 token=0x60147E9 RVA=0x1391990");
    }

    [Token(Token = "0x60147EA")]
    [Address(RVA = "0x1391A50", Offset = "0x1390450", VA = "0x181391A50")]
    protected void PlayDropSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147EA token=0x60147EA RVA=0x1391A50");
    }

    [Token(Token = "0x60147EB")]
    [Address(RVA = "0x1391D50", Offset = "0x1390750", VA = "0x181391D50")]
    private void OnCollisionEnter(Collision collision)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147EB token=0x60147EB RVA=0x1391D50");
    }

    [Token(Token = "0x60147EC")]
    [Address(RVA = "0x1391FF0", Offset = "0x13909F0", VA = "0x181391FF0")]
    private bool CheckSurface(Collision collision, float delayToNextCheck = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147EC token=0x60147EC RVA=0x1391FF0");
    }

    [Token(Token = "0x60147ED")]
    [Address(RVA = "0x1392240", Offset = "0x1390C40", VA = "0x181392240")]
    protected bool CheckSurfaceRayCast(Vector3 center, float delayToNextCheck = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147ED token=0x60147ED RVA=0x1392240");
    }

    [Token(Token = "0x60147EE")]
    [Address(RVA = "0x1392330", Offset = "0x1390D30", VA = "0x181392330")]
    private bool CheckSurfaceImmediately(Vector3 center)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147EE token=0x60147EE RVA=0x1392330");
    }

    [Token(Token = "0x60147EF")]
    [Address(RVA = "0x1392600", Offset = "0x1391000", VA = "0x181392600")]
    public LootItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147EF token=0x60147EF RVA=0x1392600");
    }

    [Token(Token = "0x60147F0")]
    [Address(RVA = "0x13928F0", Offset = "0x13912F0", VA = "0x1813928F0")]
    static LootItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147F0 token=0x60147F0 RVA=0x13928F0");
    }
}
