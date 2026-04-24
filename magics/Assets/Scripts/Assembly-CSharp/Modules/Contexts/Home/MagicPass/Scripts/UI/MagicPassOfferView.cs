using System;
using Modules.Contexts.Application.IAP.Scripts;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.Home.MagicPass.Scripts.UI
{
	// Token: 0x02000902 RID: 2306
	public class MagicPassOfferView : MonoBehaviour
	{
		// Token: 0x06004C69 RID: 19561 RVA: 0x00018F8F File Offset: 0x0001718F
		private void OnEnable()
		{
		}

		// Token: 0x06004C6A RID: 19562 RVA: 0x00018F91 File Offset: 0x00017191
		private void Awake()
		{
		}

		// Token: 0x06004C6B RID: 19563 RVA: 0x00018F93 File Offset: 0x00017193
		private void OnDestroy()
		{
		}

		// Token: 0x06004C6C RID: 19564 RVA: 0x00018F95 File Offset: 0x00017195
		private void OnActivationButtonClicked()
		{
		}

		// Token: 0x06004C6D RID: 19565 RVA: 0x00018F97 File Offset: 0x00017197
		private void UpdateIAPPriceView()
		{
		}

		// Token: 0x04002BE5 RID: 11237
		[SerializeField]
		private Button _activateButton;

		// Token: 0x04002BE6 RID: 11238
		[SerializeField]
		private ProfileImageView _profileImageView;

		// Token: 0x04002BE7 RID: 11239
		[SerializeField]
		private MagicPassActivationSource _impressionSource;

		// Token: 0x04002BE8 RID: 11240
		[SerializeField]
		private IAPPriceView _iapPriceView;
	}
}
