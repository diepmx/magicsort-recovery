using System;
using System.Collections.Generic;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.MagicStreakGAE.Scripts
{
	// Token: 0x020008D9 RID: 2265
	public class MagicStreakGaeRewardsViewAdapter : ScrollViewAdapter
	{
		// Token: 0x17000DC8 RID: 3528
		// (get) Token: 0x06004A6D RID: 19053 RVA: 0x00018664 File Offset: 0x00016864
		public override int Count
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x06004A6E RID: 19054 RVA: 0x00018667 File Offset: 0x00016867
		public override void Initialize()
		{
		}

		// Token: 0x06004A6F RID: 19055 RVA: 0x00029FF4 File Offset: 0x000281F4
		public override Vector3 GetElementSize()
		{
			return default(Vector3);
		}

		// Token: 0x06004A70 RID: 19056 RVA: 0x00018669 File Offset: 0x00016869
		public override BasicView GetView(int index = -1)
		{
			return null;
		}

		// Token: 0x06004A71 RID: 19057 RVA: 0x0001866C File Offset: 0x0001686C
		public override void UpdateView(BasicView view, int index)
		{
		}

		// Token: 0x06004A72 RID: 19058 RVA: 0x0001866E File Offset: 0x0001686E
		public override void UpdateView(BasicView basicView, object viewModel)
		{
		}

		// Token: 0x06004A73 RID: 19059 RVA: 0x0002A00C File Offset: 0x0002820C
		public MagicStreakGaeRewardElementViewModel GetViewModelAt(int index)
		{
			return default(MagicStreakGaeRewardElementViewModel);
		}

		// Token: 0x06004A74 RID: 19060 RVA: 0x00018670 File Offset: 0x00016870
		public override void Reverse()
		{
		}

		// Token: 0x04002AE1 RID: 10977
		[SerializeField]
		private MagicStreakGaeRewardsFactory _factory;

		// Token: 0x04002AE2 RID: 10978
		private List<MagicStreakGaeRewardElementViewModel> _viewModels;
	}
}
