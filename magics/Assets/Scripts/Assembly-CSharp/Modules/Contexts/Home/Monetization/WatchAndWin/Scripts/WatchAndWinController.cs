using System;
using Modules.Contexts.Home.Monetization.WatchAndWin.Scripts.UI;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.WatchAndWin.Scripts
{
	// Token: 0x02000774 RID: 1908
	public class WatchAndWinController : MonoBehaviour
	{
		// Token: 0x06003C1F RID: 15391 RVA: 0x00013C7F File Offset: 0x00011E7F
		private void Awake()
		{
		}

		// Token: 0x06003C20 RID: 15392 RVA: 0x00013C81 File Offset: 0x00011E81
		private void OnDestroy()
		{
		}

		// Token: 0x06003C21 RID: 15393 RVA: 0x00013C83 File Offset: 0x00011E83
		public void Show()
		{
		}

		// Token: 0x06003C22 RID: 15394 RVA: 0x00013C85 File Offset: 0x00011E85
		public void Hide()
		{
		}

		// Token: 0x06003C23 RID: 15395 RVA: 0x00013C87 File Offset: 0x00011E87
		public void OnWatchAdButtonClicked()
		{
		}

		// Token: 0x04002288 RID: 8840
		[SerializeField]
		private WatchAndWinView _watchAndWinView;

		// Token: 0x04002289 RID: 8841
		[SerializeField]
		private Button _watchAndViewAdButton1;

		// Token: 0x0400228A RID: 8842
		[SerializeField]
		private Button _watchAndViewAdButton2;
	}
}
