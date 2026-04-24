using System;
using DG.Tweening;
using Modules.Contexts.Home.UI.Common.Scripts;
using UnityEngine;
using UnityEngine.Rendering;

namespace Modules.Contexts.Home.SkyJump.Scripts.UI
{
	// Token: 0x020006D3 RID: 1747
	public class SkyJumpUserView : MonoBehaviour
	{
		// Token: 0x17000A03 RID: 2563
		// (get) Token: 0x060036B0 RID: 14000 RVA: 0x0001233D File Offset: 0x0001053D
		// (set) Token: 0x060036B1 RID: 14001 RVA: 0x00012345 File Offset: 0x00010545
		public bool IsMe { get; private set; }

		// Token: 0x17000A04 RID: 2564
		// (get) Token: 0x060036B2 RID: 14002 RVA: 0x0001234E File Offset: 0x0001054E
		// (set) Token: 0x060036B3 RID: 14003 RVA: 0x00012356 File Offset: 0x00010556
		public bool StepCompletedThisSession { get; set; }

		// Token: 0x17000A05 RID: 2565
		// (get) Token: 0x060036B4 RID: 14004 RVA: 0x0001235F File Offset: 0x0001055F
		// (set) Token: 0x060036B5 RID: 14005 RVA: 0x00012367 File Offset: 0x00010567
		public string UserID { get; private set; }

		// Token: 0x060036B6 RID: 14006 RVA: 0x00012370 File Offset: 0x00010570
		public void SetViewModel(SkyJumpLeaderboardPlayerViewModel viewModel)
		{
		}

		// Token: 0x060036B7 RID: 14007 RVA: 0x00012372 File Offset: 0x00010572
		public void SetSortingGroupOrder(int order)
		{
		}

		// Token: 0x060036B8 RID: 14008 RVA: 0x00012374 File Offset: 0x00010574
		public void IncreaseSortingGroupOrder(int amount)
		{
		}

		// Token: 0x060036B9 RID: 14009 RVA: 0x00012376 File Offset: 0x00010576
		public Tween ShrinkStart()
		{
			return null;
		}

		// Token: 0x060036BA RID: 14010 RVA: 0x00012379 File Offset: 0x00010579
		public Tween Jump(Vector3 targetPosition)
		{
			return null;
		}

		// Token: 0x060036BB RID: 14011 RVA: 0x0001237C File Offset: 0x0001057C
		public Tween JumpFall(Vector3 targetPosition, float yDifference)
		{
			return null;
		}

		// Token: 0x060036BC RID: 14012 RVA: 0x0001237F File Offset: 0x0001057F
		public Tween UserJumpFall(int stepCount)
		{
			return null;
		}

		// Token: 0x060036BD RID: 14013 RVA: 0x00012382 File Offset: 0x00010582
		public Tween FallScaleSampled()
		{
			return null;
		}

		// Token: 0x060036BE RID: 14014 RVA: 0x00012385 File Offset: 0x00010585
		public Tween MidAirScaleSampled()
		{
			return null;
		}

		// Token: 0x060036BF RID: 14015 RVA: 0x00012388 File Offset: 0x00010588
		public Tween MidAirRotationSampled(int sign)
		{
			return null;
		}

		// Token: 0x060036C0 RID: 14016 RVA: 0x0001238B File Offset: 0x0001058B
		public Tween SpinRoll(int sign)
		{
			return null;
		}

		// Token: 0x060036C1 RID: 14017 RVA: 0x0001238E File Offset: 0x0001058E
		public Tween RotatePivotSampled(int sign, float duration, AnimationCurve curve)
		{
			return null;
		}

		// Token: 0x060036C2 RID: 14018 RVA: 0x00012391 File Offset: 0x00010591
		public Tween RelocateSitPosition(Vector3 targetPosition)
		{
			return null;
		}

		// Token: 0x060036C3 RID: 14019 RVA: 0x00012394 File Offset: 0x00010594
		public Tween FadeOut()
		{
			return null;
		}

		// Token: 0x060036C4 RID: 14020 RVA: 0x00012397 File Offset: 0x00010597
		public void ResetRotations()
		{
		}

		// Token: 0x060036C5 RID: 14021 RVA: 0x00012399 File Offset: 0x00010599
		public void ResetAlpha()
		{
		}

		// Token: 0x04001EB1 RID: 7857
		[SerializeField]
		private SpriteRenderer _profilePictureRenderer;

		// Token: 0x04001EB2 RID: 7858
		[SerializeField]
		private SpriteRenderer _frameRenderer;

		// Token: 0x04001EB3 RID: 7859
		[SerializeField]
		private Sprite _userFrame;

		// Token: 0x04001EB4 RID: 7860
		[SerializeField]
		private Sprite _opponentFrame;

		// Token: 0x04001EB5 RID: 7861
		[SerializeField]
		private SortingGroup _sortingGroup;

		// Token: 0x04001EB6 RID: 7862
		[SerializeField]
		private Transform _leftBottomAnchor;

		// Token: 0x04001EB7 RID: 7863
		[SerializeField]
		private Transform _rightBottomAnchor;

		// Token: 0x04001EB8 RID: 7864
		[SerializeField]
		private SkyJumpAnimationConfig _animationConfig;

		// Token: 0x04001EB9 RID: 7865
		[SerializeField]
		private Transform _centerPivot;

		// Token: 0x04001EBA RID: 7866
		[SerializeField]
		private ProfileImageView _profileImageView;
	}
}
