// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Dialogs;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003D02")]
[UsedImplicitly]
public sealed class TraderDialogHistoryView : UIElement
{
    [Token(Token = "0x2003D03")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass10_0
    {
        [Token(Token = "0x4013B37")]
        [FieldOffset(Offset = "0x10")]
        public TraderDialogBubble bubble;

        [Token(Token = "0x4013B38")]
        [FieldOffset(Offset = "0x18")]
        public Queue<TraderDialogBubble> pool;

        [Token(Token = "0x601730D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass10_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601730D token=0x601730D RVA=0x6C2000");
        }

        [Token(Token = "0x601730E")]
        [Address(RVA = "0x17841C0", Offset = "0x1782BC0", VA = "0x1817841C0")]
        internal void _003CDrawNewLine_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601730E token=0x601730E RVA=0x17841C0");
        }
    }

    [Token(Token = "0x4013B2F")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private TraderDialogBubble _traderBubbleTemplate;

    [Token(Token = "0x4013B30")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private TraderDialogBubble _playerBubbleTemplate;

    [Token(Token = "0x4013B31")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private RectTransform _container;

    [Token(Token = "0x4013B32")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Scrollbar _scrollBar;

    [Token(Token = "0x4013B33")]
    [FieldOffset(Offset = "0x90")]
    private TraderDialogHistory _history;

    [Token(Token = "0x4013B34")]
    [FieldOffset(Offset = "0x98")]
    private readonly Queue<TraderDialogBubble> _traderBubbles;

    [Token(Token = "0x4013B35")]
    [FieldOffset(Offset = "0xA0")]
    private readonly Queue<TraderDialogBubble> _playerBubbles;

    [Token(Token = "0x4013B36")]
    [FieldOffset(Offset = "0xA8")]
    private readonly CompositeDisposable _bubblesDisposable;

    [Token(Token = "0x6017308")]
    [Address(RVA = "0x1783300", Offset = "0x1781D00", VA = "0x181783300")]
    public void Show(TraderDialogHistory history)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017308 token=0x6017308 RVA=0x1783300");
    }

    [Token(Token = "0x6017309")]
    [Address(RVA = "0x17835C0", Offset = "0x1781FC0", VA = "0x1817835C0")]
    private void Redraw()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017309 token=0x6017309 RVA=0x17835C0");
    }

    [Token(Token = "0x601730A")]
    [Address(RVA = "0x1783830", Offset = "0x1782230", VA = "0x181783830")]
    private void DrawNewLine(TraderDialogHistory.DialogHistoryLine line)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601730A token=0x601730A RVA=0x1783830");
    }

    [Token(Token = "0x601730B")]
    [Address(RVA = "0x1783E40", Offset = "0x1782840", VA = "0x181783E40")]
    public TraderDialogHistoryView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601730B token=0x601730B RVA=0x1783E40");
    }

    [Token(Token = "0x601730C")]
    [Address(RVA = "0x1784050", Offset = "0x1782A50", VA = "0x181784050")]
    [CompilerGenerated]
    private void _003CShow_003Eb__8_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601730C token=0x601730C RVA=0x1784050");
    }
}
