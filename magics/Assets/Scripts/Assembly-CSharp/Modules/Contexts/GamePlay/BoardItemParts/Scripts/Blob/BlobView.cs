using System;
using DG.Tweening;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItemParts.Scripts.Blob
{
	// Token: 0x02000429 RID: 1065
	public class BlobView : AItemPartView
	{
		// Token: 0x06001A08 RID: 6664 RVA: 0x00008EEA File Offset: 0x000070EA
		public override void Initialize()
		{
		}

		// Token: 0x06001A09 RID: 6665 RVA: 0x00008EEC File Offset: 0x000070EC
		public override void Spawn()
		{
		}

		// Token: 0x06001A0A RID: 6666 RVA: 0x00008EEE File Offset: 0x000070EE
		public override void Recycle()
		{
		}

		// Token: 0x06001A0B RID: 6667 RVA: 0x00008EF0 File Offset: 0x000070F0
		public void PlayBlobUpAnimation(Vector3 topPosition, int waterHeight, int heightInBottle)
		{
		}

		// Token: 0x06001A0C RID: 6668 RVA: 0x00008EF2 File Offset: 0x000070F2
		public Tween PlayResetScale()
		{
			return null;
		}

		// Token: 0x06001A0D RID: 6669 RVA: 0x00008EF5 File Offset: 0x000070F5
		private Tween BlobSelectScale(int waterHeight)
		{
			return null;
		}

		// Token: 0x06001A0E RID: 6670 RVA: 0x00008EF8 File Offset: 0x000070F8
		private void SelectSizeChangeComplete()
		{
		}

		// Token: 0x06001A0F RID: 6671 RVA: 0x00008EFA File Offset: 0x000070FA
		private void BlobSelectSizeChange(int waterHeight)
		{
		}

		// Token: 0x06001A10 RID: 6672 RVA: 0x00008EFC File Offset: 0x000070FC
		private Tween BlobSelectMoveUp(Vector3 topPosition)
		{
			return null;
		}

		// Token: 0x06001A11 RID: 6673 RVA: 0x00008EFF File Offset: 0x000070FF
		private float GetDynamicTopMoveDuration(Vector3 targetTopPosition)
		{
			return 0f;
		}

		// Token: 0x06001A12 RID: 6674 RVA: 0x00008F06 File Offset: 0x00007106
		private void PlayTopMoveAnimationClip(Vector3 targetTopPosition)
		{
		}

		// Token: 0x06001A13 RID: 6675 RVA: 0x00008F08 File Offset: 0x00007108
		public void PlayBlobDownAnimation(Vector3 targetTopPosition, Vector3 targetBottleInsidePosition, int bottleCountInBetween)
		{
		}

		// Token: 0x06001A14 RID: 6676 RVA: 0x00008F0A File Offset: 0x0000710A
		private void BlobMoveToBottleEntrance(Vector3 targetTopPosition, float duration, int bottleCountInBetween)
		{
		}

		// Token: 0x06001A15 RID: 6677 RVA: 0x00008F0C File Offset: 0x0000710C
		private void BlobEnterBottle(Vector3 targetPosition)
		{
		}

		// Token: 0x06001A16 RID: 6678 RVA: 0x00008F0E File Offset: 0x0000710E
		public float GetTotalBlobPathDuration(Vector3 targetTopPosition, Vector3 endPosition)
		{
			return 0f;
		}

		// Token: 0x06001A17 RID: 6679 RVA: 0x00008F15 File Offset: 0x00007115
		public float GetFirstPathDuration(Vector3 targetTopPosition)
		{
			return 0f;
		}

		// Token: 0x06001A18 RID: 6680 RVA: 0x00008F1C File Offset: 0x0000711C
		public Sequence PlayBlobDeselect(float targetY)
		{
			return null;
		}

		// Token: 0x06001A19 RID: 6681 RVA: 0x00008F1F File Offset: 0x0000711F
		private Tween BlobDeselectMoveBack(float targetY)
		{
			return null;
		}

		// Token: 0x06001A1A RID: 6682 RVA: 0x00008F22 File Offset: 0x00007122
		public void Hide()
		{
		}

		// Token: 0x06001A1B RID: 6683 RVA: 0x00008F24 File Offset: 0x00007124
		public void SetColor(Color color)
		{
		}

		// Token: 0x06001A1C RID: 6684 RVA: 0x00008F26 File Offset: 0x00007126
		public void SetSortOrder(int sortOrder)
		{
		}

		// Token: 0x06001A1D RID: 6685 RVA: 0x00008F28 File Offset: 0x00007128
		private void ResetBlobView()
		{
		}

		// Token: 0x04000E20 RID: 3616
		[SerializeField]
		private SpriteRenderer _spriteRenderer;

		// Token: 0x04000E21 RID: 3617
		[SerializeField]
		private SpriteRenderer _glossSpriteRenderer;

		// Token: 0x04000E22 RID: 3618
		[SerializeField]
		private Animator _animator;

		// Token: 0x04000E23 RID: 3619
		[SerializeField]
		private string _upAnimationKey;

		// Token: 0x04000E24 RID: 3620
		[SerializeField]
		private BlobAnimationConfig _animationConfig;

		// Token: 0x04000E25 RID: 3621
		private Material _material;

		// Token: 0x04000E26 RID: 3622
		private Sequence _blobUpSequence;

		// Token: 0x04000E27 RID: 3623
		private Sequence _blobDownTween;

		// Token: 0x04000E28 RID: 3624
		private Sequence _blobDeselectSequence;

		// Token: 0x04000E29 RID: 3625
		private static readonly int BlobColor;
	}
}
