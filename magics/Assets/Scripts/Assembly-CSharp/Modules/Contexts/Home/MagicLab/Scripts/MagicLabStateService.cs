using System;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.MagicLab.Scripts
{
	// Token: 0x02000927 RID: 2343
	public class MagicLabStateService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x06004E21 RID: 20001 RVA: 0x00019870 File Offset: 0x00017A70
		public MagicLabStateService(IPlayerService playerService, RemoteConfigs remoteConfigs, MagicLabDataService magicLabDataService, MagicLabService magicLabService)
		{
		}

		// Token: 0x06004E22 RID: 20002 RVA: 0x00019878 File Offset: 0x00017A78
		public void Initialize()
		{
		}

		// Token: 0x06004E23 RID: 20003 RVA: 0x0001987A File Offset: 0x00017A7A
		public void Dispose()
		{
		}

		// Token: 0x06004E24 RID: 20004 RVA: 0x0001987C File Offset: 0x00017A7C
		private MagicLabConfigModel GetConfig()
		{
			return null;
		}

		// Token: 0x06004E25 RID: 20005 RVA: 0x0002A18C File Offset: 0x0002838C
		public MagicLabStateType GetEventState()
		{
			return MagicLabStateType.NoCachedEvent;
		}

		// Token: 0x06004E26 RID: 20006 RVA: 0x0001987F File Offset: 0x00017A7F
		public bool ShouldFetchCurrentEvent()
		{
			return false;
		}

		// Token: 0x06004E27 RID: 20007 RVA: 0x00019882 File Offset: 0x00017A82
		public bool ShouldStartNewEvent()
		{
			return false;
		}

		// Token: 0x06004E28 RID: 20008 RVA: 0x00019885 File Offset: 0x00017A85
		public bool IsLobbyIconVisible()
		{
			return false;
		}

		// Token: 0x06004E29 RID: 20009 RVA: 0x00019888 File Offset: 0x00017A88
		public bool ShouldOpenAutomaticallyOnLobbyReturn()
		{
			return false;
		}

		// Token: 0x06004E2A RID: 20010 RVA: 0x0001988B File Offset: 0x00017A8B
		public bool IsPopUpResultState()
		{
			return false;
		}

		// Token: 0x06004E2B RID: 20011 RVA: 0x0002A1A4 File Offset: 0x000283A4
		public MagicLabPopUpState GetPopUpState()
		{
			return MagicLabPopUpState.FirstShowEver;
		}

		// Token: 0x06004E2C RID: 20012 RVA: 0x0001988E File Offset: 0x00017A8E
		public bool IsNotIntroduced()
		{
			return false;
		}

		// Token: 0x06004E2D RID: 20013 RVA: 0x00019891 File Offset: 0x00017A91
		public bool IsEventNotIntroducedInLifeTime()
		{
			return false;
		}

		// Token: 0x06004E2E RID: 20014 RVA: 0x00019894 File Offset: 0x00017A94
		public bool CanIncreaseTaskProgress()
		{
			return false;
		}

		// Token: 0x06004E2F RID: 20015 RVA: 0x00019897 File Offset: 0x00017A97
		public bool ShouldShowAlertView()
		{
			return false;
		}

		// Token: 0x06004E30 RID: 20016 RVA: 0x0001989A File Offset: 0x00017A9A
		public bool IsTimeUp()
		{
			return false;
		}

		// Token: 0x04002CEF RID: 11503
		private MagicLabStateType _lastState;

		// Token: 0x04002CF0 RID: 11504
		private IPlayerService _playerService;

		// Token: 0x04002CF1 RID: 11505
		private RemoteConfigs _remoteConfigs;

		// Token: 0x04002CF2 RID: 11506
		private MagicLabDataService _magicLabDataService;

		// Token: 0x04002CF3 RID: 11507
		private MagicLabService _magicLabService;
	}
}
