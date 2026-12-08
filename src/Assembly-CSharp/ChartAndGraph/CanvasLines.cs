// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

namespace ChartAndGraph;

[Token(Token = "0x2001650")]
public class CanvasLines : MaskableGraphic
{
    [Token(Token = "0x2001651")]
    internal struct Line
    {
        [Token(Token = "0x40085E2")]
        [FieldOffset(Offset = "0x0")]
        [CompilerGenerated]
        private bool Degenerated__BackingField;

        [Token(Token = "0x40085E3")]
        [FieldOffset(Offset = "0x4")]
        [CompilerGenerated]
        private Vector3 P1__BackingField;

        [Token(Token = "0x40085E4")]
        [FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private Vector3 P2__BackingField;

        [Token(Token = "0x40085E5")]
        [FieldOffset(Offset = "0x1C")]
        [CompilerGenerated]
        private Vector3 P3__BackingField;

        [Token(Token = "0x40085E6")]
        [FieldOffset(Offset = "0x28")]
        [CompilerGenerated]
        private Vector3 P4__BackingField;

        [Token(Token = "0x40085E7")]
        [FieldOffset(Offset = "0x34")]
        [CompilerGenerated]
        private Vector3 From__BackingField;

        [Token(Token = "0x40085E8")]
        [FieldOffset(Offset = "0x40")]
        [CompilerGenerated]
        private Vector3 To__BackingField;

        [Token(Token = "0x40085E9")]
        [FieldOffset(Offset = "0x4C")]
        [CompilerGenerated]
        private Vector3 Dir__BackingField;

        [Token(Token = "0x40085EA")]
        [FieldOffset(Offset = "0x58")]
        [CompilerGenerated]
        private float Mag__BackingField;

        [Token(Token = "0x40085EB")]
        [FieldOffset(Offset = "0x5C")]
        [CompilerGenerated]
        private Vector3 Normal__BackingField;

        [Token(Token = "0x17001508")]
        public bool Degenerated
        {
            [Token(Token = "0x6008FB4")]
            [Address(RVA = "0xC80F80", Offset = "0xC7F980", VA = "0x180C80F80")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FB4 token=0x6008FB4 RVA=0xC80F80");
            }
            [Token(Token = "0x6008FB5")]
            [Address(RVA = "0xF45640", Offset = "0xF44040", VA = "0x180F45640")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FB5 token=0x6008FB5 RVA=0xF45640"); }
        }

        [Token(Token = "0x17001509")]
        public Vector3 P1
        {
            [Token(Token = "0x6008FB6")]
            [Address(RVA = "0x2497250", Offset = "0x2495C50", VA = "0x182497250")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FB6 token=0x6008FB6 RVA=0x2497250");
            }
            [Token(Token = "0x6008FB7")]
            [Address(RVA = "0x2497270", Offset = "0x2495C70", VA = "0x182497270")]
            [CompilerGenerated]
            private set
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FB7 token=0x6008FB7 RVA=0x2497270");
            }
        }

        [Token(Token = "0x1700150A")]
        public Vector3 P2
        {
            [Token(Token = "0x6008FB8")]
            [Address(RVA = "0xBDCA10", Offset = "0xBDB410", VA = "0x180BDCA10")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FB8 token=0x6008FB8 RVA=0xBDCA10");
            }
            [Token(Token = "0x6008FB9")]
            [Address(RVA = "0x8220F0", Offset = "0x820AF0", VA = "0x1808220F0")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FB9 token=0x6008FB9 RVA=0x8220F0"); }
        }

        [Token(Token = "0x1700150B")]
        public Vector3 P3
        {
            [Token(Token = "0x6008FBA")]
            [Address(RVA = "0x1228DE0", Offset = "0x12277E0", VA = "0x181228DE0")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FBA token=0x6008FBA RVA=0x1228DE0");
            }
            [Token(Token = "0x6008FBB")]
            [Address(RVA = "0x1228E00", Offset = "0x1227800", VA = "0x181228E00")]
            [CompilerGenerated]
            private set
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FBB token=0x6008FBB RVA=0x1228E00");
            }
        }

        [Token(Token = "0x1700150C")]
        public Vector3 P4
        {
            [Token(Token = "0x6008FBC")]
            [Address(RVA = "0xDC7230", Offset = "0xDC5C30", VA = "0x180DC7230")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FBC token=0x6008FBC RVA=0xDC7230");
            }
            [Token(Token = "0x6008FBD")]
            [Address(RVA = "0x1221C70", Offset = "0x1220670", VA = "0x181221C70")]
            [CompilerGenerated]
            private set
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FBD token=0x6008FBD RVA=0x1221C70");
            }
        }

        [Token(Token = "0x1700150D")]
        public Vector3 From
        {
            [Token(Token = "0x6008FBE")]
            [Address(RVA = "0xDC7250", Offset = "0xDC5C50", VA = "0x180DC7250")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FBE token=0x6008FBE RVA=0xDC7250");
            }
            [Token(Token = "0x6008FBF")]
            [Address(RVA = "0x2497280", Offset = "0x2495C80", VA = "0x182497280")]
            [CompilerGenerated]
            private set
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FBF token=0x6008FBF RVA=0x2497280");
            }
        }

        [Token(Token = "0x1700150E")]
        public Vector3 To
        {
            [Token(Token = "0x6008FC0")]
            [Address(RVA = "0x1B05210", Offset = "0x1B03C10", VA = "0x181B05210")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FC0 token=0x6008FC0 RVA=0x1B05210");
            }
            [Token(Token = "0x6008FC1")]
            [Address(RVA = "0x21DA8C0", Offset = "0x21D92C0", VA = "0x1821DA8C0")]
            [CompilerGenerated]
            private set
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FC1 token=0x6008FC1 RVA=0x21DA8C0");
            }
        }

        [Token(Token = "0x1700150F")]
        public Vector3 Dir
        {
            [Token(Token = "0x6008FC2")]
            [Address(RVA = "0xA53730", Offset = "0xA52130", VA = "0x180A53730")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FC2 token=0x6008FC2 RVA=0xA53730");
            }
            [Token(Token = "0x6008FC3")]
            [Address(RVA = "0x2497290", Offset = "0x2495C90", VA = "0x182497290")]
            [CompilerGenerated]
            private set
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FC3 token=0x6008FC3 RVA=0x2497290");
            }
        }

        [Token(Token = "0x17001510")]
        public float Mag
        {
            [Token(Token = "0x6008FC4")]
            [Address(RVA = "0x927B40", Offset = "0x926540", VA = "0x180927B40")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FC4 token=0x6008FC4 RVA=0x927B40");
            }
            [Token(Token = "0x6008FC5")]
            [Address(RVA = "0xE83490", Offset = "0xE81E90", VA = "0x180E83490")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FC5 token=0x6008FC5 RVA=0xE83490"); }
        }

        [Token(Token = "0x17001511")]
        public Vector3 Normal
        {
            [Token(Token = "0x6008FC6")]
            [Address(RVA = "0xEDC830", Offset = "0xEDB230", VA = "0x180EDC830")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FC6 token=0x6008FC6 RVA=0xEDC830");
            }
            [Token(Token = "0x6008FC7")]
            [Address(RVA = "0x11F2140", Offset = "0x11F0B40", VA = "0x1811F2140")]
            [CompilerGenerated]
            private set
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FC7 token=0x6008FC7 RVA=0x11F2140");
            }
        }

        [Token(Token = "0x6008FB3")]
        [Address(RVA = "0x2496E70", Offset = "0x2495870", VA = "0x182496E70")]
        public Line(Vector3 from, Vector3 to, float halfThickness, bool hasNext, bool hasPrev)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FB3 token=0x6008FB3 RVA=0x2496E70");
        }
    }

    [Token(Token = "0x2001652")]
    internal class LineSegement
    {
        [Serializable]
        [Token(Token = "0x2001653")]
        [CompilerGenerated]
        private sealed class _003C_003Ec
        {
            [Token(Token = "0x40085ED")]
            [FieldOffset(Offset = "0x0")]
            public static readonly _003C_003Ec _003C_003E9;

            [Token(Token = "0x40085EE")]
            [FieldOffset(Offset = "0x8")]
            public static Func<Vector3, Vector4> _003C_003E9__1_0;

            [Token(Token = "0x6008FD0")]
            [Address(RVA = "0x2497B30", Offset = "0x2496530", VA = "0x182497B30")]
            static _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FD0 token=0x6008FD0 RVA=0x2497B30");
            }

            [Token(Token = "0x6008FD1")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FD1 token=0x6008FD1 RVA=0x6C2000");
            }

            [Token(Token = "0x6008FD2")]
            [Address(RVA = "0x2497BD0", Offset = "0x24965D0", VA = "0x182497BD0")]
            internal Vector4 _003C_002Ector_003Eb__1_0(Vector3 x)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FD2 token=0x6008FD2 RVA=0x2497BD0");
            }
        }

        [Token(Token = "0x40085EC")]
        [FieldOffset(Offset = "0x10")]
        private List<Vector4> mLines;

        [Token(Token = "0x17001512")]
        public int PointCount
        {
            [Token(Token = "0x6008FCB")]
            [Address(RVA = "0x2497770", Offset = "0x2496170", VA = "0x182497770")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FCB token=0x6008FCB RVA=0x2497770"); }
        }

        [Token(Token = "0x17001513")]
        public int LineCount
        {
            [Token(Token = "0x6008FCC")]
            [Address(RVA = "0x24977C0", Offset = "0x24961C0", VA = "0x1824977C0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FCC token=0x6008FCC RVA=0x24977C0"); }
        }

        [Token(Token = "0x6008FC8")]
        [Address(RVA = "0x24972A0", Offset = "0x2495CA0", VA = "0x1824972A0")]
        public LineSegement(IList<Vector3> lines)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FC8 token=0x6008FC8 RVA=0x24972A0");
        }

        [Token(Token = "0x6008FC9")]
        [Address(RVA = "0x24975C0", Offset = "0x2495FC0", VA = "0x1824975C0")]
        public LineSegement(IList<Vector4> lines)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FC9 token=0x6008FC9 RVA=0x24975C0");
        }

        [Token(Token = "0x6008FCA")]
        [Address(RVA = "0x24976D0", Offset = "0x24960D0", VA = "0x1824976D0")]
        public void ModifiyLines(List<Vector4> v)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FCA token=0x6008FCA RVA=0x24976D0");
        }

        [Token(Token = "0x6008FCD")]
        [Address(RVA = "0x2497810", Offset = "0x2496210", VA = "0x182497810")]
        public Vector4 getPoint(int index)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FCD token=0x6008FCD RVA=0x2497810");
        }

        [Token(Token = "0x6008FCE")]
        [Address(RVA = "0x24978A0", Offset = "0x24962A0", VA = "0x1824978A0")]
        public void GetLine(int index, out Vector3 from, out Vector3 to)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FCE token=0x6008FCE RVA=0x24978A0");
        }

        [Token(Token = "0x6008FCF")]
        [Address(RVA = "0x24979B0", Offset = "0x24963B0", VA = "0x1824979B0")]
        public Line GetLine(int index, float halfThickness, bool hasPrev, bool hasNext)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FCF token=0x6008FCF RVA=0x24979B0");
        }
    }

    [Token(Token = "0x2001654")]
    [CompilerGenerated]
    private sealed class _003CgetDotVeritces_003Ed__61 : IEnumerable<UIVertex>, IEnumerable, IEnumerator<UIVertex>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40085EF")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40085F0")]
        [FieldOffset(Offset = "0x14")]
        private UIVertex _003C_003E2__current;

        [Token(Token = "0x40085F1")]
        [FieldOffset(Offset = "0x90")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x40085F2")]
        [FieldOffset(Offset = "0x98")]
        public CanvasLines _003C_003E4__this;

        [Token(Token = "0x40085F3")]
        [FieldOffset(Offset = "0xA0")]
        private float _003Cz_003E5__2;

        [Token(Token = "0x40085F4")]
        [FieldOffset(Offset = "0xA4")]
        private int _003Ci_003E5__3;

        [Token(Token = "0x40085F5")]
        [FieldOffset(Offset = "0xA8")]
        private LineSegement _003Cseg_003E5__4;

        [Token(Token = "0x40085F6")]
        [FieldOffset(Offset = "0xB0")]
        private int _003Ctotal_003E5__5;

        [Token(Token = "0x40085F7")]
        [FieldOffset(Offset = "0xB4")]
        private int _003Cj_003E5__6;

        [Token(Token = "0x40085F8")]
        [FieldOffset(Offset = "0xB8")]
        private UIVertex _003Cv2_003E5__7;

        [Token(Token = "0x40085F9")]
        [FieldOffset(Offset = "0x134")]
        private UIVertex _003Cv3_003E5__8;

        [Token(Token = "0x40085FA")]
        [FieldOffset(Offset = "0x1B0")]
        private UIVertex _003Cv4_003E5__9;

        [Token(Token = "0x17001514")]
        private UIVertex System_002ECollections_002EGeneric_002EIEnumerator_003CUnityEngine_002EUIVertex_003E_002ECurrent
        {
            [Token(Token = "0x6008FD6")]
            [Address(RVA = "0x2498560", Offset = "0x2496F60", VA = "0x182498560", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FD6 token=0x6008FD6 RVA=0x2498560"); }
        }

        [Token(Token = "0x17001515")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6008FD8")]
            [Address(RVA = "0x2498600", Offset = "0x2497000", VA = "0x182498600", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FD8 token=0x6008FD8 RVA=0x2498600"); }
        }

        [Token(Token = "0x6008FD3")]
        [Address(RVA = "0x2497BF0", Offset = "0x24965F0", VA = "0x182497BF0")]
        [DebuggerHidden]
        public _003CgetDotVeritces_003Ed__61(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FD3 token=0x6008FD3 RVA=0x2497BF0");
        }

        [Token(Token = "0x6008FD4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FD4 token=0x6008FD4 RVA=0x6C2000");
        }

        [Token(Token = "0x6008FD5")]
        [Address(RVA = "0x2497C10", Offset = "0x2496610", VA = "0x182497C10", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FD5 token=0x6008FD5 RVA=0x2497C10");
        }

        [Token(Token = "0x6008FD7")]
        [Address(RVA = "0x24985C0", Offset = "0x2496FC0", VA = "0x1824985C0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FD7 token=0x6008FD7 RVA=0x24985C0");
        }

        [Token(Token = "0x6008FD9")]
        [Address(RVA = "0x24986B0", Offset = "0x24970B0", VA = "0x1824986B0", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<UIVertex> System_002ECollections_002EGeneric_002EIEnumerable_003CUnityEngine_002EUIVertex_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FD9 token=0x6008FD9 RVA=0x24986B0");
        }

        [Token(Token = "0x6008FDA")]
        [Address(RVA = "0x24986B0", Offset = "0x24970B0", VA = "0x1824986B0", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FDA token=0x6008FDA RVA=0x24986B0");
        }
    }

    [Token(Token = "0x2001655")]
    [CompilerGenerated]
    private sealed class _003CgetFillVeritces_003Ed__63
        : IEnumerable<UIVertex>,
            IEnumerable,
            IEnumerator<UIVertex>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x40085FB")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40085FC")]
        [FieldOffset(Offset = "0x14")]
        private UIVertex _003C_003E2__current;

        [Token(Token = "0x40085FD")]
        [FieldOffset(Offset = "0x90")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x40085FE")]
        [FieldOffset(Offset = "0x98")]
        public CanvasLines _003C_003E4__this;

        [Token(Token = "0x40085FF")]
        [FieldOffset(Offset = "0xA0")]
        private float _003Cz_003E5__2;

        [Token(Token = "0x4008600")]
        [FieldOffset(Offset = "0xA4")]
        private int _003Ci_003E5__3;

        [Token(Token = "0x4008601")]
        [FieldOffset(Offset = "0xA8")]
        private LineSegement _003Cseg_003E5__4;

        [Token(Token = "0x4008602")]
        [FieldOffset(Offset = "0xB0")]
        private int _003CtotalLines_003E5__5;

        [Token(Token = "0x4008603")]
        [FieldOffset(Offset = "0xB4")]
        private int _003Cj_003E5__6;

        [Token(Token = "0x4008604")]
        [FieldOffset(Offset = "0xB8")]
        private UIVertex _003Cv2_003E5__7;

        [Token(Token = "0x4008605")]
        [FieldOffset(Offset = "0x134")]
        private UIVertex _003Cv3_003E5__8;

        [Token(Token = "0x4008606")]
        [FieldOffset(Offset = "0x1B0")]
        private UIVertex _003Cv4_003E5__9;

        [Token(Token = "0x17001516")]
        private UIVertex System_002ECollections_002EGeneric_002EIEnumerator_003CUnityEngine_002EUIVertex_003E_002ECurrent
        {
            [Token(Token = "0x6008FDE")]
            [Address(RVA = "0x2498560", Offset = "0x2496F60", VA = "0x182498560", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FDE token=0x6008FDE RVA=0x2498560"); }
        }

        [Token(Token = "0x17001517")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6008FE0")]
            [Address(RVA = "0x24992E0", Offset = "0x2497CE0", VA = "0x1824992E0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FE0 token=0x6008FE0 RVA=0x24992E0"); }
        }

        [Token(Token = "0x6008FDB")]
        [Address(RVA = "0x2497BF0", Offset = "0x24965F0", VA = "0x182497BF0")]
        [DebuggerHidden]
        public _003CgetFillVeritces_003Ed__63(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FDB token=0x6008FDB RVA=0x2497BF0");
        }

        [Token(Token = "0x6008FDC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FDC token=0x6008FDC RVA=0x6C2000");
        }

        [Token(Token = "0x6008FDD")]
        [Address(RVA = "0x2498790", Offset = "0x2497190", VA = "0x182498790", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FDD token=0x6008FDD RVA=0x2498790");
        }

        [Token(Token = "0x6008FDF")]
        [Address(RVA = "0x24992A0", Offset = "0x2497CA0", VA = "0x1824992A0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FDF token=0x6008FDF RVA=0x24992A0");
        }

        [Token(Token = "0x6008FE1")]
        [Address(RVA = "0x2499390", Offset = "0x2497D90", VA = "0x182499390", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<UIVertex> System_002ECollections_002EGeneric_002EIEnumerable_003CUnityEngine_002EUIVertex_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FE1 token=0x6008FE1 RVA=0x2499390");
        }

        [Token(Token = "0x6008FE2")]
        [Address(RVA = "0x2499390", Offset = "0x2497D90", VA = "0x182499390", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FE2 token=0x6008FE2 RVA=0x2499390");
        }
    }

    [Token(Token = "0x2001656")]
    [CompilerGenerated]
    private sealed class _003CgetLineVertices_003Ed__64
        : IEnumerable<UIVertex>,
            IEnumerable,
            IEnumerator<UIVertex>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x4008607")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4008608")]
        [FieldOffset(Offset = "0x14")]
        private UIVertex _003C_003E2__current;

        [Token(Token = "0x4008609")]
        [FieldOffset(Offset = "0x90")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400860A")]
        [FieldOffset(Offset = "0x98")]
        public CanvasLines _003C_003E4__this;

        [Token(Token = "0x400860B")]
        [FieldOffset(Offset = "0xA0")]
        private float _003ChalfThickness_003E5__2;

        [Token(Token = "0x400860C")]
        [FieldOffset(Offset = "0xA4")]
        private float _003Cz_003E5__3;

        [Token(Token = "0x400860D")]
        [FieldOffset(Offset = "0xA8")]
        private int _003Ci_003E5__4;

        [Token(Token = "0x400860E")]
        [FieldOffset(Offset = "0xB0")]
        private LineSegement _003Cseg_003E5__5;

        [Token(Token = "0x400860F")]
        [FieldOffset(Offset = "0xB8")]
        private int _003CtotalLines_003E5__6;

        [Token(Token = "0x4008610")]
        [FieldOffset(Offset = "0xBC")]
        private Line? _003Cpeek_003E5__7;

        [Token(Token = "0x4008611")]
        [FieldOffset(Offset = "0x128")]
        private Line? _003Cprev_003E5__8;

        [Token(Token = "0x4008612")]
        [FieldOffset(Offset = "0x194")]
        private float _003CtileUv_003E5__9;

        [Token(Token = "0x4008613")]
        [FieldOffset(Offset = "0x198")]
        private float _003CtotalUv_003E5__10;

        [Token(Token = "0x4008614")]
        [FieldOffset(Offset = "0x19C")]
        private int _003Cj_003E5__11;

        [Token(Token = "0x4008615")]
        [FieldOffset(Offset = "0x1A0")]
        private Line _003Cline_003E5__12;

        [Token(Token = "0x4008616")]
        [FieldOffset(Offset = "0x208")]
        private UIVertex _003Cv1_003E5__13;

        [Token(Token = "0x4008617")]
        [FieldOffset(Offset = "0x284")]
        private UIVertex _003Cv2_003E5__14;

        [Token(Token = "0x4008618")]
        [FieldOffset(Offset = "0x300")]
        private UIVertex _003Cv3_003E5__15;

        [Token(Token = "0x4008619")]
        [FieldOffset(Offset = "0x37C")]
        private UIVertex _003Cv4_003E5__16;

        [Token(Token = "0x400861A")]
        [FieldOffset(Offset = "0x3F8")]
        private float _003CmyZ_003E5__17;

        [Token(Token = "0x400861B")]
        [FieldOffset(Offset = "0x3FC")]
        private Vector3 _003Ca1_003E5__18;

        [Token(Token = "0x400861C")]
        [FieldOffset(Offset = "0x408")]
        private Vector3 _003Ca2_003E5__19;

        [Token(Token = "0x17001518")]
        private UIVertex System_002ECollections_002EGeneric_002EIEnumerator_003CUnityEngine_002EUIVertex_003E_002ECurrent
        {
            [Token(Token = "0x6008FE6")]
            [Address(RVA = "0x2498560", Offset = "0x2496F60", VA = "0x182498560", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FE6 token=0x6008FE6 RVA=0x2498560"); }
        }

        [Token(Token = "0x17001519")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6008FE8")]
            [Address(RVA = "0x249AB10", Offset = "0x2499510", VA = "0x18249AB10", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FE8 token=0x6008FE8 RVA=0x249AB10"); }
        }

        [Token(Token = "0x6008FE3")]
        [Address(RVA = "0x2497BF0", Offset = "0x24965F0", VA = "0x182497BF0")]
        [DebuggerHidden]
        public _003CgetLineVertices_003Ed__64(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FE3 token=0x6008FE3 RVA=0x2497BF0");
        }

        [Token(Token = "0x6008FE4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FE4 token=0x6008FE4 RVA=0x6C2000");
        }

        [Token(Token = "0x6008FE5")]
        [Address(RVA = "0x2499470", Offset = "0x2497E70", VA = "0x182499470", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FE5 token=0x6008FE5 RVA=0x2499470");
        }

        [Token(Token = "0x6008FE7")]
        [Address(RVA = "0x249AAD0", Offset = "0x24994D0", VA = "0x18249AAD0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FE7 token=0x6008FE7 RVA=0x249AAD0");
        }

        [Token(Token = "0x6008FE9")]
        [Address(RVA = "0x249ABC0", Offset = "0x24995C0", VA = "0x18249ABC0", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<UIVertex> System_002ECollections_002EGeneric_002EIEnumerable_003CUnityEngine_002EUIVertex_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FE9 token=0x6008FE9 RVA=0x249ABC0");
        }

        [Token(Token = "0x6008FEA")]
        [Address(RVA = "0x249ABC0", Offset = "0x24995C0", VA = "0x18249ABC0", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FEA token=0x6008FEA RVA=0x249ABC0");
        }
    }

    [Token(Token = "0x40085C1")]
    [FieldOffset(Offset = "0xE0")]
    public float Thickness;

    [Token(Token = "0x40085C2")]
    [FieldOffset(Offset = "0xE4")]
    private float innerTile;

    [Token(Token = "0x40085C3")]
    [FieldOffset(Offset = "0xE8")]
    private bool mFillRender;

    [Token(Token = "0x40085C4")]
    [FieldOffset(Offset = "0xE9")]
    private bool mPointRender;

    [Token(Token = "0x40085C5")]
    [FieldOffset(Offset = "0xEC")]
    private float mPointSize;

    [Token(Token = "0x40085C6")]
    [FieldOffset(Offset = "0xF0")]
    private Rect mFillRect;

    [Token(Token = "0x40085C7")]
    [FieldOffset(Offset = "0x100")]
    private bool mStretchY;

    [Token(Token = "0x40085C8")]
    [FieldOffset(Offset = "0x108")]
    private Material mCachedMaterial;

    [Token(Token = "0x40085C9")]
    [FieldOffset(Offset = "0x110")]
    private SensitivityControl mControl;

    [Token(Token = "0x40085CA")]
    [FieldOffset(Offset = "0x118")]
    private ChartItemEffect mHoverPrefab;

    [Token(Token = "0x40085CB")]
    [FieldOffset(Offset = "0x120")]
    private ChartItemEffect mCurrentHover;

    [Token(Token = "0x40085CC")]
    [FieldOffset(Offset = "0x128")]
    private List<ChartItemEffect> mHoverObjectes;

    [Token(Token = "0x40085CD")]
    [FieldOffset(Offset = "0x130")]
    private List<ChartItemEffect> mHoverFreeObjects;

    [Token(Token = "0x40085CE")]
    [FieldOffset(Offset = "0x138")]
    private List<LineSegement> mLines;

    [Token(Token = "0x40085CF")]
    [FieldOffset(Offset = "0x140")]
    private bool mIsMouseIn;

    [Token(Token = "0x40085D0")]
    [FieldOffset(Offset = "0x144")]
    private float mMinX;

    [Token(Token = "0x40085D1")]
    [FieldOffset(Offset = "0x148")]
    private float mMinY;

    [Token(Token = "0x40085D2")]
    [FieldOffset(Offset = "0x14C")]
    private float mMaxX;

    [Token(Token = "0x40085D3")]
    [FieldOffset(Offset = "0x150")]
    private float mMaxY;

    [Token(Token = "0x40085D4")]
    [FieldOffset(Offset = "0x154")]
    private int mPickedI;

    [Token(Token = "0x40085D5")]
    [FieldOffset(Offset = "0x158")]
    private int mPickedJ;

    [Token(Token = "0x40085D6")]
    [FieldOffset(Offset = "0x15C")]
    private Vector2 mLastMousePosition;

    [Token(Token = "0x40085D7")]
    [FieldOffset(Offset = "0x168")]
    private GraphicRaycaster mCaster;

    [Token(Token = "0x40085D8")]
    [FieldOffset(Offset = "0x170")]
    [CompilerGenerated]
    private Action<int, Vector2> m_Hover;

    [Token(Token = "0x40085D9")]
    [FieldOffset(Offset = "0x178")]
    [CompilerGenerated]
    private Action<int, Vector2> m_Click;

    [Token(Token = "0x40085DA")]
    [FieldOffset(Offset = "0x180")]
    [CompilerGenerated]
    private Action m_Leave;

    [Token(Token = "0x40085DB")]
    [FieldOffset(Offset = "0x188")]
    private Rect? ViewRect;

    [Token(Token = "0x40085DC")]
    [FieldOffset(Offset = "0x1A0")]
    private WorldSpaceChartMesh mMesh;

    [Token(Token = "0x40085DD")]
    [FieldOffset(Offset = "0x1A8")]
    private Rect? mUvRect;

    [Token(Token = "0x40085DE")]
    [FieldOffset(Offset = "0x1BC")]
    private bool mForceMouseMove;

    [Token(Token = "0x40085DF")]
    [FieldOffset(Offset = "0x1C0")]
    public int refrenceIndex;

    [Token(Token = "0x40085E0")]
    [FieldOffset(Offset = "0x1C8")]
    private UIVertex[] mTmpVerts;

    [Token(Token = "0x40085E1")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _chartTiling;

    [Token(Token = "0x17001506")]
    public float Tiling
    {
        [Token(Token = "0x6008F86")]
        [Address(RVA = "0xFCDAF0", Offset = "0xFCC4F0", VA = "0x180FCDAF0")]
        get
        {
            // Reimplemented token=0x06008F86 nativeRVA=0xFCDAF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.innerTile;
        }
        [Token(Token = "0x6008F87")]
        [Address(RVA = "0x2491430", Offset = "0x248FE30", VA = "0x182491430")]
        set
        {
            // Reimplemented token=0x06008F87 nativeRVA=0x2491430.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.innerTile = value;
        }
    }

    [Token(Token = "0x17001507")]
    public override Material material
    {
        [Token(Token = "0x6008F9B")]
        [Address(RVA = "0x2493210", Offset = "0x2491C10", VA = "0x182493210", Slot = "32")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F9B token=0x6008F9B RVA=0x2493210"); }
        [Token(Token = "0x6008F9C")]
        [Address(RVA = "0x2493220", Offset = "0x2491C20", VA = "0x182493220", Slot = "33")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F9C token=0x6008F9C RVA=0x2493220"); }
    }

    [Token(Token = "0x14000170")]
    public event Action<int, Vector2> Hover
    {
        [Token(Token = "0x6008F88")]
        [Address(RVA = "0x2491440", Offset = "0x248FE40", VA = "0x182491440")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F88 token=0x6008F88 RVA=0x2491440"); }
        [Token(Token = "0x6008F89")]
        [Address(RVA = "0x2491560", Offset = "0x248FF60", VA = "0x182491560")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F89 token=0x6008F89 RVA=0x2491560"); }
    }

    [Token(Token = "0x14000171")]
    public event Action<int, Vector2> Click
    {
        [Token(Token = "0x6008F8A")]
        [Address(RVA = "0x2491680", Offset = "0x2490080", VA = "0x182491680")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F8A token=0x6008F8A RVA=0x2491680"); }
        [Token(Token = "0x6008F8B")]
        [Address(RVA = "0x24917A0", Offset = "0x24901A0", VA = "0x1824917A0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F8B token=0x6008F8B RVA=0x24917A0"); }
    }

    [Token(Token = "0x14000172")]
    public event Action Leave
    {
        [Token(Token = "0x6008F8C")]
        [Address(RVA = "0x24918C0", Offset = "0x24902C0", VA = "0x1824918C0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F8C token=0x6008F8C RVA=0x24918C0"); }
        [Token(Token = "0x6008F8D")]
        [Address(RVA = "0x24919C0", Offset = "0x24903C0", VA = "0x1824919C0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F8D token=0x6008F8D RVA=0x24919C0"); }
    }

    [Token(Token = "0x6008F8E")]
    [Address(RVA = "0x2491AC0", Offset = "0x24904C0", VA = "0x182491AC0")]
    public void SetViewRect(Rect r, Rect uvRect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F8E token=0x6008F8E RVA=0x2491AC0");
    }

    [Token(Token = "0x6008F8F")]
    [Address(RVA = "0x2491B70", Offset = "0x2490570", VA = "0x182491B70")]
    public ChartItemEffect LockHoverObject(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F8F token=0x6008F8F RVA=0x2491B70");
    }

    [Token(Token = "0x6008F90")]
    [Address(RVA = "0x2492110", Offset = "0x2490B10", VA = "0x182492110")]
    private void Effect_Deactivate(ChartItemEffect obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F90 token=0x6008F90 RVA=0x2492110");
    }

    [Token(Token = "0x6008F91")]
    [Address(RVA = "0x723150", Offset = "0x721B50", VA = "0x180723150")]
    public void SetHoverPrefab(ChartItemEffect prefab)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F91 token=0x6008F91 RVA=0x723150");
    }

    [Token(Token = "0x6008F92")]
    [Address(RVA = "0x24921A0", Offset = "0x2490BA0", VA = "0x1824921A0")]
    public void MakePointRender(float pointSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F92 token=0x6008F92 RVA=0x24921A0");
    }

    [Token(Token = "0x6008F93")]
    [Address(RVA = "0x24921B0", Offset = "0x2490BB0", VA = "0x1824921B0")]
    public void MakeFillRender(Rect fillRect, bool stretchY)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F93 token=0x6008F93 RVA=0x24921B0");
    }

    [Token(Token = "0x6008F94")]
    [Address(RVA = "0x24921D0", Offset = "0x2490BD0", VA = "0x1824921D0")]
    public CanvasLines()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F94 token=0x6008F94 RVA=0x24921D0");
    }

    [Token(Token = "0x6008F95")]
    [Address(RVA = "0x24923C0", Offset = "0x2490DC0", VA = "0x1824923C0")]
    internal void ModifyLines(List<Vector4> lines)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F95 token=0x6008F95 RVA=0x24923C0");
    }

    [Token(Token = "0x6008F96")]
    [Address(RVA = "0x2492820", Offset = "0x2491220", VA = "0x182492820")]
    internal void SetLines(List<LineSegement> lines)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F96 token=0x6008F96 RVA=0x2492820");
    }

    [Token(Token = "0x6008F97")]
    [Address(RVA = "0x2493040", Offset = "0x2491A40", VA = "0x182493040", Slot = "40")]
    protected override void UpdateMaterial()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F97 token=0x6008F97 RVA=0x2493040");
    }

    [Token(Token = "0x6008F98")]
    [Address(RVA = "0x24930B0", Offset = "0x2491AB0", VA = "0x1824930B0")]
    private void GetSide(Vector3 point, Vector3 dir, Vector3 normal, float dist, float size, float z, out Vector3 p1, out Vector3 p2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F98 token=0x6008F98 RVA=0x24930B0");
    }

    [Token(Token = "0x6008F99")]
    [Address(RVA = "0x24931A0", Offset = "0x2491BA0", VA = "0x1824931A0", Slot = "8")]
    protected override void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F99 token=0x6008F99 RVA=0x24931A0");
    }

    [Token(Token = "0x6008F9A")]
    [Address(RVA = "0x2493200", Offset = "0x2491C00", VA = "0x182493200", Slot = "7")]
    protected override void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F9A token=0x6008F9A RVA=0x2493200");
    }

    [Token(Token = "0x6008F9D")]
    [Address(RVA = "0x2493700", Offset = "0x2492100", VA = "0x182493700")]
    protected void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F9D token=0x6008F9D RVA=0x2493700");
    }

    [Token(Token = "0x6008F9E")]
    [Address(RVA = "0x2493A00", Offset = "0x2492400", VA = "0x182493A00")]
    [IteratorStateMachine(typeof(_003CgetDotVeritces_003Ed__61))]
    private IEnumerable<UIVertex> getDotVeritces()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F9E token=0x6008F9E RVA=0x2493A00");
    }

    [Token(Token = "0x6008F9F")]
    [Address(RVA = "0x2493AB0", Offset = "0x24924B0", VA = "0x182493AB0")]
    private Vector2 TransformUv(Vector2 uv)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008F9F token=0x6008F9F RVA=0x2493AB0");
    }

    [Token(Token = "0x6008FA0")]
    [Address(RVA = "0x2493B80", Offset = "0x2492580", VA = "0x182493B80")]
    [IteratorStateMachine(typeof(_003CgetFillVeritces_003Ed__63))]
    private IEnumerable<UIVertex> getFillVeritces()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FA0 token=0x6008FA0 RVA=0x2493B80");
    }

    [Token(Token = "0x6008FA1")]
    [Address(RVA = "0x2493C30", Offset = "0x2492630", VA = "0x182493C30")]
    [IteratorStateMachine(typeof(_003CgetLineVertices_003Ed__64))]
    private IEnumerable<UIVertex> getLineVertices()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FA1 token=0x6008FA1 RVA=0x2493C30");
    }

    [Token(Token = "0x6008FA2")]
    [Address(RVA = "0x2493CE0", Offset = "0x24926E0", VA = "0x182493CE0")]
    private IEnumerable<UIVertex> getVerices()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FA2 token=0x6008FA2 RVA=0x2493CE0");
    }

    [Token(Token = "0x6008FA3")]
    [Address(RVA = "0x2493F20", Offset = "0x2492920", VA = "0x182493F20", Slot = "44")]
    protected override void OnPopulateMesh(VertexHelper vh)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FA3 token=0x6008FA3 RVA=0x2493F20");
    }

    [Token(Token = "0x6008FA4")]
    [Address(RVA = "0x2494390", Offset = "0x2492D90", VA = "0x182494390", Slot = "43")]
    protected override void OnPopulateMesh(Mesh m)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FA4 token=0x6008FA4 RVA=0x2494390");
    }

    [Token(Token = "0x6008FA5")]
    [Address(RVA = "0x24949C0", Offset = "0x24933C0", VA = "0x1824949C0")]
    private void PickLine(Vector3 mouse, out int segment, out int line)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FA5 token=0x6008FA5 RVA=0x24949C0");
    }

    [Token(Token = "0x6008FA6")]
    [Address(RVA = "0x2494DE0", Offset = "0x24937E0", VA = "0x182494DE0")]
    private void Pick(Vector3 mouse, out int i, out int j)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FA6 token=0x6008FA6 RVA=0x2494DE0");
    }

    [Token(Token = "0x6008FA7")]
    [Address(RVA = "0x2494E40", Offset = "0x2493840", VA = "0x182494E40")]
    private void PickDot(Vector3 mouse, out int segment, out int point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FA7 token=0x6008FA7 RVA=0x2494E40");
    }

    [Token(Token = "0x6008FA8")]
    [Address(RVA = "0x2495230", Offset = "0x2493C30", VA = "0x182495230")]
    private void SetUpAllHoverObjects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FA8 token=0x6008FA8 RVA=0x2495230");
    }

    [Token(Token = "0x6008FA9")]
    [Address(RVA = "0x2495390", Offset = "0x2493D90", VA = "0x182495390")]
    private void SetUpHoverObject([CanBeNull] ChartItemEffect hover)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FA9 token=0x6008FA9 RVA=0x2495390");
    }

    [Token(Token = "0x6008FAA")]
    [Address(RVA = "0x2495AF0", Offset = "0x24944F0", VA = "0x182495AF0")]
    private void TrimItem(float x1, float y1, float x2, float y2, bool xAxis, bool oposite, ref Vector2 from, ref Vector2 to)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FAA token=0x6008FAA RVA=0x2495AF0");
    }

    [Token(Token = "0x6008FAB")]
    [Address(RVA = "0x2495C30", Offset = "0x2494630", VA = "0x182495C30")]
    private void TrimLine(Rect r, ref Vector2 from, ref Vector2 to)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FAB token=0x6008FAB RVA=0x2495C30");
    }

    [Token(Token = "0x6008FAC")]
    [Address(RVA = "0x2495DA0", Offset = "0x24947A0", VA = "0x182495DA0")]
    private void TriggerOut(ChartItemEffect hover)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FAC token=0x6008FAC RVA=0x2495DA0");
    }

    [Token(Token = "0x6008FAD")]
    [Address(RVA = "0x2495EC0", Offset = "0x24948C0", VA = "0x182495EC0")]
    private void TriggerIn(ChartItemEffect hover)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FAD token=0x6008FAD RVA=0x2495EC0");
    }

    [Token(Token = "0x6008FAE")]
    [Address(RVA = "0x2495FE0", Offset = "0x24949E0", VA = "0x182495FE0")]
    private void DoMouse(Vector3 mouse, bool leave)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FAE token=0x6008FAE RVA=0x2495FE0");
    }

    [Token(Token = "0x6008FAF")]
    [Address(RVA = "0x2496600", Offset = "0x2495000", VA = "0x182496600")]
    public void HandleMouseMove()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FAF token=0x6008FAF RVA=0x2496600");
    }

    [Token(Token = "0x6008FB0")]
    [Address(RVA = "0x2496610", Offset = "0x2495010", VA = "0x182496610")]
    public void HandleMouseMove(bool force)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FB0 token=0x6008FB0 RVA=0x2496610");
    }

    [Token(Token = "0x6008FB1")]
    [Address(RVA = "0x2496AC0", Offset = "0x24954C0", VA = "0x182496AC0")]
    private void HandleMouseDown()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FB1 token=0x6008FB1 RVA=0x2496AC0");
    }

    [Token(Token = "0x6008FB2")]
    [Address(RVA = "0x2496E10", Offset = "0x2495810", VA = "0x182496E10")]
    static CanvasLines()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FB2 token=0x6008FB2 RVA=0x2496E10");
    }
}
