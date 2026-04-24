using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GoogleMobileAds.Ump.Api;
using Modules.Contexts.Application.Ads.Scripts;
using Modules.Contexts.Application.FirebaseNS.Scripts;
using Modules.Contexts.Application.GameState.Scripts;
using Modules.Contexts.Application.IAP.Scripts;
using Modules.Contexts.Application.Inventory.Scripts;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Contexts.GamePlay.Levels.Scripts;
using Modules.Contexts.GamePlay.Systems.Scripts.TimeNS;
using Modules.Contexts.Home.BroomStreak.Scripts;
using Modules.Contexts.Home.Collection.Scripts;
using Modules.Contexts.Home.Daily.Scripts;
using Modules.Contexts.Home.Daily.Scripts.UI;
using Modules.Contexts.Home.DailyReward.Scripts.Commands;
using Modules.Contexts.Home.DuckFestival.Scripts;
using Modules.Contexts.Home.DuckFestival.Scripts.Commands;
using Modules.Contexts.Home.JetpackRace.Scripts;
using Modules.Contexts.Home.JetpackRaceWithStage.Scripts;
using Modules.Contexts.Home.MagicBottle.Scripts.UI;
using Modules.Contexts.Home.MagicLab.Scripts;
using Modules.Contexts.Home.MagicPass.Scripts.UI;
using Modules.Contexts.Home.MagicStreakTournament.Scripts.UI;
using Modules.Contexts.Home.MiniGame.Scripts.UI;
using Modules.Contexts.Home.Monetization.ChooseOneSpecialOffer.Scripts.UI;
using Modules.Contexts.Home.Monetization.EndlessPortal.Scripts.UI;
using Modules.Contexts.Home.Monetization.PawTouchOffer.Scripts;
using Modules.Contexts.Home.Monetization.SpecialOffer.Scripts.UI;
using Modules.Contexts.Home.Monetization.WatchAndWin.Scripts.UI;
using Modules.Contexts.Home.SkyJump.Scripts;
using Modules.Contexts.Home.SkyJumpWithStage.Scripts;
using Modules.Contexts.Home.Snitch.Scripts.UI;
using Modules.Contexts.Home.Store.Scripts;
using Modules.Contexts.Home.TeamQuest.Scripts.UI;
using Modules.Contexts.Home.TowerWinStreak.Scripts;
using UnityEngine;

namespace Modules.Contexts.Application.Events.Scripts
{
	// Token: 0x02000BEC RID: 3052
	public class EventSender : IEventSender
	{
		// Token: 0x1700142B RID: 5163
		// (get) Token: 0x060069CE RID: 27086 RVA: 0x000226A2 File Offset: 0x000208A2
		public static EventSender Instance
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060069CF RID: 27087 RVA: 0x000226A5 File Offset: 0x000208A5
		private EventSender(FirebaseInitializer firebaseInitializer)
		{
		}

		// Token: 0x060069D0 RID: 27088 RVA: 0x000226AD File Offset: 0x000208AD
		public static void Initialize(FirebaseInitializer firebaseInitializer)
		{
		}

		// Token: 0x060069D1 RID: 27089 RVA: 0x000226AF File Offset: 0x000208AF
		public void SetInventoryService(InventoryService inventoryService)
		{
		}

		// Token: 0x060069D2 RID: 27090 RVA: 0x000226B1 File Offset: 0x000208B1
		public void SendEvent(Event eventToSend)
		{
		}

		// Token: 0x060069D3 RID: 27091 RVA: 0x000226B3 File Offset: 0x000208B3
		public void SendEventWithoutExtraParameter(Event eventToSend)
		{
		}

		// Token: 0x060069D4 RID: 27092 RVA: 0x000226B5 File Offset: 0x000208B5
		public void SendVibrationEnabledEvent()
		{
		}

		// Token: 0x060069D5 RID: 27093 RVA: 0x000226B7 File Offset: 0x000208B7
		public void SendVibrationDisabledEvent()
		{
		}

		// Token: 0x060069D6 RID: 27094 RVA: 0x000226B9 File Offset: 0x000208B9
		public void SendSoundEnabledEvent()
		{
		}

		// Token: 0x060069D7 RID: 27095 RVA: 0x000226BB File Offset: 0x000208BB
		public void SendSoundDisabledEvent()
		{
		}

		// Token: 0x060069D8 RID: 27096 RVA: 0x000226BD File Offset: 0x000208BD
		public void SendMusicEnabledEvent()
		{
		}

		// Token: 0x060069D9 RID: 27097 RVA: 0x000226BF File Offset: 0x000208BF
		public void SendMusicDisabledEvent()
		{
		}

		// Token: 0x060069DA RID: 27098 RVA: 0x000226C1 File Offset: 0x000208C1
		public void SendNotificationsEnabledEvent()
		{
		}

		// Token: 0x060069DB RID: 27099 RVA: 0x000226C3 File Offset: 0x000208C3
		public void SendNotificationsDisabledEvent()
		{
		}

		// Token: 0x060069DC RID: 27100 RVA: 0x000226C5 File Offset: 0x000208C5
		public void SendFacebookConnectedEvent()
		{
		}

		// Token: 0x060069DD RID: 27101 RVA: 0x000226C7 File Offset: 0x000208C7
		public void SendFacebookDisconnectedEvent()
		{
		}

		// Token: 0x060069DE RID: 27102 RVA: 0x000226C9 File Offset: 0x000208C9
		public void SendAppleConnectedEvent()
		{
		}

		// Token: 0x060069DF RID: 27103 RVA: 0x000226CB File Offset: 0x000208CB
		public void SendAppleDisconnectedEvent()
		{
		}

		// Token: 0x060069E0 RID: 27104 RVA: 0x000226CD File Offset: 0x000208CD
		public void SendNameChangedEvent(string previousName, string newName)
		{
		}

		// Token: 0x060069E1 RID: 27105 RVA: 0x000226CF File Offset: 0x000208CF
		public void SendReturnToHomeEvent()
		{
		}

		// Token: 0x060069E2 RID: 27106 RVA: 0x000226D1 File Offset: 0x000208D1
		public void SendAppKillEvent()
		{
		}

		// Token: 0x060069E3 RID: 27107 RVA: 0x000226D3 File Offset: 0x000208D3
		public void SendDefaultBackendConfigEvent()
		{
		}

		// Token: 0x060069E4 RID: 27108 RVA: 0x000226D5 File Offset: 0x000208D5
		public void SendDefaultBackendDailyConfigEvent()
		{
		}

		// Token: 0x060069E5 RID: 27109 RVA: 0x000226D7 File Offset: 0x000208D7
		public void SendRefillPopUpOpenedEvent()
		{
		}

		// Token: 0x060069E6 RID: 27110 RVA: 0x000226D9 File Offset: 0x000208D9
		public void SendRefillPurchasedEvent()
		{
		}

		// Token: 0x060069E7 RID: 27111 RVA: 0x000226DB File Offset: 0x000208DB
		public void SendShopOpenedEvent(StorePopUpSource storePopUpSource)
		{
		}

		// Token: 0x060069E8 RID: 27112 RVA: 0x000226DD File Offset: 0x000208DD
		public void SendShopClosedEvent(StorePopUpSource storePopUpSource)
		{
		}

		// Token: 0x060069E9 RID: 27113 RVA: 0x000226DF File Offset: 0x000208DF
		public void SendEarnedEvent(CurrencyEarnReason currencyEarnReason, List<RewardModel> rewardModels)
		{
		}

		// Token: 0x060069EA RID: 27114 RVA: 0x000226E1 File Offset: 0x000208E1
		public void SendCoinSpentEvent(CurrencySpendReason currencySpendReason, int amount)
		{
		}

		// Token: 0x060069EB RID: 27115 RVA: 0x000226E3 File Offset: 0x000208E3
		public void SendInAppPurchaseEvent(string productId, string productType, int productRank, string currency, decimal price, IAPOrigin iapOrigin, IAPReason iapReason, IAPContext context)
		{
		}

		// Token: 0x060069EC RID: 27116 RVA: 0x000226E5 File Offset: 0x000208E5
		public void SendInAppPurchaseEventD14(string productId, string productType, int productRank, string currency, decimal price, IAPOrigin iapOrigin, IAPReason iapReason)
		{
		}

		// Token: 0x060069ED RID: 27117 RVA: 0x000226E7 File Offset: 0x000208E7
		public void SendPurchaseFailedEvent(string productId, string productType, int productRank, string currency, decimal price, string reason, IAPReason iapReason)
		{
		}

		// Token: 0x060069EE RID: 27118 RVA: 0x000226E9 File Offset: 0x000208E9
		public void SendPurchaseNotVerifiedEvent(string productId)
		{
		}

		// Token: 0x060069EF RID: 27119 RVA: 0x000226EB File Offset: 0x000208EB
		public void SendPurchaseUnableToVerifyEvent(string productId)
		{
		}

		// Token: 0x060069F0 RID: 27120 RVA: 0x000226ED File Offset: 0x000208ED
		public void SendBoosterUsedEvent(CurrencyType currencyType)
		{
		}

		// Token: 0x060069F1 RID: 27121 RVA: 0x000226EF File Offset: 0x000208EF
		public void SendBoosterPurchasedEvent(CurrencyType currencyType, int price)
		{
		}

		// Token: 0x060069F2 RID: 27122 RVA: 0x000226F1 File Offset: 0x000208F1
		public void SendLevelEvent(LevelState levelState)
		{
		}

		// Token: 0x060069F3 RID: 27123 RVA: 0x000226F3 File Offset: 0x000208F3
		private string GetLiveOpsStats()
		{
			return null;
		}

		// Token: 0x060069F4 RID: 27124 RVA: 0x000226F6 File Offset: 0x000208F6
		public void SendTutorialSplitEvent(int splitIndex)
		{
		}

		// Token: 0x060069F5 RID: 27125 RVA: 0x000226F8 File Offset: 0x000208F8
		public void SendDailyLevelEvent(LevelState levelState, StuckType stuckType)
		{
		}

		// Token: 0x060069F6 RID: 27126 RVA: 0x000226FA File Offset: 0x000208FA
		public void SendDailyProgressBarFill(DateTime month, int completedDaysInMonth)
		{
		}

		// Token: 0x060069F7 RID: 27127 RVA: 0x000226FC File Offset: 0x000208FC
		public void SendDailyChallengeMonthCompleted(DateTime month)
		{
		}

		// Token: 0x060069F8 RID: 27128 RVA: 0x000226FE File Offset: 0x000208FE
		public void SendDailyChallengeScreenViewEvent(DailyScreenViewSource dailyScreenViewSource)
		{
		}

		// Token: 0x060069F9 RID: 27129 RVA: 0x00022700 File Offset: 0x00020900
		public void SendDailyRewardedWatched(DailyLevelInfo dailyLevelInfo)
		{
		}

		// Token: 0x060069FA RID: 27130 RVA: 0x00022702 File Offset: 0x00020902
		public void SendStreakTournamentJoinedEvent()
		{
		}

		// Token: 0x060069FB RID: 27131 RVA: 0x00022704 File Offset: 0x00020904
		public void SendStreakLeaderBoardImpressionStat(MagicStreakTournamentPopupImpressionSource impressionSource)
		{
		}

		// Token: 0x060069FC RID: 27132 RVA: 0x00022706 File Offset: 0x00020906
		public void SendStreakTournamentFinishedStat()
		{
		}

		// Token: 0x060069FD RID: 27133 RVA: 0x00022708 File Offset: 0x00020908
		public void SendStreakTournamentProgressClaimStat()
		{
		}

		// Token: 0x060069FE RID: 27134 RVA: 0x0002270A File Offset: 0x0002090A
		public void SendStreakTournamentHatCollectedEvent(string levelId)
		{
		}

		// Token: 0x060069FF RID: 27135 RVA: 0x0002270C File Offset: 0x0002090C
		public void SendMagicStreakInfoImpression()
		{
		}

		// Token: 0x06006A00 RID: 27136 RVA: 0x0002270E File Offset: 0x0002090E
		private Dictionary<string, object> GetStreakStats()
		{
			return null;
		}

		// Token: 0x06006A01 RID: 27137 RVA: 0x0002AD2C File Offset: 0x00028F2C
		private GameStateType GetGameState()
		{
			return GameStateType.Application;
		}

		// Token: 0x06006A02 RID: 27138 RVA: 0x00022711 File Offset: 0x00020911
		public void SendUserCmp(MaxSdkBase.AdInfo adInfo, int loadedAdRank, AdRequestSource adRequestSource)
		{
		}

		// Token: 0x06006A03 RID: 27139 RVA: 0x00022713 File Offset: 0x00020913
		public void SendAdImpression(MaxSdkBase.AdInfo adInfo, AdRequestSource adRequestSource, int adRank)
		{
		}

		// Token: 0x06006A04 RID: 27140 RVA: 0x00022715 File Offset: 0x00020915
		public void SendAdImpressionD14(MaxSdkBase.AdInfo adInfo, AdRequestSource adRequestSource, int adRank)
		{
		}

		// Token: 0x06006A05 RID: 27141 RVA: 0x00022717 File Offset: 0x00020917
		public void SendAdRevenue(MaxSdkBase.AdInfo adInfo, AdRequestSource adRequestSource)
		{
		}

		// Token: 0x06006A06 RID: 27142 RVA: 0x00022719 File Offset: 0x00020919
		public void SendAdShowStartedEvent(MaxSdkBase.AdInfo adInfo, AdRequestSource adRequestSource)
		{
		}

		// Token: 0x06006A07 RID: 27143 RVA: 0x0002271B File Offset: 0x0002091B
		public void SendAdClickedEvent(MaxSdkBase.AdInfo adInfo, AdRequestSource adRequestSource)
		{
		}

		// Token: 0x06006A08 RID: 27144 RVA: 0x0002271D File Offset: 0x0002091D
		public void SendAdShownEvent(MaxSdkBase.AdInfo adInfo, AdRequestSource adRequestSource)
		{
		}

		// Token: 0x06006A09 RID: 27145 RVA: 0x0002271F File Offset: 0x0002091F
		public void SendAdShowFailEvent(MaxSdkBase.AdInfo adInfo, AdRequestSource adRequestSource)
		{
		}

		// Token: 0x06006A0A RID: 27146 RVA: 0x00022721 File Offset: 0x00020921
		public void SendAdReviewCreativeIdEvent(MaxSdkBase.AdInfo adInfo, string adReviewCreativeId, AdRequestSource adRequestSource)
		{
		}

		// Token: 0x06006A0B RID: 27147 RVA: 0x00022723 File Offset: 0x00020923
		public void SendWeeklyTournamentJoinedEvent()
		{
		}

		// Token: 0x06006A0C RID: 27148 RVA: 0x00022725 File Offset: 0x00020925
		public void SendTowerWinStreakStarted()
		{
		}

		// Token: 0x06006A0D RID: 27149 RVA: 0x00022727 File Offset: 0x00020927
		public void SendBroomStreakStarted()
		{
		}

		// Token: 0x06006A0E RID: 27150 RVA: 0x00022729 File Offset: 0x00020929
		public void SendTowerWinStreakImpression(TowerWinStreakSource towerWinStreakSource)
		{
		}

		// Token: 0x06006A0F RID: 27151 RVA: 0x0002272B File Offset: 0x0002092B
		public void SendBroomStreakImpression(BroomStreakSource broomStreakSource)
		{
		}

		// Token: 0x06006A10 RID: 27152 RVA: 0x0002272D File Offset: 0x0002092D
		public void SendTowerWinStreakInfoImpression()
		{
		}

		// Token: 0x06006A11 RID: 27153 RVA: 0x0002272F File Offset: 0x0002092F
		public void SendBroomStreakInfoImpression()
		{
		}

		// Token: 0x06006A12 RID: 27154 RVA: 0x00022731 File Offset: 0x00020931
		public void SendTowerWinStreakFinished()
		{
		}

		// Token: 0x06006A13 RID: 27155 RVA: 0x00022733 File Offset: 0x00020933
		public void SendBroomStreakFinished()
		{
		}

		// Token: 0x06006A14 RID: 27156 RVA: 0x00022735 File Offset: 0x00020935
		public void SendTowerWinStreakWon()
		{
		}

		// Token: 0x06006A15 RID: 27157 RVA: 0x00022737 File Offset: 0x00020937
		public void SendBroomStreakWon()
		{
		}

		// Token: 0x06006A16 RID: 27158 RVA: 0x00022739 File Offset: 0x00020939
		public void SendTowerWinStreakClaimReward(string rewardsAsString)
		{
		}

		// Token: 0x06006A17 RID: 27159 RVA: 0x0002273B File Offset: 0x0002093B
		public void SendBroomStreakClaimReward(string rewardsAsString)
		{
		}

		// Token: 0x06006A18 RID: 27160 RVA: 0x0002273D File Offset: 0x0002093D
		public void SendWeeklyTournamentClaimOnDataCorruptedEvent()
		{
		}

		// Token: 0x06006A19 RID: 27161 RVA: 0x0002273F File Offset: 0x0002093F
		public void SendJetpackRaceJoinedEvent()
		{
		}

		// Token: 0x06006A1A RID: 27162 RVA: 0x00022741 File Offset: 0x00020941
		public void SendJetpackRaceImpression(JetpackRaceImpressionSource jetpackRaceImpressionSource)
		{
		}

		// Token: 0x06006A1B RID: 27163 RVA: 0x00022743 File Offset: 0x00020943
		public void SendJetpackRaceInfoImpression()
		{
		}

		// Token: 0x06006A1C RID: 27164 RVA: 0x00022745 File Offset: 0x00020945
		public void SendJetpackRaceLost()
		{
		}

		// Token: 0x06006A1D RID: 27165 RVA: 0x00022747 File Offset: 0x00020947
		public void SendJetpackRaceWon()
		{
		}

		// Token: 0x06006A1E RID: 27166 RVA: 0x00022749 File Offset: 0x00020949
		public void SendJetpackRaceWithStageJoinedEvent()
		{
		}

		// Token: 0x06006A1F RID: 27167 RVA: 0x0002274B File Offset: 0x0002094B
		public void SendJetpackRaceWithStageImpression(JetpackRaceWithStageImpressionSource jetpackRaceImpressionSource)
		{
		}

		// Token: 0x06006A20 RID: 27168 RVA: 0x0002274D File Offset: 0x0002094D
		public void SendJetpackRaceWithStageInfoImpression()
		{
		}

		// Token: 0x06006A21 RID: 27169 RVA: 0x0002274F File Offset: 0x0002094F
		public void SendJetpackRaceWithStageLost()
		{
		}

		// Token: 0x06006A22 RID: 27170 RVA: 0x00022751 File Offset: 0x00020951
		public void SendJetpackRaceWithStageWon()
		{
		}

		// Token: 0x06006A23 RID: 27171 RVA: 0x00022753 File Offset: 0x00020953
		public void SendSkyJumpJoinedEvent()
		{
		}

		// Token: 0x06006A24 RID: 27172 RVA: 0x00022755 File Offset: 0x00020955
		public void SendSkyJumpImpression(SkyJumpImpressionSource impressionSource)
		{
		}

		// Token: 0x06006A25 RID: 27173 RVA: 0x00022757 File Offset: 0x00020957
		public void SendSkyJumpJoinImpression(SkyJumpImpressionSource impressionSource)
		{
		}

		// Token: 0x06006A26 RID: 27174 RVA: 0x00022759 File Offset: 0x00020959
		public void SendSkyJumpWaitImpression()
		{
		}

		// Token: 0x06006A27 RID: 27175 RVA: 0x0002275B File Offset: 0x0002095B
		public void SendSkyJumpInfoImpression()
		{
		}

		// Token: 0x06006A28 RID: 27176 RVA: 0x0002275D File Offset: 0x0002095D
		public void SendSkyJumpLost()
		{
		}

		// Token: 0x06006A29 RID: 27177 RVA: 0x0002275F File Offset: 0x0002095F
		public void SendSkyJumpWon()
		{
		}

		// Token: 0x06006A2A RID: 27178 RVA: 0x00022761 File Offset: 0x00020961
		public void SendSkyJumpWithStageJoinedEvent()
		{
		}

		// Token: 0x06006A2B RID: 27179 RVA: 0x00022763 File Offset: 0x00020963
		public void SendSkyJumpWithStageImpression(SkyJumpWithStageImpressionSource impressionSource)
		{
		}

		// Token: 0x06006A2C RID: 27180 RVA: 0x00022765 File Offset: 0x00020965
		public void SendSkyJumpWithStageJoinImpression(SkyJumpWithStageImpressionSource impressionSource)
		{
		}

		// Token: 0x06006A2D RID: 27181 RVA: 0x00022767 File Offset: 0x00020967
		public void SendSkyJumpWithStageWaitImpression()
		{
		}

		// Token: 0x06006A2E RID: 27182 RVA: 0x00022769 File Offset: 0x00020969
		public void SendSkyJumpWithStageInfoImpression()
		{
		}

		// Token: 0x06006A2F RID: 27183 RVA: 0x0002276B File Offset: 0x0002096B
		public void SendSkyJumpWithStageWon()
		{
		}

		// Token: 0x06006A30 RID: 27184 RVA: 0x0002276D File Offset: 0x0002096D
		public void SendSkyJumpWithStageLost()
		{
		}

		// Token: 0x06006A31 RID: 27185 RVA: 0x0002276F File Offset: 0x0002096F
		public void SendEndlessPortalStartedStat()
		{
		}

		// Token: 0x06006A32 RID: 27186 RVA: 0x00022771 File Offset: 0x00020971
		public void SendEndlessPortalPopupImpressionStat(EndlessPortalPopupImpressionSource impressionSource)
		{
		}

		// Token: 0x06006A33 RID: 27187 RVA: 0x00022773 File Offset: 0x00020973
		public void SendEndlessPortalClaimStat()
		{
		}

		// Token: 0x06006A34 RID: 27188 RVA: 0x00022775 File Offset: 0x00020975
		public void SendEndlessPortalClaimedWithFallback(string productId)
		{
		}

		// Token: 0x06006A35 RID: 27189 RVA: 0x00022777 File Offset: 0x00020977
		private static void AddRewardAmount(List<RewardModel> rewardModels, Event eventToSend)
		{
		}

		// Token: 0x06006A36 RID: 27190 RVA: 0x00022779 File Offset: 0x00020979
		public void SendEndlessPortalPurchaseStat(IAPModel iapModel)
		{
		}

		// Token: 0x06006A37 RID: 27191 RVA: 0x0002277B File Offset: 0x0002097B
		public void SendLevelDurationEvent(int finishStatus, LevelEndType levelEndType, long levelStartTimeStamp, long levelEndTimeStamp, float averageMoveDuration, float firstMoveDuration)
		{
		}

		// Token: 0x06006A38 RID: 27192 RVA: 0x0002277D File Offset: 0x0002097D
		public void SendSpecialOfferPopupImpressionStat(SpecialOfferPopupImpressionSource impressionSource)
		{
		}

		// Token: 0x06006A39 RID: 27193 RVA: 0x0002277F File Offset: 0x0002097F
		public void SendSpecialOfferPurchasedStat(IAPModel iapModel)
		{
		}

		// Token: 0x06006A3A RID: 27194 RVA: 0x00022781 File Offset: 0x00020981
		public void SendSpecialOfferFallBackRewardsStat()
		{
		}

		// Token: 0x06006A3B RID: 27195 RVA: 0x00022783 File Offset: 0x00020983
		public void SendNotRequestedIAPStat(string productId)
		{
		}

		// Token: 0x06006A3C RID: 27196 RVA: 0x00022785 File Offset: 0x00020985
		public void SendWrongSpecialOfferDataStat()
		{
		}

		// Token: 0x06006A3D RID: 27197 RVA: 0x00022787 File Offset: 0x00020987
		public void SendMagicBottlePopUpImpression(MagicBottlePopUpImpressionSource impressionSource)
		{
		}

		// Token: 0x06006A3E RID: 27198 RVA: 0x00022789 File Offset: 0x00020989
		public void SendMagicBottleInfoPopUpImpression(MagicBottleInfoPopUpImpressionSource impressionSource)
		{
		}

		// Token: 0x06006A3F RID: 27199 RVA: 0x0002278B File Offset: 0x0002098B
		public void SendMagicBottleClaim()
		{
		}

		// Token: 0x06006A40 RID: 27200 RVA: 0x0002278D File Offset: 0x0002098D
		public void SendMagicBottleLost()
		{
		}

		// Token: 0x06006A41 RID: 27201 RVA: 0x0002278F File Offset: 0x0002098F
		public void SendWelcomeBackClaimStat(string welcomeBackId, List<RewardModel> rewardModels)
		{
		}

		// Token: 0x06006A42 RID: 27202 RVA: 0x00022791 File Offset: 0x00020991
		public void SendPawTouchOfferContainerImpressionStat(PawTouchOfferPackage offerPackage)
		{
		}

		// Token: 0x06006A43 RID: 27203 RVA: 0x00022793 File Offset: 0x00020993
		public void SendPawTouchOfferContainerFirstImpressionStat(PawTouchOfferPackage offerPackage)
		{
		}

		// Token: 0x06006A44 RID: 27204 RVA: 0x00022795 File Offset: 0x00020995
		public void SendPawTouchOfferPurchasedStat(PawTouchOfferPackage offerPackage)
		{
		}

		// Token: 0x06006A45 RID: 27205 RVA: 0x00022797 File Offset: 0x00020997
		public void SendPawTouchOfferFallBackRewardsStat()
		{
		}

		// Token: 0x06006A46 RID: 27206 RVA: 0x00022799 File Offset: 0x00020999
		public void SendCompensationClaimStat(string compensationId, List<RewardModel> rewardModels)
		{
		}

		// Token: 0x06006A47 RID: 27207 RVA: 0x0002279B File Offset: 0x0002099B
		public void SendTimeSpentInOperationStat(string operationName, double timeSpentInSeconds)
		{
		}

		// Token: 0x06006A48 RID: 27208 RVA: 0x0002279D File Offset: 0x0002099D
		public void SendNetworkInfoStat((List<string> connectionTypes, int downloadBandwith, int uploadBandwith) networkInfo)
		{
		}

		// Token: 0x06006A49 RID: 27209 RVA: 0x0002279F File Offset: 0x0002099F
		public void SendNewBlockerIntroducedStat(int blockerId)
		{
		}

		// Token: 0x06006A4A RID: 27210 RVA: 0x000227A1 File Offset: 0x000209A1
		public void SendBatteryInfoStat(BatteryStatus batteryStatus, float batterLevel)
		{
		}

		// Token: 0x06006A4B RID: 27211 RVA: 0x000227A3 File Offset: 0x000209A3
		public void SendJourneyPosterSelected(string oldPosterId, string selectedPosterId)
		{
		}

		// Token: 0x06006A4C RID: 27212 RVA: 0x000227A5 File Offset: 0x000209A5
		public void SendJourneyRewardGiven(int level, string currentPosterId, List<RewardModel> rewards)
		{
		}

		// Token: 0x06006A4D RID: 27213 RVA: 0x000227A7 File Offset: 0x000209A7
		public void SendJourneyOpened()
		{
		}

		// Token: 0x06006A4E RID: 27214 RVA: 0x000227A9 File Offset: 0x000209A9
		public void SendLeaguePosterSelected(int source)
		{
		}

		// Token: 0x06006A4F RID: 27215 RVA: 0x000227AB File Offset: 0x000209AB
		public void SendJourneyPosterUnlocked(int level, string unlockedPosterId)
		{
		}

		// Token: 0x06006A50 RID: 27216 RVA: 0x000227AD File Offset: 0x000209AD
		public void SendApplicationSceneToHomeSceneStartedEvent()
		{
		}

		// Token: 0x06006A51 RID: 27217 RVA: 0x000227AF File Offset: 0x000209AF
		public void SendBoostrapApplicationContextStartedEvent()
		{
		}

		// Token: 0x06006A52 RID: 27218 RVA: 0x000227B1 File Offset: 0x000209B1
		public void SendAdServiceInitializedEvent()
		{
		}

		// Token: 0x06006A53 RID: 27219 RVA: 0x000227B3 File Offset: 0x000209B3
		public void SendNotificationsInitializedEvent()
		{
		}

		// Token: 0x06006A54 RID: 27220 RVA: 0x000227B5 File Offset: 0x000209B5
		public void SendMagicStreakGaeStartedEvent()
		{
		}

		// Token: 0x06006A55 RID: 27221 RVA: 0x000227B7 File Offset: 0x000209B7
		public void SendMagicStreakGaePopupImpressionEvent()
		{
		}

		// Token: 0x06006A56 RID: 27222 RVA: 0x000227B9 File Offset: 0x000209B9
		public void SendMagicStreakGaeInfoImpressionEvent()
		{
		}

		// Token: 0x06006A57 RID: 27223 RVA: 0x000227BB File Offset: 0x000209BB
		public void SendMagicStreakGaeHatCollectedEvent(string levelId)
		{
		}

		// Token: 0x06006A58 RID: 27224 RVA: 0x000227BD File Offset: 0x000209BD
		public void SendMagicStreakGaeRewardCompletedEvent(int totalCompletedStepCount, string rewardAsString)
		{
		}

		// Token: 0x06006A59 RID: 27225 RVA: 0x000227BF File Offset: 0x000209BF
		public void SendMagicStreakGaeFinishedEvent()
		{
		}

		// Token: 0x06006A5A RID: 27226 RVA: 0x000227C1 File Offset: 0x000209C1
		public void SendMagicStreakGaeCompletedEvent()
		{
		}

		// Token: 0x06006A5B RID: 27227 RVA: 0x000227C3 File Offset: 0x000209C3
		public void SendJourneyPosterTimeTracking(Dictionary<string, string> posterData)
		{
		}

		// Token: 0x06006A5C RID: 27228 RVA: 0x000227C5 File Offset: 0x000209C5
		public void SendChampionsLeagueStartEvent()
		{
		}

		// Token: 0x06006A5D RID: 27229 RVA: 0x000227C7 File Offset: 0x000209C7
		public void SendChampionsLeaguePreJoinPopUpImpression()
		{
		}

		// Token: 0x06006A5E RID: 27230 RVA: 0x000227C9 File Offset: 0x000209C9
		public void SendChampionsLeagueJoined()
		{
		}

		// Token: 0x06006A5F RID: 27231 RVA: 0x000227CB File Offset: 0x000209CB
		public void SendChampionsLeagueLeaderboardImpression()
		{
		}

		// Token: 0x06006A60 RID: 27232 RVA: 0x000227CD File Offset: 0x000209CD
		public void SendChampionsLeagueFinished(string tournamentId, int elo, int rank, int score, int promotionInfo)
		{
		}

		// Token: 0x06006A61 RID: 27233 RVA: 0x000227CF File Offset: 0x000209CF
		public void SendMagicLabStartedEvent()
		{
		}

		// Token: 0x06006A62 RID: 27234 RVA: 0x000227D1 File Offset: 0x000209D1
		public void SendMagicLabInfoImpressionEvent()
		{
		}

		// Token: 0x06006A63 RID: 27235 RVA: 0x000227D3 File Offset: 0x000209D3
		public void SendMagicLabTaskCompleted(int currentStageId, int stageIdOfCompletedTask, MagicLabTaskType taskType)
		{
		}

		// Token: 0x06006A64 RID: 27236 RVA: 0x000227D5 File Offset: 0x000209D5
		public void SendMagicLabStageCompleted(int stageId)
		{
		}

		// Token: 0x06006A65 RID: 27237 RVA: 0x000227D7 File Offset: 0x000209D7
		public void SendMagicLabStageClaimedEvent(int stageId)
		{
		}

		// Token: 0x06006A66 RID: 27238 RVA: 0x000227D9 File Offset: 0x000209D9
		public void SendMagicLabCompletedEvent()
		{
		}

		// Token: 0x06006A67 RID: 27239 RVA: 0x000227DB File Offset: 0x000209DB
		public void SendMagicLabFinishedEvent()
		{
		}

		// Token: 0x06006A68 RID: 27240 RVA: 0x000227DD File Offset: 0x000209DD
		public void SendNoAdsOfferImpressionStat()
		{
		}

		// Token: 0x06006A69 RID: 27241 RVA: 0x000227DF File Offset: 0x000209DF
		public void SendNoAdsOfferPurchasedStat(IAPModel iapModel)
		{
		}

		// Token: 0x06006A6A RID: 27242 RVA: 0x000227E1 File Offset: 0x000209E1
		public void SendAdjustAttributionEvent(AdjustAttributionModel adjustAttributionModel, string adid)
		{
		}

		// Token: 0x06006A6B RID: 27243 RVA: 0x000227E3 File Offset: 0x000209E3
		public void SendChooseOnePopUpImpressionEvent(ChooseOneSpecialOfferPopupImpressionSource impressionSource)
		{
		}

		// Token: 0x06006A6C RID: 27244 RVA: 0x000227E5 File Offset: 0x000209E5
		public void SendChooseOnePurchasedEvent(IAPModel iapModel, int packageId, IAPConfigModel iapConfigModel)
		{
		}

		// Token: 0x06006A6D RID: 27245 RVA: 0x000227E7 File Offset: 0x000209E7
		public void SendWrongChooseOneSpecialOfferDataStat()
		{
		}

		// Token: 0x06006A6E RID: 27246 RVA: 0x000227E9 File Offset: 0x000209E9
		public void SendDailyRewardStartedEvent()
		{
		}

		// Token: 0x06006A6F RID: 27247 RVA: 0x000227EB File Offset: 0x000209EB
		public void SendDailyRewardPopupImpressionEvent(DailyRewardPopUpImpressionSource source)
		{
		}

		// Token: 0x06006A70 RID: 27248 RVA: 0x000227ED File Offset: 0x000209ED
		public void SendDailyRewardClaimedEvent(RewardModel claimedReward, DailyRewardPopUpImpressionSource source)
		{
		}

		// Token: 0x06006A71 RID: 27249 RVA: 0x000227EF File Offset: 0x000209EF
		public void SendAppFocusLostEvent()
		{
		}

		// Token: 0x06006A72 RID: 27250 RVA: 0x000227F1 File Offset: 0x000209F1
		public void SendBootstrapHomeContextStartedEvent()
		{
		}

		// Token: 0x06006A73 RID: 27251 RVA: 0x000227F3 File Offset: 0x000209F3
		public void SendSdkInitCompletedEvent()
		{
		}

		// Token: 0x06006A74 RID: 27252 RVA: 0x000227F5 File Offset: 0x000209F5
		public void SendForceNamePopupImpressionEvent()
		{
		}

		// Token: 0x06006A75 RID: 27253 RVA: 0x000227F7 File Offset: 0x000209F7
		public void SendForceNameChangedEvent(string oldName, string newName)
		{
		}

		// Token: 0x06006A76 RID: 27254 RVA: 0x000227F9 File Offset: 0x000209F9
		public void SendForceProfileImageChangedEvent(string name, string profilePicture)
		{
		}

		// Token: 0x06006A77 RID: 27255 RVA: 0x000227FB File Offset: 0x000209FB
		public void SendTermsAndConditionsAskedEvent()
		{
		}

		// Token: 0x06006A78 RID: 27256 RVA: 0x000227FD File Offset: 0x000209FD
		public void SendTermsAndConditionsAcceptedEvent()
		{
		}

		// Token: 0x06006A79 RID: 27257 RVA: 0x000227FF File Offset: 0x000209FF
		public void SendUmpTimeOutEvent()
		{
		}

		// Token: 0x06006A7A RID: 27258 RVA: 0x00022801 File Offset: 0x00020A01
		public void SendUmpInitializationSkipped(string getConsentInfoAsStr)
		{
		}

		// Token: 0x06006A7B RID: 27259 RVA: 0x00022803 File Offset: 0x00020A03
		public void SendUmpConsentGatheredEvent(ConsentStatus consentStatus)
		{
		}

		// Token: 0x06006A7C RID: 27260 RVA: 0x00022805 File Offset: 0x00020A05
		public void SendUmpConsentAlreadyGatheredEvent(ConsentStatus consentStatus)
		{
		}

		// Token: 0x06006A7D RID: 27261 RVA: 0x00022807 File Offset: 0x00020A07
		public void SendUmpStartEvent()
		{
		}

		// Token: 0x06006A7E RID: 27262 RVA: 0x00022809 File Offset: 0x00020A09
		public void SendIdfaRequestStartEvent()
		{
		}

		// Token: 0x06006A7F RID: 27263 RVA: 0x0002280B File Offset: 0x00020A0B
		public void SendIdfaRequestEndEvent()
		{
		}

		// Token: 0x06006A80 RID: 27264 RVA: 0x0002280D File Offset: 0x00020A0D
		public void SendStartedAdServiceInitialization()
		{
		}

		// Token: 0x06006A81 RID: 27265 RVA: 0x0002280F File Offset: 0x00020A0F
		public void SendEndAdServiceInitialization()
		{
		}

		// Token: 0x06006A82 RID: 27266 RVA: 0x00022811 File Offset: 0x00020A11
		public void SendPersistentSeedLoadFailedEvent(string fileName)
		{
		}

		// Token: 0x06006A83 RID: 27267 RVA: 0x00022813 File Offset: 0x00020A13
		public void SendPersistentSeedParseFailedEvent(string fileName)
		{
		}

		// Token: 0x06006A84 RID: 27268 RVA: 0x00022815 File Offset: 0x00020A15
		public void SendWatchAndWinPopupImpressionEvent(WatchAndWinPopupImpressionSource impressionSource)
		{
		}

		// Token: 0x06006A85 RID: 27269 RVA: 0x00022817 File Offset: 0x00020A17
		public void SendWatchAndWinAdImpressionEvent(int adId)
		{
		}

		// Token: 0x06006A86 RID: 27270 RVA: 0x00022819 File Offset: 0x00020A19
		public void SendSnitchPopUpImpression(SnitchJoinPopUpImpressionSource impressionSource)
		{
		}

		// Token: 0x06006A87 RID: 27271 RVA: 0x0002281B File Offset: 0x00020A1B
		public void SendSnitchInfoPopUpImpression(SnitchInfoPopUpImpressionSource impressionSource)
		{
		}

		// Token: 0x06006A88 RID: 27272 RVA: 0x0002281D File Offset: 0x00020A1D
		public void SendSnitchActivationPopUpImpression()
		{
		}

		// Token: 0x06006A89 RID: 27273 RVA: 0x0002281F File Offset: 0x00020A1F
		public void SendSnitchClaim()
		{
		}

		// Token: 0x06006A8A RID: 27274 RVA: 0x00022821 File Offset: 0x00020A21
		public void SendSnitchLost()
		{
		}

		// Token: 0x06006A8B RID: 27275 RVA: 0x00022823 File Offset: 0x00020A23
		public void SendTeamCreated()
		{
		}

		// Token: 0x06006A8C RID: 27276 RVA: 0x00022825 File Offset: 0x00020A25
		public void SendTeamChanged()
		{
		}

		// Token: 0x06006A8D RID: 27277 RVA: 0x00022827 File Offset: 0x00020A27
		public void SendTeamLeft()
		{
		}

		// Token: 0x06006A8E RID: 27278 RVA: 0x00022829 File Offset: 0x00020A29
		public void SendTeamMemberKicked()
		{
		}

		// Token: 0x06006A8F RID: 27279 RVA: 0x0002282B File Offset: 0x00020A2B
		public void SendTeamHelpRequested()
		{
		}

		// Token: 0x06006A90 RID: 27280 RVA: 0x0002282D File Offset: 0x00020A2D
		public void SendTeamHelpMade()
		{
		}

		// Token: 0x06006A91 RID: 27281 RVA: 0x0002282F File Offset: 0x00020A2F
		public void SendTeamsUnlocked()
		{
		}

		// Token: 0x06006A92 RID: 27282 RVA: 0x00022831 File Offset: 0x00020A31
		public void SendUserJoinedTeams()
		{
		}

		// Token: 0x06006A93 RID: 27283 RVA: 0x00022833 File Offset: 0x00020A33
		public void SendUserJoinedTeam()
		{
		}

		// Token: 0x06006A94 RID: 27284 RVA: 0x00022835 File Offset: 0x00020A35
		public void SendUserTeamInfo()
		{
		}

		// Token: 0x06006A95 RID: 27285 RVA: 0x00022837 File Offset: 0x00020A37
		public void SendTeamsMessageSent(int messageType)
		{
		}

		// Token: 0x06006A96 RID: 27286 RVA: 0x00022839 File Offset: 0x00020A39
		public void SendClickedFreeLivesButton()
		{
		}

		// Token: 0x06006A97 RID: 27287 RVA: 0x0002283B File Offset: 0x00020A3B
		public void SendFreeLivesPopupOpened()
		{
		}

		// Token: 0x06006A98 RID: 27288 RVA: 0x0002283D File Offset: 0x00020A3D
		public void SendFreeLifeClaimedEvent()
		{
		}

		// Token: 0x06006A99 RID: 27289 RVA: 0x0002283F File Offset: 0x00020A3F
		public void SendUserProfileOpened(int source)
		{
		}

		// Token: 0x06006A9A RID: 27290 RVA: 0x00022841 File Offset: 0x00020A41
		public void SendCardRequested()
		{
		}

		// Token: 0x06006A9B RID: 27291 RVA: 0x00022843 File Offset: 0x00020A43
		public void SendCardSent()
		{
		}

		// Token: 0x06006A9C RID: 27292 RVA: 0x00022845 File Offset: 0x00020A45
		public void SendCollectionStarted()
		{
		}

		// Token: 0x06006A9D RID: 27293 RVA: 0x00022847 File Offset: 0x00020A47
		public void SendCollectionPageImpression()
		{
		}

		// Token: 0x06006A9E RID: 27294 RVA: 0x00022849 File Offset: 0x00020A49
		public void SendCollectionThemeCompleted(CollectionThemeData themeData)
		{
		}

		// Token: 0x06006A9F RID: 27295 RVA: 0x0002284B File Offset: 0x00020A4B
		public void SendCollectionCompleted()
		{
		}

		// Token: 0x06006AA0 RID: 27296 RVA: 0x0002284D File Offset: 0x00020A4D
		public void SendStarChestOpened(int openedPackId)
		{
		}

		// Token: 0x06006AA1 RID: 27297 RVA: 0x0002284F File Offset: 0x00020A4F
		public void SendTokenSelected(string tokenId)
		{
		}

		// Token: 0x06006AA2 RID: 27298 RVA: 0x00022851 File Offset: 0x00020A51
		public void SendCardReceived(int cardCount, int packType, CurrencyEarnReason source)
		{
		}

		// Token: 0x06006AA3 RID: 27299 RVA: 0x00022853 File Offset: 0x00020A53
		public void SendCardSent(CurrencyEarnReason source)
		{
		}

		// Token: 0x06006AA4 RID: 27300 RVA: 0x00022855 File Offset: 0x00020A55
		public void SendTreasureDrillPurchasedStat()
		{
		}

		// Token: 0x06006AA5 RID: 27301 RVA: 0x00022857 File Offset: 0x00020A57
		public void SendTreasureDrillImpressionEvent()
		{
		}

		// Token: 0x06006AA6 RID: 27302 RVA: 0x00022859 File Offset: 0x00020A59
		public void SendTreasureDrillTaskCompletedStat(int taskId)
		{
		}

		// Token: 0x06006AA7 RID: 27303 RVA: 0x0002285B File Offset: 0x00020A5B
		public void SendTreasureDrillStartedStat()
		{
		}

		// Token: 0x06006AA8 RID: 27304 RVA: 0x0002285D File Offset: 0x00020A5D
		public void SendTreasureDrillFinishedStat()
		{
		}

		// Token: 0x06006AA9 RID: 27305 RVA: 0x0002285F File Offset: 0x00020A5F
		public void SendTreasureDrillPurchasedFallback()
		{
		}

		// Token: 0x06006AAA RID: 27306 RVA: 0x00022861 File Offset: 0x00020A61
		public void SendMagicPassStarted()
		{
		}

		// Token: 0x06006AAB RID: 27307 RVA: 0x00022863 File Offset: 0x00020A63
		public void SendMagicPassPopUpImpression(MagicPassPopUpImpressionSource impressionSource)
		{
		}

		// Token: 0x06006AAC RID: 27308 RVA: 0x00022865 File Offset: 0x00020A65
		public void SendMagicPassInfoPopUpImpression(MagicPassInfoPopUpImpressionSource impressionSource)
		{
		}

		// Token: 0x06006AAD RID: 27309 RVA: 0x00022867 File Offset: 0x00020A67
		public void SendMagicPassPurchasePopUpImpression(MagicPassActivationSource impressionSource)
		{
		}

		// Token: 0x06006AAE RID: 27310 RVA: 0x00022869 File Offset: 0x00020A69
		public void SendMagicPassPurchasedEvent(MagicPassActivationSource source)
		{
		}

		// Token: 0x06006AAF RID: 27311 RVA: 0x0002286B File Offset: 0x00020A6B
		public void SendMagicPassStepRewardClaimed(int step, bool isFree, RewardModel rewardModel)
		{
		}

		// Token: 0x06006AB0 RID: 27312 RVA: 0x0002286D File Offset: 0x00020A6D
		public void SendMagicPassStepCompleted(int step)
		{
		}

		// Token: 0x06006AB1 RID: 27313 RVA: 0x0002286F File Offset: 0x00020A6F
		public void SendMagicPassVaultActivated()
		{
		}

		// Token: 0x06006AB2 RID: 27314 RVA: 0x00022871 File Offset: 0x00020A71
		public void SendMagicPassVaultCompleted()
		{
		}

		// Token: 0x06006AB3 RID: 27315 RVA: 0x00022873 File Offset: 0x00020A73
		public void SendMagicPassFinished()
		{
		}

		// Token: 0x06006AB4 RID: 27316 RVA: 0x00022875 File Offset: 0x00020A75
		public void SendMagicPassTeamsGiftClaimed()
		{
		}

		// Token: 0x06006AB5 RID: 27317 RVA: 0x00022877 File Offset: 0x00020A77
		public void SendMagicPassPurchasedFallback()
		{
		}

		// Token: 0x06006AB6 RID: 27318 RVA: 0x00022879 File Offset: 0x00020A79
		public void SendFrameSelected(string frameId)
		{
		}

		// Token: 0x06006AB7 RID: 27319 RVA: 0x0002287B File Offset: 0x00020A7B
		public void SendNameStyleSelected(string nameStyleId)
		{
		}

		// Token: 0x06006AB8 RID: 27320 RVA: 0x0002287D File Offset: 0x00020A7D
		public void SendDuckFestivalPopUpImpression(DuckFestivalPopUpImpressionSource impressionSource)
		{
		}

		// Token: 0x06006AB9 RID: 27321 RVA: 0x0002287F File Offset: 0x00020A7F
		public void SendDuckFestivalInfoImpression(DuckFestivalPopUpImpressionSource impressionSource)
		{
		}

		// Token: 0x06006ABA RID: 27322 RVA: 0x00022881 File Offset: 0x00020A81
		public void SendDuckFestivalStagePopUpImpression()
		{
		}

		// Token: 0x06006ABB RID: 27323 RVA: 0x00022883 File Offset: 0x00020A83
		public void SendDuckCollected(int collectedDuckAmount)
		{
		}

		// Token: 0x06006ABC RID: 27324 RVA: 0x00022885 File Offset: 0x00020A85
		public void SendDuckFestivalJoined()
		{
		}

		// Token: 0x06006ABD RID: 27325 RVA: 0x00022887 File Offset: 0x00020A87
		public void SendDuckFestivalLeaderboardImpression(DuckFestivalPopUpImpressionSource impressionSource)
		{
		}

		// Token: 0x06006ABE RID: 27326 RVA: 0x00022889 File Offset: 0x00020A89
		public void SendDuckFestivalStageCompleted(RewardModel rewardModel)
		{
		}

		// Token: 0x06006ABF RID: 27327 RVA: 0x0002288B File Offset: 0x00020A8B
		public void SendWheelOfFortuneStartedStat()
		{
		}

		// Token: 0x06006AC0 RID: 27328 RVA: 0x0002288D File Offset: 0x00020A8D
		public void SendWheelOfFortuneImpressionEvent()
		{
		}

		// Token: 0x06006AC1 RID: 27329 RVA: 0x0002288F File Offset: 0x00020A8F
		public void SendDuckFestivalFinished(DuckFestivalFinishEventParameters parameters)
		{
		}

		// Token: 0x06006AC2 RID: 27330 RVA: 0x00022891 File Offset: 0x00020A91
		public void SendPlayOnWithRewardedEvent(string source)
		{
		}

		// Token: 0x06006AC3 RID: 27331 RVA: 0x00022893 File Offset: 0x00020A93
		public void SendWheelOfFortuneSpinnedEvent()
		{
		}

		// Token: 0x06006AC4 RID: 27332 RVA: 0x00022895 File Offset: 0x00020A95
		public void SendWheelOfFortuneFinishedStat()
		{
		}

		// Token: 0x06006AC5 RID: 27333 RVA: 0x00022897 File Offset: 0x00020A97
		public void SendTeamArenaStarted()
		{
		}

		// Token: 0x06006AC6 RID: 27334 RVA: 0x00022899 File Offset: 0x00020A99
		public void SendTeamArenaJoinPopupSeen(bool showForced)
		{
		}

		// Token: 0x06006AC7 RID: 27335 RVA: 0x0002289B File Offset: 0x00020A9B
		public void SendTeamArenaEventPopupSeen(int directory)
		{
		}

		// Token: 0x06006AC8 RID: 27336 RVA: 0x0002289D File Offset: 0x00020A9D
		public void SendTeamArenaInfoPopupSeen(bool showForced)
		{
		}

		// Token: 0x06006AC9 RID: 27337 RVA: 0x0002289F File Offset: 0x00020A9F
		public void SendTeamArenaJoined()
		{
		}

		// Token: 0x06006ACA RID: 27338 RVA: 0x000228A1 File Offset: 0x00020AA1
		public void SendTeamArenaStepCompleted(int stepIndex)
		{
		}

		// Token: 0x06006ACB RID: 27339 RVA: 0x000228A3 File Offset: 0x00020AA3
		public void SendTeamArenaFinished(long previousElo, long currentElo, int teamRank, RewardModel teamReward, int rank, RewardModel contributionReward)
		{
		}

		// Token: 0x06006ACC RID: 27340 RVA: 0x000228A5 File Offset: 0x00020AA5
		public void SendMiniGameStarted()
		{
		}

		// Token: 0x06006ACD RID: 27341 RVA: 0x000228A7 File Offset: 0x00020AA7
		public void SendMiniGamePopUpImpression(MiniGamePopUpImpressionSource source)
		{
		}

		// Token: 0x06006ACE RID: 27342 RVA: 0x000228A9 File Offset: 0x00020AA9
		public void SendMiniGameInfoPopUpImpression(MiniGameInfoPopUpImpressionSource source)
		{
		}

		// Token: 0x06006ACF RID: 27343 RVA: 0x000228AB File Offset: 0x00020AAB
		public void SendMiniGameStepCompletedEvent(int completedStep, RewardModel rewardModel, int usedTridentCount)
		{
		}

		// Token: 0x06006AD0 RID: 27344 RVA: 0x000228AD File Offset: 0x00020AAD
		public void SendMiniGameFinished()
		{
		}

		// Token: 0x06006AD1 RID: 27345 RVA: 0x000228AF File Offset: 0x00020AAF
		public void SendTeamQuestStarted()
		{
		}

		// Token: 0x06006AD2 RID: 27346 RVA: 0x000228B1 File Offset: 0x00020AB1
		public void SendTeamQuestPopUpImpression(TeamQuestPopUpImpressionSource impressionSource)
		{
		}

		// Token: 0x06006AD3 RID: 27347 RVA: 0x000228B3 File Offset: 0x00020AB3
		public void SendTeamQuestJoinPopUpImpression(TeamQuestPopUpImpressionSource impressionSource)
		{
		}

		// Token: 0x06006AD4 RID: 27348 RVA: 0x000228B5 File Offset: 0x00020AB5
		public void SendTeamQuestInfoPopUpImpression(TeamQuestInfoPopupImpressionSource impressionSource)
		{
		}

		// Token: 0x06006AD5 RID: 27349 RVA: 0x000228B7 File Offset: 0x00020AB7
		public void SendTeamQuestRewardClaimed(int step, RewardModel rewardModel)
		{
		}

		// Token: 0x06006AD6 RID: 27350 RVA: 0x000228B9 File Offset: 0x00020AB9
		public void SendTeamQuestJoined()
		{
		}

		// Token: 0x06006AD7 RID: 27351 RVA: 0x000228BB File Offset: 0x00020ABB
		public void SendTeamQuestFinished()
		{
		}

		// Token: 0x06006AD8 RID: 27352 RVA: 0x000228BD File Offset: 0x00020ABD
		public void SendLevelReachTimeEvent(int levelIndex, DateTime firstOpenTime)
		{
		}

		// Token: 0x06006AD9 RID: 27353 RVA: 0x000228BF File Offset: 0x00020ABF
		public void SendRevenueEvent(double value, string currencyCode = "USD")
		{
		}

		// Token: 0x06006ADA RID: 27354 RVA: 0x000228C1 File Offset: 0x00020AC1
		public void SendFriendsInteractionEvent(string interactionType, string targetUserId, string source)
		{
		}

		// Token: 0x06006ADB RID: 27355 RVA: 0x000228C3 File Offset: 0x00020AC3
		public void SendFriendsImpressionEvent()
		{
		}

		// Token: 0x06006ADC RID: 27356 RVA: 0x000228C5 File Offset: 0x00020AC5
		public void SendShareDialogueOpenedEvent(string source)
		{
		}

		// Token: 0x06006ADD RID: 27357 RVA: 0x000228C7 File Offset: 0x00020AC7
		public void SendShareDialogueOpenedEvent()
		{
		}

		// Token: 0x06006ADE RID: 27358 RVA: 0x000228C9 File Offset: 0x00020AC9
		public void SendFriendInvitePopupImpression()
		{
		}

		// Token: 0x06006ADF RID: 27359 RVA: 0x000228CB File Offset: 0x00020ACB
		public void SendReferralMilestoneReachedEvent(string referrerId)
		{
		}

		// Token: 0x06006AE0 RID: 27360 RVA: 0x000228CD File Offset: 0x00020ACD
		public void SendReferralRegisteredEvent(string referrerId)
		{
		}

		// Token: 0x06006AE1 RID: 27361 RVA: 0x000228CF File Offset: 0x00020ACF
		public void SendFirebaseConfigFaultedEvent()
		{
		}

		// Token: 0x06006AE2 RID: 27362 RVA: 0x000228D1 File Offset: 0x00020AD1
		public void SendLeaderboardFaultedEvent()
		{
		}

		// Token: 0x04003D96 RID: 15766
		private static EventSender _instance;

		// Token: 0x04003D97 RID: 15767
		private List<IEventSender> _eventSenders;

		// Token: 0x04003D98 RID: 15768
		private FirebaseEventSender _firebaseEventSender;
	}
}
