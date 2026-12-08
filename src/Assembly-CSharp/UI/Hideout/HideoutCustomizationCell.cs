// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.Hideout;
using EFT.InventoryLogic;
using EFT.UI;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UI.Hideout;

[Token(Token = "0x2000FDC")]
public class HideoutCustomizationCell : Tab
{
    [Serializable]
    [Token(Token = "0x2000FDD")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40062FF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4006300")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<Slot, bool> _003C_003E9__34_0;

        [Token(Token = "0x6006AF3")]
        [Address(RVA = "0x213F5E0", Offset = "0x213DFE0", VA = "0x18213F5E0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AF3 token=0x6006AF3 RVA=0x213F5E0");
        }

        [Token(Token = "0x6006AF4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AF4 token=0x6006AF4 RVA=0x6C2000");
        }

        [Token(Token = "0x6006AF5")]
        [Address(RVA = "0x213F680", Offset = "0x213E080", VA = "0x18213F680")]
        internal bool _003CUpdateFilledSlots_003Eb__34_0(Slot s)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AF5 token=0x6006AF5 RVA=0x213F680");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000FDE")]
    [CompilerGenerated]
    private struct _003CDeselect_003Ed__27 : IAsyncStateMachine
    {
        [Token(Token = "0x4006301")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4006302")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x4006303")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public HideoutCustomizationCell _003C_003E4__this;

        [Token(Token = "0x4006304")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x6006AF6")]
        [Address(RVA = "0x213F6C0", Offset = "0x213E0C0", VA = "0x18213F6C0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AF6 token=0x6006AF6 RVA=0x213F6C0");
        }

        [Token(Token = "0x6006AF7")]
        [Address(RVA = "0x213FBA0", Offset = "0x213E5A0", VA = "0x18213FBA0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AF7 token=0x6006AF7 RVA=0x213FBA0");
        }
    }

    [Token(Token = "0x40062F0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [Space(10f)]
    [SerializeField]
    private Image _imageIdle;

    [Token(Token = "0x40062F1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private Image _imageSelected;

    [Token(Token = "0x40062F2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private TMP_Text _name;

    [Token(Token = "0x40062F3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [Space(10f)]
    [SerializeField]
    private Image _lockedImage;

    [Token(Token = "0x40062F4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private Image _lockedBorderImage;

    [Token(Token = "0x40062F5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [Space(10f)]
    [SerializeField]
    private GameObject _cellNumberObject;

    [Token(Token = "0x40062F6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private Image _cellNumberImage;

    [Token(Token = "0x40062F7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private Sprite _cellNumberIdleSprite;

    [Token(Token = "0x40062F8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private Sprite _cellNumberSelectedSprite;

    [Token(Token = "0x40062F9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private TMP_Text _cellNumberText;

    [Token(Token = "0x40062FA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [Space(10f)]
    [SerializeField]
    private TMP_Text _slotsNumberText;

    [Token(Token = "0x40062FB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    private TaskConditionsTooltip _tooltip;

    [Token(Token = "0x40062FC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private bool _isShaded;

    [Token(Token = "0x40062FD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF1")]
    [CompilerGenerated]
    private bool IsLocked__BackingField;

    [Token(Token = "0x40062FE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [CompilerGenerated]
    private Dictionary<HideoutCustomizationOffer, Slot> OfferSlotAssociations__BackingField;

    [Token(Token = "0x17001063")]
    public bool IsLocked
    {
        [Token(Token = "0x6006ADE")]
        [Address(RVA = "0x1B72050", Offset = "0x1B70A50", VA = "0x181B72050")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006ADE nativeRVA=0x1B72050.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsLocked__BackingField;
        }
        [Token(Token = "0x6006ADF")]
        [Address(RVA = "0x1B72060", Offset = "0x1B70A60", VA = "0x181B72060")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06006ADF nativeRVA=0x1B72060.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsLocked__BackingField = value;
        }
    }

    [Token(Token = "0x17001064")]
    public Dictionary<HideoutCustomizationOffer, Slot> OfferSlotAssociations
    {
        [Token(Token = "0x6006AE0")]
        [Address(RVA = "0x722FA0", Offset = "0x7219A0", VA = "0x180722FA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006AE0 nativeRVA=0x722FA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.OfferSlotAssociations__BackingField;
        }
        [Token(Token = "0x6006AE1")]
        [Address(RVA = "0x722FB0", Offset = "0x7219B0", VA = "0x180722FB0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AE1 token=0x6006AE1 RVA=0x722FB0"); }
    }

    [Token(Token = "0x6006AE2")]
    [Address(RVA = "0x213DB50", Offset = "0x213C550", VA = "0x18213DB50")]
    public void Show(
        Dictionary<HideoutCustomizationOffer, Slot> offerSlotAssociations,
        [Optional] Sprite sprite,
        [Optional] string cellName,
        [Optional] [DefaultParameterValue(false)] bool isLocked,
        [Optional] int? cellNumber
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AE2 token=0x6006AE2 RVA=0x213DB50");
    }

    [Token(Token = "0x6006AE3")]
    [Address(RVA = "0x213E0B0", Offset = "0x213CAB0", VA = "0x18213E0B0")]
    private void UnsubscribeOnSlots()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AE3 token=0x6006AE3 RVA=0x213E0B0");
    }

    [Token(Token = "0x6006AE4")]
    [Address(RVA = "0x213E4A0", Offset = "0x213CEA0", VA = "0x18213E4A0")]
    private void SubscribeOnSlots()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AE4 token=0x6006AE4 RVA=0x213E4A0");
    }

    [Token(Token = "0x6006AE5")]
    [Address(RVA = "0x213E890", Offset = "0x213D290", VA = "0x18213E890")]
    private void OnSlotItemChanged(Item _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AE5 token=0x6006AE5 RVA=0x213E890");
    }

    [Token(Token = "0x6006AE6")]
    [Address(RVA = "0x213E8A0", Offset = "0x213D2A0", VA = "0x18213E8A0", Slot = "9")]
    public override void Init(ITabController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AE6 token=0x6006AE6 RVA=0x213E8A0");
    }

    [Token(Token = "0x6006AE7")]
    [Address(RVA = "0x213E970", Offset = "0x213D370", VA = "0x18213E970", Slot = "11")]
    public override void Select(bool sendCallback = true, bool uiOnly = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AE7 token=0x6006AE7 RVA=0x213E970");
    }

    [Token(Token = "0x6006AE8")]
    [Address(RVA = "0x213EB00", Offset = "0x213D500", VA = "0x18213EB00", Slot = "12")]
    [AsyncStateMachine(typeof(_003CDeselect_003Ed__27))]
    public override Task<bool> Deselect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AE8 token=0x6006AE8 RVA=0x213EB00");
    }

    [Token(Token = "0x6006AE9")]
    [Address(RVA = "0x213EC80", Offset = "0x213D680", VA = "0x18213EC80", Slot = "15")]
    public override void OnPointerEnter(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AE9 token=0x6006AE9 RVA=0x213EC80");
    }

    [Token(Token = "0x6006AEA")]
    [Address(RVA = "0x213EEB0", Offset = "0x213D8B0", VA = "0x18213EEB0", Slot = "16")]
    public override void OnPointerExit(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AEA token=0x6006AEA RVA=0x213EEB0");
    }

    [Token(Token = "0x6006AEB")]
    [Address(RVA = "0x213EF30", Offset = "0x213D930", VA = "0x18213EF30", Slot = "10")]
    public override void HandlePointerClick(bool isSelectedNow)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AEB token=0x6006AEB RVA=0x213EF30");
    }

    [Token(Token = "0x6006AEC")]
    [Address(RVA = "0x213EF60", Offset = "0x213D960", VA = "0x18213EF60")]
    public void SetLocked(bool isLocked)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AEC token=0x6006AEC RVA=0x213EF60");
    }

    [Token(Token = "0x6006AED")]
    [Address(RVA = "0x213F1C0", Offset = "0x213DBC0", VA = "0x18213F1C0")]
    public void SetShaded(bool shaded)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AED token=0x6006AED RVA=0x213F1C0");
    }

    [Token(Token = "0x6006AEE")]
    [Address(RVA = "0x213F210", Offset = "0x213DC10", VA = "0x18213F210")]
    public void Shade(bool shade)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AEE token=0x6006AEE RVA=0x213F210");
    }

    [Token(Token = "0x6006AEF")]
    [Address(RVA = "0x213F250", Offset = "0x213DC50", VA = "0x18213F250")]
    private void UpdateFilledSlots()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AEF token=0x6006AEF RVA=0x213F250");
    }

    [Token(Token = "0x6006AF0")]
    [Address(RVA = "0x213F5A0", Offset = "0x213DFA0", VA = "0x18213F5A0")]
    public void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AF0 token=0x6006AF0 RVA=0x213F5A0");
    }

    [Token(Token = "0x6006AF1")]
    [Address(RVA = "0x1681220", Offset = "0x167FC20", VA = "0x181681220")]
    public HideoutCustomizationCell()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AF1 token=0x6006AF1 RVA=0x1681220");
    }

    [Token(Token = "0x6006AF2")]
    [Address(RVA = "0x1F23910", Offset = "0x1F22310", VA = "0x181F23910")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task<bool> _003C_003En__0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AF2 token=0x6006AF2 RVA=0x1F23910");
    }
}
