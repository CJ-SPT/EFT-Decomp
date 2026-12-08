// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using ChartAndGraph;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x20000CC")]
public class CategoryLabels : AlignedItemLabels
{
    [Token(Token = "0x20000CD")]
    public enum ChartCategoryLabelOptions
    {
        [Token(Token = "0x40004B0")]
        All,

        [Token(Token = "0x40004B1")]
        FirstOnly,
    }

    [Token(Token = "0x40004AE")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    [Tooltip("Determines which labels are visible")]
    private ChartCategoryLabelOptions visibleLabels;

    [Token(Token = "0x170001BC")]
    public ChartCategoryLabelOptions VisibleLabels
    {
        [Token(Token = "0x6000547")]
        [Address(RVA = "0x739D10", Offset = "0x738710", VA = "0x180739D10")]
        get
        {
            // Reimplemented token=0x06000547 nativeRVA=0x739D10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.visibleLabels;
        }
        [Token(Token = "0x6000548")]
        [Address(RVA = "0x739D20", Offset = "0x738720", VA = "0x180739D20")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000548 token=0x6000548 RVA=0x739D20"); }
    }

    [Token(Token = "0x170001BD")]
    protected override Action<IInternalUse, bool> Assign
    {
        [Token(Token = "0x6000549")]
        [Address(RVA = "0x739D40", Offset = "0x738740", VA = "0x180739D40", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000549 token=0x6000549 RVA=0x739D40"); }
    }

    [Token(Token = "0x600054A")]
    [Address(RVA = "0x739DC0", Offset = "0x7387C0", VA = "0x180739DC0")]
    public CategoryLabels()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600054A token=0x600054A RVA=0x739DC0");
    }

    [Token(Token = "0x600054B")]
    [Address(RVA = "0x739DD0", Offset = "0x7387D0", VA = "0x180739DD0")]
    [CompilerGenerated]
    private void _003Cget_Assign_003Eb__6_0(IInternalUse x, bool clear)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600054B token=0x600054B RVA=0x739DD0");
    }
}
