using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SimpleFileBrowser
{
	[RequireComponent(typeof(ScrollRect))]
	public class RecycledListView : MonoBehaviour
	{
		[SerializeField]
		private RectTransform viewportTransform;

		[SerializeField]
		private RectTransform contentTransform;

		private float itemHeight;

		private float _1OverItemHeight;

		private float viewportHeight;

		private readonly Dictionary<int, ListItem> items;

		private readonly Stack<ListItem> pooledItems;

		private IListViewAdapter adapter;

		private int currentTopIndex;

		private int currentBottomIndex;

		private void Start()
		{
		}

		public void SetAdapter(IListViewAdapter adapter)
		{
		}

		public void OnSkinRefreshed()
		{
		}

		public void UpdateList()
		{
		}

		public void OnViewportDimensionsChanged()
		{
		}

		private void UpdateItemsInTheList(bool updateAllVisibleItems = false)
		{
		}

		private void CreateItemsBetweenIndices(int topIndex, int bottomIndex)
		{
		}

		private void CreateItemAtIndex(int index)
		{
		}

		private void DestroyItemsBetweenIndices(int topIndex, int bottomIndex)
		{
		}

		private void UpdateItemContentsBetweenIndices(int topIndex, int bottomIndex)
		{
		}
	}
}
