using System;
using Modules.Contexts.Application.Ads.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Contexts.Application.TrackingSystems.Scripts;
using Modules.Contexts.GamePlay.PlayOn.Scripts.PlayOnWithRewarded;
using Modules.Contexts.Home.BroomStreak.Scripts;
using Modules.Contexts.Home.ChampionsLeague;
using Modules.Contexts.Home.Collection.Scripts;
using Modules.Contexts.Home.Daily.Scripts;
using Modules.Contexts.Home.DailyReward.Scripts;
using Modules.Contexts.Home.DuckFestival.Scripts;
using Modules.Contexts.Home.Friends.Scripts;
using Modules.Contexts.Home.JetpackRace.Scripts;
using Modules.Contexts.Home.JetpackRaceWithStage.Scripts;
using Modules.Contexts.Home.Journey.Scripts;
using Modules.Contexts.Home.MagicBottle.Scripts;
using Modules.Contexts.Home.MagicLab.Scripts;
using Modules.Contexts.Home.MagicPass.Scripts;
using Modules.Contexts.Home.MagicStreakGAE.Scripts;
using Modules.Contexts.Home.MagicStreakTournament.Scripts;
using Modules.Contexts.Home.MiniGame.Scripts;
using Modules.Contexts.Home.Monetization.ChooseOneSpecialOffer.Scripts;
using Modules.Contexts.Home.Monetization.EndlessPortal.Scripts;
using Modules.Contexts.Home.Monetization.NoAdsOffer.Scripts;
using Modules.Contexts.Home.Monetization.PawTouchOffer.Scripts;
using Modules.Contexts.Home.Monetization.SpecialOffer.Scripts;
using Modules.Contexts.Home.Monetization.TreasureDrill.Scripts;
using Modules.Contexts.Home.Monetization.WatchAndWin.Scripts;
using Modules.Contexts.Home.RateUs.Scripts;
using Modules.Contexts.Home.SkyJump.Scripts;
using Modules.Contexts.Home.SkyJumpWithStage.Scripts;
using Modules.Contexts.Home.Snitch.Scripts;
using Modules.Contexts.Home.Store.Scripts;
using Modules.Contexts.Home.TeamArena;
using Modules.Contexts.Home.TeamQuest.Scripts;
using Modules.Contexts.Home.Teams.Scripts.UI;
using Modules.Contexts.Home.TowerWinStreak.Scripts;
using Modules.Contexts.Home.WeeklyTournament.Scripts;
using Modules.Contexts.Home.WheelOfFortune;
using Modules.Infrastructure.Social;

namespace Modules.Contexts.Application.FirebaseNS.Scripts
{
	// Token: 0x02000BE0 RID: 3040
	public class FirebaseRemoteConfigs
	{
		// Token: 0x170013BF RID: 5055
		// (get) Token: 0x060068DE RID: 26846 RVA: 0x00021F0A File Offset: 0x0002010A
		// (set) Token: 0x060068DF RID: 26847 RVA: 0x00021F12 File Offset: 0x00020112
		public RootLevelConfigModel RootLevelConfigModel { get; set; }

		// Token: 0x170013C0 RID: 5056
		// (get) Token: 0x060068E0 RID: 26848 RVA: 0x00021F1B File Offset: 0x0002011B
		// (set) Token: 0x060068E1 RID: 26849 RVA: 0x00021F23 File Offset: 0x00020123
		public StoreConfigModelV2 StoreConfigModelV2 { get; set; }

		// Token: 0x170013C1 RID: 5057
		// (get) Token: 0x060068E2 RID: 26850 RVA: 0x00021F2C File Offset: 0x0002012C
		// (set) Token: 0x060068E3 RID: 26851 RVA: 0x00021F34 File Offset: 0x00020134
		public NoAdsBundleFeatureFlag NoAdsBundleFeatureFlag { get; set; }

		// Token: 0x170013C2 RID: 5058
		// (get) Token: 0x060068E4 RID: 26852 RVA: 0x00021F3D File Offset: 0x0002013D
		// (set) Token: 0x060068E5 RID: 26853 RVA: 0x00021F45 File Offset: 0x00020145
		public GameEconomyModel GameEconomyModel { get; set; }

		// Token: 0x170013C3 RID: 5059
		// (get) Token: 0x060068E6 RID: 26854 RVA: 0x00021F4E File Offset: 0x0002014E
		// (set) Token: 0x060068E7 RID: 26855 RVA: 0x00021F56 File Offset: 0x00020156
		public WeeklyTournamentConfigModel WeeklyTournamentConfigModel { get; set; }

		// Token: 0x170013C4 RID: 5060
		// (get) Token: 0x060068E8 RID: 26856 RVA: 0x00021F5F File Offset: 0x0002015F
		// (set) Token: 0x060068E9 RID: 26857 RVA: 0x00021F67 File Offset: 0x00020167
		public ServerCommunicationModel ServerCommunicationModel { get; set; }

		// Token: 0x170013C5 RID: 5061
		// (get) Token: 0x060068EA RID: 26858 RVA: 0x00021F70 File Offset: 0x00020170
		// (set) Token: 0x060068EB RID: 26859 RVA: 0x00021F78 File Offset: 0x00020178
		public RateUsConfig RateUsConfig { get; set; }

		// Token: 0x170013C6 RID: 5062
		// (get) Token: 0x060068EC RID: 26860 RVA: 0x00021F81 File Offset: 0x00020181
		// (set) Token: 0x060068ED RID: 26861 RVA: 0x00021F89 File Offset: 0x00020189
		public AdjustStatConfigModel AdjustStatConfigModel { get; set; }

		// Token: 0x170013C7 RID: 5063
		// (get) Token: 0x060068EE RID: 26862 RVA: 0x00021F92 File Offset: 0x00020192
		// (set) Token: 0x060068EF RID: 26863 RVA: 0x00021F9A File Offset: 0x0002019A
		public AdConfigModel AdConfigModel { get; set; }

		// Token: 0x170013C8 RID: 5064
		// (get) Token: 0x060068F0 RID: 26864 RVA: 0x00021FA3 File Offset: 0x000201A3
		// (set) Token: 0x060068F1 RID: 26865 RVA: 0x00021FAB File Offset: 0x000201AB
		public TowerWinStreakConfigModel TowerWinStreakConfigModel { get; set; }

		// Token: 0x170013C9 RID: 5065
		// (get) Token: 0x060068F2 RID: 26866 RVA: 0x00021FB4 File Offset: 0x000201B4
		// (set) Token: 0x060068F3 RID: 26867 RVA: 0x00021FBC File Offset: 0x000201BC
		public BroomStreakConfigModel BroomStreakConfigModel { get; set; }

		// Token: 0x170013CA RID: 5066
		// (get) Token: 0x060068F4 RID: 26868 RVA: 0x00021FC5 File Offset: 0x000201C5
		// (set) Token: 0x060068F5 RID: 26869 RVA: 0x00021FCD File Offset: 0x000201CD
		public BELevelConfig BELevelConfig { get; set; }

		// Token: 0x170013CB RID: 5067
		// (get) Token: 0x060068F6 RID: 26870 RVA: 0x00021FD6 File Offset: 0x000201D6
		// (set) Token: 0x060068F7 RID: 26871 RVA: 0x00021FDE File Offset: 0x000201DE
		public BEDailyLevelConfig BEDailyLevelConfig { get; set; }

		// Token: 0x170013CC RID: 5068
		// (get) Token: 0x060068F8 RID: 26872 RVA: 0x00021FE7 File Offset: 0x000201E7
		// (set) Token: 0x060068F9 RID: 26873 RVA: 0x00021FEF File Offset: 0x000201EF
		public MagicStreakTournamentConfigModel MagicStreakTournamentConfigModel { get; set; }

		// Token: 0x170013CD RID: 5069
		// (get) Token: 0x060068FA RID: 26874 RVA: 0x00021FF8 File Offset: 0x000201F8
		// (set) Token: 0x060068FB RID: 26875 RVA: 0x00022000 File Offset: 0x00020200
		public JetpackRaceConfigModel JetpackRaceConfigModel { get; set; }

		// Token: 0x170013CE RID: 5070
		// (get) Token: 0x060068FC RID: 26876 RVA: 0x00022009 File Offset: 0x00020209
		// (set) Token: 0x060068FD RID: 26877 RVA: 0x00022011 File Offset: 0x00020211
		public SkyJumpConfigModel SkyJumpConfigModel { get; set; }

		// Token: 0x170013CF RID: 5071
		// (get) Token: 0x060068FE RID: 26878 RVA: 0x0002201A File Offset: 0x0002021A
		// (set) Token: 0x060068FF RID: 26879 RVA: 0x00022022 File Offset: 0x00020222
		public SkyJumpWithStageConfigModel SkyJumpWithStageConfigModel { get; set; }

		// Token: 0x170013D0 RID: 5072
		// (get) Token: 0x06006900 RID: 26880 RVA: 0x0002202B File Offset: 0x0002022B
		// (set) Token: 0x06006901 RID: 26881 RVA: 0x00022033 File Offset: 0x00020233
		public EndlessPortalV2ConfigModel EndlessPortalV2ConfigModel { get; set; }

		// Token: 0x170013D1 RID: 5073
		// (get) Token: 0x06006902 RID: 26882 RVA: 0x0002203C File Offset: 0x0002023C
		// (set) Token: 0x06006903 RID: 26883 RVA: 0x00022044 File Offset: 0x00020244
		public DailyConfigModel DailyConfigModel { get; set; }

		// Token: 0x170013D2 RID: 5074
		// (get) Token: 0x06006904 RID: 26884 RVA: 0x0002204D File Offset: 0x0002024D
		// (set) Token: 0x06006905 RID: 26885 RVA: 0x00022055 File Offset: 0x00020255
		public SpecialOfferConfigModel SpecialOfferConfigModel { get; set; }

		// Token: 0x170013D3 RID: 5075
		// (get) Token: 0x06006906 RID: 26886 RVA: 0x0002205E File Offset: 0x0002025E
		// (set) Token: 0x06006907 RID: 26887 RVA: 0x00022066 File Offset: 0x00020266
		public SpecialOfferConfigModel AdaptiveSpecialOfferConfigModel { get; set; }

		// Token: 0x170013D4 RID: 5076
		// (get) Token: 0x06006908 RID: 26888 RVA: 0x0002206F File Offset: 0x0002026F
		// (set) Token: 0x06006909 RID: 26889 RVA: 0x00022077 File Offset: 0x00020277
		public MagicBottleConfigModel MagicBottleConfigModel { get; set; }

		// Token: 0x170013D5 RID: 5077
		// (get) Token: 0x0600690A RID: 26890 RVA: 0x00022080 File Offset: 0x00020280
		// (set) Token: 0x0600690B RID: 26891 RVA: 0x00022088 File Offset: 0x00020288
		public PawTouchOfferConfig PawTouchOfferConfig { get; set; }

		// Token: 0x170013D6 RID: 5078
		// (get) Token: 0x0600690C RID: 26892 RVA: 0x00022091 File Offset: 0x00020291
		// (set) Token: 0x0600690D RID: 26893 RVA: 0x00022099 File Offset: 0x00020299
		public HttpConfig HttpConfig { get; set; }

		// Token: 0x170013D7 RID: 5079
		// (get) Token: 0x0600690E RID: 26894 RVA: 0x000220A2 File Offset: 0x000202A2
		// (set) Token: 0x0600690F RID: 26895 RVA: 0x000220AA File Offset: 0x000202AA
		public JourneyConfigModel JourneyConfigModel { get; set; }

		// Token: 0x170013D8 RID: 5080
		// (get) Token: 0x06006910 RID: 26896 RVA: 0x000220B3 File Offset: 0x000202B3
		// (set) Token: 0x06006911 RID: 26897 RVA: 0x000220BB File Offset: 0x000202BB
		public string ApplicationVersion { get; set; }

		// Token: 0x170013D9 RID: 5081
		// (get) Token: 0x06006912 RID: 26898 RVA: 0x000220C4 File Offset: 0x000202C4
		// (set) Token: 0x06006913 RID: 26899 RVA: 0x000220CC File Offset: 0x000202CC
		public MagicStreakGaeConfigModel MagicStreakGaeConfigModel { get; set; }

		// Token: 0x170013DA RID: 5082
		// (get) Token: 0x06006914 RID: 26900 RVA: 0x000220D5 File Offset: 0x000202D5
		// (set) Token: 0x06006915 RID: 26901 RVA: 0x000220DD File Offset: 0x000202DD
		public ChampionsLeagueConfigModel ChampionsLeagueConfigModel { get; set; }

		// Token: 0x170013DB RID: 5083
		// (get) Token: 0x06006916 RID: 26902 RVA: 0x000220E6 File Offset: 0x000202E6
		// (set) Token: 0x06006917 RID: 26903 RVA: 0x000220EE File Offset: 0x000202EE
		public MagicLabConfigModel MagicLabConfigModel { get; set; }

		// Token: 0x170013DC RID: 5084
		// (get) Token: 0x06006918 RID: 26904 RVA: 0x000220F7 File Offset: 0x000202F7
		// (set) Token: 0x06006919 RID: 26905 RVA: 0x000220FF File Offset: 0x000202FF
		public NoAdsOfferConfigModel NoAdsOfferConfigModel { get; set; }

		// Token: 0x170013DD RID: 5085
		// (get) Token: 0x0600691A RID: 26906 RVA: 0x00022108 File Offset: 0x00020308
		// (set) Token: 0x0600691B RID: 26907 RVA: 0x00022110 File Offset: 0x00020310
		public AdConfigModelFromBackend AdConfigModelFromBackend { get; set; }

		// Token: 0x170013DE RID: 5086
		// (get) Token: 0x0600691C RID: 26908 RVA: 0x00022119 File Offset: 0x00020319
		// (set) Token: 0x0600691D RID: 26909 RVA: 0x00022121 File Offset: 0x00020321
		public JetpackRaceWithStageConfigModel JetpackRaceWithStageConfigModel { get; set; }

		// Token: 0x170013DF RID: 5087
		// (get) Token: 0x0600691E RID: 26910 RVA: 0x0002212A File Offset: 0x0002032A
		// (set) Token: 0x0600691F RID: 26911 RVA: 0x00022132 File Offset: 0x00020332
		public ChooseOneSpecialOfferConfigModel ChooseOneSpecialOfferConfigModel { get; set; }

		// Token: 0x170013E0 RID: 5088
		// (get) Token: 0x06006920 RID: 26912 RVA: 0x0002213B File Offset: 0x0002033B
		// (set) Token: 0x06006921 RID: 26913 RVA: 0x00022143 File Offset: 0x00020343
		public TreasureDrillConfigModel TreasureDrillConfigModel { get; set; }

		// Token: 0x170013E1 RID: 5089
		// (get) Token: 0x06006922 RID: 26914 RVA: 0x0002214C File Offset: 0x0002034C
		// (set) Token: 0x06006923 RID: 26915 RVA: 0x00022154 File Offset: 0x00020354
		public WheelOfFortuneConfigModel WheelOfFortuneConfigModel { get; set; }

		// Token: 0x170013E2 RID: 5090
		// (get) Token: 0x06006924 RID: 26916 RVA: 0x0002215D File Offset: 0x0002035D
		// (set) Token: 0x06006925 RID: 26917 RVA: 0x00022165 File Offset: 0x00020365
		public DailyRewardConfigModel DailyRewardConfigModel { get; set; }

		// Token: 0x170013E3 RID: 5091
		// (get) Token: 0x06006926 RID: 26918 RVA: 0x0002216E File Offset: 0x0002036E
		// (set) Token: 0x06006927 RID: 26919 RVA: 0x00022176 File Offset: 0x00020376
		public DailyRewardConfigModelV2 DailyRewardConfigModelV2 { get; set; }

		// Token: 0x170013E4 RID: 5092
		// (get) Token: 0x06006928 RID: 26920 RVA: 0x0002217F File Offset: 0x0002037F
		// (set) Token: 0x06006929 RID: 26921 RVA: 0x00022187 File Offset: 0x00020387
		public WatchAndWinConfigModel WatchAndWinConfigModel { get; set; }

		// Token: 0x170013E5 RID: 5093
		// (get) Token: 0x0600692A RID: 26922 RVA: 0x00022190 File Offset: 0x00020390
		// (set) Token: 0x0600692B RID: 26923 RVA: 0x00022198 File Offset: 0x00020398
		public SnitchConfigModel SnitchConfigModel { get; set; }

		// Token: 0x170013E6 RID: 5094
		// (get) Token: 0x0600692C RID: 26924 RVA: 0x000221A1 File Offset: 0x000203A1
		// (set) Token: 0x0600692D RID: 26925 RVA: 0x000221A9 File Offset: 0x000203A9
		public TeamsConfigModel TeamsConfigModel { get; set; }

		// Token: 0x170013E7 RID: 5095
		// (get) Token: 0x0600692E RID: 26926 RVA: 0x000221B2 File Offset: 0x000203B2
		// (set) Token: 0x0600692F RID: 26927 RVA: 0x000221BA File Offset: 0x000203BA
		public CollectionConfigModel CollectionConfigModel { get; set; }

		// Token: 0x170013E8 RID: 5096
		// (get) Token: 0x06006930 RID: 26928 RVA: 0x000221C3 File Offset: 0x000203C3
		// (set) Token: 0x06006931 RID: 26929 RVA: 0x000221CB File Offset: 0x000203CB
		public AppUpdateConfigModel AppUpdateConfigModel { get; set; }

		// Token: 0x170013E9 RID: 5097
		// (get) Token: 0x06006932 RID: 26930 RVA: 0x000221D4 File Offset: 0x000203D4
		// (set) Token: 0x06006933 RID: 26931 RVA: 0x000221DC File Offset: 0x000203DC
		public MagicPassConfigModel MagicPassConfigModel { get; set; }

		// Token: 0x170013EA RID: 5098
		// (get) Token: 0x06006934 RID: 26932 RVA: 0x000221E5 File Offset: 0x000203E5
		// (set) Token: 0x06006935 RID: 26933 RVA: 0x000221ED File Offset: 0x000203ED
		public DuckFestivalConfigModel DuckFestivalConfigModel { get; set; }

		// Token: 0x170013EB RID: 5099
		// (get) Token: 0x06006936 RID: 26934 RVA: 0x000221F6 File Offset: 0x000203F6
		// (set) Token: 0x06006937 RID: 26935 RVA: 0x000221FE File Offset: 0x000203FE
		public TeamArenaConfigModel TeamArenaConfigModel { get; set; }

		// Token: 0x170013EC RID: 5100
		// (get) Token: 0x06006938 RID: 26936 RVA: 0x00022207 File Offset: 0x00020407
		// (set) Token: 0x06006939 RID: 26937 RVA: 0x0002220F File Offset: 0x0002040F
		public MiniGameConfigModel MiniGameConfigModel { get; set; }

		// Token: 0x170013ED RID: 5101
		// (get) Token: 0x0600693A RID: 26938 RVA: 0x00022218 File Offset: 0x00020418
		// (set) Token: 0x0600693B RID: 26939 RVA: 0x00022220 File Offset: 0x00020420
		public TeamQuestConfigModel TeamQuestConfigModel { get; set; }

		// Token: 0x170013EE RID: 5102
		// (get) Token: 0x0600693C RID: 26940 RVA: 0x00022229 File Offset: 0x00020429
		// (set) Token: 0x0600693D RID: 26941 RVA: 0x00022231 File Offset: 0x00020431
		public FriendsConfigModel FriendsConfigModel { get; set; }

		// Token: 0x170013EF RID: 5103
		// (get) Token: 0x0600693E RID: 26942 RVA: 0x0002223A File Offset: 0x0002043A
		// (set) Token: 0x0600693F RID: 26943 RVA: 0x00022242 File Offset: 0x00020442
		public ReferralConfigModel ReferralConfigModel { get; set; }

		// Token: 0x170013F0 RID: 5104
		// (get) Token: 0x06006940 RID: 26944 RVA: 0x0002224B File Offset: 0x0002044B
		// (set) Token: 0x06006941 RID: 26945 RVA: 0x00022253 File Offset: 0x00020453
		public PlayOnRewardedConfigModel PlayOnRewardedConfigModel { get; set; }
	}
}
