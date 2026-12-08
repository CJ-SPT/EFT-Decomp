// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.Customization;
using Il2CppDummyDll;
using Sirenix.OdinInspector;
using UnityEngine;

namespace EFT.Hideout;

[Token(Token = "0x20024E7")]
public sealed class HideoutAreaLevel : SerializedMonoBehaviour
{
    [Serializable]
    [Token(Token = "0x20024E8")]
    public sealed class GarbageController
    {
        [Token(Token = "0x400D054")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        [SerializeField]
        private Transform _floorGarbage;

        [Token(Token = "0x400D055")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        [SerializeField]
        private Transform _wallGarbage;

        [Token(Token = "0x600E838")]
        [Address(RVA = "0xCF1A90", Offset = "0xCF0490", VA = "0x180CF1A90")]
        public void Init(Transform parent)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E838 token=0x600E838 RVA=0xCF1A90");
        }

        [Token(Token = "0x600E839")]
        [Address(RVA = "0xCF1D90", Offset = "0xCF0790", VA = "0x180CF1D90")]
        public void UpdateGarbageVisibility(Dictionary<EHideoutCustomizationType, HideoutCustomizationItem> installedItems)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E839 token=0x600E839 RVA=0xCF1D90");
        }

        [Token(Token = "0x600E83A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public GarbageController()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E83A token=0x600E83A RVA=0x6C2000");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20024E9")]
    [CompilerGenerated]
    private struct _003CCreateEffect_003Ed__26 : IAsyncStateMachine
    {
        [Token(Token = "0x400D056")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D057")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D058")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public HideoutAreaLevel _003C_003E4__this;

        [Token(Token = "0x400D059")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Transform arg;

        [Token(Token = "0x400D05A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private ParticleSystem _003Ceffect_003E5__2;

        [Token(Token = "0x400D05B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600E83B")]
        [Address(RVA = "0xCF2230", Offset = "0xCF0C30", VA = "0x180CF2230", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E83B token=0x600E83B RVA=0xCF2230");
        }

        [Token(Token = "0x600E83C")]
        [Address(RVA = "0xCF27E0", Offset = "0xCF11E0", VA = "0x180CF27E0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E83C token=0x600E83C RVA=0xCF27E0");
        }
    }

    [Token(Token = "0x400D048")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    [SerializeField]
    private Dictionary<ELightingLevel, LightLevel> _lightingLevels;

    [Token(Token = "0x400D049")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    [SerializeField]
    private AreaLevelAudio _audioAmbiance;

    [Token(Token = "0x400D04A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private ParticleSystem _constructionParticlesTemplate;

    [Token(Token = "0x400D04B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private GameObject _immediateEnable;

    [Token(Token = "0x400D04C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Transform _highlightTransform;

    [Token(Token = "0x400D04D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Transform[] _producedObjectsSpawnPoints;

    [Token(Token = "0x400D04E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private GarbageController _garbageController;

    [Token(Token = "0x400D04F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    public Dictionary<string, StashItemModelSpawnPoint> StashObjectsSpawnPoints;

    [Token(Token = "0x400D050")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private Stage _stage;

    [Token(Token = "0x400D051")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private List<GameObject> _producedObjects;

    [Token(Token = "0x400D052")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private IReadOnlyCollection<ELightingLevel> _availableLightingLevels;

    [Token(Token = "0x400D053")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private EAreaType _areaType;

    [Token(Token = "0x17002190")]
    public bool CanSetProducedItemsOnPlace
    {
        [Token(Token = "0x600E829")]
        [Address(RVA = "0xCEF990", Offset = "0xCEE390", VA = "0x180CEF990")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E829 token=0x600E829 RVA=0xCEF990"); }
    }

    [Token(Token = "0x17002191")]
    public Dictionary<ELightingLevel, LightLevel> LightingLevels
    {
        [Token(Token = "0x600E82A")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        get
        {
            // Reimplemented token=0x0600E82A nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._lightingLevels;
        }
    }

    [Token(Token = "0x17002192")]
    public AreaLevelAudio AudioAmbiance
    {
        [Token(Token = "0x600E82B")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        get
        {
            // Reimplemented token=0x0600E82B nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._audioAmbiance;
        }
    }

    [Token(Token = "0x17002193")]
    public Transform HighlightTransform
    {
        [Token(Token = "0x600E82C")]
        [Address(RVA = "0xCEF9B0", Offset = "0xCEE3B0", VA = "0x180CEF9B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E82C token=0x600E82C RVA=0xCEF9B0"); }
        [Token(Token = "0x600E82D")]
        [Address(RVA = "0x722970", Offset = "0x721370", VA = "0x180722970")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E82D token=0x600E82D RVA=0x722970"); }
    }

    [Token(Token = "0x17002194")]
    public RelatedSounds Sounds
    {
        [Token(Token = "0x600E82E")]
        [Address(RVA = "0xCEFAF0", Offset = "0xCEE4F0", VA = "0x180CEFAF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E82E token=0x600E82E RVA=0xCEFAF0"); }
    }

    [Token(Token = "0x600E82F")]
    [Address(RVA = "0xCEFB10", Offset = "0xCEE510", VA = "0x180CEFB10")]
    public void Init(Stage stage, EAreaType areaType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E82F token=0x600E82F RVA=0xCEFB10");
    }

    [Token(Token = "0x600E830")]
    [Address(RVA = "0xCEFBE0", Offset = "0xCEE5E0", VA = "0x180CEFBE0")]
    public void Enable(bool immediate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E830 token=0x600E830 RVA=0xCEFBE0");
    }

    [Token(Token = "0x600E831")]
    [Address(RVA = "0xCF0060", Offset = "0xCEEA60", VA = "0x180CF0060")]
    [AsyncStateMachine(typeof(_003CCreateEffect_003Ed__26))]
    private Task CreateEffect(Transform arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E831 token=0x600E831 RVA=0xCF0060");
    }

    [Token(Token = "0x600E832")]
    [Address(RVA = "0xCF0270", Offset = "0xCEEC70", VA = "0x180CF0270")]
    public void SetAvailableLightingLevels(IReadOnlyCollection<ELightingLevel> availableLevels)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E832 token=0x600E832 RVA=0xCF0270");
    }

    [Token(Token = "0x600E833")]
    [Address(RVA = "0xCF0970", Offset = "0xCEF370", VA = "0x180CF0970")]
    public void SetLightLevel(ELightingLevel level)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E833 token=0x600E833 RVA=0xCF0970");
    }

    [Token(Token = "0x600E834")]
    [Address(RVA = "0xCF12A0", Offset = "0xCEFCA0", VA = "0x180CF12A0")]
    public void SetItemsOnPlace(IEnumerable<GameObject> dynamicObjects)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E834 token=0x600E834 RVA=0xCF12A0");
    }

    [Token(Token = "0x600E835")]
    [Address(RVA = "0xCF16B0", Offset = "0xCF00B0", VA = "0x180CF16B0")]
    public void UpdateGarbage(Dictionary<EHideoutCustomizationType, HideoutCustomizationItem> installedItems)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E835 token=0x600E835 RVA=0xCF16B0");
    }

    [Token(Token = "0x600E836")]
    [Address(RVA = "0xCF16E0", Offset = "0xCF00E0", VA = "0x180CF16E0")]
    public void Disable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E836 token=0x600E836 RVA=0xCF16E0");
    }

    [Token(Token = "0x600E837")]
    [Address(RVA = "0xCF17F0", Offset = "0xCF01F0", VA = "0x180CF17F0")]
    public HideoutAreaLevel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E837 token=0x600E837 RVA=0xCF17F0");
    }
}
