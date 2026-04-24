using System;
using System.Collections.Generic;
using DG.Tweening;
using EasyButtons;
using Modules.Contexts.Home.MiniGame.Scripts.UI;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.Home.MiniGame.Scripts.Board
{
	// Token: 0x02000863 RID: 2147
	public class MiniGameController : MonoBehaviour
	{
		// Token: 0x0600457C RID: 17788 RVA: 0x00016CEA File Offset: 0x00014EEA
		public void Initialize()
		{
		}

		// Token: 0x0600457D RID: 17789 RVA: 0x00016CEC File Offset: 0x00014EEC
		private void InitializeCurrentLevel()
		{
		}

		// Token: 0x0600457E RID: 17790 RVA: 0x00016CEE File Offset: 0x00014EEE
		private void InitializeBoard()
		{
		}

		// Token: 0x0600457F RID: 17791 RVA: 0x00016CF0 File Offset: 0x00014EF0
		private void InitializeItemSlots()
		{
		}

		// Token: 0x06004580 RID: 17792 RVA: 0x00016CF2 File Offset: 0x00014EF2
		private void InitializeLastState()
		{
		}

		// Token: 0x06004581 RID: 17793 RVA: 0x00016CF4 File Offset: 0x00014EF4
		private void InitializeRevealButton()
		{
		}

		// Token: 0x06004582 RID: 17794 RVA: 0x00016CF6 File Offset: 0x00014EF6
		private void InitializeTutorialController()
		{
		}

		// Token: 0x06004583 RID: 17795 RVA: 0x00016CF8 File Offset: 0x00014EF8
		public void OnCellSelected(MiniGameBoardCell cell)
		{
		}

		// Token: 0x06004584 RID: 17796 RVA: 0x00016CFA File Offset: 0x00014EFA
		private void HitCell(MiniGameBoardCell cell)
		{
		}

		// Token: 0x06004585 RID: 17797 RVA: 0x00016CFC File Offset: 0x00014EFC
		private MiniGameCellHitResult ProcessCellHitResult(MiniGameBoardCell cell)
		{
			return null;
		}

		// Token: 0x06004586 RID: 17798 RVA: 0x00016CFF File Offset: 0x00014EFF
		private void PlayCellHitSequence(MiniGameCellHitResult cellHitResult)
		{
		}

		// Token: 0x06004587 RID: 17799 RVA: 0x00016D01 File Offset: 0x00014F01
		private List<MiniGameBoardItem> TryCollectItems()
		{
			return null;
		}

		// Token: 0x06004588 RID: 17800 RVA: 0x00016D04 File Offset: 0x00014F04
		private Dictionary<MiniGameBoardBasicItem, MiniGameBoardItemSlot> GetCollectedItemsSlotMap(List<MiniGameBoardItem> collectedItems)
		{
			return null;
		}

		// Token: 0x06004589 RID: 17801 RVA: 0x00016D07 File Offset: 0x00014F07
		private Dictionary<MiniGameBoardBoosterItem, List<MiniGameBoardCell>> ProcessBoosterHitCells(List<MiniGameBoardItem> collectedItems)
		{
			return null;
		}

		// Token: 0x0600458A RID: 17802 RVA: 0x00016D0A File Offset: 0x00014F0A
		private Tween PlayStageCompletedSequence(int completedStageIndex)
		{
			return null;
		}

		// Token: 0x0600458B RID: 17803 RVA: 0x00016D0D File Offset: 0x00014F0D
		private Tween PlayAllStagesCompletedSequence()
		{
			return null;
		}

		// Token: 0x0600458C RID: 17804 RVA: 0x00016D10 File Offset: 0x00014F10
		private void CreateNextStageBoard()
		{
		}

		// Token: 0x0600458D RID: 17805 RVA: 0x00016D12 File Offset: 0x00014F12
		private bool HasTrident()
		{
			return false;
		}

		// Token: 0x0600458E RID: 17806 RVA: 0x00016D15 File Offset: 0x00014F15
		private int GetTridentCount()
		{
			return 0;
		}

		// Token: 0x0600458F RID: 17807 RVA: 0x00016D18 File Offset: 0x00014F18
		private void SpendTrident()
		{
		}

		// Token: 0x06004590 RID: 17808 RVA: 0x00016D1A File Offset: 0x00014F1A
		private bool HasMaxTridentCount()
		{
			return false;
		}

		// Token: 0x06004591 RID: 17809 RVA: 0x00016D1D File Offset: 0x00014F1D
		private void UpdateTridentCountText()
		{
		}

		// Token: 0x06004592 RID: 17810 RVA: 0x00016D1F File Offset: 0x00014F1F
		public string GetTridentCountText()
		{
			return null;
		}

		// Token: 0x06004593 RID: 17811 RVA: 0x00016D22 File Offset: 0x00014F22
		public MiniGameBoardItem CreateItem(MiniGameLevelItemPlacementData itemPlacementData)
		{
			return null;
		}

		// Token: 0x06004594 RID: 17812 RVA: 0x00016D25 File Offset: 0x00014F25
		private List<MiniGameBoardCell> GetTargetCellsForBoosterItem(MiniGameBoardBoosterItem boosterItem)
		{
			return null;
		}

		// Token: 0x06004595 RID: 17813 RVA: 0x00016D28 File Offset: 0x00014F28
		private MiniGameBoardItemSlot GetItemSlotByIndex(int itemIndex)
		{
			return null;
		}

		// Token: 0x06004596 RID: 17814 RVA: 0x00016D2B File Offset: 0x00014F2B
		private MiniGameLevelItemPlacementData GetItemLevelPlacementDataByIndex(int itemIndex)
		{
			return null;
		}

		// Token: 0x06004597 RID: 17815 RVA: 0x00029EA4 File Offset: 0x000280A4
		public Vector3 GetBoardItemScaleBySize(Vector2Int boardSize)
		{
			return default(Vector3);
		}

		// Token: 0x06004598 RID: 17816 RVA: 0x00016D2E File Offset: 0x00014F2E
		private MiniGameTridentView GetAvailableTridentView()
		{
			return null;
		}

		// Token: 0x06004599 RID: 17817 RVA: 0x00016D31 File Offset: 0x00014F31
		private int GetMaxTridentCountForAllLevels()
		{
			return 0;
		}

		// Token: 0x0600459A RID: 17818 RVA: 0x00016D34 File Offset: 0x00014F34
		private void SetRevealAllButtonActive(bool isActive)
		{
		}

		// Token: 0x0600459B RID: 17819 RVA: 0x00016D36 File Offset: 0x00014F36
		private Tween ActivateRevealAllButton()
		{
			return null;
		}

		// Token: 0x0600459C RID: 17820 RVA: 0x00016D39 File Offset: 0x00014F39
		private bool IsRevealAllButtonActive()
		{
			return false;
		}

		// Token: 0x0600459D RID: 17821 RVA: 0x00016D3C File Offset: 0x00014F3C
		private void OnRevealAllButtonClicked()
		{
		}

		// Token: 0x0600459E RID: 17822 RVA: 0x00016D3E File Offset: 0x00014F3E
		[Button]
		private void RevealBoard()
		{
		}

		// Token: 0x0600459F RID: 17823 RVA: 0x00016D40 File Offset: 0x00014F40
		private void SetInputBlockerActive(bool isActive)
		{
		}

		// Token: 0x060045A0 RID: 17824 RVA: 0x00016D42 File Offset: 0x00014F42
		private MiniGameBoardCell GetTargetTutorialCell()
		{
			return null;
		}

		// Token: 0x060045A1 RID: 17825 RVA: 0x00016D45 File Offset: 0x00014F45
		private bool TryActivateBoosterDynamically(MiniGameBoardCell hitCell, List<MiniGameBoardItem> collectedItems)
		{
			return false;
		}

		// Token: 0x060045A2 RID: 17826 RVA: 0x00016D48 File Offset: 0x00014F48
		private bool ShouldTridentHitSlowly(MiniGameBoardCell hitCell, List<MiniGameBoardItem> collectedItems)
		{
			return false;
		}

		// Token: 0x060045A3 RID: 17827 RVA: 0x00016D4B File Offset: 0x00014F4B
		public void Dispose()
		{
		}

		// Token: 0x040027AD RID: 10157
		[SerializeField]
		private MiniGameBoardConfig _boardConfig;

		// Token: 0x040027AE RID: 10158
		[SerializeField]
		private MiniGameItemDataConfig _itemDataConfig;

		// Token: 0x040027AF RID: 10159
		[SerializeField]
		private MiniGameLevelsConfig _levelsConfig;

		// Token: 0x040027B0 RID: 10160
		[SerializeField]
		private MiniGameAnimationConfig _animationConfig;

		// Token: 0x040027B1 RID: 10161
		[SerializeField]
		private MiniGameTutorialController _tutorialController;

		// Token: 0x040027B2 RID: 10162
		[SerializeField]
		private MiniGameBoardItemSlotsContainer _itemSlotsContainer;

		// Token: 0x040027B3 RID: 10163
		[SerializeField]
		private MiniGameProgressBarView _progressBarView;

		// Token: 0x040027B4 RID: 10164
		[SerializeField]
		private MiniGameTridentView _tridentViewPrefab;

		// Token: 0x040027B5 RID: 10165
		[SerializeField]
		private Button _revealAllButton;

		// Token: 0x040027B6 RID: 10166
		[SerializeField]
		private Transform _revealAllButtonParent;

		// Token: 0x040027B7 RID: 10167
		[SerializeField]
		private Transform _inputBlocker;

		// Token: 0x040027B8 RID: 10168
		[SerializeField]
		private Transform[] _allStagesCompletedTransforms;

		// Token: 0x040027B9 RID: 10169
		private MiniGameLevelData _currentLevelData;

		// Token: 0x040027BA RID: 10170
		private MiniGameBoard _currentBoard;

		// Token: 0x040027BB RID: 10171
		private MiniGameBoard _nextStageBoard;

		// Token: 0x040027BC RID: 10172
		private MiniGameService _service;

		// Token: 0x040027BD RID: 10173
		private List<MiniGameTridentView> _tridentViews;

		// Token: 0x040027BE RID: 10174
		private List<Sequence> _hitSequences;

		// Token: 0x040027BF RID: 10175
		private Sequence _revealSequence;

		// Token: 0x040027C0 RID: 10176
		private bool _hasMaxTridentCount;
	}
}
