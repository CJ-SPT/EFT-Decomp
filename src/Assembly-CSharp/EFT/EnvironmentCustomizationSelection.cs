// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.Customization;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x20021E2")]
public static class EnvironmentCustomizationSelection
{
    [Token(Token = "0x20021E3")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass2_0
    {
        [Token(Token = "0x400C33A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public MongoID itemId;

        [Token(Token = "0x600DAAC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass2_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DAAC token=0x600DAAC RVA=0x6C2000");
        }

        [Token(Token = "0x600DAAD")]
        [Address(RVA = "0xBD6B20", Offset = "0xBD5520", VA = "0x180BD6B20")]
        internal bool _003CTryGetAvailableById_003Eb__0(CustomizationEnvironmentUI item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DAAD token=0x600DAAD RVA=0xBD6B20");
        }
    }

    [Token(Token = "0x20021E4")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass3_0
    {
        [Token(Token = "0x400C33B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public EEnvironmentUIType environmentUiType;

        [Token(Token = "0x600DAAE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass3_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DAAE token=0x600DAAE RVA=0x6C2000");
        }

        [Token(Token = "0x600DAAF")]
        [Address(RVA = "0xBD6C10", Offset = "0xBD5610", VA = "0x180BD6C10")]
        internal bool _003CTryGetAvailableByType_003Eb__0(CustomizationEnvironmentUI item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DAAF token=0x600DAAF RVA=0xBD6C10");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20021E5")]
    [CompilerGenerated]
    private struct _003CTrySaveAsync_003Ed__1 : IAsyncStateMachine
    {
        [Token(Token = "0x400C33C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400C33D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x400C33E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Profile profile;

        [Token(Token = "0x400C33F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public EEnvironmentUIType environmentUiType;

        [Token(Token = "0x400C340")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public IEftSession session;

        [Token(Token = "0x400C341")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x600DAB0")]
        [Address(RVA = "0xBD6C30", Offset = "0xBD5630", VA = "0x180BD6C30", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DAB0 token=0x600DAB0 RVA=0xBD6C30");
        }

        [Token(Token = "0x600DAB1")]
        [Address(RVA = "0xBD6EE0", Offset = "0xBD58E0", VA = "0x180BD6EE0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DAB1 token=0x600DAB1 RVA=0xBD6EE0");
        }
    }

    [Token(Token = "0x600DAA8")]
    [Address(RVA = "0xBD6330", Offset = "0xBD4D30", VA = "0x180BD6330")]
    public static EEnvironmentUIType Resolve(Profile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DAA8 token=0x600DAA8 RVA=0xBD6330");
    }

    [Token(Token = "0x600DAA9")]
    [Address(RVA = "0xBD6400", Offset = "0xBD4E00", VA = "0x180BD6400")]
    [AsyncStateMachine(typeof(_003CTrySaveAsync_003Ed__1))]
    public static Task<bool> TrySaveAsync(IEftSession session, Profile profile, EEnvironmentUIType environmentUiType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DAA9 token=0x600DAA9 RVA=0xBD6400");
    }

    [Token(Token = "0x600DAAA")]
    [Address(RVA = "0xBD6600", Offset = "0xBD5000", VA = "0x180BD6600")]
    private static bool TryGetAvailableById(Profile profile, MongoID itemId, out CustomizationEnvironmentUI environment)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DAAA token=0x600DAAA RVA=0xBD6600");
    }

    [Token(Token = "0x600DAAB")]
    [Address(RVA = "0xBD68C0", Offset = "0xBD52C0", VA = "0x180BD68C0")]
    private static bool TryGetAvailableByType(
        Profile profile,
        EEnvironmentUIType environmentUiType,
        out CustomizationEnvironmentUI environment
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DAAB token=0x600DAAB RVA=0xBD68C0");
    }
}
