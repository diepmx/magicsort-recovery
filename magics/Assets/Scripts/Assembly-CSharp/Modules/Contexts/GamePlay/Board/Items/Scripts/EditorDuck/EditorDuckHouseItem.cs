using System;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Duck;
using Modules.Infrastructure.UI.Common.Scripts;
using Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems;
using Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Bottle;
using Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Duck;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.EditorDuck
{
	// Token: 0x0200042A RID: 1066
	public class EditorDuckHouseItem : EditorABlockerItem
	{
		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x06001A23 RID: 6691 RVA: 0x00008F38 File Offset: 0x00007138
		public override bool BottleVisibilityBlocker { get; }

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x06001A24 RID: 6692 RVA: 0x00008F40 File Offset: 0x00007140
		public override bool IsOverlay
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001A25 RID: 6693 RVA: 0x00008F43 File Offset: 0x00007143
		protected override void OnInitialize()
		{
		}

		// Token: 0x06001A26 RID: 6694 RVA: 0x00008F45 File Offset: 0x00007145
		protected override void OnSpawn()
		{
		}

		// Token: 0x06001A27 RID: 6695 RVA: 0x00008F47 File Offset: 0x00007147
		public void Prepare(Sorting sorting, EditorBottleItem belongingBottle, DuckType duckType)
		{
		}

		// Token: 0x06001A28 RID: 6696 RVA: 0x00028B64 File Offset: 0x00026D64
		public DuckType GetDuckType()
		{
			return (DuckType)0;
		}

		// Token: 0x06001A29 RID: 6697 RVA: 0x00008F49 File Offset: 0x00007149
		protected override void OnRecycle()
		{
		}

		// Token: 0x06001A2A RID: 6698 RVA: 0x00008F4B File Offset: 0x0000714B
		public override void Show()
		{
		}

		// Token: 0x06001A2B RID: 6699 RVA: 0x00008F4D File Offset: 0x0000714D
		public override void Hide()
		{
		}

		// Token: 0x06001A2C RID: 6700 RVA: 0x00008F4F File Offset: 0x0000714F
		public override bool IsParentedToBottle()
		{
			return false;
		}

		// Token: 0x06001A2D RID: 6701 RVA: 0x00008F52 File Offset: 0x00007152
		public override EditorBottleItem GetBelongingBottle()
		{
			return null;
		}

		// Token: 0x04000E2B RID: 3627
		private EditorDuckHouseView _view;

		// Token: 0x04000E2C RID: 3628
		private EditorBottleItem _belongingBottle;

		// Token: 0x04000E2D RID: 3629
		private DuckType _duckType;
	}
}
