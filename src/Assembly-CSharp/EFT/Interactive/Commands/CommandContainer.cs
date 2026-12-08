// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Interactive.Commands;

[Token(Token = "0x2003616")]
public class CommandContainer
{
    [Token(Token = "0x401151A")]
    [FieldOffset(Offset = "0x10")]
    private readonly LampLights _lampLights;

    [Token(Token = "0x401151B")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private float Intensity__BackingField;

    [Token(Token = "0x401151C")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private readonly ContinuePlayCommand ContinuePlay__BackingField;

    [Token(Token = "0x401151D")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private readonly DestroyCommand Destroy__BackingField;

    [Token(Token = "0x401151E")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private readonly PlayEffectCommand PlayEffect__BackingField;

    [Token(Token = "0x401151F")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private readonly PlayFlickeringSoundCommand PlayFlickeringSound__BackingField;

    [Token(Token = "0x4011520")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private readonly PlaySoundCommand PlaySound__BackingField;

    [Token(Token = "0x4011521")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private readonly StartConstantFlickeringCommand StartConstantFlickering__BackingField;

    [Token(Token = "0x4011522")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private readonly PlayTurnOffClipCommand PlayTurnOffSound__BackingField;

    [Token(Token = "0x4011523")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private readonly ProcessTurnOnFlickeringCommand ProcessTurnOnFlickering__BackingField;

    [Token(Token = "0x4011524")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private readonly SmartEnableCommand SmartEnable__BackingField;

    [Token(Token = "0x4011525")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private readonly TurnLightsCommand TurnLights__BackingField;

    [Token(Token = "0x17003655")]
    public float Intensity
    {
        [Token(Token = "0x6014BF6")]
        [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014BF6 nativeRVA=0x8B9A90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Intensity__BackingField;
        }
        [Token(Token = "0x6014BF7")]
        [Address(RVA = "0x8B9AA0", Offset = "0x8B84A0", VA = "0x1808B9AA0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06014BF7 nativeRVA=0x8B9AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Intensity__BackingField = value;
        }
    }

    [Token(Token = "0x17003656")]
    public ContinuePlayCommand ContinuePlay
    {
        [Token(Token = "0x6014BF8")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014BF8 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ContinuePlay__BackingField;
        }
    }

    [Token(Token = "0x17003657")]
    public DestroyCommand Destroy
    {
        [Token(Token = "0x6014BF9")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014BF9 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Destroy__BackingField;
        }
    }

    [Token(Token = "0x17003658")]
    public PlayEffectCommand PlayEffect
    {
        [Token(Token = "0x6014BFA")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014BFA nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayEffect__BackingField;
        }
    }

    [Token(Token = "0x17003659")]
    public PlayFlickeringSoundCommand PlayFlickeringSound
    {
        [Token(Token = "0x6014BFB")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014BFB nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayFlickeringSound__BackingField;
        }
    }

    [Token(Token = "0x1700365A")]
    public PlaySoundCommand PlaySound
    {
        [Token(Token = "0x6014BFC")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014BFC nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlaySound__BackingField;
        }
    }

    [Token(Token = "0x1700365B")]
    public StartConstantFlickeringCommand StartConstantFlickering
    {
        [Token(Token = "0x6014BFD")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014BFD nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.StartConstantFlickering__BackingField;
        }
    }

    [Token(Token = "0x1700365C")]
    public PlayTurnOffClipCommand PlayTurnOffSound
    {
        [Token(Token = "0x6014BFE")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014BFE nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayTurnOffSound__BackingField;
        }
    }

    [Token(Token = "0x1700365D")]
    public ProcessTurnOnFlickeringCommand ProcessTurnOnFlickering
    {
        [Token(Token = "0x6014BFF")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014BFF nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ProcessTurnOnFlickering__BackingField;
        }
    }

    [Token(Token = "0x1700365E")]
    public SmartEnableCommand SmartEnable
    {
        [Token(Token = "0x6014C00")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014C00 nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SmartEnable__BackingField;
        }
    }

    [Token(Token = "0x1700365F")]
    public TurnLightsCommand TurnLights
    {
        [Token(Token = "0x6014C01")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014C01 nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TurnLights__BackingField;
        }
    }

    [Token(Token = "0x6014C02")]
    [Address(RVA = "0x13FE7A0", Offset = "0x13FD1A0", VA = "0x1813FE7A0")]
    public CommandContainer(LampController lampController, LampLights lampLights, LampSound lampSound)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C02 token=0x6014C02 RVA=0x13FE7A0");
    }

    [Token(Token = "0x6014C03")]
    [Address(RVA = "0x13FF1C0", Offset = "0x13FDBC0", VA = "0x1813FF1C0")]
    public void Execute(float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C03 token=0x6014C03 RVA=0x13FF1C0");
    }
}
