// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x20020AB")]
public static class LocalizationLoader
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20020AC")]
    [CompilerGenerated]
    private struct _003CLoadLocale_003Ed__1 : IAsyncStateMachine
    {
        [Token(Token = "0x400BD26")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BD27")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400BD28")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public string locale;

        [Token(Token = "0x400BD29")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Func<string, Task<Dictionary<string, string>>> load;

        [Token(Token = "0x400BD2A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<Dictionary<string, string>> _003C_003Eu__1;

        [Token(Token = "0x600D307")]
        [Address(RVA = "0xB359E0", Offset = "0xB343E0", VA = "0x180B359E0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D307 token=0x600D307 RVA=0xB359E0");
        }

        [Token(Token = "0x600D308")]
        [Address(RVA = "0xB35D90", Offset = "0xB34790", VA = "0x180B35D90", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D308 token=0x600D308 RVA=0xB35D90");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20020AD")]
    [CompilerGenerated]
    private struct _003CLoadMainMenuLocale_003Ed__0 : IAsyncStateMachine
    {
        [Token(Token = "0x400BD2B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BD2C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400BD2D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public string locale;

        [Token(Token = "0x400BD2E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Func<string, Task<BackendMenuLocale>> load;

        [Token(Token = "0x400BD2F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<BackendMenuLocale> _003C_003Eu__1;

        [Token(Token = "0x600D309")]
        [Address(RVA = "0xB35DF0", Offset = "0xB347F0", VA = "0x180B35DF0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D309 token=0x600D309 RVA=0xB35DF0");
        }

        [Token(Token = "0x600D30A")]
        [Address(RVA = "0xB36310", Offset = "0xB34D10", VA = "0x180B36310", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D30A token=0x600D30A RVA=0xB36310");
        }
    }

    [Token(Token = "0x600D304")]
    [Address(RVA = "0xB35540", Offset = "0xB33F40", VA = "0x180B35540")]
    [AsyncStateMachine(typeof(_003CLoadMainMenuLocale_003Ed__0))]
    public static Task LoadMainMenuLocale(string locale, Func<string, Task<BackendMenuLocale>> load)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D304 token=0x600D304 RVA=0xB35540");
    }

    [Token(Token = "0x600D305")]
    [Address(RVA = "0xB35740", Offset = "0xB34140", VA = "0x180B35740")]
    [AsyncStateMachine(typeof(_003CLoadLocale_003Ed__1))]
    public static Task LoadLocale(string locale, Func<string, Task<Dictionary<string, string>>> load)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D305 token=0x600D305 RVA=0xB35740");
    }

    [Token(Token = "0x600D306")]
    [Address(RVA = "0xB35940", Offset = "0xB34340", VA = "0x180B35940")]
    private static string NormalizeLocale(string locale)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D306 token=0x600D306 RVA=0xB35940");
    }
}
