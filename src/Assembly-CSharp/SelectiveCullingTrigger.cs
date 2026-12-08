// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000EDD")]
[ExecuteInEditMode]
public class SelectiveCullingTrigger : DisablerCullingObject
{
    [Token(Token = "0x4005C4B")]
    [FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private Color _childGizmosColor;

    [Token(Token = "0x4005C4C")]
    [FieldOffset(Offset = "0x108")]
    [SerializeField]
    private List<SelectiveCullingTrigger> _childs;

    [Token(Token = "0x4005C4D")]
    [FieldOffset(Offset = "0x110")]
    private List<SelectiveCullingTrigger> _enteredParents;

    [Token(Token = "0x17000F97")]
    public override bool HasEntered
    {
        [Token(Token = "0x6006516")]
        [Address(RVA = "0x208B7F0", Offset = "0x208A1F0", VA = "0x18208B7F0", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006516 token=0x6006516 RVA=0x208B7F0"); }
    }

    [Token(Token = "0x17000F98")]
    public bool HasEnteredSelfOnly
    {
        [Token(Token = "0x6006517")]
        [Address(RVA = "0x2087E50", Offset = "0x2086850", VA = "0x182087E50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006517 token=0x6006517 RVA=0x2087E50"); }
    }

    [Token(Token = "0x6006518")]
    [Address(RVA = "0x208B880", Offset = "0x208A280", VA = "0x18208B880", Slot = "19")]
    public override void NullClean()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006518 token=0x6006518 RVA=0x208B880");
    }

    [Token(Token = "0x6006519")]
    [Address(RVA = "0x208BA70", Offset = "0x208A470", VA = "0x18208BA70")]
    public void OnParentEnter(SelectiveCullingTrigger parent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006519 token=0x6006519 RVA=0x208BA70");
    }

    [Token(Token = "0x600651A")]
    [Address(RVA = "0x208BB40", Offset = "0x208A540", VA = "0x18208BB40")]
    public void OnParentExit(SelectiveCullingTrigger parent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600651A token=0x600651A RVA=0x208BB40");
    }

    [Token(Token = "0x600651B")]
    [Address(RVA = "0x208BBD0", Offset = "0x208A5D0", VA = "0x18208BBD0", Slot = "15")]
    protected override void OnSpectatorTriggerStateReset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600651B token=0x600651B RVA=0x208BBD0");
    }

    [Token(Token = "0x600651C")]
    [Address(RVA = "0x208BC40", Offset = "0x208A640", VA = "0x18208BC40", Slot = "18")]
    protected override void UpdateComponentsStatusOnUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600651C token=0x600651C RVA=0x208BC40");
    }

    [Token(Token = "0x600651D")]
    [Address(RVA = "0x208BE20", Offset = "0x208A820", VA = "0x18208BE20")]
    public SelectiveCullingTrigger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600651D token=0x600651D RVA=0x208BE20");
    }
}
