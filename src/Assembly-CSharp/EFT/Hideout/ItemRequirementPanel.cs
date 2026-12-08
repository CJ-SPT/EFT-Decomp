// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UI;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Hideout;

[Token(Token = "0x200265B")]
public sealed class ItemRequirementPanel : UIElement, IRequirementPanel, IUIView, IDisposable
{
    [Token(Token = "0x200265C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass1_0
    {
        [Token(Token = "0x400D70D")]
        [FieldOffset(Offset = "0x10")]
        public ItemRequirement itemRequirement;

        [Token(Token = "0x400D70E")]
        [FieldOffset(Offset = "0x18")]
        public ItemRequirementPanel _003C_003E4__this;

        [Token(Token = "0x400D70F")]
        [FieldOffset(Offset = "0x20")]
        public bool ignoreFulfillment;

        [Token(Token = "0x600F084")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass1_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F084 token=0x600F084 RVA=0x6C2000");
        }

        [Token(Token = "0x600F085")]
        [Address(RVA = "0xDBBB10", Offset = "0xDBA510", VA = "0x180DBBB10")]
        internal void _003CShow_003Eg__UpdateFulfillment_007C0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F085 token=0x600F085 RVA=0xDBBB10");
        }
    }

    [Token(Token = "0x400D70C")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private HideoutItemViewFactory _itemIconViewFactory;

    [Token(Token = "0x600F082")]
    [Address(RVA = "0xDBB670", Offset = "0xDBA070", VA = "0x180DBB670", Slot = "19")]
    public void Show(
        ItemUiContext itemUiContext,
        InventoryController inventoryController,
        Requirement requirement,
        EAreaType areaType,
        bool ignoreFulfillment
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F082 token=0x600F082 RVA=0xDBB670");
    }

    [Token(Token = "0x600F083")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public ItemRequirementPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F083 token=0x600F083 RVA=0xBD6320");
    }
}
