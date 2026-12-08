// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Bsg.GameSettings.Json;
using Il2CppDummyDll;
using Newtonsoft.Json.Linq;

namespace EFT.Settings.Game;

[Token(Token = "0x20022BE")]
public static class GameSettingsVersions
{
    [Token(Token = "0x20022BF")]
    private sealed class Version1 : VersionJsonSerializer.IVersion
    {
        [Token(Token = "0x17001FD2")]
        private static bool LabAlreadyShown
        {
            [Token(Token = "0x600DEA8")]
            [Address(RVA = "0xC51A30", Offset = "0xC50430", VA = "0x180C51A30")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEA8 token=0x600DEA8 RVA=0xC51A30"); }
        }

        [Token(Token = "0x600DEA7")]
        [Address(RVA = "0xC51560", Offset = "0xC4FF60", VA = "0x180C51560", Slot = "4")]
        public void Upgrade(JObject data)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEA7 token=0x600DEA7 RVA=0xC51560");
        }

        [Token(Token = "0x600DEA9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Version1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEA9 token=0x600DEA9 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x400C7C3")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private static readonly BaseJsonSettingsProvider.IJsonSerializer Serializer__BackingField;

    [Token(Token = "0x17001FD1")]
    public static BaseJsonSettingsProvider.IJsonSerializer Serializer
    {
        [Token(Token = "0x600DEA5")]
        [Address(RVA = "0xC51360", Offset = "0xC4FD60", VA = "0x180C51360")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEA5 token=0x600DEA5 RVA=0xC51360"); }
    }

    [Token(Token = "0x600DEA6")]
    [Address(RVA = "0xC513C0", Offset = "0xC4FDC0", VA = "0x180C513C0")]
    static GameSettingsVersions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEA6 token=0x600DEA6 RVA=0xC513C0");
    }
}
