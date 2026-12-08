// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.AssetsManager;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2002201")]
public class PhraseTestScene : MonoBehaviour
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002202")]
    [CompilerGenerated]
    private struct _003CPreloadBundles_003Ed__4 : IAsyncStateMachine
    {
        [Token(Token = "0x400C384")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400C385")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400C386")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private TasksExtensions.OperationAwaiter _003C_003Eu__1;

        [Token(Token = "0x400C387")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x600DAFF")]
        [Address(RVA = "0xBDA6A0", Offset = "0xBD90A0", VA = "0x180BDA6A0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DAFF token=0x600DAFF RVA=0xBDA6A0");
        }

        [Token(Token = "0x600DB00")]
        [Address(RVA = "0xBDACA0", Offset = "0xBD96A0", VA = "0x180BDACA0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB00 token=0x600DB00 RVA=0xBDACA0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002203")]
    [CompilerGenerated]
    private struct _003CRun_003Ed__3 : IAsyncStateMachine
    {
        [Token(Token = "0x400C388")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400C389")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400C38A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public PhraseTestScene _003C_003E4__this;

        [Token(Token = "0x400C38B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TasksExtensions.OperationAwaiter<IAssetsManager> _003C_003Eu__1;

        [Token(Token = "0x400C38C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x600DB01")]
        [Address(RVA = "0xBDAD00", Offset = "0xBD9700", VA = "0x180BDAD00", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB01 token=0x600DB01 RVA=0xBDAD00");
        }

        [Token(Token = "0x600DB02")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB02 token=0x600DB02 RVA=0x9C8840");
        }
    }

    [Token(Token = "0x400C382")]
    private const string BEAR_SASHA_PHRASE_BUNDLE = "assets/content/audio/prefabs/phrases/bear/bearsashaphrasesounds.bundle";

    [Token(Token = "0x400C383")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Camera _camera;

    [Token(Token = "0x600DAFB")]
    [Address(RVA = "0xBDA3A0", Offset = "0xBD8DA0", VA = "0x180BDA3A0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DAFB token=0x600DAFB RVA=0xBDA3A0");
    }

    [Token(Token = "0x600DAFC")]
    [Address(RVA = "0xBDA3A0", Offset = "0xBD8DA0", VA = "0x180BDA3A0")]
    [AsyncStateMachine(typeof(_003CRun_003Ed__3))]
    private void Run()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DAFC token=0x600DAFC RVA=0xBDA3A0");
    }

    [Token(Token = "0x600DAFD")]
    [Address(RVA = "0xBDA560", Offset = "0xBD8F60", VA = "0x180BDA560")]
    [AsyncStateMachine(typeof(_003CPreloadBundles_003Ed__4))]
    private Task PreloadBundles()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DAFD token=0x600DAFD RVA=0xBDA560");
    }

    [Token(Token = "0x600DAFE")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public PhraseTestScene()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DAFE token=0x600DAFE RVA=0x6C3700");
    }
}
