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
using UnityEngine.SceneManagement;

namespace EFT.AssetsManager;

[Token(Token = "0x20040F7")]
public sealed class AssetsManager : IAssetsManager
{
    [Token(Token = "0x20040F8")]
    public sealed class AssetsManagerLogger : AbstractLogger
    {
        [Token(Token = "0x6018C6A")]
        [Address(RVA = "0x19A6BB0", Offset = "0x19A55B0", VA = "0x1819A6BB0")]
        public AssetsManagerLogger()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C6A token=0x6018C6A RVA=0x19A6BB0");
        }

        [Token(Token = "0x6018C6B")]
        [Address(RVA = "0x19A6C30", Offset = "0x19A5630", VA = "0x1819A6C30")]
        public void BundleNotFound(ResourceKey resourceKey)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C6B token=0x6018C6B RVA=0x19A6C30");
        }

        [Token(Token = "0x6018C6C")]
        [Address(RVA = "0x19A6D10", Offset = "0x19A5710", VA = "0x1819A6D10")]
        public void CantGetAsset(string assetName)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C6C token=0x6018C6C RVA=0x19A6D10");
        }

        [Token(Token = "0x6018C6D")]
        [Address(RVA = "0x19A6DF0", Offset = "0x19A57F0", VA = "0x1819A6DF0")]
        public void CantGetAssetOfType(string assetName, Type type)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C6D token=0x6018C6D RVA=0x19A6DF0");
        }

        [Token(Token = "0x6018C6E")]
        [Address(RVA = "0x19A6F20", Offset = "0x19A5920", VA = "0x1819A6F20")]
        public void UnloadingUnusedResources()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C6E token=0x6018C6E RVA=0x19A6F20");
        }

        [Token(Token = "0x6018C6F")]
        [Address(RVA = "0x19A6FD0", Offset = "0x19A59D0", VA = "0x1819A6FD0")]
        public void StartLoadBundlesListOperation(string[] bundleNames)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C6F token=0x6018C6F RVA=0x19A6FD0");
        }

        [Token(Token = "0x6018C70")]
        [Address(RVA = "0x19A70D0", Offset = "0x19A5AD0", VA = "0x1819A70D0")]
        public void FinishLoadBundlesListOperation(string[] bundleNames)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C70 token=0x6018C70 RVA=0x19A70D0");
        }

        [Token(Token = "0x6018C71")]
        [Address(RVA = "0x19A71D0", Offset = "0x19A5BD0", VA = "0x1819A71D0")]
        public void LoadAllAssetOperationStarted(AssetBundle bundle)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C71 token=0x6018C71 RVA=0x19A71D0");
        }

        [Token(Token = "0x6018C72")]
        [Address(RVA = "0x19A72C0", Offset = "0x19A5CC0", VA = "0x1819A72C0")]
        public void LoadAllAssetOperationFinished(AssetBundle bundle)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C72 token=0x6018C72 RVA=0x19A72C0");
        }

        [Token(Token = "0x6018C73")]
        [Address(RVA = "0x19A73B0", Offset = "0x19A5DB0", VA = "0x1819A73B0")]
        public void CantLoadAssetFromBundle(string bundleName)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C73 token=0x6018C73 RVA=0x19A73B0");
        }

        [Token(Token = "0x6018C74")]
        [Address(RVA = "0x19A7490", Offset = "0x19A5E90", VA = "0x1819A7490")]
        public void AssetLoadFromBundleFinished(string name, string bundleName)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C74 token=0x6018C74 RVA=0x19A7490");
        }

        [Token(Token = "0x6018C75")]
        [Address(RVA = "0x19A75B0", Offset = "0x19A5FB0", VA = "0x1819A75B0")]
        internal void CantLoadAssetFromBundle(string assetName, string bundleName)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C75 token=0x6018C75 RVA=0x19A75B0");
        }

        [Token(Token = "0x6018C76")]
        [Address(RVA = "0x19A76E0", Offset = "0x19A60E0", VA = "0x1819A76E0")]
        public void AssetLoadedFromBundle(string assetName, string bundleName)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C76 token=0x6018C76 RVA=0x19A76E0");
        }
    }

    [Token(Token = "0x20040F9")]
    private class LoadListBundleOperation : Operation<object>
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x20040FA")]
        [CompilerGenerated]
        private struct _003CCoroutine_003Ed__1 : IAsyncStateMachine
        {
            [Token(Token = "0x401523B")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x401523C")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncVoidMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x401523D")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public AssetsManager manager;

            [Token(Token = "0x401523E")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            public string[] bundleNames;

            [Token(Token = "0x401523F")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            public LoadListBundleOperation _003C_003E4__this;

            [Token(Token = "0x4015240")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
            private List<object> _003CresultList_003E5__2;

            [Token(Token = "0x4015241")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
            private List<LoadOperation> _003CoperationList_003E5__3;

            [Token(Token = "0x4015242")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
            private List<LoadOperation>.Enumerator _003C_003E7__wrap3;

            [Token(Token = "0x4015243")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
            private TasksExtensions.OperationAwaiter<object> _003C_003Eu__1;

            [Token(Token = "0x6018C7A")]
            [Address(RVA = "0x19A7B60", Offset = "0x19A6560", VA = "0x1819A7B60", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C7A token=0x6018C7A RVA=0x19A7B60");
            }

            [Token(Token = "0x6018C7B")]
            [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C7B token=0x6018C7B RVA=0x9C8840");
            }
        }

        [Token(Token = "0x6018C77")]
        [Address(RVA = "0x19A7800", Offset = "0x19A6200", VA = "0x1819A7800")]
        internal static LoadListBundleOperation Run(AssetsManager manager, string[] bundleNames, string keyFormat)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C77 token=0x6018C77 RVA=0x19A7800");
        }

        [Token(Token = "0x6018C78")]
        [Address(RVA = "0x19A78A0", Offset = "0x19A62A0", VA = "0x1819A78A0")]
        [AsyncStateMachine(typeof(_003CCoroutine_003Ed__1))]
        private void Coroutine(AssetsManager manager, string[] bundleNames)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C78 token=0x6018C78 RVA=0x19A78A0");
        }

        [Token(Token = "0x6018C79")]
        [Address(RVA = "0x19A7B30", Offset = "0x19A6530", VA = "0x1819A7B30")]
        public LoadListBundleOperation()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C79 token=0x6018C79 RVA=0x19A7B30");
        }
    }

    [Token(Token = "0x20040FB")]
    private abstract class LoadOperation : Operation<object>
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x20040FC")]
        [CompilerGenerated]
        private struct _003CLoadBundleCoroutine_003Ed__14 : IAsyncStateMachine
        {
            [Token(Token = "0x4015247")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x4015248")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncVoidMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x4015249")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public IOperation<AssetBundle> loadBundleOperation;

            [Token(Token = "0x401524A")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            public LoadOperation _003C_003E4__this;

            [Token(Token = "0x401524B")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            public AssetsManager manager;

            [Token(Token = "0x401524C")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
            public bool loadAssetAsync;

            [Token(Token = "0x401524D")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
            private TasksExtensions.OperationAwaiter<AssetBundle> _003C_003Eu__1;

            [Token(Token = "0x6018C8A")]
            [Address(RVA = "0x19A9230", Offset = "0x19A7C30", VA = "0x1819A9230", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C8A token=0x6018C8A RVA=0x19A9230");
            }

            [Token(Token = "0x6018C8B")]
            [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C8B token=0x6018C8B RVA=0x9C8840");
            }
        }

        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x20040FD")]
        [CompilerGenerated]
        private struct _003CRunLoadContentCoroutine_003Ed__16 : IAsyncStateMachine
        {
            [Token(Token = "0x401524E")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x401524F")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncVoidMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x4015250")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public LoadOperation _003C_003E4__this;

            [Token(Token = "0x4015251")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            public AssetsManager manager;

            [Token(Token = "0x4015252")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            public AssetBundle bundle;

            [Token(Token = "0x4015253")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
            private TaskAwaiter _003C_003Eu__1;

            [Token(Token = "0x6018C8C")]
            [Address(RVA = "0x19A9430", Offset = "0x19A7E30", VA = "0x1819A9430", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C8C token=0x6018C8C RVA=0x19A9430");
            }

            [Token(Token = "0x6018C8D")]
            [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C8D token=0x6018C8D RVA=0x9C8840");
            }
        }

        [Token(Token = "0x4015244")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        [CompilerGenerated]
        private string BundleName__BackingField;

        [Token(Token = "0x4015245")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        [CompilerGenerated]
        private string AssetName__BackingField;

        [Token(Token = "0x4015246")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        [CompilerGenerated]
        private string Key__BackingField;

        [Token(Token = "0x17003DBE")]
        public string BundleName
        {
            [Token(Token = "0x6018C7D")]
            [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06018C7D nativeRVA=0x7397A0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.BundleName__BackingField;
            }
            [Token(Token = "0x6018C7E")]
            [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C7E token=0x6018C7E RVA=0x7397B0"); }
        }

        [Token(Token = "0x17003DBF")]
        public string AssetName
        {
            [Token(Token = "0x6018C7F")]
            [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06018C7F nativeRVA=0x718780.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.AssetName__BackingField;
            }
            [Token(Token = "0x6018C80")]
            [Address(RVA = "0x718790", Offset = "0x717190", VA = "0x180718790")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C80 token=0x6018C80 RVA=0x718790"); }
        }

        [Token(Token = "0x17003DC0")]
        public string Key
        {
            [Token(Token = "0x6018C81")]
            [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06018C81 nativeRVA=0x7226E0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Key__BackingField;
            }
            [Token(Token = "0x6018C82")]
            [Address(RVA = "0x7226F0", Offset = "0x7210F0", VA = "0x1807226F0")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C82 token=0x6018C82 RVA=0x7226F0"); }
        }

        [Token(Token = "0x6018C7C")]
        internal static LoadOperation Run<TOperation>(
            AssetsManager manager,
            string bundleName,
            string keyFormat,
            string assetName,
            bool loadAssetAsync
        )
            where TOperation : LoadOperation, new()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C7C token=0x6018C7C RVA=unavailable");
        }

        [Token(Token = "0x6018C83")]
        [Address(RVA = "0x19A87A0", Offset = "0x19A71A0", VA = "0x1819A87A0")]
        private void Run(AssetsManager manager, bool loadAssetAsync)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C83 token=0x6018C83 RVA=0x19A87A0");
        }

        [Token(Token = "0x6018C84")]
        [Address(RVA = "0x19A8B30", Offset = "0x19A7530", VA = "0x1819A8B30")]
        [AsyncStateMachine(typeof(_003CLoadBundleCoroutine_003Ed__14))]
        private void LoadBundleCoroutine(AssetsManager manager, IOperation<AssetBundle> loadBundleOperation, bool loadAssetAsync)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C84 token=0x6018C84 RVA=0x19A8B30");
        }

        [Token(Token = "0x6018C85")]
        [Address(RVA = "0x19A8DD0", Offset = "0x19A77D0", VA = "0x1819A8DD0")]
        private void TryLoadAsset(AssetsManager manager, IOperation<AssetBundle> loadBundleOperation, bool loadAssetAsync)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C85 token=0x6018C85 RVA=0x19A8DD0");
        }

        [Token(Token = "0x6018C86")]
        [Address(RVA = "0x19A8F70", Offset = "0x19A7970", VA = "0x1819A8F70")]
        [AsyncStateMachine(typeof(_003CRunLoadContentCoroutine_003Ed__16))]
        private void RunLoadContentCoroutine(AssetsManager manager, AssetBundle bundle)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C86 token=0x6018C86 RVA=0x19A8F70");
        }

        [Token(Token = "0x6018C87")]
        protected abstract void LoadContent(AssetsManager manager, AssetBundle bundle);

        [Token(Token = "0x6018C88")]
        protected abstract Task LoadContentCoroutine(AssetsManager manager, AssetBundle bundle);

        [Token(Token = "0x6018C89")]
        [Address(RVA = "0x19A9200", Offset = "0x19A7C00", VA = "0x1819A9200")]
        protected LoadOperation()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C89 token=0x6018C89 RVA=0x19A9200");
        }
    }

    [Token(Token = "0x20040FE")]
    private sealed class LoadAssetOperation : LoadOperation
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x20040FF")]
        [CompilerGenerated]
        private struct _003CLoadContentCoroutine_003Ed__0 : IAsyncStateMachine
        {
            [Token(Token = "0x4015254")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x4015255")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x4015256")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public AssetBundle bundle;

            [Token(Token = "0x4015257")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public LoadAssetOperation _003C_003E4__this;

            [Token(Token = "0x4015258")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            public AssetsManager manager;

            [Token(Token = "0x4015259")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            private string _003Cname_003E5__2;

            [Token(Token = "0x401525A")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
            private AssetBundleRequest _003Crequest_003E5__3;

            [Token(Token = "0x401525B")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
            private TaskAwaiter _003C_003Eu__1;

            [Token(Token = "0x6018C92")]
            [Address(RVA = "0x19AA090", Offset = "0x19A8A90", VA = "0x1819AA090", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C92 token=0x6018C92 RVA=0x19AA090");
            }

            [Token(Token = "0x6018C93")]
            [Address(RVA = "0x19AA600", Offset = "0x19A9000", VA = "0x1819AA600", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C93 token=0x6018C93 RVA=0x19AA600");
            }
        }

        [Token(Token = "0x6018C8E")]
        [Address(RVA = "0x19A97D0", Offset = "0x19A81D0", VA = "0x1819A97D0", Slot = "25")]
        [AsyncStateMachine(typeof(_003CLoadContentCoroutine_003Ed__0))]
        protected override Task LoadContentCoroutine(AssetsManager manager, AssetBundle bundle)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C8E token=0x6018C8E RVA=0x19A97D0");
        }

        [Token(Token = "0x6018C8F")]
        [Address(RVA = "0x19A9A50", Offset = "0x19A8450", VA = "0x1819A9A50", Slot = "24")]
        protected override void LoadContent(AssetsManager manager, AssetBundle bundle)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C8F token=0x6018C8F RVA=0x19A9A50");
        }

        [Token(Token = "0x6018C90")]
        [Address(RVA = "0x19A9C50", Offset = "0x19A8650", VA = "0x1819A9C50")]
        private void LoadContent(AssetsManager manager, string bundleName, UnityEngine.Object asset)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C90 token=0x6018C90 RVA=0x19A9C50");
        }

        [Token(Token = "0x6018C91")]
        [Address(RVA = "0x19A9200", Offset = "0x19A7C00", VA = "0x1819A9200")]
        public LoadAssetOperation()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C91 token=0x6018C91 RVA=0x19A9200");
        }
    }

    [Token(Token = "0x2004100")]
    private sealed class LoadMainAssetOperation : LoadOperation
    {
        [Token(Token = "0x6018C94")]
        [Address(RVA = "0x19AA660", Offset = "0x19A9060", VA = "0x1819AA660", Slot = "25")]
        protected override Task LoadContentCoroutine(AssetsManager manager, AssetBundle bundle)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C94 token=0x6018C94 RVA=0x19AA660");
        }

        [Token(Token = "0x6018C95")]
        [Address(RVA = "0x19AA730", Offset = "0x19A9130", VA = "0x1819AA730", Slot = "24")]
        protected override void LoadContent(AssetsManager manager, AssetBundle bundle)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C95 token=0x6018C95 RVA=0x19AA730");
        }

        [Token(Token = "0x6018C96")]
        [Address(RVA = "0x19AA860", Offset = "0x19A9260", VA = "0x1819AA860")]
        private void LoadContent(AssetsManager manager, string bundleName, UnityEngine.Object asset)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C96 token=0x6018C96 RVA=0x19AA860");
        }

        [Token(Token = "0x6018C97")]
        [Address(RVA = "0x19A9200", Offset = "0x19A7C00", VA = "0x1819A9200")]
        public LoadMainAssetOperation()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C97 token=0x6018C97 RVA=0x19A9200");
        }
    }

    [Token(Token = "0x2004101")]
    private sealed class LoadAllAssetOperation : LoadOperation
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2004102")]
        [CompilerGenerated]
        private struct _003CLoadContentCoroutine_003Ed__0 : IAsyncStateMachine
        {
            [Token(Token = "0x401525C")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x401525D")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x401525E")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public AssetsManager manager;

            [Token(Token = "0x401525F")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public AssetBundle bundle;

            [Token(Token = "0x4015260")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            public LoadAllAssetOperation _003C_003E4__this;

            [Token(Token = "0x4015261")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            private AssetBundleRequest _003Crequest_003E5__2;

            [Token(Token = "0x4015262")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
            private TaskAwaiter _003C_003Eu__1;

            [Token(Token = "0x6018C9C")]
            [Address(RVA = "0x19AB2F0", Offset = "0x19A9CF0", VA = "0x1819AB2F0", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C9C token=0x6018C9C RVA=0x19AB2F0");
            }

            [Token(Token = "0x6018C9D")]
            [Address(RVA = "0x19AB880", Offset = "0x19AA280", VA = "0x1819AB880", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C9D token=0x6018C9D RVA=0x19AB880");
            }
        }

        [Token(Token = "0x6018C98")]
        [Address(RVA = "0x19AAAD0", Offset = "0x19A94D0", VA = "0x1819AAAD0", Slot = "25")]
        [AsyncStateMachine(typeof(_003CLoadContentCoroutine_003Ed__0))]
        protected override Task LoadContentCoroutine(AssetsManager manager, AssetBundle bundle)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C98 token=0x6018C98 RVA=0x19AAAD0");
        }

        [Token(Token = "0x6018C99")]
        [Address(RVA = "0x19AAD50", Offset = "0x19A9750", VA = "0x1819AAD50", Slot = "24")]
        protected override void LoadContent(AssetsManager manager, AssetBundle bundle)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C99 token=0x6018C99 RVA=0x19AAD50");
        }

        [Token(Token = "0x6018C9A")]
        [Address(RVA = "0x19AAEC0", Offset = "0x19A98C0", VA = "0x1819AAEC0")]
        private void LoadContent(AssetsManager manager, AssetBundle bundle, UnityEngine.Object[] assets)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C9A token=0x6018C9A RVA=0x19AAEC0");
        }

        [Token(Token = "0x6018C9B")]
        [Address(RVA = "0x19A9200", Offset = "0x19A7C00", VA = "0x1819A9200")]
        public LoadAllAssetOperation()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C9B token=0x6018C9B RVA=0x19A9200");
        }
    }

    [Token(Token = "0x2004103")]
    private sealed class LoadSceneOperation : EFT.AssetsManager.LoadSceneOperation
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2004104")]
        [CompilerGenerated]
        private struct _003CCoroutine_003Ed__1 : IAsyncStateMachine
        {
            [Token(Token = "0x4015263")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x4015264")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncVoidMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x4015265")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public string bundleName;

            [Token(Token = "0x4015266")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            public AssetsManager manager;

            [Token(Token = "0x4015267")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            public string sceneName;

            [Token(Token = "0x4015268")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
            public LoadSceneOperation _003C_003E4__this;

            [Token(Token = "0x4015269")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
            public LoadSceneMode loadSceneMode;

            [Token(Token = "0x401526A")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
            public bool allowSceneActivation;

            [Token(Token = "0x401526B")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
            public Action<float> progressCallback;

            [Token(Token = "0x401526C")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
            private float _003Ctime_003E5__2;

            [Token(Token = "0x401526D")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
            private TasksExtensions.OperationAwaiter<AssetBundle> _003C_003Eu__1;

            [Token(Token = "0x401526E")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
            private TaskAwaiter _003C_003Eu__2;

            [Token(Token = "0x401526F")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
            private YieldAwaitable.YieldAwaiter _003C_003Eu__3;

            [Token(Token = "0x6018CA1")]
            [Address(RVA = "0x19ABC20", Offset = "0x19AA620", VA = "0x1819ABC20", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CA1 token=0x6018CA1 RVA=0x19ABC20");
            }

            [Token(Token = "0x6018CA2")]
            [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CA2 token=0x6018CA2 RVA=0x9C8840");
            }
        }

        [Token(Token = "0x6018C9E")]
        [Address(RVA = "0x19A5E60", Offset = "0x19A4860", VA = "0x1819A5E60")]
        internal static LoadSceneOperation Run(
            AssetsManager manager,
            string bundleName,
            string sceneName,
            LoadSceneMode loadSceneMode,
            bool allowSceneActivation,
            Action<float> progressCallback
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C9E token=0x6018C9E RVA=0x19A5E60");
        }

        [Token(Token = "0x6018C9F")]
        [Address(RVA = "0x19AB8E0", Offset = "0x19AA2E0", VA = "0x1819AB8E0")]
        [AsyncStateMachine(typeof(_003CCoroutine_003Ed__1))]
        private void Coroutine(
            AssetsManager manager,
            string bundleName,
            string sceneName,
            LoadSceneMode loadSceneMode,
            bool allowSceneActivation,
            Action<float> progressCallback
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C9F token=0x6018C9F RVA=0x19AB8E0");
        }

        [Token(Token = "0x6018CA0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public LoadSceneOperation()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CA0 token=0x6018CA0 RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x2004105")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4015270")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4015271")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<string, string> _003C_003E9__25_0;

        [Token(Token = "0x6018CA3")]
        [Address(RVA = "0x19AC560", Offset = "0x19AAF60", VA = "0x1819AC560")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CA3 token=0x6018CA3 RVA=0x19AC560");
        }

        [Token(Token = "0x6018CA4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CA4 token=0x6018CA4 RVA=0x6C2000");
        }

        [Token(Token = "0x6018CA5")]
        [Address(RVA = "0x19AC600", Offset = "0x19AB000", VA = "0x1819AC600")]
        internal string _003CLoadBundlesAsync_003Eb__25_0(string name)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CA5 token=0x6018CA5 RVA=0x19AC600");
        }
    }

    [Token(Token = "0x4015233")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly Dictionary<string, UnityEngine.Object> _assets;

    [Token(Token = "0x4015234")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly Dictionary<string, LoadOperation> _loadAssetOperations;

    [Token(Token = "0x4015235")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly AssetsManagerLogger _assetsManagerLogger;

    [Token(Token = "0x4015236")]
    private const string BundleKeyFormat = "{0}:";

    [Token(Token = "0x4015237")]
    private const string AssetKeyFormat = "{0}:Asset:{1}";

    [Token(Token = "0x4015238")]
    private const string MainAssetsKeyFormat = "{0}:MainAsset";

    [Token(Token = "0x4015239")]
    private const string AllAssetsKeyFormat = "{0}:AllAssets";

    [Token(Token = "0x401523A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private BundlesManager BundlesManager__BackingField;

    [Token(Token = "0x17003DBC")]
    public BundlesManager BundlesManager
    {
        [Token(Token = "0x6018C56")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018C56 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BundlesManager__BackingField;
        }
        [Token(Token = "0x6018C57")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C57 token=0x6018C57 RVA=0x7246B0"); }
    }

    [Token(Token = "0x17003DBD")]
    public string[] Variants
    {
        [Token(Token = "0x6018C5C")]
        [Address(RVA = "0x19A5650", Offset = "0x19A4050", VA = "0x1819A5650", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C5C token=0x6018C5C RVA=0x19A5650"); }
        [Token(Token = "0x6018C5D")]
        [Address(RVA = "0x19A5670", Offset = "0x19A4070", VA = "0x1819A5670", Slot = "8")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C5D token=0x6018C5D RVA=0x19A5670"); }
    }

    [Token(Token = "0x6018C58")]
    [Address(RVA = "0x19A4F20", Offset = "0x19A3920", VA = "0x1819A4F20")]
    public AssetsManager(BundlesManager manager)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C58 token=0x6018C58 RVA=0x19A4F20");
    }

    [Token(Token = "0x6018C59")]
    [Address(RVA = "0x19A51D0", Offset = "0x19A3BD0", VA = "0x1819A51D0", Slot = "4")]
    public string GetAssetName(ResourceKey resourceKey)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C59 token=0x6018C59 RVA=0x19A51D0");
    }

    [Token(Token = "0x6018C5A")]
    [Address(RVA = "0x19A53C0", Offset = "0x19A3DC0", VA = "0x1819A53C0")]
    private UnityEngine.Object FindAsset(string assetName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C5A token=0x6018C5A RVA=0x19A53C0");
    }

    [Token(Token = "0x6018C5B")]
    [Address(RVA = "0x19A5430", Offset = "0x19A3E30", VA = "0x1819A5430")]
    private UnityEngine.Object FindAssetByMask(string assetName, out string mask)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C5B token=0x6018C5B RVA=0x19A5430");
    }

    [Token(Token = "0x6018C5E")]
    [Address(RVA = "0x19A56E0", Offset = "0x19A40E0", VA = "0x1819A56E0", Slot = "5")]
    public UnityEngine.Object GetAsset(string assetName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C5E token=0x6018C5E RVA=0x19A56E0");
    }

    [Token(Token = "0x6018C5F")]
    public T GetAsset<T>(string assetName)
        where T : UnityEngine.Object
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C5F token=0x6018C5F RVA=unavailable");
    }

    [Token(Token = "0x6018C60")]
    [Address(RVA = "0x19A5960", Offset = "0x19A4360", VA = "0x1819A5960", Slot = "10")]
    public IOperation<object> LoadAssetAsync(ResourceKey resourceKey)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C60 token=0x6018C60 RVA=0x19A5960");
    }

    [Token(Token = "0x6018C61")]
    [Address(RVA = "0x19A5A20", Offset = "0x19A4420", VA = "0x1819A5A20", Slot = "9")]
    public IOperation<object> LoadAssetAsync(string bundleName, string assetName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C61 token=0x6018C61 RVA=0x19A5A20");
    }

    [Token(Token = "0x6018C62")]
    [Address(RVA = "0x19A5AD0", Offset = "0x19A44D0", VA = "0x1819A5AD0", Slot = "11")]
    public IOperation<object> LoadMainAssetAsync(string bundleName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C62 token=0x6018C62 RVA=0x19A5AD0");
    }

    [Token(Token = "0x6018C63")]
    [Address(RVA = "0x19A5B50", Offset = "0x19A4550", VA = "0x1819A5B50", Slot = "12")]
    public IOperation LoadAssetsAsync(string bundleName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C63 token=0x6018C63 RVA=0x19A5B50");
    }

    [Token(Token = "0x6018C64")]
    [Address(RVA = "0x19A5BD0", Offset = "0x19A45D0", VA = "0x1819A5BD0", Slot = "13")]
    public IOperation LoadBundlesAsync(string[] bundleNames)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C64 token=0x6018C64 RVA=0x19A5BD0");
    }

    [Token(Token = "0x6018C65")]
    [Address(RVA = "0x19A5E60", Offset = "0x19A4860", VA = "0x1819A5E60", Slot = "14")]
    public EFT.AssetsManager.LoadSceneOperation LoadScene(
        string bundleName,
        string sceneName,
        LoadSceneMode loadSceneMode,
        bool allowSceneActivation,
        Action<float> progressCallback
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C65 token=0x6018C65 RVA=0x19A5E60");
    }

    [Token(Token = "0x6018C66")]
    [Address(RVA = "0x19A5F10", Offset = "0x19A4910", VA = "0x1819A5F10", Slot = "17")]
    public AsyncOperation UnloadUnusedResources()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C66 token=0x6018C66 RVA=0x19A5F10");
    }

    [Token(Token = "0x6018C67")]
    [Address(RVA = "0x19A6530", Offset = "0x19A4F30", VA = "0x1819A6530", Slot = "15")]
    public void UnloadBundle(string bundleName, bool unloadAllLoadedObjects)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C67 token=0x6018C67 RVA=0x19A6530");
    }

    [Token(Token = "0x6018C68")]
    [Address(RVA = "0x19A66E0", Offset = "0x19A50E0", VA = "0x1819A66E0", Slot = "16")]
    public void UnloadBundleWithDependences(string bundleName, bool unloadAllLoadedObjects)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C68 token=0x6018C68 RVA=0x19A66E0");
    }

    [Token(Token = "0x6018C69")]
    [Address(RVA = "0x19A6A50", Offset = "0x19A5450", VA = "0x1819A6A50")]
    private void UnloadAssets(string bundleName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C69 token=0x6018C69 RVA=0x19A6A50");
    }
}
