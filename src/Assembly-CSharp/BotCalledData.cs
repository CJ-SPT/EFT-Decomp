// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200039A")]
public class BotCalledData : BotData
{
    [Token(Token = "0x40012DF")]
    [FieldOffset(Offset = "0x18")]
    private bool _called;

    [Token(Token = "0x40012E0")]
    [FieldOffset(Offset = "0x20")]
    private BotOwner _caller;

    [Token(Token = "0x40012E1")]
    [FieldOffset(Offset = "0x28")]
    private bool _helpOnlyWithEnemy;

    [Token(Token = "0x40012E2")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private CallEnemyTargetInfo Target__BackingField;

    [Token(Token = "0x17000540")]
    public CallEnemyTargetInfo Target
    {
        [Token(Token = "0x60017E3")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060017E3 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Target__BackingField;
        }
        [Token(Token = "0x60017E4")]
        [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017E4 token=0x60017E4 RVA=0x7D5EE0"); }
    }

    [Token(Token = "0x17000541")]
    public Vector3 CallerPosition
    {
        [Token(Token = "0x60017E5")]
        [Address(RVA = "0xDB1600", Offset = "0xDB0000", VA = "0x180DB1600")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017E5 token=0x60017E5 RVA=0xDB1600"); }
    }

    [Token(Token = "0x17000542")]
    public int TargetEnvId
    {
        [Token(Token = "0x60017E6")]
        [Address(RVA = "0xDB1660", Offset = "0xDB0060", VA = "0x180DB1660")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017E6 token=0x60017E6 RVA=0xDB1660"); }
    }

    [Token(Token = "0x17000543")]
    public bool MayUse
    {
        [Token(Token = "0x60017E7")]
        [Address(RVA = "0xDB1680", Offset = "0xDB0080", VA = "0x180DB1680")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017E7 token=0x60017E7 RVA=0xDB1680"); }
    }

    [Token(Token = "0x17000544")]
    public bool CallerGroupHaveEnemy
    {
        [Token(Token = "0x60017E8")]
        [Address(RVA = "0xDB16D0", Offset = "0xDB00D0", VA = "0x180DB16D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017E8 token=0x60017E8 RVA=0xDB16D0"); }
    }

    [Token(Token = "0x60017E9")]
    [Address(RVA = "0xDB17F0", Offset = "0xDB01F0", VA = "0x180DB17F0")]
    public bool ShouldComeNeartarget()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017E9 token=0x60017E9 RVA=0xDB17F0");
    }

    [Token(Token = "0x60017EA")]
    [Address(RVA = "0xDB1960", Offset = "0xDB0360", VA = "0x180DB1960")]
    public bool TryGetPriorityEnemyPosition(out Vector3 position, out int idEnv)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017EA token=0x60017EA RVA=0xDB1960");
    }

    [Token(Token = "0x60017EB")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public BotCalledData(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017EB token=0x60017EB RVA=0x700780");
    }

    [Token(Token = "0x60017EC")]
    [Address(RVA = "0xDB1C40", Offset = "0xDB0640", VA = "0x180DB1C40")]
    public bool TryCall(CallEnemyTargetInfo trg, BotOwner caller, bool helpOnlyWithEnemy = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017EC token=0x60017EC RVA=0xDB1C40");
    }

    [Token(Token = "0x60017ED")]
    [Address(RVA = "0xDB2390", Offset = "0xDB0D90", VA = "0x180DB2390")]
    private void OnEnemyAdd(IPlayer callerEnemy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017ED token=0x60017ED RVA=0xDB2390");
    }

    [Token(Token = "0x60017EE")]
    [Address(RVA = "0xDB2680", Offset = "0xDB1080", VA = "0x180DB2680")]
    public void SetOff()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017EE token=0x60017EE RVA=0xDB2680");
    }

    [Token(Token = "0x60017EF")]
    [Address(RVA = "0xDB29B0", Offset = "0xDB13B0", VA = "0x180DB29B0")]
    private void OnBotStateChange(EBotState obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017EF token=0x60017EF RVA=0xDB29B0");
    }

    [Token(Token = "0x60017F0")]
    [Address(RVA = "0xDB29C0", Offset = "0xDB13C0", VA = "0x180DB29C0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017F0 token=0x60017F0 RVA=0xDB29C0");
    }
}
