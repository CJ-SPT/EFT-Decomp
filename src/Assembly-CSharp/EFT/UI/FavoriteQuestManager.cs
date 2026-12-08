// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Quests;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x2003ACE")]
public class FavoriteQuestManager
{
    [Token(Token = "0x2003ACF")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass7_0
    {
        [Token(Token = "0x4012F94")]
        [FieldOffset(Offset = "0x10")]
        public string questId;

        [Token(Token = "0x60166E9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass7_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166E9 token=0x60166E9 RVA=0x6C2000");
        }

        [Token(Token = "0x60166EA")]
        [Address(RVA = "0x1657AC0", Offset = "0x16564C0", VA = "0x181657AC0")]
        internal bool _003CIsFavorite_003Eb__0(Quest x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166EA token=0x60166EA RVA=0x1657AC0");
        }
    }

    [Token(Token = "0x4012F91")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action m_OnFavoriteQuestAddedOrRemoved;

    [Token(Token = "0x4012F92")]
    [FieldOffset(Offset = "0x18")]
    private readonly HashSet<string> _favoriteQuests;

    [Token(Token = "0x4012F93")]
    [FieldOffset(Offset = "0x20")]
    private readonly QuestController _questController;

    [Token(Token = "0x14000481")]
    public event Action OnFavoriteQuestAddedOrRemoved
    {
        [Token(Token = "0x60166E4")]
        [Address(RVA = "0x16573A0", Offset = "0x1655DA0", VA = "0x1816573A0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166E4 token=0x60166E4 RVA=0x16573A0"); }
        [Token(Token = "0x60166E5")]
        [Address(RVA = "0x1657490", Offset = "0x1655E90", VA = "0x181657490")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166E5 token=0x60166E5 RVA=0x1657490"); }
    }

    [Token(Token = "0x60166E6")]
    [Address(RVA = "0x1657580", Offset = "0x1655F80", VA = "0x181657580")]
    public FavoriteQuestManager(QuestController questController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166E6 token=0x60166E6 RVA=0x1657580");
    }

    [Token(Token = "0x60166E7")]
    [Address(RVA = "0x16577F0", Offset = "0x16561F0", VA = "0x1816577F0")]
    public void ToggleFavorite(string questId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166E7 token=0x60166E7 RVA=0x16577F0");
    }

    [Token(Token = "0x60166E8")]
    [Address(RVA = "0x1657930", Offset = "0x1656330", VA = "0x181657930")]
    public bool IsFavorite(string questId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166E8 token=0x60166E8 RVA=0x1657930");
    }
}
