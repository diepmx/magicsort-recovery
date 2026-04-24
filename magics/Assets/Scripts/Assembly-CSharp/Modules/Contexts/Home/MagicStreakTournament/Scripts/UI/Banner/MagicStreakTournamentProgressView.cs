using System;
using System.Collections.Generic;
using DG.Tweening;
using Modules.Contexts.Application.Sound.Scripts;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts.UI.Banner
{
	// Token: 0x020008B8 RID: 2232
	public class MagicStreakTournamentProgressView : MonoBehaviour
	{
		// Token: 0x06004893 RID: 18579 RVA: 0x00017AC9 File Offset: 0x00015CC9
		public void SetMultiplierPositions(List<Transform> transforms)
		{
		}

		// Token: 0x06004894 RID: 18580 RVA: 0x00017ACB File Offset: 0x00015CCB
		public void ShowProgress(int streakCount, List<int> multipliers)
		{
		}

		// Token: 0x06004895 RID: 18581 RVA: 0x00017ACD File Offset: 0x00015CCD
		private void SetMultiplierTexts(List<int> multipliers)
		{
		}

		// Token: 0x06004896 RID: 18582 RVA: 0x00029F94 File Offset: 0x00028194
		private SoundType GetRespectiveSfx(int streakCount)
		{
			return SoundType.None;
		}

		// Token: 0x06004897 RID: 18583 RVA: 0x00017ACF File Offset: 0x00015CCF
		public void PlayRespectiveSfx(int streakCount)
		{
		}

		// Token: 0x06004898 RID: 18584 RVA: 0x00017AD1 File Offset: 0x00015CD1
		public float GetAdditionalDelayToGoBack(int streakCount)
		{
			return 0f;
		}

		// Token: 0x06004899 RID: 18585 RVA: 0x00017AD8 File Offset: 0x00015CD8
		public Tween FollowHatXPosition(float duration)
		{
			return null;
		}

		// Token: 0x0600489A RID: 18586 RVA: 0x00017ADB File Offset: 0x00015CDB
		public Tween UpdateTargetRank(float duration, bool isWin)
		{
			return null;
		}

		// Token: 0x0600489B RID: 18587 RVA: 0x00017ADE File Offset: 0x00015CDE
		private Sequence TextSequence(bool isWin)
		{
			return null;
		}

		// Token: 0x0600489C RID: 18588 RVA: 0x00017AE1 File Offset: 0x00015CE1
		private Tween PunchTween()
		{
			return null;
		}

		// Token: 0x0600489D RID: 18589 RVA: 0x00017AE4 File Offset: 0x00015CE4
		public Tween RedBarMoveTween(int currentIndex, float duration)
		{
			return null;
		}

		// Token: 0x0600489E RID: 18590 RVA: 0x00017AE7 File Offset: 0x00015CE7
		public void ToggleRedBar(bool toggle)
		{
		}

		// Token: 0x0600489F RID: 18591 RVA: 0x00017AE9 File Offset: 0x00015CE9
		private void SetRedBarLength(int currentRank)
		{
		}

		// Token: 0x060048A0 RID: 18592 RVA: 0x00017AEB File Offset: 0x00015CEB
		private Transform GetTransformOfMultiplier(int index)
		{
			return null;
		}

		// Token: 0x060048A1 RID: 18593 RVA: 0x00017AEE File Offset: 0x00015CEE
		public void UpdateSeparatorSprites()
		{
		}

		// Token: 0x060048A2 RID: 18594 RVA: 0x00017AF0 File Offset: 0x00015CF0
		public void SetDefaultSeparatorSprites()
		{
		}

		// Token: 0x060048A3 RID: 18595 RVA: 0x00017AF2 File Offset: 0x00015CF2
		public void SetMultiplierColorsForPivot()
		{
		}

		// Token: 0x060048A4 RID: 18596 RVA: 0x00017AF4 File Offset: 0x00015CF4
		public void SetAllMultiplierColors(Color color)
		{
		}

		// Token: 0x060048A5 RID: 18597 RVA: 0x00017AF6 File Offset: 0x00015CF6
		public void Dispose()
		{
		}

		// Token: 0x060048A6 RID: 18598 RVA: 0x00017AF8 File Offset: 0x00015CF8
		private void OnDestroy()
		{
		}

		// Token: 0x040029C0 RID: 10688
		[SerializeField]
		private Transform _target;

		// Token: 0x040029C1 RID: 10689
		[SerializeField]
		private MagicStreakTournamentBannerAnimationConfig _animationConfig;

		// Token: 0x040029C2 RID: 10690
		[SerializeField]
		private List<TextMeshPro> _multiplierTexts;

		// Token: 0x040029C3 RID: 10691
		[SerializeField]
		private TextMeshPro _targetMultiplierText;

		// Token: 0x040029C4 RID: 10692
		[SerializeField]
		private Transform _hatTransform;

		// Token: 0x040029C5 RID: 10693
		[SerializeField]
		private List<SpriteRenderer> _separators;

		// Token: 0x040029C6 RID: 10694
		[SerializeField]
		private SpriteRenderer _redProgressBar;

		// Token: 0x040029C7 RID: 10695
		[SerializeField]
		private Transform _leftAnchor;

		// Token: 0x040029C8 RID: 10696
		private Tween _rankUpdateTween;

		// Token: 0x040029C9 RID: 10697
		private Tween _followHatTween;

		// Token: 0x040029CA RID: 10698
		private Tween _redBarTween;

		// Token: 0x040029CB RID: 10699
		private Sequence _textSequence;

		// Token: 0x040029CC RID: 10700
		private List<Transform> _multiplierTransforms;

		// Token: 0x040029CD RID: 10701
		private int _currentMultiplierIndex;
	}
}
