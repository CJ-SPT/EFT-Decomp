// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UI;
using Il2CppDummyDll;

namespace EFT.Hideout;

[Serializable]
[Token(Token = "0x20025BC")]
public class RestSpaceBehaviour : BaseItemSlotsAreaBehaviour, IEnergyDependentBehaviour
{
    [Serializable]
    [Token(Token = "0x20025BD")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400D409")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400D40A")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Item, bool> _003C_003E9__13_0;

        [Token(Token = "0x600ED79")]
        [Address(RVA = "0xD57600", Offset = "0xD56000", VA = "0x180D57600")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED79 token=0x600ED79 RVA=0xD57600");
        }

        [Token(Token = "0x600ED7A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED7A token=0x600ED7A RVA=0x6C2000");
        }

        [Token(Token = "0x600ED7B")]
        [Address(RVA = "0x76A2A0", Offset = "0x768CA0", VA = "0x18076A2A0")]
        internal bool _003Cget_HasGameDiscInserted_003Eb__13_0(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED7B token=0x600ED7B RVA=0x76A2A0");
        }
    }

    [Token(Token = "0x400D402")]
    [FieldOffset(Offset = "0x78")]
    private ItemSelectionCell _selectionCell;

    [Token(Token = "0x400D403")]
    [FieldOffset(Offset = "0x80")]
    private bool _isEnergyOn;

    [Token(Token = "0x400D404")]
    [FieldOffset(Offset = "0x88")]
    private EventDialogScreen.EventDialogScreenController _dialogScreen;

    [Token(Token = "0x400D405")]
    [FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private Action<Item> m_OnGameDiscInserted;

    [Token(Token = "0x400D406")]
    [FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private Action<Item> m_OnGameDiscRemoved;

    [Token(Token = "0x400D407")]
    [FieldOffset(Offset = "0xA0")]
    [CompilerGenerated]
    private Action<bool> m_OnEnergyStatusChanged;

    [Token(Token = "0x400D408")]
    [FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private GameDisk CurrentGameDisc__BackingField;

    [Token(Token = "0x1700225B")]
    public bool HasGameDiscInserted
    {
        [Token(Token = "0x600ED67")]
        [Address(RVA = "0xD56330", Offset = "0xD54D30", VA = "0x180D56330")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED67 token=0x600ED67 RVA=0xD56330"); }
    }

    [Token(Token = "0x1700225C")]
    public bool CanPlayGame
    {
        [Token(Token = "0x600ED68")]
        [Address(RVA = "0xD564A0", Offset = "0xD54EA0", VA = "0x180D564A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED68 token=0x600ED68 RVA=0xD564A0"); }
    }

    [Token(Token = "0x1700225D")]
    public GameDisk CurrentGameDisc
    {
        [Token(Token = "0x600ED69")]
        [Address(RVA = "0x702D20", Offset = "0x701720", VA = "0x180702D20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600ED69 nativeRVA=0x702D20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentGameDisc__BackingField;
        }
        [Token(Token = "0x600ED6A")]
        [Address(RVA = "0x722B60", Offset = "0x721560", VA = "0x180722B60")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED6A token=0x600ED6A RVA=0x722B60"); }
    }

    [Token(Token = "0x140002CE")]
    public event Action<Item> OnGameDiscInserted
    {
        [Token(Token = "0x600ED61")]
        [Address(RVA = "0xD55C70", Offset = "0xD54670", VA = "0x180D55C70")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED61 token=0x600ED61 RVA=0xD55C70"); }
        [Token(Token = "0x600ED62")]
        [Address(RVA = "0xD55D90", Offset = "0xD54790", VA = "0x180D55D90")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED62 token=0x600ED62 RVA=0xD55D90"); }
    }

    [Token(Token = "0x140002CF")]
    public event Action<Item> OnGameDiscRemoved
    {
        [Token(Token = "0x600ED63")]
        [Address(RVA = "0xD55EB0", Offset = "0xD548B0", VA = "0x180D55EB0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED63 token=0x600ED63 RVA=0xD55EB0"); }
        [Token(Token = "0x600ED64")]
        [Address(RVA = "0xD55FD0", Offset = "0xD549D0", VA = "0x180D55FD0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED64 token=0x600ED64 RVA=0xD55FD0"); }
    }

    [Token(Token = "0x140002D0")]
    public event Action<bool> OnEnergyStatusChanged
    {
        [Token(Token = "0x600ED65")]
        [Address(RVA = "0xD560F0", Offset = "0xD54AF0", VA = "0x180D560F0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED65 token=0x600ED65 RVA=0xD560F0"); }
        [Token(Token = "0x600ED66")]
        [Address(RVA = "0xD56210", Offset = "0xD54C10", VA = "0x180D56210")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED66 token=0x600ED66 RVA=0xD56210"); }
    }

    [Token(Token = "0x600ED6B")]
    [Address(RVA = "0xD564D0", Offset = "0xD54ED0", VA = "0x180D564D0", Slot = "10")]
    public override void Init(AreaData area, AreaInfo profileInfo, InventoryController inventoryController, IEftSession session)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED6B token=0x600ED6B RVA=0xD564D0");
    }

    [Token(Token = "0x600ED6C")]
    [Address(RVA = "0xD565A0", Offset = "0xD54FA0", VA = "0x180D565A0", Slot = "24")]
    protected override void OnInitializeItemInserted(Item item, int slotIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED6C token=0x600ED6C RVA=0xD565A0");
    }

    [Token(Token = "0x600ED6D")]
    [Address(RVA = "0xD567C0", Offset = "0xD551C0", VA = "0x180D567C0")]
    private void OnItemInSlotChangedHandler(Item item, int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED6D token=0x600ED6D RVA=0xD567C0");
    }

    [Token(Token = "0x600ED6E")]
    [Address(RVA = "0xD56B50", Offset = "0xD55550", VA = "0x180D56B50")]
    private void HandleGameDiscInserted(Item gameDisc)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED6E token=0x600ED6E RVA=0xD56B50");
    }

    [Token(Token = "0x600ED6F")]
    [Address(RVA = "0xD56D60", Offset = "0xD55760", VA = "0x180D56D60")]
    private void HandleGameDiscRemoved()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED6F token=0x600ED6F RVA=0xD56D60");
    }

    [Token(Token = "0x600ED70")]
    [Address(RVA = "0xD56E20", Offset = "0xD55820", VA = "0x180D56E20", Slot = "26")]
    public override bool CanAcceptItem(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED70 token=0x600ED70 RVA=0xD56E20");
    }

    [Token(Token = "0x600ED71")]
    [Address(RVA = "0xD56FA0", Offset = "0xD559A0", VA = "0x180D56FA0")]
    public bool CanAcceptGameDisc(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED71 token=0x600ED71 RVA=0xD56FA0");
    }

    [Token(Token = "0x600ED72")]
    [Address(RVA = "0xD56FC0", Offset = "0xD559C0", VA = "0x180D56FC0")]
    private void FocusGameZoneCamera(bool focus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED72 token=0x600ED72 RVA=0xD56FC0");
    }

    [Token(Token = "0x600ED73")]
    [Address(RVA = "0xD570E0", Offset = "0xD55AE0", VA = "0x180D570E0")]
    public void StartGame()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED73 token=0x600ED73 RVA=0xD570E0");
    }

    [Token(Token = "0x600ED74")]
    [Address(RVA = "0xD57280", Offset = "0xD55C80", VA = "0x180D57280", Slot = "27")]
    public void EnergyGenerationChanged(bool isOn)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED74 token=0x600ED74 RVA=0xD57280");
    }

    [Token(Token = "0x600ED75")]
    [Address(RVA = "0xD57310", Offset = "0xD55D10", VA = "0x180D57310")]
    private void ShowGameScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED75 token=0x600ED75 RVA=0xD57310");
    }

    [Token(Token = "0x600ED76")]
    [Address(RVA = "0xD57510", Offset = "0xD55F10", VA = "0x180D57510", Slot = "11")]
    public override void ReleaseSubscriptions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED76 token=0x600ED76 RVA=0xD57510");
    }

    [Token(Token = "0x600ED77")]
    [Address(RVA = "0x722910", Offset = "0x721310", VA = "0x180722910")]
    public void SetSelectionCell(ItemSelectionCell cell)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED77 token=0x600ED77 RVA=0x722910");
    }

    [Token(Token = "0x600ED78")]
    [Address(RVA = "0xC65EC0", Offset = "0xC648C0", VA = "0x180C65EC0")]
    public RestSpaceBehaviour()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED78 token=0x600ED78 RVA=0xC65EC0");
    }
}
