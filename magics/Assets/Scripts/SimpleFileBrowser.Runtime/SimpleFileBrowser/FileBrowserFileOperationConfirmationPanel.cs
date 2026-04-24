using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SimpleFileBrowser
{
	public class FileBrowserFileOperationConfirmationPanel : MonoBehaviour
	{
		public enum OperationType
		{
			Delete = 0,
			Overwrite = 1
		}

		public delegate void OnOperationConfirmed();

		[SerializeField]
		private VerticalLayoutGroup contentLayoutGroup;

		[SerializeField]
		private Text[] titleLabels;

		[SerializeField]
		private GameObject[] targetItems;

		[SerializeField]
		private Image[] targetItemIcons;

		[SerializeField]
		private Text[] targetItemNames;

		[SerializeField]
		private GameObject targetItemsRest;

		[SerializeField]
		private Text targetItemsRestLabel;

		[SerializeField]
		private Button yesButton;

		[SerializeField]
		private Button noButton;

		[SerializeField]
		private float narrowScreenWidth;

		private OnOperationConfirmed onOperationConfirmed;

		private void Awake()
		{
		}

		internal void Show(FileBrowser fileBrowser, List<FileSystemEntry> items, OperationType operationType, OnOperationConfirmed onOperationConfirmed)
		{
		}

		internal void Show(FileBrowser fileBrowser, List<FileSystemEntry> items, List<int> selectedItemIndices, OperationType operationType, OnOperationConfirmed onOperationConfirmed)
		{
		}

		internal void OnCanvasDimensionsChanged(Vector2 size)
		{
		}

		internal void RefreshSkin(UISkin skin)
		{
		}

		private void OnYesButtonClicked()
		{
		}

		private void OnNoButtonClicked()
		{
		}
	}
}
