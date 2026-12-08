// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

[Token(Token = "0x20009D0")]
public static class TransformTools
{
    [Token(Token = "0x600463D")]
    [Address(RVA = "0x1DB4400", Offset = "0x1DB2E00", VA = "0x181DB4400")]
    public static void Render(Transform T, Vector3 position, Quaternion rotation, int layer, Camera camera, bool fast = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600463D token=0x600463D RVA=0x1DB4400");
    }

    [Token(Token = "0x600463E")]
    [Address(RVA = "0x1DB47B0", Offset = "0x1DB31B0", VA = "0x181DB47B0")]
    private static void RenderReqursiveWithMatrix(Transform t, HashSet<Transform> transforms, Matrix4x4 matrix, int layer, Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600463E token=0x600463E RVA=0x1DB47B0");
    }

    [Token(Token = "0x600463F")]
    [Address(RVA = "0x1DB4F60", Offset = "0x1DB3960", VA = "0x181DB4F60")]
    private static void RenderReqursiveFast(
        Transform t,
        HashSet<Transform> transforms,
        Vector3 position,
        Quaternion rotation,
        int layer,
        Camera camera
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600463F token=0x600463F RVA=0x1DB4F60");
    }

    [Token(Token = "0x6004640")]
    [Address(RVA = "0x1DB5800", Offset = "0x1DB4200", VA = "0x181DB5800")]
    public static Bounds GetAllBounds(GameObject itemGameObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004640 token=0x6004640 RVA=0x1DB5800");
    }

    [Token(Token = "0x6004641")]
    [Address(RVA = "0x1DB5BA0", Offset = "0x1DB45A0", VA = "0x181DB5BA0")]
    public static int NumParents(Transform child, Transform parent, int index = 0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004641 token=0x6004641 RVA=0x1DB5BA0");
    }

    [Token(Token = "0x6004642")]
    [Address(RVA = "0x1DB5DD0", Offset = "0x1DB47D0", VA = "0x181DB5DD0")]
    public static void LocalRotateAround(this Transform t, Vector3 center, Vector3 eulerRotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004642 token=0x6004642 RVA=0x1DB5DD0");
    }

    [Token(Token = "0x6004643")]
    [Address(RVA = "0x1DB6730", Offset = "0x1DB5130", VA = "0x181DB6730")]
    public static void RotateAround(this Transform t, Vector3 center, Vector3 eulerRotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004643 token=0x6004643 RVA=0x1DB6730");
    }

    [Token(Token = "0x6004644")]
    [Address(RVA = "0x1DB6DA0", Offset = "0x1DB57A0", VA = "0x181DB6DA0")]
    public static void RotateAround(this Transform t, Vector3 center, Vector3 eulerRotation, Quaternion q)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004644 token=0x6004644 RVA=0x1DB6DA0");
    }

    [Token(Token = "0x6004645")]
    [Address(RVA = "0x1DB74D0", Offset = "0x1DB5ED0", VA = "0x181DB74D0")]
    public static void LerpPositionAndRotation(this Transform transform, Vector3 newPos, Quaternion newRot, float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004645 token=0x6004645 RVA=0x1DB74D0");
    }

    [Token(Token = "0x6004646")]
    [Address(RVA = "0x1DB77F0", Offset = "0x1DB61F0", VA = "0x181DB77F0")]
    public static void RotateAround(this Transform t, Vector3 center, Quaternion rot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004646 token=0x6004646 RVA=0x1DB77F0");
    }

    [Token(Token = "0x6004647")]
    [Address(RVA = "0x1DB8030", Offset = "0x1DB6A30", VA = "0x181DB8030")]
    public static void LookAtAround(this Transform t, Vector3 center, Quaternion rot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004647 token=0x6004647 RVA=0x1DB8030");
    }

    [Token(Token = "0x6004648")]
    [Address(RVA = "0x1DB8450", Offset = "0x1DB6E50", VA = "0x181DB8450")]
    public static Vector3 GetPosition(Matrix4x4 m)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004648 token=0x6004648 RVA=0x1DB8450");
    }

    [Token(Token = "0x6004649")]
    [Address(RVA = "0x1DB8590", Offset = "0x1DB6F90", VA = "0x181DB8590")]
    public static float Random(this Vector2 v, bool randomizeSign = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004649 token=0x6004649 RVA=0x1DB8590");
    }

    [Token(Token = "0x600464A")]
    [Address(RVA = "0x1DB8640", Offset = "0x1DB7040", VA = "0x181DB8640")]
    public static int Random(this Vector2Int v, bool randomizeSign = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600464A token=0x600464A RVA=0x1DB8640");
    }

    [Token(Token = "0x600464B")]
    [Address(RVA = "0x1DB8750", Offset = "0x1DB7150", VA = "0x181DB8750")]
    public static float RandomInt(this Vector2 v, bool randomizeSign = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600464B token=0x600464B RVA=0x1DB8750");
    }

    [Token(Token = "0x600464C")]
    [Address(RVA = "0x1DB8770", Offset = "0x1DB7170", VA = "0x181DB8770")]
    public static Quaternion GetRotation(Matrix4x4 m)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600464C token=0x600464C RVA=0x1DB8770");
    }

    [Token(Token = "0x600464D")]
    [Address(RVA = "0x1DB8990", Offset = "0x1DB7390", VA = "0x181DB8990")]
    public static void GetPosRotRelativeToParent(Transform parent, Transform child, out Vector3 position, out Quaternion rotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600464D token=0x600464D RVA=0x1DB8990");
    }

    [Token(Token = "0x600464E")]
    [Address(RVA = "0x1DB8BF0", Offset = "0x1DB75F0", VA = "0x181DB8BF0")]
    public static Vector3 GetPositionRelativeToParent(Transform parent, Transform child)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600464E token=0x600464E RVA=0x1DB8BF0");
    }

    [Token(Token = "0x600464F")]
    [Address(RVA = "0x1DB8C30", Offset = "0x1DB7630", VA = "0x181DB8C30")]
    public static Quaternion GetRotationRelativeToParent(Transform parent, Transform child)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600464F token=0x600464F RVA=0x1DB8C30");
    }

    [Token(Token = "0x6004650")]
    [Address(RVA = "0x1DB8C80", Offset = "0x1DB7680", VA = "0x181DB8C80")]
    public static Matrix4x4 GetMatrixRelativeToTransform(Transform parent, Transform my, Transform another)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004650 token=0x6004650 RVA=0x1DB8C80");
    }

    [Token(Token = "0x6004651")]
    [Address(RVA = "0x1DB8E10", Offset = "0x1DB7810", VA = "0x181DB8E10")]
    public static Matrix4x4 GetMatrixRelativeToParent(Transform parent, Transform child)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004651 token=0x6004651 RVA=0x1DB8E10");
    }

    [Token(Token = "0x6004652")]
    [Address(RVA = "0x1DB9460", Offset = "0x1DB7E60", VA = "0x181DB9460")]
    public static Quaternion LocalIdenity(Transform parent, Transform child)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004652 token=0x6004652 RVA=0x1DB9460");
    }

    [Token(Token = "0x6004653")]
    [Address(RVA = "0x1DB99F0", Offset = "0x1DB83F0", VA = "0x181DB99F0")]
    [CanBeNull]
    public static Transform GetMutualTransform(Transform a, Transform b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004653 token=0x6004653 RVA=0x1DB99F0");
    }

    [Token(Token = "0x6004654")]
    [Address(RVA = "0x1DB9E80", Offset = "0x1DB8880", VA = "0x181DB9E80")]
    [CanBeNull]
    public static Transform FindTransformRecursive(Transform root, string name, bool ignoreCase = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004654 token=0x6004654 RVA=0x1DB9E80");
    }

    [Token(Token = "0x6004655")]
    [Address(RVA = "0x1DBA0F0", Offset = "0x1DB8AF0", VA = "0x181DBA0F0")]
    [CanBeNull]
    public static Transform FindTransformRecursiveWidthFirst(Transform root, string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004655 token=0x6004655 RVA=0x1DBA0F0");
    }

    [Token(Token = "0x6004656")]
    [Address(RVA = "0x1DBA330", Offset = "0x1DB8D30", VA = "0x181DBA330")]
    [CanBeNull]
    public static Transform FindTransformRecursiveContains(Transform root, string name, bool activeInHierarchyOnly = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004656 token=0x6004656 RVA=0x1DBA330");
    }

    [Token(Token = "0x6004657")]
    [Address(RVA = "0x1DBA4F0", Offset = "0x1DB8EF0", VA = "0x181DBA4F0")]
    public static List<Transform> FindChildsByNameRecNoneAlloc(
        Transform root,
        string name,
        List<Transform> childs,
        bool activeInHierarchyOnly = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004657 token=0x6004657 RVA=0x1DBA4F0");
    }

    [Token(Token = "0x6004658")]
    [Address(RVA = "0x1DBA720", Offset = "0x1DB9120", VA = "0x181DBA720")]
    [CanBeNull]
    public static Transform FindTransform(this Transform root, string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004658 token=0x6004658 RVA=0x1DBA720");
    }

    [Token(Token = "0x6004659")]
    [Address(RVA = "0x1DBA730", Offset = "0x1DB9130", VA = "0x181DBA730")]
    [CanBeNull]
    public static Transform FindTransformWhere(this Transform root, Func<Transform, bool> where)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004659 token=0x6004659 RVA=0x1DBA730");
    }

    [Token(Token = "0x600465A")]
    [Address(RVA = "0x1DBA890", Offset = "0x1DB9290", VA = "0x181DBA890")]
    [CanBeNull]
    public static Transform FindActiveTransformRecursive(Transform root, string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600465A token=0x600465A RVA=0x1DBA890");
    }

    [Token(Token = "0x600465B")]
    [Address(RVA = "0x1DBAA40", Offset = "0x1DB9440", VA = "0x181DBAA40")]
    internal static void FindAllTransformsWithName(Transform root, string searchName, List<Transform> aimList)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600465B token=0x600465B RVA=0x1DBAA40");
    }

    [Token(Token = "0x600465C")]
    [Address(RVA = "0x1DBAC40", Offset = "0x1DB9640", VA = "0x181DBAC40")]
    internal static int FindAllTransformsWithNameContains(
        Transform root,
        string searchName,
        List<Transform> yourList,
        bool activeOnly,
        params string[] ignore
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600465C token=0x600465C RVA=0x1DBAC40");
    }

    [Token(Token = "0x600465D")]
    [Address(RVA = "0x1DBAE60", Offset = "0x1DB9860", VA = "0x181DBAE60")]
    internal static List<Transform> FindAllTransformsWithNameContains(
        Transform root,
        string searchName,
        bool activeOnly,
        params string[] ignore
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600465D token=0x600465D RVA=0x1DBAE60");
    }

    [Token(Token = "0x600465E")]
    [Address(RVA = "0x1DBAF20", Offset = "0x1DB9920", VA = "0x181DBAF20")]
    internal static int FindAllTransformsWithNameStartsWith(
        Transform root,
        string searchName,
        List<Transform> yourList,
        bool activeOnly,
        params string[] ignore
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600465E token=0x600465E RVA=0x1DBAF20");
    }

    [Token(Token = "0x600465F")]
    [Address(RVA = "0x1DBB140", Offset = "0x1DB9B40", VA = "0x181DBB140")]
    internal static List<Transform> FindAllTransformsWithNameStartsWith(
        Transform root,
        string searchName,
        bool activeOnly,
        params string[] ignore
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600465F token=0x600465F RVA=0x1DBB140");
    }

    [Token(Token = "0x6004660")]
    [Address(RVA = "0x1DBB200", Offset = "0x1DB9C00", VA = "0x181DBB200")]
    public static void ParentToInitial(Transform transform, Transform parentTransform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004660 token=0x6004660 RVA=0x1DBB200");
    }

    [Token(Token = "0x6004661")]
    [Address(RVA = "0x1DBB3B0", Offset = "0x1DB9DB0", VA = "0x181DBB3B0")]
    public static void SetLayersRecursively(GameObject gameObject, int layer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004661 token=0x6004661 RVA=0x1DBB3B0");
    }

    [Token(Token = "0x6004662")]
    [Address(RVA = "0x1DBB630", Offset = "0x1DBA030", VA = "0x181DBB630")]
    public static void SetLayersRecursively(GameObject gameObject, int layer, params string[] ignore)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004662 token=0x6004662 RVA=0x1DBB630");
    }

    [Token(Token = "0x6004663")]
    public static void SetLayersRecursively<T>(GameObject gameObject, int layer)
        where T : Component
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004663 token=0x6004663 RVA=unavailable");
    }

    [Token(Token = "0x6004664")]
    public static void SetLayersRecursively<T>(GameObject gameObject, int layer, params string[] ignore)
        where T : Component
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004664 token=0x6004664 RVA=unavailable");
    }
}
