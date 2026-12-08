// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003BBC")]
public sealed class DynamicScrollElement : UIElement
{
    [Token(Token = "0x4013485")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private CustomTextMeshProUGUI _one;

    [Token(Token = "0x4013486")]
    [FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private int ScrollIndex__BackingField;

    [Token(Token = "0x170039EF")]
    public new RectTransform Transform
    {
        [Token(Token = "0x6016BAB")]
        [Address(RVA = "0x16C2710", Offset = "0x16C1110", VA = "0x1816C2710")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BAB token=0x6016BAB RVA=0x16C2710"); }
    }

    [Token(Token = "0x170039F0")]
    public float Height
    {
        [Token(Token = "0x6016BAC")]
        [Address(RVA = "0x16C2770", Offset = "0x16C1170", VA = "0x1816C2770")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BAC token=0x6016BAC RVA=0x16C2770"); }
    }

    [Token(Token = "0x170039F1")]
    public int ScrollIndex
    {
        [Token(Token = "0x6016BAD")]
        [Address(RVA = "0x927290", Offset = "0x925C90", VA = "0x180927290")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06016BAD nativeRVA=0x927290.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ScrollIndex__BackingField;
        }
        [Token(Token = "0x6016BAE")]
        [Address(RVA = "0xBBFAF0", Offset = "0xBBE4F0", VA = "0x180BBFAF0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06016BAE nativeRVA=0xBBFAF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ScrollIndex__BackingField = value;
        }
    }

    [Token(Token = "0x6016BAF")]
    [Address(RVA = "0x16C2780", Offset = "0x16C1180", VA = "0x1816C2780")]
    public void Perform(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BAF token=0x6016BAF RVA=0x16C2780");
    }

    [Token(Token = "0x6016BB0")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public DynamicScrollElement()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BB0 token=0x6016BB0 RVA=0xBD6320");
    }
}
