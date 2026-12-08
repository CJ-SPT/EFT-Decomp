// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.UI.Screens;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x200380E")]
public sealed class EftLoginScreen : LoginScreen<EftLoginScreen.EftLoginScreenController, EEftScreenType>
{
    [Token(Token = "0x200380F")]
    public sealed class EftLoginScreenController
        : EftScreenManager.EftScreenController<EftLoginScreenController, LoginScreen<EftLoginScreenController, EEftScreenType>>,
            ILoginScreenController
    {
        [Token(Token = "0x4012059")]
        [FieldOffset(Offset = "0x58")]
        [CompilerGenerated]
        private Action<string, string, bool, Action<string, double>> m_OnLogin;

        [Token(Token = "0x401205A")]
        [FieldOffset(Offset = "0x60")]
        [CompilerGenerated]
        private Action m_OnRestore;

        [Token(Token = "0x401205B")]
        [FieldOffset(Offset = "0x68")]
        [CompilerGenerated]
        private string Login__BackingField;

        [Token(Token = "0x401205C")]
        [FieldOffset(Offset = "0x70")]
        [CompilerGenerated]
        private string Password__BackingField;

        [Token(Token = "0x401205D")]
        [FieldOffset(Offset = "0x78")]
        [CompilerGenerated]
        private bool SavePassword__BackingField;

        [Token(Token = "0x170037E6")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x601575A")]
            [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601575A token=0x601575A RVA=0xB5B000"); }
        }

        [Token(Token = "0x170037E7")]
        protected override bool MainEnvironment
        {
            [Token(Token = "0x601575B")]
            [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "40")]
            get
            {
                // Reimplemented token=0x0601575B nativeRVA=0x746A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return true;
            }
        }

        [Token(Token = "0x170037E8")]
        protected override EStateSwitcher MenuChatBarVisibility
        {
            [Token(Token = "0x601575C")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "42")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601575C token=0x601575C RVA=0x90B070"); }
        }

        [Token(Token = "0x170037E9")]
        protected override EStateSwitcher TaskBarButtonsAvailability
        {
            [Token(Token = "0x601575D")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "43")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601575D token=0x601575D RVA=0x90B070"); }
        }

        [Token(Token = "0x170037EA")]
        protected override EStateSwitcher EnvironmentOverlay
        {
            [Token(Token = "0x601575E")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "48")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601575E token=0x601575E RVA=0x90B070"); }
        }

        [Token(Token = "0x170037EB")]
        public string Login
        {
            [Token(Token = "0x601575F")]
            [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830", Slot = "55")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0601575F nativeRVA=0x722830.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Login__BackingField;
            }
            [Token(Token = "0x6015760")]
            [Address(RVA = "0x722840", Offset = "0x721240", VA = "0x180722840")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015760 token=0x6015760 RVA=0x722840"); }
        }

        [Token(Token = "0x170037EC")]
        public string Password
        {
            [Token(Token = "0x6015761")]
            [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0", Slot = "56")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06015761 nativeRVA=0x6F3AD0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Password__BackingField;
            }
            [Token(Token = "0x6015762")]
            [Address(RVA = "0x7228A0", Offset = "0x7212A0", VA = "0x1807228A0")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015762 token=0x6015762 RVA=0x7228A0"); }
        }

        [Token(Token = "0x170037ED")]
        public bool SavePassword
        {
            [Token(Token = "0x6015763")]
            [Address(RVA = "0xA8CCC0", Offset = "0xA8B6C0", VA = "0x180A8CCC0", Slot = "57")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06015763 nativeRVA=0xA8CCC0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.SavePassword__BackingField;
            }
            [Token(Token = "0x6015764")]
            [Address(RVA = "0xA8CCD0", Offset = "0xA8B6D0", VA = "0x180A8CCD0")]
            [CompilerGenerated]
            set
            {
                // Reimplemented token=0x06015764 nativeRVA=0xA8CCD0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.SavePassword__BackingField = value;
            }
        }

        [Token(Token = "0x170037EE")]
        public QueueScreen QueueScreen
        {
            [Token(Token = "0x6015765")]
            [Address(RVA = "0x14E0370", Offset = "0x14DED70", VA = "0x1814E0370", Slot = "58")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015765 token=0x6015765 RVA=0x14E0370"); }
        }

        [Token(Token = "0x1400044B")]
        public event Action<string, string, bool, Action<string, double>> OnLogin
        {
            [Token(Token = "0x6015756")]
            [Address(RVA = "0x14DFF70", Offset = "0x14DE970", VA = "0x1814DFF70", Slot = "53")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015756 token=0x6015756 RVA=0x14DFF70"); }
            [Token(Token = "0x6015757")]
            [Address(RVA = "0x14E0080", Offset = "0x14DEA80", VA = "0x1814E0080", Slot = "54")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015757 token=0x6015757 RVA=0x14E0080"); }
        }

        [Token(Token = "0x1400044C")]
        public event Action OnRestore
        {
            [Token(Token = "0x6015758")]
            [Address(RVA = "0x14E0190", Offset = "0x14DEB90", VA = "0x1814E0190", Slot = "51")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015758 token=0x6015758 RVA=0x14E0190"); }
            [Token(Token = "0x6015759")]
            [Address(RVA = "0x14E0280", Offset = "0x14DEC80", VA = "0x1814E0280", Slot = "52")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015759 token=0x6015759 RVA=0x14E0280"); }
        }

        [Token(Token = "0x6015766")]
        [Address(RVA = "0x14E03C0", Offset = "0x14DEDC0", VA = "0x1814E03C0")]
        public EftLoginScreenController(string login, string password, bool savePassword)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015766 token=0x6015766 RVA=0x14E03C0");
        }

        [Token(Token = "0x6015767")]
        [Address(RVA = "0x14E04D0", Offset = "0x14DEED0", VA = "0x1814E04D0", Slot = "59")]
        public void LogIn(string login, string password, bool savePassword, Action<string, double> onError)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015767 token=0x6015767 RVA=0x14E04D0");
        }

        [Token(Token = "0x6015768")]
        [Address(RVA = "0x14B8F70", Offset = "0x14B7970", VA = "0x1814B8F70")]
        internal void Restore()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015768 token=0x6015768 RVA=0x14B8F70");
        }

        [Token(Token = "0x6015769")]
        [Address(RVA = "0x14E04F0", Offset = "0x14DEEF0", VA = "0x1814E04F0", Slot = "61")]
        public void SetNextButtonStatus(bool active)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015769 token=0x6015769 RVA=0x14E04F0");
        }
    }

    [Token(Token = "0x6015755")]
    [Address(RVA = "0x14DFF30", Offset = "0x14DE930", VA = "0x1814DFF30")]
    public EftLoginScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015755 token=0x6015755 RVA=0x14DFF30");
    }
}
