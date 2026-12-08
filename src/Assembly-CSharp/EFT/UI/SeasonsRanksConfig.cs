// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003A3D")]
[CreateAssetMenu(fileName = "SeasonsRanksConfig", menuName = "Scriptable objects/SeasonsRanksConfig")]
public class SeasonsRanksConfig : ScriptableObject
{
    [Token(Token = "0x4012CE8")]
    public const string RANK_NAME_FORMAT = "Seasons/Ranks/Rank/{0}";

    [Token(Token = "0x4012CE9")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    public Sprite[] RankIcons;

    [Token(Token = "0x4012CEA")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    public Sprite[] RankIconsUI;

    [Token(Token = "0x17003973")]
    public int RanksCount
    {
        [Token(Token = "0x6016456")]
        [Address(RVA = "0xA98AD0", Offset = "0xA974D0", VA = "0x180A98AD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016456 token=0x6016456 RVA=0xA98AD0"); }
    }

    [Token(Token = "0x6016457")]
    [Address(RVA = "0x161A2F0", Offset = "0x1618CF0", VA = "0x18161A2F0")]
    public Sprite GetRankIcon(int rankId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016457 token=0x6016457 RVA=0x161A2F0");
    }

    [Token(Token = "0x6016458")]
    [Address(RVA = "0x161A340", Offset = "0x1618D40", VA = "0x18161A340")]
    public bool TryGetRankUiIcon(int rankId, out Sprite sprite)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016458 token=0x6016458 RVA=0x161A340");
    }

    [Token(Token = "0x6016459")]
    [Address(RVA = "0x161A4B0", Offset = "0x1618EB0", VA = "0x18161A4B0")]
    public Sprite GetRankUiIcon(int rankId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016459 token=0x6016459 RVA=0x161A4B0");
    }

    [Token(Token = "0x601645A")]
    [Address(RVA = "0x161A500", Offset = "0x1618F00", VA = "0x18161A500")]
    public string GetRankName(int rankId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601645A token=0x601645A RVA=0x161A500");
    }

    [Token(Token = "0x601645B")]
    [Address(RVA = "0x9624C0", Offset = "0x960EC0", VA = "0x1809624C0")]
    public SeasonsRanksConfig()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601645B token=0x601645B RVA=0x9624C0");
    }
}
