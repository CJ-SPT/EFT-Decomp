// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x20030F1")]
public interface IFavoriteContextComponent
{
    [Token(Token = "0x17003001")]
    FavoriteItemsStorage FavoriteItems
    {
        [Token(Token = "0x6012AB0")]
        get;
    }

    [Token(Token = "0x17003002")]
    bool AddingToFavoriteAvailable
    {
        [Token(Token = "0x6012AB1")]
        get;
    }

    [Token(Token = "0x6012AB2")]
    bool ShouldSetFavoriteIcon(Item item, out bool isFavorite);
}
