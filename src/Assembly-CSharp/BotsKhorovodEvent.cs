// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;
using JsonType;

[Token(Token = "0x20007DE")]
public class BotsKhorovodEvent : BaseBotsEvent
{
    [Token(Token = "0x4002E33")]
    [FieldOffset(Offset = "0x20")]
    public bool IsActive;

    [Token(Token = "0x4002E34")]
    [FieldOffset(Offset = "0x28")]
    public readonly LocationSettings.Location.Khorovod Config;

    [Token(Token = "0x4002E35")]
    [FieldOffset(Offset = "0x30")]
    private readonly BotsEventsController _botsEventsController;

    [Token(Token = "0x17000937")]
    public override List<int> LayersToActivate
    {
        [Token(Token = "0x60037BA")]
        [Address(RVA = "0x1C6D180", Offset = "0x1C6BB80", VA = "0x181C6D180", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037BA token=0x60037BA RVA=0x1C6D180"); }
    }

    [Token(Token = "0x17000938")]
    public override List<int> LayersToDeActivate
    {
        [Token(Token = "0x60037BB")]
        [Address(RVA = "0x1C6D260", Offset = "0x1C6BC60", VA = "0x181C6D260", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037BB token=0x60037BB RVA=0x1C6D260"); }
    }

    [Token(Token = "0x60037BC")]
    [Address(RVA = "0x1C6D2C0", Offset = "0x1C6BCC0", VA = "0x181C6D2C0")]
    public BotsKhorovodEvent(
        BotsEventsController botsEventsController,
        BotsList botsList,
        LocationSettings.Location.Khorovod khorovodConfig
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037BC token=0x60037BC RVA=0x1C6D2C0");
    }

    [Token(Token = "0x60037BD")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "9")]
    protected override bool CanActivate(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037BD token=0x60037BD RVA=0x746A10");
    }

    [Token(Token = "0x60037BE")]
    [Address(RVA = "0x1C6D530", Offset = "0x1C6BF30", VA = "0x181C6D530", Slot = "6")]
    public override void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037BE token=0x60037BE RVA=0x1C6D530");
    }

    [Token(Token = "0x60037BF")]
    [Address(RVA = "0x1C6D5D0", Offset = "0x1C6BFD0", VA = "0x181C6D5D0", Slot = "7")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037BF token=0x60037BF RVA=0x1C6D5D0");
    }

    [Token(Token = "0x60037C0")]
    [Address(RVA = "0x1C6D670", Offset = "0x1C6C070", VA = "0x181C6D670")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037C0 token=0x60037C0 RVA=0x1C6D670");
    }

    [Token(Token = "0x60037C1")]
    [Address(RVA = "0x1C6D7E0", Offset = "0x1C6C1E0", VA = "0x181C6D7E0")]
    private void OnBotAddHandler(BotOwner botOwner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037C1 token=0x60037C1 RVA=0x1C6D7E0");
    }
}
