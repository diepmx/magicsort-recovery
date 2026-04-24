using System;
using System.Collections.Generic;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using Unity.VisualScripting;
using UnityEngine;

namespace Modules.Infrastructure.UI.Common.Scripts.Scroll
{
	// Token: 0x02000172 RID: 370
	public class BasicScrollAdapter : MonoBehaviour, IScrollAdapter, IInitializable
	{
		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060008D5 RID: 2261 RVA: 0x00027EEC File Offset: 0x000260EC
		public Orientation Orientation
		{
			get
			{
				return Orientation.Horizontal;
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060008D6 RID: 2262 RVA: 0x00027F04 File Offset: 0x00026104
		public Direction ElementPlacementDirection
		{
			get
			{
				return Direction.UpOrLeft;
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x060008D7 RID: 2263 RVA: 0x00027F1C File Offset: 0x0002611C
		public Direction ContentMoveDirection
		{
			get
			{
				return Direction.UpOrLeft;
			}
		}

		// Token: 0x060008D8 RID: 2264 RVA: 0x00003FC2 File Offset: 0x000021C2
		public void Initialize()
		{
		}

		// Token: 0x060008D9 RID: 2265 RVA: 0x00003FC4 File Offset: 0x000021C4
		private void InitializeScrollElements()
		{
		}

		// Token: 0x060008DA RID: 2266 RVA: 0x00003FC6 File Offset: 0x000021C6
		public Dictionary<int, BasicView> GetVisibleViewsDict()
		{
			return null;
		}

		// Token: 0x060008DB RID: 2267 RVA: 0x00003FC9 File Offset: 0x000021C9
		public void UpdateVisibleScrollViews(int newRankIndex, BasicView userView, int currentRankIndex)
		{
		}

		// Token: 0x060008DC RID: 2268 RVA: 0x00003FCB File Offset: 0x000021CB
		public bool HasElementAtIndex(int index)
		{
			return false;
		}

		// Token: 0x060008DD RID: 2269 RVA: 0x00027F34 File Offset: 0x00026134
		public Vector3 GetLocalPositionForScrollElementView(int index)
		{
			return default(Vector3);
		}

		// Token: 0x060008DE RID: 2270 RVA: 0x00003FCE File Offset: 0x000021CE
		public void RemoveElementFromScroll(int index)
		{
		}

		// Token: 0x060008DF RID: 2271 RVA: 0x00003FD0 File Offset: 0x000021D0
		public void InsertElementToScroll(int index, ScrollElement element)
		{
		}

		// Token: 0x060008E0 RID: 2272 RVA: 0x00003FD2 File Offset: 0x000021D2
		public void AddElementToVisibleDict(int index, BasicView view)
		{
		}

		// Token: 0x060008E1 RID: 2273 RVA: 0x00003FD4 File Offset: 0x000021D4
		public bool IsElementAtIndexVisible(int index)
		{
			return false;
		}

		// Token: 0x060008E2 RID: 2274 RVA: 0x00003FD7 File Offset: 0x000021D7
		public ScrollElement GetScrollElementAt(int index)
		{
			return null;
		}

		// Token: 0x060008E3 RID: 2275 RVA: 0x00003FDA File Offset: 0x000021DA
		public int GetVisibleElementCount()
		{
			return 0;
		}

		// Token: 0x060008E4 RID: 2276 RVA: 0x00003FDD File Offset: 0x000021DD
		public int GetScrollElementsCount()
		{
			return 0;
		}

		// Token: 0x060008E5 RID: 2277 RVA: 0x00003FE0 File Offset: 0x000021E0
		public void SetInvisibleAt(int index)
		{
		}

		// Token: 0x060008E6 RID: 2278 RVA: 0x00003FE2 File Offset: 0x000021E2
		public void SetVisibleAt(int index)
		{
		}

		// Token: 0x060008E7 RID: 2279 RVA: 0x00003FE4 File Offset: 0x000021E4
		public BasicView RemoveConnectionOfTheView(int index)
		{
			return null;
		}

		// Token: 0x060008E8 RID: 2280 RVA: 0x00003FE7 File Offset: 0x000021E7
		public bool IsReversed()
		{
			return false;
		}

		// Token: 0x060008E9 RID: 2281 RVA: 0x00027F4C File Offset: 0x0002614C
		public MaxMin GetLocalLimit()
		{
			return default(MaxMin);
		}

		// Token: 0x060008EA RID: 2282 RVA: 0x00003FEA File Offset: 0x000021EA
		public BasicView GetViewAt(int index)
		{
			return null;
		}

		// Token: 0x060008EB RID: 2283 RVA: 0x00003FED File Offset: 0x000021ED
		public GameObject GetContentObject()
		{
			return null;
		}

		// Token: 0x060008EC RID: 2284 RVA: 0x00003FF0 File Offset: 0x000021F0
		public float GetScrollContentSize()
		{
			return 0f;
		}

		// Token: 0x060008ED RID: 2285 RVA: 0x00003FF7 File Offset: 0x000021F7
		public void Dispose()
		{
		}

		// Token: 0x060008EE RID: 2286 RVA: 0x00003FF9 File Offset: 0x000021F9
		public float GetNormalizedPositionInVisibleItems(int index)
		{
			return 0f;
		}

		// Token: 0x060008EF RID: 2287 RVA: 0x00004000 File Offset: 0x00002200
		public void AddNewItemToScroll(int index)
		{
		}

		// Token: 0x060008F0 RID: 2288 RVA: 0x00004002 File Offset: 0x00002202
		public void RemoveItemFromScroll(int index)
		{
		}

		// Token: 0x040004B5 RID: 1205
		private Dictionary<int, BasicView> _visibleProgressScrollViews;

		// Token: 0x040004B6 RID: 1206
		[SerializeField]
		private Transform _contentTransform;

		// Token: 0x040004B7 RID: 1207
		[SerializeField]
		private Orientation _orientation;

		// Token: 0x040004B8 RID: 1208
		[SerializeField]
		private Direction _elementPlacementDirection;

		// Token: 0x040004B9 RID: 1209
		private List<ScrollElement> _scrollElements;

		// Token: 0x040004BA RID: 1210
		[SerializeField]
		private ScrollViewAdapter _scrollViewAdapter;

		// Token: 0x040004BB RID: 1211
		private bool _isReversed;
	}
}
