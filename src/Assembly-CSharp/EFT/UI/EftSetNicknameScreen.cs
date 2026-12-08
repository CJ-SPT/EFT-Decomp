// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InputSystem;
using EFT.UI.Screens;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x20037A5")]
public sealed class EftSetNicknameScreen : SetNicknameScreen<EftSetNicknameScreen.EftSetNicknameScreenController, EEftScreenType>
{
    [Token(Token = "0x20037A6")]
    public sealed class EftSetNicknameScreenController
        : EftSequenceScreenController<EftSetNicknameScreenController, SetNicknameScreen<EftSetNicknameScreenController, EEftScreenType>>,
            ISetNicknameScreenController
    {
        [Token(Token = "0x4011E55")]
        [FieldOffset(Offset = "0x60")]
        [CompilerGenerated]
        private Action<string> m_OnNickNameSubmitted;

        [Token(Token = "0x4011E56")]
        [FieldOffset(Offset = "0x68")]
        [CompilerGenerated]
        private Action<ENicknameError> m_OnNicknameError;

        [Token(Token = "0x4011E57")]
        [FieldOffset(Offset = "0x70")]
        [CompilerGenerated]
        private readonly string ReservedNickname__BackingField;

        [Token(Token = "0x170037BE")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x601558C")]
            [Address(RVA = "0xB5BA30", Offset = "0xB5A430", VA = "0x180B5BA30", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601558C token=0x601558C RVA=0xB5BA30"); }
        }

        [Token(Token = "0x170037BF")]
        public string ReservedNickname
        {
            [Token(Token = "0x6015591")]
            [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0", Slot = "58")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06015591 nativeRVA=0x6F3AD0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.ReservedNickname__BackingField;
            }
        }

        [Token(Token = "0x170037C0")]
        protected override EStateSwitcher MenuChatBarVisibility
        {
            [Token(Token = "0x6015592")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "42")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015592 token=0x6015592 RVA=0x90B070"); }
        }

        [Token(Token = "0x1400043D")]
        public event Action<string> OnNickNameSubmitted
        {
            [Token(Token = "0x601558D")]
            [Address(RVA = "0x14BA810", Offset = "0x14B9210", VA = "0x1814BA810", Slot = "54")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601558D token=0x601558D RVA=0x14BA810"); }
            [Token(Token = "0x601558E")]
            [Address(RVA = "0x14BA920", Offset = "0x14B9320", VA = "0x1814BA920", Slot = "55")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601558E token=0x601558E RVA=0x14BA920"); }
        }

        [Token(Token = "0x1400043E")]
        public event Action<ENicknameError> OnNicknameError
        {
            [Token(Token = "0x601558F")]
            [Address(RVA = "0x14BAA30", Offset = "0x14B9430", VA = "0x1814BAA30", Slot = "56")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601558F token=0x601558F RVA=0x14BAA30"); }
            [Token(Token = "0x6015590")]
            [Address(RVA = "0x14BAB40", Offset = "0x14B9540", VA = "0x1814BAB40", Slot = "57")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015590 token=0x6015590 RVA=0x14BAB40"); }
        }

        [Token(Token = "0x6015593")]
        [Address(RVA = "0x14BAC50", Offset = "0x14B9650", VA = "0x1814BAC50")]
        public EftSetNicknameScreenController(string reservedNickname)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015593 token=0x6015593 RVA=0x14BAC50");
        }

        [Token(Token = "0x6015594")]
        [Address(RVA = "0xD31900", Offset = "0xD30300", VA = "0x180D31900", Slot = "59")]
        public void SubmitNickname(string nickname)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015594 token=0x6015594 RVA=0xD31900");
        }

        [Token(Token = "0x6015595")]
        [Address(RVA = "0x14B8F50", Offset = "0x14B7950", VA = "0x1814B8F50", Slot = "60")]
        public void ShowNicknameError(ENicknameError error)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015595 token=0x6015595 RVA=0x14B8F50");
        }
    }

    [Token(Token = "0x6015589")]
    [Address(RVA = "0x14BA630", Offset = "0x14B9030", VA = "0x1814BA630")]
    private void Accept()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015589 token=0x6015589 RVA=0x14BA630");
    }

    [Token(Token = "0x601558A")]
    [Address(RVA = "0x14BA6C0", Offset = "0x14B90C0", VA = "0x1814BA6C0", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601558A token=0x601558A RVA=0x14BA6C0");
    }

    [Token(Token = "0x601558B")]
    [Address(RVA = "0x14BA7D0", Offset = "0x14B91D0", VA = "0x1814BA7D0")]
    public EftSetNicknameScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601558B token=0x601558B RVA=0x14BA7D0");
    }
}
