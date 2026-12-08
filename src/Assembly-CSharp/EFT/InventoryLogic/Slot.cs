// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Diz.Binding;
using Diz.LanguageExtensions;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002DFD")]
public class Slot : IContainer, IItemContainer
{
    [Token(Token = "0x2002DFE")]
    private sealed class ProtectedSlotItemAddress : SlotItemAddress
    {
        [Token(Token = "0x6011B7D")]
        [Address(RVA = "0xC70F40", Offset = "0xC6F940", VA = "0x180C70F40")]
        public ProtectedSlotItemAddress(Slot slot)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B7D token=0x6011B7D RVA=0xC70F40");
        }
    }

    [Token(Token = "0x2002DFF")]
    public class EquippedLockedSlot : InventoryError
    {
        [Token(Token = "0x6011B7E")]
        [Address(RVA = "0x108B0E0", Offset = "0x1089AE0", VA = "0x18108B0E0", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B7E token=0x6011B7E RVA=0x108B0E0");
        }

        [Token(Token = "0x6011B7F")]
        [Address(RVA = "0x108B120", Offset = "0x1089B20", VA = "0x18108B120", Slot = "4")]
        public override string GetLocalizedDescription()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B7F token=0x6011B7F RVA=0x108B120");
        }

        [Token(Token = "0x6011B80")]
        [Address(RVA = "0x10848C0", Offset = "0x10832C0", VA = "0x1810848C0")]
        public EquippedLockedSlot()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B80 token=0x6011B80 RVA=0x10848C0");
        }
    }

    [Token(Token = "0x2002E00")]
    public class SlotLockedError : InventoryError
    {
        [Token(Token = "0x400F600")]
        [FieldOffset(Offset = "0x10")]
        public readonly Slot Slot;

        [Token(Token = "0x6011B81")]
        [Address(RVA = "0xCC7F00", Offset = "0xCC6900", VA = "0x180CC7F00")]
        public SlotLockedError(Slot slot)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B81 token=0x6011B81 RVA=0xCC7F00");
        }

        [Token(Token = "0x6011B82")]
        [Address(RVA = "0x108B200", Offset = "0x1089C00", VA = "0x18108B200", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B82 token=0x6011B82 RVA=0x108B200");
        }

        [Token(Token = "0x6011B83")]
        [Address(RVA = "0x108B270", Offset = "0x1089C70", VA = "0x18108B270", Slot = "4")]
        public override string GetLocalizedDescription()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B83 token=0x6011B83 RVA=0x108B270");
        }
    }

    [Token(Token = "0x2002E01")]
    public class SlotBlockedError : InventoryError
    {
        [Serializable]
        [Token(Token = "0x2002E02")]
        [CompilerGenerated]
        private sealed class _003C_003Ec
        {
            [Token(Token = "0x400F603")]
            [FieldOffset(Offset = "0x0")]
            public static readonly _003C_003Ec _003C_003E9;

            [Token(Token = "0x400F604")]
            [FieldOffset(Offset = "0x8")]
            public static Func<Slot, string> _003C_003E9__3_0;

            [Token(Token = "0x400F605")]
            [FieldOffset(Offset = "0x10")]
            public static Func<Slot, string> _003C_003E9__4_0;

            [Token(Token = "0x6011B87")]
            [Address(RVA = "0x108B910", Offset = "0x108A310", VA = "0x18108B910")]
            static _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B87 token=0x6011B87 RVA=0x108B910");
            }

            [Token(Token = "0x6011B88")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B88 token=0x6011B88 RVA=0x6C2000");
            }

            [Token(Token = "0x6011B89")]
            [Address(RVA = "0x108B9B0", Offset = "0x108A3B0", VA = "0x18108B9B0")]
            internal string _003CToString_003Eb__3_0(Slot x)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B89 token=0x6011B89 RVA=0x108B9B0");
            }

            [Token(Token = "0x6011B8A")]
            [Address(RVA = "0x108BA70", Offset = "0x108A470", VA = "0x18108BA70")]
            internal string _003CGetLocalizedDescription_003Eb__4_0(Slot x)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B8A token=0x6011B8A RVA=0x108BA70");
            }
        }

        [Token(Token = "0x400F601")]
        [FieldOffset(Offset = "0x10")]
        public readonly Item Item;

        [Token(Token = "0x400F602")]
        [FieldOffset(Offset = "0x18")]
        public readonly Slot Slot;

        [Token(Token = "0x6011B84")]
        [Address(RVA = "0x106FBB0", Offset = "0x106E5B0", VA = "0x18106FBB0")]
        public SlotBlockedError(Item item, Slot slot)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B84 token=0x6011B84 RVA=0x106FBB0");
        }

        [Token(Token = "0x6011B85")]
        [Address(RVA = "0x108B310", Offset = "0x1089D10", VA = "0x18108B310", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B85 token=0x6011B85 RVA=0x108B310");
        }

        [Token(Token = "0x6011B86")]
        [Address(RVA = "0x108B6F0", Offset = "0x108A0F0", VA = "0x18108B6F0", Slot = "4")]
        public override string GetLocalizedDescription()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B86 token=0x6011B86 RVA=0x108B6F0");
        }
    }

    [Token(Token = "0x2002E03")]
    public class ConflictingSlotBlockedError : InventoryError
    {
        [Token(Token = "0x400F606")]
        [FieldOffset(Offset = "0x10")]
        public readonly Item Item;

        [Token(Token = "0x400F607")]
        [FieldOffset(Offset = "0x18")]
        public readonly Slot Slot;

        [Token(Token = "0x400F608")]
        [FieldOffset(Offset = "0x20")]
        public readonly Slot ConflictingSlot;

        [Token(Token = "0x6011B8B")]
        [Address(RVA = "0x1081490", Offset = "0x107FE90", VA = "0x181081490")]
        public ConflictingSlotBlockedError(Item item, Slot slot, Slot conflictingSlot)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B8B token=0x6011B8B RVA=0x1081490");
        }

        [Token(Token = "0x6011B8C")]
        [Address(RVA = "0x108BB40", Offset = "0x108A540", VA = "0x18108BB40", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B8C token=0x6011B8C RVA=0x108BB40");
        }

        [Token(Token = "0x6011B8D")]
        [Address(RVA = "0x108BD00", Offset = "0x108A700", VA = "0x18108BD00", Slot = "4")]
        public override string GetLocalizedDescription()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B8D token=0x6011B8D RVA=0x108BD00");
        }
    }

    [Token(Token = "0x2002E04")]
    public class TooLargeStackError : InventoryError
    {
        [Token(Token = "0x400F609")]
        [FieldOffset(Offset = "0x10")]
        public readonly Item Item;

        [Token(Token = "0x400F60A")]
        [FieldOffset(Offset = "0x18")]
        public readonly Slot Slot;

        [Token(Token = "0x400F60B")]
        [FieldOffset(Offset = "0x20")]
        public readonly int MaxAllowedCount;

        [Token(Token = "0x6011B8E")]
        [Address(RVA = "0x108BDD0", Offset = "0x108A7D0", VA = "0x18108BDD0")]
        public TooLargeStackError(Item item, Slot slot, int maxAllowedCount)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B8E token=0x6011B8E RVA=0x108BDD0");
        }

        [Token(Token = "0x6011B8F")]
        [Address(RVA = "0x108BEF0", Offset = "0x108A8F0", VA = "0x18108BEF0", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B8F token=0x6011B8F RVA=0x108BEF0");
        }
    }

    [Token(Token = "0x2002E05")]
    public class InstallNotExaminedError : InventoryError
    {
        [Token(Token = "0x400F60C")]
        [FieldOffset(Offset = "0x10")]
        public readonly Item Item;

        [Token(Token = "0x400F60D")]
        [FieldOffset(Offset = "0x18")]
        public readonly Slot Slot;

        [Token(Token = "0x6011B90")]
        [Address(RVA = "0x106FBB0", Offset = "0x106E5B0", VA = "0x18106FBB0")]
        public InstallNotExaminedError(Item item, Slot slot)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B90 token=0x6011B90 RVA=0x106FBB0");
        }

        [Token(Token = "0x6011B91")]
        [Address(RVA = "0x108C0F0", Offset = "0x108AAF0", VA = "0x18108C0F0", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B91 token=0x6011B91 RVA=0x108C0F0");
        }

        [Token(Token = "0x6011B92")]
        [Address(RVA = "0x108C1B0", Offset = "0x108ABB0", VA = "0x18108C1B0", Slot = "4")]
        public override string GetLocalizedDescription()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B92 token=0x6011B92 RVA=0x108C1B0");
        }
    }

    [Token(Token = "0x2002E06")]
    public class TakeNotExaminedError : InventoryError
    {
        [Token(Token = "0x400F60E")]
        [FieldOffset(Offset = "0x10")]
        public readonly Item Item;

        [Token(Token = "0x400F60F")]
        [FieldOffset(Offset = "0x18")]
        public readonly Slot Slot;

        [Token(Token = "0x6011B93")]
        [Address(RVA = "0x106FBB0", Offset = "0x106E5B0", VA = "0x18106FBB0")]
        public TakeNotExaminedError(Item item, Slot slot)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B93 token=0x6011B93 RVA=0x106FBB0");
        }

        [Token(Token = "0x6011B94")]
        [Address(RVA = "0x108C2C0", Offset = "0x108ACC0", VA = "0x18108C2C0", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B94 token=0x6011B94 RVA=0x108C2C0");
        }

        [Token(Token = "0x6011B95")]
        [Address(RVA = "0x108C380", Offset = "0x108AD80", VA = "0x18108C380", Slot = "4")]
        public override string GetLocalizedDescription()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B95 token=0x6011B95 RVA=0x108C380");
        }
    }

    [Token(Token = "0x2002E07")]
    public class MissingVitalPartsError : InventoryError
    {
        [Serializable]
        [Token(Token = "0x2002E08")]
        [CompilerGenerated]
        private sealed class _003C_003Ec
        {
            [Token(Token = "0x400F613")]
            [FieldOffset(Offset = "0x0")]
            public static readonly _003C_003Ec _003C_003E9;

            [Token(Token = "0x400F614")]
            [FieldOffset(Offset = "0x8")]
            public static Func<Slot, string> _003C_003E9__4_0;

            [Token(Token = "0x400F615")]
            [FieldOffset(Offset = "0x10")]
            public static Func<Slot, string> _003C_003E9__5_0;

            [Token(Token = "0x6011B99")]
            [Address(RVA = "0x108CA80", Offset = "0x108B480", VA = "0x18108CA80")]
            static _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B99 token=0x6011B99 RVA=0x108CA80");
            }

            [Token(Token = "0x6011B9A")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B9A token=0x6011B9A RVA=0x6C2000");
            }

            [Token(Token = "0x6011B9B")]
            [Address(RVA = "0x108CB20", Offset = "0x108B520", VA = "0x18108CB20")]
            internal string _003CToString_003Eb__4_0(Slot x)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B9B token=0x6011B9B RVA=0x108CB20");
            }

            [Token(Token = "0x6011B9C")]
            [Address(RVA = "0x108CB40", Offset = "0x108B540", VA = "0x18108CB40")]
            internal string _003CGetLocalizedDescription_003Eb__5_0(Slot x)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B9C token=0x6011B9C RVA=0x108CB40");
            }
        }

        [Token(Token = "0x400F610")]
        [FieldOffset(Offset = "0x10")]
        public readonly Item Item;

        [Token(Token = "0x400F611")]
        [FieldOffset(Offset = "0x18")]
        public readonly IContainer Container;

        [Token(Token = "0x400F612")]
        [FieldOffset(Offset = "0x20")]
        public IEnumerable<Slot> MissingParts;

        [Token(Token = "0x6011B96")]
        [Address(RVA = "0x1081490", Offset = "0x107FE90", VA = "0x181081490")]
        public MissingVitalPartsError(Item item, IContainer container, IEnumerable<Slot> missingParts)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B96 token=0x6011B96 RVA=0x1081490");
        }

        [Token(Token = "0x6011B97")]
        [Address(RVA = "0x108C490", Offset = "0x108AE90", VA = "0x18108C490", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B97 token=0x6011B97 RVA=0x108C490");
        }

        [Token(Token = "0x6011B98")]
        [Address(RVA = "0x108C860", Offset = "0x108B260", VA = "0x18108C860", Slot = "4")]
        public override string GetLocalizedDescription()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B98 token=0x6011B98 RVA=0x108C860");
        }
    }

    [Token(Token = "0x2002E09")]
    public class SlotNotEmptyError : InventoryError
    {
        [Token(Token = "0x400F616")]
        [FieldOffset(Offset = "0x10")]
        public readonly Item Item;

        [Token(Token = "0x400F617")]
        [FieldOffset(Offset = "0x18")]
        public readonly Slot Slot;

        [Token(Token = "0x6011B9D")]
        [Address(RVA = "0x106FBB0", Offset = "0x106E5B0", VA = "0x18106FBB0")]
        public SlotNotEmptyError(Item item, Slot slot)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B9D token=0x6011B9D RVA=0x106FBB0");
        }

        [Token(Token = "0x6011B9E")]
        [Address(RVA = "0x108CBD0", Offset = "0x108B5D0", VA = "0x18108CBD0", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B9E token=0x6011B9E RVA=0x108CBD0");
        }

        [Token(Token = "0x6011B9F")]
        [Address(RVA = "0x108CD60", Offset = "0x108B760", VA = "0x18108CD60", Slot = "4")]
        public override string GetLocalizedDescription()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B9F token=0x6011B9F RVA=0x108CD60");
        }
    }

    [Token(Token = "0x2002E0A")]
    public class ItemFiltersWontAllowError : InventoryError
    {
        [Serializable]
        [Token(Token = "0x2002E0B")]
        [CompilerGenerated]
        private sealed class _003C_003Ec
        {
            [Token(Token = "0x400F61A")]
            [FieldOffset(Offset = "0x0")]
            public static readonly _003C_003Ec _003C_003E9;

            [Token(Token = "0x400F61B")]
            [FieldOffset(Offset = "0x8")]
            public static Func<ItemFilter, IEnumerable<MongoID>> _003C_003E9__3_0;

            [Token(Token = "0x400F61C")]
            [FieldOffset(Offset = "0x10")]
            public static Func<MongoID, string> _003C_003E9__3_1;

            [Token(Token = "0x400F61D")]
            [FieldOffset(Offset = "0x18")]
            public static Func<ItemFilter, bool> _003C_003E9__3_2;

            [Token(Token = "0x400F61E")]
            [FieldOffset(Offset = "0x20")]
            public static Func<ItemFilter, IEnumerable<MongoID>> _003C_003E9__3_3;

            [Token(Token = "0x400F61F")]
            [FieldOffset(Offset = "0x28")]
            public static Func<MongoID, string> _003C_003E9__3_4;

            [Token(Token = "0x6011BA3")]
            [Address(RVA = "0x108D8F0", Offset = "0x108C2F0", VA = "0x18108D8F0")]
            static _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BA3 token=0x6011BA3 RVA=0x108D8F0");
            }

            [Token(Token = "0x6011BA4")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BA4 token=0x6011BA4 RVA=0x6C2000");
            }

            [Token(Token = "0x6011BA5")]
            [Address(RVA = "0xAD7900", Offset = "0xAD6300", VA = "0x180AD7900")]
            internal IEnumerable<MongoID> _003CToString_003Eb__3_0(ItemFilter x)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BA5 token=0x6011BA5 RVA=0xAD7900");
            }

            [Token(Token = "0x6011BA6")]
            [Address(RVA = "0x108D990", Offset = "0x108C390", VA = "0x18108D990")]
            internal string _003CToString_003Eb__3_1(MongoID x)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BA6 token=0x6011BA6 RVA=0x108D990");
            }

            [Token(Token = "0x6011BA7")]
            [Address(RVA = "0x1082450", Offset = "0x1080E50", VA = "0x181082450")]
            internal bool _003CToString_003Eb__3_2(ItemFilter x)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BA7 token=0x6011BA7 RVA=0x1082450");
            }

            [Token(Token = "0x6011BA8")]
            [Address(RVA = "0x1082470", Offset = "0x1080E70", VA = "0x181082470")]
            internal IEnumerable<MongoID> _003CToString_003Eb__3_3(ItemFilter x)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BA8 token=0x6011BA8 RVA=0x1082470");
            }

            [Token(Token = "0x6011BA9")]
            [Address(RVA = "0x108DAC0", Offset = "0x108C4C0", VA = "0x18108DAC0")]
            internal string _003CToString_003Eb__3_4(MongoID x)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BA9 token=0x6011BA9 RVA=0x108DAC0");
            }
        }

        [Token(Token = "0x400F618")]
        [FieldOffset(Offset = "0x10")]
        public readonly Item Item;

        [Token(Token = "0x400F619")]
        [FieldOffset(Offset = "0x18")]
        public readonly Slot Slot;

        [Token(Token = "0x6011BA0")]
        [Address(RVA = "0x106FBB0", Offset = "0x106E5B0", VA = "0x18106FBB0")]
        public ItemFiltersWontAllowError(Item item, Slot slot)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BA0 token=0x6011BA0 RVA=0x106FBB0");
        }

        [Token(Token = "0x6011BA1")]
        [Address(RVA = "0x108CE30", Offset = "0x108B830", VA = "0x18108CE30", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BA1 token=0x6011BA1 RVA=0x108CE30");
        }

        [Token(Token = "0x6011BA2")]
        [Address(RVA = "0x108D850", Offset = "0x108C250", VA = "0x18108D850", Slot = "4")]
        public override string GetLocalizedDescription()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BA2 token=0x6011BA2 RVA=0x108D850");
        }
    }

    [Token(Token = "0x2002E0C")]
    public class ConflictingItemError : InventoryError
    {
        [Token(Token = "0x400F620")]
        [FieldOffset(Offset = "0x10")]
        public readonly Item Item;

        [Token(Token = "0x400F621")]
        [FieldOffset(Offset = "0x18")]
        public readonly Item RootItem;

        [Token(Token = "0x400F622")]
        [FieldOffset(Offset = "0x20")]
        public readonly Item ConflictingItem;

        [Token(Token = "0x6011BAA")]
        [Address(RVA = "0x1081490", Offset = "0x107FE90", VA = "0x181081490")]
        public ConflictingItemError(Item item, Item rootItem, Item conflictingItem)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BAA token=0x6011BAA RVA=0x1081490");
        }

        [Token(Token = "0x6011BAB")]
        [Address(RVA = "0x108DBF0", Offset = "0x108C5F0", VA = "0x18108DBF0", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BAB token=0x6011BAB RVA=0x108DBF0");
        }

        [Token(Token = "0x6011BAC")]
        [Address(RVA = "0x108DD60", Offset = "0x108C760", VA = "0x18108DD60", Slot = "4")]
        public override string GetLocalizedDescription()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BAC token=0x6011BAC RVA=0x108DD60");
        }
    }

    [Token(Token = "0x2002E0D")]
    public class CantAttachWhileFoldedError : InventoryError
    {
        [Token(Token = "0x400F623")]
        [FieldOffset(Offset = "0x10")]
        public readonly Item Item;

        [Token(Token = "0x400F624")]
        [FieldOffset(Offset = "0x18")]
        public readonly Item RootItem;

        [Token(Token = "0x6011BAD")]
        [Address(RVA = "0x106FBB0", Offset = "0x106E5B0", VA = "0x18106FBB0")]
        public CantAttachWhileFoldedError(Item item, Item rootItem)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BAD token=0x6011BAD RVA=0x106FBB0");
        }

        [Token(Token = "0x6011BAE")]
        [Address(RVA = "0x108DEB0", Offset = "0x108C8B0", VA = "0x18108DEB0", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BAE token=0x6011BAE RVA=0x108DEB0");
        }

        [Token(Token = "0x6011BAF")]
        [Address(RVA = "0x108DF50", Offset = "0x108C950", VA = "0x18108DF50", Slot = "4")]
        public override string GetLocalizedDescription()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BAF token=0x6011BAF RVA=0x108DF50");
        }
    }

    [Token(Token = "0x2002E0E")]
    private sealed class ItemNotInSlotError : InventoryError
    {
        [Token(Token = "0x400F625")]
        [FieldOffset(Offset = "0x10")]
        private readonly string _itemId;

        [Token(Token = "0x400F626")]
        [FieldOffset(Offset = "0x18")]
        private readonly Item _item;

        [Token(Token = "0x400F627")]
        [FieldOffset(Offset = "0x20")]
        private readonly Slot _slot;

        [Token(Token = "0x6011BB0")]
        [Address(RVA = "0x108DFF0", Offset = "0x108C9F0", VA = "0x18108DFF0")]
        public ItemNotInSlotError(Item item, Slot slot)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BB0 token=0x6011BB0 RVA=0x108DFF0");
        }

        [Token(Token = "0x6011BB1")]
        [Address(RVA = "0x108E160", Offset = "0x108CB60", VA = "0x18108E160", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BB1 token=0x6011BB1 RVA=0x108E160");
        }
    }

    [Token(Token = "0x2002E0F")]
    [CompilerGenerated]
    private sealed class _003CGetColliderTypes_003Ed__57
        : IEnumerable<EBodyPartColliderType>,
            IEnumerable,
            IEnumerator<EBodyPartColliderType>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x400F628")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400F629")]
        [FieldOffset(Offset = "0x14")]
        private EBodyPartColliderType _003C_003E2__current;

        [Token(Token = "0x400F62A")]
        [FieldOffset(Offset = "0x18")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400F62B")]
        [FieldOffset(Offset = "0x20")]
        public Slot _003C_003E4__this;

        [Token(Token = "0x400F62C")]
        [FieldOffset(Offset = "0x28")]
        private ItemFilter[] _003C_003E7__wrap1;

        [Token(Token = "0x400F62D")]
        [FieldOffset(Offset = "0x30")]
        private int _003C_003E7__wrap2;

        [Token(Token = "0x400F62E")]
        [FieldOffset(Offset = "0x38")]
        private EBodyPartColliderType[] _003C_003E7__wrap3;

        [Token(Token = "0x400F62F")]
        [FieldOffset(Offset = "0x40")]
        private int _003C_003E7__wrap4;

        [Token(Token = "0x17002C1A")]
        private EBodyPartColliderType System_002ECollections_002EGeneric_002EIEnumerator_003CEBodyPartColliderType_003E_002ECurrent
        {
            [Token(Token = "0x6011BB5")]
            [Address(RVA = "0x871A20", Offset = "0x870420", VA = "0x180871A20", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BB5 token=0x6011BB5 RVA=0x871A20"); }
        }

        [Token(Token = "0x17002C1B")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6011BB7")]
            [Address(RVA = "0x108E470", Offset = "0x108CE70", VA = "0x18108E470", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BB7 token=0x6011BB7 RVA=0x108E470"); }
        }

        [Token(Token = "0x6011BB2")]
        [Address(RVA = "0x1060EB0", Offset = "0x105F8B0", VA = "0x181060EB0")]
        [DebuggerHidden]
        public _003CGetColliderTypes_003Ed__57(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BB2 token=0x6011BB2 RVA=0x1060EB0");
        }

        [Token(Token = "0x6011BB3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BB3 token=0x6011BB3 RVA=0x6C2000");
        }

        [Token(Token = "0x6011BB4")]
        [Address(RVA = "0x108E250", Offset = "0x108CC50", VA = "0x18108E250", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BB4 token=0x6011BB4 RVA=0x108E250");
        }

        [Token(Token = "0x6011BB6")]
        [Address(RVA = "0x108E430", Offset = "0x108CE30", VA = "0x18108E430", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BB6 token=0x6011BB6 RVA=0x108E430");
        }

        [Token(Token = "0x6011BB8")]
        [Address(RVA = "0x108E4C0", Offset = "0x108CEC0", VA = "0x18108E4C0", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<EBodyPartColliderType> System_002ECollections_002EGeneric_002EIEnumerable_003CEBodyPartColliderType_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BB8 token=0x6011BB8 RVA=0x108E4C0");
        }

        [Token(Token = "0x6011BB9")]
        [Address(RVA = "0x108E4C0", Offset = "0x108CEC0", VA = "0x18108E4C0", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BB9 token=0x6011BB9 RVA=0x108E4C0");
        }
    }

    [Token(Token = "0x2002E10")]
    [CompilerGenerated]
    private sealed class _003CGetConflictingSlot_003Ed__61 : IEnumerable<Slot>, IEnumerable, IEnumerator<Slot>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400F630")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400F631")]
        [FieldOffset(Offset = "0x18")]
        private Slot _003C_003E2__current;

        [Token(Token = "0x400F632")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400F633")]
        [FieldOffset(Offset = "0x28")]
        public Slot _003C_003E4__this;

        [Token(Token = "0x400F634")]
        [FieldOffset(Offset = "0x30")]
        private Item item;

        [Token(Token = "0x400F635")]
        [FieldOffset(Offset = "0x38")]
        public Item _003C_003E3__item;

        [Token(Token = "0x400F636")]
        [FieldOffset(Offset = "0x40")]
        private string[] _003C_003E7__wrap1;

        [Token(Token = "0x400F637")]
        [FieldOffset(Offset = "0x48")]
        private int _003C_003E7__wrap2;

        [Token(Token = "0x17002C1C")]
        private Slot System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EInventoryLogic_002ESlot_003E_002ECurrent
        {
            [Token(Token = "0x6011BBD")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BBD token=0x6011BBD RVA=0x765DD0"); }
        }

        [Token(Token = "0x17002C1D")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6011BBF")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BBF token=0x6011BBF RVA=0x765DD0"); }
        }

        [Token(Token = "0x6011BBA")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CGetConflictingSlot_003Ed__61(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BBA token=0x6011BBA RVA=0x76B320");
        }

        [Token(Token = "0x6011BBB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BBB token=0x6011BBB RVA=0x6C2000");
        }

        [Token(Token = "0x6011BBC")]
        [Address(RVA = "0x108E590", Offset = "0x108CF90", VA = "0x18108E590", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BBC token=0x6011BBC RVA=0x108E590");
        }

        [Token(Token = "0x6011BBE")]
        [Address(RVA = "0x108E780", Offset = "0x108D180", VA = "0x18108E780", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BBE token=0x6011BBE RVA=0x108E780");
        }

        [Token(Token = "0x6011BC0")]
        [Address(RVA = "0x108E7C0", Offset = "0x108D1C0", VA = "0x18108E7C0", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<Slot> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EInventoryLogic_002ESlot_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BC0 token=0x6011BC0 RVA=0x108E7C0");
        }

        [Token(Token = "0x6011BC1")]
        [Address(RVA = "0x108E7C0", Offset = "0x108D1C0", VA = "0x18108E7C0", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BC1 token=0x6011BC1 RVA=0x108E7C0");
        }
    }

    [Token(Token = "0x2002E11")]
    [CompilerGenerated]
    private sealed class _003Cget_Items_003Ed__33 : IEnumerable<Item>, IEnumerable, IEnumerator<Item>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400F638")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400F639")]
        [FieldOffset(Offset = "0x18")]
        private Item _003C_003E2__current;

        [Token(Token = "0x400F63A")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400F63B")]
        [FieldOffset(Offset = "0x28")]
        public Slot _003C_003E4__this;

        [Token(Token = "0x17002C1E")]
        private Item System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EInventoryLogic_002EItem_003E_002ECurrent
        {
            [Token(Token = "0x6011BC5")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BC5 token=0x6011BC5 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17002C1F")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6011BC7")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BC7 token=0x6011BC7 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6011BC2")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003Cget_Items_003Ed__33(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BC2 token=0x6011BC2 RVA=0x76B320");
        }

        [Token(Token = "0x6011BC3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BC3 token=0x6011BC3 RVA=0x6C2000");
        }

        [Token(Token = "0x6011BC4")]
        [Address(RVA = "0x108E910", Offset = "0x108D310", VA = "0x18108E910", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BC4 token=0x6011BC4 RVA=0x108E910");
        }

        [Token(Token = "0x6011BC6")]
        [Address(RVA = "0x108EA00", Offset = "0x108D400", VA = "0x18108EA00", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BC6 token=0x6011BC6 RVA=0x108EA00");
        }

        [Token(Token = "0x6011BC8")]
        [Address(RVA = "0x108EA40", Offset = "0x108D440", VA = "0x18108EA40", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<Item> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EInventoryLogic_002EItem_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BC8 token=0x6011BC8 RVA=0x108EA40");
        }

        [Token(Token = "0x6011BC9")]
        [Address(RVA = "0x108EA40", Offset = "0x108D440", VA = "0x18108EA40", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BC9 token=0x6011BC9 RVA=0x108EA40");
        }
    }

    [Token(Token = "0x400F5ED")]
    private const string SPECIAL_SLOT_PREFIX = "SpecialSlot";

    [Token(Token = "0x400F5EE")]
    public const string BUILD_SLOT = "BuildSlot";

    [Token(Token = "0x400F5EF")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action<Item> m_OnAddOrRemoveItem;

    [Token(Token = "0x400F5F0")]
    [FieldOffset(Offset = "0x18")]
    public readonly bool Required;

    [Token(Token = "0x400F5F1")]
    [FieldOffset(Offset = "0x20")]
    private readonly BindableState<Item> _reactiveContainedItem;

    [Token(Token = "0x400F5F2")]
    [FieldOffset(Offset = "0x28")]
    public Dictionary<string, Slot> ConflictingSlots;

    [Token(Token = "0x400F5F3")]
    [FieldOffset(Offset = "0x30")]
    public readonly List<Slot> BlockerSlots;

    [Token(Token = "0x400F5F4")]
    [FieldOffset(Offset = "0x38")]
    private string _cachedSlotName;

    [Token(Token = "0x400F5F5")]
    [FieldOffset(Offset = "0x40")]
    public bool Deleted;

    [Token(Token = "0x400F5F6")]
    [FieldOffset(Offset = "0x41")]
    private bool? _isSpecial;

    [Token(Token = "0x400F5F7")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private Item ContainedItem__BackingField;

    [Token(Token = "0x400F5F8")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private readonly Item ParentItem__BackingField;

    [Token(Token = "0x400F5F9")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private readonly string ID__BackingField;

    [Token(Token = "0x400F5FA")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private readonly EParentMergeType MergeContainerWithChildren__BackingField;

    [Token(Token = "0x400F5FB")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private readonly EBodyPartColliderType[] ArmorColliders__BackingField;

    [Token(Token = "0x400F5FC")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private readonly EArmorPlateCollider ArmorPlateColliderMask__BackingField;

    [Token(Token = "0x400F5FD")]
    [FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private readonly ItemFilter[] Filters__BackingField;

    [Token(Token = "0x400F5FE")]
    [FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private readonly bool Locked__BackingField;

    [Token(Token = "0x400F5FF")]
    [FieldOffset(Offset = "0x81")]
    [CompilerGenerated]
    private bool BluntDamageReduceFromSoftArmor__BackingField;

    [Token(Token = "0x17002C0C")]
    [CanBeNull]
    public virtual Item ContainedItem
    {
        [Token(Token = "0x6011B4F")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780", Slot = "14")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06011B4F nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ContainedItem__BackingField;
        }
        [Token(Token = "0x6011B50")]
        [Address(RVA = "0x718790", Offset = "0x717190", VA = "0x180718790")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B50 token=0x6011B50 RVA=0x718790"); }
    }

    [Token(Token = "0x17002C0D")]
    [NotNull]
    public virtual Item ParentItem
    {
        [Token(Token = "0x6011B51")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0", Slot = "15")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06011B51 nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ParentItem__BackingField;
        }
    }

    [Token(Token = "0x17002C0E")]
    public BindableState<Item> ReactiveContainedItem
    {
        [Token(Token = "0x6011B52")]
        [Address(RVA = "0x1086FA0", Offset = "0x10859A0", VA = "0x181086FA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B52 token=0x6011B52 RVA=0x1086FA0"); }
    }

    [Token(Token = "0x17002C0F")]
    public string ID
    {
        [Token(Token = "0x6011B53")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06011B53 nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ID__BackingField;
        }
    }

    [Token(Token = "0x17002C10")]
    public string FullId
    {
        [Token(Token = "0x6011B54")]
        [Address(RVA = "0x1087000", Offset = "0x1085A00", VA = "0x181087000")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B54 token=0x6011B54 RVA=0x1087000"); }
    }

    [Token(Token = "0x17002C11")]
    public string Name
    {
        [Token(Token = "0x6011B55")]
        [Address(RVA = "0x1087110", Offset = "0x1085B10", VA = "0x181087110")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B55 token=0x6011B55 RVA=0x1087110"); }
    }

    [Token(Token = "0x17002C12")]
    public bool IsSpecial
    {
        [Token(Token = "0x6011B56")]
        [Address(RVA = "0x1087490", Offset = "0x1085E90", VA = "0x181087490")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B56 token=0x6011B56 RVA=0x1087490"); }
    }

    [Token(Token = "0x17002C13")]
    public IEnumerable<Item> Items
    {
        [Token(Token = "0x6011B58")]
        [Address(RVA = "0x10875D0", Offset = "0x1085FD0", VA = "0x1810875D0", Slot = "8")]
        [IteratorStateMachine(typeof(_003Cget_Items_003Ed__33))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B58 token=0x6011B58 RVA=0x10875D0"); }
    }

    [Token(Token = "0x17002C14")]
    public EParentMergeType MergeContainerWithChildren
    {
        [Token(Token = "0x6011B5B")]
        [Address(RVA = "0x73A000", Offset = "0x738A00", VA = "0x18073A000", Slot = "7")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06011B5B nativeRVA=0x73A000.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MergeContainerWithChildren__BackingField;
        }
    }

    [Token(Token = "0x17002C15")]
    public EBodyPartColliderType[] ArmorColliders
    {
        [Token(Token = "0x6011B5C")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06011B5C nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ArmorColliders__BackingField;
        }
    }

    [Token(Token = "0x17002C16")]
    public EArmorPlateCollider ArmorPlateColliderMask
    {
        [Token(Token = "0x6011B5D")]
        [Address(RVA = "0x1087A90", Offset = "0x1086490", VA = "0x181087A90")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B5D token=0x6011B5D RVA=0x1087A90"); }
    }

    [Token(Token = "0x17002C17")]
    public ItemFilter[] Filters
    {
        [Token(Token = "0x6011B5E")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06011B5E nativeRVA=0x722900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Filters__BackingField;
        }
    }

    [Token(Token = "0x17002C18")]
    public bool Locked
    {
        [Token(Token = "0x6011B5F")]
        [Address(RVA = "0xA53B50", Offset = "0xA52550", VA = "0x180A53B50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06011B5F nativeRVA=0xA53B50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Locked__BackingField;
        }
    }

    [Token(Token = "0x17002C19")]
    public bool BluntDamageReduceFromSoftArmor
    {
        [Token(Token = "0x6011B60")]
        [Address(RVA = "0x1087AA0", Offset = "0x10864A0", VA = "0x181087AA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06011B60 nativeRVA=0x1087AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BluntDamageReduceFromSoftArmor__BackingField;
        }
        [Token(Token = "0x6011B61")]
        [Address(RVA = "0x1087AB0", Offset = "0x10864B0", VA = "0x181087AB0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06011B61 nativeRVA=0x1087AB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.BluntDamageReduceFromSoftArmor__BackingField = value;
        }
    }

    [Token(Token = "0x140003A0")]
    public event Action<Item> OnAddOrRemoveItem
    {
        [Token(Token = "0x6011B4D")]
        [Address(RVA = "0x1086D80", Offset = "0x1085780", VA = "0x181086D80")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B4D token=0x6011B4D RVA=0x1086D80"); }
        [Token(Token = "0x6011B4E")]
        [Address(RVA = "0x1086E90", Offset = "0x1085890", VA = "0x181086E90")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B4E token=0x6011B4E RVA=0x1086E90"); }
    }

    [Token(Token = "0x6011B57")]
    [Address(RVA = "0x1087550", Offset = "0x1085F50", VA = "0x181087550")]
    public string LocalizedName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B57 token=0x6011B57 RVA=0x1087550");
    }

    [Token(Token = "0x6011B59")]
    [Address(RVA = "0x1087680", Offset = "0x1086080", VA = "0x181087680", Slot = "13")]
    public bool TryFindItem(string itemId, out Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B59 token=0x6011B59 RVA=0x1087680");
    }

    [Token(Token = "0x6011B5A")]
    [Address(RVA = "0x10878C0", Offset = "0x10862C0", VA = "0x1810878C0")]
    public bool TryFindItem(Func<Item, bool> predicate, out Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B5A token=0x6011B5A RVA=0x10878C0");
    }

    [Token(Token = "0x6011B62")]
    [Address(RVA = "0x1087AC0", Offset = "0x10864C0", VA = "0x181087AC0")]
    public Slot(Slot slot, CompoundItem parentItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B62 token=0x6011B62 RVA=0x1087AC0");
    }

    [Token(Token = "0x6011B63")]
    [Address(RVA = "0x1087B60", Offset = "0x1086560", VA = "0x181087B60")]
    public Slot(string id, ItemFilter[] filters, bool required, EParentMergeType mergeSlotWithChildren)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B63 token=0x6011B63 RVA=0x1087B60");
    }

    [Token(Token = "0x6011B64")]
    [Address(RVA = "0x1088050", Offset = "0x1086A50", VA = "0x181088050")]
    [IteratorStateMachine(typeof(_003CGetColliderTypes_003Ed__57))]
    private IEnumerable<EBodyPartColliderType> GetColliderTypes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B64 token=0x6011B64 RVA=0x1088050");
    }

    [Token(Token = "0x6011B65")]
    [Address(RVA = "0x1088100", Offset = "0x1086B00", VA = "0x181088100")]
    private EArmorPlateCollider GetArmorPlateMask()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B65 token=0x6011B65 RVA=0x1088100");
    }

    [Token(Token = "0x6011B66")]
    [Address(RVA = "0x1088190", Offset = "0x1086B90", VA = "0x181088190")]
    public void ApplyContainedItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B66 token=0x6011B66 RVA=0x1088190");
    }

    [Token(Token = "0x6011B67")]
    [Address(RVA = "0x10881E0", Offset = "0x1086BE0", VA = "0x1810881E0")]
    private bool Examined(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B67 token=0x6011B67 RVA=0x10881E0");
    }

    [Token(Token = "0x6011B68")]
    [Address(RVA = "0x1088310", Offset = "0x1086D10", VA = "0x181088310")]
    [IteratorStateMachine(typeof(_003CGetConflictingSlot_003Ed__61))]
    private IEnumerable<Slot> GetConflictingSlot(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B68 token=0x6011B68 RVA=0x1088310");
    }

    [Token(Token = "0x6011B69")]
    [Address(RVA = "0x1088420", Offset = "0x1086E20", VA = "0x181088420")]
    private Option<bool> CheckConflictingItems(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B69 token=0x6011B69 RVA=0x1088420");
    }

    [Token(Token = "0x6011B6A")]
    [Address(RVA = "0x10889A0", Offset = "0x10873A0", VA = "0x1810889A0")]
    private static bool MatchesConflictingId(Item item, MongoID[] conflictingIds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B6A token=0x6011B6A RVA=0x10889A0");
    }

    [Token(Token = "0x6011B6B")]
    [Address(RVA = "0x1088B60", Offset = "0x1087560", VA = "0x181088B60", Slot = "16")]
    protected virtual bool CanAcceptRaid(out InventoryError error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B6B token=0x6011B6B RVA=0x1088B60");
    }

    [Token(Token = "0x6011B6C")]
    [Address(RVA = "0x1088BC0", Offset = "0x10875C0", VA = "0x181088BC0", Slot = "10")]
    public bool CheckCompatibility(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B6C token=0x6011B6C RVA=0x1088BC0");
    }

    [Token(Token = "0x6011B6D")]
    [Address(RVA = "0x1088BD0", Offset = "0x10875D0", VA = "0x181088BD0")]
    private Option<bool> CheckConditions(Item item, bool ignoreRestrictions = false, bool ignoreMalfunction = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B6D token=0x6011B6D RVA=0x1088BD0");
    }

    [Token(Token = "0x6011B6E")]
    [Address(RVA = "0x10896E0", Offset = "0x10880E0", VA = "0x1810896E0")]
    public void ChangeContainedItemDirectly(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B6E token=0x6011B6E RVA=0x10896E0");
    }

    [Token(Token = "0x6011B6F")]
    [Address(RVA = "0x1089800", Offset = "0x1088200", VA = "0x181089800")]
    private void Add(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B6F token=0x6011B6F RVA=0x1089800");
    }

    [Token(Token = "0x6011B70")]
    [Address(RVA = "0x1089990", Offset = "0x1088390", VA = "0x181089990")]
    public OperationResult<ContainerAddResult> Add(Item item, bool simulate, bool ignoreMalfunction = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B70 token=0x6011B70 RVA=0x1089990");
    }

    [Token(Token = "0x6011B71")]
    [Address(RVA = "0x10899D0", Offset = "0x10883D0", VA = "0x1810899D0")]
    public OperationResult<ContainerAddResult> AddWithoutRestrictions(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B71 token=0x6011B71 RVA=0x10899D0");
    }

    [Token(Token = "0x6011B72")]
    [Address(RVA = "0x1089A10", Offset = "0x1088410", VA = "0x181089A10")]
    private OperationResult<ContainerAddResult> AddInternal(Item item, bool ignoreRestrictions, bool ignoreMalfunction, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B72 token=0x6011B72 RVA=0x1089A10");
    }

    [Token(Token = "0x6011B73")]
    [Address(RVA = "0x108A190", Offset = "0x1088B90", VA = "0x18108A190")]
    public OperationResult<ContainerRemoveResult> RemoveItem(bool simulate = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B73 token=0x6011B73 RVA=0x108A190");
    }

    [Token(Token = "0x6011B74")]
    [Address(RVA = "0x108A1D0", Offset = "0x1088BD0", VA = "0x18108A1D0")]
    public OperationResult<ContainerRemoveResult> RemoveItemWithoutRestrictions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B74 token=0x6011B74 RVA=0x108A1D0");
    }

    [Token(Token = "0x6011B75")]
    [Address(RVA = "0x108A210", Offset = "0x1088C10", VA = "0x18108A210", Slot = "17")]
    protected virtual OperationResult<ContainerRemoveResult> RemoveItemInternal(bool simulate, bool ignoreRestrictions)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B75 token=0x6011B75 RVA=0x108A210");
    }

    [Token(Token = "0x6011B76")]
    [Address(RVA = "0x108ABE0", Offset = "0x10895E0", VA = "0x18108ABE0")]
    public ItemAddress CreateItemAddress()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B76 token=0x6011B76 RVA=0x108ABE0");
    }

    [Token(Token = "0x6011B77")]
    [Address(RVA = "0x108ACE0", Offset = "0x10896E0", VA = "0x18108ACE0")]
    public bool CanReplace(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B77 token=0x6011B77 RVA=0x108ACE0");
    }

    [Token(Token = "0x6011B78")]
    [Address(RVA = "0x108ADA0", Offset = "0x10897A0", VA = "0x18108ADA0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B78 token=0x6011B78 RVA=0x108ADA0");
    }

    [Token(Token = "0x6011B79")]
    [Address(RVA = "0x108AE60", Offset = "0x1089860", VA = "0x18108AE60", Slot = "12")]
    public bool TryFindLocationForItem(Item item, out ItemAddress location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B79 token=0x6011B79 RVA=0x108AE60");
    }

    [Token(Token = "0x6011B7A")]
    [Address(RVA = "0x108AED0", Offset = "0x10898D0", VA = "0x18108AED0")]
    [CanBeNull]
    public ItemAddress FindLocationForItem(Item item, out Error error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B7A token=0x6011B7A RVA=0x108AED0");
    }

    [Token(Token = "0x6011B7B")]
    [Address(RVA = "0x108AFE0", Offset = "0x10899E0", VA = "0x18108AFE0", Slot = "9")]
    private ItemAddress EFT_002EInventoryLogic_002EIContainer_002ECreateItemAddress(ItemAddressDescriptor descriptor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B7B token=0x6011B7B RVA=0x108AFE0");
    }

    [Token(Token = "0x6011B7C")]
    [Address(RVA = "0x108AFF0", Offset = "0x10899F0", VA = "0x18108AFF0", Slot = "11")]
    public int GetHashSum()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B7C token=0x6011B7C RVA=0x108AFF0");
    }
}
