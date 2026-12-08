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
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.Hideout;

[Token(Token = "0x2002602")]
public sealed class CircleOfCultistsAreaStashController : HideoutAreaStashController
{
    [Serializable]
    [Token(Token = "0x2002603")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400D594")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400D595")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<KeyValuePair<string, StashItemModelSpawnPoint>, bool> _003C_003E9__1_1;

        [Token(Token = "0x600EEEA")]
        [Address(RVA = "0xD764C0", Offset = "0xD74EC0", VA = "0x180D764C0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEEA token=0x600EEEA RVA=0xD764C0");
        }

        [Token(Token = "0x600EEEB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEEB token=0x600EEEB RVA=0x6C2000");
        }

        [Token(Token = "0x600EEEC")]
        [Address(RVA = "0xD76560", Offset = "0xD74F60", VA = "0x180D76560")]
        internal bool _003CGetSpawnPoint_003Eb__1_1(KeyValuePair<string, StashItemModelSpawnPoint> p)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEEC token=0x600EEEC RVA=0xD76560");
        }
    }

    [Token(Token = "0x2002604")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass1_0
    {
        [Token(Token = "0x400D596")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public StashItemModel itemModel;

        [Token(Token = "0x600EEED")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass1_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEED token=0x600EEED RVA=0x6C2000");
        }

        [Token(Token = "0x600EEEE")]
        [Address(RVA = "0xD76640", Offset = "0xD75040", VA = "0x180D76640")]
        internal bool _003CGetSpawnPoint_003Eb__0(KeyValuePair<string, StashItemModelSpawnPoint> p)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEEE token=0x600EEEE RVA=0xD76640");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002605")]
    [CompilerGenerated]
    private struct _003CProcessSpawnOperation_003Ed__0 : IAsyncStateMachine
    {
        [Token(Token = "0x400D597")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D598")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x400D599")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CircleOfCultistsAreaStashController _003C_003E4__this;

        [Token(Token = "0x400D59A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationTokenSource updateCancellationToken;

        [Token(Token = "0x400D59B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Dictionary<string, StashItemModelSpawnPoint> spawnPoints;

        [Token(Token = "0x400D59C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private IEnumerator<Item> _003C_003E7__wrap1;

        [Token(Token = "0x400D59D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private Item _003Citem_003E5__3;

        [Token(Token = "0x400D59E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<StashItemModel> _003C_003Eu__1;

        [Token(Token = "0x600EEEF")]
        [Address(RVA = "0xD766A0", Offset = "0xD750A0", VA = "0x180D766A0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEEF token=0x600EEEF RVA=0xD766A0");
        }

        [Token(Token = "0x600EEF0")]
        [Address(RVA = "0xD77190", Offset = "0xD75B90", VA = "0x180D77190", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEF0 token=0x600EEF0 RVA=0xD77190");
        }
    }

    [Token(Token = "0x600EEE7")]
    [Address(RVA = "0xD75D70", Offset = "0xD74770", VA = "0x180D75D70", Slot = "4")]
    [AsyncStateMachine(typeof(_003CProcessSpawnOperation_003Ed__0))]
    protected override Task<bool> ProcessSpawnOperation(
        Dictionary<string, StashItemModelSpawnPoint> spawnPoints,
        CancellationTokenSource updateCancellationToken
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEE7 token=0x600EEE7 RVA=0xD75D70");
    }

    [Token(Token = "0x600EEE8")]
    [Address(RVA = "0xD75FC0", Offset = "0xD749C0", VA = "0x180D75FC0")]
    private void GetSpawnPoint(
        Dictionary<string, StashItemModelSpawnPoint> spawnPoints,
        StashItemModel itemModel,
        out StashItemModelSpawnPoint spawnPoint
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEE8 token=0x600EEE8 RVA=0xD75FC0");
    }

    [Token(Token = "0x600EEE9")]
    [Address(RVA = "0xD764B0", Offset = "0xD74EB0", VA = "0x180D764B0")]
    public CircleOfCultistsAreaStashController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEE9 token=0x600EEE9 RVA=0xD764B0");
    }
}
