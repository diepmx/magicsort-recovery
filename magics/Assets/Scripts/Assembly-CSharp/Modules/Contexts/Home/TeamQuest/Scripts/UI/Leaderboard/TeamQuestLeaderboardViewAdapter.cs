using System;
using System.Collections.Generic;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.TeamQuest.Scripts.UI.Leaderboard
{
	// Token: 0x020005D2 RID: 1490
	public class TeamQuestLeaderboardViewAdapter : ScrollViewAdapter
	{
		// Token: 0x170007DF RID: 2015
		// (get) Token: 0x06002D09 RID: 11529 RVA: 0x0000EF83 File Offset: 0x0000D183
		public override int Count
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x06002D0A RID: 11530 RVA: 0x0000EF86 File Offset: 0x0000D186
		public override void Initialize()
		{
		}

		// Token: 0x06002D0B RID: 11531 RVA: 0x0002958C File Offset: 0x0002778C
		public override Vector3 GetElementSize()
		{
			return default(Vector3);
		}

		// Token: 0x06002D0C RID: 11532 RVA: 0x000295A4 File Offset: 0x000277A4
		public override Vector3 GetElementSizeByIndex(int index)
		{
			return default(Vector3);
		}

		// Token: 0x06002D0D RID: 11533 RVA: 0x0000EF88 File Offset: 0x0000D188
		public override BasicView GetView(int index = -1)
		{
			return null;
		}

		// Token: 0x06002D0E RID: 11534 RVA: 0x0000EF8B File Offset: 0x0000D18B
		public override void UpdateView(BasicView view, int index)
		{
		}

		// Token: 0x06002D0F RID: 11535 RVA: 0x0000EF8D File Offset: 0x0000D18D
		public override void UpdateView(BasicView basicView, object viewModel)
		{
		}

		// Token: 0x06002D10 RID: 11536 RVA: 0x0000EF8F File Offset: 0x0000D18F
		public override void Reverse()
		{
		}

		// Token: 0x04001904 RID: 6404
		[SerializeField]
		private TeamQuestLeaderboardFactory _viewFactory;

		// Token: 0x04001905 RID: 6405
		[SerializeField]
		private Vector3 _elementSize;

		// Token: 0x04001906 RID: 6406
		private TeamQuestLeaderboardViewModel _viewModels;

		// Token: 0x04001907 RID: 6407
		private readonly Dictionary<Type, Vector3> _elementSizeByType;
	}
}
