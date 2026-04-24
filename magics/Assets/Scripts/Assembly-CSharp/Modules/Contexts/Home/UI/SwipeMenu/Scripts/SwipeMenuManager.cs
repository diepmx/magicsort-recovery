using System;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.Scaler;
using UnityEngine;

namespace Modules.Contexts.Home.UI.SwipeMenu.Scripts
{
	// Token: 0x020006EC RID: 1772
	public class SwipeMenuManager : MonoBehaviour, IScalable
	{
		// Token: 0x17000A2F RID: 2607
		// (get) Token: 0x060037B6 RID: 14262 RVA: 0x00012837 File Offset: 0x00010A37
		public bool IsScalable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000A30 RID: 2608
		// (get) Token: 0x060037B7 RID: 14263 RVA: 0x0001283A File Offset: 0x00010A3A
		// (set) Token: 0x060037B8 RID: 14264 RVA: 0x00012842 File Offset: 0x00010A42
		public int CurrentPageIndex { get; private set; }

		// Token: 0x060037B9 RID: 14265 RVA: 0x0001284B File Offset: 0x00010A4B
		private void Awake()
		{
		}

		// Token: 0x060037BA RID: 14266 RVA: 0x0001284D File Offset: 0x00010A4D
		private void OnDestroy()
		{
		}

		// Token: 0x060037BB RID: 14267 RVA: 0x00029A3C File Offset: 0x00027C3C
		public PageType GetCurrentPageType()
		{
			return PageType.None;
		}

		// Token: 0x060037BC RID: 14268 RVA: 0x0001284F File Offset: 0x00010A4F
		public int GetIndexByPageType(PageType pageType)
		{
			return 0;
		}

		// Token: 0x060037BD RID: 14269 RVA: 0x00029A54 File Offset: 0x00027C54
		public PageType GetPageTypeByIndex(int pageIndex)
		{
			return PageType.None;
		}

		// Token: 0x060037BE RID: 14270 RVA: 0x00012852 File Offset: 0x00010A52
		public void MoveToPage(PageType pageType)
		{
		}

		// Token: 0x060037BF RID: 14271 RVA: 0x00012854 File Offset: 0x00010A54
		public void MoveToPageImmediately(PageType pageType, bool playAnimation)
		{
		}

		// Token: 0x060037C0 RID: 14272 RVA: 0x00012856 File Offset: 0x00010A56
		public void Scale(Vector3 scaleRatio)
		{
		}

		// Token: 0x04001F6C RID: 8044
		[SerializeField]
		private SwipePageManager _swipePageManager;

		// Token: 0x04001F6D RID: 8045
		[SerializeField]
		private NavigationManagerDaily _navigationManagerDaily;
	}
}
