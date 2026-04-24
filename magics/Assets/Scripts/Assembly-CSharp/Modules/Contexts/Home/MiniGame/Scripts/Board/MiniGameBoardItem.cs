using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Contexts.Home.MiniGame.Scripts.Board
{
	// Token: 0x0200085D RID: 2141
	public abstract class MiniGameBoardItem : MonoBehaviour
	{
		// Token: 0x17000CC4 RID: 3268
		// (get) Token: 0x0600453B RID: 17723 RVA: 0x00016B9C File Offset: 0x00014D9C
		// (set) Token: 0x0600453C RID: 17724 RVA: 0x00016BA4 File Offset: 0x00014DA4
		public MiniGameItemData ItemData { get; protected set; }

		// Token: 0x17000CC5 RID: 3269
		// (get) Token: 0x0600453D RID: 17725 RVA: 0x00016BAD File Offset: 0x00014DAD
		// (set) Token: 0x0600453E RID: 17726 RVA: 0x00016BB5 File Offset: 0x00014DB5
		public MiniGameLevelItemPlacementData ItemPlacementData { get; protected set; }

		// Token: 0x17000CC6 RID: 3270
		// (get) Token: 0x0600453F RID: 17727 RVA: 0x00016BBE File Offset: 0x00014DBE
		// (set) Token: 0x06004540 RID: 17728 RVA: 0x00016BC6 File Offset: 0x00014DC6
		public bool IsCollected { get; protected set; }

		// Token: 0x06004541 RID: 17729 RVA: 0x00016BCF File Offset: 0x00014DCF
		public virtual void Initialize(MiniGameItemData itemData, MiniGameLevelItemPlacementData itemPlacementData)
		{
		}

		// Token: 0x06004542 RID: 17730 RVA: 0x00016BD1 File Offset: 0x00014DD1
		public void InitializeCells(HashSet<MiniGameBoardCell> cells)
		{
		}

		// Token: 0x06004543 RID: 17731 RVA: 0x00016BD3 File Offset: 0x00014DD3
		private void UpdatePosition()
		{
		}

		// Token: 0x06004544 RID: 17732 RVA: 0x00016BD5 File Offset: 0x00014DD5
		public bool TryCollect()
		{
			return false;
		}

		// Token: 0x06004545 RID: 17733 RVA: 0x00016BD8 File Offset: 0x00014DD8
		public int GetActiveCellCount()
		{
			return 0;
		}

		// Token: 0x06004546 RID: 17734 RVA: 0x00016BDB File Offset: 0x00014DDB
		public HashSet<MiniGameBoardCell> GetActiveCells()
		{
			return null;
		}

		// Token: 0x06004547 RID: 17735 RVA: 0x00016BDE File Offset: 0x00014DDE
		public HashSet<MiniGameBoardCell> GetCells()
		{
			return null;
		}

		// Token: 0x06004548 RID: 17736 RVA: 0x00016BE1 File Offset: 0x00014DE1
		public void CollectImmediately()
		{
		}

		// Token: 0x06004549 RID: 17737 RVA: 0x00016BE3 File Offset: 0x00014DE3
		public virtual void Dispose()
		{
		}

		// Token: 0x0400278F RID: 10127
		protected HashSet<MiniGameBoardCell> _cells;
	}
}
