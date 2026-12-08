// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI.DragAndDrop;

[Token(Token = "0x2003EC2")]
public sealed class ModSlotView : SlotView, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
    [Token(Token = "0x2003EC3")]
    public struct TooltipData
    {
        [Token(Token = "0x40144F6")]
        [FieldOffset(Offset = "0x0")]
        public string Error;

        [Token(Token = "0x40144F7")]
        [FieldOffset(Offset = "0x8")]
        public string ItemName;

        [Token(Token = "0x6017E3F")]
        [Address(RVA = "0x1845D90", Offset = "0x1844790", VA = "0x181845D90", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E3F token=0x6017E3F RVA=0x1845D90");
        }
    }

    [Token(Token = "0x2003EC4")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x40144F8")]
        [FieldOffset(Offset = "0x0")]
        public static Func<Type, Sprite> _003C0_003E__LoadModIconSprite;
    }

    [Serializable]
    [Token(Token = "0x2003EC5")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40144F9")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40144FA")]
        [FieldOffset(Offset = "0x8")]
        public static Func<ItemFilter, IEnumerable<MongoID>> _003C_003E9__14_0;

        [Token(Token = "0x40144FB")]
        [FieldOffset(Offset = "0x10")]
        public static Func<ItemFilter, bool> _003C_003E9__14_1;

        [Token(Token = "0x40144FC")]
        [FieldOffset(Offset = "0x18")]
        public static Func<ItemFilter, IEnumerable<MongoID>> _003C_003E9__14_2;

        [Token(Token = "0x40144FD")]
        [FieldOffset(Offset = "0x20")]
        public static Func<Sprite, bool> _003C_003E9__14_4;

        [Token(Token = "0x6017E40")]
        [Address(RVA = "0x1845EC0", Offset = "0x18448C0", VA = "0x181845EC0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E40 token=0x6017E40 RVA=0x1845EC0");
        }

        [Token(Token = "0x6017E41")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E41 token=0x6017E41 RVA=0x6C2000");
        }

        [Token(Token = "0x6017E42")]
        [Address(RVA = "0xAD7900", Offset = "0xAD6300", VA = "0x180AD7900")]
        internal IEnumerable<MongoID> _003CSetFilters_003Eb__14_0(ItemFilter x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E42 token=0x6017E42 RVA=0xAD7900");
        }

        [Token(Token = "0x6017E43")]
        [Address(RVA = "0x1082450", Offset = "0x1080E50", VA = "0x181082450")]
        internal bool _003CSetFilters_003Eb__14_1(ItemFilter x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E43 token=0x6017E43 RVA=0x1082450");
        }

        [Token(Token = "0x6017E44")]
        [Address(RVA = "0x1082470", Offset = "0x1080E70", VA = "0x181082470")]
        internal IEnumerable<MongoID> _003CSetFilters_003Eb__14_2(ItemFilter x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E44 token=0x6017E44 RVA=0x1082470");
        }

        [Token(Token = "0x6017E45")]
        [Address(RVA = "0x1845F60", Offset = "0x1844960", VA = "0x181845F60")]
        internal bool _003CSetFilters_003Eb__14_4(Sprite sprite)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E45 token=0x6017E45 RVA=0x1845F60");
        }
    }

    [Token(Token = "0x2003EC6")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass14_0
    {
        [Token(Token = "0x40144FE")]
        [FieldOffset(Offset = "0x10")]
        public IEnumerable<Type> excludeTypes;

        [Token(Token = "0x6017E46")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass14_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E46 token=0x6017E46 RVA=0x6C2000");
        }

        [Token(Token = "0x6017E47")]
        [Address(RVA = "0x1846030", Offset = "0x1844A30", VA = "0x181846030")]
        internal bool _003CSetFilters_003Eb__3(Type t)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E47 token=0x6017E47 RVA=0x1846030");
        }
    }

    [Token(Token = "0x2003EC7")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass14_1
    {
        [Token(Token = "0x40144FF")]
        [FieldOffset(Offset = "0x10")]
        public Type t;

        [Token(Token = "0x6017E48")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass14_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E48 token=0x6017E48 RVA=0x6C2000");
        }

        [Token(Token = "0x6017E49")]
        [Address(RVA = "0x17E6530", Offset = "0x17E4F30", VA = "0x1817E6530")]
        internal bool _003CSetFilters_003Eb__5(Type excludedType)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E49 token=0x6017E49 RVA=0x17E6530");
        }
    }

    [Token(Token = "0x40144F0")]
    [FieldOffset(Offset = "0x170")]
    [SerializeField]
    private CanvasGroup _canvasGroup;

    [Token(Token = "0x40144F1")]
    [FieldOffset(Offset = "0x178")]
    [SerializeField]
    private TextMeshProUGUI _slotName;

    [Token(Token = "0x40144F2")]
    [FieldOffset(Offset = "0x180")]
    [SerializeField]
    private RectTransform _filtersGroup;

    [Token(Token = "0x40144F3")]
    [FieldOffset(Offset = "0x188")]
    [SerializeField]
    private Sprite _uncheckedChamberSprite;

    [Token(Token = "0x40144F4")]
    [FieldOffset(Offset = "0x190")]
    private TooltipData _tooltipData;

    [Token(Token = "0x40144F5")]
    [FieldOffset(Offset = "0x1A0")]
    private bool _locked;

    [Token(Token = "0x6017E33")]
    [Address(RVA = "0x1843FF0", Offset = "0x18429F0", VA = "0x181843FF0")]
    public void SetLocked(KeyValuePair<EModLockedState, TooltipData> lockedState, Slot slot, Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E33 token=0x6017E33 RVA=0x1843FF0");
    }

    [Token(Token = "0x6017E34")]
    [Address(RVA = "0x18443B0", Offset = "0x1842DB0", VA = "0x1818443B0")]
    public void SetActiveCamora(Item item, EModLockedState lockedState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E34 token=0x6017E34 RVA=0x18443B0");
    }

    [Token(Token = "0x6017E35")]
    [Address(RVA = "0x18445C0", Offset = "0x1842FC0", VA = "0x1818445C0")]
    private void SetUnknownIconStatus(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E35 token=0x6017E35 RVA=0x18445C0");
    }

    [Token(Token = "0x6017E36")]
    [Address(RVA = "0x18447A0", Offset = "0x18431A0", VA = "0x1818447A0")]
    private void ModLock(bool locked, Slot slot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E36 token=0x6017E36 RVA=0x18447A0");
    }

    [Token(Token = "0x6017E37")]
    [Address(RVA = "0x1844820", Offset = "0x1843220", VA = "0x181844820", Slot = "31")]
    protected override ItemView CreateItemViewKernel(Item item, IItemOwner itemOwner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E37 token=0x6017E37 RVA=0x1844820");
    }

    [Token(Token = "0x6017E38")]
    [Address(RVA = "0x1844880", Offset = "0x1843280", VA = "0x181844880")]
    public void Show(Slot slot, ItemContext parentItemContext, ItemController inventoryController, ItemUiContext itemUiContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E38 token=0x6017E38 RVA=0x1844880");
    }

    [Token(Token = "0x6017E39")]
    [Address(RVA = "0x1844D70", Offset = "0x1843770", VA = "0x181844D70", Slot = "32")]
    protected override void SetupItemView(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E39 token=0x6017E39 RVA=0x1844D70");
    }

    [Token(Token = "0x6017E3A")]
    [Address(RVA = "0x1844EB0", Offset = "0x18438B0", VA = "0x181844EB0")]
    private void SetFilters(Slot slot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E3A token=0x6017E3A RVA=0x1844EB0");
    }

    [Token(Token = "0x6017E3B")]
    [Address(RVA = "0x18459C0", Offset = "0x18443C0", VA = "0x1818459C0", Slot = "38")]
    public void OnPointerEnter([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E3B token=0x6017E3B RVA=0x18459C0");
    }

    [Token(Token = "0x6017E3C")]
    [Address(RVA = "0x1845B00", Offset = "0x1844500", VA = "0x181845B00")]
    private bool TryGetArmorSlot(out ArmorSlot outArmorSlot, out ArmorPlate outArmorPlate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E3C token=0x6017E3C RVA=0x1845B00");
    }

    [Token(Token = "0x6017E3D")]
    [Address(RVA = "0x1845D00", Offset = "0x1844700", VA = "0x181845D00", Slot = "39")]
    public void OnPointerExit([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E3D token=0x6017E3D RVA=0x1845D00");
    }

    [Token(Token = "0x6017E3E")]
    [Address(RVA = "0x1845D40", Offset = "0x1844740", VA = "0x181845D40")]
    public ModSlotView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E3E token=0x6017E3E RVA=0x1845D40");
    }
}
