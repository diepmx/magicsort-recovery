using System;
using System.Collections.Generic;
using DG.Tweening;
using Modules.Contexts.Home.Common.Scripts;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using Modules.Infrastructure.UI.Common.Scripts.Touch;
using UnityEngine;

namespace Modules.Contexts.Home.UI.SwipeMenu.Scripts
{
	// Token: 0x020006EF RID: 1775
	public class SwipePageManager : UITouchableElement, IDraggable, IHomeIdleInterrupter
	{
		// Token: 0x060037CE RID: 14286 RVA: 0x00012896 File Offset: 0x00010A96
		public void Initialize()
		{
		}

		// Token: 0x060037CF RID: 14287 RVA: 0x00012898 File Offset: 0x00010A98
		public int GetIndexByPageType(PageType pageType)
		{
			return 0;
		}

		// Token: 0x060037D0 RID: 14288 RVA: 0x00029A84 File Offset: 0x00027C84
		public PageType GetPageTypeByIndex(int index)
		{
			return PageType.None;
		}

		// Token: 0x060037D1 RID: 14289 RVA: 0x0001289B File Offset: 0x00010A9B
		public override void OnTouchDown(Vector2 position)
		{
		}

		// Token: 0x060037D2 RID: 14290 RVA: 0x0001289D File Offset: 0x00010A9D
		public override void OnTouchUp(Vector2 position)
		{
		}

		// Token: 0x060037D3 RID: 14291 RVA: 0x0001289F File Offset: 0x00010A9F
		public override void OnTouchCancel(Vector2 position)
		{
		}

		// Token: 0x060037D4 RID: 14292 RVA: 0x000128A1 File Offset: 0x00010AA1
		private void EndTouch()
		{
		}

		// Token: 0x060037D5 RID: 14293 RVA: 0x000128A3 File Offset: 0x00010AA3
		private void MoveToLeftPage()
		{
		}

		// Token: 0x060037D6 RID: 14294 RVA: 0x000128A5 File Offset: 0x00010AA5
		private void MoveToRightPage()
		{
		}

		// Token: 0x060037D7 RID: 14295 RVA: 0x000128A7 File Offset: 0x00010AA7
		private void MoveToNearestPage()
		{
		}

		// Token: 0x060037D8 RID: 14296 RVA: 0x000128A9 File Offset: 0x00010AA9
		private float GetMovePositionByIndex(int index)
		{
			return 0f;
		}

		// Token: 0x060037D9 RID: 14297 RVA: 0x000128B0 File Offset: 0x00010AB0
		public void MoveToPage(int index)
		{
		}

		// Token: 0x060037DA RID: 14298 RVA: 0x000128B2 File Offset: 0x00010AB2
		public void MoveToPageImmediately(int index)
		{
		}

		// Token: 0x060037DB RID: 14299 RVA: 0x000128B4 File Offset: 0x00010AB4
		private int GetNearestPageIndex()
		{
			return 0;
		}

		// Token: 0x060037DC RID: 14300 RVA: 0x000128B7 File Offset: 0x00010AB7
		private bool TryGetSecondNearestPageIndexByWorldDistanceInSwipeThreshold(out int secondNearestIndex)
		{
			secondNearestIndex = 0;
			return false;
		}

		// Token: 0x060037DD RID: 14301 RVA: 0x000128C1 File Offset: 0x00010AC1
		public void OnDragStart(Vector2 position)
		{
		}

		// Token: 0x060037DE RID: 14302 RVA: 0x000128C3 File Offset: 0x00010AC3
		public void OnDrag(Vector2 position)
		{
		}

		// Token: 0x060037DF RID: 14303 RVA: 0x000128C5 File Offset: 0x00010AC5
		public bool IsDragging()
		{
			return false;
		}

		// Token: 0x060037E0 RID: 14304 RVA: 0x000128C8 File Offset: 0x00010AC8
		private float GetResistedDragAmount(float dragAmount)
		{
			return 0f;
		}

		// Token: 0x060037E1 RID: 14305 RVA: 0x000128CF File Offset: 0x00010ACF
		private float GetResistedDragAmount(float dragAmount, float distanceFromLimit)
		{
			return 0f;
		}

		// Token: 0x060037E2 RID: 14306 RVA: 0x000128D6 File Offset: 0x00010AD6
		private void Drag(float amount)
		{
		}

		// Token: 0x060037E3 RID: 14307 RVA: 0x000128D8 File Offset: 0x00010AD8
		private void TryUpdatePeekPages()
		{
		}

		// Token: 0x060037E4 RID: 14308 RVA: 0x00029A9C File Offset: 0x00027C9C
		private MaxMin GetLimit()
		{
			return default(MaxMin);
		}

		// Token: 0x060037E5 RID: 14309 RVA: 0x000128DA File Offset: 0x00010ADA
		private void StartDragging()
		{
		}

		// Token: 0x060037E6 RID: 14310 RVA: 0x000128DC File Offset: 0x00010ADC
		private void StopDragging()
		{
		}

		// Token: 0x060037E7 RID: 14311 RVA: 0x000128DE File Offset: 0x00010ADE
		private void StartMove(Vector3 position)
		{
		}

		// Token: 0x060037E8 RID: 14312 RVA: 0x000128E0 File Offset: 0x00010AE0
		private void StopMove()
		{
		}

		// Token: 0x060037E9 RID: 14313 RVA: 0x000128E2 File Offset: 0x00010AE2
		private void SetLastPosition(Vector2 position)
		{
		}

		// Token: 0x060037EA RID: 14314 RVA: 0x000128E4 File Offset: 0x00010AE4
		private void SetPosition(Vector2 position)
		{
		}

		// Token: 0x060037EB RID: 14315 RVA: 0x000128E6 File Offset: 0x00010AE6
		public void Scale(Vector3 scaleRatio)
		{
		}

		// Token: 0x060037EC RID: 14316 RVA: 0x000128E8 File Offset: 0x00010AE8
		public bool IsInterrupting()
		{
			return false;
		}

		// Token: 0x04001F72 RID: 8050
		private const float SwipeThreshold = 0.2f;

		// Token: 0x04001F73 RID: 8051
		private const float ScrollResistance = 5f;

		// Token: 0x04001F74 RID: 8052
		[SerializeField]
		private SwipeMenuManager _swipeMenuManager;

		// Token: 0x04001F75 RID: 8053
		[SerializeField]
		private List<SwipePageController> _swipePageControllers;

		// Token: 0x04001F76 RID: 8054
		[SerializeField]
		private List<SwipePageController> _swipePageControllersJourneyOn;

		// Token: 0x04001F77 RID: 8055
		[SerializeField]
		private List<SwipePageController> _swipePageControllersJourneyOff;

		// Token: 0x04001F78 RID: 8056
		[SerializeField]
		private SwipeMenuScaleHandler _swipeMenuScaleHandler;

		// Token: 0x04001F79 RID: 8057
		[SerializeField]
		private NavigationManagerAnimationConfig _navigationManagerAnimationConfig;

		// Token: 0x04001F7A RID: 8058
		private readonly Queue<float> _displacementQueue;

		// Token: 0x04001F7B RID: 8059
		private Vector2 _lastPosition;

		// Token: 0x04001F7C RID: 8060
		private bool _isDragging;

		// Token: 0x04001F7D RID: 8061
		private bool _isMoving;

		// Token: 0x04001F7E RID: 8062
		private Tween _tween;

		// Token: 0x04001F7F RID: 8063
		private readonly List<int> _peekedPageIndexes;

		// Token: 0x04001F80 RID: 8064
		private MaxMin _limitCache;

		// Token: 0x04001F81 RID: 8065
		private bool _isLimitCacheSet;
	}
}
