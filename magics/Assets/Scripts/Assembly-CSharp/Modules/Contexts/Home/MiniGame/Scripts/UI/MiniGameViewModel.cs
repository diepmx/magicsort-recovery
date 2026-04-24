using System;
using System.Collections.Generic;

namespace Modules.Contexts.Home.MiniGame.Scripts.UI
{
	// Token: 0x0200084F RID: 2127
	public class MiniGameViewModel
	{
		// Token: 0x17000CAC RID: 3244
		// (get) Token: 0x0600449D RID: 17565 RVA: 0x00016901 File Offset: 0x00014B01
		// (set) Token: 0x0600449E RID: 17566 RVA: 0x00016909 File Offset: 0x00014B09
		public int CurrentStage { get; set; }

		// Token: 0x17000CAD RID: 3245
		// (get) Token: 0x0600449F RID: 17567 RVA: 0x00016912 File Offset: 0x00014B12
		// (set) Token: 0x060044A0 RID: 17568 RVA: 0x0001691A File Offset: 0x00014B1A
		public int TotalStageCount { get; set; }

		// Token: 0x17000CAE RID: 3246
		// (get) Token: 0x060044A1 RID: 17569 RVA: 0x00016923 File Offset: 0x00014B23
		// (set) Token: 0x060044A2 RID: 17570 RVA: 0x0001692B File Offset: 0x00014B2B
		public bool AllStagesCompleted { get; set; }

		// Token: 0x17000CAF RID: 3247
		// (get) Token: 0x060044A3 RID: 17571 RVA: 0x00016934 File Offset: 0x00014B34
		// (set) Token: 0x060044A4 RID: 17572 RVA: 0x0001693C File Offset: 0x00014B3C
		public int NormalLevelTridentCount { get; set; }

		// Token: 0x17000CB0 RID: 3248
		// (get) Token: 0x060044A5 RID: 17573 RVA: 0x00016945 File Offset: 0x00014B45
		// (set) Token: 0x060044A6 RID: 17574 RVA: 0x0001694D File Offset: 0x00014B4D
		public int HardLevelTridentCount { get; set; }

		// Token: 0x17000CB1 RID: 3249
		// (get) Token: 0x060044A7 RID: 17575 RVA: 0x00016956 File Offset: 0x00014B56
		// (set) Token: 0x060044A8 RID: 17576 RVA: 0x0001695E File Offset: 0x00014B5E
		public int SuperHardLevelTridentCount { get; set; }

		// Token: 0x17000CB2 RID: 3250
		// (get) Token: 0x060044A9 RID: 17577 RVA: 0x00016967 File Offset: 0x00014B67
		// (set) Token: 0x060044AA RID: 17578 RVA: 0x0001696F File Offset: 0x00014B6F
		public int FirstTryMultiplier { get; set; }

		// Token: 0x17000CB3 RID: 3251
		// (get) Token: 0x060044AB RID: 17579 RVA: 0x00016978 File Offset: 0x00014B78
		// (set) Token: 0x060044AC RID: 17580 RVA: 0x00016980 File Offset: 0x00014B80
		public DateTime EndDate { get; set; }

		// Token: 0x17000CB4 RID: 3252
		// (get) Token: 0x060044AD RID: 17581 RVA: 0x00016989 File Offset: 0x00014B89
		// (set) Token: 0x060044AE RID: 17582 RVA: 0x00016991 File Offset: 0x00014B91
		public List<MiniGameStageViewModel> StageViews { get; set; }
	}
}
