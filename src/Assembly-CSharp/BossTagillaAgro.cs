// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20002F6")]
public class BossTagillaAgro : BossTagilla
{
    [Token(Token = "0x4000F6D")]
    private const string AGRO_HELPERS_EVENT = "AGRO_HELPERS_EVENT";

    [Token(Token = "0x4000F6E")]
    private const string MASS_HELPERS_EVENT = "MASS_HELPERS_EVENT";

    [Token(Token = "0x4000F6F")]
    [FieldOffset(Offset = "0x48")]
    private float PERIOD_TO_CALL;

    [Token(Token = "0x4000F70")]
    [FieldOffset(Offset = "0x4C")]
    private int _calledTimes;

    [Token(Token = "0x4000F71")]
    [FieldOffset(Offset = "0x50")]
    private AIPeriodAction _periodCheckHelpersTime;

    [Token(Token = "0x4000F72")]
    [FieldOffset(Offset = "0x58")]
    private AIPeriodAction _periodCheckHelpersMany;

    [Token(Token = "0x4000F73")]
    [FieldOffset(Offset = "0x60")]
    private List<AIMinePoint> _listOfPrewarms;

    [Token(Token = "0x4000F74")]
    private const int _ENEMIES_TO_SPAWN = 3;

    [Token(Token = "0x4000F75")]
    private const int MAX_PREWARERPLANTED = 10;

    [Token(Token = "0x4000F76")]
    private const float SDIST_PREWARM = 225f;

    [Token(Token = "0x4000F77")]
    public const float SDIST_SAFE_PREWARM = 16f;

    [Token(Token = "0x4000F78")]
    [FieldOffset(Offset = "0x68")]
    private bool _isMinesPrewarmed;

    [Token(Token = "0x4000F79")]
    [FieldOffset(Offset = "0x69")]
    private bool _isManyEnemiesCalled;

    [Token(Token = "0x600126B")]
    [Address(RVA = "0x749D40", Offset = "0x748740", VA = "0x180749D40")]
    public BossTagillaAgro(BotOwner owner, BotBoss bossLogic)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600126B token=0x600126B RVA=0x749D40");
    }

    [Token(Token = "0x600126C")]
    [Address(RVA = "0x74A050", Offset = "0x748A50", VA = "0x18074A050")]
    private void ChecksHelpersMany()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600126C token=0x600126C RVA=0x74A050");
    }

    [Token(Token = "0x600126D")]
    [Address(RVA = "0x74A1E0", Offset = "0x748BE0", VA = "0x18074A1E0", Slot = "6")]
    public override void BossLogicUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600126D token=0x600126D RVA=0x74A1E0");
    }

    [Token(Token = "0x600126E")]
    [Address(RVA = "0x74A360", Offset = "0x748D60", VA = "0x18074A360")]
    private void PrewarmMines()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600126E token=0x600126E RVA=0x74A360");
    }

    [Token(Token = "0x600126F")]
    [Address(RVA = "0x74ABD0", Offset = "0x7495D0", VA = "0x18074ABD0")]
    private void ChecksHelpers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600126F token=0x600126F RVA=0x74ABD0");
    }
}
