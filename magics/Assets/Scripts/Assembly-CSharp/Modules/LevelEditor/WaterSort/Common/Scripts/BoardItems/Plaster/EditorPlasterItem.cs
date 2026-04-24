using System;
using Modules.Infrastructure.UI.Common.Scripts;
using Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Bottle;
using UnityEngine;

namespace Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Plaster
{
	// Token: 0x0200008F RID: 143
	public class EditorPlasterItem : EditorABlockerItem
	{
		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000347 RID: 839 RVA: 0x00002CCE File Offset: 0x00000ECE
		public override bool BottleVisibilityBlocker
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000348 RID: 840 RVA: 0x00002CD1 File Offset: 0x00000ED1
		public override bool IsOverlay
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000349 RID: 841 RVA: 0x00002CD4 File Offset: 0x00000ED4
		protected override void OnInitialize()
		{
		}

		// Token: 0x0600034A RID: 842 RVA: 0x00002CD6 File Offset: 0x00000ED6
		protected override void OnSpawn()
		{
		}

		// Token: 0x0600034B RID: 843 RVA: 0x00002CD8 File Offset: 0x00000ED8
		public void Prepare(Vector3 localPosition, Sorting sorting, EditorBottleItem belongingBottle)
		{
		}

		// Token: 0x0600034C RID: 844 RVA: 0x00002CDA File Offset: 0x00000EDA
		protected override void OnRecycle()
		{
		}

		// Token: 0x0600034D RID: 845 RVA: 0x00002CDC File Offset: 0x00000EDC
		public override void Show()
		{
		}

		// Token: 0x0600034E RID: 846 RVA: 0x00002CDE File Offset: 0x00000EDE
		public override void Hide()
		{
		}

		// Token: 0x0600034F RID: 847 RVA: 0x00002CE0 File Offset: 0x00000EE0
		public override bool IsParentedToBottle()
		{
			return false;
		}

		// Token: 0x06000350 RID: 848 RVA: 0x00002CE3 File Offset: 0x00000EE3
		public override EditorBottleItem GetBelongingBottle()
		{
			return null;
		}

		// Token: 0x04000219 RID: 537
		private EditorPlasterView _plasterView;

		// Token: 0x0400021A RID: 538
		private EditorBottleItem _belongingBottle;
	}
}
