// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.InventoryLogic;
using EFT.UI;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace EFT.Hideout;

[Token(Token = "0x20025FA")]
public sealed class GroupBonusPanel : AbstractPanel<List<Bonus>>
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20025FB")]
    [CompilerGenerated]
    private struct _003CLoadIconTexture_003Ed__8 : IAsyncStateMachine
    {
        [Token(Token = "0x400D56D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D56E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D56F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public GroupBonusPanel _003C_003E4__this;

        [Token(Token = "0x400D570")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string icon;

        [Token(Token = "0x400D571")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public BonusPanel view;

        [Token(Token = "0x400D572")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<Texture2D> _003C_003Eu__1;

        [Token(Token = "0x600EED3")]
        [Address(RVA = "0xD73050", Offset = "0xD71A50", VA = "0x180D73050", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EED3 token=0x600EED3 RVA=0xD73050");
        }

        [Token(Token = "0x600EED4")]
        [Address(RVA = "0xD73370", Offset = "0xD71D70", VA = "0x180D73370", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EED4 token=0x600EED4 RVA=0xD73370");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20025FC")]
    [CompilerGenerated]
    private struct _003CShow_003Ed__6 : IAsyncStateMachine
    {
        [Token(Token = "0x400D573")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D574")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D575")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public GroupBonusPanel _003C_003E4__this;

        [Token(Token = "0x400D576")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public IReadOnlyDictionary<ELevelType, string> localizationTexts;

        [Token(Token = "0x400D577")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public AreaData areaData;

        [Token(Token = "0x400D578")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public RelatedBonuses relatedBonuses;

        [Token(Token = "0x400D579")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public ELevelType levelType;

        [Token(Token = "0x400D57A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public Stage stage;

        [Token(Token = "0x400D57B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public InventoryController inventoryController;

        [Token(Token = "0x400D57C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public IEftSession session;

        [Token(Token = "0x400D57D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600EED5")]
        [Address(RVA = "0xD733D0", Offset = "0xD71DD0", VA = "0x180D733D0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EED5 token=0x600EED5 RVA=0xD733D0");
        }

        [Token(Token = "0x600EED6")]
        [Address(RVA = "0xD73960", Offset = "0xD72360", VA = "0x180D73960", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EED6 token=0x600EED6 RVA=0xD73960");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20025FD")]
    [CompilerGenerated]
    private struct _003CShowContents_003Ed__7 : IAsyncStateMachine
    {
        [Token(Token = "0x400D57E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D57F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D580")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public GroupBonusPanel _003C_003E4__this;

        [Token(Token = "0x400D581")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600EED7")]
        [Address(RVA = "0xD739C0", Offset = "0xD723C0", VA = "0x180D739C0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EED7 token=0x600EED7 RVA=0xD739C0");
        }

        [Token(Token = "0x600EED8")]
        [Address(RVA = "0xD74090", Offset = "0xD72A90", VA = "0x180D74090", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EED8 token=0x600EED8 RVA=0xD74090");
        }
    }

    [Token(Token = "0x400D567")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private BonusesPanelSettings _settings;

    [Token(Token = "0x400D568")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private BonusPanel _bonusPanel;

    [Token(Token = "0x400D569")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private TextMeshProUGUI _bonusesLabel;

    [Token(Token = "0x400D56A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private RectTransform _container;

    [Token(Token = "0x400D56B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private AsyncViewList<Bonus, BonusPanel> _viewList;

    [Token(Token = "0x400D56C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private IReadOnlyDictionary<ELevelType, string> _localizationTexts;

    [Token(Token = "0x600EEC7")]
    [Address(RVA = "0xD72140", Offset = "0xD70B40", VA = "0x180D72140")]
    [AsyncStateMachine(typeof(_003CShow_003Ed__6))]
    public Task Show(
        RelatedBonuses relatedBonuses,
        Stage stage,
        ELevelType levelType,
        AreaData areaData,
        InventoryController inventoryController,
        IEftSession session,
        IReadOnlyDictionary<ELevelType, string> localizationTexts
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEC7 token=0x600EEC7 RVA=0xD72140");
    }

    [Token(Token = "0x600EEC8")]
    [Address(RVA = "0xD72510", Offset = "0xD70F10", VA = "0x180D72510", Slot = "21")]
    [AsyncStateMachine(typeof(_003CShowContents_003Ed__7))]
    public override Task ShowContents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEC8 token=0x600EEC8 RVA=0xD72510");
    }

    [Token(Token = "0x600EEC9")]
    [Address(RVA = "0xD726C0", Offset = "0xD710C0", VA = "0x180D726C0")]
    [AsyncStateMachine(typeof(_003CLoadIconTexture_003Ed__8))]
    private Task LoadIconTexture(string icon, BonusPanel view)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEC9 token=0x600EEC9 RVA=0xD726C0");
    }

    [Token(Token = "0x600EECA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "22")]
    public override void SetInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EECA token=0x600EECA RVA=0x6C2000");
    }

    [Token(Token = "0x600EECB")]
    [Address(RVA = "0xD72930", Offset = "0xD71330", VA = "0x180D72930")]
    private void SetEnvironmentDetails()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EECB token=0x600EECB RVA=0xD72930");
    }

    [Token(Token = "0x600EECC")]
    [Address(RVA = "0xD72CD0", Offset = "0xD716D0", VA = "0x180D72CD0")]
    public GroupBonusPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EECC token=0x600EECC RVA=0xD72CD0");
    }

    [Token(Token = "0x600EECD")]
    [Address(RVA = "0xD72D10", Offset = "0xD71710", VA = "0x180D72D10")]
    [CompilerGenerated]
    private void _003CShow_003Eb__6_0(ELightStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EECD token=0x600EECD RVA=0xD72D10");
    }

    [Token(Token = "0x600EECE")]
    [Address(RVA = "0xD72D10", Offset = "0xD71710", VA = "0x180D72D10")]
    [CompilerGenerated]
    private void _003CShow_003Eb__6_1(bool state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EECE token=0x600EECE RVA=0xD72D10");
    }

    [Token(Token = "0x600EECF")]
    [Address(RVA = "0xD72D20", Offset = "0xD71720", VA = "0x180D72D20")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task _003C_003En__0(
        RelatedData relatedData,
        Stage stage,
        ELevelType levelType,
        AreaData areaData,
        InventoryController inventoryController,
        IEftSession session
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EECF token=0x600EECF RVA=0xD72D20");
    }

    [Token(Token = "0x600EED0")]
    [Address(RVA = "0x722BC0", Offset = "0x7215C0", VA = "0x180722BC0")]
    [CompilerGenerated]
    private BonusPanel _003CShowContents_003Eb__7_0(Bonus arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EED0 token=0x600EED0 RVA=0x722BC0");
    }

    [Token(Token = "0x600EED1")]
    [Address(RVA = "0x722CA0", Offset = "0x7216A0", VA = "0x180722CA0")]
    [CompilerGenerated]
    private Transform _003CShowContents_003Eb__7_1(Bonus arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EED1 token=0x600EED1 RVA=0x722CA0");
    }

    [Token(Token = "0x600EED2")]
    [Address(RVA = "0xD72DA0", Offset = "0xD717A0", VA = "0x180D72DA0")]
    [CompilerGenerated]
    private void _003CShowContents_003Eb__7_2(Bonus item, BonusPanel view)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EED2 token=0x600EED2 RVA=0xD72DA0");
    }
}
