// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2002071")]
[CreateAssetMenu(menuName = "Scriptable objects/StartZoneTriggersConfig", fileName = "StartZoneTriggersConfig")]
public class StartZoneTriggersConfig : ScriptableObject
{
    [Token(Token = "0x400BC12")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private List<TutorialHintData> _triggers;

    [Token(Token = "0x400BC13")]
    [FieldOffset(Offset = "0x20")]
    public TutorialHintData GrenadeHint;

    [Token(Token = "0x400BC14")]
    [FieldOffset(Offset = "0x28")]
    public TutorialHintData BleedHint;

    [Token(Token = "0x400BC15")]
    [FieldOffset(Offset = "0x30")]
    public TutorialHintData FractureHint;

    [Token(Token = "0x400BC16")]
    [FieldOffset(Offset = "0x38")]
    public TutorialHintData MalfHint;

    [Token(Token = "0x400BC17")]
    [FieldOffset(Offset = "0x40")]
    public TutorialHintData HydrationHint;

    [Token(Token = "0x400BC18")]
    [FieldOffset(Offset = "0x48")]
    public TutorialHintData TimerHint;

    [Token(Token = "0x400BC19")]
    [FieldOffset(Offset = "0x50")]
    public TutorialHintData FinalHint;

    [Token(Token = "0x400BC1A")]
    [FieldOffset(Offset = "0x58")]
    public TutorialHintData ExaminationHint;

    [Token(Token = "0x17001E39")]
    public IReadOnlyList<TutorialHintData> Triggers
    {
        [Token(Token = "0x600D104")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D104 token=0x600D104 RVA=0x765DD0"); }
    }

    [Token(Token = "0x600D103")]
    [Address(RVA = "0xB20D60", Offset = "0xB1F760", VA = "0x180B20D60")]
    public static StartZoneTriggersConfig Load()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D103 token=0x600D103 RVA=0xB20D60");
    }

    [Token(Token = "0x600D105")]
    [Address(RVA = "0xB20DB0", Offset = "0xB1F7B0", VA = "0x180B20DB0")]
    public bool TryGetCommonTriggersData(int triggerHash, out TutorialHintData data, out bool isShowKey)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D105 token=0x600D105 RVA=0xB20DB0");
    }

    [Token(Token = "0x600D106")]
    [Address(RVA = "0x9624C0", Offset = "0x960EC0", VA = "0x1809624C0")]
    public StartZoneTriggersConfig()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D106 token=0x600D106 RVA=0x9624C0");
    }
}
