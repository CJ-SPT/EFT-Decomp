// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.UI.DragAndDrop;

[Token(Token = "0x2003EB1")]
public class FastAccessGrenadeItemView : QuickSlotView, ISetInHandsHandler, IItemRelatedView, IRemoveFromHandsHandler
{
    [Serializable]
    [Token(Token = "0x2003EB2")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x401449D")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x401449E")]
        [FieldOffset(Offset = "0x8")]
        public static Comparison<ThrowWeap> _003C_003E9__9_1;

        [Token(Token = "0x6017DDA")]
        [Address(RVA = "0x183A050", Offset = "0x1838A50", VA = "0x18183A050")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DDA token=0x6017DDA RVA=0x183A050");
        }

        [Token(Token = "0x6017DDB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DDB token=0x6017DDB RVA=0x6C2000");
        }

        [Token(Token = "0x6017DDC")]
        [Address(RVA = "0x183A0F0", Offset = "0x1838AF0", VA = "0x18183A0F0")]
        internal int _003COnItemAdded_003Eb__9_1(ThrowWeap x, ThrowWeap y)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DDC token=0x6017DDC RVA=0x183A0F0");
        }
    }

    [Token(Token = "0x2003EB3")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass10_0
    {
        [Token(Token = "0x401449F")]
        [FieldOffset(Offset = "0x10")]
        public RemoveItemEventArgs obj;

        [Token(Token = "0x6017DDD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass10_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DDD token=0x6017DDD RVA=0x6C2000");
        }

        [Token(Token = "0x6017DDE")]
        [Address(RVA = "0x183A200", Offset = "0x1838C00", VA = "0x18183A200")]
        internal bool _003COnItemRemoved_003Eb__0(Slot slot)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DDE token=0x6017DDE RVA=0x183A200");
        }
    }

    [Token(Token = "0x2003EB4")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass9_0
    {
        [Token(Token = "0x40144A0")]
        [FieldOffset(Offset = "0x10")]
        public AddItemEventArgs obj;

        [Token(Token = "0x6017DDF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass9_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DDF token=0x6017DDF RVA=0x6C2000");
        }

        [Token(Token = "0x6017DE0")]
        [Address(RVA = "0x183A2A0", Offset = "0x1838CA0", VA = "0x18183A2A0")]
        internal bool _003COnItemAdded_003Eb__0(Slot slot)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DE0 token=0x6017DE0 RVA=0x183A2A0");
        }
    }

    [Token(Token = "0x401449B")]
    [FieldOffset(Offset = "0xE0")]
    private List<ThrowWeap> _sortedGrenadeList;

    [Token(Token = "0x401449C")]
    [FieldOffset(Offset = "0xE8")]
    private CompositeDisposable _unsubscribe;

    [Token(Token = "0x17003C34")]
    private ThrowWeap TopPriorityGrenade
    {
        [Token(Token = "0x6017DCC")]
        [Address(RVA = "0x18381E0", Offset = "0x1836BE0", VA = "0x1818381E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DCC token=0x6017DCC RVA=0x18381E0"); }
        [Token(Token = "0x6017DCD")]
        [Address(RVA = "0x1838220", Offset = "0x1836C20", VA = "0x181838220")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DCD token=0x6017DCD RVA=0x1838220"); }
    }

    [Token(Token = "0x6017DCE")]
    [Address(RVA = "0x18382A0", Offset = "0x1836CA0", VA = "0x1818382A0")]
    public void Show(InventoryController inventoryController, ItemUiContext itemUiContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DCE token=0x6017DCE RVA=0x18382A0");
    }

    [Token(Token = "0x6017DCF")]
    [Address(RVA = "0x1838BA0", Offset = "0x18375A0", VA = "0x181838BA0")]
    private void SetNewTopPriorityGrenade()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DCF token=0x6017DCF RVA=0x1838BA0");
    }

    [Token(Token = "0x6017DD0")]
    [Address(RVA = "0xC091D0", Offset = "0xC07BD0", VA = "0x180C091D0", Slot = "38")]
    public override bool CanAccept(DragItemContext itemContext, ItemContext targetItemContext, out OperationResult operation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DD0 token=0x6017DD0 RVA=0xC091D0");
    }

    [Token(Token = "0x6017DD1")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "37")]
    public override bool CanDrag(ItemContext itemContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DD1 token=0x6017DD1 RVA=0x6C3680");
    }

    [Token(Token = "0x6017DD2")]
    [Address(RVA = "0x1838DE0", Offset = "0x18377E0", VA = "0x181838DE0")]
    public void OnItemAdded(AddItemEventArgs obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DD2 token=0x6017DD2 RVA=0x1838DE0");
    }

    [Token(Token = "0x6017DD3")]
    [Address(RVA = "0x1839450", Offset = "0x1837E50", VA = "0x181839450")]
    public void OnItemRemoved(RemoveItemEventArgs obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DD3 token=0x6017DD3 RVA=0x1839450");
    }

    [Token(Token = "0x6017DD4")]
    [Address(RVA = "0x1839A90", Offset = "0x1838490", VA = "0x181839A90", Slot = "39")]
    private void EFT_002EISetInHandsHandler_002EOnSetInHands(SetInHandsEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DD4 token=0x6017DD4 RVA=0x1839A90");
    }

    [Token(Token = "0x6017DD5")]
    [Address(RVA = "0x1839C80", Offset = "0x1838680", VA = "0x181839C80", Slot = "40")]
    private void EFT_002EIRemoveFromHandsHandler_002EOnRemoveFromHands(RemoveFromHandsEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DD5 token=0x6017DD5 RVA=0x1839C80");
    }

    [Token(Token = "0x6017DD6")]
    [Address(RVA = "0x1839D60", Offset = "0x1838760", VA = "0x181839D60", Slot = "33")]
    public override void Hide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DD6 token=0x6017DD6 RVA=0x1839D60");
    }

    [Token(Token = "0x6017DD7")]
    [Address(RVA = "0x1839E40", Offset = "0x1838840", VA = "0x181839E40")]
    public FastAccessGrenadeItemView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DD7 token=0x6017DD7 RVA=0x1839E40");
    }

    [Token(Token = "0x6017DD8")]
    [Address(RVA = "0x1839F10", Offset = "0x1838910", VA = "0x181839F10")]
    [CompilerGenerated]
    private void _003CShow_003Eb__5_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DD8 token=0x6017DD8 RVA=0x1839F10");
    }

    [Token(Token = "0x6017DD9")]
    [Address(RVA = "0x1839FB0", Offset = "0x18389B0", VA = "0x181839FB0")]
    [CompilerGenerated]
    private void _003CShow_003Eb__5_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DD9 token=0x6017DD9 RVA=0x1839FB0");
    }
}
