using UnityEngine;

public class FootStepPlayer : MonoBehaviour
{
	private Character character;

	public LayerMask floorLayer;

	public StepSoundCollection surfaceLookup;

	private int doStep;

	private bool t;

	public Material beachSand;

	public Material beachRock;

	public Material desertSand;

	public Material[] jungleGrass;

	public Material jungleRock;

	public Material iceSnow;

	public Material iceRock;

	public Material volcanoRock;

	public Material[] metal;

	public Material[] wood;

	private RaycastHit hit;

	public GameObject onGround;

	public GameObject offGround;

	public AmbienceAudio ambience;

	public AudioSource audioSourceOverride;

	private bool bingBongRoom;

	private float timer;

	private void Start()
	{
		character = ((Component)((Component)this).transform.root).GetComponent<Character>();
	}

	private void Update()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		doStep = 0;
		foreach (Transform item in ((Component)this).transform)
		{
			if (((Component)item).gameObject.activeSelf)
			{
				doStep++;
			}
		}
		if (doStep == 0)
		{
			t = false;
		}
		if (doStep > 0 && !t)
		{
			PlayStep();
		}
		if (character.data.sinceGrounded <= 0f && !onGround.active)
		{
			onGround.SetActive(true);
			offGround.SetActive(false);
			PlayStep();
		}
		if (character.data.sinceGrounded > 0.25f && !offGround.active)
		{
			offGround.SetActive(true);
			onGround.SetActive(false);
			PlayStep();
		}
		if (bingBongRoom)
		{
			timer += Time.deltaTime;
			if (timer > 4f)
			{
				((Component)ambience.bingBongStatue).gameObject.SetActive(true);
			}
		}
	}

	private void PlayStep()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0587: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0428: Unknown result type (might be due to invalid IL or missing references)
		//IL_0561: Unknown result type (might be due to invalid IL or missing references)
		//IL_048a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0528: Unknown result type (might be due to invalid IL or missing references)
		if (character.data.isInWater)
		{
			surfaceLookup.PlayStep(((Component)this).transform.position, 10, audioSourceOverride);
			t = true;
			return;
		}
		if (Physics.Linecast(((Component)this).transform.position, ((Component)this).transform.position + Vector3.down * 100f, ref hit, LayerMask.op_Implicit(floorLayer)))
		{
			MeshRenderer component = ((Component)hit.collider).GetComponent<MeshRenderer>();
			if (((Object)hit.collider).name == "BigRoom")
			{
				bingBongRoom = true;
			}
			if (Object.op_Implicit((Object)(object)component))
			{
				if (((Object)((Renderer)component).material).name == ((Object)beachSand).name + " (Instance)")
				{
					surfaceLookup.PlayStep(((Component)this).transform.position, 1, audioSourceOverride);
					t = true;
					return;
				}
				if (((Object)((Renderer)component).material).name == ((Object)beachRock).name + " (Instance)")
				{
					surfaceLookup.PlayStep(((Component)this).transform.position, 2, audioSourceOverride);
					t = true;
					return;
				}
				if (((Object)((Renderer)component).material).name == ((Object)desertSand).name + " (Instance)")
				{
					surfaceLookup.PlayStep(((Component)this).transform.position, 1, audioSourceOverride);
					t = true;
					return;
				}
				if (((Object)((Renderer)component).material).name == ((Object)desertSand).name)
				{
					surfaceLookup.PlayStep(((Component)this).transform.position, 1, audioSourceOverride);
					t = true;
					return;
				}
				Material[] array = jungleGrass;
				foreach (Material val in array)
				{
					if (((Object)((Renderer)component).material).name == ((Object)val).name + " (Instance)")
					{
						if (!t)
						{
							surfaceLookup.PlayStep(((Component)this).transform.position, 3, audioSourceOverride);
						}
						t = true;
					}
				}
				if (((Object)((Renderer)component).material).name == ((Object)jungleRock).name + " (Instance)")
				{
					surfaceLookup.PlayStep(((Component)this).transform.position, 4, audioSourceOverride);
					t = true;
					return;
				}
				if (((Object)((Renderer)component).material).name == ((Object)iceRock).name + " (Instance)")
				{
					if (Object.op_Implicit((Object)(object)ambience))
					{
						ambience.naturelessTerrain = 30f;
					}
					surfaceLookup.PlayStep(((Component)this).transform.position, 5, audioSourceOverride);
					t = true;
					return;
				}
				if (((Object)((Renderer)component).material).name == ((Object)iceSnow).name + " (Instance)")
				{
					if (Object.op_Implicit((Object)(object)ambience))
					{
						ambience.naturelessTerrain = 30f;
					}
					surfaceLookup.PlayStep(((Component)this).transform.position, 6, audioSourceOverride);
					t = true;
					return;
				}
				if (((Object)((Renderer)component).material).name == ((Object)volcanoRock).name + " (Instance)")
				{
					if (Object.op_Implicit((Object)(object)ambience))
					{
						ambience.naturelessTerrain = 30f;
						ambience._volcanoTime = 10f;
					}
					surfaceLookup.PlayStep(((Component)this).transform.position, 9, audioSourceOverride);
					t = true;
					return;
				}
				array = metal;
				foreach (Material val2 in array)
				{
					if (((Object)((Renderer)component).material).name == ((Object)val2).name + " (Instance)")
					{
						if (!t)
						{
							surfaceLookup.PlayStep(((Component)this).transform.position, 7, audioSourceOverride);
						}
						t = true;
					}
				}
				array = wood;
				foreach (Material val3 in array)
				{
					if (((Object)((Renderer)component).material).name == ((Object)val3).name)
					{
						if (!t)
						{
							surfaceLookup.PlayStep(((Component)this).transform.position, 8, audioSourceOverride);
						}
						t = true;
					}
					if (((Object)((Renderer)component).material).name == ((Object)val3).name + " (Instance)")
					{
						if (!t)
						{
							surfaceLookup.PlayStep(((Component)this).transform.position, 8, audioSourceOverride);
						}
						t = true;
					}
					if (((Object)((Renderer)component).material).name == ((Object)val3).name + " (Instance) (Instance)")
					{
						if (!t)
						{
							surfaceLookup.PlayStep(((Component)this).transform.position, 8, audioSourceOverride);
						}
						t = true;
					}
				}
				if (!t)
				{
					surfaceLookup.PlayStep(((Component)this).transform.position, 0, audioSourceOverride);
					t = true;
				}
			}
			else
			{
				surfaceLookup.PlayStep(((Component)this).transform.position, 0, audioSourceOverride);
				t = true;
			}
		}
		else
		{
			surfaceLookup.PlayStep(((Component)this).transform.position, 0, audioSourceOverride);
			t = true;
		}
		t = true;
	}
}
