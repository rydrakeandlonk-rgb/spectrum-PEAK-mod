using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Portningsbolaget;

public class LoggedInUserUI : MonoBehaviour
{
	[SerializeField]
	private TMP_Text m_nickName;

	[SerializeField]
	private Image m_avatar;

	private static Sprite s_sprite;

	private void Awake()
	{
		((Component)this).gameObject.SetActive(false);
	}
}
