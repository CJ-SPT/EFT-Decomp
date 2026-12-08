// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002EE3")]
public class MapTemplate : ItemTemplate, IMapComponentTemplate
{
    [Token(Token = "0x400F8C0")]
    [FieldOffset(Offset = "0x148")]
    public string ConfigPathStr;

    [Token(Token = "0x400F8C1")]
    [FieldOffset(Offset = "0x150")]
    public int MaxMarkersCount;

    [Token(Token = "0x400F8C2")]
    [FieldOffset(Offset = "0x154")]
    public float scaleMin;

    [Token(Token = "0x400F8C3")]
    [FieldOffset(Offset = "0x158")]
    public float scaleMax;

    [Token(Token = "0x17002D85")]
    private string EFT_002EInventoryLogic_002EIMapComponentTemplate_002EConfigPathStr
    {
        [Token(Token = "0x601203C")]
        [Address(RVA = "0x8095B0", Offset = "0x807FB0", VA = "0x1808095B0", Slot = "12")]
        get
        {
            // Reimplemented token=0x0601203C nativeRVA=0x8095B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ConfigPathStr;
        }
    }

    [Token(Token = "0x17002D86")]
    private int EFT_002EInventoryLogic_002EIMapComponentTemplate_002EMaxMarkersCount
    {
        [Token(Token = "0x601203D")]
        [Address(RVA = "0x10E6770", Offset = "0x10E5170", VA = "0x1810E6770", Slot = "13")]
        get
        {
            // Reimplemented token=0x0601203D nativeRVA=0x10E6770.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxMarkersCount;
        }
    }

    [Token(Token = "0x17002D87")]
    private float EFT_002EInventoryLogic_002EIMapComponentTemplate_002EScaleMin
    {
        [Token(Token = "0x601203E")]
        [Address(RVA = "0x10E6780", Offset = "0x10E5180", VA = "0x1810E6780", Slot = "14")]
        get
        {
            // Reimplemented token=0x0601203E nativeRVA=0x10E6780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.scaleMin;
        }
    }

    [Token(Token = "0x17002D88")]
    private float EFT_002EInventoryLogic_002EIMapComponentTemplate_002EScaleMax
    {
        [Token(Token = "0x601203F")]
        [Address(RVA = "0x10DD570", Offset = "0x10DBF70", VA = "0x1810DD570", Slot = "15")]
        get
        {
            // Reimplemented token=0x0601203F nativeRVA=0x10DD570.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.scaleMax;
        }
    }

    [Token(Token = "0x6012040")]
    [Address(RVA = "0x10B9FC0", Offset = "0x10B89C0", VA = "0x1810B9FC0")]
    public MapTemplate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012040 token=0x6012040 RVA=0x10B9FC0");
    }
}
