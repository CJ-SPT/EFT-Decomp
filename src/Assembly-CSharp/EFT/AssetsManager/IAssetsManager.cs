// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using Comfort.Common;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace EFT.AssetsManager;

[Token(Token = "0x200411A")]
public interface IAssetsManager
{
    [Token(Token = "0x17003DC6")]
    string[] Variants
    {
        [Token(Token = "0x6018CE8")]
        get;
        [Token(Token = "0x6018CE9")]
        set;
    }

    [Token(Token = "0x6018CE5")]
    string GetAssetName(ResourceKey resourceKey);

    [Token(Token = "0x6018CE6")]
    UnityEngine.Object GetAsset(string assetName);

    [Token(Token = "0x6018CE7")]
    T GetAsset<T>(string assetName)
        where T : UnityEngine.Object;

    [Token(Token = "0x6018CEA")]
    IOperation<object> LoadAssetAsync(string bundleName, string assetName);

    [Token(Token = "0x6018CEB")]
    IOperation<object> LoadAssetAsync(ResourceKey resourceKey);

    [Token(Token = "0x6018CEC")]
    IOperation<object> LoadMainAssetAsync(string bundleName);

    [Token(Token = "0x6018CED")]
    IOperation LoadAssetsAsync(string bundleName);

    [Token(Token = "0x6018CEE")]
    IOperation LoadBundlesAsync(string[] resourceKeys);

    [Token(Token = "0x6018CEF")]
    LoadSceneOperation LoadScene(
        string bundleName,
        string sceneName,
        [Optional] [MetadataOffset(Offset = "0x11327F")] LoadSceneMode loadSceneMode,
        [Optional] [DefaultParameterValue(true)] bool allowSceneActivation,
        [Optional] Action<float> progressCallback
    );

    [Token(Token = "0x6018CF0")]
    void UnloadBundle(string prefubId, bool unloadAllLoadedObjects);

    [Token(Token = "0x6018CF1")]
    void UnloadBundleWithDependences(string assetName, bool unloadAllLoadedObjects);

    [Token(Token = "0x6018CF2")]
    AsyncOperation UnloadUnusedResources();
}
