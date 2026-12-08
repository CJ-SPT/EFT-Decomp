// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.Ballistics;
using EFT.Counters;
using EFT.HealthSystem;
using EFT.Interactive;
using EFT.InventoryLogic;
using EFT.NetworkPackets;
using EFT.Quests;
using EFT.SynchronizableObjects;
using EFT.Vehicle;
using Il2CppDummyDll;
using JsonType;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2002179")]
public class LocalPlayer : Player
{
    [Serializable]
    [Token(Token = "0x200217A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400C0FA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400C0FB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Action _003C_003E9__0_0;

        [Token(Token = "0x600D870")]
        [Address(RVA = "0xBA8730", Offset = "0xBA7130", VA = "0x180BA8730")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D870 token=0x600D870 RVA=0xBA8730");
        }

        [Token(Token = "0x600D871")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D871 token=0x600D871 RVA=0x6C2000");
        }

        [Token(Token = "0x600D872")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CCreate_003Eb__0_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D872 token=0x600D872 RVA=0x6C2000");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200217B")]
    [CompilerGenerated]
    private struct _003CCreate_003Ed__0 : IAsyncStateMachine
    {
        [Token(Token = "0x400C0FC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400C0FD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<LocalPlayer> _003C_003Et__builder;

        [Token(Token = "0x400C0FE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Profile profile;

        [Token(Token = "0x400C0FF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public GameWorld gameWorld;

        [Token(Token = "0x400C100")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public int playerId;

        [Token(Token = "0x400C101")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
        public Vector3 position;

        [Token(Token = "0x400C102")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public EUpdateQueue updateQueue;

        [Token(Token = "0x400C103")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
        public EUpdateMode armsUpdateMode;

        [Token(Token = "0x400C104")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public EUpdateMode bodyUpdateMode;

        [Token(Token = "0x400C105")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public CharacterControllerSpawner.Mode characterControllerMode;

        [Token(Token = "0x400C106")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public Func<float> getSensitivity;

        [Token(Token = "0x400C107")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        public Func<float> getAimingSensitivity;

        [Token(Token = "0x400C108")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        public string prefix;

        [Token(Token = "0x400C109")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        public bool aiControl;

        [Token(Token = "0x400C10A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x71")]
        public bool isYourPlayer;

        [Token(Token = "0x400C10B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x74")]
        public ELocalMode localMode;

        [Token(Token = "0x400C10C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        public bool isBot;

        [Token(Token = "0x400C10D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        public IEftSession session;

        [Token(Token = "0x400C10E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        public Quaternion rotation;

        [Token(Token = "0x400C10F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
        public string layerName;

        [Token(Token = "0x400C110")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
        public EPointOfView pointOfView;

        [Token(Token = "0x400C111")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
        public IStatisticsManager statisticsManager;

        [Token(Token = "0x400C112")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
        public ICustomizationFilter filter;

        [Token(Token = "0x400C113")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
        private LocalPlayer _003Cplayer_003E5__2;

        [Token(Token = "0x400C114")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
        private SinglePlayerInventoryController _003CinventoryController_003E5__3;

        [Token(Token = "0x400C115")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
        private QuestLocationObjectsController _003CquestLocationObjectsController_003E5__4;

        [Token(Token = "0x400C116")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600D873")]
        [Address(RVA = "0xBA87D0", Offset = "0xBA71D0", VA = "0x180BA87D0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D873 token=0x600D873 RVA=0xBA87D0");
        }

        [Token(Token = "0x600D874")]
        [Address(RVA = "0xBAA3B0", Offset = "0xBA8DB0", VA = "0x180BAA3B0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D874 token=0x600D874 RVA=0xBAA3B0");
        }
    }

    [Token(Token = "0x200217C")]
    [CompilerGenerated]
    private sealed class _003CGetAvailableTraderServices_003Ed__34
        : IEnumerable<TraderServiceAvailabilityData>,
            IEnumerable,
            IEnumerator<TraderServiceAvailabilityData>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x400C117")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400C118")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private TraderServiceAvailabilityData _003C_003E2__current;

        [Token(Token = "0x400C119")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400C11A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private string traderId;

        [Token(Token = "0x400C11B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public string _003C_003E3__traderId;

        [Token(Token = "0x400C11C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public LocalPlayer _003C_003E4__this;

        [Token(Token = "0x400C11D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private IEnumerator<GlobalConfiguration.ServiceData> _003C_003E7__wrap1;

        [Token(Token = "0x17001ED9")]
        private TraderServiceAvailabilityData System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002ETraderServiceAvailabilityData_003E_002ECurrent
        {
            [Token(Token = "0x600D879")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D879 token=0x600D879 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001EDA")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600D87B")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D87B token=0x600D87B RVA=0x765DD0"); }
        }

        [Token(Token = "0x600D875")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CGetAvailableTraderServices_003Ed__34(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D875 token=0x600D875 RVA=0x76B320");
        }

        [Token(Token = "0x600D876")]
        [Address(RVA = "0xBAA420", Offset = "0xBA8E20", VA = "0x180BAA420", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D876 token=0x600D876 RVA=0xBAA420");
        }

        [Token(Token = "0x600D877")]
        [Address(RVA = "0xBAA4F0", Offset = "0xBA8EF0", VA = "0x180BAA4F0", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D877 token=0x600D877 RVA=0xBAA4F0");
        }

        [Token(Token = "0x600D878")]
        [Address(RVA = "0xBAAF90", Offset = "0xBA9990", VA = "0x180BAAF90")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D878 token=0x600D878 RVA=0xBAAF90");
        }

        [Token(Token = "0x600D87A")]
        [Address(RVA = "0xBAAFF0", Offset = "0xBA99F0", VA = "0x180BAAFF0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D87A token=0x600D87A RVA=0xBAAFF0");
        }

        [Token(Token = "0x600D87C")]
        [Address(RVA = "0xBAB030", Offset = "0xBA9A30", VA = "0x180BAB030", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<TraderServiceAvailabilityData> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002ETraderServiceAvailabilityData_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D87C token=0x600D87C RVA=0xBAB030");
        }

        [Token(Token = "0x600D87D")]
        [Address(RVA = "0xBAB030", Offset = "0xBA9A30", VA = "0x180BAB030", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D87D token=0x600D87D RVA=0xBAB030");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200217D")]
    [CompilerGenerated]
    private struct _003COnGameSessionEnd_003Ed__19 : IAsyncStateMachine
    {
        [Token(Token = "0x400C11E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400C11F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400C120")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public LocalPlayer _003C_003E4__this;

        [Token(Token = "0x400C121")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ExitStatus exitStatus;

        [Token(Token = "0x400C122")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        public float pastTime;

        [Token(Token = "0x400C123")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public string locationId;

        [Token(Token = "0x400C124")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public string exitName;

        [Token(Token = "0x400C125")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600D87E")]
        [Address(RVA = "0xBAB180", Offset = "0xBA9B80", VA = "0x180BAB180", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D87E token=0x600D87E RVA=0xBAB180");
        }

        [Token(Token = "0x600D87F")]
        [Address(RVA = "0xBAB630", Offset = "0xBAA030", VA = "0x180BAB630", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D87F token=0x600D87F RVA=0xBAB630");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200217E")]
    [CompilerGenerated]
    private struct _003CUpdateBtrTraderServiceData_003Ed__35 : IAsyncStateMachine
    {
        [Token(Token = "0x400C126")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400C127")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400C128")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public LocalPlayer _003C_003E4__this;

        [Token(Token = "0x400C129")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private List<TraderServiceAvailabilityData> _003CtraderServices_003E5__2;

        [Token(Token = "0x400C12A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600D880")]
        [Address(RVA = "0xBAB690", Offset = "0xBAA090", VA = "0x180BAB690", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D880 token=0x600D880 RVA=0xBAB690");
        }

        [Token(Token = "0x600D881")]
        [Address(RVA = "0xBABB30", Offset = "0xBAA530", VA = "0x180BABB30", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D881 token=0x600D881 RVA=0xBABB30");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200217F")]
    [CompilerGenerated]
    private struct _003CUpdateTradersServiceData_003Ed__36 : IAsyncStateMachine
    {
        [Token(Token = "0x400C12B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400C12C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400C12D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public LocalPlayer _003C_003E4__this;

        [Token(Token = "0x400C12E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string traderID;

        [Token(Token = "0x400C12F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private List<TraderServiceAvailabilityData> _003CtraderServices_003E5__2;

        [Token(Token = "0x400C130")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x600D882")]
        [Address(RVA = "0xBABB90", Offset = "0xBAA590", VA = "0x180BABB90", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D882 token=0x600D882 RVA=0xBABB90");
        }

        [Token(Token = "0x600D883")]
        [Address(RVA = "0xBABEE0", Offset = "0xBAA8E0", VA = "0x180BABEE0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D883 token=0x600D883 RVA=0xBABEE0");
        }
    }

    [Token(Token = "0x400C0F1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xCB8")]
    [CompilerGenerated]
    private PlayerHealthController PlayerHealthController__BackingField;

    [Token(Token = "0x400C0F2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xCC0")]
    private readonly HashSet<ETraderServiceType> _notYetPurchasedTraderServiceTypes;

    [Token(Token = "0x400C0F3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xCC8")]
    private OfflinePlayerCulling botPlayerCulling;

    [Token(Token = "0x400C0F4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xCD0")]
    private bool _wasInvincibleBefore;

    [Token(Token = "0x400C0F5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xCD1")]
    private bool _damageIgnored;

    [Token(Token = "0x400C0F6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xCD8")]
    private Profile.TraderInfo _keeperTraderInfo;

    [Token(Token = "0x400C0F7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xCE0")]
    private SinglePlayerInventoryController _singlePlayerInventoryController;

    [Token(Token = "0x400C0F8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xCE8")]
    private ELocalMode _playerInMode;

    [Token(Token = "0x400C0F9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xCEC")]
    private bool _sessionExpUiSubscribed;

    [Token(Token = "0x17001ED8")]
    public PlayerHealthController PlayerHealthController
    {
        [Token(Token = "0x600D840")]
        [Address(RVA = "0xBA53F0", Offset = "0xBA3DF0", VA = "0x180BA53F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600D840 nativeRVA=0xBA53F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerHealthController__BackingField;
        }
        [Token(Token = "0x600D841")]
        [Address(RVA = "0xBA5400", Offset = "0xBA3E00", VA = "0x180BA5400")]
        [CompilerGenerated]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D841 token=0x600D841 RVA=0xBA5400"); }
    }

    [Token(Token = "0x600D83F")]
    [Address(RVA = "0xBA4E90", Offset = "0xBA3890", VA = "0x180BA4E90")]
    [AsyncStateMachine(typeof(_003CCreate_003Ed__0))]
    public static Task<LocalPlayer> Create(
        GameWorld gameWorld,
        int playerId,
        Vector3 position,
        Quaternion rotation,
        string layerName,
        string prefix,
        EPointOfView pointOfView,
        Profile profile,
        bool aiControl,
        EUpdateQueue updateQueue,
        EUpdateMode armsUpdateMode,
        EUpdateMode bodyUpdateMode,
        CharacterControllerSpawner.Mode characterControllerMode,
        Func<float> getSensitivity,
        Func<float> getAimingSensitivity,
        IStatisticsManager statisticsManager,
        ICustomizationFilter filter,
        IEftSession session,
        ELocalMode localMode,
        bool isYourPlayer,
        bool isBot
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D83F token=0x600D83F RVA=0xBA4E90");
    }

    [Token(Token = "0x600D842")]
    [Address(RVA = "0xBA5460", Offset = "0xBA3E60", VA = "0x180BA5460", Slot = "176")]
    public override void ManualUpdate(float deltaTime, [Optional] float? platformDeltaTime, int loop = 1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D842 token=0x600D842 RVA=0xBA5460");
    }

    [Token(Token = "0x600D843")]
    [Address(RVA = "0xBA5500", Offset = "0xBA3F00", VA = "0x180BA5500")]
    public void Hide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D843 token=0x600D843 RVA=0xBA5500");
    }

    [Token(Token = "0x600D844")]
    [Address(RVA = "0xBA5590", Offset = "0xBA3F90", VA = "0x180BA5590", Slot = "230")]
    public override bool IsNonTrainingPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D844 token=0x600D844 RVA=0xBA5590");
    }

    [Token(Token = "0x600D845")]
    [Address(RVA = "0xBA55A0", Offset = "0xBA3FA0", VA = "0x180BA55A0", Slot = "196")]
    protected override void ProceedLocalAbsorbedDamage(ref DamageInfo damageInfo, float absorbedDamage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D845 token=0x600D845 RVA=0xBA55A0");
    }

    [Token(Token = "0x600D846")]
    [Address(RVA = "0xBA55B0", Offset = "0xBA3FB0", VA = "0x180BA55B0", Slot = "149")]
    protected override void TraderStandingHandler(Profile.TraderInfo traderInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D846 token=0x600D846 RVA=0xBA55B0");
    }

    [Token(Token = "0x600D847")]
    [Address(RVA = "0xBA5620", Offset = "0xBA4020", VA = "0x180BA5620", Slot = "201")]
    protected override void OnBeenKilledByAggressor(
        IPlayer aggressor,
        DamageInfo damageInfo,
        EBodyPart bodyPart,
        EDamageType lethalDamageType
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D847 token=0x600D847 RVA=0xBA5620");
    }

    [Token(Token = "0x600D848")]
    [Address(RVA = "0xBA59F0", Offset = "0xBA43F0", VA = "0x180BA59F0")]
    public void ToggleTriggerColliderSearcher(bool toggle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D848 token=0x600D848 RVA=0xBA59F0");
    }

    [Token(Token = "0x600D849")]
    [Address(RVA = "0xBA5A10", Offset = "0xBA4410", VA = "0x180BA5A10", Slot = "225")]
    [AsyncStateMachine(typeof(_003COnGameSessionEnd_003Ed__19))]
    public override Task OnGameSessionEnd(ExitStatus exitStatus, float pastTime, string locationId, string exitName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D849 token=0x600D849 RVA=0xBA5A10");
    }

    [Token(Token = "0x600D84A")]
    [Address(RVA = "0xBA5CB0", Offset = "0xBA46B0", VA = "0x180BA5CB0")]
    private void TryDestroyCultistAmuletOnStandingChange()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D84A token=0x600D84A RVA=0xBA5CB0");
    }

    [Token(Token = "0x600D84B")]
    [Address(RVA = "0xBA5D50", Offset = "0xBA4750", VA = "0x180BA5D50")]
    private void TryDestroyCultistAmuletOnTransmitterStatusChange(RadioTransmitterStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D84B token=0x600D84B RVA=0xBA5D50");
    }

    [Token(Token = "0x600D84C")]
    [Address(RVA = "0xBA5D90", Offset = "0xBA4790", VA = "0x180BA5D90", Slot = "202")]
    protected override void OnDead(EDamageType damageType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D84C token=0x600D84C RVA=0xBA5D90");
    }

    [Token(Token = "0x600D84D")]
    [Address(RVA = "0xBA5EE0", Offset = "0xBA48E0", VA = "0x180BA5EE0", Slot = "227")]
    protected override void ManageAggressor(DamageInfo damageInfo, EBodyPart bodyPart, EBodyPartColliderType colliderType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D84D token=0x600D84D RVA=0xBA5EE0");
    }

    [Token(Token = "0x600D84E")]
    [Address(RVA = "0xBA60E0", Offset = "0xBA4AE0", VA = "0x180BA60E0")]
    private DeathPacket FormatDeathPacket()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D84E token=0x600D84E RVA=0xBA60E0");
    }

    [Token(Token = "0x600D84F")]
    [Address(RVA = "0xBA6450", Offset = "0xBA4E50", VA = "0x180BA6450", Slot = "137")]
    protected override void OnSkillLevelChanged(BaseSkill skill)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D84F token=0x600D84F RVA=0xBA6450");
    }

    [Token(Token = "0x600D850")]
    [Address(RVA = "0xBA6500", Offset = "0xBA4F00", VA = "0x180BA6500", Slot = "139")]
    protected override void OnWeaponMastered(Mastering masterSkill)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D850 token=0x600D850 RVA=0xBA6500");
    }

    [Token(Token = "0x600D851")]
    [Address(RVA = "0xBA6680", Offset = "0xBA5080", VA = "0x180BA6680", Slot = "82")]
    internal override void TripwireInteraction(TripwireSynchronizableObject tripwire)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D851 token=0x600D851 RVA=0xBA6680");
    }

    [Token(Token = "0x600D852")]
    [Address(RVA = "0xBA66C0", Offset = "0xBA50C0", VA = "0x180BA66C0", Slot = "81")]
    internal override void TransitInteraction(TransitController controller, int transitPointId, string keyId, EDateTime time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D852 token=0x600D852 RVA=0xBA66C0");
    }

    [Token(Token = "0x600D853")]
    [Address(RVA = "0xBA67D0", Offset = "0xBA51D0", VA = "0x180BA67D0", Slot = "83")]
    internal override void EventObjectInteraction(EventObjectController controller, int objectId, EventObject.EInteraction interaction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D853 token=0x600D853 RVA=0xBA67D0");
    }

    [Token(Token = "0x600D854")]
    [Address(RVA = "0xBA6850", Offset = "0xBA5250", VA = "0x180BA6850", Slot = "181")]
    public override void PauseAllEffectsOnPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D854 token=0x600D854 RVA=0xBA6850");
    }

    [Token(Token = "0x600D855")]
    [Address(RVA = "0xBA6880", Offset = "0xBA5280", VA = "0x180BA6880", Slot = "182")]
    public override void UnpauseAllEffectsOnPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D855 token=0x600D855 RVA=0xBA6880");
    }

    [Token(Token = "0x600D856")]
    [Address(RVA = "0xBA68D0", Offset = "0xBA52D0", VA = "0x180BA68D0")]
    public void IgnoreDamage(bool flag)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D856 token=0x600D856 RVA=0xBA68D0");
    }

    [Token(Token = "0x600D857")]
    [Address(RVA = "0xBA69D0", Offset = "0xBA53D0", VA = "0x180BA69D0")]
    public void SetWeaponRoot(Transform targetTransform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D857 token=0x600D857 RVA=0xBA69D0");
    }

    [Token(Token = "0x600D858")]
    [Address(RVA = "0xBA6BE0", Offset = "0xBA55E0", VA = "0x180BA6BE0")]
    [IteratorStateMachine(typeof(_003CGetAvailableTraderServices_003Ed__34))]
    public IEnumerable<TraderServiceAvailabilityData> GetAvailableTraderServices(string traderId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D858 token=0x600D858 RVA=0xBA6BE0");
    }

    [Token(Token = "0x600D859")]
    [Address(RVA = "0xBA6CF0", Offset = "0xBA56F0", VA = "0x180BA6CF0")]
    [AsyncStateMachine(typeof(_003CUpdateBtrTraderServiceData_003Ed__35))]
    public Task UpdateBtrTraderServiceData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D859 token=0x600D859 RVA=0xBA6CF0");
    }

    [Token(Token = "0x600D85A")]
    [Address(RVA = "0xBA6EA0", Offset = "0xBA58A0", VA = "0x180BA6EA0")]
    [AsyncStateMachine(typeof(_003CUpdateTradersServiceData_003Ed__36))]
    public Task UpdateTradersServiceData(string traderID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D85A token=0x600D85A RVA=0xBA6EA0");
    }

    [Token(Token = "0x600D85B")]
    [Address(RVA = "0xBA70B0", Offset = "0xBA5AB0", VA = "0x180BA70B0")]
    private void UpdateTraderServiceData(IEnumerable<TraderServiceAvailabilityData> traderServices)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D85B token=0x600D85B RVA=0xBA70B0");
    }

    [Token(Token = "0x600D85C")]
    [Address(RVA = "0xBA75B0", Offset = "0xBA5FB0", VA = "0x180BA75B0")]
    public void ProcessTraderServicePurchase(ETraderServiceType serviceType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D85C token=0x600D85C RVA=0xBA75B0");
    }

    [Token(Token = "0x600D85D")]
    [Address(RVA = "0xBA76D0", Offset = "0xBA60D0", VA = "0x180BA76D0")]
    public void SetTraderServiceAvailability(ETraderServiceType serviceType, bool available)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D85D token=0x600D85D RVA=0xBA76D0");
    }

    [Token(Token = "0x600D85E")]
    [Address(RVA = "0xBA7790", Offset = "0xBA6190", VA = "0x180BA7790", Slot = "80")]
    internal override void BtrInteraction(BTRSide btr, byte placeId, EInteractionType interaction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D85E token=0x600D85E RVA=0xBA7790");
    }

    [Token(Token = "0x600D85F")]
    [Address(RVA = "0xBA7960", Offset = "0xBA6360", VA = "0x180BA7960", Slot = "206")]
    public override void SetExfiltrationPoint(ExfiltrationPoint point, bool entered)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D85F token=0x600D85F RVA=0xBA7960");
    }

    [Token(Token = "0x600D860")]
    [Address(RVA = "0xBA7AF0", Offset = "0xBA64F0", VA = "0x180BA7AF0")]
    private void OnSessionExpCounterChanged(CountersCollection.Identifier identifier)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D860 token=0x600D860 RVA=0xBA7AF0");
    }

    [Token(Token = "0x600D861")]
    [Address(RVA = "0xBA7BB0", Offset = "0xBA65B0", VA = "0x180BA7BB0")]
    private void RefreshExitTriggerRunnerVisual()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D861 token=0x600D861 RVA=0xBA7BB0");
    }

    [Token(Token = "0x600D862")]
    [Address(RVA = "0xBA7CA0", Offset = "0xBA66A0", VA = "0x180BA7CA0")]
    private void UnsubscribeSessionExpUi()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D862 token=0x600D862 RVA=0xBA7CA0");
    }

    [Token(Token = "0x600D863")]
    [Address(RVA = "0xBA7D60", Offset = "0xBA6760", VA = "0x180BA7D60", Slot = "245")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D863 token=0x600D863 RVA=0xBA7D60");
    }

    [Token(Token = "0x600D864")]
    [Address(RVA = "0xBA7EF0", Offset = "0xBA68F0", VA = "0x180BA7EF0", Slot = "124")]
    protected override void Proceed(bool withNetwork, Callback<IEmptyHandsController> callback, bool scheduled = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D864 token=0x600D864 RVA=0xBA7EF0");
    }

    [Token(Token = "0x600D865")]
    [Address(RVA = "0xBA8070", Offset = "0xBA6A70", VA = "0x180BA8070", Slot = "125")]
    protected override void Proceed(Weapon weapon, Callback<IFirearmHandsController> callback, bool scheduled = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D865 token=0x600D865 RVA=0xBA8070");
    }

    [Token(Token = "0x600D866")]
    [Address(RVA = "0xBA8110", Offset = "0xBA6B10", VA = "0x180BA8110", Slot = "126")]
    protected override void Proceed(ThrowWeap throwWeap, Callback<IGrenadeController> callback, bool scheduled = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D866 token=0x600D866 RVA=0xBA8110");
    }

    [Token(Token = "0x600D867")]
    [Address(RVA = "0xBA81B0", Offset = "0xBA6BB0", VA = "0x180BA81B0", Slot = "127")]
    protected override void Proceed(
        Meds meds,
        OneAndList<EBodyPart> bodyParts,
        Callback<IMedsController> callback,
        int animationVariant,
        bool scheduled = true
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D867 token=0x600D867 RVA=0xBA81B0");
    }

    [Token(Token = "0x600D868")]
    [Address(RVA = "0xBA8270", Offset = "0xBA6C70", VA = "0x180BA8270", Slot = "128")]
    protected override void Proceed(
        FoodDrink foodDrink,
        float amount,
        Callback<IMedsController> callback,
        int animationVariant,
        bool scheduled = true
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D868 token=0x600D868 RVA=0xBA8270");
    }

    [Token(Token = "0x600D869")]
    [Address(RVA = "0xBA8320", Offset = "0xBA6D20", VA = "0x180BA8320", Slot = "129")]
    protected override void Proceed(RecorderItem recorder, Callback<IRecorderController> callback, bool scheduled = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D869 token=0x600D869 RVA=0xBA8320");
    }

    [Token(Token = "0x600D86A")]
    [Address(RVA = "0xBA83C0", Offset = "0xBA6DC0", VA = "0x180BA83C0", Slot = "130")]
    protected override void Proceed(KnifeComponent knife, Callback<IKnifeController> callback, bool scheduled = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D86A token=0x600D86A RVA=0xBA83C0");
    }

    [Token(Token = "0x600D86B")]
    [Address(RVA = "0xBA8460", Offset = "0xBA6E60", VA = "0x180BA8460", Slot = "132")]
    protected override void Proceed(Item item, Callback<IQuickUseItem> callback, bool scheduled = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D86B token=0x600D86B RVA=0xBA8460");
    }

    [Token(Token = "0x600D86C")]
    [Address(RVA = "0xBA8500", Offset = "0xBA6F00", VA = "0x180BA8500", Slot = "133")]
    protected override void Proceed(ThrowWeap throwWeap, Callback<IQuickGrenadeThrowController> callback, bool scheduled = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D86C token=0x600D86C RVA=0xBA8500");
    }

    [Token(Token = "0x600D86D")]
    [Address(RVA = "0xBA85A0", Offset = "0xBA6FA0", VA = "0x180BA85A0", Slot = "134")]
    protected override void Proceed(KnifeComponent knife, Callback<IQuickKnifeKickController> callback, bool scheduled = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D86D token=0x600D86D RVA=0xBA85A0");
    }

    [Token(Token = "0x600D86E")]
    [Address(RVA = "0xBA8640", Offset = "0xBA7040", VA = "0x180BA8640")]
    public LocalPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D86E token=0x600D86E RVA=0xBA8640");
    }

    [Token(Token = "0x600D86F")]
    [Address(RVA = "0xB53E10", Offset = "0xB52810", VA = "0x180B53E10")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task _003C_003En__0(ExitStatus exitStatus, float pastTime, string locationId, string exitName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D86F token=0x600D86F RVA=0xB53E10");
    }
}
