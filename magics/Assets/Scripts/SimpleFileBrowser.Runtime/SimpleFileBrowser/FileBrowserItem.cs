using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SimpleFileBrowser
{
	public class FileBrowserItem : ListItem, IPointerClickHandler, IEventSystemHandler, IPointerDownHandler, IPointerUpHandler
	{
		private const float DOUBLE_CLICK_TIME = 0.5f;

		private const float TOGGLE_MULTI_SELECTION_HOLD_TIME = 0.5f;

		protected FileBrowser fileBrowser;

		[SerializeField]
		private Image background;

		[SerializeField]
		private Image icon;

		[SerializeField]
		private Image multiSelectionToggle;

		[SerializeField]
		private Text nameText;

		private bool isSelected;

		private bool isHidden;

		private UISkin skin;

		private float pressTime;

		private float prevClickTime;

		private RectTransform m_transform;

		public Image Icon => null;

		public RectTransform TransformComponent => null;

		public string Name => null;

		public bool IsDirectory { get; private set; }

		public void SetFileBrowser(FileBrowser fileBrowser, UISkin skin)
		{
		}

		public void SetFile(Sprite icon, string name, bool isDirectory)
		{
		}

		private void Update()
		{
		}

		public void OnPointerClick(PointerEventData eventData)
		{
		}

		public void OnPointerDown(PointerEventData eventData)
		{
		}

		public void OnPointerUp(PointerEventData eventData)
		{
		}

		public void SetSelected(bool isSelected)
		{
		}

		public void SetHidden(bool isHidden)
		{
		}

		public void OnSkinRefreshed(UISkin skin, bool isInitialized = true)
		{
		}
	}
}
