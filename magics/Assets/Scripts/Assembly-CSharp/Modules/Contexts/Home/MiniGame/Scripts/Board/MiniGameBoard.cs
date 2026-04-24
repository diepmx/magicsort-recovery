using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.MiniGame.Scripts.Board
{
	// Token: 0x02000858 RID: 2136
	public class MiniGameBoard : MonoBehaviour
	{
		// Token: 0x060044EF RID: 17647 RVA: 0x00016AB2 File Offset: 0x00014CB2
		public void Initialize(MiniGameController controller, MiniGameLevelData levelData)
		{
		}

		// Token: 0x060044F0 RID: 17648 RVA: 0x00016AB4 File Offset: 0x00014CB4
		private void InitializeCells()
		{
		}

		// Token: 0x060044F1 RID: 17649 RVA: 0x00016AB6 File Offset: 0x00014CB6
		private void InitializeItems(MiniGameLevelData levelData)
		{
		}

		// Token: 0x060044F2 RID: 17650 RVA: 0x00016AB8 File Offset: 0x00014CB8
		private void InitializeItemHiders()
		{
		}

		// Token: 0x060044F3 RID: 17651 RVA: 0x00016ABA File Offset: 0x00014CBA
		private HashSet<MiniGameBoardCell> GetItemCells(MiniGameLevelItemPlacementData itemPlacementData, MiniGameItemData itemData)
		{
			return null;
		}

		// Token: 0x060044F4 RID: 17652 RVA: 0x00016ABD File Offset: 0x00014CBD
		private void OnCellSelected(int cellId)
		{
		}

		// Token: 0x060044F5 RID: 17653 RVA: 0x00016ABF File Offset: 0x00014CBF
		public void UpdateTridentCountText()
		{
		}

		// Token: 0x060044F6 RID: 17654 RVA: 0x00016AC1 File Offset: 0x00014CC1
		public bool AreAllItemsCollected()
		{
			return false;
		}

		// Token: 0x060044F7 RID: 17655 RVA: 0x00016AC4 File Offset: 0x00014CC4
		public MiniGameBoardCell GetCellAt(int cellIndex)
		{
			return null;
		}

		// Token: 0x060044F8 RID: 17656 RVA: 0x00016AC7 File Offset: 0x00014CC7
		public MiniGameBoardCell[] GetCells()
		{
			return null;
		}

		// Token: 0x060044F9 RID: 17657 RVA: 0x00016ACA File Offset: 0x00014CCA
		public MiniGameBoardItem[] GetItems()
		{
			return null;
		}

		// Token: 0x060044FA RID: 17658 RVA: 0x00016ACD File Offset: 0x00014CCD
		public int GetItemIndex(MiniGameBoardBasicItem basicItem)
		{
			return 0;
		}

		// Token: 0x060044FB RID: 17659 RVA: 0x00016AD0 File Offset: 0x00014CD0
		public List<MiniGameBoardBoosterItem> GetBoosterItems()
		{
			return null;
		}

		// Token: 0x060044FC RID: 17660 RVA: 0x00016AD3 File Offset: 0x00014CD3
		public int GetCollectedBoosterCount()
		{
			return 0;
		}

		// Token: 0x060044FD RID: 17661 RVA: 0x00016AD6 File Offset: 0x00014CD6
		public void UpdateItemHiders()
		{
		}

		// Token: 0x060044FE RID: 17662 RVA: 0x00029E5C File Offset: 0x0002805C
		public Vector2Int GetBoardSize()
		{
			return default(Vector2Int);
		}

		// Token: 0x060044FF RID: 17663 RVA: 0x00016AD8 File Offset: 0x00014CD8
		public void PlayEnterAnimation()
		{
		}

		// Token: 0x06004500 RID: 17664 RVA: 0x00016ADA File Offset: 0x00014CDA
		public void PlayExitAnimation()
		{
		}

		// Token: 0x06004501 RID: 17665 RVA: 0x00016ADC File Offset: 0x00014CDC
		public void Dispose()
		{
		}

		// Token: 0x0400276E RID: 10094
		[SerializeField]
		private Transform _itemsParent;

		// Token: 0x0400276F RID: 10095
		[SerializeField]
		private TextMeshPro _keyCountText;

		// Token: 0x04002770 RID: 10096
		[SerializeField]
		private Animation _animation;

		// Token: 0x04002771 RID: 10097
		[SerializeField]
		private MiniGameAnimationConfig _animationConfig;

		// Token: 0x04002772 RID: 10098
		private MiniGameController _controller;

		// Token: 0x04002773 RID: 10099
		private MiniGameBoardCell[] _cells;

		// Token: 0x04002774 RID: 10100
		private MiniGameBoardItem[] _items;

		// Token: 0x04002775 RID: 10101
		private MiniGameBoardItemHider[] _itemsHiders;

		// Token: 0x04002776 RID: 10102
		private Vector2Int _boardSize;
	}
}
