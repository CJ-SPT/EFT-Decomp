// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x20037F2")]
public class ArenaEftItemTransferGridView : GridView
{
    [Token(Token = "0x4011FF1")]
    [FieldOffset(Offset = "0x108")]
    [CompilerGenerated]
    private Action<Item, GridItemAddress> m_OnItemSelected;

    [Token(Token = "0x1400044A")]
    public event Action<Item, GridItemAddress> OnItemSelected
    {
        [Token(Token = "0x6015709")]
        [Address(RVA = "0x14D8F50", Offset = "0x14D7950", VA = "0x1814D8F50")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015709 token=0x6015709 RVA=0x14D8F50"); }
        [Token(Token = "0x601570A")]
        [Address(RVA = "0x14D9070", Offset = "0x14D7A70", VA = "0x1814D9070")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601570A token=0x601570A RVA=0x14D9070"); }
    }

    [Token(Token = "0x601570B")]
    [Address(RVA = "0x14D9190", Offset = "0x14D7B90", VA = "0x1814D9190", Slot = "31")]
    public override bool CanAccept(DragItemContext itemContext, ItemContext targetItemContext, out OperationResult operation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601570B token=0x601570B RVA=0x14D9190");
    }

    [Token(Token = "0x601570C")]
    [Address(RVA = "0x14D9610", Offset = "0x14D8010", VA = "0x1814D9610", Slot = "32")]
    public override Task AcceptItem(DragItemContext itemContext, ItemContext targetItemContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601570C token=0x601570C RVA=0x14D9610");
    }

    [Token(Token = "0x601570D")]
    [Address(RVA = "0x14D9710", Offset = "0x14D8110", VA = "0x1814D9710")]
    public ArenaEftItemTransferGridView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601570D token=0x601570D RVA=0x14D9710");
    }
}
