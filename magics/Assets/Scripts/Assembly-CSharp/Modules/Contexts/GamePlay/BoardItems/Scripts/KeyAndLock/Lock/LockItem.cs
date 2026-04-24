using System;
using DG.Tweening;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;
using Modules.Contexts.GamePlay.BoardItems.Scripts.KeyAndLock.Key;
using Modules.Infrastructure.Common.Scripts.Component;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.KeyAndLock.Lock
{
	// Token: 0x020003E4 RID: 996
	public class LockItem : AItem
	{
		// Token: 0x060016CD RID: 5837 RVA: 0x00007EFC File Offset: 0x000060FC
		protected override void OnInitialize()
		{
		}

		// Token: 0x060016CE RID: 5838 RVA: 0x00007EFE File Offset: 0x000060FE
		protected override void OnSpawn()
		{
		}

		// Token: 0x060016CF RID: 5839 RVA: 0x00007F00 File Offset: 0x00006100
		public void Prepare(BottleItem rightBottleItem, BottleItem leftBottleItem, KeyLockType keyLockType, bool isDouble)
		{
		}

		// Token: 0x060016D0 RID: 5840 RVA: 0x00007F02 File Offset: 0x00006102
		protected override void OnRecycle()
		{
		}

		// Token: 0x060016D1 RID: 5841 RVA: 0x00007F04 File Offset: 0x00006104
		public Sequence ArrangeViewWithAnimation(float duration)
		{
			return null;
		}

		// Token: 0x060016D2 RID: 5842 RVA: 0x0002887C File Offset: 0x00026A7C
		private Vector3 CalculateInBottlePosition()
		{
			return default(Vector3);
		}

		// Token: 0x060016D3 RID: 5843 RVA: 0x00007F07 File Offset: 0x00006107
		private Tween MoveToLocalPosition(Vector3 localPosition, float duration)
		{
			return null;
		}

		// Token: 0x060016D4 RID: 5844 RVA: 0x00007F0A File Offset: 0x0000610A
		public void Unlock(float delay)
		{
		}

		// Token: 0x060016D5 RID: 5845 RVA: 0x00028894 File Offset: 0x00026A94
		public Vector3 GetTargetPositionForKey(int bottleHeight)
		{
			return default(Vector3);
		}

		// Token: 0x060016D6 RID: 5846 RVA: 0x000288AC File Offset: 0x00026AAC
		public Vector3 GetBottlePosition()
		{
			return default(Vector3);
		}

		// Token: 0x060016D7 RID: 5847 RVA: 0x00007F0C File Offset: 0x0000610C
		public override void Show()
		{
		}

		// Token: 0x060016D8 RID: 5848 RVA: 0x00007F0E File Offset: 0x0000610E
		public override void Hide()
		{
		}

		// Token: 0x04000C5A RID: 3162
		private LockView _lockView;

		// Token: 0x04000C5B RID: 3163
		private BottleItem _belongingBottleItem;

		// Token: 0x04000C5C RID: 3164
		private BottleItem _otherBottleItem;

		// Token: 0x04000C5D RID: 3165
		private KeyItem _belongingKeyItem;

		// Token: 0x04000C5E RID: 3166
		private Tween _animationLockDelayedCall;
	}
}
