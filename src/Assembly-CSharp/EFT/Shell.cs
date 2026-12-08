// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001B88")]
public class Shell : BouncingObject
{
    [Token(Token = "0x400A027")]
    private const float DELTA_TIME_MULTIPLIER = 100f;

    [Token(Token = "0x400A028")]
    [FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private ECaliber _caliber;

    [Token(Token = "0x400A029")]
    [FieldOffset(Offset = "0xFC")]
    private Vector3 _rotationVector;

    [Token(Token = "0x400A02A")]
    [FieldOffset(Offset = "0x108")]
    [CompilerGenerated]
    private IShellCollisionListener CollisionListener__BackingField;

    [Token(Token = "0x17001AEE")]
    public IShellCollisionListener CollisionListener
    {
        [Token(Token = "0x600B43B")]
        [Address(RVA = "0x723080", Offset = "0x721A80", VA = "0x180723080")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B43B nativeRVA=0x723080.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CollisionListener__BackingField;
        }
        [Token(Token = "0x600B43C")]
        [Address(RVA = "0x723090", Offset = "0x721A90", VA = "0x180723090")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B43C token=0x600B43C RVA=0x723090"); }
    }

    [Token(Token = "0x600B436")]
    [Address(RVA = "0x860160", Offset = "0x85EB60", VA = "0x180860160")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B436 token=0x600B436 RVA=0x860160");
    }

    [Token(Token = "0x600B437")]
    [Address(RVA = "0x860170", Offset = "0x85EB70", VA = "0x180860170")]
    public void ActivatePhysics(Vector3 beginPoint, Vector3 velocity, Vector3 rotationVector, Vector3 weaponForward)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B437 token=0x600B437 RVA=0x860170");
    }

    [Token(Token = "0x600B438")]
    [Address(RVA = "0x860160", Offset = "0x85EB60", VA = "0x180860160")]
    public void DisablePhysics()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B438 token=0x600B438 RVA=0x860160");
    }

    [Token(Token = "0x600B439")]
    [Address(RVA = "0x729B80", Offset = "0x728580", VA = "0x180729B80")]
    public void SetCaliber(ECaliber caliber)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B439 token=0x600B439 RVA=0x729B80");
    }

    [Token(Token = "0x600B43A")]
    [Address(RVA = "0x860550", Offset = "0x85EF50", VA = "0x180860550", Slot = "6")]
    protected override void OnBounce(Collider collider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B43A token=0x600B43A RVA=0x860550");
    }

    [Token(Token = "0x600B43D")]
    [Address(RVA = "0x860B50", Offset = "0x85F550", VA = "0x180860B50", Slot = "4")]
    protected override void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B43D token=0x600B43D RVA=0x860B50");
    }

    [Token(Token = "0x600B43E")]
    [Address(RVA = "0x861020", Offset = "0x85FA20", VA = "0x180861020")]
    public Shell()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B43E token=0x600B43E RVA=0x861020");
    }
}
