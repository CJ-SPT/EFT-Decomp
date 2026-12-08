// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003A80")]
public sealed class VoicePreviewSpeaker
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003A81")]
    [CompilerGenerated]
    private struct _003CPlayVoice_003Ed__0 : IAsyncStateMachine
    {
        [Token(Token = "0x4012E37")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4012E38")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<AudioClip> _003C_003Et__builder;

        [Token(Token = "0x4012E39")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public string voiceName;

        [Token(Token = "0x4012E3A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Func<bool> canPlay;

        [Token(Token = "0x4012E3B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public VoicePreviewSpeaker _003C_003E4__this;

        [Token(Token = "0x4012E3C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<TagBank> _003C_003Eu__1;

        [Token(Token = "0x6016569")]
        [Address(RVA = "0x1638CA0", Offset = "0x16376A0", VA = "0x181638CA0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016569 token=0x6016569 RVA=0x1638CA0");
        }

        [Token(Token = "0x601656A")]
        [Address(RVA = "0x16390E0", Offset = "0x1637AE0", VA = "0x1816390E0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601656A token=0x601656A RVA=0x16390E0");
        }
    }

    [Token(Token = "0x6016566")]
    [Address(RVA = "0x16388A0", Offset = "0x16372A0", VA = "0x1816388A0")]
    [AsyncStateMachine(typeof(_003CPlayVoice_003Ed__0))]
    public Task<AudioClip> PlayVoice(string voiceName, [Optional] Func<bool> canPlay)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016566 token=0x6016566 RVA=0x16388A0");
    }

    [Token(Token = "0x6016567")]
    [Address(RVA = "0x1638AE0", Offset = "0x16374E0", VA = "0x181638AE0")]
    private AudioClip Play(TagBank bank)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016567 token=0x6016567 RVA=0x1638AE0");
    }

    [Token(Token = "0x6016568")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public VoicePreviewSpeaker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016568 token=0x6016568 RVA=0x6C2000");
    }
}
