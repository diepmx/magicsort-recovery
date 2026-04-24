using System;
using System.Collections.Generic;
using DG.Tweening;
using EasyButtons;
using UnityEngine;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts.UI.Banner
{
	// Token: 0x020008B7 RID: 2231
	public class MagicStreakTournamentProgressAnimationView : MonoBehaviour
	{
		// Token: 0x06004881 RID: 18561 RVA: 0x00017A8F File Offset: 0x00015C8F
		public void Initialize(int streakCount, List<int> multipliers)
		{
		}

		// Token: 0x06004882 RID: 18562 RVA: 0x00017A91 File Offset: 0x00015C91
		public void SetStreakCount(int streakCount, List<int> multipliers)
		{
		}

		// Token: 0x06004883 RID: 18563 RVA: 0x00017A93 File Offset: 0x00015C93
		public void PrepareForWinAnimation()
		{
		}

		// Token: 0x06004884 RID: 18564 RVA: 0x00017A95 File Offset: 0x00015C95
		public void SendMultiplierPositions()
		{
		}

		// Token: 0x06004885 RID: 18565 RVA: 0x00017A97 File Offset: 0x00015C97
		[Button]
		public Sequence PlayHatMoveAnimationToIndex(int initialStreakCount, int targetStreakCount)
		{
			return null;
		}

		// Token: 0x06004886 RID: 18566 RVA: 0x00017A9A File Offset: 0x00015C9A
		private Transform GetHatPositionByStreakCount(int streakCount)
		{
			return null;
		}

		// Token: 0x06004887 RID: 18567 RVA: 0x00017A9D File Offset: 0x00015C9D
		[Button]
		public void LoopPlayHatReturnAnimationFromIndex(int index, List<int> multipliers)
		{
		}

		// Token: 0x06004888 RID: 18568 RVA: 0x00017A9F File Offset: 0x00015C9F
		[Button]
		public Sequence PlayHatReturnAnimationFromIndex(int index)
		{
			return null;
		}

		// Token: 0x06004889 RID: 18569 RVA: 0x00017AA2 File Offset: 0x00015CA2
		[Button]
		public void KillHatReturnAnimation()
		{
		}

		// Token: 0x0600488A RID: 18570 RVA: 0x00017AA4 File Offset: 0x00015CA4
		private float GetAdditionalDurationForHatMovement(int streakCount, bool useAdditionalTime)
		{
			return 0f;
		}

		// Token: 0x0600488B RID: 18571 RVA: 0x00017AAB File Offset: 0x00015CAB
		private Sequence GoBackAnimation(int index, Vector3 initialPosition, Vector3 middlePosition, Vector3 finalPosition)
		{
			return null;
		}

		// Token: 0x0600488C RID: 18572 RVA: 0x00017AAE File Offset: 0x00015CAE
		private Sequence MoveAlongCurve(Vector3[] pathPoints, int streakCount)
		{
			return null;
		}

		// Token: 0x0600488D RID: 18573 RVA: 0x00017AB1 File Offset: 0x00015CB1
		public float GetTotalDurationForHat(int targetStreakCount)
		{
			return 0f;
		}

		// Token: 0x0600488E RID: 18574 RVA: 0x00017AB8 File Offset: 0x00015CB8
		private Sequence MoveBackAlongCurve(Vector3[] pathPoints, int streakCount)
		{
			return null;
		}

		// Token: 0x0600488F RID: 18575 RVA: 0x00017ABB File Offset: 0x00015CBB
		[Button]
		public void Test()
		{
		}

		// Token: 0x06004890 RID: 18576 RVA: 0x00017ABD File Offset: 0x00015CBD
		public void Hide()
		{
		}

		// Token: 0x06004891 RID: 18577 RVA: 0x00017ABF File Offset: 0x00015CBF
		private void OnDestroy()
		{
		}

		// Token: 0x040029BB RID: 10683
		[SerializeField]
		private Transform _hatContainer;

		// Token: 0x040029BC RID: 10684
		[SerializeField]
		private List<Transform> _hatPositions;

		// Token: 0x040029BD RID: 10685
		[SerializeField]
		public MagicStreakTournamentProgressView progressView;

		// Token: 0x040029BE RID: 10686
		[SerializeField]
		private MagicStreakTournamentBannerAnimationConfig _animationConfig;

		// Token: 0x040029BF RID: 10687
		private Sequence _loopHatAndProgressReturnAnimationSequence;
	}
}
