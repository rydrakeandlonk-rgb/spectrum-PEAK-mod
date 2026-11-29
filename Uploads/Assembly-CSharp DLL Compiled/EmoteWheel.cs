using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

public class EmoteWheel : UIWheel
{
	public EmoteWheelSlice[] slices;

	public EmoteWheelData[] data;

	public TextMeshProUGUI selectedEmoteName;

	private EmoteWheelData chosenEmoteData;

	public Button nextButton;

	public Button prevButton;

	private int page;

	public int pages = 2;

	private void Start()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		((UnityEvent)nextButton.onClick).AddListener((UnityAction)TabNext);
		((UnityEvent)prevButton.onClick).AddListener((UnityAction)TabPrev);
	}

	protected override void Update()
	{
		if (Character.localCharacter.input.selectSlotBackwardWasPressed)
		{
			Tab(-1);
		}
		else if (Character.localCharacter.input.selectSlotForwardWasPressed)
		{
			Tab(1);
		}
		base.Update();
	}

	public void OnEnable()
	{
		InitWheel();
	}

	public void OnDisable()
	{
		Choose();
	}

	public void InitWheel()
	{
		chosenEmoteData = null;
		for (int i = 0; i < slices.Length; i++)
		{
			int num = i + 8 * page;
			slices[i].Init(data[num], this);
		}
		((TMP_Text)selectedEmoteName).text = "";
		((Component)nextButton).gameObject.SetActive(page + 1 < pages);
		((Component)prevButton).gameObject.SetActive(page > 0);
	}

	private void TabNext()
	{
		Tab(1);
	}

	private void TabPrev()
	{
		Tab(-1);
	}

	private void Tab(int index)
	{
		page += index;
		page = Mathf.Clamp(page, 0, pages - 1);
		InitWheel();
	}

	public void Choose()
	{
		if ((Object)(object)chosenEmoteData != (Object)null)
		{
			Character.localCharacter.refs.animations.PlayEmote(chosenEmoteData.anim);
		}
	}

	public void Hover(EmoteWheelData emoteWheelData)
	{
		((TMP_Text)selectedEmoteName).text = LocalizedText.GetText(emoteWheelData.emoteName);
		chosenEmoteData = emoteWheelData;
	}

	public void Dehover(EmoteWheelData emoteWheelData)
	{
		if ((Object)(object)chosenEmoteData == (Object)(object)emoteWheelData)
		{
			((TMP_Text)selectedEmoteName).text = "";
			chosenEmoteData = null;
		}
	}

	protected override void TestSelectSliceGamepad(Vector2 gamepadVector)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		float num = 0f;
		EmoteWheelSlice emoteWheelSlice = null;
		if (!(gamepadVector.sqrMagnitude < 0.5f))
		{
			for (int i = 0; i < slices.Length; i++)
			{
				float num2 = Vector3.Angle(Vector2.op_Implicit(gamepadVector), slices[i].GetUpVector());
				if ((Object)(object)emoteWheelSlice == (Object)null || num2 < num)
				{
					emoteWheelSlice = slices[i];
					num = num2;
				}
			}
		}
		if ((Object)(object)emoteWheelSlice != (Object)null)
		{
			EventSystem.current.SetSelectedGameObject(((Component)emoteWheelSlice.button).gameObject);
			emoteWheelSlice.Hover();
		}
		else
		{
			EventSystem.current.SetSelectedGameObject((GameObject)null);
			Dehover(chosenEmoteData);
		}
	}
}
