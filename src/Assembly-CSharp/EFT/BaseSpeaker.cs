// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT;

[Token(Token = "0x2001D42")]
public class BaseSpeaker
{
    [Token(Token = "0x2001D43")]
    private sealed class SpeakerLogger : AbstractLogger
    {
        [Token(Token = "0x400ABB8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private static SpeakerLogger _instance;

        [Token(Token = "0x17001CC9")]
        public static SpeakerLogger Instance
        {
            [Token(Token = "0x600C09F")]
            [Address(RVA = "0x965220", Offset = "0x963C20", VA = "0x180965220")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C09F token=0x600C09F RVA=0x965220"); }
        }

        [Token(Token = "0x600C0A0")]
        [Address(RVA = "0x965360", Offset = "0x963D60", VA = "0x180965360")]
        private SpeakerLogger()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C0A0 token=0x600C0A0 RVA=0x965360");
        }
    }

    [Token(Token = "0x400ABA5")]
    private const float BUFFER_TIME = 0.1f;

    [Token(Token = "0x400ABA6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    public readonly Dictionary<EPhraseTrigger, TagBank> PhrasesBanks;

    [Token(Token = "0x400ABA7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public bool OnDemandOnly;

    [Token(Token = "0x400ABA8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
    public float ReleaseTime;

    [Token(Token = "0x400ABA9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public bool Speaking;

    [Token(Token = "0x400ABAA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
    public EPhraseTrigger QueuedEvent;

    [Token(Token = "0x400ABAB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public ETagStatus QueuedTags;

    [Token(Token = "0x400ABAC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
    public ETagStatus SideTag;

    [Token(Token = "0x400ABAD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    public ETagFilter QueuedTagFilter;

    [Token(Token = "0x400ABAE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
    public float QueuedDelay;

    [Token(Token = "0x400ABAF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private Action<EPhraseTrigger, TaggedClip, TagBank, BaseSpeaker> m_OnPhraseTold;

    [Token(Token = "0x400ABB0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private Action<bool> m_OnRelease;

    [Token(Token = "0x400ABB1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private Action<BaseSpeaker, bool> m_OnPhraseInterrupted;

    [Token(Token = "0x400ABB2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    public TaggedClip Clip;

    [Token(Token = "0x400ABB3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    public BifacialTransform TrackTransform;

    [Token(Token = "0x400ABB4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private int _importance;

    [Token(Token = "0x400ABB5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x64")]
    private int _blockCounter;

    [Token(Token = "0x400ABB6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private int Id__BackingField;

    [Token(Token = "0x400ABB7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private string PlayerVoice__BackingField;

    [Token(Token = "0x17001CC2")]
    private static SpeakerLogger Logger
    {
        [Token(Token = "0x600C082")]
        [Address(RVA = "0x962600", Offset = "0x961000", VA = "0x180962600")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C082 token=0x600C082 RVA=0x962600"); }
    }

    [Token(Token = "0x17001CC3")]
    public int Id
    {
        [Token(Token = "0x600C089")]
        [Address(RVA = "0x739D10", Offset = "0x738710", VA = "0x180739D10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600C089 nativeRVA=0x739D10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Id__BackingField;
        }
        [Token(Token = "0x600C08A")]
        [Address(RVA = "0x8F0E70", Offset = "0x8EF870", VA = "0x1808F0E70")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600C08A nativeRVA=0x8F0E70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Id__BackingField = value;
        }
    }

    [Token(Token = "0x17001CC4")]
    public int Importance
    {
        [Token(Token = "0x600C08B")]
        [Address(RVA = "0x73A000", Offset = "0x738A00", VA = "0x18073A000")]
        get
        {
            // Reimplemented token=0x0600C08B nativeRVA=0x73A000.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._importance;
        }
    }

    [Token(Token = "0x17001CC5")]
    public bool Busy
    {
        [Token(Token = "0x600C08C")]
        [Address(RVA = "0x962DA0", Offset = "0x9617A0", VA = "0x180962DA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C08C token=0x600C08C RVA=0x962DA0"); }
    }

    [Token(Token = "0x17001CC6")]
    public float TimeLeft
    {
        [Token(Token = "0x600C08D")]
        [Address(RVA = "0x962E00", Offset = "0x961800", VA = "0x180962E00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C08D token=0x600C08D RVA=0x962E00"); }
    }

    [Token(Token = "0x17001CC7")]
    public string PlayerVoice
    {
        [Token(Token = "0x600C08E")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600C08E nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerVoice__BackingField;
        }
        [Token(Token = "0x600C08F")]
        [Address(RVA = "0x7228A0", Offset = "0x7212A0", VA = "0x1807228A0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C08F token=0x600C08F RVA=0x7228A0"); }
    }

    [Token(Token = "0x17001CC8")]
    public bool IsBlocked
    {
        [Token(Token = "0x600C090")]
        [Address(RVA = "0x962E60", Offset = "0x961860", VA = "0x180962E60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C090 token=0x600C090 RVA=0x962E60"); }
    }

    [Token(Token = "0x14000240")]
    public event Action<EPhraseTrigger, TaggedClip, TagBank, BaseSpeaker> OnPhraseTold
    {
        [Token(Token = "0x600C083")]
        [Address(RVA = "0x962740", Offset = "0x961140", VA = "0x180962740")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C083 token=0x600C083 RVA=0x962740"); }
        [Token(Token = "0x600C084")]
        [Address(RVA = "0x962850", Offset = "0x961250", VA = "0x180962850")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C084 token=0x600C084 RVA=0x962850"); }
    }

    [Token(Token = "0x14000241")]
    public event Action<bool> OnRelease
    {
        [Token(Token = "0x600C085")]
        [Address(RVA = "0x962960", Offset = "0x961360", VA = "0x180962960")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C085 token=0x600C085 RVA=0x962960"); }
        [Token(Token = "0x600C086")]
        [Address(RVA = "0x962A70", Offset = "0x961470", VA = "0x180962A70")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C086 token=0x600C086 RVA=0x962A70"); }
    }

    [Token(Token = "0x14000242")]
    public event Action<BaseSpeaker, bool> OnPhraseInterrupted
    {
        [Token(Token = "0x600C087")]
        [Address(RVA = "0x962B80", Offset = "0x961580", VA = "0x180962B80")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C087 token=0x600C087 RVA=0x962B80"); }
        [Token(Token = "0x600C088")]
        [Address(RVA = "0x962C90", Offset = "0x961690", VA = "0x180962C90")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C088 token=0x600C088 RVA=0x962C90"); }
    }

    [Token(Token = "0x600C091")]
    [Address(RVA = "0x962E70", Offset = "0x961870", VA = "0x180962E70")]
    public void Queue(
        EPhraseTrigger trigger,
        ETagStatus tags,
        float delay,
        bool demand,
        [Optional] [MetadataOffset(Offset = "0x10CFFA")] ETagFilter tagFilter
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C091 token=0x600C091 RVA=0x962E70");
    }

    [Token(Token = "0x600C092")]
    [Address(RVA = "0x962EF0", Offset = "0x9618F0", VA = "0x180962EF0")]
    public void Shut()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C092 token=0x600C092 RVA=0x962EF0");
    }

    [Token(Token = "0x600C093")]
    [Address(RVA = "0x962F70", Offset = "0x961970", VA = "0x180962F70")]
    public void Block()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C093 token=0x600C093 RVA=0x962F70");
    }

    [Token(Token = "0x600C094")]
    [Address(RVA = "0x962F80", Offset = "0x961980", VA = "0x180962F80")]
    public void Unblock()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C094 token=0x600C094 RVA=0x962F80");
    }

    [Token(Token = "0x600C095")]
    [Address(RVA = "0x962FE0", Offset = "0x9619E0", VA = "0x180962FE0")]
    [CanBeNull]
    public TaggedClip TryGetTaggedClip(
        EPhraseTrigger trigger,
        ETagStatus tags,
        [Optional] [MetadataOffset(Offset = "0x10CFFB")] ETagFilter tagFilter
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C095 token=0x600C095 RVA=0x962FE0");
    }

    [Token(Token = "0x600C096")]
    [Address(RVA = "0x963530", Offset = "0x961F30", VA = "0x180963530")]
    [CanBeNull]
    public TagBank Play(
        EPhraseTrigger trigger,
        ETagStatus tags,
        [Optional] [DefaultParameterValue(false)] bool demand,
        [Optional] int? importance,
        [Optional] [MetadataOffset(Offset = "0x10CFFD")] ETagFilter tagFilter
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C096 token=0x600C096 RVA=0x963530");
    }

    [Token(Token = "0x600C097")]
    [Address(RVA = "0x963E50", Offset = "0x962850", VA = "0x180963E50")]
    public void PlayDirect(EPhraseTrigger trigger, int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C097 token=0x600C097 RVA=0x963E50");
    }

    [Token(Token = "0x600C098")]
    [Address(RVA = "0x964140", Offset = "0x962B40", VA = "0x180964140")]
    public void PlayExternal(
        TagBank bank,
        EPhraseTrigger trigger,
        ETagStatus tags,
        [Optional] int? importance,
        [Optional] [MetadataOffset(Offset = "0x10CFFE")] ETagFilter tagFilter
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C098 token=0x600C098 RVA=0x964140");
    }

    [Token(Token = "0x600C099")]
    [Address(RVA = "0x964860", Offset = "0x963260", VA = "0x180964860", Slot = "4")]
    public virtual void Init(EPlayerSide side, int id, string playerVoice, bool registerInSpeakerManager = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C099 token=0x600C099 RVA=0x964860");
    }

    [Token(Token = "0x600C09A")]
    [Address(RVA = "0x964C30", Offset = "0x963630", VA = "0x180964C30")]
    public void PlayDirectRandom(EPhraseTrigger trigger)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C09A token=0x600C09A RVA=0x964C30");
    }

    [Token(Token = "0x600C09B")]
    [Address(RVA = "0x964D10", Offset = "0x963710", VA = "0x180964D10")]
    public void ReplaceVoice(EPlayerSide side, string playerVoice)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C09B token=0x600C09B RVA=0x964D10");
    }

    [Token(Token = "0x600C09C")]
    [Address(RVA = "0x965030", Offset = "0x963A30", VA = "0x180965030")]
    public void ManualUpdate(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C09C token=0x600C09C RVA=0x965030");
    }

    [Token(Token = "0x600C09D")]
    [Address(RVA = "0x965150", Offset = "0x963B50", VA = "0x180965150")]
    public void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C09D token=0x600C09D RVA=0x965150");
    }

    [Token(Token = "0x600C09E")]
    [Address(RVA = "0x965170", Offset = "0x963B70", VA = "0x180965170")]
    public BaseSpeaker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C09E token=0x600C09E RVA=0x965170");
    }
}
