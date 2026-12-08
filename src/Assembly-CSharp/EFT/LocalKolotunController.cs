// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using EFT.HealthSystem;
using Il2CppDummyDll;
using JsonType;

namespace EFT;

[Token(Token = "0x2001AC7")]
public sealed class LocalKolotunController : KolotunController
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001AC8")]
    [CompilerGenerated]
    private struct _003CDamageDistributor_003Ed__2 : IAsyncStateMachine
    {
        [Token(Token = "0x4009C62")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4009C63")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4009C64")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public int delayMS;

        [Token(Token = "0x4009C65")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken token;

        [Token(Token = "0x4009C66")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public LocalKolotunController _003C_003E4__this;

        [Token(Token = "0x4009C67")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private GameTimer _003CgameTimer_003E5__2;

        [Token(Token = "0x4009C68")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600AF87")]
        [Address(RVA = "0x8076A0", Offset = "0x8060A0", VA = "0x1808076A0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF87 token=0x600AF87 RVA=0x8076A0");
        }

        [Token(Token = "0x600AF88")]
        [Address(RVA = "0x807F20", Offset = "0x806920", VA = "0x180807F20", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF88 token=0x600AF88 RVA=0x807F20");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001AC9")]
    [CompilerGenerated]
    private struct _003CFrostbiteDistributor_003Ed__1 : IAsyncStateMachine
    {
        [Token(Token = "0x4009C69")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4009C6A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4009C6B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public int delayMS;

        [Token(Token = "0x4009C6C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken token;

        [Token(Token = "0x4009C6D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public LocalKolotunController _003C_003E4__this;

        [Token(Token = "0x4009C6E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private GameTimer _003CgameTimer_003E5__2;

        [Token(Token = "0x4009C6F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600AF89")]
        [Address(RVA = "0x807F80", Offset = "0x806980", VA = "0x180807F80", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF89 token=0x600AF89 RVA=0x807F80");
        }

        [Token(Token = "0x600AF8A")]
        [Address(RVA = "0x808730", Offset = "0x807130", VA = "0x180808730", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF8A token=0x600AF8A RVA=0x808730");
        }
    }

    [Token(Token = "0x600AF82")]
    [Address(RVA = "0x806D10", Offset = "0x805710", VA = "0x180806D10")]
    public LocalKolotunController(KolotunGlobalSettings settings, LocationSettings.Location location, LocationSettings locationSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF82 token=0x600AF82 RVA=0x806D10");
    }

    [Token(Token = "0x600AF83")]
    [Address(RVA = "0x806EF0", Offset = "0x8058F0", VA = "0x180806EF0")]
    [AsyncStateMachine(typeof(_003CFrostbiteDistributor_003Ed__1))]
    private Task FrostbiteDistributor(int delayMS, CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF83 token=0x600AF83 RVA=0x806EF0");
    }

    [Token(Token = "0x600AF84")]
    [Address(RVA = "0x807120", Offset = "0x805B20", VA = "0x180807120")]
    [AsyncStateMachine(typeof(_003CDamageDistributor_003Ed__2))]
    private Task DamageDistributor(int delayMS, CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF84 token=0x600AF84 RVA=0x807120");
    }

    [Token(Token = "0x600AF85")]
    [Address(RVA = "0x807350", Offset = "0x805D50", VA = "0x180807350")]
    private void ApplyFrostbiteDamage(ActiveHealthController healthController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF85 token=0x600AF85 RVA=0x807350");
    }

    [Token(Token = "0x600AF86")]
    [Address(RVA = "0x807620", Offset = "0x806020", VA = "0x180807620", Slot = "5")]
    protected override bool IsInDoor(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF86 token=0x600AF86 RVA=0x807620");
    }
}
