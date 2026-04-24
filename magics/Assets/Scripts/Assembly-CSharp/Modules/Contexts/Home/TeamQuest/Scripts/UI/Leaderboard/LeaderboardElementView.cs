using System;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.TeamQuest.Scripts.UI.Leaderboard
{
	// Token: 0x020005C9 RID: 1481
	public abstract class LeaderboardElementView : BasicView
	{
		// Token: 0x170007D1 RID: 2001
		// (get) Token: 0x06002CD8 RID: 11480 RVA: 0x0000EE4C File Offset: 0x0000D04C
		// (set) Token: 0x06002CD9 RID: 11481 RVA: 0x0000EE54 File Offset: 0x0000D054
		public override int Id { get; set; }

		// Token: 0x170007D2 RID: 2002
		// (get) Token: 0x06002CDA RID: 11482 RVA: 0x00029574 File Offset: 0x00027774
		public Vector3 Size
		{
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x06002CDB RID: 11483
		public abstract void SetModel(ITeamQuestLeaderboardItemViewModel teamQuestLeaderboardItemViewModel);

		// Token: 0x06002CDC RID: 11484 RVA: 0x0000EE5D File Offset: 0x0000D05D
		public override void Recycle()
		{
		}

		// Token: 0x040018E9 RID: 6377
		[SerializeField]
		protected UIElement _uiElement;
	}
}
