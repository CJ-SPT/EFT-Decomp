// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x20017F6")]
public class DailyZoneData
{
    [Token(Token = "0x20017F7")]
    public enum EQuestZoneType
    {
        [Token(Token = "0x4009008")]
        Kill,

        [Token(Token = "0x4009009")]
        Hide,

        [Token(Token = "0x400900A")]
        Mark,
    }

    [Token(Token = "0x4009002")]
    private const string DAILY_ZONE_PREFIX = "dl_";

    [Token(Token = "0x4009003")]
    private const char SEPARATOR = '_';

    [Token(Token = "0x4009004")]
    [FieldOffset(Offset = "0x10")]
    public string Name;

    [Token(Token = "0x4009005")]
    [FieldOffset(Offset = "0x18")]
    public string Location;

    [Token(Token = "0x4009006")]
    [FieldOffset(Offset = "0x20")]
    public EQuestZoneType ZoneType;

    [Token(Token = "0x60099C7")]
    [Address(RVA = "0x2536D20", Offset = "0x2535720", VA = "0x182536D20")]
    public static bool IsDailyQuestZone(string zoneName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099C7 token=0x60099C7 RVA=0x2536D20");
    }

    [Token(Token = "0x60099C8")]
    [Address(RVA = "0x2536DB0", Offset = "0x25357B0", VA = "0x182536DB0")]
    public DailyZoneData(string zoneName, string locationId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099C8 token=0x60099C8 RVA=0x2536DB0");
    }

    [Token(Token = "0x60099C9")]
    [Address(RVA = "0x2536F50", Offset = "0x2535950", VA = "0x182536F50")]
    private EQuestZoneType GetZoneType(string typePartOfName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099C9 token=0x60099C9 RVA=0x2536F50");
    }
}
