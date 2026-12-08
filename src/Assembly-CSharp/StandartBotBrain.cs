// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20003A8")]
public class StandartBotBrain : BotData
{
    [Token(Token = "0x400136E")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private AICoreAgent<BotLogicDecision> Agent__BackingField;

    [Token(Token = "0x400136F")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private BaseBrain BaseBrain__BackingField;

    [Token(Token = "0x4001370")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Action<BaseBrain> m_OnSetStrategy;

    [Token(Token = "0x4001371")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private string GetStateName__BackingField;

    [Token(Token = "0x1700054E")]
    public AICoreAgent<BotLogicDecision> Agent
    {
        [Token(Token = "0x60018CF")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060018CF nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Agent__BackingField;
        }
        [Token(Token = "0x60018D0")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018D0 token=0x60018D0 RVA=0x759C30"); }
    }

    [Token(Token = "0x1700054F")]
    public BaseBrain BaseBrain
    {
        [Token(Token = "0x60018D1")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060018D1 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BaseBrain__BackingField;
        }
        [Token(Token = "0x60018D2")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018D2 token=0x60018D2 RVA=0x710A20"); }
    }

    [Token(Token = "0x17000550")]
    public string GetStateName
    {
        [Token(Token = "0x60018D5")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060018D5 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GetStateName__BackingField;
        }
        [Token(Token = "0x60018D6")]
        [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018D6 token=0x60018D6 RVA=0x7D5EE0"); }
    }

    [Token(Token = "0x17000551")]
    public BotLogicDecision? LastDecision
    {
        [Token(Token = "0x60018D7")]
        [Address(RVA = "0xF25A00", Offset = "0xF24400", VA = "0x180F25A00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018D7 token=0x60018D7 RVA=0xF25A00"); }
    }

    [Token(Token = "0x1400003F")]
    public event Action<BaseBrain> OnSetStrategy
    {
        [Token(Token = "0x60018D3")]
        [Address(RVA = "0xF257E0", Offset = "0xF241E0", VA = "0x180F257E0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018D3 token=0x60018D3 RVA=0xF257E0"); }
        [Token(Token = "0x60018D4")]
        [Address(RVA = "0xF258F0", Offset = "0xF242F0", VA = "0x180F258F0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018D4 token=0x60018D4 RVA=0xF258F0"); }
    }

    [Token(Token = "0x60018D8")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public StandartBotBrain(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018D8 token=0x60018D8 RVA=0x700780");
    }

    [Token(Token = "0x60018D9")]
    [Address(RVA = "0x756AE0", Offset = "0x7554E0", VA = "0x180756AE0")]
    public string GetCustomData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018D9 token=0x60018D9 RVA=0x756AE0");
    }

    [Token(Token = "0x60018DA")]
    [Address(RVA = "0xF25A80", Offset = "0xF24480", VA = "0x180F25A80")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018DA token=0x60018DA RVA=0xF25A80");
    }

    [Token(Token = "0x60018DB")]
    [Address(RVA = "0xF27170", Offset = "0xF25B70", VA = "0x180F27170")]
    public bool IsProblem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018DB token=0x60018DB RVA=0xF27170");
    }

    [Token(Token = "0x60018DC")]
    [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
    public void SetHandlerName(string info)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018DC token=0x60018DC RVA=0x7D5EE0");
    }

    [Token(Token = "0x60018DD")]
    [Address(RVA = "0xF271A0", Offset = "0xF25BA0", VA = "0x180F271A0")]
    public void Deactivate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018DD token=0x60018DD RVA=0xF271A0");
    }

    [Token(Token = "0x60018DE")]
    [Address(RVA = "0xF271D0", Offset = "0xF25BD0", VA = "0x180F271D0")]
    public string ActiveLayerName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018DE token=0x60018DE RVA=0xF271D0");
    }

    [Token(Token = "0x60018DF")]
    [Address(RVA = "0xF271F0", Offset = "0xF25BF0", VA = "0x180F271F0")]
    public string GetLastNode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018DF token=0x60018DF RVA=0xF271F0");
    }

    [Token(Token = "0x60018E0")]
    [Address(RVA = "0xF27270", Offset = "0xF25C70", VA = "0x180F27270")]
    public string GetActiveNodeReason()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018E0 token=0x60018E0 RVA=0xF27270");
    }

    [Token(Token = "0x60018E1")]
    [Address(RVA = "0xF272C0", Offset = "0xF25CC0", VA = "0x180F272C0")]
    public CustomNavigationPoint FindPoint(
        CoverSearchData data,
        Func<CoverSearchData, CustomNavigationPoint> getCoverPointMain2,
        bool checkCurrent
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018E1 token=0x60018E1 RVA=0xF272C0");
    }

    [Token(Token = "0x60018E2")]
    [Address(RVA = "0xF27400", Offset = "0xF25E00", VA = "0x180F27400")]
    public string DebugHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018E2 token=0x60018E2 RVA=0xF27400");
    }

    [Token(Token = "0x60018E3")]
    [Address(RVA = "0xF27510", Offset = "0xF25F10", VA = "0x180F27510")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018E3 token=0x60018E3 RVA=0xF27510");
    }

    [Token(Token = "0x60018E4")]
    [Address(RVA = "0xF27580", Offset = "0xF25F80", VA = "0x180F27580")]
    public int NodeRepeats()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018E4 token=0x60018E4 RVA=0xF27580");
    }

    [Token(Token = "0x60018E5")]
    [Address(RVA = "0xF275C0", Offset = "0xF25FC0", VA = "0x180F275C0")]
    [CompilerGenerated]
    private AICoreNode _003CActivate_003Eb__19_0(BotLogicDecision decision)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018E5 token=0x60018E5 RVA=0xF275C0");
    }
}
