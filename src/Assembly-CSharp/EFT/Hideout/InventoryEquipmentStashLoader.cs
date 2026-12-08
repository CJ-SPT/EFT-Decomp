// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Diz.DependencyManager;
using EFT.Customization;
using EFT.InventoryLogic;
using EFT.UI;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Hideout;

[Token(Token = "0x200262F")]
public sealed class InventoryEquipmentStashLoader
{
    [Serializable]
    [Token(Token = "0x2002630")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400D669")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400D66A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Action<GameObject> _003C_003E9__15_0;

        [Token(Token = "0x400D66B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<ResourceKey, bool> _003C_003E9__17_1;

        [Token(Token = "0x400D66C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<ResourceKey, string> _003C_003E9__17_2;

        [Token(Token = "0x400D66D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Func<string, bool> _003C_003E9__17_4;

        [Token(Token = "0x600EFBA")]
        [Address(RVA = "0xD8F040", Offset = "0xD8DA40", VA = "0x180D8F040")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFBA token=0x600EFBA RVA=0xD8F040");
        }

        [Token(Token = "0x600EFBB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFBB token=0x600EFBB RVA=0x6C2000");
        }

        [Token(Token = "0x600EFBC")]
        [Address(RVA = "0xD8F0E0", Offset = "0xD8DAE0", VA = "0x180D8F0E0")]
        internal void _003CLoad_003Eb__15_0(GameObject go)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFBC token=0x600EFBC RVA=0xD8F0E0");
        }

        [Token(Token = "0x600EFBD")]
        [Address(RVA = "0xD8F1B0", Offset = "0xD8DBB0", VA = "0x180D8F1B0")]
        internal bool _003CLoadBundles_003Eb__17_1(ResourceKey x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFBD token=0x600EFBD RVA=0xD8F1B0");
        }

        [Token(Token = "0x600EFBE")]
        [Address(RVA = "0x9381A0", Offset = "0x936BA0", VA = "0x1809381A0")]
        internal string _003CLoadBundles_003Eb__17_2(ResourceKey x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFBE token=0x600EFBE RVA=0x9381A0");
        }

        [Token(Token = "0x600EFBF")]
        [Address(RVA = "0xD8F200", Offset = "0xD8DC00", VA = "0x180D8F200")]
        internal bool _003CLoadBundles_003Eb__17_4(string x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFBF token=0x600EFBF RVA=0xD8F200");
        }
    }

    [Token(Token = "0x2002631")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass17_0
    {
        [Token(Token = "0x400D66E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public CustomizationSolver solver;

        [Token(Token = "0x600EFC0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass17_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFC0 token=0x600EFC0 RVA=0x6C2000");
        }

        [Token(Token = "0x600EFC1")]
        [Address(RVA = "0xD8F220", Offset = "0xD8DC20", VA = "0x180D8F220")]
        internal ResourceKey _003CLoadBundles_003Eb__0(CustomizationSuite x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFC1 token=0x600EFC1 RVA=0xD8F220");
        }

        [Token(Token = "0x600EFC2")]
        [Address(RVA = "0xD8F290", Offset = "0xD8DC90", VA = "0x180D8F290")]
        internal string _003CLoadBundles_003Eb__3(CustomizationSuite x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFC2 token=0x600EFC2 RVA=0xD8F290");
        }
    }

    [Token(Token = "0x2002632")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass19_0
    {
        [Token(Token = "0x400D66F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string savedMannequinLowerSuitItemId;

        [Token(Token = "0x600EFC3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass19_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFC3 token=0x600EFC3 RVA=0x6C2000");
        }

        [Token(Token = "0x600EFC4")]
        [Address(RVA = "0xD8F310", Offset = "0xD8DD10", VA = "0x180D8F310")]
        internal bool _003CGetSelectedLowerSuit_003Eb__0(CustomizationSuite s)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFC4 token=0x600EFC4 RVA=0xD8F310");
        }
    }

    [Token(Token = "0x2002633")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass21_0
    {
        [Token(Token = "0x400D670")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public MongoID? selectedPoseItemId;

        [Token(Token = "0x600EFC5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass21_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFC5 token=0x600EFC5 RVA=0x6C2000");
        }

        [Token(Token = "0x600EFC6")]
        [Address(RVA = "0xD8F3B0", Offset = "0xD8DDB0", VA = "0x180D8F3B0")]
        internal bool _003CGetSelectedMannequinPose_003Eb__0(CustomizationHideoutMannequinPose availablePose)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFC6 token=0x600EFC6 RVA=0xD8F3B0");
        }
    }

    [Token(Token = "0x2002634")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass27_0
    {
        [Token(Token = "0x400D671")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string itemId;

        [Token(Token = "0x600EFC7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass27_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFC7 token=0x600EFC7 RVA=0x6C2000");
        }

        [Token(Token = "0x600EFC8")]
        [Address(RVA = "0xD8F4D0", Offset = "0xD8DED0", VA = "0x180D8F4D0")]
        internal bool _003CUpdateMannequinSuit_003Eb__0(CustomizationSuite s)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFC8 token=0x600EFC8 RVA=0xD8F4D0");
        }

        [Token(Token = "0x600EFC9")]
        [Address(RVA = "0xD8F5F0", Offset = "0xD8DFF0", VA = "0x180D8F5F0")]
        internal bool _003CUpdateMannequinSuit_003Eb__1(CustomizationSuite s)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFC9 token=0x600EFC9 RVA=0xD8F5F0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002635")]
    [CompilerGenerated]
    private struct _003CLoad_003Ed__15 : IAsyncStateMachine
    {
        [Token(Token = "0x400D672")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D673")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<GameObject> _003C_003Et__builder;

        [Token(Token = "0x400D674")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public InventoryEquipmentStashLoader _003C_003E4__this;

        [Token(Token = "0x400D675")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Dictionary<string, MongoID> mannequinPoses;

        [Token(Token = "0x400D676")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public InventoryController inventoryController;

        [Token(Token = "0x400D677")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public CancellationTokenSource cts;

        [Token(Token = "0x400D678")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public InventoryEquipment equipment;

        [Token(Token = "0x400D679")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public Dictionary<string, StashItemModelSpawnPoint> stashObjectsSpawnPoints;

        [Token(Token = "0x400D67A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private Dictionary<EquipmentSlot, Transform> _003CalternativeBones_003E5__2;

        [Token(Token = "0x400D67B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private PlayerModelLoader _003CplayerModelLoader_003E5__3;

        [Token(Token = "0x400D67C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x400D67D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x600EFCA")]
        [Address(RVA = "0xD8F710", Offset = "0xD8E110", VA = "0x180D8F710", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFCA token=0x600EFCA RVA=0xD8F710");
        }

        [Token(Token = "0x600EFCB")]
        [Address(RVA = "0xD903B0", Offset = "0xD8EDB0", VA = "0x180D903B0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFCB token=0x600EFCB RVA=0xD903B0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002636")]
    [CompilerGenerated]
    private struct _003CLoadBundles_003Ed__17 : IAsyncStateMachine
    {
        [Token(Token = "0x400D67E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D67F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<DependencyGraph<Diz.Resources.IEasyBundle>.Token> _003C_003Et__builder;

        [Token(Token = "0x400D680")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public List<CustomizationSuite> suits;

        [Token(Token = "0x400D681")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private DependencyGraph<Diz.Resources.IEasyBundle>.Token _003Cbundles_003E5__2;

        [Token(Token = "0x400D682")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600EFCC")]
        [Address(RVA = "0xD90420", Offset = "0xD8EE20", VA = "0x180D90420", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFCC token=0x600EFCC RVA=0xD90420");
        }

        [Token(Token = "0x600EFCD")]
        [Address(RVA = "0xD90E60", Offset = "0xD8F860", VA = "0x180D90E60", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFCD token=0x600EFCD RVA=0xD90E60");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002637")]
    [CompilerGenerated]
    private struct _003CPreloadBundles_003Ed__16 : IAsyncStateMachine
    {
        [Token(Token = "0x400D683")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D684")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x400D685")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public InventoryEquipmentStashLoader _003C_003E4__this;

        [Token(Token = "0x400D686")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationTokenSource cts;

        [Token(Token = "0x400D687")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<DependencyGraph<Diz.Resources.IEasyBundle>.Token> _003C_003Eu__1;

        [Token(Token = "0x600EFCE")]
        [Address(RVA = "0xD90ED0", Offset = "0xD8F8D0", VA = "0x180D90ED0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFCE token=0x600EFCE RVA=0xD90ED0");
        }

        [Token(Token = "0x600EFCF")]
        [Address(RVA = "0xD91260", Offset = "0xD8FC60", VA = "0x180D91260", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFCF token=0x600EFCF RVA=0xD91260");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002638")]
    [CompilerGenerated]
    private struct _003CUpdateAnimator_003Ed__23 : IAsyncStateMachine
    {
        [Token(Token = "0x400D688")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D689")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D68A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public InventoryEquipmentStashLoader _003C_003E4__this;

        [Token(Token = "0x400D68B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationTokenSource cts;

        [Token(Token = "0x400D68C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Item item;

        [Token(Token = "0x400D68D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private ResourceRequest _003CanimatorRequest_003E5__2;

        [Token(Token = "0x400D68E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600EFD0")]
        [Address(RVA = "0xD912D0", Offset = "0xD8FCD0", VA = "0x180D912D0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFD0 token=0x600EFD0 RVA=0xD912D0");
        }

        [Token(Token = "0x600EFD1")]
        [Address(RVA = "0xD91970", Offset = "0xD90370", VA = "0x180D91970", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFD1 token=0x600EFD1 RVA=0xD91970");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002639")]
    [CompilerGenerated]
    private struct _003CUpdateMannequinSuit_003Ed__27 : IAsyncStateMachine
    {
        [Token(Token = "0x400D68F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D690")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D691")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public string itemId;

        [Token(Token = "0x400D692")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public InventoryEquipmentStashLoader _003C_003E4__this;

        [Token(Token = "0x400D693")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Item equipment;

        [Token(Token = "0x400D694")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private _003C_003Ec__DisplayClass27_0 _003C_003E8__1;

        [Token(Token = "0x400D695")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private PlayerModelLoader _003CplayerModelLoader_003E5__2;

        [Token(Token = "0x400D696")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private List<CustomizationSuite> _003CcurrentAvailableLowerSuits_003E5__3;

        [Token(Token = "0x400D697")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter<DependencyGraph<Diz.Resources.IEasyBundle>.Token> _003C_003Eu__1;

        [Token(Token = "0x600EFD2")]
        [Address(RVA = "0xD919D0", Offset = "0xD903D0", VA = "0x180D919D0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFD2 token=0x600EFD2 RVA=0xD919D0");
        }

        [Token(Token = "0x600EFD3")]
        [Address(RVA = "0xD92380", Offset = "0xD90D80", VA = "0x180D92380", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFD3 token=0x600EFD3 RVA=0xD92380");
        }
    }

    [Token(Token = "0x400D65C")]
    private const string MANNEQUIN_LOWER_SUIT_ID = "6644d32235d958070c02642e";

    [Token(Token = "0x400D65D")]
    private const string MANNEQUIN_BODY_SUIT_ID = "6644d2ffd85107e63500a61c";

    [Token(Token = "0x400D65E")]
    private const string MANNEQUIN_HEAD_SUIT_ID = "6644d2da35d958070c02642c";

    [Token(Token = "0x400D65F")]
    private const string MANNEQUIN_POSE_DEFAULT_ITEM_ID = "67600aa8e9db590d5601665f";

    [Token(Token = "0x400D660")]
    private const string MANNEQUIN_ANIMATOR_PATH = "Hideout/EquipmentPresetsStand/Mannequin_animator_controller";

    [Token(Token = "0x400D661")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private RuntimeAnimatorController _mannequinAnimatorController;

    [Token(Token = "0x400D662")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private DependencyGraph<Diz.Resources.IEasyBundle>.Token _preloadedBundles;

    [Token(Token = "0x400D663")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private List<CustomizationSuite> _availableLowerSuits;

    [Token(Token = "0x400D664")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private CancellationTokenSource _bundlesLoadingCts;

    [Token(Token = "0x400D665")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private EPlayerSide _playerSide;

    [Token(Token = "0x400D666")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private string _profileVersion;

    [Token(Token = "0x400D667")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private Dictionary<string, MongoID> _mannequinPoses;

    [Token(Token = "0x400D668")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private readonly Dictionary<Item, PlayerModelLoader> LoadedPlayerModels__BackingField;

    [Token(Token = "0x170022A5")]
    public Dictionary<Item, PlayerModelLoader> LoadedPlayerModels
    {
        [Token(Token = "0x600EFA9")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EFA9 nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LoadedPlayerModels__BackingField;
        }
    }

    [Token(Token = "0x600EFAA")]
    [Address(RVA = "0xD8C4B0", Offset = "0xD8AEB0", VA = "0x180D8C4B0")]
    [AsyncStateMachine(typeof(_003CLoad_003Ed__15))]
    public Task<GameObject> Load(
        InventoryEquipment equipment,
        InventoryController inventoryController,
        Dictionary<string, StashItemModelSpawnPoint> stashObjectsSpawnPoints,
        Dictionary<string, MongoID> mannequinPoses,
        CancellationTokenSource cts
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFAA token=0x600EFAA RVA=0xD8C4B0");
    }

    [Token(Token = "0x600EFAB")]
    [Address(RVA = "0xD8C800", Offset = "0xD8B200", VA = "0x180D8C800")]
    [AsyncStateMachine(typeof(_003CPreloadBundles_003Ed__16))]
    private Task<bool> PreloadBundles(CancellationTokenSource cts)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFAB token=0x600EFAB RVA=0xD8C800");
    }

    [Token(Token = "0x600EFAC")]
    [Address(RVA = "0xD8C9E0", Offset = "0xD8B3E0", VA = "0x180D8C9E0")]
    [AsyncStateMachine(typeof(_003CLoadBundles_003Ed__17))]
    private Task<DependencyGraph<Diz.Resources.IEasyBundle>.Token> LoadBundles(List<CustomizationSuite> suits)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFAC token=0x600EFAC RVA=0xD8C9E0");
    }

    [Token(Token = "0x600EFAD")]
    [Address(RVA = "0xD8CB60", Offset = "0xD8B560", VA = "0x180D8CB60")]
    public static List<CustomizationSuite> GetLowerSuits(EPlayerSide playerSide, string profileVersion)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFAD token=0x600EFAD RVA=0xD8CB60");
    }

    [Token(Token = "0x600EFAE")]
    [Address(RVA = "0xD8CFE0", Offset = "0xD8B9E0", VA = "0x180D8CFE0")]
    public static CustomizationSuite GetSelectedLowerSuit(string mannequinId, List<CustomizationSuite> lowerSuites)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFAE token=0x600EFAE RVA=0xD8CFE0");
    }

    [Token(Token = "0x600EFAF")]
    [Address(RVA = "0xD8D260", Offset = "0xD8BC60", VA = "0x180D8D260")]
    public static List<CustomizationHideoutMannequinPose> GetMannequinPoses(bool onlyAvailable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFAF token=0x600EFAF RVA=0xD8D260");
    }

    [Token(Token = "0x600EFB0")]
    [Address(RVA = "0xD8D420", Offset = "0xD8BE20", VA = "0x180D8D420")]
    public static CustomizationHideoutMannequinPose GetSelectedMannequinPose(MongoID? selectedPoseItemId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFB0 token=0x600EFB0 RVA=0xD8D420");
    }

    [Token(Token = "0x600EFB1")]
    [Address(RVA = "0xD8D6C0", Offset = "0xD8C0C0", VA = "0x180D8D6C0")]
    private void SetPositionTuner(Dictionary<EquipmentSlot, Transform> alternativeBones, PlayerModelLoader playerModelLoader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFB1 token=0x600EFB1 RVA=0xD8D6C0");
    }

    [Token(Token = "0x600EFB2")]
    [Address(RVA = "0xD8DB90", Offset = "0xD8C590", VA = "0x180D8DB90")]
    [AsyncStateMachine(typeof(_003CUpdateAnimator_003Ed__23))]
    public Task UpdateAnimator(Item item, CancellationTokenSource cts)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFB2 token=0x600EFB2 RVA=0xD8DB90");
    }

    [Token(Token = "0x600EFB3")]
    [Address(RVA = "0xD8DE10", Offset = "0xD8C810", VA = "0x180D8DE10")]
    private Dictionary<EquipmentSlot, Transform> GetAlternativeSpawnPositions(
        Item item,
        Dictionary<string, StashItemModelSpawnPoint> stashObjectsSpawnPoints
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFB3 token=0x600EFB3 RVA=0xD8DE10");
    }

    [Token(Token = "0x600EFB4")]
    [Address(RVA = "0xD8E2B0", Offset = "0xD8CCB0", VA = "0x180D8E2B0")]
    private PlayerVisualRepresentation CreatePlayerVisualRepresentation(InventoryEquipment equipment)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFB4 token=0x600EFB4 RVA=0xD8E2B0");
    }

    [Token(Token = "0x600EFB5")]
    [Address(RVA = "0xD8E560", Offset = "0xD8CF60", VA = "0x180D8E560")]
    public void InitMannequinSuit(Item equipment)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFB5 token=0x600EFB5 RVA=0xD8E560");
    }

    [Token(Token = "0x600EFB6")]
    [Address(RVA = "0xD8E750", Offset = "0xD8D150", VA = "0x180D8E750")]
    [AsyncStateMachine(typeof(_003CUpdateMannequinSuit_003Ed__27))]
    public Task UpdateMannequinSuit(Item equipment, string itemId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFB6 token=0x600EFB6 RVA=0xD8E750");
    }

    [Token(Token = "0x600EFB7")]
    [Address(RVA = "0xD8E9D0", Offset = "0xD8D3D0", VA = "0x180D8E9D0")]
    public void UpdateMannequinPose(Item equipment, string poseAnimationClipName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFB7 token=0x600EFB7 RVA=0xD8E9D0");
    }

    [Token(Token = "0x600EFB8")]
    [Address(RVA = "0xD8EAA0", Offset = "0xD8D4A0", VA = "0x180D8EAA0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFB8 token=0x600EFB8 RVA=0xD8EAA0");
    }

    [Token(Token = "0x600EFB9")]
    [Address(RVA = "0xD8EDF0", Offset = "0xD8D7F0", VA = "0x180D8EDF0")]
    public InventoryEquipmentStashLoader()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFB9 token=0x600EFB9 RVA=0xD8EDF0");
    }
}
