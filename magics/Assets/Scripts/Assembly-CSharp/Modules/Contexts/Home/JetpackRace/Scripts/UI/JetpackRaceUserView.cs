using System;
using DG.Tweening;
using EasyButtons;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.JetpackRace.Scripts.UI
{
	// Token: 0x020009D0 RID: 2512
	public class JetpackRaceUserView : MonoBehaviour
	{
		// Token: 0x17000FE8 RID: 4072
		// (get) Token: 0x060054F3 RID: 21747 RVA: 0x0001BC2D File Offset: 0x00019E2D
		// (set) Token: 0x060054F4 RID: 21748 RVA: 0x0001BC35 File Offset: 0x00019E35
		public int UserColumnIndex { get; private set; }

		// Token: 0x17000FE9 RID: 4073
		// (get) Token: 0x060054F5 RID: 21749 RVA: 0x0001BC3E File Offset: 0x00019E3E
		// (set) Token: 0x060054F6 RID: 21750 RVA: 0x0001BC46 File Offset: 0x00019E46
		public bool IsMe { get; private set; }

		// Token: 0x060054F7 RID: 21751 RVA: 0x0001BC4F File Offset: 0x00019E4F
		public void Initialize(JetpackRaceLeaderboardPlayerViewModel viewModel)
		{
		}

		// Token: 0x060054F8 RID: 21752 RVA: 0x0001BC51 File Offset: 0x00019E51
		public void SetConfig(JetpackRaceAnimationConfig config)
		{
		}

		// Token: 0x060054F9 RID: 21753 RVA: 0x0001BC53 File Offset: 0x00019E53
		public void SetPositionForRank(int score, int maxReachableScore)
		{
		}

		// Token: 0x060054FA RID: 21754 RVA: 0x0001BC55 File Offset: 0x00019E55
		public void PlayTo(JetpackRaceLeaderboardPlayerViewModel viewModel)
		{
		}

		// Token: 0x060054FB RID: 21755 RVA: 0x0001BC57 File Offset: 0x00019E57
		[Button]
		public void PlayUserRankIncrease(int score, int maxReachableScore)
		{
		}

		// Token: 0x060054FC RID: 21756 RVA: 0x0001BC59 File Offset: 0x00019E59
		[Button]
		public void PlayUserLose(int maxReachableScore)
		{
		}

		// Token: 0x060054FD RID: 21757 RVA: 0x0001BC5B File Offset: 0x00019E5B
		public void PlayUserWin()
		{
		}

		// Token: 0x060054FE RID: 21758 RVA: 0x0001BC5D File Offset: 0x00019E5D
		public void SetUserColumn(int columnIndex)
		{
		}

		// Token: 0x060054FF RID: 21759 RVA: 0x0001BC5F File Offset: 0x00019E5F
		public void Dispose()
		{
		}

		// Token: 0x06005500 RID: 21760 RVA: 0x0001BC61 File Offset: 0x00019E61
		public void Show()
		{
		}

		// Token: 0x06005501 RID: 21761 RVA: 0x0001BC63 File Offset: 0x00019E63
		public void Hide()
		{
		}

		// Token: 0x06005502 RID: 21762 RVA: 0x0001BC65 File Offset: 0x00019E65
		public void OnDestroy()
		{
		}

		// Token: 0x040030BE RID: 12478
		[SerializeField]
		private TextMeshPro _scoreText;

		// Token: 0x040030BF RID: 12479
		[SerializeField]
		private Transform _startPosition;

		// Token: 0x040030C0 RID: 12480
		[SerializeField]
		private Transform _endPosition;

		// Token: 0x040030C1 RID: 12481
		[SerializeField]
		private Animation _animator;

		// Token: 0x040030C2 RID: 12482
		[SerializeField]
		private ParticleSystem _playerWinParticle;

		// Token: 0x040030C3 RID: 12483
		[SerializeField]
		private ParticleSystem _playerIdleParticle;

		// Token: 0x040030C6 RID: 12486
		private int _initialScore;

		// Token: 0x040030C7 RID: 12487
		private JetpackRaceAnimationConfig _config;

		// Token: 0x040030C8 RID: 12488
		private Tween _moveTween;

		// Token: 0x040030C9 RID: 12489
		private Tween _scoreTween;

		// Token: 0x040030CA RID: 12490
		private Tween _delayTween;
	}
}
