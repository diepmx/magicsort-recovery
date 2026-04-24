using System;
using Modules.Infrastructure.UI.Common.Scripts;
using Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Bottle;

namespace Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Toggle
{
	// Token: 0x02000087 RID: 135
	public class EditorToggleItem : EditorABlockerItem
	{
		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060002E2 RID: 738 RVA: 0x00002BBD File Offset: 0x00000DBD
		public override bool BottleVisibilityBlocker { get; }

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060002E3 RID: 739 RVA: 0x00002BC5 File Offset: 0x00000DC5
		public override bool IsOverlay
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x00002BC8 File Offset: 0x00000DC8
		protected override void OnInitialize()
		{
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x00002BCA File Offset: 0x00000DCA
		protected override void OnSpawn()
		{
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x00002BCC File Offset: 0x00000DCC
		public void Prepare(Sorting sorting, EditorBottleItem belongingBottle, bool isOn)
		{
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x00002BCE File Offset: 0x00000DCE
		public void Toggle()
		{
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x00002BD0 File Offset: 0x00000DD0
		public bool IsOn()
		{
			return false;
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x00002BD3 File Offset: 0x00000DD3
		protected override void OnRecycle()
		{
		}

		// Token: 0x060002EA RID: 746 RVA: 0x00002BD5 File Offset: 0x00000DD5
		public override void Show()
		{
		}

		// Token: 0x060002EB RID: 747 RVA: 0x00002BD7 File Offset: 0x00000DD7
		public override void Hide()
		{
		}

		// Token: 0x060002EC RID: 748 RVA: 0x00002BD9 File Offset: 0x00000DD9
		public override EditorBottleItem GetBelongingBottle()
		{
			return null;
		}

		// Token: 0x04000201 RID: 513
		private EditorToggleView _toggleView;

		// Token: 0x04000202 RID: 514
		private EditorBottleItem _belongingBottle;

		// Token: 0x04000203 RID: 515
		private bool _isOn;
	}
}
