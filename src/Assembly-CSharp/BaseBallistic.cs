// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Ballistics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000777")]
public class BaseBallistic : MonoBehaviour
{
    [Token(Token = "0x2000778")]
    public enum ESurfaceSound
    {
        [Token(Token = "0x4002C26")]
        Concrete,

        [Token(Token = "0x4002C27")]
        Metal,

        [Token(Token = "0x4002C28")]
        Wood,

        [Token(Token = "0x4002C29")]
        Soil,

        [Token(Token = "0x4002C2A")]
        Grass,

        [Token(Token = "0x4002C2B")]
        Asphalt,

        [Token(Token = "0x4002C2C")]
        Glass,

        [Token(Token = "0x4002C2D")]
        Gravel,

        [Token(Token = "0x4002C2E")]
        MetalThin,

        [Token(Token = "0x4002C2F")]
        Puddle,

        [Token(Token = "0x4002C30")]
        Slate,

        [Token(Token = "0x4002C31")]
        Tile,

        [Token(Token = "0x4002C32")]
        WoodThick,

        [Token(Token = "0x4002C33")]
        Swamp,

        [Token(Token = "0x4002C34")]
        Garbage,

        [Token(Token = "0x4002C35")]
        GarbageMetal,

        [Token(Token = "0x4002C36")]
        Plastic,

        [Token(Token = "0x4002C37")]
        WholeGlass,

        [Token(Token = "0x4002C38")]
        WoodThin,

        [Token(Token = "0x4002C39")]
        Snow,
    }

    [Token(Token = "0x4002C24")]
    [FieldOffset(Offset = "0x20")]
    [HideInInspector]
    public ESurfaceSound SurfaceSound;

    [Token(Token = "0x60035DB")]
    [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0", Slot = "4")]
    public virtual ESurfaceSound GetSurfaceSound(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060035DB token=0x60035DB RVA=0x8093C0");
    }

    [Token(Token = "0x60035DC")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "5")]
    public virtual BallisticCollider Get(Vector3 pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060035DC token=0x60035DC RVA=0x6C36F0");
    }

    [Token(Token = "0x60035DD")]
    [Address(RVA = "0x1C3E460", Offset = "0x1C3CE60", VA = "0x181C3E460")]
    public void Associate(MaterialType typeOfMaterial)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060035DD token=0x60035DD RVA=0x1C3E460");
    }

    [Token(Token = "0x60035DE")]
    [Address(RVA = "0x1BF3DE0", Offset = "0x1BF27E0", VA = "0x181BF3DE0", Slot = "6")]
    public virtual void TakeSettingsFrom(BaseBallistic collider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060035DE token=0x60035DE RVA=0x1BF3DE0");
    }

    [Token(Token = "0x60035DF")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public BaseBallistic()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060035DF token=0x60035DF RVA=0x6C3700");
    }
}
