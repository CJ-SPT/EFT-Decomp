// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001C84")]
public class ProfileInfo
{
    [Serializable]
    [Token(Token = "0x2001C85")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400A704")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400A705")]
        [FieldOffset(Offset = "0x8")]
        public static Predicate<ProfileBan> _003C_003E9__52_0;

        [Token(Token = "0x600BCCC")]
        [Address(RVA = "0x907CF0", Offset = "0x9066F0", VA = "0x180907CF0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCCC token=0x600BCCC RVA=0x907CF0");
        }

        [Token(Token = "0x600BCCD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCCD token=0x600BCCD RVA=0x6C2000");
        }

        [Token(Token = "0x600BCCE")]
        [Address(RVA = "0x907D90", Offset = "0x906790", VA = "0x180907D90")]
        internal bool _003CGetBan_003Eb__52_0(ProfileBan x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCCE token=0x600BCCE RVA=0x907D90");
        }
    }

    [Token(Token = "0x2001C86")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass55_0
    {
        [Token(Token = "0x400A706")]
        [FieldOffset(Offset = "0x10")]
        public EBanType type;

        [Token(Token = "0x600BCCF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass55_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCCF token=0x600BCCF RVA=0x6C2000");
        }

        [Token(Token = "0x600BCD0")]
        [Address(RVA = "0x907DB0", Offset = "0x9067B0", VA = "0x180907DB0")]
        internal bool _003CRemoveBanSilently_003Eb__0(ProfileBan x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCD0 token=0x600BCD0 RVA=0x907DB0");
        }
    }

    [Token(Token = "0x2001C87")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass57_0
    {
        [Token(Token = "0x400A707")]
        [FieldOffset(Offset = "0x10")]
        public ProfileInfo _003C_003E4__this;

        [Token(Token = "0x400A708")]
        [FieldOffset(Offset = "0x18")]
        public ProfileBan ban;

        [Token(Token = "0x600BCD1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass57_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCD1 token=0x600BCD1 RVA=0x6C2000");
        }

        [Token(Token = "0x600BCD2")]
        [Address(RVA = "0x907DD0", Offset = "0x9067D0", VA = "0x180907DD0")]
        internal void _003CSubscribeOnBanExpired_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCD2 token=0x600BCD2 RVA=0x907DD0");
        }
    }

    [Token(Token = "0x400A6E8")]
    [FieldOffset(Offset = "0x10")]
    public string Nickname;

    [Token(Token = "0x400A6E9")]
    [FieldOffset(Offset = "0x18")]
    public double SavageLockTime;

    [Token(Token = "0x400A6EA")]
    [FieldOffset(Offset = "0x20")]
    public EGameMode SelectedPrestigeGameMode;

    [Token(Token = "0x400A6EB")]
    [FieldOffset(Offset = "0x28")]
    public Dictionary<EGameMode, int> PrestigeLevels;

    [Token(Token = "0x400A6EC")]
    [FieldOffset(Offset = "0x30")]
    public string EntryPoint;

    [Token(Token = "0x400A6ED")]
    [FieldOffset(Offset = "0x38")]
    public long NicknameChangeDate;

    [Token(Token = "0x400A6EE")]
    [FieldOffset(Offset = "0x40")]
    public bool GroupInviteRestriction;

    [Token(Token = "0x400A6EF")]
    [FieldOffset(Offset = "0x44")]
    public EMemberCategory SelectedMemberCategory;

    [Token(Token = "0x400A6F0")]
    [FieldOffset(Offset = "0x48")]
    public readonly string MainProfileNickname;

    [Token(Token = "0x400A6F1")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private EPlayerSide Side__BackingField;

    [Token(Token = "0x400A6F2")]
    [FieldOffset(Offset = "0x54")]
    public readonly int RegistrationDate;

    [Token(Token = "0x400A6F3")]
    [FieldOffset(Offset = "0x58")]
    public string GroupId;

    [Token(Token = "0x400A6F4")]
    [FieldOffset(Offset = "0x60")]
    public string TeamId;

    [Token(Token = "0x400A6F5")]
    [FieldOffset(Offset = "0x68")]
    public readonly string GameVersion;

    [Token(Token = "0x400A6F6")]
    [FieldOffset(Offset = "0x70")]
    public readonly EProfileType Type;

    [Token(Token = "0x400A6F7")]
    [FieldOffset(Offset = "0x74")]
    public readonly bool HasCoopExtension;

    [Token(Token = "0x400A6F8")]
    [FieldOffset(Offset = "0x75")]
    public readonly bool HasPveGame;

    [Token(Token = "0x400A6F9")]
    [FieldOffset(Offset = "0x76")]
    public readonly bool LockedMoveCommands;

    [Token(Token = "0x400A6FA")]
    [FieldOffset(Offset = "0x77")]
    public readonly bool IsStreamerModeAvailable;

    [Token(Token = "0x400A6FB")]
    [FieldOffset(Offset = "0x78")]
    public readonly string OperatorAccountId;

    [Token(Token = "0x400A6FC")]
    [FieldOffset(Offset = "0x80")]
    public readonly string[] CandidateAccountIds;

    [Token(Token = "0x400A6FD")]
    [FieldOffset(Offset = "0x88")]
    private readonly List<ProfileBan> _bans;

    [Token(Token = "0x400A6FE")]
    [FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private ProfileSettings Settings__BackingField;

    [Token(Token = "0x400A6FF")]
    [FieldOffset(Offset = "0x98")]
    public readonly EMemberCategory MemberCategory;

    [Token(Token = "0x400A700")]
    [FieldOffset(Offset = "0x9C")]
    private int _experience;

    [Token(Token = "0x400A701")]
    [FieldOffset(Offset = "0xA0")]
    [CompilerGenerated]
    private Action<EBanType> m_OnBanChanged;

    [Token(Token = "0x400A702")]
    [FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private Action<int, int> m_OnExperienceChanged;

    [Token(Token = "0x400A703")]
    [FieldOffset(Offset = "0xB0")]
    [CompilerGenerated]
    private Action<int, int> m_OnLevelChanged;

    [Token(Token = "0x17001C4E")]
    public EPlayerSide Side
    {
        [Token(Token = "0x600BCB2")]
        [Address(RVA = "0x73EC80", Offset = "0x73D680", VA = "0x18073EC80")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600BCB2 nativeRVA=0x73EC80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Side__BackingField;
        }
        [Token(Token = "0x600BCB3")]
        [Address(RVA = "0x8F0E30", Offset = "0x8EF830", VA = "0x1808F0E30")]
        [CompilerGenerated]
        protected set
        {
            // Reimplemented token=0x0600BCB3 nativeRVA=0x8F0E30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Side__BackingField = value;
        }
    }

    [Token(Token = "0x17001C4F")]
    public ProfileSettings Settings
    {
        [Token(Token = "0x600BCB4")]
        [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600BCB4 nativeRVA=0x702D30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Settings__BackingField;
        }
        [Token(Token = "0x600BCB5")]
        [Address(RVA = "0x722A40", Offset = "0x721440", VA = "0x180722A40")]
        [CompilerGenerated]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCB5 token=0x600BCB5 RVA=0x722A40"); }
    }

    [Token(Token = "0x17001C50")]
    public int Experience
    {
        [Token(Token = "0x600BCB6")]
        [Address(RVA = "0x906230", Offset = "0x904C30", VA = "0x180906230")]
        get
        {
            // Reimplemented token=0x0600BCB6 nativeRVA=0x906230.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._experience;
        }
        [Token(Token = "0x600BCB7")]
        [Address(RVA = "0x906240", Offset = "0x904C40", VA = "0x180906240")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCB7 token=0x600BCB7 RVA=0x906240"); }
    }

    [Token(Token = "0x17001C51")]
    public int Level
    {
        [Token(Token = "0x600BCBE")]
        [Address(RVA = "0x9069B0", Offset = "0x9053B0", VA = "0x1809069B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCBE token=0x600BCBE RVA=0x9069B0"); }
    }

    [Token(Token = "0x17001C52")]
    public int SelectedPrestigeLevel
    {
        [Token(Token = "0x600BCC1")]
        [Address(RVA = "0x906A80", Offset = "0x905480", VA = "0x180906A80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCC1 token=0x600BCC1 RVA=0x906A80"); }
    }

    [Token(Token = "0x14000225")]
    public event Action<EBanType> OnBanChanged
    {
        [Token(Token = "0x600BCB8")]
        [Address(RVA = "0x9062F0", Offset = "0x904CF0", VA = "0x1809062F0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCB8 token=0x600BCB8 RVA=0x9062F0"); }
        [Token(Token = "0x600BCB9")]
        [Address(RVA = "0x906410", Offset = "0x904E10", VA = "0x180906410")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCB9 token=0x600BCB9 RVA=0x906410"); }
    }

    [Token(Token = "0x14000226")]
    public event Action<int, int> OnExperienceChanged
    {
        [Token(Token = "0x600BCBA")]
        [Address(RVA = "0x906530", Offset = "0x904F30", VA = "0x180906530")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCBA token=0x600BCBA RVA=0x906530"); }
        [Token(Token = "0x600BCBB")]
        [Address(RVA = "0x906650", Offset = "0x905050", VA = "0x180906650")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCBB token=0x600BCBB RVA=0x906650"); }
    }

    [Token(Token = "0x14000227")]
    public event Action<int, int> OnLevelChanged
    {
        [Token(Token = "0x600BCBC")]
        [Address(RVA = "0x906770", Offset = "0x905170", VA = "0x180906770")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCBC token=0x600BCBC RVA=0x906770"); }
        [Token(Token = "0x600BCBD")]
        [Address(RVA = "0x906890", Offset = "0x905290", VA = "0x180906890")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCBD token=0x600BCBD RVA=0x906890"); }
    }

    [Token(Token = "0x600BCBF")]
    [Address(RVA = "0x9069C0", Offset = "0x9053C0", VA = "0x1809069C0")]
    public int GetPrestigeLevel(EGameMode gameMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCBF token=0x600BCBF RVA=0x9069C0");
    }

    [Token(Token = "0x600BCC0")]
    [Address(RVA = "0x9069D0", Offset = "0x9053D0", VA = "0x1809069D0")]
    public static int GetPrestigeLevel(Dictionary<EGameMode, int> levels, EGameMode gameMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCC0 token=0x600BCC0 RVA=0x9069D0");
    }

    [Token(Token = "0x600BCC2")]
    [Address(RVA = "0x906A90", Offset = "0x905490", VA = "0x180906A90")]
    public ProfileInfo(ProfileInfoDescriptor descriptor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCC2 token=0x600BCC2 RVA=0x906A90");
    }

    [Token(Token = "0x600BCC3")]
    [Address(RVA = "0x9071A0", Offset = "0x905BA0", VA = "0x1809071A0")]
    public static int GetLevel(int experience)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCC3 token=0x600BCC3 RVA=0x9071A0");
    }

    [Token(Token = "0x600BCC4")]
    [Address(RVA = "0x9072C0", Offset = "0x905CC0", VA = "0x1809072C0")]
    public static int GetExperience(int level)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCC4 token=0x600BCC4 RVA=0x9072C0");
    }

    [Token(Token = "0x600BCC5")]
    [Address(RVA = "0x9073E0", Offset = "0x905DE0", VA = "0x1809073E0")]
    public ProfileBan GetBan(EBanType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCC5 token=0x600BCC5 RVA=0x9073E0");
    }

    [Token(Token = "0x600BCC6")]
    [Address(RVA = "0x9076D0", Offset = "0x9060D0", VA = "0x1809076D0")]
    public void AddBan(EBanType type, long dateTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCC6 token=0x600BCC6 RVA=0x9076D0");
    }

    [Token(Token = "0x600BCC7")]
    [Address(RVA = "0x9077F0", Offset = "0x9061F0", VA = "0x1809077F0")]
    public void RemoveBan(EBanType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCC7 token=0x600BCC7 RVA=0x9077F0");
    }

    [Token(Token = "0x600BCC8")]
    [Address(RVA = "0x907840", Offset = "0x906240", VA = "0x180907840")]
    private bool RemoveBanSilently(EBanType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCC8 token=0x600BCC8 RVA=0x907840");
    }

    [Token(Token = "0x600BCC9")]
    [Address(RVA = "0x907940", Offset = "0x906340", VA = "0x180907940")]
    private void RemoveBan(ProfileBan ban)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCC9 token=0x600BCC9 RVA=0x907940");
    }

    [Token(Token = "0x600BCCA")]
    [Address(RVA = "0x907A60", Offset = "0x906460", VA = "0x180907A60")]
    private void SubscribeOnBanExpired(ProfileBan ban)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCCA token=0x600BCCA RVA=0x907A60");
    }

    [Token(Token = "0x600BCCB")]
    [Address(RVA = "0x907CA0", Offset = "0x9066A0", VA = "0x180907CA0")]
    private void BanExpirationHandler(ProfileBan ban)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCCB token=0x600BCCB RVA=0x907CA0");
    }
}
