// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI.Screens;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI.SessionEnd;

[Token(Token = "0x2003DA3")]
public sealed class SessionResultKillList : EftScreen<SessionResultKillList.KillListScreenController, SessionResultKillList>
{
    [Token(Token = "0x2003DA4")]
    public sealed class KillListScreenController : EftSequenceScreenController<KillListScreenController, SessionResultKillList>
    {
        [Token(Token = "0x4013E6E")]
        [FieldOffset(Offset = "0x60")]
        public readonly UpdatableBindableList<VictimStats> Victims;

        [Token(Token = "0x4013E6F")]
        [FieldOffset(Offset = "0x68")]
        public readonly DogtagComponent[] Tags;

        [Token(Token = "0x4013E70")]
        [FieldOffset(Offset = "0x70")]
        public readonly IEftSession Session;

        [Token(Token = "0x17003B30")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x60176C0")]
            [Address(RVA = "0xF38890", Offset = "0xF37290", VA = "0x180F38890", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176C0 token=0x60176C0 RVA=0xF38890"); }
        }

        [Token(Token = "0x17003B31")]
        protected override bool MainEnvironment
        {
            [Token(Token = "0x60176C1")]
            [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "40")]
            get
            {
                // Reimplemented token=0x060176C1 nativeRVA=0x6C3680.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return false;
            }
        }

        [Token(Token = "0x17003B32")]
        public override bool KeyScreen
        {
            [Token(Token = "0x60176C2")]
            [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "25")]
            get
            {
                // Reimplemented token=0x060176C2 nativeRVA=0x746A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return true;
            }
        }

        [Token(Token = "0x17003B33")]
        protected override EStateSwitcher TaskBarButtonsAvailability
        {
            [Token(Token = "0x60176C3")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "43")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176C3 token=0x60176C3 RVA=0x90B070"); }
        }

        [Token(Token = "0x17003B34")]
        protected override EStateSwitcher MenuChatBarVisibility
        {
            [Token(Token = "0x60176C4")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "42")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176C4 token=0x60176C4 RVA=0x90B070"); }
        }

        [Token(Token = "0x60176C5")]
        [Address(RVA = "0x17C7350", Offset = "0x17C5D50", VA = "0x1817C7350")]
        public KillListScreenController(UpdatableBindableList<VictimStats> victims, DogtagComponent[] tags, IEftSession session)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176C5 token=0x60176C5 RVA=0x17C7350");
        }
    }

    [Serializable]
    [Token(Token = "0x2003DA5")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4013E71")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4013E72")]
        [FieldOffset(Offset = "0x8")]
        public static Func<DogtagComponent, string> _003C_003E9__8_1;

        [Token(Token = "0x60176C6")]
        [Address(RVA = "0x17C74A0", Offset = "0x17C5EA0", VA = "0x1817C74A0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176C6 token=0x60176C6 RVA=0x17C74A0");
        }

        [Token(Token = "0x60176C7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176C7 token=0x60176C7 RVA=0x6C2000");
        }

        [Token(Token = "0x60176C8")]
        [Address(RVA = "0x9C74B0", Offset = "0x9C5EB0", VA = "0x1809C74B0")]
        internal string _003CShow_003Eb__8_1(DogtagComponent x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176C8 token=0x60176C8 RVA=0x9C74B0");
        }
    }

    [Token(Token = "0x2003DA6")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass8_0
    {
        [Token(Token = "0x4013E73")]
        [FieldOffset(Offset = "0x10")]
        public DogtagComponent[] tags;

        [Token(Token = "0x4013E74")]
        [FieldOffset(Offset = "0x18")]
        public int index;

        [Token(Token = "0x4013E75")]
        [FieldOffset(Offset = "0x20")]
        public IEftSession session;

        [Token(Token = "0x60176C9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass8_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176C9 token=0x60176C9 RVA=0x6C2000");
        }

        [Token(Token = "0x60176CA")]
        [Address(RVA = "0x17C7540", Offset = "0x17C5F40", VA = "0x1817C7540")]
        internal void _003CShow_003Eb__0(VictimStats victim, KillListVictim view)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176CA token=0x60176CA RVA=0x17C7540");
        }
    }

    [Token(Token = "0x4013E69")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private KillListVictim _victimTemplate;

    [Token(Token = "0x4013E6A")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private RectTransform _container;

    [Token(Token = "0x4013E6B")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private GameObject _noKillsObject;

    [Token(Token = "0x4013E6C")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private DefaultUIButton _nextButton;

    [Token(Token = "0x4013E6D")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private DefaultUIButton _backButton;

    [Token(Token = "0x60176B9")]
    [Address(RVA = "0x17C6C70", Offset = "0x17C5670", VA = "0x1817C6C70")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176B9 token=0x60176B9 RVA=0x17C6C70");
    }

    [Token(Token = "0x60176BA")]
    [Address(RVA = "0x17C6EB0", Offset = "0x17C58B0", VA = "0x1817C6EB0", Slot = "25")]
    public override void Show(KillListScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176BA token=0x60176BA RVA=0x17C6EB0");
    }

    [Token(Token = "0x60176BB")]
    [Address(RVA = "0x17C6EE0", Offset = "0x17C58E0", VA = "0x1817C6EE0")]
    private void Show(UpdatableBindableList<VictimStats> victims, DogtagComponent[] tags, IEftSession session)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176BB token=0x60176BB RVA=0x17C6EE0");
    }

    [Token(Token = "0x60176BC")]
    [Address(RVA = "0x17C7140", Offset = "0x17C5B40", VA = "0x1817C7140", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176BC token=0x60176BC RVA=0x17C7140");
    }

    [Token(Token = "0x60176BD")]
    [Address(RVA = "0x17C7260", Offset = "0x17C5C60", VA = "0x1817C7260")]
    public SessionResultKillList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176BD token=0x60176BD RVA=0x17C7260");
    }

    [Token(Token = "0x60176BE")]
    [Address(RVA = "0x17C72A0", Offset = "0x17C5CA0", VA = "0x1817C72A0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__6_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176BE token=0x60176BE RVA=0x17C72A0");
    }

    [Token(Token = "0x60176BF")]
    [Address(RVA = "0x17C7300", Offset = "0x17C5D00", VA = "0x1817C7300")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__6_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176BF token=0x60176BF RVA=0x17C7300");
    }
}
