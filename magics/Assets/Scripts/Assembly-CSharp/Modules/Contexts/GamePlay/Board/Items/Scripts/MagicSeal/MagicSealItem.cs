using System;
using System.Collections.Generic;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;
using Modules.Contexts.GamePlay.Levels.Scripts.Cell;
using Modules.Infrastructure.Common.Scripts.Component;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.MagicSeal
{
	// Token: 0x02000455 RID: 1109
	public class MagicSealItem : ABlockerItem, IWaterBlockerItem
	{
		// Token: 0x170004A7 RID: 1191
		// (get) Token: 0x06001D06 RID: 7430 RVA: 0x00009EEE File Offset: 0x000080EE
		public override bool IsOverlay
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001D07 RID: 7431 RVA: 0x00009EF1 File Offset: 0x000080F1
		protected override void OnInitialize()
		{
		}

		// Token: 0x06001D08 RID: 7432 RVA: 0x00009EF3 File Offset: 0x000080F3
		protected override void OnSpawn()
		{
		}

		// Token: 0x06001D09 RID: 7433 RVA: 0x00009EF5 File Offset: 0x000080F5
		public void Prepare(Vector3 viewOffset, BottleItem belongingBottle, Cell belongingCell, int waterIndex)
		{
		}

		// Token: 0x06001D0A RID: 7434 RVA: 0x00009EF7 File Offset: 0x000080F7
		public override bool IsSelectableAsTarget(BottleItem originBottle, ColorId waterColorId)
		{
			return false;
		}

		// Token: 0x06001D0B RID: 7435 RVA: 0x00009EFA File Offset: 0x000080FA
		protected override void OnRecycle()
		{
		}

		// Token: 0x06001D0C RID: 7436 RVA: 0x00009EFC File Offset: 0x000080FC
		public override void Show()
		{
		}

		// Token: 0x06001D0D RID: 7437 RVA: 0x00009EFE File Offset: 0x000080FE
		public override void Hide()
		{
		}

		// Token: 0x06001D0E RID: 7438 RVA: 0x00009F00 File Offset: 0x00008100
		private void HideInternal(bool updateSorting)
		{
		}

		// Token: 0x06001D0F RID: 7439 RVA: 0x00009F02 File Offset: 0x00008102
		public void Complete()
		{
		}

		// Token: 0x06001D10 RID: 7440 RVA: 0x00009F04 File Offset: 0x00008104
		private void RemoveFromCells()
		{
		}

		// Token: 0x06001D11 RID: 7441 RVA: 0x00009F06 File Offset: 0x00008106
		private void CompleteBySnitch()
		{
		}

		// Token: 0x06001D12 RID: 7442 RVA: 0x00009F08 File Offset: 0x00008108
		private void PlayCompleteAnimation()
		{
		}

		// Token: 0x06001D13 RID: 7443 RVA: 0x00009F0A File Offset: 0x0000810A
		public override bool IsSelectableAsSnitchTarget()
		{
			return false;
		}

		// Token: 0x06001D14 RID: 7444 RVA: 0x00009F0D File Offset: 0x0000810D
		public override void OnSnitchPerformed()
		{
		}

		// Token: 0x06001D15 RID: 7445 RVA: 0x00009F0F File Offset: 0x0000810F
		public override BottleItem GetBelongingBottle()
		{
			return null;
		}

		// Token: 0x06001D16 RID: 7446 RVA: 0x00009F12 File Offset: 0x00008112
		public override void OnBottleSelectedAsOrigin(int waterOrder)
		{
		}

		// Token: 0x06001D17 RID: 7447 RVA: 0x00009F14 File Offset: 0x00008114
		public override void OnBottleDeselectedAsOrigin(int waterOrder)
		{
		}

		// Token: 0x06001D18 RID: 7448 RVA: 0x00009F16 File Offset: 0x00008116
		public override void OnWaterSortOrderChange(int eclipseSortOrder, int backSortOrder, bool isTopCell, bool isBottomCell)
		{
		}

		// Token: 0x06001D19 RID: 7449 RVA: 0x00009F18 File Offset: 0x00008118
		public override void OnBottleMove(int pourableHeight, bool isLeft, float animationDuration)
		{
		}

		// Token: 0x06001D1A RID: 7450 RVA: 0x00009F1A File Offset: 0x0000811A
		public List<int> GetBlockedWaterIndexes()
		{
			return null;
		}

		// Token: 0x06001D1B RID: 7451 RVA: 0x00009F1D File Offset: 0x0000811D
		public float GetWaterInteractionHeightOffset()
		{
			return 0f;
		}

		// Token: 0x06001D1C RID: 7452 RVA: 0x00009F24 File Offset: 0x00008124
		public override void OnBottleCompleted()
		{
		}

		// Token: 0x04000FAC RID: 4012
		private MagicSealView _view;

		// Token: 0x04000FAD RID: 4013
		private BottleItem _belongingBottle;

		// Token: 0x04000FAE RID: 4014
		private Cell _belongingCell;

		// Token: 0x04000FAF RID: 4015
		private Vector3 _viewOffset;

		// Token: 0x04000FB0 RID: 4016
		private bool _isOnQuestionMark;

		// Token: 0x04000FB1 RID: 4017
		private bool _isOpen;

		// Token: 0x04000FB2 RID: 4018
		private SortingService _sortingService;
	}
}
