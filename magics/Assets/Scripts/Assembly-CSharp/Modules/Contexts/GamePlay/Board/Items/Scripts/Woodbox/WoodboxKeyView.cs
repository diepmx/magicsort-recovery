using System;
using System.Collections.Generic;
using DG.Tweening;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Contexts.GamePlay.BoardItems.Scripts.KeyAndLock.Key;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;
using UnityEngine.Rendering;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Woodbox
{
	// Token: 0x02000434 RID: 1076
	public class WoodboxKeyView : AItemView
	{
		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x06001AC4 RID: 6852 RVA: 0x00009320 File Offset: 0x00007520
		public KeyAnimationConfig Config
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06001AC5 RID: 6853 RVA: 0x00009323 File Offset: 0x00007523
		public override void Initialize()
		{
		}

		// Token: 0x06001AC6 RID: 6854 RVA: 0x00009325 File Offset: 0x00007525
		public override void Spawn()
		{
		}

		// Token: 0x06001AC7 RID: 6855 RVA: 0x00009327 File Offset: 0x00007527
		public void Prepare(Sorting sorting, WoodboxKeyType woodboxKeyType, int blockerVariant)
		{
		}

		// Token: 0x06001AC8 RID: 6856 RVA: 0x00009329 File Offset: 0x00007529
		private void SetVariant(int variantIndex)
		{
		}

		// Token: 0x06001AC9 RID: 6857 RVA: 0x0000932B File Offset: 0x0000752B
		public override void Recycle()
		{
		}

		// Token: 0x06001ACA RID: 6858 RVA: 0x0000932D File Offset: 0x0000752D
		public void SetKeyTypeLibrary(WoodboxKeyType woodboxKeyType)
		{
		}

		// Token: 0x06001ACB RID: 6859 RVA: 0x0000932F File Offset: 0x0000752F
		public override void Show()
		{
		}

		// Token: 0x06001ACC RID: 6860 RVA: 0x00009331 File Offset: 0x00007531
		public override void Hide()
		{
		}

		// Token: 0x06001ACD RID: 6861 RVA: 0x00009333 File Offset: 0x00007533
		public void SetSorting(Sorting sorting)
		{
		}

		// Token: 0x06001ACE RID: 6862 RVA: 0x00009335 File Offset: 0x00007535
		private void CloseGlowIfNeeded()
		{
		}

		// Token: 0x06001ACF RID: 6863 RVA: 0x00009337 File Offset: 0x00007537
		public Sequence PlayUnlockAnimation(Vector3 targetPosition, Vector3 keyPosition, float lockPositionY, Vector3 bottleRootPosition, bool isOnQuestionMark, float revealDelay = 0f)
		{
			return null;
		}

		// Token: 0x06001AD0 RID: 6864 RVA: 0x0000933A File Offset: 0x0000753A
		private Tween RotateAnim()
		{
			return null;
		}

		// Token: 0x06001AD1 RID: 6865 RVA: 0x0000933D File Offset: 0x0000753D
		private Tween ScaleAnim()
		{
			return null;
		}

		// Token: 0x06001AD2 RID: 6866 RVA: 0x00009340 File Offset: 0x00007540
		private Tween MovePrepareAnim(Vector3 bottleRootPosition)
		{
			return null;
		}

		// Token: 0x06001AD3 RID: 6867 RVA: 0x00009343 File Offset: 0x00007543
		public void PlayCompletedBySnitch()
		{
		}

		// Token: 0x04000E7A RID: 3706
		[SerializeField]
		private SortingGroup _sortingGroup;

		// Token: 0x04000E7B RID: 3707
		[SerializeField]
		private SpriteRenderer _keyRenderer;

		// Token: 0x04000E7C RID: 3708
		[SerializeField]
		private Animator _keyAnimator;

		// Token: 0x04000E7D RID: 3709
		[SerializeField]
		private ParticleSystem _trailParticle;

		// Token: 0x04000E7E RID: 3710
		[SerializeField]
		private ParticleSystem _keyRevealParticle;

		// Token: 0x04000E7F RID: 3711
		[SerializeField]
		private List<WoodboxKeyVariant> _keyVariants;

		// Token: 0x04000E80 RID: 3712
		private WoodboxKeyVariant _currentVariant;
	}
}
