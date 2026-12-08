// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x20031BB")]
public sealed class BattlePassClaimRewardOperation : BattlePassOperation<BattlePassClaimRewardOperationResult>
{
    [Token(Token = "0x20031BC")]
    private sealed class BattlePassClaimRewardOperationCommand : BattlePassOperationCommand
    {
        [Token(Token = "0x40101D1")]
        [FieldOffset(Offset = "0x38")]
        [JsonProperty("rewardId")]
        public readonly string RewardId;

        [Token(Token = "0x40101D2")]
        [FieldOffset(Offset = "0x40")]
        [JsonProperty("universalDocuments")]
        public readonly int UniversalDocuments;

        [Token(Token = "0x17003096")]
        protected override string ActionName
        {
            [Token(Token = "0x6012DED")]
            [Address(RVA = "0x11B0950", Offset = "0x11AF350", VA = "0x1811B0950", Slot = "5")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DED token=0x6012DED RVA=0x11B0950"); }
        }

        [Token(Token = "0x6012DEE")]
        [Address(RVA = "0x11B0990", Offset = "0x11AF390", VA = "0x1811B0990")]
        public BattlePassClaimRewardOperationCommand(BattlePassClaimRewardOperationResult result, OwnerInfo owner)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DEE token=0x6012DEE RVA=0x11B0990");
        }
    }

    [Token(Token = "0x6012DEA")]
    [Address(RVA = "0x11B06A0", Offset = "0x11AF0A0", VA = "0x1811B06A0")]
    public BattlePassClaimRewardOperation(ushort id, BattlePassClaimRewardOperationResult battlePassResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DEA token=0x6012DEA RVA=0x11B06A0");
    }

    [Token(Token = "0x6012DEB")]
    [Address(RVA = "0x11B0700", Offset = "0x11AF100", VA = "0x1811B0700", Slot = "12")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DEB token=0x6012DEB RVA=0x11B0700");
    }

    [Token(Token = "0x6012DEC")]
    [Address(RVA = "0x11B07C0", Offset = "0x11AF1C0", VA = "0x1811B07C0", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DEC token=0x6012DEC RVA=0x11B07C0");
    }
}
