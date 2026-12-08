// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000110")]
public static class AIUtility
{
    [Token(Token = "0x4000699")]
    public const int DIRS_COUNT = 8;

    [Token(Token = "0x400069A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    public static List<Vector3> BaseDirections;

    [Token(Token = "0x400069B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    public static List<Vector3> BaseDirections8;

    [Token(Token = "0x400069C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    public static readonly List<Vector3> AllBaseSides;

    [Token(Token = "0x400069D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private static bool isShuffled;

    [Token(Token = "0x400069E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private static readonly Dictionary<Vector3, Vector3[]> shuffledDirections;

    [Token(Token = "0x60006EC")]
    public static void ExceptWith<T>(this List<T> thisList, List<T> other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006EC token=0x60006EC RVA=unavailable");
    }

    [Token(Token = "0x60006ED")]
    [Address(RVA = "0x170A600", Offset = "0x1709000", VA = "0x18170A600")]
    public static string ParentsLog(GameObject go)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006ED token=0x60006ED RVA=0x170A600");
    }

    [Token(Token = "0x60006EE")]
    [Address(RVA = "0x170A870", Offset = "0x1709270", VA = "0x18170A870")]
    public static bool IsDisabledAtLocalGame(this WildSpawnType t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006EE token=0x60006EE RVA=0x170A870");
    }

    [Token(Token = "0x60006EF")]
    [Address(RVA = "0x170A8F0", Offset = "0x17092F0", VA = "0x18170A8F0")]
    public static string WideLog(this Vector3 v)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006EF token=0x60006EF RVA=0x170A8F0");
    }

    [Token(Token = "0x60006F0")]
    [Address(RVA = "0x170AA10", Offset = "0x1709410", VA = "0x18170AA10")]
    public static bool CanShootToTarget(ShootToPoint shootToPoint, CustomNavigationPoint point, LayerMask mask, bool doubleSide = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006F0 token=0x60006F0 RVA=0x170AA10");
    }

    [Token(Token = "0x60006F1")]
    [Address(RVA = "0x170AAD0", Offset = "0x17094D0", VA = "0x18170AAD0")]
    public static bool CanShootToTarget(ShootToPoint shootToPoint, GroupPointSearchData point, LayerMask mask, bool doubleSide = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006F1 token=0x60006F1 RVA=0x170AAD0");
    }

    [Token(Token = "0x60006F2")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public static void DebugDrawWay(Vector3[] way, Vector3 offset, Color c, float duration = 10f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006F2 token=0x60006F2 RVA=0x6C2000");
    }

    [Token(Token = "0x60006F3")]
    public static void DebugDrawWay<T>(T[] way, Vector3 offset, Color c, float duration = 10f)
        where T : IPositionPoint
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006F3 token=0x60006F3 RVA=unavailable");
    }

    [Token(Token = "0x60006F4")]
    [Address(RVA = "0x170AB90", Offset = "0x1709590", VA = "0x18170AB90")]
    public static bool IsPointInsideDangerZone(BotOwner bot, Vector3 point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006F4 token=0x60006F4 RVA=0x170AB90");
    }

    [Token(Token = "0x60006F5")]
    [Address(RVA = "0x170ADC0", Offset = "0x17097C0", VA = "0x18170ADC0")]
    public static bool CanShootToTarget(ShootToPoint shootToPoint, Vector3 firePos, LayerMask mask, bool doubleSide = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006F5 token=0x60006F5 RVA=0x170ADC0");
    }

    [Token(Token = "0x60006F6")]
    [Address(RVA = "0x170B150", Offset = "0x1709B50", VA = "0x18170B150")]
    public static bool CanShoot(BotOwner bot, EnemyInfo enemyInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006F6 token=0x60006F6 RVA=0x170B150");
    }

    [Token(Token = "0x60006F7")]
    [Address(RVA = "0x170B200", Offset = "0x1709C00", VA = "0x18170B200")]
    public static bool CanShoot(Vector3 from, EnemyInfo enemyInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006F7 token=0x60006F7 RVA=0x170B200");
    }

    [Token(Token = "0x60006F8")]
    [Address(RVA = "0x170B550", Offset = "0x1709F50", VA = "0x18170B550")]
    public static int GetNearEntity(int count, Func<int, Vector3> getSegment)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006F8 token=0x60006F8 RVA=0x170B550");
    }

    [Token(Token = "0x60006F9")]
    [Address(RVA = "0x170B630", Offset = "0x170A030", VA = "0x18170B630")]
    public static int GetNearEntity(Vector3 susPoint, IPositionPoint[] points)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006F9 token=0x60006F9 RVA=0x170B630");
    }

    [Token(Token = "0x60006FA")]
    public static int GetNearEntity<T>(Vector3 susPoint, List<T> points)
        where T : IPositionPoint
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006FA token=0x60006FA RVA=unavailable");
    }

    [Token(Token = "0x60006FB")]
    [Address(RVA = "0x170B800", Offset = "0x170A200", VA = "0x18170B800")]
    public static int GetNearEntity(Vector3 susPoint, List<Vector3> points)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006FB token=0x60006FB RVA=0x170B800");
    }

    [Token(Token = "0x60006FC")]
    [Address(RVA = "0x170B900", Offset = "0x170A300", VA = "0x18170B900")]
    public static bool PointInOABB(Vector3 point, BoxCollider box)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006FC token=0x60006FC RVA=0x170B900");
    }

    [Token(Token = "0x60006FD")]
    [Address(RVA = "0x170BC00", Offset = "0x170A600", VA = "0x18170BC00")]
    public static bool PointInOABB(Vector3 point, Transform boxPos, Vector3 boxSize, Vector3 centerOffset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006FD token=0x60006FD RVA=0x170BC00");
    }

    [Token(Token = "0x60006FE")]
    [Address(RVA = "0x170BDB0", Offset = "0x170A7B0", VA = "0x18170BDB0")]
    public static bool PointInOABB(Vector3 point, Vector3 boxPos, Vector3 boxSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006FE token=0x60006FE RVA=0x170BDB0");
    }

    [Token(Token = "0x60006FF")]
    [Address(RVA = "0x170BE40", Offset = "0x170A840", VA = "0x18170BE40")]
    public static bool IsPointInside(Vector3 point, Vector3 s, Vector3 e)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006FF token=0x60006FF RVA=0x170BE40");
    }

    [Token(Token = "0x6000700")]
    [Address(RVA = "0x170BE90", Offset = "0x170A890", VA = "0x18170BE90")]
    public static List<CoverPointSaveData> CovnertToSave(List<CustomNavigationPoint> points)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000700 token=0x6000700 RVA=0x170BE90");
    }

    [Token(Token = "0x6000701")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public static void DrawGroups(List<CustomNavigationPoint> nearGroups, Vector3 CenterPos, CustomNavigationPoint betterPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000701 token=0x6000701 RVA=0x6C2000");
    }

    [Token(Token = "0x6000702")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public static void DrawGroups(
        List<CoverPointSaveData> nearGroups,
        Vector3 CenterPos,
        CoverPointSaveData betterPoint,
        [Optional] HashSet<CoverPointSaveData> cantHide
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000702 token=0x6000702 RVA=0x6C2000");
    }

    [Token(Token = "0x6000703")]
    [Address(RVA = "0x170C140", Offset = "0x170AB40", VA = "0x18170C140")]
    public static bool HaveWall(Vector3 from, Vector3 to, float dist = 4f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000703 token=0x6000703 RVA=0x170C140");
    }

    [Token(Token = "0x6000704")]
    [Address(RVA = "0x170C2E0", Offset = "0x170ACE0", VA = "0x18170C2E0")]
    public static void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000704 token=0x6000704 RVA=0x170C2E0");
    }

    [Token(Token = "0x6000705")]
    [Address(RVA = "0x170C580", Offset = "0x170AF80", VA = "0x18170C580")]
    public static Vector3 GetProjectionPoint(Vector3 p, Vector3 p1, Vector3 p2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000705 token=0x6000705 RVA=0x170C580");
    }

    [Token(Token = "0x6000706")]
    [Address(RVA = "0x170C680", Offset = "0x170B080", VA = "0x18170C680")]
    public static Vector3 Test4Sides(Vector3 dir, Vector3 headPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000706 token=0x6000706 RVA=0x170C680");
    }

    [Token(Token = "0x6000707")]
    [Address(RVA = "0x170C930", Offset = "0x170B330", VA = "0x18170C930")]
    public static float MaxRayDist8HorizontalSides(Vector3 startPos, out RaycastHit rayMax, float maxDist = 200f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000707 token=0x6000707 RVA=0x170C930");
    }

    [Token(Token = "0x6000708")]
    [Address(RVA = "0x170CC20", Offset = "0x170B620", VA = "0x18170CC20")]
    public static bool TestDir(Vector3 headPos, Vector3 dir, float dist, out Vector3? outPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000708 token=0x6000708 RVA=0x170CC20");
    }

    [Token(Token = "0x6000709")]
    [Address(RVA = "0x170CDE0", Offset = "0x170B7E0", VA = "0x18170CDE0")]
    public static bool TestDir(Vector3 headPos, Vector3 dir, float dist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000709 token=0x6000709 RVA=0x170CDE0");
    }

    [Token(Token = "0x600070A")]
    [Address(RVA = "0x170CE90", Offset = "0x170B890", VA = "0x18170CE90")]
    public static Vector3? GetCrossPoint(SegmentPoints p1, SegmentPoints p2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600070A token=0x600070A RVA=0x170CE90");
    }

    [Token(Token = "0x600070B")]
    [Address(RVA = "0x170D0B0", Offset = "0x170BAB0", VA = "0x18170D0B0")]
    public static Vector3? GetCrossPoint(Vector3 a1, Vector3 b1, Vector3 a2, Vector3 b2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600070B token=0x600070B RVA=0x170D0B0");
    }

    [Token(Token = "0x600070C")]
    [Address(RVA = "0x170D260", Offset = "0x170BC60", VA = "0x18170D260")]
    public static Vector3 LerpPointWithControl(Vector3 start, Vector3 trg, Vector3 control, float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600070C token=0x600070C RVA=0x170D260");
    }

    [Token(Token = "0x600070D")]
    [Address(RVA = "0x170D320", Offset = "0x170BD20", VA = "0x18170D320")]
    public static BotWeaponScattering[] DebugBotScatterings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600070D token=0x600070D RVA=0x170D320");
    }

    [Token(Token = "0x600070E")]
    [Address(RVA = "0x170D800", Offset = "0x170C200", VA = "0x18170D800")]
    private static void AddShuffledDirections(Vector3 startDir, int[] indexOfDirs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600070E token=0x600070E RVA=0x170D800");
    }

    [Token(Token = "0x600070F")]
    [Address(RVA = "0x170DB40", Offset = "0x170C540", VA = "0x18170DB40")]
    private static Vector3[] ClosestDirs(Vector3 dir)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600070F token=0x600070F RVA=0x170DB40");
    }

    [Token(Token = "0x6000710")]
    [Address(RVA = "0x170DF60", Offset = "0x170C960", VA = "0x18170DF60")]
    private static Point PointOfIntersection(Point p1, Point p2, Point p3, Point p4)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000710 token=0x6000710 RVA=0x170DF60");
    }

    [Token(Token = "0x6000711")]
    [Address(RVA = "0x170E150", Offset = "0x170CB50", VA = "0x18170E150")]
    public static float SDistHorizontal(Vector3 v)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000711 token=0x6000711 RVA=0x170E150");
    }

    [Token(Token = "0x6000712")]
    [Address(RVA = "0x170E170", Offset = "0x170CB70", VA = "0x18170E170")]
    static AIUtility()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000712 token=0x6000712 RVA=0x170E170");
    }

    [Token(Token = "0x6000713")]
    [Address(RVA = "0x170EFF0", Offset = "0x170D9F0", VA = "0x18170EFF0")]
    public static void DebugDrawArc(Vector3 p1, Vector3 p2, float height, float duration, Color color)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000713 token=0x6000713 RVA=0x170EFF0");
    }

    [Token(Token = "0x6000714")]
    [Address(RVA = "0x170F4B0", Offset = "0x170DEB0", VA = "0x18170F4B0")]
    public static bool IsPointOnWay(Vector3[] path, Vector3 p, float distToBeClose, int startIndex, int maxPointToCheck = 5)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000714 token=0x6000714 RVA=0x170F4B0");
    }
}
