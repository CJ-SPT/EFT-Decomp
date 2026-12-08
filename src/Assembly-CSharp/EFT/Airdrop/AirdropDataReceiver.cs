// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using Mirror;

namespace EFT.Airdrop;

[Token(Token = "0x20027F9")]
public sealed class AirdropDataReceiver
{
    [Token(Token = "0x20027FA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass0_0
    {
        [Token(Token = "0x400DFB3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public NetworkReaderPooled reader;

        [Token(Token = "0x600F99F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass0_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F99F token=0x600F99F RVA=0x6C2000");
        }

        [Token(Token = "0x600F9A0")]
        [Address(RVA = "0xE6BB40", Offset = "0xE6A540", VA = "0x180E6BB40")]
        internal Item _003CParseAirdropContainerData_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9A0 token=0x600F9A0 RVA=0xE6BB40");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20027FB")]
    [CompilerGenerated]
    private struct _003CParseAirdropContainerData_003Ed__0 : IAsyncStateMachine
    {
        [Token(Token = "0x400DFB4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400DFB5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400DFB6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public byte[] data;

        [Token(Token = "0x400DFB7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private _003C_003Ec__DisplayClass0_0 _003C_003E8__1;

        [Token(Token = "0x400DFB8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private Item _003Citem_003E5__2;

        [Token(Token = "0x400DFB9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private byte _003CcontainerType_003E5__3;

        [Token(Token = "0x400DFBA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x39")]
        private byte _003CcontainerId_003E5__4;

        [Token(Token = "0x400DFBB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private MongoID _003ClootId_003E5__5;

        [Token(Token = "0x400DFBC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private TaskAwaiter<Item> _003C_003Eu__1;

        [Token(Token = "0x400DFBD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x600F9A1")]
        [Address(RVA = "0xE6BBE0", Offset = "0xE6A5E0", VA = "0x180E6BBE0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9A1 token=0x600F9A1 RVA=0xE6BBE0");
        }

        [Token(Token = "0x600F9A2")]
        [Address(RVA = "0xE6C970", Offset = "0xE6B370", VA = "0x180E6C970", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9A2 token=0x600F9A2 RVA=0xE6C970");
        }
    }

    [Token(Token = "0x600F99C")]
    [Address(RVA = "0xE6B530", Offset = "0xE69F30", VA = "0x180E6B530")]
    [AsyncStateMachine(typeof(_003CParseAirdropContainerData_003Ed__0))]
    public Task ParseAirdropContainerData(byte[] data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F99C token=0x600F99C RVA=0xE6B530");
    }

    [Token(Token = "0x600F99D")]
    [Address(RVA = "0xE6B700", Offset = "0xE6A100", VA = "0x180E6B700")]
    private static List<ResourceKey> ReadContentResources(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F99D token=0x600F99D RVA=0xE6B700");
    }

    [Token(Token = "0x600F99E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public AirdropDataReceiver()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F99E token=0x600F99E RVA=0x6C2000");
    }
}
