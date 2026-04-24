using System;
using System.Collections.Generic;
using Modules.Contexts.GamePlay.Board.Items.Scripts.QuestionMark;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Generation;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Water;
using Modules.Infrastructure.Common.Scripts.Component;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Levels.Scripts.Cell
{
	// Token: 0x020003B5 RID: 949
	public class Cell
	{
		// Token: 0x170002ED RID: 749
		// (get) Token: 0x06001505 RID: 5381 RVA: 0x00007648 File Offset: 0x00005848
		// (set) Token: 0x06001506 RID: 5382 RVA: 0x00007650 File Offset: 0x00005850
		public Vector3 LocalPosition { get; private set; }

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x06001507 RID: 5383 RVA: 0x00007659 File Offset: 0x00005859
		// (set) Token: 0x06001508 RID: 5384 RVA: 0x00007661 File Offset: 0x00005861
		public WaterItem WaterItem { get; set; }

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x06001509 RID: 5385 RVA: 0x0000766A File Offset: 0x0000586A
		// (set) Token: 0x0600150A RID: 5386 RVA: 0x00007672 File Offset: 0x00005872
		public QuestionMarkItem QuestionMarkItem { get; set; }

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x0600150B RID: 5387 RVA: 0x0000767B File Offset: 0x0000587B
		// (set) Token: 0x0600150C RID: 5388 RVA: 0x00007683 File Offset: 0x00005883
		public AItem OverBoardItem { get; set; }

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x0600150D RID: 5389 RVA: 0x0000768C File Offset: 0x0000588C
		// (set) Token: 0x0600150E RID: 5390 RVA: 0x00007694 File Offset: 0x00005894
		public List<AItem> Blockers { get; set; }

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x0600150F RID: 5391 RVA: 0x0000769D File Offset: 0x0000589D
		public bool HasBlocker
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001510 RID: 5392 RVA: 0x000076A0 File Offset: 0x000058A0
		public Cell(Vector3 localPosition)
		{
		}

		// Token: 0x06001511 RID: 5393 RVA: 0x000076A8 File Offset: 0x000058A8
		public void Recycle()
		{
		}

		// Token: 0x06001512 RID: 5394 RVA: 0x000076AA File Offset: 0x000058AA
		public void AddBlocker(AItem blocker)
		{
		}

		// Token: 0x06001513 RID: 5395 RVA: 0x000076AC File Offset: 0x000058AC
		public void RemoveBlocker(AItem blocker)
		{
		}

		// Token: 0x06001514 RID: 5396 RVA: 0x000076AE File Offset: 0x000058AE
		public void OnBottleMove(int pourableHeight, bool isLeft, float moveDuration)
		{
		}

		// Token: 0x06001515 RID: 5397 RVA: 0x000076B0 File Offset: 0x000058B0
		public void TryReveal()
		{
		}

		// Token: 0x06001516 RID: 5398 RVA: 0x000076B2 File Offset: 0x000058B2
		public void CompleteQuestionMark()
		{
		}

		// Token: 0x06001517 RID: 5399 RVA: 0x000076B4 File Offset: 0x000058B4
		public bool HasQuestionMark()
		{
			return false;
		}

		// Token: 0x06001518 RID: 5400 RVA: 0x000076B7 File Offset: 0x000058B7
		public bool HasBlockerItemType(ItemType type)
		{
			return false;
		}
	}
}
