using UnityEngine;
using Zorro.Core;

public class OrbThatMakesYouSleepy : MonoBehaviour
{
	public Transform orb;

	public float maxDistance;

	public float minDrowsyPerSecond;

	public float maxDrowsyPerSecond;

	public float minDrowsyPerTick;

	public float maxDrowsyPerTick;

	public ParticleSystem particle;

	public Animator anim;

	public float animSpeed = 1f;

	public ParticleSystem ambientParticles;

	public FakeItem fakeBerry;

	private Plane[] planes = new Plane[6];

	private void Start()
	{
		anim.speed = animSpeed;
	}

	public void Tick()
	{
		if (RunSettings.GetValue(RunSettings.SETTINGTYPE.Hazard_NapberryHypno) != 0)
		{
			UpdateHypnosis();
		}
	}

	private void LateUpdate()
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)fakeBerry != (Object)null && ((Component)fakeBerry).gameObject.activeInHierarchy)
		{
			anim.speed = animSpeed;
			((Component)ambientParticles).gameObject.SetActive(true);
			((Component)fakeBerry).transform.localPosition = new Vector3(-0.013f, -0.22f, 0.008f);
			((Component)fakeBerry).transform.localEulerAngles = Vector3.zero;
		}
		else
		{
			anim.speed = 0f;
			((Component)ambientParticles).gameObject.SetActive(false);
		}
	}

	private void DebugHypnosis()
	{
		UpdateHypnosis(debug: true);
	}

	private void UpdateHypnosis(bool debug = false)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		if (((Behaviour)this).enabled && Object.op_Implicit((Object)(object)fakeBerry) && ((Component)fakeBerry).gameObject.activeInHierarchy && ClassExtensionsMethods.UnityObjectExists<Character>(Character.localCharacter) && Character.localCharacter.data.fullyConscious)
		{
			Vector3 val = Character.localCharacter.Center - ((Component)orb).transform.position;
			if (!(val.magnitude > maxDistance) && GeometryUtility.TestPlanesAABB(GeometryUtility.CalculateFrustumPlanes(MainCamera.instance.cam), new Bounds(((Component)orb).transform.position, Vector3.one * 0.5f)))
			{
				RaycastHit val2 = HelperFunctions.LineCheck(((Component)orb).transform.position, ((Component)MainCamera.instance.cam).transform.position, HelperFunctions.LayerType.AllPhysical, 0f, (QueryTriggerInteraction)1);
				Collider collider = val2.collider;
				_ = (Object)(object)collider == (Object)null;
				_ = (Object)(object)((Component)collider).gameObject.GetComponentInParent<Character>() == (Object)(object)Character.localCharacter;
				float num = Vector3.Angle(-((Component)MainCamera.instance.cam).transform.forward, val);
				float num2 = Mathf.InverseLerp(maxDistance, 2f, val.magnitude);
				float num3 = Mathf.Lerp(10f, 110f, num2);
				float num4 = Mathf.InverseLerp(num3, num3 / 2f, num);
				float amount = Mathf.Lerp(minDrowsyPerTick, maxDrowsyPerTick, Mathf.Min(num2, num4));
				Character.localCharacter.refs.afflictions.AddStatus(CharacterAfflictions.STATUSTYPE.Drowsy, amount);
				particle.Play();
			}
		}
	}
}
