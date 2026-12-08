// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.Achievements;
using EFT.Dialogs;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using EFT.Prestige;
using EFT.Quests;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2002184")]
[UsedImplicitly]
public class NarratePlayer : LocalPlayer
{
    [Token(Token = "0x2002185")]
    private sealed class NarrateSlotObserver<T> : SlotObserver<T>
        where T : class, IItemComponent
    {
        [Serializable]
        [Token(Token = "0x2002186")]
        [CompilerGenerated]
        private sealed class _003C_003Ec
        {
            [Token(Token = "0x400C13A")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public static readonly _003C_003Ec _003C_003E9;

            [Token(Token = "0x400C13B")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public static Action _003C_003E9__2_1;

            [Token(Token = "0x400C13C")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public static Func<T, Action, Action> _003C_003E9__2_0;

            [Token(Token = "0x600D8A8")]
            static _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8A8 token=0x600D8A8 RVA=unavailable");
            }

            [Token(Token = "0x600D8A9")]
            public _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8A9 token=0x600D8A9 RVA=unavailable");
            }

            [Token(Token = "0x600D8AA")]
            internal Action _003C_002Ector_003Eb__2_0(T _, Action _)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8AA token=0x600D8AA RVA=unavailable");
            }

            [Token(Token = "0x600D8AB")]
            internal void _003C_002Ector_003Eb__2_1()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8AB token=0x600D8AB RVA=unavailable");
            }
        }

        [Token(Token = "0x17001EDD")]
        public override T Component
        {
            [Token(Token = "0x600D8A6")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8A6 token=0x600D8A6 RVA=unavailable"); }
        }

        [Token(Token = "0x600D8A7")]
        public NarrateSlotObserver(Slot slot)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8A7 token=0x600D8A7 RVA=unavailable");
        }
    }

    [Serializable]
    [Token(Token = "0x2002187")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400C13D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400C13E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Action _003C_003E9__2_0;

        [Token(Token = "0x600D8AC")]
        [Address(RVA = "0xBAD750", Offset = "0xBAC150", VA = "0x180BAD750")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8AC token=0x600D8AC RVA=0xBAD750");
        }

        [Token(Token = "0x600D8AD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8AD token=0x600D8AD RVA=0x6C2000");
        }

        [Token(Token = "0x600D8AE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CCreate_003Eb__2_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8AE token=0x600D8AE RVA=0x6C2000");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002188")]
    [CompilerGenerated]
    private struct _003CCreate_003Ed__2 : IAsyncStateMachine
    {
        [Token(Token = "0x400C13F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400C140")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<NarratePlayer> _003C_003Et__builder;

        [Token(Token = "0x400C141")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public GameWorld gameWorld;

        [Token(Token = "0x400C142")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public int playerId;

        [Token(Token = "0x400C143")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        public Vector3 position;

        [Token(Token = "0x400C144")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public EUpdateQueue updateQueue;

        [Token(Token = "0x400C145")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
        public EUpdateMode armsUpdateMode;

        [Token(Token = "0x400C146")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public EUpdateMode bodyUpdateMode;

        [Token(Token = "0x400C147")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public CharacterControllerSpawner.Mode characterControllerMode;

        [Token(Token = "0x400C148")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public Func<float> getSensitivity;

        [Token(Token = "0x400C149")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public Func<float> getAimingSensitivity;

        [Token(Token = "0x400C14A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        public string prefix;

        [Token(Token = "0x400C14B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        public bool aiControl;

        [Token(Token = "0x400C14C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        public Profile profile;

        [Token(Token = "0x400C14D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        public Quaternion rotation;

        [Token(Token = "0x400C14E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        public string layerName;

        [Token(Token = "0x400C14F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        public EPointOfView pointOfView;

        [Token(Token = "0x400C150")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
        public IStatisticsManager statisticsManager;

        [Token(Token = "0x400C151")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
        public QuestController questController;

        [Token(Token = "0x400C152")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
        public AchievementsController achievementsController;

        [Token(Token = "0x400C153")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
        public PrestigeController prestigeController;

        [Token(Token = "0x400C154")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
        public BaseTraderDialogController dialogController;

        [Token(Token = "0x400C155")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
        private NarratePlayer _003Cplayer_003E5__2;

        [Token(Token = "0x400C156")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600D8AF")]
        [Address(RVA = "0xBAD7F0", Offset = "0xBAC1F0", VA = "0x180BAD7F0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8AF token=0x600D8AF RVA=0xBAD7F0");
        }

        [Token(Token = "0x600D8B0")]
        [Address(RVA = "0xBAE440", Offset = "0xBACE40", VA = "0x180BAE440", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8B0 token=0x600D8B0 RVA=0xBAE440");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002189")]
    [CompilerGenerated]
    private struct _003COnGameSessionEnd_003Ed__3 : IAsyncStateMachine
    {
        [Token(Token = "0x400C157")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400C158")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400C159")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public NarratePlayer _003C_003E4__this;

        [Token(Token = "0x400C15A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ExitStatus exitStatus;

        [Token(Token = "0x400C15B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        public float pastTime;

        [Token(Token = "0x400C15C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public string locationId;

        [Token(Token = "0x400C15D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public string exitName;

        [Token(Token = "0x400C15E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600D8B1")]
        [Address(RVA = "0xBAE4B0", Offset = "0xBACEB0", VA = "0x180BAE4B0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8B1 token=0x600D8B1 RVA=0xBAE4B0");
        }

        [Token(Token = "0x600D8B2")]
        [Address(RVA = "0xBAE950", Offset = "0xBAD350", VA = "0x180BAE950", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8B2 token=0x600D8B2 RVA=0xBAE950");
        }
    }

    [Token(Token = "0x400C138")]
    private const float HORIZONTAL_LOOK_LIMIT = 16f;

    [Token(Token = "0x400C139")]
    private const float VERTICAL_LOOK_LIMIT = 4f;

    [Token(Token = "0x600D899")]
    [Address(RVA = "0xBAC930", Offset = "0xBAB330", VA = "0x180BAC930")]
    [AsyncStateMachine(typeof(_003CCreate_003Ed__2))]
    public static Task<NarratePlayer> Create(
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
        QuestController questController,
        AchievementsController achievementsController,
        PrestigeController prestigeController,
        BaseTraderDialogController dialogController
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D899 token=0x600D899 RVA=0xBAC930");
    }

    [Token(Token = "0x600D89A")]
    [Address(RVA = "0xBACF20", Offset = "0xBAB920", VA = "0x180BACF20", Slot = "225")]
    [AsyncStateMachine(typeof(_003COnGameSessionEnd_003Ed__3))]
    public override Task OnGameSessionEnd(ExitStatus exitStatus, float pastTime, string locationId, string exitName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D89A token=0x600D89A RVA=0xBACF20");
    }

    [Token(Token = "0x600D89B")]
    [Address(RVA = "0xBAD1C0", Offset = "0xBABBC0", VA = "0x180BAD1C0", Slot = "74")]
    public override (Vector2, Vector2) ApplyLookLimit(EFTHardSettings hardSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D89B token=0x600D89B RVA=0xBAD1C0");
    }

    [Token(Token = "0x600D89C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "228")]
    public override void ExecuteSkill(Action action)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D89C token=0x600D89C RVA=0x6C2000");
    }

    [Token(Token = "0x600D89D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "189")]
    public override void ExecuteShotSkill(Item weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D89D token=0x600D89D RVA=0x6C2000");
    }

    [Token(Token = "0x600D89E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "137")]
    protected override void OnSkillLevelChanged(BaseSkill skill)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D89E token=0x600D89E RVA=0x6C2000");
    }

    [Token(Token = "0x600D89F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "139")]
    protected override void OnWeaponMastered(Mastering masterSkill)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D89F token=0x600D89F RVA=0x6C2000");
    }

    [Token(Token = "0x600D8A0")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "143")]
    protected override void InitVaultingComponent(bool aiControlled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8A0 token=0x600D8A0 RVA=0x6C2000");
    }

    [Token(Token = "0x600D8A1")]
    [Address(RVA = "0xBAD210", Offset = "0xBABC10", VA = "0x180BAD210", Slot = "144")]
    protected override void CreateSlotObservers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8A1 token=0x600D8A1 RVA=0xBAD210");
    }

    [Token(Token = "0x600D8A2")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "155")]
    public override void OnHealthEffectAdded(IHealthEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8A2 token=0x600D8A2 RVA=0x6C2000");
    }

    [Token(Token = "0x600D8A3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "93")]
    public override void OnHealthEffectVisualAdded(IHealthEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8A3 token=0x600D8A3 RVA=0x6C2000");
    }

    [Token(Token = "0x600D8A4")]
    [Address(RVA = "0xBAD740", Offset = "0xBAC140", VA = "0x180BAD740")]
    public NarratePlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8A4 token=0x600D8A4 RVA=0xBAD740");
    }

    [Token(Token = "0x600D8A5")]
    [Address(RVA = "0xB7B910", Offset = "0xB7A310", VA = "0x180B7B910")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task _003C_003En__0(ExitStatus exitStatus, float pastTime, string locationId, string exitName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8A5 token=0x600D8A5 RVA=0xB7B910");
    }
}
