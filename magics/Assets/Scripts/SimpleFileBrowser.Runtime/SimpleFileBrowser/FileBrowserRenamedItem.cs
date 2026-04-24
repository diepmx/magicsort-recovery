using UnityEngine;
using UnityEngine.UI;

namespace SimpleFileBrowser
{
	public class FileBrowserRenamedItem : MonoBehaviour
	{
		public delegate void OnRenameCompleted(string filename);

		[SerializeField]
		private Image background;

		[SerializeField]
		private Image icon;

		[SerializeField]
		private InputField nameInputField;

		private OnRenameCompleted onRenameCompleted;

		private RectTransform m_transform;

		public InputField InputField => null;

		public RectTransform TransformComponent => null;

		private void Awake()
		{
		}

		public void Show(string initialFilename, Color backgroundColor, Sprite icon, OnRenameCompleted onRenameCompleted)
		{
		}

		private void OnInputFieldEndEdit(string filename)
		{
		}
	}
}
