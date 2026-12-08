// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using Sirenix.OdinInspector;
using UnityEngine;

namespace EFT.InputSystem;

[Token(Token = "0x2002346")]
public abstract class InputNodeAbstract : SerializedMonoBehaviour
{
    [Token(Token = "0x400CA91")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    protected List<InputNode> _children;

    [Token(Token = "0x400CA92")]
    [FieldOffset(Offset = "0x68")]
    private readonly List<InputNode> _childrenCache;

    [Token(Token = "0x600E11C")]
    [Address(RVA = "0xC76B70", Offset = "0xC75570", VA = "0x180C76B70")]
    public void CheckDuplicateChildren()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E11C token=0x600E11C RVA=0xC76B70");
    }

    [Token(Token = "0x600E11D")]
    [Address(RVA = "0xC76D10", Offset = "0xC75710", VA = "0x180C76D10", Slot = "10")]
    protected virtual void TranslateInput(List<ECommand> commands, ref float[] axes, ref ECursorResult shouldLockCursor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E11D token=0x600E11D RVA=0xC76D10");
    }

    [Token(Token = "0x600E11E")]
    [Address(RVA = "0xC76D20", Offset = "0xC75720", VA = "0x180C76D20")]
    protected void TranslateChildrenInput(List<ECommand> commands, ref float[] axes, ref ECursorResult shouldLockCursor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E11E token=0x600E11E RVA=0xC76D20");
    }

    [Token(Token = "0x600E11F")]
    [Address(RVA = "0xC77120", Offset = "0xC75B20", VA = "0x180C77120")]
    protected InputNodeAbstract()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E11F token=0x600E11F RVA=0xC77120");
    }
}
