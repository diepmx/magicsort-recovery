using System;
using System.Collections.Generic;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;
using Modules.Infrastructure.Common.Scripts.Component;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Safe
{
	// Token: 0x0200044D RID: 1101
	public class SafeItem : ABlockerItem
	{
		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x06001CA9 RID: 7337 RVA: 0x00009DB1 File Offset: 0x00007FB1
		public override bool IsOverlay
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001CAA RID: 7338 RVA: 0x00009DB4 File Offset: 0x00007FB4
		protected override void OnInitialize()
		{
		}

		// Token: 0x06001CAB RID: 7339 RVA: 0x00009DB6 File Offset: 0x00007FB6
		protected override void OnSpawn()
		{
		}

		// Token: 0x06001CAC RID: 7340 RVA: 0x00009DB8 File Offset: 0x00007FB8
		public void Prepare(Vector3 viewOffset, Sorting sorting, BottleItem belongingBottle, List<BottleItem> belongingBottles, int remainingBottleCompletions, SafeType safeType)
		{
		}

		// Token: 0x06001CAD RID: 7341 RVA: 0x00009DBA File Offset: 0x00007FBA
		protected override void OnRecycle()
		{
		}

		// Token: 0x06001CAE RID: 7342 RVA: 0x00009DBC File Offset: 0x00007FBC
		public override bool IsSelectableAsOrigin()
		{
			return false;
		}

		// Token: 0x06001CAF RID: 7343 RVA: 0x00009DBF File Offset: 0x00007FBF
		public override bool IsSelectableAsTarget(BottleItem bottleItem, ColorId waterColorId)
		{
			return false;
		}

		// Token: 0x06001CB0 RID: 7344 RVA: 0x00009DC2 File Offset: 0x00007FC2
		public override void Show()
		{
		}

		// Token: 0x06001CB1 RID: 7345 RVA: 0x00009DC4 File Offset: 0x00007FC4
		public override void Hide()
		{
		}

		// Token: 0x06001CB2 RID: 7346 RVA: 0x00009DC6 File Offset: 0x00007FC6
		public override void OnAnyBottleCompleted(BottleItem completedBottle, ColorId waterColorId)
		{
		}

		// Token: 0x06001CB3 RID: 7347 RVA: 0x00009DC8 File Offset: 0x00007FC8
		private void TryComplete()
		{
		}

		// Token: 0x06001CB4 RID: 7348 RVA: 0x00009DCA File Offset: 0x00007FCA
		private void UnlockAnimationLocks()
		{
		}

		// Token: 0x06001CB5 RID: 7349 RVA: 0x00009DCC File Offset: 0x00007FCC
		private void OnRevealed()
		{
		}

		// Token: 0x06001CB6 RID: 7350 RVA: 0x00009DCE File Offset: 0x00007FCE
		public override bool IsParentedToBottle()
		{
			return false;
		}

		// Token: 0x06001CB7 RID: 7351 RVA: 0x00009DD1 File Offset: 0x00007FD1
		public int GetBelongingBottleCount()
		{
			return 0;
		}

		// Token: 0x06001CB8 RID: 7352 RVA: 0x00028D38 File Offset: 0x00026F38
		public override Vector3 GetSnitchTargetPosition()
		{
			return default(Vector3);
		}

		// Token: 0x06001CB9 RID: 7353 RVA: 0x00009DD4 File Offset: 0x00007FD4
		public override BottleItem GetBelongingBottle()
		{
			return null;
		}

		// Token: 0x06001CBA RID: 7354 RVA: 0x00009DD7 File Offset: 0x00007FD7
		public void HideInnerItems()
		{
		}

		// Token: 0x04000F80 RID: 3968
		private SafeView _view;

		// Token: 0x04000F81 RID: 3969
		private BottleItem _belongingBottle;

		// Token: 0x04000F82 RID: 3970
		private List<BottleItem> _belongingBottles;

		// Token: 0x04000F83 RID: 3971
		private int _remainingBottleCompletions;

		// Token: 0x04000F84 RID: 3972
		private SafeType _safeType;

		// Token: 0x04000F85 RID: 3973
		private List<ColorId> _completedColors;
	}
}
