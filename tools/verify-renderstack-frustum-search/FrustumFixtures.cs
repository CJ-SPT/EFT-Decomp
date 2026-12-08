// Explicit original-layout math and plane boundaries; arithmetic only, no engine execution.
using System;

namespace Unity.Mathematics
{
    public struct float4
    {
        public float x,
            y,
            z,
            w;

        public float4(float x, float y, float z, float w)
        {
            this.x = x;
            this.y = y;
            this.z = z;
            this.w = w;
        }

        public static float4 operator +(float4 a, float4 b) => new(a.x + b.x, a.y + b.y, a.z + b.z, a.w + b.w);

        public static float4 operator +(float4 a, float b) => new(a.x + b, a.y + b, a.z + b, a.w + b);

        public static float4 operator -(float4 a, float b) => new(a.x - b, a.y - b, a.z - b, a.w - b);

        public static float4 operator *(float4 a, float4 b) => new(a.x * b.x, a.y * b.y, a.z * b.z, a.w * b.w);

        public static float4 operator *(float4 a, float b) => new(a.x * b, a.y * b, a.z * b, a.w * b);

        public static float4 operator *(float a, float4 b) => new(a * b.x, a * b.y, a * b.z, a * b.w);
    }
}

namespace UnityEngine
{
    public struct Vector3
    {
        public float x,
            y,
            z;

        public Vector3(float x, float y, float z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }
    }

    public struct Plane
    {
        private Vector3 m_Normal;
        private float m_Distance;
        public Vector3 normal
        {
            get => m_Normal;
            set => m_Normal = value;
        }
        public float distance
        {
            get => m_Distance;
            set => m_Distance = value;
        }

        public Plane(Vector3 normal, float distance)
        {
            m_Normal = normal;
            m_Distance = distance;
        }
    }
}
