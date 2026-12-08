// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace ChartAndGraph;

[Token(Token = "0x2001696")]
public class ItemLabels : AlignedItemLabels
{
    [Token(Token = "0x4008745")]
    [FieldOffset(Offset = "0x68")]
    [Range(0f, 7f)]
    [SerializeField]
    private int fractionDigits;

    [Token(Token = "0x17001592")]
    public int FractionDigits
    {
        [Token(Token = "0x6009289")]
        [Address(RVA = "0x739D10", Offset = "0x738710", VA = "0x180739D10")]
        get
        {
            // Reimplemented token=0x06009289 nativeRVA=0x739D10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.fractionDigits;
        }
        [Token(Token = "0x600928A")]
        [Address(RVA = "0x24CB680", Offset = "0x24CA080", VA = "0x1824CB680")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600928A token=0x600928A RVA=0x24CB680"); }
    }

    [Token(Token = "0x17001593")]
    protected override Action<IInternalUse, bool> Assign
    {
        [Token(Token = "0x600928B")]
        [Address(RVA = "0x24CB6A0", Offset = "0x24CA0A0", VA = "0x1824CB6A0", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600928B token=0x600928B RVA=0x24CB6A0"); }
    }

    [Token(Token = "0x600928C")]
    [Address(RVA = "0x739DC0", Offset = "0x7387C0", VA = "0x180739DC0")]
    public ItemLabels()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600928C token=0x600928C RVA=0x739DC0");
    }

    [Token(Token = "0x600928D")]
    [Address(RVA = "0x24CB720", Offset = "0x24CA120", VA = "0x1824CB720")]
    [CompilerGenerated]
    private void _003Cget_Assign_003Eb__5_0(IInternalUse x, bool clear)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600928D token=0x600928D RVA=0x24CB720");
    }
}
