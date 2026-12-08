// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.AI;

[Serializable]
[Token(Token = "0x20006CE")]
public class PatrolPoint : MonoBehaviour, IPositionPoint, IAICorePointLink
{
    [Token(Token = "0x40028E2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [SerializeField]
    private int _corePointId;

    [Token(Token = "0x40028E3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
    public int Id;

    [Token(Token = "0x40028E4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public bool CanUseByBoss;

    [Token(Token = "0x40028E5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    public PatrolWay PatrolWay;

    [Token(Token = "0x40028E6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    public bool ShallSit;

    [Token(Token = "0x40028E7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
    public PatrolPointType PatrolPointType;

    [Token(Token = "0x40028E8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    public AReserveWayAction ActionData;

    [Token(Token = "0x40028E9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    public PointWithLookSides PointWithLookSides;

    [Token(Token = "0x40028EA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    public bool SubManual;

    [Token(Token = "0x40028EB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [SerializeField]
    private List<PatrolPoint> subPoints;

    [Token(Token = "0x40028EC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private bool _errorPrinted;

    [Token(Token = "0x40028ED")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private BotOwner Owner__BackingField;

    [Token(Token = "0x40028EE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private AICorePoint CorePointInGame__BackingField;

    [Token(Token = "0x17000866")]
    public int CorePointId
    {
        [Token(Token = "0x600328C")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        get
        {
            // Reimplemented token=0x0600328C nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._corePointId;
        }
    }

    [Token(Token = "0x17000867")]
    public int IdPoint
    {
        [Token(Token = "0x600328D")]
        [Address(RVA = "0x70EAE0", Offset = "0x70D4E0", VA = "0x18070EAE0")]
        get
        {
            // Reimplemented token=0x0600328D nativeRVA=0x70EAE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Id;
        }
    }

    [Token(Token = "0x17000868")]
    public BotOwner Owner
    {
        [Token(Token = "0x600328E")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600328E nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Owner__BackingField;
        }
        [Token(Token = "0x600328F")]
        [Address(RVA = "0x722840", Offset = "0x721240", VA = "0x180722840")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600328F token=0x600328F RVA=0x722840"); }
    }

    [Token(Token = "0x17000869")]
    public Vector3 position
    {
        [Token(Token = "0x6003290")]
        [Address(RVA = "0x11FD4B0", Offset = "0x11FBEB0", VA = "0x1811FD4B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003290 token=0x6003290 RVA=0x11FD4B0"); }
    }

    [Token(Token = "0x1700086A")]
    public Vector3 Position
    {
        [Token(Token = "0x6003291")]
        [Address(RVA = "0x11FD4B0", Offset = "0x11FBEB0", VA = "0x1811FD4B0", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003291 token=0x6003291 RVA=0x11FD4B0"); }
    }

    [Token(Token = "0x1700086B")]
    public bool HaveLookSide
    {
        [Token(Token = "0x6003292")]
        [Address(RVA = "0x1BF0E30", Offset = "0x1BEF830", VA = "0x181BF0E30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003292 token=0x6003292 RVA=0x1BF0E30"); }
    }

    [Token(Token = "0x1700086C")]
    public int LookIndexes
    {
        [Token(Token = "0x6003293")]
        [Address(RVA = "0x1BF0E50", Offset = "0x1BEF850", VA = "0x181BF0E50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003293 token=0x6003293 RVA=0x1BF0E50"); }
    }

    [Token(Token = "0x1700086D")]
    public AICorePoint CorePointInGame
    {
        [Token(Token = "0x6003294")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06003294 nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CorePointInGame__BackingField;
        }
        [Token(Token = "0x6003295")]
        [Address(RVA = "0x7228A0", Offset = "0x7212A0", VA = "0x1807228A0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003295 token=0x6003295 RVA=0x7228A0"); }
    }

    [Token(Token = "0x1700086E")]
    public int SubPointsCount
    {
        [Token(Token = "0x6003296")]
        [Address(RVA = "0x1BF0F60", Offset = "0x1BEF960", VA = "0x181BF0F60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003296 token=0x6003296 RVA=0x1BF0F60"); }
    }

    [Token(Token = "0x6003297")]
    [Address(RVA = "0x1BF0FB0", Offset = "0x1BEF9B0", VA = "0x181BF0FB0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003297 token=0x6003297 RVA=0x1BF0FB0");
    }

    [Token(Token = "0x6003298")]
    [Address(RVA = "0x1BF1020", Offset = "0x1BEFA20", VA = "0x181BF1020")]
    public Vector3 PositionForTest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003298 token=0x6003298 RVA=0x1BF1020");
    }

    [Token(Token = "0x6003299")]
    [Address(RVA = "0x1BF1150", Offset = "0x1BEFB50", VA = "0x181BF1150")]
    public Vector3 LookDir(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003299 token=0x6003299 RVA=0x1BF1150");
    }

    [Token(Token = "0x600329A")]
    [Address(RVA = "0x1BF11F0", Offset = "0x1BEFBF0", VA = "0x181BF11F0")]
    public void SetOwner(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600329A token=0x600329A RVA=0x1BF11F0");
    }

    [Token(Token = "0x600329B")]
    [Address(RVA = "0x1BF1980", Offset = "0x1BF0380", VA = "0x181BF1980")]
    public int GetOwnerId()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600329B token=0x600329B RVA=0x1BF1980");
    }

    [Token(Token = "0x600329C")]
    [Address(RVA = "0x1BF1A70", Offset = "0x1BF0470", VA = "0x181BF1A70")]
    public void CreateSubPoints(PatrolWay way)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600329C token=0x600329C RVA=0x1BF1A70");
    }

    [Token(Token = "0x600329D")]
    [Address(RVA = "0x1BF3850", Offset = "0x1BF2250", VA = "0x181BF3850")]
    public Vector3? GetLookDirection(int index, bool wasCutted)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600329D token=0x600329D RVA=0x1BF3850");
    }

    [Token(Token = "0x600329E")]
    [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
    public void SetWay(PatrolWay patrolWay)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600329E token=0x600329E RVA=0x7D5EE0");
    }

    [Token(Token = "0x600329F")]
    [Address(RVA = "0x1BF3940", Offset = "0x1BF2340", VA = "0x181BF3940")]
    public void CheckData(PatrolWay way)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600329F token=0x600329F RVA=0x1BF3940");
    }

    [Token(Token = "0x60032A0")]
    [Address(RVA = "0x1BF3B30", Offset = "0x1BF2530", VA = "0x181BF3B30")]
    public bool IsFreeFor([Optional] IBotOwner botOwner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032A0 token=0x60032A0 RVA=0x1BF3B30");
    }

    [Token(Token = "0x60032A1")]
    [Address(RVA = "0x1BF3C40", Offset = "0x1BF2640", VA = "0x181BF3C40")]
    public void TryAutoFixActionData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032A1 token=0x60032A1 RVA=0x1BF3C40");
    }

    [Token(Token = "0x60032A2")]
    [Address(RVA = "0x1BF3D30", Offset = "0x1BF2730", VA = "0x181BF3D30")]
    public PatrolPoint GetSubPoint(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032A2 token=0x60032A2 RVA=0x1BF3D30");
    }

    [Token(Token = "0x60032A3")]
    [Address(RVA = "0x1BF3DE0", Offset = "0x1BF27E0", VA = "0x181BF3DE0")]
    public void SetCorePoint(AICorePoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032A3 token=0x60032A3 RVA=0x1BF3DE0");
    }

    [Token(Token = "0x60032A4")]
    [Address(RVA = "0x1BF3E00", Offset = "0x1BF2800", VA = "0x181BF3E00")]
    public void Restore(AICorePointHolder holder)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032A4 token=0x60032A4 RVA=0x1BF3E00");
    }

    [Token(Token = "0x60032A5")]
    [Address(RVA = "0x1BF3E80", Offset = "0x1BF2880", VA = "0x181BF3E80")]
    private List<PatrolPoint> RefreshData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032A5 token=0x60032A5 RVA=0x1BF3E80");
    }

    [Token(Token = "0x60032A6")]
    [Address(RVA = "0x1BF5190", Offset = "0x1BF3B90", VA = "0x181BF5190")]
    private void CheckDeprecatedLookDirections()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032A6 token=0x60032A6 RVA=0x1BF5190");
    }

    [Token(Token = "0x60032A7")]
    [Address(RVA = "0x1BF5CE0", Offset = "0x1BF46E0", VA = "0x181BF5CE0")]
    private void CreatSubs(float offset, float yOffset = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032A7 token=0x60032A7 RVA=0x1BF5CE0");
    }

    [Token(Token = "0x60032A8")]
    [Address(RVA = "0x1BF5FE0", Offset = "0x1BF49E0", VA = "0x181BF5FE0")]
    private bool IsGoodEnoughPositionForSubPoint(Vector3 from, float y, out NavMeshHit hit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032A8 token=0x60032A8 RVA=0x1BF5FE0");
    }

    [Token(Token = "0x60032A9")]
    [Address(RVA = "0x1BF68B0", Offset = "0x1BF52B0", VA = "0x181BF68B0")]
    private bool CreateSubAtPos(Vector3 pos, float offset, float yOffset, float sampleOffset, bool checkDdist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032A9 token=0x60032A9 RVA=0x1BF68B0");
    }

    [Token(Token = "0x60032AA")]
    [Address(RVA = "0x1BF6E00", Offset = "0x1BF5800", VA = "0x181BF6E00")]
    private void DrawSelf()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032AA token=0x60032AA RVA=0x1BF6E00");
    }

    [Token(Token = "0x60032AB")]
    [Address(RVA = "0x1BF7080", Offset = "0x1BF5A80", VA = "0x181BF7080")]
    private void ShowSubPoints()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032AB token=0x60032AB RVA=0x1BF7080");
    }

    [Token(Token = "0x60032AC")]
    [Address(RVA = "0x1BF7440", Offset = "0x1BF5E40", VA = "0x181BF7440", Slot = "7")]
    protected virtual void OnDrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032AC token=0x60032AC RVA=0x1BF7440");
    }

    [Token(Token = "0x60032AD")]
    [Address(RVA = "0x1BF74B0", Offset = "0x1BF5EB0", VA = "0x181BF74B0")]
    private void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032AD token=0x60032AD RVA=0x1BF74B0");
    }

    [Token(Token = "0x60032AE")]
    [Address(RVA = "0x1BF7520", Offset = "0x1BF5F20", VA = "0x181BF7520")]
    private void InGameDraw()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032AE token=0x60032AE RVA=0x1BF7520");
    }

    [Token(Token = "0x60032AF")]
    [Address(RVA = "0x1BF78E0", Offset = "0x1BF62E0", VA = "0x181BF78E0")]
    private void InnerDraw()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032AF token=0x60032AF RVA=0x1BF78E0");
    }

    [Token(Token = "0x60032B0")]
    [Address(RVA = "0x122C830", Offset = "0x122B230", VA = "0x18122C830")]
    public PatrolPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032B0 token=0x60032B0 RVA=0x122C830");
    }
}
