// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using Il2CppDummyDll;
using JetBrains.Annotations;
using Newtonsoft.Json;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x2003164")]
public sealed class MoveOperation : PossibleDestroyOperation<MoveResult>, IOneItemOperation, IInventoryOperation
{
    [Serializable]
    [Token(Token = "0x2003165")]
    public sealed class MoveCommand : CommandWithOwners
    {
        [Token(Token = "0x40100C9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        [JsonProperty("Action")]
        public string Action;

        [Token(Token = "0x40100CA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        [JsonProperty("item")]
        public string Item;

        [Token(Token = "0x40100CB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        [JsonProperty("to")]
        public BackEndInventoryController.FullItemLocation To;

        [Token(Token = "0x6012C99")]
        [Address(RVA = "0x1197500", Offset = "0x1195F00", VA = "0x181197500")]
        public MoveCommand()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C99 token=0x6012C99 RVA=0x1197500");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003166")]
    [CompilerGenerated]
    private struct _003CExecuteInternal_003Ed__18 : IAsyncStateMachine
    {
        [Token(Token = "0x40100CC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40100CD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x40100CE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MoveOperation _003C_003E4__this;

        [Token(Token = "0x40100CF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6012C9A")]
        [Address(RVA = "0x1197590", Offset = "0x1195F90", VA = "0x181197590", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C9A token=0x6012C9A RVA=0x1197590");
        }

        [Token(Token = "0x6012C9B")]
        [Address(RVA = "0x1198120", Offset = "0x1196B20", VA = "0x181198120", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C9B token=0x6012C9B RVA=0x1198120");
        }
    }

    [Token(Token = "0x40100C6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private readonly Item Item__BackingField;

    [Token(Token = "0x40100C7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private readonly ItemAddress From__BackingField;

    [Token(Token = "0x40100C8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private readonly ItemAddress To__BackingField;

    [Token(Token = "0x1700304E")]
    public override Item Item
    {
        [Token(Token = "0x6012C8D")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900", Slot = "16")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06012C8D nativeRVA=0x722900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Item__BackingField;
        }
    }

    [Token(Token = "0x1700304F")]
    protected override ItemAddress From
    {
        [Token(Token = "0x6012C8E")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60", Slot = "17")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06012C8E nativeRVA=0x702D60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.From__BackingField;
        }
    }

    [Token(Token = "0x17003050")]
    public ItemAddress To
    {
        [Token(Token = "0x6012C8F")]
        [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06012C8F nativeRVA=0x7229D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.To__BackingField;
        }
    }

    [Token(Token = "0x17003051")]
    private Item EFT_002EInventoryLogic_002EOperations_002EIOneItemOperation_002EItem1
    {
        [Token(Token = "0x6012C90")]
        [Address(RVA = "0x1196670", Offset = "0x1195070", VA = "0x181196670", Slot = "19")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C90 token=0x6012C90 RVA=0x1196670"); }
    }

    [Token(Token = "0x17003052")]
    private ItemAddress EFT_002EInventoryLogic_002EOperations_002EIOneItemOperation_002EFrom1
    {
        [Token(Token = "0x6012C91")]
        [Address(RVA = "0x1196690", Offset = "0x1195090", VA = "0x181196690", Slot = "20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C91 token=0x6012C91 RVA=0x1196690"); }
    }

    [Token(Token = "0x17003053")]
    private ItemAddress EFT_002EInventoryLogic_002EOperations_002EIOneItemOperation_002ETo1
    {
        [Token(Token = "0x6012C92")]
        [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0", Slot = "21")]
        get
        {
            // Reimplemented token=0x06012C92 nativeRVA=0x7229D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.To__BackingField;
        }
    }

    [Token(Token = "0x17003054")]
    protected override bool DestroysMainItem
    {
        [Token(Token = "0x6012C93")]
        [Address(RVA = "0x11966B0", Offset = "0x11950B0", VA = "0x1811966B0", Slot = "18")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C93 token=0x6012C93 RVA=0x11966B0"); }
    }

    [Token(Token = "0x6012C94")]
    [Address(RVA = "0x1196990", Offset = "0x1195390", VA = "0x181196990")]
    internal MoveOperation(ushort id, ItemController controller, MoveResult moveResult, [CanBeNull] IEnumerable<ItemsCount> itemsToDestroy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C94 token=0x6012C94 RVA=0x1196990");
    }

    [Token(Token = "0x6012C95")]
    [Address(RVA = "0x1196B60", Offset = "0x1195560", VA = "0x181196B60", Slot = "13")]
    [AsyncStateMachine(typeof(_003CExecuteInternal_003Ed__18))]
    protected override Task<IResult> ExecuteInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C95 token=0x6012C95 RVA=0x1196B60");
    }

    [Token(Token = "0x6012C96")]
    [Address(RVA = "0x1196CE0", Offset = "0x11956E0", VA = "0x181196CE0", Slot = "9")]
    public override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C96 token=0x6012C96 RVA=0x1196CE0");
    }

    [Token(Token = "0x6012C97")]
    [Address(RVA = "0x1196F40", Offset = "0x1195940", VA = "0x181196F40", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C97 token=0x6012C97 RVA=0x1196F40");
    }

    [Token(Token = "0x6012C98")]
    [Address(RVA = "0x1197150", Offset = "0x1195B50", VA = "0x181197150", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C98 token=0x6012C98 RVA=0x1197150");
    }
}
