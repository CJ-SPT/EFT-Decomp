// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using JetBrains.Annotations;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Bsg.GameSettings.Json;

[Token(Token = "0x2000022")]
public sealed class VersionJsonSerializer : BaseJsonSettingsProvider.IJsonSerializer
{
    [Token(Token = "0x2000023")]
    public interface IVersion
    {
        [Token(Token = "0x60000AA")]
        void Upgrade(JObject data);
    }

    [Token(Token = "0x4000040")]
    public const string VERSION_KEY = "Version";

    [Token(Token = "0x4000041")]
    [FieldOffset(Offset = "0x10")]
    private readonly uint _currentVersion;

    [Token(Token = "0x4000042")]
    [FieldOffset(Offset = "0x18")]
    private readonly IVersion[] _versions;

    [Token(Token = "0x4000043")]
    [FieldOffset(Offset = "0x20")]
    private readonly JProperty _versionProperty;

    [Token(Token = "0x4000044")]
    [FieldOffset(Offset = "0x28")]
    private readonly JsonSerializer _jsonSerializer;

    [Token(Token = "0x60000A6")]
    [Address(RVA = "0x2634A70", Offset = "0x2633470", VA = "0x182634A70")]
    public VersionJsonSerializer([CanBeNull] JsonSerializerSettings serializerSettings, params IVersion[] versions)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000A6 token=0x60000A6 RVA=0x2634A70");
    }

    [Token(Token = "0x60000A7")]
    public T Populate<T>(JObject json, T item, out bool needReSave)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000A7 token=0x60000A7 RVA=unavailable");
    }

    [Token(Token = "0x60000A8")]
    public JObject PrepareToSave<T>(T item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000A8 token=0x60000A8 RVA=unavailable");
    }

    [Token(Token = "0x60000A9")]
    [Address(RVA = "0x2634C40", Offset = "0x2633640", VA = "0x182634C40")]
    private bool TryToUpgradeJson([NotNull] JObject json)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000A9 token=0x60000A9 RVA=0x2634C40");
    }
}
