// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using EFT.UI;
using Il2CppDummyDll;

namespace EFT.Hideout;

[Token(Token = "0x200265D")]
public interface IRequirementPanel : IUIView, IDisposable
{
    [Token(Token = "0x600F086")]
    void Show(
        ItemUiContext itemUiContext,
        InventoryController inventoryController,
        Requirement requirement,
        EAreaType areaType,
        bool ignoreFulfillment
    );
}
