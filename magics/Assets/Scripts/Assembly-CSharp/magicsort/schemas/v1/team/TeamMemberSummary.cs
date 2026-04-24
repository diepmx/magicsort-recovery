using System;
using Google.FlatBuffers;

namespace magicsort.schemas.v1.team
{
	// Token: 0x02000C98 RID: 3224
	public struct TeamMemberSummary : IFlatbufferObject
	{
		// Token: 0x17001505 RID: 5381
		// (get) Token: 0x060071E8 RID: 29160 RVA: 0x00023FD0 File Offset: 0x000221D0
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060071E9 RID: 29161 RVA: 0x00023FD3 File Offset: 0x000221D3
		public static void ValidateVersion()
		{
		}

		// Token: 0x060071EA RID: 29162 RVA: 0x0002BD64 File Offset: 0x00029F64
		public static TeamMemberSummary GetRootAsTeamMemberSummary(ByteBuffer _bb)
		{
			return default(TeamMemberSummary);
		}

		// Token: 0x060071EB RID: 29163 RVA: 0x0002BD7C File Offset: 0x00029F7C
		public static TeamMemberSummary GetRootAsTeamMemberSummary(ByteBuffer _bb, TeamMemberSummary obj)
		{
			return default(TeamMemberSummary);
		}

		// Token: 0x060071EC RID: 29164 RVA: 0x00023FD5 File Offset: 0x000221D5
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x060071ED RID: 29165 RVA: 0x0002BD94 File Offset: 0x00029F94
		public TeamMemberSummary __assign(int _i, ByteBuffer _bb)
		{
			return default(TeamMemberSummary);
		}

		// Token: 0x17001506 RID: 5382
		// (get) Token: 0x060071EE RID: 29166 RVA: 0x00023FD7 File Offset: 0x000221D7
		public string UserPublicID
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060071EF RID: 29167 RVA: 0x0002BDAC File Offset: 0x00029FAC
		public ArraySegment<byte>? GetUserPublicIDBytes()
		{
			return null;
		}

		// Token: 0x060071F0 RID: 29168 RVA: 0x00023FDA File Offset: 0x000221DA
		public byte[] GetUserPublicIDArray()
		{
			return null;
		}

		// Token: 0x17001507 RID: 5383
		// (get) Token: 0x060071F1 RID: 29169 RVA: 0x00023FDD File Offset: 0x000221DD
		public string UserName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060071F2 RID: 29170 RVA: 0x0002BDC4 File Offset: 0x00029FC4
		public ArraySegment<byte>? GetUserNameBytes()
		{
			return null;
		}

		// Token: 0x060071F3 RID: 29171 RVA: 0x00023FE0 File Offset: 0x000221E0
		public byte[] GetUserNameArray()
		{
			return null;
		}

		// Token: 0x17001508 RID: 5384
		// (get) Token: 0x060071F4 RID: 29172 RVA: 0x00023FE3 File Offset: 0x000221E3
		public long Progress
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x17001509 RID: 5385
		// (get) Token: 0x060071F5 RID: 29173 RVA: 0x00023FE7 File Offset: 0x000221E7
		public string FbImageURL
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060071F6 RID: 29174 RVA: 0x0002BDDC File Offset: 0x00029FDC
		public ArraySegment<byte>? GetFbImageURLBytes()
		{
			return null;
		}

		// Token: 0x060071F7 RID: 29175 RVA: 0x00023FEA File Offset: 0x000221EA
		public byte[] GetFbImageURLArray()
		{
			return null;
		}

		// Token: 0x1700150A RID: 5386
		// (get) Token: 0x060071F8 RID: 29176 RVA: 0x00023FED File Offset: 0x000221ED
		public string FbAPIImageURL
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060071F9 RID: 29177 RVA: 0x0002BDF4 File Offset: 0x00029FF4
		public ArraySegment<byte>? GetFbAPIImageURLBytes()
		{
			return null;
		}

		// Token: 0x060071FA RID: 29178 RVA: 0x00023FF0 File Offset: 0x000221F0
		public byte[] GetFbAPIImageURLArray()
		{
			return null;
		}

		// Token: 0x1700150B RID: 5387
		// (get) Token: 0x060071FB RID: 29179 RVA: 0x00023FF3 File Offset: 0x000221F3
		public string ImageID
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060071FC RID: 29180 RVA: 0x0002BE0C File Offset: 0x0002A00C
		public ArraySegment<byte>? GetImageIDBytes()
		{
			return null;
		}

		// Token: 0x060071FD RID: 29181 RVA: 0x00023FF6 File Offset: 0x000221F6
		public byte[] GetImageIDArray()
		{
			return null;
		}

		// Token: 0x1700150C RID: 5388
		// (get) Token: 0x060071FE RID: 29182 RVA: 0x00023FF9 File Offset: 0x000221F9
		public long Role
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x1700150D RID: 5389
		// (get) Token: 0x060071FF RID: 29183 RVA: 0x00023FFD File Offset: 0x000221FD
		public long Permissions
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x1700150E RID: 5390
		// (get) Token: 0x06007200 RID: 29184 RVA: 0x00024001 File Offset: 0x00022201
		public long WeeklyHelp
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x1700150F RID: 5391
		// (get) Token: 0x06007201 RID: 29185 RVA: 0x00024005 File Offset: 0x00022205
		public bool IsMe
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001510 RID: 5392
		// (get) Token: 0x06007202 RID: 29186 RVA: 0x00024008 File Offset: 0x00022208
		public string TeamID
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007203 RID: 29187 RVA: 0x0002BE24 File Offset: 0x0002A024
		public ArraySegment<byte>? GetTeamIDBytes()
		{
			return null;
		}

		// Token: 0x06007204 RID: 29188 RVA: 0x0002400B File Offset: 0x0002220B
		public byte[] GetTeamIDArray()
		{
			return null;
		}

		// Token: 0x17001511 RID: 5393
		// (get) Token: 0x06007205 RID: 29189 RVA: 0x0002400E File Offset: 0x0002220E
		public string TokenID
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007206 RID: 29190 RVA: 0x0002BE3C File Offset: 0x0002A03C
		public ArraySegment<byte>? GetTokenIDBytes()
		{
			return null;
		}

		// Token: 0x06007207 RID: 29191 RVA: 0x00024011 File Offset: 0x00022211
		public byte[] GetTokenIDArray()
		{
			return null;
		}

		// Token: 0x17001512 RID: 5394
		// (get) Token: 0x06007208 RID: 29192 RVA: 0x00024014 File Offset: 0x00022214
		public string FrameID
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007209 RID: 29193 RVA: 0x0002BE54 File Offset: 0x0002A054
		public ArraySegment<byte>? GetFrameIDBytes()
		{
			return null;
		}

		// Token: 0x0600720A RID: 29194 RVA: 0x00024017 File Offset: 0x00022217
		public byte[] GetFrameIDArray()
		{
			return null;
		}

		// Token: 0x17001513 RID: 5395
		// (get) Token: 0x0600720B RID: 29195 RVA: 0x0002401A File Offset: 0x0002221A
		public string NameStyle
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600720C RID: 29196 RVA: 0x0002BE6C File Offset: 0x0002A06C
		public ArraySegment<byte>? GetNameStyleBytes()
		{
			return null;
		}

		// Token: 0x0600720D RID: 29197 RVA: 0x0002401D File Offset: 0x0002221D
		public byte[] GetNameStyleArray()
		{
			return null;
		}

		// Token: 0x0600720E RID: 29198 RVA: 0x0002BE84 File Offset: 0x0002A084
		public static Offset<TeamMemberSummary> CreateTeamMemberSummary(FlatBufferBuilder builder, StringOffset userPublicIDOffset = default(StringOffset), StringOffset userNameOffset = default(StringOffset), long progress = 0L, StringOffset fbImageURLOffset = default(StringOffset), StringOffset fbAPIImageURLOffset = default(StringOffset), StringOffset imageIDOffset = default(StringOffset), long role = 0L, long permissions = 0L, long weeklyHelp = 0L, bool isMe = false, StringOffset teamIDOffset = default(StringOffset), StringOffset tokenIDOffset = default(StringOffset), StringOffset frameIDOffset = default(StringOffset), StringOffset nameStyleOffset = default(StringOffset))
		{
			return default(Offset<TeamMemberSummary>);
		}

		// Token: 0x0600720F RID: 29199 RVA: 0x00024020 File Offset: 0x00022220
		public static void StartTeamMemberSummary(FlatBufferBuilder builder)
		{
		}

		// Token: 0x06007210 RID: 29200 RVA: 0x00024022 File Offset: 0x00022222
		public static void AddUserPublicID(FlatBufferBuilder builder, StringOffset userPublicIDOffset)
		{
		}

		// Token: 0x06007211 RID: 29201 RVA: 0x00024024 File Offset: 0x00022224
		public static void AddUserName(FlatBufferBuilder builder, StringOffset userNameOffset)
		{
		}

		// Token: 0x06007212 RID: 29202 RVA: 0x00024026 File Offset: 0x00022226
		public static void AddProgress(FlatBufferBuilder builder, long progress)
		{
		}

		// Token: 0x06007213 RID: 29203 RVA: 0x00024028 File Offset: 0x00022228
		public static void AddFbImageURL(FlatBufferBuilder builder, StringOffset fbImageURLOffset)
		{
		}

		// Token: 0x06007214 RID: 29204 RVA: 0x0002402A File Offset: 0x0002222A
		public static void AddFbAPIImageURL(FlatBufferBuilder builder, StringOffset fbAPIImageURLOffset)
		{
		}

		// Token: 0x06007215 RID: 29205 RVA: 0x0002402C File Offset: 0x0002222C
		public static void AddImageID(FlatBufferBuilder builder, StringOffset imageIDOffset)
		{
		}

		// Token: 0x06007216 RID: 29206 RVA: 0x0002402E File Offset: 0x0002222E
		public static void AddRole(FlatBufferBuilder builder, long role)
		{
		}

		// Token: 0x06007217 RID: 29207 RVA: 0x00024030 File Offset: 0x00022230
		public static void AddPermissions(FlatBufferBuilder builder, long permissions)
		{
		}

		// Token: 0x06007218 RID: 29208 RVA: 0x00024032 File Offset: 0x00022232
		public static void AddWeeklyHelp(FlatBufferBuilder builder, long weeklyHelp)
		{
		}

		// Token: 0x06007219 RID: 29209 RVA: 0x00024034 File Offset: 0x00022234
		public static void AddIsMe(FlatBufferBuilder builder, bool isMe)
		{
		}

		// Token: 0x0600721A RID: 29210 RVA: 0x00024036 File Offset: 0x00022236
		public static void AddTeamID(FlatBufferBuilder builder, StringOffset teamIDOffset)
		{
		}

		// Token: 0x0600721B RID: 29211 RVA: 0x00024038 File Offset: 0x00022238
		public static void AddTokenID(FlatBufferBuilder builder, StringOffset tokenIDOffset)
		{
		}

		// Token: 0x0600721C RID: 29212 RVA: 0x0002403A File Offset: 0x0002223A
		public static void AddFrameID(FlatBufferBuilder builder, StringOffset frameIDOffset)
		{
		}

		// Token: 0x0600721D RID: 29213 RVA: 0x0002403C File Offset: 0x0002223C
		public static void AddNameStyle(FlatBufferBuilder builder, StringOffset nameStyleOffset)
		{
		}

		// Token: 0x0600721E RID: 29214 RVA: 0x0002BE9C File Offset: 0x0002A09C
		public static Offset<TeamMemberSummary> EndTeamMemberSummary(FlatBufferBuilder builder)
		{
			return default(Offset<TeamMemberSummary>);
		}

		// Token: 0x04004022 RID: 16418
		private Table __p;
	}
}
