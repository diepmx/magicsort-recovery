using System;
using Google.FlatBuffers;

namespace magicsort.schemas.v1.team
{
	// Token: 0x02000C9A RID: 3226
	public struct TeamRequest : IFlatbufferObject
	{
		// Token: 0x17001514 RID: 5396
		// (get) Token: 0x06007220 RID: 29216 RVA: 0x00024041 File Offset: 0x00022241
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007221 RID: 29217 RVA: 0x00024044 File Offset: 0x00022244
		public static void ValidateVersion()
		{
		}

		// Token: 0x06007222 RID: 29218 RVA: 0x0002BEB4 File Offset: 0x0002A0B4
		public static TeamRequest GetRootAsTeamRequest(ByteBuffer _bb)
		{
			return default(TeamRequest);
		}

		// Token: 0x06007223 RID: 29219 RVA: 0x0002BECC File Offset: 0x0002A0CC
		public static TeamRequest GetRootAsTeamRequest(ByteBuffer _bb, TeamRequest obj)
		{
			return default(TeamRequest);
		}

		// Token: 0x06007224 RID: 29220 RVA: 0x00024046 File Offset: 0x00022246
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x06007225 RID: 29221 RVA: 0x0002BEE4 File Offset: 0x0002A0E4
		public TeamRequest __assign(int _i, ByteBuffer _bb)
		{
			return default(TeamRequest);
		}

		// Token: 0x17001515 RID: 5397
		// (get) Token: 0x06007226 RID: 29222 RVA: 0x00024048 File Offset: 0x00022248
		public string UserPublicID
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007227 RID: 29223 RVA: 0x0002BEFC File Offset: 0x0002A0FC
		public ArraySegment<byte>? GetUserPublicIDBytes()
		{
			return null;
		}

		// Token: 0x06007228 RID: 29224 RVA: 0x0002404B File Offset: 0x0002224B
		public byte[] GetUserPublicIDArray()
		{
			return null;
		}

		// Token: 0x17001516 RID: 5398
		// (get) Token: 0x06007229 RID: 29225 RVA: 0x0002404E File Offset: 0x0002224E
		public string TeamID
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600722A RID: 29226 RVA: 0x0002BF14 File Offset: 0x0002A114
		public ArraySegment<byte>? GetTeamIDBytes()
		{
			return null;
		}

		// Token: 0x0600722B RID: 29227 RVA: 0x00024051 File Offset: 0x00022251
		public byte[] GetTeamIDArray()
		{
			return null;
		}

		// Token: 0x17001517 RID: 5399
		// (get) Token: 0x0600722C RID: 29228 RVA: 0x00024054 File Offset: 0x00022254
		public long RequestedAt
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x17001518 RID: 5400
		// (get) Token: 0x0600722D RID: 29229 RVA: 0x00024058 File Offset: 0x00022258
		public string ImageUrl
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600722E RID: 29230 RVA: 0x0002BF2C File Offset: 0x0002A12C
		public ArraySegment<byte>? GetImageUrlBytes()
		{
			return null;
		}

		// Token: 0x0600722F RID: 29231 RVA: 0x0002405B File Offset: 0x0002225B
		public byte[] GetImageUrlArray()
		{
			return null;
		}

		// Token: 0x17001519 RID: 5401
		// (get) Token: 0x06007230 RID: 29232 RVA: 0x0002405E File Offset: 0x0002225E
		public string ImageID
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007231 RID: 29233 RVA: 0x0002BF44 File Offset: 0x0002A144
		public ArraySegment<byte>? GetImageIDBytes()
		{
			return null;
		}

		// Token: 0x06007232 RID: 29234 RVA: 0x00024061 File Offset: 0x00022261
		public byte[] GetImageIDArray()
		{
			return null;
		}

		// Token: 0x1700151A RID: 5402
		// (get) Token: 0x06007233 RID: 29235 RVA: 0x00024064 File Offset: 0x00022264
		public string NickName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007234 RID: 29236 RVA: 0x0002BF5C File Offset: 0x0002A15C
		public ArraySegment<byte>? GetNickNameBytes()
		{
			return null;
		}

		// Token: 0x06007235 RID: 29237 RVA: 0x00024067 File Offset: 0x00022267
		public byte[] GetNickNameArray()
		{
			return null;
		}

		// Token: 0x1700151B RID: 5403
		// (get) Token: 0x06007236 RID: 29238 RVA: 0x0002406A File Offset: 0x0002226A
		public long Level
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x1700151C RID: 5404
		// (get) Token: 0x06007237 RID: 29239 RVA: 0x0002406E File Offset: 0x0002226E
		public string FrameID
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007238 RID: 29240 RVA: 0x0002BF74 File Offset: 0x0002A174
		public ArraySegment<byte>? GetFrameIDBytes()
		{
			return null;
		}

		// Token: 0x06007239 RID: 29241 RVA: 0x00024071 File Offset: 0x00022271
		public byte[] GetFrameIDArray()
		{
			return null;
		}

		// Token: 0x1700151D RID: 5405
		// (get) Token: 0x0600723A RID: 29242 RVA: 0x00024074 File Offset: 0x00022274
		public string NameStyle
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600723B RID: 29243 RVA: 0x0002BF8C File Offset: 0x0002A18C
		public ArraySegment<byte>? GetNameStyleBytes()
		{
			return null;
		}

		// Token: 0x0600723C RID: 29244 RVA: 0x00024077 File Offset: 0x00022277
		public byte[] GetNameStyleArray()
		{
			return null;
		}

		// Token: 0x0600723D RID: 29245 RVA: 0x0002BFA4 File Offset: 0x0002A1A4
		public static Offset<TeamRequest> CreateTeamRequest(FlatBufferBuilder builder, StringOffset userPublicIDOffset = default(StringOffset), StringOffset teamIDOffset = default(StringOffset), long requestedAt = 0L, StringOffset imageUrlOffset = default(StringOffset), StringOffset imageIDOffset = default(StringOffset), StringOffset nickNameOffset = default(StringOffset), long level = 0L, StringOffset frameIDOffset = default(StringOffset), StringOffset nameStyleOffset = default(StringOffset))
		{
			return default(Offset<TeamRequest>);
		}

		// Token: 0x0600723E RID: 29246 RVA: 0x0002407A File Offset: 0x0002227A
		public static void StartTeamRequest(FlatBufferBuilder builder)
		{
		}

		// Token: 0x0600723F RID: 29247 RVA: 0x0002407C File Offset: 0x0002227C
		public static void AddUserPublicID(FlatBufferBuilder builder, StringOffset userPublicIDOffset)
		{
		}

		// Token: 0x06007240 RID: 29248 RVA: 0x0002407E File Offset: 0x0002227E
		public static void AddTeamID(FlatBufferBuilder builder, StringOffset teamIDOffset)
		{
		}

		// Token: 0x06007241 RID: 29249 RVA: 0x00024080 File Offset: 0x00022280
		public static void AddRequestedAt(FlatBufferBuilder builder, long requestedAt)
		{
		}

		// Token: 0x06007242 RID: 29250 RVA: 0x00024082 File Offset: 0x00022282
		public static void AddImageUrl(FlatBufferBuilder builder, StringOffset imageUrlOffset)
		{
		}

		// Token: 0x06007243 RID: 29251 RVA: 0x00024084 File Offset: 0x00022284
		public static void AddImageID(FlatBufferBuilder builder, StringOffset imageIDOffset)
		{
		}

		// Token: 0x06007244 RID: 29252 RVA: 0x00024086 File Offset: 0x00022286
		public static void AddNickName(FlatBufferBuilder builder, StringOffset nickNameOffset)
		{
		}

		// Token: 0x06007245 RID: 29253 RVA: 0x00024088 File Offset: 0x00022288
		public static void AddLevel(FlatBufferBuilder builder, long level)
		{
		}

		// Token: 0x06007246 RID: 29254 RVA: 0x0002408A File Offset: 0x0002228A
		public static void AddFrameID(FlatBufferBuilder builder, StringOffset frameIDOffset)
		{
		}

		// Token: 0x06007247 RID: 29255 RVA: 0x0002408C File Offset: 0x0002228C
		public static void AddNameStyle(FlatBufferBuilder builder, StringOffset nameStyleOffset)
		{
		}

		// Token: 0x06007248 RID: 29256 RVA: 0x0002BFBC File Offset: 0x0002A1BC
		public static Offset<TeamRequest> EndTeamRequest(FlatBufferBuilder builder)
		{
			return default(Offset<TeamRequest>);
		}

		// Token: 0x04004023 RID: 16419
		private Table __p;
	}
}
