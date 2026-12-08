// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x20017EA")]
public sealed class ItemInfo
{
    [Token(Token = "0x4008FD4")]
    [FieldOffset(Offset = "0x10")]
    public readonly MongoID Id;

    [Token(Token = "0x4008FD5")]
    [FieldOffset(Offset = "0x28")]
    public readonly int Hash;

    [Token(Token = "0x4008FD6")]
    [FieldOffset(Offset = "0x2C")]
    public readonly int Width;

    [Token(Token = "0x4008FD7")]
    [FieldOffset(Offset = "0x30")]
    public readonly int Height;

    [Token(Token = "0x4008FD8")]
    [FieldOffset(Offset = "0x34")]
    public readonly float TotalWeight;

    [Token(Token = "0x4008FD9")]
    [FieldOffset(Offset = "0x38")]
    private readonly int _hashCode;

    [Token(Token = "0x600998E")]
    [Address(RVA = "0x2533440", Offset = "0x2531E40", VA = "0x182533440")]
    public ItemInfo(MongoID id, int width, int height, float totalWeight, int hash)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600998E token=0x600998E RVA=0x2533440");
    }

    [Token(Token = "0x600998F")]
    [Address(RVA = "0x2533560", Offset = "0x2531F60", VA = "0x182533560")]
    public ItemInfo(ItemInfoDescriptor descriptor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600998F token=0x600998F RVA=0x2533560");
    }

    [Token(Token = "0x6009990")]
    [Address(RVA = "0x25335C0", Offset = "0x2531FC0", VA = "0x1825335C0")]
    public ItemInfoDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009990 token=0x6009990 RVA=0x25335C0");
    }

    [Token(Token = "0x6009991")]
    [Address(RVA = "0x2533690", Offset = "0x2532090", VA = "0x182533690", Slot = "0")]
    public override bool Equals(object obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009991 token=0x6009991 RVA=0x2533690");
    }

    [Token(Token = "0x6009992")]
    [Address(RVA = "0x2533700", Offset = "0x2532100", VA = "0x182533700")]
    public static bool operator ==(ItemInfo info1, ItemInfo info2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009992 token=0x6009992 RVA=0x2533700");
    }

    [Token(Token = "0x6009993")]
    [Address(RVA = "0x2533960", Offset = "0x2532360", VA = "0x182533960")]
    public static bool operator !=(ItemInfo info1, ItemInfo info2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009993 token=0x6009993 RVA=0x2533960");
    }

    [Token(Token = "0x6009994")]
    [Address(RVA = "0x871A70", Offset = "0x870470", VA = "0x180871A70", Slot = "2")]
    public override int GetHashCode()
    {
        // Reimplemented token=0x06009994 nativeRVA=0x871A70.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._hashCode;
    }

    [Token(Token = "0x6009995")]
    [Address(RVA = "0x2533980", Offset = "0x2532380", VA = "0x182533980")]
    public IntVec2 CalculateCellSize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009995 token=0x6009995 RVA=0x2533980");
    }

    [Token(Token = "0x6009996")]
    [Address(RVA = "0x25339A0", Offset = "0x25323A0", VA = "0x1825339A0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009996 token=0x6009996 RVA=0x25339A0");
    }
}
