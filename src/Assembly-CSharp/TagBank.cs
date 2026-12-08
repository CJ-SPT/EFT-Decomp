// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000988")]
public class TagBank : ScriptableObject
{
    [Serializable]
    [Token(Token = "0x2000989")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40037FB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40037FC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<SpreadGroup, IEnumerable<TaggedClip>> _003C_003E9__12_0;

        [Token(Token = "0x6004510")]
        [Address(RVA = "0x1D94380", Offset = "0x1D92D80", VA = "0x181D94380")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004510 token=0x6004510 RVA=0x1D94380");
        }

        [Token(Token = "0x6004511")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004511 token=0x6004511 RVA=0x6C2000");
        }

        [Token(Token = "0x6004512")]
        [Address(RVA = "0xD16030", Offset = "0xD14A30", VA = "0x180D16030")]
        internal IEnumerable<TaggedClip> _003COnValidate_003Eb__12_0(SpreadGroup g)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004512 token=0x6004512 RVA=0xD16030");
        }
    }

    [Token(Token = "0x40037F1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public EPhraseTrigger Trigger;

    [Token(Token = "0x40037F2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public SpreadGroup[] SpreadGroups;

    [Token(Token = "0x40037F3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public TaggedClip[] Clips;

    [Token(Token = "0x40037F4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    public Chain ChainEvent;

    [Token(Token = "0x40037F5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    public static int[] Sizes;

    [Token(Token = "0x40037F6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    public int Importance;

    [Token(Token = "0x40037F7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
    public float Blocker;

    [Token(Token = "0x40037F8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    public bool IgnoreTags;

    [Token(Token = "0x40037F9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private List<TaggedClip> _excludedClips;

    [Token(Token = "0x40037FA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private List<TaggedClip> _clips;

    [Token(Token = "0x6004508")]
    [Address(RVA = "0x1D93550", Offset = "0x1D91F50", VA = "0x181D93550")]
    public TaggedClip Match(
        [Optional] [MetadataOffset(Offset = "0x1053B1")] ETagStatus combat,
        [Optional] [MetadataOffset(Offset = "0x1053B2")] ETagStatus speakerGroup,
        [Optional] [MetadataOffset(Offset = "0x1053B3")] ETagStatus targetGroup,
        [Optional] [MetadataOffset(Offset = "0x1053B5")] ETagStatus health,
        [Optional] [MetadataOffset(Offset = "0x1053B9")] ETagStatus side,
        [Optional] [MetadataOffset(Offset = "0x1053BB")] ETagStatus exUsecBoss,
        [Optional] [MetadataOffset(Offset = "0x1053BF")] ETagStatus newFractions,
        [Optional] [MetadataOffset(Offset = "0x1053C3")] ETagStatus grenade
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004508 token=0x6004508 RVA=0x1D93550");
    }

    [Token(Token = "0x6004509")]
    [Address(RVA = "0x1D93580", Offset = "0x1D91F80", VA = "0x181D93580")]
    public TaggedClip Match(int mask, [Optional] [MetadataOffset(Offset = "0x1053C7")] ETagFilter tagFilter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004509 token=0x6004509 RVA=0x1D93580");
    }

    [Token(Token = "0x600450A")]
    [Address(RVA = "0x1D93B10", Offset = "0x1D92510", VA = "0x181D93B10")]
    public void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600450A token=0x600450A RVA=0x1D93B10");
    }

    [Token(Token = "0x600450B")]
    [Address(RVA = "0x1D93F70", Offset = "0x1D92970", VA = "0x181D93F70")]
    private void UpdateClips()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600450B token=0x600450B RVA=0x1D93F70");
    }

    [Token(Token = "0x600450C")]
    [Address(RVA = "0x1D94020", Offset = "0x1D92A20", VA = "0x181D94020")]
    public static bool Compare(int mask1, int @event)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600450C token=0x600450C RVA=0x1D94020");
    }

    [Token(Token = "0x600450D")]
    [Address(RVA = "0x1D941B0", Offset = "0x1D92BB0", VA = "0x181D941B0")]
    public static int GetBits(int mask, int offset, int width)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600450D token=0x600450D RVA=0x1D941B0");
    }

    [Token(Token = "0x600450E")]
    [Address(RVA = "0x1D941D0", Offset = "0x1D92BD0", VA = "0x181D941D0")]
    public TagBank()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600450E token=0x600450E RVA=0x1D941D0");
    }

    [Token(Token = "0x600450F")]
    [Address(RVA = "0x1D942A0", Offset = "0x1D92CA0", VA = "0x181D942A0")]
    static TagBank()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600450F token=0x600450F RVA=0x1D942A0");
    }
}
