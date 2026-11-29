using System;
using UnityEngine;

public class IllegalScreenEffect : MonoBehaviour
{
	public string statusName = "BLIND";

	public string shaderVarName = "_Alpha";

	private float activeForSeconds;

	private Character character;

	private MeshRenderer rend;

	private Material mat;

	private void Start()
	{
		rend = ((Component)this).GetComponent<MeshRenderer>();
		((Renderer)rend).enabled = false;
		mat = ((Renderer)rend).material;
	}

	private void Update()
	{
		if (!Object.op_Implicit((Object)(object)this.character))
		{
			if (Object.op_Implicit((Object)(object)Character.localCharacter))
			{
				this.character = Character.localCharacter;
				Character character = this.character;
				character.illegalStatusAction = (Action<string, float>)Delegate.Combine(character.illegalStatusAction, new Action<string, float>(AddStatus));
			}
			return;
		}
		activeForSeconds -= Time.deltaTime;
		if (activeForSeconds > 0f)
		{
			if (this.character.data.fullyPassedOut || this.character.data.dead)
			{
				((Renderer)rend).enabled = false;
				return;
			}
			((Renderer)rend).enabled = true;
			float num = Mathf.Clamp01(activeForSeconds / 3f);
			float num2 = mat.GetFloat(shaderVarName);
			if (num > num2)
			{
				mat.SetFloat(shaderVarName, Mathf.Lerp(num2, num, Time.deltaTime));
			}
			else
			{
				mat.SetFloat(shaderVarName, num);
			}
			this.character.data.isBlind = true;
		}
		else
		{
			((Renderer)rend).enabled = false;
			this.character.data.isBlind = false;
		}
	}

	private void AddStatus(string status, float duration)
	{
		if (!(status.ToUpper() != statusName.ToUpper()))
		{
			activeForSeconds = duration;
		}
	}
}
