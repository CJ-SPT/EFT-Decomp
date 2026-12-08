// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Ballistics;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Hideout.ShootingRange;

[Token(Token = "0x20026BC")]
public class HideoutTargetBallisticCollider : BallisticCollider
{
    [Token(Token = "0x400D903")]
    [FieldOffset(Offset = "0x58")]
    [Space]
    [SerializeField]
    private DecalSystem _decal;

    [Token(Token = "0x400D904")]
    [FieldOffset(Offset = "0x60")]
    [Space]
    [SerializeField]
    private TargetColliderType _targetType;

    [Token(Token = "0x400D905")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    private float[] _sizes;

    [Token(Token = "0x400D906")]
    [FieldOffset(Offset = "0x70")]
    [Space]
    [SerializeField]
    private Vector3 _direction;

    [Token(Token = "0x400D907")]
    private const float DECAL_OFFSET = 0.001f;

    [Token(Token = "0x400D908")]
    public const int MISS_SHOT_TARGET = 2147483647;

    [Token(Token = "0x400D909")]
    public const int PERFECT_SHOT_TARGET = 0;

    [Token(Token = "0x400D90A")]
    [FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private Action<TargetColliderType, int> m_OnHitTarget;

    [Token(Token = "0x400D90B")]
    [FieldOffset(Offset = "0x88")]
    private List<int> _segments;

    [Token(Token = "0x17002336")]
    private Vector3 _normal
    {
        [Token(Token = "0x600F2AF")]
        [Address(RVA = "0xDE1200", Offset = "0xDDFC00", VA = "0x180DE1200")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2AF token=0x600F2AF RVA=0xDE1200"); }
    }

    [Token(Token = "0x140002DA")]
    public event Action<TargetColliderType, int> OnHitTarget
    {
        [Token(Token = "0x600F2B0")]
        [Address(RVA = "0xDE14B0", Offset = "0xDDFEB0", VA = "0x180DE14B0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2B0 token=0x600F2B0 RVA=0xDE14B0"); }
        [Token(Token = "0x600F2B1")]
        [Address(RVA = "0xDE15D0", Offset = "0xDDFFD0", VA = "0x180DE15D0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2B1 token=0x600F2B1 RVA=0xDE15D0"); }
    }

    [Token(Token = "0x600F2B2")]
    [Address(RVA = "0xDE16F0", Offset = "0xDE00F0", VA = "0x180DE16F0", Slot = "8")]
    public override PlayerHitInfo ApplyHit(DamageInfo damageInfo, ShotId shotID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2B2 token=0x600F2B2 RVA=0xDE16F0");
    }

    [Token(Token = "0x600F2B3")]
    [Address(RVA = "0xDE1C60", Offset = "0xDE0660", VA = "0x180DE1C60")]
    private void FixedUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2B3 token=0x600F2B3 RVA=0xDE1C60");
    }

    [Token(Token = "0x600F2B4")]
    [Address(RVA = "0xDE1D10", Offset = "0xDE0710", VA = "0x180DE1D10")]
    private int GetSegmentTarget(float distance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2B4 token=0x600F2B4 RVA=0xDE1D10");
    }

    [Token(Token = "0x600F2B5")]
    [Address(RVA = "0xDE1D70", Offset = "0xDE0770", VA = "0x180DE1D70")]
    private void OnDrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2B5 token=0x600F2B5 RVA=0xDE1D70");
    }

    [Token(Token = "0x600F2B6")]
    [Address(RVA = "0xDE1F80", Offset = "0xDE0980", VA = "0x180DE1F80")]
    public void DrawGizmosCircles(Vector3 pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2B6 token=0x600F2B6 RVA=0xDE1F80");
    }

    [Token(Token = "0x600F2B7")]
    [Address(RVA = "0xDE20E0", Offset = "0xDE0AE0", VA = "0x180DE20E0")]
    public void DrawGizmosCircle(Vector3 pos, Vector3 normal, float radius, int numSegments)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2B7 token=0x600F2B7 RVA=0xDE20E0");
    }

    [Token(Token = "0x600F2B8")]
    [Address(RVA = "0xDE25A0", Offset = "0xDE0FA0", VA = "0x180DE25A0")]
    public HideoutTargetBallisticCollider()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2B8 token=0x600F2B8 RVA=0xDE25A0");
    }
}
