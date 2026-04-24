using System;
using Modules.Infrastructure.UI.Common.Scripts;
using Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Bottle;
using UnityEngine;

namespace Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.MagicSeal
{
	// Token: 0x02000091 RID: 145
	public class EditorMagicSealItem : EditorABlockerItem
	{
		// Token: 0x1700006B RID: 107
		// (get) Token: 0x0600035D RID: 861 RVA: 0x00002D0B File Offset: 0x00000F0B
		public override bool BottleVisibilityBlocker { get; }

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x0600035E RID: 862 RVA: 0x00002D13 File Offset: 0x00000F13
		public override bool IsOverlay
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600035F RID: 863 RVA: 0x00002D16 File Offset: 0x00000F16
		protected override void OnInitialize()
		{
		}

		// Token: 0x06000360 RID: 864 RVA: 0x00002D18 File Offset: 0x00000F18
		protected override void OnSpawn()
		{
		}

		// Token: 0x06000361 RID: 865 RVA: 0x00002D1A File Offset: 0x00000F1A
		public void Prepare(Sorting sorting, EditorBottleItem belongingBottle, EditorCell belongingCell)
		{
		}

		// Token: 0x06000362 RID: 866 RVA: 0x00002D1C File Offset: 0x00000F1C
		protected override void OnRecycle()
		{
		}

		// Token: 0x06000363 RID: 867 RVA: 0x00002D1E File Offset: 0x00000F1E
		public override void Show()
		{
		}

		// Token: 0x06000364 RID: 868 RVA: 0x00002D20 File Offset: 0x00000F20
		public override void Hide()
		{
		}

		// Token: 0x06000365 RID: 869 RVA: 0x00002D22 File Offset: 0x00000F22
		public override EditorBottleItem GetBelongingBottle()
		{
			return null;
		}

		// Token: 0x0400021D RID: 541
		private EditorMagicSealView _view;

		// Token: 0x0400021E RID: 542
		private EditorBottleItem _belongingBottle;

		// Token: 0x0400021F RID: 543
		private EditorCell _belongingCell;

		// Token: 0x04000220 RID: 544
		private Vector3 _viewOffset;

		// Token: 0x04000221 RID: 545
		private bool _isOnQuestionMark;
	}
}
