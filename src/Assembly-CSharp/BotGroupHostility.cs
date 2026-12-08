// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200062D")]
public class BotGroupHostility
{
    [Token(Token = "0x40022D8")]
    [FieldOffset(Offset = "0x10")]
    private BotHostilityService _botHostilityService;

    [Token(Token = "0x40022D9")]
    [FieldOffset(Offset = "0x18")]
    private readonly BotsGroup OwnedGroup;

    [Token(Token = "0x40022DA")]
    [FieldOffset(Offset = "0x20")]
    public Dictionary<IPlayer, BotGroupEnemyInfo> Enemies;

    [Token(Token = "0x40022DB")]
    [FieldOffset(Offset = "0x28")]
    public Dictionary<IPlayer, BotGroupEnemyInfo> Warns;

    [Token(Token = "0x40022DC")]
    [FieldOffset(Offset = "0x30")]
    public Dictionary<IPlayer, BotGroupEnemyInfo> Neutrals;

    [Token(Token = "0x40022DD")]
    [FieldOffset(Offset = "0x38")]
    public Dictionary<IPlayer, BotGroupEnemyInfo> Allies;

    [Token(Token = "0x40022DE")]
    [FieldOffset(Offset = "0x40")]
    public List<IPlayer> Dead;

    [Token(Token = "0x40022DF")]
    [FieldOffset(Offset = "0x48")]
    public Dictionary<int, BotHostilityStatus> LastHostilityStatus;

    [Token(Token = "0x40022E0")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private BotGroupInnerHostilityData InnerHostilityData__BackingField;

    [Token(Token = "0x40022E1")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private Action<IPlayer> m_OnAddNeutral;

    [Token(Token = "0x40022E2")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private Action<IPlayer> m_OnEnemyAdd;

    [Token(Token = "0x40022E3")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private Action<IPlayer> m_OnEnemyRemove;

    [Token(Token = "0x170007E2")]
    public BotGroupInnerHostilityData InnerHostilityData
    {
        [Token(Token = "0x6002F70")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002F70 nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InnerHostilityData__BackingField;
        }
        [Token(Token = "0x6002F71")]
        [Address(RVA = "0x7226F0", Offset = "0x7210F0", VA = "0x1807226F0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F71 token=0x6002F71 RVA=0x7226F0"); }
    }

    [Token(Token = "0x1400006A")]
    public event Action<IPlayer> OnAddNeutral
    {
        [Token(Token = "0x6002F72")]
        [Address(RVA = "0x1BA4C00", Offset = "0x1BA3600", VA = "0x181BA4C00")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F72 token=0x6002F72 RVA=0x1BA4C00"); }
        [Token(Token = "0x6002F73")]
        [Address(RVA = "0x1BA4D10", Offset = "0x1BA3710", VA = "0x181BA4D10")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F73 token=0x6002F73 RVA=0x1BA4D10"); }
    }

    [Token(Token = "0x1400006B")]
    public event Action<IPlayer> OnEnemyAdd
    {
        [Token(Token = "0x6002F74")]
        [Address(RVA = "0x1BA4E20", Offset = "0x1BA3820", VA = "0x181BA4E20")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F74 token=0x6002F74 RVA=0x1BA4E20"); }
        [Token(Token = "0x6002F75")]
        [Address(RVA = "0x1BA4F30", Offset = "0x1BA3930", VA = "0x181BA4F30")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F75 token=0x6002F75 RVA=0x1BA4F30"); }
    }

    [Token(Token = "0x1400006C")]
    public event Action<IPlayer> OnEnemyRemove
    {
        [Token(Token = "0x6002F76")]
        [Address(RVA = "0x1BA5040", Offset = "0x1BA3A40", VA = "0x181BA5040")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F76 token=0x6002F76 RVA=0x1BA5040"); }
        [Token(Token = "0x6002F77")]
        [Address(RVA = "0x1BA5150", Offset = "0x1BA3B50", VA = "0x181BA5150")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F77 token=0x6002F77 RVA=0x1BA5150"); }
    }

    [Token(Token = "0x6002F78")]
    [Address(RVA = "0x1BA5260", Offset = "0x1BA3C60", VA = "0x181BA5260")]
    public BotGroupHostility(
        BotsGroup group,
        BotOwner initialBot,
        AdditionalHostilitySettings[] backendAdditionalHostilitySettings,
        BotsController botsController
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F78 token=0x6002F78 RVA=0x1BA5260");
    }

    [Token(Token = "0x6002F79")]
    [Address(RVA = "0x1BA5810", Offset = "0x1BA4210", VA = "0x181BA5810")]
    private void OwnedGroupCalcActionNextFrame()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F79 token=0x6002F79 RVA=0x1BA5810");
    }

    [Token(Token = "0x6002F7A")]
    [Address(RVA = "0x1BA5A40", Offset = "0x1BA4440", VA = "0x181BA5A40")]
    public void UpdateHostilityStatusForAllPlayers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F7A token=0x6002F7A RVA=0x1BA5A40");
    }

    [Token(Token = "0x6002F7B")]
    [Address(RVA = "0x1BA6290", Offset = "0x1BA4C90", VA = "0x181BA6290")]
    private void LogChanceHostilityStatusLog(IPlayer player, BotHostilityStatus newStatus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F7B token=0x6002F7B RVA=0x1BA6290");
    }

    [Token(Token = "0x6002F7C")]
    [Address(RVA = "0x1BA65D0", Offset = "0x1BA4FD0", VA = "0x181BA65D0")]
    private bool UpdatePlayerHostilityCollection(IPlayer player, HostilityEvaluationResult status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F7C token=0x6002F7C RVA=0x1BA65D0");
    }

    [Token(Token = "0x6002F7D")]
    [Address(RVA = "0x1BA70C0", Offset = "0x1BA5AC0", VA = "0x181BA70C0")]
    private bool NeutralsToAdd(IPlayer player, BotGroupEnemyInfo info, ENeutralAddReason reason)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F7D token=0x6002F7D RVA=0x1BA70C0");
    }

    [Token(Token = "0x6002F7E")]
    [Address(RVA = "0x1BA75E0", Offset = "0x1BA5FE0", VA = "0x181BA75E0")]
    private bool IsOwnedGroupMember(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F7E token=0x6002F7E RVA=0x1BA75E0");
    }

    [Token(Token = "0x6002F7F")]
    [Address(RVA = "0x14E0880", Offset = "0x14DF280", VA = "0x1814E0880")]
    private void AddNeutralAction(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F7F token=0x6002F7F RVA=0x14E0880");
    }

    [Token(Token = "0x6002F80")]
    [Address(RVA = "0x1BA7700", Offset = "0x1BA6100", VA = "0x181BA7700")]
    private void AddEnemyAction(IPlayer player, BotGroupEnemyInfo info)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F80 token=0x6002F80 RVA=0x1BA7700");
    }

    [Token(Token = "0x6002F81")]
    [Address(RVA = "0x1BA7A70", Offset = "0x1BA6470", VA = "0x181BA7A70")]
    private void RemoveEnemyAction(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F81 token=0x6002F81 RVA=0x1BA7A70");
    }

    [Token(Token = "0x6002F82")]
    [Address(RVA = "0x1BA7C60", Offset = "0x1BA6660", VA = "0x181BA7C60")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F82 token=0x6002F82 RVA=0x1BA7C60");
    }
}
