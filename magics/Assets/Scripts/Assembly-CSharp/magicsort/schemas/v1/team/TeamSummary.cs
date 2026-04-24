using System;
using Google.FlatBuffers;

namespace magicsort.schemas.v1.team
{
	// Token: 0x02000C9C RID: 3228
	public struct TeamSummary : IFlatbufferObject
	{
		// Token: 0x1700151E RID: 5406
		// (get) Token: 0x0600724A RID: 29258 RVA: 0x00024091 File Offset: 0x00022291
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600724B RID: 29259 RVA: 0x00024094 File Offset: 0x00022294
		public static void ValidateVersion()
		{
		}

		// Token: 0x0600724C RID: 29260 RVA: 0x0002BFD4 File Offset: 0x0002A1D4
		public static TeamSummary GetRootAsTeamSummary(ByteBuffer _bb)
		{
			return default(TeamSummary);
		}

		// Token: 0x0600724D RID: 29261 RVA: 0x0002BFEC File Offset: 0x0002A1EC
		public static TeamSummary GetRootAsTeamSummary(ByteBuffer _bb, TeamSummary obj)
		{
			return default(TeamSummary);
		}

		// Token: 0x0600724E RID: 29262 RVA: 0x00024096 File Offset: 0x00022296
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x0600724F RID: 29263 RVA: 0x0002C004 File Offset: 0x0002A204
		public TeamSummary __assign(int _i, ByteBuffer _bb)
		{
			return default(TeamSummary);
		}

		// Token: 0x1700151F RID: 5407
		// (get) Token: 0x06007250 RID: 29264 RVA: 0x00024098 File Offset: 0x00022298
		public string Name
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007251 RID: 29265 RVA: 0x0002C01C File Offset: 0x0002A21C
		public ArraySegment<byte>? GetNameBytes()
		{
			return null;
		}

		// Token: 0x06007252 RID: 29266 RVA: 0x0002409B File Offset: 0x0002229B
		public byte[] GetNameArray()
		{
			return null;
		}

		// Token: 0x17001520 RID: 5408
		// (get) Token: 0x06007253 RID: 29267 RVA: 0x0002409E File Offset: 0x0002229E
		public long Badge
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x17001521 RID: 5409
		// (get) Token: 0x06007254 RID: 29268 RVA: 0x000240A2 File Offset: 0x000222A2
		public string Description
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007255 RID: 29269 RVA: 0x0002C034 File Offset: 0x0002A234
		public ArraySegment<byte>? GetDescriptionBytes()
		{
			return null;
		}

		// Token: 0x06007256 RID: 29270 RVA: 0x000240A5 File Offset: 0x000222A5
		public byte[] GetDescriptionArray()
		{
			return null;
		}

		// Token: 0x17001522 RID: 5410
		// (get) Token: 0x06007257 RID: 29271 RVA: 0x000240A8 File Offset: 0x000222A8
		public long LevelRequirement
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x17001523 RID: 5411
		// (get) Token: 0x06007258 RID: 29272 RVA: 0x000240AC File Offset: 0x000222AC
		public string CountryCode
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007259 RID: 29273 RVA: 0x0002C04C File Offset: 0x0002A24C
		public ArraySegment<byte>? GetCountryCodeBytes()
		{
			return null;
		}

		// Token: 0x0600725A RID: 29274 RVA: 0x000240AF File Offset: 0x000222AF
		public byte[] GetCountryCodeArray()
		{
			return null;
		}

		// Token: 0x17001524 RID: 5412
		// (get) Token: 0x0600725B RID: 29275 RVA: 0x000240B2 File Offset: 0x000222B2
		public bool HasPendingRequestExist
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001525 RID: 5413
		// (get) Token: 0x0600725C RID: 29276 RVA: 0x000240B5 File Offset: 0x000222B5
		public string TeamID
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600725D RID: 29277 RVA: 0x0002C064 File Offset: 0x0002A264
		public ArraySegment<byte>? GetTeamIDBytes()
		{
			return null;
		}

		// Token: 0x0600725E RID: 29278 RVA: 0x000240B8 File Offset: 0x000222B8
		public byte[] GetTeamIDArray()
		{
			return null;
		}

		// Token: 0x17001526 RID: 5414
		// (get) Token: 0x0600725F RID: 29279 RVA: 0x000240BB File Offset: 0x000222BB
		public long MemberCount
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x17001527 RID: 5415
		// (get) Token: 0x06007260 RID: 29280 RVA: 0x000240BF File Offset: 0x000222BF
		public long ActivityType
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x17001528 RID: 5416
		// (get) Token: 0x06007261 RID: 29281 RVA: 0x000240C3 File Offset: 0x000222C3
		public bool IsOpenTeam
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06007262 RID: 29282 RVA: 0x0002C07C File Offset: 0x0002A27C
		public static Offset<TeamSummary> CreateTeamSummary(FlatBufferBuilder builder, StringOffset nameOffset = default(StringOffset), long badge = 0L, StringOffset descriptionOffset = default(StringOffset), long levelRequirement = 0L, StringOffset countryCodeOffset = default(StringOffset), bool hasPendingRequestExist = false, StringOffset teamIDOffset = default(StringOffset), long memberCount = 0L, long activityType = 0L, bool isOpenTeam = false)
		{
			return default(Offset<TeamSummary>);
		}

		// Token: 0x06007263 RID: 29283 RVA: 0x000240C6 File Offset: 0x000222C6
		public static void StartTeamSummary(FlatBufferBuilder builder)
		{
		}

		// Token: 0x06007264 RID: 29284 RVA: 0x000240C8 File Offset: 0x000222C8
		public static void AddName(FlatBufferBuilder builder, StringOffset nameOffset)
		{
		}

		// Token: 0x06007265 RID: 29285 RVA: 0x000240CA File Offset: 0x000222CA
		public static void AddBadge(FlatBufferBuilder builder, long badge)
		{
		}

		// Token: 0x06007266 RID: 29286 RVA: 0x000240CC File Offset: 0x000222CC
		public static void AddDescription(FlatBufferBuilder builder, StringOffset descriptionOffset)
		{
		}

		// Token: 0x06007267 RID: 29287 RVA: 0x000240CE File Offset: 0x000222CE
		public static void AddLevelRequirement(FlatBufferBuilder builder, long levelRequirement)
		{
		}

		// Token: 0x06007268 RID: 29288 RVA: 0x000240D0 File Offset: 0x000222D0
		public static void AddCountryCode(FlatBufferBuilder builder, StringOffset countryCodeOffset)
		{
		}

		// Token: 0x06007269 RID: 29289 RVA: 0x000240D2 File Offset: 0x000222D2
		public static void AddHasPendingRequestExist(FlatBufferBuilder builder, bool hasPendingRequestExist)
		{
		}

		// Token: 0x0600726A RID: 29290 RVA: 0x000240D4 File Offset: 0x000222D4
		public static void AddTeamID(FlatBufferBuilder builder, StringOffset teamIDOffset)
		{
		}

		// Token: 0x0600726B RID: 29291 RVA: 0x000240D6 File Offset: 0x000222D6
		public static void AddMemberCount(FlatBufferBuilder builder, long memberCount)
		{
		}

		// Token: 0x0600726C RID: 29292 RVA: 0x000240D8 File Offset: 0x000222D8
		public static void AddActivityType(FlatBufferBuilder builder, long activityType)
		{
		}

		// Token: 0x0600726D RID: 29293 RVA: 0x000240DA File Offset: 0x000222DA
		public static void AddIsOpenTeam(FlatBufferBuilder builder, bool isOpenTeam)
		{
		}

		// Token: 0x0600726E RID: 29294 RVA: 0x0002C094 File Offset: 0x0002A294
		public static Offset<TeamSummary> EndTeamSummary(FlatBufferBuilder builder)
		{
			return default(Offset<TeamSummary>);
		}

		// Token: 0x04004024 RID: 16420
		private Table __p;
	}
}
