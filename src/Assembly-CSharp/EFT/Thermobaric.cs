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

namespace EFT;

[Token(Token = "0x20018C1")]
public class Thermobaric
{
    [Token(Token = "0x20018C2")]
    private struct ThermobaricData
    {
        [Token(Token = "0x20018C3")]
        [CompilerGenerated]
        private sealed class _003CGetNeighbours_003Ed__4 : IEnumerable<Cell>, IEnumerable, IEnumerator<Cell>, IEnumerator, IDisposable
        {
            [Token(Token = "0x4009314")]
            [FieldOffset(Offset = "0x10")]
            private int _003C_003E1__state;

            [Token(Token = "0x4009315")]
            [FieldOffset(Offset = "0x14")]
            private Cell _003C_003E2__current;

            [Token(Token = "0x4009316")]
            [FieldOffset(Offset = "0x2C")]
            private int _003C_003El__initialThreadId;

            [Token(Token = "0x4009317")]
            [FieldOffset(Offset = "0x30")]
            private Cell cell;

            [Token(Token = "0x4009318")]
            [FieldOffset(Offset = "0x48")]
            public Cell _003C_003E3__cell;

            [Token(Token = "0x4009319")]
            [FieldOffset(Offset = "0x60")]
            public ThermobaricData _003C_003E4__this;

            [Token(Token = "0x400931A")]
            [FieldOffset(Offset = "0x78")]
            public ThermobaricData _003C_003E3___003C_003E4__this;

            [Token(Token = "0x400931B")]
            [FieldOffset(Offset = "0x90")]
            private Vector3 _003Cposition_003E5__2;

            [Token(Token = "0x400931C")]
            [FieldOffset(Offset = "0x9C")]
            private float _003CcellSize_003E5__3;

            [Token(Token = "0x400931D")]
            [FieldOffset(Offset = "0xA0")]
            private int _003CstepsTo_003E5__4;

            [Token(Token = "0x17001830")]
            private Cell System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EThermobaric_002ECell_003E_002ECurrent
            {
                [Token(Token = "0x6009DBC")]
                [Address(RVA = "0x257EB10", Offset = "0x257D510", VA = "0x18257EB10", Slot = "6")]
                [DebuggerHidden]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009DBC token=0x6009DBC RVA=0x257EB10"); }
            }

            [Token(Token = "0x17001831")]
            private object System_002ECollections_002EIEnumerator_002ECurrent
            {
                [Token(Token = "0x6009DBE")]
                [Address(RVA = "0x257EB70", Offset = "0x257D570", VA = "0x18257EB70", Slot = "9")]
                [DebuggerHidden]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009DBE token=0x6009DBE RVA=0x257EB70"); }
            }

            [Token(Token = "0x6009DB9")]
            [Address(RVA = "0x257E780", Offset = "0x257D180", VA = "0x18257E780")]
            [DebuggerHidden]
            public _003CGetNeighbours_003Ed__4(int _003C_003E1__state)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009DB9 token=0x6009DB9 RVA=0x257E780");
            }

            [Token(Token = "0x6009DBA")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
            [DebuggerHidden]
            private void System_002EIDisposable_002EDispose()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009DBA token=0x6009DBA RVA=0x6C2000");
            }

            [Token(Token = "0x6009DBB")]
            [Address(RVA = "0x257E7A0", Offset = "0x257D1A0", VA = "0x18257E7A0", Slot = "8")]
            private bool MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009DBB token=0x6009DBB RVA=0x257E7A0");
            }

            [Token(Token = "0x6009DBD")]
            [Address(RVA = "0x257EB30", Offset = "0x257D530", VA = "0x18257EB30", Slot = "10")]
            [DebuggerHidden]
            private void System_002ECollections_002EIEnumerator_002EReset()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009DBD token=0x6009DBD RVA=0x257EB30");
            }

            [Token(Token = "0x6009DBF")]
            [Address(RVA = "0x257EBD0", Offset = "0x257D5D0", VA = "0x18257EBD0", Slot = "4")]
            [DebuggerHidden]
            private IEnumerator<Cell> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EThermobaric_002ECell_003E_002EGetEnumerator()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009DBF token=0x6009DBF RVA=0x257EBD0");
            }

            [Token(Token = "0x6009DC0")]
            [Address(RVA = "0x257EBD0", Offset = "0x257D5D0", VA = "0x18257EBD0", Slot = "5")]
            [DebuggerHidden]
            private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009DC0 token=0x6009DC0 RVA=0x257EBD0");
            }
        }

        [Token(Token = "0x4009311")]
        [FieldOffset(Offset = "0x0")]
        public HashSet<Cell> Frontier;

        [Token(Token = "0x4009312")]
        [FieldOffset(Offset = "0x8")]
        public HashSet<Cell> Checked;

        [Token(Token = "0x4009313")]
        [FieldOffset(Offset = "0x10")]
        public HashSet<Cell> Buffer;

        [Token(Token = "0x6009DB5")]
        [Address(RVA = "0x257DBF0", Offset = "0x257C5F0", VA = "0x18257DBF0")]
        public void Proceed()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009DB5 token=0x6009DB5 RVA=0x257DBF0");
        }

        [Token(Token = "0x6009DB6")]
        [Address(RVA = "0x257E330", Offset = "0x257CD30", VA = "0x18257E330")]
        [IteratorStateMachine(typeof(_003CGetNeighbours_003Ed__4))]
        private IEnumerable<Cell> GetNeighbours(Cell cell)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009DB6 token=0x6009DB6 RVA=0x257E330");
        }

        [Token(Token = "0x6009DB7")]
        [Address(RVA = "0x257E410", Offset = "0x257CE10", VA = "0x18257E410")]
        private void ProceedStep(Cell origin, Cell target)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009DB7 token=0x6009DB7 RVA=0x257E410");
        }

        [Token(Token = "0x6009DB8")]
        [Address(RVA = "0x257E570", Offset = "0x257CF70", VA = "0x18257E570")]
        private bool CanStep(Cell from, Cell to)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009DB8 token=0x6009DB8 RVA=0x257E570");
        }
    }

    [Token(Token = "0x20018C4")]
    public struct Cell : IEquatable<Cell>
    {
        [Token(Token = "0x400931E")]
        [FieldOffset(Offset = "0x0")]
        public bool NoWay;

        [Token(Token = "0x400931F")]
        [FieldOffset(Offset = "0x4")]
        public Vector3 Position;

        [Token(Token = "0x4009320")]
        [FieldOffset(Offset = "0x10")]
        public float CellSize;

        [Token(Token = "0x4009321")]
        [FieldOffset(Offset = "0x14")]
        public int StepsTo;

        [Token(Token = "0x4009322")]
        private const int BIG_ENOUGH_INT = 16384;

        [Token(Token = "0x4009323")]
        private const double BIG_ENOUGH_FLOOR = 16384.0;

        [Token(Token = "0x6009DC1")]
        [Address(RVA = "0x257ECD0", Offset = "0x257D6D0", VA = "0x18257ECD0")]
        public Cell(Vector3 position, float cellSize, int stepsTo)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009DC1 token=0x6009DC1 RVA=0x257ECD0");
        }

        [Token(Token = "0x6009DC2")]
        [Address(RVA = "0x257ECF0", Offset = "0x257D6F0", VA = "0x18257ECF0")]
        private static int FastFloor(float f)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009DC2 token=0x6009DC2 RVA=0x257ECF0");
        }

        [Token(Token = "0x6009DC3")]
        [Address(RVA = "0x257ED10", Offset = "0x257D710", VA = "0x18257ED10", Slot = "2")]
        public override int GetHashCode()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009DC3 token=0x6009DC3 RVA=0x257ED10");
        }

        [Token(Token = "0x6009DC4")]
        [Address(RVA = "0x257ED90", Offset = "0x257D790", VA = "0x18257ED90", Slot = "4")]
        public bool Equals(Cell other)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009DC4 token=0x6009DC4 RVA=0x257ED90");
        }

        [Token(Token = "0x6009DC5")]
        [Address(RVA = "0x257EE80", Offset = "0x257D880", VA = "0x18257EE80", Slot = "0")]
        public override bool Equals(object obj)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009DC5 token=0x6009DC5 RVA=0x257EE80");
        }
    }

    [Token(Token = "0x400930B")]
    [FieldOffset(Offset = "0x0")]
    public static Thermobaric Instance;

    [Token(Token = "0x400930C")]
    private const float CELL_SIZE_CALCULATE = 0.5f;

    [Token(Token = "0x400930D")]
    private const float CELL_SIZE_RENDER = 1f;

    [Token(Token = "0x400930E")]
    [FieldOffset(Offset = "0x8")]
    public static int Iterations;

    [Token(Token = "0x400930F")]
    [FieldOffset(Offset = "0xC")]
    public static int CellsLimit;

    [Token(Token = "0x4009310")]
    [FieldOffset(Offset = "0x10")]
    private readonly HashSet<Cell> _buffer;

    [Token(Token = "0x6009DB2")]
    [Address(RVA = "0x257D260", Offset = "0x257BC60", VA = "0x18257D260")]
    public void CalculateFrom(Vector3 origin, Vector3 forward)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009DB2 token=0x6009DB2 RVA=0x257D260");
    }

    [Token(Token = "0x6009DB3")]
    [Address(RVA = "0x257D9D0", Offset = "0x257C3D0", VA = "0x18257D9D0")]
    public Thermobaric()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009DB3 token=0x6009DB3 RVA=0x257D9D0");
    }

    [Token(Token = "0x6009DB4")]
    [Address(RVA = "0x257DA80", Offset = "0x257C480", VA = "0x18257DA80")]
    static Thermobaric()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009DB4 token=0x6009DB4 RVA=0x257DA80");
    }
}
