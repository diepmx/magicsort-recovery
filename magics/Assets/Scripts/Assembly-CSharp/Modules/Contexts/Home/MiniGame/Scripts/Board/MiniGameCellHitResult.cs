using System;
using System.Collections.Generic;

namespace Modules.Contexts.Home.MiniGame.Scripts.Board
{
	// Token: 0x02000862 RID: 2146
	public class MiniGameCellHitResult
	{
		// Token: 0x17000CC8 RID: 3272
		// (get) Token: 0x0600456B RID: 17771 RVA: 0x00016C5A File Offset: 0x00014E5A
		// (set) Token: 0x0600456C RID: 17772 RVA: 0x00016C62 File Offset: 0x00014E62
		public MiniGameBoardCell HitCell { get; set; }

		// Token: 0x17000CC9 RID: 3273
		// (get) Token: 0x0600456D RID: 17773 RVA: 0x00016C6B File Offset: 0x00014E6B
		// (set) Token: 0x0600456E RID: 17774 RVA: 0x00016C73 File Offset: 0x00014E73
		public List<MiniGameBoardItem> CollectedItems { get; set; }

		// Token: 0x17000CCA RID: 3274
		// (get) Token: 0x0600456F RID: 17775 RVA: 0x00016C7C File Offset: 0x00014E7C
		// (set) Token: 0x06004570 RID: 17776 RVA: 0x00016C84 File Offset: 0x00014E84
		public Dictionary<MiniGameBoardBasicItem, MiniGameBoardItemSlot> CollectedItemsSlotsMap { get; set; }

		// Token: 0x17000CCB RID: 3275
		// (get) Token: 0x06004571 RID: 17777 RVA: 0x00016C8D File Offset: 0x00014E8D
		// (set) Token: 0x06004572 RID: 17778 RVA: 0x00016C95 File Offset: 0x00014E95
		public Dictionary<MiniGameBoardBoosterItem, List<MiniGameBoardCell>> BoosterHitCells { get; set; }

		// Token: 0x17000CCC RID: 3276
		// (get) Token: 0x06004573 RID: 17779 RVA: 0x00016C9E File Offset: 0x00014E9E
		// (set) Token: 0x06004574 RID: 17780 RVA: 0x00016CA6 File Offset: 0x00014EA6
		public MiniGameTridentView TridentView { get; set; }

		// Token: 0x17000CCD RID: 3277
		// (get) Token: 0x06004575 RID: 17781 RVA: 0x00016CAF File Offset: 0x00014EAF
		// (set) Token: 0x06004576 RID: 17782 RVA: 0x00016CB7 File Offset: 0x00014EB7
		public bool ShouldTridentHitSlowly { get; set; }

		// Token: 0x17000CCE RID: 3278
		// (get) Token: 0x06004577 RID: 17783 RVA: 0x00016CC0 File Offset: 0x00014EC0
		// (set) Token: 0x06004578 RID: 17784 RVA: 0x00016CC8 File Offset: 0x00014EC8
		public bool IsBoosterActivatedDynamically { get; set; }

		// Token: 0x17000CCF RID: 3279
		// (get) Token: 0x06004579 RID: 17785 RVA: 0x00016CD1 File Offset: 0x00014ED1
		// (set) Token: 0x0600457A RID: 17786 RVA: 0x00016CD9 File Offset: 0x00014ED9
		public bool IsStageCompleted { get; set; }

		// Token: 0x0600457B RID: 17787 RVA: 0x00016CE2 File Offset: 0x00014EE2
		public MiniGameCellHitResult(MiniGameBoardCell hitCell)
		{
		}
	}
}
