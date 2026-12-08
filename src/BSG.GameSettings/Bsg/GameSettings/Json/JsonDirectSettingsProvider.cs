// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Threading.Tasks;
using Il2CppDummyDll;
using JetBrains.Annotations;
using Newtonsoft.Json.Linq;

namespace Bsg.GameSettings.Json;

[Token(Token = "0x2000024")]
public sealed class JsonDirectSettingsProvider : BaseJsonSettingsProvider
{
    [Token(Token = "0x4000045")]
    [FieldOffset(Offset = "0x20")]
    private JObject _json;

    [Token(Token = "0x60000AB")]
    [Address(RVA = "0x2634F00", Offset = "0x2633900", VA = "0x182634F00")]
    public JsonDirectSettingsProvider(
        JObject json,
        [NotNull] IJsonSerializer serializer,
        params BaseJsonSettingsProvider[] fallbackProviders
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000AB token=0x60000AB RVA=0x2634F00");
    }

    [Token(Token = "0x60000AC")]
    [Address(RVA = "0x2634F80", Offset = "0x2633980", VA = "0x182634F80")]
    public JsonDirectSettingsProvider(
        string json,
        [NotNull] IJsonSerializer serializer,
        params BaseJsonSettingsProvider[] fallbackProviders
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000AC token=0x60000AC RVA=0x2634F80");
    }

    [Token(Token = "0x60000AD")]
    [Address(RVA = "0x2635010", Offset = "0x2633A10", VA = "0x182635010", Slot = "6")]
    protected override Task<JObject> LoadJson()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000AD token=0x60000AD RVA=0x2635010");
    }

    [Token(Token = "0x60000AE")]
    [Address(RVA = "0x26350B0", Offset = "0x2633AB0", VA = "0x1826350B0", Slot = "7")]
    protected override Task SaveJson(JObject json)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000AE token=0x60000AE RVA=0x26350B0");
    }

    [Token(Token = "0x60000AF")]
    [Address(RVA = "0x26351B0", Offset = "0x2633BB0", VA = "0x1826351B0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000AF token=0x60000AF RVA=0x26351B0");
    }
}
