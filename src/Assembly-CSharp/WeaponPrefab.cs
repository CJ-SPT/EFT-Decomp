// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AnimationEventSystem;
using EFT;
using EFT.AssetsManager;
using EFT.InventoryLogic;
using FastAnimatorSystem;
using FastAnimatorSystem.JsonSerialization;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

[Token(Token = "0x200091C")]
[DisallowMultipleComponent]
public class WeaponPrefab : AssetPoolObject, IComponent
{
    [Serializable]
    [Token(Token = "0x200091D")]
    public class AimPlane
    {
        [Token(Token = "0x4003565")]
        [FieldOffset(Offset = "0x10")]
        public string Name;

        [Token(Token = "0x4003566")]
        [FieldOffset(Offset = "0x18")]
        public float Depth;

        [Token(Token = "0x600418C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public AimPlane()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600418C token=0x600418C RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x200091E")]
    public class MaterialConfig
    {
        [Token(Token = "0x4003567")]
        [FieldOffset(Offset = "0x10")]
        public string renderer;

        [Token(Token = "0x4003568")]
        [FieldOffset(Offset = "0x18")]
        public Material material;

        [Token(Token = "0x600418D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public MaterialConfig()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600418D token=0x600418D RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x200091F")]
    public class LODConfig
    {
        [Token(Token = "0x4003569")]
        [FieldOffset(Offset = "0x10")]
        public float screenRelativeTransitionHeight;

        [Token(Token = "0x400356A")]
        [FieldOffset(Offset = "0x14")]
        public float fadeTransitionWidth;

        [Token(Token = "0x400356B")]
        [FieldOffset(Offset = "0x18")]
        public string[] renderers;

        [Token(Token = "0x600418E")]
        [Address(RVA = "0x1D548A0", Offset = "0x1D532A0", VA = "0x181D548A0")]
        public LODConfig()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600418E token=0x600418E RVA=0x1D548A0");
        }
    }

    [Token(Token = "0x400352F")]
    public const string BONE_ALT_GRIP = "altpose";

    [Token(Token = "0x4003530")]
    public const string BONE_SMOKEPORT = "smokeport";

    [Token(Token = "0x4003531")]
    public const string BONE_FIREPORT = "fireport";

    [Token(Token = "0x4003532")]
    public const string EXTRACTOR_GO_NAME = "extractor_smoke";

    [Token(Token = "0x4003533")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    public GameObject _weaponObject;

    [Token(Token = "0x4003534")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    public GameObject _weaponObjectSimple;

    [Token(Token = "0x4003535")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    public RuntimeAnimatorController _originalAnimatorController;

    [Token(Token = "0x4003536")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    public RuntimeAnimatorController _animatorSimple;

    [Token(Token = "0x4003537")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    public RuntimeAnimatorController _animatorSpirit;

    [Token(Token = "0x4003538")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    public TextAsset _fastAnimatorControllerBinaryData;

    [Token(Token = "0x4003539")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private Avatar _avatar;

    [Token(Token = "0x400353A")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    public RestSettings RestSettings;

    [Token(Token = "0x400353B")]
    [FieldOffset(Offset = "0xD0")]
    public GameObject DefaultMuzzlePrefab;

    [Token(Token = "0x400353C")]
    [FieldOffset(Offset = "0xD8")]
    public GameObject DefaultSmokeport;

    [Token(Token = "0x400353D")]
    [FieldOffset(Offset = "0xE0")]
    public GameObject DefaultHeatHazeEffect;

    [Token(Token = "0x400353E")]
    [FieldOffset(Offset = "0xE8")]
    public Vector3 RecoilCenter;

    [Token(Token = "0x400353F")]
    [FieldOffset(Offset = "0xF4")]
    public Vector3 RotationCenter;

    [Token(Token = "0x4003540")]
    [FieldOffset(Offset = "0x100")]
    public Vector3 RotationCenterNoStock;

    [Token(Token = "0x4003541")]
    [FieldOffset(Offset = "0x10C")]
    public Vector2 DupletAccuracyPenaltyX;

    [Token(Token = "0x4003542")]
    [FieldOffset(Offset = "0x114")]
    public Vector2 DupletAccuracyPenaltyY;

    [Token(Token = "0x4003543")]
    [FieldOffset(Offset = "0x120")]
    public AimPlane FarPlane;

    [Token(Token = "0x4003544")]
    [FieldOffset(Offset = "0x128")]
    public AimPlane DefaultAimPlane;

    [Token(Token = "0x4003545")]
    [FieldOffset(Offset = "0x130")]
    public AimPlane[] CustomAimPlanes;

    [Token(Token = "0x4003546")]
    [FieldOffset(Offset = "0x138")]
    [SerializeField]
    public GameObject _objectInstance;

    [Token(Token = "0x4003547")]
    [FieldOffset(Offset = "0x140")]
    [SerializeField]
    private Transform _localWeaponRoot;

    [Token(Token = "0x4003548")]
    [FieldOffset(Offset = "0x148")]
    private IPlayer _player;

    [Token(Token = "0x4003549")]
    [FieldOffset(Offset = "0x150")]
    private IAnimator _animator;

    [Token(Token = "0x400354A")]
    [FieldOffset(Offset = "0x158")]
    private IAnimator _cachedSpiritAnimator;

    [Token(Token = "0x400354B")]
    [FieldOffset(Offset = "0x160")]
    private FirearmsAnimator _firearmsAnimator;

    [Token(Token = "0x400354C")]
    [FieldOffset(Offset = "0x168")]
    private FastAnimatorController _fastAnimatorController;

    [Token(Token = "0x400354D")]
    [FieldOffset(Offset = "0x170")]
    private AnimationEventsEmitter _animEventEmitter;

    [Token(Token = "0x400354E")]
    [FieldOffset(Offset = "0x178")]
    private FastAnimatorControllerJsonSerializator.FlatFastAnimatorController _cachedFlatAnimator;

    [Token(Token = "0x400354F")]
    [FieldOffset(Offset = "0x180")]
    private Weapon _weaponData;

    [Token(Token = "0x4003550")]
    [FieldOffset(Offset = "0x188")]
    private Vector3 _localChildPosition;

    [Token(Token = "0x4003551")]
    [FieldOffset(Offset = "0x194")]
    private Quaternion _localChildRotation;

    [Token(Token = "0x4003552")]
    [FieldOffset(Offset = "0x1A4")]
    private Vector3 _localChildScale;

    [Token(Token = "0x4003553")]
    [FieldOffset(Offset = "0x1B0")]
    private bool _wasAnimatorInited;

    [Token(Token = "0x4003554")]
    [FieldOffset(Offset = "0x1B1")]
    private bool _cacheInternalObjectsBeenCalled;

    [Token(Token = "0x4003555")]
    [FieldOffset(Offset = "0x1B4")]
    private float _shotTimeOfEndOfOverHeat;

    [Token(Token = "0x4003556")]
    [FieldOffset(Offset = "0x1B8")]
    private List<HotObject> _hotObjectList;

    [Token(Token = "0x4003557")]
    [FieldOffset(Offset = "0x1C0")]
    private List<Material> _materials;

    [Token(Token = "0x4003558")]
    [FieldOffset(Offset = "0x1C8")]
    private float _previousOverheat;

    [Token(Token = "0x4003559")]
    private const float OVERHEAT_APPLY_STEP = 0.25f;

    [Token(Token = "0x400355A")]
    [FieldOffset(Offset = "0x1D0")]
    private Animator _formerAnimator;

    [Token(Token = "0x400355B")]
    [FieldOffset(Offset = "0x1D8")]
    [Header("Extractor params")]
    public string[] RemoveChildrenOf;

    [Token(Token = "0x400355C")]
    [FieldOffset(Offset = "0x1E0")]
    public string[] AnimatedBones;

    [Token(Token = "0x400355D")]
    [FieldOffset(Offset = "0x1E8")]
    public TransformLinks Hierarchy;

    [Token(Token = "0x400355E")]
    [FieldOffset(Offset = "0x1F0")]
    public ObjectInHands ObjectInHands;

    [Token(Token = "0x400355F")]
    [FieldOffset(Offset = "0x1F8")]
    public int[] LayersDefaultStates;

    [Token(Token = "0x4003560")]
    [FieldOffset(Offset = "0x200")]
    public MaterialConfig[] MaterialsConfig;

    [Token(Token = "0x4003561")]
    [FieldOffset(Offset = "0x208")]
    [Header("Extractor params for LODs")]
    public LODConfig[] LodsConfig;

    [Token(Token = "0x4003562")]
    [FieldOffset(Offset = "0x210")]
    private List<IEventBehaviour> _eventBehaviours;

    [Token(Token = "0x4003563")]
    [FieldOffset(Offset = "0x218")]
    private Renderer[] _objectInstanceRenderers;

    [Token(Token = "0x4003564")]
    [FieldOffset(Offset = "0x220")]
    private List<Mod> _currentModsList;

    [Token(Token = "0x17000A38")]
    public IAnimator Animator
    {
        [Token(Token = "0x6004166")]
        [Address(RVA = "0x809620", Offset = "0x808020", VA = "0x180809620")]
        get
        {
            // Reimplemented token=0x06004166 nativeRVA=0x809620.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._animator;
        }
    }

    [Token(Token = "0x17000A39")]
    public FirearmsAnimator FirearmsAnimator
    {
        [Token(Token = "0x6004167")]
        [Address(RVA = "0x809700", Offset = "0x808100", VA = "0x180809700")]
        get
        {
            // Reimplemented token=0x06004167 nativeRVA=0x809700.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._firearmsAnimator;
        }
    }

    [Token(Token = "0x17000A3A")]
    public AnimationEventsEmitter AnimationEventsEmitter
    {
        [Token(Token = "0x6004168")]
        [Address(RVA = "0x8097E0", Offset = "0x8081E0", VA = "0x1808097E0")]
        get
        {
            // Reimplemented token=0x06004168 nativeRVA=0x8097E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._animEventEmitter;
        }
    }

    [Token(Token = "0x17000A3B")]
    public GameObject WeaponObject
    {
        [Token(Token = "0x6004169")]
        [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30")]
        get
        {
            // Reimplemented token=0x06004169 nativeRVA=0x702D30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._weaponObject;
        }
    }

    [Token(Token = "0x17000A3C")]
    public RuntimeAnimatorController AnimatorController
    {
        [Token(Token = "0x600416A")]
        [Address(RVA = "0x702D50", Offset = "0x701750", VA = "0x180702D50")]
        get
        {
            // Reimplemented token=0x0600416A nativeRVA=0x702D50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._originalAnimatorController;
        }
    }

    [Token(Token = "0x17000A3D")]
    public List<HotObject> HotObjects
    {
        [Token(Token = "0x600416B")]
        [Address(RVA = "0x809B30", Offset = "0x808530", VA = "0x180809B30")]
        get
        {
            // Reimplemented token=0x0600416B nativeRVA=0x809B30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._hotObjectList;
        }
    }

    [Token(Token = "0x17000A3E")]
    public bool IsUnderbarrelWeaponPrefab
    {
        [Token(Token = "0x600416C")]
        [Address(RVA = "0x1D501C0", Offset = "0x1D4EBC0", VA = "0x181D501C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600416C token=0x600416C RVA=0x1D501C0"); }
    }

    [Token(Token = "0x17000A3F")]
    public new Renderer[] Renderers
    {
        [Token(Token = "0x600416D")]
        [Address(RVA = "0x1D50240", Offset = "0x1D4EC40", VA = "0x181D50240")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600416D token=0x600416D RVA=0x1D50240"); }
    }

    [Token(Token = "0x17000A40")]
    public float CurrentOverheat
    {
        [Token(Token = "0x600416E")]
        [Address(RVA = "0x1D50360", Offset = "0x1D4ED60", VA = "0x181D50360")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600416E token=0x600416E RVA=0x1D50360"); }
    }

    [Token(Token = "0x600416F")]
    [Address(RVA = "0x1D50520", Offset = "0x1D4EF20", VA = "0x181D50520")]
    public void RecalculateObjectInstanceRenderers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600416F token=0x600416F RVA=0x1D50520");
    }

    [Token(Token = "0x6004170")]
    [Address(RVA = "0x1D505D0", Offset = "0x1D4EFD0", VA = "0x181D505D0")]
    public void SetUnderbarrelFastAnimator(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004170 token=0x6004170 RVA=0x1D505D0");
    }

    [Token(Token = "0x6004171")]
    [Address(RVA = "0x1D506D0", Offset = "0x1D4F0D0", VA = "0x181D506D0")]
    public void ResetUnderbarrelFastAnimator(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004171 token=0x6004171 RVA=0x1D506D0");
    }

    [Token(Token = "0x6004172")]
    [Address(RVA = "0x1D50740", Offset = "0x1D4F140", VA = "0x181D50740")]
    public Transform Init(IPlayer player, bool parent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004172 token=0x6004172 RVA=0x1D50740");
    }

    [Token(Token = "0x6004173")]
    [Address(RVA = "0x1D50800", Offset = "0x1D4F200", VA = "0x181D50800")]
    public void InitMalfunctionState(Weapon weapon, bool hasPlayer, bool malfunctionKnown, out AmmoPoolObject ammoPoolObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004173 token=0x6004173 RVA=0x1D50800");
    }

    [Token(Token = "0x6004174")]
    [Address(RVA = "0x1D50EB0", Offset = "0x1D4F8B0", VA = "0x181D50EB0")]
    public void RevertMalfunctionState(Weapon weapon, bool hasPlayer, bool force = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004174 token=0x6004174 RVA=0x1D50EB0");
    }

    [Token(Token = "0x6004175")]
    [Address(RVA = "0x1D514E0", Offset = "0x1D4FEE0", VA = "0x181D514E0")]
    private void ResetAnimationEventsCache()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004175 token=0x6004175 RVA=0x1D514E0");
    }

    [Token(Token = "0x6004176")]
    [Address(RVA = "0x1D51640", Offset = "0x1D50040", VA = "0x181D51640")]
    public void InitHotObjects(Weapon weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004176 token=0x6004176 RVA=0x1D51640");
    }

    [Token(Token = "0x6004177")]
    [Address(RVA = "0x1D517B0", Offset = "0x1D501B0", VA = "0x181D517B0")]
    private Transform Parent([CanBeNull] IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004177 token=0x6004177 RVA=0x1D517B0");
    }

    [Token(Token = "0x6004178")]
    [Address(RVA = "0x1D51EF0", Offset = "0x1D508F0", VA = "0x181D51EF0")]
    private void SetupSpirit(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004178 token=0x6004178 RVA=0x1D51EF0");
    }

    [Token(Token = "0x6004179")]
    [Address(RVA = "0x1D51F90", Offset = "0x1D50990", VA = "0x181D51F90")]
    public void RebindAnimator(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004179 token=0x6004179 RVA=0x1D51F90");
    }

    [Token(Token = "0x600417A")]
    [Address(RVA = "0x1D52010", Offset = "0x1D50A10", VA = "0x181D52010")]
    private void BindAnimationEvents(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600417A token=0x600417A RVA=0x1D52010");
    }

    [Token(Token = "0x600417B")]
    [Address(RVA = "0x1D52230", Offset = "0x1D50C30", VA = "0x181D52230", Slot = "5")]
    protected override void ReturnToPool()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600417B token=0x600417B RVA=0x1D52230");
    }

    [Token(Token = "0x600417C")]
    [Address(RVA = "0x1D52900", Offset = "0x1D51300", VA = "0x181D52900")]
    private void ResetAnimator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600417C token=0x600417C RVA=0x1D52900");
    }

    [Token(Token = "0x600417D")]
    [Address(RVA = "0x1D52990", Offset = "0x1D51390", VA = "0x181D52990")]
    public void ResetStatesToDefault(bool onReturnToPool = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600417D token=0x600417D RVA=0x1D52990");
    }

    [Token(Token = "0x600417E")]
    [Address(RVA = "0x1D52E90", Offset = "0x1D51890", VA = "0x181D52E90", Slot = "7")]
    public override void OnCreatePoolRoleModel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600417E token=0x600417E RVA=0x1D52E90");
    }

    [Token(Token = "0x600417F")]
    public override void OnCreatePoolObject<TAssetPoolObject>([CanBeNull] AbstractAssetsPool<TAssetPoolObject> assetsPoolParent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600417F token=0x600417F RVA=unavailable");
    }

    [Token(Token = "0x6004180")]
    public override void InheritRoleModelData<TAssetPoolObject>(TAssetPoolObject roleModel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004180 token=0x6004180 RVA=unavailable");
    }

    [Token(Token = "0x6004181")]
    [Address(RVA = "0x1D53000", Offset = "0x1D51A00", VA = "0x181D53000")]
    private void CreateObjectInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004181 token=0x6004181 RVA=0x1D53000");
    }

    [Token(Token = "0x6004182")]
    [Address(RVA = "0x1D537A0", Offset = "0x1D521A0", VA = "0x181D537A0", Slot = "11")]
    protected virtual void CacheInternalObjects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004182 token=0x6004182 RVA=0x1D537A0");
    }

    [Token(Token = "0x6004183")]
    [Address(RVA = "0x1D53B60", Offset = "0x1D52560", VA = "0x181D53B60")]
    private void ReInitHotObjects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004183 token=0x6004183 RVA=0x1D53B60");
    }

    [Token(Token = "0x6004184")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void ReInitVolumetricLights()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004184 token=0x6004184 RVA=0x6C2000");
    }

    [Token(Token = "0x6004185")]
    [Address(RVA = "0x1D53BF0", Offset = "0x1D525F0", VA = "0x181D53BF0")]
    private void ResetHotObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004185 token=0x6004185 RVA=0x1D53BF0");
    }

    [Token(Token = "0x6004186")]
    [Address(RVA = "0x1D53D50", Offset = "0x1D52750", VA = "0x181D53D50")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004186 token=0x6004186 RVA=0x1D53D50");
    }

    [Token(Token = "0x6004187")]
    [Address(RVA = "0x1D53DC0", Offset = "0x1D527C0", VA = "0x181D53DC0")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004187 token=0x6004187 RVA=0x1D53DC0");
    }

    [Token(Token = "0x6004188")]
    [Address(RVA = "0x1D53E30", Offset = "0x1D52830", VA = "0x181D53E30")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004188 token=0x6004188 RVA=0x1D53E30");
    }

    [Token(Token = "0x6004189")]
    [Address(RVA = "0x1D541F0", Offset = "0x1D52BF0", VA = "0x181D541F0")]
    public void UpdateAnimatorHierarchy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004189 token=0x6004189 RVA=0x1D541F0");
    }

    [Token(Token = "0x600418A")]
    [Address(RVA = "0x1D54250", Offset = "0x1D52C50", VA = "0x181D54250")]
    public WeaponPrefab()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600418A token=0x600418A RVA=0x1D54250");
    }

    [Token(Token = "0x600418B")]
    [Address(RVA = "0x809620", Offset = "0x808020", VA = "0x180809620")]
    [CompilerGenerated]
    private IAnimator _003CParent_003Eb__83_0()
    {
        // Reimplemented token=0x0600418B nativeRVA=0x809620.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._animator;
    }
}
