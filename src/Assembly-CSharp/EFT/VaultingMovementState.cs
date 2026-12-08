// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001BFA")]
public abstract class VaultingMovementState : MovementState
{
    [Token(Token = "0x400A376")]
    private const float MOVE_DIRECTION_THRESHOLD = 0.1f;

    [Token(Token = "0x400A377")]
    [FieldOffset(Offset = "0xA0")]
    private float _cachedColliderHeight;

    [Token(Token = "0x400A378")]
    [FieldOffset(Offset = "0xA4")]
    private Vector3 _cachedColliderCenter;

    [Token(Token = "0x400A379")]
    [FieldOffset(Offset = "0xB0")]
    private float _cachedColliderRadius;

    [Token(Token = "0x400A37A")]
    [FieldOffset(Offset = "0xB4")]
    [CompilerGenerated]
    private float vaultingHeight__BackingField;

    [Token(Token = "0x400A37B")]
    [FieldOffset(Offset = "0xB8")]
    [CompilerGenerated]
    private float vaultingLength__BackingField;

    [Token(Token = "0x400A37C")]
    [FieldOffset(Offset = "0xBC")]
    [CompilerGenerated]
    private Vector3? currentMotion__BackingField;

    [Token(Token = "0x400A37D")]
    [FieldOffset(Offset = "0xCC")]
    private Vector3 _cachedRotation;

    [Token(Token = "0x400A37E")]
    [FieldOffset(Offset = "0xD8")]
    private Quaternion _lastRotation;

    [Token(Token = "0x17001BEC")]
    protected float vaultingHeight
    {
        [Token(Token = "0x600B9B5")]
        [Address(RVA = "0x8B3470", Offset = "0x8B1E70", VA = "0x1808B3470")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B9B5 nativeRVA=0x8B3470.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.vaultingHeight__BackingField;
        }
        [Token(Token = "0x600B9B6")]
        [Address(RVA = "0x8B3480", Offset = "0x8B1E80", VA = "0x1808B3480")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600B9B6 nativeRVA=0x8B3480.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.vaultingHeight__BackingField = value;
        }
    }

    [Token(Token = "0x17001BED")]
    protected float vaultingLength
    {
        [Token(Token = "0x600B9B7")]
        [Address(RVA = "0x8614F0", Offset = "0x85FEF0", VA = "0x1808614F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B9B7 nativeRVA=0x8614F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.vaultingLength__BackingField;
        }
        [Token(Token = "0x600B9B8")]
        [Address(RVA = "0x8B3490", Offset = "0x8B1E90", VA = "0x1808B3490")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600B9B8 nativeRVA=0x8B3490.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.vaultingLength__BackingField = value;
        }
    }

    [Token(Token = "0x17001BEE")]
    protected Vector3? currentMotion
    {
        [Token(Token = "0x600B9B9")]
        [Address(RVA = "0x8B34A0", Offset = "0x8B1EA0", VA = "0x1808B34A0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B9B9 token=0x600B9B9 RVA=0x8B34A0"); }
        [Token(Token = "0x600B9BA")]
        [Address(RVA = "0x8B34B0", Offset = "0x8B1EB0", VA = "0x1808B34B0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B9BA token=0x600B9BA RVA=0x8B34B0"); }
    }

    [Token(Token = "0x600B9BB")]
    [Address(RVA = "0x8B34C0", Offset = "0x8B1EC0", VA = "0x1808B34C0")]
    public VaultingMovementState(MovementContext movementContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B9BB token=0x600B9BB RVA=0x8B34C0");
    }

    [Token(Token = "0x600B9BC")]
    protected abstract void RecalculateCapsuleColliderSize();

    [Token(Token = "0x600B9BD")]
    [Address(RVA = "0x8B3570", Offset = "0x8B1F70", VA = "0x1808B3570", Slot = "10")]
    public override void Enter(bool isFromSameState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B9BD token=0x600B9BD RVA=0x8B3570");
    }

    [Token(Token = "0x600B9BE")]
    [Address(RVA = "0x8B39B0", Offset = "0x8B23B0", VA = "0x1808B39B0", Slot = "11")]
    public override void Exit(bool toSameState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B9BE token=0x600B9BE RVA=0x8B39B0");
    }

    [Token(Token = "0x600B9BF")]
    [Address(RVA = "0x8B3AE0", Offset = "0x8B24E0", VA = "0x1808B3AE0")]
    private void SetDefaultColliderSize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B9BF token=0x600B9BF RVA=0x8B3AE0");
    }

    [Token(Token = "0x600B9C0")]
    [Address(RVA = "0x8B3D80", Offset = "0x8B2780", VA = "0x1808B3D80")]
    private void CacheColliderParams()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B9C0 token=0x600B9C0 RVA=0x8B3D80");
    }

    [Token(Token = "0x600B9C1")]
    [Address(RVA = "0x8B3EA0", Offset = "0x8B28A0", VA = "0x1808B3EA0")]
    protected void SetCachedColliderParams()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B9C1 token=0x600B9C1 RVA=0x8B3EA0");
    }

    [Token(Token = "0x600B9C2")]
    [Address(RVA = "0x8B4050", Offset = "0x8B2A50", VA = "0x1808B4050", Slot = "49")]
    protected virtual void RotateAction(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B9C2 token=0x600B9C2 RVA=0x8B4050");
    }

    [Token(Token = "0x600B9C3")]
    [Address(RVA = "0x8B45E0", Offset = "0x8B2FE0", VA = "0x1808B45E0", Slot = "19")]
    protected override void ApplyMotion(ref Vector3 motion, float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B9C3 token=0x600B9C3 RVA=0x8B45E0");
    }

    [Token(Token = "0x600B9C4")]
    [Address(RVA = "0x8B46E0", Offset = "0x8B30E0", VA = "0x1808B46E0", Slot = "23")]
    public override void Move(Vector2 move)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B9C4 token=0x600B9C4 RVA=0x8B46E0");
    }
}
