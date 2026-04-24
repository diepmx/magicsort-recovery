using System;
using System.Threading.Tasks;
using Google.Play.Review;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Contexts.Application.ServerCommunication.Scripts;

namespace Modules.Contexts.Home.RateUs.Scripts
{
	// Token: 0x020006E0 RID: 1760
	public class RateUsService : IDeletable
	{
		// Token: 0x06003725 RID: 14117 RVA: 0x000124C0 File Offset: 0x000106C0
		public RateUsService(RemoteConfigs remoteConfigs, IPlayerService playerService)
		{
		}

		// Token: 0x06003726 RID: 14118 RVA: 0x000124C8 File Offset: 0x000106C8
		public Task<bool> TryShowRateUsPopup()
		{
			return null;
		}

		// Token: 0x06003727 RID: 14119 RVA: 0x000124CB File Offset: 0x000106CB
		public bool ShouldShow()
		{
			return false;
		}

		// Token: 0x06003728 RID: 14120 RVA: 0x000124CE File Offset: 0x000106CE
		private void MockPass()
		{
		}

		// Token: 0x06003729 RID: 14121 RVA: 0x000124D0 File Offset: 0x000106D0
		private static int HasPlayerShownRateUs()
		{
			return 0;
		}

		// Token: 0x0600372A RID: 14122 RVA: 0x000124D3 File Offset: 0x000106D3
		private void SetRateUsShown()
		{
		}

		// Token: 0x0600372B RID: 14123 RVA: 0x000124D5 File Offset: 0x000106D5
		public void DeleteData()
		{
		}

		// Token: 0x04001F03 RID: 7939
		private RemoteConfigs _remoteConfigs;

		// Token: 0x04001F04 RID: 7940
		private IPlayerService _playerService;

		// Token: 0x04001F05 RID: 7941
		private TaskCompletionSource<bool> _taskCompletionSource;

		// Token: 0x04001F06 RID: 7942
		private const string firstShowKey = "FirstShowRateUsPopup";

		// Token: 0x04001F07 RID: 7943
		private const int playerShownRateUsPopup = 1;

		// Token: 0x04001F08 RID: 7944
		private const int playerNotShownRateUsPopup = 0;

		// Token: 0x04001F09 RID: 7945
		private bool _isRateUsPopupFailedToOpen;

		// Token: 0x04001F0A RID: 7946
		private ReviewManager _reviewManager;
	}
}
