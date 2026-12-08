// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.HandBook;
using EFT.InventoryLogic;
using EFT.Repairing;
using EFT.UI.WeaponModding;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003902")]
public sealed class RepairWindow : Window<WindowContext>
{
    [Serializable]
    [Token(Token = "0x2003903")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4012564")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4012565")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<string, string> _003C_003E9__25_0;

        [Token(Token = "0x6015D05")]
        [Address(RVA = "0x155F2A0", Offset = "0x155DCA0", VA = "0x18155F2A0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D05 token=0x6015D05 RVA=0x155F2A0");
        }

        [Token(Token = "0x6015D06")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D06 token=0x6015D06 RVA=0x6C2000");
        }

        [Token(Token = "0x6015D07")]
        [Address(RVA = "0x1455930", Offset = "0x1454330", VA = "0x181455930")]
        internal string _003CUpdateInfoWindowParameters_003Eb__25_0(string x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D07 token=0x6015D07 RVA=0x1455930");
        }
    }

    [Token(Token = "0x2003904")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass22_0
    {
        [Token(Token = "0x4012566")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public RepairWindow _003C_003E4__this;

        [Token(Token = "0x4012567")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public IItemOwner itemOwner;

        [Token(Token = "0x4012568")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ItemContext itemContext;

        [Token(Token = "0x6015D08")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass22_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D08 token=0x6015D08 RVA=0x6C2000");
        }

        [Token(Token = "0x6015D09")]
        [Address(RVA = "0x155F340", Offset = "0x155DD40", VA = "0x18155F340")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D09 token=0x6015D09 RVA=0x155F340");
        }

        [Token(Token = "0x6015D0A")]
        [Address(RVA = "0x155F370", Offset = "0x155DD70", VA = "0x18155F370")]
        internal void _003CShow_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D0A token=0x6015D0A RVA=0x155F370");
        }

        [Token(Token = "0x6015D0B")]
        [Address(RVA = "0x155F3A0", Offset = "0x155DDA0", VA = "0x18155F3A0")]
        internal void _003CShow_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D0B token=0x6015D0B RVA=0x155F3A0");
        }
    }

    [Token(Token = "0x2003905")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass22_1
    {
        [Token(Token = "0x4012569")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Mastering mastered;

        [Token(Token = "0x401256A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public _003C_003Ec__DisplayClass22_0 CS_0024_003C_003E8__locals1;

        [Token(Token = "0x6015D0C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass22_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D0C token=0x6015D0C RVA=0x6C2000");
        }

        [Token(Token = "0x6015D0D")]
        [Address(RVA = "0x155F4B0", Offset = "0x155DEB0", VA = "0x18155F4B0")]
        internal float _003CShow_003Eb__3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D0D token=0x6015D0D RVA=0x155F4B0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003906")]
    [CompilerGenerated]
    private struct _003CRepairItem_003Ed__26 : IAsyncStateMachine
    {
        [Token(Token = "0x401256B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401256C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x401256D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public RepairWindow _003C_003E4__this;

        [Token(Token = "0x401256E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x6015D0E")]
        [Address(RVA = "0x155F5E0", Offset = "0x155DFE0", VA = "0x18155F5E0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D0E token=0x6015D0E RVA=0x155F5E0");
        }

        [Token(Token = "0x6015D0F")]
        [Address(RVA = "0x155FC00", Offset = "0x155E600", VA = "0x18155FC00", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D0F token=0x6015D0F RVA=0x155FC00");
        }
    }

    [Token(Token = "0x4012551")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private TextMeshProUGUI _masteringLabel;

    [Token(Token = "0x4012552")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private RepairerParametersPanel _repairerParameters;

    [Token(Token = "0x4012553")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private RepairWarningStatusPanel _repairWarningStatusPanel;

    [Token(Token = "0x4012554")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private ItemInfoWindowLabels _itemLabels;

    [Token(Token = "0x4012555")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private CameraImage _cameraImage;

    [Token(Token = "0x4012556")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private DefaultUIButton _repairButton;

    [Token(Token = "0x4012557")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private GameObject _repairProcess;

    [Token(Token = "0x4012558")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private GameObject _loader;

    [Token(Token = "0x4012559")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    private WeaponPreview _weaponPreview;

    [Token(Token = "0x401255A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    private Item _item;

    [Token(Token = "0x401255B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    private IRepairStrategy _repairStrategy;

    [Token(Token = "0x401255C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    private ItemContext _itemContext;

    [Token(Token = "0x401255D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    private ItemController _itemController;

    [Token(Token = "0x401255E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    private HandbookNode _handbookNode;

    [Token(Token = "0x401255F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    private WeaponPreviewPool _weaponPreviewPool;

    [Token(Token = "0x4012560")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    private MessageWindow _messageWindow;

    [Token(Token = "0x4012561")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    private bool _unableToRepair;

    [Token(Token = "0x4012562")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    private RepairController _repairController;

    [Token(Token = "0x4012563")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    private RepairKit _draggedRepairKit;

    [Token(Token = "0x17003898")]
    private bool Examined
    {
        [Token(Token = "0x6015CFA")]
        [Address(RVA = "0x155D2C0", Offset = "0x155BCC0", VA = "0x18155D2C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CFA token=0x6015CFA RVA=0x155D2C0"); }
    }

    [Token(Token = "0x6015CFB")]
    [Address(RVA = "0x155D300", Offset = "0x155BD00", VA = "0x18155D300", Slot = "36")]
    protected override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CFB token=0x6015CFB RVA=0x155D300");
    }

    [Token(Token = "0x6015CFC")]
    [Address(RVA = "0x155D3D0", Offset = "0x155BDD0", VA = "0x18155D3D0")]
    public WindowContext Show(
        RepairController repairController,
        ItemContext itemContext,
        Inventory inventory,
        MessageWindow messageWindow,
        ItemController itemController,
        SkillManager skills,
        WeaponPreviewPool weaponPreviewPool
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CFC token=0x6015CFC RVA=0x155D3D0");
    }

    [Token(Token = "0x6015CFD")]
    [Address(RVA = "0x155E4D0", Offset = "0x155CED0", VA = "0x18155E4D0")]
    private IRepairStrategy CreateRepairStrategy(Item item, RepairController repairController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CFD token=0x6015CFD RVA=0x155E4D0");
    }

    [Token(Token = "0x6015CFE")]
    [Address(RVA = "0x155E5B0", Offset = "0x155CFB0", VA = "0x18155E5B0")]
    private void RepairStatusHandler(ERepairStatusWarning? status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CFE token=0x6015CFE RVA=0x155E5B0");
    }

    [Token(Token = "0x6015CFF")]
    [Address(RVA = "0x155E6C0", Offset = "0x155D0C0", VA = "0x18155E6C0")]
    private void UpdateInfoWindowParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CFF token=0x6015CFF RVA=0x155E6C0");
    }

    [Token(Token = "0x6015D00")]
    [Address(RVA = "0x155EB50", Offset = "0x155D550", VA = "0x18155EB50")]
    [AsyncStateMachine(typeof(_003CRepairItem_003Ed__26))]
    private Task RepairItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D00 token=0x6015D00 RVA=0x155EB50");
    }

    [Token(Token = "0x6015D01")]
    [Address(RVA = "0x155ED00", Offset = "0x155D700", VA = "0x18155ED00")]
    public void ItemRemovedHandler(RemoveItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D01 token=0x6015D01 RVA=0x155ED00");
    }

    [Token(Token = "0x6015D02")]
    [Address(RVA = "0x155ED40", Offset = "0x155D740", VA = "0x18155ED40", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D02 token=0x6015D02 RVA=0x155ED40");
    }

    [Token(Token = "0x6015D03")]
    [Address(RVA = "0x155F020", Offset = "0x155DA20", VA = "0x18155F020")]
    public RepairWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D03 token=0x6015D03 RVA=0x155F020");
    }

    [Token(Token = "0x6015D04")]
    [Address(RVA = "0x155F060", Offset = "0x155DA60", VA = "0x18155F060")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__21_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D04 token=0x6015D04 RVA=0x155F060");
    }
}
