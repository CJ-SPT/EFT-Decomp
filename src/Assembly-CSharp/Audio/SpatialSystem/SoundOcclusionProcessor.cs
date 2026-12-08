// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Audio.AuxiliaryAudioUtils;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.SpatialSystem;

[Token(Token = "0x200114F")]
public sealed class SoundOcclusionProcessor : IDisposable
{
    [Token(Token = "0x4006A1C")]
    private const float CHECK_DISTANCE_SQR_OFFSET = 25f;

    [Token(Token = "0x4006A1D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly SpatialAudioOccluder _occluder;

    [Token(Token = "0x4006A1E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly AudioSourceContainer _audioSourceContainer;

    [Token(Token = "0x4006A1F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly Transform _listenerTransform;

    [Token(Token = "0x4006A20")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private readonly AudioSourcePriorityCalculator _priorityCalculator;

    [Token(Token = "0x4006A21")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private bool _isDisposed;

    [Token(Token = "0x4006A22")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x31")]
    private bool _occlusionUpdatesPaused;

    [Token(Token = "0x4006A23")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x32")]
    [CompilerGenerated]
    private EAudioSourcePriority Priority__BackingField;

    [Token(Token = "0x4006A24")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
    [CompilerGenerated]
    private int FramesToSkip__BackingField;

    [Token(Token = "0x4006A25")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private int SkippedFrames__BackingField;

    [Token(Token = "0x1700114F")]
    public bool IsValid
    {
        [Token(Token = "0x6007235")]
        [Address(RVA = "0x21E1B50", Offset = "0x21E0550", VA = "0x1821E1B50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007235 token=0x6007235 RVA=0x21E1B50"); }
    }

    [Token(Token = "0x17001150")]
    public EAudioSourcePriority Priority
    {
        [Token(Token = "0x6007236")]
        [Address(RVA = "0xD5CA20", Offset = "0xD5B420", VA = "0x180D5CA20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06007236 nativeRVA=0xD5CA20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Priority__BackingField;
        }
        [Token(Token = "0x6007237")]
        [Address(RVA = "0xD5CA30", Offset = "0xD5B430", VA = "0x180D5CA30")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06007237 nativeRVA=0xD5CA30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Priority__BackingField = value;
        }
    }

    [Token(Token = "0x17001151")]
    public int FramesToSkip
    {
        [Token(Token = "0x6007238")]
        [Address(RVA = "0x70EAD0", Offset = "0x70D4D0", VA = "0x18070EAD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06007238 nativeRVA=0x70EAD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FramesToSkip__BackingField;
        }
        [Token(Token = "0x6007239")]
        [Address(RVA = "0x75CC70", Offset = "0x75B670", VA = "0x18075CC70")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06007239 nativeRVA=0x75CC70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.FramesToSkip__BackingField = value;
        }
    }

    [Token(Token = "0x17001152")]
    public int SkippedFrames
    {
        [Token(Token = "0x600723A")]
        [Address(RVA = "0x871A70", Offset = "0x870470", VA = "0x180871A70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600723A nativeRVA=0x871A70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SkippedFrames__BackingField;
        }
        [Token(Token = "0x600723B")]
        [Address(RVA = "0x7C4DB0", Offset = "0x7C37B0", VA = "0x1807C4DB0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600723B nativeRVA=0x7C4DB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SkippedFrames__BackingField = value;
        }
    }

    [Token(Token = "0x17001153")]
    public AudioSourceContainer AudioContainer
    {
        [Token(Token = "0x600723C")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x0600723C nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._audioSourceContainer;
        }
    }

    [Token(Token = "0x17001154")]
    public IAudioOccluded Occluder
    {
        [Token(Token = "0x600723D")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600723D token=0x600723D RVA=0x747140"); }
    }

    [Token(Token = "0x600723E")]
    [Address(RVA = "0x21E1BC0", Offset = "0x21E05C0", VA = "0x1821E1BC0")]
    public SoundOcclusionProcessor(
        AudioSourcePriorityCalculator priorityCalculator,
        AudioSourceContainer sourceContainer,
        Transform listenerTransform,
        AbstractLogger logger
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600723E token=0x600723E RVA=0x21E1BC0");
    }

    [Token(Token = "0x600723F")]
    [Address(RVA = "0x21E1E90", Offset = "0x21E0890", VA = "0x1821E1E90")]
    private void Subscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600723F token=0x600723F RVA=0x21E1E90");
    }

    [Token(Token = "0x6007240")]
    [Address(RVA = "0x21E21B0", Offset = "0x21E0BB0", VA = "0x1821E21B0")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007240 token=0x6007240 RVA=0x21E21B0");
    }

    [Token(Token = "0x6007241")]
    [Address(RVA = "0x21E2210", Offset = "0x21E0C10", VA = "0x1821E2210")]
    public void ManualLateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007241 token=0x6007241 RVA=0x21E2210");
    }

    [Token(Token = "0x6007242")]
    [Address(RVA = "0x21E2250", Offset = "0x21E0C50", VA = "0x1821E2250")]
    public void ForceUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007242 token=0x6007242 RVA=0x21E2250");
    }

    [Token(Token = "0x6007243")]
    [Address(RVA = "0x21E2350", Offset = "0x21E0D50", VA = "0x1821E2350")]
    private void OnSourceAdded(BetterSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007243 token=0x6007243 RVA=0x21E2350");
    }

    [Token(Token = "0x6007244")]
    [Address(RVA = "0x21E2460", Offset = "0x21E0E60", VA = "0x1821E2460")]
    private void OnSourceRemoved()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007244 token=0x6007244 RVA=0x21E2460");
    }

    [Token(Token = "0x6007245")]
    [Address(RVA = "0xC814E0", Offset = "0xC7FEE0", VA = "0x180C814E0")]
    public void PauseOcclusionUpdates(bool paused)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007245 token=0x6007245 RVA=0xC814E0");
    }

    [Token(Token = "0x6007246")]
    [Address(RVA = "0x21E2540", Offset = "0x21E0F40", VA = "0x1821E2540")]
    public void SnapSource(BetterSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007246 token=0x6007246 RVA=0x21E2540");
    }

    [Token(Token = "0x6007247")]
    [Address(RVA = "0x21E2570", Offset = "0x21E0F70", VA = "0x1821E2570")]
    public void UpdateOcclusionEffects([Optional] [MetadataOffset(Offset = "0x106E6B")] EOcclusionApply apply)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007247 token=0x6007247 RVA=0x21E2570");
    }

    [Token(Token = "0x6007248")]
    [Address(RVA = "0x21E25E0", Offset = "0x21E0FE0", VA = "0x1821E25E0")]
    public void UpdatePriority()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007248 token=0x6007248 RVA=0x21E25E0");
    }

    [Token(Token = "0x6007249")]
    [Address(RVA = "0x21E2820", Offset = "0x21E1220", VA = "0x1821E2820", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007249 token=0x6007249 RVA=0x21E2820");
    }

    [Token(Token = "0x600724A")]
    [Address(RVA = "0x21E2860", Offset = "0x21E1260", VA = "0x1821E2860")]
    private void OnContainerEmpty(int containerID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600724A token=0x600724A RVA=0x21E2860");
    }

    [Token(Token = "0x600724B")]
    [Address(RVA = "0x21E28A0", Offset = "0x21E12A0", VA = "0x1821E28A0")]
    private void Unsubscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600724B token=0x600724B RVA=0x21E28A0");
    }

    [Token(Token = "0x600724C")]
    [Address(RVA = "0x21E2BD0", Offset = "0x21E15D0", VA = "0x1821E2BD0")]
    private void ApplySkipInterval()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600724C token=0x600724C RVA=0x21E2BD0");
    }

    [Token(Token = "0x600724D")]
    [Address(RVA = "0x21E2C10", Offset = "0x21E1610", VA = "0x1821E2C10", Slot = "1")]
    ~SoundOcclusionProcessor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600724D token=0x600724D RVA=0x21E2C10");
    }
}
