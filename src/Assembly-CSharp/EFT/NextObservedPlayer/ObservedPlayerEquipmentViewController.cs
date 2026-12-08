// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Diz.Binding;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A93")]
public sealed class ObservedPlayerEquipmentViewController : IDisposable
{
    [Serializable]
    [Token(Token = "0x2002A94")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400EB5A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400EB5B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<TacticalComboVisualController, string> _003C_003E9__18_0;

        [Token(Token = "0x400EB5C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<TacticalComboVisualController, TacticalComboVisualController> _003C_003E9__18_1;

        [Token(Token = "0x400EB5D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<ContainerCollection, IEnumerable<IContainer>> _003C_003E9__23_0;

        [Token(Token = "0x6010A8E")]
        [Address(RVA = "0xF839A0", Offset = "0xF823A0", VA = "0x180F839A0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A8E token=0x6010A8E RVA=0xF839A0");
        }

        [Token(Token = "0x6010A8F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A8F token=0x6010A8F RVA=0x6C2000");
        }

        [Token(Token = "0x6010A90")]
        [Address(RVA = "0xF83A40", Offset = "0xF82440", VA = "0x180F83A40")]
        internal string _003CValidateHelmetLights_003Eb__18_0(TacticalComboVisualController k)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A90 token=0x6010A90 RVA=0xF83A40");
        }

        [Token(Token = "0x6010A91")]
        [Address(RVA = "0x7BF0C0", Offset = "0x7BDAC0", VA = "0x1807BF0C0")]
        internal TacticalComboVisualController _003CValidateHelmetLights_003Eb__18_1(TacticalComboVisualController v)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A91 token=0x6010A91 RVA=0x7BF0C0");
        }

        [Token(Token = "0x6010A92")]
        [Address(RVA = "0x852580", Offset = "0x850F80", VA = "0x180852580")]
        internal IEnumerable<IContainer> _003CApplyChangeModOnItemCommand_003Eb__23_0(ContainerCollection x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A92 token=0x6010A92 RVA=0x852580");
        }
    }

    [Token(Token = "0x2002A95")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass22_0
    {
        [Token(Token = "0x400EB5E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Slot slot;

        [Token(Token = "0x400EB5F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public ObservedPlayerEquipmentViewController _003C_003E4__this;

        [Token(Token = "0x400EB60")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EquipmentSlot slotType;

        [Token(Token = "0x6010A93")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass22_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A93 token=0x6010A93 RVA=0x6C2000");
        }

        [Token(Token = "0x6010A94")]
        [Address(RVA = "0xF83A70", Offset = "0xF82470", VA = "0x180F83A70")]
        internal void _003CSubscribeSlotVisualChanges_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A94 token=0x6010A94 RVA=0xF83A70");
        }

        [Token(Token = "0x6010A95")]
        [Address(RVA = "0xF83B10", Offset = "0xF82510", VA = "0x180F83B10")]
        internal void _003CSubscribeSlotVisualChanges_003Eg__SlotChangeHandler_007C1(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A95 token=0x6010A95 RVA=0xF83B10");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002A96")]
    [CompilerGenerated]
    private struct _003CApplyHelmetTacticalModeToggle_003Ed__20 : IAsyncStateMachine
    {
        [Token(Token = "0x400EB61")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400EB62")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400EB63")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ObservedPlayerEquipmentViewController _003C_003E4__this;

        [Token(Token = "0x400EB64")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public TacticalModeToggleCommandMessage command;

        [Token(Token = "0x400EB65")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TacticalComboVisualController _003ClightController_003E5__2;

        [Token(Token = "0x400EB66")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6010A96")]
        [Address(RVA = "0xF83B40", Offset = "0xF82540", VA = "0x180F83B40", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A96 token=0x6010A96 RVA=0xF83B40");
        }

        [Token(Token = "0x6010A97")]
        [Address(RVA = "0xF84050", Offset = "0xF82A50", VA = "0x180F84050", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A97 token=0x6010A97 RVA=0xF84050");
        }
    }

    [Token(Token = "0x400EB4E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private BindableState<Item> ItemInHands__BackingField;

    [Token(Token = "0x400EB4F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private PlayerBody _playerBody;

    [Token(Token = "0x400EB50")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private PlayerBones _playerBones;

    [Token(Token = "0x400EB51")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private ObservedPlayerInventoryController _inventoryController;

    [Token(Token = "0x400EB52")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private ObservedPlayerHandsController _handsController;

    [Token(Token = "0x400EB53")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private ObservedPlayerView _player;

    [Token(Token = "0x400EB54")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private bool _isAlive;

    [Token(Token = "0x400EB55")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private readonly CompositeDisposable _disposable;

    [Token(Token = "0x400EB56")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private Dictionary<string, TacticalComboVisualController> _helmetLights;

    [Token(Token = "0x400EB57")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private readonly Dictionary<string, LightsState> _cachedLightStates;

    [Token(Token = "0x400EB58")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly List<EquipmentSlot> VISUAL_ITEMS_WITH_MODS_SLOT_NAMES;

    [Token(Token = "0x400EB59")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static readonly List<EquipmentSlot> VISUAL_ON_BACK_SLOT_NAMES;

    [Token(Token = "0x17002865")]
    public InventoryEquipment Equipment
    {
        [Token(Token = "0x6010A79")]
        [Address(RVA = "0xF7E9A0", Offset = "0xF7D3A0", VA = "0x180F7E9A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A79 token=0x6010A79 RVA=0xF7E9A0"); }
    }

    [Token(Token = "0x17002866")]
    public BindableState<Item> ItemInHands
    {
        [Token(Token = "0x6010A7A")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010A7A nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ItemInHands__BackingField;
        }
        [Token(Token = "0x6010A7B")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A7B token=0x6010A7B RVA=0x700780"); }
    }

    [Token(Token = "0x6010A7C")]
    [Address(RVA = "0xF7E9D0", Offset = "0xF7D3D0", VA = "0x180F7E9D0")]
    public void Initialize(
        PlayerBody playerBody,
        ObservedPlayerHandsController handsController,
        ObservedPlayerInventoryController inventoryController,
        ObservedPlayerSpawnMessage spawnMessage,
        ObservedPlayerView player
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A7C token=0x6010A7C RVA=0xF7E9D0");
    }

    [Token(Token = "0x6010A7D")]
    [Address(RVA = "0xF7F390", Offset = "0xF7DD90", VA = "0x180F7F390")]
    private void ValidateHelmetLights(GameObject parentModel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A7D token=0x6010A7D RVA=0xF7F390");
    }

    [Token(Token = "0x6010A7E")]
    [Address(RVA = "0xF7FD40", Offset = "0xF7E740", VA = "0x180F7FD40")]
    public void Execute(ICommandMessage command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A7E token=0x6010A7E RVA=0xF7FD40");
    }

    [Token(Token = "0x6010A7F")]
    [Address(RVA = "0xF7FF20", Offset = "0xF7E920", VA = "0x180F7FF20")]
    [AsyncStateMachine(typeof(_003CApplyHelmetTacticalModeToggle_003Ed__20))]
    private Task ApplyHelmetTacticalModeToggle(TacticalModeToggleCommandMessage command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A7F token=0x6010A7F RVA=0xF7FF20");
    }

    [Token(Token = "0x6010A80")]
    [Address(RVA = "0xF80130", Offset = "0xF7EB30", VA = "0x180F80130")]
    public void ApplyDeath()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A80 token=0x6010A80 RVA=0xF80130");
    }

    [Token(Token = "0x6010A81")]
    [Address(RVA = "0xF80430", Offset = "0xF7EE30", VA = "0x180F80430")]
    private void SubscribeSlotVisualChanges(EquipmentSlot slotType, Slot slot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A81 token=0x6010A81 RVA=0xF80430");
    }

    [Token(Token = "0x6010A82")]
    [Address(RVA = "0xF80610", Offset = "0xF7F010", VA = "0x180F80610")]
    private void ApplyChangeModOnItemCommand(ChangeModOnItemCommandMessage command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A82 token=0x6010A82 RVA=0xF80610");
    }

    [Token(Token = "0x6010A83")]
    [Address(RVA = "0xF813E0", Offset = "0xF7FDE0", VA = "0x180F813E0")]
    private void ApplyToggleHeadGearCommand(HeadGearToggleCommandMessage headGearToggleCommand)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A83 token=0x6010A83 RVA=0xF813E0");
    }

    [Token(Token = "0x6010A84")]
    [Address(RVA = "0xF81600", Offset = "0xF80000", VA = "0x180F81600")]
    private void ApplyChangeEquipCommand(ChangeEquipCommandMessage changeEquipCommandMessaged)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A84 token=0x6010A84 RVA=0xF81600");
    }

    [Token(Token = "0x6010A85")]
    [Address(RVA = "0xF81890", Offset = "0xF80290", VA = "0x180F81890")]
    private void SyncSlotView(EquipmentSlot slotType, Slot slot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A85 token=0x6010A85 RVA=0xF81890");
    }

    [Token(Token = "0x6010A86")]
    [Address(RVA = "0xF820E0", Offset = "0xF80AE0", VA = "0x180F820E0")]
    private void InitHeadwearModVisuals(GameObject modObject, PlayerBody.SlotView itemSlotView)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A86 token=0x6010A86 RVA=0xF820E0");
    }

    [Token(Token = "0x6010A87")]
    [Address(RVA = "0xF823A0", Offset = "0xF80DA0", VA = "0x180F823A0")]
    private void RefreshHelmetDress(Item helmetItem, PlayerBody.SlotView itemSlotView)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A87 token=0x6010A87 RVA=0xF823A0");
    }

    [Token(Token = "0x6010A88")]
    [Address(RVA = "0xF82570", Offset = "0xF80F70", VA = "0x180F82570")]
    private void EnableRenderOnSlotDispose(PlayerBody.SlotView slotView)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A88 token=0x6010A88 RVA=0xF82570");
    }

    [Token(Token = "0x6010A89")]
    [Address(RVA = "0xF82780", Offset = "0xF81180", VA = "0x180F82780")]
    private void OnWeaponChanged((Item, WeaponPrefab) prev, (Item, WeaponPrefab) next)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A89 token=0x6010A89 RVA=0xF82780");
    }

    [Token(Token = "0x6010A8A")]
    [Address(RVA = "0x7D5FA0", Offset = "0x7D49A0", VA = "0x1807D5FA0", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A8A token=0x6010A8A RVA=0x7D5FA0");
    }

    [Token(Token = "0x6010A8B")]
    [Address(RVA = "0xF82B50", Offset = "0xF81550", VA = "0x180F82B50")]
    public ObservedPlayerEquipmentViewController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A8B token=0x6010A8B RVA=0xF82B50");
    }

    [Token(Token = "0x6010A8C")]
    [Address(RVA = "0xF82DF0", Offset = "0xF817F0", VA = "0x180F82DF0")]
    static ObservedPlayerEquipmentViewController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A8C token=0x6010A8C RVA=0xF82DF0");
    }

    [Token(Token = "0x6010A8D")]
    [Address(RVA = "0xF831E0", Offset = "0xF81BE0", VA = "0x180F831E0")]
    [CompilerGenerated]
    private void _003CInitialize_003Eb__17_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A8D token=0x6010A8D RVA=0xF831E0");
    }
}
