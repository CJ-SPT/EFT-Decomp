// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.GameTriggers;

[Token(Token = "0x2003362")]
public class HandlerShoot : BaseTriggerHandler
{
    [Token(Token = "0x401080C")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private string _configurationId;

    [Token(Token = "0x401080D")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private bool _justOnce;

    [Token(Token = "0x401080E")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private string _ammoTemplateId;

    [Token(Token = "0x401080F")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private Transform _origin;

    [Token(Token = "0x4010810")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private SoundBank _shootSFX;

    [Token(Token = "0x4010811")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private EnvironmentType _shootSFXEnvironment;

    [Token(Token = "0x4010812")]
    [FieldOffset(Offset = "0x54")]
    [SerializeField]
    private bool _enabledReverb;

    [Token(Token = "0x4010813")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private DamageData[] _damageData;

    [Token(Token = "0x4010814")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private FirearmsEffects _firearmsEffects;

    [Token(Token = "0x4010815")]
    [FieldOffset(Offset = "0x68")]
    private bool _isDone;

    [Token(Token = "0x1700327B")]
    public DamageData[] DamageData
    {
        [Token(Token = "0x60137A3")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        get
        {
            // Reimplemented token=0x060137A3 nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._damageData;
        }
    }

    [Token(Token = "0x1700327C")]
    public string ConfigurationId
    {
        [Token(Token = "0x60137A4")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x060137A4 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._configurationId;
        }
    }

    [Token(Token = "0x60137A5")]
    [Address(RVA = "0x125DEF0", Offset = "0x125C8F0", VA = "0x18125DEF0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060137A5 token=0x60137A5 RVA=0x125DEF0");
    }

    [Token(Token = "0x60137A6")]
    [Address(RVA = "0x125E030", Offset = "0x125CA30", VA = "0x18125E030")]
    private new bool HasAuthority()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060137A6 token=0x60137A6 RVA=0x125E030");
    }

    [Token(Token = "0x60137A7")]
    [Address(RVA = "0x125E0F0", Offset = "0x125CAF0", VA = "0x18125E0F0")]
    private void OnShootEvent(TriggerEvent triggerEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060137A7 token=0x60137A7 RVA=0x125E0F0");
    }

    [Token(Token = "0x60137A8")]
    [Address(RVA = "0x125E310", Offset = "0x125CD10", VA = "0x18125E310")]
    private void DealDamage(int playerRaidId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060137A8 token=0x60137A8 RVA=0x125E310");
    }

    [Token(Token = "0x60137A9")]
    [Address(RVA = "0x125E460", Offset = "0x125CE60", VA = "0x18125E460")]
    private void OnShootEventClient()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060137A9 token=0x60137A9 RVA=0x125E460");
    }

    [Token(Token = "0x60137AA")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public HandlerShoot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060137AA token=0x60137AA RVA=0x6C3700");
    }
}
