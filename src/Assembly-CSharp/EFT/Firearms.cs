// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.Animations;
using EFT.AssetsManager;
using EFT.InventoryLogic;
using EFT.StreamingAnimatorSystem;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001B72")]
public sealed class Firearms : ObjectInHands, IShellCollisionListener
{
    [Serializable]
    [Token(Token = "0x2001B73")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4009FAF")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4009FB0")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Slot, bool> _003C_003E9__51_0;

        [Token(Token = "0x4009FB1")]
        [FieldOffset(Offset = "0x10")]
        public static Func<ContainerCollection, IEnumerable<IContainer>> _003C_003E9__89_0;

        [Token(Token = "0x600B3A7")]
        [Address(RVA = "0x852450", Offset = "0x850E50", VA = "0x180852450")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3A7 token=0x600B3A7 RVA=0x852450");
        }

        [Token(Token = "0x600B3A8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3A8 token=0x600B3A8 RVA=0x6C2000");
        }

        [Token(Token = "0x600B3A9")]
        [Address(RVA = "0x8524F0", Offset = "0x850EF0", VA = "0x1808524F0")]
        internal bool _003CUpdateTacticalComboAndFlashlightVisualControllers_003Eb__51_0(Slot slot)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3A9 token=0x600B3A9 RVA=0x8524F0");
        }

        [Token(Token = "0x600B3AA")]
        [Address(RVA = "0x852580", Offset = "0x850F80", VA = "0x180852580")]
        internal IEnumerable<IContainer> _003CRemoveMod_003Eb__89_0(ContainerCollection x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3AA token=0x600B3AA RVA=0x852580");
        }
    }

    [Token(Token = "0x2001B74")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass89_0
    {
        [Token(Token = "0x4009FB2")]
        [FieldOffset(Offset = "0x10")]
        public RainCondensator[] rainCondensators;

        [Token(Token = "0x600B3AB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass89_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3AB token=0x600B3AB RVA=0x6C2000");
        }

        [Token(Token = "0x600B3AC")]
        [Address(RVA = "0x8525B0", Offset = "0x850FB0", VA = "0x1808525B0")]
        internal bool _003CRemoveMod_003Eb__1(RainCondensator x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3AC token=0x600B3AC RVA=0x8525B0");
        }
    }

    [Token(Token = "0x2001B75")]
    [CompilerGenerated]
    private sealed class _003CSpawnAllShells_003Ed__73 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4009FB3")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4009FB4")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4009FB5")]
        [FieldOffset(Offset = "0x20")]
        public Firearms _003C_003E4__this;

        [Token(Token = "0x4009FB6")]
        [FieldOffset(Offset = "0x28")]
        public Vector3 playerVelocity;

        [Token(Token = "0x17001ACD")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600B3B0")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3B0 token=0x600B3B0 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001ACE")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600B3B2")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3B2 token=0x600B3B2 RVA=0x765DD0"); }
        }

        [Token(Token = "0x600B3AD")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CSpawnAllShells_003Ed__73(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3AD token=0x600B3AD RVA=0x6C2010");
        }

        [Token(Token = "0x600B3AE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3AE token=0x600B3AE RVA=0x6C2000");
        }

        [Token(Token = "0x600B3AF")]
        [Address(RVA = "0x852600", Offset = "0x851000", VA = "0x180852600", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3AF token=0x600B3AF RVA=0x852600");
        }

        [Token(Token = "0x600B3B1")]
        [Address(RVA = "0x8529A0", Offset = "0x8513A0", VA = "0x1808529A0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3B1 token=0x600B3B1 RVA=0x8529A0");
        }
    }

    [Token(Token = "0x2001B76")]
    [CompilerGenerated]
    private sealed class _003CSpawnMisfiredCartridge_003Ed__74 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4009FB7")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4009FB8")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4009FB9")]
        [FieldOffset(Offset = "0x20")]
        public Firearms _003C_003E4__this;

        [Token(Token = "0x4009FBA")]
        [FieldOffset(Offset = "0x28")]
        public Vector3 playerVelocity;

        [Token(Token = "0x4009FBB")]
        [FieldOffset(Offset = "0x38")]
        private AmmoPoolObject _003Cshell_003E5__2;

        [Token(Token = "0x17001ACF")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600B3B6")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3B6 token=0x600B3B6 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001AD0")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600B3B8")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3B8 token=0x600B3B8 RVA=0x765DD0"); }
        }

        [Token(Token = "0x600B3B3")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CSpawnMisfiredCartridge_003Ed__74(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3B3 token=0x600B3B3 RVA=0x6C2010");
        }

        [Token(Token = "0x600B3B4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3B4 token=0x600B3B4 RVA=0x6C2000");
        }

        [Token(Token = "0x600B3B5")]
        [Address(RVA = "0x8529E0", Offset = "0x8513E0", VA = "0x1808529E0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3B5 token=0x600B3B5 RVA=0x8529E0");
        }

        [Token(Token = "0x600B3B7")]
        [Address(RVA = "0x852F30", Offset = "0x851930", VA = "0x180852F30", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3B7 token=0x600B3B7 RVA=0x852F30");
        }
    }

    [Token(Token = "0x2001B77")]
    [CompilerGenerated]
    private sealed class _003CSpawnShell_003Ed__72 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4009FBC")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4009FBD")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4009FBE")]
        [FieldOffset(Offset = "0x20")]
        public Firearms _003C_003E4__this;

        [Token(Token = "0x4009FBF")]
        [FieldOffset(Offset = "0x28")]
        public int shellPortIndex;

        [Token(Token = "0x4009FC0")]
        [FieldOffset(Offset = "0x2C")]
        public Vector3 playerVelocity;

        [Token(Token = "0x4009FC1")]
        [FieldOffset(Offset = "0x38")]
        private AmmoPoolObject _003Cshell_003E5__2;

        [Token(Token = "0x17001AD1")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600B3BC")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3BC token=0x600B3BC RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001AD2")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600B3BE")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3BE token=0x600B3BE RVA=0x765DD0"); }
        }

        [Token(Token = "0x600B3B9")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CSpawnShell_003Ed__72(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3B9 token=0x600B3B9 RVA=0x6C2010");
        }

        [Token(Token = "0x600B3BA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3BA token=0x600B3BA RVA=0x6C2000");
        }

        [Token(Token = "0x600B3BB")]
        [Address(RVA = "0x852F70", Offset = "0x851970", VA = "0x180852F70", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3BB token=0x600B3BB RVA=0x852F70");
        }

        [Token(Token = "0x600B3BD")]
        [Address(RVA = "0x8531C0", Offset = "0x851BC0", VA = "0x1808531C0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3BD token=0x600B3BD RVA=0x8531C0");
        }
    }

    [Token(Token = "0x4009F93")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private Action<ESmoothScopeState> m_OnSmoothScopeStateChanged;

    [Token(Token = "0x4009F94")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private Action<float> m_OnSmoothSensetivityChange;

    [Token(Token = "0x4009F95")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private Action<SightComponent, float> m_OnSmoothScopeZoomValueChanged;

    [Token(Token = "0x4009F96")]
    public const string SHELLPORT_TRANSFORM_NAME = "shellport";

    [Token(Token = "0x4009F97")]
    public const string PATRON_IN_WEAPON_TRANSFORM_NAME = "patron_in_weapon";

    [Token(Token = "0x4009F98")]
    private const string SHELL_SOUND_KEY = "shell_sound";

    [Token(Token = "0x4009F99")]
    [FieldOffset(Offset = "0x50")]
    private FirearmsEffects _firstWeaponEffects;

    [Token(Token = "0x4009F9A")]
    [FieldOffset(Offset = "0x58")]
    private readonly List<SightView> _sightViews;

    [Token(Token = "0x4009F9B")]
    [FieldOffset(Offset = "0x60")]
    private List<Transform> _shellPortsTransforms;

    [Token(Token = "0x4009F9C")]
    [FieldOffset(Offset = "0x68")]
    private Transform[] _patronInWeaponTransforms;

    [Token(Token = "0x4009F9D")]
    [FieldOffset(Offset = "0x70")]
    private AmmoPoolObject[] _ammoObjectInWeapon;

    [Token(Token = "0x4009F9E")]
    [FieldOffset(Offset = "0x78")]
    private TacticalComboVisualController[] _tacticalComboVisualControllers;

    [Token(Token = "0x4009F9F")]
    [FieldOffset(Offset = "0x80")]
    private SightModVisualControllers[] _sightModVisualControllers;

    [Token(Token = "0x4009FA0")]
    [FieldOffset(Offset = "0x88")]
    private LauncherViauslController[] _launcherViauslControllers;

    [Token(Token = "0x4009FA1")]
    [FieldOffset(Offset = "0x90")]
    private BipodViewController _bipodViewController;

    [Token(Token = "0x4009FA2")]
    [FieldOffset(Offset = "0x98")]
    private List<AmmoPoolObject> _spawnShells;

    [Token(Token = "0x4009FA3")]
    [FieldOffset(Offset = "0xA0")]
    private Transform _weaponHierarchy;

    [Token(Token = "0x4009FA4")]
    [FieldOffset(Offset = "0xA8")]
    private WaitForEndOfFrame _waitForEndOfFrame;

    [Token(Token = "0x4009FA5")]
    [FieldOffset(Offset = "0xB0")]
    private int _chambersCount;

    [Token(Token = "0x4009FA6")]
    [FieldOffset(Offset = "0xB4")]
    private bool _multiBarrelWeapon;

    [Token(Token = "0x4009FA7")]
    [FieldOffset(Offset = "0xB5")]
    private bool _isUnderbarrelWeapon;

    [Token(Token = "0x4009FA8")]
    [FieldOffset(Offset = "0xB8")]
    private Vector3 _initialShellPortPosition;

    [Token(Token = "0x4009FA9")]
    [FieldOffset(Offset = "0xC8")]
    private AmmoPoolObject[] _shellsInShellPort;

    [Token(Token = "0x4009FAA")]
    [FieldOffset(Offset = "0xD0")]
    private List<RainCondensator> _rainCondensators;

    [Token(Token = "0x4009FAB")]
    [FieldOffset(Offset = "0xD8")]
    private BifacialTransform _fireport;

    [Token(Token = "0x4009FAC")]
    [FieldOffset(Offset = "0xE0")]
    [CompilerGenerated]
    private Player Player__BackingField;

    [Token(Token = "0x4009FAD")]
    [FieldOffset(Offset = "0xE8")]
    private ShellExtractionData _shellExtractionData;

    [Token(Token = "0x4009FAE")]
    [FieldOffset(Offset = "0xF0")]
    private Dictionary<Transform, IStreamingAnimator> _streamingAnimators;

    [Token(Token = "0x17001AC8")]
    private static WeaponSounds SoundsPrefab
    {
        [Token(Token = "0x600B368")]
        [Address(RVA = "0x84A210", Offset = "0x848C10", VA = "0x18084A210")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B368 token=0x600B368 RVA=0x84A210"); }
    }

    [Token(Token = "0x17001AC9")]
    public TacticalComboVisualController[] TacticalComboVisualControllers
    {
        [Token(Token = "0x600B369")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
        get
        {
            // Reimplemented token=0x0600B369 nativeRVA=0x722900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._tacticalComboVisualControllers;
        }
    }

    [Token(Token = "0x17001ACA")]
    public Player Player
    {
        [Token(Token = "0x600B36A")]
        [Address(RVA = "0x722E50", Offset = "0x721850", VA = "0x180722E50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B36A nativeRVA=0x722E50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Player__BackingField;
        }
        [Token(Token = "0x600B36B")]
        [Address(RVA = "0x722E60", Offset = "0x721860", VA = "0x180722E60")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B36B token=0x600B36B RVA=0x722E60"); }
    }

    [Token(Token = "0x17001ACB")]
    public FirearmsEffects FirearmsEffects
    {
        [Token(Token = "0x600B36C")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        get
        {
            // Reimplemented token=0x0600B36C nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._firstWeaponEffects;
        }
    }

    [Token(Token = "0x17001ACC")]
    public BipodViewController BipodViewController
    {
        [Token(Token = "0x600B36E")]
        [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30")]
        get
        {
            // Reimplemented token=0x0600B36E nativeRVA=0x702D30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._bipodViewController;
        }
    }

    [Token(Token = "0x140001DA")]
    public event Action<ESmoothScopeState> OnSmoothScopeStateChanged
    {
        [Token(Token = "0x600B362")]
        [Address(RVA = "0x849BB0", Offset = "0x8485B0", VA = "0x180849BB0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B362 token=0x600B362 RVA=0x849BB0"); }
        [Token(Token = "0x600B363")]
        [Address(RVA = "0x849CC0", Offset = "0x8486C0", VA = "0x180849CC0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B363 token=0x600B363 RVA=0x849CC0"); }
    }

    [Token(Token = "0x140001DB")]
    public event Action<float> OnSmoothSensetivityChange
    {
        [Token(Token = "0x600B364")]
        [Address(RVA = "0x849DD0", Offset = "0x8487D0", VA = "0x180849DD0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B364 token=0x600B364 RVA=0x849DD0"); }
        [Token(Token = "0x600B365")]
        [Address(RVA = "0x849EE0", Offset = "0x8488E0", VA = "0x180849EE0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B365 token=0x600B365 RVA=0x849EE0"); }
    }

    [Token(Token = "0x140001DC")]
    public event Action<SightComponent, float> OnSmoothScopeZoomValueChanged
    {
        [Token(Token = "0x600B366")]
        [Address(RVA = "0x849FF0", Offset = "0x8489F0", VA = "0x180849FF0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B366 token=0x600B366 RVA=0x849FF0"); }
        [Token(Token = "0x600B367")]
        [Address(RVA = "0x84A100", Offset = "0x848B00", VA = "0x18084A100")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B367 token=0x600B367 RVA=0x84A100"); }
    }

    [Token(Token = "0x600B36D")]
    [Address(RVA = "0x84A280", Offset = "0x848C80", VA = "0x18084A280")]
    public GameObject[] MuzzleTransforms()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B36D token=0x600B36D RVA=0x84A280");
    }

    [Token(Token = "0x600B36F")]
    [Address(RVA = "0x84A4A0", Offset = "0x848EA0", VA = "0x18084A4A0", Slot = "15")]
    public override void OnCreatePoolObject(AssetPoolObject assetPoolObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B36F token=0x600B36F RVA=0x84A4A0");
    }

    [Token(Token = "0x600B370")]
    [Address(RVA = "0x84A900", Offset = "0x849300", VA = "0x18084A900", Slot = "12")]
    public override void AfterGetFromPoolInit(
        ProceduralWeaponAnimation proceduralWeaponAnimation,
        ContainerCollectionView containerCollectionView,
        bool isYourPlayer
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B370 token=0x600B370 RVA=0x84A900");
    }

    [Token(Token = "0x600B371")]
    [Address(RVA = "0x84AB80", Offset = "0x849580", VA = "0x18084AB80")]
    public void InitStreamingAnimators()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B371 token=0x600B371 RVA=0x84AB80");
    }

    [Token(Token = "0x600B372")]
    [Address(RVA = "0x84B2E0", Offset = "0x849CE0", VA = "0x18084B2E0", Slot = "17")]
    public override void OnReturnToPool(AssetPoolObject assetPoolObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B372 token=0x600B372 RVA=0x84B2E0");
    }

    [Token(Token = "0x600B373")]
    [Address(RVA = "0x84B6C0", Offset = "0x84A0C0", VA = "0x18084B6C0")]
    public void SetFireport(BifacialTransform fireport)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B373 token=0x600B373 RVA=0x84B6C0");
    }

    [Token(Token = "0x600B374")]
    [Address(RVA = "0x84B720", Offset = "0x84A120", VA = "0x18084B720")]
    private void UpdateTacticalComboAndFlashlightVisualControllers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B374 token=0x600B374 RVA=0x84B720");
    }

    [Token(Token = "0x600B375")]
    [Address(RVA = "0x84B9A0", Offset = "0x84A3A0", VA = "0x18084B9A0")]
    private void SetupShellPortTransform()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B375 token=0x600B375 RVA=0x84B9A0");
    }

    [Token(Token = "0x600B376")]
    [Address(RVA = "0x84BC70", Offset = "0x84A670", VA = "0x18084BC70")]
    private void SetupPatronInWeaponTransform()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B376 token=0x600B376 RVA=0x84BC70");
    }

    [Token(Token = "0x600B377")]
    [Address(RVA = "0x84C200", Offset = "0x84AC00", VA = "0x18084C200")]
    private bool IsPatronVisible()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B377 token=0x600B377 RVA=0x84C200");
    }

    [Token(Token = "0x600B378")]
    [Address(RVA = "0x84C3E0", Offset = "0x84ADE0", VA = "0x18084C3E0")]
    private bool IsShellVisible()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B378 token=0x600B378 RVA=0x84C3E0");
    }

    [Token(Token = "0x600B379")]
    [Address(RVA = "0x84C5B0", Offset = "0x84AFB0", VA = "0x18084C5B0")]
    public void SetRoundIntoWeapon(Ammo ammo, int chamberNumber = 0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B379 token=0x600B379 RVA=0x84C5B0");
    }

    [Token(Token = "0x600B37A")]
    [Address(RVA = "0x84C8A0", Offset = "0x84B2A0", VA = "0x18084C8A0")]
    public bool HasPatronInWeapon(int chamberNumber = 0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B37A token=0x600B37A RVA=0x84C8A0");
    }

    [Token(Token = "0x600B37B")]
    [Address(RVA = "0x84C9A0", Offset = "0x84B3A0", VA = "0x18084C9A0")]
    public bool HasShellInWeapon(int chamberNumber = 0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B37B token=0x600B37B RVA=0x84C9A0");
    }

    [Token(Token = "0x600B37C")]
    [Address(RVA = "0x84C9B0", Offset = "0x84B3B0", VA = "0x18084C9B0")]
    public bool DestroyPatronInWeapon(int chamberNumber = 0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B37C token=0x600B37C RVA=0x84C9B0");
    }

    [Token(Token = "0x600B37D")]
    [Address(RVA = "0x84CB30", Offset = "0x84B530", VA = "0x18084CB30")]
    public void DestroyAllPatronsInWeapon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B37D token=0x600B37D RVA=0x84CB30");
    }

    [Token(Token = "0x600B37E")]
    [Address(RVA = "0x84CCD0", Offset = "0x84B6D0", VA = "0x18084CCD0")]
    public void MoveAmmoFromChamberToShellPort(bool ammoIsUsed, int chamberIndex = 0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B37E token=0x600B37E RVA=0x84CCD0");
    }

    [Token(Token = "0x600B37F")]
    [Address(RVA = "0x84CE20", Offset = "0x84B820", VA = "0x18084CE20")]
    public void CreatePatronInShellPort(Ammo ammo, int chamberIndex = 0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B37F token=0x600B37F RVA=0x84CE20");
    }

    [Token(Token = "0x600B380")]
    [Address(RVA = "0x84CE80", Offset = "0x84B880", VA = "0x18084CE80")]
    public void SetPatronInShellPort(AmmoPoolObject ammoObject, int shellTransformIndex = 0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B380 token=0x600B380 RVA=0x84CE80");
    }

    [Token(Token = "0x600B381")]
    [Address(RVA = "0x84D090", Offset = "0x84BA90", VA = "0x18084D090")]
    public void RemoveAllShells()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B381 token=0x600B381 RVA=0x84D090");
    }

    [Token(Token = "0x600B382")]
    [Address(RVA = "0x84D250", Offset = "0x84BC50", VA = "0x18084D250")]
    public void RemoveShellInWeapon(int shellIndex = 0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B382 token=0x600B382 RVA=0x84D250");
    }

    [Token(Token = "0x600B383")]
    [Address(RVA = "0x84D290", Offset = "0x84BC90", VA = "0x18084D290")]
    private void DestroyShellInWeapon(int shellIndex = 0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B383 token=0x600B383 RVA=0x84D290");
    }

    [Token(Token = "0x600B384")]
    [Address(RVA = "0x84D400", Offset = "0x84BE00", VA = "0x18084D400")]
    public void RemovePatronInWeapon(int chamberIndex = 0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B384 token=0x600B384 RVA=0x84D400");
    }

    [Token(Token = "0x600B385")]
    [Address(RVA = "0x84D440", Offset = "0x84BE40", VA = "0x18084D440")]
    public void SetupPatronInWeaponForJam(int chamberNumber = 0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B385 token=0x600B385 RVA=0x84D440");
    }

    [Token(Token = "0x600B386")]
    [Address(RVA = "0x84D560", Offset = "0x84BF60", VA = "0x18084D560")]
    public void SetVisiblePatronInWeapon(bool visible, int chamberNumber = 0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B386 token=0x600B386 RVA=0x84D560");
    }

    [Token(Token = "0x600B387")]
    [Address(RVA = "0x84D6A0", Offset = "0x84C0A0", VA = "0x18084D6A0")]
    public void ThrowPatronAsLoot(Item patron, IPlayer player, string source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B387 token=0x600B387 RVA=0x84D6A0");
    }

    [Token(Token = "0x600B388")]
    [Address(RVA = "0x84DEC0", Offset = "0x84C8C0", VA = "0x18084DEC0", Slot = "22")]
    public void InvokeShellCollision(Vector3 position, BaseBallistic.ESurfaceSound material, ECaliber caliber)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B388 token=0x600B388 RVA=0x84DEC0");
    }

    [Token(Token = "0x600B389")]
    [Address(RVA = "0x84DEF0", Offset = "0x84C8F0", VA = "0x18084DEF0")]
    [IteratorStateMachine(typeof(_003CSpawnShell_003Ed__72))]
    private IEnumerator SpawnShell(Vector3 playerVelocity, int shellPortIndex = 0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B389 token=0x600B389 RVA=0x84DEF0");
    }

    [Token(Token = "0x600B38A")]
    [Address(RVA = "0x84DFC0", Offset = "0x84C9C0", VA = "0x18084DFC0")]
    [IteratorStateMachine(typeof(_003CSpawnAllShells_003Ed__73))]
    private IEnumerator SpawnAllShells(Vector3 playerVelocity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B38A token=0x600B38A RVA=0x84DFC0");
    }

    [Token(Token = "0x600B38B")]
    [Address(RVA = "0x84E070", Offset = "0x84CA70", VA = "0x18084E070")]
    [IteratorStateMachine(typeof(_003CSpawnMisfiredCartridge_003Ed__74))]
    private IEnumerator SpawnMisfiredCartridge(Vector3 playerVelocity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B38B token=0x600B38B RVA=0x84E070");
    }

    [Token(Token = "0x600B38C")]
    [Address(RVA = "0x84E120", Offset = "0x84CB20", VA = "0x18084E120")]
    public void StartSpawnShell(Vector3 playerVelocity, int shellPortIndex = 0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B38C token=0x600B38C RVA=0x84E120");
    }

    [Token(Token = "0x600B38D")]
    [Address(RVA = "0x84E210", Offset = "0x84CC10", VA = "0x18084E210")]
    public void StartSpawnAllShells(Vector3 playerVelocity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B38D token=0x600B38D RVA=0x84E210");
    }

    [Token(Token = "0x600B38E")]
    [Address(RVA = "0x84E300", Offset = "0x84CD00", VA = "0x18084E300")]
    public void StartSpawnMisfiredCartridge(Vector3 playerVelocity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B38E token=0x600B38E RVA=0x84E300");
    }

    [Token(Token = "0x600B38F")]
    [Address(RVA = "0x84E3F0", Offset = "0x84CDF0", VA = "0x18084E3F0")]
    private AmmoPoolObject SpawnExtractingCartridge(Vector3 playerVelocity, AmmoPoolObject shell)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B38F token=0x600B38F RVA=0x84E3F0");
    }

    [Token(Token = "0x600B390")]
    [Address(RVA = "0x84E7C0", Offset = "0x84D1C0", VA = "0x18084E7C0")]
    public void SpawnShellAfterJam(int chamberNumber = 0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B390 token=0x600B390 RVA=0x84E7C0");
    }

    [Token(Token = "0x600B391")]
    [Address(RVA = "0x84ED00", Offset = "0x84D700", VA = "0x18084ED00")]
    private void UseGameObjectForShellExtraction(Vector3 force, Vector3 torque, AmmoPoolObject shell, Vector3 parentForce)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B391 token=0x600B391 RVA=0x84ED00");
    }

    [Token(Token = "0x600B392")]
    [Address(RVA = "0x84EF00", Offset = "0x84D900", VA = "0x18084EF00")]
    private void PlayShellSound(Vector3 position, BaseBallistic.ESurfaceSound material, ECaliber caliber)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B392 token=0x600B392 RVA=0x84EF00");
    }

    [Token(Token = "0x600B393")]
    [Address(RVA = "0x84F650", Offset = "0x84E050", VA = "0x18084F650")]
    private static AmmoPoolObject SpawnItemObject(Item ammo, IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B393 token=0x600B393 RVA=0x84F650");
    }

    [Token(Token = "0x600B394")]
    [Address(RVA = "0x84F8B0", Offset = "0x84E2B0", VA = "0x18084F8B0")]
    public static void ParentShellToTransform(GameObject shell, Transform shellParent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B394 token=0x600B394 RVA=0x84F8B0");
    }

    [Token(Token = "0x600B395")]
    [Address(RVA = "0x84FF20", Offset = "0x84E920", VA = "0x18084FF20")]
    public void PlayShotEffects(bool isVisible, float sqrCameraDistance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B395 token=0x600B395 RVA=0x84FF20");
    }

    [Token(Token = "0x600B396")]
    [Address(RVA = "0x84FF40", Offset = "0x84E940", VA = "0x18084FF40")]
    public void PlayLauncherEffects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B396 token=0x600B396 RVA=0x84FF40");
    }

    [Token(Token = "0x600B397")]
    [Address(RVA = "0x850070", Offset = "0x84EA70", VA = "0x180850070")]
    public void UpdateScopes(bool isAdd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B397 token=0x600B397 RVA=0x850070");
    }

    [Token(Token = "0x600B398")]
    [Address(RVA = "0x8501F0", Offset = "0x84EBF0", VA = "0x1808501F0", Slot = "13")]
    public override void SetPointOfView(EPointOfView pointOfView)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B398 token=0x600B398 RVA=0x8501F0");
    }

    [Token(Token = "0x600B399")]
    [Address(RVA = "0x8503B0", Offset = "0x84EDB0", VA = "0x1808503B0")]
    public void SetupMod(Slot slot, GameObject modObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B399 token=0x600B399 RVA=0x8503B0");
    }

    [Token(Token = "0x600B39A")]
    [Address(RVA = "0x8509F0", Offset = "0x84F3F0", VA = "0x1808509F0")]
    public void RemoveMod(Slot slot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B39A token=0x600B39A RVA=0x8509F0");
    }

    [Token(Token = "0x600B39B")]
    [Address(RVA = "0x851450", Offset = "0x84FE50", VA = "0x180851450")]
    public void SetAiming(bool aim)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B39B token=0x600B39B RVA=0x851450");
    }

    [Token(Token = "0x600B39C")]
    [Address(RVA = "0x8514A0", Offset = "0x84FEA0", VA = "0x1808514A0")]
    private void UpdateModsVisualControllers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B39C token=0x600B39C RVA=0x8514A0");
    }

    [Token(Token = "0x600B39D")]
    [Address(RVA = "0x851960", Offset = "0x850360", VA = "0x180851960")]
    private void SmoothScopeZoomValueChanged(SightComponent sightComponent, float scopeZoomValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B39D token=0x600B39D RVA=0x851960");
    }

    [Token(Token = "0x600B39E")]
    [Address(RVA = "0x851980", Offset = "0x850380", VA = "0x180851980")]
    public Transform GetModTransform(EWeaponModType modType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B39E token=0x600B39E RVA=0x851980");
    }

    [Token(Token = "0x600B39F")]
    [Address(RVA = "0x851A50", Offset = "0x850450", VA = "0x180851A50")]
    public void UpdateBeams()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B39F token=0x600B39F RVA=0x851A50");
    }

    [Token(Token = "0x600B3A0")]
    [Address(RVA = "0x851BB0", Offset = "0x8505B0", VA = "0x180851BB0")]
    public void ValidateScopeSmoothZoomUpdate(bool enableUpdate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3A0 token=0x600B3A0 RVA=0x851BB0");
    }

    [Token(Token = "0x600B3A1")]
    [Address(RVA = "0x851C40", Offset = "0x850640", VA = "0x180851C40")]
    public void UpdateScopesMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3A1 token=0x600B3A1 RVA=0x851C40");
    }

    [Token(Token = "0x600B3A2")]
    [Address(RVA = "0x851EB0", Offset = "0x8508B0", VA = "0x180851EB0")]
    public void OpticCalibrationSwitchUp()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3A2 token=0x600B3A2 RVA=0x851EB0");
    }

    [Token(Token = "0x600B3A3")]
    [Address(RVA = "0x851F10", Offset = "0x850910", VA = "0x180851F10")]
    public void OpticCalibrationSwitchDown()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3A3 token=0x600B3A3 RVA=0x851F10");
    }

    [Token(Token = "0x600B3A4")]
    [Address(RVA = "0x851F70", Offset = "0x850970", VA = "0x180851F70", Slot = "21")]
    public override void OnWeaponInit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3A4 token=0x600B3A4 RVA=0x851F70");
    }

    [Token(Token = "0x600B3A5")]
    [Address(RVA = "0x851F90", Offset = "0x850990", VA = "0x180851F90")]
    public void ModFinallyRemoved(Slot slot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3A5 token=0x600B3A5 RVA=0x851F90");
    }

    [Token(Token = "0x600B3A6")]
    [Address(RVA = "0x852050", Offset = "0x850A50", VA = "0x180852050")]
    public Firearms()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3A6 token=0x600B3A6 RVA=0x852050");
    }
}
