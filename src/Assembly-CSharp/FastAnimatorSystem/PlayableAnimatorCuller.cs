// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace FastAnimatorSystem;

[Token(Token = "0x20013F2")]
public sealed class PlayableAnimatorCuller : IPlayableAnimatorCuller, IParameterValueChangedListener, IDisposable
{
    [Token(Token = "0x4007946")]
    private const int BASE_LAYER_INDEX = 0;

    [Token(Token = "0x4007947")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _isJumpingParameterHash;

    [Token(Token = "0x4007948")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _tiltParameterHash;

    [Token(Token = "0x4007949")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _levelParameterHash;

    [Token(Token = "0x400794A")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _proneParameterHash;

    [Token(Token = "0x400794B")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _sprintParameterHash;

    [Token(Token = "0x400794C")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int _deltaRotationParameterHash;

    [Token(Token = "0x400794D")]
    [FieldOffset(Offset = "0x10")]
    private IPlayableAnimator _playableAnimator;

    [Token(Token = "0x400794E")]
    [FieldOffset(Offset = "0x18")]
    private bool _prevIsVisible;

    [Token(Token = "0x400794F")]
    [FieldOffset(Offset = "0x19")]
    [CompilerGenerated]
    private bool IsImportantParameterChanged__BackingField;

    [Token(Token = "0x17001309")]
    public bool IsImportantParameterChanged
    {
        [Token(Token = "0x6008152")]
        [Address(RVA = "0x10BAFC0", Offset = "0x10B99C0", VA = "0x1810BAFC0", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008152 nativeRVA=0x10BAFC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsImportantParameterChanged__BackingField;
        }
        [Token(Token = "0x6008153")]
        [Address(RVA = "0x8709A0", Offset = "0x86F3A0", VA = "0x1808709A0", Slot = "5")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06008153 nativeRVA=0x8709A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsImportantParameterChanged__BackingField = value;
        }
    }

    [Token(Token = "0x6008154")]
    [Address(RVA = "0x23362E0", Offset = "0x2334CE0", VA = "0x1823362E0")]
    public PlayableAnimatorCuller(IPlayableAnimator playableAnimator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008154 token=0x6008154 RVA=0x23362E0");
    }

    [Token(Token = "0x6008155")]
    [Address(RVA = "0x2336340", Offset = "0x2334D40", VA = "0x182336340", Slot = "6")]
    public bool ProcessAnimator(bool isVisible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008155 token=0x6008155 RVA=0x2336340");
    }

    [Token(Token = "0x6008156")]
    [Address(RVA = "0x13B6D10", Offset = "0x13B5710", VA = "0x1813B6D10", Slot = "7")]
    private void FastAnimatorSystem_002EIParameterValueChangedListener_002EOnParameterValueChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008156 token=0x6008156 RVA=0x13B6D10");
    }

    [Token(Token = "0x6008157")]
    [Address(RVA = "0x2336420", Offset = "0x2334E20", VA = "0x182336420")]
    private bool IsNowInProneState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008157 token=0x6008157 RVA=0x2336420");
    }

    [Token(Token = "0x6008158")]
    [Address(RVA = "0x23365B0", Offset = "0x2334FB0", VA = "0x1823365B0")]
    private void SubscribeToParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008158 token=0x6008158 RVA=0x23365B0");
    }

    [Token(Token = "0x6008159")]
    [Address(RVA = "0x23367E0", Offset = "0x23351E0", VA = "0x1823367E0")]
    private void UnsubscribeFromParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008159 token=0x6008159 RVA=0x23367E0");
    }

    [Token(Token = "0x600815A")]
    [Address(RVA = "0x2336B40", Offset = "0x2335540", VA = "0x182336B40", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600815A token=0x600815A RVA=0x2336B40");
    }

    [Token(Token = "0x600815B")]
    [Address(RVA = "0x2336B50", Offset = "0x2335550", VA = "0x182336B50")]
    static PlayableAnimatorCuller()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600815B token=0x600815B RVA=0x2336B50");
    }
}
