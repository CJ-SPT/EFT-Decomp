// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using BitPacking;
using Diz.LanguageExtensions;
using EFT.CameraControl;
using EFT.Game.Spawning;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x20016C8")]
public sealed class GamePerson : MonoBehaviour, IPlayer
{
    [Token(Token = "0x400881F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [SerializeField]
    private int _raidId;

    [Token(Token = "0x4008820")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
    [SerializeField]
    private int _id;

    [Token(Token = "0x4008821")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [SerializeField]
    private string _profileId;

    [Token(Token = "0x4008822")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [SerializeField]
    private ESpawnCategory _category;

    [Token(Token = "0x4008823")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
    [SerializeField]
    private EPlayerSide _side;

    [Token(Token = "0x4008824")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [SerializeField]
    private string _groupId;

    [Token(Token = "0x4008825")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [SerializeField]
    private string _teamId;

    [Token(Token = "0x4008826")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [SerializeField]
    private string _infiltration;

    [Token(Token = "0x4008827")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    [SerializeField]
    private string _botZoneName;

    [Token(Token = "0x4008828")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private Action<IPlayer> m_OnIPlayerDeadOrUnspawn;

    [Token(Token = "0x4008829")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private bool IsInBufferZone__BackingField;

    [Token(Token = "0x400882A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x64")]
    [CompilerGenerated]
    private EPlayerBtrState BtrState__BackingField;

    [Token(Token = "0x400882B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private readonly Vector2 Rotation__BackingField;

    [Token(Token = "0x400882C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private readonly Vector3 Velocity__BackingField;

    [Token(Token = "0x400882D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x7C")]
    [CompilerGenerated]
    private readonly byte ChannelIndex__BackingField;

    [Token(Token = "0x400882E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private readonly ECameraType VisibleToCameraType__BackingField;

    [Token(Token = "0x400882F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x84")]
    [CompilerGenerated]
    private readonly bool IsVisibleToCamera__BackingField;

    [Token(Token = "0x170015CE")]
    public int Id
    {
        [Token(Token = "0x6009427")]
        [Address(RVA = "0x70EAE0", Offset = "0x70D4E0", VA = "0x18070EAE0", Slot = "5")]
        get
        {
            // Reimplemented token=0x06009427 nativeRVA=0x70EAE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._id;
        }
    }

    [Token(Token = "0x170015CF")]
    public int RaidId
    {
        [Token(Token = "0x6009428")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0", Slot = "4")]
        get
        {
            // Reimplemented token=0x06009428 nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._raidId;
        }
    }

    [Token(Token = "0x170015D0")]
    public string ProfileId
    {
        [Token(Token = "0x6009429")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "19")]
        get
        {
            // Reimplemented token=0x06009429 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._profileId;
        }
    }

    [Token(Token = "0x170015D1")]
    public EPlayerSide Side
    {
        [Token(Token = "0x600942A")]
        [Address(RVA = "0x70EAD0", Offset = "0x70D4D0", VA = "0x18070EAD0", Slot = "6")]
        get
        {
            // Reimplemented token=0x0600942A nativeRVA=0x70EAD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._side;
        }
        [Token(Token = "0x600942B")]
        [Address(RVA = "0x75CC70", Offset = "0x75B670", VA = "0x18075CC70")]
        set
        {
            // Reimplemented token=0x0600942B nativeRVA=0x75CC70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._side = value;
        }
    }

    [Token(Token = "0x170015D2")]
    public bool IsAI
    {
        [Token(Token = "0x600942C")]
        [Address(RVA = "0x24EC5D0", Offset = "0x24EAFD0", VA = "0x1824EC5D0", Slot = "17")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600942C token=0x600942C RVA=0x24EC5D0"); }
    }

    [Token(Token = "0x170015D3")]
    public bool IsInBufferZone
    {
        [Token(Token = "0x6009433")]
        [Address(RVA = "0x8C8230", Offset = "0x8C6C30", VA = "0x1808C8230", Slot = "35")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009433 nativeRVA=0x8C8230.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsInBufferZone__BackingField;
        }
        [Token(Token = "0x6009434")]
        [Address(RVA = "0x7A4C60", Offset = "0x7A3660", VA = "0x1807A4C60", Slot = "36")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06009434 nativeRVA=0x7A4C60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsInBufferZone__BackingField = value;
        }
    }

    [Token(Token = "0x170015D4")]
    public EPlayerBtrState BtrState
    {
        [Token(Token = "0x6009435")]
        [Address(RVA = "0x120DAE0", Offset = "0x120C4E0", VA = "0x18120DAE0", Slot = "37")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009435 nativeRVA=0x120DAE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BtrState__BackingField;
        }
        [Token(Token = "0x6009436")]
        [Address(RVA = "0x120DAF0", Offset = "0x120C4F0", VA = "0x18120DAF0", Slot = "38")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06009436 nativeRVA=0x120DAF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.BtrState__BackingField = value;
        }
    }

    [Token(Token = "0x170015D5")]
    public bool StateIsSuitableForHandInput
    {
        [Token(Token = "0x6009437")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "39")]
        get
        {
            // Reimplemented token=0x06009437 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x170015D6")]
    public Vector2 Rotation
    {
        [Token(Token = "0x600943C")]
        [Address(RVA = "0xF03D50", Offset = "0xF02750", VA = "0x180F03D50", Slot = "44")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600943C token=0x600943C RVA=0xF03D50"); }
    }

    [Token(Token = "0x170015D7")]
    public Vector3 Velocity
    {
        [Token(Token = "0x600943E")]
        [Address(RVA = "0x15E1180", Offset = "0x15DFB80", VA = "0x1815E1180", Slot = "46")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600943E token=0x600943E RVA=0x15E1180"); }
    }

    [Token(Token = "0x170015D8")]
    public byte ChannelIndex
    {
        [Token(Token = "0x6009440")]
        [Address(RVA = "0x1A08D30", Offset = "0x1A07730", VA = "0x181A08D30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009440 nativeRVA=0x1A08D30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ChannelIndex__BackingField;
        }
    }

    [Token(Token = "0x170015D9")]
    public ICharacterController CharacterController
    {
        [Token(Token = "0x6009441")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "28")]
        get
        {
            // Reimplemented token=0x06009441 nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x170015DA")]
    public PlayerBody PlayerBody
    {
        [Token(Token = "0x6009442")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "27")]
        get
        {
            // Reimplemented token=0x06009442 nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x170015DB")]
    public bool IsYourPlayer
    {
        [Token(Token = "0x6009443")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "26")]
        get
        {
            // Reimplemented token=0x06009443 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x170015DC")]
    public ESpawnCategory Category
    {
        [Token(Token = "0x6009444")]
        [Address(RVA = "0x7C63F0", Offset = "0x7C4DF0", VA = "0x1807C63F0")]
        get
        {
            // Reimplemented token=0x06009444 nativeRVA=0x7C63F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._category;
        }
        [Token(Token = "0x6009445")]
        [Address(RVA = "0x7C6400", Offset = "0x7C4E00", VA = "0x1807C6400")]
        set
        {
            // Reimplemented token=0x06009445 nativeRVA=0x7C6400.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._category = value;
        }
    }

    [Token(Token = "0x170015DD")]
    public Vector3 Position
    {
        [Token(Token = "0x6009446")]
        [Address(RVA = "0x11FD4B0", Offset = "0x11FBEB0", VA = "0x1811FD4B0", Slot = "10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009446 token=0x6009446 RVA=0x11FD4B0"); }
    }

    [Token(Token = "0x170015DE")]
    public Vector3 LookDirection
    {
        [Token(Token = "0x6009447")]
        [Address(RVA = "0x24EC800", Offset = "0x24EB200", VA = "0x1824EC800", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009447 token=0x6009447 RVA=0x24EC800"); }
    }

    [Token(Token = "0x170015DF")]
    public string GroupId
    {
        [Token(Token = "0x6009448")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150", Slot = "7")]
        get
        {
            // Reimplemented token=0x06009448 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._groupId;
        }
        [Token(Token = "0x6009449")]
        [Address(RVA = "0x72C160", Offset = "0x72AB60", VA = "0x18072C160")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009449 token=0x6009449 RVA=0x72C160"); }
    }

    [Token(Token = "0x170015E0")]
    public string TeamId
    {
        [Token(Token = "0x600944A")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0", Slot = "8")]
        get
        {
            // Reimplemented token=0x0600944A nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._teamId;
        }
        [Token(Token = "0x600944B")]
        [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600944B token=0x600944B RVA=0x7397B0"); }
    }

    [Token(Token = "0x170015E1")]
    public string Infiltration
    {
        [Token(Token = "0x600944C")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        get
        {
            // Reimplemented token=0x0600944C nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._infiltration;
        }
    }

    [Token(Token = "0x170015E2")]
    public BifacialTransform Transform
    {
        [Token(Token = "0x600944D")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "11")]
        get
        {
            // Reimplemented token=0x0600944D nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x170015E3")]
    public BifacialTransform WeaponRoot
    {
        [Token(Token = "0x600944E")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "12")]
        get
        {
            // Reimplemented token=0x0600944E nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x170015E4")]
    public IHealthController HealthController
    {
        [Token(Token = "0x600944F")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "13")]
        get
        {
            // Reimplemented token=0x0600944F nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x170015E5")]
    public Profile Profile
    {
        [Token(Token = "0x6009450")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "14")]
        get
        {
            // Reimplemented token=0x06009450 nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x170015E6")]
    public Player GetPlayer
    {
        [Token(Token = "0x6009451")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0")]
        get
        {
            // Reimplemented token=0x06009451 nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x170015E7")]
    public PlayerBones PlayerBones
    {
        [Token(Token = "0x6009452")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "25")]
        get
        {
            // Reimplemented token=0x06009452 nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x170015E8")]
    public IAIData AIData
    {
        [Token(Token = "0x6009453")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "15")]
        get
        {
            // Reimplemented token=0x06009453 nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x170015E9")]
    public PlayerLoyaltyData Loyalty
    {
        [Token(Token = "0x6009454")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "16")]
        get
        {
            // Reimplemented token=0x06009454 nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x170015EA")]
    public Dictionary<BodyPartType, EnemyPart> MainParts
    {
        [Token(Token = "0x6009455")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "18")]
        get
        {
            // Reimplemented token=0x06009455 nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x170015EB")]
    public string AccountId
    {
        [Token(Token = "0x6009456")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "20")]
        get
        {
            // Reimplemented token=0x06009456 nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x170015EC")]
    public InventoryController InventoryController
    {
        [Token(Token = "0x6009457")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "21")]
        get
        {
            // Reimplemented token=0x06009457 nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x170015ED")]
    public PlayerRecorderController RecorderController
    {
        [Token(Token = "0x6009458")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "24")]
        get
        {
            // Reimplemented token=0x06009458 nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x170015EE")]
    public IPlayerSearchController SearchController
    {
        [Token(Token = "0x6009459")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "22")]
        get
        {
            // Reimplemented token=0x06009459 nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x170015EF")]
    public Player.EUpdateMode ArmsUpdateMode
    {
        [Token(Token = "0x600945A")]
        [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "49")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600945A token=0x600945A RVA=0x90B070"); }
    }

    [Token(Token = "0x170015F0")]
    public EUpdateQueue ArmsUpdateQueue
    {
        [Token(Token = "0x600945B")]
        [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600945B token=0x600945B RVA=0x90B070"); }
    }

    [Token(Token = "0x170015F1")]
    public ECameraType VisibleToCameraType
    {
        [Token(Token = "0x600945C")]
        [Address(RVA = "0xBAC3F0", Offset = "0xBAADF0", VA = "0x180BAC3F0", Slot = "51")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600945C nativeRVA=0xBAC3F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.VisibleToCameraType__BackingField;
        }
    }

    [Token(Token = "0x170015F2")]
    public bool IsVisibleToCamera
    {
        [Token(Token = "0x600945D")]
        [Address(RVA = "0xE486A0", Offset = "0xE470A0", VA = "0x180E486A0", Slot = "52")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600945D nativeRVA=0xE486A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsVisibleToCamera__BackingField;
        }
    }

    [Token(Token = "0x14000195")]
    public event Action<IPlayer> OnIPlayerDeadOrUnspawn
    {
        [Token(Token = "0x6009431")]
        [Address(RVA = "0x24EC5E0", Offset = "0x24EAFE0", VA = "0x1824EC5E0", Slot = "33")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009431 token=0x6009431 RVA=0x24EC5E0"); }
        [Token(Token = "0x6009432")]
        [Address(RVA = "0x24EC6F0", Offset = "0x24EB0F0", VA = "0x1824EC6F0", Slot = "34")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009432 token=0x6009432 RVA=0x24EC6F0"); }
    }

    [Token(Token = "0x6009425")]
    [Address(RVA = "0x24EC080", Offset = "0x24EAA80", VA = "0x1824EC080")]
    public static GamePerson Create(
        Vector3 position,
        Quaternion rotation,
        int id,
        string profileId,
        ESpawnCategory category,
        EPlayerSide side,
        [Optional] string name,
        [Optional] string groupId,
        [Optional] string infiltration,
        [Optional] string botZoneName
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009425 token=0x6009425 RVA=0x24EC080");
    }

    [Token(Token = "0x6009426")]
    [Address(RVA = "0x24EC550", Offset = "0x24EAF50", VA = "0x1824EC550")]
    public static GamePerson Create(GamePersonArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009426 token=0x6009426 RVA=0x24EC550");
    }

    [Token(Token = "0x600942D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "29")]
    public void OnDeserializeFromServer(byte channelId, IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600942D token=0x600942D RVA=0x6C2000");
    }

    [Token(Token = "0x600942E")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "30")]
    public RadioTransmitterRecodableComponent FindRadioTransmitter()
    {
        // Reimplemented token=0x0600942E nativeRVA=0x6C36F0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return null;
    }

    [Token(Token = "0x600942F")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "31")]
    public CultistAmulet FindCultistAmulet()
    {
        // Reimplemented token=0x0600942F nativeRVA=0x6C36F0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return null;
    }

    [Token(Token = "0x6009430")]
    [Address(RVA = "0x80C2D0", Offset = "0x80ACD0", VA = "0x18080C2D0", Slot = "32")]
    public bool HasMarkOfUnknown(out MarkOfUnknown markOfUnknown)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009430 token=0x6009430 RVA=0x80C2D0");
    }

    [Token(Token = "0x6009438")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "40")]
    public void SetInteractInHands(EInteraction interaction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009438 token=0x6009438 RVA=0x6C2000");
    }

    [Token(Token = "0x6009439")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "41")]
    public void PlantItemLocalOnly(Item item, string zone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009439 token=0x6009439 RVA=0x6C2000");
    }

    [Token(Token = "0x600943A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "42")]
    public void UpdateInteractionCast()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600943A token=0x600943A RVA=0x6C2000");
    }

    [Token(Token = "0x600943B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "43")]
    public void HandleFlareSuccessEvent(Vector3 position, AmmoTemplate ammoTemplate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600943B token=0x600943B RVA=0x6C2000");
    }

    [Token(Token = "0x600943D")]
    [Address(RVA = "0x6E30E0", Offset = "0x6E1AE0", VA = "0x1806E30E0", Slot = "45")]
    public Vector3 PlayerColliderPointOnCenterAxis(float relativeHeight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600943D token=0x600943D RVA=0x6E30E0");
    }

    [Token(Token = "0x600943F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600943F token=0x600943F RVA=0x6C2000");
    }

    [Token(Token = "0x600945E")]
    [Address(RVA = "0x24ECC10", Offset = "0x24EB610", VA = "0x1824ECC10")]
    public void OnDrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600945E token=0x600945E RVA=0x24ECC10");
    }

    [Token(Token = "0x600945F")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "47")]
    public IAnimator GetArmsAnimatorCommon()
    {
        // Reimplemented token=0x0600945F nativeRVA=0x6C36F0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return null;
    }

    [Token(Token = "0x6009460")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "48")]
    public void SetArmsAnimatorCommon(IAnimator animator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009460 token=0x6009460 RVA=0x6C2000");
    }

    [Token(Token = "0x6009461")]
    [Address(RVA = "0x24EDE60", Offset = "0x24EC860", VA = "0x1824EDE60", Slot = "23")]
    public Option<Item> FindItemById(MongoID itemId, bool checkDistance = true, bool checkOwnership = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009461 token=0x6009461 RVA=0x24EDE60");
    }

    [Token(Token = "0x6009462")]
    [Address(RVA = "0x24EDF60", Offset = "0x24EC960", VA = "0x1824EDF60")]
    public GamePerson()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009462 token=0x6009462 RVA=0x24EDF60");
    }
}
