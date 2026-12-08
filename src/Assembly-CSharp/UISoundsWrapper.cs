// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.UI;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

[Token(Token = "0x2000CC5")]
public class UISoundsWrapper : ScriptableObject
{
    [Serializable]
    [Token(Token = "0x2000CC6")]
    public class UISound : SoundElement<EUISoundType>
    {
        [Token(Token = "0x600586E")]
        [Address(RVA = "0x1F2BAC0", Offset = "0x1F2A4C0", VA = "0x181F2BAC0")]
        public UISound()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600586E token=0x600586E RVA=0x1F2BAC0");
        }
    }

    [Serializable]
    [Token(Token = "0x2000CC7")]
    public class SotialNetworkSound : SoundElement<ESocialNetworkSoundType>
    {
        [Token(Token = "0x600586F")]
        [Address(RVA = "0x1F2BAF0", Offset = "0x1F2A4F0", VA = "0x181F2BAF0")]
        public SotialNetworkSound()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600586F token=0x600586F RVA=0x1F2BAF0");
        }
    }

    [Serializable]
    [Token(Token = "0x2000CC8")]
    public class EndGameSound : SoundElement<EEndGameSoundType>
    {
        [Token(Token = "0x6005870")]
        [Address(RVA = "0x1F2BB20", Offset = "0x1F2A520", VA = "0x181F2BB20")]
        public EndGameSound()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005870 token=0x6005870 RVA=0x1F2BB20");
        }
    }

    [Serializable]
    [Token(Token = "0x2000CC9")]
    public abstract class SoundElement<TSoundTypeEnum>
    {
        [Token(Token = "0x4004C40")]
        [FieldOffset(Offset = "0x0")]
        [SerializeField]
        private TSoundTypeEnum _soundType;

        [Token(Token = "0x4004C41")]
        [FieldOffset(Offset = "0x0")]
        [SerializeField]
        private AudioClip _sound;

        [Token(Token = "0x17000D6A")]
        public TSoundTypeEnum TSoundType
        {
            [Token(Token = "0x6005871")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005871 token=0x6005871 RVA=unavailable"); }
        }

        [Token(Token = "0x17000D6B")]
        public AudioClip TSound
        {
            [Token(Token = "0x6005872")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005872 token=0x6005872 RVA=unavailable"); }
        }

        [Token(Token = "0x6005873")]
        protected SoundElement()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005873 token=0x6005873 RVA=unavailable");
        }
    }

    [Serializable]
    [Token(Token = "0x2000CCA")]
    public class UIClipSounds
    {
        [Token(Token = "0x4004C42")]
        [FieldOffset(Offset = "0x10")]
        [SerializeField]
        private AudioClip[] _audioClips;

        [Token(Token = "0x6005874")]
        [Address(RVA = "0x1F2BB50", Offset = "0x1F2A550", VA = "0x181F2BB50")]
        public AudioClip GetRandomClip()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005874 token=0x6005874 RVA=0x1F2BB50");
        }

        [Token(Token = "0x6005875")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public UIClipSounds()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005875 token=0x6005875 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2000CCB")]
    private class UISoundsLogger : AbstractLogger
    {
        [Token(Token = "0x4004C43")]
        [FieldOffset(Offset = "0x0")]
        private static UISoundsLogger _instance;

        [Token(Token = "0x17000D6C")]
        public static UISoundsLogger Instance
        {
            [Token(Token = "0x6005876")]
            [Address(RVA = "0x1F2BBD0", Offset = "0x1F2A5D0", VA = "0x181F2BBD0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005876 token=0x6005876 RVA=0x1F2BBD0"); }
        }

        [Token(Token = "0x6005877")]
        [Address(RVA = "0x1F2BD10", Offset = "0x1F2A710", VA = "0x181F2BD10")]
        private UISoundsLogger()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005877 token=0x6005877 RVA=0x1F2BD10");
        }

        [Token(Token = "0x6005878")]
        [Address(RVA = "0x1F2BD90", Offset = "0x1F2A790", VA = "0x181F2BD90")]
        public void LogMissingSound(Enum soundType)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005878 token=0x6005878 RVA=0x1F2BD90");
        }
    }

    [Token(Token = "0x4004C36")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private UISound[] _UIAudioClips;

    [Token(Token = "0x4004C37")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private SotialNetworkSound[] _socialNetworkAudioClips;

    [Token(Token = "0x4004C38")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private EndGameSound[] _endGameAudioClips;

    [Token(Token = "0x4004C39")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private UIClipSounds _loadSounds;

    [Token(Token = "0x4004C3A")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private UIClipSounds _unloadSounds;

    [Token(Token = "0x4004C3B")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    public AudioClip _karmaPositiveSound;

    [Token(Token = "0x4004C3C")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    public AudioClip _karmaNegativeSound;

    [Token(Token = "0x4004C3D")]
    [FieldOffset(Offset = "0x50")]
    private readonly Dictionary<EUISoundType, AudioClip> _UIClipsIndex;

    [Token(Token = "0x4004C3E")]
    [FieldOffset(Offset = "0x58")]
    private readonly Dictionary<ESocialNetworkSoundType, AudioClip> _socialNetworkClipsIndex;

    [Token(Token = "0x4004C3F")]
    [FieldOffset(Offset = "0x60")]
    private readonly Dictionary<EEndGameSoundType, AudioClip> _endGameClipsIndex;

    [Token(Token = "0x17000D67")]
    private UISoundsLogger Logger
    {
        [Token(Token = "0x6005865")]
        [Address(RVA = "0x1F2B270", Offset = "0x1F29C70", VA = "0x181F2B270")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005865 token=0x6005865 RVA=0x1F2B270"); }
    }

    [Token(Token = "0x17000D68")]
    public UIClipSounds LoadSounds
    {
        [Token(Token = "0x6005866")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06005866 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._loadSounds;
        }
    }

    [Token(Token = "0x17000D69")]
    public UIClipSounds UnloadSounds
    {
        [Token(Token = "0x6005867")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x06005867 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._unloadSounds;
        }
    }

    [Token(Token = "0x6005868")]
    [Address(RVA = "0x1F2B3B0", Offset = "0x1F29DB0", VA = "0x181F2B3B0")]
    [CanBeNull]
    public AudioClip GetSocialNetworkClip(ESocialNetworkSoundType soundType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005868 token=0x6005868 RVA=0x1F2B3B0");
    }

    [Token(Token = "0x6005869")]
    [Address(RVA = "0x1F2B4A0", Offset = "0x1F29EA0", VA = "0x181F2B4A0")]
    [CanBeNull]
    public AudioClip GetUIClip(EUISoundType soundType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005869 token=0x6005869 RVA=0x1F2B4A0");
    }

    [Token(Token = "0x600586A")]
    [Address(RVA = "0x1F2B590", Offset = "0x1F29F90", VA = "0x181F2B590")]
    [CanBeNull]
    public AudioClip GetEndGameClip(EEndGameSoundType soundType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600586A token=0x600586A RVA=0x1F2B590");
    }

    [Token(Token = "0x600586B")]
    [Address(RVA = "0x1F2B680", Offset = "0x1F2A080", VA = "0x181F2B680")]
    protected void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600586B token=0x600586B RVA=0x1F2B680");
    }

    [Token(Token = "0x600586C")]
    private static void IndexClipList<TClipTypeEnum>(
        SoundElement<TClipTypeEnum>[] clipList,
        Dictionary<TClipTypeEnum, AudioClip> clipsIndex
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600586C token=0x600586C RVA=unavailable");
    }

    [Token(Token = "0x600586D")]
    [Address(RVA = "0x1F2B710", Offset = "0x1F2A110", VA = "0x181F2B710")]
    public UISoundsWrapper()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600586D token=0x600586D RVA=0x1F2B710");
    }
}
