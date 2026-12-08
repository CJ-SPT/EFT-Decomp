// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using RenderStackStructure.Data;
using RenderStackStructure.ImageEffects.TextureMaskStructure;
using UnityEngine;

namespace EFT.CameraControl;

[Serializable]
[Token(Token = "0x20034AC")]
public class FaceCoverMaskController : IFaceCoverMaskEffect
{
    [Serializable]
    [Token(Token = "0x20034AD")]
    public class Settings
    {
        [Serializable]
        [Token(Token = "0x20034AE")]
        public class Mask
        {
            [Token(Token = "0x4010D48")]
            [FieldOffset(Offset = "0x10")]
            public FaceCoverMaskComponent.EFaceCoverMask EMask;

            [Token(Token = "0x4010D49")]
            [FieldOffset(Offset = "0x18")]
            public Texture Texture;

            [Token(Token = "0x6013FD1")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public Mask()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013FD1 token=0x6013FD1 RVA=0x6C2000");
            }
        }

        [Token(Token = "0x4010D47")]
        [FieldOffset(Offset = "0x10")]
        [SerializeField]
        private List<Mask> _masks;

        [Token(Token = "0x17003474")]
        public List<Mask> Masks
        {
            [Token(Token = "0x6013FCF")]
            [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
            get
            {
                // Reimplemented token=0x06013FCF nativeRVA=0x747140.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._masks;
            }
        }

        [Token(Token = "0x6013FD0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Settings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013FD0 token=0x6013FD0 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x4010D3F")]
    [FieldOffset(Offset = "0x10")]
    private readonly RenderStackStructure.Data.CameraType _cameraType;

    [Token(Token = "0x4010D40")]
    [FieldOffset(Offset = "0x18")]
    private TextureMask _effect;

    [Token(Token = "0x4010D41")]
    [FieldOffset(Offset = "0x20")]
    private Texture _mask;

    [Token(Token = "0x4010D42")]
    [FieldOffset(Offset = "0x28")]
    private float _maskSize;

    [Token(Token = "0x4010D43")]
    [FieldOffset(Offset = "0x30")]
    private Settings _settings;

    [Token(Token = "0x4010D44")]
    [FieldOffset(Offset = "0x38")]
    private Dictionary<FaceCoverMaskComponent.EFaceCoverMask, Texture> _maskDictionary;

    [Token(Token = "0x4010D45")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private bool Enabled__BackingField;

    [Token(Token = "0x4010D46")]
    [FieldOffset(Offset = "0x41")]
    [CompilerGenerated]
    private bool On__BackingField;

    [Token(Token = "0x17003471")]
    public bool LastMaskNotNone
    {
        [Token(Token = "0x6013FC6")]
        [Address(RVA = "0x12D3820", Offset = "0x12D2220", VA = "0x1812D3820", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013FC6 token=0x6013FC6 RVA=0x12D3820"); }
    }

    [Token(Token = "0x17003472")]
    public bool Enabled
    {
        [Token(Token = "0x6013FC7")]
        [Address(RVA = "0x756830", Offset = "0x755230", VA = "0x180756830", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013FC7 nativeRVA=0x756830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Enabled__BackingField;
        }
        [Token(Token = "0x6013FC8")]
        [Address(RVA = "0x756840", Offset = "0x755240", VA = "0x180756840", Slot = "6")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06013FC8 nativeRVA=0x756840.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Enabled__BackingField = value;
        }
    }

    [Token(Token = "0x17003473")]
    public bool On
    {
        [Token(Token = "0x6013FC9")]
        [Address(RVA = "0x8AB140", Offset = "0x8A9B40", VA = "0x1808AB140", Slot = "7")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013FC9 nativeRVA=0x8AB140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.On__BackingField;
        }
        [Token(Token = "0x6013FCA")]
        [Address(RVA = "0x8AB150", Offset = "0x8A9B50", VA = "0x1808AB150")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06013FCA nativeRVA=0x8AB150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.On__BackingField = value;
        }
    }

    [Token(Token = "0x6013FCB")]
    [Address(RVA = "0x12D38F0", Offset = "0x12D22F0", VA = "0x1812D38F0")]
    public FaceCoverMaskController(Settings settings, RenderStackStructure.Data.CameraType cameraType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013FCB token=0x6013FCB RVA=0x12D38F0");
    }

    [Token(Token = "0x6013FCC")]
    [Address(RVA = "0x12D39B0", Offset = "0x12D23B0", VA = "0x1812D39B0")]
    public void Initialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013FCC token=0x6013FCC RVA=0x12D39B0");
    }

    [Token(Token = "0x6013FCD")]
    [Address(RVA = "0x12D3CB0", Offset = "0x12D26B0", VA = "0x1812D3CB0", Slot = "8")]
    public void SetOn(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013FCD token=0x6013FCD RVA=0x12D3CB0");
    }

    [Token(Token = "0x6013FCE")]
    [Address(RVA = "0x12D3CE0", Offset = "0x12D26E0", VA = "0x1812D3CE0", Slot = "9")]
    public void SetMask(FaceCoverMaskComponent.EFaceCoverMask mask, float maskSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013FCE token=0x6013FCE RVA=0x12D3CE0");
    }
}
