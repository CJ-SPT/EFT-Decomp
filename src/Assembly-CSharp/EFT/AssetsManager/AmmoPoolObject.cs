// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.AssetsManager;

[Token(Token = "0x200411D")]
[DisallowMultipleComponent]
public class AmmoPoolObject : AssetPoolObject
{
    [Token(Token = "0x40152D3")]
    [FieldOffset(Offset = "0x90")]
    public Shell Shell;

    [Token(Token = "0x40152D4")]
    [FieldOffset(Offset = "0x98")]
    private List<Transform> _fullGameObjects;

    [Token(Token = "0x40152D5")]
    [FieldOffset(Offset = "0xA0")]
    private List<Transform> _shellGameObjects;

    [Token(Token = "0x40152D6")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private ECaliber _caliber;

    [Token(Token = "0x40152D7")]
    [FieldOffset(Offset = "0xAC")]
    [CompilerGenerated]
    private bool ShouldBeDestroyed__BackingField;

    [Token(Token = "0x40152D8")]
    [FieldOffset(Offset = "0xB0")]
    private float c;

    [Token(Token = "0x17003DC8")]
    public bool ShouldBeDestroyed
    {
        [Token(Token = "0x6018CF9")]
        [Address(RVA = "0x7D80F0", Offset = "0x7D6AF0", VA = "0x1807D80F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018CF9 nativeRVA=0x7D80F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ShouldBeDestroyed__BackingField;
        }
        [Token(Token = "0x6018CFA")]
        [Address(RVA = "0x19B4500", Offset = "0x19B2F00", VA = "0x1819B4500")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06018CFA nativeRVA=0x19B4500.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ShouldBeDestroyed__BackingField = value;
        }
    }

    [Token(Token = "0x6018CFB")]
    public override void OnCreatePoolObject<TAssetPoolObject>([CanBeNull] AbstractAssetsPool<TAssetPoolObject> assetsPoolParent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CFB token=0x6018CFB RVA=unavailable");
    }

    [Token(Token = "0x6018CFC")]
    [Address(RVA = "0x19B4510", Offset = "0x19B2F10", VA = "0x1819B4510")]
    private void SetLayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CFC token=0x6018CFC RVA=0x19B4510");
    }

    [Token(Token = "0x6018CFD")]
    [Address(RVA = "0x19B49A0", Offset = "0x19B33A0", VA = "0x1819B49A0", Slot = "5")]
    protected override void ReturnToPool()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CFD token=0x6018CFD RVA=0x19B49A0");
    }

    [Token(Token = "0x6018CFE")]
    [Address(RVA = "0x19B4A60", Offset = "0x19B3460", VA = "0x1819B4A60")]
    private void DisableComponents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CFE token=0x6018CFE RVA=0x19B4A60");
    }

    [Token(Token = "0x6018CFF")]
    [Address(RVA = "0x19B4B00", Offset = "0x19B3500", VA = "0x1819B4B00")]
    public void EnablePhysics(Vector3 force, Vector3 torque, Vector3 parentForce, Vector3 weaponForward)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CFF token=0x6018CFF RVA=0x19B4B00");
    }

    [Token(Token = "0x6018D00")]
    [Address(RVA = "0x19B4F30", Offset = "0x19B3930", VA = "0x1819B4F30")]
    public void SetUsed(bool isUsed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D00 token=0x6018D00 RVA=0x19B4F30");
    }

    [Token(Token = "0x6018D01")]
    [Address(RVA = "0x19B5400", Offset = "0x19B3E00", VA = "0x1819B5400")]
    public void StartAutoDestroyCountDown(float countdownTime = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D01 token=0x6018D01 RVA=0x19B5400");
    }

    [Token(Token = "0x6018D02")]
    [Address(RVA = "0x19B5420", Offset = "0x19B3E20", VA = "0x1819B5420")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D02 token=0x6018D02 RVA=0x19B5420");
    }

    [Token(Token = "0x6018D03")]
    [Address(RVA = "0x19B54C0", Offset = "0x19B3EC0", VA = "0x1819B54C0")]
    public AmmoPoolObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D03 token=0x6018D03 RVA=0x19B54C0");
    }
}
