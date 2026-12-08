// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using Audio;
using Audio.AuxiliaryAudioUtils;
using EFT;
using EFT.Character;
using EFT.InventoryLogic;
using EFT.NextObservedPlayer;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000B5D")]
[Obfuscation(Exclude = true)]
public class BaseSoundPlayer : MonoBehaviour, IEventsConsumer
{
    [Serializable]
    [Token(Token = "0x2000B5E")]
    public class SoundElement
    {
        [Token(Token = "0x400442B")]
        [FieldOffset(Offset = "0x10")]
        public string EventName;

        [Token(Token = "0x400442C")]
        [FieldOffset(Offset = "0x18")]
        public int RollOff;

        [Token(Token = "0x400442D")]
        [FieldOffset(Offset = "0x1C")]
        public float Volume;

        [Token(Token = "0x400442E")]
        [FieldOffset(Offset = "0x20")]
        public AudioClip[] SoundClips;

        [Token(Token = "0x17000C66")]
        public AudioClip RandomSoundClip
        {
            [Token(Token = "0x60050BE")]
            [Address(RVA = "0x1E8B0B0", Offset = "0x1E89AB0", VA = "0x181E8B0B0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050BE token=0x60050BE RVA=0x1E8B0B0"); }
        }

        [Token(Token = "0x60050BF")]
        [Address(RVA = "0x1E8B140", Offset = "0x1E89B40", VA = "0x181E8B140")]
        public SoundElement()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050BF token=0x60050BF RVA=0x1E8B140");
        }
    }

    [Token(Token = "0x2000B5F")]
    public interface IObserverToPlayerBridge : IDisposable
    {
        [Token(Token = "0x17000C67")]
        IPlayer iPlayer
        {
            [Token(Token = "0x60050C0")]
            get;
        }

        [Token(Token = "0x17000C68")]
        EPointOfView PointOfView
        {
            [Token(Token = "0x60050C1")]
            get;
        }

        [Token(Token = "0x17000C69")]
        SoundElement PropIn
        {
            [Token(Token = "0x60050C2")]
            get;
        }

        [Token(Token = "0x17000C6A")]
        SoundElement PropOut
        {
            [Token(Token = "0x60050C3")]
            get;
        }

        [Token(Token = "0x17000C6B")]
        EnvironmentType Environment
        {
            [Token(Token = "0x60050C6")]
            get;
        }

        [Token(Token = "0x17000C6C")]
        bool isWeaponTriggerPressed
        {
            [Token(Token = "0x60050C7")]
            get;
        }

        [Token(Token = "0x17000C6D")]
        FirearmsAnimator FirearmsAnimator
        {
            [Token(Token = "0x60050C8")]
            get;
        }

        [Token(Token = "0x17000C6E")]
        Weapon Weapon
        {
            [Token(Token = "0x60050C9")]
            get;
        }

        [Token(Token = "0x17000C6F")]
        float VolumeMultByWeaponErgonomic
        {
            [Token(Token = "0x60050CA")]
            get;
        }

        [Token(Token = "0x17000C70")]
        AbstractMovementContextAdapter MovementContextAdapter
        {
            [Token(Token = "0x60050CB")]
            get;
        }

        [Token(Token = "0x17000C71")]
        bool UseSimplifiedSkeleton
        {
            [Token(Token = "0x60050CC")]
            get;
        }

        [Token(Token = "0x17000C72")]
        bool IsVisible
        {
            [Token(Token = "0x60050CD")]
            get;
        }

        [Token(Token = "0x17000C73")]
        float WorldTime
        {
            [Token(Token = "0x60050CE")]
            get;
        }

        [Token(Token = "0x17000C74")]
        IPlayerCustomAudioSettings CustomAudioSettings
        {
            [Token(Token = "0x60050CF")]
            get;
        }

        [Token(Token = "0x140000EE")]
        event Action BreakLoop;
    }

    [Token(Token = "0x2000B60")]
    protected class ObserverBridge : IObserverToPlayerBridge, IDisposable
    {
        [Token(Token = "0x400442F")]
        [FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private Action m_BreakLoop;

        [Token(Token = "0x4004430")]
        [FieldOffset(Offset = "0x18")]
        [CompilerGenerated]
        private readonly Weapon Weapon__BackingField;

        [Token(Token = "0x4004431")]
        [FieldOffset(Offset = "0x20")]
        [CompilerGenerated]
        private readonly AbstractMovementContextAdapter MovementContextAdapter__BackingField;

        [Token(Token = "0x4004432")]
        [FieldOffset(Offset = "0x28")]
        private ObservedPlayerView _observedPlayer;

        [Token(Token = "0x4004433")]
        [FieldOffset(Offset = "0x30")]
        private readonly ObservedPlayerHandsController _handsController;

        [Token(Token = "0x17000C75")]
        public IPlayer iPlayer
        {
            [Token(Token = "0x60050D0")]
            [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "4")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050D0 token=0x60050D0 RVA=0x7246A0"); }
        }

        [Token(Token = "0x17000C76")]
        public EPointOfView PointOfView
        {
            [Token(Token = "0x60050D1")]
            [Address(RVA = "0x1E8B1D0", Offset = "0x1E89BD0", VA = "0x181E8B1D0", Slot = "5")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050D1 token=0x60050D1 RVA=0x1E8B1D0"); }
        }

        [Token(Token = "0x17000C77")]
        public SoundElement PropIn
        {
            [Token(Token = "0x60050D2")]
            [Address(RVA = "0x1E8B200", Offset = "0x1E89C00", VA = "0x181E8B200", Slot = "6")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050D2 token=0x60050D2 RVA=0x1E8B200"); }
        }

        [Token(Token = "0x17000C78")]
        public SoundElement PropOut
        {
            [Token(Token = "0x60050D3")]
            [Address(RVA = "0x1E8B240", Offset = "0x1E89C40", VA = "0x181E8B240", Slot = "7")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050D3 token=0x60050D3 RVA=0x1E8B240"); }
        }

        [Token(Token = "0x17000C79")]
        public EnvironmentType Environment
        {
            [Token(Token = "0x60050D6")]
            [Address(RVA = "0x1E8B460", Offset = "0x1E89E60", VA = "0x181E8B460", Slot = "10")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050D6 token=0x60050D6 RVA=0x1E8B460"); }
        }

        [Token(Token = "0x17000C7A")]
        public bool isWeaponTriggerPressed
        {
            [Token(Token = "0x60050D7")]
            [Address(RVA = "0x1E8B490", Offset = "0x1E89E90", VA = "0x181E8B490", Slot = "11")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050D7 token=0x60050D7 RVA=0x1E8B490"); }
        }

        [Token(Token = "0x17000C7B")]
        public FirearmsAnimator FirearmsAnimator
        {
            [Token(Token = "0x60050D8")]
            [Address(RVA = "0x1E8B5C0", Offset = "0x1E89FC0", VA = "0x181E8B5C0", Slot = "12")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050D8 token=0x60050D8 RVA=0x1E8B5C0"); }
        }

        [Token(Token = "0x17000C7C")]
        public Weapon Weapon
        {
            [Token(Token = "0x60050D9")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "13")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060050D9 nativeRVA=0x765DD0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Weapon__BackingField;
            }
        }

        [Token(Token = "0x17000C7D")]
        public float VolumeMultByWeaponErgonomic
        {
            [Token(Token = "0x60050DA")]
            [Address(RVA = "0x1E8B5E0", Offset = "0x1E89FE0", VA = "0x181E8B5E0", Slot = "14")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050DA token=0x60050DA RVA=0x1E8B5E0"); }
        }

        [Token(Token = "0x17000C7E")]
        public AbstractMovementContextAdapter MovementContextAdapter
        {
            [Token(Token = "0x60050DB")]
            [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "15")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060050DB nativeRVA=0x710A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.MovementContextAdapter__BackingField;
            }
        }

        [Token(Token = "0x17000C7F")]
        public bool UseSimplifiedSkeleton
        {
            [Token(Token = "0x60050DC")]
            [Address(RVA = "0x1E8B620", Offset = "0x1E8A020", VA = "0x181E8B620", Slot = "16")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050DC token=0x60050DC RVA=0x1E8B620"); }
        }

        [Token(Token = "0x17000C80")]
        public bool IsVisible
        {
            [Token(Token = "0x60050DD")]
            [Address(RVA = "0x1E8B640", Offset = "0x1E8A040", VA = "0x181E8B640", Slot = "17")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050DD token=0x60050DD RVA=0x1E8B640"); }
        }

        [Token(Token = "0x17000C81")]
        public float WorldTime
        {
            [Token(Token = "0x60050DE")]
            [Address(RVA = "0x1E8B660", Offset = "0x1E8A060", VA = "0x181E8B660", Slot = "18")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050DE token=0x60050DE RVA=0x1E8B660"); }
        }

        [Token(Token = "0x17000C82")]
        public IPlayerCustomAudioSettings CustomAudioSettings
        {
            [Token(Token = "0x60050DF")]
            [Address(RVA = "0x1E8B680", Offset = "0x1E8A080", VA = "0x181E8B680", Slot = "19")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050DF token=0x60050DF RVA=0x1E8B680"); }
        }

        [Token(Token = "0x140000EF")]
        public event Action BreakLoop
        {
            [Token(Token = "0x60050D4")]
            [Address(RVA = "0x1E8B280", Offset = "0x1E89C80", VA = "0x181E8B280", Slot = "8")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050D4 token=0x60050D4 RVA=0x1E8B280"); }
            [Token(Token = "0x60050D5")]
            [Address(RVA = "0x1E8B370", Offset = "0x1E89D70", VA = "0x181E8B370", Slot = "9")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050D5 token=0x60050D5 RVA=0x1E8B370"); }
        }

        [Token(Token = "0x60050E0")]
        [Address(RVA = "0x1E8B6C0", Offset = "0x1E8A0C0", VA = "0x181E8B6C0")]
        public ObserverBridge(ObservedPlayerView player)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050E0 token=0x60050E0 RVA=0x1E8B6C0");
        }

        [Token(Token = "0x60050E1")]
        [Address(RVA = "0x8F63A0", Offset = "0x8F4DA0", VA = "0x1808F63A0")]
        private void CallBreakLoop()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050E1 token=0x60050E1 RVA=0x8F63A0");
        }

        [Token(Token = "0x60050E2")]
        [Address(RVA = "0x1E8BA60", Offset = "0x1E8A460", VA = "0x181E8BA60", Slot = "20")]
        public void Dispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050E2 token=0x60050E2 RVA=0x1E8BA60");
        }
    }

    [Token(Token = "0x2000B61")]
    protected class PlayerBridge : IObserverToPlayerBridge, IDisposable
    {
        [Token(Token = "0x4004434")]
        [FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private Action m_BreakLoop;

        [Token(Token = "0x4004435")]
        [FieldOffset(Offset = "0x18")]
        [CompilerGenerated]
        private readonly Weapon Weapon__BackingField;

        [Token(Token = "0x4004436")]
        [FieldOffset(Offset = "0x20")]
        [CompilerGenerated]
        private readonly AbstractMovementContextAdapter MovementContextAdapter__BackingField;

        [Token(Token = "0x4004437")]
        [FieldOffset(Offset = "0x28")]
        private Player _player;

        [Token(Token = "0x4004438")]
        [FieldOffset(Offset = "0x30")]
        private IHandsController _handsController;

        [Token(Token = "0x4004439")]
        [FieldOffset(Offset = "0x38")]
        private Player.FirearmController _firearm;

        [Token(Token = "0x17000C83")]
        public IPlayer iPlayer
        {
            [Token(Token = "0x60050E3")]
            [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "4")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050E3 token=0x60050E3 RVA=0x7246A0"); }
        }

        [Token(Token = "0x17000C84")]
        public EPointOfView PointOfView
        {
            [Token(Token = "0x60050E4")]
            [Address(RVA = "0x1E8BC40", Offset = "0x1E8A640", VA = "0x181E8BC40", Slot = "5")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050E4 token=0x60050E4 RVA=0x1E8BC40"); }
        }

        [Token(Token = "0x17000C85")]
        public SoundElement PropIn
        {
            [Token(Token = "0x60050E5")]
            [Address(RVA = "0x1E8BC70", Offset = "0x1E8A670", VA = "0x181E8BC70", Slot = "6")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050E5 token=0x60050E5 RVA=0x1E8BC70"); }
        }

        [Token(Token = "0x17000C86")]
        public SoundElement PropOut
        {
            [Token(Token = "0x60050E6")]
            [Address(RVA = "0x1E8BC90", Offset = "0x1E8A690", VA = "0x181E8BC90", Slot = "7")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050E6 token=0x60050E6 RVA=0x1E8BC90"); }
        }

        [Token(Token = "0x17000C87")]
        public EnvironmentType Environment
        {
            [Token(Token = "0x60050E9")]
            [Address(RVA = "0x1E8BE90", Offset = "0x1E8A890", VA = "0x181E8BE90", Slot = "10")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050E9 token=0x60050E9 RVA=0x1E8BE90"); }
        }

        [Token(Token = "0x17000C88")]
        public bool isWeaponTriggerPressed
        {
            [Token(Token = "0x60050EA")]
            [Address(RVA = "0x1E8BEB0", Offset = "0x1E8A8B0", VA = "0x181E8BEB0", Slot = "11")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050EA token=0x60050EA RVA=0x1E8BEB0"); }
        }

        [Token(Token = "0x17000C89")]
        public FirearmsAnimator FirearmsAnimator
        {
            [Token(Token = "0x60050EB")]
            [Address(RVA = "0x1E8BEE0", Offset = "0x1E8A8E0", VA = "0x181E8BEE0", Slot = "12")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050EB token=0x60050EB RVA=0x1E8BEE0"); }
        }

        [Token(Token = "0x17000C8A")]
        public Weapon Weapon
        {
            [Token(Token = "0x60050EC")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "13")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060050EC nativeRVA=0x765DD0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Weapon__BackingField;
            }
        }

        [Token(Token = "0x17000C8B")]
        public float VolumeMultByWeaponErgonomic
        {
            [Token(Token = "0x60050ED")]
            [Address(RVA = "0x1E8BF30", Offset = "0x1E8A930", VA = "0x181E8BF30", Slot = "14")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050ED token=0x60050ED RVA=0x1E8BF30"); }
        }

        [Token(Token = "0x17000C8C")]
        public AbstractMovementContextAdapter MovementContextAdapter
        {
            [Token(Token = "0x60050EE")]
            [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "15")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060050EE nativeRVA=0x710A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.MovementContextAdapter__BackingField;
            }
        }

        [Token(Token = "0x17000C8D")]
        public bool UseSimplifiedSkeleton
        {
            [Token(Token = "0x60050EF")]
            [Address(RVA = "0x1E8BF50", Offset = "0x1E8A950", VA = "0x181E8BF50", Slot = "16")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050EF token=0x60050EF RVA=0x1E8BF50"); }
        }

        [Token(Token = "0x17000C8E")]
        public bool IsVisible
        {
            [Token(Token = "0x60050F0")]
            [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "17")]
            get
            {
                // Reimplemented token=0x060050F0 nativeRVA=0x746A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return true;
            }
        }

        [Token(Token = "0x17000C8F")]
        public float WorldTime
        {
            [Token(Token = "0x60050F1")]
            [Address(RVA = "0x1E8BF70", Offset = "0x1E8A970", VA = "0x181E8BF70", Slot = "18")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050F1 token=0x60050F1 RVA=0x1E8BF70"); }
        }

        [Token(Token = "0x17000C90")]
        public IPlayerCustomAudioSettings CustomAudioSettings
        {
            [Token(Token = "0x60050F2")]
            [Address(RVA = "0x1E8BFF0", Offset = "0x1E8A9F0", VA = "0x181E8BFF0", Slot = "19")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050F2 token=0x60050F2 RVA=0x1E8BFF0"); }
        }

        [Token(Token = "0x140000F0")]
        public event Action BreakLoop
        {
            [Token(Token = "0x60050E7")]
            [Address(RVA = "0x1E8BCB0", Offset = "0x1E8A6B0", VA = "0x181E8BCB0", Slot = "8")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050E7 token=0x60050E7 RVA=0x1E8BCB0"); }
            [Token(Token = "0x60050E8")]
            [Address(RVA = "0x1E8BDA0", Offset = "0x1E8A7A0", VA = "0x181E8BDA0", Slot = "9")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050E8 token=0x60050E8 RVA=0x1E8BDA0"); }
        }

        [Token(Token = "0x60050F3")]
        [Address(RVA = "0x1E8C010", Offset = "0x1E8AA10", VA = "0x181E8C010")]
        public PlayerBridge(Player player, IHandsController handsController)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050F3 token=0x60050F3 RVA=0x1E8C010");
        }

        [Token(Token = "0x60050F4")]
        [Address(RVA = "0x8F63A0", Offset = "0x8F4DA0", VA = "0x1808F63A0")]
        private void CallBreakLoop()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050F4 token=0x60050F4 RVA=0x8F63A0");
        }

        [Token(Token = "0x60050F5")]
        [Address(RVA = "0x1E8C4C0", Offset = "0x1E8AEC0", VA = "0x181E8C4C0", Slot = "20")]
        public void Dispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050F5 token=0x60050F5 RVA=0x1E8C4C0");
        }
    }

    [Token(Token = "0x2000B62")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass24_0
    {
        [Token(Token = "0x400443A")]
        [FieldOffset(Offset = "0x10")]
        public FirearmsAnimator firearmsAnimator;

        [Token(Token = "0x400443B")]
        [FieldOffset(Offset = "0x18")]
        public BaseSoundPlayer _003C_003E4__this;

        [Token(Token = "0x60050F6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass24_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050F6 token=0x60050F6 RVA=0x6C2000");
        }

        [Token(Token = "0x60050F7")]
        [Address(RVA = "0x1E8C750", Offset = "0x1E8B150", VA = "0x181E8C750")]
        internal void _003CInitInternal_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050F7 token=0x60050F7 RVA=0x1E8C750");
        }
    }

    [Token(Token = "0x2000B63")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass28_0
    {
        [Token(Token = "0x400443C")]
        [FieldOffset(Offset = "0x10")]
        public string soundName;

        [Token(Token = "0x60050F8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass28_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050F8 token=0x60050F8 RVA=0x6C2000");
        }

        [Token(Token = "0x60050F9")]
        [Address(RVA = "0x1E8C7B0", Offset = "0x1E8B1B0", VA = "0x181E8C7B0")]
        internal bool _003CSoundEventHandler_003Eb__0(SoundElement soundElement)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050F9 token=0x60050F9 RVA=0x1E8C7B0");
        }
    }

    [Token(Token = "0x2000B64")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass29_0
    {
        [Token(Token = "0x400443D")]
        [FieldOffset(Offset = "0x10")]
        public string soundName;

        [Token(Token = "0x60050FA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass29_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050FA token=0x60050FA RVA=0x6C2000");
        }

        [Token(Token = "0x60050FB")]
        [Address(RVA = "0x1E8C8A0", Offset = "0x1E8B2A0", VA = "0x181E8C8A0")]
        internal bool _003CSoundAtPointEventHandler_003Eb__0(SoundElement elem)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050FB token=0x60050FB RVA=0x1E8C8A0");
        }
    }

    [Token(Token = "0x2000B65")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass30_0
    {
        [Token(Token = "0x400443E")]
        [FieldOffset(Offset = "0x10")]
        public string eventName;

        [Token(Token = "0x60050FC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass30_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050FC token=0x60050FC RVA=0x6C2000");
        }

        [Token(Token = "0x60050FD")]
        [Address(RVA = "0x966AF0", Offset = "0x9654F0", VA = "0x180966AF0")]
        internal bool _003CEventReceiver_003Eb__0(SoundElement soundElement)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050FD token=0x60050FD RVA=0x966AF0");
        }

        [Token(Token = "0x60050FE")]
        [Address(RVA = "0x966AF0", Offset = "0x9654F0", VA = "0x180966AF0")]
        internal bool _003CEventReceiver_003Eb__1(SoundElement soundElement)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050FE token=0x60050FE RVA=0x966AF0");
        }
    }

    [Token(Token = "0x400441D")]
    private const double CLIP_SOURCE_RELEASE_DELAY = 1.0;

    [Token(Token = "0x400441E")]
    [FieldOffset(Offset = "0x20")]
    protected IObserverToPlayerBridge playersBridge;

    [Token(Token = "0x400441F")]
    [FieldOffset(Offset = "0x28")]
    private BetterSource _clipsSource;

    [Token(Token = "0x4004420")]
    [FieldOffset(Offset = "0x30")]
    protected BifacialTransform _weaponHierarchy;

    [Token(Token = "0x4004421")]
    [FieldOffset(Offset = "0x38")]
    private bool _isClipSourceReleased;

    [Token(Token = "0x4004422")]
    [FieldOffset(Offset = "0x39")]
    private bool _isClipSourceStartPlaying;

    [Token(Token = "0x4004423")]
    [FieldOffset(Offset = "0x40")]
    private double _clipSourceReleaseTime;

    [Token(Token = "0x4004424")]
    [FieldOffset(Offset = "0x48")]
    protected AudioSourcePriorityCalculator PriorityCalculator;

    [Token(Token = "0x4004425")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    public List<SoundElement> AdditionalSounds;

    [Token(Token = "0x4004426")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    public SoundElement[] MainSounds;

    [Token(Token = "0x4004427")]
    [FieldOffset(Offset = "0x60")]
    protected ClientAudioSettings.PointOfViewSoundValue _volumeMult;

    [Token(Token = "0x4004428")]
    [FieldOffset(Offset = "0x68")]
    protected ClientAudioSettings.PointOfViewSoundValue _spatialBlend;

    [Token(Token = "0x4004429")]
    [FieldOffset(Offset = "0x70")]
    protected readonly CompositeDisposable CompositeDisposable;

    [Token(Token = "0x400442A")]
    [FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private bool IsSilenced__BackingField;

    [Token(Token = "0x17000C63")]
    public virtual bool IsSilenced
    {
        [Token(Token = "0x6005074")]
        [Address(RVA = "0xA8CCC0", Offset = "0xA8B6C0", VA = "0x180A8CCC0", Slot = "54")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06005074 nativeRVA=0xA8CCC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsSilenced__BackingField;
        }
        [Token(Token = "0x6005075")]
        [Address(RVA = "0xA8CCD0", Offset = "0xA8B6D0", VA = "0x180A8CCD0", Slot = "55")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06005075 nativeRVA=0xA8CCD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsSilenced__BackingField = value;
        }
    }

    [Token(Token = "0x17000C64")]
    protected Vector3 WeaponPosition
    {
        [Token(Token = "0x6005076")]
        [Address(RVA = "0x1E88D00", Offset = "0x1E87700", VA = "0x181E88D00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005076 token=0x6005076 RVA=0x1E88D00"); }
    }

    [Token(Token = "0x17000C65")]
    protected Transform WeaponTransform
    {
        [Token(Token = "0x6005077")]
        [Address(RVA = "0x1E88DD0", Offset = "0x1E877D0", VA = "0x181E88DD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005077 token=0x6005077 RVA=0x1E88DD0"); }
    }

    [Token(Token = "0x6005078")]
    [Address(RVA = "0x1E88E80", Offset = "0x1E87880", VA = "0x181E88E80")]
    public void Init(IHandsController handsController, BifacialTransform weaponHierarchy, Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005078 token=0x6005078 RVA=0x1E88E80");
    }

    [Token(Token = "0x6005079")]
    [Address(RVA = "0x1E88F80", Offset = "0x1E87980", VA = "0x181E88F80")]
    public void Init(BifacialTransform weaponHierarchy, ObservedPlayerView player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005079 token=0x6005079 RVA=0x1E88F80");
    }

    [Token(Token = "0x600507A")]
    [Address(RVA = "0x1E89070", Offset = "0x1E87A70", VA = "0x181E89070")]
    private void Unsubscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600507A token=0x600507A RVA=0x1E89070");
    }

    [Token(Token = "0x600507B")]
    [Address(RVA = "0x1E89120", Offset = "0x1E87B20", VA = "0x181E89120", Slot = "56")]
    protected virtual void InitInternal(BifacialTransform weaponHierarchy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600507B token=0x600507B RVA=0x1E89120");
    }

    [Token(Token = "0x600507C")]
    [Address(RVA = "0x1E89420", Offset = "0x1E87E20", VA = "0x181E89420")]
    private void ApplySettingsFromBackend()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600507C token=0x600507C RVA=0x1E89420");
    }

    [Token(Token = "0x600507D")]
    [Address(RVA = "0x1E894C0", Offset = "0x1E87EC0", VA = "0x181E894C0", Slot = "57")]
    protected virtual void OnApplySettings(ClientAudioSettings audioSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600507D token=0x600507D RVA=0x1E894C0");
    }

    [Token(Token = "0x600507E")]
    [Address(RVA = "0x1E89500", Offset = "0x1E87F00", VA = "0x181E89500", Slot = "58")]
    protected virtual void SetParametersFromBackend(ClientAudioSettings.ItemInHandsSettings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600507E token=0x600507E RVA=0x1E89500");
    }

    [Token(Token = "0x600507F")]
    [Address(RVA = "0x1E895E0", Offset = "0x1E87FE0", VA = "0x181E895E0")]
    private void SoundEventHandler(string soundName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600507F token=0x600507F RVA=0x1E895E0");
    }

    [Token(Token = "0x6005080")]
    [Address(RVA = "0x1E89740", Offset = "0x1E88140", VA = "0x181E89740")]
    private void SoundAtPointEventHandler(string soundName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005080 token=0x6005080 RVA=0x1E89740");
    }

    [Token(Token = "0x6005081")]
    [Address(RVA = "0x1E89950", Offset = "0x1E88350", VA = "0x181E89950")]
    public void EventReceiver(string eventName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005081 token=0x6005081 RVA=0x1E89950");
    }

    [Token(Token = "0x6005082")]
    [Address(RVA = "0x1E89C20", Offset = "0x1E88620", VA = "0x181E89C20")]
    private void PlayRandomClip(SoundElement soundElement)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005082 token=0x6005082 RVA=0x1E89C20");
    }

    [Token(Token = "0x6005083")]
    [Address(RVA = "0x1E89C70", Offset = "0x1E88670", VA = "0x181E89C70")]
    protected void PlayClip(AudioClip clip, int rolloff, float volume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005083 token=0x6005083 RVA=0x1E89C70");
    }

    [Token(Token = "0x6005084")]
    [Address(RVA = "0x1E89EE0", Offset = "0x1E888E0", VA = "0x181E89EE0")]
    private void PlayClipInternal(AudioClip clip, int rolloff, float volume, int priority, bool stereo, float spatialBlend)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005084 token=0x6005084 RVA=0x1E89EE0");
    }

    [Token(Token = "0x6005085")]
    [Address(RVA = "0x1E8A180", Offset = "0x1E88B80", VA = "0x181E8A180")]
    private void SetupClipSource(AudioClip clip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005085 token=0x6005085 RVA=0x1E8A180");
    }

    [Token(Token = "0x6005086")]
    [Address(RVA = "0x1E8A330", Offset = "0x1E88D30", VA = "0x181E8A330", Slot = "59")]
    public virtual void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005086 token=0x6005086 RVA=0x1E8A330");
    }

    [Token(Token = "0x6005087")]
    [Address(RVA = "0x1E8A380", Offset = "0x1E88D80", VA = "0x181E8A380", Slot = "60")]
    protected virtual void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005087 token=0x6005087 RVA=0x1E8A380");
    }

    [Token(Token = "0x6005088")]
    [Address(RVA = "0x1E8A4D0", Offset = "0x1E88ED0", VA = "0x181E8A4D0", Slot = "61")]
    protected virtual void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005088 token=0x6005088 RVA=0x1E8A4D0");
    }

    [Token(Token = "0x6005089")]
    [Address(RVA = "0x1E8A4D0", Offset = "0x1E88ED0", VA = "0x181E8A4D0")]
    private void ReleaseClipSourceDelayed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005089 token=0x6005089 RVA=0x1E8A4D0");
    }

    [Token(Token = "0x600508A")]
    [Address(RVA = "0x1E8A600", Offset = "0x1E89000", VA = "0x181E8A600")]
    private void ReleaseClipsSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600508A token=0x600508A RVA=0x1E8A600");
    }

    [Token(Token = "0x600508B")]
    [Address(RVA = "0x1E8A6A0", Offset = "0x1E890A0", VA = "0x181E8A6A0", Slot = "38")]
    private void IEventsConsumer_002EOnUseProp(bool boolParam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600508B token=0x600508B RVA=0x1E8A6A0");
    }

    [Token(Token = "0x600508C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "4")]
    private void IEventsConsumer_002EOnAddAmmoInChamber()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600508C token=0x600508C RVA=0x6C2000");
    }

    [Token(Token = "0x600508D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    private void IEventsConsumer_002EOnAddAmmoInMag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600508D token=0x600508D RVA=0x6C2000");
    }

    [Token(Token = "0x600508E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    private void IEventsConsumer_002EOnArm()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600508E token=0x600508E RVA=0x6C2000");
    }

    [Token(Token = "0x600508F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    private void IEventsConsumer_002EOnCook()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600508F token=0x600508F RVA=0x6C2000");
    }

    [Token(Token = "0x6005090")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    private void IEventsConsumer_002EOnDelAmmoChamber()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005090 token=0x6005090 RVA=0x6C2000");
    }

    [Token(Token = "0x6005091")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "9")]
    private void IEventsConsumer_002EOnDelAmmoFromMag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005091 token=0x6005091 RVA=0x6C2000");
    }

    [Token(Token = "0x6005092")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "10")]
    private void IEventsConsumer_002EOnDisarm()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005092 token=0x6005092 RVA=0x6C2000");
    }

    [Token(Token = "0x6005093")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "11")]
    private void IEventsConsumer_002EOnFireEnd()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005093 token=0x6005093 RVA=0x6C2000");
    }

    [Token(Token = "0x6005094")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    private void IEventsConsumer_002EOnFiringBullet()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005094 token=0x6005094 RVA=0x6C2000");
    }

    [Token(Token = "0x6005095")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "13")]
    private void IEventsConsumer_002EOnFoldOff()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005095 token=0x6005095 RVA=0x6C2000");
    }

    [Token(Token = "0x6005096")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "14")]
    private void IEventsConsumer_002EOnFoldOn()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005096 token=0x6005096 RVA=0x6C2000");
    }

    [Token(Token = "0x6005097")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "15")]
    private void IEventsConsumer_002EOnIdleStart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005097 token=0x6005097 RVA=0x6C2000");
    }

    [Token(Token = "0x6005098")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "23")]
    private void IEventsConsumer_002EOnMalfunctionOff()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005098 token=0x6005098 RVA=0x6C2000");
    }

    [Token(Token = "0x6005099")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "18")]
    private void IEventsConsumer_002EOnMagHide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005099 token=0x6005099 RVA=0x6C2000");
    }

    [Token(Token = "0x600509A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "19")]
    private void IEventsConsumer_002EOnMagIn()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600509A token=0x600509A RVA=0x6C2000");
    }

    [Token(Token = "0x600509B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "20")]
    private void IEventsConsumer_002EOnMagOut()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600509B token=0x600509B RVA=0x6C2000");
    }

    [Token(Token = "0x600509C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "21")]
    private void IEventsConsumer_002EOnMagShow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600509C token=0x600509C RVA=0x6C2000");
    }

    [Token(Token = "0x600509D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "22")]
    private void IEventsConsumer_002EOnMessageName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600509D token=0x600509D RVA=0x6C2000");
    }

    [Token(Token = "0x600509E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "24")]
    private void IEventsConsumer_002EOnModChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600509E token=0x600509E RVA=0x6C2000");
    }

    [Token(Token = "0x600509F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "25")]
    private void IEventsConsumer_002EOnOffBoltCatch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600509F token=0x600509F RVA=0x6C2000");
    }

    [Token(Token = "0x60050A0")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "26")]
    private void IEventsConsumer_002EOnOnBoltCatch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050A0 token=0x60050A0 RVA=0x6C2000");
    }

    [Token(Token = "0x60050A1")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "27")]
    private void IEventsConsumer_002EOnPutMagToRig()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050A1 token=0x60050A1 RVA=0x6C2000");
    }

    [Token(Token = "0x60050A2")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "28")]
    private void IEventsConsumer_002EOnRemoveShell()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050A2 token=0x60050A2 RVA=0x6C2000");
    }

    [Token(Token = "0x60050A3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "29")]
    private void IEventsConsumer_002EOnReplaceSecondMag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050A3 token=0x60050A3 RVA=0x6C2000");
    }

    [Token(Token = "0x60050A4")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "30")]
    private void IEventsConsumer_002EOnShellEject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050A4 token=0x60050A4 RVA=0x6C2000");
    }

    [Token(Token = "0x60050A5")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "31")]
    private void IEventsConsumer_002EOnShowAmmo(bool BoolParam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050A5 token=0x60050A5 RVA=0x6C2000");
    }

    [Token(Token = "0x60050A6")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "33")]
    public void OnSliderOut()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050A6 token=0x60050A6 RVA=0x6C2000");
    }

    [Token(Token = "0x60050A7")]
    [Address(RVA = "0x1E895E0", Offset = "0x1E87FE0", VA = "0x181E895E0", Slot = "34")]
    private void IEventsConsumer_002EOnSound(string StringParam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050A7 token=0x60050A7 RVA=0x1E895E0");
    }

    [Token(Token = "0x60050A8")]
    [Address(RVA = "0x1E8A740", Offset = "0x1E89140", VA = "0x181E8A740", Slot = "35")]
    private void IEventsConsumer_002EOnSoundAtPoint(string StringParam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050A8 token=0x60050A8 RVA=0x1E8A740");
    }

    [Token(Token = "0x60050A9")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "36")]
    private void IEventsConsumer_002EOnStartUtilityOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050A9 token=0x60050A9 RVA=0x6C2000");
    }

    [Token(Token = "0x60050AA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "37")]
    private void IEventsConsumer_002EOnThirdAction(int IntParam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050AA token=0x60050AA RVA=0x6C2000");
    }

    [Token(Token = "0x60050AB")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "39")]
    private void IEventsConsumer_002EOnUseSecondMagForReload()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050AB token=0x60050AB RVA=0x6C2000");
    }

    [Token(Token = "0x60050AC")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "40")]
    private void IEventsConsumer_002EOnWeapIn()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050AC token=0x60050AC RVA=0x6C2000");
    }

    [Token(Token = "0x60050AD")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "41")]
    private void IEventsConsumer_002EOnWeapOut()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050AD token=0x60050AD RVA=0x6C2000");
    }

    [Token(Token = "0x60050AE")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "42")]
    private void IEventsConsumer_002EOnBackpackDrop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050AE token=0x60050AE RVA=0x6C2000");
    }

    [Token(Token = "0x60050AF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "43")]
    private void IEventsConsumer_002EOnComboPlanning()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050AF token=0x60050AF RVA=0x6C2000");
    }

    [Token(Token = "0x60050B0")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "16")]
    private void IEventsConsumer_002EOnLauncherAppeared()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050B0 token=0x60050B0 RVA=0x6C2000");
    }

    [Token(Token = "0x60050B1")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "17")]
    private void IEventsConsumer_002EOnLauncherDisappeared()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050B1 token=0x60050B1 RVA=0x6C2000");
    }

    [Token(Token = "0x60050B2")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "32")]
    private void IEventsConsumer_002EOnShowMag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050B2 token=0x60050B2 RVA=0x6C2000");
    }

    [Token(Token = "0x60050B3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "44")]
    private void IEventsConsumer_002EOnCurrentAnimStateEnded()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050B3 token=0x60050B3 RVA=0x6C2000");
    }

    [Token(Token = "0x60050B4")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "45")]
    private void IEventsConsumer_002EOnSetActiveObject(int objectID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050B4 token=0x60050B4 RVA=0x6C2000");
    }

    [Token(Token = "0x60050B5")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "46")]
    private void IEventsConsumer_002EOnDeactivateObject(int objectID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050B5 token=0x60050B5 RVA=0x6C2000");
    }

    [Token(Token = "0x60050B6")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "47")]
    private void IEventsConsumer_002EReloadTest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050B6 token=0x60050B6 RVA=0x6C2000");
    }

    [Token(Token = "0x60050B7")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "48")]
    private void IEventsConsumer_002EBipodOpen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050B7 token=0x60050B7 RVA=0x6C2000");
    }

    [Token(Token = "0x60050B8")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "49")]
    private void IEventsConsumer_002EBipodClose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050B8 token=0x60050B8 RVA=0x6C2000");
    }

    [Token(Token = "0x60050B9")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "50")]
    private void IEventsConsumer_002EOutUse()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050B9 token=0x60050B9 RVA=0x6C2000");
    }

    [Token(Token = "0x60050BA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "51")]
    public void AimReady()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050BA token=0x60050BA RVA=0x6C2000");
    }

    [Token(Token = "0x60050BB")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "52")]
    public void IdleReady()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050BB token=0x60050BB RVA=0x6C2000");
    }

    [Token(Token = "0x60050BC")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "53")]
    public void DropWeapon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050BC token=0x60050BC RVA=0x6C2000");
    }

    [Token(Token = "0x60050BD")]
    [Address(RVA = "0x1E8A750", Offset = "0x1E89150", VA = "0x181E8A750")]
    public BaseSoundPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060050BD token=0x60050BD RVA=0x1E8A750");
    }
}
