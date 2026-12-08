// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT;
using EFT.UI.Ragfair;
using Il2CppDummyDll;

namespace ChatShared;

[Serializable]
[Token(Token = "0x2001098")]
public sealed class UpdatableChatMember : IUpdatable<UpdatableChatMember>
{
    [Token(Token = "0x2001099")]
    public class UpdatableChatMemberInfo
    {
        [Token(Token = "0x4006692")]
        [FieldOffset(Offset = "0x10")]
        public string Nickname;

        [Token(Token = "0x4006693")]
        [FieldOffset(Offset = "0x18")]
        public EChatMemberSide Side;

        [Token(Token = "0x4006694")]
        [FieldOffset(Offset = "0x1C")]
        public int Level;

        [Token(Token = "0x4006695")]
        [FieldOffset(Offset = "0x20")]
        public int PrestigeLevel;

        [Token(Token = "0x4006696")]
        [FieldOffset(Offset = "0x24")]
        public EGameMode PrestigeGameMode;

        [Token(Token = "0x4006697")]
        [FieldOffset(Offset = "0x28")]
        public EMemberCategory MemberCategory;

        [Token(Token = "0x4006698")]
        [FieldOffset(Offset = "0x2C")]
        public EMemberCategory SelectedMemberCategory;

        [Token(Token = "0x4006699")]
        [FieldOffset(Offset = "0x30")]
        public bool Ignored;

        [Token(Token = "0x400669A")]
        [FieldOffset(Offset = "0x31")]
        public bool Banned;

        [Token(Token = "0x400669B")]
        [FieldOffset(Offset = "0x32")]
        public bool SteamLinked;

        [Token(Token = "0x170010CB")]
        public bool IsTrader
        {
            [Token(Token = "0x6006E36")]
            [Address(RVA = "0x21A3AF0", Offset = "0x21A24F0", VA = "0x1821A3AF0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E36 token=0x6006E36 RVA=0x21A3AF0"); }
        }

        [Token(Token = "0x6006E37")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public UpdatableChatMemberInfo()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E37 token=0x6006E37 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x400668B")]
    [FieldOffset(Offset = "0x10")]
    private string _id;

    [Token(Token = "0x400668C")]
    [FieldOffset(Offset = "0x18")]
    public string AccountId;

    [Token(Token = "0x400668D")]
    [FieldOffset(Offset = "0x20")]
    private UpdatableChatMemberInfo _info;

    [NonSerialized]
    [Token(Token = "0x400668E")]
    [FieldOffset(Offset = "0x28")]
    public BindableEvent OnIgnoreStatusChanged;

    [NonSerialized]
    [Token(Token = "0x400668F")]
    [FieldOffset(Offset = "0x30")]
    public BindableEvent<bool> OnPlayerBanStatusChanged;

    [NonSerialized]
    [Token(Token = "0x4006690")]
    [FieldOffset(Offset = "0x38")]
    public BindableEvent OnPinStatusChanged;

    [Token(Token = "0x4006691")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private bool Pinned__BackingField;

    [Token(Token = "0x170010C6")]
    public string Id
    {
        [Token(Token = "0x6006E24")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x06006E24 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._id;
        }
    }

    [Token(Token = "0x170010C7")]
    public UpdatableChatMemberInfo Info
    {
        [Token(Token = "0x6006E25")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06006E25 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._info;
        }
    }

    [Token(Token = "0x170010C8")]
    public bool Pinned
    {
        [Token(Token = "0x6006E26")]
        [Address(RVA = "0x756830", Offset = "0x755230", VA = "0x180756830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006E26 nativeRVA=0x756830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Pinned__BackingField;
        }
        [Token(Token = "0x6006E27")]
        [Address(RVA = "0x756840", Offset = "0x755240", VA = "0x180756840")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06006E27 nativeRVA=0x756840.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Pinned__BackingField = value;
        }
    }

    [Token(Token = "0x170010C9")]
    public bool HasNickname
    {
        [Token(Token = "0x6006E28")]
        [Address(RVA = "0x21A2AC0", Offset = "0x21A14C0", VA = "0x1821A2AC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E28 token=0x6006E28 RVA=0x21A2AC0"); }
    }

    [Token(Token = "0x170010CA")]
    public string LocalizedNickname
    {
        [Token(Token = "0x6006E29")]
        [Address(RVA = "0x21A2AF0", Offset = "0x21A14F0", VA = "0x1821A2AF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E29 token=0x6006E29 RVA=0x21A2AF0"); }
    }

    [Token(Token = "0x6006E2A")]
    [Address(RVA = "0x21A2C00", Offset = "0x21A1600", VA = "0x1821A2C00")]
    public static UpdatableChatMember FindOrCreate(string id, Func<string, UpdatableChatMember> constructor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E2A token=0x6006E2A RVA=0x21A2C00");
    }

    [Token(Token = "0x6006E2B")]
    [Address(RVA = "0x21A2D40", Offset = "0x21A1740", VA = "0x1821A2D40")]
    public UpdatableChatMember(string id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E2B token=0x6006E2B RVA=0x21A2D40");
    }

    [Token(Token = "0x6006E2C")]
    [Address(RVA = "0x21A30A0", Offset = "0x21A1AA0", VA = "0x1821A30A0", Slot = "5")]
    public void UpdateFromAnotherItem(UpdatableChatMember other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E2C token=0x6006E2C RVA=0x21A30A0");
    }

    [Token(Token = "0x6006E2D")]
    [Address(RVA = "0x21A32E0", Offset = "0x21A1CE0", VA = "0x1821A32E0")]
    public void UpdateFromChatMember(ChatRoomMember member)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E2D token=0x6006E2D RVA=0x21A32E0");
    }

    [Token(Token = "0x6006E2E")]
    [Address(RVA = "0x21A3740", Offset = "0x21A2140", VA = "0x1821A3740")]
    public void UpdateFromMerchant(Offer.Merchant merchant)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E2E token=0x6006E2E RVA=0x21A3740");
    }

    [Token(Token = "0x6006E2F")]
    [Address(RVA = "0x21A3880", Offset = "0x21A2280", VA = "0x1821A3880")]
    public void UpdateFromTrader(GlobalConfiguration.TraderSettings traderSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E2F token=0x6006E2F RVA=0x21A3880");
    }

    [Token(Token = "0x6006E30")]
    [Address(RVA = "0x21A3960", Offset = "0x21A2360", VA = "0x1821A3960")]
    public void SetIgnoreStatus(bool status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E30 token=0x6006E30 RVA=0x21A3960");
    }

    [Token(Token = "0x6006E31")]
    [Address(RVA = "0x21A39B0", Offset = "0x21A23B0", VA = "0x1821A39B0")]
    public void SetBanStatus(bool status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E31 token=0x6006E31 RVA=0x21A39B0");
    }

    [Token(Token = "0x6006E32")]
    [Address(RVA = "0x21A3A30", Offset = "0x21A2430", VA = "0x1821A3A30")]
    public void SetPinned(bool pinned)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E32 token=0x6006E32 RVA=0x21A3A30");
    }

    [Token(Token = "0x6006E33")]
    [Address(RVA = "0x21A3A60", Offset = "0x21A2460", VA = "0x1821A3A60")]
    public void SetNickname(string nickname)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E33 token=0x6006E33 RVA=0x21A3A60");
    }

    [Token(Token = "0x6006E34")]
    [Address(RVA = "0x21A3AD0", Offset = "0x21A24D0", VA = "0x1821A3AD0")]
    public void SetCategory(EMemberCategory category)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E34 token=0x6006E34 RVA=0x21A3AD0");
    }

    [Token(Token = "0x6006E35")]
    [Address(RVA = "0x197B850", Offset = "0x197A250", VA = "0x18197B850", Slot = "4")]
    public bool Compare(UpdatableChatMember other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E35 token=0x6006E35 RVA=0x197B850");
    }
}
