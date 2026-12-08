// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20007E0")]
public class BotsPatrolGeneratorGameEvent : BaseBotsEvent
{
    [Token(Token = "0x4002E40")]
    [FieldOffset(Offset = "0x20")]
    public EventObject GeneratorData;

    [Token(Token = "0x4002E41")]
    [FieldOffset(Offset = "0x28")]
    public bool IsActive;

    [Token(Token = "0x4002E42")]
    [FieldOffset(Offset = "0x30")]
    private AICoversData _coversData;

    [Token(Token = "0x4002E43")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private int ConnectionGroupId__BackingField;

    [Token(Token = "0x4002E44")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private readonly List<int> LayersToDeActivate__BackingField;

    [Token(Token = "0x1700093A")]
    public int ConnectionGroupId
    {
        [Token(Token = "0x60037CE")]
        [Address(RVA = "0x871A70", Offset = "0x870470", VA = "0x180871A70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060037CE nativeRVA=0x871A70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ConnectionGroupId__BackingField;
        }
        [Token(Token = "0x60037CF")]
        [Address(RVA = "0x7C4DB0", Offset = "0x7C37B0", VA = "0x1807C4DB0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060037CF nativeRVA=0x7C4DB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ConnectionGroupId__BackingField = value;
        }
    }

    [Token(Token = "0x1700093B")]
    public override List<int> LayersToActivate
    {
        [Token(Token = "0x60037D1")]
        [Address(RVA = "0x1C6F330", Offset = "0x1C6DD30", VA = "0x181C6F330", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037D1 token=0x60037D1 RVA=0x1C6F330"); }
    }

    [Token(Token = "0x1700093C")]
    public override List<int> LayersToDeActivate
    {
        [Token(Token = "0x60037D2")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060037D2 nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LayersToDeActivate__BackingField;
        }
    }

    [Token(Token = "0x1700093D")]
    public bool EventObjectCompleteSuccess
    {
        [Token(Token = "0x60037D9")]
        [Address(RVA = "0x1C70010", Offset = "0x1C6EA10", VA = "0x181C70010")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037D9 token=0x60037D9 RVA=0x1C70010"); }
    }

    [Token(Token = "0x60037D0")]
    [Address(RVA = "0x1C6F270", Offset = "0x1C6DC70", VA = "0x181C6F270")]
    public BotsPatrolGeneratorGameEvent(BotsList botsList, AICoversData controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037D0 token=0x60037D0 RVA=0x1C6F270");
    }

    [Token(Token = "0x60037D3")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "9")]
    protected override bool CanActivate(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037D3 token=0x60037D3 RVA=0x746A10");
    }

    [Token(Token = "0x60037D4")]
    [Address(RVA = "0x1C6F410", Offset = "0x1C6DE10", VA = "0x181C6F410", Slot = "6")]
    public override void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037D4 token=0x60037D4 RVA=0x1C6F410");
    }

    [Token(Token = "0x60037D5")]
    [Address(RVA = "0x1C6F9D0", Offset = "0x1C6E3D0", VA = "0x181C6F9D0")]
    private void DisableStandBy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037D5 token=0x60037D5 RVA=0x1C6F9D0");
    }

    [Token(Token = "0x60037D6")]
    [Address(RVA = "0x1C6FC70", Offset = "0x1C6E670", VA = "0x181C6FC70")]
    private void EnableStandBy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037D6 token=0x60037D6 RVA=0x1C6FC70");
    }

    [Token(Token = "0x60037D7")]
    [Address(RVA = "0x1C6FE60", Offset = "0x1C6E860", VA = "0x181C6FE60")]
    private void OnGeneratorFinishWork()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037D7 token=0x60037D7 RVA=0x1C6FE60");
    }

    [Token(Token = "0x60037D8")]
    [Address(RVA = "0x1C6FF10", Offset = "0x1C6E910", VA = "0x181C6FF10", Slot = "7")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037D8 token=0x60037D8 RVA=0x1C6FF10");
    }

    [Token(Token = "0x60037DA")]
    [Address(RVA = "0x1C70110", Offset = "0x1C6EB10", VA = "0x181C70110")]
    private void OnBotAddHandler(BotOwner botOwner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037DA token=0x60037DA RVA=0x1C70110");
    }
}
