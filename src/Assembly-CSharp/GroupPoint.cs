// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000155")]
public class GroupPoint : IClosePoint, IPositionPoint, IAICorePointLink
{
    [Token(Token = "0x40007EB")]
    public const float GROUP_POINT_NAV_SAMPLE_DIST = 1f;

    [Token(Token = "0x40007EC")]
    public const int BASE_HIDE_VAL = 51;

    [Token(Token = "0x40007ED")]
    public const float CHECK_CAN_HIDE_STAY = 1.272f;

    [Token(Token = "0x40007EE")]
    public const float LIGHT_WALL_ANG = 57f;

    [Token(Token = "0x40007EF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    [SerializeField]
    public Vector3 FirePosition;

    [Token(Token = "0x40007F0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
    [SerializeField]
    public int Index;

    [Token(Token = "0x40007F1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [SerializeField]
    public PointWithNeighborType PointWithNeighborType;

    [Token(Token = "0x40007F2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
    [SerializeField]
    private Vector3 _position;

    [Token(Token = "0x40007F3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    public bool AlwaysGood;

    [Token(Token = "0x40007F4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
    public CoverLevel CoverLevel;

    [Token(Token = "0x40007F5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    public int Id;

    [Token(Token = "0x40007F6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    public CoverPointDefenceInfo DefenceInfo;

    [Token(Token = "0x40007F7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    public Vector3? AltPosition;

    [Token(Token = "0x40007F8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    public Vector3 WallDirection;

    [Token(Token = "0x40007F9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x64")]
    public CoverType CoverType;

    [Token(Token = "0x40007FA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    public ECoverPointSpecial Special;

    [Token(Token = "0x40007FB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x6C")]
    public EnvironmentType EnvironmentType;

    [Token(Token = "0x40007FC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    public int IdEnvironment;

    [Token(Token = "0x40007FD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x74")]
    public int ConnectionGroup;

    [Token(Token = "0x40007FE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    public bool CanLookLeft;

    [Token(Token = "0x40007FF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x79")]
    public bool CanLookRight;

    [Token(Token = "0x4000800")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x7A")]
    public bool BordersLightHave;

    [Token(Token = "0x4000801")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x7C")]
    public Vector3 LeftBorderLight;

    [Token(Token = "0x4000802")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    public Vector3 RightBorderLight;

    [Token(Token = "0x4000803")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x94")]
    public BotTiltType TiltType;

    [Token(Token = "0x4000804")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    public bool IsGoodInsideBuilding;

    [Token(Token = "0x4000805")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    public List<GroupPointWay> NeighbourhoodsWays;

    [Token(Token = "0x4000806")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    public List<int> NeighbourhoodsWaysIds;

    [Token(Token = "0x4000807")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    public int ParentNavPoint;

    [Token(Token = "0x4000808")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB4")]
    public int CorePointId;

    [Token(Token = "0x4000809")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private Dictionary<int, CustomNavigationPoint> _childs;

    [Token(Token = "0x400080A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private GroupPointInaGame _inGame;

    [Token(Token = "0x400080B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    public int PlaceId;

    [Token(Token = "0x400080C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xCC")]
    [CompilerGenerated]
    private float MagnitudeForSort__BackingField;

    [Token(Token = "0x400080D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [CompilerGenerated]
    private int CounterId__BackingField;

    [Token(Token = "0x400080E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private AICorePoint _corePoint;

    [Token(Token = "0x1700025E")]
    public Vector3 Position
    {
        [Token(Token = "0x60008B0")]
        [Address(RVA = "0x75CC30", Offset = "0x75B630", VA = "0x18075CC30", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008B0 token=0x60008B0 RVA=0x75CC30"); }
    }

    [Token(Token = "0x1700025F")]
    public float DefenceLevel
    {
        [Token(Token = "0x60008B1")]
        [Address(RVA = "0x1B6A1C0", Offset = "0x1B68BC0", VA = "0x181B6A1C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008B1 token=0x60008B1 RVA=0x1B6A1C0"); }
    }

    [Token(Token = "0x17000260")]
    public float MagnitudeForSort
    {
        [Token(Token = "0x60008B2")]
        [Address(RVA = "0xFCDAD0", Offset = "0xFCC4D0", VA = "0x180FCDAD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060008B2 nativeRVA=0xFCDAD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MagnitudeForSort__BackingField;
        }
        [Token(Token = "0x60008B3")]
        [Address(RVA = "0x1B6A1E0", Offset = "0x1B68BE0", VA = "0x181B6A1E0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060008B3 nativeRVA=0x1B6A1E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MagnitudeForSort__BackingField = value;
        }
    }

    [Token(Token = "0x17000261")]
    public int CounterId
    {
        [Token(Token = "0x60008B4")]
        [Address(RVA = "0x729A30", Offset = "0x728430", VA = "0x180729A30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060008B4 nativeRVA=0x729A30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CounterId__BackingField;
        }
        [Token(Token = "0x60008B5")]
        [Address(RVA = "0x729A40", Offset = "0x728440", VA = "0x180729A40")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060008B5 nativeRVA=0x729A40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CounterId__BackingField = value;
        }
    }

    [Token(Token = "0x17000262")]
    public bool IsSpotted
    {
        [Token(Token = "0x60008B6")]
        [Address(RVA = "0x1B6A1F0", Offset = "0x1B68BF0", VA = "0x181B6A1F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008B6 token=0x60008B6 RVA=0x1B6A1F0"); }
    }

    [Token(Token = "0x17000263")]
    public int HideLevel
    {
        [Token(Token = "0x60008B7")]
        [Address(RVA = "0xF1AE60", Offset = "0xF19860", VA = "0x180F1AE60")]
        get
        {
            // Reimplemented token=0x060008B7 nativeRVA=0xF1AE60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return 51;
        }
    }

    [Token(Token = "0x17000264")]
    public int OwnerInGame
    {
        [Token(Token = "0x60008B8")]
        [Address(RVA = "0x1B6A280", Offset = "0x1B68C80", VA = "0x181B6A280")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008B8 token=0x60008B8 RVA=0x1B6A280"); }
    }

    [Token(Token = "0x17000265")]
    public AICorePoint CorePointInGame
    {
        [Token(Token = "0x60008B9")]
        [Address(RVA = "0x722DE0", Offset = "0x7217E0", VA = "0x180722DE0", Slot = "6")]
        get
        {
            // Reimplemented token=0x060008B9 nativeRVA=0x722DE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._corePoint;
        }
    }

    [Token(Token = "0x60008BA")]
    [Address(RVA = "0x1B6A2A0", Offset = "0x1B68CA0", VA = "0x181B6A2A0")]
    public GroupPoint(
        int id,
        NavPoint point,
        Vector3 position,
        Vector3? altPos,
        AICorePoint corePoint,
        [Optional] [DefaultParameterValue(1)] CoverLevel coverLevel,
        [Optional] [DefaultParameterValue(false)] bool alwaysGood,
        [Optional] Vector3 wallDirection,
        [Optional] Vector3 firePosition,
        PointWithNeighborType pointWithNeighborType = PointWithNeighborType.cover
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008BA token=0x60008BA RVA=0x1B6A2A0");
    }

    [Token(Token = "0x60008BB")]
    [Address(RVA = "0x729A00", Offset = "0x728400", VA = "0x180729A00")]
    public void SetPlaceId(int placeId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008BB token=0x60008BB RVA=0x729A00");
    }

    [Token(Token = "0x60008BC")]
    [Address(RVA = "0x1B6A6E0", Offset = "0x1B690E0", VA = "0x181B6A6E0")]
    public void InitLightBorders()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008BC token=0x60008BC RVA=0x1B6A6E0");
    }

    [Token(Token = "0x60008BD")]
    [Address(RVA = "0x1B6A8F0", Offset = "0x1B692F0", VA = "0x181B6A8F0", Slot = "4")]
    public bool IsSameMeaning(IClosePoint p1, float sDist, out IClosePoint worst)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008BD token=0x60008BD RVA=0x1B6A8F0");
    }

    [Token(Token = "0x60008BE")]
    [Address(RVA = "0x1B6AA60", Offset = "0x1B69460", VA = "0x181B6AA60")]
    public CustomNavigationPoint CreateCustomNavigationPoint(int botOwnerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008BE token=0x60008BE RVA=0x1B6AA60");
    }

    [Token(Token = "0x60008BF")]
    [Address(RVA = "0x1B6AB70", Offset = "0x1B69570", VA = "0x181B6AB70")]
    public void ClearRuntime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008BF token=0x60008BF RVA=0x1B6AB70");
    }

    [Token(Token = "0x60008C0")]
    [Address(RVA = "0x1B6AD30", Offset = "0x1B69730", VA = "0x181B6AD30")]
    public void InitForGame(AICorePointHolder corePointHolder)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008C0 token=0x60008C0 RVA=0x1B6AD30");
    }

    [Token(Token = "0x60008C1")]
    [Address(RVA = "0x1B6B0F0", Offset = "0x1B69AF0", VA = "0x181B6B0F0")]
    public void CalcDefenceLevel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008C1 token=0x60008C1 RVA=0x1B6B0F0");
    }

    [Token(Token = "0x60008C2")]
    [Address(RVA = "0x1B6B1C0", Offset = "0x1B69BC0", VA = "0x181B6B1C0")]
    public void DrawGizmos(bool withEdges, bool withCore, float upRay = -1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008C2 token=0x60008C2 RVA=0x1B6B1C0");
    }

    [Token(Token = "0x60008C3")]
    [Address(RVA = "0x75CC50", Offset = "0x75B650", VA = "0x18075CC50")]
    public void SetPosition(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008C3 token=0x60008C3 RVA=0x75CC50");
    }

    [Token(Token = "0x60008C4")]
    [Address(RVA = "0x1B6BD10", Offset = "0x1B6A710", VA = "0x181B6BD10")]
    public CustomNavigationPoint GetById(int botId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008C4 token=0x60008C4 RVA=0x1B6BD10");
    }

    [Token(Token = "0x60008C5")]
    [Address(RVA = "0x1B6BD70", Offset = "0x1B6A770", VA = "0x181B6BD70")]
    public void AddConnectedGroupPoint(GroupPointWay way)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008C5 token=0x60008C5 RVA=0x1B6BD70");
    }

    [Token(Token = "0x60008C6")]
    [Address(RVA = "0x1B6BE40", Offset = "0x1B6A840", VA = "0x181B6BE40")]
    public bool IsFreeById(int botId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008C6 token=0x60008C6 RVA=0x1B6BE40");
    }

    [Token(Token = "0x60008C7")]
    [Address(RVA = "0x1B6BE70", Offset = "0x1B6A870", VA = "0x181B6BE70")]
    public void Spotted(float period)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008C7 token=0x60008C7 RVA=0x1B6BE70");
    }

    [Token(Token = "0x60008C8")]
    [Address(RVA = "0x1B6BF40", Offset = "0x1B6A940", VA = "0x181B6BF40")]
    public void Block()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008C8 token=0x60008C8 RVA=0x1B6BF40");
    }

    [Token(Token = "0x60008C9")]
    [Address(RVA = "0x1B6BF60", Offset = "0x1B6A960", VA = "0x181B6BF60")]
    public void Unblock()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008C9 token=0x60008C9 RVA=0x1B6BF60");
    }

    [Token(Token = "0x60008CA")]
    [Address(RVA = "0x1B6BF80", Offset = "0x1B6A980", VA = "0x181B6BF80")]
    public void RemoveWay(GroupPointWay target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008CA token=0x60008CA RVA=0x1B6BF80");
    }

    [Token(Token = "0x60008CB")]
    [Address(RVA = "0x1B6C010", Offset = "0x1B6AA10", VA = "0x181B6C010")]
    public void SetOwner(int owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008CB token=0x60008CB RVA=0x1B6C010");
    }

    [Token(Token = "0x60008CC")]
    [Address(RVA = "0x1B6C030", Offset = "0x1B6AA30", VA = "0x181B6C030")]
    private void InitLookSides()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008CC token=0x60008CC RVA=0x1B6C030");
    }

    [Token(Token = "0x60008CD")]
    [Address(RVA = "0x1B6C440", Offset = "0x1B6AE40", VA = "0x181B6C440")]
    private bool CheckSideToHoles(Vector3? sidePos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008CD token=0x60008CD RVA=0x1B6C440");
    }

    [Token(Token = "0x60008CE")]
    [Address(RVA = "0x1B6C870", Offset = "0x1B6B270", VA = "0x181B6C870")]
    private void InitTilt()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008CE token=0x60008CE RVA=0x1B6C870");
    }

    [Token(Token = "0x60008CF")]
    [Address(RVA = "0x1B6C9E0", Offset = "0x1B6B3E0", VA = "0x181B6C9E0")]
    public void ResetNeighborhoodsLists()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008CF token=0x60008CF RVA=0x1B6C9E0");
    }
}
