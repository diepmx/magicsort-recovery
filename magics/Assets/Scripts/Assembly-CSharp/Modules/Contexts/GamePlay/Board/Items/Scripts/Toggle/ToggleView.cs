using System;
using DG.Tweening;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;
using UnityEngine.Rendering;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Toggle
{
	// Token: 0x0200043C RID: 1084
	public class ToggleView : AItemView
	{
		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x06001B55 RID: 6997 RVA: 0x0000960B File Offset: 0x0000780B
		public float CompleteAnimationDuration
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x06001B56 RID: 6998 RVA: 0x00009612 File Offset: 0x00007812
		public float SFXDelay
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x06001B57 RID: 6999 RVA: 0x00009619 File Offset: 0x00007819
		public override void Initialize()
		{
		}

		// Token: 0x06001B58 RID: 7000 RVA: 0x0000961B File Offset: 0x0000781B
		public override void Spawn()
		{
		}

		// Token: 0x06001B59 RID: 7001 RVA: 0x0000961D File Offset: 0x0000781D
		public void Prepare(ToggleItemSorting toggleItemSorting, BottleItem belongingBottle, bool isOn)
		{
		}

		// Token: 0x06001B5A RID: 7002 RVA: 0x0000961F File Offset: 0x0000781F
		public void SetInitialState(ToggleItemSorting toggleItemSorting, bool isOpened)
		{
		}

		// Token: 0x06001B5B RID: 7003 RVA: 0x00009621 File Offset: 0x00007821
		private void OpenCapInstant()
		{
		}

		// Token: 0x06001B5C RID: 7004 RVA: 0x00009623 File Offset: 0x00007823
		public void PlayDefault()
		{
		}

		// Token: 0x06001B5D RID: 7005 RVA: 0x00009625 File Offset: 0x00007825
		private void CloseCapInstant()
		{
		}

		// Token: 0x06001B5E RID: 7006 RVA: 0x00009627 File Offset: 0x00007827
		private bool IsToggleAnimationAlreadyPlaying()
		{
			return false;
		}

		// Token: 0x06001B5F RID: 7007 RVA: 0x0000962A File Offset: 0x0000782A
		public void UpdateState(bool shouldOpen)
		{
		}

		// Token: 0x06001B60 RID: 7008 RVA: 0x0000962C File Offset: 0x0000782C
		public void PlayBottleMoveToggleAnimation(int pourCount, bool isLeft, float animationDuration)
		{
		}

		// Token: 0x06001B61 RID: 7009 RVA: 0x0000962E File Offset: 0x0000782E
		public float GetRemainingAnimationTime(bool shouldOpen)
		{
			return 0f;
		}

		// Token: 0x06001B62 RID: 7010 RVA: 0x00009635 File Offset: 0x00007835
		public float GetAnimationLockDelay(bool shouldOpen)
		{
			return 0f;
		}

		// Token: 0x06001B63 RID: 7011 RVA: 0x0000963C File Offset: 0x0000783C
		private void ReverseCapAnimation(bool shouldOpen)
		{
		}

		// Token: 0x06001B64 RID: 7012 RVA: 0x0000963E File Offset: 0x0000783E
		private void CloseCap()
		{
		}

		// Token: 0x06001B65 RID: 7013 RVA: 0x00009640 File Offset: 0x00007840
		private void OpenCap()
		{
		}

		// Token: 0x06001B66 RID: 7014 RVA: 0x00009642 File Offset: 0x00007842
		public void PlayOpenToggleEffect()
		{
		}

		// Token: 0x06001B67 RID: 7015 RVA: 0x00009644 File Offset: 0x00007844
		public void PlayCloseToggleEffect()
		{
		}

		// Token: 0x06001B68 RID: 7016 RVA: 0x00009646 File Offset: 0x00007846
		public override void Recycle()
		{
		}

		// Token: 0x06001B69 RID: 7017 RVA: 0x00009648 File Offset: 0x00007848
		public void PlayParticles()
		{
		}

		// Token: 0x06001B6A RID: 7018 RVA: 0x0000964A File Offset: 0x0000784A
		public void PlayToggleDisappearInstant()
		{
		}

		// Token: 0x06001B6B RID: 7019 RVA: 0x0000964C File Offset: 0x0000784C
		public override void Show()
		{
		}

		// Token: 0x06001B6C RID: 7020 RVA: 0x0000964E File Offset: 0x0000784E
		public override void Hide()
		{
		}

		// Token: 0x06001B6D RID: 7021 RVA: 0x00009650 File Offset: 0x00007850
		public void SetToggleItemSorting()
		{
		}

		// Token: 0x06001B6E RID: 7022 RVA: 0x00009652 File Offset: 0x00007852
		private void SetInitialSorting(ToggleItemSorting sorting, bool isOpened)
		{
		}

		// Token: 0x06001B6F RID: 7023 RVA: 0x00009654 File Offset: 0x00007854
		private void SetInitialSorting(Sorting toggleOpened, Sorting toggleClosed, Sorting capLid, Sorting neckRope, Sorting shortRope, Sorting curvedRope, bool isOpened)
		{
		}

		// Token: 0x06001B70 RID: 7024 RVA: 0x00028C24 File Offset: 0x00026E24
		public Vector3 GetSnitchTargetPosition()
		{
			return default(Vector3);
		}

		// Token: 0x04000EC2 RID: 3778
		[SerializeField]
		private ToggleAnimationConfig _config;

		// Token: 0x04000EC3 RID: 3779
		[SerializeField]
		private Animation _toggleAnimation;

		// Token: 0x04000EC4 RID: 3780
		[SerializeField]
		private ParticleSystem _particleSystem;

		// Token: 0x04000EC5 RID: 3781
		[SerializeField]
		private Transform _snitchTarget;

		// Token: 0x04000EC6 RID: 3782
		[SerializeField]
		private AnimationClip _toggleClip;

		// Token: 0x04000EC7 RID: 3783
		[SerializeField]
		private AnimationClip _returnPoolClip;

		// Token: 0x04000EC8 RID: 3784
		[SerializeField]
		private AnimationClip _instantOpenClip;

		// Token: 0x04000EC9 RID: 3785
		[SerializeField]
		private AnimationClip _instantCloseClip;

		// Token: 0x04000ECA RID: 3786
		[SerializeField]
		private AnimationClip _completeClip;

		// Token: 0x04000ECB RID: 3787
		[SerializeField]
		private AnimationClip _right1Clip;

		// Token: 0x04000ECC RID: 3788
		[SerializeField]
		private AnimationClip _left1Clip;

		// Token: 0x04000ECD RID: 3789
		[SerializeField]
		private SortingGroup _toggleItemSortingGroup;

		// Token: 0x04000ECE RID: 3790
		[SerializeField]
		private SortingGroup _toggleCapLidSortingGroup;

		// Token: 0x04000ECF RID: 3791
		[SerializeField]
		private SortingGroup _neckRopeSortingGroup;

		// Token: 0x04000ED0 RID: 3792
		[SerializeField]
		private SortingGroup _shortRopeSortingGroup;

		// Token: 0x04000ED1 RID: 3793
		[SerializeField]
		private SortingGroup _curvedRopeSortingGroup;

		// Token: 0x04000ED2 RID: 3794
		private ToggleItemSorting _toggleItemSorting;

		// Token: 0x04000ED3 RID: 3795
		private Sequence _closeToggleEffect;

		// Token: 0x04000ED4 RID: 3796
		private Sequence _openToggleEffect;

		// Token: 0x04000ED5 RID: 3797
		private BottleItem _belongingBottle;

		// Token: 0x04000ED6 RID: 3798
		private bool _isOpen;
	}
}
