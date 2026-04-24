using System;
using UnityEngine;

namespace Modules.Contexts.Application.ServerCommunication.Scripts
{
	// Token: 0x02000B65 RID: 2917
	[CreateAssetMenu(fileName = "BackendEnvironmentConfig", menuName = "Configs/BackendEnvironmentConfig")]
	public class BackendEnvironmentConfig : ScriptableObject
	{
		// Token: 0x170012D8 RID: 4824
		// (get) Token: 0x0600641B RID: 25627 RVA: 0x000208EA File Offset: 0x0001EAEA
		public BackendEnvironmentConfig.EnvironmentSettings CurrentSettings
		{
			get
			{
				return null;
			}
		}

		// Token: 0x04003A50 RID: 14928
		public BackendEnvironmentConfig.EnvironmentSettings testEnvironmentSettings;

		// Token: 0x04003A51 RID: 14929
		public BackendEnvironmentConfig.EnvironmentSettings productionEnvironmentSettings;

		// Token: 0x020011D6 RID: 4566
		[Serializable]
		public class EnvironmentSettings
		{
			// Token: 0x04005250 RID: 21072
			public string syncUrl;

			// Token: 0x04005251 RID: 21073
			public string loginUrl;

			// Token: 0x04005252 RID: 21074
			public string getDataUrl;

			// Token: 0x04005253 RID: 21075
			public string changeProfileUrl;

			// Token: 0x04005254 RID: 21076
			public string facebookLoginUrl;

			// Token: 0x04005255 RID: 21077
			public string appleLoginUrl;

			// Token: 0x04005256 RID: 21078
			public string streakLeaderboardGetUrl;

			// Token: 0x04005257 RID: 21079
			public string streakLeaderboardClaimUrl;

			// Token: 0x04005258 RID: 21080
			public string setStreakUrl;

			// Token: 0x04005259 RID: 21081
			public string deleteDataUrl;

			// Token: 0x0400525A RID: 21082
			public string putFileUrl;

			// Token: 0x0400525B RID: 21083
			public string ackForceFetchUrl;

			// Token: 0x0400525C RID: 21084
			public string leaderboardGetUrl;

			// Token: 0x0400525D RID: 21085
			public string getWeeklyLeaderboardUrl;

			// Token: 0x0400525E RID: 21086
			public string claimWeeklyLeaderboardUrl;

			// Token: 0x0400525F RID: 21087
			public string setWeeklyScoreUrl;

			// Token: 0x04005260 RID: 21088
			public string towerWinStreakEventInfoUrl;

			// Token: 0x04005261 RID: 21089
			public string grandConfigUrl;

			// Token: 0x04005262 RID: 21090
			public string magicStreakTournamentGetUrl;

			// Token: 0x04005263 RID: 21091
			public string magicStreakTournamentSetScoreUrl;

			// Token: 0x04005264 RID: 21092
			public string magicStreakTournamentClaimUrl;

			// Token: 0x04005265 RID: 21093
			public string jetpackRaceGetUrl;

			// Token: 0x04005266 RID: 21094
			public string jetpackRaceSetUrl;

			// Token: 0x04005267 RID: 21095
			public string jetpackRaceClaimUrl;

			// Token: 0x04005268 RID: 21096
			public string jetpackRaceJoinUrl;

			// Token: 0x04005269 RID: 21097
			public string jetpackRaceGetNextRaceFinishTimeUrl;

			// Token: 0x0400526A RID: 21098
			public string skyJumpGetUrl;

			// Token: 0x0400526B RID: 21099
			public string skyJumpSetUrl;

			// Token: 0x0400526C RID: 21100
			public string skyJumpClaimUrl;

			// Token: 0x0400526D RID: 21101
			public string skyJumpJoinUrl;

			// Token: 0x0400526E RID: 21102
			public string skyJumpGetNextTournamentStartTimeUrl;

			// Token: 0x0400526F RID: 21103
			public string skyJumpWithStageGetUrl;

			// Token: 0x04005270 RID: 21104
			public string skyJumpWithStageClaimUrl;

			// Token: 0x04005271 RID: 21105
			public string skyJumpWithStageJoinUrl;

			// Token: 0x04005272 RID: 21106
			public string skyJumpWithStageGetNextTournamentStartTimeUrl;

			// Token: 0x04005273 RID: 21107
			public string endlessPortalGetUrl;

			// Token: 0x04005274 RID: 21108
			public string endlessPortalClaimUrl;

			// Token: 0x04005275 RID: 21109
			public string grandDailyConfigUrl;

			// Token: 0x04005276 RID: 21110
			public string getTime;

			// Token: 0x04005277 RID: 21111
			public string specialOfferGetUrl;

			// Token: 0x04005278 RID: 21112
			public string specialOfferClaimUrl;

			// Token: 0x04005279 RID: 21113
			public string specialOfferAdaptiveGetUrl;

			// Token: 0x0400527A RID: 21114
			public string specialOfferAdaptiveClaimUrl;

			// Token: 0x0400527B RID: 21115
			public string getUserSegmentUrl;

			// Token: 0x0400527C RID: 21116
			public string userSegmentCheatUrl;

			// Token: 0x0400527D RID: 21117
			public string welcomeBackGetUrl;

			// Token: 0x0400527E RID: 21118
			public string welcomeBackClaimUrl;

			// Token: 0x0400527F RID: 21119
			public string pawTouchOfferGetUrl;

			// Token: 0x04005280 RID: 21120
			public string pawTouchOfferClaimUrl;

			// Token: 0x04005281 RID: 21121
			public string compensationGetUrl;

			// Token: 0x04005282 RID: 21122
			public string compensationClaimUrl;

			// Token: 0x04005283 RID: 21123
			public string magicStreakGaeUrl;

			// Token: 0x04005284 RID: 21124
			public string preJoinChampionsLeague;

			// Token: 0x04005285 RID: 21125
			public string getPreJoinLeague;

			// Token: 0x04005286 RID: 21126
			public string joinChampionsLeague;

			// Token: 0x04005287 RID: 21127
			public string getChampionsLeagueLeaderboard;

			// Token: 0x04005288 RID: 21128
			public string claimChampionsLeague;

			// Token: 0x04005289 RID: 21129
			public string getMagicLab;

			// Token: 0x0400528A RID: 21130
			public string getAdConfig;

			// Token: 0x0400528B RID: 21131
			public string inAppValidate;

			// Token: 0x0400528C RID: 21132
			public string preJoinDuckFestival;

			// Token: 0x0400528D RID: 21133
			public string joinDuckFestival;

			// Token: 0x0400528E RID: 21134
			public string getDuckFestivalLeaderboard;

			// Token: 0x0400528F RID: 21135
			public string claimDuckFestival;

			// Token: 0x04005290 RID: 21136
			public string getGivenSeedsUrl;

			// Token: 0x04005291 RID: 21137
			public string noAdsOfferGetUrl;

			// Token: 0x04005292 RID: 21138
			public string jetpackRaceWithStageGetUrl;

			// Token: 0x04005293 RID: 21139
			public string jetpackRaceWithStageSetUrl;

			// Token: 0x04005294 RID: 21140
			public string jetpackRaceWithStageClaimUrl;

			// Token: 0x04005295 RID: 21141
			public string jetpackRaceWithStageJoinUrl;

			// Token: 0x04005296 RID: 21142
			public string jetpackRaceWithStageGetNextRaceFinishTimeUrl;

			// Token: 0x04005297 RID: 21143
			public string chooseOneSpecialOfferGetUrl;

			// Token: 0x04005298 RID: 21144
			public string chooseOneSpecialOfferClaimUrl;

			// Token: 0x04005299 RID: 21145
			public string treasureDrillGetUrl;

			// Token: 0x0400529A RID: 21146
			public string wheelOfFortuneGetUrl;

			// Token: 0x0400529B RID: 21147
			public string teamQuestGetUrl;

			// Token: 0x0400529C RID: 21148
			public string teamQuestJoinUrl;

			// Token: 0x0400529D RID: 21149
			public string teamQuestInfoUrl;

			// Token: 0x0400529E RID: 21150
			public string teamQuestClaimUrl;

			// Token: 0x0400529F RID: 21151
			public string dailyReward;

			// Token: 0x040052A0 RID: 21152
			public string watchAndWinGetUrl;

			// Token: 0x040052A1 RID: 21153
			public string sendEventUrl;

			// Token: 0x040052A2 RID: 21154
			public string sendImageUrl;

			// Token: 0x040052A3 RID: 21155
			public string sendPlayIntegrityTokenUrl;

			// Token: 0x040052A4 RID: 21156
			public string teamsChat;

			// Token: 0x040052A5 RID: 21157
			public string teamGetChatHistory;

			// Token: 0x040052A6 RID: 21158
			public string teamsGetUserSummary;

			// Token: 0x040052A7 RID: 21159
			public string teamsGetDetails;

			// Token: 0x040052A8 RID: 21160
			public string teamsCreate;

			// Token: 0x040052A9 RID: 21161
			public string teamsJoin;

			// Token: 0x040052AA RID: 21162
			public string teamsJoinRequest;

			// Token: 0x040052AB RID: 21163
			public string teamsSuggests;

			// Token: 0x040052AC RID: 21164
			public string teamsSearch;

			// Token: 0x040052AD RID: 21165
			public string teamsGetJoinRequests;

			// Token: 0x040052AE RID: 21166
			public string teamEdit;

			// Token: 0x040052AF RID: 21167
			public string teamReplyJoinRequest;

			// Token: 0x040052B0 RID: 21168
			public string teamKickMember;

			// Token: 0x040052B1 RID: 21169
			public string teamLeave;

			// Token: 0x040052B2 RID: 21170
			public string teamUpdateMemberRole;

			// Token: 0x040052B3 RID: 21171
			public string teamGetLives;

			// Token: 0x040052B4 RID: 21172
			public string teamClaimHelps;

			// Token: 0x040052B5 RID: 21173
			public string teamLeaderboard;

			// Token: 0x040052B6 RID: 21174
			public string changeTeam;

			// Token: 0x040052B7 RID: 21175
			public string getUserProfileUrl;

			// Token: 0x040052B8 RID: 21176
			public string collection;

			// Token: 0x040052B9 RID: 21177
			public string getCardHelps;

			// Token: 0x040052BA RID: 21178
			public string getBan;

			// Token: 0x040052BB RID: 21179
			public string magicPassGetUrl;

			// Token: 0x040052BC RID: 21180
			public string magicPassClaimUrl;

			// Token: 0x040052BD RID: 21181
			public string teamArenaJoin;

			// Token: 0x040052BE RID: 21182
			public string teamArenaLeaderboard;

			// Token: 0x040052BF RID: 21183
			public string teamArenaClaim;

			// Token: 0x040052C0 RID: 21184
			public string miniGameGetUrl;

			// Token: 0x040052C1 RID: 21185
			public string friendsSendRequest;

			// Token: 0x040052C2 RID: 21186
			public string friendsGetMyRequests;

			// Token: 0x040052C3 RID: 21187
			public string friendsGetMySentRequests;

			// Token: 0x040052C4 RID: 21188
			public string friendsAnswerRequest;

			// Token: 0x040052C5 RID: 21189
			public string friendsCancelRequest;

			// Token: 0x040052C6 RID: 21190
			public string friendsGetFriendList;

			// Token: 0x040052C7 RID: 21191
			public string friendsDelete;

			// Token: 0x040052C8 RID: 21192
			public string friendsAutoAddFbFriends;

			// Token: 0x040052C9 RID: 21193
			public string friendsGetSuggestions;

			// Token: 0x040052CA RID: 21194
			public string friendsDismissSuggestion;

			// Token: 0x040052CB RID: 21195
			public string friendsAutoAddFriend;

			// Token: 0x040052CC RID: 21196
			public string referralGetInviteLink;

			// Token: 0x040052CD RID: 21197
			public string referralGetMyInviteData;

			// Token: 0x040052CE RID: 21198
			public string referralConfirmMilestone;

			// Token: 0x040052CF RID: 21199
			public string referralClaimRewards;
		}
	}
}
