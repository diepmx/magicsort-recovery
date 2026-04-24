using System;
using Google.FlatBuffers;

namespace magicsort.schemas.v1.team
{
	// Token: 0x02000C9E RID: 3230
	public struct TeamWithMembers : IFlatbufferObject
	{
		// Token: 0x17001529 RID: 5417
		// (get) Token: 0x06007270 RID: 29296 RVA: 0x000240DF File Offset: 0x000222DF
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007271 RID: 29297 RVA: 0x000240E2 File Offset: 0x000222E2
		public static void ValidateVersion()
		{
		}

		// Token: 0x06007272 RID: 29298 RVA: 0x0002C0AC File Offset: 0x0002A2AC
		public static TeamWithMembers GetRootAsTeamWithMembers(ByteBuffer _bb)
		{
			return default(TeamWithMembers);
		}

		// Token: 0x06007273 RID: 29299 RVA: 0x0002C0C4 File Offset: 0x0002A2C4
		public static TeamWithMembers GetRootAsTeamWithMembers(ByteBuffer _bb, TeamWithMembers obj)
		{
			return default(TeamWithMembers);
		}

		// Token: 0x06007274 RID: 29300 RVA: 0x000240E4 File Offset: 0x000222E4
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x06007275 RID: 29301 RVA: 0x0002C0DC File Offset: 0x0002A2DC
		public TeamWithMembers __assign(int _i, ByteBuffer _bb)
		{
			return default(TeamWithMembers);
		}

		// Token: 0x1700152A RID: 5418
		// (get) Token: 0x06007276 RID: 29302 RVA: 0x000240E6 File Offset: 0x000222E6
		public string Name
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007277 RID: 29303 RVA: 0x0002C0F4 File Offset: 0x0002A2F4
		public ArraySegment<byte>? GetNameBytes()
		{
			return null;
		}

		// Token: 0x06007278 RID: 29304 RVA: 0x000240E9 File Offset: 0x000222E9
		public byte[] GetNameArray()
		{
			return null;
		}

		// Token: 0x1700152B RID: 5419
		// (get) Token: 0x06007279 RID: 29305 RVA: 0x000240EC File Offset: 0x000222EC
		public long Badge
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x1700152C RID: 5420
		// (get) Token: 0x0600727A RID: 29306 RVA: 0x000240F0 File Offset: 0x000222F0
		public string Description
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600727B RID: 29307 RVA: 0x0002C10C File Offset: 0x0002A30C
		public ArraySegment<byte>? GetDescriptionBytes()
		{
			return null;
		}

		// Token: 0x0600727C RID: 29308 RVA: 0x000240F3 File Offset: 0x000222F3
		public byte[] GetDescriptionArray()
		{
			return null;
		}

		// Token: 0x1700152D RID: 5421
		// (get) Token: 0x0600727D RID: 29309 RVA: 0x000240F6 File Offset: 0x000222F6
		public long LevelRequirement
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x1700152E RID: 5422
		// (get) Token: 0x0600727E RID: 29310 RVA: 0x000240FA File Offset: 0x000222FA
		public string CountryCode
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600727F RID: 29311 RVA: 0x0002C124 File Offset: 0x0002A324
		public ArraySegment<byte>? GetCountryCodeBytes()
		{
			return null;
		}

		// Token: 0x06007280 RID: 29312 RVA: 0x000240FD File Offset: 0x000222FD
		public byte[] GetCountryCodeArray()
		{
			return null;
		}

		// Token: 0x1700152F RID: 5423
		// (get) Token: 0x06007281 RID: 29313 RVA: 0x00024100 File Offset: 0x00022300
		public string TeamID
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007282 RID: 29314 RVA: 0x0002C13C File Offset: 0x0002A33C
		public ArraySegment<byte>? GetTeamIDBytes()
		{
			return null;
		}

		// Token: 0x06007283 RID: 29315 RVA: 0x00024103 File Offset: 0x00022303
		public byte[] GetTeamIDArray()
		{
			return null;
		}

		// Token: 0x17001530 RID: 5424
		// (get) Token: 0x06007284 RID: 29316 RVA: 0x00024106 File Offset: 0x00022306
		public long MemberCount
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x17001531 RID: 5425
		// (get) Token: 0x06007285 RID: 29317 RVA: 0x0002410A File Offset: 0x0002230A
		public long TotalScore
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x17001532 RID: 5426
		// (get) Token: 0x06007286 RID: 29318 RVA: 0x0002410E File Offset: 0x0002230E
		public bool HasPendingRequestExist
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001533 RID: 5427
		// (get) Token: 0x06007287 RID: 29319 RVA: 0x00024111 File Offset: 0x00022311
		public long WeeklyHelp
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x17001534 RID: 5428
		// (get) Token: 0x06007288 RID: 29320 RVA: 0x00024115 File Offset: 0x00022315
		public long ActivityType
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x17001535 RID: 5429
		// (get) Token: 0x06007289 RID: 29321 RVA: 0x00024119 File Offset: 0x00022319
		public bool IsOpenTeam
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600728A RID: 29322 RVA: 0x0002C154 File Offset: 0x0002A354
		public TeamMemberSummary? MemberList(int j)
		{
			return null;
		}

		// Token: 0x17001536 RID: 5430
		// (get) Token: 0x0600728B RID: 29323 RVA: 0x0002411C File Offset: 0x0002231C
		public int MemberListLength
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x0600728C RID: 29324 RVA: 0x0002C16C File Offset: 0x0002A36C
		public static Offset<TeamWithMembers> CreateTeamWithMembers(FlatBufferBuilder builder, StringOffset nameOffset = default(StringOffset), long badge = 0L, StringOffset descriptionOffset = default(StringOffset), long levelRequirement = 0L, StringOffset countryCodeOffset = default(StringOffset), StringOffset teamIDOffset = default(StringOffset), long memberCount = 0L, long totalScore = 0L, bool hasPendingRequestExist = false, long weeklyHelp = 0L, long activityType = 0L, bool isOpenTeam = false, VectorOffset memberListOffset = default(VectorOffset))
		{
			return default(Offset<TeamWithMembers>);
		}

		// Token: 0x0600728D RID: 29325 RVA: 0x0002411F File Offset: 0x0002231F
		public static void StartTeamWithMembers(FlatBufferBuilder builder)
		{
		}

		// Token: 0x0600728E RID: 29326 RVA: 0x00024121 File Offset: 0x00022321
		public static void AddName(FlatBufferBuilder builder, StringOffset nameOffset)
		{
		}

		// Token: 0x0600728F RID: 29327 RVA: 0x00024123 File Offset: 0x00022323
		public static void AddBadge(FlatBufferBuilder builder, long badge)
		{
		}

		// Token: 0x06007290 RID: 29328 RVA: 0x00024125 File Offset: 0x00022325
		public static void AddDescription(FlatBufferBuilder builder, StringOffset descriptionOffset)
		{
		}

		// Token: 0x06007291 RID: 29329 RVA: 0x00024127 File Offset: 0x00022327
		public static void AddLevelRequirement(FlatBufferBuilder builder, long levelRequirement)
		{
		}

		// Token: 0x06007292 RID: 29330 RVA: 0x00024129 File Offset: 0x00022329
		public static void AddCountryCode(FlatBufferBuilder builder, StringOffset countryCodeOffset)
		{
		}

		// Token: 0x06007293 RID: 29331 RVA: 0x0002412B File Offset: 0x0002232B
		public static void AddTeamID(FlatBufferBuilder builder, StringOffset teamIDOffset)
		{
		}

		// Token: 0x06007294 RID: 29332 RVA: 0x0002412D File Offset: 0x0002232D
		public static void AddMemberCount(FlatBufferBuilder builder, long memberCount)
		{
		}

		// Token: 0x06007295 RID: 29333 RVA: 0x0002412F File Offset: 0x0002232F
		public static void AddTotalScore(FlatBufferBuilder builder, long totalScore)
		{
		}

		// Token: 0x06007296 RID: 29334 RVA: 0x00024131 File Offset: 0x00022331
		public static void AddHasPendingRequestExist(FlatBufferBuilder builder, bool hasPendingRequestExist)
		{
		}

		// Token: 0x06007297 RID: 29335 RVA: 0x00024133 File Offset: 0x00022333
		public static void AddWeeklyHelp(FlatBufferBuilder builder, long weeklyHelp)
		{
		}

		// Token: 0x06007298 RID: 29336 RVA: 0x00024135 File Offset: 0x00022335
		public static void AddActivityType(FlatBufferBuilder builder, long activityType)
		{
		}

		// Token: 0x06007299 RID: 29337 RVA: 0x00024137 File Offset: 0x00022337
		public static void AddIsOpenTeam(FlatBufferBuilder builder, bool isOpenTeam)
		{
		}

		// Token: 0x0600729A RID: 29338 RVA: 0x00024139 File Offset: 0x00022339
		public static void AddMemberList(FlatBufferBuilder builder, VectorOffset memberListOffset)
		{
		}

		// Token: 0x0600729B RID: 29339 RVA: 0x0002C184 File Offset: 0x0002A384
		public static VectorOffset CreateMemberListVector(FlatBufferBuilder builder, Offset<TeamMemberSummary>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x0600729C RID: 29340 RVA: 0x0002C19C File Offset: 0x0002A39C
		public static VectorOffset CreateMemberListVectorBlock(FlatBufferBuilder builder, Offset<TeamMemberSummary>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x0600729D RID: 29341 RVA: 0x0002C1B4 File Offset: 0x0002A3B4
		public static VectorOffset CreateMemberListVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<TeamMemberSummary>> data)
		{
			return default(VectorOffset);
		}

		// Token: 0x0600729E RID: 29342 RVA: 0x0002C1CC File Offset: 0x0002A3CC
		public static VectorOffset CreateMemberListVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes)
		{
			return default(VectorOffset);
		}

		// Token: 0x0600729F RID: 29343 RVA: 0x0002413B File Offset: 0x0002233B
		public static void StartMemberListVector(FlatBufferBuilder builder, int numElems)
		{
		}

		// Token: 0x060072A0 RID: 29344 RVA: 0x0002C1E4 File Offset: 0x0002A3E4
		public static Offset<TeamWithMembers> EndTeamWithMembers(FlatBufferBuilder builder)
		{
			return default(Offset<TeamWithMembers>);
		}

		// Token: 0x04004025 RID: 16421
		private Table __p;
	}
}
