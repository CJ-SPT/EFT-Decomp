// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.HueFocusStructure;

[Token(Token = "0x2000072")]
public class HueFocus : IImageEffect
{
    [Token(Token = "0x4000358")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int RangeId;

    [Token(Token = "0x4000359")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int ParamsId;

    [Token(Token = "0x400035A")]
    [FieldOffset(Offset = "0x10")]
    private readonly HueFocusProfile _profile;

    [Token(Token = "0x400035B")]
    [FieldOffset(Offset = "0x18")]
    private readonly Material _material;

    [Token(Token = "0x400035C")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private bool IsEnabled__BackingField;

    [Token(Token = "0x17000137")]
    public bool IsEnabled
    {
        [Token(Token = "0x60002E8")]
        [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060002E8 nativeRVA=0x6C3750.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsEnabled__BackingField;
        }
        [Token(Token = "0x60002E9")]
        [Address(RVA = "0x6C3760", Offset = "0x6C2160", VA = "0x1806C3760", Slot = "5")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060002E9 nativeRVA=0x6C3760.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.IsEnabled__BackingField = value;
        }
    }

    [Token(Token = "0x60002EA")]
    [Address(RVA = "0x4A19B80", Offset = "0x4A18580", VA = "0x184A19B80")]
    public HueFocus(HueFocusProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002EA token=0x60002EA RVA=0x4A19B80");
    }

    [Token(Token = "0x60002EB")]
    [Address(RVA = "0x4A19CD0", Offset = "0x4A186D0", VA = "0x184A19CD0", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002EB token=0x60002EB RVA=0x4A19CD0");
    }

    [Token(Token = "0x60002EC")]
    [Address(RVA = "0x4A19D30", Offset = "0x4A18730", VA = "0x184A19D30", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002EC token=0x60002EC RVA=0x4A19D30");
    }

    [Token(Token = "0x60002ED")]
    [Address(RVA = "0x4A19F70", Offset = "0x4A18970", VA = "0x184A19F70")]
    static HueFocus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002ED token=0x60002ED RVA=0x4A19F70");
    }
}
