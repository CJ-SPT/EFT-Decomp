// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using EFT.Repairing;
using EFT.Trading;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000B33")]
public class DefaultRepairStrategy : IRepairStrategy
{
    [Serializable]
    [Token(Token = "0x2000B34")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4004361")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4004362")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Predicate<ItemAttribute> _003C_003E9__15_1;

        [Token(Token = "0x4004363")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Predicate<ItemAttribute> _003C_003E9__15_2;

        [Token(Token = "0x6004F94")]
        [Address(RVA = "0x1E5A4C0", Offset = "0x1E58EC0", VA = "0x181E5A4C0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F94 token=0x6004F94 RVA=0x1E5A4C0");
        }

        [Token(Token = "0x6004F95")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F95 token=0x6004F95 RVA=0x6C2000");
        }

        [Token(Token = "0x6004F96")]
        [Address(RVA = "0x1E5A560", Offset = "0x1E58F60", VA = "0x181E5A560")]
        internal bool _003C_002Ector_003Eb__15_1(ItemAttribute x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F96 token=0x6004F96 RVA=0x1E5A560");
        }

        [Token(Token = "0x6004F97")]
        [Address(RVA = "0x1E5A5E0", Offset = "0x1E58FE0", VA = "0x181E5A5E0")]
        internal bool _003C_002Ector_003Eb__15_2(ItemAttribute x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F97 token=0x6004F97 RVA=0x1E5A5E0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000B35")]
    [CompilerGenerated]
    private struct _003CRepairItem_003Ed__36 : IAsyncStateMachine
    {
        [Token(Token = "0x4004364")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4004365")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x4004366")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public DefaultRepairStrategy _003C_003E4__this;

        [Token(Token = "0x4004367")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public float repairAmount;

        [Token(Token = "0x4004368")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public RepairKit draggedRepairKit;

        [Token(Token = "0x4004369")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x6004F98")]
        [Address(RVA = "0x1E5A660", Offset = "0x1E59060", VA = "0x181E5A660", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F98 token=0x6004F98 RVA=0x1E5A660");
        }

        [Token(Token = "0x6004F99")]
        [Address(RVA = "0x1E5ABB0", Offset = "0x1E595B0", VA = "0x181E5ABB0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F99 token=0x6004F99 RVA=0x1E5ABB0");
        }
    }

    [Token(Token = "0x2000B36")]
    [CompilerGenerated]
    private sealed class _003Cget_Repairers_003Ed__10
        : IEnumerable<IRepairer>,
            IEnumerable,
            IEnumerator<IRepairer>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x400436A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400436B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private IRepairer _003C_003E2__current;

        [Token(Token = "0x400436C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400436D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public DefaultRepairStrategy _003C_003E4__this;

        [Token(Token = "0x400436E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private List<RepairKitsCollection>.Enumerator _003C_003E7__wrap1;

        [Token(Token = "0x400436F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private List<IRepairer>.Enumerator _003C_003E7__wrap2;

        [Token(Token = "0x17000C50")]
        private IRepairer System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002ERepairing_002EIRepairer_003E_002ECurrent
        {
            [Token(Token = "0x6004F9F")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F9F token=0x6004F9F RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000C51")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6004FA1")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FA1 token=0x6004FA1 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6004F9A")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003Cget_Repairers_003Ed__10(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F9A token=0x6004F9A RVA=0x76B320");
        }

        [Token(Token = "0x6004F9B")]
        [Address(RVA = "0x1E5AC20", Offset = "0x1E59620", VA = "0x181E5AC20", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F9B token=0x6004F9B RVA=0x1E5AC20");
        }

        [Token(Token = "0x6004F9C")]
        [Address(RVA = "0x1E5ADD0", Offset = "0x1E597D0", VA = "0x181E5ADD0", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F9C token=0x6004F9C RVA=0x1E5ADD0");
        }

        [Token(Token = "0x6004F9D")]
        [Address(RVA = "0x1E5B2D0", Offset = "0x1E59CD0", VA = "0x181E5B2D0")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F9D token=0x6004F9D RVA=0x1E5B2D0");
        }

        [Token(Token = "0x6004F9E")]
        [Address(RVA = "0x1E5B320", Offset = "0x1E59D20", VA = "0x181E5B320")]
        private void _003C_003Em__Finally2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F9E token=0x6004F9E RVA=0x1E5B320");
        }

        [Token(Token = "0x6004FA0")]
        [Address(RVA = "0x1E5B370", Offset = "0x1E59D70", VA = "0x181E5B370", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FA0 token=0x6004FA0 RVA=0x1E5B370");
        }

        [Token(Token = "0x6004FA2")]
        [Address(RVA = "0x1E5B3B0", Offset = "0x1E59DB0", VA = "0x181E5B3B0", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<IRepairer> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002ERepairing_002EIRepairer_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FA2 token=0x6004FA2 RVA=0x1E5B3B0");
        }

        [Token(Token = "0x6004FA3")]
        [Address(RVA = "0x1E5B3B0", Offset = "0x1E59DB0", VA = "0x181E5B3B0", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FA3 token=0x6004FA3 RVA=0x1E5B3B0");
        }
    }

    [Token(Token = "0x4004359")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private Item _item;

    [Token(Token = "0x400435A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private RepairableComponent _repairableItem;

    [Token(Token = "0x400435B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private ItemAttribute _durabilityItemAttribute;

    [Token(Token = "0x400435C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private ItemAttribute _maxDurabilityItemAttribute;

    [Token(Token = "0x400435D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private List<IRepairer> _traders;

    [Token(Token = "0x400435E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private RepairController _repairController;

    [Token(Token = "0x400435F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private readonly List<RepairKitsCollection> RepairKitsCollections__BackingField;

    [Token(Token = "0x4004360")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private IRepairer CurrentRepairer__BackingField;

    [Token(Token = "0x17000C4D")]
    public List<RepairKitsCollection> RepairKitsCollections
    {
        [Token(Token = "0x6004F79")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0", Slot = "23")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06004F79 nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.RepairKitsCollections__BackingField;
        }
    }

    [Token(Token = "0x17000C4E")]
    public IEnumerable<IRepairer> Repairers
    {
        [Token(Token = "0x6004F7A")]
        [Address(RVA = "0x1E58B10", Offset = "0x1E57510", VA = "0x181E58B10", Slot = "24")]
        [IteratorStateMachine(typeof(_003Cget_Repairers_003Ed__10))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F7A token=0x6004F7A RVA=0x1E58B10"); }
    }

    [Token(Token = "0x17000C4F")]
    public IRepairer CurrentRepairer
    {
        [Token(Token = "0x6004F7B")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780", Slot = "25")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06004F7B nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentRepairer__BackingField;
        }
        [Token(Token = "0x6004F7C")]
        [Address(RVA = "0x718790", Offset = "0x717190", VA = "0x180718790", Slot = "26")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F7C token=0x6004F7C RVA=0x718790"); }
    }

    [Token(Token = "0x6004F7D")]
    [Address(RVA = "0x1E58BC0", Offset = "0x1E575C0", VA = "0x181E58BC0")]
    public DefaultRepairStrategy(Item item, RepairController repairController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F7D token=0x6004F7D RVA=0x1E58BC0");
    }

    [Token(Token = "0x6004F7E")]
    [Address(RVA = "0x1E59460", Offset = "0x1E57E60", VA = "0x181E59460", Slot = "27")]
    public void AddRepairKitToRepairers(RepairKit repairKit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F7E token=0x6004F7E RVA=0x1E59460");
    }

    [Token(Token = "0x6004F7F")]
    [Address(RVA = "0x1E59630", Offset = "0x1E58030", VA = "0x181E59630", Slot = "7")]
    public float Durability()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F7F token=0x6004F7F RVA=0x1E59630");
    }

    [Token(Token = "0x6004F80")]
    [Address(RVA = "0x1E59650", Offset = "0x1E58050", VA = "0x181E59650", Slot = "8")]
    public float MaxDurability()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F80 token=0x6004F80 RVA=0x1E59650");
    }

    [Token(Token = "0x6004F81")]
    [Address(RVA = "0x1E59670", Offset = "0x1E58070", VA = "0x181E59670", Slot = "9")]
    public float GetCurrentDurabilityFraction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F81 token=0x6004F81 RVA=0x1E59670");
    }

    [Token(Token = "0x6004F82")]
    [Address(RVA = "0x1E59740", Offset = "0x1E58140", VA = "0x181E59740", Slot = "10")]
    public float GetMaxDurabilityFraction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F82 token=0x6004F82 RVA=0x1E59740");
    }

    [Token(Token = "0x6004F83")]
    [Address(RVA = "0x1E59810", Offset = "0x1E58210", VA = "0x181E59810", Slot = "11")]
    public float HowMuchRepairScoresCanAccept()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F83 token=0x6004F83 RVA=0x1E59810");
    }

    [Token(Token = "0x6004F84")]
    [Address(RVA = "0x1E598A0", Offset = "0x1E582A0", VA = "0x181E598A0", Slot = "4")]
    public bool TryGetEnhancementChance(float repairAmount, out double enhancementChance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F84 token=0x6004F84 RVA=0x1E598A0");
    }

    [Token(Token = "0x6004F85")]
    [Address(RVA = "0x1E59980", Offset = "0x1E58380", VA = "0x181E59980", Slot = "5")]
    public string RepairabilityText(bool isRepairKit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F85 token=0x6004F85 RVA=0x1E59980");
    }

    [Token(Token = "0x6004F86")]
    [Address(RVA = "0x1E59B10", Offset = "0x1E58510", VA = "0x181E59B10", Slot = "16")]
    public float GetRepairQualityForDisplay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F86 token=0x6004F86 RVA=0x1E59B10");
    }

    [Token(Token = "0x6004F87")]
    [Address(RVA = "0x1E59B40", Offset = "0x1E58540", VA = "0x181E59B40", Slot = "17")]
    public float GetRepairQuality()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F87 token=0x6004F87 RVA=0x1E59B40");
    }

    [Token(Token = "0x6004F88")]
    [Address(RVA = "0x1E59B90", Offset = "0x1E58590", VA = "0x181E59B90", Slot = "18")]
    public double GetRepairPrice(float repairValue, RepairKitsCollection repairKit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F88 token=0x6004F88 RVA=0x1E59B90");
    }

    [Token(Token = "0x6004F89")]
    [Address(RVA = "0x1E59BD0", Offset = "0x1E585D0", VA = "0x181E59BD0", Slot = "19")]
    public bool IsNoCorrespondingArea()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F89 token=0x6004F89 RVA=0x1E59BD0");
    }

    [Token(Token = "0x6004F8A")]
    [Address(RVA = "0x1E59C50", Offset = "0x1E58650", VA = "0x181E59C50", Slot = "20")]
    public bool IsEligibleForBuff()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F8A token=0x6004F8A RVA=0x1E59C50");
    }

    [Token(Token = "0x6004F8B")]
    [Address(RVA = "0x1E59C80", Offset = "0x1E58680", VA = "0x181E59C80", Slot = "21")]
    public bool BrokenItemError()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F8B token=0x6004F8B RVA=0x1E59C80");
    }

    [Token(Token = "0x6004F8C")]
    [Address(RVA = "0x1E59CC0", Offset = "0x1E586C0", VA = "0x181E59CC0", Slot = "6")]
    public int TemplateDurability()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F8C token=0x6004F8C RVA=0x1E59CC0");
    }

    [Token(Token = "0x6004F8D")]
    [Address(RVA = "0x1E59D20", Offset = "0x1E58720", VA = "0x181E59D20", Slot = "12")]
    public (bool, bool) GetBuffState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F8D token=0x6004F8D RVA=0x1E59D20");
    }

    [Token(Token = "0x6004F8E")]
    [Address(RVA = "0x1E59E20", Offset = "0x1E58820", VA = "0x181E59E20", Slot = "13")]
    public Vector2 GetDegradationValues(float repairAmount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F8E token=0x6004F8E RVA=0x1E59E20");
    }

    [Token(Token = "0x6004F8F")]
    [Address(RVA = "0x1E59E80", Offset = "0x1E58880", VA = "0x181E59E80", Slot = "14")]
    public double GetPriceRate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F8F token=0x6004F8F RVA=0x1E59E80");
    }

    [Token(Token = "0x6004F90")]
    [Address(RVA = "0x1E59ED0", Offset = "0x1E588D0", VA = "0x181E59ED0", Slot = "15")]
    public bool CanRepair(IRepairer repairer, MongoID[] excludedCategories)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F90 token=0x6004F90 RVA=0x1E59ED0");
    }

    [Token(Token = "0x6004F91")]
    [Address(RVA = "0x1E59FF0", Offset = "0x1E589F0", VA = "0x181E59FF0", Slot = "22")]
    public int GetCurrencyPrice(float amount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F91 token=0x6004F91 RVA=0x1E59FF0");
    }

    [Token(Token = "0x6004F92")]
    [Address(RVA = "0x1E5A160", Offset = "0x1E58B60", VA = "0x181E5A160", Slot = "28")]
    [AsyncStateMachine(typeof(_003CRepairItem_003Ed__36))]
    public Task<IResult> RepairItem(float repairAmount, RepairKit draggedRepairKit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F92 token=0x6004F92 RVA=0x1E5A160");
    }

    [Token(Token = "0x6004F93")]
    [Address(RVA = "0x1E5A380", Offset = "0x1E58D80", VA = "0x181E5A380")]
    [CompilerGenerated]
    private bool _003C_002Ector_003Eb__15_0(Trader trader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F93 token=0x6004F93 RVA=0x1E5A380");
    }
}
