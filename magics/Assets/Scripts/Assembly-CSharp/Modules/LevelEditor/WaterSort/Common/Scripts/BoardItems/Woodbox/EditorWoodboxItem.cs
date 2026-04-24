using System;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Woodbox;
using Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Bottle;
using UnityEngine;

namespace Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Woodbox
{
	// Token: 0x02000081 RID: 129
	public class EditorWoodboxItem : EditorABlockerItem
	{
		// Token: 0x1700005C RID: 92
		// (get) Token: 0x0600029A RID: 666 RVA: 0x00002AF4 File Offset: 0x00000CF4
		public override bool BottleVisibilityBlocker
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x0600029B RID: 667 RVA: 0x00002AF7 File Offset: 0x00000CF7
		public override bool IsOverlay
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600029C RID: 668 RVA: 0x00002AFA File Offset: 0x00000CFA
		protected override void OnInitialize()
		{
		}

		// Token: 0x0600029D RID: 669 RVA: 0x00002AFC File Offset: 0x00000CFC
		protected override void OnSpawn()
		{
		}

		// Token: 0x0600029E RID: 670 RVA: 0x00002AFE File Offset: 0x00000CFE
		public void Prepare(Vector3 localPosition, EditorBottleItem belongingBottle, WoodboxKeyType keyType)
		{
		}

		// Token: 0x0600029F RID: 671 RVA: 0x00002B00 File Offset: 0x00000D00
		protected override void OnRecycle()
		{
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x00002B02 File Offset: 0x00000D02
		public override void Show()
		{
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x00002B04 File Offset: 0x00000D04
		public override void Hide()
		{
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x00002B06 File Offset: 0x00000D06
		public override bool IsParentedToBottle()
		{
			return false;
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x00002B09 File Offset: 0x00000D09
		public override EditorBottleItem GetBelongingBottle()
		{
			return null;
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x00027874 File Offset: 0x00025A74
		public WoodboxKeyType GetWoodboxKeyType()
		{
			return (WoodboxKeyType)0;
		}

		// Token: 0x040001E8 RID: 488
		private EditorWoodboxView _woodboxView;

		// Token: 0x040001E9 RID: 489
		private EditorBottleItem _belongingBottle;

		// Token: 0x040001EA RID: 490
		private WoodboxKeyType _keyType;
	}
}
