using System;
using System.Collections.Generic;
using DG.Tweening;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Woodbox
{
	// Token: 0x02000437 RID: 1079
	public class WoodboxView : AItemView
	{
		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x06001AD8 RID: 6872 RVA: 0x0000935F File Offset: 0x0000755F
		public WoodBoxAnimationConfig WoodboxConfig
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06001AD9 RID: 6873 RVA: 0x00009362 File Offset: 0x00007562
		public override void Initialize()
		{
		}

		// Token: 0x06001ADA RID: 6874 RVA: 0x00009364 File Offset: 0x00007564
		public override void Spawn()
		{
		}

		// Token: 0x06001ADB RID: 6875 RVA: 0x00009366 File Offset: 0x00007566
		private void SetVariant(int blockerVariant)
		{
		}

		// Token: 0x06001ADC RID: 6876 RVA: 0x00009368 File Offset: 0x00007568
		public void Prepare(Sorting sorting, int bottlesCount, WoodboxKeyType woodboxKeyType, int blockerVariant)
		{
		}

		// Token: 0x06001ADD RID: 6877 RVA: 0x0000936A File Offset: 0x0000756A
		private void SetLockType(WoodboxKeyType woodboxKeyType)
		{
		}

		// Token: 0x06001ADE RID: 6878 RVA: 0x0000936C File Offset: 0x0000756C
		public Sequence PlayWoodboxCompleteAnimation(List<BottleItem> bottleItems, bool immediate = false)
		{
			return null;
		}

		// Token: 0x06001ADF RID: 6879 RVA: 0x0000936F File Offset: 0x0000756F
		public override void Recycle()
		{
		}

		// Token: 0x06001AE0 RID: 6880 RVA: 0x00028BDC File Offset: 0x00026DDC
		public Vector3 GetKeyTargetPositionForBox()
		{
			return default(Vector3);
		}

		// Token: 0x06001AE1 RID: 6881 RVA: 0x00009371 File Offset: 0x00007571
		public override void Show()
		{
		}

		// Token: 0x06001AE2 RID: 6882 RVA: 0x00009373 File Offset: 0x00007573
		public override void Hide()
		{
		}

		// Token: 0x06001AE3 RID: 6883 RVA: 0x00009375 File Offset: 0x00007575
		public void SetSorting(Sorting sorting)
		{
		}

		// Token: 0x06001AE4 RID: 6884 RVA: 0x00009377 File Offset: 0x00007577
		public void SetBackSorting(Sorting sorting)
		{
		}

		// Token: 0x06001AE5 RID: 6885 RVA: 0x00028BF4 File Offset: 0x00026DF4
		public Vector3 GetSnitchTargetPosition()
		{
			return default(Vector3);
		}

		// Token: 0x04000E96 RID: 3734
		[SerializeField]
		private List<WoodboxVariant> _variants;

		// Token: 0x04000E97 RID: 3735
		private WoodboxKeyType _woodboxKeyType;

		// Token: 0x04000E98 RID: 3736
		private WoodboxVariant _woodboxVariant;
	}
}
