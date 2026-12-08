// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x200220A")]
public sealed class BoundingFrustum
{
    [Token(Token = "0x200220B")]
    public enum IntersectionType
    {
        [Token(Token = "0x400C3B2")]
        Disjoint,

        [Token(Token = "0x400C3B3")]
        Intersects,

        [Token(Token = "0x400C3B4")]
        Contains,
    }

    [Token(Token = "0x200220C")]
    public struct CullingBox
    {
        [Token(Token = "0x400C3B5")]
        [FieldOffset(Offset = "0x0")]
        public Vector3 BoxCenter;

        [Token(Token = "0x400C3B6")]
        [FieldOffset(Offset = "0xC")]
        public Vector3 BoxExtents;

        [Token(Token = "0x400C3B7")]
        [FieldOffset(Offset = "0x18")]
        public bool IsInFrustum;
    }

    [Token(Token = "0x200220D")]
    public struct CullingSphere
    {
        [Token(Token = "0x400C3B8")]
        [FieldOffset(Offset = "0x0")]
        public Vector3 SphereCenter;

        [Token(Token = "0x400C3B9")]
        [FieldOffset(Offset = "0xC")]
        public float SphereRadius;

        [Token(Token = "0x400C3BA")]
        [FieldOffset(Offset = "0x10")]
        public bool IsInFrustum;
    }

    [Token(Token = "0x400C3A9")]
    public const int PlaneCount = 6;

    [Token(Token = "0x400C3AA")]
    public const int CornerCount = 8;

    [Token(Token = "0x400C3AB")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Vector3 Position__BackingField;

    [Token(Token = "0x400C3AC")]
    [FieldOffset(Offset = "0x20")]
    private Vector3[] _corners;

    [Token(Token = "0x400C3AD")]
    [FieldOffset(Offset = "0x28")]
    private Plane[] _planes;

    [Token(Token = "0x400C3AE")]
    [FieldOffset(Offset = "0x30")]
    private Vector3[] _absNormals;

    [Token(Token = "0x400C3AF")]
    [FieldOffset(Offset = "0x38")]
    private Vector3[] _planeNormal;

    [Token(Token = "0x400C3B0")]
    [FieldOffset(Offset = "0x40")]
    private float[] _planeDistance;

    [Token(Token = "0x17001F34")]
    public Vector3 Position
    {
        [Token(Token = "0x600DB13")]
        [Address(RVA = "0xBDCA10", Offset = "0xBDB410", VA = "0x180BDCA10")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB13 token=0x600DB13 RVA=0xBDCA10"); }
        [Token(Token = "0x600DB14")]
        [Address(RVA = "0x8220F0", Offset = "0x820AF0", VA = "0x1808220F0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB14 token=0x600DB14 RVA=0x8220F0"); }
    }

    [Token(Token = "0x600DB15")]
    [Address(RVA = "0xBDCA30", Offset = "0xBDB430", VA = "0x180BDCA30")]
    public void CopyTo(BoundingFrustum other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB15 token=0x600DB15 RVA=0xBDCA30");
    }

    [Token(Token = "0x600DB16")]
    [Address(RVA = "0xBDD080", Offset = "0xBDBA80", VA = "0x180BDD080")]
    public void GetCorners(Vector3[] outCorners)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB16 token=0x600DB16 RVA=0xBDD080");
    }

    [Token(Token = "0x600DB17")]
    [Address(RVA = "0xBDD1C0", Offset = "0xBDBBC0", VA = "0x180BDD1C0")]
    public void GetPlanes(Plane[] outPlanes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB17 token=0x600DB17 RVA=0xBDD1C0");
    }

    [Token(Token = "0x600DB18")]
    [Address(RVA = "0xBDD300", Offset = "0xBDBD00", VA = "0x180BDD300")]
    public void Update(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB18 token=0x600DB18 RVA=0xBDD300");
    }

    [Token(Token = "0x600DB19")]
    [Address(RVA = "0xBDD3C0", Offset = "0xBDBDC0", VA = "0x180BDD3C0")]
    public void Update(Camera camera, float farClipPlane)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB19 token=0x600DB19 RVA=0xBDD3C0");
    }

    [Token(Token = "0x600DB1A")]
    [Address(RVA = "0xBDE110", Offset = "0xBDCB10", VA = "0x180BDE110")]
    public void UpdateEx(
        Vector3 position,
        Quaternion orientation,
        bool orthographic,
        float farClipPlane,
        float nearClipPlane,
        float fieldOfView,
        float aspect,
        float orthographicSize
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB1A token=0x600DB1A RVA=0xBDE110");
    }

    [Token(Token = "0x600DB1B")]
    [Address(RVA = "0xBDEC10", Offset = "0xBDD610", VA = "0x180BDEC10")]
    public void Update(Vector3 position, Quaternion orientation, float fov, float nearClipPlane, float farClipPlane, float aspect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB1B token=0x600DB1B RVA=0xBDEC10");
    }

    [Token(Token = "0x600DB1C")]
    [Address(RVA = "0xBDF6B0", Offset = "0xBDE0B0", VA = "0x180BDF6B0")]
    public bool Contains(ref Vector3 point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB1C token=0x600DB1C RVA=0xBDF6B0");
    }

    [Token(Token = "0x600DB1D")]
    [Address(RVA = "0xBDF750", Offset = "0xBDE150", VA = "0x180BDF750")]
    public IntersectionType GetSphereIntersection(ref Vector3 center, float radius, float frustumPadding = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB1D token=0x600DB1D RVA=0xBDF750");
    }

    [Token(Token = "0x600DB1E")]
    [Address(RVA = "0xBDF820", Offset = "0xBDE220", VA = "0x180BDF820")]
    public IntersectionType GetSphereIntersection(ref BoundingSphere sphere, float frustumPadding = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB1E token=0x600DB1E RVA=0xBDF820");
    }

    [Token(Token = "0x600DB1F")]
    [Address(RVA = "0xBDF940", Offset = "0xBDE340", VA = "0x180BDF940")]
    public void CullSpheres(CullingSphere[] spheres, int sphereCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB1F token=0x600DB1F RVA=0xBDF940");
    }

    [Token(Token = "0x600DB20")]
    [Address(RVA = "0xBDFDC0", Offset = "0xBDE7C0", VA = "0x180BDFDC0")]
    public bool IntersectsSphere(ref Vector3 center, float radius, float frustumPadding = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB20 token=0x600DB20 RVA=0xBDFDC0");
    }

    [Token(Token = "0x600DB21")]
    [Address(RVA = "0xBDFE80", Offset = "0xBDE880", VA = "0x180BDFE80")]
    public bool IntersectsSphere(ref BoundingSphere sphere, float frustumPadding = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB21 token=0x600DB21 RVA=0xBDFE80");
    }

    [Token(Token = "0x600DB22")]
    [Address(RVA = "0xBDFF80", Offset = "0xBDE980", VA = "0x180BDFF80")]
    public bool IntersectsBox(ref Bounds box, float frustumPadding = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB22 token=0x600DB22 RVA=0xBDFF80");
    }

    [Token(Token = "0x600DB23")]
    [Address(RVA = "0xBE01D0", Offset = "0xBDEBD0", VA = "0x180BE01D0")]
    public IntersectionType GetBoxIntersection(ref Bounds box, float frustumPadding = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB23 token=0x600DB23 RVA=0xBE01D0");
    }

    [Token(Token = "0x600DB24")]
    [Address(RVA = "0xBE03A0", Offset = "0xBDEDA0", VA = "0x180BE03A0")]
    public void CullBoxes(CullingBox[] boxes, int boxCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB24 token=0x600DB24 RVA=0xBE03A0");
    }

    [Token(Token = "0x600DB25")]
    [Address(RVA = "0xBE0960", Offset = "0xBDF360", VA = "0x180BE0960")]
    public bool IntersectsOrientedBox(ref Bounds box, ref Vector3 right, ref Vector3 up, ref Vector3 forward, float frustumPadding = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB25 token=0x600DB25 RVA=0xBE0960");
    }

    [Token(Token = "0x600DB26")]
    [Address(RVA = "0xBE0BB0", Offset = "0xBDF5B0", VA = "0x180BE0BB0")]
    public IntersectionType GetOrientedBoxIntersection(
        ref Bounds box,
        ref Vector3 right,
        ref Vector3 up,
        ref Vector3 forward,
        float frustumPadding = 0f
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB26 token=0x600DB26 RVA=0xBE0BB0");
    }

    [Token(Token = "0x600DB27")]
    [Address(RVA = "0xBE0E40", Offset = "0xBDF840", VA = "0x180BE0E40")]
    private void calculateFrustumCornersOrthographic(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB27 token=0x600DB27 RVA=0xBE0E40");
    }

    [Token(Token = "0x600DB28")]
    [Address(RVA = "0xBE1A70", Offset = "0xBE0470", VA = "0x180BE1A70")]
    private void calculateFrustumCornersOrthographicEx(
        Vector3 position,
        Quaternion orientation,
        float farClipPlane,
        float nearClipPlane,
        float orthographicSize,
        float aspect
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB28 token=0x600DB28 RVA=0xBE1A70");
    }

    [Token(Token = "0x600DB29")]
    [Address(RVA = "0xBE2380", Offset = "0xBE0D80", VA = "0x180BE2380")]
    public float GetNearHeight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB29 token=0x600DB29 RVA=0xBE2380");
    }

    [Token(Token = "0x600DB2A")]
    [Address(RVA = "0xBE24B0", Offset = "0xBE0EB0", VA = "0x180BE24B0")]
    private void calculateFrustumCornersPerspective(
        ref Vector3 position,
        ref Quaternion orientation,
        float fov,
        float nearClipPlane,
        float farClipPlane,
        float aspect
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB2A token=0x600DB2A RVA=0xBE24B0");
    }

    [Token(Token = "0x600DB2B")]
    [Address(RVA = "0xBE3B00", Offset = "0xBE2500", VA = "0x180BE3B00")]
    public BoundingFrustum()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB2B token=0x600DB2B RVA=0xBE3B00");
    }
}
