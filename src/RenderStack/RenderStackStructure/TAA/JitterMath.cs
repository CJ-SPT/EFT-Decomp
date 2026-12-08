// REIMPLEMENTED GAME SOURCE. Native-backed temporal antialiasing and jitter behavior.
// Evidence: evidence/renderstack-taa-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.TAA;

[Token(Token = "0x2000393")]
public class JitterMath
{
    [Token(Token = "0x4001831")]
    private const int BaseSampleCount = 8;

    [Token(Token = "0x4001832")]
    [FieldOffset(Offset = "0x10")]
    public int SampleCount;

    [Token(Token = "0x4001833")]
    [FieldOffset(Offset = "0x14")]
    private readonly float _jitterSpread;

    [Token(Token = "0x4001834")]
    [FieldOffset(Offset = "0x18")]
    private int _sampleIndex;

    [Token(Token = "0x4001835")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private Vector2 Jitter__BackingField;

    [Token(Token = "0x4001836")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private Vector2 JitterPixelSpace__BackingField;

    [Token(Token = "0x170008E8")]
    public Vector2 Jitter
    {
        [Token(Token = "0x6001821")]
        [Address(RVA = "0xE7E610", Offset = "0xE7D010", VA = "0x180E7E610")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001821; native variants in evidence/renderstack-taa-native.json.
            // Evidence: evidence/renderstack-taa-recovery.json.
            return Jitter__BackingField;
        }
        [Token(Token = "0x6001822")]
        [Address(RVA = "0xE7E630", Offset = "0xE7D030", VA = "0x180E7E630")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06001822; native variants in evidence/renderstack-taa-native.json.
            // Evidence: evidence/renderstack-taa-recovery.json.
            Jitter__BackingField = value;
        }
    }

    [Token(Token = "0x170008E9")]
    public Vector2 JitterPixelSpace
    {
        [Token(Token = "0x6001823")]
        [Address(RVA = "0xE16D10", Offset = "0xE15710", VA = "0x180E16D10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001823; native variants in evidence/renderstack-taa-native.json.
            // Evidence: evidence/renderstack-taa-recovery.json.
            return JitterPixelSpace__BackingField;
        }
        [Token(Token = "0x6001824")]
        [Address(RVA = "0xE16D30", Offset = "0xE15730", VA = "0x180E16D30")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06001824; native variants in evidence/renderstack-taa-native.json.
            // Evidence: evidence/renderstack-taa-recovery.json.
            JitterPixelSpace__BackingField = value;
        }
    }

    [Token(Token = "0x6001825")]
    [Address(RVA = "0x4A71C50", Offset = "0x4A70650", VA = "0x184A71C50")]
    public JitterMath(float jitterSpread)
    {
        // Reimplemented token=0x06001825; native variants in evidence/renderstack-taa-native.json.
        // Evidence: evidence/renderstack-taa-recovery.json.
        _jitterSpread = jitterSpread;
        SampleCount = 18;
    }

    [Token(Token = "0x6001826")]
    [Address(RVA = "0x4A71C60", Offset = "0x4A70660", VA = "0x184A71C60")]
    public void SetSampleCount(Vector2Int renderSize, Vector2Int outputSize)
    {
        // Reimplemented token=0x06001826; native variants in evidence/renderstack-taa-native.json.
        // Evidence: evidence/renderstack-taa-recovery.json.
        float ratio = (float)outputSize.x / Mathf.Max(1, renderSize.x);
        SampleCount = Mathf.Max(8, Mathf.RoundToInt((ratio * 8f) * ratio));
    }

    [Token(Token = "0x6001827")]
    [Address(RVA = "0x4A71CB0", Offset = "0x4A706B0", VA = "0x184A71CB0")]
    public void CalculateJitter()
    {
        // Reimplemented token=0x06001827; native variants in evidence/renderstack-taa-native.json.
        // Evidence: evidence/renderstack-taa-recovery.json.
        Jitter = GenerateRandomOffset() * _jitterSpread;
    }

    [Token(Token = "0x6001828")]
    [Address(RVA = "0x4A71DA0", Offset = "0x4A707A0", VA = "0x184A71DA0")]
    public Matrix4x4 CalculateJitteredProjectionMatrix(Camera camera, out Vector2 jitter)
    {
        // Reimplemented token=0x06001828; native variants in evidence/renderstack-taa-native.json.
        // Evidence: evidence/renderstack-taa-recovery.json.
        CalculateJitter();
        Matrix4x4 projection = camera.orthographic
            ? GetJitteredOrthographicProjectionMatrix(camera)
            : GetJitteredPerspectiveProjectionMatrix(camera);
        jitter = Jitter;
        JitterPixelSpace = jitter;
        float x = Jitter.x;
        int width = camera.pixelWidth;
        float y = Jitter.y;
        int height = camera.pixelHeight;
        Jitter = new Vector2(x / width, y / height);
        return projection;
    }

    [Token(Token = "0x6001829")]
    [Address(RVA = "0x4A720F0", Offset = "0x4A70AF0", VA = "0x184A720F0")]
    private Vector2 GenerateRandomOffset()
    {
        // Reimplemented token=0x06001829; native variants in evidence/renderstack-taa-native.json.
        // Evidence: evidence/renderstack-taa-recovery.json.
        int index = (_sampleIndex & 1023) + 1;
        float x = 0f;
        float fraction = 0.5f;
        do
        {
            float digit = (index % 2) * fraction;
            index /= 2;
            fraction *= 0.5f;
            x += digit;
        } while (index > 0);
        index = (_sampleIndex & 1023) + 1;
        float y = 0f;
        fraction = 1f / 3f;
        do
        {
            float digit = (index % 3) * fraction;
            index /= 3;
            fraction /= 3f;
            y += digit;
        } while (index > 0);
        _sampleIndex = unchecked(_sampleIndex + 1);
        if (_sampleIndex >= SampleCount)
        {
            _sampleIndex = 0;
        }
        return new Vector2(x - 0.5f, y - 0.5f);
    }

    [Token(Token = "0x600182A")]
    [Address(RVA = "0x4A721D0", Offset = "0x4A70BD0", VA = "0x184A721D0")]
    private Matrix4x4 GetJitteredOrthographicProjectionMatrix(Camera camera)
    {
        // Reimplemented token=0x0600182A; native variants in evidence/renderstack-taa-native.json.
        // Evidence: evidence/renderstack-taa-recovery.json.
        float jitterX = Jitter.x;
        float jitterY = Jitter.y;
        float vertical = camera.orthographicSize;
        float horizontal = camera.aspect * vertical;
        float offsetX = (horizontal / (camera.pixelWidth * 0.5f)) * jitterX;
        float offsetY = (vertical / (camera.pixelHeight * 0.5f)) * jitterY;
        float right = offsetX + horizontal;
        float top = offsetY + vertical;
        float bottom = offsetY - vertical;
        float near = camera.nearClipPlane;
        float far = camera.farClipPlane;
        float left = offsetX - horizontal;
        return Matrix4x4.Ortho(left, right, bottom, top, near, far);
    }

    [Token(Token = "0x600182B")]
    [Address(RVA = "0x4A72640", Offset = "0x4A71040", VA = "0x184A72640")]
    private Matrix4x4 GetJitteredPerspectiveProjectionMatrix(Camera camera)
    {
        // Reimplemented token=0x0600182B; native variants in evidence/renderstack-taa-native.json.
        // Evidence: evidence/renderstack-taa-recovery.json.
        float x = Jitter.x;
        float y = Jitter.y;
        float offsetX = x / (camera.pixelWidth * 0.5f);
        float offsetY = y / (camera.pixelHeight * 0.5f);
        Matrix4x4 projection = camera.nonJitteredProjectionMatrix;
        projection.m02 = offsetX + projection.m02;
        projection.m12 = offsetY + projection.m12;
        return projection;
    }
}
