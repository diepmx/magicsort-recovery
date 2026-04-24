using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Reward.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.WheelOfFortune.Scripts.UI
{
	// Token: 0x020004C2 RID: 1218
	public class WheelOfFortuneStageViewModel
	{
		// Token: 0x170005F6 RID: 1526
		// (get) Token: 0x060022FA RID: 8954 RVA: 0x0000BD8D File Offset: 0x00009F8D
		// (set) Token: 0x060022FB RID: 8955 RVA: 0x0000BD95 File Offset: 0x00009F95
		public int StageIndex { get; set; }

		// Token: 0x170005F7 RID: 1527
		// (get) Token: 0x060022FC RID: 8956 RVA: 0x0000BD9E File Offset: 0x00009F9E
		// (set) Token: 0x060022FD RID: 8957 RVA: 0x0000BDA6 File Offset: 0x00009FA6
		public int SpinResultIndex { get; set; }

		// Token: 0x170005F8 RID: 1528
		// (get) Token: 0x060022FE RID: 8958 RVA: 0x0000BDAF File Offset: 0x00009FAF
		// (set) Token: 0x060022FF RID: 8959 RVA: 0x0000BDB7 File Offset: 0x00009FB7
		public WheelOfFortuneSpinStrategy SpinStrategy { get; set; }

		// Token: 0x170005F9 RID: 1529
		// (get) Token: 0x06002300 RID: 8960 RVA: 0x0000BDC0 File Offset: 0x00009FC0
		// (set) Token: 0x06002301 RID: 8961 RVA: 0x0000BDC8 File Offset: 0x00009FC8
		public bool IsLocked { get; set; }

		// Token: 0x170005FA RID: 1530
		// (get) Token: 0x06002302 RID: 8962 RVA: 0x0000BDD1 File Offset: 0x00009FD1
		// (set) Token: 0x06002303 RID: 8963 RVA: 0x0000BDD9 File Offset: 0x00009FD9
		public bool IsClaimable { get; set; }

		// Token: 0x170005FB RID: 1531
		// (get) Token: 0x06002304 RID: 8964 RVA: 0x0000BDE2 File Offset: 0x00009FE2
		// (set) Token: 0x06002305 RID: 8965 RVA: 0x0000BDEA File Offset: 0x00009FEA
		public bool IsClaimableSeen { get; set; }

		// Token: 0x170005FC RID: 1532
		// (get) Token: 0x06002306 RID: 8966 RVA: 0x0000BDF3 File Offset: 0x00009FF3
		// (set) Token: 0x06002307 RID: 8967 RVA: 0x0000BDFB File Offset: 0x00009FFB
		public bool IsClaimed { get; set; }

		// Token: 0x170005FD RID: 1533
		// (get) Token: 0x06002308 RID: 8968 RVA: 0x0000BE04 File Offset: 0x0000A004
		// (set) Token: 0x06002309 RID: 8969 RVA: 0x0000BE0C File Offset: 0x0000A00C
		public bool IsLastStage { get; set; }

		// Token: 0x170005FE RID: 1534
		// (get) Token: 0x0600230A RID: 8970 RVA: 0x0000BE15 File Offset: 0x0000A015
		// (set) Token: 0x0600230B RID: 8971 RVA: 0x0000BE1D File Offset: 0x0000A01D
		public List<RewardModel> StageRewardModels { get; set; }

		// Token: 0x170005FF RID: 1535
		// (get) Token: 0x0600230C RID: 8972 RVA: 0x0000BE26 File Offset: 0x0000A026
		// (set) Token: 0x0600230D RID: 8973 RVA: 0x0000BE2E File Offset: 0x0000A02E
		public Sprite StageBackground { get; set; }

		// Token: 0x0600230E RID: 8974 RVA: 0x0000BE37 File Offset: 0x0000A037
		public WheelOfFortuneStageViewModel(int stageIndex, int spinResultIndex, WheelOfFortuneSpinStrategy spinStrategy, bool isLocked, bool isClaimable, bool isClaimed, bool isLastStage, List<RewardModel> rewardModels, bool isClaimableSeen, Sprite stageBackground)
		{
		}
	}
}
