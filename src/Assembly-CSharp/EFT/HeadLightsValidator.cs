// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001AFE")]
public sealed class HeadLightsValidator
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001AFF")]
    [CompilerGenerated]
    private struct _003C_003Ec__DisplayClass9_0
    {
        [Token(Token = "0x4009DBC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public HeadLightsValidator _003C_003E4__this;

        [Token(Token = "0x4009DBD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public Transform camTr;
    }

    [Token(Token = "0x4009DB4")]
    private const int NORMAL_FOV = 50;

    [Token(Token = "0x4009DB5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private Vector3 _fovRotationDeltaPerUnit;

    [Token(Token = "0x4009DB6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
    private Vector3 _cameraPositionOffsetRight;

    [Token(Token = "0x4009DB7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private Vector3 _cameraPositionOffsetLeft;

    [Token(Token = "0x4009DB8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
    private Vector3 _cameraRotationOffsetRight;

    [Token(Token = "0x4009DB9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private Vector3 _cameraRotationOffsetLeft;

    [Token(Token = "0x4009DBA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
    private bool _isPaused;

    [Token(Token = "0x4009DBB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private Dictionary<Transform, (Vector3 position, Vector3 rotation, bool isRight)> _defaultPositions;

    [Token(Token = "0x600B151")]
    [Address(RVA = "0x820DF0", Offset = "0x81F7F0", VA = "0x180820DF0")]
    public void ValidateAllLights(IEnumerable<Transform> tactical, Transform camTr)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B151 token=0x600B151 RVA=0x820DF0");
    }

    [Token(Token = "0x600B152")]
    [Address(RVA = "0x8212F0", Offset = "0x81FCF0", VA = "0x1808212F0")]
    public void AddLight(Transform tactical, Transform camTr)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B152 token=0x600B152 RVA=0x8212F0");
    }

    [Token(Token = "0x600B153")]
    [Address(RVA = "0x821790", Offset = "0x820190", VA = "0x180821790")]
    public void RemoveLight(Transform tactical)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B153 token=0x600B153 RVA=0x821790");
    }

    [Token(Token = "0x600B154")]
    [Address(RVA = "0x821B90", Offset = "0x820590", VA = "0x180821B90")]
    public void SetPause(bool pause)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B154 token=0x600B154 RVA=0x821B90");
    }

    [Token(Token = "0x600B155")]
    [Address(RVA = "0x822070", Offset = "0x820A70", VA = "0x180822070")]
    public void SetCameraPositionOffset(Vector3 newOffset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B155 token=0x600B155 RVA=0x822070");
    }

    [Token(Token = "0x600B156")]
    [Address(RVA = "0x8220B0", Offset = "0x820AB0", VA = "0x1808220B0")]
    public void SetCameraRotationOffset(Vector3 newOffset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B156 token=0x600B156 RVA=0x8220B0");
    }

    [Token(Token = "0x600B157")]
    [Address(RVA = "0x8220F0", Offset = "0x820AF0", VA = "0x1808220F0")]
    public void SetFoVDelta(Vector3 delta)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B157 token=0x600B157 RVA=0x8220F0");
    }

    [Token(Token = "0x600B158")]
    [Address(RVA = "0x822100", Offset = "0x820B00", VA = "0x180822100")]
    private bool IsOnRight(Transform origin, Transform obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B158 token=0x600B158 RVA=0x822100");
    }

    [Token(Token = "0x600B159")]
    [Address(RVA = "0x8224C0", Offset = "0x820EC0", VA = "0x1808224C0")]
    public void Update(Vector3 targetPos, Vector3 targetRot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B159 token=0x600B159 RVA=0x8224C0");
    }

    [Token(Token = "0x600B15A")]
    [Address(RVA = "0x822AD0", Offset = "0x8214D0", VA = "0x180822AD0")]
    public HeadLightsValidator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B15A token=0x600B15A RVA=0x822AD0");
    }

    [Token(Token = "0x600B15B")]
    [Address(RVA = "0x822C90", Offset = "0x821690", VA = "0x180822C90")]
    [CompilerGenerated]
    private void _003CAddLight_003Eg__WriteTransform_007C9_0(Transform tr, ref _003C_003Ec__DisplayClass9_0 P_1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B15B token=0x600B15B RVA=0x822C90");
    }

    [Token(Token = "0x600B15C")]
    [Address(RVA = "0x822EC0", Offset = "0x8218C0", VA = "0x180822EC0")]
    [CompilerGenerated]
    private void _003CRemoveLight_003Eg__RemoveTransform_007C10_0(Transform tr)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B15C token=0x600B15C RVA=0x822EC0");
    }
}
