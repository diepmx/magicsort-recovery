using System;
using System.Collections.Generic;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.MagicPass.Scripts.UI
{
	// Token: 0x02000907 RID: 2311
	public class MagicPassRewardsViewAdapter : ScrollViewAdapter
	{
		// Token: 0x17000E19 RID: 3609
		// (get) Token: 0x06004CB8 RID: 19640 RVA: 0x00019056 File Offset: 0x00017256
		public override int Count
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x06004CB9 RID: 19641 RVA: 0x00019059 File Offset: 0x00017259
		public override void Initialize()
		{
		}

		// Token: 0x06004CBA RID: 19642 RVA: 0x0001905B File Offset: 0x0001725B
		public void Initialize(MagicPassViewModel viewModel)
		{
		}

		// Token: 0x06004CBB RID: 19643 RVA: 0x0002A114 File Offset: 0x00028314
		public override Vector3 GetElementSize()
		{
			return default(Vector3);
		}

		// Token: 0x06004CBC RID: 19644 RVA: 0x0002A12C File Offset: 0x0002832C
		public override Vector3 GetElementSizeByIndex(int index)
		{
			return default(Vector3);
		}

		// Token: 0x06004CBD RID: 19645 RVA: 0x0001905D File Offset: 0x0001725D
		public override BasicView GetView(int index = -1)
		{
			return null;
		}

		// Token: 0x06004CBE RID: 19646 RVA: 0x00019060 File Offset: 0x00017260
		public override void UpdateView(BasicView view, int index)
		{
		}

		// Token: 0x06004CBF RID: 19647 RVA: 0x00019062 File Offset: 0x00017262
		public override void UpdateView(BasicView view, object viewModel)
		{
		}

		// Token: 0x06004CC0 RID: 19648 RVA: 0x00019064 File Offset: 0x00017264
		public override void Reverse()
		{
		}

		// Token: 0x04002C2F RID: 11311
		[SerializeField]
		private MagicPassElementFactory _factory;

		// Token: 0x04002C30 RID: 11312
		[SerializeField]
		private Vector3 _headerElementSize;

		// Token: 0x04002C31 RID: 11313
		[SerializeField]
		private Vector3 _rewardElementSize;

		// Token: 0x04002C32 RID: 11314
		[SerializeField]
		private Vector3 _vaultElementSize;

		// Token: 0x04002C33 RID: 11315
		private MagicPassViewModel _viewModel;

		// Token: 0x04002C34 RID: 11316
		private List<MagicPassRewardElementViewModel> _rewardViewModels;

		// Token: 0x04002C35 RID: 11317
		private const int header_view_id = 0;

		// Token: 0x04002C36 RID: 11318
		private const int reward_view_id = 1;

		// Token: 0x04002C37 RID: 11319
		private const int vault_view_id = 2;
	}
}
