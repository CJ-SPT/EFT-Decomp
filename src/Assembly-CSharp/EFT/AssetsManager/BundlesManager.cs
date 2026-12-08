// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Build.Pipeline;
using UnityEngine.Networking;

namespace EFT.AssetsManager;

[Token(Token = "0x2004111")]
public class BundlesManager
{
    [Token(Token = "0x2004112")]
    private class AssetBundleReference
    {
        [Token(Token = "0x40152A8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public readonly AssetBundle AssetBundle;

        [Token(Token = "0x40152A9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public int Counter;

        [Token(Token = "0x6018CCE")]
        [Address(RVA = "0x19B0DB0", Offset = "0x19AF7B0", VA = "0x1819B0DB0")]
        public AssetBundleReference(AssetBundle assetBundle)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CCE token=0x6018CCE RVA=0x19B0DB0");
        }
    }

    [Token(Token = "0x2004113")]
    public class BundleBytesLoadOperation : Operation<byte[]>
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2004114")]
        [CompilerGenerated]
        private struct _003CCoroutine_003Ed__1 : IAsyncStateMachine
        {
            [Token(Token = "0x40152AA")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x40152AB")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncVoidMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x40152AC")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public string url;

            [Token(Token = "0x40152AD")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            public string bundleName;

            [Token(Token = "0x40152AE")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            public BundleBytesLoadOperation _003C_003E4__this;

            [Token(Token = "0x40152AF")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
            private UnityWebRequest _003Cuwr_003E5__2;

            [Token(Token = "0x40152B0")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
            private TaskAwaiter _003C_003Eu__1;

            [Token(Token = "0x6018CD2")]
            [Address(RVA = "0x19B1170", Offset = "0x19AFB70", VA = "0x1819B1170", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CD2 token=0x6018CD2 RVA=0x19B1170");
            }

            [Token(Token = "0x6018CD3")]
            [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CD3 token=0x6018CD3 RVA=0x9C8840");
            }
        }

        [Token(Token = "0x6018CCF")]
        [Address(RVA = "0x19B0E20", Offset = "0x19AF820", VA = "0x1819B0E20")]
        internal static BundleBytesLoadOperation Run(string url, string bundleName)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CCF token=0x6018CCF RVA=0x19B0E20");
        }

        [Token(Token = "0x6018CD0")]
        [Address(RVA = "0x19B0EC0", Offset = "0x19AF8C0", VA = "0x1819B0EC0")]
        [AsyncStateMachine(typeof(_003CCoroutine_003Ed__1))]
        private void Coroutine(string url, string bundleName)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CD0 token=0x6018CD0 RVA=0x19B0EC0");
        }

        [Token(Token = "0x6018CD1")]
        [Address(RVA = "0x19B1140", Offset = "0x19AFB40", VA = "0x1819B1140")]
        public BundleBytesLoadOperation()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CD1 token=0x6018CD1 RVA=0x19B1140");
        }
    }

    [Token(Token = "0x2004115")]
    private class BundleLoadOperation : Operation<AssetBundle>
    {
        [Serializable]
        [Token(Token = "0x2004116")]
        [CompilerGenerated]
        private sealed class _003C_003Ec
        {
            [Token(Token = "0x40152B2")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public static readonly _003C_003Ec _003C_003E9;

            [Token(Token = "0x40152B3")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public static Func<BundleLoadOperation, bool> _003C_003E9__6_0;

            [Token(Token = "0x40152B4")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public static Func<BundleLoadOperation, string> _003C_003E9__6_1;

            [Token(Token = "0x6018CDB")]
            [Address(RVA = "0x19B21F0", Offset = "0x19B0BF0", VA = "0x1819B21F0")]
            static _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CDB token=0x6018CDB RVA=0x19B21F0");
            }

            [Token(Token = "0x6018CDC")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CDC token=0x6018CDC RVA=0x6C2000");
            }

            [Token(Token = "0x6018CDD")]
            [Address(RVA = "0x19B2290", Offset = "0x19B0C90", VA = "0x1819B2290")]
            internal bool _003CWaitForDependencies_003Eb__6_0(BundleLoadOperation operation)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CDD token=0x6018CDD RVA=0x19B2290");
            }

            [Token(Token = "0x6018CDE")]
            [Address(RVA = "0xB00EF0", Offset = "0xAFF8F0", VA = "0x180B00EF0")]
            internal string _003CWaitForDependencies_003Eb__6_1(BundleLoadOperation operation)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CDE token=0x6018CDE RVA=0xB00EF0");
            }
        }

        [Token(Token = "0x2004117")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass5_0
        {
            [Token(Token = "0x40152B5")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public BundlesManager manager;

            [Token(Token = "0x6018CDF")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec__DisplayClass5_0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CDF token=0x6018CDF RVA=0x6C2000");
            }

            [Token(Token = "0x6018CE0")]
            [Address(RVA = "0x19B22D0", Offset = "0x19B0CD0", VA = "0x1819B22D0")]
            internal IOperation<AssetBundle> _003CCoroutine_003Eb__0(string dependency)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CE0 token=0x6018CE0 RVA=0x19B22D0");
            }
        }

        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2004118")]
        [CompilerGenerated]
        private struct _003CCoroutine_003Ed__5 : IAsyncStateMachine
        {
            [Token(Token = "0x40152B6")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x40152B7")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncVoidMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x40152B8")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public BundlesManager manager;

            [Token(Token = "0x40152B9")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            public string bundleName;

            [Token(Token = "0x40152BA")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            private _003C_003Ec__DisplayClass5_0 _003C_003E8__1;

            [Token(Token = "0x40152BB")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
            public BundleLoadOperation _003C_003E4__this;

            [Token(Token = "0x40152BC")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
            public bool logErrors;

            [Token(Token = "0x40152BD")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
            private IOperation<AssetBundle>[] _003CnestedOperations_003E5__2;

            [Token(Token = "0x40152BE")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
            private AssetBundle _003Cbundle_003E5__3;

            [Token(Token = "0x40152BF")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
            private string _003Cerror_003E5__4;

            [Token(Token = "0x40152C0")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
            private AssetBundleCreateRequest _003CloadingOperation_003E5__5;

            [Token(Token = "0x40152C1")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
            private TaskAwaiter _003C_003Eu__1;

            [Token(Token = "0x40152C2")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
            private UnityWebRequest _003Cuwr_003E5__6;

            [Token(Token = "0x6018CE1")]
            [Address(RVA = "0x19B2300", Offset = "0x19B0D00", VA = "0x1819B2300", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CE1 token=0x6018CE1 RVA=0x19B2300");
            }

            [Token(Token = "0x6018CE2")]
            [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CE2 token=0x6018CE2 RVA=0x9C8840");
            }
        }

        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2004119")]
        [CompilerGenerated]
        private struct _003CWaitForDependencies_003Ed__6 : IAsyncStateMachine
        {
            [Token(Token = "0x40152C3")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x40152C4")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x40152C5")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public IOperation<AssetBundle>[] dependencies;

            [Token(Token = "0x40152C6")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public string bundleName;

            [Token(Token = "0x40152C7")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            private float _003CstartTime_003E5__2;

            [Token(Token = "0x40152C8")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
            private float _003CnextWarningTime_003E5__3;

            [Token(Token = "0x40152C9")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            private IOperation<AssetBundle>[] _003C_003E7__wrap3;

            [Token(Token = "0x40152CA")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
            private int _003C_003E7__wrap4;

            [Token(Token = "0x40152CB")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
            private IOperation<AssetBundle> _003Cdependency_003E5__6;

            [Token(Token = "0x40152CC")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
            private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

            [Token(Token = "0x6018CE3")]
            [Address(RVA = "0x19B3750", Offset = "0x19B2150", VA = "0x1819B3750", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CE3 token=0x6018CE3 RVA=0x19B3750");
            }

            [Token(Token = "0x6018CE4")]
            [Address(RVA = "0x19B3FB0", Offset = "0x19B29B0", VA = "0x1819B3FB0", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CE4 token=0x6018CE4 RVA=0x19B3FB0");
            }
        }

        [Token(Token = "0x40152B1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        [CompilerGenerated]
        private string BundleName__BackingField;

        [Token(Token = "0x17003DC5")]
        public string BundleName
        {
            [Token(Token = "0x6018CD4")]
            [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06018CD4 nativeRVA=0x7397A0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.BundleName__BackingField;
            }
            [Token(Token = "0x6018CD5")]
            [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CD5 token=0x6018CD5 RVA=0x7397B0"); }
        }

        [Token(Token = "0x6018CD6")]
        [Address(RVA = "0x19B1880", Offset = "0x19B0280", VA = "0x1819B1880")]
        internal static BundleLoadOperation Run(BundlesManager manager, string bundleName, bool logErrors)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CD6 token=0x6018CD6 RVA=0x19B1880");
        }

        [Token(Token = "0x6018CD7")]
        [Address(RVA = "0x19B1AE0", Offset = "0x19B04E0", VA = "0x1819B1AE0")]
        [AsyncStateMachine(typeof(_003CCoroutine_003Ed__5))]
        private void Coroutine(BundlesManager manager, string bundleName, bool logErrors)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CD7 token=0x6018CD7 RVA=0x19B1AE0");
        }

        [Token(Token = "0x6018CD8")]
        [Address(RVA = "0x19B1D70", Offset = "0x19B0770", VA = "0x1819B1D70")]
        [AsyncStateMachine(typeof(_003CWaitForDependencies_003Ed__6))]
        private static Task WaitForDependencies(string bundleName, IOperation<AssetBundle>[] dependencies)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CD8 token=0x6018CD8 RVA=0x19B1D70");
        }

        [Token(Token = "0x6018CD9")]
        [Address(RVA = "0x19B1F90", Offset = "0x19B0990", VA = "0x1819B1F90")]
        private static bool TryGetLocalPath(string url, out string path)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CD9 token=0x6018CD9 RVA=0x19B1F90");
        }

        [Token(Token = "0x6018CDA")]
        [Address(RVA = "0x19B21C0", Offset = "0x19B0BC0", VA = "0x1819B21C0")]
        public BundleLoadOperation()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CDA token=0x6018CDA RVA=0x19B21C0");
        }
    }

    [Token(Token = "0x40152A1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly Dictionary<string, AssetBundleReference> _bundles;

    [Token(Token = "0x40152A2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly Dictionary<string, BundleLoadOperation> _loadBundleOperations;

    [Token(Token = "0x40152A3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly List<string> _excludedDependenciesMask;

    [Token(Token = "0x40152A4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private readonly string DownloadingUrl__BackingField;

    [Token(Token = "0x40152A5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private readonly string LoadingUrl__BackingField;

    [Token(Token = "0x40152A6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private readonly CompatibilityAssetBundleManifest Manifest__BackingField;

    [Token(Token = "0x40152A7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private string[] Variants__BackingField;

    [Token(Token = "0x17003DC1")]
    public string DownloadingUrl
    {
        [Token(Token = "0x6018CC3")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018CC3 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DownloadingUrl__BackingField;
        }
    }

    [Token(Token = "0x17003DC2")]
    public string LoadingUrl
    {
        [Token(Token = "0x6018CC4")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018CC4 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LoadingUrl__BackingField;
        }
    }

    [Token(Token = "0x17003DC3")]
    public CompatibilityAssetBundleManifest Manifest
    {
        [Token(Token = "0x6018CC5")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018CC5 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Manifest__BackingField;
        }
    }

    [Token(Token = "0x17003DC4")]
    public string[] Variants
    {
        [Token(Token = "0x6018CC6")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018CC6 nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Variants__BackingField;
        }
        [Token(Token = "0x6018CC7")]
        [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CC7 token=0x6018CC7 RVA=0x7397B0"); }
    }

    [Token(Token = "0x6018CC2")]
    [Address(RVA = "0x19B0200", Offset = "0x19AEC00", VA = "0x1819B0200")]
    internal BundlesManager(CompatibilityAssetBundleManifest manifest, string downloadingUrl, List<string> excludedDependenciesMask)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CC2 token=0x6018CC2 RVA=0x19B0200");
    }

    [Token(Token = "0x6018CC8")]
    [Address(RVA = "0x19B04E0", Offset = "0x19AEEE0", VA = "0x1819B04E0")]
    public IOperation<AssetBundle> LoadBundleAsync(string bundleName, bool logErrors = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CC8 token=0x6018CC8 RVA=0x19B04E0");
    }

    [Token(Token = "0x6018CC9")]
    [Address(RVA = "0x19B04F0", Offset = "0x19AEEF0", VA = "0x1819B04F0")]
    public void UnloadBundle(string bundleName, bool unloadAllLoadedObjects)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CC9 token=0x6018CC9 RVA=0x19B04F0");
    }

    [Token(Token = "0x6018CCA")]
    [Address(RVA = "0x19B0730", Offset = "0x19AF130", VA = "0x1819B0730")]
    public AssetBundle FindBundle(string bundleName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CCA token=0x6018CCA RVA=0x19B0730");
    }

    [Token(Token = "0x6018CCB")]
    [Address(RVA = "0x19B07C0", Offset = "0x19AF1C0", VA = "0x1819B07C0")]
    public IEnumerable<string> FindDependences(string bundleName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CCB token=0x6018CCB RVA=0x19B07C0");
    }

    [Token(Token = "0x6018CCC")]
    [Address(RVA = "0x19B0980", Offset = "0x19AF380", VA = "0x1819B0980")]
    private string RemapVariantName(string bundleName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CCC token=0x6018CCC RVA=0x19B0980");
    }

    [Token(Token = "0x6018CCD")]
    [Address(RVA = "0x19B0CF0", Offset = "0x19AF6F0", VA = "0x1819B0CF0")]
    [CompilerGenerated]
    private bool _003CFindDependences_003Eb__21_0(string dependency)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CCD token=0x6018CCD RVA=0x19B0CF0");
    }
}
