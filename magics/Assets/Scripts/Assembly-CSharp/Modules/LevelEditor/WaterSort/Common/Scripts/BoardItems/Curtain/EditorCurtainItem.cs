using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;
using Modules.Infrastructure.UI.Common.Scripts;
using Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Bottle;
using UnityEngine;

namespace Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Curtain
{
	// Token: 0x020000A2 RID: 162
	public class EditorCurtainItem : EditorABlockerItem
	{
		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000419 RID: 1049 RVA: 0x00002F37 File Offset: 0x00001137
		public override bool BottleVisibilityBlocker
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x0600041A RID: 1050 RVA: 0x00002F3A File Offset: 0x0000113A
		public override bool IsOverlay
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x00002F3D File Offset: 0x0000113D
		protected override void OnInitialize()
		{
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x00002F3F File Offset: 0x0000113F
		protected override void OnSpawn()
		{
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x00002F41 File Offset: 0x00001141
		public void Prepare(Vector3 localPosition, Sorting sorting, EditorBottleItem belongingBottle, ColorAndColorId colorAndColorId)
		{
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x00002F43 File Offset: 0x00001143
		protected override void OnRecycle()
		{
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x00002F45 File Offset: 0x00001145
		public override void Show()
		{
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x00002F47 File Offset: 0x00001147
		public override void Hide()
		{
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x00002F49 File Offset: 0x00001149
		public ColorAndColorId GetColorAndColorId()
		{
			return null;
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x00027934 File Offset: 0x00025B34
		public ColorId GetColorId()
		{
			return ColorId.LBLUE;
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x00002F4C File Offset: 0x0000114C
		public override bool IsParentedToBottle()
		{
			return false;
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x00002F4F File Offset: 0x0000114F
		public override EditorBottleItem GetBelongingBottle()
		{
			return null;
		}

		// Token: 0x0400025A RID: 602
		private EditorCurtainView _curtainView;

		// Token: 0x0400025B RID: 603
		private EditorBottleItem _belongingBottle;

		// Token: 0x0400025C RID: 604
		private ColorAndColorId _colorAndColorId;
	}
}
