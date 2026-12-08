// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Threading.Tasks;
using EFT.InventoryLogic;
using EFT.NetworkPackets;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x20020FA")]
internal sealed class ClientMedsController : Player.MedsController
{
    [Token(Token = "0x600D52B")]
    [Address(RVA = "0xB65530", Offset = "0xB63F30", VA = "0x180B65530")]
    internal static ClientMedsController Create(
        ClientPlayer player,
        Item item,
        OneAndList<EBodyPart> bodyParts,
        float amount,
        int animationVariant
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D52B token=0x600D52B RVA=0xB65530");
    }

    [Token(Token = "0x600D52C")]
    [Address(RVA = "0xB655C0", Offset = "0xB63FC0", VA = "0x180B655C0")]
    internal static Task<ClientMedsController> CreateAsync(
        ClientPlayer player,
        string itemId,
        OneAndList<EBodyPart> bodyParts,
        float amount,
        int animationVariant
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D52C token=0x600D52C RVA=0xB655C0");
    }

    [Token(Token = "0x600D52D")]
    [Address(RVA = "0x7718C0", Offset = "0x7702C0", VA = "0x1807718C0")]
    public ClientMedsController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D52D token=0x600D52D RVA=0x7718C0");
    }
}
