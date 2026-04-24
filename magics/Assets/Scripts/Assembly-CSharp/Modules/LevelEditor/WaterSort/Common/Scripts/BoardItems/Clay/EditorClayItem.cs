using System;
using Modules.Infrastructure.UI.Common.Scripts;
using Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Bottle;
using UnityEngine;

namespace Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Clay
{
	// Token: 0x020000A4 RID: 164
	public class EditorClayItem : EditorABlockerItem
	{
		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000432 RID: 1074 RVA: 0x00002F7A File Offset: 0x0000117A
		public override bool BottleVisibilityBlocker
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000433 RID: 1075 RVA: 0x00002F7D File Offset: 0x0000117D
		public override bool IsOverlay
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x00002F80 File Offset: 0x00001180
		protected override void OnInitialize()
		{
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x00002F82 File Offset: 0x00001182
		protected override void OnSpawn()
		{
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x00002F84 File Offset: 0x00001184
		public void Prepare(Vector3 localPosition, Sorting sorting, EditorBottleItem belongingBottle)
		{
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x00002F86 File Offset: 0x00001186
		protected override void OnRecycle()
		{
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x00002F88 File Offset: 0x00001188
		public override void Show()
		{
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x00002F8A File Offset: 0x0000118A
		public override void Hide()
		{
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x00002F8C File Offset: 0x0000118C
		public override bool IsParentedToBottle()
		{
			return false;
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x00002F8F File Offset: 0x0000118F
		public override EditorBottleItem GetBelongingBottle()
		{
			return null;
		}

		// Token: 0x0400025F RID: 607
		private EditorClayView _clayView;

		// Token: 0x04000260 RID: 608
		private EditorBottleItem _belongingBottle;
	}
}
