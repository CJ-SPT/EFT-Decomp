// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InputSystem;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI.Screens;

[Token(Token = "0x2003DCC")]
public abstract class UIScreen : UIInputNode
{
    [Token(Token = "0x2003DCD")]
    private sealed class UIScreenLogger : AbstractLogger
    {
        [Token(Token = "0x4013F38")]
        [FieldOffset(Offset = "0x0")]
        private static UIScreenLogger _instance;

        [Token(Token = "0x17003B69")]
        public static UIScreenLogger Instance
        {
            [Token(Token = "0x60177AD")]
            [Address(RVA = "0x17C9AE0", Offset = "0x17C84E0", VA = "0x1817C9AE0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177AD token=0x60177AD RVA=0x17C9AE0"); }
        }

        [Token(Token = "0x60177AE")]
        [Address(RVA = "0x17C9C20", Offset = "0x17C8620", VA = "0x1817C9C20")]
        private UIScreenLogger()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177AE token=0x60177AE RVA=0x17C9C20");
        }
    }

    [Token(Token = "0x2003DCE")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass8_0
    {
        [Token(Token = "0x4013F39")]
        [FieldOffset(Offset = "0x10")]
        public UIScreen _003C_003E4__this;

        [Token(Token = "0x4013F3A")]
        [FieldOffset(Offset = "0x18")]
        public Action callback;

        [Token(Token = "0x60177AF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass8_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177AF token=0x60177AF RVA=0x6C2000");
        }

        [Token(Token = "0x60177B0")]
        [Address(RVA = "0x17C9CA0", Offset = "0x17C86A0", VA = "0x1817C9CA0")]
        internal void _003CSoftShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177B0 token=0x60177B0 RVA=0x17C9CA0");
        }
    }

    [Token(Token = "0x2003DCF")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass9_0
    {
        [Token(Token = "0x4013F3B")]
        [FieldOffset(Offset = "0x10")]
        public UIScreen _003C_003E4__this;

        [Token(Token = "0x4013F3C")]
        [FieldOffset(Offset = "0x18")]
        public Action callback;

        [Token(Token = "0x60177B1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass9_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177B1 token=0x60177B1 RVA=0x6C2000");
        }

        [Token(Token = "0x60177B2")]
        [Address(RVA = "0x17C9D30", Offset = "0x17C8730", VA = "0x1817C9D30")]
        internal void _003CSoftHide_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177B2 token=0x60177B2 RVA=0x17C9D30");
        }
    }

    [Token(Token = "0x4013F36")]
    [FieldOffset(Offset = "0x80")]
    private Coroutine _showCoroutine;

    [Token(Token = "0x4013F37")]
    [FieldOffset(Offset = "0x88")]
    private Coroutine _hideCoroutine;

    [Token(Token = "0x17003B67")]
    private UIScreenLogger Logger
    {
        [Token(Token = "0x60177A1")]
        [Address(RVA = "0x17C8EB0", Offset = "0x17C78B0", VA = "0x1817C8EB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177A1 token=0x60177A1 RVA=0x17C8EB0"); }
    }

    [Token(Token = "0x17003B68")]
    protected CanvasGroup CanvasGroup
    {
        [Token(Token = "0x60177A2")]
        [Address(RVA = "0x17C8FF0", Offset = "0x17C79F0", VA = "0x1817C8FF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177A2 token=0x60177A2 RVA=0x17C8FF0"); }
    }

    [Token(Token = "0x60177A3")]
    [Address(RVA = "0xBC2B50", Offset = "0xBC1550", VA = "0x180BC2B50", Slot = "24")]
    protected virtual void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177A3 token=0x60177A3 RVA=0xBC2B50");
    }

    [Token(Token = "0x60177A4")]
    [Address(RVA = "0x17C9070", Offset = "0x17C7A70", VA = "0x1817C9070")]
    private void SoftShow(CanvasGroup group, Action callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177A4 token=0x60177A4 RVA=0x17C9070");
    }

    [Token(Token = "0x60177A5")]
    [Address(RVA = "0x17C9220", Offset = "0x17C7C20", VA = "0x1817C9220")]
    protected void SoftHide(CanvasGroup group, Action callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177A5 token=0x60177A5 RVA=0x17C9220");
    }

    [Token(Token = "0x60177A6")]
    [Address(RVA = "0x17C93B0", Offset = "0x17C7DB0", VA = "0x1817C93B0", Slot = "22")]
    public override void ShowGameObject(bool instant = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177A6 token=0x60177A6 RVA=0x17C93B0");
    }

    [Token(Token = "0x60177A7")]
    [Address(RVA = "0x17C9710", Offset = "0x17C8110", VA = "0x1817C9710", Slot = "23")]
    public override void HideGameObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177A7 token=0x60177A7 RVA=0x17C9710");
    }

    [Token(Token = "0x60177A8")]
    [Address(RVA = "0x17C9850", Offset = "0x17C8250", VA = "0x1817C9850", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177A8 token=0x60177A8 RVA=0x17C9850");
    }

    [Token(Token = "0x60177A9")]
    [Address(RVA = "0x142C8A0", Offset = "0x142B2A0", VA = "0x18142C8A0", Slot = "12")]
    protected override void TranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177A9 token=0x60177A9 RVA=0x142C8A0");
    }

    [Token(Token = "0x60177AA")]
    [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "13")]
    protected override ECursorResult ShouldLockCursor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177AA token=0x60177AA RVA=0x90B070");
    }

    [Token(Token = "0x60177AB")]
    [Address(RVA = "0xDC8C00", Offset = "0xDC7600", VA = "0x180DC8C00")]
    protected UIScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177AB token=0x60177AB RVA=0xDC8C00");
    }

    [Token(Token = "0x60177AC")]
    [Address(RVA = "0x17C99D0", Offset = "0x17C83D0", VA = "0x1817C99D0")]
    [CompilerGenerated]
    private void _003CShowGameObject_003Eb__10_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177AC token=0x60177AC RVA=0x17C99D0");
    }
}
