// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Timeline;

namespace Cutscene;

[Token(Token = "0x200105B")]
public class CutsceneDirectorBlender : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x200105C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400659A")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400659B")]
        [FieldOffset(Offset = "0x8")]
        public static Func<BlendingDirector, bool> _003C_003E9__3_0;

        [Token(Token = "0x6006D21")]
        [Address(RVA = "0x21930E0", Offset = "0x2191AE0", VA = "0x1821930E0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D21 token=0x6006D21 RVA=0x21930E0");
        }

        [Token(Token = "0x6006D22")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D22 token=0x6006D22 RVA=0x6C2000");
        }

        [Token(Token = "0x6006D23")]
        [Address(RVA = "0x2193180", Offset = "0x2191B80", VA = "0x182193180")]
        internal bool _003Cget_IsTimelinePlaying_003Eb__3_0(BlendingDirector d)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D23 token=0x6006D23 RVA=0x2193180");
        }
    }

    [Token(Token = "0x4006595")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private List<BlendingDirector> _blendingDirectors;

    [Token(Token = "0x4006596")]
    [FieldOffset(Offset = "0x28")]
    [Header("Debug test loop blending")]
    [SerializeField]
    private bool _playAll;

    [Token(Token = "0x4006597")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private BlendingDirector Current__BackingField;

    [Token(Token = "0x4006598")]
    [FieldOffset(Offset = "0x38")]
    private Dictionary<TimelineAsset, BlendingDirector> _directorsByAsset;

    [Token(Token = "0x4006599")]
    [FieldOffset(Offset = "0x40")]
    private Queue<BlendingDirector> _queue;

    [Token(Token = "0x170010A6")]
    public bool IsTimelinePlaying
    {
        [Token(Token = "0x6006D18")]
        [Address(RVA = "0x2191F50", Offset = "0x2190950", VA = "0x182191F50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D18 token=0x6006D18 RVA=0x2191F50"); }
    }

    [Token(Token = "0x170010A7")]
    public BlendingDirector Current
    {
        [Token(Token = "0x6006D19")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006D19 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Current__BackingField;
        }
        [Token(Token = "0x6006D1A")]
        [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D1A token=0x6006D1A RVA=0x7D5EE0"); }
    }

    [Token(Token = "0x6006D1B")]
    [Address(RVA = "0x2192120", Offset = "0x2190B20", VA = "0x182192120")]
    public void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D1B token=0x6006D1B RVA=0x2192120");
    }

    [Token(Token = "0x6006D1C")]
    [Address(RVA = "0x2192390", Offset = "0x2190D90", VA = "0x182192390")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D1C token=0x6006D1C RVA=0x2192390");
    }

    [Token(Token = "0x6006D1D")]
    [Address(RVA = "0x2192740", Offset = "0x2191140", VA = "0x182192740")]
    public void Play(TimelineAsset timeline, bool playImmediately = true, float transitionTime = 0.5f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D1D token=0x6006D1D RVA=0x2192740");
    }

    [Token(Token = "0x6006D1E")]
    [Address(RVA = "0x2192B00", Offset = "0x2191500", VA = "0x182192B00")]
    public void Play(List<TimelineAsset> timelineSequence, bool playImmediately = true, float transitionTime = 0.5f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D1E token=0x6006D1E RVA=0x2192B00");
    }

    [Token(Token = "0x6006D1F")]
    [Address(RVA = "0x2192ED0", Offset = "0x21918D0", VA = "0x182192ED0")]
    public CutsceneDirectorBlender()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D1F token=0x6006D1F RVA=0x2192ED0");
    }

    [Token(Token = "0x6006D20")]
    [Address(RVA = "0x2193060", Offset = "0x2191A60", VA = "0x182193060")]
    [CompilerGenerated]
    private bool _003CPlay_003Eb__13_0(TimelineAsset t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D20 token=0x6006D20 RVA=0x2193060");
    }
}
