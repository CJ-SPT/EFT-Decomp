// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT.Builds;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;

namespace EFT.UI.Builds;

[Token(Token = "0x20040B9")]
[UsedImplicitly]
public sealed class MagPresetEditor : UIElement
{
    [Token(Token = "0x20040BA")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x40150F1")]
        [FieldOffset(Offset = "0x0")]
        public static Func<string, string> _003C0_003E__GetCaliberName;
    }

    [Serializable]
    [Token(Token = "0x20040BB")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40150F2")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40150F3")]
        [FieldOffset(Offset = "0x8")]
        public static Func<MagPreset.MagPresetItem, bool> _003C_003E9__39_0;

        [Token(Token = "0x6018B3B")]
        [Address(RVA = "0x1989BF0", Offset = "0x19885F0", VA = "0x181989BF0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B3B token=0x6018B3B RVA=0x1989BF0");
        }

        [Token(Token = "0x6018B3C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B3C token=0x6018B3C RVA=0x6C2000");
        }

        [Token(Token = "0x6018B3D")]
        [Address(RVA = "0xAB4B60", Offset = "0xAB3560", VA = "0x180AB4B60")]
        internal bool _003CValidateLoop_003Eb__39_0(MagPreset.MagPresetItem item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B3D token=0x6018B3D RVA=0xAB4B60");
        }
    }

    [Token(Token = "0x20040BC")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass26_0
    {
        [Token(Token = "0x40150F4")]
        [FieldOffset(Offset = "0x10")]
        public AmmoPresetView ammoView;

        [Token(Token = "0x40150F5")]
        [FieldOffset(Offset = "0x18")]
        public MagPresetEditor _003C_003E4__this;

        [Token(Token = "0x6018B3E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass26_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B3E token=0x6018B3E RVA=0x6C2000");
        }

        [Token(Token = "0x6018B3F")]
        [Address(RVA = "0x1989C90", Offset = "0x1988690", VA = "0x181989C90")]
        internal void _003CShow_003Eb__0(MagPreset.MagPresetItem presetItem)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B3F token=0x6018B3F RVA=0x1989C90");
        }

        [Token(Token = "0x6018B40")]
        [Address(RVA = "0x1989DD0", Offset = "0x19887D0", VA = "0x181989DD0")]
        internal void _003CShow_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B40 token=0x6018B40 RVA=0x1989DD0");
        }

        [Token(Token = "0x6018B41")]
        [Address(RVA = "0x1989EB0", Offset = "0x19888B0", VA = "0x181989EB0")]
        internal void _003CShow_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B41 token=0x6018B41 RVA=0x1989EB0");
        }
    }

    [Token(Token = "0x20040BD")]
    [CompilerGenerated]
    private sealed class _003CGetAvailableAmmo_003Ed__43 : IEnumerable<Item>, IEnumerable, IEnumerator<Item>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40150F6")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40150F7")]
        [FieldOffset(Offset = "0x18")]
        private Item _003C_003E2__current;

        [Token(Token = "0x40150F8")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x40150F9")]
        [FieldOffset(Offset = "0x28")]
        public MagPresetEditor _003C_003E4__this;

        [Token(Token = "0x40150FA")]
        [FieldOffset(Offset = "0x30")]
        private string _003Ccaliber_003E5__2;

        [Token(Token = "0x40150FB")]
        [FieldOffset(Offset = "0x38")]
        private IEnumerator<Ammo> _003C_003E7__wrap2;

        [Token(Token = "0x17003DAA")]
        private Item System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EInventoryLogic_002EItem_003E_002ECurrent
        {
            [Token(Token = "0x6018B46")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B46 token=0x6018B46 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003DAB")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6018B48")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B48 token=0x6018B48 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6018B42")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CGetAvailableAmmo_003Ed__43(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B42 token=0x6018B42 RVA=0x76B320");
        }

        [Token(Token = "0x6018B43")]
        [Address(RVA = "0x1989F80", Offset = "0x1988980", VA = "0x181989F80", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B43 token=0x6018B43 RVA=0x1989F80");
        }

        [Token(Token = "0x6018B44")]
        [Address(RVA = "0x198A050", Offset = "0x1988A50", VA = "0x18198A050", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B44 token=0x6018B44 RVA=0x198A050");
        }

        [Token(Token = "0x6018B45")]
        [Address(RVA = "0x198A400", Offset = "0x1988E00", VA = "0x18198A400")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B45 token=0x6018B45 RVA=0x198A400");
        }

        [Token(Token = "0x6018B47")]
        [Address(RVA = "0x198A460", Offset = "0x1988E60", VA = "0x18198A460", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B47 token=0x6018B47 RVA=0x198A460");
        }

        [Token(Token = "0x6018B49")]
        [Address(RVA = "0x198A4A0", Offset = "0x1988EA0", VA = "0x18198A4A0", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<Item> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EInventoryLogic_002EItem_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B49 token=0x6018B49 RVA=0x198A4A0");
        }

        [Token(Token = "0x6018B4A")]
        [Address(RVA = "0x198A4A0", Offset = "0x1988EA0", VA = "0x18198A4A0", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B4A token=0x6018B4A RVA=0x198A4A0");
        }
    }

    [Token(Token = "0x40150DF")]
    private const string MAG_PRESET_CALIBER_NOT_SELECTED = "MagPreset/CaliberNotSelected";

    [Token(Token = "0x40150E0")]
    private const string MAG_PRESET_EMPTY_LOOP_WARNING_TOOLTIP = "UI/MagPreset/EmptyLoop";

    [Token(Token = "0x40150E1")]
    private const string MAG_PRESET_LOOP_TOOLTIP = "UI/MagPreset/LoopAmmo";

    [Token(Token = "0x40150E2")]
    [FieldOffset(Offset = "0x70")]
    private readonly BindableEvent _onPresetUpdate;

    [Token(Token = "0x40150E3")]
    [FieldOffset(Offset = "0x78")]
    private readonly BindableEvent<string> _onCaliberSelected;

    [Token(Token = "0x40150E4")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private TMP_InputField _presetNameInput;

    [Token(Token = "0x40150E5")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private CanvasGroup _presetNameCanvasGroup;

    [Token(Token = "0x40150E6")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private BaseDropDownBox _caliberSelector;

    [Token(Token = "0x40150E7")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private HoverTooltipArea _loopTooltip;

    [Token(Token = "0x40150E8")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private AmmoPresetView[] _ammoViews;

    [Token(Token = "0x40150E9")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private MagPresetsWindow.CompositionGroup _topGroup;

    [Token(Token = "0x40150EA")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private MagPresetsWindow.CompositionGroup _loopGroup;

    [Token(Token = "0x40150EB")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private MagPresetsWindow.CompositionGroup _bottomGroup;

    [Token(Token = "0x40150EC")]
    [FieldOffset(Offset = "0xF0")]
    private MagBuildsStorage _storage;

    [Token(Token = "0x40150ED")]
    [FieldOffset(Offset = "0xF8")]
    private MagPreset _currentPreset;

    [Token(Token = "0x40150EE")]
    [FieldOffset(Offset = "0x100")]
    private ItemFilter[] _filters;

    [Token(Token = "0x40150EF")]
    [FieldOffset(Offset = "0x108")]
    private IEnumerable<string> _calibers;

    [Token(Token = "0x40150F0")]
    [FieldOffset(Offset = "0x110")]
    private readonly CompositeDisposable _presetDisposable;

    [Token(Token = "0x17003DA6")]
    public IBindableEvent OnPresetUpdate
    {
        [Token(Token = "0x6018B1F")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B1F token=0x6018B1F RVA=0x6F3AD0"); }
    }

    [Token(Token = "0x17003DA7")]
    public IBindableEvent<string> OnCaliberSelected
    {
        [Token(Token = "0x6018B20")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B20 token=0x6018B20 RVA=0x722900"); }
    }

    [Token(Token = "0x17003DA8")]
    public MagPreset Preset
    {
        [Token(Token = "0x6018B21")]
        [Address(RVA = "0x722FA0", Offset = "0x7219A0", VA = "0x180722FA0")]
        get
        {
            // Reimplemented token=0x06018B21 nativeRVA=0x722FA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._currentPreset;
        }
    }

    [Token(Token = "0x17003DA9")]
    public string PresetName
    {
        [Token(Token = "0x6018B22")]
        [Address(RVA = "0x1987200", Offset = "0x1985C00", VA = "0x181987200")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B22 token=0x6018B22 RVA=0x1987200"); }
    }

    [Token(Token = "0x6018B23")]
    [Address(RVA = "0x1987230", Offset = "0x1985C30", VA = "0x181987230")]
    public void Show(MagBuildsStorage storage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B23 token=0x6018B23 RVA=0x1987230");
    }

    [Token(Token = "0x6018B24")]
    [Address(RVA = "0x1987B50", Offset = "0x1986550", VA = "0x181987B50")]
    public void SetPreset(MagPreset preset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B24 token=0x6018B24 RVA=0x1987B50");
    }

    [Token(Token = "0x6018B25")]
    [Address(RVA = "0x723020", Offset = "0x721A20", VA = "0x180723020")]
    public void SetFilters(ItemFilter[] filters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B25 token=0x6018B25 RVA=0x723020");
    }

    [Token(Token = "0x6018B26")]
    [Address(RVA = "0xD60920", Offset = "0xD5F320", VA = "0x180D60920")]
    private void ItemCountHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B26 token=0x6018B26 RVA=0xD60920");
    }

    [Token(Token = "0x6018B27")]
    [Address(RVA = "0x19882A0", Offset = "0x1986CA0", VA = "0x1819882A0")]
    private void ItemMoveUpHandler(AmmoPresetView view)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B27 token=0x6018B27 RVA=0x19882A0");
    }

    [Token(Token = "0x6018B28")]
    [Address(RVA = "0x1988370", Offset = "0x1986D70", VA = "0x181988370")]
    private void ItemMoveDownHandler(AmmoPresetView view)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B28 token=0x6018B28 RVA=0x1988370");
    }

    [Token(Token = "0x6018B29")]
    [Address(RVA = "0x1988440", Offset = "0x1986E40", VA = "0x181988440")]
    private void SwapItems(int index1, int index2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B29 token=0x6018B29 RVA=0x1988440");
    }

    [Token(Token = "0x6018B2A")]
    [Address(RVA = "0x1988610", Offset = "0x1987010", VA = "0x181988610")]
    private void PresetNameInputHandler(string newName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B2A token=0x6018B2A RVA=0x1988610");
    }

    [Token(Token = "0x6018B2B")]
    [Address(RVA = "0xD60920", Offset = "0xD5F320", VA = "0x180D60920")]
    private void UpdateButtonsState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B2B token=0x6018B2B RVA=0xD60920");
    }

    [Token(Token = "0x6018B2C")]
    [Address(RVA = "0x19886C0", Offset = "0x19870C0", VA = "0x1819886C0")]
    private void CaliberDropdownChangeHandler(int caliberIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B2C token=0x6018B2C RVA=0x19886C0");
    }

    [Token(Token = "0x6018B2D")]
    [Address(RVA = "0x19887F0", Offset = "0x19871F0", VA = "0x1819887F0")]
    public void SetNewCaliber(string caliber)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B2D token=0x6018B2D RVA=0x19887F0");
    }

    [Token(Token = "0x6018B2E")]
    [Address(RVA = "0x19888B0", Offset = "0x19872B0", VA = "0x1819888B0")]
    private void ItemSelectionHandler(AmmoPresetView view, MagPreset.MagPresetItem presetItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B2E token=0x6018B2E RVA=0x19888B0");
    }

    [Token(Token = "0x6018B2F")]
    [Address(RVA = "0x19889E0", Offset = "0x19873E0", VA = "0x1819889E0")]
    private void CompositionChangeHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B2F token=0x6018B2F RVA=0x19889E0");
    }

    [Token(Token = "0x6018B30")]
    [Address(RVA = "0x1988BA0", Offset = "0x19875A0", VA = "0x181988BA0")]
    private void ValidateLoop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B30 token=0x6018B30 RVA=0x1988BA0");
    }

    [Token(Token = "0x6018B31")]
    [Address(RVA = "0x1988DB0", Offset = "0x19877B0", VA = "0x181988DB0")]
    private void PresetItemChangeHandler(int itemIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B31 token=0x6018B31 RVA=0x1988DB0");
    }

    [Token(Token = "0x6018B32")]
    [Address(RVA = "0x1988E70", Offset = "0x1987870", VA = "0x181988E70")]
    private void PresetCaliberChangeHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B32 token=0x6018B32 RVA=0x1988E70");
    }

    [Token(Token = "0x6018B33")]
    [Address(RVA = "0x1988EC0", Offset = "0x19878C0", VA = "0x181988EC0")]
    private void PresetNameChangeHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B33 token=0x6018B33 RVA=0x1988EC0");
    }

    [Token(Token = "0x6018B34")]
    [Address(RVA = "0x1988FF0", Offset = "0x19879F0", VA = "0x181988FF0")]
    [IteratorStateMachine(typeof(_003CGetAvailableAmmo_003Ed__43))]
    private IEnumerable<Item> GetAvailableAmmo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B34 token=0x6018B34 RVA=0x1988FF0");
    }

    [Token(Token = "0x6018B35")]
    [Address(RVA = "0x19890A0", Offset = "0x1987AA0", VA = "0x1819890A0")]
    private static string GetCaliberName(string caliber)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B35 token=0x6018B35 RVA=0x19890A0");
    }

    [Token(Token = "0x6018B36")]
    [Address(RVA = "0x1989180", Offset = "0x1987B80", VA = "0x181989180", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B36 token=0x6018B36 RVA=0x1989180");
    }

    [Token(Token = "0x6018B37")]
    [Address(RVA = "0x1989220", Offset = "0x1987C20", VA = "0x181989220")]
    public MagPresetEditor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B37 token=0x6018B37 RVA=0x1989220");
    }

    [Token(Token = "0x6018B38")]
    [Address(RVA = "0xD60920", Offset = "0xD5F320", VA = "0x180D60920")]
    [CompilerGenerated]
    private void _003CShow_003Eb__26_3(MagPreset.MagPresetItem presetItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B38 token=0x6018B38 RVA=0xD60920");
    }

    [Token(Token = "0x6018B39")]
    [Address(RVA = "0x1989410", Offset = "0x1987E10", VA = "0x181989410")]
    [CompilerGenerated]
    private void _003CSetPreset_003Eb__27_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B39 token=0x6018B39 RVA=0x1989410");
    }

    [Token(Token = "0x6018B3A")]
    [Address(RVA = "0x19898E0", Offset = "0x19882E0", VA = "0x1819898E0")]
    [CompilerGenerated]
    private void _003CCompositionChangeHandler_003Eg__PositionViews_007C38_0(
        int fromIndex,
        int toIndex,
        MagPresetsWindow.CompositionGroup group
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B3A token=0x6018B3A RVA=0x19898E0");
    }
}
