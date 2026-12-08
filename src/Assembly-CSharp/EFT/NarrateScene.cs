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

[Token(Token = "0x200205E")]
public class NarrateScene
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200205F")]
    [CompilerGenerated]
    private struct _003CLoad_003Ed__5 : IAsyncStateMachine
    {
        [Token(Token = "0x400BBD0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BBD1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400BBD2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public NarrateScene _003C_003E4__this;

        [Token(Token = "0x400BBD3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600D0CC")]
        [Address(RVA = "0xB19340", Offset = "0xB17D40", VA = "0x180B19340", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0CC token=0x600D0CC RVA=0xB19340");
        }

        [Token(Token = "0x600D0CD")]
        [Address(RVA = "0xB19550", Offset = "0xB17F50", VA = "0x180B19550", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0CD token=0x600D0CD RVA=0xB19550");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002060")]
    [CompilerGenerated]
    private struct _003CUnload_003Ed__6 : IAsyncStateMachine
    {
        [Token(Token = "0x400BBD4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BBD5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400BBD6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public NarrateScene _003C_003E4__this;

        [Token(Token = "0x400BBD7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600D0CE")]
        [Address(RVA = "0xB195B0", Offset = "0xB17FB0", VA = "0x180B195B0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0CE token=0x600D0CE RVA=0xB195B0");
        }

        [Token(Token = "0x600D0CF")]
        [Address(RVA = "0xB197B0", Offset = "0xB181B0", VA = "0x180B197B0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0CF token=0x600D0CF RVA=0xB197B0");
        }
    }

    [Token(Token = "0x400BBCE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly string _sceneName;

    [Token(Token = "0x400BBCF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly HashSet<string> _currentScenes;

    [Token(Token = "0x600D0C6")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public NarrateScene(string sceneName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0C6 token=0x600D0C6 RVA=0x700780");
    }

    [Token(Token = "0x600D0C7")]
    [Address(RVA = "0xB18CC0", Offset = "0xB176C0", VA = "0x180B18CC0")]
    public static void CacheCurrentScenes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0C7 token=0x600D0C7 RVA=0xB18CC0");
    }

    [Token(Token = "0x600D0C8")]
    [Address(RVA = "0xB18E70", Offset = "0xB17870", VA = "0x180B18E70")]
    private bool IsLoaded()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0C8 token=0x600D0C8 RVA=0xB18E70");
    }

    [Token(Token = "0x600D0C9")]
    [Address(RVA = "0xB18F00", Offset = "0xB17900", VA = "0x180B18F00")]
    [AsyncStateMachine(typeof(_003CLoad_003Ed__5))]
    public Task Load()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0C9 token=0x600D0C9 RVA=0xB18F00");
    }

    [Token(Token = "0x600D0CA")]
    [Address(RVA = "0xB190B0", Offset = "0xB17AB0", VA = "0x180B190B0")]
    [AsyncStateMachine(typeof(_003CUnload_003Ed__6))]
    public Task Unload()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0CA token=0x600D0CA RVA=0xB190B0");
    }

    [Token(Token = "0x600D0CB")]
    [Address(RVA = "0xB19260", Offset = "0xB17C60", VA = "0x180B19260")]
    static NarrateScene()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0CB token=0x600D0CB RVA=0xB19260");
    }
}
