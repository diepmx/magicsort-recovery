using UnityEngine;
using UnityEngine.UI;

namespace SimpleFileBrowser
{
	public class FileBrowserContextMenu : MonoBehaviour
	{
		[SerializeField]
		private FileBrowser fileBrowser;

		[SerializeField]
		private RectTransform rectTransform;

		[SerializeField]
		private Button selectAllButton;

		[SerializeField]
		private Button deselectAllButton;

		[SerializeField]
		private Button createFolderButton;

		[SerializeField]
		private Button deleteButton;

		[SerializeField]
		private Button renameButton;

		[SerializeField]
		private GameObject selectAllButtonSeparator;

		[SerializeField]
		private LayoutElement[] allButtonLayoutElements;

		[SerializeField]
		private Text[] allButtonTexts;

		[SerializeField]
		private Image[] allButtonSeparators;

		[SerializeField]
		private float minDistanceToEdges;

		private void Awake()
		{
		}

		internal void Show(bool selectAllButtonVisible, bool deselectAllButtonVisible, bool deleteButtonVisible, bool renameButtonVisible, Vector2 position, bool isMoreOptionsMenu)
		{
		}

		internal void Hide()
		{
		}

		internal void RefreshSkin(UISkin skin)
		{
		}

		private void OnSelectAllButtonClicked()
		{
		}

		private void OnDeselectAllButtonClicked()
		{
		}

		private void OnCreateFolderButtonClicked()
		{
		}

		private void OnDeleteButtonClicked()
		{
		}

		private void OnRenameButtonClicked()
		{
		}
	}
}
