using System;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.MagicStreakGAE.Scripts
{
	// Token: 0x020008DD RID: 2269
	public class MagicStreakGaeStateService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x06004ABA RID: 19130 RVA: 0x0001876C File Offset: 0x0001696C
		public MagicStreakGaeStateService(IPlayerService playerService, RemoteConfigs remoteConfigs, MagicStreakGaeDataService dataService, MagicStreakGaeService MagicStreakGaeService)
		{
		}

		// Token: 0x06004ABB RID: 19131 RVA: 0x00018774 File Offset: 0x00016974
		public void Initialize()
		{
		}

		// Token: 0x06004ABC RID: 19132 RVA: 0x00018776 File Offset: 0x00016976
		public void Dispose()
		{
		}

		// Token: 0x06004ABD RID: 19133 RVA: 0x00018778 File Offset: 0x00016978
		private MagicStreakGaeConfigModel GetConfig()
		{
			return null;
		}

		// Token: 0x06004ABE RID: 19134 RVA: 0x0002A09C File Offset: 0x0002829C
		private MagicStreakGaeStateType GetState()
		{
			return MagicStreakGaeStateType.Disable;
		}

		// Token: 0x06004ABF RID: 19135 RVA: 0x0001877B File Offset: 0x0001697B
		public bool ShouldSendRequest()
		{
			return false;
		}

		// Token: 0x06004AC0 RID: 19136 RVA: 0x0001877E File Offset: 0x0001697E
		public bool ShouldShowMagicStreakGaeProgressBar()
		{
			return false;
		}

		// Token: 0x06004AC1 RID: 19137 RVA: 0x00018781 File Offset: 0x00016981
		public bool CanGetScoreForMagicLab()
		{
			return false;
		}

		// Token: 0x06004AC2 RID: 19138 RVA: 0x00018784 File Offset: 0x00016984
		public bool ShouldIncreaseScore()
		{
			return false;
		}

		// Token: 0x06004AC3 RID: 19139 RVA: 0x00018787 File Offset: 0x00016987
		public bool ShouldShowAreYouSure()
		{
			return false;
		}

		// Token: 0x06004AC4 RID: 19140 RVA: 0x0001878A File Offset: 0x0001698A
		public bool IsEventNotIntroducedInLifeTime()
		{
			return false;
		}

		// Token: 0x06004AC5 RID: 19141 RVA: 0x0001878D File Offset: 0x0001698D
		public bool IsNotIntroduced()
		{
			return false;
		}

		// Token: 0x06004AC6 RID: 19142 RVA: 0x00018790 File Offset: 0x00016990
		public bool ShouldShowBanner()
		{
			return false;
		}

		// Token: 0x06004AC7 RID: 19143 RVA: 0x00018793 File Offset: 0x00016993
		public bool CanIncreasePlayOnCount()
		{
			return false;
		}

		// Token: 0x04002B00 RID: 11008
		private IPlayerService _playerService;

		// Token: 0x04002B01 RID: 11009
		private RemoteConfigs _remoteConfigs;

		// Token: 0x04002B02 RID: 11010
		private MagicStreakGaeDataService _dataService;

		// Token: 0x04002B03 RID: 11011
		private MagicStreakGaeService _magicStreakGaeService;
	}
}
