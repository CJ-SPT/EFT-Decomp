// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000415")]
public class HideInCoversLayer : BaseLogicLayer
{
    [Token(Token = "0x4001514")]
    [FieldOffset(Offset = "0x90")]
    private readonly CoverSearchData _coverSearchQuery;

    [Token(Token = "0x4001515")]
    [FieldOffset(Offset = "0x98")]
    private float _nextTimePhrase;

    [Token(Token = "0x4001516")]
    [FieldOffset(Offset = "0x9C")]
    private float _timeToRandomStop;

    [Token(Token = "0x4001517")]
    [FieldOffset(Offset = "0xA0")]
    private bool _wasRandomStopped;

    [Token(Token = "0x4001518")]
    [FieldOffset(Offset = "0xA4")]
    private readonly float _civilianCheatVisionDistance;

    [Token(Token = "0x4001519")]
    [FieldOffset(Offset = "0xA8")]
    private readonly float _civilianCheatVisionDistanceSqr;

    [Token(Token = "0x400151A")]
    [FieldOffset(Offset = "0xB0")]
    private readonly AIPeriodAction _cheatingLookTask;

    [Token(Token = "0x6001CF5")]
    [Address(RVA = "0x13EDF40", Offset = "0x13EC940", VA = "0x1813EDF40")]
    public HideInCoversLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CF5 token=0x6001CF5 RVA=0x13EDF40");
    }

    [Token(Token = "0x6001CF6")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "7")]
    public override bool ShallUseNow()
    {
        // Reimplemented token=0x06001CF6 nativeRVA=0x746A10.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return true;
    }

    [Token(Token = "0x6001CF7")]
    [Address(RVA = "0x13EE320", Offset = "0x13ECD20", VA = "0x1813EE320", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CF7 token=0x6001CF7 RVA=0x13EE320");
    }

    [Token(Token = "0x6001CF8")]
    [Address(RVA = "0x13EE820", Offset = "0x13ED220", VA = "0x1813EE820")]
    private bool JustCameToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CF8 token=0x6001CF8 RVA=0x13EE820");
    }

    [Token(Token = "0x6001CF9")]
    [Address(RVA = "0x13EE8A0", Offset = "0x13ED2A0", VA = "0x1813EE8A0")]
    private CustomNavigationPoint UpdateCoverQueryAndFindCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CF9 token=0x6001CF9 RVA=0x13EE8A0");
    }

    [Token(Token = "0x6001CFA")]
    [Address(RVA = "0x13EEC90", Offset = "0x13ED690", VA = "0x1813EEC90", Slot = "13")]
    protected override void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CFA token=0x6001CFA RVA=0x13EEC90");
    }

    [Token(Token = "0x6001CFB")]
    [Address(RVA = "0x13EEE20", Offset = "0x13ED820", VA = "0x1813EEE20", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CFB token=0x6001CFB RVA=0x13EEE20");
    }

    [Token(Token = "0x6001CFC")]
    [Address(RVA = "0x13EF0E0", Offset = "0x13EDAE0", VA = "0x1813EF0E0", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CFC token=0x6001CFC RVA=0x13EF0E0");
    }

    [Token(Token = "0x6001CFD")]
    [Address(RVA = "0x13EF3B0", Offset = "0x13EDDB0", VA = "0x1813EF3B0")]
    private void CheatingLookUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CFD token=0x6001CFD RVA=0x13EF3B0");
    }

    [Token(Token = "0x6001CFE")]
    [Address(RVA = "0x13EF760", Offset = "0x13EE160", VA = "0x1813EF760", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CFE token=0x6001CFE RVA=0x13EF760");
    }
}
