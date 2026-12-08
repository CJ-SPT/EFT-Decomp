// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.GameTriggers;
using Il2CppDummyDll;

namespace EFT.Tutorial;

[Token(Token = "0x2002353")]
public abstract class BaseTriggerZoneTutorialHintController : BaseTutorialHintController
{
    [Token(Token = "0x400CABC")]
    [FieldOffset(Offset = "0x30")]
    private Action _dispose;

    [Token(Token = "0x600E165")]
    [Address(RVA = "0xC7D6D0", Offset = "0xC7C0D0", VA = "0x180C7D6D0")]
    protected BaseTriggerZoneTutorialHintController(
        TutorialHintData hint,
        Player player,
        Action<TutorialHintData> showHint,
        Action<TutorialHintData> closeHint
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E165 token=0x600E165 RVA=0xC7D6D0");
    }

    [Token(Token = "0x600E166")]
    protected abstract void TriggerZoneEventHandler(TriggerEvent triggerEvent);

    [Token(Token = "0x600E167")]
    [Address(RVA = "0xC7D870", Offset = "0xC7C270", VA = "0x180C7D870", Slot = "5")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E167 token=0x600E167 RVA=0xC7D870");
    }
}
