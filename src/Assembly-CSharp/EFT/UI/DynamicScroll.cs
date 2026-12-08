// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003BBB")]
public class DynamicScroll : MonoBehaviour
{
    [Token(Token = "0x401347D")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private int _visibleCount;

    [Token(Token = "0x401347E")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private VerticalLayoutGroup _layoutGroup;

    [Token(Token = "0x401347F")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private ScrollRect _scrollRect;

    [Token(Token = "0x4013480")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private List<DynamicScrollElement> _activeElements;

    [Token(Token = "0x4013481")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private List<DynamicScrollElement> _disabledElements;

    [Token(Token = "0x4013482")]
    [FieldOffset(Offset = "0x48")]
    private readonly SortedList<int, DynamicScrollElement> _allElements;

    [Token(Token = "0x4013483")]
    [FieldOffset(Offset = "0x50")]
    private int _visibleIndex;

    [Token(Token = "0x4013484")]
    [FieldOffset(Offset = "0x54")]
    private float? _rectYSize;

    [Token(Token = "0x170039EE")]
    private float? RectYSize
    {
        [Token(Token = "0x6016BA1")]
        [Address(RVA = "0x16C11B0", Offset = "0x16BFBB0", VA = "0x1816C11B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BA1 token=0x6016BA1 RVA=0x16C11B0"); }
    }

    [Token(Token = "0x6016BA2")]
    [Address(RVA = "0x16C1330", Offset = "0x16BFD30", VA = "0x1816C1330")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BA2 token=0x6016BA2 RVA=0x16C1330");
    }

    [Token(Token = "0x6016BA3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BA3 token=0x6016BA3 RVA=0x6C2000");
    }

    [Token(Token = "0x6016BA4")]
    [Address(RVA = "0x16C1910", Offset = "0x16C0310", VA = "0x1816C1910")]
    private void SetValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BA4 token=0x6016BA4 RVA=0x16C1910");
    }

    [Token(Token = "0x6016BA5")]
    [Address(RVA = "0x16C1CD0", Offset = "0x16C06D0", VA = "0x1816C1CD0")]
    [CanBeNull]
    private DynamicScrollElement GetFirstVisible()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BA5 token=0x6016BA5 RVA=0x16C1CD0");
    }

    [Token(Token = "0x6016BA6")]
    [Address(RVA = "0x16C1F70", Offset = "0x16C0970", VA = "0x1816C1F70")]
    private KeyValuePair<bool, bool> GetVisibleStatus(DynamicScrollElement element)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BA6 token=0x6016BA6 RVA=0x16C1F70");
    }

    [Token(Token = "0x6016BA7")]
    [Address(RVA = "0x16C21E0", Offset = "0x16C0BE0", VA = "0x1816C21E0", Slot = "4")]
    protected virtual void Disable(DynamicScrollElement scrollElement, EArrangement arrangement)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BA7 token=0x6016BA7 RVA=0x16C21E0");
    }

    [Token(Token = "0x6016BA8")]
    [Address(RVA = "0x16C2470", Offset = "0x16C0E70", VA = "0x1816C2470", Slot = "5")]
    protected virtual void Enable(DynamicScrollElement scrollElement, EArrangement arrangement)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BA8 token=0x6016BA8 RVA=0x16C2470");
    }

    [Token(Token = "0x6016BA9")]
    [Address(RVA = "0x16C10B0", Offset = "0x16BFAB0", VA = "0x1816C10B0")]
    public DynamicScroll()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BA9 token=0x6016BA9 RVA=0x16C10B0");
    }

    [Token(Token = "0x6016BAA")]
    [Address(RVA = "0x16C2700", Offset = "0x16C1100", VA = "0x1816C2700")]
    [CompilerGenerated]
    private void _003CStart_003Eb__10_0(Vector2 arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BAA token=0x6016BAA RVA=0x16C2700");
    }
}
