using System;
using System.Collections.Generic;
using DG.Tweening;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Infrastructure.UI.Common.Scripts;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Safe
{
	// Token: 0x02000450 RID: 1104
	public class SafeView : AItemView
	{
		// Token: 0x06001CC2 RID: 7362 RVA: 0x00009E13 File Offset: 0x00008013
		public override void Initialize()
		{
		}

		// Token: 0x06001CC3 RID: 7363 RVA: 0x00009E15 File Offset: 0x00008015
		public override void Spawn()
		{
		}

		// Token: 0x06001CC4 RID: 7364 RVA: 0x00009E17 File Offset: 0x00008017
		public void Prepare(Sorting sorting, int bottlesCount, int remainingBottleCompletions)
		{
		}

		// Token: 0x06001CC5 RID: 7365 RVA: 0x00009E19 File Offset: 0x00008019
		private void UpdateLockCountText()
		{
		}

		// Token: 0x06001CC6 RID: 7366 RVA: 0x00009E1B File Offset: 0x0000801B
		public void PlayProgressAnimation()
		{
		}

		// Token: 0x06001CC7 RID: 7367 RVA: 0x00009E1D File Offset: 0x0000801D
		public Sequence PlayCompleteAnimation(List<BottleItem> belongingBottles)
		{
			return null;
		}

		// Token: 0x06001CC8 RID: 7368 RVA: 0x00009E20 File Offset: 0x00008020
		private Sequence ReturnToDefaultSequence(float targetAngleForHandle, float targetAngleForCount, float countTextChangeTime, float totalDuration)
		{
			return null;
		}

		// Token: 0x06001CC9 RID: 7369 RVA: 0x00009E23 File Offset: 0x00008023
		private Sequence PlayCompleteSequence(List<BottleItem> belongingBottles)
		{
			return null;
		}

		// Token: 0x06001CCA RID: 7370 RVA: 0x00009E26 File Offset: 0x00008026
		private Sequence UpdateAndRotateCountText()
		{
			return null;
		}

		// Token: 0x06001CCB RID: 7371 RVA: 0x00009E29 File Offset: 0x00008029
		private Sequence PlaySafeDestroyAnimation(List<BottleItem> belongingBottles)
		{
			return null;
		}

		// Token: 0x06001CCC RID: 7372 RVA: 0x00009E2C File Offset: 0x0000802C
		public SafeConfigsForSize GetSafeConfigsForSize(int size)
		{
			return null;
		}

		// Token: 0x06001CCD RID: 7373 RVA: 0x00009E2F File Offset: 0x0000802F
		public override void Recycle()
		{
		}

		// Token: 0x06001CCE RID: 7374 RVA: 0x00009E31 File Offset: 0x00008031
		public void ResetView()
		{
		}

		// Token: 0x06001CCF RID: 7375 RVA: 0x00009E33 File Offset: 0x00008033
		public override void Show()
		{
		}

		// Token: 0x06001CD0 RID: 7376 RVA: 0x00009E35 File Offset: 0x00008035
		public override void Hide()
		{
		}

		// Token: 0x06001CD1 RID: 7377 RVA: 0x00009E37 File Offset: 0x00008037
		public void SetSorting(Sorting sorting)
		{
		}

		// Token: 0x06001CD2 RID: 7378 RVA: 0x00009E39 File Offset: 0x00008039
		private void PlayCompleteRotationClip()
		{
		}

		// Token: 0x06001CD3 RID: 7379 RVA: 0x00009E3B File Offset: 0x0000803B
		private void PlayDefaultClip()
		{
		}

		// Token: 0x06001CD4 RID: 7380 RVA: 0x00028D50 File Offset: 0x00026F50
		public Vector3 GetSnitchTargetPosition()
		{
			return default(Vector3);
		}

		// Token: 0x04000F8C RID: 3980
		[SerializeField]
		private SafeAnimationConfig _animationConfig;

		// Token: 0x04000F8D RID: 3981
		[SerializeField]
		private SortingGroup _sortingGroup;

		// Token: 0x04000F8E RID: 3982
		[SerializeField]
		private Transform _bottomPivot;

		// Token: 0x04000F8F RID: 3983
		[SerializeField]
		private Transform _snitchPivot;

		// Token: 0x04000F90 RID: 3984
		[SerializeField]
		private List<SafeSizeContainer> _containers;

		// Token: 0x04000F91 RID: 3985
		[SerializeField]
		private Transform _lockTransform;

		// Token: 0x04000F92 RID: 3986
		[SerializeField]
		private Transform _lockCircleSize1;

		// Token: 0x04000F93 RID: 3987
		[SerializeField]
		private Transform _lockCircleDefault;

		// Token: 0x04000F94 RID: 3988
		[SerializeField]
		private Transform _lockHandleTransform;

		// Token: 0x04000F95 RID: 3989
		[SerializeField]
		private TextMeshPro _lockCountText;

		// Token: 0x04000F96 RID: 3990
		[SerializeField]
		private Transform _lockMask;

		// Token: 0x04000F97 RID: 3991
		[SerializeField]
		private Transform _lockCountTextParent;

		// Token: 0x04000F98 RID: 3992
		[SerializeField]
		private AnimationClip _lockRotationOnCompleteClip;

		// Token: 0x04000F99 RID: 3993
		[SerializeField]
		private AnimationClip _defaultClip;

		// Token: 0x04000F9A RID: 3994
		[SerializeField]
		private Animation _animation;

		// Token: 0x04000F9B RID: 3995
		[SerializeField]
		private Transform _lockHandleArms;

		// Token: 0x04000F9C RID: 3996
		[SerializeField]
		private Transform _lockHandleArmsWithBlur;

		// Token: 0x04000F9D RID: 3997
		[SerializeField]
		private Transform _lockHandleScaleTransform;

		// Token: 0x04000F9E RID: 3998
		private int _remainingBottleCompletions;

		// Token: 0x04000F9F RID: 3999
		private Sequence _progressSequence;

		// Token: 0x04000FA0 RID: 4000
		private Sequence _completeSequence;
	}
}
