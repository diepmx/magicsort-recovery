using System;
using System.Threading.Tasks;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Notifications.Scripts;
using Modules.Infrastructure.Persistence;
using Modules.Infrastructure.Service;
using NotificationSamples;

namespace Modules.Contexts.Application.Notification.Scripts
{
	// Token: 0x02000BA0 RID: 2976
	public class NotificationService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x06006668 RID: 26216 RVA: 0x0002122C File Offset: 0x0001F42C
		public NotificationService(LocalNotificationSo lifeNotificationConfig, LocalNotificationSo ret1NotificationConfig, LocalNotificationSo streakTournamentEndNotificationConfig, LocalNotificationSo weeklyTournamentEndNotificationConfig, LocalNotificationSo jetpackRaceNotificationSo, LocalNotificationSo skyJumpStartedAfterWinNotificationSo, LocalNotificationSo skyJumpStartedAfterLoseNotificationSo, LocalNotificationSo dailyStartedNotificationSo, LocalNotificationSo welcomeBackNotificationSo, LocalNotificationSo wheelOfFortuneSpinReminderNotificationSo, IPlayerService playerService)
		{
		}

		// Token: 0x06006669 RID: 26217 RVA: 0x00021234 File Offset: 0x0001F434
		public void Initialize()
		{
		}

		// Token: 0x0600666A RID: 26218 RVA: 0x00021236 File Offset: 0x0001F436
		public Task RequestPermission()
		{
			return null;
		}

		// Token: 0x0600666B RID: 26219 RVA: 0x00021239 File Offset: 0x0001F439
		private void SendNotification(LocalNotificationSo localNotificationSo, int delayAsSeconds)
		{
		}

		// Token: 0x0600666C RID: 26220 RVA: 0x0002123B File Offset: 0x0001F43B
		private void Cancel(int id)
		{
		}

		// Token: 0x0600666D RID: 26221 RVA: 0x0002123D File Offset: 0x0001F43D
		private void OnNotificationPreferenceChanged(bool isOn)
		{
		}

		// Token: 0x0600666E RID: 26222 RVA: 0x0002123F File Offset: 0x0001F43F
		public bool GetNotificationPreference()
		{
			return false;
		}

		// Token: 0x0600666F RID: 26223 RVA: 0x00021242 File Offset: 0x0001F442
		public void SendD1RetNotification()
		{
		}

		// Token: 0x06006670 RID: 26224 RVA: 0x00021244 File Offset: 0x0001F444
		public void SendLifeNotification(int delayAsSeconds)
		{
		}

		// Token: 0x06006671 RID: 26225 RVA: 0x00021246 File Offset: 0x0001F446
		public void SendStreakTournamentEndNotification(int delayAsSeconds)
		{
		}

		// Token: 0x06006672 RID: 26226 RVA: 0x00021248 File Offset: 0x0001F448
		public void SendWeeklyTournamentEndNotification(int delayAsSeconds)
		{
		}

		// Token: 0x06006673 RID: 26227 RVA: 0x0002124A File Offset: 0x0001F44A
		public void SendJetpackRaceEndNotification(int delayAsSeconds)
		{
		}

		// Token: 0x06006674 RID: 26228 RVA: 0x0002124C File Offset: 0x0001F44C
		public void SendSkyJumpStartedAfterWinNotification(int delayAsSeconds)
		{
		}

		// Token: 0x06006675 RID: 26229 RVA: 0x0002124E File Offset: 0x0001F44E
		public void CancelSkyJumpStartedAfterWinNotification()
		{
		}

		// Token: 0x06006676 RID: 26230 RVA: 0x00021250 File Offset: 0x0001F450
		public void SendSkyJumpStartedAfterLoseNotification(int delayAsSeconds)
		{
		}

		// Token: 0x06006677 RID: 26231 RVA: 0x00021252 File Offset: 0x0001F452
		public void SendDailyStartedNotification(int delayAsSeconds)
		{
		}

		// Token: 0x06006678 RID: 26232 RVA: 0x00021254 File Offset: 0x0001F454
		public void SendWelcomeBackNotification(int delayAsSeconds)
		{
		}

		// Token: 0x06006679 RID: 26233 RVA: 0x00021256 File Offset: 0x0001F456
		public void CancelDailyNotification()
		{
		}

		// Token: 0x0600667A RID: 26234 RVA: 0x00021258 File Offset: 0x0001F458
		public void CancelSkyJumpStartedAfterLoseNotification()
		{
		}

		// Token: 0x0600667B RID: 26235 RVA: 0x0002125A File Offset: 0x0001F45A
		public void CancelJetpackRaceNotification()
		{
		}

		// Token: 0x0600667C RID: 26236 RVA: 0x0002125C File Offset: 0x0001F45C
		public void CancelStreakTournamentNotification()
		{
		}

		// Token: 0x0600667D RID: 26237 RVA: 0x0002125E File Offset: 0x0001F45E
		public void CancelLifeNotification()
		{
		}

		// Token: 0x0600667E RID: 26238 RVA: 0x00021260 File Offset: 0x0001F460
		public void Dispose()
		{
		}

		// Token: 0x0600667F RID: 26239 RVA: 0x00021262 File Offset: 0x0001F462
		public void SendSkyJumpWithStageStartedAfterLoseNotification(int delayAsSeconds)
		{
		}

		// Token: 0x06006680 RID: 26240 RVA: 0x00021264 File Offset: 0x0001F464
		public void CancelSkyJumpWithStageStartedAfterLoseNotification()
		{
		}

		// Token: 0x06006681 RID: 26241 RVA: 0x00021266 File Offset: 0x0001F466
		public void SendWheelOfFortuneSpinReminderNotification(int amount, int type, int delayAsSeconds)
		{
		}

		// Token: 0x06006682 RID: 26242 RVA: 0x00021268 File Offset: 0x0001F468
		public void CancelWheelOfFortuneSpinReminderNotification()
		{
		}

		// Token: 0x04003B4B RID: 15179
		private ISaveLoad<NotificationModel> _saveLoad;

		// Token: 0x04003B4C RID: 15180
		private NotificationModel _model;

		// Token: 0x04003B4D RID: 15181
		private LocalNotificationSo _lifeNotificationConfig;

		// Token: 0x04003B4E RID: 15182
		private LocalNotificationSo _ret1NotificationConfig;

		// Token: 0x04003B4F RID: 15183
		private LocalNotificationSo _streakTournamentEndNotificationConfig;

		// Token: 0x04003B50 RID: 15184
		private LocalNotificationSo _weeklyTournamentEndNotificationConfig;

		// Token: 0x04003B51 RID: 15185
		private LocalNotificationSo _jetpackRaceNotificationSo;

		// Token: 0x04003B52 RID: 15186
		private LocalNotificationSo _skyJumpStartedAfterWinNotificationSo;

		// Token: 0x04003B53 RID: 15187
		private LocalNotificationSo _skyJumpStartedAfterLoseNotificationSo;

		// Token: 0x04003B54 RID: 15188
		private LocalNotificationSo _dailyStartedNotificationSo;

		// Token: 0x04003B55 RID: 15189
		private LocalNotificationSo _welcomeBackNotificationSo;

		// Token: 0x04003B56 RID: 15190
		private LocalNotificationSo _wheelOfFortuneSpinReminderNotificationSo;

		// Token: 0x04003B57 RID: 15191
		private IPlayerService _playerService;

		// Token: 0x04003B58 RID: 15192
		private GameNotificationsPlatform _gameNotificationsPlatform;

		// Token: 0x04003B59 RID: 15193
		private bool _initializeStarted;

		// Token: 0x04003B5A RID: 15194
		private bool _initialized;
	}
}
