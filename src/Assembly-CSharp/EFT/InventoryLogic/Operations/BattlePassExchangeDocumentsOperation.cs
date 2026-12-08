// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x20031BE")]
public sealed class BattlePassExchangeDocumentsOperation : BattlePassOperation<BattlePassExchangeDocumentsOperationResult>
{
    [Token(Token = "0x20031BF")]
    private sealed class BattlePassExchangeDocumentsOperationCommand : BattlePassOperationCommand
    {
        [Token(Token = "0x40101D5")]
        [FieldOffset(Offset = "0x38")]
        [JsonProperty("receiveDocumentId")]
        public readonly MongoID ReceiveDocumentId;

        [Token(Token = "0x17003097")]
        protected override string ActionName
        {
            [Token(Token = "0x6012DF3")]
            [Address(RVA = "0x11B0E20", Offset = "0x11AF820", VA = "0x1811B0E20", Slot = "5")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DF3 token=0x6012DF3 RVA=0x11B0E20"); }
        }

        [Token(Token = "0x6012DF4")]
        [Address(RVA = "0x11B0E60", Offset = "0x11AF860", VA = "0x1811B0E60")]
        public BattlePassExchangeDocumentsOperationCommand(BattlePassExchangeDocumentsOperationResult result, OwnerInfo owner)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DF4 token=0x6012DF4 RVA=0x11B0E60");
        }
    }

    [Token(Token = "0x6012DF1")]
    [Address(RVA = "0x11B0CB0", Offset = "0x11AF6B0", VA = "0x1811B0CB0")]
    public BattlePassExchangeDocumentsOperation(ushort id, BattlePassExchangeDocumentsOperationResult battlePassResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DF1 token=0x6012DF1 RVA=0x11B0CB0");
    }

    [Token(Token = "0x6012DF2")]
    [Address(RVA = "0x11B0D10", Offset = "0x11AF710", VA = "0x1811B0D10", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DF2 token=0x6012DF2 RVA=0x11B0D10");
    }
}
