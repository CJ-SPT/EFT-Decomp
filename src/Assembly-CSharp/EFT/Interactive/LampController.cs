// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Interactive.Commands;
using EFT.Utilities;
using Il2CppDummyDll;
using RenderStackStructure.Features.CustomLights;
using RenderStackStructure.FlaresStructure;
using UnityEngine;
using UnityEngine.Serialization;

namespace EFT.Interactive;

[Token(Token = "0x2003559")]
public sealed class LampController : Turnable, ILightSwitcher, IComponent
{
    [Token(Token = "0x4011110")]
    public const float MIN_SWITCH_TIME = 0.1f;

    [Token(Token = "0x4011111")]
    [FieldOffset(Offset = "0x38")]
    [Header("Lists")]
    [Tooltip("Перечень источников освещения, имеющих Light-компонент")]
    public Light[] Lights;

    [Token(Token = "0x4011112")]
    [FieldOffset(Offset = "0x40")]
    [Tooltip("Перечень источников освещения, имеющих Light Area компонент. Внутри строчки аналогичны Lights")]
    public RenderStackStructure.Features.CustomLights.BaseLight[] AreaAndTubeLights;

    [Token(Token = "0x4011113")]
    [FieldOffset(Offset = "0x48")]
    [Tooltip("Не используется")]
    public AdvancedLight[] CustomLights;

    [Token(Token = "0x4011114")]
    [FieldOffset(Offset = "0x50")]
    [Tooltip("Перечень источников освещения, имеющих Multi Flare Light компонент. Внутри строчки аналогичны Lights")]
    [SerializeField]
    public FlareLight[] MultiFlareLights;

    [Token(Token = "0x4011115")]
    [FieldOffset(Offset = "0x58")]
    [Tooltip("Ссылки на гейм-объекты, в которых указаны материалы с новыми шейдерами")]
    [FormerlySerializedAs("_materialEmissions")]
    [SerializeField]
    public MaterialEmission[] _materialsWithEmission;

    [Token(Token = "0x4011116")]
    [FieldOffset(Offset = "0x60")]
    [Tooltip("Ссылки на гейм-объекты, в которых указаны материалы с новыми шейдерами (устаревший вариант)")]
    [FormerlySerializedAs("Materials")]
    [SerializeField]
    public MaterialColor[] _legacyMaterialsWithEmission;

    [Token(Token = "0x4011117")]
    [FieldOffset(Offset = "0x68")]
    [Tooltip("Список гейм-объектов с геометрией включенного состояния источника овещения")]
    [SerializeField]
    public GameObject[] OnObjects;

    [Token(Token = "0x4011118")]
    [FieldOffset(Offset = "0x70")]
    [Tooltip("Всегда повторяет объекты On Objects, должен быть заполнен у компонентов с активированным Working interval")]
    [SerializeField]
    public GameObject[] OffObjects;

    [Token(Token = "0x4011119")]
    [FieldOffset(Offset = "0x78")]
    [Tooltip("Список гейм-объектов с геометрией разбитого состояния источника овещения")]
    [SerializeField]
    public GameObject[] DestroyedObjects;

    [Token(Token = "0x401111A")]
    [FieldOffset(Offset = "0x80")]
    [Header("Working Interval (hours)")]
    [Tooltip("Если установлено - источник будет работать ночью и выключаться днем")]
    public bool isTimeOfDayDependant;

    [Token(Token = "0x401111B")]
    [FieldOffset(Offset = "0x81")]
    [Tooltip("Если установлено - источник будет работать в указанном временном диапазоне")]
    public bool isCertainInterval;

    [Token(Token = "0x401111C")]
    [FieldOffset(Offset = "0x84")]
    [Tooltip(
        "Показывает время работы с 0 до 12 часов в игровом времени. Числа показывают диапазон часов, когда состояние источника будет On"
    )]
    [FormerlySerializedAs("MinMaxAmount1")]
    [MinMaxVec2Int(0, 12)]
    public Vector2Int Am;

    [Token(Token = "0x401111D")]
    [FieldOffset(Offset = "0x8C")]
    [Tooltip("Аналогично Min Max Amount 1 для времени работы с 12 до 24 часов в игровом времени")]
    [FormerlySerializedAs("MinMaxAmount2")]
    [MinMaxVec2Int(12, 24)]
    public Vector2Int Pm;

    [Token(Token = "0x401111E")]
    [FieldOffset(Offset = "0x98")]
    [Header("Audio")]
    [Tooltip("Ссылка на компонент звука (добавляется в гейм-объект после Lamp Controller)")]
    [SerializeField]
    public AudioSource AudioSource;

    [Token(Token = "0x401111F")]
    [FieldOffset(Offset = "0xA0")]
    [Tooltip("Резкость появления звука источника.")]
    public int Rolloff;

    [Token(Token = "0x4011120")]
    [FieldOffset(Offset = "0xA8")]
    [Tooltip("Одиночный звук выключения лампы, при переходе в стейт Off")]
    [SerializeField]
    public AudioClip TurnOffClip;

    [Token(Token = "0x4011121")]
    [FieldOffset(Offset = "0xB0")]
    [Tooltip("Одиночный звук включения лампы при переходе в стейт On")]
    [SerializeField]
    public AudioClip TurnedOnClipStart;

    [Token(Token = "0x4011122")]
    [FieldOffset(Offset = "0xB8")]
    [Tooltip("Зацикленный звук работы лампы, включается при переходе в стейт On")]
    [SerializeField]
    public AudioClip TurnedOnClipLoop;

    [Token(Token = "0x4011123")]
    [FieldOffset(Offset = "0xC0")]
    [Tooltip("Зацикленный звук работы лампы. Работает в состоянии ConstantFlickering")]
    [SerializeField]
    public AudioClip FlickeringClipLoop;

    [Token(Token = "0x4011124")]
    [FieldOffset(Offset = "0xC8")]
    [Tooltip("Диапазон случайных значений тональности, при каждом воспроизведении, стандартное значение - 0.05, максимальное - 0.3")]
    [SerializeField]
    public float PitchRandom;

    [Token(Token = "0x4011125")]
    [FieldOffset(Offset = "0xD0")]
    [Tooltip("Случайный звук из списка, проигрываемый во включенном состоянии")]
    [SerializeField]
    public AudioClip[] TurnOnClips;

    [Token(Token = "0x4011126")]
    [FieldOffset(Offset = "0xD8")]
    [Tooltip("Порог максимальной интенсивности лампы, при которой будут воспроизводиться звуки щелчков")]
    [SerializeField]
    public float FlickHighTreshold;

    [Token(Token = "0x4011127")]
    [FieldOffset(Offset = "0xDC")]
    [Tooltip("Порог минимальной интенсивности лампы, при которой будут воспроизводиться звуки щелчков")]
    [SerializeField]
    public float FlickLowTreshold;

    [Token(Token = "0x4011128")]
    [FieldOffset(Offset = "0xE0")]
    [Tooltip("Диапазон громкости от минимальной до максимальной, по X выставляется мин. значение, по Y - макс")]
    [SerializeField]
    public Vector2 FlickVolume;

    [Token(Token = "0x4011129")]
    [FieldOffset(Offset = "0xE8")]
    [Header("Blinking")]
    [SerializeField]
    public AnimationCurve _animationCurve;

    [Token(Token = "0x401112A")]
    [FieldOffset(Offset = "0xF0")]
    [SerializeField]
    public bool _useCurve;

    [Token(Token = "0x401112B")]
    [FieldOffset(Offset = "0xF4")]
    [SerializeField]
    public float FlickeringFreq;

    [Token(Token = "0x401112C")]
    [FieldOffset(Offset = "0xF8")]
    [HideInInspectorButNotInDebug]
    [SerializeField]
    public Vector2 TurnedOnLengthMinMax;

    [Token(Token = "0x401112D")]
    [FieldOffset(Offset = "0x100")]
    [HideInInspectorButNotInDebug]
    [SerializeField]
    public Vector2 TurnedOffLengthMinMax;

    [Token(Token = "0x401112E")]
    [FieldOffset(Offset = "0x108")]
    [HideInInspectorButNotInDebug]
    [SerializeField]
    public float FadeInPower;

    [Token(Token = "0x401112F")]
    [FieldOffset(Offset = "0x10C")]
    [HideInInspectorButNotInDebug]
    [SerializeField]
    public float FadeOutPower;

    [Token(Token = "0x4011130")]
    [FieldOffset(Offset = "0x110")]
    [HideInInspectorButNotInDebug]
    [SerializeField]
    public float TurningOnFlickering;

    [Token(Token = "0x4011131")]
    [FieldOffset(Offset = "0x114")]
    [HideInInspectorButNotInDebug]
    [SerializeField]
    public float TurningOffFlickering;

    [Token(Token = "0x4011132")]
    [FieldOffset(Offset = "0x118")]
    [HideInInspectorButNotInDebug]
    [SerializeField]
    public float TurnedOnFlickering;

    [Token(Token = "0x4011133")]
    [FieldOffset(Offset = "0x120")]
    [Header("Damage")]
    [Tooltip("Поле с названием эффекта искр")]
    [SerializeField]
    public string SparksEffect;

    [Token(Token = "0x4011134")]
    [FieldOffset(Offset = "0x128")]
    [Tooltip("Интервал в котором будут проигрываться эффекты искр. Случайное число")]
    [HideInInspectorButNotInDebug]
    [SerializeField]
    public Vector2 SparksFreq;

    [Token(Token = "0x4011135")]
    [FieldOffset(Offset = "0x130")]
    [Tooltip("Поле с названием эффекта разрушения источника")]
    [SerializeField]
    public string DestroyEffect;

    [Token(Token = "0x4011136")]
    [FieldOffset(Offset = "0x138")]
    [Tooltip("Оставить по умолчанию")]
    [HideInInspectorButNotInDebug]
    [SerializeField]
    public float IntactTime;

    [Token(Token = "0x4011137")]
    [FieldOffset(Offset = "0x140")]
    [Tooltip("Ссылка на гейм-объект, от позиции которого будет проигрываться эффект искр")]
    [SerializeField]
    public Transform SparksEmmiterTransform;

    [Token(Token = "0x4011138")]
    [FieldOffset(Offset = "0x148")]
    [Tooltip("Ссылка на гейм-объект, от позиции которого будет проигрываться эффект разрушения")]
    [SerializeField]
    public Transform DestroyEffectPivot;

    [Token(Token = "0x4011139")]
    [FieldOffset(Offset = "0x150")]
    [Tooltip("Направление распространения эффектов (на сцене выглядит, как белая стрелка)")]
    [SerializeField]
    public Vector3 EffectDirection;

    [Token(Token = "0x401113A")]
    [FieldOffset(Offset = "0x15C")]
    private EState _disabledState;

    [Token(Token = "0x401113B")]
    [FieldOffset(Offset = "0x160")]
    private bool _enabled;

    [Token(Token = "0x401113C")]
    [FieldOffset(Offset = "0x161")]
    private bool _instantUpdateRequired;

    [Token(Token = "0x401113D")]
    [FieldOffset(Offset = "0x162")]
    private bool _started;

    [Token(Token = "0x401113E")]
    [FieldOffset(Offset = "0x0")]
    private static int _updateCounter;

    [Token(Token = "0x401113F")]
    [FieldOffset(Offset = "0x168")]
    private LampStateMachine _stateMachine;

    [Token(Token = "0x4011140")]
    [FieldOffset(Offset = "0x170")]
    private LampSound _lampSound;

    [Token(Token = "0x4011141")]
    [FieldOffset(Offset = "0x178")]
    private LampLights _lampLights;

    [Token(Token = "0x4011142")]
    [FieldOffset(Offset = "0x180")]
    private CommandContainer _commandContainer;

    [Token(Token = "0x4011143")]
    [FieldOffset(Offset = "0x188")]
    [CompilerGenerated]
    private int UpdateIndex__BackingField;

    [Token(Token = "0x4011144")]
    [FieldOffset(Offset = "0x18C")]
    [CompilerGenerated]
    private bool IsIntensityChangeDisabled__BackingField;

    [Token(Token = "0x4011145")]
    [FieldOffset(Offset = "0x190")]
    [CompilerGenerated]
    private Action m_OnLampDestroy;

    [Token(Token = "0x1700356E")]
    public bool InstantUpdateRequired
    {
        [Token(Token = "0x6014747")]
        [Address(RVA = "0x1383F20", Offset = "0x1382920", VA = "0x181383F20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014747 token=0x6014747 RVA=0x1383F20"); }
    }

    [Token(Token = "0x1700356F")]
    public int UpdateIndex
    {
        [Token(Token = "0x6014748")]
        [Address(RVA = "0x1383F40", Offset = "0x1382940", VA = "0x181383F40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014748 nativeRVA=0x1383F40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.UpdateIndex__BackingField;
        }
        [Token(Token = "0x6014749")]
        [Address(RVA = "0x1383F50", Offset = "0x1382950", VA = "0x181383F50")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06014749 nativeRVA=0x1383F50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.UpdateIndex__BackingField = value;
        }
    }

    [Token(Token = "0x17003570")]
    public bool IsIntensityChangeDisabled
    {
        [Token(Token = "0x601474A")]
        [Address(RVA = "0x1383F60", Offset = "0x1382960", VA = "0x181383F60")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601474A nativeRVA=0x1383F60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsIntensityChangeDisabled__BackingField;
        }
        [Token(Token = "0x601474B")]
        [Address(RVA = "0x1383F70", Offset = "0x1382970", VA = "0x181383F70")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0601474B nativeRVA=0x1383F70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsIntensityChangeDisabled__BackingField = value;
        }
    }

    [Token(Token = "0x17003571")]
    public bool Enabled
    {
        [Token(Token = "0x601474F")]
        [Address(RVA = "0xFD2410", Offset = "0xFD0E10", VA = "0x180FD2410", Slot = "9")]
        get
        {
            // Reimplemented token=0x0601474F nativeRVA=0xFD2410.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._enabled;
        }
        [Token(Token = "0x6014750")]
        [Address(RVA = "0x1384760", Offset = "0x1383160", VA = "0x181384760", Slot = "10")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014750 token=0x6014750 RVA=0x1384760"); }
    }

    [Token(Token = "0x1400041C")]
    public event Action OnLampDestroy
    {
        [Token(Token = "0x601474C")]
        [Address(RVA = "0x1383F80", Offset = "0x1382980", VA = "0x181383F80")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601474C token=0x601474C RVA=0x1383F80"); }
        [Token(Token = "0x601474D")]
        [Address(RVA = "0x1384080", Offset = "0x1382A80", VA = "0x181384080")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601474D token=0x601474D RVA=0x1384080"); }
    }

    [Token(Token = "0x601474E")]
    [Address(RVA = "0x1384180", Offset = "0x1382B80", VA = "0x181384180")]
    public void TryToBlowUp(IExplosiveItem grenade, in Vector3 grenadePosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601474E token=0x601474E RVA=0x1384180");
    }

    [Token(Token = "0x6014751")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "11")]
    public void TurnOn()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014751 token=0x6014751 RVA=0x6C2000");
    }

    [Token(Token = "0x6014752")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    public void TurnOff()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014752 token=0x6014752 RVA=0x6C2000");
    }

    [Token(Token = "0x6014753")]
    [Address(RVA = "0x13847A0", Offset = "0x13831A0", VA = "0x1813847A0")]
    public void LogicalUpdate(float time, float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014753 token=0x6014753 RVA=0x13847A0");
    }

    [Token(Token = "0x6014754")]
    [Address(RVA = "0x1384800", Offset = "0x1383200", VA = "0x181384800")]
    public void VisualUpdate(float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014754 token=0x6014754 RVA=0x1384800");
    }

    [Token(Token = "0x6014755")]
    [Address(RVA = "0x1384830", Offset = "0x1383230", VA = "0x181384830", Slot = "8")]
    public override void Switch(EState switchTo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014755 token=0x6014755 RVA=0x1384830");
    }

    [Token(Token = "0x6014756")]
    [Address(RVA = "0x1384960", Offset = "0x1383360", VA = "0x181384960")]
    public void RaiseDestroyed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014756 token=0x6014756 RVA=0x1384960");
    }

    [Token(Token = "0x6014757")]
    [Address(RVA = "0x1384980", Offset = "0x1383380", VA = "0x181384980")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014757 token=0x6014757 RVA=0x1384980");
    }

    [Token(Token = "0x6014758")]
    [Address(RVA = "0x1384990", Offset = "0x1383390", VA = "0x181384990")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014758 token=0x6014758 RVA=0x1384990");
    }

    [Token(Token = "0x6014759")]
    [Address(RVA = "0x1384A30", Offset = "0x1383430", VA = "0x181384A30")]
    private bool TryToInit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014759 token=0x6014759 RVA=0x1384A30");
    }

    [Token(Token = "0x601475A")]
    [Address(RVA = "0x1384EA0", Offset = "0x13838A0", VA = "0x181384EA0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601475A token=0x601475A RVA=0x1384EA0");
    }

    [Token(Token = "0x601475B")]
    [Address(RVA = "0x1384FA0", Offset = "0x13839A0", VA = "0x181384FA0")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601475B token=0x601475B RVA=0x1384FA0");
    }

    [Token(Token = "0x601475C")]
    [Address(RVA = "0x1385020", Offset = "0x1383A20", VA = "0x181385020")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601475C token=0x601475C RVA=0x1385020");
    }

    [Token(Token = "0x601475D")]
    [Address(RVA = "0x13851C0", Offset = "0x1383BC0", VA = "0x1813851C0")]
    public LampController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601475D token=0x601475D RVA=0x13851C0");
    }
}
