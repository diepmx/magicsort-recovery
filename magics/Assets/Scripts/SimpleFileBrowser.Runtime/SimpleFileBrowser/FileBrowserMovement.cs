using UnityEngine;
using UnityEngine.EventSystems;

namespace SimpleFileBrowser
{
	public class FileBrowserMovement : MonoBehaviour
	{
		private FileBrowser fileBrowser;

		private RectTransform canvasTR;

		private Camera canvasCam;

		[SerializeField]
		private RectTransform window;

		[SerializeField]
		private RecycledListView listView;

		private Vector2 initialTouchPos;

		private Vector2 initialAnchoredPos;

		private Vector2 initialSizeDelta;

		public void Initialize(FileBrowser fileBrowser)
		{
		}

		public void OnDragStarted(BaseEventData data)
		{
		}

		public void OnDrag(BaseEventData data)
		{
		}

		public void OnEndDrag(BaseEventData data)
		{
		}

		public void OnResizeStarted(BaseEventData data)
		{
		}

		public void OnResize(BaseEventData data)
		{
		}

		public void OnEndResize(BaseEventData data)
		{
		}
	}
}
