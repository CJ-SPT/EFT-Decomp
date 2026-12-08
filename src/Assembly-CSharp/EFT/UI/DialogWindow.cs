// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InputSystem;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003CBF")]
public abstract class DialogWindow<TContext> : Window<TContext>
    where TContext : DialogWindowContext, new()
{
    [Token(Token = "0x2003CC0")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass20_0
    {
        [Token(Token = "0x40139DD")]
        [FieldOffset(Offset = "0x0")]
        public TContext windowContext;

        [Token(Token = "0x40139DE")]
        [FieldOffset(Offset = "0x0")]
        public DialogWindow<TContext> _003C_003E4__this;

        [Token(Token = "0x6017172")]
        public _003C_003Ec__DisplayClass20_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017172 token=0x6017172 RVA=unavailable");
        }

        [Token(Token = "0x6017173")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017173 token=0x6017173 RVA=unavailable");
        }

        [Token(Token = "0x6017174")]
        internal void _003CShow_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017174 token=0x6017174 RVA=unavailable");
        }
    }

    [Token(Token = "0x40139D5")]
    private const int OK_BUTTON_TEXT_SIZE = 24;

    [Token(Token = "0x40139D6")]
    private const string OK_BUTTON_TEXT = "OK";

    [Token(Token = "0x40139D7")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    protected DefaultUIButton _acceptButton;

    [Token(Token = "0x40139D8")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private DefaultUIButton _cancelButton;

    [Token(Token = "0x40139D9")]
    [FieldOffset(Offset = "0x0")]
    private string _defaultOkText;

    [Token(Token = "0x40139DA")]
    [FieldOffset(Offset = "0x0")]
    private int _defaultOkSize;

    [Token(Token = "0x40139DB")]
    [FieldOffset(Offset = "0x0")]
    private bool _availableToAccept;

    [Token(Token = "0x40139DC")]
    [FieldOffset(Offset = "0x0")]
    private bool _exitActsAsAccept;

    [Token(Token = "0x17003A9F")]
    protected virtual bool CloseOnAccept
    {
        [Token(Token = "0x601715F")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601715F token=0x601715F RVA=unavailable"); }
    }

    [Token(Token = "0x17003AA0")]
    protected override bool IsModal
    {
        [Token(Token = "0x6017160")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017160 token=0x6017160 RVA=unavailable"); }
    }

    [Token(Token = "0x17003AA1")]
    protected override bool ShowOnTop
    {
        [Token(Token = "0x6017161")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017161 token=0x6017161 RVA=unavailable"); }
    }

    [Token(Token = "0x17003AA2")]
    protected DefaultUIButton AcceptButton
    {
        [Token(Token = "0x6017162")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017162 token=0x6017162 RVA=unavailable"); }
    }

    [Token(Token = "0x17003AA3")]
    protected DefaultUIButton CancelButton
    {
        [Token(Token = "0x6017163")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017163 token=0x6017163 RVA=unavailable"); }
    }

    [Token(Token = "0x17003AA4")]
    protected virtual bool ShowInCenter
    {
        [Token(Token = "0x6017164")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017164 token=0x6017164 RVA=unavailable"); }
    }

    [Token(Token = "0x6017165")]
    protected TContext Show(string title, bool showCloseButton, bool exitActsAsAccept = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017165 token=0x6017165 RVA=unavailable");
    }

    [Token(Token = "0x6017166")]
    protected override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017166 token=0x6017166 RVA=unavailable");
    }

    [Token(Token = "0x6017167")]
    protected virtual void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017167 token=0x6017167 RVA=unavailable");
    }

    [Token(Token = "0x6017168")]
    protected virtual void SetAcceptActive(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017168 token=0x6017168 RVA=unavailable");
    }

    [Token(Token = "0x6017169")]
    protected virtual void Accept()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017169 token=0x6017169 RVA=unavailable");
    }

    [Token(Token = "0x601716A")]
    public virtual void Decline()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601716A token=0x601716A RVA=unavailable");
    }

    [Token(Token = "0x601716B")]
    protected void CloseSilent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601716B token=0x601716B RVA=unavailable");
    }

    [Token(Token = "0x601716C")]
    private void Close(ECloseState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601716C token=0x601716C RVA=unavailable");
    }

    [Token(Token = "0x601716D")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601716D token=0x601716D RVA=unavailable");
    }

    [Token(Token = "0x601716E")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601716E token=0x601716E RVA=unavailable");
    }

    [Token(Token = "0x601716F")]
    protected override void TranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601716F token=0x601716F RVA=unavailable");
    }

    [Token(Token = "0x6017170")]
    protected override ECursorResult ShouldLockCursor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017170 token=0x6017170 RVA=unavailable");
    }

    [Token(Token = "0x6017171")]
    protected DialogWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017171 token=0x6017171 RVA=unavailable");
    }
}
