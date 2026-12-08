// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001D46")]
public class SpeakerManager : MonoBehaviour
{
    [Token(Token = "0x2001D47")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass13_0
    {
        [Token(Token = "0x400ABBF")]
        [FieldOffset(Offset = "0x10")]
        public int id;

        [Token(Token = "0x600C0B8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass13_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C0B8 token=0x600C0B8 RVA=0x6C2000");
        }

        [Token(Token = "0x600C0B9")]
        [Address(RVA = "0x966A70", Offset = "0x965470", VA = "0x180966A70")]
        internal bool _003CGetSpeaker_003Eb__0(BaseSpeaker s)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C0B9 token=0x600C0B9 RVA=0x966A70");
        }
    }

    [Token(Token = "0x2001D48")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass16_0
    {
        [Token(Token = "0x400ABC0")]
        [FieldOffset(Offset = "0x10")]
        public Player player;

        [Token(Token = "0x600C0BA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass16_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C0BA token=0x600C0BA RVA=0x6C2000");
        }

        [Token(Token = "0x600C0BB")]
        [Address(RVA = "0x966A90", Offset = "0x965490", VA = "0x180966A90")]
        internal bool _003CRemoveFromGroup_003Eb__0(VirtualGroup g)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C0BB token=0x600C0BB RVA=0x966A90");
        }
    }

    [Token(Token = "0x2001D49")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass18_0
    {
        [Token(Token = "0x400ABC1")]
        [FieldOffset(Offset = "0x10")]
        public string groupId;

        [Token(Token = "0x600C0BC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass18_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C0BC token=0x600C0BC RVA=0x6C2000");
        }

        [Token(Token = "0x600C0BD")]
        [Address(RVA = "0x966AF0", Offset = "0x9654F0", VA = "0x180966AF0")]
        internal bool _003CAssignToGroup_003Eb__0(VirtualGroup x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C0BD token=0x600C0BD RVA=0x966AF0");
        }
    }

    [Token(Token = "0x400ABBB")]
    [FieldOffset(Offset = "0x20")]
    private List<VirtualGroup> Groups;

    [Token(Token = "0x400ABBC")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private List<BaseSpeaker> Speakers__BackingField;

    [Token(Token = "0x400ABBD")]
    [FieldOffset(Offset = "0x30")]
    private Dictionary<int, VirtualGroup> GroupBySpeaker;

    [Token(Token = "0x400ABBE")]
    [FieldOffset(Offset = "0x38")]
    public BaseSpeaker ClientSpeaker;

    [Token(Token = "0x17001CCA")]
    public List<BaseSpeaker> Speakers
    {
        [Token(Token = "0x600C0A7")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600C0A7 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Speakers__BackingField;
        }
        [Token(Token = "0x600C0A8")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C0A8 token=0x600C0A8 RVA=0x7246B0"); }
    }

    [Token(Token = "0x600C0A9")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C0A9 token=0x600C0A9 RVA=0x6C2000");
    }

    [Token(Token = "0x600C0AA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C0AA token=0x600C0AA RVA=0x6C2000");
    }

    [Token(Token = "0x600C0AB")]
    [Address(RVA = "0x965740", Offset = "0x964140", VA = "0x180965740")]
    private SpeakerManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C0AB token=0x600C0AB RVA=0x965740");
    }

    [Token(Token = "0x600C0AC")]
    [Address(RVA = "0x965960", Offset = "0x964360", VA = "0x180965960")]
    public void AddSpeaker(BaseSpeaker speaker)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C0AC token=0x600C0AC RVA=0x965960");
    }

    [Token(Token = "0x600C0AD")]
    [Address(RVA = "0x965A00", Offset = "0x964400", VA = "0x180965A00")]
    public void RemoveSpeaker(BaseSpeaker speaker)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C0AD token=0x600C0AD RVA=0x965A00");
    }

    [Token(Token = "0x600C0AE")]
    [Address(RVA = "0x965AD0", Offset = "0x9644D0", VA = "0x180965AD0")]
    public void ManualUpdate(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C0AE token=0x600C0AE RVA=0x965AD0");
    }

    [Token(Token = "0x600C0AF")]
    [Address(RVA = "0x965CC0", Offset = "0x9646C0", VA = "0x180965CC0")]
    public BaseSpeaker GetSpeaker(int id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C0AF token=0x600C0AF RVA=0x965CC0");
    }

    [Token(Token = "0x600C0B0")]
    [Address(RVA = "0x965D90", Offset = "0x964790", VA = "0x180965D90")]
    public ETagStatus GetGroupStatus(BaseSpeaker speaker)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C0B0 token=0x600C0B0 RVA=0x965D90");
    }

    [Token(Token = "0x600C0B1")]
    [Address(RVA = "0x965E30", Offset = "0x964830", VA = "0x180965E30")]
    public bool FreeToSpeak(EPhraseTrigger trigger, int id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C0B1 token=0x600C0B1 RVA=0x965E30");
    }

    [Token(Token = "0x600C0B2")]
    [Address(RVA = "0x966010", Offset = "0x964A10", VA = "0x180966010")]
    public void RemoveFromGroup(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C0B2 token=0x600C0B2 RVA=0x966010");
    }

    [Token(Token = "0x600C0B3")]
    [Address(RVA = "0x9662C0", Offset = "0x964CC0", VA = "0x1809662C0")]
    public VirtualGroup AddNewGroup(string groupId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C0B3 token=0x600C0B3 RVA=0x9662C0");
    }

    [Token(Token = "0x600C0B4")]
    [Address(RVA = "0x9665B0", Offset = "0x964FB0", VA = "0x1809665B0")]
    public void AssignToGroup(EPlayerSide side, Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C0B4 token=0x600C0B4 RVA=0x9665B0");
    }

    [Token(Token = "0x600C0B5")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void OnPhraseToldEveryone(EPhraseTrigger trigger, TaggedClip clip, TagBank bank, BaseSpeaker speaker)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C0B5 token=0x600C0B5 RVA=0x6C2000");
    }

    [Token(Token = "0x600C0B6")]
    [Address(RVA = "0x966960", Offset = "0x965360", VA = "0x180966960")]
    private bool SameGroup(int id1, int id2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C0B6 token=0x600C0B6 RVA=0x966960");
    }

    [Token(Token = "0x600C0B7")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void GroupEvent(int speakerId, EPhraseTrigger @event, Vector3 position, ETagStatus tags, int probability = 50)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C0B7 token=0x600C0B7 RVA=0x6C2000");
    }
}
