// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

[Serializable]
[Token(Token = "0x2000663")]
public class BotGlobalLookData
{
    [Token(Token = "0x4002434")]
    [FieldOffset(Offset = "0x10")]
    [Comment("Время жизни точки до которой бот будет обращать внимание на нее при стандартном алгоритме осмотра.")]
    public float OLD_TIME_POINT;

    [Token(Token = "0x4002435")]
    [FieldOffset(Offset = "0x14")]
    [Comment("дельта через которую бот обновит точки в стандартном алгоритме куда ему смотреть")]
    public float WAIT_NEW_SENSOR;

    [Token(Token = "0x4002436")]
    [FieldOffset(Offset = "0x18")]
    [Comment("Дельта при которой бот может повернутся в другую сторону вдоль стены в стандартном алгоритме")]
    public float WAIT_NEW__LOOK_SENSOR;

    [Token(Token = "0x4002437")]
    [FieldOffset(Offset = "0x1C")]
    [Comment("Время просмотра одного направления, когда бот осматривает место.")]
    public float LOOK_AROUND_DELTA;

    [Token(Token = "0x4002438")]
    [FieldOffset(Offset = "0x20")]
    [Comment("Дистанция через на которую бот видит в листву")]
    public float MAX_VISION_GRASS_METERS;

    [Token(Token = "0x4002439")]
    [FieldOffset(Offset = "0x24")]
    [Comment("Коэфициент вспышки от оружия. Влияет на то как быстро бот заметит стрелявшего")]
    public float MAX_VISION_GRASS_METERS_FLARE;

    [Token(Token = "0x400243A")]
    [FieldOffset(Offset = "0x28")]
    [Comment("")]
    public float MAX_VISION_GRASS_METERS_OPT;

    [Token(Token = "0x400243B")]
    [FieldOffset(Offset = "0x2C")]
    [Comment("")]
    public float MAX_VISION_GRASS_METERS_FLARE_OPT;

    [Token(Token = "0x400243C")]
    [FieldOffset(Offset = "0x30")]
    [Comment("TODO фонарики")]
    public float LightOnVisionDistance;

    [Token(Token = "0x400243D")]
    [FieldOffset(Offset = "0x34")]
    [Comment("Дистанция выше которой объект считается дальеко")]
    public float FAR_DISTANCE;

    [Token(Token = "0x400243E")]
    [FieldOffset(Offset = "0x38")]
    [Comment("Дельта апдейта следущего времни на дальнем расстоянии")]
    public float FarDeltaTimeSec;

    [Token(Token = "0x400243F")]
    [FieldOffset(Offset = "0x3C")]
    [Comment("Дистанция выше которой объект считается на среднем расстоянии")]
    public float MIDDLE_DIST;

    [Token(Token = "0x4002440")]
    [FieldOffset(Offset = "0x40")]
    [Comment("Дельта апдейта следущего времни на среднем расстоянии")]
    public float MiddleDeltaTimeSec;

    [Token(Token = "0x4002441")]
    [FieldOffset(Offset = "0x44")]
    [Comment("Дельта апдейта следущего времни на близком расстоянии")]
    public float CloseDeltaTimeSec;

    [Token(Token = "0x4002442")]
    [FieldOffset(Offset = "0x48")]
    [Comment("Время при котором не сбрасывается набор видимости.")]
    public float POSIBLE_VISION_SPACE;

    [Token(Token = "0x4002443")]
    [FieldOffset(Offset = "0x4C")]
    [Comment("Скорость изменения шкалы видимости. 1= с течением времени >1 - быстрее, <1 - медленнее.")]
    public float VISIBILITY_CHANGE_SPEED;

    [Token(Token = "0x4002444")]
    [FieldOffset(Offset = "0x50")]
    [Comment("Скорость изменения шкалы видимости (только для уменьшения шкалы). 1= с течением времени >1 - быстрее, <1 - медленнее.")]
    public float VISIBILITY_CHANGE_DECREASE_SPEED;

    [Token(Token = "0x4002445")]
    [FieldOffset(Offset = "0x54")]
    [Comment(
        "Базовый коэфициент влияния рантайм эффектов(дым/ослепление итд) на общую скорость замечания. Крутить в случае необходимости различий влияния эффектов на конкретную роль. 1= с течением времени >1 - быстрее, <1 - медленнее."
    )]
    public float BASE_RUNTIME_EFFECT_K;

    [Token(Token = "0x4002446")]
    [FieldOffset(Offset = "0x58")]
    [Comment(
        "Максимальное значение коэфициента скорости изменения шкалы видимости при минимальной дистанции. Чем больше, тем быстрее будет увеличиваться шкала вблизи противника."
    )]
    public float MIN_DISTANCE_VISIBILITY_CHANGE_SPEED_K;

    [Token(Token = "0x4002447")]
    [FieldOffset(Offset = "0x5C")]
    [Comment(
        "Минимальное значение коэфициента скорости изменения шкалы видимости при максимальной дистанции. Чем больше, тем быстрее будет увеличиваться шкала вдали противника."
    )]
    public float MAX_DISTANCE_VISIBILITY_CHANGE_SPEED_K;

    [Token(Token = "0x4002448")]
    [FieldOffset(Offset = "0x60")]
    [Comment("После пропадания из видимости бот еще столько секуннд будет \"Видеть\" врага")]
    public float GOAL_TO_FULL_DISSAPEAR;

    [Token(Token = "0x4002449")]
    [FieldOffset(Offset = "0x64")]
    [Comment("После пропадания из видимости бот еще столько секуннд будет \"Видеть\" врага если мешает только зелень")]
    public float GOAL_TO_FULL_DISSAPEAR_GREEN;

    [Token(Token = "0x400244A")]
    [FieldOffset(Offset = "0x68")]
    [Comment("После пропадания из видимости бот еще столько секуннд сможет стрелять во врага")]
    public float GOAL_TO_FULL_DISSAPEAR_SHOOT;

    [Token(Token = "0x400244B")]
    [FieldOffset(Offset = "0x6C")]
    [Comment("Частота поиска новых тел")]
    public float BODY_DELTA_TIME_SEARCH_SEC;

    [Token(Token = "0x400244C")]
    [FieldOffset(Offset = "0x70")]
    [Comment("Период обновления цели в search ноде")]
    public float REFRESH_SEARCH_POINT_PERIOD;

    [Token(Token = "0x400244D")]
    [FieldOffset(Offset = "0x74")]
    [Comment("")]
    public float COME_TO_BODY_DIST;

    [Token(Token = "0x400244E")]
    [FieldOffset(Offset = "0x78")]
    [Comment("")]
    public float MARKSMAN_VISIBLE_DIST_COEF;

    [Token(Token = "0x400244F")]
    [FieldOffset(Offset = "0x7C")]
    [Comment("Дальности видимости с фонариком")]
    public float VISIBLE_DISNACE_WITH_LIGHT;

    [Token(Token = "0x4002450")]
    [FieldOffset(Offset = "0x80")]
    [Comment("Настолько дальше в метрах будет виден враг если у него включен фонарь.")]
    public float ENEMY_LIGHT_ADD;

    [Token(Token = "0x4002451")]
    [FieldOffset(Offset = "0x84")]
    [Comment("Если дальность зрения бота меньше Х то начинает действовать параметр ENEMY_LIGHT_COEF")]
    public float ENEMY_LIGHT_START_DIST;

    [Token(Token = "0x4002452")]
    [FieldOffset(Offset = "0x88")]
    [Comment("Если точка на которую смотрит бот ближе чем Х. Он может будет игрорить стены")]
    public float DIST_NOT_TO_IGNORE_WALL;

    [Token(Token = "0x4002453")]
    [FieldOffset(Offset = "0x8C")]
    [Comment("Если стена ближе чем Х то бот будет смотреть по ходу движения когда идет к подозрительной точке.")]
    public float DIST_CHECK_WALL;

    [Token(Token = "0x4002454")]
    [FieldOffset(Offset = "0x90")]
    [Comment("Если небыло никаких других точек интереса, то бот будет смотреть на последнюю точку где они видел своего врага")]
    public float LOOK_LAST_POSENEMY_IF_NO_DANGER_SEC;

    [Token(Token = "0x4002455")]
    [FieldOffset(Offset = "0x94")]
    [Comment("")]
    public float MIN_LOOK_AROUD_TIME;

    [Token(Token = "0x4002456")]
    [FieldOffset(Offset = "0x98")]
    [Comment("")]
    public bool LOOK_THROUGH_GRASS;

    [Token(Token = "0x4002457")]
    [FieldOffset(Offset = "0x9C")]
    [Comment(
        "Если расстояние между первой точкой попадания в лист и обратной точкой попадания в листу меньше чем Х то бот видит. Работает только при Х > 0"
    )]
    public float LOOK_THROUGH_GRASS_DIST_METERS;

    [Token(Token = "0x4002458")]
    [FieldOffset(Offset = "0xA0")]
    [Comment("Меньше скольки секунд  последний раз был замечен бот что бы сработл коэфициент ускоренного замечания")]
    public float SEC_REPEATED_SEEN;

    [Token(Token = "0x4002459")]
    [FieldOffset(Offset = "0xA8")]
    [Comment("")]
    public double DIST_SQRT_REPEATED_SEEN;

    [Token(Token = "0x400245A")]
    [FieldOffset(Offset = "0xB0")]
    [Comment("Меньше скольки метров относительно своей старой точки долежн быть бот что бы сработл коэфициент ускоренного замечания")]
    public double DIST_REPEATED_SEEN;

    [Token(Token = "0x400245B")]
    [FieldOffset(Offset = "0xB8")]
    [Comment("Коэфициент на сколько быстрее увидет бот при условии DIST_REPEATED_SEEN и SEC_REPEATED_SEEN больше - быстрее. 1==Также")]
    public float COEF_REPEATED_SEEN;

    [Token(Token = "0x400245C")]
    [FieldOffset(Offset = "0xBC")]
    [Comment("Если враг дальеш чем Х метров то будет учитываться эта дистанця")]
    public float MAX_DIST_CLAMP_TO_SEEN_SPEED;

    [Token(Token = "0x400245D")]
    [FieldOffset(Offset = "0xC0")]
    [Comment(" Если дальность видимости бот меньше Х вкл ПНВ")]
    public float NIGHT_VISION_ON;

    [Token(Token = "0x400245E")]
    [FieldOffset(Offset = "0xC4")]
    [Comment("   Если дальность видимости бот больше Х выкл ПНВ")]
    public float NIGHT_VISION_OFF;

    [Token(Token = "0x400245F")]
    [FieldOffset(Offset = "0xC8")]
    [Comment(" При включенном ПНВ бот видит на Х метров")]
    public float NIGHT_VISION_DIST;

    [Token(Token = "0x4002460")]
    [FieldOffset(Offset = "0xCC")]
    [Comment("Бот никогда не прячет ПНВ в подсумок и не снимает шлемы с пнв")]
    public bool NEVER_HIDE_NIGHT_VISION;

    [Token(Token = "0x4002461")]
    [FieldOffset(Offset = "0xD0")]
    [Comment("Угл видимости когда включен фонарик")]
    public float VISIBLE_ANG_LIGHT;

    [Token(Token = "0x4002462")]
    [FieldOffset(Offset = "0xD4")]
    [Comment("Угл видимости когда включен ПНВ")]
    public float VISIBLE_ANG_NIGHTVISION;

    [Token(Token = "0x4002463")]
    [FieldOffset(Offset = "0xD8")]
    [Comment("если расстояние между игроками меньше Х то трава и листва игноряться на уровне Слоёв. ")]
    public float NO_GREEN_DIST;

    [Token(Token = "0x4002464")]
    [FieldOffset(Offset = "0xDC")]
    [Comment("если расстояние между игроками меньше Х то трава игноряться на уровне Слоёв. ")]
    public float NO_GRASS_DIST;

    [Token(Token = "0x4002465")]
    [FieldOffset(Offset = "0xE0")]
    [Comment("Коэфициент применяемый к скорости замечания если бот находится внутри куста")]
    public float INSIDE_BUSH_COEF;

    [Token(Token = "0x4002466")]
    [FieldOffset(Offset = "0xE4")]
    [Comment("какую кривую использовать для дальности зрения по времени суток")]
    public bool SELF_NIGHTVISION;

    [Token(Token = "0x4002467")]
    [FieldOffset(Offset = "0xE5")]
    [Comment("Видимость 360")]
    public bool FULL_SECTOR_VIEW;

    [Token(Token = "0x4002468")]
    [FieldOffset(Offset = "0xE8")]
    [Comment("Видимость 360 Дистанция ограничения")]
    public double FULL_SECTOR_VIEW_DIST;

    [Token(Token = "0x4002469")]
    [FieldOffset(Offset = "0xF0")]
    [Comment("Сколько секунд после попадния во себя будет иметь возможность смотреть через зелень")]
    public float LOOK_THROUGH_PERIOD_BY_HIT;

    [Token(Token = "0x400246A")]
    [FieldOffset(Offset = "0xF4")]
    public bool CHECK_HEAD_ANY_DIST;

    [Token(Token = "0x400246B")]
    [FieldOffset(Offset = "0xF5")]
    public bool MIDDLE_DIST_CAN_SHOOT_HEAD;

    [Token(Token = "0x400246C")]
    [FieldOffset(Offset = "0xF6")]
    [Comment("Может ли использовать фонарик")]
    public bool CAN_USE_LIGHT;

    [Token(Token = "0x400246D")]
    [FieldOffset(Offset = "0xF8")]
    [Comment("Множитель дистанции видимости при самом сильном дожде")]
    public float RAIN_DEBUFF_MAXVISIBILITY_MULTIPLYER;

    [Token(Token = "0x400246E")]
    [FieldOffset(Offset = "0xFC")]
    [Comment("Множитель дистанции видимости при самом сильном тумане")]
    public float FOG_DEBUFF_MAXVISIBILITY_MULTIPLYER;

    [Token(Token = "0x400246F")]
    [FieldOffset(Offset = "0x100")]
    [Comment("Множитель задержки распознавания при самом сильном дожде")]
    public float RAIN_DEBUFF_SEENCOEFF_MULTIPLYER;

    [Token(Token = "0x4002470")]
    [FieldOffset(Offset = "0x104")]
    [Comment("Множитель задержки распознавания при самом сильном тумане")]
    public float FOG_DEBUFF_SEENCOEFF_MULTIPLYER;

    [Token(Token = "0x4002471")]
    [FieldOffset(Offset = "0x108")]
    [Comment("В качестве файр порта всегда будут использованны глаза бота а не ствол оружия (локально и на сервере)")]
    public bool SHOOT_FROM_EYES;

    [Token(Token = "0x4002472")]
    [FieldOffset(Offset = "0x10C")]
    public float ANGLE_FOR_GETUP;

    [Token(Token = "0x4002473")]
    [FieldOffset(Offset = "0x110")]
    [Comment("видимость ниже которой после применения кривой видимост, видимость падать не будет")]
    public float MINIMUM_VISIBLE_DIST;

    [Token(Token = "0x4002474")]
    [FieldOffset(Offset = "0x114")]
    [Comment("Шанс на точ то бот будет использовать стробоскоп")]
    public float CAN_USE_STRIBOSCOPE;

    [Token(Token = "0x4002475")]
    [FieldOffset(Offset = "0x118")]
    [Comment("Сколько времени наблюдать за врагом если он есть при стандартном зррении")]
    public float LOOK_TO_ENEMY_TIME;

    [Token(Token = "0x4002476")]
    [FieldOffset(Offset = "0x11C")]
    [Comment(
        "Чем больше значение, тем быстрее будет проявляться на коэфициент угла по мере увеличения дистанции. Диапазон имеет смысл от 1 до 200. Есть матмодель."
    )]
    public float ANGLE_VISION_COEF_FILTER;

    [Token(Token = "0x4002477")]
    [FieldOffset(Offset = "0x120")]
    [Comment("Скорость поворота головы во время процесса замечания цели")]
    public float HEAD_ROTATE_SPEED;

    [Token(Token = "0x4002478")]
    [FieldOffset(Offset = "0x124")]
    [Comment("Уровень видимости для старта поворота головы на наиболее замечаемую цель")]
    public float VISIBILITY_LEVEL_TO_TURN_HEAD;

    [Token(Token = "0x4002479")]
    [FieldOffset(Offset = "0x128")]
    [Comment("Сколько секунд бот будет смотреть на врага в ноде аттак мувинг после потери прямого контакта")]
    public float ATTCK_MOVING_LOOK_TO_ENEMY;

    [Token(Token = "0x60030A9")]
    [Address(RVA = "0x1BBEEE0", Offset = "0x1BBD8E0", VA = "0x181BBEEE0")]
    public BotGlobalLookData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030A9 token=0x60030A9 RVA=0x1BBEEE0");
    }

    [Token(Token = "0x60030AA")]
    [Address(RVA = "0x1BBF110", Offset = "0x1BBDB10", VA = "0x181BBF110")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030AA token=0x60030AA RVA=0x1BBF110");
    }
}
