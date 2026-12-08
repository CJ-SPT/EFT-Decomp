// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003C6A")]
public sealed class NetworkImageView : UIElement
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003C6B")]
    [CompilerGenerated]
    private struct _003CShow_003Ed__6 : IAsyncStateMachine
    {
        [Token(Token = "0x401385D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401385E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x401385F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public NetworkImageView _003C_003E4__this;

        [Token(Token = "0x4013860")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string url;

        [Token(Token = "0x4013861")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public IImageLoader imageLoader;

        [Token(Token = "0x4013862")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x4013863")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private int _003CrequestVersion_003E5__2;

        [Token(Token = "0x4013864")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<Sprite> _003C_003Eu__1;

        [Token(Token = "0x6016F93")]
        [Address(RVA = "0x1749B40", Offset = "0x1748540", VA = "0x181749B40", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F93 token=0x6016F93 RVA=0x1749B40");
        }

        [Token(Token = "0x6016F94")]
        [Address(RVA = "0x174A0E0", Offset = "0x1748AE0", VA = "0x18174A0E0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F94 token=0x6016F94 RVA=0x174A0E0");
        }
    }

    [Token(Token = "0x4013859")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Image _image;

    [Token(Token = "0x401385A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private GameObject _loader;

    [Token(Token = "0x401385B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Sprite _fallbackSprite;

    [Token(Token = "0x401385C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private int _requestVersion;

    [Token(Token = "0x6016F89")]
    [Address(RVA = "0x1749380", Offset = "0x1747D80", VA = "0x181749380")]
    public void Show(Sprite sprite)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F89 token=0x6016F89 RVA=0x1749380");
    }

    [Token(Token = "0x6016F8A")]
    [Address(RVA = "0x17493E0", Offset = "0x1747DE0", VA = "0x1817493E0")]
    public Task Show(string url, IImageLoader imageLoader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F8A token=0x6016F8A RVA=0x17493E0");
    }

    [Token(Token = "0x6016F8B")]
    [Address(RVA = "0x1749440", Offset = "0x1747E40", VA = "0x181749440")]
    [AsyncStateMachine(typeof(_003CShow_003Ed__6))]
    public Task Show(string url, IImageLoader imageLoader, CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F8B token=0x6016F8B RVA=0x1749440");
    }

    [Token(Token = "0x6016F8C")]
    [Address(RVA = "0x1749710", Offset = "0x1748110", VA = "0x181749710")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F8C token=0x6016F8C RVA=0x1749710");
    }

    [Token(Token = "0x6016F8D")]
    [Address(RVA = "0x1749740", Offset = "0x1748140", VA = "0x181749740", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F8D token=0x6016F8D RVA=0x1749740");
    }

    [Token(Token = "0x6016F8E")]
    [Address(RVA = "0x1749790", Offset = "0x1748190", VA = "0x181749790")]
    private void ShowFallback()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F8E token=0x6016F8E RVA=0x1749790");
    }

    [Token(Token = "0x6016F8F")]
    [Address(RVA = "0x17497A0", Offset = "0x17481A0", VA = "0x1817497A0")]
    private void SetSpriteOrFallback(Sprite sprite)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F8F token=0x6016F8F RVA=0x17497A0");
    }

    [Token(Token = "0x6016F90")]
    [Address(RVA = "0x1749890", Offset = "0x1748290", VA = "0x181749890")]
    private void SetLoaderState(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F90 token=0x6016F90 RVA=0x1749890");
    }

    [Token(Token = "0x6016F91")]
    [Address(RVA = "0x1749990", Offset = "0x1748390", VA = "0x181749990")]
    private void SetImageState(Sprite sprite)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F91 token=0x6016F91 RVA=0x1749990");
    }

    [Token(Token = "0x6016F92")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public NetworkImageView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F92 token=0x6016F92 RVA=0xBD6320");
    }
}
