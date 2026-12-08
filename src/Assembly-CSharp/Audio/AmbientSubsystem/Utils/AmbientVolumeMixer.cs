// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Audio.AuxiliaryAudioUtils;
using Il2CppDummyDll;

namespace Audio.AmbientSubsystem.Utils;

[Token(Token = "0x200128B")]
public class AmbientVolumeMixer
{
    [Token(Token = "0x40070D1")]
    [FieldOffset(Offset = "0x10")]
    private readonly AudioFader[] _layers;

    [Token(Token = "0x40070D2")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private float EffectiveVolume__BackingField;

    [Token(Token = "0x17001254")]
    public float EffectiveVolume
    {
        [Token(Token = "0x600793D")]
        [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600793D nativeRVA=0x8B9A90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EffectiveVolume__BackingField;
        }
        [Token(Token = "0x600793E")]
        [Address(RVA = "0x8B9AA0", Offset = "0x8B84A0", VA = "0x1808B9AA0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600793E nativeRVA=0x8B9AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.EffectiveVolume__BackingField = value;
        }
    }

    [Token(Token = "0x17001255")]
    public bool IsBaseFinished
    {
        [Token(Token = "0x600793F")]
        [Address(RVA = "0x2255E90", Offset = "0x2254890", VA = "0x182255E90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600793F token=0x600793F RVA=0x2255E90"); }
    }

    [Token(Token = "0x17001256")]
    public float BaseVolume
    {
        [Token(Token = "0x6007940")]
        [Address(RVA = "0x2255EE0", Offset = "0x22548E0", VA = "0x182255EE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007940 token=0x6007940 RVA=0x2255EE0"); }
    }

    [Token(Token = "0x17001257")]
    public float BaseEndVolume
    {
        [Token(Token = "0x6007941")]
        [Address(RVA = "0x2255F20", Offset = "0x2254920", VA = "0x182255F20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007941 token=0x6007941 RVA=0x2255F20"); }
    }

    [Token(Token = "0x17001258")]
    public bool IsEffectivelySilent
    {
        [Token(Token = "0x6007942")]
        [Address(RVA = "0x2255F60", Offset = "0x2254960", VA = "0x182255F60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007942 token=0x6007942 RVA=0x2255F60"); }
    }

    [Token(Token = "0x600793C")]
    [Address(RVA = "0x2255BB0", Offset = "0x22545B0", VA = "0x182255BB0")]
    public AmbientVolumeMixer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600793C token=0x600793C RVA=0x2255BB0");
    }

    [Token(Token = "0x6007943")]
    [Address(RVA = "0x2255FB0", Offset = "0x22549B0", VA = "0x182255FB0")]
    public void FadeTo(EAmbientFadeLayer layer, float target, float duration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007943 token=0x6007943 RVA=0x2255FB0");
    }

    [Token(Token = "0x6007944")]
    [Address(RVA = "0x2256010", Offset = "0x2254A10", VA = "0x182256010")]
    public void Tick(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007944 token=0x6007944 RVA=0x2256010");
    }

    [Token(Token = "0x6007945")]
    [Address(RVA = "0x22560D0", Offset = "0x2254AD0", VA = "0x1822560D0")]
    public void ForceUpdateVolume()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007945 token=0x6007945 RVA=0x22560D0");
    }

    [Token(Token = "0x6007946")]
    [Address(RVA = "0x2256140", Offset = "0x2254B40", VA = "0x182256140")]
    public void ResetAll()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007946 token=0x6007946 RVA=0x2256140");
    }
}
