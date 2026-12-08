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
using Diz.Jobs;
using Diz.Resources;
using EFT.AssetsManager;
using EFT.CameraControl;
using EFT.InventoryLogic;
using EFT.Utilities;
using Il2CppDummyDll;
using JetBrains.Annotations;
using JsonType;
using Microsoft.Extensions.Logging;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001CFA")]
public sealed class ObjectsFactory
{
    [Token(Token = "0x2001CFB")]
    private class Pools : IDisposable
    {
        [Token(Token = "0x2001CFC")]
        public class AssetPoolData
        {
            [Token(Token = "0x400AA48")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public TaskCompletionSource<IAssetPool> Source;

            [Token(Token = "0x400AA49")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public int RequestCount;

            [Token(Token = "0x400AA4A")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public CancellationTokenSource CancellationSource;

            [Token(Token = "0x400AA4B")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public DependencyGraph<IEasyBundle>.Token BundleToken;

            [Token(Token = "0x400AA4C")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            public bool DontDestroy;

            [Token(Token = "0x400AA4D")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
            public int LastRaidUseNumber;

            [Token(Token = "0x600BF8B")]
            [Address(RVA = "0x945670", Offset = "0x944070", VA = "0x180945670")]
            public void RemovePool(bool quick)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF8B token=0x600BF8B RVA=0x945670");
            }

            [Token(Token = "0x600BF8C")]
            [Address(RVA = "0x945780", Offset = "0x944180", VA = "0x180945780")]
            public void ReleaseResources()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF8C token=0x600BF8C RVA=0x945780");
            }

            [Token(Token = "0x600BF8D")]
            [Address(RVA = "0x945870", Offset = "0x944270", VA = "0x180945870")]
            public AssetPoolData()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF8D token=0x600BF8D RVA=0x945870");
            }
        }

        [Serializable]
        [Token(Token = "0x2001CFD")]
        [CompilerGenerated]
        private sealed class _003C_003Ec
        {
            [Token(Token = "0x400AA4E")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public static readonly _003C_003Ec _003C_003E9;

            [Token(Token = "0x400AA4F")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public static Action<IAssetPool> _003C_003E9__26_0;

            [Token(Token = "0x400AA50")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public static Action<IAssetPool> _003C_003E9__27_0;

            [Token(Token = "0x600BF8E")]
            [Address(RVA = "0x945920", Offset = "0x944320", VA = "0x180945920")]
            static _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF8E token=0x600BF8E RVA=0x945920");
            }

            [Token(Token = "0x600BF8F")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF8F token=0x600BF8F RVA=0x6C2000");
            }

            [Token(Token = "0x600BF90")]
            [Address(RVA = "0x9459C0", Offset = "0x9443C0", VA = "0x1809459C0")]
            internal void _003CDispose_003Eb__26_0(IAssetPool assetPool)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF90 token=0x600BF90 RVA=0x9459C0");
            }

            [Token(Token = "0x600BF91")]
            [Address(RVA = "0x945A10", Offset = "0x944410", VA = "0x180945A10")]
            internal void _003CQuickDispose_003Eb__27_0(IAssetPool assetPool)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF91 token=0x600BF91 RVA=0x945A10");
            }
        }

        [Token(Token = "0x2001CFE")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass14_0
        {
            [StructLayout(LayoutKind.Auto)]
            [Token(Token = "0x2001CFF")]
            private struct _003C_003CInitAndFillPools_003Eg__ReportOnComplete_007C0_003Ed : IAsyncStateMachine
            {
                [Token(Token = "0x400AA53")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
                public int _003C_003E1__state;

                [Token(Token = "0x400AA54")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
                public AsyncTaskMethodBuilder _003C_003Et__builder;

                [Token(Token = "0x400AA55")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
                public Task task;

                [Token(Token = "0x400AA56")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
                public _003C_003Ec__DisplayClass14_0 _003C_003E4__this;

                [Token(Token = "0x400AA57")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
                private TaskAwaiter _003C_003Eu__1;

                [Token(Token = "0x600BF94")]
                [Address(RVA = "0x945C60", Offset = "0x944660", VA = "0x180945C60", Slot = "4")]
                private void MoveNext()
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF94 token=0x600BF94 RVA=0x945C60");
                }

                [Token(Token = "0x600BF95")]
                [Address(RVA = "0x945F60", Offset = "0x944960", VA = "0x180945F60", Slot = "5")]
                [DebuggerHidden]
                private void SetStateMachine(IAsyncStateMachine stateMachine)
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF95 token=0x600BF95 RVA=0x945F60");
                }
            }

            [Token(Token = "0x400AA51")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public IProgress<int> progress;

            [Token(Token = "0x400AA52")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public int completed;

            [Token(Token = "0x600BF92")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec__DisplayClass14_0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF92 token=0x600BF92 RVA=0x6C2000");
            }

            [Token(Token = "0x600BF93")]
            [Address(RVA = "0x945A60", Offset = "0x944460", VA = "0x180945A60")]
            [AsyncStateMachine(typeof(_003C_003CInitAndFillPools_003Eg__ReportOnComplete_007C0_003Ed))]
            internal Task _003CInitAndFillPools_003Eg__ReportOnComplete_007C0(Task task)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF93 token=0x600BF93 RVA=0x945A60");
            }
        }

        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2001D00")]
        [CompilerGenerated]
        private struct _003CExpandPoolSafe_003Ed__16 : IAsyncStateMachine
        {
            [Token(Token = "0x400AA58")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x400AA59")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x400AA5A")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public Pools _003C_003E4__this;

            [Token(Token = "0x400AA5B")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public PoolResourceInfo resourceKey;

            [Token(Token = "0x400AA5C")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
            public YieldDelegate yield;

            [Token(Token = "0x400AA5D")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
            public CancellationToken cancellationToken;

            [Token(Token = "0x400AA5E")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
            private TaskAwaiter _003C_003Eu__1;

            [Token(Token = "0x600BF96")]
            [Address(RVA = "0x945FC0", Offset = "0x9449C0", VA = "0x180945FC0", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF96 token=0x600BF96 RVA=0x945FC0");
            }

            [Token(Token = "0x600BF97")]
            [Address(RVA = "0x946580", Offset = "0x944F80", VA = "0x180946580", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF97 token=0x600BF97 RVA=0x946580");
            }
        }

        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2001D01")]
        [CompilerGenerated]
        private struct _003CInitAndFillPools_003Ed__14 : IAsyncStateMachine
        {
            [Token(Token = "0x400AA5F")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x400AA60")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x400AA61")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public IProgress<int> progress;

            [Token(Token = "0x400AA62")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public CancellationToken cancellationToken;

            [Token(Token = "0x400AA63")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            public IList<PoolResourceInfo> resourceInfo;

            [Token(Token = "0x400AA64")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            public Pools _003C_003E4__this;

            [Token(Token = "0x400AA65")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
            public AssemblyType assemblyType;

            [Token(Token = "0x400AA66")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
            public YieldDelegate yield;

            [Token(Token = "0x400AA67")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
            private TaskAwaiter _003C_003Eu__1;

            [Token(Token = "0x600BF98")]
            [Address(RVA = "0x9465E0", Offset = "0x944FE0", VA = "0x1809465E0", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF98 token=0x600BF98 RVA=0x9465E0");
            }

            [Token(Token = "0x600BF99")]
            [Address(RVA = "0x946D60", Offset = "0x945760", VA = "0x180946D60", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF99 token=0x600BF99 RVA=0x946D60");
            }
        }

        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2001D02")]
        [CompilerGenerated]
        private struct _003CInitializeAssetsPool_003Ed__17 : IAsyncStateMachine
        {
            [Token(Token = "0x400AA68")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x400AA69")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x400AA6A")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public Pools _003C_003E4__this;

            [Token(Token = "0x400AA6B")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public PoolResourceInfo resourceKey;

            [Token(Token = "0x400AA6C")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
            public AssemblyType assemblyType;

            [Token(Token = "0x400AA6D")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
            public YieldDelegate yield;

            [Token(Token = "0x400AA6E")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
            private TaskAwaiter _003C_003Eu__1;

            [Token(Token = "0x600BF9A")]
            [Address(RVA = "0x946DC0", Offset = "0x9457C0", VA = "0x180946DC0", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF9A token=0x600BF9A RVA=0x946DC0");
            }

            [Token(Token = "0x600BF9B")]
            [Address(RVA = "0x9474E0", Offset = "0x945EE0", VA = "0x1809474E0", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF9B token=0x600BF9B RVA=0x9474E0");
            }
        }

        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2001D03")]
        [CompilerGenerated]
        private struct _003CInitializeAssetsPoolSafe_003Ed__15 : IAsyncStateMachine
        {
            [Token(Token = "0x400AA6F")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x400AA70")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x400AA71")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public Pools _003C_003E4__this;

            [Token(Token = "0x400AA72")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public PoolResourceInfo resourceKey;

            [Token(Token = "0x400AA73")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
            public AssemblyType assemblyType;

            [Token(Token = "0x400AA74")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
            public YieldDelegate yield;

            [Token(Token = "0x400AA75")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
            private TaskAwaiter _003C_003Eu__1;

            [Token(Token = "0x600BF9C")]
            [Address(RVA = "0x947540", Offset = "0x945F40", VA = "0x180947540", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF9C token=0x600BF9C RVA=0x947540");
            }

            [Token(Token = "0x600BF9D")]
            [Address(RVA = "0x9479B0", Offset = "0x9463B0", VA = "0x1809479B0", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF9D token=0x600BF9D RVA=0x9479B0");
            }
        }

        [Token(Token = "0x400AA3E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private readonly IEasyAssets _easyAssets;

        [Token(Token = "0x400AA3F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public readonly Transform ParentTransform;

        [Token(Token = "0x400AA40")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private Transform _dontDestroyParent;

        [Token(Token = "0x400AA41")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Transform UnloadableParent;

        [Token(Token = "0x400AA42")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public readonly ObjectsFactoryConfig Config;

        [Token(Token = "0x400AA43")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public readonly Dictionary<ResourceKey, AssetPoolData> PoolsDictionary;

        [Token(Token = "0x400AA44")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private readonly AssemblyType _defaultAssemblyType;

        [Token(Token = "0x400AA45")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public AssetsPool<PlayerPoolObject> PlayerAssetPool;

        [Token(Token = "0x400AA46")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public AssetsPool<PlayerZombiePoolObject> PlayerZombieAssetPool;

        [Token(Token = "0x400AA47")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private CancellationTokenSource _poolCancellationSource;

        [Token(Token = "0x600BF77")]
        [Address(RVA = "0x942040", Offset = "0x940A40", VA = "0x180942040")]
        public Pools(
            IEasyAssets easyAssets,
            Transform parentTransform,
            ObjectsFactoryConfig config,
            AssemblyType defaultAssemblyType,
            out CancellationToken cancellationToken
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF77 token=0x600BF77 RVA=0x942040");
        }

        [Token(Token = "0x600BF78")]
        [Address(RVA = "0x942540", Offset = "0x940F40", VA = "0x180942540")]
        public void AddToken(ResourceKey key, DependencyGraph<IEasyBundle>.Token token)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF78 token=0x600BF78 RVA=0x942540");
        }

        [Token(Token = "0x600BF79")]
        [Address(RVA = "0x942770", Offset = "0x941170", VA = "0x180942770")]
        public void EnsureUnloadableParent()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF79 token=0x600BF79 RVA=0x942770");
        }

        [Token(Token = "0x600BF7A")]
        [Address(RVA = "0x942940", Offset = "0x941340", VA = "0x180942940")]
        [AsyncStateMachine(typeof(_003CInitAndFillPools_003Ed__14))]
        public Task InitAndFillPools(
            IList<PoolResourceInfo> resourceInfo,
            AssemblyType assemblyType,
            YieldDelegate yield,
            [Optional] IProgress<int> progress,
            [Optional] CancellationToken cancellationToken
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF7A token=0x600BF7A RVA=0x942940");
        }

        [Token(Token = "0x600BF7B")]
        [Address(RVA = "0x942C60", Offset = "0x941660", VA = "0x180942C60")]
        [AsyncStateMachine(typeof(_003CInitializeAssetsPoolSafe_003Ed__15))]
        private Task InitializeAssetsPoolSafe(
            PoolResourceInfo resourceKey,
            AssemblyType assemblyType,
            YieldDelegate yield,
            CancellationToken cancellationToken
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF7B token=0x600BF7B RVA=0x942C60");
        }

        [Token(Token = "0x600BF7C")]
        [Address(RVA = "0x942F10", Offset = "0x941910", VA = "0x180942F10")]
        [AsyncStateMachine(typeof(_003CExpandPoolSafe_003Ed__16))]
        private Task ExpandPoolSafe(PoolResourceInfo resourceKey, YieldDelegate yield, CancellationToken cancellationToken)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF7C token=0x600BF7C RVA=0x942F10");
        }

        [Token(Token = "0x600BF7D")]
        [Address(RVA = "0x9431F0", Offset = "0x941BF0", VA = "0x1809431F0")]
        [AsyncStateMachine(typeof(_003CInitializeAssetsPool_003Ed__17))]
        private Task InitializeAssetsPool(PoolResourceInfo resourceKey, AssemblyType assemblyType, YieldDelegate yield)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF7D token=0x600BF7D RVA=0x9431F0");
        }

        [Token(Token = "0x600BF7E")]
        [Address(RVA = "0x9434A0", Offset = "0x941EA0", VA = "0x1809434A0")]
        public List<PoolResourceInfo> ConvertResourceInfo(ICollection<ResourceKey> resources)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF7E token=0x600BF7E RVA=0x9434A0");
        }

        [Token(Token = "0x600BF7F")]
        [Address(RVA = "0x9437E0", Offset = "0x9421E0", VA = "0x1809437E0")]
        private PoolResourceInfo ConvertResourceInfo(ResourceKey resource)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF7F token=0x600BF7F RVA=0x9437E0");
        }

        [Token(Token = "0x600BF80")]
        [Address(RVA = "0x9439D0", Offset = "0x9423D0", VA = "0x1809439D0")]
        public GameObject PopOrCreate(ResourceKey resourceKey, bool canInitializeAssetPool = false)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF80 token=0x600BF80 RVA=0x9439D0");
        }

        [Token(Token = "0x600BF81")]
        [Address(RVA = "0x943F50", Offset = "0x942950", VA = "0x180943F50")]
        private void MaintainMinPoolSize(IAssetPool assetPool)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF81 token=0x600BF81 RVA=0x943F50");
        }

        [Token(Token = "0x600BF82")]
        [Address(RVA = "0x9441C0", Offset = "0x942BC0", VA = "0x1809441C0")]
        public void UnloadUselessPools(int currentRaidNumber, int diff)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF82 token=0x600BF82 RVA=0x9441C0");
        }

        [Token(Token = "0x600BF83")]
        [Address(RVA = "0x944520", Offset = "0x942F20", VA = "0x180944520")]
        public void UnloadPools()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF83 token=0x600BF83 RVA=0x944520");
        }

        [Token(Token = "0x600BF84")]
        [Address(RVA = "0x944BA0", Offset = "0x9435A0", VA = "0x180944BA0")]
        private void RemovePool(IAssetPool pool, bool quickDispose)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF84 token=0x600BF84 RVA=0x944BA0");
        }

        [Token(Token = "0x600BF85")]
        [Address(RVA = "0x944C20", Offset = "0x943620", VA = "0x180944C20")]
        private void RemovePool(ResourceKey key, bool quickDispose)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF85 token=0x600BF85 RVA=0x944C20");
        }

        [Token(Token = "0x600BF86")]
        [Address(RVA = "0x944DE0", Offset = "0x9437E0", VA = "0x180944DE0", Slot = "4")]
        public void Dispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF86 token=0x600BF86 RVA=0x944DE0");
        }

        [Token(Token = "0x600BF87")]
        [Address(RVA = "0x944F40", Offset = "0x943940", VA = "0x180944F40")]
        public void QuickDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF87 token=0x600BF87 RVA=0x944F40");
        }

        [Token(Token = "0x600BF88")]
        [Address(RVA = "0x9450A0", Offset = "0x943AA0", VA = "0x1809450A0")]
        private void Dispose(Action<IAssetPool> disposeMethod)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF88 token=0x600BF88 RVA=0x9450A0");
        }

        [Token(Token = "0x600BF89")]
        [Address(RVA = "0x945650", Offset = "0x944050", VA = "0x180945650")]
        [CompilerGenerated]
        private void _003CUnloadUselessPools_003Eb__22_0(ResourceKey x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF89 token=0x600BF89 RVA=0x945650");
        }

        [Token(Token = "0x600BF8A")]
        [Address(RVA = "0x945660", Offset = "0x944060", VA = "0x180945660")]
        [CompilerGenerated]
        private void _003CUnloadPools_003Eb__23_0(ResourceKey x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF8A token=0x600BF8A RVA=0x945660");
        }
    }

    [Token(Token = "0x2001D04")]
    public class PoolLogger : AbstractLogger
    {
        [Token(Token = "0x400AA76")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private static PoolLogger _instance;

        [Token(Token = "0x17001CA8")]
        public static PoolLogger Instance
        {
            [Token(Token = "0x600BF9E")]
            [Address(RVA = "0x947A10", Offset = "0x946410", VA = "0x180947A10")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF9E token=0x600BF9E RVA=0x947A10"); }
        }

        [Token(Token = "0x600BF9F")]
        [Address(RVA = "0x947B50", Offset = "0x946550", VA = "0x180947B50")]
        private PoolLogger()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF9F token=0x600BF9F RVA=0x947B50");
        }

        [Token(Token = "0x600BFA0")]
        [Conditional("UNITY_EDITOR")]
        public void TracePush<TAssetPoolObject>(TAssetPoolObject poolObject, AbstractAssetsPool<TAssetPoolObject> abstractAssetsPool)
            where TAssetPoolObject : AssetPoolObject
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFA0 token=0x600BFA0 RVA=unavailable");
        }

        [Token(Token = "0x600BFA1")]
        [Conditional("UNITY_EDITOR")]
        public void TracePop<TAssetPoolObject>(TAssetPoolObject poolObject, AbstractAssetsPool<TAssetPoolObject> abstractAssetsPool)
            where TAssetPoolObject : AssetPoolObject
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFA1 token=0x600BFA1 RVA=unavailable");
        }

        [Token(Token = "0x600BFA2")]
        public void ErrorObjectIsAlreadyInPool<TAssetPoolObject>(TAssetPoolObject poolObject)
            where TAssetPoolObject : AssetPoolObject
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFA2 token=0x600BFA2 RVA=unavailable");
        }

        [Token(Token = "0x600BFA3")]
        [Address(RVA = "0x947BD0", Offset = "0x9465D0", VA = "0x180947BD0", Slot = "5")]
        public override void Log(LogLevel logLevel, string format, params object[] args)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFA3 token=0x600BFA3 RVA=0x947BD0");
        }
    }

    [Token(Token = "0x2001D05")]
    public enum AssemblyType
    {
        [Token(Token = "0x400AA78")]
        Local,

        [Token(Token = "0x400AA79")]
        Online,

        [Token(Token = "0x400AA7A")]
        Nevermind,
    }

    [Token(Token = "0x2001D06")]
    public enum PoolsCategory
    {
        [Token(Token = "0x400AA7C")]
        Raid,
    }

    [Token(Token = "0x2001D07")]
    public struct PoolResourceInfo
    {
        [Token(Token = "0x400AA7D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ResourceKey ResourceKey;

        [Token(Token = "0x400AA7E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public bool CreatePool;

        [Token(Token = "0x400AA7F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC")]
        public int PoolSize;

        [Token(Token = "0x400AA80")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ResourceTypeInfo ResourceType;
    }

    [Token(Token = "0x2001D08")]
    public enum EClearPoolType
    {
        [Token(Token = "0x400AA82")]
        Default,

        [Token(Token = "0x400AA83")]
        Quick,

        [Token(Token = "0x400AA84")]
        NoDispose,
    }

    [Token(Token = "0x2001D09")]
    public class ResourceTypeComparer : IEqualityComparer<ResourceType>
    {
        [Token(Token = "0x600BFA4")]
        [Address(RVA = "0x947D30", Offset = "0x946730", VA = "0x180947D30", Slot = "4")]
        public bool Equals(ResourceType x, ResourceType y)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFA4 token=0x600BFA4 RVA=0x947D30");
        }

        [Token(Token = "0x600BFA5")]
        [Address(RVA = "0x947D40", Offset = "0x946740", VA = "0x180947D40", Slot = "5")]
        public int GetHashCode(ResourceType obj)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFA5 token=0x600BFA5 RVA=0x947D40");
        }

        [Token(Token = "0x600BFA6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ResourceTypeComparer()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFA6 token=0x600BFA6 RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x2001D0A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400AA85")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400AA86")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<KeyValuePair<PoolsCategory, CancellationToken>, CancellationToken> _003C_003E9__24_0;

        [Token(Token = "0x400AA87")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<float, InitLevelProgress> _003C_003E9__32_0;

        [Token(Token = "0x400AA88")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<PoolResourceInfo, bool> _003C_003E9__32_2;

        [Token(Token = "0x400AA89")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Predicate<PoolResourceInfo> _003C_003E9__32_3;

        [Token(Token = "0x600BFA7")]
        [Address(RVA = "0x947D50", Offset = "0x946750", VA = "0x180947D50")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFA7 token=0x600BFA7 RVA=0x947D50");
        }

        [Token(Token = "0x600BFA8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFA8 token=0x600BFA8 RVA=0x6C2000");
        }

        [Token(Token = "0x600BFA9")]
        [Address(RVA = "0x947DF0", Offset = "0x9467F0", VA = "0x180947DF0")]
        internal CancellationToken _003Cget_PoolsCancellationToken_003Eb__24_0(KeyValuePair<PoolsCategory, CancellationToken> kvp)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFA9 token=0x600BFA9 RVA=0x947DF0");
        }

        [Token(Token = "0x600BFAA")]
        [Address(RVA = "0x947E30", Offset = "0x946830", VA = "0x180947E30")]
        internal InitLevelProgress _003CLoadBundlesAndCreatePools_003Eb__32_0(float bp)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFAA token=0x600BFAA RVA=0x947E30");
        }

        [Token(Token = "0x600BFAB")]
        [Address(RVA = "0x947E50", Offset = "0x946850", VA = "0x180947E50")]
        internal bool _003CLoadBundlesAndCreatePools_003Eb__32_2(PoolResourceInfo x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFAB token=0x600BFAB RVA=0x947E50");
        }

        [Token(Token = "0x600BFAC")]
        [Address(RVA = "0x947E50", Offset = "0x946850", VA = "0x180947E50")]
        internal bool _003CLoadBundlesAndCreatePools_003Eb__32_3(PoolResourceInfo x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFAC token=0x600BFAC RVA=0x947E50");
        }
    }

    [Token(Token = "0x2001D0B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass32_0
    {
        [Token(Token = "0x400AA8A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public List<PoolResourceInfo> poolsToCreate;

        [Token(Token = "0x400AA8B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Pools pools;

        [Token(Token = "0x400AA8C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ObjectsFactory _003C_003E4__this;

        [Token(Token = "0x600BFAD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass32_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFAD token=0x600BFAD RVA=0x6C2000");
        }

        [Token(Token = "0x600BFAE")]
        [Address(RVA = "0x947E60", Offset = "0x946860", VA = "0x180947E60")]
        internal InitLevelProgress _003CLoadBundlesAndCreatePools_003Eb__4(int x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFAE token=0x600BFAE RVA=0x947E60");
        }

        [Token(Token = "0x600BFAF")]
        [Address(RVA = "0x947ED0", Offset = "0x9468D0", VA = "0x180947ED0")]
        internal void _003CLoadBundlesAndCreatePools_003Eb__5(PoolResourceInfo x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFAF token=0x600BFAF RVA=0x947ED0");
        }
    }

    [Token(Token = "0x2001D0C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass49_0
    {
        [Token(Token = "0x400AA8D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public GameObject modPrefab;

        [Token(Token = "0x600BFB0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass49_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFB0 token=0x600BFB0 RVA=0x6C2000");
        }

        [Token(Token = "0x600BFB1")]
        [Address(RVA = "0x947F90", Offset = "0x946990", VA = "0x180947F90")]
        internal void _003CAttachMods_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFB1 token=0x600BFB1 RVA=0x947F90");
        }
    }

    [Token(Token = "0x2001D0D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass55_0
    {
        [Token(Token = "0x400AA8E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public GameObject itemGameObject;

        [Token(Token = "0x600BFB2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass55_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFB2 token=0x600BFB2 RVA=0x6C2000");
        }

        [Token(Token = "0x600BFB3")]
        [Address(RVA = "0x9480A0", Offset = "0x946AA0", VA = "0x1809480A0")]
        internal void _003CCreateItemAsync_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFB3 token=0x600BFB3 RVA=0x9480A0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001D0E")]
    [CompilerGenerated]
    private struct _003CAssembleMods_003Ed__56 : IAsyncStateMachine
    {
        [Token(Token = "0x400AA8F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400AA90")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x400AA91")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Transform weaponHierarchy;

        [Token(Token = "0x400AA92")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public IPlayer player;

        [Token(Token = "0x400AA93")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public GameObject itemGameObject;

        [Token(Token = "0x400AA94")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public AssetPoolObject poolObject;

        [Token(Token = "0x400AA95")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public ObjectsFactory _003C_003E4__this;

        [Token(Token = "0x400AA96")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public ContainerCollection collection;

        [Token(Token = "0x400AA97")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public ECameraType cameraType;

        [Token(Token = "0x400AA98")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x54")]
        public bool isAnimated;

        [Token(Token = "0x400AA99")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public CancellationToken ct;

        [Token(Token = "0x400AA9A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        public YieldDelegate yield;

        [Token(Token = "0x400AA9B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        public bool isHandsItem;

        [Token(Token = "0x400AA9C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x69")]
        private bool _003ChasAnimatedParts_003E5__2;

        [Token(Token = "0x400AA9D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        private ContainerCollectionView _003CcollectionView_003E5__3;

        [Token(Token = "0x400AA9E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600BFB4")]
        [Address(RVA = "0x948100", Offset = "0x946B00", VA = "0x180948100", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFB4 token=0x600BFB4 RVA=0x948100");
        }

        [Token(Token = "0x600BFB5")]
        [Address(RVA = "0x948FA0", Offset = "0x9479A0", VA = "0x180948FA0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFB5 token=0x600BFB5 RVA=0x948FA0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001D0F")]
    [CompilerGenerated]
    private struct _003CAttachMods_003Ed__49 : IAsyncStateMachine
    {
        [Token(Token = "0x400AA9F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400AAA0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400AAA1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CancellationToken ct;

        [Token(Token = "0x400AAA2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ContainerCollection containerCollection;

        [Token(Token = "0x400AAA3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public ContainerCollectionView collectionView;

        [Token(Token = "0x400AAA4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public ObjectsFactory _003C_003E4__this;

        [Token(Token = "0x400AAA5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public ECameraType cameraType;

        [Token(Token = "0x400AAA6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public IPlayer player;

        [Token(Token = "0x400AAA7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public bool isAnimated;

        [Token(Token = "0x400AAA8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public YieldDelegate yield;

        [Token(Token = "0x400AAA9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private _003C_003Ec__DisplayClass49_0 _003C_003E8__1;

        [Token(Token = "0x400AAAA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private IEnumerator<IContainer> _003C_003E7__wrap1;

        [Token(Token = "0x400AAAB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        private ContainerCollectionView.SlotView _003CslotView_003E5__3;

        [Token(Token = "0x400AAAC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        private Item _003CmodItem_003E5__4;

        [Token(Token = "0x400AAAD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        private TaskAwaiter<GameObject> _003C_003Eu__1;

        [Token(Token = "0x600BFB6")]
        [Address(RVA = "0x949070", Offset = "0x947A70", VA = "0x180949070", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFB6 token=0x600BFB6 RVA=0x949070");
        }

        [Token(Token = "0x600BFB7")]
        [Address(RVA = "0x94A320", Offset = "0x948D20", VA = "0x18094A320", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFB7 token=0x600BFB7 RVA=0x94A320");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001D10")]
    [CompilerGenerated]
    private struct _003CCreateCleanLootPrefabAsync_003Ed__58 : IAsyncStateMachine
    {
        [Token(Token = "0x400AAAE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400AAAF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<GameObject> _003C_003Et__builder;

        [Token(Token = "0x400AAB0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ObjectsFactory _003C_003E4__this;

        [Token(Token = "0x400AAB1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Item item;

        [Token(Token = "0x400AAB2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public IPlayer player;

        [Token(Token = "0x400AAB3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<GameObject> _003C_003Eu__1;

        [Token(Token = "0x600BFB8")]
        [Address(RVA = "0x94A380", Offset = "0x948D80", VA = "0x18094A380", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFB8 token=0x600BFB8 RVA=0x94A380");
        }

        [Token(Token = "0x600BFB9")]
        [Address(RVA = "0x94A7F0", Offset = "0x9491F0", VA = "0x18094A7F0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFB9 token=0x600BFB9 RVA=0x94A7F0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001D11")]
    [CompilerGenerated]
    private struct _003CCreateItemAsync_003Ed__55 : IAsyncStateMachine
    {
        [Token(Token = "0x400AAB4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400AAB5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<GameObject> _003C_003Et__builder;

        [Token(Token = "0x400AAB6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ObjectsFactory _003C_003E4__this;

        [Token(Token = "0x400AAB7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken ct;

        [Token(Token = "0x400AAB8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Item item;

        [Token(Token = "0x400AAB9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public YieldDelegate yield;

        [Token(Token = "0x400AABA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private _003C_003Ec__DisplayClass55_0 _003C_003E8__1;

        [Token(Token = "0x400AABB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public ECameraType cameraType;

        [Token(Token = "0x400AABC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public IPlayer player;

        [Token(Token = "0x400AABD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public bool isAnimated;

        [Token(Token = "0x400AABE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private CancellationTokenRegistration _003Cregistration_003E5__2;

        [Token(Token = "0x400AABF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        private AssetPoolObject _003CpoolObject_003E5__3;

        [Token(Token = "0x400AAC0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        private Transform _003CweaponHierarchy_003E5__4;

        [Token(Token = "0x400AAC1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        private bool _003CisHandsItem_003E5__5;

        [Token(Token = "0x400AAC2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        private object _003C_003Eu__1;

        [Token(Token = "0x400AAC3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
        private TaskAwaiter<bool> _003C_003Eu__2;

        [Token(Token = "0x600BFBA")]
        [Address(RVA = "0x94A860", Offset = "0x949260", VA = "0x18094A860", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFBA token=0x600BFBA RVA=0x94A860");
        }

        [Token(Token = "0x600BFBB")]
        [Address(RVA = "0x94C810", Offset = "0x94B210", VA = "0x18094C810", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFBB token=0x600BFBB RVA=0x94C810");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001D12")]
    [CompilerGenerated]
    private struct _003CLoadBundlesAndCreatePools_003Ed__32 : IAsyncStateMachine
    {
        [Token(Token = "0x400AAC4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400AAC5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400AAC6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Pools pools;

        [Token(Token = "0x400AAC7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ObjectsFactory _003C_003E4__this;

        [Token(Token = "0x400AAC8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public IProgress<InitLevelProgress> progress;

        [Token(Token = "0x400AAC9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public List<PoolResourceInfo> resources;

        [Token(Token = "0x400AACA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public CancellationToken ct;

        [Token(Token = "0x400AACB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private _003C_003Ec__DisplayClass32_0 _003C_003E8__1;

        [Token(Token = "0x400AACC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public AssemblyType assemblyType;

        [Token(Token = "0x400AACD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public YieldDelegate yield;

        [Token(Token = "0x400AACE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private Dictionary<ResourceKey, string> _003CbundlesPaths_003E5__2;

        [Token(Token = "0x400AACF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private Task<DependencyGraph<IEasyBundle>.TokenContainer> _003CtokenContainer_003E5__3;

        [Token(Token = "0x400AAD0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        private TaskAwaiter<DependencyGraph<IEasyBundle>.TokenContainer> _003C_003Eu__1;

        [Token(Token = "0x400AAD1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x600BFBC")]
        [Address(RVA = "0x94C880", Offset = "0x94B280", VA = "0x18094C880", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFBC token=0x600BFBC RVA=0x94C880");
        }

        [Token(Token = "0x600BFBD")]
        [Address(RVA = "0x94ED30", Offset = "0x94D730", VA = "0x18094ED30", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFBD token=0x600BFBD RVA=0x94ED30");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001D13")]
    [CompilerGenerated]
    private struct _003CRegisterLoadBundlesAndCreatePools_003Ed__38 : IAsyncStateMachine
    {
        [Token(Token = "0x400AAD2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400AAD3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400AAD4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public PoolsCategory poolsCategory;

        [Token(Token = "0x400AAD5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ObjectsFactory _003C_003E4__this;

        [Token(Token = "0x400AAD6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Transform parentTransform;

        [Token(Token = "0x400AAD7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public ObjectsFactoryConfig config;

        [Token(Token = "0x400AAD8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public AssemblyType assemblyType;

        [Token(Token = "0x400AAD9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public ResourceKey[] resources;

        [Token(Token = "0x400AADA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public YieldDelegate yield;

        [Token(Token = "0x400AADB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public IProgress<InitLevelProgress> progress;

        [Token(Token = "0x400AADC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        public CancellationToken ct;

        [Token(Token = "0x400AADD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private Pools _003Cpools_003E5__2;

        [Token(Token = "0x400AADE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        private int _003CdesiredPlayers_003E5__3;

        [Token(Token = "0x400AADF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x400AAE0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        private Dictionary<ResourceKey, Pools.AssetPoolData>.ValueCollection.Enumerator _003C_003E7__wrap3;

        [Token(Token = "0x400AAE1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
        private Pools _003C_003E7__wrap4;

        [Token(Token = "0x400AAE2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
        private TaskAwaiter<PlayerAssetPool> _003C_003Eu__2;

        [Token(Token = "0x400AAE3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
        private TaskAwaiter<PlayerZombieAssetPool> _003C_003Eu__3;

        [Token(Token = "0x600BFBE")]
        [Address(RVA = "0x94ED90", Offset = "0x94D790", VA = "0x18094ED90", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFBE token=0x600BFBE RVA=0x94ED90");
        }

        [Token(Token = "0x600BFBF")]
        [Address(RVA = "0x950AF0", Offset = "0x94F4F0", VA = "0x180950AF0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFBF token=0x600BFBF RVA=0x950AF0");
        }
    }

    [Token(Token = "0x400AA33")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private Dictionary<ResourceType, bool> _poolsDontDestroyConfig;

    [Token(Token = "0x400AA34")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public bool IgnorePools;

    [Token(Token = "0x400AA35")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public readonly IEasyAssets EasyAssets;

    [Token(Token = "0x400AA36")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private readonly IRaidCounter _raidCounter;

    [Token(Token = "0x400AA37")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private readonly Dictionary<PoolsCategory, Pools> _pools;

    [Token(Token = "0x400AA38")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private readonly Dictionary<PoolsCategory, CancellationToken> _cancellationTokens;

    [Token(Token = "0x400AA39")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static CancellationTokenSource _defaultCancellationSource;

    [Token(Token = "0x400AA3A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private Dictionary<ResourceKey, List<DependencyGraph<IEasyBundle>.Token>> _loadedBundles;

    [Token(Token = "0x400AA3B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private Dictionary<ResourceKey, string> _loadedBundlesPaths;

    [Token(Token = "0x400AA3C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static int _raisedLoadingPriorityDepth;

    [Token(Token = "0x400AA3D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC")]
    private static UnityEngine.ThreadPriority _savedLoadingPriority;

    [Token(Token = "0x17001CA3")]
    public static PoolLogger Logger
    {
        [Token(Token = "0x600BF4F")]
        [Address(RVA = "0x93CFE0", Offset = "0x93B9E0", VA = "0x18093CFE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF4F token=0x600BF4F RVA=0x93CFE0"); }
    }

    [Token(Token = "0x17001CA4")]
    private int CurrentRaidNum
    {
        [Token(Token = "0x600BF50")]
        [Address(RVA = "0x93D120", Offset = "0x93BB20", VA = "0x18093D120")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF50 token=0x600BF50 RVA=0x93D120"); }
    }

    [Token(Token = "0x17001CA5")]
    private static ItemTemplates CurrentItemTemplates
    {
        [Token(Token = "0x600BF51")]
        [Address(RVA = "0x93D180", Offset = "0x93BB80", VA = "0x18093D180")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF51 token=0x600BF51 RVA=0x93D180"); }
    }

    [Token(Token = "0x17001CA6")]
    public static CancellationToken DefaultCancellationToken
    {
        [Token(Token = "0x600BF52")]
        [Address(RVA = "0x93D1F0", Offset = "0x93BBF0", VA = "0x18093D1F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF52 token=0x600BF52 RVA=0x93D1F0"); }
    }

    [Token(Token = "0x17001CA7")]
    public CancellationToken PoolsCancellationToken
    {
        [Token(Token = "0x600BF53")]
        [Address(RVA = "0x93D260", Offset = "0x93BC60", VA = "0x18093D260")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF53 token=0x600BF53 RVA=0x93D260"); }
    }

    [Token(Token = "0x600BF54")]
    [Address(RVA = "0x93D580", Offset = "0x93BF80", VA = "0x18093D580")]
    public ObjectsFactory(IEasyAssets easyAssets, ItemTemplates itemTemplates, IRaidCounter raidCounter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF54 token=0x600BF54 RVA=0x93D580");
    }

    [Token(Token = "0x600BF55")]
    [Address(RVA = "0x93DCD0", Offset = "0x93C6D0", VA = "0x18093DCD0")]
    public void RegisterPools(
        PoolsCategory poolsCategory,
        Transform parentTransform,
        ObjectsFactoryConfig config,
        AssemblyType defaultAssemblyType = AssemblyType.Nevermind
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF55 token=0x600BF55 RVA=0x93DCD0");
    }

    [Token(Token = "0x600BF56")]
    [Address(RVA = "0x93DF20", Offset = "0x93C920", VA = "0x18093DF20")]
    public bool GetPoolDontDestroy(ResourceType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF56 token=0x600BF56 RVA=0x93DF20");
    }

    [Token(Token = "0x600BF57")]
    [Address(RVA = "0x93DFD0", Offset = "0x93C9D0", VA = "0x18093DFD0")]
    public bool IsPoolReady(PoolsCategory category)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF57 token=0x600BF57 RVA=0x93DFD0");
    }

    [Token(Token = "0x600BF58")]
    [Address(RVA = "0x93E040", Offset = "0x93CA40", VA = "0x18093E040")]
    public int GetPoolsCount(PoolsCategory category)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF58 token=0x600BF58 RVA=0x93E040");
    }

    [Token(Token = "0x600BF59")]
    [Address(RVA = "0x93E0B0", Offset = "0x93CAB0", VA = "0x18093E0B0")]
    private Pools GetPools(PoolsCategory category)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF59 token=0x600BF59 RVA=0x93E0B0");
    }

    [Token(Token = "0x600BF5A")]
    [Address(RVA = "0x93E120", Offset = "0x93CB20", VA = "0x18093E120")]
    [AsyncStateMachine(typeof(_003CLoadBundlesAndCreatePools_003Ed__32))]
    private Task LoadBundlesAndCreatePools(
        Pools pools,
        List<PoolResourceInfo> resources,
        AssemblyType assemblyType,
        YieldDelegate yield,
        [Optional] IProgress<InitLevelProgress> progress,
        [Optional] CancellationToken ct
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF5A token=0x600BF5A RVA=0x93E120");
    }

    [Token(Token = "0x600BF5B")]
    [Address(RVA = "0x93E4A0", Offset = "0x93CEA0", VA = "0x18093E4A0")]
    private static void RaiseBackgroundLoadingPriority()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF5B token=0x600BF5B RVA=0x93E4A0");
    }

    [Token(Token = "0x600BF5C")]
    [Address(RVA = "0x93E610", Offset = "0x93D010", VA = "0x18093E610")]
    private static void RestoreBackgroundLoadingPriority()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF5C token=0x600BF5C RVA=0x93E610");
    }

    [Token(Token = "0x600BF5D")]
    [Address(RVA = "0x93E740", Offset = "0x93D140", VA = "0x18093E740")]
    public Task LoadBundlesAndCreatePools(
        PoolsCategory poolsCategory,
        AssemblyType assemblyType,
        ICollection<ResourceKey> resources,
        YieldDelegate yield,
        [Optional] IProgress<InitLevelProgress> progress,
        [Optional] CancellationToken ct
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF5D token=0x600BF5D RVA=0x93E740");
    }

    [Token(Token = "0x600BF5E")]
    [Address(RVA = "0x93E7C0", Offset = "0x93D1C0", VA = "0x18093E7C0")]
    [AsyncStateMachine(typeof(_003CRegisterLoadBundlesAndCreatePools_003Ed__38))]
    public Task RegisterLoadBundlesAndCreatePools(
        PoolsCategory poolsCategory,
        Transform parentTransform,
        ObjectsFactoryConfig config,
        AssemblyType assemblyType,
        ResourceKey[] resources,
        YieldDelegate yield,
        [Optional] IProgress<InitLevelProgress> progress,
        [Optional] CancellationToken ct
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF5E token=0x600BF5E RVA=0x93E7C0");
    }

    [Token(Token = "0x600BF5F")]
    [Address(RVA = "0x93EBA0", Offset = "0x93D5A0", VA = "0x18093EBA0")]
    public void UnloadBundles()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF5F token=0x600BF5F RVA=0x93EBA0");
    }

    [Token(Token = "0x600BF60")]
    [Address(RVA = "0x93EDF0", Offset = "0x93D7F0", VA = "0x18093EDF0")]
    public void UnloadTemporaryPools(bool cleanUselessPools)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF60 token=0x600BF60 RVA=0x93EDF0");
    }

    [Token(Token = "0x600BF61")]
    [Address(RVA = "0x93F120", Offset = "0x93DB20", VA = "0x18093F120")]
    public void UnloadTemporaryPoolsForTransit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF61 token=0x600BF61 RVA=0x93F120");
    }

    [Token(Token = "0x600BF62")]
    [Address(RVA = "0x93F480", Offset = "0x93DE80", VA = "0x18093F480")]
    public void PurgeRaidResources()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF62 token=0x600BF62 RVA=0x93F480");
    }

    [Token(Token = "0x600BF63")]
    [Address(RVA = "0x93F4B0", Offset = "0x93DEB0", VA = "0x18093F4B0")]
    public void ClearPools(PoolsCategory poolsCategory, EClearPoolType clearPoolType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF63 token=0x600BF63 RVA=0x93F4B0");
    }

    [Token(Token = "0x600BF64")]
    [Address(RVA = "0x93F800", Offset = "0x93E200", VA = "0x18093F800")]
    public GameObject CreatePlayerObject(ResourceKey assetName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF64 token=0x600BF64 RVA=0x93F800");
    }

    [Token(Token = "0x600BF65")]
    [Address(RVA = "0x93F930", Offset = "0x93E330", VA = "0x18093F930")]
    protected GameObject PopOrCreate(ResourceKey resourceKey, PoolsCategory poolCategory)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF65 token=0x600BF65 RVA=0x93F930");
    }

    [Token(Token = "0x600BF66")]
    [Address(RVA = "0x93FB80", Offset = "0x93E580", VA = "0x18093FB80")]
    private static GameObject InstantiateWithoutPool(IEasyAssets easyAssets, ResourceKey resourceKey, ResourceTypeInfo resourceType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF66 token=0x600BF66 RVA=0x93FB80");
    }

    [Token(Token = "0x600BF67")]
    [Address(RVA = "0x93FC30", Offset = "0x93E630", VA = "0x18093FC30")]
    public static void SetupGameObjectWithoutPool(ResourceTypeInfo resourceType, GameObject gameObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF67 token=0x600BF67 RVA=0x93FC30");
    }

    [Token(Token = "0x600BF68")]
    [Address(RVA = "0x940060", Offset = "0x93EA60", VA = "0x180940060")]
    private static GameObject InstantiateWithoutPool(IEasyAssets easyAssets, ResourceKey resourceKey)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF68 token=0x600BF68 RVA=0x940060");
    }

    [Token(Token = "0x600BF69")]
    [Address(RVA = "0x940170", Offset = "0x93EB70", VA = "0x180940170")]
    [AsyncStateMachine(typeof(_003CAttachMods_003Ed__49))]
    private Task AttachMods(
        ContainerCollection containerCollection,
        ContainerCollectionView collectionView,
        ECameraType cameraType,
        IPlayer player,
        bool isAnimated,
        CancellationToken ct,
        YieldDelegate yield
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF69 token=0x600BF69 RVA=0x940170");
    }

    [Token(Token = "0x600BF6A")]
    public T CreateFromPool<T>(ResourceKey resourceKey)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF6A token=0x600BF6A RVA=unavailable");
    }

    [Token(Token = "0x600BF6B")]
    [Address(RVA = "0x940510", Offset = "0x93EF10", VA = "0x180940510")]
    public GameObject CreateItem(Item item, bool isAnimated)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF6B token=0x600BF6B RVA=0x940510");
    }

    [Token(Token = "0x600BF6C")]
    [Address(RVA = "0x940540", Offset = "0x93EF40", VA = "0x180940540")]
    public GameObject CreateItem(Item item, ECameraType cameraType, [CanBeNull] IPlayer player, bool isAnimated)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF6C token=0x600BF6C RVA=0x940540");
    }

    [Token(Token = "0x600BF6D")]
    [Address(RVA = "0x940790", Offset = "0x93F190", VA = "0x180940790")]
    [CanBeNull]
    public GameObject CreateItemUsablePrefab(Item item, IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF6D token=0x600BF6D RVA=0x940790");
    }

    [Token(Token = "0x600BF6E")]
    [Address(RVA = "0x940820", Offset = "0x93F220", VA = "0x180940820")]
    public Task<GameObject> CreateItemUsablePrefabAsync(Item item, IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF6E token=0x600BF6E RVA=0x940820");
    }

    [Token(Token = "0x600BF6F")]
    [Address(RVA = "0x940B00", Offset = "0x93F500", VA = "0x180940B00")]
    [AsyncStateMachine(typeof(_003CCreateItemAsync_003Ed__55))]
    public Task<GameObject> CreateItemAsync(
        Item item,
        ECameraType cameraType,
        [CanBeNull] IPlayer player,
        bool isAnimated,
        YieldDelegate yield,
        [Optional] CancellationToken ct
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF6F token=0x600BF6F RVA=0x940B00");
    }

    [Token(Token = "0x600BF70")]
    [Address(RVA = "0x940E20", Offset = "0x93F820", VA = "0x180940E20")]
    [AsyncStateMachine(typeof(_003CAssembleMods_003Ed__56))]
    private Task<bool> AssembleMods(
        ContainerCollection collection,
        bool isHandsItem,
        ECameraType cameraType,
        IPlayer player,
        bool isAnimated,
        GameObject itemGameObject,
        AssetPoolObject poolObject,
        Transform weaponHierarchy,
        CancellationToken ct,
        YieldDelegate yield
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF70 token=0x600BF70 RVA=0x940E20");
    }

    [Token(Token = "0x600BF71")]
    [Address(RVA = "0x941240", Offset = "0x93FC40", VA = "0x180941240")]
    public GameObject CreateCleanLootPrefab(Item item, ECameraType cameraType, [Optional] [CanBeNull] IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF71 token=0x600BF71 RVA=0x941240");
    }

    [Token(Token = "0x600BF72")]
    [Address(RVA = "0x9413A0", Offset = "0x93FDA0", VA = "0x1809413A0")]
    [AsyncStateMachine(typeof(_003CCreateCleanLootPrefabAsync_003Ed__58))]
    public Task<GameObject> CreateCleanLootPrefabAsync(Item item, [Optional] [CanBeNull] IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF72 token=0x600BF72 RVA=0x9413A0");
    }

    [Token(Token = "0x600BF73")]
    [Address(RVA = "0x9415E0", Offset = "0x93FFE0", VA = "0x1809415E0")]
    public GameObject CreateLootPrefab(Item item, ECameraType cameraType, [Optional] [CanBeNull] IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF73 token=0x600BF73 RVA=0x9415E0");
    }

    [Token(Token = "0x600BF74")]
    [Address(RVA = "0x941A60", Offset = "0x940460", VA = "0x180941A60")]
    private void EnableLootCollider(Collider collider, AssetPoolObject asset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF74 token=0x600BF74 RVA=0x941A60");
    }

    [Token(Token = "0x600BF75")]
    [Address(RVA = "0x941C30", Offset = "0x940630", VA = "0x180941C30")]
    static ObjectsFactory()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF75 token=0x600BF75 RVA=0x941C30");
    }

    [Token(Token = "0x600BF76")]
    [Address(RVA = "0x941D00", Offset = "0x940700", VA = "0x180941D00")]
    [CompilerGenerated]
    internal static void _003CLoadBundlesAndCreatePools_003Eg__FillLoadedBundles_007C32_1(
        List<PoolResourceInfo> bundlesList,
        Dictionary<ResourceKey, List<DependencyGraph<IEasyBundle>.Token>> loadedBundles,
        DependencyGraph<IEasyBundle>.TokenContainer container
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF76 token=0x600BF76 RVA=0x941D00");
    }
}
