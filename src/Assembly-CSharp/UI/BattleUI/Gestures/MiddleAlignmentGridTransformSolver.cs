// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace UI.BattleUI.Gestures;

[Token(Token = "0x2001001")]
public class MiddleAlignmentGridTransformSolver : BaseTransformSolver
{
    [Token(Token = "0x40063A4")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Transform _rowTemplate;

    [Token(Token = "0x40063A5")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private int _maxItemsInRow;

    [Token(Token = "0x40063A6")]
    [FieldOffset(Offset = "0x30")]
    private readonly List<Transform> _rows;

    [Token(Token = "0x40063A7")]
    [FieldOffset(Offset = "0x38")]
    private int _itemsInLastRow;

    [Token(Token = "0x6006B88")]
    [Address(RVA = "0x21707C0", Offset = "0x216F1C0", VA = "0x1821707C0", Slot = "4")]
    public override void SetChild(Transform child)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B88 token=0x6006B88 RVA=0x21707C0");
    }

    [Token(Token = "0x6006B89")]
    [Address(RVA = "0x2170950", Offset = "0x216F350", VA = "0x182170950", Slot = "5")]
    public override void CleanUp()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B89 token=0x6006B89 RVA=0x2170950");
    }

    [Token(Token = "0x6006B8A")]
    [Address(RVA = "0x2170B60", Offset = "0x216F560", VA = "0x182170B60")]
    private Transform GetOrCreateGestureItemsRow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B8A token=0x6006B8A RVA=0x2170B60");
    }

    [Token(Token = "0x6006B8B")]
    [Address(RVA = "0x2170CE0", Offset = "0x216F6E0", VA = "0x182170CE0")]
    public MiddleAlignmentGridTransformSolver()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B8B token=0x6006B8B RVA=0x2170CE0");
    }
}
