using System;
using GoogleMobileAds.Ump.Api;
using Modules.Contexts.Application.Events.Scripts.Sessions;
using Modules.Contexts.Application.FirebaseNS.Scripts;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Application.PlayIntegrity;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Contexts.GamePlay.Levels.Scripts;
using Modules.Infrastructure.Input;
using Modules.Infrastructure.Network.Http;
using Modules.Infrastructure.Utils.LegalUtils.Scripts;

namespace Modules.Contexts.Application.Events.Scripts
{
	// Token: 0x02000BEE RID: 3054
	public class GrandEventSender
	{
		// Token: 0x1700142C RID: 5164
		// (get) Token: 0x06006AE8 RID: 27368 RVA: 0x000228E3 File Offset: 0x00020AE3
		public static GrandEventSender Instance
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700142D RID: 5165
		// (get) Token: 0x06006AE9 RID: 27369 RVA: 0x000228E6 File Offset: 0x00020AE6
		// (set) Token: 0x06006AEA RID: 27370 RVA: 0x000228EE File Offset: 0x00020AEE
		public LevelStats LevelStats { get; set; }

		// Token: 0x06006AEB RID: 27371 RVA: 0x000228F7 File Offset: 0x00020AF7
		private GrandEventSender(HttpProxy httpProxy, BackendEnvironmentConfig backendEnvironmentConfig, IPlayerService playerService, FpsTracker fpsTracker, SessionTracker sessionTracker, string firstInstallAppV, FirebaseInitializer firebaseInitializer)
		{
		}

		// Token: 0x06006AEC RID: 27372 RVA: 0x000228FF File Offset: 0x00020AFF
		public static void Initialize(HttpProxy httpProxy, BackendEnvironmentConfig backendEnvironmentConfig, IPlayerService playerService, FpsTracker fpsTracker, SessionTracker sessionTracker, string firstInstallAppV, FirebaseInitializer firebaseInitializer)
		{
		}

		// Token: 0x06006AED RID: 27373 RVA: 0x00022901 File Offset: 0x00020B01
		public void SetPlayIntegrityManager(PlayIntegrityManager playIntegrityManager)
		{
		}

		// Token: 0x06006AEE RID: 27374 RVA: 0x00022903 File Offset: 0x00020B03
		public void SetIdfaService(IdfaService idfaService)
		{
		}

		// Token: 0x06006AEF RID: 27375 RVA: 0x00022905 File Offset: 0x00020B05
		public void SetInputService(InputService inputService)
		{
		}

		// Token: 0x06006AF0 RID: 27376 RVA: 0x00022907 File Offset: 0x00020B07
		private void OnLowMemory()
		{
		}

		// Token: 0x06006AF1 RID: 27377 RVA: 0x00022909 File Offset: 0x00020B09
		private void SendEvent(Event eventToSend, string extraParams = null)
		{
		}

		// Token: 0x06006AF2 RID: 27378 RVA: 0x0002290B File Offset: 0x00020B0B
		private void SendScreenShotToServer()
		{
		}

		// Token: 0x06006AF3 RID: 27379 RVA: 0x0002290D File Offset: 0x00020B0D
		public void SendApplicationContextInstallerStartedEvent()
		{
		}

		// Token: 0x06006AF4 RID: 27380 RVA: 0x0002290F File Offset: 0x00020B0F
		public void SendInstallRuntimeServicesStartedEvent()
		{
		}

		// Token: 0x06006AF5 RID: 27381 RVA: 0x00022911 File Offset: 0x00020B11
		public void SendInstallRuntimeServicesEndEvent()
		{
		}

		// Token: 0x06006AF6 RID: 27382 RVA: 0x00022913 File Offset: 0x00020B13
		public void SendSdkInitStartedEvent()
		{
		}

		// Token: 0x06006AF7 RID: 27383 RVA: 0x00022915 File Offset: 0x00020B15
		public void SendInitFirebaseStartEvent()
		{
		}

		// Token: 0x06006AF8 RID: 27384 RVA: 0x00022917 File Offset: 0x00020B17
		public void SendInitFirebaseEndEvent()
		{
		}

		// Token: 0x06006AF9 RID: 27385 RVA: 0x00022919 File Offset: 0x00020B19
		public void SendInitFirebaseEndWithFailEvent()
		{
		}

		// Token: 0x06006AFA RID: 27386 RVA: 0x0002291B File Offset: 0x00020B1B
		public void SendInitFirebaseEndWithTimeoutEvent()
		{
		}

		// Token: 0x06006AFB RID: 27387 RVA: 0x0002291D File Offset: 0x00020B1D
		public void SendGrandConfigFetchEndEvent()
		{
		}

		// Token: 0x06006AFC RID: 27388 RVA: 0x0002291F File Offset: 0x00020B1F
		public void SendLoginEndEvent()
		{
		}

		// Token: 0x06006AFD RID: 27389 RVA: 0x00022921 File Offset: 0x00020B21
		public void SendLoginEndWithFailEvent()
		{
		}

		// Token: 0x06006AFE RID: 27390 RVA: 0x00022923 File Offset: 0x00020B23
		public void SendStartedAdServiceInitialization()
		{
		}

		// Token: 0x06006AFF RID: 27391 RVA: 0x00022925 File Offset: 0x00020B25
		public void SendEndAdServiceInitialization()
		{
		}

		// Token: 0x06006B00 RID: 27392 RVA: 0x00022927 File Offset: 0x00020B27
		public void SendSdkInitCompletedEvent()
		{
		}

		// Token: 0x06006B01 RID: 27393 RVA: 0x00022929 File Offset: 0x00020B29
		public void SendInstallAppContextServicesStartEvent()
		{
		}

		// Token: 0x06006B02 RID: 27394 RVA: 0x0002292B File Offset: 0x00020B2B
		public void SendInstallAppContextServicesEndEvent()
		{
		}

		// Token: 0x06006B03 RID: 27395 RVA: 0x0002292D File Offset: 0x00020B2D
		public void SendSyncAndInitEndEvent()
		{
		}

		// Token: 0x06006B04 RID: 27396 RVA: 0x0002292F File Offset: 0x00020B2F
		public void SendBootstrapApplicationContextStartedEvent()
		{
		}

		// Token: 0x06006B05 RID: 27397 RVA: 0x00022931 File Offset: 0x00020B31
		public void SendBootstrapApplicationContextEndEvent()
		{
		}

		// Token: 0x06006B06 RID: 27398 RVA: 0x00022933 File Offset: 0x00020B33
		public void SendApplicationSceneToHomeSceneStartedEvent()
		{
		}

		// Token: 0x06006B07 RID: 27399 RVA: 0x00022935 File Offset: 0x00020B35
		public void SendInterAdShowStartedEvent()
		{
		}

		// Token: 0x06006B08 RID: 27400 RVA: 0x00022937 File Offset: 0x00020B37
		public void SendRewardedAdShowStartedEvent()
		{
		}

		// Token: 0x06006B09 RID: 27401 RVA: 0x00022939 File Offset: 0x00020B39
		public void SendLevelEvent(LevelState levelState, int progress)
		{
		}

		// Token: 0x06006B0A RID: 27402 RVA: 0x0002293B File Offset: 0x00020B3B
		public void SendTutorialSplitEvent(int i)
		{
		}

		// Token: 0x06006B0B RID: 27403 RVA: 0x0002293D File Offset: 0x00020B3D
		public void SendLevelEntranceAnimationEndedEvent()
		{
		}

		// Token: 0x06006B0C RID: 27404 RVA: 0x0002293F File Offset: 0x00020B3F
		public void SendAppFocusLostEvent()
		{
		}

		// Token: 0x06006B0D RID: 27405 RVA: 0x00022941 File Offset: 0x00020B41
		public void SendAppFocusGainEvent()
		{
		}

		// Token: 0x06006B0E RID: 27406 RVA: 0x00022943 File Offset: 0x00020B43
		public void SendLowMemoryEvent()
		{
		}

		// Token: 0x06006B0F RID: 27407 RVA: 0x00022945 File Offset: 0x00020B45
		public void SendLevelIsNotLoadedEvent()
		{
		}

		// Token: 0x06006B10 RID: 27408 RVA: 0x00022947 File Offset: 0x00020B47
		public void SendRefillPopUpOpenedEvent()
		{
		}

		// Token: 0x06006B11 RID: 27409 RVA: 0x00022949 File Offset: 0x00020B49
		public void SendReinstalledEvent()
		{
		}

		// Token: 0x06006B12 RID: 27410 RVA: 0x0002294B File Offset: 0x00020B4B
		public void SendReturnToHomeEvent()
		{
		}

		// Token: 0x06006B13 RID: 27411 RVA: 0x0002294D File Offset: 0x00020B4D
		public void SendReturnToHomeCompletedEvent()
		{
		}

		// Token: 0x06006B14 RID: 27412 RVA: 0x0002294F File Offset: 0x00020B4F
		public void SendQuitFromSettingsClickedEvent()
		{
		}

		// Token: 0x06006B15 RID: 27413 RVA: 0x00022951 File Offset: 0x00020B51
		public void SendBoosterClickedEvent()
		{
		}

		// Token: 0x06006B16 RID: 27414 RVA: 0x00022953 File Offset: 0x00020B53
		public void SendSettingsClickedEvent()
		{
		}

		// Token: 0x06006B17 RID: 27415 RVA: 0x00022955 File Offset: 0x00020B55
		public void SendNotificationsInitializationStartEvent()
		{
		}

		// Token: 0x06006B18 RID: 27416 RVA: 0x00022957 File Offset: 0x00020B57
		public void SendNotificationsInitializedEvent()
		{
		}

		// Token: 0x06006B19 RID: 27417 RVA: 0x00022959 File Offset: 0x00020B59
		public void SendBootstrapHomeContextStartedEvent()
		{
		}

		// Token: 0x06006B1A RID: 27418 RVA: 0x0002295B File Offset: 0x00020B5B
		public void SendUmpTimeOutEvent()
		{
		}

		// Token: 0x06006B1B RID: 27419 RVA: 0x0002295D File Offset: 0x00020B5D
		public void SendUmpInitializationSkipped(string extraMessage)
		{
		}

		// Token: 0x06006B1C RID: 27420 RVA: 0x0002295F File Offset: 0x00020B5F
		public void SendUmpStartEvent()
		{
		}

		// Token: 0x06006B1D RID: 27421 RVA: 0x00022961 File Offset: 0x00020B61
		public void SendUmpConsentAlreadyGatheredEvent(ConsentStatus consentStatus)
		{
		}

		// Token: 0x06006B1E RID: 27422 RVA: 0x00022963 File Offset: 0x00020B63
		public void SendUmpConsentGatheredEvent(ConsentStatus consentStatus)
		{
		}

		// Token: 0x06006B1F RID: 27423 RVA: 0x00022965 File Offset: 0x00020B65
		public void OnApplicationFocus(bool hasFocus)
		{
		}

		// Token: 0x06006B20 RID: 27424 RVA: 0x00022967 File Offset: 0x00020B67
		public void SendTermsAndConditionsAskedEvent()
		{
		}

		// Token: 0x06006B21 RID: 27425 RVA: 0x00022969 File Offset: 0x00020B69
		public void SendTermsAndConditionsAcceptedEvent()
		{
		}

		// Token: 0x06006B22 RID: 27426 RVA: 0x0002296B File Offset: 0x00020B6B
		public void SendTermsAndConditionsAlreadyAcceptedEvent()
		{
		}

		// Token: 0x06006B23 RID: 27427 RVA: 0x0002296D File Offset: 0x00020B6D
		public void SendFacebookSdkInitializedEvent()
		{
		}

		// Token: 0x06006B24 RID: 27428 RVA: 0x0002296F File Offset: 0x00020B6F
		public void SendFacebookSdkInitStartEvent()
		{
		}

		// Token: 0x06006B25 RID: 27429 RVA: 0x00022971 File Offset: 0x00020B71
		public void PlayButtonClickedEvent()
		{
		}

		// Token: 0x06006B26 RID: 27430 RVA: 0x00022973 File Offset: 0x00020B73
		public void PlayButtonClickFailEvent()
		{
		}

		// Token: 0x06006B27 RID: 27431 RVA: 0x00022975 File Offset: 0x00020B75
		public void LevelFirstBottleClickEvent()
		{
		}

		// Token: 0x06006B28 RID: 27432 RVA: 0x00022977 File Offset: 0x00020B77
		public void LevelFirstMoveEvent()
		{
		}

		// Token: 0x06006B29 RID: 27433 RVA: 0x00022979 File Offset: 0x00020B79
		public void LevelCongratsEvent()
		{
		}

		// Token: 0x06006B2A RID: 27434 RVA: 0x0002297B File Offset: 0x00020B7B
		public void LevelWinPopUpOpened()
		{
		}

		// Token: 0x06006B2B RID: 27435 RVA: 0x0002297D File Offset: 0x00020B7D
		public void LevelWinPopUpContinueClicked()
		{
		}

		// Token: 0x04003D9B RID: 15771
		private static GrandEventSender _instance;

		// Token: 0x04003D9C RID: 15772
		private GrandEventSenderRemoteService _grandEventSenderRemoteService;

		// Token: 0x04003D9D RID: 15773
		private GrandScreenShotRemoteService _grandScreenShotRemoteService;

		// Token: 0x04003D9E RID: 15774
		private IPlayerService _playerService;

		// Token: 0x04003D9F RID: 15775
		private SessionTracker _sessionTracker;

		// Token: 0x04003DA0 RID: 15776
		private FpsTracker _fpsTracker;

		// Token: 0x04003DA1 RID: 15777
		private int _lowMemoryEventCount;

		// Token: 0x04003DA2 RID: 15778
		private string _firstInstallAppV;

		// Token: 0x04003DA4 RID: 15780
		private InputService _inputService;

		// Token: 0x04003DA5 RID: 15781
		private bool _onLowMemoryEventListening;

		// Token: 0x04003DA6 RID: 15782
		private FirebaseInitializer _firebaseInitializer;

		// Token: 0x04003DA7 RID: 15783
		private IdfaService _idfaService;

		// Token: 0x04003DA8 RID: 15784
		private PlayIntegrityManager _playIntegrityManager;
	}
}
