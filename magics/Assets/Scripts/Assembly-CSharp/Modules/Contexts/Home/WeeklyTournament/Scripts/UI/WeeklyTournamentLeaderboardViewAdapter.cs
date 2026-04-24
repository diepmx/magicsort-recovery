using System;
using System.Collections.Generic;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.WeeklyTournament.Scripts.UI
{
	// Token: 0x020004E6 RID: 1254
	public class WeeklyTournamentLeaderboardViewAdapter : ScrollViewAdapter
	{
		// Token: 0x17000630 RID: 1584
		// (get) Token: 0x0600245E RID: 9310 RVA: 0x0000C410 File Offset: 0x0000A610
		public override int Count
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000631 RID: 1585
		// (get) Token: 0x0600245F RID: 9311 RVA: 0x0000C413 File Offset: 0x0000A613
		// (set) Token: 0x06002460 RID: 9312 RVA: 0x0000C41B File Offset: 0x0000A61B
		public bool IsInitialized { get; private set; }

		// Token: 0x06002461 RID: 9313 RVA: 0x0000C424 File Offset: 0x0000A624
		public override void Initialize()
		{
		}

		// Token: 0x06002462 RID: 9314 RVA: 0x0000C426 File Offset: 0x0000A626
		public void SetViewModels(List<WeeklyTournamentLeaderboardPlayerViewModel> viewModels)
		{
		}

		// Token: 0x06002463 RID: 9315 RVA: 0x0000C428 File Offset: 0x0000A628
		public override BasicView GetView(int index = -1)
		{
			return null;
		}

		// Token: 0x06002464 RID: 9316 RVA: 0x0000C42B File Offset: 0x0000A62B
		public override void UpdateView(BasicView basicView, int index)
		{
		}

		// Token: 0x06002465 RID: 9317 RVA: 0x0000C42D File Offset: 0x0000A62D
		public override void UpdateView(BasicView basicView, object viewModel)
		{
		}

		// Token: 0x06002466 RID: 9318 RVA: 0x0000C42F File Offset: 0x0000A62F
		public override void Reverse()
		{
		}

		// Token: 0x06002467 RID: 9319 RVA: 0x0002916C File Offset: 0x0002736C
		public override Vector3 GetElementSize()
		{
			return default(Vector3);
		}

		// Token: 0x06002468 RID: 9320 RVA: 0x0000C431 File Offset: 0x0000A631
		private void Awake()
		{
		}

		// Token: 0x06002469 RID: 9321 RVA: 0x0000C433 File Offset: 0x0000A633
		private void OnDestroy()
		{
		}

		// Token: 0x04001380 RID: 4992
		[SerializeField]
		private WeeklyTournamentLeaderboardViewFactory _factory;

		// Token: 0x04001381 RID: 4993
		private List<WeeklyTournamentLeaderboardPlayerViewModel> _viewModels;
	}
}
