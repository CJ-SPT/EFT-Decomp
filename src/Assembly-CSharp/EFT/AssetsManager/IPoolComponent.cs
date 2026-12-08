// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.AssetsManager;

[Token(Token = "0x2004136")]
public interface IPoolComponent
{
    [Token(Token = "0x17003DE8")]
    bool enabled
    {
        [Token(Token = "0x6018D9B")]
        get;
        [Token(Token = "0x6018D9C")]
        set;
    }

    [Token(Token = "0x6018D96")]
    void OnCreatePoolRoleModel(AssetPoolObject assetPoolObject);

    [Token(Token = "0x6018D97")]
    void OnCreatePoolObject(AssetPoolObject assetPoolObject);

    [Token(Token = "0x6018D98")]
    void OnGetFromPool(AssetPoolObject assetPoolObject);

    [Token(Token = "0x6018D99")]
    void OnReturnToPool(AssetPoolObject assetPoolObject);

    [Token(Token = "0x6018D9A")]
    void InheritRoleModelData(IPoolComponent roleModel);
}
