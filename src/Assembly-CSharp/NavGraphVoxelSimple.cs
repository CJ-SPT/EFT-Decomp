// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

[Serializable]
[Token(Token = "0x20002B0")]
public class NavGraphVoxelSimple : NavGraphVoxelBase
{
    [Token(Token = "0x4000DC8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [SerializeField]
    private int _closetsPointId;

    [NonSerialized]
    [Token(Token = "0x4000DC9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    public List<AILootPoint> LootPoints;

    [NonSerialized]
    [Token(Token = "0x4000DCA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    public List<AIExfiltrationPoint> ExfiltrationPoints;

    [NonSerialized]
    [Token(Token = "0x4000DCB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    public List<GroupPoint> Points;

    [NonSerialized]
    [Token(Token = "0x4000DCC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    public List<NavMeshDoorLink> DoorLinks;

    [NonSerialized]
    [Token(Token = "0x4000DCD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    public List<BotOwner> BotsInside;

    [Token(Token = "0x4000DCE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    public List<PlantedMineAIInfo> Mines;

    [NonSerialized]
    [Token(Token = "0x4000DCF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    public List<IPositionPoint> PlacesToAvoid;

    [Token(Token = "0x4000DD0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    public bool HaveNavMesh;

    [Token(Token = "0x4000DD1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    public List<int> PointsIds;

    [Token(Token = "0x4000DD2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    public List<int> EntrancesIds;

    [Token(Token = "0x4000DD3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    public List<int> DoorLinksIds;

    [Token(Token = "0x4000DD4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    public List<int> LootPointsIds;

    [Token(Token = "0x4000DD5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    public List<int> ExfiltrationPointsIds;

    [NonSerialized]
    [Token(Token = "0x4000DD6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private GroupPoint PointStartSearch__BackingField;

    [Token(Token = "0x17000408")]
    public bool HaveStartPointId
    {
        [Token(Token = "0x6000FDC")]
        [Address(RVA = "0x22DA0C0", Offset = "0x22D8AC0", VA = "0x1822DA0C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FDC token=0x6000FDC RVA=0x22DA0C0"); }
    }

    [Token(Token = "0x17000409")]
    public GroupPoint PointStartSearch
    {
        [Token(Token = "0x6000FDD")]
        [Address(RVA = "0x702D40", Offset = "0x701740", VA = "0x180702D40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000FDD nativeRVA=0x702D40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PointStartSearch__BackingField;
        }
        [Token(Token = "0x6000FDE")]
        [Address(RVA = "0x722AA0", Offset = "0x7214A0", VA = "0x180722AA0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FDE token=0x6000FDE RVA=0x722AA0"); }
    }

    [Token(Token = "0x6000FDF")]
    [Address(RVA = "0x22DA0D0", Offset = "0x22D8AD0", VA = "0x1822DA0D0")]
    public NavGraphVoxelSimple(Vector3 pos, int indexX, int indexY, int indexZ, int id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FDF token=0x6000FDF RVA=0x22DA0D0");
    }

    [Token(Token = "0x6000FE0")]
    [Address(RVA = "0x22DA710", Offset = "0x22D9110", VA = "0x1822DA710")]
    public void AddCover(GroupPoint cover)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FE0 token=0x6000FE0 RVA=0x22DA710");
    }

    [Token(Token = "0x6000FE1")]
    [Address(RVA = "0x22DA7E0", Offset = "0x22D91E0", VA = "0x1822DA7E0")]
    public void AddMine(PlantedMineAIInfo mine)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FE1 token=0x6000FE1 RVA=0x22DA7E0");
    }

    [Token(Token = "0x6000FE2")]
    [Address(RVA = "0x22DA880", Offset = "0x22D9280", VA = "0x1822DA880")]
    public void RemoveMine(PlantedMineAIInfo mine)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FE2 token=0x6000FE2 RVA=0x22DA880");
    }

    [Token(Token = "0x6000FE3")]
    [Address(RVA = "0x22DA8E0", Offset = "0x22D92E0", VA = "0x1822DA8E0")]
    public void AddPlaceToAvoid(IPositionPoint mine)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FE3 token=0x6000FE3 RVA=0x22DA8E0");
    }

    [Token(Token = "0x6000FE4")]
    [Address(RVA = "0x22DA9E0", Offset = "0x22D93E0", VA = "0x1822DA9E0")]
    public void RemovePlaceToAvoid(IPositionPoint mine)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FE4 token=0x6000FE4 RVA=0x22DA9E0");
    }

    [Token(Token = "0x6000FE5")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void AddNeightbourhood(NavGraphVoxelSimple voxel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FE5 token=0x6000FE5 RVA=0x6C2000");
    }

    [Token(Token = "0x6000FE6")]
    [Address(RVA = "0x22DAA40", Offset = "0x22D9440", VA = "0x1822DAA40")]
    public void SetClosestsPoint(GroupPoint closetsPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FE6 token=0x6000FE6 RVA=0x22DAA40");
    }

    [Token(Token = "0x6000FE7")]
    [Address(RVA = "0x22D8820", Offset = "0x22D7220", VA = "0x1822D8820")]
    public Vector3 GetSize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FE7 token=0x6000FE7 RVA=0x22D8820");
    }

    [Token(Token = "0x6000FE8")]
    [Address(RVA = "0x22DAAB0", Offset = "0x22D94B0", VA = "0x1822DAAB0")]
    public GroupPoint FindClosest(int botId, Vector3 pos, bool noRestrictions)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FE8 token=0x6000FE8 RVA=0x22DAAB0");
    }

    [Token(Token = "0x6000FE9")]
    [Address(RVA = "0x22DAC70", Offset = "0x22D9670", VA = "0x1822DAC70")]
    [CanBeNull]
    public GroupPoint FindClosestPoint(
        int botId,
        Vector3 pos,
        [Optional] [DefaultParameterValue(false)] bool noRestrictions,
        [Optional] Func<GroupPoint, bool> isGood
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FE9 token=0x6000FE9 RVA=0x22DAC70");
    }

    [Token(Token = "0x6000FEA")]
    [Address(RVA = "0x22DAE60", Offset = "0x22D9860", VA = "0x1822DAE60")]
    public GroupPoint GetClosestPoint(Vector3 crn, out float sDist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FEA token=0x6000FEA RVA=0x22DAE60");
    }

    [Token(Token = "0x6000FEB")]
    [Address(RVA = "0x22DAEA0", Offset = "0x22D98A0", VA = "0x1822DAEA0")]
    public GroupPoint GetClosestPoint(Vector3 crn, out float sDist, int excludedPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FEB token=0x6000FEB RVA=0x22DAEA0");
    }

    [Token(Token = "0x6000FEC")]
    [Address(RVA = "0x22DB0D0", Offset = "0x22D9AD0", VA = "0x1822DB0D0")]
    public void AddDoor(NavMeshDoorLink link)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FEC token=0x6000FEC RVA=0x22DB0D0");
    }

    [Token(Token = "0x6000FED")]
    [Address(RVA = "0x22DB1A0", Offset = "0x22D9BA0", VA = "0x1822DB1A0")]
    public void DrawGizmos(
        bool drawClosestPoint,
        bool drawDoorsLinks,
        [Optional] [DefaultParameterValue(1f)] float sizeCoef,
        [Optional] [DefaultParameterValue(false)] bool drawPointsInside,
        [Optional] Color? color
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FED token=0x6000FED RVA=0x22DB1A0");
    }

    [Token(Token = "0x6000FEE")]
    [Address(RVA = "0x22DBF30", Offset = "0x22DA930", VA = "0x1822DBF30")]
    public void DrawDebug(Color color, float sizeCoef = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FEE token=0x6000FEE RVA=0x22DBF30");
    }

    [Token(Token = "0x6000FEF")]
    [Address(RVA = "0x22DC060", Offset = "0x22DAA60", VA = "0x1822DC060")]
    public void Restore(Dictionary<int, GroupPoint> data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FEF token=0x6000FEF RVA=0x22DC060");
    }

    [Token(Token = "0x6000FF0")]
    [Address(RVA = "0x22DC2E0", Offset = "0x22DACE0", VA = "0x1822DC2E0")]
    public void ClearEntrances()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FF0 token=0x6000FF0 RVA=0x22DC2E0");
    }

    [Token(Token = "0x6000FF1")]
    [Address(RVA = "0x22DC3A0", Offset = "0x22DADA0", VA = "0x1822DC3A0")]
    public void ClearDoors()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FF1 token=0x6000FF1 RVA=0x22DC3A0");
    }

    [Token(Token = "0x6000FF2")]
    [Address(RVA = "0x22DC500", Offset = "0x22DAF00", VA = "0x1822DC500")]
    public void ClearLootPoints()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FF2 token=0x6000FF2 RVA=0x22DC500");
    }

    [Token(Token = "0x6000FF3")]
    [Address(RVA = "0x22DC660", Offset = "0x22DB060", VA = "0x1822DC660")]
    public void AddLootPoint(AILootPoint logic)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FF3 token=0x6000FF3 RVA=0x22DC660");
    }

    [Token(Token = "0x6000FF4")]
    [Address(RVA = "0x22DC730", Offset = "0x22DB130", VA = "0x1822DC730")]
    public void AddExfiltrationPoint(AIExfiltrationPoint logic)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FF4 token=0x6000FF4 RVA=0x22DC730");
    }

    [Token(Token = "0x6000FF5")]
    [Address(RVA = "0x22DC800", Offset = "0x22DB200", VA = "0x1822DC800")]
    public void RemovePoint(GroupPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FF5 token=0x6000FF5 RVA=0x22DC800");
    }

    [Token(Token = "0x6000FF6")]
    [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
    public List<PlantedMineAIInfo> GetNearestMines()
    {
        // Reimplemented token=0x06000FF6 nativeRVA=0x722750.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this.Mines;
    }

    [Token(Token = "0x6000FF7")]
    [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
    public List<IPositionPoint> GetNearestPlacesToAvoid()
    {
        // Reimplemented token=0x06000FF7 nativeRVA=0x7227C0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this.PlacesToAvoid;
    }
}
