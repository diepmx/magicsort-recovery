using UnityEngine;

namespace SimpleFileBrowser
{
	[RequireComponent(typeof(RectTransform))]
	public class ListItem : MonoBehaviour
	{
		private IListViewAdapter adapter;

		public object Tag { get; set; }

		public int Position { get; set; }

		internal void SetAdapter(IListViewAdapter listView)
		{
		}

		public void OnClick()
		{
		}
	}
}
