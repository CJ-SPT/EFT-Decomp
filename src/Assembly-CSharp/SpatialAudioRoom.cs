// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Audio.AmbientSubsystem;
using Audio.SpatialSystem;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000B25")]
public class SpatialAudioRoom : MonoBehaviour, ISpatialAudioRoom, ISpatialRoom
{
    [Serializable]
    [Token(Token = "0x2000B26")]
    public class RoomConnection
    {
        [Token(Token = "0x4004336")]
        [FieldOffset(Offset = "0x10")]
        public SpatialAudioRoom connectedRoom;

        [Token(Token = "0x4004337")]
        [FieldOffset(Offset = "0x18")]
        public BaseSpatialAudioPortal[] connectingPortals;

        [Token(Token = "0x6004EBD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public RoomConnection()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EBD token=0x6004EBD RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x2000B27")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4004338")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4004339")]
        [FieldOffset(Offset = "0x8")]
        public static Func<BaseSpatialAudioPortal, bool> _003C_003E9__62_0;

        [Token(Token = "0x6004EBE")]
        [Address(RVA = "0x1E51860", Offset = "0x1E50260", VA = "0x181E51860")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EBE token=0x6004EBE RVA=0x1E51860");
        }

        [Token(Token = "0x6004EBF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EBF token=0x6004EBF RVA=0x6C2000");
        }

        [Token(Token = "0x6004EC0")]
        [Address(RVA = "0xAB4B60", Offset = "0xAB3560", VA = "0x180AB4B60")]
        internal bool _003CIsRoomValid_003Eb__62_0(BaseSpatialAudioPortal connectingPortal)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EC0 token=0x6004EC0 RVA=0xAB4B60");
        }
    }

    [Token(Token = "0x400431F")]
    private const short INVALID_ID = -1;

    [Token(Token = "0x4004320")]
    [FieldOffset(Offset = "0x20")]
    private readonly SpatialAudioRoomLogger _logger;

    [Token(Token = "0x4004321")]
    [FieldOffset(Offset = "0x28")]
    [HideInInspector]
    public int priority;

    [Token(Token = "0x4004322")]
    [FieldOffset(Offset = "0x2C")]
    [Range(0f, 1f)]
    public float WallOcclusion;

    [Token(Token = "0x4004323")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private string Name__BackingField;

    [Token(Token = "0x4004324")]
    [FieldOffset(Offset = "0x38")]
    public List<AudioTriggerArea> Areas;

    [Token(Token = "0x4004325")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private bool Outdoor;

    [Token(Token = "0x4004326")]
    [FieldOffset(Offset = "0x41")]
    [SerializeField]
    private bool Isolated;

    [Token(Token = "0x4004327")]
    [FieldOffset(Offset = "0x44")]
    [SerializeField]
    private EAudioRoomTypeMask _type;

    [Token(Token = "0x4004328")]
    [FieldOffset(Offset = "0x48")]
    [Tooltip("experimental options to fit room in scene geometry")]
    public bool FitToGeometry;

    [Token(Token = "0x4004329")]
    [FieldOffset(Offset = "0x50")]
    public List<RoomConnection> roomConnections;

    [Token(Token = "0x400432A")]
    [FieldOffset(Offset = "0x58")]
    public List<ISpatialPortal> allPortals;

    [Token(Token = "0x400432B")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private short _iD;

    [Token(Token = "0x400432C")]
    [FieldOffset(Offset = "0x64")]
    [SerializeField]
    [HideInInspector]
    private float _roomSize;

    [Token(Token = "0x400432D")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    [HideInInspector]
    private Bounds _bounds;

    [Token(Token = "0x400432E")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    [HideInInspector]
    private AudioRoomAreaColliderCache[] _colliderCache;

    [Token(Token = "0x400432F")]
    [FieldOffset(Offset = "0x88")]
    public RoomAmbientData AmbientData;

    [Token(Token = "0x4004330")]
    [FieldOffset(Offset = "0x90")]
    private readonly Dictionary<int, uint> _playersEnteredAreasCount;

    [Token(Token = "0x4004331")]
    [FieldOffset(Offset = "0x98")]
    private ISoundPlayer _roomAmbientSoundPlayer;

    [Token(Token = "0x4004332")]
    [FieldOffset(Offset = "0xA0")]
    private HashSet<short> _connectedRoomsIDs;

    [Token(Token = "0x4004333")]
    [FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private BoxCollider[] Colliders__BackingField;

    [Token(Token = "0x4004334")]
    [FieldOffset(Offset = "0xB0")]
    [CompilerGenerated]
    private bool IsInitialized__BackingField;

    [Token(Token = "0x4004335")]
    [FieldOffset(Offset = "0xB1")]
    public bool OnlyWired;

    [Token(Token = "0x17000C29")]
    public EAudioRoomTypeMask Type
    {
        [Token(Token = "0x6004E95")]
        [Address(RVA = "0x954BF0", Offset = "0x9535F0", VA = "0x180954BF0", Slot = "4")]
        get
        {
            // Reimplemented token=0x06004E95 nativeRVA=0x954BF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._type;
        }
    }

    [Token(Token = "0x17000C2A")]
    public string Name
    {
        [Token(Token = "0x6004E96")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06004E96 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Name__BackingField;
        }
        [Token(Token = "0x6004E97")]
        [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E97 token=0x6004E97 RVA=0x7D5EE0"); }
    }

    [Token(Token = "0x17000C2B")]
    public BoxCollider[] Colliders
    {
        [Token(Token = "0x6004E98")]
        [Address(RVA = "0x702D20", Offset = "0x701720", VA = "0x180702D20", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06004E98 nativeRVA=0x702D20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Colliders__BackingField;
        }
        [Token(Token = "0x6004E99")]
        [Address(RVA = "0x722B60", Offset = "0x721560", VA = "0x180722B60")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E99 token=0x6004E99 RVA=0x722B60"); }
    }

    [Token(Token = "0x17000C2C")]
    public bool IsOutdoor
    {
        [Token(Token = "0x6004E9A")]
        [Address(RVA = "0x756830", Offset = "0x755230", VA = "0x180756830", Slot = "7")]
        get
        {
            // Reimplemented token=0x06004E9A nativeRVA=0x756830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Outdoor;
        }
    }

    [Token(Token = "0x17000C2D")]
    public bool IsIsolated
    {
        [Token(Token = "0x6004E9B")]
        [Address(RVA = "0x8AB140", Offset = "0x8A9B40", VA = "0x1808AB140", Slot = "8")]
        get
        {
            // Reimplemented token=0x06004E9B nativeRVA=0x8AB140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Isolated;
        }
    }

    [Token(Token = "0x17000C2E")]
    public RoomAmbientData RoomAmbientData
    {
        [Token(Token = "0x6004E9C")]
        [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0", Slot = "10")]
        get
        {
            // Reimplemented token=0x06004E9C nativeRVA=0x7229D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AmbientData;
        }
    }

    [Token(Token = "0x17000C2F")]
    public bool IsValid
    {
        [Token(Token = "0x6004E9D")]
        [Address(RVA = "0x1E4E8C0", Offset = "0x1E4D2C0", VA = "0x181E4E8C0", Slot = "12")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E9D token=0x6004E9D RVA=0x1E4E8C0"); }
    }

    [Token(Token = "0x17000C30")]
    public AudioRoomAreaColliderCache[] ColliderCache
    {
        [Token(Token = "0x6004E9E")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60", Slot = "13")]
        get
        {
            // Reimplemented token=0x06004E9E nativeRVA=0x702D60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._colliderCache;
        }
    }

    [Token(Token = "0x17000C31")]
    public bool IsInitialized
    {
        [Token(Token = "0x6004EA0")]
        [Address(RVA = "0xBD0070", Offset = "0xBCEA70", VA = "0x180BD0070")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06004EA0 nativeRVA=0xBD0070.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsInitialized__BackingField;
        }
        [Token(Token = "0x6004EA1")]
        [Address(RVA = "0xBD0080", Offset = "0xBCEA80", VA = "0x180BD0080")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06004EA1 nativeRVA=0xBD0080.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsInitialized__BackingField = value;
        }
    }

    [Token(Token = "0x17000C32")]
    public short ID
    {
        [Token(Token = "0x6004EA2")]
        [Address(RVA = "0x1E4EAA0", Offset = "0x1E4D4A0", VA = "0x181E4EAA0", Slot = "17")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EA2 token=0x6004EA2 RVA=0x1E4EAA0"); }
    }

    [Token(Token = "0x17000C33")]
    public float RoomSize
    {
        [Token(Token = "0x6004EA3")]
        [Address(RVA = "0x78D420", Offset = "0x78BE20", VA = "0x18078D420", Slot = "9")]
        get
        {
            // Reimplemented token=0x06004EA3 nativeRVA=0x78D420.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._roomSize;
        }
    }

    [Token(Token = "0x17000C34")]
    public Vector3 Position
    {
        [Token(Token = "0x6004EA4")]
        [Address(RVA = "0x1E4EAB0", Offset = "0x1E4D4B0", VA = "0x181E4EAB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EA4 token=0x6004EA4 RVA=0x1E4EAB0"); }
    }

    [Token(Token = "0x17000C35")]
    public Bounds Bounds
    {
        [Token(Token = "0x6004EA5")]
        [Address(RVA = "0x11A10A0", Offset = "0x119FAA0", VA = "0x1811A10A0", Slot = "11")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EA5 token=0x6004EA5 RVA=0x11A10A0"); }
    }

    [Token(Token = "0x6004E9F")]
    [Address(RVA = "0x1E4E8E0", Offset = "0x1E4D2E0", VA = "0x181E4E8E0", Slot = "14")]
    public bool CheckIsolationRelation(ISpatialAudioRoom roomToCheck)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E9F token=0x6004E9F RVA=0x1E4E8E0");
    }

    [Token(Token = "0x6004EA6")]
    [Address(RVA = "0x1E4EAD0", Offset = "0x1E4D4D0", VA = "0x181E4EAD0", Slot = "19")]
    protected virtual void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EA6 token=0x6004EA6 RVA=0x1E4EAD0");
    }

    [Token(Token = "0x6004EA7")]
    [Address(RVA = "0x1E4EAE0", Offset = "0x1E4D4E0", VA = "0x181E4EAE0")]
    private void Subscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EA7 token=0x6004EA7 RVA=0x1E4EAE0");
    }

    [Token(Token = "0x6004EA8")]
    [Address(RVA = "0x1E4ECA0", Offset = "0x1E4D6A0", VA = "0x181E4ECA0")]
    public bool IsRoomConnected(short roomID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EA8 token=0x6004EA8 RVA=0x1E4ECA0");
    }

    [Token(Token = "0x6004EA9")]
    [Address(RVA = "0x1E4ED30", Offset = "0x1E4D730", VA = "0x181E4ED30")]
    public void Initialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EA9 token=0x6004EA9 RVA=0x1E4ED30");
    }

    [Token(Token = "0x6004EAA")]
    [Address(RVA = "0x1E4EF50", Offset = "0x1E4D950", VA = "0x181E4EF50", Slot = "15")]
    public void PlayRoomToneSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EAA token=0x6004EAA RVA=0x1E4EF50");
    }

    [Token(Token = "0x6004EAB")]
    [Address(RVA = "0x1E4EFB0", Offset = "0x1E4D9B0", VA = "0x181E4EFB0", Slot = "16")]
    public void StopRoomToneSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EAB token=0x6004EAB RVA=0x1E4EFB0");
    }

    [Token(Token = "0x6004EAC")]
    [Address(RVA = "0x1E4F010", Offset = "0x1E4DA10", VA = "0x181E4F010")]
    private void CollectConnectedRoomsIds()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EAC token=0x6004EAC RVA=0x1E4F010");
    }

    [Token(Token = "0x6004EAD")]
    [Address(RVA = "0x1E4F230", Offset = "0x1E4DC30", VA = "0x181E4F230")]
    private void GetAreaColliders()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EAD token=0x6004EAD RVA=0x1E4F230");
    }

    [Token(Token = "0x6004EAE")]
    [Address(RVA = "0x1E4F470", Offset = "0x1E4DE70", VA = "0x181E4F470")]
    public bool IsRoomValid()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EAE token=0x6004EAE RVA=0x1E4F470");
    }

    [Token(Token = "0x6004EAF")]
    [Address(RVA = "0x1E4F750", Offset = "0x1E4E150", VA = "0x181E4F750")]
    private void AppendRoomToPortal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EAF token=0x6004EAF RVA=0x1E4F750");
    }

    [Token(Token = "0x6004EB0")]
    [Address(RVA = "0x1E4F910", Offset = "0x1E4E310", VA = "0x181E4F910")]
    private void AddAllPortals()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EB0 token=0x6004EB0 RVA=0x1E4F910");
    }

    [Token(Token = "0x6004EB1")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void SetRoomName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EB1 token=0x6004EB1 RVA=0x6C2000");
    }

    [Token(Token = "0x6004EB2")]
    [Address(RVA = "0x1E4FAE0", Offset = "0x1E4E4E0", VA = "0x181E4FAE0")]
    private void AudioTriggerAreaEventArgsHandle(object sender, AudioTriggerAreaEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EB2 token=0x6004EB2 RVA=0x1E4FAE0");
    }

    [Token(Token = "0x6004EB3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "20")]
    protected virtual void OnTriggerEvent(AudioTriggerAreaEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EB3 token=0x6004EB3 RVA=0x6C2000");
    }

    [Token(Token = "0x6004EB4")]
    [Address(RVA = "0x1E4FE10", Offset = "0x1E4E810", VA = "0x181E4FE10")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EB4 token=0x6004EB4 RVA=0x1E4FE10");
    }

    [Token(Token = "0x6004EB5")]
    [Address(RVA = "0x1E4FE70", Offset = "0x1E4E870", VA = "0x181E4FE70")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EB5 token=0x6004EB5 RVA=0x1E4FE70");
    }

    [Token(Token = "0x6004EB6")]
    [Address(RVA = "0x1E50060", Offset = "0x1E4EA60", VA = "0x181E50060")]
    public void Clear(int playerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EB6 token=0x6004EB6 RVA=0x1E50060");
    }

    [Token(Token = "0x6004EB7")]
    [Address(RVA = "0x1E501F0", Offset = "0x1E4EBF0", VA = "0x181E501F0")]
    private void Unsubscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EB7 token=0x6004EB7 RVA=0x1E501F0");
    }

    [Token(Token = "0x6004EB8")]
    [Address(RVA = "0x1E503B0", Offset = "0x1E4EDB0", VA = "0x181E503B0")]
    private float CalculateSize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EB8 token=0x6004EB8 RVA=0x1E503B0");
    }

    [Token(Token = "0x6004EB9")]
    [Address(RVA = "0x1E50470", Offset = "0x1E4EE70", VA = "0x181E50470")]
    public bool IsConnected(int targetRoomID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EB9 token=0x6004EB9 RVA=0x1E50470");
    }

    [Token(Token = "0x6004EBA")]
    [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750", Slot = "18")]
    public List<ISpatialPortal> GetPortals()
    {
        // Reimplemented token=0x06004EBA nativeRVA=0x722750.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this.allPortals;
    }

    [Token(Token = "0x6004EBB")]
    [Address(RVA = "0x1E505F0", Offset = "0x1E4EFF0", VA = "0x181E505F0")]
    private Bounds GetRoomBounds()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EBB token=0x6004EBB RVA=0x1E505F0");
    }

    [Token(Token = "0x6004EBC")]
    [Address(RVA = "0x1E51380", Offset = "0x1E4FD80", VA = "0x181E51380")]
    public SpatialAudioRoom()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EBC token=0x6004EBC RVA=0x1E51380");
    }
}
