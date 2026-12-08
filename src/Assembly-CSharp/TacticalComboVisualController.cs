// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000913")]
public class TacticalComboVisualController : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x2000914")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400350A")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400350B")]
        [FieldOffset(Offset = "0x8")]
        public static Predicate<Transform> _003C_003E9__9_0;

        [Token(Token = "0x600414C")]
        [Address(RVA = "0x1D4E960", Offset = "0x1D4D360", VA = "0x181D4E960")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600414C token=0x600414C RVA=0x1D4E960");
        }

        [Token(Token = "0x600414D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600414D token=0x600414D RVA=0x6C2000");
        }

        [Token(Token = "0x600414E")]
        [Address(RVA = "0x1D4EA00", Offset = "0x1D4D400", VA = "0x181D4EA00")]
        internal bool _003CInit_003Eb__9_0(Transform mod)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600414E token=0x600414E RVA=0x1D4EA00");
        }
    }

    [Token(Token = "0x4003502")]
    public const string DISABLED_TRANSFORM_NAME = "mode_000";

    [Token(Token = "0x4003503")]
    public const string LIGHT_BEAM_TRANSFORM_NAME = "mode_";

    [Token(Token = "0x4003504")]
    [FieldOffset(Offset = "0x20")]
    private readonly List<Transform> _ligthbeamsTransforms;

    [Token(Token = "0x4003505")]
    [FieldOffset(Offset = "0x28")]
    public LightComponent LightMod;

    [Token(Token = "0x4003506")]
    [FieldOffset(Offset = "0x30")]
    private Transform _disabledTransform;

    [Token(Token = "0x4003507")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private float _shadowNearPlaneShift;

    [Token(Token = "0x4003508")]
    [FieldOffset(Offset = "0x40")]
    private Light[] _lights;

    [Token(Token = "0x4003509")]
    [FieldOffset(Offset = "0x48")]
    private LaserBeam[] _laserBeams;

    [Token(Token = "0x6004147")]
    [Address(RVA = "0x1D4DB30", Offset = "0x1D4C530", VA = "0x181D4DB30")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004147 token=0x6004147 RVA=0x1D4DB30");
    }

    [Token(Token = "0x6004148")]
    [Address(RVA = "0x1D4DB40", Offset = "0x1D4C540", VA = "0x181D4DB40")]
    public void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004148 token=0x6004148 RVA=0x1D4DB40");
    }

    [Token(Token = "0x6004149")]
    [Address(RVA = "0x1D4E4F0", Offset = "0x1D4CEF0", VA = "0x181D4E4F0")]
    public void UpdateBeams(bool isYourPlayer = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004149 token=0x6004149 RVA=0x1D4E4F0");
    }

    [Token(Token = "0x600414A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void SetPointOfView(EPointOfView pointOfView)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600414A token=0x600414A RVA=0x6C2000");
    }

    [Token(Token = "0x600414B")]
    [Address(RVA = "0x1D4E870", Offset = "0x1D4D270", VA = "0x181D4E870")]
    public TacticalComboVisualController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600414B token=0x600414B RVA=0x1D4E870");
    }
}
