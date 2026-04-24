using System;
using Modules.Infrastructure.UI.Common.Scripts;
using Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Bottle;

namespace Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Frog
{
	// Token: 0x0200009B RID: 155
	public class EditorFrogItem : EditorABlockerItem
	{
		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060003CD RID: 973 RVA: 0x00002E51 File Offset: 0x00001051
		public override bool BottleVisibilityBlocker { get; }

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060003CE RID: 974 RVA: 0x00002E59 File Offset: 0x00001059
		public override bool IsOverlay
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060003CF RID: 975 RVA: 0x00002E5C File Offset: 0x0000105C
		protected override void OnInitialize()
		{
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x00002E5E File Offset: 0x0000105E
		protected override void OnSpawn()
		{
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x00002E60 File Offset: 0x00001060
		public void Prepare(Sorting sorting, EditorBottleItem belongingBottle, int id)
		{
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x00002E62 File Offset: 0x00001062
		public int GetId()
		{
			return 0;
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x00002E65 File Offset: 0x00001065
		protected override void OnRecycle()
		{
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x00002E67 File Offset: 0x00001067
		public override void Show()
		{
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x00002E69 File Offset: 0x00001069
		public override void Hide()
		{
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x00002E6B File Offset: 0x0000106B
		public override EditorBottleItem GetBelongingBottle()
		{
			return null;
		}

		// Token: 0x04000241 RID: 577
		private EditorFrogView _view;

		// Token: 0x04000242 RID: 578
		private EditorBottleItem _belongingBottle;

		// Token: 0x04000243 RID: 579
		private bool _isOnQuestionMark;

		// Token: 0x04000244 RID: 580
		private int _id;
	}
}
