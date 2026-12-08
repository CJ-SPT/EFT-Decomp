// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using Diz.LanguageExtensions;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x20031CE")]
public sealed class NetworkSearchSuboperation : AbstractOperation
{
    [Serializable]
    [Token(Token = "0x20031CF")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4010215")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4010216")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<Item, IEnumerable<ResourceKey>> _003C_003E9__13_0;

        [Token(Token = "0x6012E40")]
        [Address(RVA = "0x11B84C0", Offset = "0x11B6EC0", VA = "0x1811B84C0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E40 token=0x6012E40 RVA=0x11B84C0");
        }

        [Token(Token = "0x6012E41")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E41 token=0x6012E41 RVA=0x6C2000");
        }

        [Token(Token = "0x6012E42")]
        [Address(RVA = "0x97C5A0", Offset = "0x97AFA0", VA = "0x18097C5A0")]
        internal IEnumerable<ResourceKey> _003CLoadBundles_003Eb__13_0(Item x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E42 token=0x6012E42 RVA=0x97C5A0");
        }
    }

    [Token(Token = "0x20031D0")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass8_0
    {
        [Token(Token = "0x4010217")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Callback callback;

        [Token(Token = "0x6012E43")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass8_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E43 token=0x6012E43 RVA=0x6C2000");
        }

        [Token(Token = "0x6012E44")]
        [Address(RVA = "0x11B8560", Offset = "0x11B6F60", VA = "0x1811B8560")]
        internal void _003CExecuteInternal_003Eb__0(Task<IResult> task)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E44 token=0x6012E44 RVA=0x11B8560");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20031D1")]
    [CompilerGenerated]
    private struct _003C_003Ec__DisplayClass9_0
    {
        [Token(Token = "0x4010218")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public IResult result;

        [Token(Token = "0x4010219")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public NetworkSearchSuboperation _003C_003E4__this;
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20031D2")]
    [CompilerGenerated]
    private struct _003CExecuteInternal_003Ed__9 : IAsyncStateMachine
    {
        [Token(Token = "0x401021A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401021B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x401021C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public NetworkSearchSuboperation _003C_003E4__this;

        [Token(Token = "0x401021D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private _003C_003Ec__DisplayClass9_0 _003C_003E8__1;

        [Token(Token = "0x401021E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6012E45")]
        [Address(RVA = "0x11B85F0", Offset = "0x11B6FF0", VA = "0x1811B85F0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E45 token=0x6012E45 RVA=0x11B85F0");
        }

        [Token(Token = "0x6012E46")]
        [Address(RVA = "0x11B9A10", Offset = "0x11B8410", VA = "0x1811B9A10", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E46 token=0x6012E46 RVA=0x11B9A10");
        }
    }

    [Token(Token = "0x401020E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly ItemsCount[] EmptyDestroyedItems;

    [Token(Token = "0x401020F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [CanBeNull]
    private readonly SearchableItem _searchedItem;

    [Token(Token = "0x4010210")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [CanBeNull]
    private readonly IReadOnlyDictionary<Item, ItemAddress> _content;

    [Token(Token = "0x4010211")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    [CanBeNull]
    private readonly IReadOnlyCollection<Item> _oldItems;

    [Token(Token = "0x4010212")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private readonly bool _instant;

    [Token(Token = "0x4010213")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private readonly IPlayerSearchController _searchController;

    [Token(Token = "0x4010214")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private List<IItemOperationResult> _operationResults;

    [Token(Token = "0x6012E37")]
    [Address(RVA = "0x11B7720", Offset = "0x11B6120", VA = "0x1811B7720")]
    public NetworkSearchSuboperation(
        ushort id,
        SearchableItem searchedItem,
        IReadOnlyDictionary<Item, ItemAddress> content,
        IReadOnlyCollection<Item> oldItems,
        bool instant,
        IPlayerSearchController searchController,
        ItemController controller
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E37 token=0x6012E37 RVA=0x11B7720");
    }

    [Token(Token = "0x6012E38")]
    [Address(RVA = "0x11B78B0", Offset = "0x11B62B0", VA = "0x1811B78B0", Slot = "8")]
    protected override void ExecuteInternal(Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E38 token=0x6012E38 RVA=0x11B78B0");
    }

    [Token(Token = "0x6012E39")]
    [Address(RVA = "0x11B7BD0", Offset = "0x11B65D0", VA = "0x1811B7BD0")]
    [AsyncStateMachine(typeof(_003CExecuteInternal_003Ed__9))]
    private Task<IResult> ExecuteInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E39 token=0x6012E39 RVA=0x11B7BD0");
    }

    [Token(Token = "0x6012E3A")]
    [Address(RVA = "0x11B7D60", Offset = "0x11B6760", VA = "0x1811B7D60", Slot = "9")]
    public override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E3A token=0x6012E3A RVA=0x11B7D60");
    }

    [Token(Token = "0x6012E3B")]
    [Address(RVA = "0x11B7DB0", Offset = "0x11B67B0", VA = "0x1811B7DB0", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E3B token=0x6012E3B RVA=0x11B7DB0");
    }

    [Token(Token = "0x6012E3C")]
    [Address(RVA = "0x11B7E00", Offset = "0x11B6800", VA = "0x1811B7E00", Slot = "12")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E3C token=0x6012E3C RVA=0x11B7E00");
    }

    [Token(Token = "0x6012E3D")]
    [Address(RVA = "0x11B80C0", Offset = "0x11B6AC0", VA = "0x1811B80C0")]
    private static Task LoadBundles(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E3D token=0x6012E3D RVA=0x11B80C0");
    }

    [Token(Token = "0x6012E3E")]
    [Address(RVA = "0x11B83D0", Offset = "0x11B6DD0", VA = "0x1811B83D0")]
    static NetworkSearchSuboperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E3E token=0x6012E3E RVA=0x11B83D0");
    }

    [Token(Token = "0x6012E3F")]
    [CompilerGenerated]
    private IResult _003CExecuteInternal_003Eg__TryAddOperationResult_007C9_0<TResult>(
        OperationResult<TResult> operationResult,
        ref _003C_003Ec__DisplayClass9_0 P_1
    )
        where TResult : IItemOperationResult
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E3F token=0x6012E3F RVA=unavailable");
    }
}
