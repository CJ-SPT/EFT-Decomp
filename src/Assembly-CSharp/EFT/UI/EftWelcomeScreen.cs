// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.UI.Screens;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x20037A7")]
public sealed class EftWelcomeScreen : WelcomeScreen<EftWelcomeScreen.EftWelcomeScreenController, EEftScreenType>
{
    [Token(Token = "0x20037A8")]
    public sealed class EftWelcomeScreenController
        : EftSequenceScreenController<EftWelcomeScreenController, WelcomeScreen<EftWelcomeScreenController, EEftScreenType>>,
            IWelcomeScreenController
    {
        [Token(Token = "0x4011E58")]
        [FieldOffset(Offset = "0x60")]
        [CompilerGenerated]
        private readonly ILocalizationLoader LocalizationLoader__BackingField;

        [Token(Token = "0x170037C1")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x6015597")]
            [Address(RVA = "0xB5B940", Offset = "0xB5A340", VA = "0x180B5B940", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015597 token=0x6015597 RVA=0xB5B940"); }
        }

        [Token(Token = "0x170037C2")]
        protected override EStateSwitcher MenuChatBarVisibility
        {
            [Token(Token = "0x6015598")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "42")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015598 token=0x6015598 RVA=0x90B070"); }
        }

        [Token(Token = "0x170037C3")]
        public ILocalizationLoader LocalizationLoader
        {
            [Token(Token = "0x6015599")]
            [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0", Slot = "56")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06015599 nativeRVA=0x7227C0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.LocalizationLoader__BackingField;
            }
        }

        [Token(Token = "0x601559A")]
        [Address(RVA = "0x14BAEA0", Offset = "0x14B98A0", VA = "0x1814BAEA0")]
        public EftWelcomeScreenController(ILocalizationLoader localizationLoader)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601559A token=0x601559A RVA=0x14BAEA0");
        }
    }

    [Token(Token = "0x6015596")]
    [Address(RVA = "0x14BACE0", Offset = "0x14B96E0", VA = "0x1814BACE0")]
    public EftWelcomeScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015596 token=0x6015596 RVA=0x14BACE0");
    }
}
