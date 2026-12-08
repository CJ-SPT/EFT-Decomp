// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using Diz.LanguageExtensions;
using EFT.Builds;
using EFT.HealthSystem;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI.Builds;
using EFT.UI.Health;
using EFT.UI.Screens;
using EFT.Utilities;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003833")]
public sealed class EquipmentBuildsScreen : EftScreen<EquipmentBuildsScreen.EquipmentBuildsScreenController, EquipmentBuildsScreen>
{
    [Token(Token = "0x2003834")]
    private sealed class EquipmentBuildsTabController : SimpleTabController
    {
        [Token(Token = "0x4012143")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private readonly EquipmentBuildsScreen _screen;

        [Token(Token = "0x4012144")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private readonly EEquipmentBuildType _equipmentBuildType;

        [Token(Token = "0x601584E")]
        [Address(RVA = "0xAC5950", Offset = "0xAC4350", VA = "0x180AC5950")]
        public EquipmentBuildsTabController(EquipmentBuildsScreen screen, EEquipmentBuildType equipmentBuildType)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601584E token=0x601584E RVA=0xAC5950");
        }

        [Token(Token = "0x601584F")]
        [Address(RVA = "0x14FA1D0", Offset = "0x14F8BD0", VA = "0x1814FA1D0", Slot = "6")]
        public override void Show()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601584F token=0x601584F RVA=0x14FA1D0");
        }
    }

    [Token(Token = "0x2003835")]
    public sealed class EquipmentBuildsScreenController
        : EftScreenManager.EftScreenController<EquipmentBuildsScreenController, EquipmentBuildsScreen>
    {
        [Token(Token = "0x4012145")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public readonly IEftSession Session;

        [Token(Token = "0x4012146")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        public readonly BackEndInventoryController InventoryController;

        [Token(Token = "0x4012147")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        public readonly IHealthController HealthController;

        [Token(Token = "0x4012148")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        public readonly InventoryEquipment EquipmentToApply;

        [Token(Token = "0x4012149")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        [CompilerGenerated]
        private string LastSelectedBuildId__BackingField;

        [Token(Token = "0x401214A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        [CompilerGenerated]
        private EEquipmentBuildType LastEquipmentBuildType__BackingField;

        [Token(Token = "0x17003802")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x6015850")]
            [Address(RVA = "0xF0F470", Offset = "0xF0DE70", VA = "0x180F0F470", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015850 token=0x6015850 RVA=0xF0F470"); }
        }

        [Token(Token = "0x17003803")]
        public string LastSelectedBuildId
        {
            [Token(Token = "0x6015851")]
            [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06015851 nativeRVA=0x722900.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.LastSelectedBuildId__BackingField;
            }
            [Token(Token = "0x6015852")]
            [Address(RVA = "0x722910", Offset = "0x721310", VA = "0x180722910")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015852 token=0x6015852 RVA=0x722910"); }
        }

        [Token(Token = "0x17003804")]
        public EEquipmentBuildType LastEquipmentBuildType
        {
            [Token(Token = "0x6015853")]
            [Address(RVA = "0xBAC3F0", Offset = "0xBAADF0", VA = "0x180BAC3F0")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06015853 nativeRVA=0xBAC3F0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.LastEquipmentBuildType__BackingField;
            }
            [Token(Token = "0x6015854")]
            [Address(RVA = "0xBAC400", Offset = "0xBAAE00", VA = "0x180BAC400")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x06015854 nativeRVA=0xBAC400.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.LastEquipmentBuildType__BackingField = value;
            }
        }

        [Token(Token = "0x6015855")]
        [Address(RVA = "0x14FA200", Offset = "0x14F8C00", VA = "0x1814FA200")]
        public EquipmentBuildsScreenController(
            IEftSession session,
            BackEndInventoryController inventoryController,
            IHealthController healthController,
            InventoryEquipment equipmentToApply
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015855 token=0x6015855 RVA=0x14FA200");
        }

        [Token(Token = "0x6015856")]
        [Address(RVA = "0x14FA3A0", Offset = "0x14F8DA0", VA = "0x1814FA3A0", Slot = "32")]
        protected override void CloseAction(bool moveForward)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015856 token=0x6015856 RVA=0x14FA3A0");
        }

        [Token(Token = "0x6015857")]
        [Address(RVA = "0x14FA4F0", Offset = "0x14F8EF0", VA = "0x1814FA4F0", Slot = "34")]
        protected override Task<bool> CloseScreenInterruption(bool moveForward)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015857 token=0x6015857 RVA=0x14FA4F0");
        }
    }

    [Token(Token = "0x2003836")]
    private sealed class EquipmentBuildWrapper : BuildWrapper<EquipmentBuild>
    {
        [Token(Token = "0x6015858")]
        [Address(RVA = "0x14FA5E0", Offset = "0x14F8FE0", VA = "0x1814FA5E0")]
        public EquipmentBuildWrapper(EquipmentBuild equipmentBuild)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015858 token=0x6015858 RVA=0x14FA5E0");
        }
    }

    [Serializable]
    [Token(Token = "0x2003837")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x401214B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x401214C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<EquipmentBuild, MongoID> _003C_003E9__60_2;

        [Token(Token = "0x401214D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<EquipmentBuild, EquipmentBuildWrapper> _003C_003E9__60_1;

        [Token(Token = "0x401214E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Action _003C_003E9__62_0;

        [Token(Token = "0x401214F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Action _003C_003E9__62_1;

        [Token(Token = "0x4012150")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Action _003C_003E9__63_1;

        [Token(Token = "0x4012151")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public static Func<Item, string> _003C_003E9__65_0;

        [Token(Token = "0x4012152")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public static Func<Item, int> _003C_003E9__65_1;

        [Token(Token = "0x4012153")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public static Func<Item, string> _003C_003E9__74_0;

        [Token(Token = "0x4012154")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public static Func<Item, int> _003C_003E9__74_1;

        [Token(Token = "0x6015859")]
        [Address(RVA = "0x14FA630", Offset = "0x14F9030", VA = "0x1814FA630")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015859 token=0x6015859 RVA=0x14FA630");
        }

        [Token(Token = "0x601585A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601585A token=0x601585A RVA=0x6C2000");
        }

        [Token(Token = "0x601585B")]
        [Address(RVA = "0x905750", Offset = "0x904150", VA = "0x180905750")]
        internal MongoID _003CUpdateBuildList_003Eb__60_2(EquipmentBuild buildToOrder)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601585B token=0x601585B RVA=0x905750");
        }

        [Token(Token = "0x601585C")]
        [Address(RVA = "0x14FA6D0", Offset = "0x14F90D0", VA = "0x1814FA6D0")]
        internal EquipmentBuildWrapper _003CUpdateBuildList_003Eb__60_1(EquipmentBuild build)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601585C token=0x601585C RVA=0x14FA6D0");
        }

        [Token(Token = "0x601585D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CRemoveBuildHandler_003Eb__62_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601585D token=0x601585D RVA=0x6C2000");
        }

        [Token(Token = "0x601585E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CRemoveBuildHandler_003Eb__62_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601585E token=0x601585E RVA=0x6C2000");
        }

        [Token(Token = "0x601585F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CRenamePresetHandler_003Eb__63_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601585F token=0x601585F RVA=0x6C2000");
        }

        [Token(Token = "0x6015860")]
        [Address(RVA = "0x76A280", Offset = "0x768C80", VA = "0x18076A280")]
        internal string _003CUpdatePreview_003Eb__65_0(Item x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015860 token=0x6015860 RVA=0x76A280");
        }

        [Token(Token = "0x6015861")]
        [Address(RVA = "0x768970", Offset = "0x767370", VA = "0x180768970")]
        internal int _003CUpdatePreview_003Eb__65_1(Item x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015861 token=0x6015861 RVA=0x768970");
        }

        [Token(Token = "0x6015862")]
        [Address(RVA = "0x14FA750", Offset = "0x14F9150", VA = "0x1814FA750")]
        internal string _003CFindPresetParts_003Eb__74_0(Item dictKey)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015862 token=0x6015862 RVA=0x14FA750");
        }

        [Token(Token = "0x6015863")]
        [Address(RVA = "0x768970", Offset = "0x767370", VA = "0x180768970")]
        internal int _003CFindPresetParts_003Eb__74_1(Item dictValue)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015863 token=0x6015863 RVA=0x768970");
        }
    }

    [Token(Token = "0x2003838")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass57_0
    {
        [Token(Token = "0x4012155")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string lastSelectedBuildId;

        [Token(Token = "0x6015864")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass57_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015864 token=0x6015864 RVA=0x6C2000");
        }

        [Token(Token = "0x6015865")]
        [Address(RVA = "0x14FA770", Offset = "0x14F9170", VA = "0x1814FA770")]
        internal bool _003CShow_003Eb__0(EquipmentBuildWrapper build)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015865 token=0x6015865 RVA=0x14FA770");
        }
    }

    [Token(Token = "0x2003839")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass60_0
    {
        [Token(Token = "0x4012156")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public EquipmentBuildWrapper buildWrapper;

        [Token(Token = "0x4012157")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public EquipmentBuildsScreen _003C_003E4__this;

        [Token(Token = "0x6015866")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass60_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015866 token=0x6015866 RVA=0x6C2000");
        }

        [Token(Token = "0x6015867")]
        [Address(RVA = "0x14FA880", Offset = "0x14F9280", VA = "0x1814FA880")]
        internal void _003CUpdateBuildList_003Eg__SubscribeOnSelect_007C4(bool selected)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015867 token=0x6015867 RVA=0x14FA880");
        }

        [Token(Token = "0x6015868")]
        [Address(RVA = "0x14FA8C0", Offset = "0x14F92C0", VA = "0x1814FA8C0")]
        internal void _003CUpdateBuildList_003Eg__SubscribeOnRemove_007C5()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015868 token=0x6015868 RVA=0x14FA8C0");
        }

        [Token(Token = "0x6015869")]
        [Address(RVA = "0x14FA990", Offset = "0x14F9390", VA = "0x1814FA990")]
        internal void _003CUpdateBuildList_003Eg__SubscribeOnEdit_007C6()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015869 token=0x6015869 RVA=0x14FA990");
        }
    }

    [Token(Token = "0x200383A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass63_0
    {
        [Token(Token = "0x4012158")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public EquipmentBuild equipmentBuild;

        [Token(Token = "0x601586A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass63_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601586A token=0x601586A RVA=0x6C2000");
        }

        [Token(Token = "0x601586B")]
        [Address(RVA = "0x14FAA60", Offset = "0x14F9460", VA = "0x1814FAA60")]
        internal bool _003CRenamePresetHandler_003Eb__0(EquipmentBuildWrapper item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601586B token=0x601586B RVA=0x14FAA60");
        }
    }

    [Token(Token = "0x200383B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass65_0
    {
        [Token(Token = "0x4012159")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public EquipmentBuildsScreen _003C_003E4__this;

        [Token(Token = "0x401215A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Dictionary<string, int> notFoundDict;

        [Token(Token = "0x401215B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Func<Item, bool> _003C_003E9__3;

        [Token(Token = "0x401215C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Func<Item, bool> _003C_003E9__5;

        [Token(Token = "0x601586C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass65_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601586C token=0x601586C RVA=0x6C2000");
        }

        [Token(Token = "0x601586D")]
        [Address(RVA = "0x14FAB60", Offset = "0x14F9560", VA = "0x1814FAB60")]
        internal void _003CUpdatePreview_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601586D token=0x601586D RVA=0x14FAB60");
        }

        [Token(Token = "0x601586E")]
        [Address(RVA = "0x14FABA0", Offset = "0x14F95A0", VA = "0x1814FABA0")]
        internal bool _003CUpdatePreview_003Eb__3(Item itemInsideSlot)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601586E token=0x601586E RVA=0x14FABA0");
        }

        [Token(Token = "0x601586F")]
        [Address(RVA = "0x14FACF0", Offset = "0x14F96F0", VA = "0x1814FACF0")]
        internal bool _003CUpdatePreview_003Eb__5(Item itemInsideSlot)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601586F token=0x601586F RVA=0x14FACF0");
        }
    }

    [Token(Token = "0x200383C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass65_1
    {
        [Token(Token = "0x401215D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Item itemInsideSlot;

        [Token(Token = "0x6015870")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass65_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015870 token=0x6015870 RVA=0x6C2000");
        }

        [Token(Token = "0x6015871")]
        [Address(RVA = "0x14FAE40", Offset = "0x14F9840", VA = "0x1814FAE40")]
        internal bool _003CUpdatePreview_003Eb__4(string notFoundItemId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015871 token=0x6015871 RVA=0x14FAE40");
        }
    }

    [Token(Token = "0x200383D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass65_2
    {
        [Token(Token = "0x401215E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Item itemInsideSlot;

        [Token(Token = "0x6015872")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass65_2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015872 token=0x6015872 RVA=0x6C2000");
        }

        [Token(Token = "0x6015873")]
        [Address(RVA = "0x14FAE40", Offset = "0x14F9840", VA = "0x1814FAE40")]
        internal bool _003CUpdatePreview_003Eb__6(string notFoundItemId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015873 token=0x6015873 RVA=0x14FAE40");
        }
    }

    [Token(Token = "0x200383E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass70_0
    {
        [Token(Token = "0x401215F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public List<Item> outOfCollectionItems;

        [Token(Token = "0x4012160")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public EquipmentBuildsScreen _003C_003E4__this;

        [Token(Token = "0x6015874")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass70_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015874 token=0x6015874 RVA=0x6C2000");
        }

        [Token(Token = "0x6015875")]
        [Address(RVA = "0x14FAEA0", Offset = "0x14F98A0", VA = "0x1814FAEA0")]
        internal void _003CEquipBuild_003Eb__1(bool contained)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015875 token=0x6015875 RVA=0x14FAEA0");
        }
    }

    [Token(Token = "0x200383F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass70_1
    {
        [Token(Token = "0x4012161")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Item notFoundItem;

        [Token(Token = "0x6015876")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass70_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015876 token=0x6015876 RVA=0x6C2000");
        }

        [Token(Token = "0x6015877")]
        [Address(RVA = "0x14FAED0", Offset = "0x14F98D0", VA = "0x1814FAED0")]
        internal bool _003CEquipBuild_003Eb__2(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015877 token=0x6015877 RVA=0x14FAED0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003840")]
    [CompilerGenerated]
    private struct _003CRemoveBuildHandler_003Ed__62 : IAsyncStateMachine
    {
        [Token(Token = "0x4012162")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4012163")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4012164")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EquipmentBuildsScreen _003C_003E4__this;

        [Token(Token = "0x4012165")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public EquipmentBuild equipmentBuild;

        [Token(Token = "0x4012166")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private CancellationToken _003CcancellationToken_003E5__2;

        [Token(Token = "0x4012167")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x4012168")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<IResult> _003C_003Eu__2;

        [Token(Token = "0x6015878")]
        [Address(RVA = "0x14FB010", Offset = "0x14F9A10", VA = "0x1814FB010", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015878 token=0x6015878 RVA=0x14FB010");
        }

        [Token(Token = "0x6015879")]
        [Address(RVA = "0x14FB7F0", Offset = "0x14FA1F0", VA = "0x1814FB7F0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015879 token=0x6015879 RVA=0x14FB7F0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003841")]
    [CompilerGenerated]
    private struct _003CRenamePresetHandler_003Ed__63 : IAsyncStateMachine
    {
        [Token(Token = "0x4012169")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401216A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x401216B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EquipmentBuild equipmentBuild;

        [Token(Token = "0x401216C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public EquipmentBuildsScreen _003C_003E4__this;

        [Token(Token = "0x401216D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private _003C_003Ec__DisplayClass63_0 _003C_003E8__1;

        [Token(Token = "0x401216E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private CancellationToken _003CcancellationToken_003E5__2;

        [Token(Token = "0x401216F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private EditBuildNameWindowContext _003CrenameContext_003E5__3;

        [Token(Token = "0x4012170")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private Task<string> _003CacceptResult_003E5__4;

        [Token(Token = "0x4012171")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private string _003CnewBuildName_003E5__5;

        [Token(Token = "0x4012172")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private EquipmentBuild _003CfoundBuild_003E5__6;

        [Token(Token = "0x4012173")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private TaskAwaiter<string> _003C_003Eu__1;

        [Token(Token = "0x4012174")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private TaskAwaiter<bool> _003C_003Eu__2;

        [Token(Token = "0x4012175")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        private TaskAwaiter<IResult> _003C_003Eu__3;

        [Token(Token = "0x601587A")]
        [Address(RVA = "0x14FB850", Offset = "0x14FA250", VA = "0x1814FB850", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601587A token=0x601587A RVA=0x14FB850");
        }

        [Token(Token = "0x601587B")]
        [Address(RVA = "0x14FC990", Offset = "0x14FB390", VA = "0x1814FC990", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601587B token=0x601587B RVA=0x14FC990");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003842")]
    [CompilerGenerated]
    private struct _003CSendOperationsToBackend_003Ed__75 : IAsyncStateMachine
    {
        [Token(Token = "0x4012176")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4012177")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4012178")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EquipmentBuildsScreen _003C_003E4__this;

        [Token(Token = "0x4012179")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public IEnumerable<IOperationResult> results;

        [Token(Token = "0x401217A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private IEnumerator<IOperationResult> _003C_003E7__wrap1;

        [Token(Token = "0x401217B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x401217C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x601587C")]
        [Address(RVA = "0x14FC9F0", Offset = "0x14FB3F0", VA = "0x1814FC9F0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601587C token=0x601587C RVA=0x14FC9F0");
        }

        [Token(Token = "0x601587D")]
        [Address(RVA = "0x14FD170", Offset = "0x14FBB70", VA = "0x1814FD170", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601587D token=0x601587D RVA=0x14FD170");
        }
    }

    [Token(Token = "0x401210F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private readonly EquipmentSlot[] _equipmentTabSlots;

    [Token(Token = "0x4012110")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private readonly EquipmentSlot[] _containerTabSlots;

    [Token(Token = "0x4012111")]
    public const string EQUIPMENT_BUILD_REPLACE_WARNING = "EquipmentBuild/ReplaceMessage";

    [Token(Token = "0x4012112")]
    public const string EQUIPMENT_BUILD_NAME_WINDOW_CAPTION = "EquipmentBuild/SetNameWindowCaption";

    [Token(Token = "0x4012113")]
    public const string EQUIPMENT_BUILD_NAME_WINDOW_PLACEHOLDER = "EquipmentBuild/SetNameWindowPlaceholder";

    [Token(Token = "0x4012114")]
    public const string EQUIPMENT_BUILD_SAVED_NOTIFICATION = "EquipmentBuilds/PresetSaved";

    [Token(Token = "0x4012115")]
    private const string EQUIPMENT_BUILD_DELETE_WARNING = "EquipmentBuild/RemoveMessage";

    [Token(Token = "0x4012116")]
    private const string EQUIPMENT_BUILD_RENAMED_NOTIFICATION = "EquipmentBuilds/PresetRenamed";

    [Token(Token = "0x4012117")]
    private const string EQUIPMENT_BUILD_REMOVED_NOTIFICATION = "EquipmentBuilds/PresetRemoved";

    [Token(Token = "0x4012118")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private DefaultUIButton _backButton;

    [Token(Token = "0x4012119")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private Button _alternativeBackButton;

    [Token(Token = "0x401211A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private TMP_InputField _searchInputField;

    [Token(Token = "0x401211B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private DefaultUIButton _equipButton;

    [Token(Token = "0x401211C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private DefaultUIButton _exchangeButton;

    [Token(Token = "0x401211D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private TextMeshProUGUI _buildName;

    [Token(Token = "0x401211E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private HealthParameterPanel _weight;

    [Token(Token = "0x401211F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private RectTransform _buildsListContainer;

    [Token(Token = "0x4012120")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private EquipmentBuildListView _buildListViewTemplate;

    [Token(Token = "0x4012121")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private EquipmentBuildGear _equipmentPanel;

    [Token(Token = "0x4012122")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    [SerializeField]
    private ContainersPanel _containersPanel;

    [Token(Token = "0x4012123")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    [SerializeField]
    private PlayerModelView _playerModelView;

    [Token(Token = "0x4012124")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    [SerializeField]
    private XCoordRotation _rotator;

    [Token(Token = "0x4012125")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    [SerializeField]
    private DragTrigger _dragTrigger;

    [Token(Token = "0x4012126")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    [SerializeField]
    private Image _equipBuildIcon;

    [Token(Token = "0x4012127")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    [SerializeField]
    private Sprite _canEquip;

    [Token(Token = "0x4012128")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    [SerializeField]
    private Sprite _cantEquip;

    [Token(Token = "0x4012129")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    [Header("Build tabs")]
    [SerializeField]
    private Tab _standardBuildsTab;

    [Token(Token = "0x401212A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    [SerializeField]
    private Tab _customBuildsTab;

    [Token(Token = "0x401212B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    [Header("Equipment tabs")]
    [SerializeField]
    private TabWithValidationColors _slotsTab;

    [Token(Token = "0x401212C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    [SerializeField]
    private TabWithValidationColors _containersTab;

    [Token(Token = "0x401212D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    private IEftSession _session;

    [Token(Token = "0x401212E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    private EquipmentBuildsStorage _buildStorage;

    [Token(Token = "0x401212F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    private BackEndInventoryController _realInventoryController;

    [Token(Token = "0x4012130")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    private InventoryController _fakeInventoryController;

    [Token(Token = "0x4012131")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x178")]
    private EquipmentBuild _currentBuild;

    [Token(Token = "0x4012132")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x180")]
    private ItemUiContext _itemUiContext;

    [Token(Token = "0x4012133")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x188")]
    private List<EquipmentBuildWrapper> _buildList;

    [Token(Token = "0x4012134")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x190")]
    private readonly CompositeDisposable _buildListDisposable;

    [Token(Token = "0x4012135")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x198")]
    private string _filter;

    [Token(Token = "0x4012136")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A0")]
    private TabGroup _equipmentTabs;

    [Token(Token = "0x4012137")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A8")]
    private EquipmentBuildItemContext<InventoryEquipment> _equipmentContext;

    [Token(Token = "0x4012138")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B0")]
    private Profile _profile;

    [Token(Token = "0x4012139")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B8")]
    private SkillManager _skills;

    [Token(Token = "0x401213A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C0")]
    private float _lowOverweight;

    [Token(Token = "0x401213B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C4")]
    private float _highOverweight;

    [Token(Token = "0x401213C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C8")]
    private bool _isElite;

    [Token(Token = "0x401213D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D0")]
    private AsyncViewList<EquipmentBuildWrapper, EquipmentBuildListView> _views;

    [Token(Token = "0x401213E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D8")]
    private TabGroup _buildTypesTabGroup;

    [Token(Token = "0x401213F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E0")]
    private EEquipmentBuildType _currentBuildTabType;

    [Token(Token = "0x4012140")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E8")]
    private Dictionary<EEquipmentBuildType, Tab> _buildTypesTabDictionary;

    [Token(Token = "0x4012141")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1F0")]
    private bool _isApplying;

    [Token(Token = "0x4012142")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1F8")]
    private InventoryEquipment _applyToEquipment;

    [Token(Token = "0x601582C")]
    [Address(RVA = "0x14F3DA0", Offset = "0x14F27A0", VA = "0x1814F3DA0")]
    [UsedImplicitly]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601582C token=0x601582C RVA=0x14F3DA0");
    }

    [Token(Token = "0x601582D")]
    [Address(RVA = "0x14F4620", Offset = "0x14F3020", VA = "0x1814F4620", Slot = "25")]
    public override void Show(EquipmentBuildsScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601582D token=0x601582D RVA=0x14F4620");
    }

    [Token(Token = "0x601582E")]
    [Address(RVA = "0x14F4660", Offset = "0x14F3060", VA = "0x1814F4660")]
    private void Show(
        IEftSession session,
        BackEndInventoryController inventoryController,
        IHealthController healthController,
        InventoryEquipment equipmentToApply
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601582E token=0x601582E RVA=0x14F4660");
    }

    [Token(Token = "0x601582F")]
    [Address(RVA = "0x14F50F0", Offset = "0x14F3AF0", VA = "0x1814F50F0")]
    private void CheckFilter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601582F token=0x601582F RVA=0x14F50F0");
    }

    [Token(Token = "0x6015830")]
    [Address(RVA = "0x14F51D0", Offset = "0x14F3BD0", VA = "0x1814F51D0")]
    private void UpdateBuildListActiveTab(EEquipmentBuildType buildType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015830 token=0x6015830 RVA=0x14F51D0");
    }

    [Token(Token = "0x6015831")]
    [Address(RVA = "0x14F51E0", Offset = "0x14F3BE0", VA = "0x1814F51E0")]
    private void UpdateBuildList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015831 token=0x6015831 RVA=0x14F51E0");
    }

    [Token(Token = "0x6015832")]
    [Address(RVA = "0x14F6130", Offset = "0x14F4B30", VA = "0x1814F6130")]
    private void SelectBuildHandler(EquipmentBuild selectedBuild)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015832 token=0x6015832 RVA=0x14F6130");
    }

    [Token(Token = "0x6015833")]
    [Address(RVA = "0x14F6320", Offset = "0x14F4D20", VA = "0x1814F6320")]
    [AsyncStateMachine(typeof(_003CRemoveBuildHandler_003Ed__62))]
    private Task RemoveBuildHandler(EquipmentBuild equipmentBuild)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015833 token=0x6015833 RVA=0x14F6320");
    }

    [Token(Token = "0x6015834")]
    [Address(RVA = "0x14F6530", Offset = "0x14F4F30", VA = "0x1814F6530")]
    [AsyncStateMachine(typeof(_003CRenamePresetHandler_003Ed__63))]
    private Task RenamePresetHandler(EquipmentBuild equipmentBuild)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015834 token=0x6015834 RVA=0x14F6530");
    }

    [Token(Token = "0x6015835")]
    [Address(RVA = "0x14F6750", Offset = "0x14F5150", VA = "0x1814F6750")]
    private void SetCurrentBuild(EquipmentBuild equipmentBuild)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015835 token=0x6015835 RVA=0x14F6750");
    }

    [Token(Token = "0x6015836")]
    [Address(RVA = "0x14F6AA0", Offset = "0x14F54A0", VA = "0x1814F6AA0")]
    private void UpdatePreview(IEnumerable<Item> notFoundItems)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015836 token=0x6015836 RVA=0x14F6AA0");
    }

    [Token(Token = "0x6015837")]
    [Address(RVA = "0x14F7690", Offset = "0x14F6090", VA = "0x1814F7690")]
    private void ShowPreview(PlayerVisualRepresentation visualRepresentation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015837 token=0x6015837 RVA=0x14F7690");
    }

    [Token(Token = "0x6015838")]
    [Address(RVA = "0x14F77F0", Offset = "0x14F61F0", VA = "0x1814F77F0")]
    private PlayerVisualRepresentation GetVisualEquipmentState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015838 token=0x6015838 RVA=0x14F77F0");
    }

    [Token(Token = "0x6015839")]
    [Address(RVA = "0x14F79F0", Offset = "0x14F63F0", VA = "0x1814F79F0")]
    private bool TryApplyBuild(out List<Item> notFoundItems, out Error error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015839 token=0x6015839 RVA=0x14F79F0");
    }

    [Token(Token = "0x601583A")]
    [Address(RVA = "0x14F7DC0", Offset = "0x14F67C0", VA = "0x1814F7DC0")]
    private void GetItemsToWorkWith(
        Inventory inventory,
        EquipmentBuild build,
        out CompoundItem applyFrom,
        out InventoryEquipment presetItem
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601583A token=0x601583A RVA=0x14F7DC0");
    }

    [Token(Token = "0x601583B")]
    [Address(RVA = "0x14F7FC0", Offset = "0x14F69C0", VA = "0x1814F7FC0")]
    private void EquipBuild()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601583B token=0x601583B RVA=0x14F7FC0");
    }

    [Token(Token = "0x601583C")]
    [Address(RVA = "0x14F8550", Offset = "0x14F6F50", VA = "0x1814F8550")]
    private void ApplyBuild(EquipmentBuild build)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601583C token=0x601583C RVA=0x14F8550");
    }

    [Token(Token = "0x601583D")]
    [Address(RVA = "0x14F8860", Offset = "0x14F7260", VA = "0x1814F8860")]
    private void SwapEquipment()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601583D token=0x601583D RVA=0x14F8860");
    }

    [Token(Token = "0x601583E")]
    [Address(RVA = "0x14F8AC0", Offset = "0x14F74C0", VA = "0x1814F8AC0")]
    private IEnumerable<string> GetTransferIgnoreSlotsLists(EEquipmentBuildType buildType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601583E token=0x601583E RVA=0x14F8AC0");
    }

    [Token(Token = "0x601583F")]
    [Address(RVA = "0x14F8D30", Offset = "0x14F7730", VA = "0x1814F8D30")]
    private void FindPresetParts(IReadOnlyCollection<Item> itemsToBuy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601583F token=0x601583F RVA=0x14F8D30");
    }

    [Token(Token = "0x6015840")]
    [Address(RVA = "0x14F9270", Offset = "0x14F7C70", VA = "0x1814F9270")]
    [AsyncStateMachine(typeof(_003CSendOperationsToBackend_003Ed__75))]
    private Task SendOperationsToBackend(IEnumerable<IOperationResult> results)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015840 token=0x6015840 RVA=0x14F9270");
    }

    [Token(Token = "0x6015841")]
    [Address(RVA = "0x14F9480", Offset = "0x14F7E80", VA = "0x1814F9480")]
    private void DragHandler(PointerEventData pointerData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015841 token=0x6015841 RVA=0x14F9480");
    }

    [Token(Token = "0x6015842")]
    [Address(RVA = "0x14F94C0", Offset = "0x14F7EC0", VA = "0x1814F94C0", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015842 token=0x6015842 RVA=0x14F94C0");
    }

    [Token(Token = "0x6015843")]
    [Address(RVA = "0x14F9590", Offset = "0x14F7F90", VA = "0x1814F9590", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015843 token=0x6015843 RVA=0x14F9590");
    }

    [Token(Token = "0x6015844")]
    [Address(RVA = "0x14F9680", Offset = "0x14F8080", VA = "0x1814F9680")]
    public EquipmentBuildsScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015844 token=0x6015844 RVA=0x14F9680");
    }

    [Token(Token = "0x6015845")]
    [Address(RVA = "0x14F9970", Offset = "0x14F8370", VA = "0x1814F9970")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__55_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015845 token=0x6015845 RVA=0x14F9970");
    }

    [Token(Token = "0x6015846")]
    [Address(RVA = "0x14F99C0", Offset = "0x14F83C0", VA = "0x1814F99C0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__55_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015846 token=0x6015846 RVA=0x14F99C0");
    }

    [Token(Token = "0x6015847")]
    [Address(RVA = "0x14F9A10", Offset = "0x14F8410", VA = "0x1814F9A10")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__55_2(string arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015847 token=0x6015847 RVA=0x14F9A10");
    }

    [Token(Token = "0x6015848")]
    [Address(RVA = "0x14F9B40", Offset = "0x14F8540", VA = "0x1814F9B40")]
    [CompilerGenerated]
    private bool _003CCheckFilter_003Eb__58_0(EquipmentBuildWrapper item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015848 token=0x6015848 RVA=0x14F9B40");
    }

    [Token(Token = "0x6015849")]
    [Address(RVA = "0x14F9D40", Offset = "0x14F8740", VA = "0x1814F9D40")]
    [CompilerGenerated]
    private bool _003CUpdateBuildList_003Eb__60_0(EquipmentBuild build)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015849 token=0x6015849 RVA=0x14F9D40");
    }

    [Token(Token = "0x601584A")]
    [Address(RVA = "0x14F9D60", Offset = "0x14F8760", VA = "0x1814F9D60")]
    [CompilerGenerated]
    private void _003CUpdateBuildList_003Eb__60_3(EquipmentBuildWrapper equipmentBuildWrapper, EquipmentBuildListView view)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601584A token=0x601584A RVA=0x14F9D60");
    }

    [Token(Token = "0x601584B")]
    [Address(RVA = "0x14F9F30", Offset = "0x14F8930", VA = "0x1814F9F30")]
    [CompilerGenerated]
    private void _003CShowPreview_003Eb__66_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601584B token=0x601584B RVA=0x14F9F30");
    }

    [Token(Token = "0x601584C")]
    [Address(RVA = "0x14FA120", Offset = "0x14F8B20", VA = "0x1814FA120")]
    [CompilerGenerated]
    private void _003CShowPreview_003Eb__66_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601584C token=0x601584C RVA=0x14FA120");
    }

    [Token(Token = "0x601584D")]
    [Address(RVA = "0x14FA1C0", Offset = "0x14F8BC0", VA = "0x1814FA1C0")]
    [CompilerGenerated]
    private void _003CEquipBuild_003Eb__70_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601584D token=0x601584D RVA=0x14FA1C0");
    }
}
