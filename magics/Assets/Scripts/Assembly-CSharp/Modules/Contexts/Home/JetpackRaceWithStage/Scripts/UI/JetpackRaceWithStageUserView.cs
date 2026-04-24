using System;
using DG.Tweening;
using EasyButtons;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.JetpackRaceWithStage.Scripts.UI
{
	// Token: 0x020009A2 RID: 2466
	public class JetpackRaceWithStageUserView : MonoBehaviour
	{
		// Token: 0x17000F67 RID: 3943
		// (get) Token: 0x060052C7 RID: 21191 RVA: 0x0001B018 File Offset: 0x00019218
		// (set) Token: 0x060052C8 RID: 21192 RVA: 0x0001B020 File Offset: 0x00019220
		public int UserColumnIndex { get; private set; }

		// Token: 0x17000F68 RID: 3944
		// (get) Token: 0x060052C9 RID: 21193 RVA: 0x0001B029 File Offset: 0x00019229
		// (set) Token: 0x060052CA RID: 21194 RVA: 0x0001B031 File Offset: 0x00019231
		public bool IsMe { get; private set; }

		// Token: 0x060052CB RID: 21195 RVA: 0x0001B03A File Offset: 0x0001923A
		public void Initialize(JetpackRaceWithStageLeaderboardPlayerViewModel viewModel, Vector3 startPosition, Vector3 endPosition, int stage)
		{
		}

		// Token: 0x060052CC RID: 21196 RVA: 0x0001B03C File Offset: 0x0001923C
		public void SetConfig(JetpackRaceWithStageAnimationConfig config)
		{
		}

		// Token: 0x060052CD RID: 21197 RVA: 0x0001B03E File Offset: 0x0001923E
		public void SetPositionForRank(int score, int maxReachableScore)
		{
		}

		// Token: 0x060052CE RID: 21198 RVA: 0x0001B040 File Offset: 0x00019240
		public void PlayTo(JetpackRaceWithStageLeaderboardPlayerViewModel viewModel)
		{
		}

		// Token: 0x060052CF RID: 21199 RVA: 0x0001B042 File Offset: 0x00019242
		[Button]
		public void PlayUserRankIncrease(int score, int maxReachableScore)
		{
		}

		// Token: 0x060052D0 RID: 21200 RVA: 0x0001B044 File Offset: 0x00019244
		[Button]
		public void PlayUserLose(int maxReachableScore)
		{
		}

		// Token: 0x060052D1 RID: 21201 RVA: 0x0001B046 File Offset: 0x00019246
		public void PlayUserWin()
		{
		}

		// Token: 0x060052D2 RID: 21202 RVA: 0x0001B048 File Offset: 0x00019248
		public void SetUserColumn(int columnIndex)
		{
		}

		// Token: 0x060052D3 RID: 21203 RVA: 0x0001B04A File Offset: 0x0001924A
		public void Dispose()
		{
		}

		// Token: 0x060052D4 RID: 21204 RVA: 0x0001B04C File Offset: 0x0001924C
		public void Show()
		{
		}

		// Token: 0x060052D5 RID: 21205 RVA: 0x0001B04E File Offset: 0x0001924E
		public void Hide()
		{
		}

		// Token: 0x060052D6 RID: 21206 RVA: 0x0001B050 File Offset: 0x00019250
		public void OnDestroy()
		{
		}

		// Token: 0x04002F97 RID: 12183
		[SerializeField]
		private TextMeshPro _scoreText;

		// Token: 0x04002F98 RID: 12184
		[SerializeField]
		private Vector3 _startPosition;

		// Token: 0x04002F99 RID: 12185
		[SerializeField]
		private Vector3 _endPosition;

		// Token: 0x04002F9A RID: 12186
		[SerializeField]
		private Animation _animator;

		// Token: 0x04002F9B RID: 12187
		[SerializeField]
		private ParticleSystem _playerWinParticle;

		// Token: 0x04002F9C RID: 12188
		[SerializeField]
		private ParticleSystem _playerIdleParticle;

		// Token: 0x04002F9F RID: 12191
		private int _initialScore;

		// Token: 0x04002FA0 RID: 12192
		private JetpackRaceWithStageAnimationConfig _config;

		// Token: 0x04002FA1 RID: 12193
		private Tween _moveTween;

		// Token: 0x04002FA2 RID: 12194
		private Tween _scoreTween;

		// Token: 0x04002FA3 RID: 12195
		private Tween _delayTween;
	}
}
