// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x20031B8")]
public sealed class BattlePassBuyItemOperation : BattlePassOperation<BattlePassBuyItemOperationResult>
{
    [Token(Token = "0x20031B9")]
    private sealed class BattlePassBuyItemOperationCommand : BattlePassOperationCommand
    {
        [Token(Token = "0x17003095")]
        protected override string ActionName
        {
            [Token(Token = "0x6012DE5")]
            [Address(RVA = "0x11B0380", Offset = "0x11AED80", VA = "0x1811B0380", Slot = "5")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DE5 token=0x6012DE5 RVA=0x11B0380"); }
        }

        [Token(Token = "0x6012DE6")]
        [Address(RVA = "0x11B03C0", Offset = "0x11AEDC0", VA = "0x1811B03C0")]
        public BattlePassBuyItemOperationCommand(BattlePassBuyItemOperationResult result, OwnerInfo owner)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DE6 token=0x6012DE6 RVA=0x11B03C0");
        }
    }

    [Token(Token = "0x6012DE3")]
    [Address(RVA = "0x11B0270", Offset = "0x11AEC70", VA = "0x1811B0270")]
    public BattlePassBuyItemOperation(ushort id, BattlePassBuyItemOperationResult battlePassResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DE3 token=0x6012DE3 RVA=0x11B0270");
    }

    [Token(Token = "0x6012DE4")]
    [Address(RVA = "0x11B02D0", Offset = "0x11AECD0", VA = "0x1811B02D0", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DE4 token=0x6012DE4 RVA=0x11B02D0");
    }
}
