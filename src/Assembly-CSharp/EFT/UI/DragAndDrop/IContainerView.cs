// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Threading.Tasks;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.UI.DragAndDrop;

[Token(Token = "0x2003EBF")]
public interface IContainerView
{
    [Token(Token = "0x6017E2B")]
    void HighlightItemViewPosition(DragItemContext itemContext, [CanBeNull] ItemContext targetItemContext, bool preview);

    [Token(Token = "0x6017E2C")]
    void DisableHighlight();

    [Token(Token = "0x6017E2D")]
    void DragStarted();

    [Token(Token = "0x6017E2E")]
    void DragCancelled();

    [Token(Token = "0x6017E2F")]
    bool CanAccept(DragItemContext itemContext, [CanBeNull] ItemContext targetItemContext, out OperationResult operation);

    [Token(Token = "0x6017E30")]
    bool CanDrag(ItemContext itemContext);

    [Token(Token = "0x6017E31")]
    Task AcceptItem(DragItemContext itemContext, [CanBeNull] ItemContext targetItemContext);
}
