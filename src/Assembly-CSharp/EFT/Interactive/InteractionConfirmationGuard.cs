// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Interactive;

[Token(Token = "0x2003550")]
public static class InteractionConfirmationGuard
{
    [Token(Token = "0x40110E3")]
    private const float REPORT_INTERVAL = 10f;

    [Token(Token = "0x40110E4")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int Key;

    [Token(Token = "0x40110E5")]
    [FieldOffset(Offset = "0x4")]
    private static int _direct;

    [Token(Token = "0x40110E6")]
    [FieldOffset(Offset = "0x8")]
    private static int _inverted;

    [Token(Token = "0x40110E7")]
    [FieldOffset(Offset = "0xC")]
    private static int _checksum;

    [Token(Token = "0x40110E8")]
    [FieldOffset(Offset = "0x10")]
    private static bool _armed;

    [Token(Token = "0x40110E9")]
    [FieldOffset(Offset = "0x14")]
    private static int _worldSignalFrame;

    [Token(Token = "0x40110EA")]
    [FieldOffset(Offset = "0x18")]
    private static bool _worldSignalOnline;

    [Token(Token = "0x17003563")]
    public static bool RequiresConfirmation
    {
        [Token(Token = "0x601470A")]
        [Address(RVA = "0x137FE20", Offset = "0x137E820", VA = "0x18137FE20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601470A token=0x601470A RVA=0x137FE20"); }
    }

    [Token(Token = "0x601470B")]
    [Address(RVA = "0x1380000", Offset = "0x137EA00", VA = "0x181380000")]
    public static void Arm(bool requiresConfirmation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601470B token=0x601470B RVA=0x1380000");
    }

    [Token(Token = "0x601470C")]
    [Address(RVA = "0x1380180", Offset = "0x137EB80", VA = "0x181380180")]
    private static void Store(bool requiresConfirmation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601470C token=0x601470C RVA=0x1380180");
    }

    [Token(Token = "0x601470D")]
    [Address(RVA = "0x13802C0", Offset = "0x137ECC0", VA = "0x1813802C0")]
    private static bool TryReadStored(out bool requiresConfirmation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601470D token=0x601470D RVA=0x13802C0");
    }

    [Token(Token = "0x601470E")]
    [Address(RVA = "0x1380460", Offset = "0x137EE60", VA = "0x181380460")]
    private static int Checksum(int direct, int inverted)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601470E token=0x601470E RVA=0x1380460");
    }

    [Token(Token = "0x601470F")]
    [Address(RVA = "0x13804D0", Offset = "0x137EED0", VA = "0x1813804D0")]
    private static int CreateKey()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601470F token=0x601470F RVA=0x13804D0");
    }

    [Token(Token = "0x6014710")]
    [Address(RVA = "0x1380550", Offset = "0x137EF50", VA = "0x181380550")]
    private static bool WorldIsOnline()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014710 token=0x6014710 RVA=0x1380550");
    }

    [Token(Token = "0x6014711")]
    [Address(RVA = "0x1380840", Offset = "0x137F240", VA = "0x181380840")]
    static InteractionConfirmationGuard()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014711 token=0x6014711 RVA=0x1380840");
    }
}
