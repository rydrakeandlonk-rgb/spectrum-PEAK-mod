using TMPro;
using UnityEngine;

public class DevMessageUI : MonoBehaviour
{
	public GameObject parent;

	public GameObject shillParent;

	public TextMeshProUGUI[] texts;

	private NextLevelService service;

	public bool useDebugMessage;

	public string debugMessage;

	private string message;

	private bool setMessage;

	private void Start()
	{
		service = GameHandler.GetService<NextLevelService>();
	}

	private void Update()
	{
		if (setMessage)
		{
			return;
		}
		bool flag = false;
		if (service.Data.IsSome)
		{
			message = (useDebugMessage ? debugMessage : service.Data.Value.DevMessage);
			message = ParseMessagePerConsole(message);
			flag = !string.IsNullOrEmpty(message);
		}
		if (flag)
		{
			setMessage = true;
			if (message.StartsWith("#"))
			{
				message = message.Remove(0, 1);
				parent.SetActive(false);
				shillParent.SetActive(true);
			}
			else
			{
				parent.SetActive(true);
				shillParent.SetActive(false);
			}
			TextMeshProUGUI[] array = texts;
			for (int i = 0; i < array.Length; i++)
			{
				((TMP_Text)array[i]).text = message;
			}
		}
		else
		{
			parent.SetActive(false);
			shillParent.SetActive(false);
		}
	}

	private string ParseMessagePerConsole(string s)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Invalid comparison between Unknown and I4
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Invalid comparison between Unknown and I4
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Invalid comparison between Unknown and I4
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Invalid comparison between Unknown and I4
		string[] array = s.Split('^');
		if (array.Length < 1)
		{
			return s;
		}
		if (array.Length < 4)
		{
			return array[0];
		}
		if ((int)Application.platform == 2 || (int)Application.platform == 7)
		{
			return array[0];
		}
		if ((int)Application.platform == 38)
		{
			return array[1];
		}
		if ((int)Application.platform == 27 || (int)Application.platform == 36)
		{
			return array[2];
		}
		if ((int)Application.platform == 51)
		{
			return array[3];
		}
		return s;
	}
}
