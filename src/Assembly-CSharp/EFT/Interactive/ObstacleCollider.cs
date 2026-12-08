// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x2003512")]
public class ObstacleCollider : MonoBehaviour, IPhysicsTrigger
{
    [Token(Token = "0x2003513")]
    private enum EBotPolitic
    {
        [Token(Token = "0x4010FA1")]
        Default,

        [Token(Token = "0x4010FA2")]
        Ignore,
    }

    [Token(Token = "0x2003514")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass21_0
    {
        [Token(Token = "0x4010FA3")]
        [FieldOffset(Offset = "0x10")]
        public Collider parentCollider;

        [Token(Token = "0x6014551")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass21_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014551 token=0x6014551 RVA=0x6C2000");
        }

        [Token(Token = "0x6014552")]
        [Address(RVA = "0x135E490", Offset = "0x135CE90", VA = "0x18135E490")]
        internal bool _003CBreakInToPieces_003Eb__0(RaycastHit c)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014552 token=0x6014552 RVA=0x135E490");
        }
    }

    [Token(Token = "0x4010F95")]
    public const float NO_SPEED_LIMIT = 1f;

    [Token(Token = "0x4010F96")]
    private const float DEFAULT_SPEED_LIMIT = 0.2f;

    [Token(Token = "0x4010F97")]
    [FieldOffset(Offset = "0x20")]
    [Tooltip("Ключ использования значений с бэкенда")]
    [SerializeField]
    private string _id;

    [Token(Token = "0x4010F98")]
    [FieldOffset(Offset = "0x28")]
    [Tooltip("Запрещено ложиться")]
    [SerializeField]
    private bool _disablesProne;

    [Token(Token = "0x4010F99")]
    [FieldOffset(Offset = "0x29")]
    [Tooltip("Запрещено ползать")]
    [SerializeField]
    private bool _disablesProneMove;

    [Token(Token = "0x4010F9A")]
    [FieldOffset(Offset = "0x2A")]
    [Tooltip("Запрещено прыгать")]
    [SerializeField]
    private bool _disablesJump;

    [Token(Token = "0x4010F9B")]
    [FieldOffset(Offset = "0x2B")]
    [Tooltip("Запрещено спринтовать")]
    [SerializeField]
    private bool _disablesSprint;

    [Token(Token = "0x4010F9C")]
    [FieldOffset(Offset = "0x2C")]
    [Tooltip("Ограничение скорости (болото)")]
    [SerializeField]
    private bool _hasSwampSpeedLimit;

    [Token(Token = "0x4010F9D")]
    [FieldOffset(Offset = "0x30")]
    [Tooltip("Работает ли на ботов")]
    [SerializeField]
    private EBotPolitic _botPolitic;

    [Token(Token = "0x4010F9E")]
    [FieldOffset(Offset = "0x34")]
    [Tooltip("Волтинг запрещен")]
    [SerializeField]
    private bool _disablesVaulting;

    [NonSerialized]
    [Token(Token = "0x4010F9F")]
    [FieldOffset(Offset = "0x38")]
    public float speedMlp;

    [Token(Token = "0x17003511")]
    public string Description
    {
        [Token(Token = "0x6014547")]
        [Address(RVA = "0x135D640", Offset = "0x135C040", VA = "0x18135D640", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014547 token=0x6014547 RVA=0x135D640"); }
    }

    [Token(Token = "0x17003512")]
    public EPhysicalCondition ConditionsMask
    {
        [Token(Token = "0x6014548")]
        [Address(RVA = "0x135D680", Offset = "0x135C080", VA = "0x18135D680")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014548 token=0x6014548 RVA=0x135D680"); }
    }

    [Token(Token = "0x17003513")]
    public bool DisablesVaulting
    {
        [Token(Token = "0x6014549")]
        [Address(RVA = "0xA1E640", Offset = "0xA1D040", VA = "0x180A1E640")]
        get
        {
            // Reimplemented token=0x06014549 nativeRVA=0xA1E640.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._disablesVaulting;
        }
    }

    [Token(Token = "0x601454A")]
    [Address(RVA = "0x135D6C0", Offset = "0x135C0C0", VA = "0x18135D6C0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601454A token=0x601454A RVA=0x135D6C0");
    }

    [Token(Token = "0x601454B")]
    [Address(RVA = "0x135D8B0", Offset = "0x135C2B0", VA = "0x18135D8B0", Slot = "4")]
    public void OnTriggerEnter(Collider col)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601454B token=0x601454B RVA=0x135D8B0");
    }

    [Token(Token = "0x601454C")]
    [Address(RVA = "0x135DAE0", Offset = "0x135C4E0", VA = "0x18135DAE0", Slot = "5")]
    public void OnTriggerExit(Collider col)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601454C token=0x601454C RVA=0x135DAE0");
    }

    [Token(Token = "0x601454D")]
    [Address(RVA = "0x135DC70", Offset = "0x135C670", VA = "0x18135DC70")]
    public void BreakInToPieces()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601454D token=0x601454D RVA=0x135DC70");
    }

    [Token(Token = "0x601454E")]
    [Address(RVA = "0x135E3E0", Offset = "0x135CDE0", VA = "0x18135E3E0")]
    public ObstacleCollider()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601454E token=0x601454E RVA=0x135E3E0");
    }

    [Token(Token = "0x601454F")]
    [Address(RVA = "0x8209B0", Offset = "0x81F3B0", VA = "0x1808209B0", Slot = "6")]
    private bool IPhysicsTrigger_002Eget_enabled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601454F token=0x601454F RVA=0x8209B0");
    }

    [Token(Token = "0x6014550")]
    [Address(RVA = "0x820A50", Offset = "0x81F450", VA = "0x180820A50", Slot = "7")]
    private void IPhysicsTrigger_002Eset_enabled(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014550 token=0x6014550 RVA=0x820A50");
    }
}
