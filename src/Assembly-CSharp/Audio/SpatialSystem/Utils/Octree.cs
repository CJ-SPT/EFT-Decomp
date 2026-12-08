// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.SpatialSystem.Utils;

[Token(Token = "0x20011A8")]
public class Octree<T>
{
    [Token(Token = "0x20011A9")]
    private class Node
    {
        [Token(Token = "0x4006C39")]
        [FieldOffset(Offset = "0x0")]
        private readonly int _maxItems;

        [Token(Token = "0x4006C3A")]
        [FieldOffset(Offset = "0x0")]
        private readonly int _maxDepth;

        [Token(Token = "0x4006C3B")]
        [FieldOffset(Offset = "0x0")]
        private readonly int _depth;

        [Token(Token = "0x4006C3C")]
        [FieldOffset(Offset = "0x0")]
        [CompilerGenerated]
        private Node[] Children__BackingField;

        [Token(Token = "0x4006C3D")]
        [FieldOffset(Offset = "0x0")]
        [CompilerGenerated]
        private readonly Bounds Bounds__BackingField;

        [Token(Token = "0x4006C3E")]
        [FieldOffset(Offset = "0x0")]
        [CompilerGenerated]
        private readonly List<(T Item, Bounds ItemBounds)> Items__BackingField;

        [Token(Token = "0x170011DD")]
        public Node[] Children
        {
            [Token(Token = "0x6007516")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007516 token=0x6007516 RVA=unavailable"); }
            [Token(Token = "0x6007517")]
            [CompilerGenerated]
            private set
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007517 token=0x6007517 RVA=unavailable");
            }
        }

        [Token(Token = "0x170011DE")]
        public Bounds Bounds
        {
            [Token(Token = "0x6007518")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007518 token=0x6007518 RVA=unavailable"); }
        }

        [Token(Token = "0x170011DF")]
        public List<(T Item, Bounds ItemBounds)> Items
        {
            [Token(Token = "0x6007519")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007519 token=0x6007519 RVA=unavailable"); }
        }

        [Token(Token = "0x6007515")]
        public Node(Bounds bounds, int maxItems, int maxDepth, int depth = 0)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007515 token=0x6007515 RVA=unavailable");
        }

        [Token(Token = "0x600751A")]
        public void Insert(T item, Bounds itemBounds)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600751A token=0x600751A RVA=unavailable");
        }

        [Token(Token = "0x600751B")]
        public void Query(Vector3 point, List<T> result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600751B token=0x600751B RVA=unavailable");
        }

        [Token(Token = "0x600751C")]
        public void Query(Bounds bounds, List<T> result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600751C token=0x600751C RVA=unavailable");
        }

        [Token(Token = "0x600751D")]
        private void Subdivide()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600751D token=0x600751D RVA=unavailable");
        }
    }

    [Token(Token = "0x4006C38")]
    [FieldOffset(Offset = "0x0")]
    private readonly Node _root;

    [Token(Token = "0x600750F")]
    public Octree(Bounds worldBounds, int maxItemsPerNode = 8, int maxDepth = 6)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600750F token=0x600750F RVA=unavailable");
    }

    [Token(Token = "0x6007510")]
    public void Insert(T item, Bounds itemBounds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007510 token=0x6007510 RVA=unavailable");
    }

    [Token(Token = "0x6007511")]
    public void Query(Vector3 point, List<T> result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007511 token=0x6007511 RVA=unavailable");
    }

    [Token(Token = "0x6007512")]
    public List<T> Query(Vector3 point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007512 token=0x6007512 RVA=unavailable");
    }

    [Token(Token = "0x6007513")]
    public void Query(Bounds bounds, List<T> result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007513 token=0x6007513 RVA=unavailable");
    }

    [Token(Token = "0x6007514")]
    public List<T> Query(Bounds bounds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007514 token=0x6007514 RVA=unavailable");
    }
}
