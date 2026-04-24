using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Water;
using Modules.Contexts.GamePlay.Levels.Scripts.Cell;
using Modules.Infrastructure.Common.Scripts.Component;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Duck
{
	// Token: 0x02000476 RID: 1142
	public class DuckItem : ABlockerItem, IRevealableItem
	{
		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x06001EC7 RID: 7879 RVA: 0x0000A7EE File Offset: 0x000089EE
		public override bool IsOverlay
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x06001EC8 RID: 7880 RVA: 0x0000A7F1 File Offset: 0x000089F1
		// (set) Token: 0x06001EC9 RID: 7881 RVA: 0x0000A7F9 File Offset: 0x000089F9
		public bool IsRevealed { get; private set; }

		// Token: 0x06001ECA RID: 7882 RVA: 0x0000A802 File Offset: 0x00008A02
		protected override void OnInitialize()
		{
		}

		// Token: 0x06001ECB RID: 7883 RVA: 0x0000A804 File Offset: 0x00008A04
		protected override void OnSpawn()
		{
		}

		// Token: 0x06001ECC RID: 7884 RVA: 0x0000A806 File Offset: 0x00008A06
		public void Prepare(Vector3 viewOffset, Sorting sorting, DuckHouseItem duckHouseItem, BottleItem belongingBottle, Cell belongingCell, DuckType duckType)
		{
		}

		// Token: 0x06001ECD RID: 7885 RVA: 0x0000A808 File Offset: 0x00008A08
		protected override void OnRecycle()
		{
		}

		// Token: 0x06001ECE RID: 7886 RVA: 0x0000A80A File Offset: 0x00008A0A
		public override void OnWaterRotate(float rotation, Vector3 rotationRelatedWorldPosition, int index)
		{
		}

		// Token: 0x06001ECF RID: 7887 RVA: 0x0000A80C File Offset: 0x00008A0C
		public override void OnBottleWatersUpdated(WaterItem topWaterItem)
		{
		}

		// Token: 0x06001ED0 RID: 7888 RVA: 0x0000A80E File Offset: 0x00008A0E
		private void Complete()
		{
		}

		// Token: 0x06001ED1 RID: 7889 RVA: 0x0000A810 File Offset: 0x00008A10
		private void CompleteBySnitch()
		{
		}

		// Token: 0x06001ED2 RID: 7890 RVA: 0x0000A812 File Offset: 0x00008A12
		private void PlayCompleteAnimation()
		{
		}

		// Token: 0x06001ED3 RID: 7891 RVA: 0x0000A814 File Offset: 0x00008A14
		private void RevealItem()
		{
		}

		// Token: 0x06001ED4 RID: 7892 RVA: 0x0000A816 File Offset: 0x00008A16
		public override void Show()
		{
		}

		// Token: 0x06001ED5 RID: 7893 RVA: 0x0000A818 File Offset: 0x00008A18
		public override void Hide()
		{
		}

		// Token: 0x06001ED6 RID: 7894 RVA: 0x0000A81A File Offset: 0x00008A1A
		public override bool IsSelectableAsSnitchTarget()
		{
			return false;
		}

		// Token: 0x06001ED7 RID: 7895 RVA: 0x0000A81D File Offset: 0x00008A1D
		public override void OnSnitchPerformed()
		{
		}

		// Token: 0x06001ED8 RID: 7896 RVA: 0x0000A81F File Offset: 0x00008A1F
		public override BottleItem GetBelongingBottle()
		{
			return null;
		}

		// Token: 0x06001ED9 RID: 7897 RVA: 0x0000A822 File Offset: 0x00008A22
		private void PlayCompletedBySnitch()
		{
		}

		// Token: 0x06001EDA RID: 7898 RVA: 0x0000A824 File Offset: 0x00008A24
		public void SetBelongingCell(Cell cell)
		{
		}

		// Token: 0x040010B8 RID: 4280
		private DuckView _view;

		// Token: 0x040010B9 RID: 4281
		private DuckHouseItem _belongingDuckHouseItem;

		// Token: 0x040010BA RID: 4282
		private Cell _belongingCell;

		// Token: 0x040010BB RID: 4283
		private BottleItem _belongingBottle;

		// Token: 0x040010BC RID: 4284
		private readonly Quaternion _initialRotation;

		// Token: 0x040010BD RID: 4285
		private Vector3 _viewOffset;

		// Token: 0x040010BE RID: 4286
		private bool _isOnQuestionMark;

		// Token: 0x040010BF RID: 4287
		private const float QuestionMarkKeyRevealDelay = 0.4f;

		// Token: 0x040010C0 RID: 4288
		private bool _isBelongingWoodboxTargetedBySnitch;

		// Token: 0x040010C1 RID: 4289
		private DuckType _duckType;
	}
}
