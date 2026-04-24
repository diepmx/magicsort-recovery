using System;
using DG.Tweening;
using Modules.Infrastructure.Common.Scripts.DoTweenHelper;
using UnityEngine;
using UnityEngine.Serialization;

namespace Modules.Contexts.Home.ChampionsLeague.UI
{
	// Token: 0x02000AD2 RID: 2770
	public class ChampionsLeaguePromotionCupView : MonoBehaviour
	{
		// Token: 0x06005D9D RID: 23965 RVA: 0x0001E73F File Offset: 0x0001C93F
		public void InitializeState(int elo)
		{
		}

		// Token: 0x06005D9E RID: 23966 RVA: 0x0001E741 File Offset: 0x0001C941
		public void SetViewDisabledState(int elo)
		{
		}

		// Token: 0x06005D9F RID: 23967 RVA: 0x0001E743 File Offset: 0x0001C943
		public void SetIdleState()
		{
		}

		// Token: 0x06005DA0 RID: 23968 RVA: 0x0001E745 File Offset: 0x0001C945
		public void SetActiveState()
		{
		}

		// Token: 0x06005DA1 RID: 23969 RVA: 0x0001E747 File Offset: 0x0001C947
		public Tween GetSmallScalingTween()
		{
			return null;
		}

		// Token: 0x06005DA2 RID: 23970 RVA: 0x0001E74A File Offset: 0x0001C94A
		public Tween GetLargeScalingTween()
		{
			return null;
		}

		// Token: 0x06005DA3 RID: 23971 RVA: 0x0001E74D File Offset: 0x0001C94D
		public Tween GetActivateUpArrowTween()
		{
			return null;
		}

		// Token: 0x06005DA4 RID: 23972 RVA: 0x0001E750 File Offset: 0x0001C950
		public Tween ActivateDownArrowTween()
		{
			return null;
		}

		// Token: 0x06005DA5 RID: 23973 RVA: 0x0001E753 File Offset: 0x0001C953
		public void ActivateWinParticles()
		{
		}

		// Token: 0x06005DA6 RID: 23974 RVA: 0x0001E755 File Offset: 0x0001C955
		public void ActivateWinBlastParticles()
		{
		}

		// Token: 0x06005DA7 RID: 23975 RVA: 0x0001E757 File Offset: 0x0001C957
		public void ActivateLoseParticles()
		{
		}

		// Token: 0x04003693 RID: 13971
		[SerializeField]
		private Transform _pivot;

		// Token: 0x04003694 RID: 13972
		[SerializeField]
		private int _elo;

		// Token: 0x04003695 RID: 13973
		[SerializeField]
		private SpriteRenderer _rankUpArrow;

		// Token: 0x04003696 RID: 13974
		[SerializeField]
		private SpriteRenderer _rankDownArrow;

		// Token: 0x04003697 RID: 13975
		[SerializeField]
		private ParticleSystem _particleSystem;

		// Token: 0x04003698 RID: 13976
		[SerializeField]
		private ParticleSystem _particleSystemDemotion;

		// Token: 0x04003699 RID: 13977
		[SerializeField]
		private ParticleSystem _winBlastParticleSystem;

		// Token: 0x0400369A RID: 13978
		[SerializeField]
		private Vector3Options _smallScaleOptions;

		// Token: 0x0400369B RID: 13979
		[FormerlySerializedAs("_bigScaleOptions")]
		[SerializeField]
		private Vector3Options _largeScaleOptions;

		// Token: 0x0400369C RID: 13980
		[SerializeField]
		private Vector2Options _upArrowMoveOptions;

		// Token: 0x0400369D RID: 13981
		[SerializeField]
		private FloatOptions _upArrowFadeOptions;

		// Token: 0x0400369E RID: 13982
		[SerializeField]
		private Vector2Options _downArrowMoveOptions;

		// Token: 0x0400369F RID: 13983
		[SerializeField]
		private FloatOptions _downArrowFadeOptions;

		// Token: 0x040036A0 RID: 13984
		[SerializeField]
		private Vector3 _idleScale;

		// Token: 0x040036A1 RID: 13985
		[SerializeField]
		private Vector3 _activeScale;
	}
}
