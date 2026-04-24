using System;
using JetBrains.Annotations;
using Modules.Contexts.Application.Notification.Scripts;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Infrastructure.Common.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.Daily.Scripts
{
	// Token: 0x02000B22 RID: 2850
	public class DailyService : IRestartableService, IService, IInitializable, IDisposable, IDataInitializable
	{
		// Token: 0x1700129D RID: 4765
		// (get) Token: 0x06006237 RID: 25143 RVA: 0x000200BA File Offset: 0x0001E2BA
		private int MaxProgress
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x06006238 RID: 25144 RVA: 0x000200BD File Offset: 0x0001E2BD
		public DailyService(DailyDataService dailyDataService, CustomUpdater customUpdater, IPlayerService playerService, RemoteConfigs remoteConfigs, NotificationService notificationService)
		{
		}

		// Token: 0x06006239 RID: 25145 RVA: 0x000200C5 File Offset: 0x0001E2C5
		public void Initialize()
		{
		}

		// Token: 0x0600623A RID: 25146 RVA: 0x000200C7 File Offset: 0x0001E2C7
		public void InitializeData()
		{
		}

		// Token: 0x0600623B RID: 25147 RVA: 0x000200C9 File Offset: 0x0001E2C9
		public void Dispose()
		{
		}

		// Token: 0x0600623C RID: 25148 RVA: 0x000200CB File Offset: 0x0001E2CB
		public bool IsEligibleForDaily()
		{
			return false;
		}

		// Token: 0x0600623D RID: 25149 RVA: 0x000200CE File Offset: 0x0001E2CE
		public int GetFirstLevelToShow()
		{
			return 0;
		}

		// Token: 0x0600623E RID: 25150 RVA: 0x000200D1 File Offset: 0x0001E2D1
		private void ScheduleDateCheckAtEndOfTheDay()
		{
		}

		// Token: 0x0600623F RID: 25151 RVA: 0x0002A984 File Offset: 0x00028B84
		public DateTime GetNextDayLocalDateTime()
		{
			return default(DateTime);
		}

		// Token: 0x06006240 RID: 25152 RVA: 0x000200D3 File Offset: 0x0001E2D3
		private void InitializeDate()
		{
		}

		// Token: 0x06006241 RID: 25153 RVA: 0x000200D5 File Offset: 0x0001E2D5
		private void ScheduleDailyNotification()
		{
		}

		// Token: 0x06006242 RID: 25154 RVA: 0x000200D7 File Offset: 0x0001E2D7
		private void TryRescheduleDailyNotification(DateTime dateTime)
		{
		}

		// Token: 0x06006243 RID: 25155 RVA: 0x000200D9 File Offset: 0x0001E2D9
		[CanBeNull]
		public RewardModel ClaimSelectedDayAndProgressBarReward()
		{
			return null;
		}

		// Token: 0x06006244 RID: 25156 RVA: 0x000200DC File Offset: 0x0001E2DC
		public RewardModel GetRewardModelByStep(int step)
		{
			return null;
		}

		// Token: 0x06006245 RID: 25157 RVA: 0x000200DF File Offset: 0x0001E2DF
		public void ClaimDay(DateTime dateTime)
		{
		}

		// Token: 0x06006246 RID: 25158 RVA: 0x000200E1 File Offset: 0x0001E2E1
		public void UnClaimDay(DateTime dateTime)
		{
		}

		// Token: 0x06006247 RID: 25159 RVA: 0x000200E3 File Offset: 0x0001E2E3
		public void UnlockSelectedDay()
		{
		}

		// Token: 0x06006248 RID: 25160 RVA: 0x000200E5 File Offset: 0x0001E2E5
		public void UnlockAllDays()
		{
		}

		// Token: 0x06006249 RID: 25161 RVA: 0x0002A99C File Offset: 0x00028B9C
		public DailyViewModel GetDailyViewModelBySpecificDate(DateTime dateTime)
		{
			return default(DailyViewModel);
		}

		// Token: 0x0600624A RID: 25162 RVA: 0x0002A9B4 File Offset: 0x00028BB4
		public DailyViewModel GetDailyViewModel(DateTime dateTime)
		{
			return default(DailyViewModel);
		}

		// Token: 0x0600624B RID: 25163 RVA: 0x0002A9CC File Offset: 0x00028BCC
		public DailyViewModel GetActiveDailyViewModel()
		{
			return default(DailyViewModel);
		}

		// Token: 0x0600624C RID: 25164 RVA: 0x0002A9E4 File Offset: 0x00028BE4
		private DailyViewModel CreateDailyViewModel(DateTime currentTime, DateTime selectedDate, DailyDateModel[] monthDays)
		{
			return default(DailyViewModel);
		}

		// Token: 0x0600624D RID: 25165 RVA: 0x000200E7 File Offset: 0x0001E2E7
		private bool IsAllDaysClaimed(DateTime currentTime)
		{
			return false;
		}

		// Token: 0x0600624E RID: 25166 RVA: 0x0002A9FC File Offset: 0x00028BFC
		private DailyViewModel AssignProgressBarValues(DailyViewModel activeDailyDateModel)
		{
			return default(DailyViewModel);
		}

		// Token: 0x0600624F RID: 25167 RVA: 0x000200EA File Offset: 0x0001E2EA
		private int GetProgressOfMonth(DailyDateModel[] monthDays)
		{
			return 0;
		}

		// Token: 0x06006250 RID: 25168 RVA: 0x000200ED File Offset: 0x0001E2ED
		public void SetSelectedDate(DateTime dateTime)
		{
		}

		// Token: 0x06006251 RID: 25169 RVA: 0x0002AA14 File Offset: 0x00028C14
		public DailyLevelInfo GetSelectedDailyLevelInfo()
		{
			return default(DailyLevelInfo);
		}

		// Token: 0x06006252 RID: 25170 RVA: 0x000200EF File Offset: 0x0001E2EF
		private DailyDateModel[] GetDailyDateModelsForMonth(DateTime targetMonth)
		{
			return null;
		}

		// Token: 0x06006253 RID: 25171 RVA: 0x000200F2 File Offset: 0x0001E2F2
		private DateTime[] GetDaysInMonth(DateTime targetMonth)
		{
			return null;
		}

		// Token: 0x06006254 RID: 25172 RVA: 0x0002AA2C File Offset: 0x00028C2C
		private DailyDateState GetDailyDateState(DateTime day)
		{
			return DailyDateState.Claimed;
		}

		// Token: 0x06006255 RID: 25173 RVA: 0x000200F5 File Offset: 0x0001E2F5
		public bool DidTutorialLevelPlay()
		{
			return false;
		}

		// Token: 0x06006256 RID: 25174 RVA: 0x000200F8 File Offset: 0x0001E2F8
		public void SetTutorialLevelPlayed()
		{
		}

		// Token: 0x06006257 RID: 25175 RVA: 0x000200FA File Offset: 0x0001E2FA
		public bool IsNotIntroducedAndEligible()
		{
			return false;
		}

		// Token: 0x06006258 RID: 25176 RVA: 0x000200FD File Offset: 0x0001E2FD
		public void SetDailyIntroduced()
		{
		}

		// Token: 0x040038B1 RID: 14513
		private DailyDataService _dailyDataService;

		// Token: 0x040038B2 RID: 14514
		private IPlayerService _playerService;

		// Token: 0x040038B3 RID: 14515
		private RemoteConfigs _remoteConfigs;

		// Token: 0x040038B4 RID: 14516
		private CustomUpdater _customUpdater;

		// Token: 0x040038B5 RID: 14517
		private SecondTimer _secondTimer;

		// Token: 0x040038B6 RID: 14518
		private DateTime _currentSelectedDate;

		// Token: 0x040038B7 RID: 14519
		private NotificationService _notificationService;
	}
}
