// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Diz.LanguageExtensions;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.InventoryLogic;

[Token(Token = "0x20030B7")]
public sealed class BindResult : ISyncOperation, IRollable, IOperationResult
{
    [Token(Token = "0x20030B8")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass0_0
    {
        [Token(Token = "0x400FED6")]
        [FieldOffset(Offset = "0x10")]
        public Item item;

        [Token(Token = "0x60129AD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass0_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129AD token=0x60129AD RVA=0x6C2000");
        }

        [Token(Token = "0x60129AE")]
        [Address(RVA = "0x116E130", Offset = "0x116CB30", VA = "0x18116E130")]
        internal bool _003CRun_003Eb__0(KeyValuePair<EBoundItem, Item> pair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129AE token=0x60129AE RVA=0x116E130");
        }
    }

    [Token(Token = "0x400FED2")]
    [FieldOffset(Offset = "0x10")]
    public readonly InventoryController Controller;

    [Token(Token = "0x400FED3")]
    [FieldOffset(Offset = "0x18")]
    public readonly Item Item;

    [Token(Token = "0x400FED4")]
    [FieldOffset(Offset = "0x20")]
    public readonly EBoundItem Index;

    [Token(Token = "0x400FED5")]
    [FieldOffset(Offset = "0x28")]
    [CanBeNull]
    private readonly List<UnbindResult> _unbindResults;

    [Token(Token = "0x60129A7")]
    [Address(RVA = "0x116D3A0", Offset = "0x116BDA0", VA = "0x18116D3A0")]
    public static OperationResult<BindResult> Run(InventoryController controller, Item item, EBoundItem index, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129A7 token=0x60129A7 RVA=0x116D3A0");
    }

    [Token(Token = "0x60129A8")]
    [Address(RVA = "0x116D980", Offset = "0x116C380", VA = "0x18116D980")]
    private BindResult(InventoryController controller, Item item, EBoundItem index, [CanBeNull] List<UnbindResult> unbindResults)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129A8 token=0x60129A8 RVA=0x116D980");
    }

    [Token(Token = "0x60129A9")]
    [Address(RVA = "0x116DA90", Offset = "0x116C490", VA = "0x18116DA90", Slot = "4")]
    public OperationResult Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129A9 token=0x60129A9 RVA=0x116DA90");
    }

    [Token(Token = "0x60129AA")]
    [Address(RVA = "0x116DBB0", Offset = "0x116C5B0", VA = "0x18116DBB0", Slot = "5")]
    public void RollBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129AA token=0x60129AA RVA=0x116DBB0");
    }

    [Token(Token = "0x60129AB")]
    [Address(RVA = "0x116DE90", Offset = "0x116C890", VA = "0x18116DE90", Slot = "6")]
    public void RaiseEvents(IItemOwner controller, CommandStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129AB token=0x60129AB RVA=0x116DE90");
    }

    [Token(Token = "0x60129AC")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "7")]
    public bool CanExecute(ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129AC token=0x60129AC RVA=0x746A10");
    }
}
