// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio.Data;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Tripwire;

[Serializable]
[Token(Token = "0x200246C")]
[CreateAssetMenu(menuName = "Scriptable objects/Audio/TripwireSoundStorage", fileName = "TripwireSoundStorage")]
public class TripwireSoundStorageSO : ScriptableObject
{
    [Token(Token = "0x400CE5C")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private SurfaceSoundContainers _plantingSounds;

    [Token(Token = "0x400CE5D")]
    [FieldOffset(Offset = "0x20")]
    [Header("Tripwire Interactions")]
    [Space]
    [SerializeField]
    private AudioSingleClipContainer _tripwireGrenadeDefuseLoop;

    [Token(Token = "0x400CE5E")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private AudioSingleClipContainer _tripwireGrenadeDefuseEnd;

    [Token(Token = "0x400CE5F")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private AudioSingleClipContainer _tripwireGrenadePin;

    [Token(Token = "0x400CE60")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private AudioMultipleClipContainer _defuseGrenadeCollisionSound;

    [Token(Token = "0x400CE61")]
    [FieldOffset(Offset = "0x40")]
    [Header("Fuze Settings")]
    [Space]
    [SerializeField]
    private AudioMultipleClipContainer _grenadeFuze;

    [Token(Token = "0x400CE62")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    [Range(0f, 5f)]
    private float _fuzeDelaySec;

    [Token(Token = "0x1700213F")]
    public float FuzeDelaySeconds
    {
        [Token(Token = "0x600E5F3")]
        [Address(RVA = "0xCCD1F0", Offset = "0xCCBBF0", VA = "0x180CCD1F0")]
        get
        {
            // Reimplemented token=0x0600E5F3 nativeRVA=0xCCD1F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._fuzeDelaySec;
        }
    }

    [Token(Token = "0x600E5F4")]
    [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
    public IAudioClipContainer GetDefuseLoopSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5F4 token=0x600E5F4 RVA=0x710A10");
    }

    [Token(Token = "0x600E5F5")]
    [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
    public IAudioClipContainer GetDefuseEndSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5F5 token=0x600E5F5 RVA=0x7246A0");
    }

    [Token(Token = "0x600E5F6")]
    [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
    public IAudioClipContainer GetGrenadePinSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5F6 token=0x600E5F6 RVA=0x78C440");
    }

    [Token(Token = "0x600E5F7")]
    [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
    public IAudioClipContainer GetFuzeSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5F7 token=0x600E5F7 RVA=0x7397A0");
    }

    [Token(Token = "0x600E5F8")]
    [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
    public IAudioClipContainer GetDefuseCollisionSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5F8 token=0x600E5F8 RVA=0x72C150");
    }

    [Token(Token = "0x600E5F9")]
    [Address(RVA = "0xCCD200", Offset = "0xCCBC00", VA = "0x180CCD200")]
    public bool TryGetPlantSound(BaseBallistic.ESurfaceSound materialType, out IAudioClipContainer clipContainer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5F9 token=0x600E5F9 RVA=0xCCD200");
    }

    [Token(Token = "0x600E5FA")]
    [Address(RVA = "0x9624C0", Offset = "0x960EC0", VA = "0x1809624C0")]
    public TripwireSoundStorageSO()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5FA token=0x600E5FA RVA=0x9624C0");
    }
}
