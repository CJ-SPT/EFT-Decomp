// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio.Effects;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Character.Data;

[Serializable]
[Token(Token = "0x2002477")]
[CreateAssetMenu(menuName = "Scriptable objects/Audio/FirstPersonPlayerHearingSettings", fileName = "FirstPersonPlayerHearingSettings")]
public class FirstPersonPlayerHearingSettings : ScriptableObject
{
    [Token(Token = "0x400CE87")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private HearingPreset _tearGas;

    [Token(Token = "0x400CE88")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private ZombieInfectionHearingPreset _zombieInfection;

    [Token(Token = "0x400CE89")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private TinnitusHearingPreset _tinnitus;

    [Token(Token = "0x1700214B")]
    public HearingPreset TearGas
    {
        [Token(Token = "0x600E652")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x0600E652 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._tearGas;
        }
    }

    [Token(Token = "0x1700214C")]
    public ZombieInfectionHearingPreset ZombieInfection
    {
        [Token(Token = "0x600E653")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x0600E653 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._zombieInfection;
        }
    }

    [Token(Token = "0x1700214D")]
    public TinnitusHearingPreset Tinnitus
    {
        [Token(Token = "0x600E654")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x0600E654 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._tinnitus;
        }
    }

    [Token(Token = "0x600E655")]
    [Address(RVA = "0xCD1DC0", Offset = "0xCD07C0", VA = "0x180CD1DC0")]
    public FirstPersonPlayerHearingSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E655 token=0x600E655 RVA=0xCD1DC0");
    }
}
