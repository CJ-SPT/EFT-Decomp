// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200094E")]
[ExecuteInEditMode]
public class PlayerSpiritBonesCreator : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x200094F")]
    public class PoseConfig
    {
        [Token(Token = "0x40036DD")]
        [FieldOffset(Offset = "0x10")]
        public bool Collect;

        [Token(Token = "0x40036DE")]
        [FieldOffset(Offset = "0x11")]
        public PlayerSpiritBones.PoseType PoseType;

        [Token(Token = "0x40036DF")]
        [FieldOffset(Offset = "0x18")]
        public string AnimatorStateName;

        [Token(Token = "0x40036E0")]
        [FieldOffset(Offset = "0x20")]
        public bool ProneFlag;

        [Token(Token = "0x40036E1")]
        [FieldOffset(Offset = "0x24")]
        [Range(0f, 1f)]
        public float LevelParam;

        [Token(Token = "0x40036E2")]
        [FieldOffset(Offset = "0x28")]
        [Range(-5f, 5f)]
        public float TiltParam;

        [Token(Token = "0x40036E3")]
        [FieldOffset(Offset = "0x2C")]
        [Range(-1f, 1f)]
        public int StepParam;

        [Token(Token = "0x60043AB")]
        [Address(RVA = "0x1D73DD0", Offset = "0x1D727D0", VA = "0x181D73DD0")]
        public PoseConfig()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043AB token=0x60043AB RVA=0x1D73DD0");
        }
    }

    [Token(Token = "0x40036D8")]
    [FieldOffset(Offset = "0x20")]
    public GameObject PlayerSuperior;

    [Token(Token = "0x40036D9")]
    [FieldOffset(Offset = "0x28")]
    public PlayerSpirit PlayerSpirit;

    [Token(Token = "0x40036DA")]
    [FieldOffset(Offset = "0x30")]
    public string PlayerSpiritPath;

    [Token(Token = "0x40036DB")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Animator _playerAnimator;

    [Token(Token = "0x40036DC")]
    [FieldOffset(Offset = "0x40")]
    public PoseConfig[] PoseConfigs;

    [Token(Token = "0x60043AA")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public PlayerSpiritBonesCreator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043AA token=0x60043AA RVA=0x6C3700");
    }
}
