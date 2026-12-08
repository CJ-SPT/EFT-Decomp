// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT.UI;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000CB5")]
public class TabElement : UIElement
{
    [Token(Token = "0x4004BEA")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private List<RectTransform> _sizeDefiners;

    [Token(Token = "0x4004BEB")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private float _widthAdjustment;

    [Token(Token = "0x4004BEC")]
    [FieldOffset(Offset = "0x7C")]
    public int OrderNumber;

    [Token(Token = "0x4004BED")]
    [FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private float Width__BackingField;

    [Token(Token = "0x4004BEE")]
    [FieldOffset(Offset = "0x88")]
    private BindableEvent _onLayoutUpdatedEvent;

    [Token(Token = "0x17000D63")]
    public float Width
    {
        [Token(Token = "0x600581F")]
        [Address(RVA = "0xBE6B00", Offset = "0xBE5500", VA = "0x180BE6B00")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600581F nativeRVA=0xBE6B00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Width__BackingField;
        }
        [Token(Token = "0x6005820")]
        [Address(RVA = "0x11D1180", Offset = "0x11CFB80", VA = "0x1811D1180")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06005820 nativeRVA=0x11D1180.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Width__BackingField = value;
        }
    }

    [Token(Token = "0x17000D64")]
    public BindableEvent OnLayoutUpdatedEvent
    {
        [Token(Token = "0x6005821")]
        [Address(RVA = "0x1F245E0", Offset = "0x1F22FE0", VA = "0x181F245E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005821 token=0x6005821 RVA=0x1F245E0"); }
    }

    [Token(Token = "0x6005822")]
    [Address(RVA = "0x1F24680", Offset = "0x1F23080", VA = "0x181F24680")]
    public void SetWidth(float width, float gap, int orderNumber)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005822 token=0x6005822 RVA=0x1F24680");
    }

    [Token(Token = "0x6005823")]
    [Address(RVA = "0x1F248E0", Offset = "0x1F232E0", VA = "0x181F248E0")]
    private float GetWidth()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005823 token=0x6005823 RVA=0x1F248E0");
    }

    [Token(Token = "0x6005824")]
    [Address(RVA = "0x1F24C00", Offset = "0x1F23600", VA = "0x181F24C00")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005824 token=0x6005824 RVA=0x1F24C00");
    }

    [Token(Token = "0x6005825")]
    [Address(RVA = "0x1F24C60", Offset = "0x1F23660", VA = "0x181F24C60")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005825 token=0x6005825 RVA=0x1F24C60");
    }

    [Token(Token = "0x6005826")]
    [Address(RVA = "0x1F24C60", Offset = "0x1F23660", VA = "0x181F24C60")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005826 token=0x6005826 RVA=0x1F24C60");
    }

    [Token(Token = "0x6005827")]
    [Address(RVA = "0xD7C1A0", Offset = "0xD7ABA0", VA = "0x180D7C1A0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005827 token=0x6005827 RVA=0xD7C1A0");
    }

    [Token(Token = "0x6005828")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public TabElement()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005828 token=0x6005828 RVA=0xBD6320");
    }
}
