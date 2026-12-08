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
using EFT.InventoryLogic;
using EFT.Utilities;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001CF3")]
public sealed class TraderServicesItemPaymaster
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001CF4")]
    [CompilerGenerated]
    private struct _003CTryToPay_003Ed__4 : IAsyncStateMachine
    {
        [Token(Token = "0x400AA16")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400AA17")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x400AA18")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public IEnumerable<Item> availableItems;

        [Token(Token = "0x400AA19")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public TraderServicesItemPaymaster _003C_003E4__this;

        [Token(Token = "0x400AA1A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public ItemController itemController;

        [Token(Token = "0x400AA1B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private List<OperationResult>.Enumerator _003C_003E7__wrap1;

        [Token(Token = "0x400AA1C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x600BF32")]
        [Address(RVA = "0x939CD0", Offset = "0x9386D0", VA = "0x180939CD0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF32 token=0x600BF32 RVA=0x939CD0");
        }

        [Token(Token = "0x600BF33")]
        [Address(RVA = "0x93ACF0", Offset = "0x9396F0", VA = "0x18093ACF0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF33 token=0x600BF33 RVA=0x93ACF0");
        }
    }

    [Token(Token = "0x400AA13")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly Dictionary<string, int> _itemsToPay;

    [Token(Token = "0x400AA14")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly Dictionary<string, int> _itemsLeftCache;

    [Token(Token = "0x400AA15")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly List<OperationResult> _removeResults;

    [Token(Token = "0x600BF30")]
    [Address(RVA = "0x939640", Offset = "0x938040", VA = "0x180939640")]
    public TraderServicesItemPaymaster(GlobalsDictionary<int> itemsToPayData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF30 token=0x600BF30 RVA=0x939640");
    }

    [Token(Token = "0x600BF31")]
    [Address(RVA = "0x939A80", Offset = "0x938480", VA = "0x180939A80")]
    [AsyncStateMachine(typeof(_003CTryToPay_003Ed__4))]
    public Task<bool> TryToPay(IEnumerable<Item> availableItems, ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF31 token=0x600BF31 RVA=0x939A80");
    }
}
