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
using Cinemachine;
using Diz.Binding;
using EFT.Interactive;
using EFT.InventoryLogic;
using EFT.Quests;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Hideout;

[Token(Token = "0x20025CE")]
public sealed class AreaData : IDisposable
{
    [Serializable]
    [Token(Token = "0x20025CF")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400D45D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400D45E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<Requirement, bool> _003C_003E9__128_0;

        [Token(Token = "0x400D45F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<Requirement, bool> _003C_003E9__139_0;

        [Token(Token = "0x600EDF2")]
        [Address(RVA = "0xD612E0", Offset = "0xD5FCE0", VA = "0x180D612E0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDF2 token=0x600EDF2 RVA=0xD612E0");
        }

        [Token(Token = "0x600EDF3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDF3 token=0x600EDF3 RVA=0x6C2000");
        }

        [Token(Token = "0x600EDF4")]
        [Address(RVA = "0xD240F0", Offset = "0xD22AF0", VA = "0x180D240F0")]
        internal bool _003CCanBuild_003Eb__128_0(Requirement requirement)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDF4 token=0x600EDF4 RVA=0xD240F0");
        }

        [Token(Token = "0x600EDF5")]
        [Address(RVA = "0xD240F0", Offset = "0xD22AF0", VA = "0x180D240F0")]
        internal bool _003CCheckVisibility_003Eb__139_0(Requirement requirement)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDF5 token=0x600EDF5 RVA=0xD240F0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20025D0")]
    [CompilerGenerated]
    private struct _003C_003Ec__DisplayClass125_0
    {
        [Token(Token = "0x400D460")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public EAreaType areaType;

        [Token(Token = "0x400D461")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public Profile profile;

        [Token(Token = "0x400D462")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public QuestController questController;
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20025D1")]
    [CompilerGenerated]
    private struct _003CInitConstructing_003Ed__116 : IAsyncStateMachine
    {
        [Token(Token = "0x400D463")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D464")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D465")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public AreaData _003C_003E4__this;

        [Token(Token = "0x400D466")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public int timestamp;

        [Token(Token = "0x400D467")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        public bool alreadyUnderConstructing;

        [Token(Token = "0x400D468")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private Stage _003CcurrentStage_003E5__2;

        [Token(Token = "0x400D469")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600EDF6")]
        [Address(RVA = "0xD61380", Offset = "0xD5FD80", VA = "0x180D61380", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDF6 token=0x600EDF6 RVA=0xD61380");
        }

        [Token(Token = "0x600EDF7")]
        [Address(RVA = "0xD61B20", Offset = "0xD60520", VA = "0x180D61B20", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDF7 token=0x600EDF7 RVA=0xD61B20");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20025D2")]
    [CompilerGenerated]
    private struct _003CStartAutoUpgrade_003Ed__120 : IAsyncStateMachine
    {
        [Token(Token = "0x400D46A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D46B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D46C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public AreaData _003C_003E4__this;

        [Token(Token = "0x400D46D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private Stage _003CcurrentStage_003E5__2;

        [Token(Token = "0x400D46E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600EDF8")]
        [Address(RVA = "0xD61B80", Offset = "0xD60580", VA = "0x180D61B80", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDF8 token=0x600EDF8 RVA=0xD61B80");
        }

        [Token(Token = "0x600EDF9")]
        [Address(RVA = "0xD620B0", Offset = "0xD60AB0", VA = "0x180D620B0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDF9 token=0x600EDF9 RVA=0xD620B0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20025D3")]
    [CompilerGenerated]
    private struct _003CUpgradeAction_003Ed__117 : IAsyncStateMachine
    {
        [Token(Token = "0x400D46F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D470")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D471")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public AreaData _003C_003E4__this;

        [Token(Token = "0x400D472")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private CancellationToken _003CcancellationToken_003E5__2;

        [Token(Token = "0x400D473")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x400D474")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private float _003CwaitingTime_003E5__3;

        [Token(Token = "0x600EDFA")]
        [Address(RVA = "0xD62110", Offset = "0xD60B10", VA = "0x180D62110", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDFA token=0x600EDFA RVA=0xD62110");
        }

        [Token(Token = "0x600EDFB")]
        [Address(RVA = "0xD627D0", Offset = "0xD611D0", VA = "0x180D627D0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDFB token=0x600EDFB RVA=0xD627D0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20025D4")]
    [CompilerGenerated]
    private struct _003CWaitUpgradeTime_003Ed__119 : IAsyncStateMachine
    {
        [Token(Token = "0x400D475")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D476")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D477")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public float waitingTime;

        [Token(Token = "0x400D478")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public AreaData _003C_003E4__this;

        [Token(Token = "0x400D479")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x400D47A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600EDFC")]
        [Address(RVA = "0xD62830", Offset = "0xD61230", VA = "0x180D62830", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDFC token=0x600EDFC RVA=0xD62830");
        }

        [Token(Token = "0x600EDFD")]
        [Address(RVA = "0xD62C90", Offset = "0xD61690", VA = "0x180D62C90", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDFD token=0x600EDFD RVA=0xD62C90");
        }
    }

    [Token(Token = "0x400D43A")]
    private const string CONSTRUCT_LABEL = "CONSTRUCT";

    [Token(Token = "0x400D43B")]
    private const string CONSTRUCTING_LABEL = "CONSTRUCTING";

    [Token(Token = "0x400D43C")]
    private const string INSTALL_LABEL = "INSTALL";

    [Token(Token = "0x400D43D")]
    private const string UPGRADE_LABEL = "UPGRADE";

    [Token(Token = "0x400D43E")]
    private const string UPGRADING_LABEL = "UPGRADING";

    [Token(Token = "0x400D43F")]
    private const int AREA_CAMERA_PRIORITY = 100;

    [Token(Token = "0x400D440")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly AreaTemplate Template__BackingField;

    [Token(Token = "0x400D441")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Transform AreaIconPoint__BackingField;

    [Token(Token = "0x400D442")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private CinemachineVirtualCamera AreaCamera__BackingField;

    [Token(Token = "0x400D443")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private CinemachineVirtualCamera SpecialActionCamera__BackingField;

    [Token(Token = "0x400D444")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private bool Selected__BackingField;

    [Token(Token = "0x400D445")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x31")]
    [CompilerGenerated]
    private bool IsActive__BackingField;

    [Token(Token = "0x400D446")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x32")]
    [CompilerGenerated]
    private bool HasActiveProduction__BackingField;

    [Token(Token = "0x400D447")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private AreaData ParentAreaData__BackingField;

    [Token(Token = "0x400D448")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    public readonly BindableEvent<bool> LevelUpdated;

    [Token(Token = "0x400D449")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    public readonly BindableEvent StatusUpdated;

    [Token(Token = "0x400D44A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    public readonly BindableEvent AreaUpgraded;

    [Token(Token = "0x400D44B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    public readonly BindableEvent RecalculateAreas;

    [Token(Token = "0x400D44C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    public readonly BindableEvent<ELightStatus> LightStatusChanged;

    [Token(Token = "0x400D44D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    public readonly BindableEvent<bool> ProductionStateChanged;

    [Token(Token = "0x400D44E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    public readonly BindableEvent ImprovementsUpdated;

    [Token(Token = "0x400D44F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    public readonly BindableEvent<bool> OnHover;

    [Token(Token = "0x400D450")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    public readonly BindableEvent<bool> OnSelected;

    [Token(Token = "0x400D451")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    public readonly BindableEvent IconStatusUpdated;

    [Token(Token = "0x400D452")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    public readonly BindableEvent<bool> VisibilityChanged;

    [Token(Token = "0x400D453")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private HideoutArea _hideoutArea;

    [Token(Token = "0x400D454")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private int _actionGoingStatus;

    [Token(Token = "0x400D455")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA4")]
    private bool _isVisible;

    [Token(Token = "0x400D456")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private int _currentLevel;

    [Token(Token = "0x400D457")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private readonly List<AreaData> _childAreasData;

    [Token(Token = "0x400D458")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private bool _completeActionSentToBackend;

    [Token(Token = "0x400D459")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private readonly CompositeDisposable _compositeDisposable;

    [Token(Token = "0x400D45A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private EAreaStatus _status;

    [Token(Token = "0x400D45B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xCC")]
    private ELightStatus _lightStatus;

    [Token(Token = "0x400D45C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [CompilerGenerated]
    private bool IsGuestData__BackingField;

    [Token(Token = "0x17002262")]
    public AreaTemplate Template
    {
        [Token(Token = "0x600EDA4")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EDA4 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Template__BackingField;
        }
    }

    [Token(Token = "0x17002263")]
    public Transform AreaIconPoint
    {
        [Token(Token = "0x600EDA5")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EDA5 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AreaIconPoint__BackingField;
        }
        [Token(Token = "0x600EDA6")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDA6 token=0x600EDA6 RVA=0x759C30"); }
    }

    [Token(Token = "0x17002264")]
    public CinemachineVirtualCamera AreaCamera
    {
        [Token(Token = "0x600EDA7")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EDA7 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AreaCamera__BackingField;
        }
        [Token(Token = "0x600EDA8")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDA8 token=0x600EDA8 RVA=0x710A20"); }
    }

    [Token(Token = "0x17002265")]
    public CinemachineVirtualCamera SpecialActionCamera
    {
        [Token(Token = "0x600EDA9")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EDA9 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SpecialActionCamera__BackingField;
        }
        [Token(Token = "0x600EDAA")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDAA token=0x600EDAA RVA=0x7246B0"); }
    }

    [Token(Token = "0x17002266")]
    public bool Selected
    {
        [Token(Token = "0x600EDAB")]
        [Address(RVA = "0x70EAC0", Offset = "0x70D4C0", VA = "0x18070EAC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EDAB nativeRVA=0x70EAC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Selected__BackingField;
        }
        [Token(Token = "0x600EDAC")]
        [Address(RVA = "0x75CC60", Offset = "0x75B660", VA = "0x18075CC60")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600EDAC nativeRVA=0x75CC60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Selected__BackingField = value;
        }
    }

    [Token(Token = "0x17002267")]
    public bool IsActive
    {
        [Token(Token = "0x600EDAD")]
        [Address(RVA = "0xC814D0", Offset = "0xC7FED0", VA = "0x180C814D0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EDAD nativeRVA=0xC814D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsActive__BackingField;
        }
        [Token(Token = "0x600EDAE")]
        [Address(RVA = "0xC814E0", Offset = "0xC7FEE0", VA = "0x180C814E0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600EDAE nativeRVA=0xC814E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsActive__BackingField = value;
        }
    }

    [Token(Token = "0x17002268")]
    public bool HasActiveProduction
    {
        [Token(Token = "0x600EDAF")]
        [Address(RVA = "0xD5CA20", Offset = "0xD5B420", VA = "0x180D5CA20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EDAF nativeRVA=0xD5CA20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HasActiveProduction__BackingField;
        }
        [Token(Token = "0x600EDB0")]
        [Address(RVA = "0xD5CA30", Offset = "0xD5B430", VA = "0x180D5CA30")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600EDB0 nativeRVA=0xD5CA30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.HasActiveProduction__BackingField = value;
        }
    }

    [Token(Token = "0x17002269")]
    public AreaData ParentAreaData
    {
        [Token(Token = "0x600EDB1")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EDB1 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ParentAreaData__BackingField;
        }
        [Token(Token = "0x600EDB2")]
        [Address(RVA = "0x72C160", Offset = "0x72AB60", VA = "0x18072C160")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDB2 token=0x600EDB2 RVA=0x72C160"); }
    }

    [Token(Token = "0x1700226A")]
    public IReadOnlyList<AreaData> ChildAreasData
    {
        [Token(Token = "0x600EDB3")]
        [Address(RVA = "0x722BC0", Offset = "0x7215C0", VA = "0x180722BC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDB3 token=0x600EDB3 RVA=0x722BC0"); }
    }

    [Token(Token = "0x1700226B")]
    public Transform HighlightTransform
    {
        [Token(Token = "0x600EDB4")]
        [Address(RVA = "0xD5CA40", Offset = "0xD5B440", VA = "0x180D5CA40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDB4 token=0x600EDB4 RVA=0xD5CA40"); }
    }

    [Token(Token = "0x1700226C")]
    public Color HighlightColor
    {
        [Token(Token = "0x600EDB5")]
        [Address(RVA = "0xD5CA70", Offset = "0xD5B470", VA = "0x180D5CA70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDB5 token=0x600EDB5 RVA=0xD5CA70"); }
    }

    [Token(Token = "0x1700226D")]
    public Stage CurrentStage
    {
        [Token(Token = "0x600EDB6")]
        [Address(RVA = "0xD5CAA0", Offset = "0xD5B4A0", VA = "0x180D5CAA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDB6 token=0x600EDB6 RVA=0xD5CAA0"); }
    }

    [Token(Token = "0x1700226E")]
    public Stage NextStage
    {
        [Token(Token = "0x600EDB7")]
        [Address(RVA = "0xD5CAB0", Offset = "0xD5B4B0", VA = "0x180D5CAB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDB7 token=0x600EDB7 RVA=0xD5CAB0"); }
    }

    [Token(Token = "0x1700226F")]
    public HideoutAreaStashController StashController
    {
        [Token(Token = "0x600EDB8")]
        [Address(RVA = "0xD5CAC0", Offset = "0xD5B4C0", VA = "0x180D5CAC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDB8 token=0x600EDB8 RVA=0xD5CAC0"); }
    }

    [Token(Token = "0x17002270")]
    public bool IsVisible
    {
        [Token(Token = "0x600EDB9")]
        [Address(RVA = "0xA8CCF0", Offset = "0xA8B6F0", VA = "0x180A8CCF0")]
        get
        {
            // Reimplemented token=0x0600EDB9 nativeRVA=0xA8CCF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isVisible;
        }
    }

    [Token(Token = "0x17002271")]
    public int CurrentLevel
    {
        [Token(Token = "0x600EDBA")]
        [Address(RVA = "0x7298F0", Offset = "0x7282F0", VA = "0x1807298F0")]
        get
        {
            // Reimplemented token=0x0600EDBA nativeRVA=0x7298F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._currentLevel;
        }
        [Token(Token = "0x600EDBB")]
        [Address(RVA = "0x729900", Offset = "0x728300", VA = "0x180729900")]
        private set
        {
            // Reimplemented token=0x0600EDBB nativeRVA=0x729900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._currentLevel = value;
        }
    }

    [Token(Token = "0x17002272")]
    public EAreaStatus Status
    {
        [Token(Token = "0x600EDBC")]
        [Address(RVA = "0x7299F0", Offset = "0x7283F0", VA = "0x1807299F0")]
        get
        {
            // Reimplemented token=0x0600EDBC nativeRVA=0x7299F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._status;
        }
        [Token(Token = "0x600EDBD")]
        [Address(RVA = "0xD5CAE0", Offset = "0xD5B4E0", VA = "0x180D5CAE0")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDBD token=0x600EDBD RVA=0xD5CAE0"); }
    }

    [Token(Token = "0x17002273")]
    public bool IsInstalled
    {
        [Token(Token = "0x600EDBE")]
        [Address(RVA = "0xD5CB30", Offset = "0xD5B530", VA = "0x180D5CB30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDBE token=0x600EDBE RVA=0xD5CB30"); }
    }

    [Token(Token = "0x17002274")]
    public bool ReadyForAction
    {
        [Token(Token = "0x600EDBF")]
        [Address(RVA = "0xD5CB70", Offset = "0xD5B570", VA = "0x180D5CB70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDBF token=0x600EDBF RVA=0xD5CB70"); }
    }

    [Token(Token = "0x17002275")]
    public ELightStatus LightStatus
    {
        [Token(Token = "0x600EDC0")]
        [Address(RVA = "0x729A10", Offset = "0x728410", VA = "0x180729A10")]
        get
        {
            // Reimplemented token=0x0600EDC0 nativeRVA=0x729A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._lightStatus;
        }
        [Token(Token = "0x600EDC1")]
        [Address(RVA = "0xD5CBA0", Offset = "0xD5B5A0", VA = "0x180D5CBA0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDC1 token=0x600EDC1 RVA=0xD5CBA0"); }
    }

    [Token(Token = "0x17002276")]
    private TimeSpan TimeLeft
    {
        [Token(Token = "0x600EDC2")]
        [Address(RVA = "0xD5CC20", Offset = "0xD5B620", VA = "0x180D5CC20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDC2 token=0x600EDC2 RVA=0xD5CC20"); }
    }

    [Token(Token = "0x17002277")]
    public string TimeLeftFormatted
    {
        [Token(Token = "0x600EDC3")]
        [Address(RVA = "0xD5CDE0", Offset = "0xD5B7E0", VA = "0x180D5CDE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDC3 token=0x600EDC3 RVA=0xD5CDE0"); }
    }

    [Token(Token = "0x17002278")]
    public (EButtonDisplayStatus, string) ActionButtonStatus
    {
        [Token(Token = "0x600EDC4")]
        [Address(RVA = "0xD5CF50", Offset = "0xD5B950", VA = "0x180D5CF50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDC4 token=0x600EDC4 RVA=0xD5CF50"); }
    }

    [Token(Token = "0x17002279")]
    public bool IsGuestData
    {
        [Token(Token = "0x600EDC5")]
        [Address(RVA = "0x7D23B0", Offset = "0x7D0DB0", VA = "0x1807D23B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EDC5 nativeRVA=0x7D23B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsGuestData__BackingField;
        }
        [Token(Token = "0x600EDC6")]
        [Address(RVA = "0x7D23C0", Offset = "0x7D0DC0", VA = "0x1807D23C0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600EDC6 nativeRVA=0x7D23C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsGuestData__BackingField = value;
        }
    }

    [Token(Token = "0x1700227A")]
    public bool DisplayOutOfFuelIcon
    {
        [Token(Token = "0x600EDC8")]
        [Address(RVA = "0xD5D180", Offset = "0xD5BB80", VA = "0x180D5D180")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDC8 token=0x600EDC8 RVA=0xD5D180"); }
    }

    [Token(Token = "0x1700227B")]
    public bool DisplayInterface
    {
        [Token(Token = "0x600EDC9")]
        [Address(RVA = "0xD5D260", Offset = "0xD5BC60", VA = "0x180D5D260")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDC9 token=0x600EDC9 RVA=0xD5D260"); }
    }

    [Token(Token = "0x1700227C")]
    public bool DisplayLevel
    {
        [Token(Token = "0x600EDCA")]
        [Address(RVA = "0xD5D290", Offset = "0xD5BC90", VA = "0x180D5D290")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDCA token=0x600EDCA RVA=0xD5D290"); }
    }

    [Token(Token = "0x1700227D")]
    public bool DisplayNotification
    {
        [Token(Token = "0x600EDCB")]
        [Address(RVA = "0xD5D2B0", Offset = "0xD5BCB0", VA = "0x180D5D2B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDCB token=0x600EDCB RVA=0xD5D2B0"); }
    }

    [Token(Token = "0x1700227E")]
    public RelatedRequirements Requirements
    {
        [Token(Token = "0x600EDCC")]
        [Address(RVA = "0xD5D2E0", Offset = "0xD5BCE0", VA = "0x180D5D2E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDCC token=0x600EDCC RVA=0xD5D2E0"); }
    }

    [Token(Token = "0x1700227F")]
    public bool Enabled
    {
        [Token(Token = "0x600EDCD")]
        [Address(RVA = "0xD5D300", Offset = "0xD5BD00", VA = "0x180D5D300")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDCD token=0x600EDCD RVA=0xD5D300"); }
    }

    [Token(Token = "0x17002280")]
    public string ParentAreaId
    {
        [Token(Token = "0x600EDCE")]
        [Address(RVA = "0xD5D320", Offset = "0xD5BD20", VA = "0x180D5D320")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDCE token=0x600EDCE RVA=0xD5D320"); }
    }

    [Token(Token = "0x17002281")]
    public EFT.Interactive.HideoutDialogEntryPoint[] DialogEntryPoints
    {
        [Token(Token = "0x600EDCF")]
        [Address(RVA = "0xD5D340", Offset = "0xD5BD40", VA = "0x180D5D340")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDCF token=0x600EDCF RVA=0xD5D340"); }
    }

    [Token(Token = "0x600EDC7")]
    [Address(RVA = "0xD5D110", Offset = "0xD5BB10", VA = "0x180D5D110")]
    public void SetProductionState(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDC7 token=0x600EDC7 RVA=0xD5D110");
    }

    [Token(Token = "0x600EDD0")]
    [Address(RVA = "0xD5D360", Offset = "0xD5BD60", VA = "0x180D5D360")]
    public AreaData(AreaTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDD0 token=0x600EDD0 RVA=0xD5D360");
    }

    [Token(Token = "0x600EDD1")]
    [Address(RVA = "0xD5DA40", Offset = "0xD5C440", VA = "0x180D5DA40")]
    public void InitArea(HideoutArea area)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDD1 token=0x600EDD1 RVA=0xD5DA40");
    }

    [Token(Token = "0x600EDD2")]
    [Address(RVA = "0xD5DBD0", Offset = "0xD5C5D0", VA = "0x180D5DBD0")]
    public Stage StageAt(int level)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDD2 token=0x600EDD2 RVA=0xD5DBD0");
    }

    [Token(Token = "0x600EDD3")]
    [Address(RVA = "0xD5DC90", Offset = "0xD5C690", VA = "0x180D5DC90")]
    public void InitProfileData(AreaInfo areaInfo, InventoryController inventoryController, IEftSession session, bool silent = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDD3 token=0x600EDD3 RVA=0xD5DC90");
    }

    [Token(Token = "0x600EDD4")]
    [Address(RVA = "0xD5DFC0", Offset = "0xD5C9C0", VA = "0x180D5DFC0")]
    public void ReleaseSubscriptions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDD4 token=0x600EDD4 RVA=0xD5DFC0");
    }

    [Token(Token = "0x600EDD5")]
    [Address(RVA = "0xD5E000", Offset = "0xD5CA00", VA = "0x180D5E000")]
    [AsyncStateMachine(typeof(_003CInitConstructing_003Ed__116))]
    private Task InitConstructing(int timestamp, bool alreadyUnderConstructing)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDD5 token=0x600EDD5 RVA=0xD5E000");
    }

    [Token(Token = "0x600EDD6")]
    [Address(RVA = "0xD5E1D0", Offset = "0xD5CBD0", VA = "0x180D5E1D0")]
    [AsyncStateMachine(typeof(_003CUpgradeAction_003Ed__117))]
    public Task UpgradeAction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDD6 token=0x600EDD6 RVA=0xD5E1D0");
    }

    [Token(Token = "0x600EDD7")]
    [Address(RVA = "0xD5E380", Offset = "0xD5CD80", VA = "0x180D5E380")]
    public void TryContinueWaitUpgrade()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDD7 token=0x600EDD7 RVA=0xD5E380");
    }

    [Token(Token = "0x600EDD8")]
    [Address(RVA = "0xD5E4E0", Offset = "0xD5CEE0", VA = "0x180D5E4E0")]
    [AsyncStateMachine(typeof(_003CWaitUpgradeTime_003Ed__119))]
    private Task WaitUpgradeTime(float waitingTime, CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDD8 token=0x600EDD8 RVA=0xD5E4E0");
    }

    [Token(Token = "0x600EDD9")]
    [Address(RVA = "0xD5E710", Offset = "0xD5D110", VA = "0x180D5E710")]
    [AsyncStateMachine(typeof(_003CStartAutoUpgrade_003Ed__120))]
    private Task StartAutoUpgrade()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDD9 token=0x600EDD9 RVA=0xD5E710");
    }

    [Token(Token = "0x600EDDA")]
    [Address(RVA = "0xD5E8C0", Offset = "0xD5D2C0", VA = "0x180D5E8C0")]
    private void Upgrade(bool silent = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDDA token=0x600EDDA RVA=0xD5E8C0");
    }

    [Token(Token = "0x600EDDB")]
    [Address(RVA = "0xD5EAC0", Offset = "0xD5D4C0", VA = "0x180D5EAC0")]
    private void SetCurrentLevel(int level, bool silent = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDDB token=0x600EDDB RVA=0xD5EAC0");
    }

    [Token(Token = "0x600EDDC")]
    [Address(RVA = "0xD5EBC0", Offset = "0xD5D5C0", VA = "0x180D5EBC0")]
    public void SetCurrentLevelDumb(int level, bool silent = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDDC token=0x600EDDC RVA=0xD5EBC0");
    }

    [Token(Token = "0x600EDDD")]
    [Address(RVA = "0xD5EC50", Offset = "0xD5D650", VA = "0x180D5EC50")]
    private void UpgradeChildAreas(bool silent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDDD token=0x600EDDD RVA=0xD5EC50");
    }

    [Token(Token = "0x600EDDE")]
    [Address(RVA = "0xD5EE90", Offset = "0xD5D890", VA = "0x180D5EE90")]
    public void SetProductionSchemes(IEnumerable<BaseHideoutScheme> productionSchemes, Profile profile, QuestController questController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDDE token=0x600EDDE RVA=0xD5EE90");
    }

    [Token(Token = "0x600EDDF")]
    [Address(RVA = "0xD5F660", Offset = "0xD5E060", VA = "0x180D5F660")]
    public void DecideStatus(int levelToSet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDDF token=0x600EDDF RVA=0xD5F660");
    }

    [Token(Token = "0x600EDE0")]
    [Address(RVA = "0xD5FCB0", Offset = "0xD5E6B0", VA = "0x180D5FCB0")]
    private bool CanBuild(int level)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDE0 token=0x600EDE0 RVA=0xD5FCB0");
    }

    [Token(Token = "0x600EDE1")]
    [Address(RVA = "0xD5FCE0", Offset = "0xD5E6E0", VA = "0x180D5FCE0")]
    private bool CanBuild(Stage stage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDE1 token=0x600EDE1 RVA=0xD5FCE0");
    }

    [Token(Token = "0x600EDE2")]
    [Address(RVA = "0xD5FE50", Offset = "0xD5E850", VA = "0x180D5FE50")]
    public void Hover(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDE2 token=0x600EDE2 RVA=0xD5FE50");
    }

    [Token(Token = "0x600EDE3")]
    [Address(RVA = "0xD5FEC0", Offset = "0xD5E8C0", VA = "0x180D5FEC0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDE3 token=0x600EDE3 RVA=0xD5FEC0");
    }

    [Token(Token = "0x600EDE4")]
    [Address(RVA = "0xD5FF90", Offset = "0xD5E990", VA = "0x180D5FF90")]
    public void SetSelectedStatus(bool isSelected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDE4 token=0x600EDE4 RVA=0xD5FF90");
    }

    [Token(Token = "0x600EDE5")]
    [Address(RVA = "0xD60080", Offset = "0xD5EA80", VA = "0x180D60080")]
    public void FocusSpecialActionCamera(bool focus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDE5 token=0x600EDE5 RVA=0xD60080");
    }

    [Token(Token = "0x600EDE6")]
    [Address(RVA = "0xD60180", Offset = "0xD5EB80", VA = "0x180D60180")]
    private void FocusMainCamera(bool focus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDE6 token=0x600EDE6 RVA=0xD60180");
    }

    [Token(Token = "0x600EDE7")]
    [Address(RVA = "0xD60280", Offset = "0xD5EC80", VA = "0x180D60280")]
    public void SetProducedItemsHandler(ItemsProducerBase producer, Item[] items, ProducingItemController _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDE7 token=0x600EDE7 RVA=0xD60280");
    }

    [Token(Token = "0x600EDE8")]
    [Address(RVA = "0xD60410", Offset = "0xD5EE10", VA = "0x180D60410")]
    public void GetProducedItemsHandler(IEnumerable<Item> items)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDE8 token=0x600EDE8 RVA=0xD60410");
    }

    [Token(Token = "0x600EDE9")]
    [Address(RVA = "0xD60510", Offset = "0xD5EF10", VA = "0x180D60510")]
    public void AttachVideoCard(int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDE9 token=0x600EDE9 RVA=0xD60510");
    }

    [Token(Token = "0x600EDEA")]
    [Address(RVA = "0xD60760", Offset = "0xD5F160", VA = "0x180D60760")]
    public void DetachVideoCard()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDEA token=0x600EDEA RVA=0xD60760");
    }

    [Token(Token = "0x600EDEB")]
    [Address(RVA = "0xD60920", Offset = "0xD5F320", VA = "0x180D60920")]
    public void SetImprovements()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDEB token=0x600EDEB RVA=0xD60920");
    }

    [Token(Token = "0x600EDEC")]
    [Address(RVA = "0xD60960", Offset = "0xD5F360", VA = "0x180D60960")]
    public void CheckVisibility()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDEC token=0x600EDEC RVA=0xD60960");
    }

    [Token(Token = "0x600EDED")]
    [Address(RVA = "0xD60B60", Offset = "0xD5F560", VA = "0x180D60B60")]
    public void AddChildArea(AreaData areaData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDED token=0x600EDED RVA=0xD60B60");
    }

    [Token(Token = "0x600EDEE")]
    [Address(RVA = "0xD60C10", Offset = "0xD5F610", VA = "0x180D60C10")]
    public void SetAreaStash(CompoundItem stash, Dictionary<string, MongoID> mannequinPoses)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDEE token=0x600EDEE RVA=0xD60C10");
    }

    [Token(Token = "0x600EDEF")]
    [Address(RVA = "0xD60E00", Offset = "0xD5F800", VA = "0x180D60E00")]
    public void SetDataOwner(bool isGuest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDEF token=0x600EDEF RVA=0xD60E00");
    }

    [Token(Token = "0x600EDF0")]
    [Address(RVA = "0xD61000", Offset = "0xD5FA00", VA = "0x180D61000", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDF0 token=0x600EDF0 RVA=0xD61000");
    }

    [Token(Token = "0x600EDF1")]
    [Address(RVA = "0xD61040", Offset = "0xD5FA40", VA = "0x180D61040")]
    [CompilerGenerated]
    private static bool _003CSetProductionSchemes_003Eg__AreAllRequirementsFulfilled_007C125_0(
        BaseHideoutScheme scheme,
        int stageLevel,
        ref _003C_003Ec__DisplayClass125_0 P_2
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDF1 token=0x600EDF1 RVA=0xD61040");
    }
}
