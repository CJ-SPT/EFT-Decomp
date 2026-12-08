// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x200352E")]
public sealed class CandleSwitcher : MonoBehaviour, ILightSwitcher
{
    [Token(Token = "0x4011026")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private MeshRenderer _meshRenderer;

    [Token(Token = "0x4011027")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Material _emissionOnShader;

    [Token(Token = "0x4011028")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Material _emissionOffShader;

    [Token(Token = "0x4011029")]
    [FieldOffset(Offset = "0x38")]
    private bool _enabled;

    [Token(Token = "0x1700352B")]
    public bool Enabled
    {
        [Token(Token = "0x60145ED")]
        [Address(RVA = "0x73CB70", Offset = "0x73B570", VA = "0x18073CB70", Slot = "4")]
        get
        {
            // Reimplemented token=0x060145ED nativeRVA=0x73CB70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._enabled;
        }
        [Token(Token = "0x60145EE")]
        [Address(RVA = "0x136AF40", Offset = "0x1369940", VA = "0x18136AF40", Slot = "5")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145EE token=0x60145EE RVA=0x136AF40"); }
    }

    [Token(Token = "0x60145EF")]
    [Address(RVA = "0x136B070", Offset = "0x1369A70", VA = "0x18136B070", Slot = "8")]
    public void Switch(Turnable.EState switchTo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145EF token=0x60145EF RVA=0x136B070");
    }

    [Token(Token = "0x60145F0")]
    [Address(RVA = "0x136B1A0", Offset = "0x1369BA0", VA = "0x18136B1A0", Slot = "6")]
    public void TurnOn()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145F0 token=0x60145F0 RVA=0x136B1A0");
    }

    [Token(Token = "0x60145F1")]
    [Address(RVA = "0x136B210", Offset = "0x1369C10", VA = "0x18136B210", Slot = "7")]
    public void TurnOff()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145F1 token=0x60145F1 RVA=0x136B210");
    }

    [Token(Token = "0x60145F2")]
    [Address(RVA = "0x136B2A0", Offset = "0x1369CA0", VA = "0x18136B2A0")]
    private bool HasMeshRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145F2 token=0x60145F2 RVA=0x136B2A0");
    }

    [Token(Token = "0x60145F3")]
    [Address(RVA = "0x136B500", Offset = "0x1369F00", VA = "0x18136B500")]
    public CandleSwitcher()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145F3 token=0x60145F3 RVA=0x136B500");
    }
}
