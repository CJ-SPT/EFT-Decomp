// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Quests;

[Token(Token = "0x200425F")]
public sealed class ShootableQuestObjectAudio : MonoBehaviour
{
    [Token(Token = "0x40156F3")]
    private const float CHECK_INTERVAL = 0.1f;

    [Token(Token = "0x40156F4")]
    [FieldOffset(Offset = "0x20")]
    [Tooltip("loop sound is optional, if not set - not playing")]
    [SerializeField]
    private AudioSingleClipContainer _loopSound;

    [Token(Token = "0x40156F5")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private AudioMultipleClipContainer _breakSound;

    [Token(Token = "0x40156F6")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private EOcclusionTest OcclusionTest;

    [Token(Token = "0x40156F7")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private ShootableQuestLocationObject _shootableQuestObject;

    [Token(Token = "0x40156F8")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private AnimationCurve _rolloffCurve;

    [Token(Token = "0x40156F9")]
    [FieldOffset(Offset = "0x48")]
    private BetterSource _source;

    [Token(Token = "0x40156FA")]
    [FieldOffset(Offset = "0x50")]
    private bool _isBroken;

    [Token(Token = "0x40156FB")]
    [FieldOffset(Offset = "0x51")]
    private bool _isPlaying;

    [Token(Token = "0x40156FC")]
    [FieldOffset(Offset = "0x58")]
    private Transform _transform;

    [Token(Token = "0x40156FD")]
    [FieldOffset(Offset = "0x60")]
    private float _nextCheckTime;

    [Token(Token = "0x6019378")]
    [Address(RVA = "0x1A05920", Offset = "0x1A04320", VA = "0x181A05920")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019378 token=0x6019378 RVA=0x1A05920");
    }

    [Token(Token = "0x6019379")]
    [Address(RVA = "0x1A05E00", Offset = "0x1A04800", VA = "0x181A05E00")]
    private void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019379 token=0x6019379 RVA=0x1A05E00");
    }

    [Token(Token = "0x601937A")]
    [Address(RVA = "0x1A06140", Offset = "0x1A04B40", VA = "0x181A06140")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601937A token=0x601937A RVA=0x1A06140");
    }

    [Token(Token = "0x601937B")]
    [Address(RVA = "0x1A06150", Offset = "0x1A04B50", VA = "0x181A06150")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601937B token=0x601937B RVA=0x1A06150");
    }

    [Token(Token = "0x601937C")]
    [Address(RVA = "0x1A06150", Offset = "0x1A04B50", VA = "0x181A06150")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601937C token=0x601937C RVA=0x1A06150");
    }

    [Token(Token = "0x601937D")]
    [Address(RVA = "0x1A06160", Offset = "0x1A04B60", VA = "0x181A06160")]
    private void CheckPlayback()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601937D token=0x601937D RVA=0x1A06160");
    }

    [Token(Token = "0x601937E")]
    [Address(RVA = "0x1A063F0", Offset = "0x1A04DF0", VA = "0x181A063F0")]
    private void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601937E token=0x601937E RVA=0x1A063F0");
    }

    [Token(Token = "0x601937F")]
    [Address(RVA = "0x1A06610", Offset = "0x1A05010", VA = "0x181A06610")]
    private void OnBroken()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601937F token=0x601937F RVA=0x1A06610");
    }

    [Token(Token = "0x6019380")]
    [Address(RVA = "0x1A06760", Offset = "0x1A05160", VA = "0x181A06760")]
    private void StopAndReleaseLoop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019380 token=0x6019380 RVA=0x1A06760");
    }

    [Token(Token = "0x6019381")]
    [Address(RVA = "0x1A068C0", Offset = "0x1A052C0", VA = "0x181A068C0")]
    private void PlayLoopSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019381 token=0x6019381 RVA=0x1A068C0");
    }

    [Token(Token = "0x6019382")]
    [Address(RVA = "0x1A06A70", Offset = "0x1A05470", VA = "0x181A06A70")]
    private void PlayBreakSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019382 token=0x6019382 RVA=0x1A06A70");
    }

    [Token(Token = "0x6019383")]
    [Address(RVA = "0x1A06DD0", Offset = "0x1A057D0", VA = "0x181A06DD0")]
    public ShootableQuestObjectAudio()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019383 token=0x6019383 RVA=0x1A06DD0");
    }
}
