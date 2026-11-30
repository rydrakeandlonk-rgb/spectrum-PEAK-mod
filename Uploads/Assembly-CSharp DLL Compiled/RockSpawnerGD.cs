using System.Collections.Generic;
using UnityEngine;
using pworld.Scripts.Extensions;

public class RockSpawnerGD : MonoBehaviour
{
	public Vector2 colliderScale;

	public SpawnObject[] objectsToSpawn;

	public List<GameObject> spawnedObjects;

	public List<SpawnObject> deck;

	public Vector2 castShape;

	public BoxCollider shape;

	public float yBias;

	[Range(1f, 99f)]
	public int layerCount;

	public void createDeck()
	{
		deck.Clear();
		for (int i = 0; i < objectsToSpawn.Length; i++)
		{
			for (int j = 0; j < objectsToSpawn[i].maxCount; j++)
			{
				deck.Add(objectsToSpawn[i]);
			}
		}
		shuffleDeck();
	}

	public void shuffleDeck()
	{
		for (int i = 0; i < deck.Count; i++)
		{
			SpawnObject value = deck[i];
			int index = Random.Range(i, objectsToSpawn.Length);
			deck[i] = deck[index];
			deck[index] = value;
		}
	}

	public SpawnObject DrawFromDeck()
	{
		SpawnObject result = deck[0];
		deck.RemoveAt(0);
		return result;
	}

	public void spawnObjects()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		clearList();
		createDeck();
		int count = deck.Count;
		int num = count / layerCount;
		if (layerCount > count)
		{
			num = count;
		}
		RaycastHit val = default;
		for (int i = 0; i < count; i++)
		{
			float num2 = (float)i * yBias + 1f;
			if (Physics.Raycast(((Component)this).transform.position - ((Component)this).transform.up + (((Component)this).transform.right * Random.Range(-1f, 1f) * shape.size.x / 2f + ((Component)this).transform.forward * (Mathf.Pow(Random.Range(-1f, 1f), num2) * shape.size.z / 2f)), -((Component)this).transform.up, ref val))
			{
				SpawnObject spawnObject = DrawFromDeck();
				GameObject val2 = Object.Instantiate<GameObject>(spawnObject.prefab);
				val2.transform.position = val.point + new Vector3(Random.Range(0f - spawnObject.posJitter.x, spawnObject.posJitter.x), Random.Range(0f - spawnObject.posJitter.y, spawnObject.posJitter.y), Random.Range(0f - spawnObject.posJitter.z, spawnObject.posJitter.z));
				Transform transform = val2.transform;
				transform.eulerAngles += new Vector3(Random.Range(0f - spawnObject.randomRot.x, spawnObject.randomRot.x), Random.Range(0f - spawnObject.randomRot.y, spawnObject.randomRot.y), Random.Range(0f - spawnObject.randomRot.z, spawnObject.randomRot.z));
				Transform transform2 = val2.transform;
				transform2.localScale += new Vector3(Random.Range(0f - spawnObject.randomScale.x, spawnObject.randomScale.x), Random.Range(0f - spawnObject.randomScale.y, spawnObject.randomScale.y), Random.Range(0f - spawnObject.randomScale.z, spawnObject.randomScale.z));
				Transform transform3 = val2.transform;
				transform3.localScale += Vector3.one * Random.Range(0f - spawnObject.uniformScale, spawnObject.uniformScale);
				Transform transform4 = val2.transform;
				Vector3 localScale = val2.transform.localScale;
				Vector3 one = Vector3.one;
				Vector3 val3 = new Vector3((float)ExtDataTypes.PCeilToInt(Random.Range(0f, spawnObject.inversion.x)), (float)ExtDataTypes.PCeilToInt(Random.Range(0f, spawnObject.inversion.y)), (float)ExtDataTypes.PCeilToInt(Random.Range(0f, spawnObject.inversion.z)));
				transform4.localScale = Vector3.Scale(localScale, one - val3.normalized * 2f);
				Transform transform5 = val2.transform;
				transform5.localScale *= spawnObject.scaleMultiplier;
				spawnedObjects.Add(val2);
				val2.transform.parent = ((Component)this).transform;
				if (i % num == 0)
				{
					Physics.SyncTransforms();
				}
			}
		}
	}

	public void clearList()
	{
		for (int i = 0; i < spawnedObjects.Count; i++)
		{
			Object.DestroyImmediate((Object)(object)spawnedObjects[i]);
		}
		spawnedObjects.Clear();
	}

	public void OnValidate()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		shape.size = new Vector3(colliderScale.x, 0f, colliderScale.y);
	}

	private void OnDrawGizmosSelected()
	{
	}
}
