// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20006BC")]
public class BlackDivisionSeasonPatrolPoint : PatrolPoint
{
    [Token(Token = "0x400289D")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private List<BlackDivisionSeasonPatrolPoint> nextPointVariants;

    [Token(Token = "0x400289E")]
    [FieldOffset(Offset = "0x80")]
    private int order;

    [Token(Token = "0x400289F")]
    [FieldOffset(Offset = "0x84")]
    public bool isPointOfInterest;

    [Token(Token = "0x40028A0")]
    [FieldOffset(Offset = "0x88")]
    private float _lastRollNextPointTime;

    [Token(Token = "0x40028A1")]
    [FieldOffset(Offset = "0x8C")]
    private int _seed;

    [Token(Token = "0x17000857")]
    public List<BlackDivisionSeasonPatrolPoint> NextPointVariants
    {
        [Token(Token = "0x6003228")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
        get
        {
            // Reimplemented token=0x06003228 nativeRVA=0x722900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.nextPointVariants;
        }
    }

    [Token(Token = "0x6003229")]
    [Address(RVA = "0x1BE5E90", Offset = "0x1BE4890", VA = "0x181BE5E90")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003229 token=0x6003229 RVA=0x1BE5E90");
    }

    [Token(Token = "0x600322A")]
    [Address(RVA = "0x1BE5EF0", Offset = "0x1BE48F0", VA = "0x181BE5EF0")]
    public void LinkNextPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600322A token=0x600322A RVA=0x1BE5EF0");
    }

    [Token(Token = "0x600322B")]
    [Address(RVA = "0x1BE6190", Offset = "0x1BE4B90", VA = "0x181BE6190")]
    public BlackDivisionSeasonPatrolPoint GetNextPoint(List<BlackDivisionSeasonPatrolPoint> lastPoints, int prevPointId, int groupId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600322B token=0x600322B RVA=0x1BE6190");
    }

    [Token(Token = "0x600322C")]
    [Address(RVA = "0x1BE64C0", Offset = "0x1BE4EC0", VA = "0x181BE64C0")]
    private bool Contains(List<BlackDivisionSeasonPatrolPoint> lastPoints, BlackDivisionSeasonPatrolPoint candidate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600322C token=0x600322C RVA=0x1BE64C0");
    }

    [Token(Token = "0x600322D")]
    [Address(RVA = "0x1BE6640", Offset = "0x1BE5040", VA = "0x181BE6640", Slot = "7")]
    protected override void OnDrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600322D token=0x600322D RVA=0x1BE6640");
    }

    [Token(Token = "0x600322E")]
    [Address(RVA = "0x1BE6F20", Offset = "0x1BE5920", VA = "0x181BE6F20")]
    public BlackDivisionSeasonPatrolPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600322E token=0x600322E RVA=0x1BE6F20");
    }
}
