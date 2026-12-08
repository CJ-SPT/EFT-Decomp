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
using UnityEngine;

namespace EFT.Hideout;

[Token(Token = "0x20025F6")]
public sealed class BonusesPanel : AbstractPanel<List<Bonus>>
{
    [Serializable]
    [Token(Token = "0x20025F7")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400D54F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400D550")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<Bonus, bool> _003C_003E9__12_6;

        [Token(Token = "0x400D551")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<Improvement, bool> _003C_003E9__12_3;

        [Token(Token = "0x400D552")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<Improvement, Bonus[]> _003C_003E9__12_4;

        [Token(Token = "0x400D553")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Func<Bonus, bool> _003C_003E9__12_5;

        [Token(Token = "0x400D554")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Func<Bonus, bool> _003C_003E9__12_2;

        [Token(Token = "0x400D555")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public static Func<Bonus, bool> _003C_003E9__12_0;

        [Token(Token = "0x400D556")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public static Func<Bonus, bool> _003C_003E9__12_1;

        [Token(Token = "0x600EEBA")]
        [Address(RVA = "0xD700A0", Offset = "0xD6EAA0", VA = "0x180D700A0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEBA token=0x600EEBA RVA=0xD700A0");
        }

        [Token(Token = "0x600EEBB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEBB token=0x600EEBB RVA=0x6C2000");
        }

        [Token(Token = "0x600EEBC")]
        [Address(RVA = "0xB00E90", Offset = "0xAFF890", VA = "0x180B00E90")]
        internal bool _003CShowContents_003Eb__12_6(Bonus b)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEBC token=0x600EEBC RVA=0xB00E90");
        }

        [Token(Token = "0x600EEBD")]
        [Address(RVA = "0xD510A0", Offset = "0xD4FAA0", VA = "0x180D510A0")]
        internal bool _003CShowContents_003Eb__12_3(Improvement v)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEBD token=0x600EEBD RVA=0xD510A0");
        }

        [Token(Token = "0x600EEBE")]
        [Address(RVA = "0x9C74B0", Offset = "0x9C5EB0", VA = "0x1809C74B0")]
        internal Bonus[] _003CShowContents_003Eb__12_4(Improvement v)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEBE token=0x600EEBE RVA=0x9C74B0");
        }

        [Token(Token = "0x600EEBF")]
        [Address(RVA = "0xB00E90", Offset = "0xAFF890", VA = "0x180B00E90")]
        internal bool _003CShowContents_003Eb__12_5(Bonus b)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEBF token=0x600EEBF RVA=0xB00E90");
        }

        [Token(Token = "0x600EEC0")]
        [Address(RVA = "0xB00E90", Offset = "0xAFF890", VA = "0x180B00E90")]
        internal bool _003CShowContents_003Eb__12_2(Bonus v)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEC0 token=0x600EEC0 RVA=0xB00E90");
        }

        [Token(Token = "0x600EEC1")]
        [Address(RVA = "0xD70140", Offset = "0xD6EB40", VA = "0x180D70140")]
        internal bool _003CShowContents_003Eb__12_0(Bonus x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEC1 token=0x600EEC1 RVA=0xD70140");
        }

        [Token(Token = "0x600EEC2")]
        [Address(RVA = "0xD70170", Offset = "0xD6EB70", VA = "0x180D70170")]
        internal bool _003CShowContents_003Eb__12_1(Bonus x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEC2 token=0x600EEC2 RVA=0xD70170");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20025F8")]
    [CompilerGenerated]
    private struct _003CShow_003Ed__10 : IAsyncStateMachine
    {
        [Token(Token = "0x400D557")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D558")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D559")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BonusesPanel _003C_003E4__this;

        [Token(Token = "0x400D55A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public RelatedData relatedData;

        [Token(Token = "0x400D55B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Stage stage;

        [Token(Token = "0x400D55C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public ELevelType levelType;

        [Token(Token = "0x400D55D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public AreaData areaData;

        [Token(Token = "0x400D55E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public InventoryController inventoryController;

        [Token(Token = "0x400D55F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public IEftSession session;

        [Token(Token = "0x400D560")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600EEC3")]
        [Address(RVA = "0xD701B0", Offset = "0xD6EBB0", VA = "0x180D701B0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEC3 token=0x600EEC3 RVA=0xD701B0");
        }

        [Token(Token = "0x600EEC4")]
        [Address(RVA = "0xD706B0", Offset = "0xD6F0B0", VA = "0x180D706B0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEC4 token=0x600EEC4 RVA=0xD706B0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20025F9")]
    [CompilerGenerated]
    private struct _003CShowContents_003Ed__12 : IAsyncStateMachine
    {
        [Token(Token = "0x400D561")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D562")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D563")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BonusesPanel _003C_003E4__this;

        [Token(Token = "0x400D564")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private List<Bonus> _003CpositiveBonuses_003E5__2;

        [Token(Token = "0x400D565")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private List<Bonus> _003CnegativeBonuses_003E5__3;

        [Token(Token = "0x400D566")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600EEC5")]
        [Address(RVA = "0xD70710", Offset = "0xD6F110", VA = "0x180D70710", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEC5 token=0x600EEC5 RVA=0xD70710");
        }

        [Token(Token = "0x600EEC6")]
        [Address(RVA = "0xD720E0", Offset = "0xD70AE0", VA = "0x180D720E0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEC6 token=0x600EEC6 RVA=0xD720E0");
        }
    }

    [Token(Token = "0x400D545")]
    private const string CURRENT_POSITIVE_BONUSES_TEXT = "CURRENT BONUSES:";

    [Token(Token = "0x400D546")]
    private const string FUTURE_POSITIVE_BONUSES_TEXT = "FUTURE BONUSES:";

    [Token(Token = "0x400D547")]
    private const string CURRENT_NEGATIVE_BONUSES_TEXT = "CURRENT NEGATIV BONUSES:";

    [Token(Token = "0x400D548")]
    private const string FUTURE_NEGATIVE_BONUSES_TEXT = "FUTURE NEGATIV BONUSES:";

    [Token(Token = "0x400D549")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly IReadOnlyDictionary<ELevelType, string> POSITIVE_BONUSES_TEXT;

    [Token(Token = "0x400D54A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static readonly IReadOnlyDictionary<ELevelType, string> NEGATIVE_BONUSES_TEXT;

    [Token(Token = "0x400D54B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private GroupBonusPanel _positiveBonusesPanel;

    [Token(Token = "0x400D54C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private GroupBonusPanel _negativeBonusesPanel;

    [Token(Token = "0x400D54D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private HoverTooltipArea _infoButtonPositiveBonuses;

    [Token(Token = "0x400D54E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private HoverTooltipArea _infoButtonNegativeBonuses;

    [Token(Token = "0x600EEB0")]
    [Address(RVA = "0xD6F210", Offset = "0xD6DC10", VA = "0x180D6F210", Slot = "20")]
    [AsyncStateMachine(typeof(_003CShow_003Ed__10))]
    public override Task Show(
        RelatedData relatedData,
        Stage stage,
        ELevelType levelType,
        AreaData areaData,
        InventoryController inventoryController,
        IEftSession session
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEB0 token=0x600EEB0 RVA=0xD6F210");
    }

    [Token(Token = "0x600EEB1")]
    [Address(RVA = "0xD6F590", Offset = "0xD6DF90", VA = "0x180D6F590")]
    private void ShowInfoButton(bool hasPositiveBonus, bool hasNegativeBonus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEB1 token=0x600EEB1 RVA=0xD6F590");
    }

    [Token(Token = "0x600EEB2")]
    [Address(RVA = "0xD6F8E0", Offset = "0xD6E2E0", VA = "0x180D6F8E0", Slot = "21")]
    [AsyncStateMachine(typeof(_003CShowContents_003Ed__12))]
    public override Task ShowContents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEB2 token=0x600EEB2 RVA=0xD6F8E0");
    }

    [Token(Token = "0x600EEB3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "22")]
    public override void SetInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEB3 token=0x600EEB3 RVA=0x6C2000");
    }

    [Token(Token = "0x600EEB4")]
    [Address(RVA = "0xD6FA90", Offset = "0xD6E490", VA = "0x180D6FA90")]
    private void OnBonusChanged(bool added, EBonusType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEB4 token=0x600EEB4 RVA=0xD6FA90");
    }

    [Token(Token = "0x600EEB5")]
    [Address(RVA = "0xD6FB90", Offset = "0xD6E590", VA = "0x180D6FB90")]
    public BonusesPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEB5 token=0x600EEB5 RVA=0xD6FB90");
    }

    [Token(Token = "0x600EEB6")]
    [Address(RVA = "0xD6FBD0", Offset = "0xD6E5D0", VA = "0x180D6FBD0")]
    static BonusesPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEB6 token=0x600EEB6 RVA=0xD6FBD0");
    }

    [Token(Token = "0x600EEB7")]
    [Address(RVA = "0xD6FE90", Offset = "0xD6E890", VA = "0x180D6FE90")]
    [CompilerGenerated]
    private void _003CShow_003Eb__10_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEB7 token=0x600EEB7 RVA=0xD6FE90");
    }

    [Token(Token = "0x600EEB8")]
    [Address(RVA = "0xD6FF60", Offset = "0xD6E960", VA = "0x180D6FF60")]
    [CompilerGenerated]
    private void _003CShow_003Eb__10_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEB8 token=0x600EEB8 RVA=0xD6FF60");
    }

    [Token(Token = "0x600EEB9")]
    [Address(RVA = "0xD70020", Offset = "0xD6EA20", VA = "0x180D70020")]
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
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEB9 token=0x600EEB9 RVA=0xD70020");
    }
}
