using System;
using DG.Tweening;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Contexts.Home.UI.Profile.Scripts;
using UnityEngine;
using UnityEngine.Rendering;

namespace Modules.Contexts.Home.SkyJumpWithStage.Scripts.UI
{
	// Token: 0x0200069D RID: 1693
	public class SkyJumpWithStageUserView : MonoBehaviour
	{
		// Token: 0x1700094B RID: 2379
		// (get) Token: 0x060033D8 RID: 13272 RVA: 0x000112E2 File Offset: 0x0000F4E2
		// (set) Token: 0x060033D9 RID: 13273 RVA: 0x000112EA File Offset: 0x0000F4EA
		public bool IsMe { get; private set; }

		// Token: 0x1700094C RID: 2380
		// (get) Token: 0x060033DA RID: 13274 RVA: 0x000112F3 File Offset: 0x0000F4F3
		// (set) Token: 0x060033DB RID: 13275 RVA: 0x000112FB File Offset: 0x0000F4FB
		public bool StepCompletedThisSession { get; set; }

		// Token: 0x1700094D RID: 2381
		// (get) Token: 0x060033DC RID: 13276 RVA: 0x00011304 File Offset: 0x0000F504
		// (set) Token: 0x060033DD RID: 13277 RVA: 0x0001130C File Offset: 0x0000F50C
		public string UserID { get; private set; }

		// Token: 0x060033DE RID: 13278 RVA: 0x00011315 File Offset: 0x0000F515
		public void SetViewModel(SkyJumpWithStageLeaderboardPlayerViewModel viewModel)
		{
		}

		// Token: 0x060033DF RID: 13279 RVA: 0x00011317 File Offset: 0x0000F517
		public void SetSortingGroupOrder(int order)
		{
		}

		// Token: 0x060033E0 RID: 13280 RVA: 0x00011319 File Offset: 0x0000F519
		public void IncreaseSortingGroupOrder(int amount)
		{
		}

		// Token: 0x060033E1 RID: 13281 RVA: 0x0001131B File Offset: 0x0000F51B
		public Tween ShrinkStart()
		{
			return null;
		}

		// Token: 0x060033E2 RID: 13282 RVA: 0x0001131E File Offset: 0x0000F51E
		public Tween Jump(Vector3 targetPosition)
		{
			return null;
		}

		// Token: 0x060033E3 RID: 13283 RVA: 0x00011321 File Offset: 0x0000F521
		public Tween JumpFall(Vector3 targetPosition, float yDifference)
		{
			return null;
		}

		// Token: 0x060033E4 RID: 13284 RVA: 0x00011324 File Offset: 0x0000F524
		public Tween UserJumpFall(int stepCount)
		{
			return null;
		}

		// Token: 0x060033E5 RID: 13285 RVA: 0x00011327 File Offset: 0x0000F527
		public Tween FallScaleSampled()
		{
			return null;
		}

		// Token: 0x060033E6 RID: 13286 RVA: 0x0001132A File Offset: 0x0000F52A
		public Tween MidAirScaleSampled()
		{
			return null;
		}

		// Token: 0x060033E7 RID: 13287 RVA: 0x0001132D File Offset: 0x0000F52D
		public Tween MidAirRotationSampled(int sign)
		{
			return null;
		}

		// Token: 0x060033E8 RID: 13288 RVA: 0x00011330 File Offset: 0x0000F530
		public Tween SpinRoll(int sign)
		{
			return null;
		}

		// Token: 0x060033E9 RID: 13289 RVA: 0x00011333 File Offset: 0x0000F533
		public Tween RotatePivotSampled(int sign, float duration, AnimationCurve curve)
		{
			return null;
		}

		// Token: 0x060033EA RID: 13290 RVA: 0x00011336 File Offset: 0x0000F536
		public Tween RelocateSitPosition(Vector3 targetPosition)
		{
			return null;
		}

		// Token: 0x060033EB RID: 13291 RVA: 0x00011339 File Offset: 0x0000F539
		public Tween FadeOut()
		{
			return null;
		}

		// Token: 0x060033EC RID: 13292 RVA: 0x0001133C File Offset: 0x0000F53C
		public void ResetRotations()
		{
		}

		// Token: 0x060033ED RID: 13293 RVA: 0x0001133E File Offset: 0x0000F53E
		public void ResetAlpha()
		{
		}

		// Token: 0x04001D40 RID: 7488
		[SerializeField]
		private SpriteRenderer _profilePictureRenderer;

		// Token: 0x04001D41 RID: 7489
		[SerializeField]
		private Sprite _userDefaultFrame;

		// Token: 0x04001D42 RID: 7490
		[SerializeField]
		private Sprite _opponentFrame;

		// Token: 0x04001D43 RID: 7491
		[SerializeField]
		private ProfileFrameView _profileFrameView;

		// Token: 0x04001D44 RID: 7492
		[SerializeField]
		private SortingGroup _sortingGroup;

		// Token: 0x04001D45 RID: 7493
		[SerializeField]
		private Transform _leftBottomAnchor;

		// Token: 0x04001D46 RID: 7494
		[SerializeField]
		private Transform _rightBottomAnchor;

		// Token: 0x04001D47 RID: 7495
		[SerializeField]
		private SkyJumpWithStageAnimationConfig _animationConfig;

		// Token: 0x04001D48 RID: 7496
		[SerializeField]
		private Transform _centerPivot;

		// Token: 0x04001D49 RID: 7497
		[SerializeField]
		private ProfileImageView _profileImageView;
	}
}
