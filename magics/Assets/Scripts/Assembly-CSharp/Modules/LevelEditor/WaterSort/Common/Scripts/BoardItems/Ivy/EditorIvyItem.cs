using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;
using Modules.Infrastructure.UI.Common.Scripts;
using Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Bottle;

namespace Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Ivy
{
	// Token: 0x02000095 RID: 149
	public class EditorIvyItem : EditorABlockerItem
	{
		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000385 RID: 901 RVA: 0x00002D8A File Offset: 0x00000F8A
		public override bool BottleVisibilityBlocker { get; }

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000386 RID: 902 RVA: 0x00002D92 File Offset: 0x00000F92
		public override bool IsOverlay
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000387 RID: 903 RVA: 0x00002D95 File Offset: 0x00000F95
		protected override void OnInitialize()
		{
		}

		// Token: 0x06000388 RID: 904 RVA: 0x00002D97 File Offset: 0x00000F97
		protected override void OnSpawn()
		{
		}

		// Token: 0x06000389 RID: 905 RVA: 0x00002D99 File Offset: 0x00000F99
		public void Prepare(Sorting sorting, EditorBottleItem belongingBottle, ColorAndColorId colorAndColorId)
		{
		}

		// Token: 0x0600038A RID: 906 RVA: 0x00027904 File Offset: 0x00025B04
		public ColorId GetColorId()
		{
			return ColorId.LBLUE;
		}

		// Token: 0x0600038B RID: 907 RVA: 0x00002D9B File Offset: 0x00000F9B
		protected override void OnRecycle()
		{
		}

		// Token: 0x0600038C RID: 908 RVA: 0x00002D9D File Offset: 0x00000F9D
		public override void Show()
		{
		}

		// Token: 0x0600038D RID: 909 RVA: 0x00002D9F File Offset: 0x00000F9F
		public override void Hide()
		{
		}

		// Token: 0x0600038E RID: 910 RVA: 0x00002DA1 File Offset: 0x00000FA1
		public override EditorBottleItem GetBelongingBottle()
		{
			return null;
		}

		// Token: 0x0400022D RID: 557
		private EditorIvyView _ivyView;

		// Token: 0x0400022E RID: 558
		private EditorBottleItem _belongingBottle;

		// Token: 0x0400022F RID: 559
		private bool _isOnQuestionMark;

		// Token: 0x04000230 RID: 560
		private int _height;

		// Token: 0x04000231 RID: 561
		private ColorId _colorId;
	}
}
