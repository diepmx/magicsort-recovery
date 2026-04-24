using System;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.MagicBottle.Scripts.UI
{
	// Token: 0x0200094D RID: 2381
	public class MagicBottlePopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x06004F8E RID: 20366 RVA: 0x00019F6C File Offset: 0x0001816C
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06004F8F RID: 20367 RVA: 0x00019F6F File Offset: 0x0001816F
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06004F90 RID: 20368 RVA: 0x00019F71 File Offset: 0x00018171
		private void MarkEventIntroduced()
		{
		}

		// Token: 0x06004F91 RID: 20369 RVA: 0x00019F73 File Offset: 0x00018173
		private void PlayFirstShowEverAnimations()
		{
		}

		// Token: 0x06004F92 RID: 20370 RVA: 0x00019F75 File Offset: 0x00018175
		private Task OpenAutomaticallyInfoPopUp()
		{
			return null;
		}

		// Token: 0x06004F93 RID: 20371 RVA: 0x00019F78 File Offset: 0x00018178
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06004F94 RID: 20372 RVA: 0x00019F7B File Offset: 0x0001817B
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x04002DBD RID: 11709
		private MagicBottleService _magicBottleService;

		// Token: 0x04002DBE RID: 11710
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x04002DBF RID: 11711
		[SerializeField]
		private MagicBottleProgressView _progressView;
	}
}
