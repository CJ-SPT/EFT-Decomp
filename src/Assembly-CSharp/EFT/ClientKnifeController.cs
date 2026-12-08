// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Threading.Tasks;
using EFT.Ballistics;
using EFT.InventoryLogic;
using EFT.NetworkPackets;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x20020F9")]
internal sealed class ClientKnifeController : Player.KnifeController
{
    [Token(Token = "0x400BF14")]
    [FieldOffset(Offset = "0x120")]
    public KnifePacket KnifePacket;

    [Token(Token = "0x600D520")]
    [Address(RVA = "0xB65010", Offset = "0xB63A10", VA = "0x180B65010")]
    internal static ClientKnifeController Create(ClientPlayer player, KnifeComponent knife)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D520 token=0x600D520 RVA=0xB65010");
    }

    [Token(Token = "0x600D521")]
    [Address(RVA = "0xB650D0", Offset = "0xB63AD0", VA = "0x180B650D0")]
    internal static Task<ClientKnifeController> CreateAsync(ClientPlayer player, string itemId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D521 token=0x600D521 RVA=0xB650D0");
    }

    [Token(Token = "0x600D522")]
    [Address(RVA = "0xB65270", Offset = "0xB63C70", VA = "0x180B65270", Slot = "194")]
    public override void ExamineWeapon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D522 token=0x600D522 RVA=0xB65270");
    }

    [Token(Token = "0x600D523")]
    [Address(RVA = "0xB652B0", Offset = "0xB63CB0", VA = "0x180B652B0", Slot = "195")]
    public override bool MakeKnifeKick()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D523 token=0x600D523 RVA=0xB652B0");
    }

    [Token(Token = "0x600D524")]
    [Address(RVA = "0xB652F0", Offset = "0xB63CF0", VA = "0x180B652F0", Slot = "197")]
    public override void BrakeCombo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D524 token=0x600D524 RVA=0xB652F0");
    }

    [Token(Token = "0x600D525")]
    [Address(RVA = "0xB65330", Offset = "0xB63D30", VA = "0x180B65330", Slot = "196")]
    public override bool MakeAlternativeKick()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D525 token=0x600D525 RVA=0xB65330");
    }

    [Token(Token = "0x600D526")]
    [Address(RVA = "0xB65380", Offset = "0xB63D80", VA = "0x180B65380", Slot = "175")]
    protected override void CompassStateHandler(bool isActive)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D526 token=0x600D526 RVA=0xB65380");
    }

    [Token(Token = "0x600D527")]
    [Address(RVA = "0xB653A0", Offset = "0xB63DA0", VA = "0x180B653A0", Slot = "99")]
    public override void ShowGesture(EInteraction gesture)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D527 token=0x600D527 RVA=0xB653A0");
    }

    [Token(Token = "0x600D528")]
    [Address(RVA = "0xB653E0", Offset = "0xB63DE0", VA = "0x180B653E0", Slot = "111")]
    public override void SetInventoryOpened(bool opened)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D528 token=0x600D528 RVA=0xB653E0");
    }

    [Token(Token = "0x600D529")]
    [Address(RVA = "0xB65490", Offset = "0xB63E90", VA = "0x180B65490", Slot = "180")]
    protected override PlayerHitInfo ProcessHit(Player.KnifeRaycastHit hit, BallisticCollider ballisticCollider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D529 token=0x600D529 RVA=0xB65490");
    }

    [Token(Token = "0x600D52A")]
    [Address(RVA = "0x7CEC90", Offset = "0x7CD690", VA = "0x1807CEC90")]
    public ClientKnifeController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D52A token=0x600D52A RVA=0x7CEC90");
    }
}
