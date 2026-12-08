// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.HealthSystem;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using EFT.UI.Insurance;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003932")]
public class InventoryScreenQuickAccessPanel : UIInputNode
{
    [Serializable]
    [Token(Token = "0x2003933")]
    public class BoundSlotViewDictionary : SerializableEnumDictionary<EBoundItem, BoundSlotView>
    {
        [Token(Token = "0x6015E2C")]
        [Address(RVA = "0x1599560", Offset = "0x1597F60", VA = "0x181599560")]
        public BoundSlotViewDictionary()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E2C token=0x6015E2C RVA=0x1599560");
        }
    }

    [Serializable]
    [Token(Token = "0x2003934")]
    public class BoundItemViewDictionary : SerializableEnumDictionary<EBoundItem, BoundItemView>
    {
        [Token(Token = "0x6015E2D")]
        [Address(RVA = "0x15995A0", Offset = "0x1597FA0", VA = "0x1815995A0")]
        public BoundItemViewDictionary()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E2D token=0x6015E2D RVA=0x15995A0");
        }
    }

    [Serializable]
    [Token(Token = "0x2003935")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4012689")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x401268A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Callback<IGrenadeController> _003C_003E9__27_0;

        [Token(Token = "0x6015E2E")]
        [Address(RVA = "0x15995E0", Offset = "0x1597FE0", VA = "0x1815995E0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E2E token=0x6015E2E RVA=0x15995E0");
        }

        [Token(Token = "0x6015E2F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E2F token=0x6015E2F RVA=0x6C2000");
        }

        [Token(Token = "0x6015E30")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CShowGrenadeSelector_003Eb__27_0(Result<IGrenadeController> callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E30 token=0x6015E30 RVA=0x6C2000");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003936")]
    [CompilerGenerated]
    private struct _003CShowAmmoSelector_003Ed__34 : IAsyncStateMachine
    {
        [Token(Token = "0x401268B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401268C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x401268D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public InventoryScreenQuickAccessPanel _003C_003E4__this;

        [Token(Token = "0x401268E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public EBoundItem slot;

        [Token(Token = "0x401268F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public IEnumerable<Item> ammo;

        [Token(Token = "0x4012690")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public InventoryController controller;

        [Token(Token = "0x4012691")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public Weapon weapon;

        [Token(Token = "0x4012692")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private BoundSlotView _003CslotView_003E5__2;

        [Token(Token = "0x4012693")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter<Item> _003C_003Eu__1;

        [Token(Token = "0x6015E31")]
        [Address(RVA = "0x1599680", Offset = "0x1598080", VA = "0x181599680", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E31 token=0x6015E31 RVA=0x1599680");
        }

        [Token(Token = "0x6015E32")]
        [Address(RVA = "0x1599BF0", Offset = "0x15985F0", VA = "0x181599BF0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E32 token=0x6015E32 RVA=0x1599BF0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003937")]
    [CompilerGenerated]
    private struct _003CShowGrenadeSelector_003Ed__27 : IAsyncStateMachine
    {
        [Token(Token = "0x4012694")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4012695")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4012696")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public InventoryScreenQuickAccessPanel _003C_003E4__this;

        [Token(Token = "0x4012697")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public EBoundItem slot;

        [Token(Token = "0x4012698")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public ThrowWeap grenade;

        [Token(Token = "0x4012699")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public InventoryController controller;

        [Token(Token = "0x401269A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private QuickSlotView _003CslotView_003E5__2;

        [Token(Token = "0x401269B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<ThrowWeap> _003C_003Eu__1;

        [Token(Token = "0x6015E33")]
        [Address(RVA = "0x1599C50", Offset = "0x1598650", VA = "0x181599C50", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E33 token=0x6015E33 RVA=0x1599C50");
        }

        [Token(Token = "0x6015E34")]
        [Address(RVA = "0x159A4B0", Offset = "0x1598EB0", VA = "0x18159A4B0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E34 token=0x6015E34 RVA=0x159A4B0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003938")]
    [CompilerGenerated]
    private struct _003CShowHealingSelector_003Ed__28 : IAsyncStateMachine
    {
        [Token(Token = "0x401269C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401269D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x401269E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public InventoryScreenQuickAccessPanel _003C_003E4__this;

        [Token(Token = "0x401269F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public EBoundItem boundIndex;

        [Token(Token = "0x40126A0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Item item;

        [Token(Token = "0x40126A1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public IHealthController healthController;

        [Token(Token = "0x40126A2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public List<EBodyPart> limbs;

        [Token(Token = "0x40126A3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private BoundItemView _003Cview_003E5__2;

        [Token(Token = "0x40126A4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter<EBodyPart?> _003C_003Eu__1;

        [Token(Token = "0x6015E35")]
        [Address(RVA = "0x159A510", Offset = "0x1598F10", VA = "0x18159A510", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E35 token=0x6015E35 RVA=0x159A510");
        }

        [Token(Token = "0x6015E36")]
        [Address(RVA = "0x159AD00", Offset = "0x1599700", VA = "0x18159AD00", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E36 token=0x6015E36 RVA=0x159AD00");
        }
    }

    [Token(Token = "0x401267F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private bool IsDisabled__BackingField;

    [Token(Token = "0x4012680")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private FastAccessGrenadeItemView _grenadeSlot;

    [Token(Token = "0x4012681")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private BoundSlotViewDictionary _boundSlots;

    [Token(Token = "0x4012682")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private BoundItemViewDictionary _boundItems;

    [Token(Token = "0x4012683")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private HealingLimbSelector healingSelector;

    [Token(Token = "0x4012684")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private AmmoSelector ammoSelector;

    [Token(Token = "0x4012685")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private GrenadeSelector grenadeSelector;

    [Token(Token = "0x4012686")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private BattleUIComponentAnimation _animation;

    [Token(Token = "0x4012687")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private GamePlayerOwner _playerOwner;

    [Token(Token = "0x4012688")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private InsuranceCompany _insurance;

    [Token(Token = "0x170038CA")]
    public bool IsDisabled
    {
        [Token(Token = "0x6015E15")]
        [Address(RVA = "0xA53B50", Offset = "0xA52550", VA = "0x180A53B50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06015E15 nativeRVA=0xA53B50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsDisabled__BackingField;
        }
        [Token(Token = "0x6015E16")]
        [Address(RVA = "0xA53B60", Offset = "0xA52560", VA = "0x180A53B60")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06015E16 nativeRVA=0xA53B60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsDisabled__BackingField = value;
        }
    }

    [Token(Token = "0x6015E17")]
    [Address(RVA = "0x1595C40", Offset = "0x1594640", VA = "0x181595C40")]
    private void ValidateCollections()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E17 token=0x6015E17 RVA=0x1595C40");
    }

    [Token(Token = "0x6015E18")]
    [Address(RVA = "0x1596460", Offset = "0x1594E60", VA = "0x181596460")]
    public void Show(InventoryController inventoryController, ItemUiContext itemUiContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E18 token=0x6015E18 RVA=0x1596460");
    }

    [Token(Token = "0x6015E19")]
    [Address(RVA = "0x1596480", Offset = "0x1594E80", VA = "0x181596480")]
    public void Show(
        InventoryController inventoryController,
        ItemUiContext itemUiContext,
        GamePlayerOwner owner,
        InsuranceCompany insurance
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E19 token=0x6015E19 RVA=0x1596480");
    }

    [Token(Token = "0x6015E1A")]
    [Address(RVA = "0x1596BC0", Offset = "0x15955C0", VA = "0x181596BC0")]
    public void RefreshSelection(Item itemInHands)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E1A token=0x6015E1A RVA=0x1596BC0");
    }

    [Token(Token = "0x6015E1B")]
    [Address(RVA = "0x1596F40", Offset = "0x1595940", VA = "0x181596F40")]
    public void RefreshBoundSlotSelectView(Item itemInHads)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E1B token=0x6015E1B RVA=0x1596F40");
    }

    [Token(Token = "0x6015E1C")]
    [Address(RVA = "0x15970E0", Offset = "0x1595AE0", VA = "0x1815970E0")]
    public void AnimatedShow(bool autohide)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E1C token=0x6015E1C RVA=0x15970E0");
    }

    [Token(Token = "0x6015E1D")]
    [Address(RVA = "0x1597270", Offset = "0x1595C70", VA = "0x181597270")]
    public void AnimatedHide(float delaySeconds = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E1D token=0x6015E1D RVA=0x1597270");
    }

    [Token(Token = "0x6015E1E")]
    [Address(RVA = "0x1597400", Offset = "0x1595E00", VA = "0x181597400")]
    public void Hide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E1E token=0x6015E1E RVA=0x1597400");
    }

    [Token(Token = "0x6015E1F")]
    [Address(RVA = "0x1597B30", Offset = "0x1596530", VA = "0x181597B30")]
    private bool TryFindSlotWithItem(Item item, out EBoundItem result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E1F token=0x6015E1F RVA=0x1597B30");
    }

    [Token(Token = "0x6015E20")]
    [Address(RVA = "0x1597DF0", Offset = "0x15967F0", VA = "0x181597DF0")]
    public void SetItemSelected(EBoundItem slot, bool isSelected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E20 token=0x6015E20 RVA=0x1597DF0");
    }

    [Token(Token = "0x6015E21")]
    [Address(RVA = "0x1597F60", Offset = "0x1596960", VA = "0x181597F60")]
    public void ShowQuickdrawGlowForPistols(bool show, float duration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E21 token=0x6015E21 RVA=0x1597F60");
    }

    [Token(Token = "0x6015E22")]
    [Address(RVA = "0x15982A0", Offset = "0x1596CA0", VA = "0x1815982A0")]
    private bool TryShowSelectors(EBoundItem boundIndex, Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E22 token=0x6015E22 RVA=0x15982A0");
    }

    [Token(Token = "0x6015E23")]
    [Address(RVA = "0x15986B0", Offset = "0x15970B0", VA = "0x1815986B0")]
    [AsyncStateMachine(typeof(_003CShowGrenadeSelector_003Ed__27))]
    private Task ShowGrenadeSelector(EBoundItem slot, InventoryController controller, ThrowWeap grenade)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E23 token=0x6015E23 RVA=0x15986B0");
    }

    [Token(Token = "0x6015E24")]
    [Address(RVA = "0x1598930", Offset = "0x1597330", VA = "0x181598930")]
    [AsyncStateMachine(typeof(_003CShowHealingSelector_003Ed__28))]
    private Task ShowHealingSelector(EBoundItem boundIndex, Item item, IHealthController healthController, List<EBodyPart> limbs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E24 token=0x6015E24 RVA=0x1598930");
    }

    [Token(Token = "0x6015E25")]
    [Address(RVA = "0x1598C00", Offset = "0x1597600", VA = "0x181598C00")]
    private void SetVisibility(bool visible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E25 token=0x6015E25 RVA=0x1598C00");
    }

    [Token(Token = "0x6015E26")]
    [Address(RVA = "0x1598D50", Offset = "0x1597750", VA = "0x181598D50", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E26 token=0x6015E26 RVA=0x1598D50");
    }

    [Token(Token = "0x6015E27")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "13")]
    protected override ECursorResult ShouldLockCursor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E27 token=0x6015E27 RVA=0x6C36F0");
    }

    [Token(Token = "0x6015E28")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    protected override void TranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E28 token=0x6015E28 RVA=0x6C2000");
    }

    [Token(Token = "0x6015E29")]
    [Address(RVA = "0x1598FC0", Offset = "0x15979C0", VA = "0x181598FC0")]
    private bool TryShowAmmoSelector()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E29 token=0x6015E29 RVA=0x1598FC0");
    }

    [Token(Token = "0x6015E2A")]
    [Address(RVA = "0x1599290", Offset = "0x1597C90", VA = "0x181599290")]
    [AsyncStateMachine(typeof(_003CShowAmmoSelector_003Ed__34))]
    private Task ShowAmmoSelector(EBoundItem slot, InventoryController controller, IEnumerable<Item> ammo, Weapon weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E2A token=0x6015E2A RVA=0x1599290");
    }

    [Token(Token = "0x6015E2B")]
    [Address(RVA = "0xDC8C00", Offset = "0xDC7600", VA = "0x180DC8C00")]
    public InventoryScreenQuickAccessPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E2B token=0x6015E2B RVA=0xDC8C00");
    }
}
