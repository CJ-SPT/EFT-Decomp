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
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x200368B")]
public sealed class RagfairIconsLoader
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200368C")]
    [CompilerGenerated]
    private struct _003CLoadTexture_003Ed__6 : IAsyncStateMachine
    {
        [Token(Token = "0x4011755")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4011756")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4011757")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Dictionary<string, Sprite> cache;

        [Token(Token = "0x4011758")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string url;

        [Token(Token = "0x4011759")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Action<Sprite> callback;

        [Token(Token = "0x401175A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public RagfairIconsLoader _003C_003E4__this;

        [Token(Token = "0x401175B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<Sprite> _003C_003Eu__1;

        [Token(Token = "0x6014E2C")]
        [Address(RVA = "0x142D310", Offset = "0x142BD10", VA = "0x18142D310", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E2C token=0x6014E2C RVA=0x142D310");
        }

        [Token(Token = "0x6014E2D")]
        [Address(RVA = "0x142D790", Offset = "0x142C190", VA = "0x18142D790", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E2D token=0x6014E2D RVA=0x142D790");
        }
    }

    [Token(Token = "0x4011752")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly Dictionary<string, Sprite> _iconsCache;

    [Token(Token = "0x4011753")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly Dictionary<string, Sprite> _avatarsCache;

    [Token(Token = "0x4011754")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly IImageLoader _session;

    [Token(Token = "0x6014E28")]
    [Address(RVA = "0x142CB80", Offset = "0x142B580", VA = "0x18142CB80")]
    public RagfairIconsLoader(IImageLoader session)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E28 token=0x6014E28 RVA=0x142CB80");
    }

    [Token(Token = "0x6014E29")]
    [Address(RVA = "0x142CD30", Offset = "0x142B730", VA = "0x18142CD30")]
    public void GetIcon(string url, Action<Sprite> callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E29 token=0x6014E29 RVA=0x142CD30");
    }

    [Token(Token = "0x6014E2A")]
    [Address(RVA = "0x142CE10", Offset = "0x142B810", VA = "0x18142CE10")]
    public Task<Sprite> LoadAvatar(string avatar)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E2A token=0x6014E2A RVA=0x142CE10");
    }

    [Token(Token = "0x6014E2B")]
    [Address(RVA = "0x142D040", Offset = "0x142BA40", VA = "0x18142D040")]
    [AsyncStateMachine(typeof(_003CLoadTexture_003Ed__6))]
    private Task LoadTexture(string url, Dictionary<string, Sprite> cache, Action<Sprite> callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E2B token=0x6014E2B RVA=0x142D040");
    }
}
