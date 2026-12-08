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
using EFT.Achievements;
using EFT.Dialogs;
using EFT.HealthSystem;
using EFT.Interactive;
using EFT.InventoryLogic;
using EFT.Prestige;
using EFT.PseudoRandom;
using EFT.Quests;
using EFT.Trading;
using EFT.UI;
using Il2CppDummyDll;
using JetBrains.Annotations;
using JsonType;
using UI.Hideout;

namespace EFT.Hideout;

[Token(Token = "0x200251B")]
public sealed class HideoutRepresentation : IUpdate
{
    [Token(Token = "0x200251C")]
    internal sealed class HideoutLogger : AbstractLogger
    {
        [Token(Token = "0x400D164")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private static HideoutLogger _instance;

        [Token(Token = "0x170021B9")]
        public static HideoutLogger Instance
        {
            [Token(Token = "0x600E995")]
            [Address(RVA = "0xD15CB0", Offset = "0xD146B0", VA = "0x180D15CB0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E995 token=0x600E995 RVA=0xD15CB0"); }
        }

        [Token(Token = "0x600E996")]
        [Address(RVA = "0xD15DF0", Offset = "0xD147F0", VA = "0x180D15DF0")]
        private HideoutLogger()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E996 token=0x600E996 RVA=0xD15DF0");
        }
    }

    [Serializable]
    [Token(Token = "0x200251D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400D165")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400D166")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<AreaInfo, bool> _003C_003E9__106_0;

        [Token(Token = "0x400D167")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<QteHandleData, bool> _003C_003E9__122_2;

        [Token(Token = "0x400D168")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<Improvement, Requirement[]> _003C_003E9__122_1;

        [Token(Token = "0x400D169")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Func<HideoutItemReference, ItemToHandover> _003C_003E9__139_0;

        [Token(Token = "0x400D16A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Func<Trader, Profile.TraderInfo> _003C_003E9__164_0;

        [Token(Token = "0x400D16B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public static Func<CommodityToPurchase, IEnumerable<ItemReference>> _003C_003E9__169_0;

        [Token(Token = "0x400D16C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public static Func<AreaData, bool> _003C_003E9__172_0;

        [Token(Token = "0x600E997")]
        [Address(RVA = "0xD15E70", Offset = "0xD14870", VA = "0x180D15E70")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E997 token=0x600E997 RVA=0xD15E70");
        }

        [Token(Token = "0x600E998")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E998 token=0x600E998 RVA=0x6C2000");
        }

        [Token(Token = "0x600E999")]
        [Address(RVA = "0xD15F10", Offset = "0xD14910", VA = "0x180D15F10")]
        internal bool _003CInit_003Eb__106_0(AreaInfo x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E999 token=0x600E999 RVA=0xD15F10");
        }

        [Token(Token = "0x600E99A")]
        [Address(RVA = "0xD15F30", Offset = "0xD14930", VA = "0x180D15F30")]
        internal bool _003CUpdateAllAreaRequirementsList_003Eb__122_2(QteHandleData qteData)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E99A token=0x600E99A RVA=0xD15F30");
        }

        [Token(Token = "0x600E99B")]
        [Address(RVA = "0xAD7900", Offset = "0xAD6300", VA = "0x180AD7900")]
        internal Requirement[] _003CUpdateAllAreaRequirementsList_003Eb__122_1(Improvement v)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E99B token=0x600E99B RVA=0xAD7900");
        }

        [Token(Token = "0x600E99C")]
        [Address(RVA = "0xD15F50", Offset = "0xD14950", VA = "0x180D15F50")]
        internal ItemToHandover _003CResolveReferenceAction_003Eb__139_0(HideoutItemReference reference)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E99C token=0x600E99C RVA=0xD15F50");
        }

        [Token(Token = "0x600E99D")]
        [Address(RVA = "0xD16010", Offset = "0xD14A10", VA = "0x180D16010")]
        internal Profile.TraderInfo _003CCalculateTraderRequirements_003Eb__164_0(Trader trader)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E99D token=0x600E99D RVA=0xD16010");
        }

        [Token(Token = "0x600E99E")]
        [Address(RVA = "0xD16030", Offset = "0xD14A30", VA = "0x180D16030")]
        internal IEnumerable<ItemReference> _003CSelectItems_003Eb__169_0(CommodityToPurchase x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E99E token=0x600E99E RVA=0xD16030");
        }

        [Token(Token = "0x600E99F")]
        [Address(RVA = "0xD16050", Offset = "0xD14A50", VA = "0x180D16050")]
        internal bool _003CActivateWeapon_003Eb__172_0(AreaData v)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E99F token=0x600E99F RVA=0xD16050");
        }
    }

    [Serializable]
    [Token(Token = "0x200251E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__148<T>
        where T : Item
    {
        [Token(Token = "0x400D16D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec__148<T> _003C_003E9;

        [Token(Token = "0x400D16E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Func<Item, MongoID> _003C_003E9__148_2;

        [Token(Token = "0x400D16F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Func<Item, bool> _003C_003E9__148_3;

        [Token(Token = "0x600E9A0")]
        static _003C_003Ec__148()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9A0 token=0x600E9A0 RVA=unavailable");
        }

        [Token(Token = "0x600E9A1")]
        public _003C_003Ec__148()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9A1 token=0x600E9A1 RVA=unavailable");
        }

        [Token(Token = "0x600E9A2")]
        internal MongoID _003CGetAvailableItemsByFilter_003Eb__148_2(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9A2 token=0x600E9A2 RVA=unavailable");
        }

        [Token(Token = "0x600E9A3")]
        internal bool _003CGetAvailableItemsByFilter_003Eb__148_3(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9A3 token=0x600E9A3 RVA=unavailable");
        }
    }

    [Token(Token = "0x200251F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass116_0
    {
        [Token(Token = "0x400D170")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public AreaTemplate areaTemplate;

        [Token(Token = "0x600E9A4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass116_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9A4 token=0x600E9A4 RVA=0x6C2000");
        }

        [Token(Token = "0x600E9A5")]
        [Address(RVA = "0xD16080", Offset = "0xD14A80", VA = "0x180D16080")]
        internal bool _003CSetHideoutData_003Eb__0(AreaInfo areaInfo)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9A5 token=0x600E9A5 RVA=0xD16080");
        }

        [Token(Token = "0x600E9A6")]
        [Address(RVA = "0xD160B0", Offset = "0xD14AB0", VA = "0x180D160B0")]
        internal bool _003CSetHideoutData_003Eb__1(AreaData data)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9A6 token=0x600E9A6 RVA=0xD160B0");
        }
    }

    [Token(Token = "0x2002520")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass117_0
    {
        [Token(Token = "0x400D171")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public AreaInfo areaInfo;

        [Token(Token = "0x600E9A7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass117_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9A7 token=0x600E9A7 RVA=0x6C2000");
        }

        [Token(Token = "0x600E9A8")]
        [Address(RVA = "0xD160E0", Offset = "0xD14AE0", VA = "0x180D160E0")]
        internal bool _003CStoreOurAreaInfo_003Eb__0(AreaInfo a)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9A8 token=0x600E9A8 RVA=0xD160E0");
        }
    }

    [Token(Token = "0x2002521")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass118_0
    {
        [Token(Token = "0x400D172")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public InventoryController inventoryController;

        [Token(Token = "0x400D173")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public HideoutRepresentation _003C_003E4__this;

        [Token(Token = "0x400D174")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Profile profile;

        [Token(Token = "0x400D175")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public EnergyController energyController;

        [Token(Token = "0x600E9A9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass118_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9A9 token=0x600E9A9 RVA=0x6C2000");
        }

        [Token(Token = "0x600E9AA")]
        [Address(RVA = "0xD16110", Offset = "0xD14B10", VA = "0x180D16110")]
        internal void _003CSetupControllers_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9AA token=0x600E9AA RVA=0xD16110");
        }

        [Token(Token = "0x600E9AB")]
        [Address(RVA = "0xD16360", Offset = "0xD14D60", VA = "0x180D16360")]
        internal void _003CSetupControllers_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9AB token=0x600E9AB RVA=0xD16360");
        }
    }

    [Token(Token = "0x2002522")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass119_0
    {
        [Token(Token = "0x400D176")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public HideoutRepresentation _003C_003E4__this;

        [Token(Token = "0x400D177")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public AreaData areaData;

        [Token(Token = "0x400D178")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public IConsumerAreaBehaviour consumerArea;

        [Token(Token = "0x600E9AC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass119_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9AC token=0x600E9AC RVA=0x6C2000");
        }

        [Token(Token = "0x600E9AD")]
        [Address(RVA = "0xD16460", Offset = "0xD14E60", VA = "0x180D16460")]
        internal void _003CInitProfileData_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9AD token=0x600E9AD RVA=0xD16460");
        }

        [Token(Token = "0x600E9AE")]
        [Address(RVA = "0xD16490", Offset = "0xD14E90", VA = "0x180D16490")]
        internal bool _003CInitProfileData_003Eb__1(AreaInfo info)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9AE token=0x600E9AE RVA=0xD16490");
        }

        [Token(Token = "0x600E9AF")]
        [Address(RVA = "0xD164C0", Offset = "0xD14EC0", VA = "0x180D164C0")]
        internal void _003CInitProfileData_003Eb__2(bool silent)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9AF token=0x600E9AF RVA=0xD164C0");
        }

        [Token(Token = "0x600E9B0")]
        [Address(RVA = "0xD16500", Offset = "0xD14F00", VA = "0x180D16500")]
        internal void _003CInitProfileData_003Eb__3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9B0 token=0x600E9B0 RVA=0xD16500");
        }
    }

    [Token(Token = "0x2002523")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass119_1
    {
        [Token(Token = "0x400D179")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public BaseItemSlotsAreaBehaviour itemSlotsArea;

        [Token(Token = "0x400D17A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public _003C_003Ec__DisplayClass119_0 CS_0024_003C_003E8__locals1;

        [Token(Token = "0x600E9B1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass119_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9B1 token=0x600E9B1 RVA=0x6C2000");
        }

        [Token(Token = "0x600E9B2")]
        [Address(RVA = "0xD16590", Offset = "0xD14F90", VA = "0x180D16590")]
        internal void _003CInitProfileData_003Eb__4(Item _, int _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9B2 token=0x600E9B2 RVA=0xD16590");
        }
    }

    [Token(Token = "0x2002524")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass121_0
    {
        [Token(Token = "0x400D17B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public AreaData areaData;

        [Token(Token = "0x600E9B3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass121_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9B3 token=0x600E9B3 RVA=0x6C2000");
        }

        [Token(Token = "0x600E9B4")]
        [Address(RVA = "0xD165E0", Offset = "0xD14FE0", VA = "0x180D165E0")]
        internal bool _003CUpdateLinkedAreas_003Eb__0(AreaData x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9B4 token=0x600E9B4 RVA=0xD165E0");
        }
    }

    [Token(Token = "0x2002525")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass122_0
    {
        [Token(Token = "0x400D17C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public AreaData areaData;

        [Token(Token = "0x600E9B5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass122_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9B5 token=0x600E9B5 RVA=0x6C2000");
        }

        [Token(Token = "0x600E9B6")]
        [Address(RVA = "0xD16660", Offset = "0xD15060", VA = "0x180D16660")]
        internal bool _003CUpdateAllAreaRequirementsList_003Eb__0(Requirement requirement)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9B6 token=0x600E9B6 RVA=0xD16660");
        }
    }

    [Token(Token = "0x2002526")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass130_0
    {
        [Token(Token = "0x400D17D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public AreaTemplate areaTemplate;

        [Token(Token = "0x400D17E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public HideoutRepresentation _003C_003E4__this;

        [Token(Token = "0x600E9B7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass130_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9B7 token=0x600E9B7 RVA=0x6C2000");
        }

        [Token(Token = "0x600E9B8")]
        [Address(RVA = "0xD16690", Offset = "0xD15090", VA = "0x180D16690")]
        internal bool _003CPrepareAreaData_003Eb__0(AreaTemplate v)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9B8 token=0x600E9B8 RVA=0xD16690");
        }

        [Token(Token = "0x600E9B9")]
        [Address(RVA = "0xD166C0", Offset = "0xD150C0", VA = "0x180D166C0")]
        internal bool _003CPrepareAreaData_003Eb__1(QteData qteData)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9B9 token=0x600E9B9 RVA=0xD166C0");
        }
    }

    [Token(Token = "0x2002527")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass130_1
    {
        [Token(Token = "0x400D17F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public AreaData data;

        [Token(Token = "0x400D180")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public _003C_003Ec__DisplayClass130_0 CS_0024_003C_003E8__locals1;

        [Token(Token = "0x600E9BA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass130_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9BA token=0x600E9BA RVA=0x6C2000");
        }

        [Token(Token = "0x600E9BB")]
        [Address(RVA = "0xD166F0", Offset = "0xD150F0", VA = "0x180D166F0")]
        internal void _003CPrepareAreaData_003Eb__2(bool selected)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9BB token=0x600E9BB RVA=0xD166F0");
        }
    }

    [Token(Token = "0x2002528")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass131_0
    {
        [Token(Token = "0x400D181")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public int level;

        [Token(Token = "0x600E9BC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass131_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9BC token=0x600E9BC RVA=0x6C2000");
        }

        [Token(Token = "0x600E9BD")]
        [Address(RVA = "0xD16740", Offset = "0xD15140", VA = "0x180D16740")]
        internal bool _003CUpdateAreaStages_003Eb__0(QteData qteData)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9BD token=0x600E9BD RVA=0xD16740");
        }
    }

    [Token(Token = "0x2002529")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass134_0
    {
        [Token(Token = "0x400D182")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public EAreaType type;

        [Token(Token = "0x600E9BE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass134_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9BE token=0x600E9BE RVA=0x6C2000");
        }

        [Token(Token = "0x600E9BF")]
        [Address(RVA = "0xD16760", Offset = "0xD15160", VA = "0x180D16760")]
        internal bool _003CAreaSchemesByType_003Eb__0(ProductionScheme scheme)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9BF token=0x600E9BF RVA=0xD16760");
        }
    }

    [Token(Token = "0x200252A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass140_0
    {
        [Token(Token = "0x400D183")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ItemToHandover itemReference;

        [Token(Token = "0x600E9C0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass140_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9C0 token=0x600E9C0 RVA=0x6C2000");
        }

        [Token(Token = "0x600E9C1")]
        [Address(RVA = "0xD16780", Offset = "0xD15180", VA = "0x180D16780")]
        internal bool _003CRemoveSpentItems_003Eb__0(Item playerItem)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9C1 token=0x600E9C1 RVA=0xD16780");
        }
    }

    [Token(Token = "0x200252B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass147_0
    {
        [Token(Token = "0x400D184")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public int type;

        [Token(Token = "0x400D185")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public EAreaType areaType;

        [Token(Token = "0x600E9C2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass147_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9C2 token=0x600E9C2 RVA=0x6C2000");
        }

        [Token(Token = "0x600E9C3")]
        [Address(RVA = "0xD167F0", Offset = "0xD151F0", VA = "0x180D167F0")]
        internal bool _003CCompleteUpgradeZone_003Eb__0(AreaInfo a)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9C3 token=0x600E9C3 RVA=0xD167F0");
        }

        [Token(Token = "0x600E9C4")]
        [Address(RVA = "0xD16810", Offset = "0xD15210", VA = "0x180D16810")]
        internal bool _003CCompleteUpgradeZone_003Eb__1(AreaData data)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9C4 token=0x600E9C4 RVA=0xD16810");
        }
    }

    [Token(Token = "0x200252C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass148_0<T>
        where T : Item
    {
        [Token(Token = "0x400D186")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public IEnumerable<MongoID> templateIdFilter;

        [Token(Token = "0x400D187")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public HideoutRepresentation _003C_003E4__this;

        [Token(Token = "0x600E9C5")]
        public _003C_003Ec__DisplayClass148_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9C5 token=0x600E9C5 RVA=unavailable");
        }

        [Token(Token = "0x600E9C6")]
        internal bool _003CGetAvailableItemsByFilter_003Eb__0(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9C6 token=0x600E9C6 RVA=unavailable");
        }

        [Token(Token = "0x600E9C7")]
        internal bool _003CGetAvailableItemsByFilter_003Eb__1(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9C7 token=0x600E9C7 RVA=unavailable");
        }
    }

    [Token(Token = "0x200252D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass153_0
    {
        [Token(Token = "0x400D188")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public HideoutRepresentation _003C_003E4__this;

        [Token(Token = "0x400D189")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Item templateItem;

        [Token(Token = "0x400D18A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Callback onComplete;

        [Token(Token = "0x600E9C8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass153_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9C8 token=0x600E9C8 RVA=0x6C2000");
        }

        [Token(Token = "0x600E9C9")]
        [Address(RVA = "0xD16840", Offset = "0xD15240", VA = "0x180D16840")]
        internal void _003CTakeItemsFromAreaSlot_003Eb__0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9C9 token=0x600E9C9 RVA=0xD16840");
        }
    }

    [Token(Token = "0x200252E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass159_0
    {
        [Token(Token = "0x400D18B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public HideoutRepresentation _003C_003E4__this;

        [Token(Token = "0x400D18C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public string stashId;

        [Token(Token = "0x400D18D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public List<Item> producedItems;

        [Token(Token = "0x400D18E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public AreaBehaviour behaviour;

        [Token(Token = "0x600E9CA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass159_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9CA token=0x600E9CA RVA=0x6C2000");
        }

        [Token(Token = "0x600E9CB")]
        [Address(RVA = "0xD16920", Offset = "0xD15320", VA = "0x180D16920")]
        internal void _003CGetProducedItems_003Eg__GetProducedItemHandler_007C0(AddItemEventArgs args)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9CB token=0x600E9CB RVA=0xD16920");
        }
    }

    [Token(Token = "0x200252F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass178_0
    {
        [Token(Token = "0x400D18F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public EAreaType areaType;

        [Token(Token = "0x600E9CC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass178_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9CC token=0x600E9CC RVA=0x6C2000");
        }

        [Token(Token = "0x600E9CD")]
        [Address(RVA = "0xD16AB0", Offset = "0xD154B0", VA = "0x180D16AB0")]
        internal bool _003CShowAreaItemsTransferScreen_003Eb__0(AreaData data)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9CD token=0x600E9CD RVA=0xD16AB0");
        }

        [Token(Token = "0x600E9CE")]
        [Address(RVA = "0xD16AB0", Offset = "0xD154B0", VA = "0x180D16AB0")]
        internal bool _003CShowAreaItemsTransferScreen_003Eb__1(AreaData data)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9CE token=0x600E9CE RVA=0xD16AB0");
        }

        [Token(Token = "0x600E9CF")]
        [Address(RVA = "0xD16AB0", Offset = "0xD154B0", VA = "0x180D16AB0")]
        internal bool _003CShowAreaItemsTransferScreen_003Eb__2(AreaData data)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9CF token=0x600E9CF RVA=0xD16AB0");
        }
    }

    [Token(Token = "0x2002530")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass179_0
    {
        [Token(Token = "0x400D190")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public InventoryScreen.HideoutInventoryScreenController inventoryScreenController;

        [Token(Token = "0x400D191")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public HideoutRepresentation _003C_003E4__this;

        [Token(Token = "0x600E9D0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass179_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9D0 token=0x600E9D0 RVA=0x6C2000");
        }

        [Token(Token = "0x600E9D1")]
        [Address(RVA = "0xD16AE0", Offset = "0xD154E0", VA = "0x180D16AE0")]
        internal void _003CShowInventoryScreen_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9D1 token=0x600E9D1 RVA=0xD16AE0");
        }
    }

    [Token(Token = "0x2002531")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass181_0
    {
        [Token(Token = "0x400D192")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public EAreaType type;

        [Token(Token = "0x600E9D2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass181_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9D2 token=0x600E9D2 RVA=0x6C2000");
        }

        [Token(Token = "0x600E9D3")]
        [Address(RVA = "0xD16AB0", Offset = "0xD154B0", VA = "0x180D16AB0")]
        internal bool _003CInitHideoutArea_003Eb__0(AreaData data)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9D3 token=0x600E9D3 RVA=0xD16AB0");
        }
    }

    [Token(Token = "0x2002532")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass185_0
    {
        [Token(Token = "0x400D193")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public HideoutPlayerOwner hideoutPlayerOwner;

        [Token(Token = "0x400D194")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public HideoutRepresentation _003C_003E4__this;

        [Token(Token = "0x600E9D4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass185_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9D4 token=0x600E9D4 RVA=0x6C2000");
        }

        [Token(Token = "0x600E9D5")]
        [Address(RVA = "0xD16B80", Offset = "0xD15580", VA = "0x180D16B80")]
        internal void _003CStartHideoutAreaDialogue_003Eg__DialogueActionFinishedHandler_007C0(DialogAction action)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9D5 token=0x600E9D5 RVA=0xD16B80");
        }
    }

    [Token(Token = "0x2002533")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass186_0
    {
        [Token(Token = "0x400D195")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public EAreaType areaType;

        [Token(Token = "0x600E9D6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass186_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9D6 token=0x600E9D6 RVA=0x6C2000");
        }

        [Token(Token = "0x600E9D7")]
        [Address(RVA = "0xD167F0", Offset = "0xD151F0", VA = "0x180D167F0")]
        internal bool _003COnResourceConsumptionChanged_003Eb__0(AreaInfo x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9D7 token=0x600E9D7 RVA=0xD167F0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002534")]
    [CompilerGenerated]
    private struct _003CCalculateItemRequirements_003Ed__167 : IAsyncStateMachine
    {
        [Token(Token = "0x400D196")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D197")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D198")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public bool decide;

        [Token(Token = "0x400D199")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public HideoutRepresentation _003C_003E4__this;

        [Token(Token = "0x400D19A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600E9D8")]
        [Address(RVA = "0xD16C70", Offset = "0xD15670", VA = "0x180D16C70", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9D8 token=0x600E9D8 RVA=0xD16C70");
        }

        [Token(Token = "0x600E9D9")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9D9 token=0x600E9D9 RVA=0x9C8840");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002535")]
    [CompilerGenerated]
    private struct _003CCancelProduction_003Ed__155 : IAsyncStateMachine
    {
        [Token(Token = "0x400D19B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D19C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x400D19D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public HideoutRepresentation _003C_003E4__this;

        [Token(Token = "0x400D19E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public BaseHideoutScheme scheme;

        [Token(Token = "0x400D19F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x600E9DA")]
        [Address(RVA = "0xD17110", Offset = "0xD15B10", VA = "0x180D17110", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9DA token=0x600E9DA RVA=0xD17110");
        }

        [Token(Token = "0x600E9DB")]
        [Address(RVA = "0xD173F0", Offset = "0xD15DF0", VA = "0x180D173F0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9DB token=0x600E9DB RVA=0xD173F0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002536")]
    [CompilerGenerated]
    private struct _003CCompleteUpgradeZone_003Ed__147 : IAsyncStateMachine
    {
        [Token(Token = "0x400D1A0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D1A1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D1A2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EAreaType areaType;

        [Token(Token = "0x400D1A3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public HideoutRepresentation _003C_003E4__this;

        [Token(Token = "0x400D1A4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private _003C_003Ec__DisplayClass147_0 _003C_003E8__1;

        [Token(Token = "0x400D1A5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x600E9DC")]
        [Address(RVA = "0xD17460", Offset = "0xD15E60", VA = "0x180D17460", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9DC token=0x600E9DC RVA=0xD17460");
        }

        [Token(Token = "0x600E9DD")]
        [Address(RVA = "0xD17E50", Offset = "0xD16850", VA = "0x180D17E50", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9DD token=0x600E9DD RVA=0xD17E50");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002537")]
    [CompilerGenerated]
    private struct _003CGetAreasQte_003Ed__108 : IAsyncStateMachine
    {
        [Token(Token = "0x400D1A6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D1A7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D1A8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public HideoutRepresentation _003C_003E4__this;

        [Token(Token = "0x400D1A9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<QteData[]> _003C_003Eu__1;

        [Token(Token = "0x600E9DE")]
        [Address(RVA = "0xD17EB0", Offset = "0xD168B0", VA = "0x180D17EB0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9DE token=0x600E9DE RVA=0xD17EB0");
        }

        [Token(Token = "0x600E9DF")]
        [Address(RVA = "0xD18200", Offset = "0xD16C00", VA = "0x180D18200", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9DF token=0x600E9DF RVA=0xD18200");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002538")]
    [CompilerGenerated]
    private struct _003CGetBackendTemplates_003Ed__107 : IAsyncStateMachine
    {
        [Token(Token = "0x400D1AA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D1AB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D1AC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public HideoutRepresentation _003C_003E4__this;

        [Token(Token = "0x400D1AD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<UnparsedData> _003C_003Eu__1;

        [Token(Token = "0x600E9E0")]
        [Address(RVA = "0xD18260", Offset = "0xD16C60", VA = "0x180D18260", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9E0 token=0x600E9E0 RVA=0xD18260");
        }

        [Token(Token = "0x600E9E1")]
        [Address(RVA = "0xD18620", Offset = "0xD17020", VA = "0x180D18620", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9E1 token=0x600E9E1 RVA=0xD18620");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002539")]
    [CompilerGenerated]
    private struct _003CGetHideoutCustomizationOffers_003Ed__110 : IAsyncStateMachine
    {
        [Token(Token = "0x400D1AE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D1AF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D1B0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public HideoutRepresentation _003C_003E4__this;

        [Token(Token = "0x400D1B1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<HideoutCustomizationOffersCollection> _003C_003Eu__1;

        [Token(Token = "0x600E9E2")]
        [Address(RVA = "0xD18680", Offset = "0xD17080", VA = "0x180D18680", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9E2 token=0x600E9E2 RVA=0xD18680");
        }

        [Token(Token = "0x600E9E3")]
        [Address(RVA = "0xD189D0", Offset = "0xD173D0", VA = "0x180D189D0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9E3 token=0x600E9E3 RVA=0xD189D0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200253A")]
    [CompilerGenerated]
    private struct _003CGetHideoutSettings_003Ed__109 : IAsyncStateMachine
    {
        [Token(Token = "0x400D1B2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D1B3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D1B4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public HideoutRepresentation _003C_003E4__this;

        [Token(Token = "0x400D1B5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<HideoutSettings> _003C_003Eu__1;

        [Token(Token = "0x600E9E4")]
        [Address(RVA = "0xD18A30", Offset = "0xD17430", VA = "0x180D18A30", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9E4 token=0x600E9E4 RVA=0xD18A30");
        }

        [Token(Token = "0x600E9E5")]
        [Address(RVA = "0xD18F60", Offset = "0xD17960", VA = "0x180D18F60", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9E5 token=0x600E9E5 RVA=0xD18F60");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200253B")]
    [CompilerGenerated]
    private struct _003CGetProducedItems_003Ed__159 : IAsyncStateMachine
    {
        [Token(Token = "0x400D1B6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D1B7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x400D1B8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public HideoutRepresentation _003C_003E4__this;

        [Token(Token = "0x400D1B9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ItemsProducerBase producer;

        [Token(Token = "0x400D1BA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public string schemeId;

        [Token(Token = "0x400D1BB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private _003C_003Ec__DisplayClass159_0 _003C_003E8__1;

        [Token(Token = "0x400D1BC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public bool showItemsListWindow;

        [Token(Token = "0x400D1BD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x600E9E6")]
        [Address(RVA = "0xD18FC0", Offset = "0xD179C0", VA = "0x180D18FC0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9E6 token=0x600E9E6 RVA=0xD18FC0");
        }

        [Token(Token = "0x600E9E7")]
        [Address(RVA = "0xD19870", Offset = "0xD18270", VA = "0x180D19870", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9E7 token=0x600E9E7 RVA=0xD19870");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200253C")]
    [CompilerGenerated]
    private struct _003CGetProductionRecipes_003Ed__111 : IAsyncStateMachine
    {
        [Token(Token = "0x400D1BE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D1BF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D1C0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public HideoutRepresentation _003C_003E4__this;

        [Token(Token = "0x400D1C1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<ProductionSchemesCollection> _003C_003Eu__1;

        [Token(Token = "0x600E9E8")]
        [Address(RVA = "0xD198E0", Offset = "0xD182E0", VA = "0x180D198E0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9E8 token=0x600E9E8 RVA=0xD198E0");
        }

        [Token(Token = "0x600E9E9")]
        [Address(RVA = "0xD19E00", Offset = "0xD18800", VA = "0x180D19E00", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9E9 token=0x600E9E9 RVA=0xD19E00");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200253D")]
    [CompilerGenerated]
    private struct _003CInit_003Ed__105 : IAsyncStateMachine
    {
        [Token(Token = "0x400D1C2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D1C3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D1C4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public IEftSession session;

        [Token(Token = "0x400D1C5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private HideoutDataLoader _003CdataLoader_003E5__2;

        [Token(Token = "0x400D1C6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600E9EA")]
        [Address(RVA = "0xD19E60", Offset = "0xD18860", VA = "0x180D19E60", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9EA token=0x600E9EA RVA=0xD19E60");
        }

        [Token(Token = "0x600E9EB")]
        [Address(RVA = "0xD1A230", Offset = "0xD18C30", VA = "0x180D1A230", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9EB token=0x600E9EB RVA=0xD1A230");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200253E")]
    [CompilerGenerated]
    private struct _003CRestartProduction_003Ed__154 : IAsyncStateMachine
    {
        [Token(Token = "0x400D1C7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D1C8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x400D1C9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public HideoutRepresentation _003C_003E4__this;

        [Token(Token = "0x400D1CA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public BaseHideoutScheme scheme;

        [Token(Token = "0x400D1CB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x600E9EC")]
        [Address(RVA = "0xD1A290", Offset = "0xD18C90", VA = "0x180D1A290", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9EC token=0x600E9EC RVA=0xD1A290");
        }

        [Token(Token = "0x600E9ED")]
        [Address(RVA = "0xD1A570", Offset = "0xD18F70", VA = "0x180D1A570", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9ED token=0x600E9ED RVA=0xD1A570");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200253F")]
    [CompilerGenerated]
    private struct _003CSelectItems_003Ed__169 : IAsyncStateMachine
    {
        [Token(Token = "0x400D1CC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D1CD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IEnumerable<ItemReference>> _003C_003Et__builder;

        [Token(Token = "0x400D1CE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public HideoutRepresentation _003C_003E4__this;

        [Token(Token = "0x400D1CF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ItemRequirement[] requirements;

        [Token(Token = "0x400D1D0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<CommoditiesToPurchase> _003C_003Eu__1;

        [Token(Token = "0x600E9EE")]
        [Address(RVA = "0xD1A5E0", Offset = "0xD18FE0", VA = "0x180D1A5E0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9EE token=0x600E9EE RVA=0xD1A5E0");
        }

        [Token(Token = "0x600E9EF")]
        [Address(RVA = "0xD1AC50", Offset = "0xD19650", VA = "0x180D1AC50", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9EF token=0x600E9EF RVA=0xD1AC50");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002540")]
    [CompilerGenerated]
    private struct _003CSetHideoutData_003Ed__116 : IAsyncStateMachine
    {
        [Token(Token = "0x400D1D1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D1D2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D1D3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public HideoutRepresentation _003C_003E4__this;

        [Token(Token = "0x400D1D4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public HideoutData hideoutData;

        [Token(Token = "0x400D1D5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public bool updateVisual;

        [Token(Token = "0x400D1D6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600E9F0")]
        [Address(RVA = "0xD1ACC0", Offset = "0xD196C0", VA = "0x180D1ACC0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9F0 token=0x600E9F0 RVA=0xD1ACC0");
        }

        [Token(Token = "0x600E9F1")]
        [Address(RVA = "0xD1B440", Offset = "0xD19E40", VA = "0x180D1B440", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9F1 token=0x600E9F1 RVA=0xD1B440");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002541")]
    [CompilerGenerated]
    private struct _003CStartCultistsProduction_003Ed__158 : IAsyncStateMachine
    {
        [Token(Token = "0x400D1D7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D1D8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D1D9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public HideoutRepresentation _003C_003E4__this;

        [Token(Token = "0x400D1DA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x600E9F2")]
        [Address(RVA = "0xD1B4A0", Offset = "0xD19EA0", VA = "0x180D1B4A0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9F2 token=0x600E9F2 RVA=0xD1B4A0");
        }

        [Token(Token = "0x600E9F3")]
        [Address(RVA = "0xD1B780", Offset = "0xD1A180", VA = "0x180D1B780", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9F3 token=0x600E9F3 RVA=0xD1B780");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002542")]
    [CompilerGenerated]
    private struct _003CStartImprovement_003Ed__168 : IAsyncStateMachine
    {
        [Token(Token = "0x400D1DB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D1DC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D1DD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Improvement improvement;

        [Token(Token = "0x400D1DE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public HideoutRepresentation _003C_003E4__this;

        [Token(Token = "0x400D1DF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public EAreaType areaType;

        [Token(Token = "0x400D1E0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<IEnumerable<ItemReference>> _003C_003Eu__1;

        [Token(Token = "0x600E9F4")]
        [Address(RVA = "0xD1B7E0", Offset = "0xD1A1E0", VA = "0x180D1B7E0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9F4 token=0x600E9F4 RVA=0xD1B7E0");
        }

        [Token(Token = "0x600E9F5")]
        [Address(RVA = "0xD1C130", Offset = "0xD1AB30", VA = "0x180D1C130", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9F5 token=0x600E9F5 RVA=0xD1C130");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002543")]
    [CompilerGenerated]
    private struct _003CStartScavCaseProduction_003Ed__157 : IAsyncStateMachine
    {
        [Token(Token = "0x400D1E1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D1E2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D1E3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public HideoutRepresentation _003C_003E4__this;

        [Token(Token = "0x400D1E4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ItemRequirement[] requirements;

        [Token(Token = "0x400D1E5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public string schemeId;

        [Token(Token = "0x400D1E6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private IEnumerable<IItemOperationResult> _003CoperationResults_003E5__2;

        [Token(Token = "0x400D1E7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x600E9F6")]
        [Address(RVA = "0xD1C190", Offset = "0xD1AB90", VA = "0x180D1C190", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9F6 token=0x600E9F6 RVA=0xD1C190");
        }

        [Token(Token = "0x600E9F7")]
        [Address(RVA = "0xD1CA80", Offset = "0xD1B480", VA = "0x180D1CA80", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9F7 token=0x600E9F7 RVA=0xD1CA80");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002544")]
    [CompilerGenerated]
    private struct _003CStartSingleProduction_003Ed__156 : IAsyncStateMachine
    {
        [Token(Token = "0x400D1E8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D1E9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D1EA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BaseHideoutScheme scheme;

        [Token(Token = "0x400D1EB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public HideoutRepresentation _003C_003E4__this;

        [Token(Token = "0x400D1EC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Action callback;

        [Token(Token = "0x400D1ED")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private ItemRequirement[] _003CrequiredItems_003E5__2;

        [Token(Token = "0x400D1EE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<IEnumerable<ItemReference>> _003C_003Eu__1;

        [Token(Token = "0x600E9F8")]
        [Address(RVA = "0xD1CAE0", Offset = "0xD1B4E0", VA = "0x180D1CAE0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9F8 token=0x600E9F8 RVA=0xD1CAE0");
        }

        [Token(Token = "0x600E9F9")]
        [Address(RVA = "0xD1D680", Offset = "0xD1C080", VA = "0x180D1D680", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9F9 token=0x600E9F9 RVA=0xD1D680");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002545")]
    [CompilerGenerated]
    private struct _003CUpgradeZone_003Ed__146 : IAsyncStateMachine
    {
        [Token(Token = "0x400D1EF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D1F0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D1F1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public HideoutRepresentation _003C_003E4__this;

        [Token(Token = "0x400D1F2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public RelatedRequirements requirements;

        [Token(Token = "0x400D1F3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public EAreaType areaType;

        [Token(Token = "0x400D1F4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private IEnumerable<IItemOperationResult> _003CoperationResults_003E5__2;

        [Token(Token = "0x400D1F5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x600E9FA")]
        [Address(RVA = "0xD1D6E0", Offset = "0xD1C0E0", VA = "0x180D1D6E0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9FA token=0x600E9FA RVA=0xD1D6E0");
        }

        [Token(Token = "0x600E9FB")]
        [Address(RVA = "0xD1DCB0", Offset = "0xD1C6B0", VA = "0x180D1DCB0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9FB token=0x600E9FB RVA=0xD1DCB0");
        }
    }

    [Token(Token = "0x400D131")]
    public const string NO_FREE_SPACE_TITLE = "no_free_space_title";

    [Token(Token = "0x400D132")]
    public const string NO_FREE_SPACE_MESSAGE = "no_free_space_message";

    [Token(Token = "0x400D133")]
    private const float DECIDE_DELAY = 0.5f;

    [Token(Token = "0x400D134")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly SpawnedInSessionItemComparer _comparer;

    [Token(Token = "0x400D135")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static readonly List<Item> _itemsBuffer;

    [Token(Token = "0x400D136")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action m_OnItemsChanged;

    [Token(Token = "0x400D137")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Action<Item> m_OnItemChanged;

    [Token(Token = "0x400D138")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action m_OnAreaUpdated;

    [Token(Token = "0x400D139")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Action<ItemsProducerBase, string> m_OnProducedItemsReceived;

    [Token(Token = "0x400D13A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private Action m_OnInited;

    [Token(Token = "0x400D13B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private AreaTemplate[] _areaTemplates;

    [Token(Token = "0x400D13C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private InventoryController _inventoryController;

    [Token(Token = "0x400D13D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private IEftSession _session;

    [Token(Token = "0x400D13E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private HideoutSkillManager _skillManager;

    [Token(Token = "0x400D13F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private BonusController _maxBonuses;

    [Token(Token = "0x400D140")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private QuestControllerClient _questController;

    [Token(Token = "0x400D141")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private AchievementsController _achievementsController;

    [Token(Token = "0x400D142")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private PrestigeController _prestigeController;

    [Token(Token = "0x400D143")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private BaseTraderDialogController _dialogController;

    [Token(Token = "0x400D144")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private readonly List<IUpdate> _updatables;

    [Token(Token = "0x400D145")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private readonly List<Item> _stashItems;

    [Token(Token = "0x400D146")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private readonly List<Item> _tempItemsCollection;

    [Token(Token = "0x400D147")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private readonly List<Item> _takeBackSlotItemsInQueue;

    [Token(Token = "0x400D148")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private readonly CompositeDisposable _compositeDisposable;

    [Token(Token = "0x400D149")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private List<Requirement> _allRequirements;

    [Token(Token = "0x400D14A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private Dictionary<EAreaType, AreaData> _areaDataIndex;

    [Token(Token = "0x400D14B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private List<AreaData> _areaDatas;

    [Token(Token = "0x400D14C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private bool _isRunning;

    [Token(Token = "0x400D14D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC1")]
    private bool _hasBeenInit;

    [Token(Token = "0x400D14E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private AreaInfo _generatorAreaInfo;

    [Token(Token = "0x400D14F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private AreaData _generatorData;

    [Token(Token = "0x400D150")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private bool _calculationInProgress;

    [Token(Token = "0x400D151")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private QteData[] _areasQteList;

    [Token(Token = "0x400D152")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    private Seed _seed;

    [Token(Token = "0x400D153")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    private RandomXORShift _randomXorShift;

    [Token(Token = "0x400D154")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    [CompilerGenerated]
    private EnergyController EnergyController__BackingField;

    [Token(Token = "0x400D155")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    [CompilerGenerated]
    private bool IsClientBusy__BackingField;

    [Token(Token = "0x400D156")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    [CompilerGenerated]
    private ProductionSchemesCollection ProductionSchemesCollection__BackingField;

    [Token(Token = "0x400D157")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    [CompilerGenerated]
    private ProductionController ProductionController__BackingField;

    [Token(Token = "0x400D158")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    [CompilerGenerated]
    private ImprovementController ImprovementController__BackingField;

    [Token(Token = "0x400D159")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    [CompilerGenerated]
    private HideoutSettings Settings__BackingField;

    [Token(Token = "0x400D15A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    [CompilerGenerated]
    private AreaInfo[] Areas__BackingField;

    [Token(Token = "0x400D15B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    [CompilerGenerated]
    private AreaTemplate[] BackendTemplatesData__BackingField;

    [Token(Token = "0x400D15C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    [CompilerGenerated]
    private HideoutCustomizationController CustomizationController__BackingField;

    [Token(Token = "0x400D15D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    private OfflineHealthController _healthController;

    [Token(Token = "0x400D15E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    private EEventType[] _events;

    [Token(Token = "0x400D15F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    private HashSet<ProductionScheme> _favoriteProductionSchemes;

    [Token(Token = "0x400D160")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    private HideoutCustomizationOffersCollection _customizationOffers;

    [Token(Token = "0x400D161")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    private readonly HashSet<Item> _processedItems;

    [Token(Token = "0x400D162")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    private EFT.Interactive.HideoutDialogEntryPoint[] _dialogEntryPoints;

    [Token(Token = "0x400D163")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x178")]
    [CompilerGenerated]
    private Action<DialogStartData> m_OnDialogStart;

    [Token(Token = "0x170021AA")]
    public IEnumerable<Item> AllStashItems
    {
        [Token(Token = "0x600E923")]
        [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E923 token=0x600E923 RVA=0x7229D0"); }
    }

    [Token(Token = "0x170021AB")]
    public EnergyController EnergyController
    {
        [Token(Token = "0x600E924")]
        [Address(RVA = "0x723010", Offset = "0x721A10", VA = "0x180723010")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E924 nativeRVA=0x723010.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EnergyController__BackingField;
        }
        [Token(Token = "0x600E925")]
        [Address(RVA = "0x723020", Offset = "0x721A20", VA = "0x180723020")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E925 token=0x600E925 RVA=0x723020"); }
    }

    [Token(Token = "0x170021AC")]
    public bool IsClientBusy
    {
        [Token(Token = "0x600E926")]
        [Address(RVA = "0x8D8CE0", Offset = "0x8D76E0", VA = "0x1808D8CE0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E926 nativeRVA=0x8D8CE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsClientBusy__BackingField;
        }
        [Token(Token = "0x600E927")]
        [Address(RVA = "0xD07BD0", Offset = "0xD065D0", VA = "0x180D07BD0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600E927 nativeRVA=0xD07BD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsClientBusy__BackingField = value;
        }
    }

    [Token(Token = "0x170021AD")]
    public ProductionSchemesCollection ProductionSchemesCollection
    {
        [Token(Token = "0x600E928")]
        [Address(RVA = "0x702DA0", Offset = "0x7017A0", VA = "0x180702DA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E928 nativeRVA=0x702DA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ProductionSchemesCollection__BackingField;
        }
        [Token(Token = "0x600E929")]
        [Address(RVA = "0x7230F0", Offset = "0x721AF0", VA = "0x1807230F0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E929 token=0x600E929 RVA=0x7230F0"); }
    }

    [Token(Token = "0x170021AE")]
    public ProductionController ProductionController
    {
        [Token(Token = "0x600E92A")]
        [Address(RVA = "0x702DB0", Offset = "0x7017B0", VA = "0x180702DB0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E92A nativeRVA=0x702DB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ProductionController__BackingField;
        }
        [Token(Token = "0x600E92B")]
        [Address(RVA = "0x723150", Offset = "0x721B50", VA = "0x180723150")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E92B token=0x600E92B RVA=0x723150"); }
    }

    [Token(Token = "0x170021AF")]
    public ImprovementController ImprovementController
    {
        [Token(Token = "0x600E92C")]
        [Address(RVA = "0x7231B0", Offset = "0x721BB0", VA = "0x1807231B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E92C nativeRVA=0x7231B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ImprovementController__BackingField;
        }
        [Token(Token = "0x600E92D")]
        [Address(RVA = "0x7231C0", Offset = "0x721BC0", VA = "0x1807231C0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E92D token=0x600E92D RVA=0x7231C0"); }
    }

    [Token(Token = "0x170021B0")]
    public HideoutSettings Settings
    {
        [Token(Token = "0x600E92E")]
        [Address(RVA = "0x723220", Offset = "0x721C20", VA = "0x180723220")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E92E nativeRVA=0x723220.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Settings__BackingField;
        }
        [Token(Token = "0x600E92F")]
        [Address(RVA = "0x723230", Offset = "0x721C30", VA = "0x180723230")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E92F token=0x600E92F RVA=0x723230"); }
    }

    [Token(Token = "0x170021B1")]
    public IEnumerable<ProductionScheme> FavoriteProductionSchemes
    {
        [Token(Token = "0x600E930")]
        [Address(RVA = "0x809690", Offset = "0x808090", VA = "0x180809690")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E930 token=0x600E930 RVA=0x809690"); }
    }

    [Token(Token = "0x170021B2")]
    private AreaInfo[] Areas
    {
        [Token(Token = "0x600E931")]
        [Address(RVA = "0x723290", Offset = "0x721C90", VA = "0x180723290")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E931 nativeRVA=0x723290.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Areas__BackingField;
        }
        [Token(Token = "0x600E932")]
        [Address(RVA = "0x7232A0", Offset = "0x721CA0", VA = "0x1807232A0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E932 token=0x600E932 RVA=0x7232A0"); }
    }

    [Token(Token = "0x170021B3")]
    public AreaTemplate[] BackendTemplatesData
    {
        [Token(Token = "0x600E933")]
        [Address(RVA = "0x723300", Offset = "0x721D00", VA = "0x180723300")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E933 nativeRVA=0x723300.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BackendTemplatesData__BackingField;
        }
        [Token(Token = "0x600E934")]
        [Address(RVA = "0x723310", Offset = "0x721D10", VA = "0x180723310")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E934 token=0x600E934 RVA=0x723310"); }
    }

    [Token(Token = "0x170021B4")]
    public List<AreaData> AreaDatas
    {
        [Token(Token = "0x600E935")]
        [Address(RVA = "0xD07BE0", Offset = "0xD065E0", VA = "0x180D07BE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E935 token=0x600E935 RVA=0xD07BE0"); }
    }

    [Token(Token = "0x170021B5")]
    public bool IsEnergyGenerationOn
    {
        [Token(Token = "0x600E936")]
        [Address(RVA = "0xD07CB0", Offset = "0xD066B0", VA = "0x180D07CB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E936 token=0x600E936 RVA=0xD07CB0"); }
    }

    [Token(Token = "0x170021B6")]
    public HideoutCustomizationController CustomizationController
    {
        [Token(Token = "0x600E937")]
        [Address(RVA = "0x809540", Offset = "0x807F40", VA = "0x180809540")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E937 nativeRVA=0x809540.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CustomizationController__BackingField;
        }
        [Token(Token = "0x600E938")]
        [Address(RVA = "0x809550", Offset = "0x807F50", VA = "0x180809550")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E938 token=0x600E938 RVA=0x809550"); }
    }

    [Token(Token = "0x170021B7")]
    public EFT.Interactive.HideoutDialogEntryPoint[] DialogEntryPoints
    {
        [Token(Token = "0x600E939")]
        [Address(RVA = "0x8097E0", Offset = "0x8081E0", VA = "0x1808097E0")]
        get
        {
            // Reimplemented token=0x0600E939 nativeRVA=0x8097E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._dialogEntryPoints;
        }
        [Token(Token = "0x600E93A")]
        [Address(RVA = "0xD07CD0", Offset = "0xD066D0", VA = "0x180D07CD0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E93A token=0x600E93A RVA=0xD07CD0"); }
    }

    [Token(Token = "0x170021B8")]
    public EEventType[] Events
    {
        [Token(Token = "0x600E93B")]
        [Address(RVA = "0x809620", Offset = "0x808020", VA = "0x180809620")]
        get
        {
            // Reimplemented token=0x0600E93B nativeRVA=0x809620.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._events;
        }
        [Token(Token = "0x600E93C")]
        [Address(RVA = "0xD07E90", Offset = "0xD06890", VA = "0x180D07E90")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E93C token=0x600E93C RVA=0xD07E90"); }
    }

    [Token(Token = "0x140002B0")]
    public event Action OnItemsChanged
    {
        [Token(Token = "0x600E919")]
        [Address(RVA = "0xD071F0", Offset = "0xD05BF0", VA = "0x180D071F0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E919 token=0x600E919 RVA=0xD071F0"); }
        [Token(Token = "0x600E91A")]
        [Address(RVA = "0xD072E0", Offset = "0xD05CE0", VA = "0x180D072E0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E91A token=0x600E91A RVA=0xD072E0"); }
    }

    [Token(Token = "0x140002B1")]
    public event Action<Item> OnItemChanged
    {
        [Token(Token = "0x600E91B")]
        [Address(RVA = "0xD073D0", Offset = "0xD05DD0", VA = "0x180D073D0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E91B token=0x600E91B RVA=0xD073D0"); }
        [Token(Token = "0x600E91C")]
        [Address(RVA = "0xD074E0", Offset = "0xD05EE0", VA = "0x180D074E0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E91C token=0x600E91C RVA=0xD074E0"); }
    }

    [Token(Token = "0x140002B2")]
    public event Action OnAreaUpdated
    {
        [Token(Token = "0x600E91D")]
        [Address(RVA = "0xD075F0", Offset = "0xD05FF0", VA = "0x180D075F0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E91D token=0x600E91D RVA=0xD075F0"); }
        [Token(Token = "0x600E91E")]
        [Address(RVA = "0xD076E0", Offset = "0xD060E0", VA = "0x180D076E0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E91E token=0x600E91E RVA=0xD076E0"); }
    }

    [Token(Token = "0x140002B3")]
    public event Action<ItemsProducerBase, string> OnProducedItemsReceived
    {
        [Token(Token = "0x600E91F")]
        [Address(RVA = "0xD077D0", Offset = "0xD061D0", VA = "0x180D077D0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E91F token=0x600E91F RVA=0xD077D0"); }
        [Token(Token = "0x600E920")]
        [Address(RVA = "0xD078E0", Offset = "0xD062E0", VA = "0x180D078E0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E920 token=0x600E920 RVA=0xD078E0"); }
    }

    [Token(Token = "0x140002B4")]
    public event Action OnInited
    {
        [Token(Token = "0x600E921")]
        [Address(RVA = "0xD079F0", Offset = "0xD063F0", VA = "0x180D079F0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E921 token=0x600E921 RVA=0xD079F0"); }
        [Token(Token = "0x600E922")]
        [Address(RVA = "0xD07AE0", Offset = "0xD064E0", VA = "0x180D07AE0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E922 token=0x600E922 RVA=0xD07AE0"); }
    }

    [Token(Token = "0x140002B5")]
    public event Action<DialogStartData> OnDialogStart
    {
        [Token(Token = "0x600E93D")]
        [Address(RVA = "0xD07EF0", Offset = "0xD068F0", VA = "0x180D07EF0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E93D token=0x600E93D RVA=0xD07EF0"); }
        [Token(Token = "0x600E93E")]
        [Address(RVA = "0xD08010", Offset = "0xD06A10", VA = "0x180D08010")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E93E token=0x600E93E RVA=0xD08010"); }
    }

    [Token(Token = "0x600E93F")]
    [Address(RVA = "0xD08130", Offset = "0xD06B30", VA = "0x180D08130")]
    [AsyncStateMachine(typeof(_003CInit_003Ed__105))]
    public Task Init(IEftSession session)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E93F token=0x600E93F RVA=0xD08130");
    }

    [Token(Token = "0x600E940")]
    [Address(RVA = "0xD082E0", Offset = "0xD06CE0", VA = "0x180D082E0")]
    public void Init(
        IEftSession session,
        AreaTemplate[] areaTemplates,
        QteData[] qteData,
        HideoutSettings settings,
        ProductionSchemesCollection schemes,
        HideoutCustomizationOffersCollection customization,
        HideoutAreasInfo areaInfo
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E940 token=0x600E940 RVA=0xD082E0");
    }

    [Token(Token = "0x600E941")]
    [Address(RVA = "0xD08AE0", Offset = "0xD074E0", VA = "0x180D08AE0")]
    [AsyncStateMachine(typeof(_003CGetBackendTemplates_003Ed__107))]
    private Task GetBackendTemplates()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E941 token=0x600E941 RVA=0xD08AE0");
    }

    [Token(Token = "0x600E942")]
    [Address(RVA = "0xD08C90", Offset = "0xD07690", VA = "0x180D08C90")]
    [AsyncStateMachine(typeof(_003CGetAreasQte_003Ed__108))]
    private Task GetAreasQte()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E942 token=0x600E942 RVA=0xD08C90");
    }

    [Token(Token = "0x600E943")]
    [Address(RVA = "0xD08E40", Offset = "0xD07840", VA = "0x180D08E40")]
    [AsyncStateMachine(typeof(_003CGetHideoutSettings_003Ed__109))]
    private Task GetHideoutSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E943 token=0x600E943 RVA=0xD08E40");
    }

    [Token(Token = "0x600E944")]
    [Address(RVA = "0xD08FF0", Offset = "0xD079F0", VA = "0x180D08FF0")]
    [AsyncStateMachine(typeof(_003CGetHideoutCustomizationOffers_003Ed__110))]
    private Task GetHideoutCustomizationOffers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E944 token=0x600E944 RVA=0xD08FF0");
    }

    [Token(Token = "0x600E945")]
    [Address(RVA = "0xD091A0", Offset = "0xD07BA0", VA = "0x180D091A0")]
    [AsyncStateMachine(typeof(_003CGetProductionRecipes_003Ed__111))]
    private Task GetProductionRecipes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E945 token=0x600E945 RVA=0xD091A0");
    }

    [Token(Token = "0x600E946")]
    [Address(RVA = "0xD09350", Offset = "0xD07D50", VA = "0x180D09350")]
    private void DeInit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E946 token=0x600E946 RVA=0xD09350");
    }

    [Token(Token = "0x600E947")]
    [Address(RVA = "0xD09A20", Offset = "0xD08420", VA = "0x180D09A20")]
    public void UpdateProduction(Dictionary<string, ProductionData> productionDataChanges)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E947 token=0x600E947 RVA=0xD09A20");
    }

    [Token(Token = "0x600E948")]
    [Address(RVA = "0xD09A80", Offset = "0xD08480", VA = "0x180D09A80")]
    public void UpdateSchemes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E948 token=0x600E948 RVA=0xD09A80");
    }

    [Token(Token = "0x600E949")]
    [Address(RVA = "0xD09CB0", Offset = "0xD086B0", VA = "0x180D09CB0")]
    public void UpdateImprovements(Dictionary<string, ImprovementData> improvements)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E949 token=0x600E949 RVA=0xD09CB0");
    }

    [Token(Token = "0x600E94A")]
    [Address(RVA = "0xD09D10", Offset = "0xD08710", VA = "0x180D09D10")]
    [AsyncStateMachine(typeof(_003CSetHideoutData_003Ed__116))]
    public Task SetHideoutData(HideoutData hideoutData, bool updateVisual)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E94A token=0x600E94A RVA=0xD09D10");
    }

    [Token(Token = "0x600E94B")]
    [Address(RVA = "0xD09F30", Offset = "0xD08930", VA = "0x180D09F30")]
    private void StoreOurAreaInfo(AreaInfo areaInfo, AreaData areaData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E94B token=0x600E94B RVA=0xD09F30");
    }

    [Token(Token = "0x600E94C")]
    [Address(RVA = "0xD0A240", Offset = "0xD08C40", VA = "0x180D0A240")]
    public void SetupControllers(
        InventoryController inventoryController,
        OfflineHealthController healthController,
        QuestControllerClientBackend questController,
        AchievementsController achievementsController,
        PrestigeController prestigeController,
        BaseTraderDialogController dialogController
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E94C token=0x600E94C RVA=0xD0A240");
    }

    [Token(Token = "0x600E94D")]
    [Address(RVA = "0xD0B0D0", Offset = "0xD09AD0", VA = "0x180D0B0D0")]
    private void InitProfileData(AreaData areaData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E94D token=0x600E94D RVA=0xD0B0D0");
    }

    [Token(Token = "0x600E94E")]
    [Address(RVA = "0xD0B910", Offset = "0xD0A310", VA = "0x180D0B910")]
    private void TryDecideStatuses(bool isGuestArea)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E94E token=0x600E94E RVA=0xD0B910");
    }

    [Token(Token = "0x600E94F")]
    [Address(RVA = "0xD0B920", Offset = "0xD0A320", VA = "0x180D0B920")]
    private void UpdateLinkedAreas(AreaData areaData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E94F token=0x600E94F RVA=0xD0B920");
    }

    [Token(Token = "0x600E950")]
    [Address(RVA = "0xD0BB60", Offset = "0xD0A560", VA = "0x180D0BB60")]
    private void UpdateAllAreaRequirementsList(AreaData areaData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E950 token=0x600E950 RVA=0xD0BB60");
    }

    [Token(Token = "0x600E951")]
    [Address(RVA = "0xD0C3D0", Offset = "0xD0ADD0", VA = "0x180D0C3D0")]
    public double GetMaxBonus(EBonusType bonusType, double input)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E951 token=0x600E951 RVA=0xD0C3D0");
    }

    [Token(Token = "0x600E952")]
    [Address(RVA = "0xD0C450", Offset = "0xD0AE50", VA = "0x180D0C450")]
    public void ApplyChanges()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E952 token=0x600E952 RVA=0xD0C450");
    }

    [Token(Token = "0x600E953")]
    [Address(RVA = "0xD0C4A0", Offset = "0xD0AEA0", VA = "0x180D0C4A0")]
    private void SkillLevelChangedHandler(BaseSkill skill)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E953 token=0x600E953 RVA=0xD0C4A0");
    }

    [Token(Token = "0x600E954")]
    [Address(RVA = "0xD0C4B0", Offset = "0xD0AEB0", VA = "0x180D0C4B0")]
    private void TraderChangedHandler(Profile.TraderInfo traderInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E954 token=0x600E954 RVA=0xD0C4B0");
    }

    [Token(Token = "0x600E955")]
    [Address(RVA = "0xD0C4C0", Offset = "0xD0AEC0", VA = "0x180D0C4C0")]
    private void RecalculateAllRequirements()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E955 token=0x600E955 RVA=0xD0C4C0");
    }

    [Token(Token = "0x600E956")]
    [Address(RVA = "0xD0C680", Offset = "0xD0B080", VA = "0x180D0C680")]
    private void CalculateQuestRequirements(bool decide)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E956 token=0x600E956 RVA=0xD0C680");
    }

    [Token(Token = "0x600E957")]
    [Address(RVA = "0xD0C8C0", Offset = "0xD0B2C0", VA = "0x180D0C8C0")]
    private void UpdateMaxBonuses()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E957 token=0x600E957 RVA=0xD0C8C0");
    }

    [Token(Token = "0x600E958")]
    [Address(RVA = "0xD0CE30", Offset = "0xD0B830", VA = "0x180D0CE30")]
    private void PrepareAreaData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E958 token=0x600E958 RVA=0xD0CE30");
    }

    [Token(Token = "0x600E959")]
    [Address(RVA = "0xD0DA70", Offset = "0xD0C470", VA = "0x180D0DA70")]
    private void UpdateAreaStages(Dictionary<int, Stage> stages, AreaTemplate areaTemplate, IEnumerable<QteData> areaQteDatas)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E959 token=0x600E959 RVA=0xD0DA70");
    }

    [Token(Token = "0x600E95A")]
    [Address(RVA = "0xD0E200", Offset = "0xD0CC00", VA = "0x180D0E200")]
    private void AreaSelectedHandler(EAreaType type, bool selected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E95A token=0x600E95A RVA=0xD0E200");
    }

    [Token(Token = "0x600E95B")]
    [Address(RVA = "0xD0E3A0", Offset = "0xD0CDA0", VA = "0x180D0E3A0")]
    private void PrepareConsumptionData(Stage stage, int level, EAreaType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E95B token=0x600E95B RVA=0xD0E3A0");
    }

    [Token(Token = "0x600E95C")]
    [Address(RVA = "0xD0E580", Offset = "0xD0CF80", VA = "0x180D0E580")]
    private List<BaseHideoutScheme> AreaSchemesByType(EAreaType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E95C token=0x600E95C RVA=0xD0E580");
    }

    [Token(Token = "0x600E95D")]
    [Address(RVA = "0xD0E780", Offset = "0xD0D180", VA = "0x180D0E780")]
    private void PrepareProductionData(AreaData data, AreaInfo areaInfo, EAreaType type, Profile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E95D token=0x600E95D RVA=0xD0E780");
    }

    [Token(Token = "0x600E95E")]
    [Address(RVA = "0xD0EB10", Offset = "0xD0D510", VA = "0x180D0EB10")]
    private void UpdateAreaSchemes(AreaData data, List<BaseHideoutScheme> areaSchemes, Profile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E95E token=0x600E95E RVA=0xD0EB10");
    }

    [Token(Token = "0x600E95F")]
    [Address(RVA = "0xD0EDF0", Offset = "0xD0D7F0", VA = "0x180D0EDF0")]
    private void EnergyGenerationChanged(bool isPowerOn)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E95F token=0x600E95F RVA=0xD0EDF0");
    }

    [Token(Token = "0x600E960")]
    [Address(RVA = "0xD0EFD0", Offset = "0xD0D9D0", VA = "0x180D0EFD0")]
    private List<HideoutItemReference> GetItemReferences(ItemRequirement[] requirements)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E960 token=0x600E960 RVA=0xD0EFD0");
    }

    [Token(Token = "0x600E961")]
    [Address(RVA = "0xD0F450", Offset = "0xD0DE50", VA = "0x180D0F450")]
    [CanBeNull]
    private IEnumerable<IItemOperationResult> ResolveReferenceAction(IEnumerable<HideoutItemReference> references)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E961 token=0x600E961 RVA=0xD0F450");
    }

    [Token(Token = "0x600E962")]
    [Address(RVA = "0xD0F5E0", Offset = "0xD0DFE0", VA = "0x180D0F5E0")]
    [CanBeNull]
    private IEnumerable<IItemOperationResult> RemoveSpentItems(IEnumerable<ItemToHandover> items)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E962 token=0x600E962 RVA=0xD0F5E0");
    }

    [Token(Token = "0x600E963")]
    [Address(RVA = "0xD0FC00", Offset = "0xD0E600", VA = "0x180D0FC00")]
    private void RecalculatePlayerItems()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E963 token=0x600E963 RVA=0xD0FC00");
    }

    [Token(Token = "0x600E964")]
    [Address(RVA = "0xD0FC30", Offset = "0xD0E630", VA = "0x180D0FC30")]
    private void RehashPlayerItems()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E964 token=0x600E964 RVA=0xD0FC30");
    }

    [Token(Token = "0x600E965")]
    [Address(RVA = "0xD0FD10", Offset = "0xD0E710", VA = "0x180D0FD10")]
    private void AddItemEventHandler(AddItemEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E965 token=0x600E965 RVA=0xD0FD10");
    }

    [Token(Token = "0x600E966")]
    [Address(RVA = "0xD100E0", Offset = "0xD0EAE0", VA = "0x180D100E0")]
    private void RemoveItemEventHandler(RemoveItemEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E966 token=0x600E966 RVA=0xD100E0");
    }

    [Token(Token = "0x600E967")]
    [Address(RVA = "0xD10360", Offset = "0xD0ED60", VA = "0x180D10360")]
    private void RefreshItemEvent(RefreshItemEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E967 token=0x600E967 RVA=0xD10360");
    }

    [Token(Token = "0x600E968")]
    [Address(RVA = "0xD10740", Offset = "0xD0F140", VA = "0x180D10740")]
    [AsyncStateMachine(typeof(_003CUpgradeZone_003Ed__146))]
    public Task UpgradeZone(EAreaType areaType, RelatedRequirements requirements)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E968 token=0x600E968 RVA=0xD10740");
    }

    [Token(Token = "0x600E969")]
    [Address(RVA = "0xD10970", Offset = "0xD0F370", VA = "0x180D10970")]
    [AsyncStateMachine(typeof(_003CCompleteUpgradeZone_003Ed__147))]
    public Task CompleteUpgradeZone(EAreaType areaType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E969 token=0x600E969 RVA=0xD10970");
    }

    [Token(Token = "0x600E96A")]
    public IEnumerable<T> GetAvailableItemsByFilter<T>(
        [Optional] IEnumerable<MongoID> templateIdFilter,
        [Optional] Func<Item, bool> predicate,
        bool onlyExamined = false
    )
        where T : Item
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E96A token=0x600E96A RVA=unavailable");
    }

    [Token(Token = "0x600E96B")]
    [Address(RVA = "0xD10B40", Offset = "0xD0F540", VA = "0x180D10B40")]
    public void AddItemToProcessingList(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E96B token=0x600E96B RVA=0xD10B40");
    }

    [Token(Token = "0x600E96C")]
    [Address(RVA = "0xD10BB0", Offset = "0xD0F5B0", VA = "0x180D10BB0")]
    public void ClearProcessingList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E96C token=0x600E96C RVA=0xD10BB0");
    }

    [Token(Token = "0x600E96D")]
    [Address(RVA = "0xD10C00", Offset = "0xD0F600", VA = "0x180D10C00")]
    public void PutItemInAreaSlot(
        EAreaType areaType,
        int slotIndex,
        Item item,
        [Optional] [DefaultParameterValue(1)] int count,
        [Optional] Callback callback
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E96D token=0x600E96D RVA=0xD10C00");
    }

    [Token(Token = "0x600E96E")]
    [Address(RVA = "0xD10DC0", Offset = "0xD0F7C0", VA = "0x180D10DC0")]
    public void PutManyInAreaSlots(EAreaType areaType, Dictionary<int, HideoutItemReference> slotItems, Callback onComplete)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E96E token=0x600E96E RVA=0xD10DC0");
    }

    [Token(Token = "0x600E96F")]
    [Address(RVA = "0xD10E50", Offset = "0xD0F850", VA = "0x180D10E50")]
    public bool TakeItemsFromAreaSlot(EAreaType areaType, int slotIndex, MongoID itemTemplate, [Optional] Callback onComplete)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E96F token=0x600E96F RVA=0xD10E50");
    }

    [Token(Token = "0x600E970")]
    [Address(RVA = "0xD113D0", Offset = "0xD0FDD0", VA = "0x180D113D0")]
    [AsyncStateMachine(typeof(_003CRestartProduction_003Ed__154))]
    public Task<IResult> RestartProduction(BaseHideoutScheme scheme)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E970 token=0x600E970 RVA=0xD113D0");
    }

    [Token(Token = "0x600E971")]
    [Address(RVA = "0xD115B0", Offset = "0xD0FFB0", VA = "0x180D115B0")]
    [AsyncStateMachine(typeof(_003CCancelProduction_003Ed__155))]
    public Task<IResult> CancelProduction(BaseHideoutScheme scheme)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E971 token=0x600E971 RVA=0xD115B0");
    }

    [Token(Token = "0x600E972")]
    [Address(RVA = "0xD11790", Offset = "0xD10190", VA = "0x180D11790")]
    [AsyncStateMachine(typeof(_003CStartSingleProduction_003Ed__156))]
    public Task StartSingleProduction(BaseHideoutScheme scheme, Action callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E972 token=0x600E972 RVA=0xD11790");
    }

    [Token(Token = "0x600E973")]
    [Address(RVA = "0xD11A10", Offset = "0xD10410", VA = "0x180D11A10")]
    [AsyncStateMachine(typeof(_003CStartScavCaseProduction_003Ed__157))]
    public Task StartScavCaseProduction(string schemeId, ItemRequirement[] requirements)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E973 token=0x600E973 RVA=0xD11A10");
    }

    [Token(Token = "0x600E974")]
    [Address(RVA = "0xD11C90", Offset = "0xD10690", VA = "0x180D11C90")]
    [AsyncStateMachine(typeof(_003CStartCultistsProduction_003Ed__158))]
    public Task StartCultistsProduction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E974 token=0x600E974 RVA=0xD11C90");
    }

    [Token(Token = "0x600E975")]
    [Address(RVA = "0xD11E40", Offset = "0xD10840", VA = "0x180D11E40")]
    [AsyncStateMachine(typeof(_003CGetProducedItems_003Ed__159))]
    public Task<bool> GetProducedItems(ItemsProducerBase producer, string schemeId, bool showItemsListWindow)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E975 token=0x600E975 RVA=0xD11E40");
    }

    [Token(Token = "0x600E976")]
    [Address(RVA = "0xD120B0", Offset = "0xD10AB0", VA = "0x180D120B0")]
    public void StartContinuousProduction(string schemeId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E976 token=0x600E976 RVA=0xD120B0");
    }

    [Token(Token = "0x600E977")]
    [Address(RVA = "0xD12110", Offset = "0xD10B10", VA = "0x180D12110", Slot = "4")]
    public void Update(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E977 token=0x600E977 RVA=0xD12110");
    }

    [Token(Token = "0x600E978")]
    [Address(RVA = "0xD12540", Offset = "0xD10F40", VA = "0x180D12540")]
    private void CalculateAreaRequirements()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E978 token=0x600E978 RVA=0xD12540");
    }

    [Token(Token = "0x600E979")]
    [Address(RVA = "0xD12810", Offset = "0xD11210", VA = "0x180D12810")]
    private void CalculateSkillRequirements(bool decide)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E979 token=0x600E979 RVA=0xD12810");
    }

    [Token(Token = "0x600E97A")]
    [Address(RVA = "0xD12A80", Offset = "0xD11480", VA = "0x180D12A80")]
    private void CalculateTraderRequirements(bool decide)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E97A token=0x600E97A RVA=0xD12A80");
    }

    [Token(Token = "0x600E97B")]
    [Address(RVA = "0xD12EB0", Offset = "0xD118B0", VA = "0x180D12EB0")]
    private void CalculateHealthRequirements(OfflineHealthController healthController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E97B token=0x600E97B RVA=0xD12EB0");
    }

    [Token(Token = "0x600E97C")]
    [Address(RVA = "0xD13100", Offset = "0xD11B00", VA = "0x180D13100")]
    private void CalculateBodyPartBuffRequirements(OfflineHealthController healthController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E97C token=0x600E97C RVA=0xD13100");
    }

    [Token(Token = "0x600E97D")]
    [Address(RVA = "0xD13350", Offset = "0xD11D50", VA = "0x180D13350")]
    [AsyncStateMachine(typeof(_003CCalculateItemRequirements_003Ed__167))]
    private void CalculateItemRequirements(bool decide)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E97D token=0x600E97D RVA=0xD13350");
    }

    [Token(Token = "0x600E97E")]
    [Address(RVA = "0xD13530", Offset = "0xD11F30", VA = "0x180D13530")]
    [AsyncStateMachine(typeof(_003CStartImprovement_003Ed__168))]
    public Task StartImprovement(Improvement improvement, EAreaType areaType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E97E token=0x600E97E RVA=0xD13530");
    }

    [Token(Token = "0x600E97F")]
    [Address(RVA = "0xD13750", Offset = "0xD12150", VA = "0x180D13750")]
    [AsyncStateMachine(typeof(_003CSelectItems_003Ed__169))]
    private Task<IEnumerable<ItemReference>> SelectItems(ItemRequirement[] requirements)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E97F token=0x600E97F RVA=0xD13750");
    }

    [Token(Token = "0x600E980")]
    [Address(RVA = "0xD13930", Offset = "0xD12330", VA = "0x180D13930")]
    private void UpdateIconStatuses()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E980 token=0x600E980 RVA=0xD13930");
    }

    [Token(Token = "0x600E981")]
    [Address(RVA = "0xD13AC0", Offset = "0xD124C0", VA = "0x180D13AC0")]
    private void DecideStatuses()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E981 token=0x600E981 RVA=0xD13AC0");
    }

    [Token(Token = "0x600E982")]
    [Address(RVA = "0xD13C30", Offset = "0xD12630", VA = "0x180D13C30")]
    public void ActivateWeapon(HideoutPlayerOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E982 token=0x600E982 RVA=0xD13C30");
    }

    [Token(Token = "0x600E983")]
    [Address(RVA = "0xD13E10", Offset = "0xD12810", VA = "0x180D13E10")]
    public int GetShootingRangeScore()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E983 token=0x600E983 RVA=0xD13E10");
    }

    [Token(Token = "0x600E984")]
    [Address(RVA = "0xD13E60", Offset = "0xD12860", VA = "0x180D13E60")]
    public void SetShootingRangeScore(int value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E984 token=0x600E984 RVA=0xD13E60");
    }

    [Token(Token = "0x600E985")]
    [Address(RVA = "0xD13EC0", Offset = "0xD128C0", VA = "0x180D13EC0")]
    public void WorkoutOperation(IEnumerable<bool> qtesResult, string qteId, string accountId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E985 token=0x600E985 RVA=0xD13EC0");
    }

    [Token(Token = "0x600E986")]
    [Address(RVA = "0xD14010", Offset = "0xD12A10", VA = "0x180D14010")]
    public bool InQteRandomChance(float chance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E986 token=0x600E986 RVA=0xD14010");
    }

    [Token(Token = "0x600E987")]
    [Address(RVA = "0xD14050", Offset = "0xD12A50", VA = "0x180D14050")]
    public int QteRandomNext(int min, int max)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E987 token=0x600E987 RVA=0xD14050");
    }

    [Token(Token = "0x600E988")]
    [Address(RVA = "0xD14180", Offset = "0xD12B80", VA = "0x180D14180")]
    public void ShowAreaItemsTransferScreen(EAreaType areaType, [Optional] Action exitAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E988 token=0x600E988 RVA=0xD14180");
    }

    [Token(Token = "0x600E989")]
    [Address(RVA = "0xD14690", Offset = "0xD13090", VA = "0x180D14690")]
    public void ShowInventoryScreen([Optional] Action exitAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E989 token=0x600E989 RVA=0xD14690");
    }

    [Token(Token = "0x600E98A")]
    [Address(RVA = "0xD149B0", Offset = "0xD133B0", VA = "0x180D149B0")]
    private void DialogStartHandler(DialogStartData dialogData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E98A token=0x600E98A RVA=0xD149B0");
    }

    [Token(Token = "0x600E98B")]
    [Address(RVA = "0xD14A00", Offset = "0xD13400", VA = "0x180D14A00")]
    public AreaData InitHideoutArea(EAreaType type, HideoutArea area)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E98B token=0x600E98B RVA=0xD14A00");
    }

    [Token(Token = "0x600E98C")]
    [Address(RVA = "0xD14B60", Offset = "0xD13560", VA = "0x180D14B60")]
    private void AddFavoriteScheme(BaseHideoutScheme scheme)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E98C token=0x600E98C RVA=0xD14B60");
    }

    [Token(Token = "0x600E98D")]
    [Address(RVA = "0xD14C00", Offset = "0xD13600", VA = "0x180D14C00")]
    private void RemoveFavoriteScheme(BaseHideoutScheme scheme)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E98D token=0x600E98D RVA=0xD14C00");
    }

    [Token(Token = "0x600E98E")]
    [Address(RVA = "0xD14C80", Offset = "0xD13680", VA = "0x180D14C80")]
    public EventDialogScreen.EventDialogScreenController StartGameScreen(MongoID dialogId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E98E token=0x600E98E RVA=0xD14C80");
    }

    [Token(Token = "0x600E98F")]
    [Address(RVA = "0xD14D90", Offset = "0xD13790", VA = "0x180D14D90")]
    public void StartHideoutAreaDialogue(HideoutPlayerOwner hideoutPlayerOwner, ITraderAnimationController animController, string traderId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E98F token=0x600E98F RVA=0xD14D90");
    }

    [Token(Token = "0x600E990")]
    [Address(RVA = "0xD15030", Offset = "0xD13A30", VA = "0x180D15030")]
    private void OnResourceConsumptionChanged(EAreaType areaType, Item[] items)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E990 token=0x600E990 RVA=0xD15030");
    }

    [Token(Token = "0x600E991")]
    [Address(RVA = "0xD151C0", Offset = "0xD13BC0", VA = "0x180D151C0")]
    public HideoutRepresentation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E991 token=0x600E991 RVA=0xD151C0");
    }

    [Token(Token = "0x600E992")]
    [Address(RVA = "0xD15720", Offset = "0xD14120", VA = "0x180D15720")]
    static HideoutRepresentation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E992 token=0x600E992 RVA=0xD15720");
    }

    [Token(Token = "0x600E993")]
    [Address(RVA = "0xD15910", Offset = "0xD14310", VA = "0x180D15910")]
    [CompilerGenerated]
    private void _003CGetItemReferences_003Eg__FillBufferWithSuitableItems_007C138_0(List<Item> itemsBuffer, ItemRequirement requirement)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E993 token=0x600E993 RVA=0xD15910");
    }

    [Token(Token = "0x600E994")]
    [Address(RVA = "0xD15BB0", Offset = "0xD145B0", VA = "0x180D15BB0")]
    [CompilerGenerated]
    private void _003CWorkoutOperation_003Eb__175_0(IResult result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E994 token=0x600E994 RVA=0xD15BB0");
    }
}
