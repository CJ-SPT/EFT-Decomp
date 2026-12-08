// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003726")]
[CreateAssetMenu(fileName = "ChatSpecialIconSettings", menuName = "EFT/Create ChatSpecialIconSettings object", order = 0)]
public sealed class ChatSpecialIconSettings : ScriptableObject
{
    [Serializable]
    [Token(Token = "0x2003727")]
    public class IconsData
    {
        [Token(Token = "0x4011AB0")]
        [FieldOffset(Offset = "0x10")]
        public string Name;

        [Token(Token = "0x4011AB1")]
        [FieldOffset(Offset = "0x18")]
        public EMemberCategory Category;

        [Token(Token = "0x4011AB2")]
        [FieldOffset(Offset = "0x20")]
        public Sprite IconSprite;

        [Token(Token = "0x4011AB3")]
        [FieldOffset(Offset = "0x28")]
        public Color IconColor;

        [Token(Token = "0x6015225")]
        [Address(RVA = "0x1479390", Offset = "0x1477D90", VA = "0x181479390")]
        public IconsData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015225 token=0x6015225 RVA=0x1479390");
        }
    }

    [Token(Token = "0x2003728")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass9_0
    {
        [Token(Token = "0x4011AB4")]
        [FieldOffset(Offset = "0x10")]
        public EMemberCategory targetCategory;

        [Token(Token = "0x6015226")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass9_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015226 token=0x6015226 RVA=0x6C2000");
        }

        [Token(Token = "0x6015227")]
        [Address(RVA = "0x907DB0", Offset = "0x9067B0", VA = "0x180907DB0")]
        internal bool _003CGetDataByMemberCategory_003Eb__0(IconsData t)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015227 token=0x6015227 RVA=0x907DB0");
        }
    }

    [Token(Token = "0x4011AA8")]
    public const string ASSET_NAME = "ChatSpecialIconSettings";

    [Token(Token = "0x4011AA9")]
    [FieldOffset(Offset = "0x0")]
    private static readonly EMemberCategory[] _memberCategories;

    [Token(Token = "0x4011AAA")]
    [FieldOffset(Offset = "0x18")]
    public EMemberCategory[] Priority;

    [Token(Token = "0x4011AAB")]
    [FieldOffset(Offset = "0x20")]
    public IconsData[] IconsSettings;

    [Token(Token = "0x4011AAC")]
    [FieldOffset(Offset = "0x28")]
    public PrestigeIconsDataDictionary PrestigeIcons;

    [Token(Token = "0x4011AAD")]
    [FieldOffset(Offset = "0x30")]
    public PrestigeIconsDataDictionary PvePrestigeIcons;

    [Token(Token = "0x4011AAE")]
    [FieldOffset(Offset = "0x38")]
    public TMP_SpriteAsset RichTextIcons;

    [Token(Token = "0x4011AAF")]
    [FieldOffset(Offset = "0x40")]
    private readonly SortedList<int, EMemberCategory> _availableFlags;

    [Token(Token = "0x601521F")]
    [Address(RVA = "0x1478A50", Offset = "0x1477450", VA = "0x181478A50")]
    public IconsData GetDataByMemberCategory(EMemberCategory category)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601521F token=0x601521F RVA=0x1478A50");
    }

    [Token(Token = "0x6015220")]
    [Address(RVA = "0x1478DC0", Offset = "0x14777C0", VA = "0x181478DC0")]
    public static int GetAtlasIconId(EMemberCategory category)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015220 token=0x6015220 RVA=0x1478DC0");
    }

    [Token(Token = "0x6015221")]
    [Address(RVA = "0x1478E20", Offset = "0x1477820", VA = "0x181478E20")]
    public PrestigeIconsDataDictionary GetPrestigeIcons(EGameMode gameMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015221 token=0x6015221 RVA=0x1478E20");
    }

    [Token(Token = "0x6015222")]
    [Address(RVA = "0x1478E30", Offset = "0x1477830", VA = "0x181478E30")]
    public PrestigeIconsData GetPrestigeLevelIconData(int prestigeLevel, EGameMode gameMode = EGameMode.Regular)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015222 token=0x6015222 RVA=0x1478E30");
    }

    [Token(Token = "0x6015223")]
    [Address(RVA = "0x1478FC0", Offset = "0x14779C0", VA = "0x181478FC0")]
    public ChatSpecialIconSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015223 token=0x6015223 RVA=0x1478FC0");
    }

    [Token(Token = "0x6015224")]
    [Address(RVA = "0x1479190", Offset = "0x1477B90", VA = "0x181479190")]
    static ChatSpecialIconSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015224 token=0x6015224 RVA=0x1479190");
    }
}
