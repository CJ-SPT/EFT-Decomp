// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Diz.DependencyManager;
using EFT.Customization;
using EFT.Quests;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003B74")]
public sealed class CustomizationOfferRewardView : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003B75")]
    [CompilerGenerated]
    private struct _003CLoadClothingIcon_003Ed__10 : IAsyncStateMachine
    {
        [Token(Token = "0x40132E0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40132E1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40132E2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CustomizationClothing clothing;

        [Token(Token = "0x40132E3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CustomizationOfferRewardView _003C_003E4__this;

        [Token(Token = "0x40132E4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private int _003CrequestIndex_003E5__2;

        [Token(Token = "0x40132E5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x60169DA")]
        [Address(RVA = "0x1697040", Offset = "0x1695A40", VA = "0x181697040", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169DA token=0x60169DA RVA=0x1697040");
        }

        [Token(Token = "0x60169DB")]
        [Address(RVA = "0x16978D0", Offset = "0x16962D0", VA = "0x1816978D0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169DB token=0x60169DB RVA=0x16978D0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003B76")]
    [CompilerGenerated]
    private struct _003CWaitForIcon_003Ed__13 : IAsyncStateMachine
    {
        [Token(Token = "0x40132E6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40132E7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40132E8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CustomizationOfferRewardView _003C_003E4__this;

        [Token(Token = "0x40132E9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public int requestIndex;

        [Token(Token = "0x40132EA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x60169DC")]
        [Address(RVA = "0x1697930", Offset = "0x1696330", VA = "0x181697930", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169DC token=0x60169DC RVA=0x1697930");
        }

        [Token(Token = "0x60169DD")]
        [Address(RVA = "0x1697E00", Offset = "0x1696800", VA = "0x181697E00", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169DD token=0x60169DD RVA=0x1697E00");
        }
    }

    [Token(Token = "0x40132D7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private TMP_Text _suitName;

    [Token(Token = "0x40132D8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private TMP_Text _rewardTypeName;

    [Token(Token = "0x40132D9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Image _icon;

    [Token(Token = "0x40132DA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private GameObject _iconLoader;

    [Token(Token = "0x40132DB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private SimpleTooltip _tooltip;

    [Token(Token = "0x40132DC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private ClothingIcon _clothingIcon;

    [Token(Token = "0x40132DD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private string _tooltipDescription;

    [Token(Token = "0x40132DE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private DependencyGraph<Diz.Resources.IEasyBundle>.Token _bundles;

    [Token(Token = "0x40132DF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private int _requestIndex;

    [Token(Token = "0x60169D0")]
    [Address(RVA = "0x1695CF0", Offset = "0x16946F0", VA = "0x181695CF0")]
    public void Show(QuestReward reward)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169D0 token=0x60169D0 RVA=0x1695CF0");
    }

    [Token(Token = "0x60169D1")]
    [Address(RVA = "0x1696330", Offset = "0x1694D30", VA = "0x181696330")]
    [AsyncStateMachine(typeof(_003CLoadClothingIcon_003Ed__10))]
    private Task LoadClothingIcon(CustomizationClothing clothing)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169D1 token=0x60169D1 RVA=0x1696330");
    }

    [Token(Token = "0x60169D2")]
    [Address(RVA = "0x1696540", Offset = "0x1694F40", VA = "0x181696540")]
    private void SetIconLoadingState(bool isLoading)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169D2 token=0x60169D2 RVA=0x1696540");
    }

    [Token(Token = "0x60169D3")]
    [Address(RVA = "0x1696690", Offset = "0x1695090", VA = "0x181696690")]
    private void ApplyIconState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169D3 token=0x60169D3 RVA=0x1696690");
    }

    [Token(Token = "0x60169D4")]
    [Address(RVA = "0x1696890", Offset = "0x1695290", VA = "0x181696890")]
    [AsyncStateMachine(typeof(_003CWaitForIcon_003Ed__13))]
    private Task WaitForIcon(int requestIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169D4 token=0x60169D4 RVA=0x1696890");
    }

    [Token(Token = "0x60169D5")]
    [Address(RVA = "0x1696A50", Offset = "0x1695450", VA = "0x181696A50")]
    private CustomizationClothing GetClothing(QuestReward reward)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169D5 token=0x60169D5 RVA=0x1696A50");
    }

    [Token(Token = "0x60169D6")]
    [Address(RVA = "0x1696C30", Offset = "0x1695630", VA = "0x181696C30", Slot = "19")]
    public void OnPointerEnter([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169D6 token=0x60169D6 RVA=0x1696C30");
    }

    [Token(Token = "0x60169D7")]
    [Address(RVA = "0x1696DC0", Offset = "0x16957C0", VA = "0x181696DC0", Slot = "20")]
    public void OnPointerExit([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169D7 token=0x60169D7 RVA=0x1696DC0");
    }

    [Token(Token = "0x60169D8")]
    [Address(RVA = "0x1696EE0", Offset = "0x16958E0", VA = "0x181696EE0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169D8 token=0x60169D8 RVA=0x1696EE0");
    }

    [Token(Token = "0x60169D9")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public CustomizationOfferRewardView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169D9 token=0x60169D9 RVA=0xBD6320");
    }
}
