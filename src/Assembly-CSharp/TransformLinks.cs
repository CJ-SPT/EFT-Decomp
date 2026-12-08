// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

[Token(Token = "0x2000916")]
public class TransformLinks : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x2000917")]
    public struct CachedTransform
    {
        [Token(Token = "0x4003525")]
        [FieldOffset(Offset = "0x0")]
        public Vector3 Position;

        [Token(Token = "0x4003526")]
        [FieldOffset(Offset = "0xC")]
        public Quaternion Rotation;

        [Token(Token = "0x4003527")]
        [FieldOffset(Offset = "0x20")]
        public Transform Transform;

        [Token(Token = "0x6004157")]
        [Address(RVA = "0x1D4F740", Offset = "0x1D4E140", VA = "0x181D4F740")]
        public void Reset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004157 token=0x6004157 RVA=0x1D4F740");
        }
    }

    [Serializable]
    [Token(Token = "0x2000918")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4003528")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4003529")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Transform, bool> _003C_003E9__9_1;

        [Token(Token = "0x400352A")]
        [FieldOffset(Offset = "0x10")]
        public static Func<Transform, CachedTransform> _003C_003E9__9_2;

        [Token(Token = "0x6004158")]
        [Address(RVA = "0x1D4F8C0", Offset = "0x1D4E2C0", VA = "0x181D4F8C0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004158 token=0x6004158 RVA=0x1D4F8C0");
        }

        [Token(Token = "0x6004159")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004159 token=0x6004159 RVA=0x6C2000");
        }

        [Token(Token = "0x600415A")]
        [Address(RVA = "0x1D4F960", Offset = "0x1D4E360", VA = "0x181D4F960")]
        internal bool _003CCacheTransforms_003Eb__9_1(Transform x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600415A token=0x600415A RVA=0x1D4F960");
        }

        [Token(Token = "0x600415B")]
        [Address(RVA = "0x1D4FA30", Offset = "0x1D4E430", VA = "0x181D4FA30")]
        internal CachedTransform _003CCacheTransforms_003Eb__9_2(Transform t)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600415B token=0x600415B RVA=0x1D4FA30");
        }
    }

    [Token(Token = "0x2000919")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass9_0
    {
        [Token(Token = "0x400352B")]
        [FieldOffset(Offset = "0x10")]
        public Transform parent;

        [Token(Token = "0x600415C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass9_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600415C token=0x600415C RVA=0x6C2000");
        }

        [Token(Token = "0x600415D")]
        [Address(RVA = "0x1D4FBF0", Offset = "0x1D4E5F0", VA = "0x181D4FBF0")]
        internal Transform _003CCacheTransforms_003Eb__0(string x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600415D token=0x600415D RVA=0x1D4FBF0");
        }
    }

    [Token(Token = "0x4003522")]
    [FieldOffset(Offset = "0x20")]
    public Transform[] Transforms;

    [Token(Token = "0x4003523")]
    [FieldOffset(Offset = "0x28")]
    public Transform Self;

    [Token(Token = "0x4003524")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private CachedTransform[] _cachedTransforms;

    [Token(Token = "0x600414F")]
    [Address(RVA = "0x1D4EA90", Offset = "0x1D4D490", VA = "0x181D4EA90")]
    [CanBeNull]
    public Transform GetTransform(ECharacterWeaponBones bone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600414F token=0x600414F RVA=0x1D4EA90");
    }

    [Token(Token = "0x6004150")]
    [Address(RVA = "0x1D4EAC0", Offset = "0x1D4D4C0", VA = "0x181D4EAC0")]
    [CanBeNull]
    public Transform GetTransformOutOfRangeSafe(ECharacterWeaponBones bone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004150 token=0x6004150 RVA=0x1D4EAC0");
    }

    [Token(Token = "0x6004151")]
    [Address(RVA = "0x1D4EB00", Offset = "0x1D4D500", VA = "0x181D4EB00")]
    public Transform GetCachedTransform(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004151 token=0x6004151 RVA=0x1D4EB00");
    }

    [Token(Token = "0x6004152")]
    [Address(RVA = "0x1D4EB30", Offset = "0x1D4D530", VA = "0x181D4EB30")]
    public void GatherIK(Transform[] markers, Transform[] gripReferences, Transform[] elbowBends)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004152 token=0x6004152 RVA=0x1D4EB30");
    }

    [Token(Token = "0x6004153")]
    [Address(RVA = "0x1D4EDA0", Offset = "0x1D4D7A0", VA = "0x181D4EDA0")]
    public void GatherUnderbarrelWeaponIK(Transform launcherRoot, Transform[] elbowBends)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004153 token=0x6004153 RVA=0x1D4EDA0");
    }

    [Token(Token = "0x6004154")]
    [Address(RVA = "0x1D4EE40", Offset = "0x1D4D840", VA = "0x181D4EE40")]
    public void CacheTransforms(Transform parent, IEnumerable<string> cachedBoneNames)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004154 token=0x6004154 RVA=0x1D4EE40");
    }

    [Token(Token = "0x6004155")]
    [Address(RVA = "0x1D4F6C0", Offset = "0x1D4E0C0", VA = "0x181D4F6C0")]
    public void ResetPositions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004155 token=0x6004155 RVA=0x1D4F6C0");
    }

    [Token(Token = "0x6004156")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public TransformLinks()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004156 token=0x6004156 RVA=0x6C3700");
    }
}
