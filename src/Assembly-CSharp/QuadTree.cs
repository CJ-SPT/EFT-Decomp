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

[Token(Token = "0x2000D45")]
public class QuadTree<TNodeData, TNodeType>
    where TNodeData : class
    where TNodeType : Quadrant<TNodeData>
{
    [Token(Token = "0x2000D46")]
    [CompilerGenerated]
    private sealed class _003CGetNodesInside_003Ed__12
        : IEnumerable<TNodeData>,
            IEnumerable,
            IEnumerator<TNodeData>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x4004ED5")]
        [FieldOffset(Offset = "0x0")]
        private int _003C_003E1__state;

        [Token(Token = "0x4004ED6")]
        [FieldOffset(Offset = "0x0")]
        private TNodeData _003C_003E2__current;

        [Token(Token = "0x4004ED7")]
        [FieldOffset(Offset = "0x0")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x4004ED8")]
        [FieldOffset(Offset = "0x0")]
        public QuadTree<TNodeData, TNodeType> _003C_003E4__this;

        [Token(Token = "0x4004ED9")]
        [FieldOffset(Offset = "0x0")]
        private Rect bounds;

        [Token(Token = "0x4004EDA")]
        [FieldOffset(Offset = "0x0")]
        public Rect _003C_003E3__bounds;

        [Token(Token = "0x4004EDB")]
        [FieldOffset(Offset = "0x0")]
        private IEnumerator<QuadNode<TNodeData>> _003C_003E7__wrap1;

        [Token(Token = "0x17000DA9")]
        private TNodeData System_002ECollections_002EGeneric_002EIEnumerator_003CTNodeData_003E_002ECurrent
        {
            [Token(Token = "0x6005ABD")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005ABD token=0x6005ABD RVA=unavailable"); }
        }

        [Token(Token = "0x17000DAA")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6005ABF")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005ABF token=0x6005ABF RVA=unavailable"); }
        }

        [Token(Token = "0x6005AB9")]
        [DebuggerHidden]
        public _003CGetNodesInside_003Ed__12(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AB9 token=0x6005AB9 RVA=unavailable");
        }

        [Token(Token = "0x6005ABA")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005ABA token=0x6005ABA RVA=unavailable");
        }

        [Token(Token = "0x6005ABB")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005ABB token=0x6005ABB RVA=unavailable");
        }

        [Token(Token = "0x6005ABC")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005ABC token=0x6005ABC RVA=unavailable");
        }

        [Token(Token = "0x6005ABE")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005ABE token=0x6005ABE RVA=unavailable");
        }

        [Token(Token = "0x6005AC0")]
        [DebuggerHidden]
        private IEnumerator<TNodeData> System_002ECollections_002EGeneric_002EIEnumerable_003CTNodeData_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AC0 token=0x6005AC0 RVA=unavailable");
        }

        [Token(Token = "0x6005AC1")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AC1 token=0x6005AC1 RVA=unavailable");
        }
    }

    [Token(Token = "0x4004ED1")]
    [FieldOffset(Offset = "0x0")]
    private Rect bounds;

    [Token(Token = "0x4004ED2")]
    [FieldOffset(Offset = "0x0")]
    private float sizeLimit;

    [Token(Token = "0x4004ED3")]
    [FieldOffset(Offset = "0x0")]
    protected Quadrant<TNodeData> root;

    [Token(Token = "0x4004ED4")]
    [FieldOffset(Offset = "0x0")]
    protected IDictionary<TNodeData, Quadrant<TNodeData>> table;

    [Token(Token = "0x17000DA7")]
    public Rect Bounds
    {
        [Token(Token = "0x6005AAD")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AAD token=0x6005AAD RVA=unavailable"); }
        [Token(Token = "0x6005AAE")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AAE token=0x6005AAE RVA=unavailable"); }
    }

    [Token(Token = "0x17000DA8")]
    public float SizeLimit
    {
        [Token(Token = "0x6005AAF")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AAF token=0x6005AAF RVA=unavailable"); }
        [Token(Token = "0x6005AB0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AB0 token=0x6005AB0 RVA=unavailable"); }
    }

    [Token(Token = "0x6005AB1")]
    protected virtual Quadrant<TNodeData> CreateQuadrant(Quadrant<TNodeData> parent, Rect bounds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AB1 token=0x6005AB1 RVA=unavailable");
    }

    [Token(Token = "0x6005AB2")]
    public void Insert(TNodeData nodeData, Rect bounds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AB2 token=0x6005AB2 RVA=unavailable");
    }

    [Token(Token = "0x6005AB3")]
    [IteratorStateMachine(typeof(QuadTree<,>._003CGetNodesInside_003Ed__12))]
    public IEnumerable<TNodeData> GetNodesInside(Rect bounds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AB3 token=0x6005AB3 RVA=unavailable");
    }

    [Token(Token = "0x6005AB4")]
    public bool HasNodesInside(Rect bounds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AB4 token=0x6005AB4 RVA=unavailable");
    }

    [Token(Token = "0x6005AB5")]
    private IEnumerable<QuadNode<TNodeData>> GetNodes(Rect bounds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AB5 token=0x6005AB5 RVA=unavailable");
    }

    [Token(Token = "0x6005AB6")]
    public bool Remove(TNodeData node)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AB6 token=0x6005AB6 RVA=unavailable");
    }

    [Token(Token = "0x6005AB7")]
    private void ReIndex()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AB7 token=0x6005AB7 RVA=unavailable");
    }

    [Token(Token = "0x6005AB8")]
    public QuadTree()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AB8 token=0x6005AB8 RVA=unavailable");
    }
}
