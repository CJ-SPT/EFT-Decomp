// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using BitPacking;
using EFT.GlobalEvents;
using Il2CppDummyDll;

namespace CommonAssets.Scripts.Cutscenes;

[Token(Token = "0x20015CF")]
[Obfuscation(Exclude = true)]
public class ActivateWeatherConfigEvent : SyncEventFromServer
{
    [Token(Token = "0x4008334")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private string WeatherConfigId__BackingField;

    [Token(Token = "0x17001478")]
    public string WeatherConfigId
    {
        [Token(Token = "0x6008C89")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008C89 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.WeatherConfigId__BackingField;
        }
        [Token(Token = "0x6008C8A")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C8A token=0x6008C8A RVA=0x759C30"); }
    }

    [Token(Token = "0x6008C8B")]
    [Address(RVA = "0x121D1C0", Offset = "0x121BBC0", VA = "0x18121D1C0")]
    public void Invoke(string weatherConfigId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C8B token=0x6008C8B RVA=0x121D1C0");
    }

    [Token(Token = "0x6008C8C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C8C token=0x6008C8C RVA=0x6C2000");
    }

    [Token(Token = "0x6008C8D")]
    [Address(RVA = "0x2463780", Offset = "0x2462180", VA = "0x182463780", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C8D token=0x6008C8D RVA=0x2463780");
    }

    [Token(Token = "0x6008C8E")]
    [Address(RVA = "0x24637E0", Offset = "0x24621E0", VA = "0x1824637E0", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C8E token=0x6008C8E RVA=0x24637E0");
    }

    [Token(Token = "0x6008C8F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ActivateWeatherConfigEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C8F token=0x6008C8F RVA=0x6C2000");
    }
}
