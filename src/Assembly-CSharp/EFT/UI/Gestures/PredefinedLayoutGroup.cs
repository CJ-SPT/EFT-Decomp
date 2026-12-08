// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Gestures;

[Token(Token = "0x2003FA7")]
[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
public sealed class PredefinedLayoutGroup : LayoutGroup
{
    [Serializable]
    [Token(Token = "0x2003FA8")]
    private class SpecialAlignmentNode
    {
        [Token(Token = "0x4014A65")]
        [FieldOffset(Offset = "0x10")]
        public int ItemId;

        [Token(Token = "0x4014A66")]
        [FieldOffset(Offset = "0x14")]
        public EAlignment alignment;

        [Token(Token = "0x60184A0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public SpecialAlignmentNode()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184A0 token=0x60184A0 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2003FA9")]
    private enum EAlignment
    {
        [Token(Token = "0x4014A68")]
        Top,

        [Token(Token = "0x4014A69")]
        Right,

        [Token(Token = "0x4014A6A")]
        Bottom,

        [Token(Token = "0x4014A6B")]
        Left,
    }

    [Token(Token = "0x2003FAA")]
    public interface ICanChangeAlignment
    {
        [Token(Token = "0x60184A1")]
        void AlignToCenter();

        [Token(Token = "0x60184A2")]
        void AlignToLeft();

        [Token(Token = "0x60184A3")]
        void AlignToRight();

        [Token(Token = "0x60184A4")]
        void AlignToTop();

        [Token(Token = "0x60184A5")]
        void AlignToBottom();
    }

    [Token(Token = "0x4014A61")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Vector2 _defaultAnchor;

    [Token(Token = "0x4014A62")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private Vector2[] PositionsToCenter;

    [Token(Token = "0x4014A63")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    private SpecialAlignmentNode[] _specialAlignment;

    [Token(Token = "0x4014A64")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private bool UpdateSideAlignment;

    [Token(Token = "0x6018498")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "29")]
    public override void CalculateLayoutInputVertical()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018498 token=0x6018498 RVA=0x6C2000");
    }

    [Token(Token = "0x6018499")]
    [Address(RVA = "0x18EBA40", Offset = "0x18EA440", VA = "0x1818EBA40", Slot = "37")]
    public override void SetLayoutHorizontal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018499 token=0x6018499 RVA=0x18EBA40");
    }

    [Token(Token = "0x601849A")]
    [Address(RVA = "0x18EBA40", Offset = "0x18EA440", VA = "0x1818EBA40", Slot = "38")]
    public override void SetLayoutVertical()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601849A token=0x601849A RVA=0x18EBA40");
    }

    [Token(Token = "0x601849B")]
    [Address(RVA = "0x18EBA50", Offset = "0x18EA450", VA = "0x1818EBA50")]
    private void UpdateLayout()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601849B token=0x601849B RVA=0x18EBA50");
    }

    [Token(Token = "0x601849C")]
    [Address(RVA = "0x18EC050", Offset = "0x18EAA50", VA = "0x1818EC050")]
    private void UpdateItemAlignment(RectTransform child, Vector2 anchoredPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601849C token=0x601849C RVA=0x18EC050");
    }

    [Token(Token = "0x601849D")]
    [Address(RVA = "0x18EC120", Offset = "0x18EAB20", VA = "0x1818EC120")]
    private bool TrySetSpecialLayout(RectTransform child)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601849D token=0x601849D RVA=0x18EC120");
    }

    [Token(Token = "0x601849E")]
    [Address(RVA = "0x18EC530", Offset = "0x18EAF30", VA = "0x1818EC530")]
    public PredefinedLayoutGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601849E token=0x601849E RVA=0x18EC530");
    }

    [Token(Token = "0x601849F")]
    [Address(RVA = "0x18EC6C0", Offset = "0x18EB0C0", VA = "0x1818EC6C0")]
    static PredefinedLayoutGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601849F token=0x601849F RVA=0x18EC6C0");
    }
}
