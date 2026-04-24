using System;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Woodbox;
using Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Bottle;
using UnityEngine;

namespace Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Woodbox
{
	// Token: 0x02000082 RID: 130
	public class EditorWoodboxKeyItem : EditorABlockerItem
	{
		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060002A6 RID: 678 RVA: 0x00002B14 File Offset: 0x00000D14
		public override bool BottleVisibilityBlocker
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060002A7 RID: 679 RVA: 0x00002B17 File Offset: 0x00000D17
		public override bool IsOverlay
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x00002B1A File Offset: 0x00000D1A
		protected override void OnInitialize()
		{
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x00002B1C File Offset: 0x00000D1C
		protected override void OnSpawn()
		{
		}

		// Token: 0x060002AA RID: 682 RVA: 0x00002B1E File Offset: 0x00000D1E
		public void Prepare(Vector3 localPosition, EditorCell belongingCell, EditorBottleItem belongingBottle, WoodboxKeyType woodboxKeyType)
		{
		}

		// Token: 0x060002AB RID: 683 RVA: 0x00002B20 File Offset: 0x00000D20
		protected override void OnRecycle()
		{
		}

		// Token: 0x060002AC RID: 684 RVA: 0x00002B22 File Offset: 0x00000D22
		public override void Show()
		{
		}

		// Token: 0x060002AD RID: 685 RVA: 0x00002B24 File Offset: 0x00000D24
		public override void Hide()
		{
		}

		// Token: 0x060002AE RID: 686 RVA: 0x00002B26 File Offset: 0x00000D26
		public override bool IsParentedToBottle()
		{
			return false;
		}

		// Token: 0x060002AF RID: 687 RVA: 0x00002B29 File Offset: 0x00000D29
		public override EditorBottleItem GetBelongingBottle()
		{
			return null;
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x0002788C File Offset: 0x00025A8C
		public WoodboxKeyType GetWoodboxKeyType()
		{
			return (WoodboxKeyType)0;
		}

		// Token: 0x040001EB RID: 491
		private EditorWoodboxKeyView _woodboxView;

		// Token: 0x040001EC RID: 492
		private EditorBottleItem _belongingBottle;

		// Token: 0x040001ED RID: 493
		private EditorCell _belongingCell;

		// Token: 0x040001EE RID: 494
		private WoodboxKeyType _woodboxKeyType;
	}
}
