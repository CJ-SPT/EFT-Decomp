// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using BitPacking;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200084B")]
public class AnimatorSync : ISyncAble
{
    [Token(Token = "0x4003004")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Animator _animator;

    [Token(Token = "0x1700097C")]
    private int LayerIndex
    {
        [Token(Token = "0x6003ADE")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0")]
        get
        {
            // Reimplemented token=0x06003ADE nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return 0;
        }
    }

    [Token(Token = "0x6003ADF")]
    [Address(RVA = "0x1CACC30", Offset = "0x1CAB630", VA = "0x181CACC30")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003ADF token=0x6003ADF RVA=0x1CACC30");
    }

    [Token(Token = "0x6003AE0")]
    [Address(RVA = "0x1CACD60", Offset = "0x1CAB760", VA = "0x181CACD60", Slot = "4")]
    public override void Serialize(IBitWriterStream writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AE0 token=0x6003AE0 RVA=0x1CACD60");
    }

    [Token(Token = "0x6003AE1")]
    [Address(RVA = "0x1CACFD0", Offset = "0x1CAB9D0", VA = "0x181CACFD0")]
    private void WriteParameters(IBitWriterStream writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AE1 token=0x6003AE1 RVA=0x1CACFD0");
    }

    [Token(Token = "0x6003AE2")]
    [Address(RVA = "0x1CAD2A0", Offset = "0x1CABCA0", VA = "0x181CAD2A0", Slot = "5")]
    public override void Deserialize(IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AE2 token=0x6003AE2 RVA=0x1CAD2A0");
    }

    [Token(Token = "0x6003AE3")]
    [Address(RVA = "0x1CAD340", Offset = "0x1CABD40", VA = "0x181CAD340")]
    private void ReadParameters(IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AE3 token=0x6003AE3 RVA=0x1CAD340");
    }

    [Token(Token = "0x6003AE4")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public AnimatorSync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AE4 token=0x6003AE4 RVA=0x6C3700");
    }
}
