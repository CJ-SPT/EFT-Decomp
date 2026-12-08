// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using BitPacking;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001B46")]
public struct FiredShotInfo : INestable<FiredShotInfo>
{
    [Token(Token = "0x2001B47")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x4009EF5")]
        [FieldOffset(Offset = "0x0")]
        public static BitStreamExtension.SerializeDelegate<FiredShotInfo> _003C0_003E__Serialize;

        [Token(Token = "0x4009EF6")]
        [FieldOffset(Offset = "0x8")]
        public static BitStreamExtension.DeserializeDelegate<FiredShotInfo> _003C1_003E__Deserialize;
    }

    [Token(Token = "0x4009EE9")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Vector3Quantizer DIRECTION_QUANTIZER;

    [Token(Token = "0x4009EEA")]
    [FieldOffset(Offset = "0x8")]
    private static readonly Vector3Quantizer FIREPORT_DELTA_QUANTIZER;

    [Token(Token = "0x4009EEB")]
    [FieldOffset(Offset = "0x0")]
    public bool IsPrimaryActive;

    [Token(Token = "0x4009EEC")]
    [FieldOffset(Offset = "0x4")]
    public int AmmoAfterShot;

    [Token(Token = "0x4009EED")]
    [FieldOffset(Offset = "0x8")]
    public EShotType EShotType;

    [Token(Token = "0x4009EEE")]
    [FieldOffset(Offset = "0xC")]
    public Vector3 ShotPosition;

    [Token(Token = "0x4009EEF")]
    [FieldOffset(Offset = "0x18")]
    public Vector3 ShotDirection;

    [Token(Token = "0x4009EF0")]
    [FieldOffset(Offset = "0x24")]
    public Vector3 FireportPosition;

    [Token(Token = "0x4009EF1")]
    [FieldOffset(Offset = "0x30")]
    public int ChamberIndex;

    [Token(Token = "0x4009EF2")]
    [FieldOffset(Offset = "0x34")]
    public float Overheat;

    [Token(Token = "0x4009EF3")]
    [FieldOffset(Offset = "0x38")]
    public bool UnderbarrelShot;

    [Token(Token = "0x4009EF4")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private INestable<FiredShotInfo> Nested__BackingField;

    [Token(Token = "0x17001AC4")]
    public INestable<FiredShotInfo> Nested
    {
        [Token(Token = "0x600B281")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0", Slot = "4")]
        [CompilerGenerated]
        readonly get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B281 token=0x600B281 RVA=0x7397A0"); }
        [Token(Token = "0x600B282")]
        [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0", Slot = "5")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B282 token=0x600B282 RVA=0x7397B0"); }
    }

    [Token(Token = "0x600B27E")]
    [Address(RVA = "0x831680", Offset = "0x830080", VA = "0x180831680")]
    public static void Serialize(IBitWriterStream writer, ref FiredShotInfo? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B27E token=0x600B27E RVA=0x831680");
    }

    [Token(Token = "0x600B27F")]
    [Address(RVA = "0x831D60", Offset = "0x830760", VA = "0x180831D60")]
    public static FiredShotInfo? Deserialize(IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B27F token=0x600B27F RVA=0x831D60");
    }

    [Token(Token = "0x600B280")]
    [Address(RVA = "0x832410", Offset = "0x830E10", VA = "0x180832410", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B280 token=0x600B280 RVA=0x832410");
    }

    [Token(Token = "0x600B283")]
    [Address(RVA = "0x832530", Offset = "0x830F30", VA = "0x180832530")]
    static FiredShotInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B283 token=0x600B283 RVA=0x832530");
    }
}
