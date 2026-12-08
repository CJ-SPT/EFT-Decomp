// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20007FB")]
public class BotsList
{
    [Token(Token = "0x20007FC")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass18_0
    {
        [Token(Token = "0x4002EDA")]
        [FieldOffset(Offset = "0x10")]
        public EPlayerSide side;

        [Token(Token = "0x60038A8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass18_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038A8 token=0x60038A8 RVA=0x6C2000");
        }

        [Token(Token = "0x60038A9")]
        [Address(RVA = "0x1C87390", Offset = "0x1C85D90", VA = "0x181C87390")]
        internal bool _003CGetOtherSideRule_003Eb__0(BotOwner x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038A9 token=0x60038A9 RVA=0x1C87390");
        }
    }

    [Token(Token = "0x4002ED2")]
    [FieldOffset(Offset = "0x10")]
    private readonly HashSet<BotOwner> _internalStorage;

    [Token(Token = "0x4002ED3")]
    [FieldOffset(Offset = "0x18")]
    private BotsConnections _connections;

    [Token(Token = "0x4002ED4")]
    [FieldOffset(Offset = "0x20")]
    private HashSet<int> _loggedErrors;

    [Token(Token = "0x4002ED5")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Action<BotOwner> m_OnBotAdd;

    [Token(Token = "0x4002ED6")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private Action<BotOwner> m_OnBotRemove;

    [Token(Token = "0x4002ED7")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private Action<Player> m_OnPlayerRemove;

    [Token(Token = "0x4002ED8")]
    [FieldOffset(Offset = "0x40")]
    private List<BotOwner> _botsToAdd;

    [Token(Token = "0x4002ED9")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Stopwatch _botUpdateMeasureSw;

    [Token(Token = "0x1700094C")]
    public int Count
    {
        [Token(Token = "0x6003891")]
        [Address(RVA = "0x1C85BB0", Offset = "0x1C845B0", VA = "0x181C85BB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003891 token=0x6003891 RVA=0x1C85BB0"); }
    }

    [Token(Token = "0x1700094D")]
    public IEnumerable<BotOwner> BotOwners
    {
        [Token(Token = "0x6003898")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003898 token=0x6003898 RVA=0x747140"); }
    }

    [Token(Token = "0x1400007E")]
    public event Action<BotOwner> OnBotAdd
    {
        [Token(Token = "0x6003892")]
        [Address(RVA = "0x1C85C00", Offset = "0x1C84600", VA = "0x181C85C00")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003892 token=0x6003892 RVA=0x1C85C00"); }
        [Token(Token = "0x6003893")]
        [Address(RVA = "0x1C85D10", Offset = "0x1C84710", VA = "0x181C85D10")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003893 token=0x6003893 RVA=0x1C85D10"); }
    }

    [Token(Token = "0x1400007F")]
    public event Action<BotOwner> OnBotRemove
    {
        [Token(Token = "0x6003894")]
        [Address(RVA = "0x1C85E20", Offset = "0x1C84820", VA = "0x181C85E20")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003894 token=0x6003894 RVA=0x1C85E20"); }
        [Token(Token = "0x6003895")]
        [Address(RVA = "0x1C85F30", Offset = "0x1C84930", VA = "0x181C85F30")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003895 token=0x6003895 RVA=0x1C85F30"); }
    }

    [Token(Token = "0x14000080")]
    public event Action<Player> OnPlayerRemove
    {
        [Token(Token = "0x6003896")]
        [Address(RVA = "0x1C86040", Offset = "0x1C84A40", VA = "0x181C86040")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003896 token=0x6003896 RVA=0x1C86040"); }
        [Token(Token = "0x6003897")]
        [Address(RVA = "0x1C86150", Offset = "0x1C84B50", VA = "0x181C86150")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003897 token=0x6003897 RVA=0x1C86150"); }
    }

    [Token(Token = "0x6003899")]
    [Address(RVA = "0x1C86260", Offset = "0x1C84C60", VA = "0x181C86260")]
    public BotsList(BotsConnections connections)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003899 token=0x6003899 RVA=0x1C86260");
    }

    [Token(Token = "0x600389A")]
    [Address(RVA = "0x1C864C0", Offset = "0x1C84EC0", VA = "0x181C864C0")]
    public List<BotOwner> GetListByZone(BotZone zone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600389A token=0x600389A RVA=0x1C864C0");
    }

    [Token(Token = "0x600389B")]
    [Address(RVA = "0x1C866C0", Offset = "0x1C850C0", VA = "0x181C866C0")]
    public IEnumerable<BotOwner> GetOtherSideRule(EPlayerSide side)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600389B token=0x600389B RVA=0x1C866C0");
    }

    [Token(Token = "0x600389C")]
    [Address(RVA = "0x1C86790", Offset = "0x1C85190", VA = "0x181C86790")]
    public void AddFromList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600389C token=0x600389C RVA=0x1C86790");
    }

    [Token(Token = "0x600389D")]
    [Address(RVA = "0x1C869E0", Offset = "0x1C853E0", VA = "0x181C869E0")]
    public void Add(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600389D token=0x600389D RVA=0x1C869E0");
    }

    [Token(Token = "0x600389E")]
    [Address(RVA = "0x1C86A40", Offset = "0x1C85440", VA = "0x181C86A40")]
    public bool Remove(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600389E token=0x600389E RVA=0x1C86A40");
    }

    [Token(Token = "0x600389F")]
    [Address(RVA = "0x1C86B10", Offset = "0x1C85510", VA = "0x181C86B10")]
    public void RemovePlayer(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600389F token=0x600389F RVA=0x1C86B10");
    }

    [Token(Token = "0x60038A0")]
    [Address(RVA = "0x1C86B60", Offset = "0x1C85560", VA = "0x181C86B60")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038A0 token=0x60038A0 RVA=0x1C86B60");
    }

    [Token(Token = "0x60038A1")]
    [Address(RVA = "0x1C86BB0", Offset = "0x1C855B0", VA = "0x181C86BB0")]
    public void CheckActivation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038A1 token=0x60038A1 RVA=0x1C86BB0");
    }

    [Token(Token = "0x60038A2")]
    [Address(RVA = "0x1C86D40", Offset = "0x1C85740", VA = "0x181C86D40")]
    public BotOwner FirstOrDefault()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038A2 token=0x60038A2 RVA=0x1C86D40");
    }

    [Token(Token = "0x60038A3")]
    [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
    public BotsConnections GetConnector()
    {
        // Reimplemented token=0x060038A3 nativeRVA=0x765DD0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._connections;
    }

    [Token(Token = "0x60038A4")]
    [Address(RVA = "0x1C86D80", Offset = "0x1C85780", VA = "0x181C86D80")]
    public void AddPlayer(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038A4 token=0x60038A4 RVA=0x1C86D80");
    }

    [Token(Token = "0x60038A5")]
    [Address(RVA = "0x1C86DD0", Offset = "0x1C857D0", VA = "0x181C86DD0")]
    public void UpdateByUnity()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038A5 token=0x60038A5 RVA=0x1C86DD0");
    }

    [Token(Token = "0x60038A6")]
    [Address(RVA = "0x1C870C0", Offset = "0x1C85AC0", VA = "0x181C870C0")]
    public void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038A6 token=0x60038A6 RVA=0x1C870C0");
    }

    [Token(Token = "0x60038A7")]
    [Address(RVA = "0x1C872E0", Offset = "0x1C85CE0", VA = "0x181C872E0")]
    static BotsList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038A7 token=0x60038A7 RVA=0x1C872E0");
    }
}
