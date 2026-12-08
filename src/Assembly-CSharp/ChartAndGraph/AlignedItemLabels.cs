// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace ChartAndGraph;

[Token(Token = "0x2001694")]
public abstract class AlignedItemLabels : ItemLabelsBase
{
    [Token(Token = "0x4008741")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    [Tooltip("Select the alignment of the label relative to the item")]
    private ChartLabelAlignment alignment;

    [Token(Token = "0x17001591")]
    public ChartLabelAlignment Alignment
    {
        [Token(Token = "0x6009286")]
        [Address(RVA = "0x73A000", Offset = "0x738A00", VA = "0x18073A000")]
        get
        {
            // Reimplemented token=0x06009286 nativeRVA=0x73A000.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.alignment;
        }
        [Token(Token = "0x6009287")]
        [Address(RVA = "0x73A010", Offset = "0x738A10", VA = "0x18073A010")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009287 token=0x6009287 RVA=0x73A010"); }
    }

    [Token(Token = "0x6009288")]
    [Address(RVA = "0x739DC0", Offset = "0x7387C0", VA = "0x180739DC0")]
    protected AlignedItemLabels()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009288 token=0x6009288 RVA=0x739DC0");
    }
}
