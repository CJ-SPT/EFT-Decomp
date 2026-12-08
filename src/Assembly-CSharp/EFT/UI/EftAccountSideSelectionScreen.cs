// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.UI.Screens;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x200379F")]
public sealed class EftAccountSideSelectionScreen
    : AccountSideSelectionScreen<EftAccountSideSelectionScreen.EftAccountSideSelectionScreenController, EEftScreenType>
{
    [Token(Token = "0x20037A0")]
    public sealed class EftAccountSideSelectionScreenController
        : EftSequenceScreenController<
            EftAccountSideSelectionScreenController,
            AccountSideSelectionScreen<EftAccountSideSelectionScreenController, EEftScreenType>
        >,
            ISideSelectionScreenController
    {
        [Token(Token = "0x4011E3B")]
        [FieldOffset(Offset = "0x60")]
        [CompilerGenerated]
        private Action m_OnBackRequested;

        [Token(Token = "0x4011E3C")]
        [FieldOffset(Offset = "0x68")]
        [CompilerGenerated]
        private Action<string> m_OnNickNameSubmitted;

        [Token(Token = "0x4011E3D")]
        [FieldOffset(Offset = "0x70")]
        [CompilerGenerated]
        private Action<ENicknameError> m_OnNicknameError;

        [Token(Token = "0x4011E3E")]
        [FieldOffset(Offset = "0x78")]
        [CompilerGenerated]
        private readonly Profile BearProfile__BackingField;

        [Token(Token = "0x4011E3F")]
        [FieldOffset(Offset = "0x80")]
        [CompilerGenerated]
        private readonly Profile UsecProfile__BackingField;

        [Token(Token = "0x4011E40")]
        [FieldOffset(Offset = "0x88")]
        [CompilerGenerated]
        private readonly IClientSession Session__BackingField;

        [Token(Token = "0x4011E41")]
        [FieldOffset(Offset = "0x90")]
        [CompilerGenerated]
        private readonly bool CanCancel__BackingField;

        [Token(Token = "0x4011E42")]
        [FieldOffset(Offset = "0x98")]
        [CompilerGenerated]
        private readonly string ReservedNickname__BackingField;

        [Token(Token = "0x4011E43")]
        [FieldOffset(Offset = "0xA0")]
        [CompilerGenerated]
        private readonly CreateProfileOperation.PreliminaryProfileData ProfileData__BackingField;

        [Token(Token = "0x170037B0")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x601555D")]
            [Address(RVA = "0xB5BC10", Offset = "0xB5A610", VA = "0x180B5BC10", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601555D token=0x601555D RVA=0xB5BC10"); }
        }

        [Token(Token = "0x170037B1")]
        public Profile BearProfile
        {
            [Token(Token = "0x6015566")]
            [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900", Slot = "64")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06015566 nativeRVA=0x722900.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.BearProfile__BackingField;
            }
        }

        [Token(Token = "0x170037B2")]
        public Profile UsecProfile
        {
            [Token(Token = "0x6015567")]
            [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60", Slot = "65")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06015567 nativeRVA=0x702D60.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.UsecProfile__BackingField;
            }
        }

        [Token(Token = "0x170037B3")]
        public IClientSession Session
        {
            [Token(Token = "0x6015568")]
            [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0", Slot = "67")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06015568 nativeRVA=0x7229D0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Session__BackingField;
            }
        }

        [Token(Token = "0x170037B4")]
        public bool CanCancel
        {
            [Token(Token = "0x6015569")]
            [Address(RVA = "0xD53260", Offset = "0xD51C60", VA = "0x180D53260", Slot = "68")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06015569 nativeRVA=0xD53260.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.CanCancel__BackingField;
            }
        }

        [Token(Token = "0x170037B5")]
        public string ReservedNickname
        {
            [Token(Token = "0x601556A")]
            [Address(RVA = "0x702D40", Offset = "0x701740", VA = "0x180702D40", Slot = "69")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0601556A nativeRVA=0x702D40.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.ReservedNickname__BackingField;
            }
        }

        [Token(Token = "0x170037B6")]
        protected override EStateSwitcher MenuChatBarVisibility
        {
            [Token(Token = "0x601556B")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "42")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601556B token=0x601556B RVA=0x90B070"); }
        }

        [Token(Token = "0x170037B7")]
        public CreateProfileOperation.PreliminaryProfileData ProfileData
        {
            [Token(Token = "0x601556C")]
            [Address(RVA = "0x702D50", Offset = "0x701750", VA = "0x180702D50", Slot = "66")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0601556C nativeRVA=0x702D50.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.ProfileData__BackingField;
            }
        }

        [Token(Token = "0x14000438")]
        public new event Action Closed
        {
            [Token(Token = "0x601555E")]
            [Address(RVA = "0x14B8670", Offset = "0x14B7070", VA = "0x1814B8670", Slot = "54")]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601555E token=0x601555E RVA=0x14B8670"); }
            [Token(Token = "0x601555F")]
            [Address(RVA = "0x14B86C0", Offset = "0x14B70C0", VA = "0x1814B86C0", Slot = "55")]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601555F token=0x601555F RVA=0x14B86C0"); }
        }

        [Token(Token = "0x14000439")]
        public event Action OnBackRequested
        {
            [Token(Token = "0x6015560")]
            [Address(RVA = "0x14B8710", Offset = "0x14B7110", VA = "0x1814B8710", Slot = "56")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015560 token=0x6015560 RVA=0x14B8710"); }
            [Token(Token = "0x6015561")]
            [Address(RVA = "0x14B8800", Offset = "0x14B7200", VA = "0x1814B8800", Slot = "57")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015561 token=0x6015561 RVA=0x14B8800"); }
        }

        [Token(Token = "0x1400043A")]
        public event Action<string> OnNickNameSubmitted
        {
            [Token(Token = "0x6015562")]
            [Address(RVA = "0x14B88F0", Offset = "0x14B72F0", VA = "0x1814B88F0", Slot = "58")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015562 token=0x6015562 RVA=0x14B88F0"); }
            [Token(Token = "0x6015563")]
            [Address(RVA = "0x14B8A00", Offset = "0x14B7400", VA = "0x1814B8A00", Slot = "59")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015563 token=0x6015563 RVA=0x14B8A00"); }
        }

        [Token(Token = "0x1400043B")]
        public event Action<ENicknameError> OnNicknameError
        {
            [Token(Token = "0x6015564")]
            [Address(RVA = "0x14B8B10", Offset = "0x14B7510", VA = "0x1814B8B10", Slot = "60")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015564 token=0x6015564 RVA=0x14B8B10"); }
            [Token(Token = "0x6015565")]
            [Address(RVA = "0x14B8C20", Offset = "0x14B7620", VA = "0x1814B8C20", Slot = "61")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015565 token=0x6015565 RVA=0x14B8C20"); }
        }

        [Token(Token = "0x601556D")]
        [Address(RVA = "0x14B8D30", Offset = "0x14B7730", VA = "0x1814B8D30")]
        public EftAccountSideSelectionScreenController(
            Profile bearProfile,
            Profile usecProfile,
            CreateProfileOperation.PreliminaryProfileData profileData,
            IClientSession session,
            bool canCancel,
            string reservedNickname
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601556D token=0x601556D RVA=0x14B8D30");
        }

        [Token(Token = "0x601556E")]
        [Address(RVA = "0x14B8F50", Offset = "0x14B7950", VA = "0x1814B8F50", Slot = "73")]
        public void SubmitNickname(string nickname)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601556E token=0x601556E RVA=0x14B8F50");
        }

        [Token(Token = "0x601556F")]
        [Address(RVA = "0x14B8F70", Offset = "0x14B7970", VA = "0x1814B8F70", Slot = "72")]
        public void BackRequested()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601556F token=0x601556F RVA=0x14B8F70");
        }

        [Token(Token = "0x6015570")]
        [Address(RVA = "0xD31960", Offset = "0xD30360", VA = "0x180D31960", Slot = "74")]
        public void ShowNicknameError(ENicknameError error)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015570 token=0x6015570 RVA=0xD31960");
        }
    }

    [Token(Token = "0x601555C")]
    [Address(RVA = "0x14B8580", Offset = "0x14B6F80", VA = "0x1814B8580")]
    public EftAccountSideSelectionScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601555C token=0x601555C RVA=0x14B8580");
    }
}
