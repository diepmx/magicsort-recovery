using System;
using System.Collections.Generic;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;
using Modules.Infrastructure.Common.Scripts.Component;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Woodbox
{
	// Token: 0x0200042E RID: 1070
	public class WoodboxItem : ABlockerItem
	{
		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x06001A8B RID: 6795 RVA: 0x00009264 File Offset: 0x00007464
		public override bool IsOverlay
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001A8C RID: 6796 RVA: 0x00009267 File Offset: 0x00007467
		protected override void OnInitialize()
		{
		}

		// Token: 0x06001A8D RID: 6797 RVA: 0x00009269 File Offset: 0x00007469
		protected override void OnSpawn()
		{
		}

		// Token: 0x06001A8E RID: 6798 RVA: 0x0000926B File Offset: 0x0000746B
		public void Prepare(Vector3 viewOffset, Sorting sorting, BottleItem belongingBottle, List<BottleItem> belongingBottles, WoodboxKeyType woodboxKeyType, int blockerVariant)
		{
		}

		// Token: 0x06001A8F RID: 6799 RVA: 0x0000926D File Offset: 0x0000746D
		public void HideInnerItems()
		{
		}

		// Token: 0x06001A90 RID: 6800 RVA: 0x0000926F File Offset: 0x0000746F
		protected override void OnRecycle()
		{
		}

		// Token: 0x06001A91 RID: 6801 RVA: 0x00028B7C File Offset: 0x00026D7C
		public WoodboxKeyType GetWoodboxKeyType()
		{
			return (WoodboxKeyType)0;
		}

		// Token: 0x06001A92 RID: 6802 RVA: 0x00009271 File Offset: 0x00007471
		public override bool IsSelectableAsOrigin()
		{
			return false;
		}

		// Token: 0x06001A93 RID: 6803 RVA: 0x00009274 File Offset: 0x00007474
		public override bool IsSelectableAsTarget(BottleItem bottleItem, ColorId waterColorId)
		{
			return false;
		}

		// Token: 0x06001A94 RID: 6804 RVA: 0x00009277 File Offset: 0x00007477
		public override void Show()
		{
		}

		// Token: 0x06001A95 RID: 6805 RVA: 0x00009279 File Offset: 0x00007479
		public override void Hide()
		{
		}

		// Token: 0x06001A96 RID: 6806 RVA: 0x00028B94 File Offset: 0x00026D94
		public Vector3 GetKeyTargetPosition()
		{
			return default(Vector3);
		}

		// Token: 0x06001A97 RID: 6807 RVA: 0x0000927B File Offset: 0x0000747B
		public void Complete(bool isKeyOnQuestionMark, float revealDelay, bool immediate = false)
		{
		}

		// Token: 0x06001A98 RID: 6808 RVA: 0x0000927D File Offset: 0x0000747D
		private void PlayCompleteAnimation(float keyRevealDelay, bool immediate = false)
		{
		}

		// Token: 0x06001A99 RID: 6809 RVA: 0x0000927F File Offset: 0x0000747F
		public override bool IsParentedToBottle()
		{
			return false;
		}

		// Token: 0x06001A9A RID: 6810 RVA: 0x00009282 File Offset: 0x00007482
		public int GetBelongingBottleCount()
		{
			return 0;
		}

		// Token: 0x06001A9B RID: 6811 RVA: 0x00009285 File Offset: 0x00007485
		public void SetKeyItem(WoodboxKeyItem keyItem)
		{
		}

		// Token: 0x06001A9C RID: 6812 RVA: 0x00009287 File Offset: 0x00007487
		public WoodboxKeyItem GetKeyItem()
		{
			return null;
		}

		// Token: 0x06001A9D RID: 6813 RVA: 0x00028BAC File Offset: 0x00026DAC
		public override Vector3 GetSnitchTargetPosition()
		{
			return default(Vector3);
		}

		// Token: 0x06001A9E RID: 6814 RVA: 0x0000928A File Offset: 0x0000748A
		public override BottleItem GetBelongingBottle()
		{
			return null;
		}

		// Token: 0x06001A9F RID: 6815 RVA: 0x0000928D File Offset: 0x0000748D
		public override void OnRevealSelected()
		{
		}

		// Token: 0x06001AA0 RID: 6816 RVA: 0x0000928F File Offset: 0x0000748F
		public override void OnRevealDeselected()
		{
		}

		// Token: 0x06001AA1 RID: 6817 RVA: 0x00009291 File Offset: 0x00007491
		public override bool IsRevealable()
		{
			return false;
		}

		// Token: 0x06001AA2 RID: 6818 RVA: 0x00009294 File Offset: 0x00007494
		public override void OnRevealPerformed()
		{
		}

		// Token: 0x04000E5B RID: 3675
		private WoodboxKeyType _woodboxKeyType;

		// Token: 0x04000E5C RID: 3676
		private WoodboxView _woodboxView;

		// Token: 0x04000E5D RID: 3677
		private BottleItem _belongingBottle;

		// Token: 0x04000E5E RID: 3678
		private List<BottleItem> _belongingBottles;

		// Token: 0x04000E5F RID: 3679
		private WoodboxKeyItem _woodboxKeyItem;

		// Token: 0x04000E60 RID: 3680
		private SortingService _sortingService;
	}
}
