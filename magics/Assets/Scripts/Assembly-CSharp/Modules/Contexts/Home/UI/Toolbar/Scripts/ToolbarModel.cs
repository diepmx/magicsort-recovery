using System;
using Modules.Contexts.Application.Reward.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Toolbar.Scripts
{
	// Token: 0x020006E8 RID: 1768
	[Serializable]
	public class ToolbarModel
	{
		// Token: 0x17000A1F RID: 2591
		// (get) Token: 0x0600376A RID: 14186 RVA: 0x000126A2 File Offset: 0x000108A2
		// (set) Token: 0x0600376B RID: 14187 RVA: 0x000126AA File Offset: 0x000108AA
		public object Requester { get; set; }

		// Token: 0x17000A20 RID: 2592
		// (get) Token: 0x0600376C RID: 14188 RVA: 0x000126B3 File Offset: 0x000108B3
		// (set) Token: 0x0600376D RID: 14189 RVA: 0x000126BB File Offset: 0x000108BB
		public Transform SpawnPositionTransform { get; set; }

		// Token: 0x17000A21 RID: 2593
		// (get) Token: 0x0600376E RID: 14190 RVA: 0x000126C4 File Offset: 0x000108C4
		// (set) Token: 0x0600376F RID: 14191 RVA: 0x000126CC File Offset: 0x000108CC
		public string Text { get; set; }

		// Token: 0x17000A22 RID: 2594
		// (get) Token: 0x06003770 RID: 14192 RVA: 0x000126D5 File Offset: 0x000108D5
		// (set) Token: 0x06003771 RID: 14193 RVA: 0x000126DD File Offset: 0x000108DD
		public RewardModel RewardModel { get; set; }

		// Token: 0x17000A23 RID: 2595
		// (get) Token: 0x06003772 RID: 14194 RVA: 0x000126E6 File Offset: 0x000108E6
		// (set) Token: 0x06003773 RID: 14195 RVA: 0x000126EE File Offset: 0x000108EE
		public Transform Parent { get; set; }

		// Token: 0x17000A24 RID: 2596
		// (get) Token: 0x06003774 RID: 14196 RVA: 0x000126F7 File Offset: 0x000108F7
		// (set) Token: 0x06003775 RID: 14197 RVA: 0x000126FF File Offset: 0x000108FF
		public bool DownwardsToolbar { get; set; }

		// Token: 0x17000A25 RID: 2597
		// (get) Token: 0x06003776 RID: 14198 RVA: 0x00012708 File Offset: 0x00010908
		// (set) Token: 0x06003777 RID: 14199 RVA: 0x00012710 File Offset: 0x00010910
		public ToolbarContext ToolbarContext { get; set; }

		// Token: 0x17000A26 RID: 2598
		// (get) Token: 0x06003778 RID: 14200 RVA: 0x00012719 File Offset: 0x00010919
		// (set) Token: 0x06003779 RID: 14201 RVA: 0x00012721 File Offset: 0x00010921
		public ToolbarAssetColor ToolbarAssetColor { get; set; }
	}
}
