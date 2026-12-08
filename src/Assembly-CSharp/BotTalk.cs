// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20005A0")]
public class BotTalk : BotData
{
    [Token(Token = "0x4001EB6")]
    private const float QUERY_WAIT_TIME = 0.15f;

    [Token(Token = "0x4001EB7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private float _nextCanSayTime;

    [Token(Token = "0x4001EB8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
    private bool _haveSomeThingToSay;

    [Token(Token = "0x4001EB9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D")]
    private bool _canSay;

    [Token(Token = "0x4001EBA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private float _endWaitQueryTime;

    [Token(Token = "0x4001EBB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private BotTalkElement _tryToTalk;

    [Token(Token = "0x4001EBC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private readonly Dictionary<EPhraseTrigger, float> _priority;

    [Token(Token = "0x4001EBD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private bool _isSilence;

    [Token(Token = "0x4001EBE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
    private float _silenceEnds;

    [Token(Token = "0x17000684")]
    public bool IsSilenced
    {
        [Token(Token = "0x60029D5")]
        [Address(RVA = "0x1B24000", Offset = "0x1B22A00", VA = "0x181B24000")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029D5 token=0x60029D5 RVA=0x1B24000"); }
    }

    [Token(Token = "0x60029D3")]
    [Address(RVA = "0x1B23DA0", Offset = "0x1B227A0", VA = "0x181B23DA0")]
    public static BotTalk Create(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029D3 token=0x60029D3 RVA=0x1B23DA0");
    }

    [Token(Token = "0x60029D4")]
    [Address(RVA = "0x1B23E80", Offset = "0x1B22880", VA = "0x181B23E80")]
    protected BotTalk(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029D4 token=0x60029D4 RVA=0x1B23E80");
    }

    [Token(Token = "0x60029D6")]
    [Address(RVA = "0x1B24190", Offset = "0x1B22B90", VA = "0x181B24190", Slot = "4")]
    public virtual void Say(
        EPhraseTrigger type,
        [Optional] [DefaultParameterValue(false)] bool sayImmediately,
        [Optional] ETagStatus? additionalMask,
        [Optional] [MetadataOffset(Offset = "0x104A5F")] ETagFilter tagFilter
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029D6 token=0x60029D6 RVA=0x1B24190");
    }

    [Token(Token = "0x60029D7")]
    [Address(RVA = "0x1B24520", Offset = "0x1B22F20", VA = "0x181B24520")]
    public void DropNextSayPeriod()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029D7 token=0x60029D7 RVA=0x1B24520");
    }

    [Token(Token = "0x60029D8")]
    [Address(RVA = "0x1B24530", Offset = "0x1B22F30", VA = "0x181B24530")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029D8 token=0x60029D8 RVA=0x1B24530");
    }

    [Token(Token = "0x60029D9")]
    [Address(RVA = "0x1B24540", Offset = "0x1B22F40", VA = "0x181B24540")]
    public void TrySay(EPhraseTrigger type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029D9 token=0x60029D9 RVA=0x1B24540");
    }

    [Token(Token = "0x60029DA")]
    [Address(RVA = "0x1B24590", Offset = "0x1B22F90", VA = "0x181B24590")]
    public void TrySay(EPhraseTrigger type, bool withGroupDelay)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029DA token=0x60029DA RVA=0x1B24590");
    }

    [Token(Token = "0x60029DB")]
    [Address(RVA = "0x1B245C0", Offset = "0x1B22FC0", VA = "0x181B245C0", Slot = "5")]
    public virtual bool CanSayByGroup(EPhraseTrigger type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029DB token=0x60029DB RVA=0x1B245C0");
    }

    [Token(Token = "0x60029DC")]
    [Address(RVA = "0x1B24730", Offset = "0x1B23130", VA = "0x181B24730", Slot = "6")]
    public virtual void TrySay(EPhraseTrigger type, ETagStatus? additionaMask, bool withGroupDelay)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029DC token=0x60029DC RVA=0x1B24730");
    }

    [Token(Token = "0x60029DD")]
    [Address(RVA = "0x1B24930", Offset = "0x1B23330", VA = "0x181B24930")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029DD token=0x60029DD RVA=0x1B24930");
    }

    [Token(Token = "0x60029DE")]
    [Address(RVA = "0x1B24970", Offset = "0x1B23370", VA = "0x181B24970")]
    private void PriorityInit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029DE token=0x60029DE RVA=0x1B24970");
    }

    [Token(Token = "0x60029DF")]
    [Address(RVA = "0x1B251E0", Offset = "0x1B23BE0", VA = "0x181B251E0")]
    private ETagStatus GetMask([Optional] ETagStatus? additionaMask)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029DF token=0x60029DF RVA=0x1B251E0");
    }

    [Token(Token = "0x60029E0")]
    [Address(RVA = "0x1B25360", Offset = "0x1B23D60", VA = "0x181B25360")]
    private void AddToQuery(EPhraseTrigger type, bool demand, float delay, ETagStatus mask)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029E0 token=0x60029E0 RVA=0x1B25360");
    }

    [Token(Token = "0x60029E1")]
    [Address(RVA = "0x1B25580", Offset = "0x1B23F80", VA = "0x181B25580")]
    private BotTalkElement FindBetter(BotTalkElement data, BotTalkElement tryToTalk)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029E1 token=0x60029E1 RVA=0x1B25580");
    }

    [Token(Token = "0x60029E2")]
    [Address(RVA = "0x1B256C0", Offset = "0x1B240C0", VA = "0x181B256C0")]
    private void SayFromQuery()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029E2 token=0x60029E2 RVA=0x1B256C0");
    }

    [Token(Token = "0x60029E3")]
    [Address(RVA = "0x1B25AA0", Offset = "0x1B244A0", VA = "0x181B25AA0")]
    private void SayAndDelay(EPhraseTrigger type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029E3 token=0x60029E3 RVA=0x1B25AA0");
    }

    [Token(Token = "0x60029E4")]
    [Address(RVA = "0x1B25BE0", Offset = "0x1B245E0", VA = "0x181B25BE0")]
    public void SetSilence(float period)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029E4 token=0x60029E4 RVA=0x1B25BE0");
    }
}
