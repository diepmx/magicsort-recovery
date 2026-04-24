using System;
using Google.FlatBuffers;

namespace magicsort.schemas.v1.team
{
	// Token: 0x02000C96 RID: 3222
	public struct TeamLeaderboardSummary : IFlatbufferObject
	{
		// Token: 0x170014F9 RID: 5369
		// (get) Token: 0x060071C0 RID: 29120 RVA: 0x00023F7C File Offset: 0x0002217C
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060071C1 RID: 29121 RVA: 0x00023F7F File Offset: 0x0002217F
		public static void ValidateVersion()
		{
		}

		// Token: 0x060071C2 RID: 29122 RVA: 0x0002BC8C File Offset: 0x00029E8C
		public static TeamLeaderboardSummary GetRootAsTeamLeaderboardSummary(ByteBuffer _bb)
		{
			return default(TeamLeaderboardSummary);
		}

		// Token: 0x060071C3 RID: 29123 RVA: 0x0002BCA4 File Offset: 0x00029EA4
		public static TeamLeaderboardSummary GetRootAsTeamLeaderboardSummary(ByteBuffer _bb, TeamLeaderboardSummary obj)
		{
			return default(TeamLeaderboardSummary);
		}

		// Token: 0x060071C4 RID: 29124 RVA: 0x00023F81 File Offset: 0x00022181
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x060071C5 RID: 29125 RVA: 0x0002BCBC File Offset: 0x00029EBC
		public TeamLeaderboardSummary __assign(int _i, ByteBuffer _bb)
		{
			return default(TeamLeaderboardSummary);
		}

		// Token: 0x170014FA RID: 5370
		// (get) Token: 0x060071C6 RID: 29126 RVA: 0x00023F83 File Offset: 0x00022183
		public string Name
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060071C7 RID: 29127 RVA: 0x0002BCD4 File Offset: 0x00029ED4
		public ArraySegment<byte>? GetNameBytes()
		{
			return null;
		}

		// Token: 0x060071C8 RID: 29128 RVA: 0x00023F86 File Offset: 0x00022186
		public byte[] GetNameArray()
		{
			return null;
		}

		// Token: 0x170014FB RID: 5371
		// (get) Token: 0x060071C9 RID: 29129 RVA: 0x00023F89 File Offset: 0x00022189
		public long Badge
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x170014FC RID: 5372
		// (get) Token: 0x060071CA RID: 29130 RVA: 0x00023F8D File Offset: 0x0002218D
		public string Description
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060071CB RID: 29131 RVA: 0x0002BCEC File Offset: 0x00029EEC
		public ArraySegment<byte>? GetDescriptionBytes()
		{
			return null;
		}

		// Token: 0x060071CC RID: 29132 RVA: 0x00023F90 File Offset: 0x00022190
		public byte[] GetDescriptionArray()
		{
			return null;
		}

		// Token: 0x170014FD RID: 5373
		// (get) Token: 0x060071CD RID: 29133 RVA: 0x00023F93 File Offset: 0x00022193
		public long LevelRequirement
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x170014FE RID: 5374
		// (get) Token: 0x060071CE RID: 29134 RVA: 0x00023F97 File Offset: 0x00022197
		public long TotalScore
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x170014FF RID: 5375
		// (get) Token: 0x060071CF RID: 29135 RVA: 0x00023F9B File Offset: 0x0002219B
		public string CountryCode
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060071D0 RID: 29136 RVA: 0x0002BD04 File Offset: 0x00029F04
		public ArraySegment<byte>? GetCountryCodeBytes()
		{
			return null;
		}

		// Token: 0x060071D1 RID: 29137 RVA: 0x00023F9E File Offset: 0x0002219E
		public byte[] GetCountryCodeArray()
		{
			return null;
		}

		// Token: 0x17001500 RID: 5376
		// (get) Token: 0x060071D2 RID: 29138 RVA: 0x00023FA1 File Offset: 0x000221A1
		public bool HasPendingRequestExist
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001501 RID: 5377
		// (get) Token: 0x060071D3 RID: 29139 RVA: 0x00023FA4 File Offset: 0x000221A4
		public string TeamID
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060071D4 RID: 29140 RVA: 0x0002BD1C File Offset: 0x00029F1C
		public ArraySegment<byte>? GetTeamIDBytes()
		{
			return null;
		}

		// Token: 0x060071D5 RID: 29141 RVA: 0x00023FA7 File Offset: 0x000221A7
		public byte[] GetTeamIDArray()
		{
			return null;
		}

		// Token: 0x17001502 RID: 5378
		// (get) Token: 0x060071D6 RID: 29142 RVA: 0x00023FAA File Offset: 0x000221AA
		public long MemberCount
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x17001503 RID: 5379
		// (get) Token: 0x060071D7 RID: 29143 RVA: 0x00023FAE File Offset: 0x000221AE
		public long ActivityType
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x17001504 RID: 5380
		// (get) Token: 0x060071D8 RID: 29144 RVA: 0x00023FB2 File Offset: 0x000221B2
		public bool IsOpenTeam
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060071D9 RID: 29145 RVA: 0x0002BD34 File Offset: 0x00029F34
		public static Offset<TeamLeaderboardSummary> CreateTeamLeaderboardSummary(FlatBufferBuilder builder, StringOffset nameOffset = default(StringOffset), long badge = 0L, StringOffset descriptionOffset = default(StringOffset), long levelRequirement = 0L, long totalScore = 0L, StringOffset countryCodeOffset = default(StringOffset), bool hasPendingRequestExist = false, StringOffset teamIDOffset = default(StringOffset), long memberCount = 0L, long activityType = 0L, bool isOpenTeam = false)
		{
			return default(Offset<TeamLeaderboardSummary>);
		}

		// Token: 0x060071DA RID: 29146 RVA: 0x00023FB5 File Offset: 0x000221B5
		public static void StartTeamLeaderboardSummary(FlatBufferBuilder builder)
		{
		}

		// Token: 0x060071DB RID: 29147 RVA: 0x00023FB7 File Offset: 0x000221B7
		public static void AddName(FlatBufferBuilder builder, StringOffset nameOffset)
		{
		}

		// Token: 0x060071DC RID: 29148 RVA: 0x00023FB9 File Offset: 0x000221B9
		public static void AddBadge(FlatBufferBuilder builder, long badge)
		{
		}

		// Token: 0x060071DD RID: 29149 RVA: 0x00023FBB File Offset: 0x000221BB
		public static void AddDescription(FlatBufferBuilder builder, StringOffset descriptionOffset)
		{
		}

		// Token: 0x060071DE RID: 29150 RVA: 0x00023FBD File Offset: 0x000221BD
		public static void AddLevelRequirement(FlatBufferBuilder builder, long levelRequirement)
		{
		}

		// Token: 0x060071DF RID: 29151 RVA: 0x00023FBF File Offset: 0x000221BF
		public static void AddTotalScore(FlatBufferBuilder builder, long totalScore)
		{
		}

		// Token: 0x060071E0 RID: 29152 RVA: 0x00023FC1 File Offset: 0x000221C1
		public static void AddCountryCode(FlatBufferBuilder builder, StringOffset countryCodeOffset)
		{
		}

		// Token: 0x060071E1 RID: 29153 RVA: 0x00023FC3 File Offset: 0x000221C3
		public static void AddHasPendingRequestExist(FlatBufferBuilder builder, bool hasPendingRequestExist)
		{
		}

		// Token: 0x060071E2 RID: 29154 RVA: 0x00023FC5 File Offset: 0x000221C5
		public static void AddTeamID(FlatBufferBuilder builder, StringOffset teamIDOffset)
		{
		}

		// Token: 0x060071E3 RID: 29155 RVA: 0x00023FC7 File Offset: 0x000221C7
		public static void AddMemberCount(FlatBufferBuilder builder, long memberCount)
		{
		}

		// Token: 0x060071E4 RID: 29156 RVA: 0x00023FC9 File Offset: 0x000221C9
		public static void AddActivityType(FlatBufferBuilder builder, long activityType)
		{
		}

		// Token: 0x060071E5 RID: 29157 RVA: 0x00023FCB File Offset: 0x000221CB
		public static void AddIsOpenTeam(FlatBufferBuilder builder, bool isOpenTeam)
		{
		}

		// Token: 0x060071E6 RID: 29158 RVA: 0x0002BD4C File Offset: 0x00029F4C
		public static Offset<TeamLeaderboardSummary> EndTeamLeaderboardSummary(FlatBufferBuilder builder)
		{
			return default(Offset<TeamLeaderboardSummary>);
		}

		// Token: 0x04004021 RID: 16417
		private Table __p;
	}
}
