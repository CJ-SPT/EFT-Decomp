// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Network;

[Token(Token = "0x2002D02")]
public class ClientNetworkCryptography : BaseNetworkCryptography
{
    [Token(Token = "0x6011684")]
    [Address(RVA = "0x1041C70", Offset = "0x1040670", VA = "0x181041C70")]
    public ClientNetworkCryptography(bool encryptionEnabled, bool decryptionEnabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011684 token=0x6011684 RVA=0x1041C70");
    }

    [Token(Token = "0x6011685")]
    [Address(RVA = "0x1042A10", Offset = "0x1041410", VA = "0x181042A10", Slot = "4")]
    public override void Encrypt(
        byte[] sourceArray,
        int sourceIndex,
        int sourceLength,
        byte[] destinationArray,
        int destinationIndex,
        out int destinationLength
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011685 token=0x6011685 RVA=0x1042A10");
    }

    [Token(Token = "0x6011686")]
    [Address(RVA = "0x1042AE0", Offset = "0x10414E0", VA = "0x181042AE0", Slot = "5")]
    public override void Decrypt(
        byte[] sourceArray,
        int sourceIndex,
        int sourceLength,
        byte[] destinationArray,
        int destinationIndex,
        out int destinationLength
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011686 token=0x6011686 RVA=0x1042AE0");
    }
}
