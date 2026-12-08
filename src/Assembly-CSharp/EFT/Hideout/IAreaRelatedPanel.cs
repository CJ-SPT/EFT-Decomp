// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Threading.Tasks;
using EFT.InventoryLogic;
using EFT.UI;
using Il2CppDummyDll;

namespace EFT.Hideout;

[Token(Token = "0x20025D5")]
public interface IAreaRelatedPanel : IUIView, IDisposable
{
    [Token(Token = "0x600EDFE")]
    Task Show(
        RelatedData info,
        Stage stage,
        ELevelType levelType,
        AreaData areaData,
        InventoryController inventoryController,
        IEftSession session
    );
}
