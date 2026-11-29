using Unity.Mathematics;
using UnityEngine;
using Zorro.Core;

public class AmbienceAudio : MonoBehaviour
{
	private static readonly int Natureless = Animator.StringToHash("Natureless");

	private static readonly int Tomb = Animator.StringToHash("Tomb");

	private static readonly int Volcano = Animator.StringToHash("Volcano");

	private static readonly int Height = Animator.StringToHash("Height");

	private static readonly int Time1 = Animator.StringToHash("Time");

	private static readonly int Desert = Animator.StringToHash("Desert");

	public float obstruction;

	private float coverage;

	public bool ceiling;

	public bool inTomb;

	public LayerMask layer;

	private RaycastHit hit;

	public AudioReverbZone reverb;

	private DayNightManager dayNight;

	private Animator ambienceVolumes;

	private int t;

	public AudioSource stingerSource;

	public AudioClip[] startStinger;

	public AudioClip[] sunRiseStinger;

	public AudioClip[] sunSetStinger;

	public AudioClip[] nightStinger;

	public bool volcano;

	private GameObject _volcanoObj;

	private CitadelAmbience _citadelAmbience;

	public float _volcanoTime;

	public float _citadelTime;

	public float naturelessTerrain;

	public AudioSource mainMusic;

	public AudioClip climbStingerBeach;

	private bool playedBeach;

	public AudioClip climbStingerTropics;

	public AudioClip climbStingerRoots;

	private bool playedTropicsOrRoots;

	public AudioClip climbStingerAlpine;

	private bool playedAlpineOrMesa;

	public AudioClip climbStingerMesa;

	public AudioClip climbStingerCaldera;

	public AudioClip climbStingerGloom;

	private bool playedCalderaOrGloom;

	public AudioClip climbStingerKiln;

	public AudioClip climbStingerCitadel;

	public AudioClip climbStingerNadir;

	private bool playedKiln;

	private bool playedNadir;

	public AudioClip climbStingerPeak;

	private bool playedPeak;

	public AudioClip tombClimb;

	public AudioSource bingBongStatue;

	private float priorityMusicTimer;

	public float beachStingerZ;

	public float tropicsStingerZ;

	public float alpineStingerZ;

	public float calderaStingerZ;

	public float kilnStingerY;

	public float nadirStingerY;

	public float peaksTingerZ;

	public Transform voice;

	public AudioReverbFilter reverbFilter;

	public AudioEchoFilter echoFilter;

	public AudioLowPassFilter lowPassFilter;

	private float inKiln;

	private bool tropicsSunTime1;

	private bool tropicsSunTime2;

	public AudioClip tropicsSunrise;

	public AudioClip tropicsSunset;

	public AudioClip rootsSunrise;

	public AudioClip rootsSunset;

	private bool alpineSunTime1;

	private bool alpineSunTime2;

	public AudioClip alpineSunrise;

	public AudioClip alpineSunset;

	public AudioClip desertSunrise;

	public AudioClip desertSunset;

	private bool playedTomb;

	private Character character;

	private int ANIM_NATURELESS = Animator.StringToHash("Natureless");

	private int ANIM_TOMB = Animator.StringToHash("Tomb");

	private int ANIM_VOLCANO = Animator.StringToHash("Volcano");

	private int ANIM_HEIGHT = Animator.StringToHash("Height");

	private int ANIM_TIME = Animator.StringToHash("Time");

	private int ANIM_DESERT = Animator.StringToHash("Desert");

	private int ANIM_CITADEL = Animator.StringToHash("Citadel");

	private void Start()
	{
		ambienceVolumes = ((Component)this).GetComponent<Animator>();
		dayNight = Object.FindAnyObjectByType<DayNightManager>();
		character = ((Component)this).GetComponentInParent<Character>();
		stingerSource.clip = startStinger[Random.Range(0, startStinger.Length)];
		stingerSource.Play();
		_volcanoObj = GameObject.Find("VolcanoModel");
		_citadelAmbience = CitadelAmbience.instance;
		if (Object.op_Implicit((Object)(object)GameObject.Find("Airport")))
		{
			((Component)this).gameObject.SetActive(false);
			if (Object.op_Implicit((Object)(object)voice))
			{
				((Behaviour)reverbFilter).enabled = false;
				((Behaviour)echoFilter).enabled = false;
				((Behaviour)lowPassFilter).enabled = false;
			}
		}
	}

	private void Update()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b46: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0479: Unknown result type (might be due to invalid IL or missing references)
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_074e: Unknown result type (might be due to invalid IL or missing references)
		//IL_068c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07af: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0403: Unknown result type (might be due to invalid IL or missing references)
		//IL_0810: Unknown result type (might be due to invalid IL or missing references)
		//IL_056f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0871: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0976: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a29: Unknown result type (might be due to invalid IL or missing references)
		if (character.inAirport)
		{
			return;
		}
		Vector3 center = Character.observedCharacter.Center;
		naturelessTerrain -= 6f * Time.deltaTime;
		ambienceVolumes.SetBool(ANIM_NATURELESS, naturelessTerrain > 0f);
		ambienceVolumes.SetBool(ANIM_TOMB, inTomb);
		try
		{
			float num = math.saturate(LightVolume.Instance().SamplePositionAlpha(center, false));
			num = math.saturate(1f - math.remap(0f, 0.3f, 0f, 1f, num));
			int room = (int)math.remap(0f, 1f, -4000f, -100f, num);
			reverb.room = room;
		}
		catch
		{
		}
		if (Object.op_Implicit((Object)(object)_volcanoObj))
		{
			_volcanoTime -= Time.deltaTime;
			if (_volcanoTime <= 0f)
			{
				volcano = false;
				_volcanoTime = 0f;
				((Behaviour)reverb).enabled = true;
			}
			if (_volcanoTime > 0f)
			{
				volcano = true;
				((Behaviour)reverb).enabled = false;
			}
			if (Vector3.Distance(center, _volcanoObj.transform.position) < 200f)
			{
				_volcanoTime = 10f;
			}
			ambienceVolumes.SetBool(ANIM_VOLCANO, volcano);
		}
		if (Object.op_Implicit((Object)(object)Singleton<MapHandler>.Instance) && Singleton<MapHandler>.Instance.inNadir)
		{
			ambienceVolumes.SetBool(ANIM_NATURELESS, true);
			ambienceVolumes.SetBool(ANIM_CITADEL, true);
		}
		else
		{
			ambienceVolumes.SetBool(ANIM_CITADEL, false);
			if (Object.op_Implicit((Object)(object)_citadelAmbience))
			{
				if (Vector3.Distance(center, ((Component)_citadelAmbience).transform.position) < 220f)
				{
					ambienceVolumes.SetBool(ANIM_NATURELESS, true);
					ambienceVolumes.SetBool(ANIM_CITADEL, true);
				}
				else
				{
					ambienceVolumes.SetBool(ANIM_CITADEL, false);
				}
			}
		}
		if (Object.op_Implicit((Object)(object)ambienceVolumes) && Object.op_Implicit((Object)(object)dayNight))
		{
			ambienceVolumes.SetFloat(ANIM_HEIGHT, center.y);
			ambienceVolumes.SetFloat(ANIM_TIME, dayNight.timeOfDay);
			if (center.z > alpineStingerZ - 500f && !alpineSunTime1 && Singleton<MapHandler>.Instance.BiomeIsPresent(Biome.BiomeType.Mesa))
			{
				ambienceVolumes.SetBool(ANIM_DESERT, true);
			}
			if (!inTomb)
			{
				if (dayNight.timeOfDay > 5.5f && dayNight.timeOfDay < 6.5f && t != 1)
				{
					t = 1;
					stingerSource.clip = sunRiseStinger[Random.Range(0, sunRiseStinger.Length)];
					if (center.z > tropicsStingerZ - 500f && !tropicsSunTime2)
					{
						if (Singleton<MapHandler>.Instance.BiomeIsPresent(Biome.BiomeType.Tropics))
						{
							stingerSource.clip = tropicsSunrise;
						}
						else if (Singleton<MapHandler>.Instance.BiomeIsPresent(Biome.BiomeType.Roots))
						{
							stingerSource.clip = rootsSunrise;
						}
						if (priorityMusicTimer <= 0f)
						{
							tropicsSunTime2 = true;
						}
					}
					if (center.z > alpineStingerZ - 500f && !alpineSunTime2)
					{
						if (Singleton<MapHandler>.Instance.BiomeIsPresent(Biome.BiomeType.Alpine))
						{
							stingerSource.clip = alpineSunrise;
						}
						else if (Singleton<MapHandler>.Instance.BiomeIsPresent(Biome.BiomeType.Mesa))
						{
							stingerSource.clip = desertSunrise;
						}
						if (priorityMusicTimer <= 0f)
						{
							alpineSunTime2 = true;
						}
					}
					if (!volcano && center.z < calderaStingerZ)
					{
						stingerSource.Play();
					}
				}
				if (dayNight.timeOfDay > 19.5f && dayNight.timeOfDay < 20f && t != 2)
				{
					t = 2;
					stingerSource.clip = sunSetStinger[Random.Range(0, sunSetStinger.Length)];
					if (center.z > tropicsStingerZ - 500f && !tropicsSunTime1)
					{
						if (Singleton<MapHandler>.Instance.BiomeIsPresent(Biome.BiomeType.Tropics))
						{
							stingerSource.clip = tropicsSunset;
						}
						else if (Singleton<MapHandler>.Instance.BiomeIsPresent(Biome.BiomeType.Roots))
						{
							stingerSource.clip = rootsSunset;
						}
						if (priorityMusicTimer <= 0f)
						{
							tropicsSunTime1 = true;
						}
					}
					if (center.z > alpineStingerZ - 500f && !alpineSunTime1)
					{
						if (Singleton<MapHandler>.Instance.BiomeIsPresent(Biome.BiomeType.Alpine))
						{
							stingerSource.clip = alpineSunset;
						}
						else if (Singleton<MapHandler>.Instance.BiomeIsPresent(Biome.BiomeType.Mesa))
						{
							stingerSource.clip = desertSunset;
						}
						ambienceVolumes.SetBool(ANIM_DESERT, true);
						if (priorityMusicTimer <= 0f)
						{
							alpineSunTime1 = true;
						}
					}
					if (!volcano && center.z < calderaStingerZ)
					{
						stingerSource.Play();
					}
				}
				if (dayNight.timeOfDay > 21.2f && dayNight.timeOfDay < 26f && t != 3)
				{
					t = 3;
					stingerSource.clip = nightStinger[Random.Range(0, nightStinger.Length)];
					if (!volcano && center.z < calderaStingerZ)
					{
						stingerSource.Play();
					}
				}
			}
		}
		priorityMusicTimer -= Time.deltaTime;
		CharacterData data = character.data;
		if (data.sinceDead > 0.5f && !Character.localCharacter.warping && !data.passedOut && !data.dead && !data.fullyPassedOut && !inTomb)
		{
			if (Object.op_Implicit((Object)(object)Singleton<MapHandler>.Instance) && Singleton<MapHandler>.Instance.inNadir)
			{
				inKiln = 0f;
				if (center.y > nadirStingerY && !playedNadir && Singleton<MapHandler>.Instance.inNadir)
				{
					mainMusic.volume = 0.75f;
					playedNadir = true;
					mainMusic.clip = climbStingerNadir;
					mainMusic.Play();
					priorityMusicTimer = 120f;
				}
			}
			else
			{
				if (center.z > beachStingerZ && !playedBeach)
				{
					playedBeach = true;
					mainMusic.clip = climbStingerBeach;
					mainMusic.volume = 0.35f;
					mainMusic.Play();
					priorityMusicTimer = 120f;
				}
				if (center.z > tropicsStingerZ && !playedTropicsOrRoots && Singleton<MapHandler>.Instance.BiomeIsPresent(Biome.BiomeType.Tropics))
				{
					playedTropicsOrRoots = true;
					mainMusic.clip = climbStingerTropics;
					mainMusic.volume = 0.5f;
					mainMusic.Play();
					priorityMusicTimer = 120f;
				}
				if (center.z > tropicsStingerZ && !playedTropicsOrRoots && Singleton<MapHandler>.Instance.BiomeIsPresent(Biome.BiomeType.Roots))
				{
					playedTropicsOrRoots = true;
					mainMusic.clip = climbStingerRoots;
					mainMusic.volume = 0.5f;
					mainMusic.Play();
					priorityMusicTimer = 120f;
				}
				if (center.z > alpineStingerZ && !playedAlpineOrMesa && Singleton<MapHandler>.Instance.BiomeIsPresent(Biome.BiomeType.Alpine))
				{
					mainMusic.volume = 0.4f;
					playedAlpineOrMesa = true;
					mainMusic.clip = climbStingerAlpine;
					mainMusic.Play();
					priorityMusicTimer = 120f;
				}
				if (center.z > alpineStingerZ && !playedAlpineOrMesa && Singleton<MapHandler>.Instance.BiomeIsPresent(Biome.BiomeType.Mesa))
				{
					mainMusic.volume = 0.4f;
					playedAlpineOrMesa = true;
					mainMusic.clip = climbStingerMesa;
					mainMusic.Play();
					priorityMusicTimer = 120f;
				}
				if (center.z > calderaStingerZ && !playedCalderaOrGloom)
				{
					if (!Object.op_Implicit((Object)(object)_volcanoObj))
					{
						_volcanoObj = GameObject.Find("VolcanoModel");
					}
					mainMusic.volume = 0.75f;
					playedCalderaOrGloom = true;
					if (Singleton<MapHandler>.Instance.BiomeIsPresent(Biome.BiomeType.Swamp))
					{
						mainMusic.clip = climbStingerGloom;
					}
					else if (Singleton<MapHandler>.Instance.BiomeIsPresent(Biome.BiomeType.Volcano))
					{
						mainMusic.clip = climbStingerCaldera;
					}
					mainMusic.Play();
					priorityMusicTimer = 120f;
				}
				if (center.y > kilnStingerY && !playedKiln)
				{
					inKiln -= Time.deltaTime;
					if (inKiln < -2f)
					{
						mainMusic.volume = 0.6f;
						playedKiln = true;
						if (Singleton<MapHandler>.Instance.BiomeIsPresent(Biome.BiomeType.Swamp))
						{
							mainMusic.clip = climbStingerCitadel;
						}
						else if (Singleton<MapHandler>.Instance.BiomeIsPresent(Biome.BiomeType.Volcano))
						{
							mainMusic.clip = climbStingerKiln;
						}
						mainMusic.Play();
						priorityMusicTimer = 120f;
					}
				}
				else
				{
					inKiln = 0f;
				}
				if (center.z > peaksTingerZ && !playedPeak)
				{
					mainMusic.volume = 1f;
					playedPeak = true;
					mainMusic.clip = climbStingerPeak;
					mainMusic.Play();
					priorityMusicTimer = 120f;
				}
			}
		}
		else
		{
			stingerSource.volume = Mathf.Lerp(stingerSource.volume, 0f, 0.05f);
			mainMusic.volume = Mathf.Lerp(mainMusic.volume, 0f, 0.05f);
		}
		if (priorityMusicTimer > 0f)
		{
			stingerSource.volume = Mathf.Lerp(stingerSource.volume, 0f, 0.05f);
		}
		if (priorityMusicTimer <= 0f)
		{
			stingerSource.volume = Mathf.Lerp(stingerSource.volume, 0.35f, 0.05f);
			priorityMusicTimer = 0f;
		}
		if (inTomb)
		{
			if (center.z > 700f && !playedTomb)
			{
				playedTomb = true;
				mainMusic.clip = tombClimb;
				mainMusic.Play();
			}
			mainMusic.volume = 0.5f;
		}
		if (center.y > 450f)
		{
			inTomb = false;
		}
	}
}
