using System;
using System.Collections.Generic;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.MiniGame.Scripts.UI.Tooltip
{
	// Token: 0x02000857 RID: 2135
	public class MiniGameTooltipViewAdapter : ScrollViewAdapter
	{
		// Token: 0x17000CBE RID: 3262
		// (get) Token: 0x060044E6 RID: 17638 RVA: 0x00016A99 File Offset: 0x00014C99
		public override int Count
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x060044E7 RID: 17639 RVA: 0x00016A9C File Offset: 0x00014C9C
		public override void Initialize()
		{
		}

		// Token: 0x060044E8 RID: 17640 RVA: 0x00029E44 File Offset: 0x00028044
		public override Vector3 GetElementSize()
		{
			return default(Vector3);
		}

		// Token: 0x060044E9 RID: 17641 RVA: 0x00016A9E File Offset: 0x00014C9E
		public override BasicView GetView(int index = -1)
		{
			return null;
		}

		// Token: 0x060044EA RID: 17642 RVA: 0x00016AA1 File Offset: 0x00014CA1
		public override void UpdateView(BasicView view, int index)
		{
		}

		// Token: 0x060044EB RID: 17643 RVA: 0x00016AA3 File Offset: 0x00014CA3
		public override void UpdateView(BasicView basicView, object viewModel)
		{
		}

		// Token: 0x060044EC RID: 17644 RVA: 0x00016AA5 File Offset: 0x00014CA5
		public MiniGameStageViewModel GetViewModelAt(int index)
		{
			return null;
		}

		// Token: 0x060044ED RID: 17645 RVA: 0x00016AA8 File Offset: 0x00014CA8
		public override void Reverse()
		{
		}

		// Token: 0x0400276C RID: 10092
		[SerializeField]
		private MiniGameTooltipRewardsFactory _factory;

		// Token: 0x0400276D RID: 10093
		private List<MiniGameStageViewModel> _viewModels;
	}
}
