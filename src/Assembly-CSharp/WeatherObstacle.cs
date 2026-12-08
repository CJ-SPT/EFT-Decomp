// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000EA4")]
[ScriptOrder(-100)]
[DisallowMultipleComponent]
public sealed class WeatherObstacle : MonoBehaviour
{
    [Token(Token = "0x4005ACE")]
    [FieldOffset(Offset = "0x0")]
    private static WeatherObstacle _instance;

    [Token(Token = "0x4005ACF")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private MeshCollider MeshCollider__BackingField;

    [Token(Token = "0x4005AD0")]
    [FieldOffset(Offset = "0x28")]
    private Mesh mesh;

    [Token(Token = "0x17000F61")]
    public static WeatherObstacle Instance
    {
        [Token(Token = "0x600639A")]
        [Address(RVA = "0x206B9C0", Offset = "0x206A3C0", VA = "0x18206B9C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600639A token=0x600639A RVA=0x206B9C0"); }
        [Token(Token = "0x600639B")]
        [Address(RVA = "0x206BA00", Offset = "0x206A400", VA = "0x18206BA00")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600639B token=0x600639B RVA=0x206BA00"); }
    }

    [Token(Token = "0x17000F62")]
    public MeshCollider MeshCollider
    {
        [Token(Token = "0x600639C")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600639C nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MeshCollider__BackingField;
        }
        [Token(Token = "0x600639D")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600639D token=0x600639D RVA=0x710A20"); }
    }

    [Token(Token = "0x600639E")]
    [Address(RVA = "0x206BC10", Offset = "0x206A610", VA = "0x18206BC10")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600639E token=0x600639E RVA=0x206BC10");
    }

    [Token(Token = "0x600639F")]
    [Address(RVA = "0x206BD40", Offset = "0x206A740", VA = "0x18206BD40")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600639F token=0x600639F RVA=0x206BD40");
    }

    [Token(Token = "0x60063A0")]
    [Address(RVA = "0x206BD50", Offset = "0x206A750", VA = "0x18206BD50")]
    private Mesh CombineMesh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060063A0 token=0x60063A0 RVA=0x206BD50");
    }

    [Token(Token = "0x60063A1")]
    [Address(RVA = "0x206C220", Offset = "0x206AC20", VA = "0x18206C220")]
    private void DestroyAllChild()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060063A1 token=0x60063A1 RVA=0x206C220");
    }

    [Token(Token = "0x60063A2")]
    [Address(RVA = "0x206C570", Offset = "0x206AF70", VA = "0x18206C570")]
    [ContextMenu("Combine")]
    public void Combine_Debug()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060063A2 token=0x60063A2 RVA=0x206C570");
    }

    [Token(Token = "0x60063A3")]
    [Address(RVA = "0x206C710", Offset = "0x206B110", VA = "0x18206C710")]
    public void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060063A3 token=0x60063A3 RVA=0x206C710");
    }

    [Token(Token = "0x60063A4")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public WeatherObstacle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060063A4 token=0x60063A4 RVA=0x6C3700");
    }
}
