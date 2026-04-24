using System;
using Modules.Contexts.GamePlay.Board.Common.Scripts;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Water;
using Modules.Contexts.GamePlay.Levels.Scripts.Cell;
using Modules.Contexts.GamePlay.Snitch.Scripts;
using Modules.Infrastructure.Common.Scripts.Component;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Snitch
{
	// Token: 0x02000443 RID: 1091
	public class SnitchItem : ABlockerItem
	{
		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x06001C0E RID: 7182 RVA: 0x00009A9F File Offset: 0x00007C9F
		public override bool IsOverlay
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001C0F RID: 7183 RVA: 0x00009AA2 File Offset: 0x00007CA2
		protected override void OnInitialize()
		{
		}

		// Token: 0x06001C10 RID: 7184 RVA: 0x00009AA4 File Offset: 0x00007CA4
		protected override void OnSpawn()
		{
		}

		// Token: 0x06001C11 RID: 7185 RVA: 0x00009AA6 File Offset: 0x00007CA6
		public void Prepare(Vector3 viewOffset, Sorting sorting, Cell belongingCell, BottleItem belongingBottle, SnitchSpawnInfo snitchInfo)
		{
		}

		// Token: 0x06001C12 RID: 7186 RVA: 0x00009AA8 File Offset: 0x00007CA8
		protected override void OnRecycle()
		{
		}

		// Token: 0x06001C13 RID: 7187 RVA: 0x00009AAA File Offset: 0x00007CAA
		public override void Show()
		{
		}

		// Token: 0x06001C14 RID: 7188 RVA: 0x00009AAC File Offset: 0x00007CAC
		public override void Hide()
		{
		}

		// Token: 0x06001C15 RID: 7189 RVA: 0x00009AAE File Offset: 0x00007CAE
		public override void OnWaterRotate(float rotation, Vector3 rotationRelatedWorldPosition, int index)
		{
		}

		// Token: 0x06001C16 RID: 7190 RVA: 0x00009AB0 File Offset: 0x00007CB0
		public override void OnBottleWatersUpdated(WaterItem topWaterItem)
		{
		}

		// Token: 0x06001C17 RID: 7191 RVA: 0x00009AB2 File Offset: 0x00007CB2
		private void Complete()
		{
		}

		// Token: 0x06001C18 RID: 7192 RVA: 0x00028CC0 File Offset: 0x00026EC0
		public SnitchItemType GetSnitchType()
		{
			return SnitchItemType.Normal;
		}

		// Token: 0x06001C19 RID: 7193 RVA: 0x00009AB4 File Offset: 0x00007CB4
		public Cell GetBelongingCell()
		{
			return null;
		}

		// Token: 0x06001C1A RID: 7194 RVA: 0x00009AB7 File Offset: 0x00007CB7
		public override BottleItem GetBelongingBottle()
		{
			return null;
		}

		// Token: 0x06001C1B RID: 7195 RVA: 0x00009ABA File Offset: 0x00007CBA
		public int[] GetTargetCellIndices()
		{
			return null;
		}

		// Token: 0x06001C1C RID: 7196 RVA: 0x00009ABD File Offset: 0x00007CBD
		public bool HasTargetCell()
		{
			return false;
		}

		// Token: 0x06001C1D RID: 7197 RVA: 0x00009AC0 File Offset: 0x00007CC0
		public int[] GetTargetBottleIndices()
		{
			return null;
		}

		// Token: 0x06001C1E RID: 7198 RVA: 0x00009AC3 File Offset: 0x00007CC3
		public bool HasTargetBottle()
		{
			return false;
		}

		// Token: 0x06001C1F RID: 7199 RVA: 0x00009AC6 File Offset: 0x00007CC6
		public SnitchItemView GetSnitchItemView()
		{
			return null;
		}

		// Token: 0x06001C20 RID: 7200 RVA: 0x00009AC9 File Offset: 0x00007CC9
		public void OnRedSnitchPlaceTarget()
		{
		}

		// Token: 0x06001C21 RID: 7201 RVA: 0x00009ACB File Offset: 0x00007CCB
		public void PlaySnitchSitAnimation()
		{
		}

		// Token: 0x06001C22 RID: 7202 RVA: 0x00009ACD File Offset: 0x00007CCD
		public void SetBelongingCell(Cell cell)
		{
		}

		// Token: 0x04000F1F RID: 3871
		private SnitchItemView _itemView;

		// Token: 0x04000F20 RID: 3872
		private Cell _belongingCell;

		// Token: 0x04000F21 RID: 3873
		private BottleItem _belongingBottle;

		// Token: 0x04000F22 RID: 3874
		private readonly Quaternion _initialRotation;

		// Token: 0x04000F23 RID: 3875
		private Vector3 _viewOffset;

		// Token: 0x04000F24 RID: 3876
		private SnitchSpawnInfo _snitchInfo;

		// Token: 0x04000F25 RID: 3877
		private bool _isInQuestionMarkCell;

		// Token: 0x04000F26 RID: 3878
		private SnitchInGameManager _snitchInGameManager;
	}
}
