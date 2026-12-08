// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace WindowsManagerUtilities;

[Token(Token = "0x2000F22")]
[CreateAssetMenu(menuName = "Windows Manager/Instances Buffers")]
internal class InstancesBuffers : ScriptableObject
{
    [Token(Token = "0x4005E2A")]
    [FieldOffset(Offset = "0x18")]
    public List<Matrix4x4> _allTransforms;

    [Token(Token = "0x4005E2B")]
    [FieldOffset(Offset = "0x20")]
    public List<Vector3> _allBounds;

    [Token(Token = "0x4005E2C")]
    [FieldOffset(Offset = "0x28")]
    public List<int> _meshIndex;

    [Token(Token = "0x4005E2D")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private List<TexturesOffsets> _texturesOffsets;

    [Token(Token = "0x4005E2E")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private int _texturesOffsetsCount;

    [Token(Token = "0x17000FC8")]
    public List<TexturesOffsets> TexturesOffsetsList
    {
        [Token(Token = "0x600668C")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x0600668C nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._texturesOffsets;
        }
    }

    [Token(Token = "0x17000FC9")]
    public int TexturesOffsetsCount
    {
        [Token(Token = "0x600668D")]
        [Address(RVA = "0x871A70", Offset = "0x870470", VA = "0x180871A70")]
        get
        {
            // Reimplemented token=0x0600668D nativeRVA=0x871A70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._texturesOffsetsCount;
        }
    }

    [Token(Token = "0x600668E")]
    [Address(RVA = "0x20C6650", Offset = "0x20C5050", VA = "0x1820C6650")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600668E token=0x600668E RVA=0x20C6650");
    }

    [Token(Token = "0x600668F")]
    [Address(RVA = "0x20C6700", Offset = "0x20C5100", VA = "0x1820C6700")]
    public void AddTextureOffsets(TexturesOffsets offsets)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600668F token=0x600668F RVA=0x20C6700");
    }

    [Token(Token = "0x6006690")]
    [Address(RVA = "0x20C67F0", Offset = "0x20C51F0", VA = "0x1820C67F0")]
    public InstancesBuffers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006690 token=0x6006690 RVA=0x20C67F0");
    }
}
