// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003CE2")]
public static class VisualExtensions
{
    [Token(Token = "0x2003CE3")]
    private sealed class CanvasGroupBlocker : IDisposable
    {
        [Token(Token = "0x4013AA3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private CanvasGroup _canvasGroup;

        [Token(Token = "0x4013AA4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private readonly float _alpha;

        [Token(Token = "0x4013AA5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        private readonly bool _blocksRaycasts;

        [Token(Token = "0x4013AA6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1D")]
        private readonly bool _interactable;

        [Token(Token = "0x6017283")]
        [Address(RVA = "0x1776E80", Offset = "0x1775880", VA = "0x181776E80")]
        public CanvasGroupBlocker(CanvasGroup canvasGroup, [Optional] float? alpha)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017283 token=0x6017283 RVA=0x1776E80");
        }

        [Token(Token = "0x6017284")]
        [Address(RVA = "0x1777120", Offset = "0x1775B20", VA = "0x181777120", Slot = "4")]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017284 token=0x6017284 RVA=0x1777120");
        }
    }

    [Token(Token = "0x2003CE4")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass2_0
    {
        [Token(Token = "0x4013AA7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public CanvasGroup group;

        [Token(Token = "0x4013AA8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public bool status;

        [Token(Token = "0x4013AA9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Action callback;

        [Token(Token = "0x6017285")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass2_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017285 token=0x6017285 RVA=0x6C2000");
        }

        [Token(Token = "0x6017286")]
        [Address(RVA = "0x1777290", Offset = "0x1775C90", VA = "0x181777290")]
        internal void _003CSoftChange_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017286 token=0x6017286 RVA=0x1777290");
        }
    }

    [Token(Token = "0x2003CE5")]
    [CompilerGenerated]
    private sealed class _003CCo_ChangeCanvasGroupAlpha_003Ed__3 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4013AAA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4013AAB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4013AAC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CanvasGroup group;

        [Token(Token = "0x4013AAD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Action callback;

        [Token(Token = "0x4013AAE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public float startingAlpha;

        [Token(Token = "0x4013AAF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
        public float step;

        [Token(Token = "0x4013AB0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public float to;

        [Token(Token = "0x17003AC1")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x601728A")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601728A token=0x601728A RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003AC2")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x601728C")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601728C token=0x601728C RVA=0x765DD0"); }
        }

        [Token(Token = "0x6017287")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CCo_ChangeCanvasGroupAlpha_003Ed__3(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017287 token=0x6017287 RVA=0x6C2010");
        }

        [Token(Token = "0x6017288")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017288 token=0x6017288 RVA=0x6C2000");
        }

        [Token(Token = "0x6017289")]
        [Address(RVA = "0x17772F0", Offset = "0x1775CF0", VA = "0x1817772F0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017289 token=0x6017289 RVA=0x17772F0");
        }

        [Token(Token = "0x601728B")]
        [Address(RVA = "0x1777580", Offset = "0x1775F80", VA = "0x181777580", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601728B token=0x601728B RVA=0x1777580");
        }
    }

    [Token(Token = "0x2003CE6")]
    [CompilerGenerated]
    private sealed class _003CCo_ChangeColorTemporary_003Ed__5 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4013AB1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4013AB2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4013AB3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Graphic text;

        [Token(Token = "0x4013AB4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Color from;

        [Token(Token = "0x4013AB5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public Color to;

        [Token(Token = "0x4013AB6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public float duration;

        [Token(Token = "0x4013AB7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public Action callback;

        [Token(Token = "0x4013AB8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private float _003Ctime_003E5__2;

        [Token(Token = "0x17003AC3")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6017290")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017290 token=0x6017290 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003AC4")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6017292")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017292 token=0x6017292 RVA=0x765DD0"); }
        }

        [Token(Token = "0x601728D")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CCo_ChangeColorTemporary_003Ed__5(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601728D token=0x601728D RVA=0x6C2010");
        }

        [Token(Token = "0x601728E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601728E token=0x601728E RVA=0x6C2000");
        }

        [Token(Token = "0x601728F")]
        [Address(RVA = "0x17775C0", Offset = "0x1775FC0", VA = "0x1817775C0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601728F token=0x601728F RVA=0x17775C0");
        }

        [Token(Token = "0x6017291")]
        [Address(RVA = "0x17777A0", Offset = "0x17761A0", VA = "0x1817777A0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017291 token=0x6017291 RVA=0x17777A0");
        }
    }

    [Token(Token = "0x601727E")]
    [Address(RVA = "0x1776700", Offset = "0x1775100", VA = "0x181776700")]
    public static IDisposable Block(this CanvasGroup canvasGroup, [Optional] float? alpha)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601727E token=0x601727E RVA=0x1776700");
    }

    [Token(Token = "0x601727F")]
    [Address(RVA = "0x1776770", Offset = "0x1775170", VA = "0x181776770")]
    public static void SoftChange(
        this CanvasGroup group,
        bool status,
        ref Coroutine coroutine,
        [Optional] Action callback,
        float speed = 4f
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601727F token=0x601727F RVA=0x1776770");
    }

    [Token(Token = "0x6017280")]
    [Address(RVA = "0x1776BF0", Offset = "0x17755F0", VA = "0x181776BF0")]
    [IteratorStateMachine(typeof(_003CCo_ChangeCanvasGroupAlpha_003Ed__3))]
    private static IEnumerator Co_ChangeCanvasGroupAlpha(
        this CanvasGroup group,
        float startingAlpha,
        float to,
        float step,
        [Optional] Action callback
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017280 token=0x6017280 RVA=0x1776BF0");
    }

    [Token(Token = "0x6017281")]
    [Address(RVA = "0x14A1E70", Offset = "0x14A0870", VA = "0x1814A1E70")]
    public static void ChangeImageAlpha(this Image image, float alpha)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017281 token=0x6017281 RVA=0x14A1E70");
    }

    [Token(Token = "0x6017282")]
    [Address(RVA = "0x1776D40", Offset = "0x1775740", VA = "0x181776D40")]
    [IteratorStateMachine(typeof(_003CCo_ChangeColorTemporary_003Ed__5))]
    public static IEnumerator Co_ChangeColorTemporary(this Graphic text, float duration, Color from, Color to, [Optional] Action callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017282 token=0x6017282 RVA=0x1776D40");
    }
}
