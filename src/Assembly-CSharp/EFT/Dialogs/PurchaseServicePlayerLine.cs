// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.Dialogs;

[Token(Token = "0x2003405")]
public sealed class PurchaseServicePlayerLine : TraderDialogTextLine
{
    [Serializable]
    [Token(Token = "0x2003406")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4010AA6")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4010AA7")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Item, bool> _003C_003E9__11_0;

        [Token(Token = "0x6013BD7")]
        [Address(RVA = "0x1297810", Offset = "0x1296210", VA = "0x181297810")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BD7 token=0x6013BD7 RVA=0x1297810");
        }

        [Token(Token = "0x6013BD8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BD8 token=0x6013BD8 RVA=0x6C2000");
        }

        [Token(Token = "0x6013BD9")]
        [Address(RVA = "0x12978B0", Offset = "0x12962B0", VA = "0x1812978B0")]
        internal bool _003CGetDiscount_003Eb__11_0(Item x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BD9 token=0x6013BD9 RVA=0x12978B0");
        }
    }

    [Token(Token = "0x2003407")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass0_0
    {
        [Token(Token = "0x4010AA8")]
        [FieldOffset(Offset = "0x10")]
        public IDialogContext context;

        [Token(Token = "0x6013BDA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass0_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BDA token=0x6013BDA RVA=0x6C2000");
        }

        [Token(Token = "0x6013BDB")]
        [Address(RVA = "0x1297930", Offset = "0x1296330", VA = "0x181297930")]
        internal bool _003C_002Ector_003Eb__0(SubService subService)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BDB token=0x6013BDB RVA=0x1297930");
        }
    }

    [Token(Token = "0x4010AA1")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private readonly IReadOnlyList<DialogAction> Actions__BackingField;

    [Token(Token = "0x4010AA2")]
    [FieldOffset(Offset = "0x48")]
    private readonly TraderServiceAvailabilityData _serviceData;

    [Token(Token = "0x4010AA3")]
    [FieldOffset(Offset = "0x50")]
    private readonly InventoryController _inventoryController;

    [Token(Token = "0x4010AA4")]
    [FieldOffset(Offset = "0x58")]
    private readonly string _selectedSubServiceId;

    [Token(Token = "0x4010AA5")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private readonly DialogLineTextConstructor LineTextConstructor__BackingField;

    [Token(Token = "0x17003382")]
    public override IReadOnlyList<DialogAction> Actions
    {
        [Token(Token = "0x6013BD1")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013BD1 nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Actions__BackingField;
        }
    }

    [Token(Token = "0x17003383")]
    public override DialogLineTextConstructor LineTextConstructor
    {
        [Token(Token = "0x6013BD2")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013BD2 nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LineTextConstructor__BackingField;
        }
    }

    [Token(Token = "0x6013BD0")]
    [Address(RVA = "0x1295FC0", Offset = "0x12949C0", VA = "0x181295FC0")]
    public PurchaseServicePlayerLine(DialogLineTemplate template, IDialogContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BD0 token=0x6013BD0 RVA=0x1295FC0");
    }

    [Token(Token = "0x6013BD3")]
    [Address(RVA = "0x1296A80", Offset = "0x1295480", VA = "0x181296A80")]
    private DialogLineTextConstructor CreateLineConstructor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BD3 token=0x6013BD3 RVA=0x1296A80");
    }

    [Token(Token = "0x6013BD4")]
    [Address(RVA = "0x1296FC0", Offset = "0x12959C0", VA = "0x181296FC0")]
    private float GetDiscount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BD4 token=0x6013BD4 RVA=0x1296FC0");
    }

    [Token(Token = "0x6013BD5")]
    [Address(RVA = "0x12971D0", Offset = "0x1295BD0", VA = "0x1812971D0")]
    public static string ItemsToPayToString(Dictionary<MongoID, int> itemsToPay, float discount = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BD5 token=0x6013BD5 RVA=0x12971D0");
    }

    [Token(Token = "0x6013BD6")]
    [Address(RVA = "0x12976C0", Offset = "0x12960C0", VA = "0x1812976C0")]
    private bool CheckCanPurchaseService()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BD6 token=0x6013BD6 RVA=0x12976C0");
    }
}
