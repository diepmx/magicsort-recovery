using System;
using System.Collections.Generic;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.PermanentLeaderboard.Scripts.UI.World
{
	// Token: 0x02000765 RID: 1893
	public class WorldLeaderboardViewAdapter : ScrollViewAdapter
	{
		// Token: 0x17000AD1 RID: 2769
		// (get) Token: 0x06003BAA RID: 15274 RVA: 0x00013A71 File Offset: 0x00011C71
		public override int Count
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000AD2 RID: 2770
		// (get) Token: 0x06003BAB RID: 15275 RVA: 0x00013A74 File Offset: 0x00011C74
		// (set) Token: 0x06003BAC RID: 15276 RVA: 0x00013A7C File Offset: 0x00011C7C
		public bool IsInitialized { get; private set; }

		// Token: 0x06003BAD RID: 15277 RVA: 0x00013A85 File Offset: 0x00011C85
		public override void Initialize()
		{
		}

		// Token: 0x06003BAE RID: 15278 RVA: 0x00013A87 File Offset: 0x00011C87
		public void SetViewModels(List<PermanentLeaderboardPlayerViewModel> viewModels)
		{
		}

		// Token: 0x06003BAF RID: 15279 RVA: 0x00013A89 File Offset: 0x00011C89
		public override BasicView GetView(int index = -1)
		{
			return null;
		}

		// Token: 0x06003BB0 RID: 15280 RVA: 0x00013A8C File Offset: 0x00011C8C
		public override void UpdateView(BasicView basicView, int index)
		{
		}

		// Token: 0x06003BB1 RID: 15281 RVA: 0x00013A8E File Offset: 0x00011C8E
		public override void UpdateView(BasicView basicView, object viewModel)
		{
		}

		// Token: 0x06003BB2 RID: 15282 RVA: 0x00013A90 File Offset: 0x00011C90
		public override void Reverse()
		{
		}

		// Token: 0x06003BB3 RID: 15283 RVA: 0x00029B74 File Offset: 0x00027D74
		public override Vector3 GetElementSize()
		{
			return default(Vector3);
		}

		// Token: 0x06003BB4 RID: 15284 RVA: 0x00013A92 File Offset: 0x00011C92
		private void Awake()
		{
		}

		// Token: 0x06003BB5 RID: 15285 RVA: 0x00013A94 File Offset: 0x00011C94
		private void OnDestroy()
		{
		}

		// Token: 0x04002250 RID: 8784
		[SerializeField]
		private PermanentLeaderboardViewFactory _factory;

		// Token: 0x04002251 RID: 8785
		private List<PermanentLeaderboardPlayerViewModel> _viewModels;
	}
}
