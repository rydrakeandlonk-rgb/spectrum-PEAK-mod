using DG.Tweening;
using TMPro;
using UnityEngine;

public class DialogueEffect : MonoBehaviour
{
	protected TMP_Text m_TextComponent;

	protected TMP_TextInfo textInfo;

	public DOTweenTMPAnimator DTanimator;

	private bool destroyed;

	private void Awake()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		m_TextComponent = ((Component)this).GetComponent<TMP_Text>();
		DTanimator = new DOTweenTMPAnimator(m_TextComponent);
	}

	private void Start()
	{
		Init();
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
		TryDestroy();
	}

	public virtual void Init()
	{
	}

	private void TryDestroy()
	{
		destroyed = true;
		Object.Destroy((Object)(object)this);
	}

	private void LateUpdate()
	{
		if (!destroyed)
		{
			EffectRoutine();
		}
	}

	protected virtual void EffectRoutine()
	{
		textInfo = m_TextComponent.textInfo;
		int characterCount = textInfo.characterCount;
		if (characterCount != 0)
		{
			for (int i = 0; i < characterCount; i++)
			{
				UpdateCharacter(i);
			}
		}
	}

	public virtual void UpdateCharacter(int index)
	{
	}
}
