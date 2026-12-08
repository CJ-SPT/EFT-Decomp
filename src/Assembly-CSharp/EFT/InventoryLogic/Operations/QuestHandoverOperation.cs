// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using Il2CppDummyDll;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x20031B2")]
public sealed class QuestHandoverOperation : BaseQuestOperation
{
    [Serializable]
    [Token(Token = "0x20031B3")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40101C7")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40101C8")]
        [FieldOffset(Offset = "0x8")]
        public static Func<ItemsCount, DestroyedItem> _003C_003E9__0_0;

        [Token(Token = "0x6012DD6")]
        [Address(RVA = "0x11AF220", Offset = "0x11ADC20", VA = "0x1811AF220")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DD6 token=0x6012DD6 RVA=0x11AF220");
        }

        [Token(Token = "0x6012DD7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DD7 token=0x6012DD7 RVA=0x6C2000");
        }

        [Token(Token = "0x6012DD8")]
        [Address(RVA = "0x11710B0", Offset = "0x116FAB0", VA = "0x1811710B0")]
        internal DestroyedItem _003C_002Ector_003Eb__0_0(ItemsCount item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DD8 token=0x6012DD8 RVA=0x11710B0");
        }
    }

    [Token(Token = "0x40101C5")]
    [FieldOffset(Offset = "0x50")]
    private readonly QuestHandoverResult _result;

    [Token(Token = "0x40101C6")]
    [FieldOffset(Offset = "0x58")]
    private readonly DestroyedItem[] _handoverItems;

    [Token(Token = "0x6012DD1")]
    [Address(RVA = "0x11AECF0", Offset = "0x11AD6F0", VA = "0x1811AECF0")]
    internal QuestHandoverOperation(ushort id, QuestHandoverResult result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DD1 token=0x6012DD1 RVA=0x11AECF0");
    }

    [Token(Token = "0x6012DD2")]
    [Address(RVA = "0x11AEFF0", Offset = "0x11AD9F0", VA = "0x1811AEFF0", Slot = "13")]
    protected override Task<IResult> ExecuteAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DD2 token=0x6012DD2 RVA=0x11AEFF0");
    }

    [Token(Token = "0x6012DD3")]
    [Address(RVA = "0x11AF110", Offset = "0x11ADB10", VA = "0x1811AF110", Slot = "9")]
    public override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DD3 token=0x6012DD3 RVA=0x11AF110");
    }

    [Token(Token = "0x6012DD4")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DD4 token=0x6012DD4 RVA=0x6C2000");
    }

    [Token(Token = "0x6012DD5")]
    [Address(RVA = "0x11AF140", Offset = "0x11ADB40", VA = "0x1811AF140", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DD5 token=0x6012DD5 RVA=0x11AF140");
    }
}
