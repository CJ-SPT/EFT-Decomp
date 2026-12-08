// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio.SpatialSystem;
using EFT.GlobalEvents.AudioEvents;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Audio;

[Token(Token = "0x2000AEB")]
public class SourceOccluder : MonoBehaviour
{
    [Token(Token = "0x2000AEC")]
    private struct SourceOcclusionEntry
    {
        [Token(Token = "0x40041DE")]
        [FieldOffset(Offset = "0x0")]
        public BetterSource Wrapper;

        [Token(Token = "0x40041DF")]
        [FieldOffset(Offset = "0x8")]
        public int ContainerId;

        [Token(Token = "0x40041E0")]
        [FieldOffset(Offset = "0xC")]
        public bool WasCulled;
    }

    [Token(Token = "0x40041D1")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private AudioMixerGroup _customOutputGroup;

    [Token(Token = "0x40041D2")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private AudioSource[] _sources;

    [Token(Token = "0x40041D3")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private bool _includeInAudioCulling;

    [Token(Token = "0x40041D4")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    private BetterAudio.AudioSourceGroupType _groupType;

    [Token(Token = "0x40041D5")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private EOcclusionTest _occlusionTest;

    [Token(Token = "0x40041D6")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    private bool _enabledLowPassFilter;

    [Token(Token = "0x40041D7")]
    [FieldOffset(Offset = "0x3D")]
    [SerializeField]
    private bool _enabledHighPassFilter;

    [Token(Token = "0x40041D8")]
    [FieldOffset(Offset = "0x3E")]
    [SerializeField]
    private bool _allowSourceVolumeUpdate;

    [Token(Token = "0x40041D9")]
    [FieldOffset(Offset = "0x3F")]
    [SerializeField]
    private bool _enabledReverb;

    [Token(Token = "0x40041DA")]
    [FieldOffset(Offset = "0x40")]
    private SourceOcclusionEntry[] _entries;

    [Token(Token = "0x40041DB")]
    [FieldOffset(Offset = "0x48")]
    private SpatialAudioSystem _spatialSystem;

    [Token(Token = "0x40041DC")]
    [FieldOffset(Offset = "0x50")]
    private bool _initialized;

    [Token(Token = "0x40041DD")]
    [FieldOffset(Offset = "0x58")]
    private Action _unsubscribeOnDestroy;

    [Token(Token = "0x6004CCC")]
    [Address(RVA = "0x1E31930", Offset = "0x1E30330", VA = "0x181E31930")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CCC token=0x6004CCC RVA=0x1E31930");
    }

    [Token(Token = "0x6004CCD")]
    [Address(RVA = "0x1E31B10", Offset = "0x1E30510", VA = "0x181E31B10")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CCD token=0x6004CCD RVA=0x1E31B10");
    }

    [Token(Token = "0x6004CCE")]
    [Address(RVA = "0x1E31C70", Offset = "0x1E30670", VA = "0x181E31C70")]
    private void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CCE token=0x6004CCE RVA=0x1E31C70");
    }

    [Token(Token = "0x6004CCF")]
    [Address(RVA = "0x1E31D10", Offset = "0x1E30710", VA = "0x181E31D10")]
    private void SpatialAudioSystemInitializedHandler(SpatialAudioSystemInitializedEvent initEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CCF token=0x6004CCF RVA=0x1E31D10");
    }

    [Token(Token = "0x6004CD0")]
    [Address(RVA = "0x1E31D20", Offset = "0x1E30720", VA = "0x181E31D20")]
    public void CollectSources()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CD0 token=0x6004CD0 RVA=0x1E31D20");
    }

    [Token(Token = "0x6004CD1")]
    [Address(RVA = "0x1E31DB0", Offset = "0x1E307B0", VA = "0x181E31DB0")]
    private void SetupSources()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CD1 token=0x6004CD1 RVA=0x1E31DB0");
    }

    [Token(Token = "0x6004CD2")]
    [Address(RVA = "0x1E31EF0", Offset = "0x1E308F0", VA = "0x181E31EF0")]
    private void CreateSourceWrappers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CD2 token=0x6004CD2 RVA=0x1E31EF0");
    }

    [Token(Token = "0x6004CD3")]
    [Address(RVA = "0x1E324C0", Offset = "0x1E30EC0", VA = "0x181E324C0")]
    private void SyncOcclusionContainersWithCulling(bool initial)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CD3 token=0x6004CD3 RVA=0x1E324C0");
    }

    [Token(Token = "0x6004CD4")]
    [Address(RVA = "0x1E32630", Offset = "0x1E31030", VA = "0x181E32630")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CD4 token=0x6004CD4 RVA=0x1E32630");
    }

    [Token(Token = "0x6004CD5")]
    [Address(RVA = "0x1E32650", Offset = "0x1E31050", VA = "0x181E32650")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CD5 token=0x6004CD5 RVA=0x1E32650");
    }

    [Token(Token = "0x6004CD6")]
    [Address(RVA = "0x1E32860", Offset = "0x1E31260", VA = "0x181E32860")]
    public SourceOccluder()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CD6 token=0x6004CD6 RVA=0x1E32860");
    }
}
