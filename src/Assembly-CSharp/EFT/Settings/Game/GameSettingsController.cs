// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Bsg.GameSettings;
using Il2CppDummyDll;

namespace EFT.Settings.Game;

[Token(Token = "0x20022B1")]
public sealed class GameSettingsController : BaseSettingsController<GameSettingsGroup>
{
    [Token(Token = "0x20022B2")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x400C77A")]
        [FieldOffset(Offset = "0x0")]
        public static Action<string> _003C0_003E__ChangeCulture;

        [Token(Token = "0x400C77B")]
        [FieldOffset(Offset = "0x8")]
        public static Action<SenderHelper.EConnectionType> _003C1_003E__ChangeConnectionType;

        [Token(Token = "0x400C77C")]
        [FieldOffset(Offset = "0x10")]
        public static Action<ENotificationTransportType> _003C2_003E__ChangeNotificationType;

        [Token(Token = "0x400C77D")]
        [FieldOffset(Offset = "0x18")]
        public static Action<bool> _003C3_003E__ChangeProcessAffinity;
    }

    [Token(Token = "0x400C778")]
    private const string STREAMER_NICKNAME = "<Streamer>";

    [Token(Token = "0x400C779")]
    [FieldOffset(Offset = "0x28")]
    private string _streamerProfileId;

    [Token(Token = "0x17001FD0")]
    public bool IsStreamerModeActive
    {
        [Token(Token = "0x600DE91")]
        [Address(RVA = "0xC4ED50", Offset = "0xC4D750", VA = "0x180C4ED50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE91 token=0x600DE91 RVA=0xC4ED50"); }
    }

    [Token(Token = "0x600DE92")]
    [Address(RVA = "0xC4EE20", Offset = "0xC4D820", VA = "0x180C4EE20", Slot = "7")]
    public override GameSettingsGroup SettingsGroupFactory()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE92 token=0x600DE92 RVA=0xC4EE20");
    }

    [Token(Token = "0x600DE93")]
    [Address(RVA = "0xC4EE70", Offset = "0xC4D870", VA = "0x180C4EE70", Slot = "6")]
    protected override void CreateBindings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE93 token=0x600DE93 RVA=0xC4EE70");
    }

    [Token(Token = "0x600DE94")]
    [Address(RVA = "0xC4F4C0", Offset = "0xC4DEC0", VA = "0x180C4F4C0")]
    public void SetLocalProfile(Profile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE94 token=0x600DE94 RVA=0xC4F4C0");
    }

    [Token(Token = "0x600DE95")]
    [Address(RVA = "0xC4F740", Offset = "0xC4E140", VA = "0x180C4F740")]
    public bool IsLocalStreamer(string profileId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE95 token=0x600DE95 RVA=0xC4F740");
    }

    [Token(Token = "0x600DE96")]
    [Address(RVA = "0xC4F7C0", Offset = "0xC4E1C0", VA = "0x180C4F7C0")]
    public string GetCorrectedProfileNickname(string id, string originalNickname)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE96 token=0x600DE96 RVA=0xC4F7C0");
    }

    [Token(Token = "0x600DE97")]
    [Address(RVA = "0xC4F870", Offset = "0xC4E270", VA = "0x180C4F870")]
    public string GetCorrectedLocalNickname(string originalNickname)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE97 token=0x600DE97 RVA=0xC4F870");
    }

    [Token(Token = "0x600DE98")]
    [Address(RVA = "0xC4F940", Offset = "0xC4E340", VA = "0x180C4F940")]
    private static void ChangeNotificationType(ENotificationTransportType value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE98 token=0x600DE98 RVA=0xC4F940");
    }

    [Token(Token = "0x600DE99")]
    [Address(RVA = "0xC4FA60", Offset = "0xC4E460", VA = "0x180C4FA60")]
    private static void ChangeConnectionType(SenderHelper.EConnectionType value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE99 token=0x600DE99 RVA=0xC4FA60");
    }

    [Token(Token = "0x600DE9A")]
    [Address(RVA = "0xC4FB00", Offset = "0xC4E500", VA = "0x180C4FB00")]
    private static void ChangeCulture(string value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE9A token=0x600DE9A RVA=0xC4FB00");
    }

    [Token(Token = "0x600DE9B")]
    [Address(RVA = "0xC4FBA0", Offset = "0xC4E5A0", VA = "0x180C4FBA0")]
    private static void ChangeProcessAffinity(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE9B token=0x600DE9B RVA=0xC4FBA0");
    }

    [Token(Token = "0x600DE9C")]
    [Address(RVA = "0xC4FBB0", Offset = "0xC4E5B0", VA = "0x180C4FBB0")]
    private void ChangeStreamerModeEnabled(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE9C token=0x600DE9C RVA=0xC4FBB0");
    }

    [Token(Token = "0x600DE9D")]
    [Address(RVA = "0xC4FC60", Offset = "0xC4E660", VA = "0x180C4FC60")]
    public GameSettingsController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE9D token=0x600DE9D RVA=0xC4FC60");
    }
}
