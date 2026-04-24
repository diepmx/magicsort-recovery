using System;
using System.Collections.Generic;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;
using Modules.Infrastructure.UI.Common.Scripts;

namespace Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Water
{
	// Token: 0x02000085 RID: 133
	public class EditorWaterItem : EditorAItem
	{
		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060002C2 RID: 706 RVA: 0x00002B60 File Offset: 0x00000D60
		// (set) Token: 0x060002C3 RID: 707 RVA: 0x00002B68 File Offset: 0x00000D68
		public int Height { get; private set; }

		// Token: 0x060002C4 RID: 708 RVA: 0x00002B71 File Offset: 0x00000D71
		protected override void OnInitialize()
		{
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x00002B73 File Offset: 0x00000D73
		protected override void OnSpawn()
		{
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x00002B75 File Offset: 0x00000D75
		public void Prepare(int height, int index, ColorAndColorId colorAndColorId, Sorting sorting)
		{
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x00002B77 File Offset: 0x00000D77
		public void SetTargetHeight(int targetHeight, int watersHeightBelow)
		{
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x00002B79 File Offset: 0x00000D79
		protected override void OnRecycle()
		{
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x00002B7B File Offset: 0x00000D7B
		public override void Hide()
		{
		}

		// Token: 0x060002CA RID: 714 RVA: 0x00002B7D File Offset: 0x00000D7D
		public override void Show()
		{
		}

		// Token: 0x060002CB RID: 715 RVA: 0x00002B7F File Offset: 0x00000D7F
		public int GetEllipseSortOrder()
		{
			return 0;
		}

		// Token: 0x060002CC RID: 716 RVA: 0x00002B82 File Offset: 0x00000D82
		public void SetWaterOrder(int order)
		{
		}

		// Token: 0x060002CD RID: 717 RVA: 0x00002B84 File Offset: 0x00000D84
		public int GetWaterOrder()
		{
			return 0;
		}

		// Token: 0x060002CE RID: 718 RVA: 0x00002B87 File Offset: 0x00000D87
		public void SetHeight(int height)
		{
		}

		// Token: 0x060002CF RID: 719 RVA: 0x00002B89 File Offset: 0x00000D89
		public bool IsVisible()
		{
			return false;
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x00002B8C File Offset: 0x00000D8C
		public void SetVisible(bool isVisible)
		{
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x00002B8E File Offset: 0x00000D8E
		public void SetColor(ColorAndColorId colorAndColorId)
		{
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x00002B90 File Offset: 0x00000D90
		public ColorAndColorId GetColorAndColorId()
		{
			return null;
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x000278A4 File Offset: 0x00025AA4
		public ColorId GetColorId()
		{
			return ColorId.LBLUE;
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x00002B93 File Offset: 0x00000D93
		public List<EditorABlockerItem> GetBlockers()
		{
			return null;
		}

		// Token: 0x040001F4 RID: 500
		private EditorWaterView _waterView;

		// Token: 0x040001F5 RID: 501
		private int _waterOrderFromTheTop;

		// Token: 0x040001F6 RID: 502
		private bool _isVisible;

		// Token: 0x040001F7 RID: 503
		private ColorAndColorId _colorAndColorId;

		// Token: 0x040001F8 RID: 504
		private List<EditorABlockerItem> _blockers;

		// Token: 0x040001F9 RID: 505
		private List<EditorAItem> _overItemsToRecycle;

		// Token: 0x040001FA RID: 506
		private int _targetHeight;

		// Token: 0x040001FB RID: 507
		private int _watersHeightBelow;
	}
}
