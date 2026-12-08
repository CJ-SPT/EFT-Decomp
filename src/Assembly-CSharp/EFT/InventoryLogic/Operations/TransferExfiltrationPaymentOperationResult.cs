// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Diz.LanguageExtensions;
using EFT.Interactive;
using Il2CppDummyDll;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x20031A0")]
public sealed class TransferExfiltrationPaymentOperationResult : ISyncOperationResult, ISyncOperation, IRollable, IOperationResult
{
    [Serializable]
    [Token(Token = "0x20031A1")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x401018F")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4010190")]
        [FieldOffset(Offset = "0x8")]
        public static Func<ItemsCount, DestroyedItem> _003C_003E9__10_0;

        [Token(Token = "0x6012D96")]
        [Address(RVA = "0x11AA690", Offset = "0x11A9090", VA = "0x1811AA690")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D96 token=0x6012D96 RVA=0x11AA690");
        }

        [Token(Token = "0x6012D97")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D97 token=0x6012D97 RVA=0x6C2000");
        }

        [Token(Token = "0x6012D98")]
        [Address(RVA = "0x11710B0", Offset = "0x116FAB0", VA = "0x1811710B0")]
        internal DestroyedItem _003CToDescriptor_003Eb__10_0(ItemsCount item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D98 token=0x6012D98 RVA=0x11710B0");
        }
    }

    [Token(Token = "0x20031A2")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass9_0
    {
        [Token(Token = "0x4010191")]
        [FieldOffset(Offset = "0x10")]
        public ItemController itemController;

        [Token(Token = "0x6012D99")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass9_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D99 token=0x6012D99 RVA=0x6C2000");
        }

        [Token(Token = "0x6012D9A")]
        [Address(RVA = "0x11AA730", Offset = "0x11A9130", VA = "0x1811AA730")]
        internal bool _003CCanExecute_003Eb__0(IOperationResult operationResult)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D9A token=0x6012D9A RVA=0x11AA730");
        }
    }

    [Token(Token = "0x401018A")]
    [FieldOffset(Offset = "0x10")]
    public readonly string PointName;

    [Token(Token = "0x401018B")]
    [FieldOffset(Offset = "0x18")]
    public readonly IReadOnlyCollection<ItemsCount> Items;

    [Token(Token = "0x401018C")]
    [FieldOffset(Offset = "0x20")]
    private readonly Player _player;

    [Token(Token = "0x401018D")]
    [FieldOffset(Offset = "0x28")]
    private readonly ExfiltrationPoint _point;

    [Token(Token = "0x401018E")]
    [FieldOffset(Offset = "0x30")]
    private readonly IReadOnlyList<IOperationResult> _operationResults;

    [Token(Token = "0x6012D90")]
    [Address(RVA = "0x11A9C00", Offset = "0x11A8600", VA = "0x1811A9C00")]
    public TransferExfiltrationPaymentOperationResult(
        Player player,
        ExfiltrationPoint point,
        IReadOnlyCollection<ItemsCount> items,
        IReadOnlyList<IOperationResult> operationResults
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D90 token=0x6012D90 RVA=0x11A9C00");
    }

    [Token(Token = "0x6012D91")]
    [Address(RVA = "0x11A9DD0", Offset = "0x11A87D0", VA = "0x1811A9DD0", Slot = "5")]
    public void RollBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D91 token=0x6012D91 RVA=0x11A9DD0");
    }

    [Token(Token = "0x6012D92")]
    [Address(RVA = "0x11A9E10", Offset = "0x11A8810", VA = "0x1811A9E10", Slot = "4")]
    public OperationResult Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D92 token=0x6012D92 RVA=0x11A9E10");
    }

    [Token(Token = "0x6012D93")]
    [Address(RVA = "0x11A9FF0", Offset = "0x11A89F0", VA = "0x1811A9FF0", Slot = "6")]
    public void RaiseEvents(IItemOwner controller, CommandStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D93 token=0x6012D93 RVA=0x11A9FF0");
    }

    [Token(Token = "0x6012D94")]
    [Address(RVA = "0x11AA270", Offset = "0x11A8C70", VA = "0x1811AA270", Slot = "7")]
    public bool CanExecute(ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D94 token=0x6012D94 RVA=0x11AA270");
    }

    [Token(Token = "0x6012D95")]
    [Address(RVA = "0x11AA390", Offset = "0x11A8D90", VA = "0x1811AA390")]
    public InventoryOperationDescriptor ToDescriptor(IOperationInfo operation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D95 token=0x6012D95 RVA=0x11AA390");
    }
}
