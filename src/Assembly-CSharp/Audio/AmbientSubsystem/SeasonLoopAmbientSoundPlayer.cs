// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AmbientSubsystem;

[Token(Token = "0x2001250")]
public class SeasonLoopAmbientSoundPlayer : BaseLoopAmbientSoundPlayer, ISeasonDependent, IAudioClipChangeable
{
    [Serializable]
    [Token(Token = "0x2001251")]
    public class SeasonSoundClips : SerializableEnumDictionary<ESeasonStatus, AudioClip>
    {
        [Token(Token = "0x6007816")]
        [Address(RVA = "0x22425E0", Offset = "0x2240FE0", VA = "0x1822425E0")]
        public SeasonSoundClips()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007816 token=0x6007816 RVA=0x22425E0");
        }
    }

    [Token(Token = "0x4006FA8")]
    [FieldOffset(Offset = "0xF0")]
    [SerializeField]
    [HideInInspector]
    private SeasonSoundClips _seasonSoundClips;

    [Token(Token = "0x4006FA9")]
    [FieldOffset(Offset = "0xF8")]
    private AudioClip _currentClip;

    [Token(Token = "0x4006FAA")]
    [FieldOffset(Offset = "0x100")]
    private bool _seasonInitialized;

    [Token(Token = "0x6007811")]
    [Address(RVA = "0x722FA0", Offset = "0x7219A0", VA = "0x180722FA0", Slot = "21")]
    protected override AudioClip GetClip()
    {
        // Reimplemented token=0x06007811 nativeRVA=0x722FA0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._currentClip;
    }

    [Token(Token = "0x6007812")]
    [Address(RVA = "0x223FFE0", Offset = "0x223E9E0", VA = "0x18223FFE0", Slot = "29")]
    protected override bool CanPlay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007812 token=0x6007812 RVA=0x223FFE0");
    }

    [Token(Token = "0x6007813")]
    [Address(RVA = "0x22423D0", Offset = "0x2240DD0", VA = "0x1822423D0", Slot = "34")]
    public void SetSeasonStatus(ESeasonStatus targetSeasonStatus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007813 token=0x6007813 RVA=0x22423D0");
    }

    [Token(Token = "0x6007814")]
    [Address(RVA = "0x2242530", Offset = "0x2240F30", VA = "0x182242530", Slot = "35")]
    public void ChangeAudioClip(AudioClip newClip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007814 token=0x6007814 RVA=0x2242530");
    }

    [Token(Token = "0x6007815")]
    [Address(RVA = "0x223CB20", Offset = "0x223B520", VA = "0x18223CB20")]
    public SeasonLoopAmbientSoundPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007815 token=0x6007815 RVA=0x223CB20");
    }
}
