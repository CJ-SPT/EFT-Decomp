// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using EFT.InventoryLogic;
using EFT.Quests;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x2003B7A")]
public interface IConditionalObjectivesView
{
    [Token(Token = "0x60169F8")]
    void Show<TConditional>(
        ConditionalController<TConditional> controller,
        ItemController itemController,
        ConditionCollection conditions,
        IConditional conditional
    )
        where TConditional : Conditional<TConditional>;

    [Token(Token = "0x60169F9")]
    void CloseView();
}
