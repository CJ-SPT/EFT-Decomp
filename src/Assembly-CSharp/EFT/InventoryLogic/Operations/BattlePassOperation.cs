// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x20031C1")]
public abstract class BattlePassOperation<TResult> : AbstractAsyncOperation<TResult>, IMultipleItemsOperation, IInventoryOperation
    where TResult : BattlePassOperationResult
{
    [Token(Token = "0x20031C2")]
    protected abstract class BattlePassOperationCommand : CommandWithOwner
    {
        [Serializable]
        [Token(Token = "0x20031C3")]
        [CompilerGenerated]
        private sealed class _003C_003Ec
        {
            [Token(Token = "0x40101DD")]
            [FieldOffset(Offset = "0x0")]
            public static readonly _003C_003Ec _003C_003E9;

            [Token(Token = "0x40101DE")]
            [FieldOffset(Offset = "0x0")]
            public static Func<KeyValuePair<BattlePassItem, int>, DestroyedItem> _003C_003E9__8_0;

            [Token(Token = "0x6012E05")]
            static _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E05 token=0x6012E05 RVA=unavailable");
            }

            [Token(Token = "0x6012E06")]
            public _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E06 token=0x6012E06 RVA=unavailable");
            }

            [Token(Token = "0x6012E07")]
            internal DestroyedItem _003C_002Ector_003Eb__8_0(KeyValuePair<BattlePassItem, int> item)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E07 token=0x6012E07 RVA=unavailable");
            }
        }

        [Token(Token = "0x40101DB")]
        [FieldOffset(Offset = "0x0")]
        [JsonProperty("battlePassId")]
        public readonly MongoID BattlePassId;

        [Token(Token = "0x40101DC")]
        [FieldOffset(Offset = "0x0")]
        [JsonProperty("items")]
        public readonly IEnumerable<DestroyedItem> Items;

        [Token(Token = "0x1700309A")]
        [JsonProperty("Action")]
        public string Action
        {
            [Token(Token = "0x6012E01")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E01 token=0x6012E01 RVA=unavailable"); }
        }

        [Token(Token = "0x1700309B")]
        public override bool Queued
        {
            [Token(Token = "0x6012E02")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E02 token=0x6012E02 RVA=unavailable"); }
        }

        [Token(Token = "0x1700309C")]
        protected abstract string ActionName
        {
            [Token(Token = "0x6012E03")]
            get;
        }

        [Token(Token = "0x6012E04")]
        protected BattlePassOperationCommand(BattlePassOperationResult result, OwnerInfo owner)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E04 token=0x6012E04 RVA=unavailable");
        }
    }

    [Token(Token = "0x40101DA")]
    [FieldOffset(Offset = "0x0")]
    protected readonly TResult Result;

    [Token(Token = "0x17003099")]
    private IEnumerable<Item> EFT_002EInventoryLogic_002EOperations_002EIMultipleItemsOperation_002EItems
    {
        [Token(Token = "0x6012DFC")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DFC token=0x6012DFC RVA=unavailable"); }
    }

    [Token(Token = "0x6012DFD")]
    protected BattlePassOperation(ushort id, TResult battlePassResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DFD token=0x6012DFD RVA=unavailable");
    }

    [Token(Token = "0x6012DFE")]
    protected sealed override Task<IResult> ExecuteInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DFE token=0x6012DFE RVA=unavailable");
    }

    [Token(Token = "0x6012DFF")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DFF token=0x6012DFF RVA=unavailable");
    }

    [Token(Token = "0x6012E00")]
    public sealed override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E00 token=0x6012E00 RVA=unavailable");
    }
}
