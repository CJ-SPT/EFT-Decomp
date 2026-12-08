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
using EFT.Customization;
using EFT.InventoryLogic;
using EFT.UI;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.Hideout;

[Token(Token = "0x2002618")]
public class HideoutAreaStashController
{
    [Serializable]
    [Token(Token = "0x2002619")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400D5E7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400D5E8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Action _003C_003E9__27_0;

        [Token(Token = "0x600EF45")]
        [Address(RVA = "0xD7FC10", Offset = "0xD7E610", VA = "0x180D7FC10")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF45 token=0x600EF45 RVA=0xD7FC10");
        }

        [Token(Token = "0x600EF46")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF46 token=0x600EF46 RVA=0x6C2000");
        }

        [Token(Token = "0x600EF47")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CSpawnNewItem_003Eb__27_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF47 token=0x600EF47 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x200261A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass20_0
    {
        [Token(Token = "0x400D5E9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public CancellationTokenSource updateCancellationToken;

        [Token(Token = "0x600EF48")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass20_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF48 token=0x600EF48 RVA=0x6C2000");
        }

        [Token(Token = "0x600EF49")]
        [Address(RVA = "0x823A50", Offset = "0x822450", VA = "0x180823A50")]
        internal void _003CUpdateStash_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF49 token=0x600EF49 RVA=0x823A50");
        }
    }

    [Token(Token = "0x200261B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass20_1
    {
        [Token(Token = "0x400D5EA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public StashItemModel model;

        [Token(Token = "0x600EF4A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass20_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF4A token=0x600EF4A RVA=0x6C2000");
        }

        [Token(Token = "0x600EF4B")]
        [Address(RVA = "0xD7FCB0", Offset = "0xD7E6B0", VA = "0x180D7FCB0")]
        internal bool _003CUpdateStash_003Eb__1(StashItemModelSpawnPoint p)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF4B token=0x600EF4B RVA=0xD7FCB0");
        }
    }

    [Token(Token = "0x200261C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass31_0
    {
        [Token(Token = "0x400D5EB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public CompoundItem stash;

        [Token(Token = "0x600EF4C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass31_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF4C token=0x600EF4C RVA=0x6C2000");
        }

        [Token(Token = "0x600EF4D")]
        [Address(RVA = "0xD7FCE0", Offset = "0xD7E6E0", VA = "0x180D7FCE0")]
        internal bool _003CIsContainerOfItemIsLocalStash_003Eb__0(Item parent)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF4D token=0x600EF4D RVA=0xD7FCE0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200261D")]
    [CompilerGenerated]
    private struct _003CEnableAnimator_003Ed__22 : IAsyncStateMachine
    {
        [Token(Token = "0x400D5EC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D5ED")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D5EE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Item item;

        [Token(Token = "0x400D5EF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public HideoutAreaStashController _003C_003E4__this;

        [Token(Token = "0x400D5F0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public CancellationTokenSource updateCancellationToken;

        [Token(Token = "0x400D5F1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600EF4E")]
        [Address(RVA = "0xD7FD20", Offset = "0xD7E720", VA = "0x180D7FD20", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF4E token=0x600EF4E RVA=0xD7FD20");
        }

        [Token(Token = "0x600EF4F")]
        [Address(RVA = "0xD7FF50", Offset = "0xD7E950", VA = "0x180D7FF50", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF4F token=0x600EF4F RVA=0xD7FF50");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200261E")]
    [CompilerGenerated]
    private struct _003CProcessSpawnOperation_003Ed__21 : IAsyncStateMachine
    {
        [Token(Token = "0x400D5F2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D5F3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x400D5F4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public HideoutAreaStashController _003C_003E4__this;

        [Token(Token = "0x400D5F5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Dictionary<string, StashItemModelSpawnPoint> spawnPoints;

        [Token(Token = "0x400D5F6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public CancellationTokenSource updateCancellationToken;

        [Token(Token = "0x400D5F7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private IEnumerator<IContainer> _003C_003E7__wrap1;

        [Token(Token = "0x400D5F8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private StashItemModelSpawnPoint _003CspawnPoint_003E5__3;

        [Token(Token = "0x400D5F9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private IEnumerator<Item> _003C_003E7__wrap3;

        [Token(Token = "0x400D5FA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private Item _003Citem_003E5__5;

        [Token(Token = "0x400D5FB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private TaskAwaiter<StashItemModel> _003C_003Eu__1;

        [Token(Token = "0x400D5FC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x600EF50")]
        [Address(RVA = "0xD7FFB0", Offset = "0xD7E9B0", VA = "0x180D7FFB0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF50 token=0x600EF50 RVA=0xD7FFB0");
        }

        [Token(Token = "0x600EF51")]
        [Address(RVA = "0xD81220", Offset = "0xD7FC20", VA = "0x180D81220", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF51 token=0x600EF51 RVA=0xD81220");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200261F")]
    [CompilerGenerated]
    private struct _003CSpawnNewItem_003Ed__27 : IAsyncStateMachine
    {
        [Token(Token = "0x400D5FD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D5FE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<StashItemModel> _003C_003Et__builder;

        [Token(Token = "0x400D5FF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public HideoutAreaStashController _003C_003E4__this;

        [Token(Token = "0x400D600")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Item item;

        [Token(Token = "0x400D601")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public CancellationTokenSource updateCancellationToken;

        [Token(Token = "0x400D602")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<GameObject> _003C_003Eu__1;

        [Token(Token = "0x400D603")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x600EF52")]
        [Address(RVA = "0xD81290", Offset = "0xD7FC90", VA = "0x180D81290", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF52 token=0x600EF52 RVA=0xD81290");
        }

        [Token(Token = "0x600EF53")]
        [Address(RVA = "0xD82020", Offset = "0xD80A20", VA = "0x180D82020", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF53 token=0x600EF53 RVA=0xD82020");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002620")]
    [CompilerGenerated]
    private struct _003CUpdateStash_003Ed__20 : IAsyncStateMachine
    {
        [Token(Token = "0x400D604")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D605")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D606")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public HideoutAreaStashController _003C_003E4__this;

        [Token(Token = "0x400D607")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public bool clearCache;

        [Token(Token = "0x400D608")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private Dictionary<string, StashItemModelSpawnPoint> _003CspawnPoints_003E5__2;

        [Token(Token = "0x400D609")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private CancellationTokenRegistration _003C_003E7__wrap2;

        [Token(Token = "0x400D60A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x600EF54")]
        [Address(RVA = "0xD82090", Offset = "0xD80A90", VA = "0x180D82090", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF54 token=0x600EF54 RVA=0xD82090");
        }

        [Token(Token = "0x600EF55")]
        [Address(RVA = "0xD83800", Offset = "0xD82200", VA = "0x180D83800", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF55 token=0x600EF55 RVA=0xD83800");
        }
    }

    [Token(Token = "0x400D5DA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private InventoryController _inventoryController;

    [Token(Token = "0x400D5DB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private HideoutArea _area;

    [Token(Token = "0x400D5DC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    protected CompoundItem _areaStash;

    [Token(Token = "0x400D5DD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private CancellationTokenSource _cancellationToken;

    [Token(Token = "0x400D5DE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private CancellationTokenSource _updateCancellationToken;

    [Token(Token = "0x400D5DF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    protected readonly Dictionary<Item, StashItemModel> _itemModelDict;

    [Token(Token = "0x400D5E0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    protected readonly Dictionary<Item, StashItemModel> _itemModelCache;

    [Token(Token = "0x400D5E1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private readonly Dictionary<int, StashItemModel> _transferredItems;

    [Token(Token = "0x400D5E2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private float _gridStep;

    [Token(Token = "0x400D5E3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private readonly InventoryEquipmentStashLoader _inventoryEquipmentStashLoader;

    [Token(Token = "0x400D5E4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private EAreaType _areaType;

    [Token(Token = "0x400D5E5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private Dictionary<string, StashItemModelSpawnPoint> _stashObjectsSpawnPoints;

    [Token(Token = "0x400D5E6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private Dictionary<string, MongoID> _mannequinPoses;

    [Token(Token = "0x17002298")]
    public Dictionary<Item, PlayerModelLoader> LoadedInventoryEquipment
    {
        [Token(Token = "0x600EF2C")]
        [Address(RVA = "0xD7CB10", Offset = "0xD7B510", VA = "0x180D7CB10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF2C token=0x600EF2C RVA=0xD7CB10"); }
    }

    [Token(Token = "0x600EF2D")]
    [Address(RVA = "0xD7CB30", Offset = "0xD7B530", VA = "0x180D7CB30")]
    public void Init(
        [CanBeNull] HideoutArea hideoutArea,
        InventoryController inventoryController,
        CompoundItem areaStash,
        float gridStep,
        [Optional] [CanBeNull] Dictionary<string, StashItemModelSpawnPoint> spawnPoints,
        [Optional] [CanBeNull] Dictionary<string, MongoID> mannequinPoses
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF2D token=0x600EF2D RVA=0xD7CB30");
    }

    [Token(Token = "0x600EF2E")]
    [Address(RVA = "0xD7D4B0", Offset = "0xD7BEB0", VA = "0x180D7D4B0")]
    private void UnSubscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF2E token=0x600EF2E RVA=0xD7D4B0");
    }

    [Token(Token = "0x600EF2F")]
    [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
    public void SetStash(CompoundItem stash)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF2F token=0x600EF2F RVA=0x710A20");
    }

    [Token(Token = "0x600EF30")]
    [Address(RVA = "0x7228A0", Offset = "0x7212A0", VA = "0x1807228A0")]
    public void SetMannequinPoses(Dictionary<string, MongoID> mannequinPoses)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF30 token=0x600EF30 RVA=0x7228A0");
    }

    [Token(Token = "0x600EF31")]
    [Address(RVA = "0xD7D6F0", Offset = "0xD7C0F0", VA = "0x180D7D6F0")]
    private void StashUpdateHandler(EAreaType areaType, CompoundItem stash)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF31 token=0x600EF31 RVA=0xD7D6F0");
    }

    [Token(Token = "0x600EF32")]
    [Address(RVA = "0xD7D950", Offset = "0xD7C350", VA = "0x180D7D950")]
    [AsyncStateMachine(typeof(_003CUpdateStash_003Ed__20))]
    public Task UpdateStash(bool clearCache = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF32 token=0x600EF32 RVA=0xD7D950");
    }

    [Token(Token = "0x600EF33")]
    [Address(RVA = "0xD7DB30", Offset = "0xD7C530", VA = "0x180D7DB30", Slot = "4")]
    [AsyncStateMachine(typeof(_003CProcessSpawnOperation_003Ed__21))]
    protected virtual Task<bool> ProcessSpawnOperation(
        Dictionary<string, StashItemModelSpawnPoint> spawnPoints,
        CancellationTokenSource updateCancellationToken
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF33 token=0x600EF33 RVA=0xD7DB30");
    }

    [Token(Token = "0x600EF34")]
    [Address(RVA = "0xD7DD90", Offset = "0xD7C790", VA = "0x180D7DD90")]
    [AsyncStateMachine(typeof(_003CEnableAnimator_003Ed__22))]
    private Task EnableAnimator(CancellationTokenSource updateCancellationToken, Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF34 token=0x600EF34 RVA=0xD7DD90");
    }

    [Token(Token = "0x600EF35")]
    [Address(RVA = "0xD7E000", Offset = "0xD7CA00", VA = "0x180D7E000")]
    private bool GetSpawnPoint(
        IReadOnlyDictionary<string, StashItemModelSpawnPoint> spawnPoints,
        IContainer container,
        out StashItemModelSpawnPoint spawnPoint
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF35 token=0x600EF35 RVA=0xD7E000");
    }

    [Token(Token = "0x600EF36")]
    [Address(RVA = "0xD7E190", Offset = "0xD7CB90", VA = "0x180D7E190")]
    private void OnItemAdded(AddItemEventArgs addInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF36 token=0x600EF36 RVA=0xD7E190");
    }

    [Token(Token = "0x600EF37")]
    [Address(RVA = "0xD7E290", Offset = "0xD7CC90", VA = "0x180D7E290")]
    private void OnItemRemoved(RemoveItemEventArgs removeInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF37 token=0x600EF37 RVA=0xD7E290");
    }

    [Token(Token = "0x600EF38")]
    [Address(RVA = "0xD7E3C0", Offset = "0xD7CDC0", VA = "0x180D7E3C0")]
    private bool TryGetRecentlyTransferredModel(Item item, out StashItemModel itemModel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF38 token=0x600EF38 RVA=0xD7E3C0");
    }

    [Token(Token = "0x600EF39")]
    [Address(RVA = "0xD7E570", Offset = "0xD7CF70", VA = "0x180D7E570")]
    [AsyncStateMachine(typeof(_003CSpawnNewItem_003Ed__27))]
    protected Task<StashItemModel> SpawnNewItem(Item item, CancellationTokenSource updateCancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF39 token=0x600EF39 RVA=0xD7E570");
    }

    [Token(Token = "0x600EF3A")]
    [Address(RVA = "0xD7E7C0", Offset = "0xD7D1C0", VA = "0x180D7E7C0")]
    private void DeSpawnItem(StashItemModel model)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF3A token=0x600EF3A RVA=0xD7E7C0");
    }

    [Token(Token = "0x600EF3B")]
    [Address(RVA = "0xD7E8D0", Offset = "0xD7D2D0", VA = "0x180D7E8D0")]
    protected void PositionGameObject(StashItemModel model, LocationInGrid locationInGrid, StashItemModelSpawnPoint spawnPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF3B token=0x600EF3B RVA=0xD7E8D0");
    }

    [Token(Token = "0x600EF3C")]
    [Address(RVA = "0xD7EA80", Offset = "0xD7D480", VA = "0x180D7EA80")]
    private void DeActivateUnusedComponents(GameObject itemGameObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF3C token=0x600EF3C RVA=0xD7EA80");
    }

    [Token(Token = "0x600EF3D")]
    [Address(RVA = "0xD7EC90", Offset = "0xD7D690", VA = "0x180D7EC90")]
    public static bool IsContainerOfItemIsLocalStash(IContainer container, CompoundItem stash)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF3D token=0x600EF3D RVA=0xD7EC90");
    }

    [Token(Token = "0x600EF3E")]
    [Address(RVA = "0xD7EDE0", Offset = "0xD7D7E0", VA = "0x180D7EDE0")]
    protected LocationInGrid GetItemLocation(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF3E token=0x600EF3E RVA=0xD7EDE0");
    }

    [Token(Token = "0x600EF3F")]
    [Address(RVA = "0xD7EE90", Offset = "0xD7D890", VA = "0x180D7EE90")]
    public void UpdateMannequinCustomization(Item equipment, string suite)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF3F token=0x600EF3F RVA=0xD7EE90");
    }

    [Token(Token = "0x600EF40")]
    [Address(RVA = "0xD7EF70", Offset = "0xD7D970", VA = "0x180D7EF70")]
    public void UpdateMannequinCustomization(Item equipment, CustomizationSuite suite)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF40 token=0x600EF40 RVA=0xD7EF70");
    }

    [Token(Token = "0x600EF41")]
    [Address(RVA = "0xD7F0F0", Offset = "0xD7DAF0", VA = "0x180D7F0F0")]
    public void UpdateMannequinPose(Item equipment, string poseAnimationClipName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF41 token=0x600EF41 RVA=0xD7F0F0");
    }

    [Token(Token = "0x600EF42")]
    [Address(RVA = "0xD7F1D0", Offset = "0xD7DBD0", VA = "0x180D7F1D0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF42 token=0x600EF42 RVA=0xD7F1D0");
    }

    [Token(Token = "0x600EF43")]
    [Address(RVA = "0xD7F9B0", Offset = "0xD7E3B0", VA = "0x180D7F9B0")]
    public HideoutAreaStashController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF43 token=0x600EF43 RVA=0xD7F9B0");
    }

    [Token(Token = "0x600EF44")]
    [Address(RVA = "0xD7FC00", Offset = "0xD7E600", VA = "0x180D7FC00")]
    [CompilerGenerated]
    private void _003CInit_003Eb__15_0(bool silent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF44 token=0x600EF44 RVA=0xD7FC00");
    }
}
