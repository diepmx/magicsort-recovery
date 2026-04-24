using System;
using DG.Tweening;
using EasyButtons;
using Modules.Contexts.Home.MagicStreakTournament.Scripts.UI.Banner;
using UnityEngine;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts.UI.LobbyButton
{
	// Token: 0x020008A3 RID: 2211
	public class MagicStreakTournamentHatCollectableView : MonoBehaviour
	{
		// Token: 0x06004774 RID: 18292 RVA: 0x000174CD File Offset: 0x000156CD
		private void Start()
		{
		}

		// Token: 0x06004775 RID: 18293 RVA: 0x000174CF File Offset: 0x000156CF
		private void CachePathPoints()
		{
		}

		// Token: 0x06004776 RID: 18294 RVA: 0x000174D1 File Offset: 0x000156D1
		[Button]
		public Tween PlayHatAnimation(int getEarnedHats)
		{
			return null;
		}

		// Token: 0x06004777 RID: 18295 RVA: 0x000174D4 File Offset: 0x000156D4
		private Sequence GetHatMoveSequence(SpriteRenderer collectable)
		{
			return null;
		}

		// Token: 0x06004778 RID: 18296 RVA: 0x000174D7 File Offset: 0x000156D7
		private void LobbyIconAnimation()
		{
		}

		// Token: 0x06004779 RID: 18297 RVA: 0x000174D9 File Offset: 0x000156D9
		private void OnDestroy()
		{
		}

		// Token: 0x040028F0 RID: 10480
		[SerializeField]
		private MagicStreakTournamentBannerAnimationConfig _animationConfig;

		// Token: 0x040028F1 RID: 10481
		[SerializeField]
		private SpriteRenderer[] _collectables;

		// Token: 0x040028F2 RID: 10482
		[SerializeField]
		private Transform _initialTransform;

		// Token: 0x040028F3 RID: 10483
		[SerializeField]
		private Transform[] _pathTransforms;

		// Token: 0x040028F4 RID: 10484
		[SerializeField]
		private Transform _lobbyIconTransform;

		// Token: 0x040028F5 RID: 10485
		[SerializeField]
		private ParticleSystem _onCurrencyArrivedParticleSystem;

		// Token: 0x040028F6 RID: 10486
		private Vector3[] _pathPoints;

		// Token: 0x040028F7 RID: 10487
		private Vector3 _lobbyIconInitialScale;

		// Token: 0x040028F8 RID: 10488
		private Sequence _lobbyIconScaleSequence;

		// Token: 0x040028F9 RID: 10489
		private Sequence _hatMoveSequence;
	}
}
