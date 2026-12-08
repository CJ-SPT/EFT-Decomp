// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20008E6")]
public interface IPhysical
{
    [Token(Token = "0x17000A12")]
    bool Exhausted
    {
        [Token(Token = "0x6004054")]
        get;
    }

    [Token(Token = "0x17000A13")]
    bool CanSprint
    {
        [Token(Token = "0x6004055")]
        get;
    }

    [Token(Token = "0x17000A14")]
    bool Sprinting
    {
        [Token(Token = "0x6004056")]
        get;
    }

    [Token(Token = "0x17000A15")]
    bool HoldingBreath
    {
        [Token(Token = "0x6004057")]
        get;
    }

    [Token(Token = "0x17000A16")]
    float CarryingWeightModifier
    {
        [Token(Token = "0x6004058")]
        get;
    }

    [Token(Token = "0x17000A17")]
    float SprintAcceleration
    {
        [Token(Token = "0x6004059")]
        get;
    }

    [Token(Token = "0x17000A18")]
    float SprintSpeed
    {
        [Token(Token = "0x600405A")]
        get;
    }

    [Token(Token = "0x17000A19")]
    float SprintSensitivity
    {
        [Token(Token = "0x600405B")]
        get;
    }

    [Token(Token = "0x17000A1A")]
    bool CanJump
    {
        [Token(Token = "0x600405C")]
        get;
    }

    [Token(Token = "0x17000A1B")]
    bool CanMeleeHit
    {
        [Token(Token = "0x600405D")]
        get;
    }

    [Token(Token = "0x17000A1C")]
    GlobalConfiguration.StaminaParameters StaminaParameters
    {
        [Token(Token = "0x600405E")]
        get;
    }

    [Token(Token = "0x17000A1D")]
    bool BerserkRestorationFactor
    {
        [Token(Token = "0x600405F")]
        set;
    }

    [Token(Token = "0x140000B1")]
    event Action<bool> OnSprintStateChangedEvent;

    [Token(Token = "0x140000B2")]
    event Action WeightRelatedValuesUpdated;

    [Token(Token = "0x6004060")]
    void Init(Player player);

    [Token(Token = "0x6004061")]
    void StandUp();

    [Token(Token = "0x6004062")]
    void UpdatePose(int i);

    [Token(Token = "0x6004063")]
    void UpdateWeightLimits();

    [Token(Token = "0x6004064")]
    void OnWeightUpdated();

    [Token(Token = "0x6004065")]
    void Sprint(bool target);

    [Token(Token = "0x6004066")]
    void Aim(float mass = 0f);

    [Token(Token = "0x6004067")]
    void HoldBreath(bool enable);

    [Token(Token = "0x6004068")]
    void Update(float dt);

    [Token(Token = "0x6004069")]
    void LateUpdate();

    [Token(Token = "0x600406A")]
    void OnBreach();

    [Token(Token = "0x600406B")]
    void InvokeInsufficient();

    [Token(Token = "0x600406C")]
    void OnThrow(bool lowThrow);

    [Token(Token = "0x600406D")]
    void ConsumeAsMelee(float expense);

    [Token(Token = "0x600406E")]
    void OnJump(bool enabled);

    [Token(Token = "0x600406F")]
    void BulletHit(float staminaBurnRate);
}
