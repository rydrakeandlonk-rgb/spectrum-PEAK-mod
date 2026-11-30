using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zorro.Core;

public class VersionString : MonoBehaviour
{
	private TextMeshProUGUI m_text;

	private void Start()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		m_text = ((Component)this).GetComponent<TextMeshProUGUI>();
		if (!((Object)(object)m_text == (Object)null))
		{
			Scene activeScene = SceneManager.GetActiveScene();
			if (activeScene.name.Contains("Title") || activeScene.name.Contains("MainMenu"))
			{
				((Component)m_text).gameObject.SetActive(true);
			}
			else
			{
				((Component)m_text).gameObject.SetActive(false);
			}
			BuildVersion val = new BuildVersion(Application.version, "???");
			((TMP_Text)m_text).text = (string.IsNullOrEmpty(val.BuildName) ? $"v{val}" : ((object)val/*cast due to constrained. prefix*/).ToString());
		}
	}
}
