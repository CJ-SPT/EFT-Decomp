// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using ChartAndGraph;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x20000CF")]
public class GroupLabels : ItemLabelsBase
{
    [Token(Token = "0x40004B5")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    [Tooltip("Detemines the alignment of the group labels")]
    private GroupLabelAlignment alignment;

    [Token(Token = "0x170001BE")]
    public GroupLabelAlignment Alignment
    {
        [Token(Token = "0x600054C")]
        [Address(RVA = "0x73A000", Offset = "0x738A00", VA = "0x18073A000")]
        get
        {
            // Reimplemented token=0x0600054C nativeRVA=0x73A000.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.alignment;
        }
        [Token(Token = "0x600054D")]
        [Address(RVA = "0x73A010", Offset = "0x738A10", VA = "0x18073A010")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600054D token=0x600054D RVA=0x73A010"); }
    }

    [Token(Token = "0x170001BF")]
    protected override Action<IInternalUse, bool> Assign
    {
        [Token(Token = "0x600054E")]
        [Address(RVA = "0x73A030", Offset = "0x738A30", VA = "0x18073A030", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600054E token=0x600054E RVA=0x73A030"); }
    }

    [Token(Token = "0x600054F")]
    [Address(RVA = "0x739DC0", Offset = "0x7387C0", VA = "0x180739DC0")]
    public GroupLabels()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600054F token=0x600054F RVA=0x739DC0");
    }

    [Token(Token = "0x6000550")]
    [Address(RVA = "0x73A0B0", Offset = "0x738AB0", VA = "0x18073A0B0")]
    [CompilerGenerated]
    private void _003Cget_Assign_003Eb__5_0(IInternalUse x, bool clear)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000550 token=0x6000550 RVA=0x73A0B0");
    }
}
