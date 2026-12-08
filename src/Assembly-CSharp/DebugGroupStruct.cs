// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BitPacking;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000239")]
public struct DebugGroupStruct
{
    [Serializable]
    [Token(Token = "0x200023A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4000BAA")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4000BAB")]
        [FieldOffset(Offset = "0x8")]
        public static Func<KeyValuePair<IPlayer, BotGroupEnemyInfo>, bool> _003C_003E9__23_0;

        [Token(Token = "0x6000CB1")]
        [Address(RVA = "0x1FF9270", Offset = "0x1FF7C70", VA = "0x181FF9270")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CB1 token=0x6000CB1 RVA=0x1FF9270");
        }

        [Token(Token = "0x6000CB2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CB2 token=0x6000CB2 RVA=0x6C2000");
        }

        [Token(Token = "0x6000CB3")]
        [Address(RVA = "0x1FF9310", Offset = "0x1FF7D10", VA = "0x181FF9310")]
        internal bool _003C_002Ector_003Eb__23_0(KeyValuePair<IPlayer, BotGroupEnemyInfo> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CB3 token=0x6000CB3 RVA=0x1FF9310");
        }
    }

    [Token(Token = "0x4000B90")]
    private const string DESTROYED_NAME = "<destroyed>";

    [Token(Token = "0x4000B91")]
    [FieldOffset(Offset = "0x0")]
    public static List<string> GroupsNames;

    [Token(Token = "0x4000B92")]
    [FieldOffset(Offset = "0x8")]
    private static readonly Dictionary<char, string> ConvertedLetters;

    [Token(Token = "0x4000B93")]
    [FieldOffset(Offset = "0x0")]
    public EPlayerSide Side;

    [Token(Token = "0x4000B94")]
    [FieldOffset(Offset = "0x8")]
    public string name;

    [Token(Token = "0x4000B95")]
    [FieldOffset(Offset = "0x10")]
    public int Members;

    [Token(Token = "0x4000B96")]
    [FieldOffset(Offset = "0x14")]
    public int Enemies;

    [Token(Token = "0x4000B97")]
    [FieldOffset(Offset = "0x18")]
    public int Warns;

    [Token(Token = "0x4000B98")]
    [FieldOffset(Offset = "0x1C")]
    public int ActiveEnemies;

    [Token(Token = "0x4000B99")]
    [FieldOffset(Offset = "0x20")]
    public int Requests;

    [Token(Token = "0x4000B9A")]
    [FieldOffset(Offset = "0x24")]
    public int DeadBodies;

    [Token(Token = "0x4000B9B")]
    [FieldOffset(Offset = "0x28")]
    public int PlacesForCheckCount;

    [Token(Token = "0x4000B9C")]
    [FieldOffset(Offset = "0x2C")]
    public int DangerArea;

    [Token(Token = "0x4000B9D")]
    [FieldOffset(Offset = "0x30")]
    public int enemiesCount;

    [Token(Token = "0x4000B9E")]
    [FieldOffset(Offset = "0x38")]
    public float[] powers;

    [Token(Token = "0x4000B9F")]
    [FieldOffset(Offset = "0x40")]
    public string[] ids;

    [Token(Token = "0x4000BA0")]
    [FieldOffset(Offset = "0x48")]
    public string[] members;

    [Token(Token = "0x4000BA1")]
    [FieldOffset(Offset = "0x50")]
    public string[] enemies;

    [Token(Token = "0x4000BA2")]
    [FieldOffset(Offset = "0x58")]
    public string[] warns;

    [Token(Token = "0x4000BA3")]
    [FieldOffset(Offset = "0x60")]
    public string[] neutrals;

    [Token(Token = "0x4000BA4")]
    [FieldOffset(Offset = "0x68")]
    public string[] allies;

    [Token(Token = "0x4000BA5")]
    [FieldOffset(Offset = "0x10")]
    private static Dictionary<string, string> _cache;

    [Token(Token = "0x4000BA6")]
    private const int ENEMIES_COUNT = 127;

    [Token(Token = "0x4000BA7")]
    private const int DangerAreaCount = 63;

    [Token(Token = "0x4000BA8")]
    private const int MembersCount = 63;

    [Token(Token = "0x4000BA9")]
    private const int POWER_MAX = 511;

    [Token(Token = "0x6000CA9")]
    [Address(RVA = "0x1FF3E50", Offset = "0x1FF2850", VA = "0x181FF3E50")]
    private static string ConvertToLatin(string source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CA9 token=0x6000CA9 RVA=0x1FF3E50");
    }

    [Token(Token = "0x6000CAA")]
    [Address(RVA = "0x1FF40D0", Offset = "0x1FF2AD0", VA = "0x181FF40D0")]
    public DebugGroupStruct(BotsGroup groupData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CAA token=0x6000CAA RVA=0x1FF40D0");
    }

    [Token(Token = "0x6000CAB")]
    [Address(RVA = "0x1FF5B20", Offset = "0x1FF4520", VA = "0x181FF5B20")]
    private static string GetPlayerName(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CAB token=0x6000CAB RVA=0x1FF5B20");
    }

    [Token(Token = "0x6000CAC")]
    [Address(RVA = "0x1FF5D70", Offset = "0x1FF4770", VA = "0x181FF5D70")]
    public static string ConvertToLatinic(string toConvert)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CAC token=0x6000CAC RVA=0x1FF5D70");
    }

    [Token(Token = "0x6000CAD")]
    [Address(RVA = "0x1FF6110", Offset = "0x1FF4B10", VA = "0x181FF6110")]
    public string MessageInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CAD token=0x6000CAD RVA=0x1FF6110");
    }

    [Token(Token = "0x6000CAE")]
    [Address(RVA = "0x1FF64F0", Offset = "0x1FF4EF0", VA = "0x181FF64F0")]
    public static void Serialize(DebugGroupStruct data, IBitWriterStream stream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CAE token=0x6000CAE RVA=0x1FF64F0");
    }

    [Token(Token = "0x6000CAF")]
    [Address(RVA = "0x1FF6E80", Offset = "0x1FF5880", VA = "0x181FF6E80")]
    public static DebugGroupStruct Deserialize(IBitReaderStream stream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CAF token=0x6000CAF RVA=0x1FF6E80");
    }

    [Token(Token = "0x6000CB0")]
    [Address(RVA = "0x1FF7780", Offset = "0x1FF6180", VA = "0x181FF7780")]
    static DebugGroupStruct()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CB0 token=0x6000CB0 RVA=0x1FF7780");
    }
}
