// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Diz.DependencyManager;
using Diz.Resources;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001851")]
public static class EasyAssetsExtensions
{
    [Serializable]
    [Token(Token = "0x2001852")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400913E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400913F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<DependencyGraph<IEasyBundle>.Token, Task> _003C_003E9__14_0;

        [Token(Token = "0x6009B46")]
        [Address(RVA = "0x2548AA0", Offset = "0x25474A0", VA = "0x182548AA0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B46 token=0x6009B46 RVA=0x2548AA0");
        }

        [Token(Token = "0x6009B47")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B47 token=0x6009B47 RVA=0x6C2000");
        }

        [Token(Token = "0x6009B48")]
        [Address(RVA = "0x2548B40", Offset = "0x2547540", VA = "0x182548B40")]
        internal Task _003CLoadBundles_003Eb__14_0(DependencyGraph<IEasyBundle>.Token x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B48 token=0x6009B48 RVA=0x2548B40");
        }
    }

    [Serializable]
    [Token(Token = "0x2001853")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__4<T>
        where T : UnityEngine.Object
    {
        [Token(Token = "0x4009140")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec__4<T> _003C_003E9;

        [Token(Token = "0x4009141")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Func<UnityEngine.Object, bool> _003C_003E9__4_1;

        [Token(Token = "0x6009B49")]
        static _003C_003Ec__4()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B49 token=0x6009B49 RVA=unavailable");
        }

        [Token(Token = "0x6009B4A")]
        public _003C_003Ec__4()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B4A token=0x6009B4A RVA=unavailable");
        }

        [Token(Token = "0x6009B4B")]
        internal bool _003CGetAsset_003Eb__4_1(UnityEngine.Object a)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B4B token=0x6009B4B RVA=unavailable");
        }
    }

    [Token(Token = "0x2001854")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass4_0<T>
        where T : UnityEngine.Object
    {
        [Token(Token = "0x4009142")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public string assetName;

        [Token(Token = "0x6009B4C")]
        public _003C_003Ec__DisplayClass4_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B4C token=0x6009B4C RVA=unavailable");
        }

        [Token(Token = "0x6009B4D")]
        internal bool _003CGetAsset_003Eb__0(UnityEngine.Object x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B4D token=0x6009B4D RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001855")]
    [CompilerGenerated]
    private struct _003CWaitForAllBundles_003Ed__10 : IAsyncStateMachine
    {
        [Token(Token = "0x4009143")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4009144")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4009145")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public DependencyGraph<IEasyBundle>.Token[] bundles;

        [Token(Token = "0x4009146")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Action onFinished;

        [Token(Token = "0x4009147")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x4009148")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public IProgress<float> progress;

        [Token(Token = "0x4009149")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6009B4E")]
        [Address(RVA = "0x2548BB0", Offset = "0x25475B0", VA = "0x182548BB0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B4E token=0x6009B4E RVA=0x2548BB0");
        }

        [Token(Token = "0x6009B4F")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B4F token=0x6009B4F RVA=0x9C8840");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001856")]
    [CompilerGenerated]
    private struct _003CWaitForAllBundles_003Ed__11 : IAsyncStateMachine
    {
        [Token(Token = "0x400914A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400914B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400914C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public DependencyGraph<IEasyBundle>.Token bundles;

        [Token(Token = "0x400914D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Action onFinished;

        [Token(Token = "0x400914E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x400914F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public IProgress<float> progress;

        [Token(Token = "0x4009150")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6009B50")]
        [Address(RVA = "0x2548E00", Offset = "0x2547800", VA = "0x182548E00", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B50 token=0x6009B50 RVA=0x2548E00");
        }

        [Token(Token = "0x6009B51")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B51 token=0x6009B51 RVA=0x9C8840");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001857")]
    [CompilerGenerated]
    private struct _003CWaitForAllBundlesJob_003Ed__12 : IAsyncStateMachine
    {
        [Token(Token = "0x4009151")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4009152")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4009153")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public DependencyGraph<IEasyBundle>.Token[] bundles;

        [Token(Token = "0x4009154")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x4009155")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Action onFinished;

        [Token(Token = "0x4009156")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6009B52")]
        [Address(RVA = "0x2549050", Offset = "0x2547A50", VA = "0x182549050", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B52 token=0x6009B52 RVA=0x2549050");
        }

        [Token(Token = "0x6009B53")]
        [Address(RVA = "0x2549370", Offset = "0x2547D70", VA = "0x182549370", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B53 token=0x6009B53 RVA=0x2549370");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001858")]
    [CompilerGenerated]
    private struct _003CWaitForAllBundlesJob_003Ed__13 : IAsyncStateMachine
    {
        [Token(Token = "0x4009157")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4009158")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4009159")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public DependencyGraph<IEasyBundle>.Token bundles;

        [Token(Token = "0x400915A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x400915B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Action onFinished;

        [Token(Token = "0x400915C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6009B54")]
        [Address(RVA = "0x25493D0", Offset = "0x2547DD0", VA = "0x1825493D0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B54 token=0x6009B54 RVA=0x25493D0");
        }

        [Token(Token = "0x6009B55")]
        [Address(RVA = "0x2549750", Offset = "0x2548150", VA = "0x182549750", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B55 token=0x6009B55 RVA=0x2549750");
        }
    }

    [Token(Token = "0x6009B35")]
    public static T InstantiateAsset<T>(this IEasyAssets easyAssets, string key)
        where T : UnityEngine.Object
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B35 token=0x6009B35 RVA=unavailable");
    }

    [Token(Token = "0x6009B36")]
    public static T InstantiateAsset<T>(this IEasyAssets easyAssets, ResourceKey key, [Optional] Transform parent)
        where T : UnityEngine.Object
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B36 token=0x6009B36 RVA=unavailable");
    }

    [Token(Token = "0x6009B37")]
    [CanBeNull]
    public static T GetAsset<T>(this IEasyAssets easyAssets, ResourceKey key)
        where T : UnityEngine.Object
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B37 token=0x6009B37 RVA=unavailable");
    }

    [Token(Token = "0x6009B38")]
    [Address(RVA = "0x2547970", Offset = "0x2546370", VA = "0x182547970")]
    [CanBeNull]
    public static UnityEngine.Object GetDefaultAsset(this IEasyAssets easyAssets)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B38 token=0x6009B38 RVA=0x2547970");
    }

    [Token(Token = "0x6009B39")]
    [CanBeNull]
    public static T GetAsset<T>(this IEasyAssets easyAssets, string key, [Optional] string assetName)
        where T : UnityEngine.Object
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B39 token=0x6009B39 RVA=unavailable");
    }

    [Token(Token = "0x6009B3A")]
    public static bool TryGetAsset<T>(this IEasyAssets easyAssets, out T asset, string key, [Optional] string assetName)
        where T : UnityEngine.Object
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B3A token=0x6009B3A RVA=unavailable");
    }

    [Token(Token = "0x6009B3B")]
    [Address(RVA = "0x2547A40", Offset = "0x2546440", VA = "0x182547A40")]
    public static DependencyGraph<IEasyBundle>.Token Retain(
        this IEasyAssets easyAssets,
        string key,
        [CanBeNull] Func<string, bool> dependencyPredicate,
        IProgress<float> progress
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B3B token=0x6009B3B RVA=0x2547A40");
    }

    [Token(Token = "0x6009B3C")]
    [Address(RVA = "0x2547AD0", Offset = "0x25464D0", VA = "0x182547AD0")]
    public static DependencyGraph<IEasyBundle>.Token Retain(
        this IEasyAssets easyAssets,
        IEnumerable<string> keys,
        [Optional] IProgress<float> progress,
        [Optional] CancellationToken ct
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B3C token=0x6009B3C RVA=0x2547AD0");
    }

    [Token(Token = "0x6009B3D")]
    [Address(RVA = "0x2547B70", Offset = "0x2546570", VA = "0x182547B70")]
    public static DependencyGraph<IEasyBundle>.TokenContainer RetainSeparate(
        this IEasyAssets easyAssets,
        IEnumerable<string> keys,
        [Optional] IProgress<float> progress,
        [Optional] CancellationToken ct
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B3D token=0x6009B3D RVA=0x2547B70");
    }

    [Token(Token = "0x6009B3E")]
    [Address(RVA = "0x2547C10", Offset = "0x2546610", VA = "0x182547C10")]
    public static Task<DependencyGraph<IEasyBundle>.TokenContainer> RetainSeparateTask(
        this IEasyAssets easyAssets,
        IEnumerable<string> keys,
        [Optional] IProgress<float> progress,
        [Optional] CancellationToken ct
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B3E token=0x6009B3E RVA=0x2547C10");
    }

    [Token(Token = "0x6009B3F")]
    [Address(RVA = "0x2547CB0", Offset = "0x25466B0", VA = "0x182547CB0")]
    [AsyncStateMachine(typeof(_003CWaitForAllBundles_003Ed__10))]
    public static void WaitForAllBundles(
        DependencyGraph<IEasyBundle>.Token[] bundles,
        Action onFinished,
        [Optional] CancellationToken cancellationToken,
        [Optional] IProgress<float> progress
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B3F token=0x6009B3F RVA=0x2547CB0");
    }

    [Token(Token = "0x6009B40")]
    [Address(RVA = "0x2547F90", Offset = "0x2546990", VA = "0x182547F90")]
    [AsyncStateMachine(typeof(_003CWaitForAllBundles_003Ed__11))]
    public static void WaitForAllBundles(
        DependencyGraph<IEasyBundle>.Token bundles,
        Action onFinished,
        [Optional] CancellationToken cancellationToken,
        [Optional] IProgress<float> progress
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B40 token=0x6009B40 RVA=0x2547F90");
    }

    [Token(Token = "0x6009B41")]
    [Address(RVA = "0x2548270", Offset = "0x2546C70", VA = "0x182548270")]
    [AsyncStateMachine(typeof(_003CWaitForAllBundlesJob_003Ed__12))]
    private static Task WaitForAllBundlesJob(
        DependencyGraph<IEasyBundle>.Token[] bundles,
        Action onFinished,
        [Optional] CancellationToken cancellationToken,
        [Optional] IProgress<float> progress
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B41 token=0x6009B41 RVA=0x2548270");
    }

    [Token(Token = "0x6009B42")]
    [Address(RVA = "0x25484E0", Offset = "0x2546EE0", VA = "0x1825484E0")]
    [AsyncStateMachine(typeof(_003CWaitForAllBundlesJob_003Ed__13))]
    public static Task WaitForAllBundlesJob(
        DependencyGraph<IEasyBundle>.Token bundles,
        Action onFinished,
        [Optional] CancellationToken cancellationToken,
        [Optional] IProgress<float> progress
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B42 token=0x6009B42 RVA=0x25484E0");
    }

    [Token(Token = "0x6009B43")]
    [Address(RVA = "0x2548750", Offset = "0x2547150", VA = "0x182548750")]
    public static Task LoadBundles(DependencyGraph<IEasyBundle>.Token[] bundles)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B43 token=0x6009B43 RVA=0x2548750");
    }

    [Token(Token = "0x6009B44")]
    [Address(RVA = "0x2548970", Offset = "0x2547370", VA = "0x182548970")]
    public static Task LoadBundles(DependencyGraph<IEasyBundle>.Token bundles)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B44 token=0x6009B44 RVA=0x2548970");
    }

    [Token(Token = "0x6009B45")]
    [Address(RVA = "0x25489E0", Offset = "0x25473E0", VA = "0x1825489E0")]
    public static bool IsAssetLoaded(this IEasyAssets easyAssets, string key)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009B45 token=0x6009B45 RVA=0x25489E0");
    }
}
