// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using System.Threading;
using Comfort.Common;
using EFT.AssetsManager;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace EFT;

[Token(Token = "0x20017F0")]
public static class AssetsManagerExtension
{
    [Token(Token = "0x60099B3")]
    public static T Instantiate<T>(this IAssetsManager assetsManager, string assetName)
        where T : UnityEngine.Object
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099B3 token=0x60099B3 RVA=unavailable");
    }

    [Token(Token = "0x60099B4")]
    public static T Instantiate<T>(this IAssetsManager assetsManager, string assetName, Vector3 position, Quaternion rotation)
        where T : UnityEngine.Object
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099B4 token=0x60099B4 RVA=unavailable");
    }

    [Token(Token = "0x60099B5")]
    public static T Instantiate<T>(this IAssetsManager assetsManager, ResourceKey resourceKey)
        where T : UnityEngine.Object
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099B5 token=0x60099B5 RVA=unavailable");
    }

    [Token(Token = "0x60099B6")]
    public static T Instantiate<T>(this IAssetsManager assetsManager, ResourceKey resourceKey, Vector3 position, Quaternion rotation)
        where T : UnityEngine.Object
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099B6 token=0x60099B6 RVA=unavailable");
    }

    [Token(Token = "0x60099B7")]
    [Address(RVA = "0x2535DF0", Offset = "0x25347F0", VA = "0x182535DF0")]
    public static LoadScenesFromPresetOperation LoadScenesFromPreset(
        this IAssetsManager assetsManager,
        ScenePresetLoadConfig preset,
        bool loadFirstAsSingle,
        bool loadInParallelMode,
        bool allowSceneActivation,
        [Optional] CancellationToken cancellationToken,
        [Optional] IProgress<float> progress
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099B7 token=0x60099B7 RVA=0x2535DF0");
    }

    [Token(Token = "0x60099B8")]
    [Address(RVA = "0x2535E40", Offset = "0x2534840", VA = "0x182535E40")]
    public static LoadScenesFromPresetOperation LoadScenesFromPreset(
        this IAssetsManager assetsManager,
        ScenesPreset preset,
        bool loadFirstAsSingle,
        bool loadInParallelMode,
        bool allowSceneActivation,
        [Optional] CancellationToken cancellationToken
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099B8 token=0x60099B8 RVA=0x2535E40");
    }

    [Token(Token = "0x60099B9")]
    [Address(RVA = "0x2535E80", Offset = "0x2534880", VA = "0x182535E80")]
    public static LoadSceneOperation LoadScene(
        this IAssetsManager manager,
        ResourceKey resourceKey,
        [Optional] [MetadataOffset(Offset = "0x10A5B7")] LoadSceneMode loadSceneMode,
        [Optional] [DefaultParameterValue(true)] bool allowSceneActivation,
        [Optional] Action<float> progressCallback
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099B9 token=0x60099B9 RVA=0x2535E80");
    }

    [Token(Token = "0x60099BA")]
    [Address(RVA = "0x2535FA0", Offset = "0x25349A0", VA = "0x182535FA0")]
    public static IOperation LoadSceneByReference(
        this IAssetsManager manager,
        string reference,
        [Optional] [MetadataOffset(Offset = "0x10A5B9")] LoadSceneMode loadSceneMode,
        [Optional] [DefaultParameterValue(true)] bool allowSceneActivation,
        [Optional] Action<float> progressCallback
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099BA token=0x60099BA RVA=0x2535FA0");
    }

    [Token(Token = "0x60099BB")]
    [Address(RVA = "0x25362B0", Offset = "0x2534CB0", VA = "0x1825362B0")]
    private static ResourceKey ReferenceToResourceKey(string reference)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099BB token=0x60099BB RVA=0x25362B0");
    }
}
