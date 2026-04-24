using System;
using System.Collections.Generic;
using DG.Tweening;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Snitch;
using Modules.Infrastructure.Common.Scripts.Component;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Snitch.Scripts
{
	// Token: 0x0200033C RID: 828
	public class SnitchBoxView : MonoBehaviour, IDisposable
	{
		// Token: 0x060010C7 RID: 4295 RVA: 0x000062DF File Offset: 0x000044DF
		public void Initialize(SnitchInGameManager snitchInGameManager)
		{
		}

		// Token: 0x060010C8 RID: 4296 RVA: 0x000062E1 File Offset: 0x000044E1
		public void OnLevelStart()
		{
		}

		// Token: 0x060010C9 RID: 4297 RVA: 0x000062E3 File Offset: 0x000044E3
		private void Update()
		{
		}

		// Token: 0x060010CA RID: 4298 RVA: 0x000062E5 File Offset: 0x000044E5
		private void PlayAndWait(Tween tween, bool markComplete = false)
		{
		}

		// Token: 0x060010CB RID: 4299 RVA: 0x000062E7 File Offset: 0x000044E7
		private void AdvanceState()
		{
		}

		// Token: 0x060010CC RID: 4300 RVA: 0x000062E9 File Offset: 0x000044E9
		private Tween PlayEntrySequence()
		{
			return null;
		}

		// Token: 0x060010CD RID: 4301 RVA: 0x000062EC File Offset: 0x000044EC
		private Sequence BoxEntryAnimation()
		{
			return null;
		}

		// Token: 0x060010CE RID: 4302 RVA: 0x000062EF File Offset: 0x000044EF
		private Tween TryPlayRedSnitchesRise()
		{
			return null;
		}

		// Token: 0x060010CF RID: 4303 RVA: 0x000062F2 File Offset: 0x000044F2
		private Tween PlayRiseRedSnitchesOnSitSequence()
		{
			return null;
		}

		// Token: 0x060010D0 RID: 4304 RVA: 0x000062F5 File Offset: 0x000044F5
		private Tween PlayRiseRedSnitchesOnHitSequence()
		{
			return null;
		}

		// Token: 0x060010D1 RID: 4305 RVA: 0x000062F8 File Offset: 0x000044F8
		private Tween PlayRiseNormalSnitchesSequence()
		{
			return null;
		}

		// Token: 0x060010D2 RID: 4306 RVA: 0x000062FB File Offset: 0x000044FB
		private Tween PlayMoveRedSnitchSequence(int index)
		{
			return null;
		}

		// Token: 0x060010D3 RID: 4307 RVA: 0x00028354 File Offset: 0x00026554
		public Vector3 TryGetTargetSnitchTargetHitPosition(AItem targetItem)
		{
			return default(Vector3);
		}

		// Token: 0x060010D4 RID: 4308 RVA: 0x000062FE File Offset: 0x000044FE
		private Tween PlayMoveNormalSnitchesSequence()
		{
			return null;
		}

		// Token: 0x060010D5 RID: 4309 RVA: 0x00006301 File Offset: 0x00004501
		private Tween PlayMoveNormalSnitchSequence(int index)
		{
			return null;
		}

		// Token: 0x060010D6 RID: 4310 RVA: 0x00006304 File Offset: 0x00004504
		private void CreateSnitchViews()
		{
		}

		// Token: 0x060010D7 RID: 4311 RVA: 0x00006306 File Offset: 0x00004506
		private SnitchItemView CreateSnitchView(SnitchItemType itemType, Transform parent, int sortingOffset)
		{
			return null;
		}

		// Token: 0x060010D8 RID: 4312 RVA: 0x00006309 File Offset: 0x00004509
		private void SetSnitchEntryStartValues()
		{
		}

		// Token: 0x060010D9 RID: 4313 RVA: 0x0000630B File Offset: 0x0000450B
		private void ClearSnitchViews()
		{
		}

		// Token: 0x060010DA RID: 4314 RVA: 0x0000630D File Offset: 0x0000450D
		private void Show()
		{
		}

		// Token: 0x060010DB RID: 4315 RVA: 0x0000630F File Offset: 0x0000450F
		private void Hide()
		{
		}

		// Token: 0x060010DC RID: 4316 RVA: 0x00006311 File Offset: 0x00004511
		public void OnTutorialStarted()
		{
		}

		// Token: 0x060010DD RID: 4317 RVA: 0x00006313 File Offset: 0x00004513
		public void OnTutorialEnd()
		{
		}

		// Token: 0x060010DE RID: 4318 RVA: 0x00006315 File Offset: 0x00004515
		private void SetSorting(Sorting sorting)
		{
		}

		// Token: 0x060010DF RID: 4319 RVA: 0x00006317 File Offset: 0x00004517
		private void CheckTutorialState()
		{
		}

		// Token: 0x060010E0 RID: 4320 RVA: 0x00006319 File Offset: 0x00004519
		private void InitializeNewBlockerToIntroduceCheck()
		{
		}

		// Token: 0x060010E1 RID: 4321 RVA: 0x0000631B File Offset: 0x0000451B
		private void CheckNewBlockerIntroductionState()
		{
		}

		// Token: 0x060010E2 RID: 4322 RVA: 0x0000631D File Offset: 0x0000451D
		public void OnNewBlockerIntroductionEnd()
		{
		}

		// Token: 0x060010E3 RID: 4323 RVA: 0x0000631F File Offset: 0x0000451F
		public bool IsWaitingNewBlockerIntroduction()
		{
			return false;
		}

		// Token: 0x060010E4 RID: 4324 RVA: 0x00006322 File Offset: 0x00004522
		private void OnAllStatesCompleted()
		{
		}

		// Token: 0x060010E5 RID: 4325 RVA: 0x00006324 File Offset: 0x00004524
		public void Dispose()
		{
		}

		// Token: 0x04000966 RID: 2406
		[SerializeField]
		private Transform _view;

		// Token: 0x04000967 RID: 2407
		[SerializeField]
		private SnitchItemView _snitchViewPrefab;

		// Token: 0x04000968 RID: 2408
		[SerializeField]
		private SnitchAnimationConfig _config;

		// Token: 0x04000969 RID: 2409
		[SerializeField]
		private Transform[] _redSnitchSpawnPoints;

		// Token: 0x0400096A RID: 2410
		[SerializeField]
		private Transform[] _normalSnitchSpawnPoints;

		// Token: 0x0400096B RID: 2411
		[SerializeField]
		private Transform _tutorialEffects;

		// Token: 0x0400096C RID: 2412
		[SerializeField]
		private Transform _rotationPivot;

		// Token: 0x0400096D RID: 2413
		[SerializeField]
		private List<SpriteRenderer> _shadows;

		// Token: 0x0400096E RID: 2414
		private List<SnitchItemView> _redSnitchViews;

		// Token: 0x0400096F RID: 2415
		private List<SnitchItemView> _normalSnitchViews;

		// Token: 0x04000970 RID: 2416
		private SnitchInGameManager _snitchInGameManager;

		// Token: 0x04000971 RID: 2417
		private SnitchBoxView.SnitchAnimationState _currentState;

		// Token: 0x04000972 RID: 2418
		private bool _isTweenPlaying;

		// Token: 0x04000973 RID: 2419
		private bool _isSequenceFinished;

		// Token: 0x04000974 RID: 2420
		private bool _isTutorialChecked;

		// Token: 0x04000975 RID: 2421
		private bool _isNewBlockerIntroChecked;

		// Token: 0x04000976 RID: 2422
		private bool _hasNewBlockerToIntroduce;

		// Token: 0x02000DDD RID: 3549
		private enum SnitchAnimationState
		{
			// Token: 0x04004354 RID: 17236
			Disabled,
			// Token: 0x04004355 RID: 17237
			WaitingNewBlockerIntroduction,
			// Token: 0x04004356 RID: 17238
			BoxEntry,
			// Token: 0x04004357 RID: 17239
			Tutorial,
			// Token: 0x04004358 RID: 17240
			RiseRedSnitches,
			// Token: 0x04004359 RID: 17241
			MoveRedSnitch1,
			// Token: 0x0400435A RID: 17242
			MoveRedSnitch2,
			// Token: 0x0400435B RID: 17243
			RiseNormalSnitches,
			// Token: 0x0400435C RID: 17244
			MoveNormalSnitches
		}
	}
}
