using System;
using Modules.Contexts.Application.Events.Scripts.Sessions;
using Modules.Contexts.Application.FirebaseNS.Scripts;
using Modules.Contexts.Application.Inventory.Scripts.UI;
using Modules.Contexts.Application.Loading.Scripts;
using Modules.Contexts.Application.PlayIntegrity;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Contexts.Application.Sound.Scripts;
using Modules.Contexts.Application.TrackingSystems.Scripts;
using Modules.Contexts.Application.Vibration.Scripts;
using Modules.Contexts.Home.UI.Profile.Scripts;
using Modules.Infrastructure.AssetManagement;
using Modules.Infrastructure.Common.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Notifications.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.NativeKeyboard;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using Modules.Infrastructure.Utils;
using UnityEngine;

namespace Modules.Contexts.Application.Common.Scripts
{
	// Token: 0x02000BFC RID: 3068
	public class ApplicationContextMonoReferences : MonoBehaviour
	{
		// Token: 0x04003DCF RID: 15823
		public SceneContext SceneContext;

		// Token: 0x04003DD0 RID: 15824
		public CustomUpdater CustomUpdater;

		// Token: 0x04003DD1 RID: 15825
		public SoundService SoundService;

		// Token: 0x04003DD2 RID: 15826
		public CameraController CameraController;

		// Token: 0x04003DD3 RID: 15827
		public bool IsEditorModeOn;

		// Token: 0x04003DD4 RID: 15828
		public CurrencyViewFactory CurrencyViewFactory;

		// Token: 0x04003DD5 RID: 15829
		public CurrencyAnimationConfig CurrencyAnimationConfig;

		// Token: 0x04003DD6 RID: 15830
		public BackendEnvironmentConfig BackendEnvironmentConfig;

		// Token: 0x04003DD7 RID: 15831
		public ProfileSpriteConfig ProfileSpriteConfig;

		// Token: 0x04003DD8 RID: 15832
		public SplashView SplashView;

		// Token: 0x04003DD9 RID: 15833
		public CustomWarningTextManager CustomWarningTextManager;

		// Token: 0x04003DDA RID: 15834
		public LocalNotificationSo LivesNotificationSo;

		// Token: 0x04003DDB RID: 15835
		public LocalNotificationSo Ret1NotificationSo;

		// Token: 0x04003DDC RID: 15836
		public LocalNotificationSo StreakTournamentNotificationSo;

		// Token: 0x04003DDD RID: 15837
		public LocalNotificationSo WeeklyTournamentNotificationSo;

		// Token: 0x04003DDE RID: 15838
		public LocalNotificationSo JetpackRaceNotificationSo;

		// Token: 0x04003DDF RID: 15839
		public LocalNotificationSo SkyJumpStartedAfterWinNotificationSo;

		// Token: 0x04003DE0 RID: 15840
		public LocalNotificationSo SkyJumpStartedAfterLoseNotificationSo;

		// Token: 0x04003DE1 RID: 15841
		public LocalNotificationSo DailyStartedNotificationSo;

		// Token: 0x04003DE2 RID: 15842
		public LocalNotificationSo WelcomeBackNotificationSo;

		// Token: 0x04003DE3 RID: 15843
		public LocalNotificationSo WheelOfFortuneSpinReminderNotificationSo;

		// Token: 0x04003DE4 RID: 15844
		public VibrationConfigs VibrationConfigs;

		// Token: 0x04003DE5 RID: 15845
		public BulkRewardAnimationService BulkRewardAnimationService;

		// Token: 0x04003DE6 RID: 15846
		public CollectionRewardAnimationService CollectionRewardAnimationService;

		// Token: 0x04003DE7 RID: 15847
		public SessionTracker SessionTracker;

		// Token: 0x04003DE8 RID: 15848
		public FpsTracker FpsTracker;

		// Token: 0x04003DE9 RID: 15849
		public AssetManager AssetManager;

		// Token: 0x04003DEA RID: 15850
		public PopUpService PopUpService;

		// Token: 0x04003DEB RID: 15851
		public AdjustInitializer AdjustInitializer;

		// Token: 0x04003DEC RID: 15852
		public FirebaseInitializer FirebaseInitializer;

		// Token: 0x04003DED RID: 15853
		public GoogleUmpService GoogleUmpService;

		// Token: 0x04003DEE RID: 15854
		public ApplicationUIRoot ApplicationUIRoot;

		// Token: 0x04003DEF RID: 15855
		public TermsOfUseController TermsOfUseController;

		// Token: 0x04003DF0 RID: 15856
		public InitDisplayer InitDisplayer;

		// Token: 0x04003DF1 RID: 15857
		public PlayIntegrityManager PlayIntegrityManager;

		// Token: 0x04003DF2 RID: 15858
		public KeyboardService KeyboardService;
	}
}
