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

[Token(Token = "0x200377B")]
public sealed class SpriteSequencePlayer : SpriteAnimationPlayer
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200377C")]
    [CompilerGenerated]
    private struct _003CPlayAnimation_003Ed__11 : IAsyncStateMachine
    {
        [Token(Token = "0x4011CFE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4011CFF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4011D00")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SpriteSequencePlayer _003C_003E4__this;

        [Token(Token = "0x4011D01")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private int _003CframeDuration_003E5__2;

        [Token(Token = "0x4011D02")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        private int _003CtotalSprites_003E5__3;

        [Token(Token = "0x4011D03")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private CancellationToken _003CcancellationToken_003E5__4;

        [Token(Token = "0x4011D04")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x601544B")]
        [Address(RVA = "0x14A42F0", Offset = "0x14A2CF0", VA = "0x1814A42F0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601544B token=0x601544B RVA=0x14A42F0");
        }

        [Token(Token = "0x601544C")]
        [Address(RVA = "0x14A4830", Offset = "0x14A3230", VA = "0x1814A4830", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601544C token=0x601544C RVA=0x14A4830");
        }
    }

    [Token(Token = "0x4011CF8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Image _image;

    [Token(Token = "0x4011CF9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Sprite[] _hoverSprites;

    [Token(Token = "0x4011CFA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private bool _isHovered;

    [Token(Token = "0x4011CFB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8C")]
    private int _spriteNumber;

    [Token(Token = "0x4011CFC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private Task _animationTask;

    [Token(Token = "0x4011CFD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private Sprite[] _runtimeHoverSprites;

    [Token(Token = "0x17003782")]
    private Sprite[] HoverSprites
    {
        [Token(Token = "0x6015445")]
        [Address(RVA = "0x14A3C10", Offset = "0x14A2610", VA = "0x1814A3C10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015445 token=0x6015445 RVA=0x14A3C10"); }
    }

    [Token(Token = "0x6015446")]
    [Address(RVA = "0x14A3C30", Offset = "0x14A2630", VA = "0x1814A3C30", Slot = "19")]
    public override void SetSprites(Sprite idleSprite, Sprite hoverSprite, [Optional] Sprite[] hoverAnimationSprites)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015446 token=0x6015446 RVA=0x14A3C30");
    }

    [Token(Token = "0x6015447")]
    [Address(RVA = "0x14A3EE0", Offset = "0x14A28E0", VA = "0x1814A3EE0", Slot = "20")]
    public override void OnMouseOver()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015447 token=0x6015447 RVA=0x14A3EE0");
    }

    [Token(Token = "0x6015448")]
    [Address(RVA = "0x14A4010", Offset = "0x14A2A10", VA = "0x1814A4010", Slot = "21")]
    public override void OnMouseExit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015448 token=0x6015448 RVA=0x14A4010");
    }

    [Token(Token = "0x6015449")]
    [Address(RVA = "0x14A4140", Offset = "0x14A2B40", VA = "0x1814A4140")]
    [AsyncStateMachine(typeof(_003CPlayAnimation_003Ed__11))]
    private Task PlayAnimation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015449 token=0x6015449 RVA=0x14A4140");
    }

    [Token(Token = "0x601544A")]
    [Address(RVA = "0x14A1330", Offset = "0x149FD30", VA = "0x1814A1330")]
    public SpriteSequencePlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601544A token=0x601544A RVA=0x14A1330");
    }
}
