using System;
using System.Collections.Generic;
using DG.Tweening;
using Modules.Contexts.GamePlay.Board.Common.Scripts;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Snitch;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Water;
using Modules.Contexts.GamePlay.Levels.Scripts.Cell;
using Modules.Contexts.Home.Snitch.Scripts;
using Modules.Infrastructure.Common.Scripts.Component;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Snitch.Scripts
{
	// Token: 0x0200033D RID: 829
	public class SnitchInGameManager : MonoBehaviour, IDisposable
	{
		// Token: 0x060010E9 RID: 4329 RVA: 0x00006332 File Offset: 0x00004532
		public void Initialize(BottleCollections bottleCollections)
		{
		}

		// Token: 0x060010EA RID: 4330 RVA: 0x00006334 File Offset: 0x00004534
		public void OnLevelStart(List<ExternalSnitchObject> externalSnitches, List<SnitchSpawnInfo> levelSnitchInfo, Action onComplete)
		{
		}

		// Token: 0x060010EB RID: 4331 RVA: 0x00006336 File Offset: 0x00004536
		public RedSnitchMoveTarget GetRedSnitchMoveTargetByIndex(int index)
		{
			return null;
		}

		// Token: 0x060010EC RID: 4332 RVA: 0x00006339 File Offset: 0x00004539
		public NormalSnitchMoveTarget GetNormalSnitchMoveTargetForIndex(int index)
		{
			return null;
		}

		// Token: 0x060010ED RID: 4333 RVA: 0x0000633C File Offset: 0x0000453C
		public void PerformSnitch(SnitchItem snitchItem)
		{
		}

		// Token: 0x060010EE RID: 4334 RVA: 0x0000633E File Offset: 0x0000453E
		private void PerformNormalSnitch(SnitchItem normalSnitch)
		{
		}

		// Token: 0x060010EF RID: 4335 RVA: 0x00006340 File Offset: 0x00004540
		public void OnNormalSnitchHitTarget(SnitchTarget snitchTarget)
		{
		}

		// Token: 0x060010F0 RID: 4336 RVA: 0x00006342 File Offset: 0x00004542
		public void OnNormalSnitchPlaceTarget(SnitchSpawnInfo spawnInfo)
		{
		}

		// Token: 0x060010F1 RID: 4337 RVA: 0x00006344 File Offset: 0x00004544
		private void PerformRedSnitch(SnitchItem redSnitch)
		{
		}

		// Token: 0x060010F2 RID: 4338 RVA: 0x00006346 File Offset: 0x00004546
		private Tween MoveSnitchItemToTarget(SnitchItem snitchItem, AItem targetItem, Action onComplete)
		{
			return null;
		}

		// Token: 0x060010F3 RID: 4339 RVA: 0x00006349 File Offset: 0x00004549
		private int GetTargetItemRowIndex(AItem targetItem)
		{
			return 0;
		}

		// Token: 0x060010F4 RID: 4340 RVA: 0x0000634C File Offset: 0x0000454C
		public void OnRedSnitchHitTarget(AItem targetItem)
		{
		}

		// Token: 0x060010F5 RID: 4341 RVA: 0x0000634E File Offset: 0x0000454E
		public void OnRedSnitchPlaceTarget(SnitchSpawnInfo spawnInfo)
		{
		}

		// Token: 0x060010F6 RID: 4342 RVA: 0x00006350 File Offset: 0x00004550
		private void RevealCell(Cell targetCell, BottleItem targetBottle)
		{
		}

		// Token: 0x060010F7 RID: 4343 RVA: 0x00006352 File Offset: 0x00004552
		private void RevealBottleCells(BottleItem bottle)
		{
		}

		// Token: 0x060010F8 RID: 4344 RVA: 0x00006354 File Offset: 0x00004554
		private void ChangeSnitchWaterColor(WaterItem water)
		{
		}

		// Token: 0x060010F9 RID: 4345 RVA: 0x00006356 File Offset: 0x00004556
		public void LockTarget(AItem targetItem)
		{
		}

		// Token: 0x060010FA RID: 4346 RVA: 0x00006358 File Offset: 0x00004558
		public void UnlockTarget(AItem targetItem)
		{
		}

		// Token: 0x060010FB RID: 4347 RVA: 0x0000635A File Offset: 0x0000455A
		private void MarkTargetItemAsSelected(AItem targetItem)
		{
		}

		// Token: 0x060010FC RID: 4348 RVA: 0x0000635C File Offset: 0x0000455C
		public bool ShouldShowTutorial()
		{
			return false;
		}

		// Token: 0x060010FD RID: 4349 RVA: 0x0000635F File Offset: 0x0000455F
		public void StartTutorial()
		{
		}

		// Token: 0x060010FE RID: 4350 RVA: 0x00006361 File Offset: 0x00004561
		public void OnTutorialStarted()
		{
		}

		// Token: 0x060010FF RID: 4351 RVA: 0x00006363 File Offset: 0x00004563
		public void OnTutorialEnd()
		{
		}

		// Token: 0x06001100 RID: 4352 RVA: 0x00006365 File Offset: 0x00004565
		private void OnNewBlockerIntroductionStarted()
		{
		}

		// Token: 0x06001101 RID: 4353 RVA: 0x00006367 File Offset: 0x00004567
		private void OnNewBlockerIntroductionEnd()
		{
		}

		// Token: 0x06001102 RID: 4354 RVA: 0x00006369 File Offset: 0x00004569
		public void OnAllStatesCompleted()
		{
		}

		// Token: 0x06001103 RID: 4355 RVA: 0x0000636B File Offset: 0x0000456B
		private bool IsFallbackPremiumHitActive()
		{
			return false;
		}

		// Token: 0x06001104 RID: 4356 RVA: 0x0000636E File Offset: 0x0000456E
		public bool IsLevelSnitchSpawnActive()
		{
			return false;
		}

		// Token: 0x06001105 RID: 4357 RVA: 0x00006371 File Offset: 0x00004571
		private void AnimationLockTargetBottle(AItem targetItem)
		{
		}

		// Token: 0x06001106 RID: 4358 RVA: 0x00006373 File Offset: 0x00004573
		private void AnimationUnlockTargetBottle(AItem targetItem)
		{
		}

		// Token: 0x06001107 RID: 4359 RVA: 0x00006375 File Offset: 0x00004575
		public void Dispose()
		{
		}

		// Token: 0x04000977 RID: 2423
		[SerializeField]
		private SnitchBoxView _boxView;

		// Token: 0x04000978 RID: 2424
		private SnitchService _snitchService;

		// Token: 0x04000979 RID: 2425
		private SnitchTargetFinder _targetFinder;

		// Token: 0x0400097A RID: 2426
		private BottleCollections _bottleCollections;

		// Token: 0x0400097B RID: 2427
		private List<ExternalSnitchObject> _externalSnitches;

		// Token: 0x0400097C RID: 2428
		private List<SnitchSpawnInfo> _levelSnitchSpawnInfos;

		// Token: 0x0400097D RID: 2429
		private bool _placedToNoQuestionMarkCell;

		// Token: 0x0400097E RID: 2430
		private Action _onLevelStartCompleteAction;
	}
}
