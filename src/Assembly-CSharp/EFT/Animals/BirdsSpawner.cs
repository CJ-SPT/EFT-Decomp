// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using BezierSplineTools;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Animals;

[Token(Token = "0x200413F")]
public class BirdsSpawner : MonoBehaviour
{
    [Token(Token = "0x2004140")]
    [CompilerGenerated]
    private sealed class _003CSpawnBirds_003Ed__7 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40153A6")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40153A7")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x40153A8")]
        [FieldOffset(Offset = "0x20")]
        public BirdsSpawner _003C_003E4__this;

        [Token(Token = "0x40153A9")]
        [FieldOffset(Offset = "0x28")]
        public int count;

        [Token(Token = "0x40153AA")]
        [FieldOffset(Offset = "0x2C")]
        private int _003CcurrentCount_003E5__2;

        [Token(Token = "0x17003DEF")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6018DD4")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DD4 token=0x6018DD4 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003DF0")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6018DD6")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DD6 token=0x6018DD6 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6018DD1")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CSpawnBirds_003Ed__7(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DD1 token=0x6018DD1 RVA=0x6C2010");
        }

        [Token(Token = "0x6018DD2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DD2 token=0x6018DD2 RVA=0x6C2000");
        }

        [Token(Token = "0x6018DD3")]
        [Address(RVA = "0x19BEA60", Offset = "0x19BD460", VA = "0x1819BEA60", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DD3 token=0x6018DD3 RVA=0x19BEA60");
        }

        [Token(Token = "0x6018DD5")]
        [Address(RVA = "0x19BED40", Offset = "0x19BD740", VA = "0x1819BED40", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DD5 token=0x6018DD5 RVA=0x19BED40");
        }
    }

    [Token(Token = "0x40153A2")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private BezierSpline[] _paths;

    [Token(Token = "0x40153A3")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private GameObject[] _birdsPrefabs;

    [Token(Token = "0x40153A4")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private int _count;

    [Token(Token = "0x40153A5")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    private float _spawnDelay;

    [Token(Token = "0x6018DCC")]
    [Address(RVA = "0x19BE6C0", Offset = "0x19BD0C0", VA = "0x1819BE6C0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DCC token=0x6018DCC RVA=0x19BE6C0");
    }

    [Token(Token = "0x6018DCD")]
    [Address(RVA = "0x19BE6C0", Offset = "0x19BD0C0", VA = "0x1819BE6C0")]
    public void Spawn()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DCD token=0x6018DCD RVA=0x19BE6C0");
    }

    [Token(Token = "0x6018DCE")]
    [Address(RVA = "0x19BE820", Offset = "0x19BD220", VA = "0x1819BE820")]
    public void Spawn(int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DCE token=0x6018DCE RVA=0x19BE820");
    }

    [Token(Token = "0x6018DCF")]
    [Address(RVA = "0x19BE960", Offset = "0x19BD360", VA = "0x1819BE960")]
    [IteratorStateMachine(typeof(_003CSpawnBirds_003Ed__7))]
    private IEnumerator SpawnBirds(int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DCF token=0x6018DCF RVA=0x19BE960");
    }

    [Token(Token = "0x6018DD0")]
    [Address(RVA = "0x19BEA10", Offset = "0x19BD410", VA = "0x1819BEA10")]
    public BirdsSpawner()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DD0 token=0x6018DD0 RVA=0x19BEA10");
    }
}
