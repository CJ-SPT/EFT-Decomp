// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Diz.Binding;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x200366E")]
public class AvailableInteractionState
{
    [Serializable]
    [Token(Token = "0x200366F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40116CD")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40116CE")]
        [FieldOffset(Offset = "0x8")]
        public static Func<InteractionAction, bool> _003C_003E9__4_0;

        [Token(Token = "0x40116CF")]
        [FieldOffset(Offset = "0x10")]
        public static Func<InteractionAction, bool> _003C_003E9__6_0;

        [Token(Token = "0x40116D0")]
        [FieldOffset(Offset = "0x18")]
        public static Func<InteractionAction, bool> _003C_003E9__7_0;

        [Token(Token = "0x6014DA2")]
        [Address(RVA = "0x1424350", Offset = "0x1422D50", VA = "0x181424350")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DA2 token=0x6014DA2 RVA=0x1424350");
        }

        [Token(Token = "0x6014DA3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DA3 token=0x6014DA3 RVA=0x6C2000");
        }

        [Token(Token = "0x6014DA4")]
        [Address(RVA = "0x14243F0", Offset = "0x1422DF0", VA = "0x1814243F0")]
        internal bool _003CInitSelected_003Eb__4_0(InteractionAction x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DA4 token=0x6014DA4 RVA=0x14243F0");
        }

        [Token(Token = "0x6014DA5")]
        [Address(RVA = "0x10BF1D0", Offset = "0x10BDBD0", VA = "0x1810BF1D0")]
        internal bool _003CSelectNextAction_003Eb__6_0(InteractionAction x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DA5 token=0x6014DA5 RVA=0x10BF1D0");
        }

        [Token(Token = "0x6014DA6")]
        [Address(RVA = "0x10BF1D0", Offset = "0x10BDBD0", VA = "0x1810BF1D0")]
        internal bool _003CSelectPreviousAction_003Eb__7_0(InteractionAction x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DA6 token=0x6014DA6 RVA=0x10BF1D0");
        }
    }

    [Token(Token = "0x40116C9")]
    [FieldOffset(Offset = "0x10")]
    public List<InteractionAction> Actions;

    [Token(Token = "0x40116CA")]
    [FieldOffset(Offset = "0x18")]
    public InteractionAction SelectedAction;

    [Token(Token = "0x40116CB")]
    [FieldOffset(Offset = "0x20")]
    public string Error;

    [NonSerialized]
    [Token(Token = "0x40116CC")]
    [FieldOffset(Offset = "0x28")]
    public BindableEvent CurrentActionChanged;

    [Token(Token = "0x6014D9C")]
    [Address(RVA = "0x1423A40", Offset = "0x1422440", VA = "0x181423A40")]
    public void InitSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D9C token=0x6014D9C RVA=0x1423A40");
    }

    [Token(Token = "0x6014D9D")]
    [Address(RVA = "0x1423C50", Offset = "0x1422650", VA = "0x181423C50")]
    public void DefaultSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D9D token=0x6014D9D RVA=0x1423C50");
    }

    [Token(Token = "0x6014D9E")]
    [Address(RVA = "0x1423C60", Offset = "0x1422660", VA = "0x181423C60")]
    public void SelectNextAction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D9E token=0x6014D9E RVA=0x1423C60");
    }

    [Token(Token = "0x6014D9F")]
    [Address(RVA = "0x1423EF0", Offset = "0x14228F0", VA = "0x181423EF0")]
    public void SelectPreviousAction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D9F token=0x6014D9F RVA=0x1423EF0");
    }

    [Token(Token = "0x6014DA0")]
    [Address(RVA = "0x1424180", Offset = "0x1422B80", VA = "0x181424180")]
    public void SelectAction(InteractionAction action)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DA0 token=0x6014DA0 RVA=0x1424180");
    }

    [Token(Token = "0x6014DA1")]
    [Address(RVA = "0x1424210", Offset = "0x1422C10", VA = "0x181424210")]
    public AvailableInteractionState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DA1 token=0x6014DA1 RVA=0x1424210");
    }
}
