// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.SpatialSystem;

[Token(Token = "0x2001145")]
public sealed class AudioSourceContainer : IEnumerable, IAudioOccluded
{
    [Token(Token = "0x40069CB")]
    public const float FAKE_BOUNDS_RADIUS = 0.15f;

    [Token(Token = "0x40069CC")]
    public const int INVALID_ID = -1;

    [Token(Token = "0x40069CD")]
    [FieldOffset(Offset = "0x0")]
    private static readonly ISpatialAudioRoom _emptyRoom;

    [Token(Token = "0x40069CE")]
    [FieldOffset(Offset = "0x10")]
    private readonly List<BetterSource> _sources;

    [Token(Token = "0x40069CF")]
    [FieldOffset(Offset = "0x18")]
    private readonly Dictionary<EntityId, bool> _limitedSources;

    [Token(Token = "0x40069D0")]
    [FieldOffset(Offset = "0x20")]
    private Transform _parentTransform;

    [Token(Token = "0x40069D1")]
    [FieldOffset(Offset = "0x28")]
    private Vector3 _cachedPosition;

    [Token(Token = "0x40069D2")]
    [FieldOffset(Offset = "0x34")]
    private bool _initialized;

    [Token(Token = "0x40069D3")]
    [FieldOffset(Offset = "0x38")]
    private float _hearDistance;

    [Token(Token = "0x40069D4")]
    [FieldOffset(Offset = "0x3C")]
    private float _sqrMaxDistance;

    [Token(Token = "0x40069D5")]
    [FieldOffset(Offset = "0x40")]
    private Vector3 _positionOffset;

    [Token(Token = "0x40069D6")]
    [FieldOffset(Offset = "0x4C")]
    private float _maxQuality;

    [Token(Token = "0x40069D7")]
    [FieldOffset(Offset = "0x50")]
    private SourceBoundsCache _sourceBoundsCache;

    [Token(Token = "0x40069D8")]
    [FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private int ID__BackingField;

    [Token(Token = "0x40069D9")]
    [FieldOffset(Offset = "0x84")]
    [CompilerGenerated]
    private float ObstructionEffect__BackingField;

    [Token(Token = "0x40069DA")]
    [FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private float PropagationEffect__BackingField;

    [Token(Token = "0x40069DB")]
    [FieldOffset(Offset = "0x8C")]
    [CompilerGenerated]
    private float OcclusionEffect__BackingField;

    [Token(Token = "0x40069DC")]
    [FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private EOcclusionTest OcclusionTest__BackingField;

    [Token(Token = "0x40069DD")]
    [FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private ISpatialAudioRoom CurrentAudioRoom__BackingField;

    [Token(Token = "0x40069DE")]
    [FieldOffset(Offset = "0xA0")]
    [CompilerGenerated]
    private bool IsLongTermSupported__BackingField;

    [Token(Token = "0x40069DF")]
    [FieldOffset(Offset = "0xA4")]
    [CompilerGenerated]
    private float MaxDistance__BackingField;

    [Token(Token = "0x40069E0")]
    [FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private Action<BetterSource> m_OnSourceAdded;

    [Token(Token = "0x40069E1")]
    [FieldOffset(Offset = "0xB0")]
    [CompilerGenerated]
    private Action m_OnSourceRemoved;

    [Token(Token = "0x40069E2")]
    [FieldOffset(Offset = "0xB8")]
    [CompilerGenerated]
    private Action m_OnSourcePlayed;

    [Token(Token = "0x40069E3")]
    [FieldOffset(Offset = "0xC0")]
    [CompilerGenerated]
    private Action<int> m_OnContainerEmpty;

    [Token(Token = "0x40069E4")]
    [FieldOffset(Offset = "0xC8")]
    [CompilerGenerated]
    private bool UseQualityCompression__BackingField;

    [Token(Token = "0x1700113B")]
    public int ID
    {
        [Token(Token = "0x60071C6")]
        [Address(RVA = "0xBAC3F0", Offset = "0xBAADF0", VA = "0x180BAC3F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060071C6 nativeRVA=0xBAC3F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ID__BackingField;
        }
        [Token(Token = "0x60071C7")]
        [Address(RVA = "0xBAC400", Offset = "0xBAAE00", VA = "0x180BAC400")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060071C7 nativeRVA=0xBAC400.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ID__BackingField = value;
        }
    }

    [Token(Token = "0x1700113C")]
    public float ObstructionEffect
    {
        [Token(Token = "0x60071C8")]
        [Address(RVA = "0x8612B0", Offset = "0x85FCB0", VA = "0x1808612B0", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060071C8 nativeRVA=0x8612B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ObstructionEffect__BackingField;
        }
        [Token(Token = "0x60071C9")]
        [Address(RVA = "0xA53B70", Offset = "0xA52570", VA = "0x180A53B70")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060071C9 nativeRVA=0xA53B70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ObstructionEffect__BackingField = value;
        }
    }

    [Token(Token = "0x1700113D")]
    public float PropagationEffect
    {
        [Token(Token = "0x60071CA")]
        [Address(RVA = "0x8094C0", Offset = "0x807EC0", VA = "0x1808094C0", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060071CA nativeRVA=0x8094C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PropagationEffect__BackingField;
        }
        [Token(Token = "0x60071CB")]
        [Address(RVA = "0x8094D0", Offset = "0x807ED0", VA = "0x1808094D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060071CB nativeRVA=0x8094D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PropagationEffect__BackingField = value;
        }
    }

    [Token(Token = "0x1700113E")]
    public float OcclusionEffect
    {
        [Token(Token = "0x60071CC")]
        [Address(RVA = "0xBE6B10", Offset = "0xBE5510", VA = "0x180BE6B10", Slot = "7")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060071CC nativeRVA=0xBE6B10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.OcclusionEffect__BackingField;
        }
        [Token(Token = "0x60071CD")]
        [Address(RVA = "0x21D92F0", Offset = "0x21D7CF0", VA = "0x1821D92F0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060071CD nativeRVA=0x21D92F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.OcclusionEffect__BackingField = value;
        }
    }

    [Token(Token = "0x1700113F")]
    public EOcclusionTest OcclusionTest
    {
        [Token(Token = "0x60071CE")]
        [Address(RVA = "0x85C030", Offset = "0x85AA30", VA = "0x18085C030")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060071CE nativeRVA=0x85C030.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.OcclusionTest__BackingField;
        }
        [Token(Token = "0x60071CF")]
        [Address(RVA = "0x85C040", Offset = "0x85AA40", VA = "0x18085C040")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060071CF nativeRVA=0x85C040.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.OcclusionTest__BackingField = value;
        }
    }

    [Token(Token = "0x17001140")]
    public ISpatialAudioRoom CurrentAudioRoom
    {
        [Token(Token = "0x60071D0")]
        [Address(RVA = "0x702D40", Offset = "0x701740", VA = "0x180702D40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060071D0 nativeRVA=0x702D40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentAudioRoom__BackingField;
        }
        [Token(Token = "0x60071D1")]
        [Address(RVA = "0x722AA0", Offset = "0x7214A0", VA = "0x180722AA0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071D1 token=0x60071D1 RVA=0x722AA0"); }
    }

    [Token(Token = "0x17001141")]
    public bool IsValid
    {
        [Token(Token = "0x60071D2")]
        [Address(RVA = "0x21D9300", Offset = "0x21D7D00", VA = "0x1821D9300")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071D2 token=0x60071D2 RVA=0x21D9300"); }
    }

    [Token(Token = "0x17001142")]
    public bool IsLongTermSupported
    {
        [Token(Token = "0x60071D3")]
        [Address(RVA = "0xD2D350", Offset = "0xD2BD50", VA = "0x180D2D350")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060071D3 nativeRVA=0xD2D350.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsLongTermSupported__BackingField;
        }
        [Token(Token = "0x60071D4")]
        [Address(RVA = "0x7A1C00", Offset = "0x7A0600", VA = "0x1807A1C00")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060071D4 nativeRVA=0x7A1C00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsLongTermSupported__BackingField = value;
        }
    }

    [Token(Token = "0x17001143")]
    public bool IsInitialized
    {
        [Token(Token = "0x60071D5")]
        [Address(RVA = "0xA1E640", Offset = "0xA1D040", VA = "0x180A1E640")]
        get
        {
            // Reimplemented token=0x060071D5 nativeRVA=0xA1E640.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._initialized;
        }
    }

    [Token(Token = "0x17001144")]
    public bool IsPlaying
    {
        [Token(Token = "0x60071D6")]
        [Address(RVA = "0x21D9370", Offset = "0x21D7D70", VA = "0x1821D9370")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071D6 token=0x60071D6 RVA=0x21D9370"); }
    }

    [Token(Token = "0x17001145")]
    public bool IsOutOfHearingRange
    {
        [Token(Token = "0x60071D7")]
        [Address(RVA = "0x21D94D0", Offset = "0x21D7ED0", VA = "0x1821D94D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071D7 token=0x60071D7 RVA=0x21D94D0"); }
    }

    [Token(Token = "0x17001146")]
    public Vector3 CurrentPosition
    {
        [Token(Token = "0x60071D8")]
        [Address(RVA = "0x21D95A0", Offset = "0x21D7FA0", VA = "0x1821D95A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071D8 token=0x60071D8 RVA=0x21D95A0"); }
    }

    [Token(Token = "0x17001147")]
    public float MaxDistance
    {
        [Token(Token = "0x60071D9")]
        [Address(RVA = "0x87D260", Offset = "0x87BC60", VA = "0x18087D260")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060071D9 nativeRVA=0x87D260.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxDistance__BackingField;
        }
        [Token(Token = "0x60071DA")]
        [Address(RVA = "0x20830B0", Offset = "0x2081AB0", VA = "0x1820830B0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060071DA nativeRVA=0x20830B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MaxDistance__BackingField = value;
        }
    }

    [Token(Token = "0x17001148")]
    public float SqrMaxDistance
    {
        [Token(Token = "0x60071DB")]
        [Address(RVA = "0x715F20", Offset = "0x714920", VA = "0x180715F20")]
        get
        {
            // Reimplemented token=0x060071DB nativeRVA=0x715F20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._sqrMaxDistance;
        }
    }

    [Token(Token = "0x17001149")]
    public int Count
    {
        [Token(Token = "0x60071DC")]
        [Address(RVA = "0x21D95D0", Offset = "0x21D7FD0", VA = "0x1821D95D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071DC token=0x60071DC RVA=0x21D95D0"); }
    }

    [Token(Token = "0x1700114A")]
    public BetterSource this[int i]
    {
        [Token(Token = "0x60071DD")]
        [Address(RVA = "0x21D9620", Offset = "0x21D8020", VA = "0x1821D9620")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071DD token=0x60071DD RVA=0x21D9620"); }
    }

    [Token(Token = "0x1700114B")]
    public SourceBoundsCache SourceBoundsCache
    {
        [Token(Token = "0x60071E6")]
        [Address(RVA = "0x21D9F20", Offset = "0x21D8920", VA = "0x1821D9F20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071E6 token=0x60071E6 RVA=0x21D9F20"); }
    }

    [Token(Token = "0x1700114C")]
    public float MaxOcclusionQualityFactor
    {
        [Token(Token = "0x60071E7")]
        [Address(RVA = "0xE486D0", Offset = "0xE470D0", VA = "0x180E486D0")]
        get
        {
            // Reimplemented token=0x060071E7 nativeRVA=0xE486D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._maxQuality;
        }
        [Token(Token = "0x60071E8")]
        [Address(RVA = "0x21DA190", Offset = "0x21D8B90", VA = "0x1821DA190")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071E8 token=0x60071E8 RVA=0x21DA190"); }
    }

    [Token(Token = "0x1700114D")]
    public bool UseQualityCompression
    {
        [Token(Token = "0x60071E9")]
        [Address(RVA = "0x171B860", Offset = "0x171A260", VA = "0x18171B860")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060071E9 nativeRVA=0x171B860.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.UseQualityCompression__BackingField;
        }
        [Token(Token = "0x60071EA")]
        [Address(RVA = "0x171B870", Offset = "0x171A270", VA = "0x18171B870")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060071EA nativeRVA=0x171B870.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.UseQualityCompression__BackingField = value;
        }
    }

    [Token(Token = "0x14000134")]
    public event Action<BetterSource> OnSourceAdded
    {
        [Token(Token = "0x60071DE")]
        [Address(RVA = "0x21D96A0", Offset = "0x21D80A0", VA = "0x1821D96A0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071DE token=0x60071DE RVA=0x21D96A0"); }
        [Token(Token = "0x60071DF")]
        [Address(RVA = "0x21D97C0", Offset = "0x21D81C0", VA = "0x1821D97C0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071DF token=0x60071DF RVA=0x21D97C0"); }
    }

    [Token(Token = "0x14000135")]
    public event Action OnSourceRemoved
    {
        [Token(Token = "0x60071E0")]
        [Address(RVA = "0x21D98E0", Offset = "0x21D82E0", VA = "0x1821D98E0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071E0 token=0x60071E0 RVA=0x21D98E0"); }
        [Token(Token = "0x60071E1")]
        [Address(RVA = "0x21D99E0", Offset = "0x21D83E0", VA = "0x1821D99E0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071E1 token=0x60071E1 RVA=0x21D99E0"); }
    }

    [Token(Token = "0x14000136")]
    public event Action OnSourcePlayed
    {
        [Token(Token = "0x60071E2")]
        [Address(RVA = "0x21D9AE0", Offset = "0x21D84E0", VA = "0x1821D9AE0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071E2 token=0x60071E2 RVA=0x21D9AE0"); }
        [Token(Token = "0x60071E3")]
        [Address(RVA = "0x21D9BE0", Offset = "0x21D85E0", VA = "0x1821D9BE0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071E3 token=0x60071E3 RVA=0x21D9BE0"); }
    }

    [Token(Token = "0x14000137")]
    public event Action<int> OnContainerEmpty
    {
        [Token(Token = "0x60071E4")]
        [Address(RVA = "0x21D9CE0", Offset = "0x21D86E0", VA = "0x1821D9CE0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071E4 token=0x60071E4 RVA=0x21D9CE0"); }
        [Token(Token = "0x60071E5")]
        [Address(RVA = "0x21D9E00", Offset = "0x21D8800", VA = "0x1821D9E00")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071E5 token=0x60071E5 RVA=0x21D9E00"); }
    }

    [Token(Token = "0x60071EB")]
    [Address(RVA = "0x21DA1B0", Offset = "0x21D8BB0", VA = "0x1821DA1B0")]
    public void Initialize(Transform parentTransform, EOcclusionTest test, int id, bool isLongTermSupported = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071EB token=0x60071EB RVA=0x21DA1B0");
    }

    [Token(Token = "0x60071EC")]
    [Address(RVA = "0x21DA2E0", Offset = "0x21D8CE0", VA = "0x1821DA2E0")]
    public void AddSource(BetterSource source, bool limit = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071EC token=0x60071EC RVA=0x21DA2E0");
    }

    [Token(Token = "0x60071ED")]
    [Address(RVA = "0x21DA590", Offset = "0x21D8F90", VA = "0x1821DA590")]
    public void RemoveSource(BetterSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071ED token=0x60071ED RVA=0x21DA590");
    }

    [Token(Token = "0x60071EE")]
    [Address(RVA = "0x21DA780", Offset = "0x21D9180", VA = "0x1821DA780")]
    public bool IsSourceAllowedLimit(EntityId sourceEntityId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071EE token=0x60071EE RVA=0x21DA780");
    }

    [Token(Token = "0x60071EF")]
    [Address(RVA = "0x21DA830", Offset = "0x21D9230", VA = "0x1821DA830")]
    public bool IsOutOfHearingRangeWithOffset(Vector3 targetPos, float offset = 5f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071EF token=0x60071EF RVA=0x21DA830");
    }

    [Token(Token = "0x60071F0")]
    [Address(RVA = "0x21DA8C0", Offset = "0x21D92C0", VA = "0x1821DA8C0")]
    public void SetPositionOffset(Vector3 offset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071F0 token=0x60071F0 RVA=0x21DA8C0");
    }

    [Token(Token = "0x60071F1")]
    [Address(RVA = "0x21DA8D0", Offset = "0x21D92D0", VA = "0x1821DA8D0")]
    public void SetHearDistance(float hearDistance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071F1 token=0x60071F1 RVA=0x21DA8D0");
    }

    [Token(Token = "0x60071F2")]
    [Address(RVA = "0x21DA8E0", Offset = "0x21D92E0", VA = "0x1821DA8E0")]
    private Vector3 GetCurrentPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071F2 token=0x60071F2 RVA=0x21DA8E0");
    }

    [Token(Token = "0x60071F3")]
    [Address(RVA = "0x21DAAD0", Offset = "0x21D94D0", VA = "0x1821DAAD0")]
    private void StateChangedHandler(BetterSource betterSource, BetterSource.EPlayBackState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071F3 token=0x60071F3 RVA=0x21DAAD0");
    }

    [Token(Token = "0x60071F4")]
    [Address(RVA = "0x21DAB00", Offset = "0x21D9500", VA = "0x1821DAB00")]
    private void UpdateMaxDistance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071F4 token=0x60071F4 RVA=0x21DAB00");
    }

    [Token(Token = "0x60071F5")]
    [Address(RVA = "0x21DABE0", Offset = "0x21D95E0", VA = "0x1821DABE0")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071F5 token=0x60071F5 RVA=0x21DABE0");
    }

    [Token(Token = "0x60071F6")]
    [Address(RVA = "0xDC7230", Offset = "0xDC5C30", VA = "0x180DC7230")]
    public Vector3 GetCachedPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071F6 token=0x60071F6 RVA=0xDC7230");
    }

    [Token(Token = "0x60071F7")]
    [Address(RVA = "0x21DAE90", Offset = "0x21D9890", VA = "0x1821DAE90")]
    public void UpdateCachedPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071F7 token=0x60071F7 RVA=0x21DAE90");
    }

    [Token(Token = "0x60071F8")]
    [Address(RVA = "0x21DAEC0", Offset = "0x21D98C0", VA = "0x1821DAEC0")]
    public void UpdateOcclusionData(IAudioOccluded newOcclusionData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071F8 token=0x60071F8 RVA=0x21DAEC0");
    }

    [Token(Token = "0x60071F9")]
    [Address(RVA = "0x21DAF60", Offset = "0x21D9960", VA = "0x1821DAF60")]
    public void ClearOcclusionEffects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071F9 token=0x60071F9 RVA=0x21DAF60");
    }

    [Token(Token = "0x60071FA")]
    [Address(RVA = "0x21DAF70", Offset = "0x21D9970", VA = "0x1821DAF70")]
    public bool IsOutOfHearingRangeWithOffset(float offset = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071FA token=0x60071FA RVA=0x21DAF70");
    }

    [Token(Token = "0x60071FB")]
    [Address(RVA = "0x21DB060", Offset = "0x21D9A60", VA = "0x1821DB060")]
    public IEnumerator GetEnumerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071FB token=0x60071FB RVA=0x21DB060");
    }

    [Token(Token = "0x60071FC")]
    [Address(RVA = "0x21DB150", Offset = "0x21D9B50", VA = "0x1821DB150", Slot = "4")]
    private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071FC token=0x60071FC RVA=0x21DB150");
    }

    [Token(Token = "0x60071FD")]
    [Address(RVA = "0x21DB160", Offset = "0x21D9B60", VA = "0x1821DB160")]
    public AudioSourceContainer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071FD token=0x60071FD RVA=0x21DB160");
    }

    [Token(Token = "0x60071FE")]
    [Address(RVA = "0x21DB400", Offset = "0x21D9E00", VA = "0x1821DB400")]
    static AudioSourceContainer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071FE token=0x60071FE RVA=0x21DB400");
    }
}
