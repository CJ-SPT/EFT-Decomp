// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Diz.Binding;
using Diz.DependencyManager;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Build.Pipeline;

namespace Diz.Resources;

[Token(Token = "0x200000D")]
internal sealed class EasyBundle : IEasyBundle, ILoadable
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200000E")]
    [CompilerGenerated]
    private struct _003CLoadingCoroutine_003Ed__34 : IAsyncStateMachine
    {
        [Token(Token = "0x4000034")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4000035")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4000036")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EasyBundle _003C_003E4__this;

        [Token(Token = "0x4000037")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private bool _003ClockAcquired_003E5__2;

        [Token(Token = "0x4000038")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x29")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x4000039")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private AssetBundleCreateRequest _003CloadingOperation_003E5__3;

        [Token(Token = "0x400003A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x600002E")]
        [Address(RVA = "0x2814070", Offset = "0x2812A70", VA = "0x182814070", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002E token=0x600002E RVA=0x2814070");
        }

        [Token(Token = "0x600002F")]
        [Address(RVA = "0x2815520", Offset = "0x2813F20", VA = "0x182815520", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002F token=0x600002F RVA=0x2815520");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200000F")]
    [CompilerGenerated]
    private struct _003CWaitForCompletion_003Ed__35 : IAsyncStateMachine
    {
        [Token(Token = "0x400003B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400003C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400003D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public AsyncOperation operation;

        [Token(Token = "0x400003E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x400003F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private object _003C_003Eu__2;

        [Token(Token = "0x6000030")]
        [Address(RVA = "0x2815580", Offset = "0x2813F80", VA = "0x182815580", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000030 token=0x6000030 RVA=0x2815580");
        }

        [Token(Token = "0x6000031")]
        [Address(RVA = "0x28159B0", Offset = "0x28143B0", VA = "0x1828159B0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000031 token=0x6000031 RVA=0x28159B0");
        }
    }

    [Token(Token = "0x4000026")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly string _keyWithoutExtension;

    [Token(Token = "0x4000027")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly IBundleLock _bundleLock;

    [Token(Token = "0x4000028")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly string _path;

    [Token(Token = "0x4000029")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private IEnumerable<string> DependencyKeys__BackingField;

    [Token(Token = "0x400002A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private string Key__BackingField;

    [Token(Token = "0x400002B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private AssetBundle _bundle;

    [Token(Token = "0x400002C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private AssetBundleRequest _loadingAssetOperation;

    [Token(Token = "0x400002D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private UnityEngine.Object[] Assets__BackingField;

    [Token(Token = "0x400002E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private UnityEngine.Object SameNameAsset__BackingField;

    [Token(Token = "0x400002F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private float Progress__BackingField;

    [Token(Token = "0x4000030")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private BindableState<ELoadState> LoadState__BackingField;

    [Token(Token = "0x4000031")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private Task _loadingJob;

    [Token(Token = "0x4000032")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private bool _shouldBeLoaded;

    [Token(Token = "0x4000033")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private Func<string, Task> _bundleCheck;

    [Token(Token = "0x17000008")]
    public IEnumerable<string> DependencyKeys
    {
        [Token(Token = "0x600001D")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "11")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001D token=0x600001D RVA=0x7246A0"); }
        [Token(Token = "0x600001E")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001E token=0x600001E RVA=0x7246B0"); }
    }

    [Token(Token = "0x17000009")]
    public string Key
    {
        [Token(Token = "0x600001F")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "10")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001F token=0x600001F RVA=0x78C440"); }
        [Token(Token = "0x6000020")]
        [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000020 token=0x6000020 RVA=0x7D5EE0"); }
    }

    [Token(Token = "0x1700000A")]
    public UnityEngine.Object[] Assets
    {
        [Token(Token = "0x6000021")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780", Slot = "4")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000021 token=0x6000021 RVA=0x718780"); }
        [Token(Token = "0x6000022")]
        [Address(RVA = "0x718790", Offset = "0x717190", VA = "0x180718790")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000022 token=0x6000022 RVA=0x718790"); }
    }

    [Token(Token = "0x1700000B")]
    public UnityEngine.Object SameNameAsset
    {
        [Token(Token = "0x6000023")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0", Slot = "5")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000023 token=0x6000023 RVA=0x7226E0"); }
        [Token(Token = "0x6000024")]
        [Address(RVA = "0x7226F0", Offset = "0x7210F0", VA = "0x1807226F0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000024 token=0x6000024 RVA=0x7226F0"); }
    }

    [Token(Token = "0x1700000C")]
    public float Progress
    {
        [Token(Token = "0x6000025")]
        [Address(RVA = "0x927B40", Offset = "0x926540", VA = "0x180927B40", Slot = "9")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000025 token=0x6000025 RVA=0x927B40"); }
        [Token(Token = "0x6000026")]
        [Address(RVA = "0xE83490", Offset = "0xE81E90", VA = "0x180E83490")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000026 token=0x6000026 RVA=0xE83490"); }
    }

    [Token(Token = "0x1700000D")]
    public BindableState<ELoadState> LoadState
    {
        [Token(Token = "0x6000027")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0", Slot = "6")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000027 token=0x6000027 RVA=0x7227C0"); }
        [Token(Token = "0x6000028")]
        [Address(RVA = "0x7227D0", Offset = "0x7211D0", VA = "0x1807227D0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000028 token=0x6000028 RVA=0x7227D0"); }
    }

    [Token(Token = "0x6000029")]
    [Address(RVA = "0x2813380", Offset = "0x2811D80", VA = "0x182813380")]
    public EasyBundle(
        string key,
        string rootPath,
        CompatibilityAssetBundleManifest manifest,
        IBundleLock bundleLock,
        Func<string, Task> bundleCheck
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000029 token=0x6000029 RVA=0x2813380");
    }

    [Token(Token = "0x600002A")]
    [Address(RVA = "0x2813700", Offset = "0x2812100", VA = "0x182813700", Slot = "7")]
    public void Load()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002A token=0x600002A RVA=0x2813700");
    }

    [Token(Token = "0x600002B")]
    [Address(RVA = "0x2813A50", Offset = "0x2812450", VA = "0x182813A50")]
    [AsyncStateMachine(typeof(_003CLoadingCoroutine_003Ed__34))]
    private Task LoadingCoroutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002B token=0x600002B RVA=0x2813A50");
    }

    [Token(Token = "0x600002C")]
    [Address(RVA = "0x2813C00", Offset = "0x2812600", VA = "0x182813C00")]
    [AsyncStateMachine(typeof(_003CWaitForCompletion_003Ed__35))]
    private static Task WaitForCompletion(AsyncOperation operation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002C token=0x600002C RVA=0x2813C00");
    }

    [Token(Token = "0x600002D")]
    [Address(RVA = "0x2813DB0", Offset = "0x28127B0", VA = "0x182813DB0", Slot = "8")]
    public void Unload()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002D token=0x600002D RVA=0x2813DB0");
    }
}
