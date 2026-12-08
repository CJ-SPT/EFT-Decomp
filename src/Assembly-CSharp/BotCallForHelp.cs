// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000399")]
public class BotCallForHelp : BotData
{
    [Token(Token = "0x40012D7")]
    private const float COMPUTE_PATH_LENGTH_PERIOD = 0.35f;

    [Token(Token = "0x40012D8")]
    private const float SAVAGE_CALL_PERIOD = 5f;

    [Token(Token = "0x40012D9")]
    [FieldOffset(Offset = "0x18")]
    private PanicType _originalPanicType;

    [Token(Token = "0x40012DA")]
    [FieldOffset(Offset = "0x1C")]
    private float _pathToEnemyLength;

    [Token(Token = "0x40012DB")]
    [FieldOffset(Offset = "0x20")]
    private float _prevComputePathLengthTime;

    [Token(Token = "0x40012DC")]
    [FieldOffset(Offset = "0x24")]
    private float _lastSavageCallTime;

    [Token(Token = "0x40012DD")]
    [FieldOffset(Offset = "0x28")]
    private bool _savagesCalled;

    [Token(Token = "0x40012DE")]
    [FieldOffset(Offset = "0x30")]
    private EnemyInfo _prevTarget;

    [Token(Token = "0x1700053F")]
    private BotGlobalsBossSettings BossSettings
    {
        [Token(Token = "0x60017D9")]
        [Address(RVA = "0xA6D160", Offset = "0xA6BB60", VA = "0x180A6D160")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017D9 token=0x60017D9 RVA=0xA6D160"); }
    }

    [Token(Token = "0x60017DA")]
    [Address(RVA = "0xDB0030", Offset = "0xDAEA30", VA = "0x180DB0030")]
    public BotCallForHelp(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017DA token=0x60017DA RVA=0xDB0030");
    }

    [Token(Token = "0x60017DB")]
    [Address(RVA = "0xDB0090", Offset = "0xDAEA90", VA = "0x180DB0090")]
    public void FreeSavages(BotOwner target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017DB token=0x60017DB RVA=0xDB0090");
    }

    [Token(Token = "0x60017DC")]
    [Address(RVA = "0xDB04F0", Offset = "0xDAEEF0", VA = "0x180DB04F0")]
    private bool MayFreeSavages()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017DC token=0x60017DC RVA=0xDB04F0");
    }

    [Token(Token = "0x60017DD")]
    [Address(RVA = "0xDB0580", Offset = "0xDAEF80", VA = "0x180DB0580")]
    public bool WantCallForSavages()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017DD token=0x60017DD RVA=0xDB0580");
    }

    [Token(Token = "0x60017DE")]
    [Address(RVA = "0xDB06C0", Offset = "0xDAF0C0", VA = "0x180DB06C0")]
    public void CallForSavages()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017DE token=0x60017DE RVA=0xDB06C0");
    }

    [Token(Token = "0x60017DF")]
    [Address(RVA = "0xDB0A10", Offset = "0xDAF410", VA = "0x180DB0A10")]
    private float PathToEnemyLengthByNavMesh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017DF token=0x60017DF RVA=0xDB0A10");
    }

    [Token(Token = "0x60017E0")]
    [Address(RVA = "0xDB0BE0", Offset = "0xDAF5E0", VA = "0x180DB0BE0")]
    private bool BotMayBeCalled(BotOwner neutral)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017E0 token=0x60017E0 RVA=0xDB0BE0");
    }

    [Token(Token = "0x60017E1")]
    [Address(RVA = "0xDB0F90", Offset = "0xDAF990", VA = "0x180DB0F90")]
    private bool TryCallBot(BotOwner calledBot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017E1 token=0x60017E1 RVA=0xDB0F90");
    }

    [Token(Token = "0x60017E2")]
    [Address(RVA = "0xDB15B0", Offset = "0xDAFFB0", VA = "0x180DB15B0")]
    private void FreeBot(BotOwner neutral)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017E2 token=0x60017E2 RVA=0xDB15B0");
    }
}
