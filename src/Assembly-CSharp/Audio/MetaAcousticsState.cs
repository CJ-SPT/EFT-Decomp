// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Meta.XR.Acoustics;

namespace Audio;

[Token(Token = "0x20010C8")]
public static class MetaAcousticsState
{
    [Token(Token = "0x4006765")]
    [FieldOffset(Offset = "0x0")]
    private static bool _isBroken;

    [Token(Token = "0x4006766")]
    [FieldOffset(Offset = "0x1")]
    private static bool _isSuspended;

    [Token(Token = "0x4006767")]
    [FieldOffset(Offset = "0x4")]
    private static AcousticModel? _modelOverride;

    [Token(Token = "0x170010D7")]
    public static bool IsBroken
    {
        [Token(Token = "0x6006EB4")]
        [Address(RVA = "0x21AB6D0", Offset = "0x21AA0D0", VA = "0x1821AB6D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006EB4 token=0x6006EB4 RVA=0x21AB6D0"); }
    }

    [Token(Token = "0x170010D8")]
    public static bool IsSuspended
    {
        [Token(Token = "0x6006EB5")]
        [Address(RVA = "0x21AB710", Offset = "0x21AA110", VA = "0x1821AB710")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006EB5 token=0x6006EB5 RVA=0x21AB710"); }
    }

    [Token(Token = "0x170010D9")]
    public static AcousticModel EffectiveModel
    {
        [Token(Token = "0x6006EB6")]
        [Address(RVA = "0x21AB750", Offset = "0x21AA150", VA = "0x1821AB750")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006EB6 token=0x6006EB6 RVA=0x21AB750"); }
    }

    [Token(Token = "0x6006EB7")]
    [Address(RVA = "0x21AB7F0", Offset = "0x21AA1F0", VA = "0x1821AB7F0")]
    public static void SetSuspended(bool suspended)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006EB7 token=0x6006EB7 RVA=0x21AB7F0");
    }

    [Token(Token = "0x6006EB8")]
    [Address(RVA = "0x21AB850", Offset = "0x21AA250", VA = "0x1821AB850")]
    public static void MarkBroken()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006EB8 token=0x6006EB8 RVA=0x21AB850");
    }

    [Token(Token = "0x6006EB9")]
    [Address(RVA = "0x21AB8A0", Offset = "0x21AA2A0", VA = "0x1821AB8A0")]
    public static void SetModelOverride(AcousticModel? model)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006EB9 token=0x6006EB9 RVA=0x21AB8A0");
    }

    [Token(Token = "0x6006EBA")]
    [Address(RVA = "0x21AB8F0", Offset = "0x21AA2F0", VA = "0x1821AB8F0")]
    public static void Reapply()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006EBA token=0x6006EBA RVA=0x21AB8F0");
    }
}
