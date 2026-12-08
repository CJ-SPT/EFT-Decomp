// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.Trading;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI;

[Token(Token = "0x2003844")]
public class FilterPanel : UIElement
{
    [Token(Token = "0x2003845")]
    private enum EFilterItemType
    {
        [Token(Token = "0x401218C")]
        None,

        [Token(Token = "0x401218D")]
        All,

        [Token(Token = "0x401218E")]
        Ammo,

        [Token(Token = "0x401218F")]
        Barter,

        [Token(Token = "0x4012190")]
        Container,

        [Token(Token = "0x4012191")]
        Food,

        [Token(Token = "0x4012192")]
        Goggles,

        [Token(Token = "0x4012193")]
        Rig,

        [Token(Token = "0x4012194")]
        Armor,

        [Token(Token = "0x4012195")]
        Grenade,

        [Token(Token = "0x4012196")]
        Info,

        [Token(Token = "0x4012197")]
        Keys,

        [Token(Token = "0x4012198")]
        Knife,

        [Token(Token = "0x4012199")]
        Magazine,

        [Token(Token = "0x401219A")]
        Meds,

        [Token(Token = "0x401219B")]
        Mod,

        [Token(Token = "0x401219C")]
        Special,

        [Token(Token = "0x401219D")]
        Weapon,

        [Token(Token = "0x401219E")]
        FoundInRaid,
    }

    [Token(Token = "0x2003846")]
    private class FilterRule
    {
        [Token(Token = "0x401219F")]
        [FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private readonly EFilterItemType Type__BackingField;

        [Token(Token = "0x17003807")]
        public EFilterItemType Type
        {
            [Token(Token = "0x601589B")]
            [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0601589B nativeRVA=0x804E20.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Type__BackingField;
            }
        }

        [Token(Token = "0x601589C")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        public FilterRule(EFilterItemType filterType)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601589C token=0x601589C RVA=0x6C2010");
        }

        [Token(Token = "0x601589D")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "4")]
        public virtual bool Check(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601589D token=0x601589D RVA=0x746A10");
        }
    }

    [Token(Token = "0x2003847")]
    private sealed class SpawnedInSessionFilterRule : FilterRule
    {
        [Token(Token = "0x601589E")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        public SpawnedInSessionFilterRule(EFilterItemType type)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601589E token=0x601589E RVA=0x6C2010");
        }

        [Token(Token = "0x601589F")]
        [Address(RVA = "0x11610A0", Offset = "0x115FAA0", VA = "0x1811610A0", Slot = "4")]
        public override bool Check(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601589F token=0x601589F RVA=0x11610A0");
        }
    }

    [Token(Token = "0x2003848")]
    private sealed class TypeRelatedFilterRule : FilterRule
    {
        [Token(Token = "0x40121A0")]
        [FieldOffset(Offset = "0x18")]
        private readonly Type[] _types;

        [Token(Token = "0x60158A0")]
        [Address(RVA = "0x7604D0", Offset = "0x75EED0", VA = "0x1807604D0")]
        public TypeRelatedFilterRule(EFilterItemType filterType, params Type[] types)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060158A0 token=0x60158A0 RVA=0x7604D0");
        }

        [Token(Token = "0x60158A1")]
        [Address(RVA = "0x1500A00", Offset = "0x14FF400", VA = "0x181500A00", Slot = "4")]
        public override bool Check(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060158A1 token=0x60158A1 RVA=0x1500A00");
        }
    }

    [Token(Token = "0x2003849")]
    private sealed class FilterTabController : SimpleTabController
    {
        [Token(Token = "0x40121A1")]
        [FieldOffset(Offset = "0x10")]
        private readonly FilterRule _rule;

        [Token(Token = "0x40121A2")]
        [FieldOffset(Offset = "0x18")]
        private readonly FilterPanel _panel;

        [Token(Token = "0x60158A2")]
        [Address(RVA = "0x1181240", Offset = "0x117FC40", VA = "0x181181240")]
        public FilterTabController(FilterPanel panel, FilterRule rule)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060158A2 token=0x60158A2 RVA=0x1181240");
        }

        [Token(Token = "0x60158A3")]
        [Address(RVA = "0x1500B70", Offset = "0x14FF570", VA = "0x181500B70", Slot = "6")]
        public override void Show()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060158A3 token=0x60158A3 RVA=0x1500B70");
        }
    }

    [Token(Token = "0x200384A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass20_0
    {
        [Token(Token = "0x40121A3")]
        [FieldOffset(Offset = "0x10")]
        public Type itemType;

        [Token(Token = "0x60158A4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass20_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060158A4 token=0x60158A4 RVA=0x6C2000");
        }

        [Token(Token = "0x60158A5")]
        [Address(RVA = "0x1500C00", Offset = "0x14FF600", VA = "0x181500C00")]
        internal bool _003CFilterItemByType_003Eb__0(Type x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060158A5 token=0x60158A5 RVA=0x1500C00");
        }
    }

    [Token(Token = "0x200384B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass21_0
    {
        [Token(Token = "0x40121A4")]
        [FieldOffset(Offset = "0x10")]
        public FilterRule filterRule;

        [Token(Token = "0x40121A5")]
        [FieldOffset(Offset = "0x18")]
        public FilterPanel _003C_003E4__this;

        [Token(Token = "0x60158A6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass21_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060158A6 token=0x60158A6 RVA=0x6C2000");
        }

        [Token(Token = "0x60158A7")]
        [Address(RVA = "0x1500C40", Offset = "0x14FF640", VA = "0x181500C40")]
        internal void _003CAwake_003Eb__0(PointerEventData arg)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060158A7 token=0x60158A7 RVA=0x1500C40");
        }
    }

    [Token(Token = "0x4012181")]
    [FieldOffset(Offset = "0x0")]
    private static readonly FilterRule[] _filterRules;

    [Token(Token = "0x4012182")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private Action m_CurrentFilterChanged;

    [Token(Token = "0x4012183")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    protected FilterTab[] _filterTabs;

    [Token(Token = "0x4012184")]
    [FieldOffset(Offset = "0x80")]
    public bool RememberChoice;

    [Token(Token = "0x4012185")]
    [FieldOffset(Offset = "0x88")]
    protected SimpleTooltip _tooltip;

    [Token(Token = "0x4012186")]
    [FieldOffset(Offset = "0x90")]
    protected TabGroup _tabs;

    [Token(Token = "0x4012187")]
    [FieldOffset(Offset = "0x98")]
    private readonly Dictionary<EFilterItemType, FilterTab> _filterTabTypes;

    [Token(Token = "0x4012188")]
    [FieldOffset(Offset = "0xA0")]
    private readonly HashSet<Item> _items;

    [Token(Token = "0x4012189")]
    [FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private FilterRule CurrentFilter__BackingField;

    [Token(Token = "0x401218A")]
    [FieldOffset(Offset = "0xB0")]
    private readonly Dictionary<EFilterItemType, HashSet<Item>> _registeredItems;

    [Token(Token = "0x17003806")]
    private FilterRule CurrentFilter
    {
        [Token(Token = "0x6015887")]
        [Address(RVA = "0x702D20", Offset = "0x701720", VA = "0x180702D20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06015887 nativeRVA=0x702D20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentFilter__BackingField;
        }
        [Token(Token = "0x6015888")]
        [Address(RVA = "0x722B60", Offset = "0x721560", VA = "0x180722B60")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015888 token=0x6015888 RVA=0x722B60"); }
    }

    [Token(Token = "0x1400044E")]
    public event Action CurrentFilterChanged
    {
        [Token(Token = "0x6015885")]
        [Address(RVA = "0x14FD2B0", Offset = "0x14FBCB0", VA = "0x1814FD2B0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015885 token=0x6015885 RVA=0x14FD2B0"); }
        [Token(Token = "0x6015886")]
        [Address(RVA = "0x14FD3A0", Offset = "0x14FBDA0", VA = "0x1814FD3A0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015886 token=0x6015886 RVA=0x14FD3A0"); }
    }

    [Token(Token = "0x6015889")]
    [Address(RVA = "0x14FD490", Offset = "0x14FBE90", VA = "0x1814FD490")]
    private static bool FilterItemByType(Item item, Type[] types)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015889 token=0x6015889 RVA=0x14FD490");
    }

    [Token(Token = "0x601588A")]
    [Address(RVA = "0x14FD5C0", Offset = "0x14FBFC0", VA = "0x1814FD5C0", Slot = "19")]
    protected virtual void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601588A token=0x601588A RVA=0x14FD5C0");
    }

    [Token(Token = "0x601588B")]
    [Address(RVA = "0x14FDCC0", Offset = "0x14FC6C0", VA = "0x1814FDCC0")]
    protected void FilterChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601588B token=0x601588B RVA=0x14FDCC0");
    }

    [Token(Token = "0x601588C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "20")]
    public virtual void PreInit(Assortment assortment, [CanBeNull] IEnumerable<Item> items)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601588C token=0x601588C RVA=0x6C2000");
    }

    [Token(Token = "0x601588D")]
    [Address(RVA = "0x14FDCE0", Offset = "0x14FC6E0", VA = "0x1814FDCE0", Slot = "21")]
    public virtual void Show()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601588D token=0x601588D RVA=0x14FDCE0");
    }

    [Token(Token = "0x601588E")]
    [Address(RVA = "0x14FE0F0", Offset = "0x14FCAF0", VA = "0x1814FE0F0", Slot = "22")]
    public virtual void RegisterItem(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601588E token=0x601588E RVA=0x14FE0F0");
    }

    [Token(Token = "0x601588F")]
    [Address(RVA = "0x14FE3F0", Offset = "0x14FCDF0", VA = "0x1814FE3F0", Slot = "23")]
    public virtual void UnregisterItem(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601588F token=0x601588F RVA=0x14FE3F0");
    }

    [Token(Token = "0x6015890")]
    [Address(RVA = "0x14FE5E0", Offset = "0x14FCFE0", VA = "0x1814FE5E0")]
    private void ClearAll()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015890 token=0x6015890 RVA=0x14FE5E0");
    }

    [Token(Token = "0x6015891")]
    [Address(RVA = "0x14FE650", Offset = "0x14FD050", VA = "0x1814FE650", Slot = "24")]
    public virtual bool IsFilteredSingleItem(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015891 token=0x6015891 RVA=0x14FE650");
    }

    [Token(Token = "0x6015892")]
    [Address(RVA = "0x14FE680", Offset = "0x14FD080", VA = "0x1814FE680", Slot = "25")]
    public virtual IEnumerable<Item> GetFilteredItems(IEnumerable<Item> allItems)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015892 token=0x6015892 RVA=0x14FE680");
    }

    [Token(Token = "0x6015893")]
    [Address(RVA = "0x14FE7A0", Offset = "0x14FD1A0", VA = "0x1814FE7A0", Slot = "26")]
    public virtual void ClearChoice()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015893 token=0x6015893 RVA=0x14FE7A0");
    }

    [Token(Token = "0x6015894")]
    [Address(RVA = "0x14FE870", Offset = "0x14FD270", VA = "0x1814FE870")]
    private void SetFilter(FilterRule filter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015894 token=0x6015894 RVA=0x14FE870");
    }

    [Token(Token = "0x6015895")]
    [Address(RVA = "0x14FE8E0", Offset = "0x14FD2E0", VA = "0x1814FE8E0")]
    public void ClearItems()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015895 token=0x6015895 RVA=0x14FE8E0");
    }

    [Token(Token = "0x6015896")]
    [Address(RVA = "0x14FEE10", Offset = "0x14FD810", VA = "0x1814FEE10", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015896 token=0x6015896 RVA=0x14FEE10");
    }

    [Token(Token = "0x6015897")]
    [Address(RVA = "0x14FEFD0", Offset = "0x14FD9D0", VA = "0x1814FEFD0")]
    public FilterPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015897 token=0x6015897 RVA=0x14FEFD0");
    }

    [Token(Token = "0x6015898")]
    [Address(RVA = "0x14FF1E0", Offset = "0x14FDBE0", VA = "0x1814FF1E0")]
    static FilterPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015898 token=0x6015898 RVA=0x14FF1E0");
    }

    [Token(Token = "0x6015899")]
    [Address(RVA = "0xDBDF30", Offset = "0xDBC930", VA = "0x180DBDF30")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__21_1(PointerEventData arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015899 token=0x6015899 RVA=0xDBDF30");
    }

    [Token(Token = "0x601589A")]
    [Address(RVA = "0x14FE650", Offset = "0x14FD050", VA = "0x1814FE650")]
    [CompilerGenerated]
    private bool _003CGetFilteredItems_003Eb__29_0(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601589A token=0x601589A RVA=0x14FE650");
    }
}
