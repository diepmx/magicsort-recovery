using System;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Duck;
using Modules.Infrastructure.UI.Common.Scripts;
using Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Bottle;

namespace Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Duck
{
	// Token: 0x020000A0 RID: 160
	public class EditorDuckItem : EditorABlockerItem
	{
		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000405 RID: 1029 RVA: 0x00002EFD File Offset: 0x000010FD
		public override bool BottleVisibilityBlocker { get; }

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000406 RID: 1030 RVA: 0x00002F05 File Offset: 0x00001105
		public override bool IsOverlay
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x00002F08 File Offset: 0x00001108
		protected override void OnInitialize()
		{
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x00002F0A File Offset: 0x0000110A
		protected override void OnSpawn()
		{
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x00002F0C File Offset: 0x0000110C
		public void Prepare(Sorting sorting, EditorBottleItem belongingBottle, EditorCell belongingCell, DuckType duckType)
		{
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x0002791C File Offset: 0x00025B1C
		public DuckType GetDuckType()
		{
			return (DuckType)0;
		}

		// Token: 0x0600040B RID: 1035 RVA: 0x00002F0E File Offset: 0x0000110E
		protected override void OnRecycle()
		{
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x00002F10 File Offset: 0x00001110
		public override void Show()
		{
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x00002F12 File Offset: 0x00001112
		public override void Hide()
		{
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x00002F14 File Offset: 0x00001114
		public override EditorBottleItem GetBelongingBottle()
		{
			return null;
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x00002F17 File Offset: 0x00001117
		private void PlayCompletedBySnitch()
		{
		}

		// Token: 0x04000255 RID: 597
		private EditorDuckView _view;

		// Token: 0x04000256 RID: 598
		private EditorCell _belongingCell;

		// Token: 0x04000257 RID: 599
		private EditorBottleItem _belongingBottle;

		// Token: 0x04000258 RID: 600
		private DuckType _duckType;
	}
}
