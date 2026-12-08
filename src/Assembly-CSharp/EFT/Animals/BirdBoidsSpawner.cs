// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Animals;

[Token(Token = "0x200413C")]
public class BirdBoidsSpawner : MonoBehaviour
{
    [Token(Token = "0x200413D")]
    [CompilerGenerated]
    private sealed class _003CSpawnBirds_003Ed__20 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4015394")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4015395")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4015396")]
        [FieldOffset(Offset = "0x20")]
        public BirdBoidsSpawner _003C_003E4__this;

        [Token(Token = "0x4015397")]
        [FieldOffset(Offset = "0x28")]
        public int count;

        [Token(Token = "0x4015398")]
        [FieldOffset(Offset = "0x2C")]
        private int _003CcurrentCount_003E5__2;

        [Token(Token = "0x17003DED")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6018DC4")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DC4 token=0x6018DC4 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003DEE")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6018DC6")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DC6 token=0x6018DC6 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6018DC1")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CSpawnBirds_003Ed__20(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DC1 token=0x6018DC1 RVA=0x6C2010");
        }

        [Token(Token = "0x6018DC2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DC2 token=0x6018DC2 RVA=0x6C2000");
        }

        [Token(Token = "0x6018DC3")]
        [Address(RVA = "0x19BDC00", Offset = "0x19BC600", VA = "0x1819BDC00", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DC3 token=0x6018DC3 RVA=0x19BDC00");
        }

        [Token(Token = "0x6018DC5")]
        [Address(RVA = "0x19BE0A0", Offset = "0x19BCAA0", VA = "0x1819BE0A0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DC5 token=0x6018DC5 RVA=0x19BE0A0");
        }
    }

    [Token(Token = "0x4015383")]
    [FieldOffset(Offset = "0x20")]
    [Header("Spawn")]
    [SerializeField]
    private GameObject[] _birdsPrefabs;

    [Token(Token = "0x4015384")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private int _count;

    [Token(Token = "0x4015385")]
    [FieldOffset(Offset = "0x2C")]
    [SerializeField]
    private float _spawnDelay;

    [Token(Token = "0x4015386")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private float _spawnRadius;

    [Token(Token = "0x4015387")]
    [FieldOffset(Offset = "0x34")]
    [Header("Boids:")]
    [Header("Behaviour")]
    public float BaseSpeed;

    [Token(Token = "0x4015388")]
    [FieldOffset(Offset = "0x38")]
    public float CohesionRadius;

    [Token(Token = "0x4015389")]
    [FieldOffset(Offset = "0x3C")]
    public float SeparationMaxSqrDistance;

    [Token(Token = "0x401538A")]
    [FieldOffset(Offset = "0x40")]
    public int MinBoidsForCohesion;

    [Token(Token = "0x401538B")]
    [FieldOffset(Offset = "0x44")]
    public int MaxBoidsForCohesion;

    [Token(Token = "0x401538C")]
    [FieldOffset(Offset = "0x48")]
    [Header("Update")]
    public float CalculationVelocityInterval;

    [Token(Token = "0x401538D")]
    [FieldOffset(Offset = "0x4C")]
    public float UpdateDirectionInterval;

    [Token(Token = "0x401538E")]
    [FieldOffset(Offset = "0x50")]
    [Header("Mults")]
    public float VelocityMult;

    [Token(Token = "0x401538F")]
    [FieldOffset(Offset = "0x54")]
    public float SeparationMult;

    [Token(Token = "0x4015390")]
    [FieldOffset(Offset = "0x58")]
    public float CohesionMult;

    [Token(Token = "0x4015391")]
    [FieldOffset(Offset = "0x5C")]
    public float AlignmentMult;

    [Token(Token = "0x4015392")]
    [FieldOffset(Offset = "0x60")]
    [Header("Swarm Center")]
    public float SwarmSqrRadius;

    [Token(Token = "0x4015393")]
    [FieldOffset(Offset = "0x68")]
    [HideInInspector]
    public Transform TransformCache;

    [Token(Token = "0x6018DBC")]
    [Address(RVA = "0x19BD800", Offset = "0x19BC200", VA = "0x1819BD800")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DBC token=0x6018DBC RVA=0x19BD800");
    }

    [Token(Token = "0x6018DBD")]
    [Address(RVA = "0x19BD930", Offset = "0x19BC330", VA = "0x1819BD930")]
    public void Spawn()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DBD token=0x6018DBD RVA=0x19BD930");
    }

    [Token(Token = "0x6018DBE")]
    [Address(RVA = "0x19BD9F0", Offset = "0x19BC3F0", VA = "0x1819BD9F0")]
    public void Spawn(int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DBE token=0x6018DBE RVA=0x19BD9F0");
    }

    [Token(Token = "0x6018DBF")]
    [Address(RVA = "0x19BDAA0", Offset = "0x19BC4A0", VA = "0x1819BDAA0")]
    [IteratorStateMachine(typeof(_003CSpawnBirds_003Ed__20))]
    private IEnumerator SpawnBirds(int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DBF token=0x6018DBF RVA=0x19BDAA0");
    }

    [Token(Token = "0x6018DC0")]
    [Address(RVA = "0x19BDB50", Offset = "0x19BC550", VA = "0x1819BDB50")]
    public BirdBoidsSpawner()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DC0 token=0x6018DC0 RVA=0x19BDB50");
    }
}
