using System;
using Modules.Infrastructure.UI.Common.Scripts;
using Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Bottle;

namespace Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Safe
{
	// Token: 0x0200008B RID: 139
	public class EditorSafeItem : EditorABlockerItem
	{
		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600030D RID: 781 RVA: 0x00002C37 File Offset: 0x00000E37
		public override bool BottleVisibilityBlocker { get; }

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600030E RID: 782 RVA: 0x00002C3F File Offset: 0x00000E3F
		public override bool IsOverlay
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600030F RID: 783 RVA: 0x00002C42 File Offset: 0x00000E42
		protected override void OnInitialize()
		{
		}

		// Token: 0x06000310 RID: 784 RVA: 0x00002C44 File Offset: 0x00000E44
		protected override void OnSpawn()
		{
		}

		// Token: 0x06000311 RID: 785 RVA: 0x00002C46 File Offset: 0x00000E46
		public void Prepare(Sorting sorting, EditorBottleItem belongingBottle, int requiredAmount, SafeType safeType)
		{
		}

		// Token: 0x06000312 RID: 786 RVA: 0x00002C48 File Offset: 0x00000E48
		public void ShowCanvas()
		{
		}

		// Token: 0x06000313 RID: 787 RVA: 0x00002C4A File Offset: 0x00000E4A
		private void OnUpdatedRequiredAmount(SafeType safeType, int amount)
		{
		}

		// Token: 0x06000314 RID: 788 RVA: 0x00002C4C File Offset: 0x00000E4C
		private void UpdateRequiredAmount(int requiredAmount)
		{
		}

		// Token: 0x06000315 RID: 789 RVA: 0x00002C4E File Offset: 0x00000E4E
		public int GetRequiredAmount()
		{
			return 0;
		}

		// Token: 0x06000316 RID: 790 RVA: 0x00002C51 File Offset: 0x00000E51
		protected override void OnRecycle()
		{
		}

		// Token: 0x06000317 RID: 791 RVA: 0x00002C53 File Offset: 0x00000E53
		public override void Show()
		{
		}

		// Token: 0x06000318 RID: 792 RVA: 0x00002C55 File Offset: 0x00000E55
		public override void Hide()
		{
		}

		// Token: 0x06000319 RID: 793 RVA: 0x00002C57 File Offset: 0x00000E57
		public override bool IsParentedToBottle()
		{
			return false;
		}

		// Token: 0x0600031A RID: 794 RVA: 0x00002C5A File Offset: 0x00000E5A
		public override EditorBottleItem GetBelongingBottle()
		{
			return null;
		}

		// Token: 0x0600031B RID: 795 RVA: 0x000278D4 File Offset: 0x00025AD4
		public SafeType GetSafeType()
		{
			return (SafeType)0;
		}

		// Token: 0x0400020C RID: 524
		private EditorSafeView _view;

		// Token: 0x0400020D RID: 525
		private EditorBottleItem _belongingBottle;

		// Token: 0x0400020E RID: 526
		private int _requiredAmount;

		// Token: 0x0400020F RID: 527
		private SafeType _safeType;
	}
}
