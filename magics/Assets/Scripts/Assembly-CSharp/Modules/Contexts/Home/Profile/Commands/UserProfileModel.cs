using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Profile.Commands
{
	// Token: 0x0200074B RID: 1867
	public class UserProfileModel
	{
		// Token: 0x17000A90 RID: 2704
		// (get) Token: 0x06003A87 RID: 14983 RVA: 0x00013460 File Offset: 0x00011660
		// (set) Token: 0x06003A88 RID: 14984 RVA: 0x00013468 File Offset: 0x00011668
		[JsonProperty("user_public_id")]
		public string UserPublicId { get; set; }

		// Token: 0x17000A91 RID: 2705
		// (get) Token: 0x06003A89 RID: 14985 RVA: 0x00013471 File Offset: 0x00011671
		// (set) Token: 0x06003A8A RID: 14986 RVA: 0x00013479 File Offset: 0x00011679
		[JsonProperty("user_name")]
		public string UserName { get; set; }

		// Token: 0x17000A92 RID: 2706
		// (get) Token: 0x06003A8B RID: 14987 RVA: 0x00013482 File Offset: 0x00011682
		// (set) Token: 0x06003A8C RID: 14988 RVA: 0x0001348A File Offset: 0x0001168A
		[JsonProperty("badge_id")]
		public string AvatarId { get; set; }

		// Token: 0x17000A93 RID: 2707
		// (get) Token: 0x06003A8D RID: 14989 RVA: 0x00013493 File Offset: 0x00011693
		// (set) Token: 0x06003A8E RID: 14990 RVA: 0x0001349B File Offset: 0x0001169B
		[JsonProperty("badge_url")]
		public string AvatarUrl { get; set; }

		// Token: 0x17000A94 RID: 2708
		// (get) Token: 0x06003A8F RID: 14991 RVA: 0x000134A4 File Offset: 0x000116A4
		// (set) Token: 0x06003A90 RID: 14992 RVA: 0x000134AC File Offset: 0x000116AC
		[JsonProperty("level")]
		public int Level { get; set; }

		// Token: 0x17000A95 RID: 2709
		// (get) Token: 0x06003A91 RID: 14993 RVA: 0x000134B5 File Offset: 0x000116B5
		// (set) Token: 0x06003A92 RID: 14994 RVA: 0x000134BD File Offset: 0x000116BD
		[JsonProperty("first_try_win_count")]
		public int FirstTryWinCount { get; set; }

		// Token: 0x17000A96 RID: 2710
		// (get) Token: 0x06003A93 RID: 14995 RVA: 0x000134C6 File Offset: 0x000116C6
		// (set) Token: 0x06003A94 RID: 14996 RVA: 0x000134CE File Offset: 0x000116CE
		[JsonProperty("weekly_win_count")]
		public int WeeklyWinCount { get; set; }

		// Token: 0x17000A97 RID: 2711
		// (get) Token: 0x06003A95 RID: 14997 RVA: 0x000134D7 File Offset: 0x000116D7
		// (set) Token: 0x06003A96 RID: 14998 RVA: 0x000134DF File Offset: 0x000116DF
		[JsonProperty("magic_streak_win_count")]
		public int MagicStreakWinCount { get; set; }

		// Token: 0x17000A98 RID: 2712
		// (get) Token: 0x06003A97 RID: 14999 RVA: 0x000134E8 File Offset: 0x000116E8
		// (set) Token: 0x06003A98 RID: 15000 RVA: 0x000134F0 File Offset: 0x000116F0
		[JsonProperty("broom_max_win_streak")]
		public int BroomMaxWinStreak { get; set; }

		// Token: 0x17000A99 RID: 2713
		// (get) Token: 0x06003A99 RID: 15001 RVA: 0x000134F9 File Offset: 0x000116F9
		// (set) Token: 0x06003A9A RID: 15002 RVA: 0x00013501 File Offset: 0x00011701
		[JsonProperty("jetpack_win_count")]
		public int JetpackWinCount { get; set; }

		// Token: 0x17000A9A RID: 2714
		// (get) Token: 0x06003A9B RID: 15003 RVA: 0x0001350A File Offset: 0x0001170A
		// (set) Token: 0x06003A9C RID: 15004 RVA: 0x00013512 File Offset: 0x00011712
		[JsonProperty("sky_jump_win_count")]
		public int SkyJumpWinCount { get; set; }

		// Token: 0x17000A9B RID: 2715
		// (get) Token: 0x06003A9D RID: 15005 RVA: 0x0001351B File Offset: 0x0001171B
		// (set) Token: 0x06003A9E RID: 15006 RVA: 0x00013523 File Offset: 0x00011723
		[JsonProperty("champions_bronze_wins")]
		public int ChampionsSilverWins { get; set; }

		// Token: 0x17000A9C RID: 2716
		// (get) Token: 0x06003A9F RID: 15007 RVA: 0x0001352C File Offset: 0x0001172C
		// (set) Token: 0x06003AA0 RID: 15008 RVA: 0x00013534 File Offset: 0x00011734
		[JsonProperty("champions_silver_wins")]
		public int ChampionsBronzeWins { get; set; }

		// Token: 0x17000A9D RID: 2717
		// (get) Token: 0x06003AA1 RID: 15009 RVA: 0x0001353D File Offset: 0x0001173D
		// (set) Token: 0x06003AA2 RID: 15010 RVA: 0x00013545 File Offset: 0x00011745
		[JsonProperty("champions_gold_wins")]
		public int ChampionsGoldWins { get; set; }

		// Token: 0x17000A9E RID: 2718
		// (get) Token: 0x06003AA3 RID: 15011 RVA: 0x0001354E File Offset: 0x0001174E
		// (set) Token: 0x06003AA4 RID: 15012 RVA: 0x00013556 File Offset: 0x00011756
		[JsonProperty("champions_emerald_wins")]
		public int ChampionsEmeraldWins { get; set; }

		// Token: 0x17000A9F RID: 2719
		// (get) Token: 0x06003AA5 RID: 15013 RVA: 0x0001355F File Offset: 0x0001175F
		// (set) Token: 0x06003AA6 RID: 15014 RVA: 0x00013567 File Offset: 0x00011767
		[JsonProperty("champions_diamond_wins")]
		public int ChampionsDiamondWins { get; set; }

		// Token: 0x17000AA0 RID: 2720
		// (get) Token: 0x06003AA7 RID: 15015 RVA: 0x00013570 File Offset: 0x00011770
		// (set) Token: 0x06003AA8 RID: 15016 RVA: 0x00013578 File Offset: 0x00011778
		[JsonProperty("current_team_id")]
		public string CurrentTeamId { get; set; }

		// Token: 0x17000AA1 RID: 2721
		// (get) Token: 0x06003AA9 RID: 15017 RVA: 0x00013581 File Offset: 0x00011781
		// (set) Token: 0x06003AAA RID: 15018 RVA: 0x00013589 File Offset: 0x00011789
		[JsonProperty("current_team_name")]
		public string CurrentTeamName { get; set; }

		// Token: 0x17000AA2 RID: 2722
		// (get) Token: 0x06003AAB RID: 15019 RVA: 0x00013592 File Offset: 0x00011792
		// (set) Token: 0x06003AAC RID: 15020 RVA: 0x0001359A File Offset: 0x0001179A
		[JsonProperty("current_team_badge_id")]
		public int CurrentTeamBadgeId { get; set; }

		// Token: 0x17000AA3 RID: 2723
		// (get) Token: 0x06003AAD RID: 15021 RVA: 0x000135A3 File Offset: 0x000117A3
		// (set) Token: 0x06003AAE RID: 15022 RVA: 0x000135AB File Offset: 0x000117AB
		[JsonProperty("token_id")]
		public string TokenId { get; set; }

		// Token: 0x17000AA4 RID: 2724
		// (get) Token: 0x06003AAF RID: 15023 RVA: 0x000135B4 File Offset: 0x000117B4
		// (set) Token: 0x06003AB0 RID: 15024 RVA: 0x000135BC File Offset: 0x000117BC
		[JsonProperty("frame_id")]
		public string FrameId { get; set; }

		// Token: 0x17000AA5 RID: 2725
		// (get) Token: 0x06003AB1 RID: 15025 RVA: 0x000135C5 File Offset: 0x000117C5
		// (set) Token: 0x06003AB2 RID: 15026 RVA: 0x000135CD File Offset: 0x000117CD
		[JsonProperty("name_style")]
		public string NameStyleId { get; set; }

		// Token: 0x17000AA6 RID: 2726
		// (get) Token: 0x06003AB3 RID: 15027 RVA: 0x000135D6 File Offset: 0x000117D6
		// (set) Token: 0x06003AB4 RID: 15028 RVA: 0x000135DE File Offset: 0x000117DE
		[JsonIgnore]
		public bool CanShowAddFriend { get; set; }
	}
}
