// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002F1B")]
public interface IRecodableItem<T>
    where T : RecodableComponent
{
    [Token(Token = "0x60120FD")]
    T GetRecodableComponent();
}

[Token(Token = "0x2002F1C")]
public interface IRecodableItem
{
    [Token(Token = "0x17002DC5")]
    RecodableComponent RecodableComponent
    {
        [Token(Token = "0x60120FE")]
        get;
    }

    [Token(Token = "0x60120FF")]
    bool IsEncoded();

    [Token(Token = "0x6012100")]
    bool IsInitializedHandler();

    [Token(Token = "0x6012101")]
    void InitializeHandler(Player player);

    [Token(Token = "0x6012102")]
    void OnAddRecodableItem(Player player);

    [Token(Token = "0x6012103")]
    void OnRemoveRecodableItem();
}
