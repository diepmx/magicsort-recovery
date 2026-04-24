using UnityEngine;
using UnityEngine.UI;

namespace SimpleFileBrowser
{
	public class FileBrowserAccessRestrictedPanel : MonoBehaviour
	{
		[SerializeField]
		private HorizontalLayoutGroup contentLayoutGroup;

		[SerializeField]
		private Text messageLabel;

		[SerializeField]
		private Button okButton;

		private void Awake()
		{
		}

		internal void Show()
		{
		}

		internal void RefreshSkin(UISkin skin)
		{
		}

		private void OKButtonClicked()
		{
		}
	}
}
