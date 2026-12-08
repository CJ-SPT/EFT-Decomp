// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using Diz.Resources;
using EFT.AssetsManager;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x20017EE")]
public static class AssetsEnvironment
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20017EF")]
    [CompilerGenerated]
    private struct _003CCreateEasyAssets_003Ed__4 : IAsyncStateMachine
    {
        [Token(Token = "0x4008FE7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4008FE8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IEasyAssets> _003C_003Et__builder;

        [Token(Token = "0x4008FE9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public GameObject gameObject;

        [Token(Token = "0x4008FEA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public IBundleLock bundleLock;

        [Token(Token = "0x4008FEB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public string platformName;

        [Token(Token = "0x4008FEC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public Func<string, bool> shouldExclude;

        [Token(Token = "0x4008FED")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public Func<string, Task> bundlesCheck;

        [Token(Token = "0x4008FEE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<EasyAssets> _003C_003Eu__1;

        [Token(Token = "0x60099B1")]
        [Address(RVA = "0x2535A20", Offset = "0x2534420", VA = "0x182535A20", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099B1 token=0x60099B1 RVA=0x2535A20");
        }

        [Token(Token = "0x60099B2")]
        [Address(RVA = "0x2535D80", Offset = "0x2534780", VA = "0x182535D80", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099B2 token=0x60099B2 RVA=0x2535D80");
        }
    }

    [Token(Token = "0x4008FE3")]
    public const string BUNDLE_EXTENSION = ".bundle";

    [Token(Token = "0x4008FE4")]
    public const string STREAMING_ASSETS_DIR_NAME = "StreamingAssets";

    [Token(Token = "0x4008FE5")]
    private const string ScenesFolder = "Assets/Scenes/";

    [Token(Token = "0x4008FE6")]
    private const string ModelsFolder = null;

    [Token(Token = "0x60099AA")]
    [Address(RVA = "0x2534F10", Offset = "0x2533910", VA = "0x182534F10")]
    [AsyncStateMachine(typeof(_003CCreateEasyAssets_003Ed__4))]
    public static Task<IEasyAssets> CreateEasyAssets(
        GameObject gameObject,
        Func<string, bool> shouldExclude,
        IBundleLock bundleLock,
        string platformName,
        Func<string, Task> bundlesCheck
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099AA token=0x60099AA RVA=0x2534F10");
    }

    [Token(Token = "0x60099AB")]
    [Address(RVA = "0x2535220", Offset = "0x2533C20", VA = "0x182535220")]
    public static Operation<IAssetsManager> CreateAssetsManager(bool updateBundles = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099AB token=0x60099AB RVA=0x2535220");
    }

    [Token(Token = "0x60099AC")]
    [Address(RVA = "0x2535630", Offset = "0x2534030", VA = "0x182535630")]
    public static string GetDownloadingUrl(string platformName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099AC token=0x60099AC RVA=0x2535630");
    }

    [Token(Token = "0x60099AD")]
    [Address(RVA = "0x25356C0", Offset = "0x25340C0", VA = "0x1825356C0")]
    private static string GetUpdateUrl(string platformName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099AD token=0x60099AD RVA=0x25356C0");
    }

    [Token(Token = "0x60099AE")]
    [Address(RVA = "0x25356D0", Offset = "0x25340D0", VA = "0x1825356D0")]
    public static string GetRelativePath()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099AE token=0x60099AE RVA=0x25356D0");
    }

    [Token(Token = "0x60099AF")]
    [Address(RVA = "0x2535870", Offset = "0x2534270", VA = "0x182535870")]
    public static string GetStreamingAssetsFileUrl(string relativePath)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099AF token=0x60099AF RVA=0x2535870");
    }

    [Token(Token = "0x60099B0")]
    [Address(RVA = "0x2535940", Offset = "0x2534340", VA = "0x182535940")]
    public static string GetPlatformName(this RuntimePlatform platform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099B0 token=0x60099B0 RVA=0x2535940");
    }
}
