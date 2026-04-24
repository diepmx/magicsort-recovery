using System;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Contexts.Home.UI.Common.Scripts.LobbyEventController;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.MagicBottle.Scripts
{
	// Token: 0x02000941 RID: 2369
	public class MagicBottleService : IService, IInitializable, IDisposable, IDataInitializable, ILobbyShownService
	{
		// Token: 0x17000EA1 RID: 3745
		// (get) Token: 0x06004F06 RID: 20230 RVA: 0x00019C70 File Offset: 0x00017E70
		private MagicBottleConfigModel ConfigModel
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06004F07 RID: 20231 RVA: 0x00019C73 File Offset: 0x00017E73
		public MagicBottleService(RemoteConfigs remoteConfigs, MagicBottleDataService dataService, IPlayerService playerService)
		{
		}

		// Token: 0x06004F08 RID: 20232 RVA: 0x00019C7B File Offset: 0x00017E7B
		public void Initialize()
		{
		}

		// Token: 0x06004F09 RID: 20233 RVA: 0x00019C7D File Offset: 0x00017E7D
		public void InitializeData()
		{
		}

		// Token: 0x06004F0A RID: 20234 RVA: 0x00019C7F File Offset: 0x00017E7F
		public void Dispose()
		{
		}

		// Token: 0x06004F0B RID: 20235 RVA: 0x00019C81 File Offset: 0x00017E81
		public bool IsEligible()
		{
			return false;
		}

		// Token: 0x06004F0C RID: 20236 RVA: 0x00019C84 File Offset: 0x00017E84
		private int GetFirstLevelToShow()
		{
			return 0;
		}

		// Token: 0x06004F0D RID: 20237 RVA: 0x00019C87 File Offset: 0x00017E87
		public bool TryResetProgress()
		{
			return false;
		}

		// Token: 0x06004F0E RID: 20238 RVA: 0x00019C8A File Offset: 0x00017E8A
		private bool IsActive()
		{
			return false;
		}

		// Token: 0x06004F0F RID: 20239 RVA: 0x00019C8D File Offset: 0x00017E8D
		public bool TryIncreaseProgress()
		{
			return false;
		}

		// Token: 0x06004F10 RID: 20240 RVA: 0x00019C90 File Offset: 0x00017E90
		public void TestMethodGainMagicBottle()
		{
		}

		// Token: 0x06004F11 RID: 20241 RVA: 0x00019C92 File Offset: 0x00017E92
		public bool HasMagicBottle()
		{
			return false;
		}

		// Token: 0x06004F12 RID: 20242 RVA: 0x00019C95 File Offset: 0x00017E95
		public bool HasGainedMagicBottle()
		{
			return false;
		}

		// Token: 0x06004F13 RID: 20243 RVA: 0x00019C98 File Offset: 0x00017E98
		private bool IsLobbyButtonProgressIncreased()
		{
			return false;
		}

		// Token: 0x06004F14 RID: 20244 RVA: 0x00019C9B File Offset: 0x00017E9B
		public int GetProgress()
		{
			return 0;
		}

		// Token: 0x06004F15 RID: 20245 RVA: 0x00019C9E File Offset: 0x00017E9E
		public void TrySetLastSeenLobbyButtonProgress()
		{
		}

		// Token: 0x06004F16 RID: 20246 RVA: 0x00019CA0 File Offset: 0x00017EA0
		public int GetLastSeenLobbyButtonProgress()
		{
			return 0;
		}

		// Token: 0x06004F17 RID: 20247 RVA: 0x00019CA3 File Offset: 0x00017EA3
		public int GetNeededProgress()
		{
			return 0;
		}

		// Token: 0x06004F18 RID: 20248 RVA: 0x00019CA6 File Offset: 0x00017EA6
		public void MarkInfoPopUpIntroduced()
		{
		}

		// Token: 0x06004F19 RID: 20249 RVA: 0x00019CA8 File Offset: 0x00017EA8
		public bool IsInfoPopUpIntroduced()
		{
			return false;
		}

		// Token: 0x06004F1A RID: 20250 RVA: 0x00019CAB File Offset: 0x00017EAB
		public bool ShouldShowAreYouSure()
		{
			return false;
		}

		// Token: 0x06004F1B RID: 20251 RVA: 0x00019CAE File Offset: 0x00017EAE
		public bool ShouldShowCollectibleEarnAnimationOnLobbyReturn()
		{
			return false;
		}

		// Token: 0x06004F1C RID: 20252 RVA: 0x00019CB1 File Offset: 0x00017EB1
		public bool ShouldAutoOpenPopUp()
		{
			return false;
		}

		// Token: 0x06004F1D RID: 20253 RVA: 0x00019CB4 File Offset: 0x00017EB4
		public void MarkEventShownInLifeTime()
		{
		}

		// Token: 0x06004F1E RID: 20254 RVA: 0x00019CB6 File Offset: 0x00017EB6
		public bool IsLobbyShown()
		{
			return false;
		}

		// Token: 0x06004F1F RID: 20255 RVA: 0x00019CB9 File Offset: 0x00017EB9
		public bool IsLobbyGoingToBeShown()
		{
			return false;
		}

		// Token: 0x04002D78 RID: 11640
		private RemoteConfigs _remoteConfigs;

		// Token: 0x04002D79 RID: 11641
		private MagicBottleDataService _dataService;

		// Token: 0x04002D7A RID: 11642
		private IPlayerService _playerService;
	}
}
