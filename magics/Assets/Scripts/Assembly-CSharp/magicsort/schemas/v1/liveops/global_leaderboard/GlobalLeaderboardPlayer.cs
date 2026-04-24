using System;
using Google.FlatBuffers;

namespace magicsort.schemas.v1.liveops.global_leaderboard
{
	// Token: 0x02000CDD RID: 3293
	public struct GlobalLeaderboardPlayer : IFlatbufferObject
	{
		// Token: 0x170015EF RID: 5615
		// (get) Token: 0x060075ED RID: 30189 RVA: 0x000246E9 File Offset: 0x000228E9
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060075EE RID: 30190 RVA: 0x000246EC File Offset: 0x000228EC
		public static void ValidateVersion()
		{
		}

		// Token: 0x060075EF RID: 30191 RVA: 0x0002DCB4 File Offset: 0x0002BEB4
		public static GlobalLeaderboardPlayer GetRootAsGlobalLeaderboardPlayer(ByteBuffer _bb)
		{
			return default(GlobalLeaderboardPlayer);
		}

		// Token: 0x060075F0 RID: 30192 RVA: 0x0002DCCC File Offset: 0x0002BECC
		public static GlobalLeaderboardPlayer GetRootAsGlobalLeaderboardPlayer(ByteBuffer _bb, GlobalLeaderboardPlayer obj)
		{
			return default(GlobalLeaderboardPlayer);
		}

		// Token: 0x060075F1 RID: 30193 RVA: 0x000246EE File Offset: 0x000228EE
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x060075F2 RID: 30194 RVA: 0x0002DCE4 File Offset: 0x0002BEE4
		public GlobalLeaderboardPlayer __assign(int _i, ByteBuffer _bb)
		{
			return default(GlobalLeaderboardPlayer);
		}

		// Token: 0x170015F0 RID: 5616
		// (get) Token: 0x060075F3 RID: 30195 RVA: 0x000246F0 File Offset: 0x000228F0
		public string UserPublicID
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060075F4 RID: 30196 RVA: 0x0002DCFC File Offset: 0x0002BEFC
		public ArraySegment<byte>? GetUserPublicIDBytes()
		{
			return null;
		}

		// Token: 0x060075F5 RID: 30197 RVA: 0x000246F3 File Offset: 0x000228F3
		public byte[] GetUserPublicIDArray()
		{
			return null;
		}

		// Token: 0x170015F1 RID: 5617
		// (get) Token: 0x060075F6 RID: 30198 RVA: 0x000246F6 File Offset: 0x000228F6
		public string NickName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060075F7 RID: 30199 RVA: 0x0002DD14 File Offset: 0x0002BF14
		public ArraySegment<byte>? GetNickNameBytes()
		{
			return null;
		}

		// Token: 0x060075F8 RID: 30200 RVA: 0x000246F9 File Offset: 0x000228F9
		public byte[] GetNickNameArray()
		{
			return null;
		}

		// Token: 0x170015F2 RID: 5618
		// (get) Token: 0x060075F9 RID: 30201 RVA: 0x000246FC File Offset: 0x000228FC
		public long Score
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x170015F3 RID: 5619
		// (get) Token: 0x060075FA RID: 30202 RVA: 0x00024700 File Offset: 0x00022900
		public long Rank
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x170015F4 RID: 5620
		// (get) Token: 0x060075FB RID: 30203 RVA: 0x00024704 File Offset: 0x00022904
		public bool IsMe
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170015F5 RID: 5621
		// (get) Token: 0x060075FC RID: 30204 RVA: 0x00024707 File Offset: 0x00022907
		public string ImageUrl
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060075FD RID: 30205 RVA: 0x0002DD2C File Offset: 0x0002BF2C
		public ArraySegment<byte>? GetImageUrlBytes()
		{
			return null;
		}

		// Token: 0x060075FE RID: 30206 RVA: 0x0002470A File Offset: 0x0002290A
		public byte[] GetImageUrlArray()
		{
			return null;
		}

		// Token: 0x170015F6 RID: 5622
		// (get) Token: 0x060075FF RID: 30207 RVA: 0x0002470D File Offset: 0x0002290D
		public string ImageID
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007600 RID: 30208 RVA: 0x0002DD44 File Offset: 0x0002BF44
		public ArraySegment<byte>? GetImageIDBytes()
		{
			return null;
		}

		// Token: 0x06007601 RID: 30209 RVA: 0x00024710 File Offset: 0x00022910
		public byte[] GetImageIDArray()
		{
			return null;
		}

		// Token: 0x06007602 RID: 30210 RVA: 0x0002DD5C File Offset: 0x0002BF5C
		public static Offset<GlobalLeaderboardPlayer> CreateGlobalLeaderboardPlayer(FlatBufferBuilder builder, StringOffset userPublicIDOffset = default(StringOffset), StringOffset nickNameOffset = default(StringOffset), long score = 0L, long rank = 0L, bool isMe = false, StringOffset imageUrlOffset = default(StringOffset), StringOffset imageIDOffset = default(StringOffset))
		{
			return default(Offset<GlobalLeaderboardPlayer>);
		}

		// Token: 0x06007603 RID: 30211 RVA: 0x00024713 File Offset: 0x00022913
		public static void StartGlobalLeaderboardPlayer(FlatBufferBuilder builder)
		{
		}

		// Token: 0x06007604 RID: 30212 RVA: 0x00024715 File Offset: 0x00022915
		public static void AddUserPublicID(FlatBufferBuilder builder, StringOffset userPublicIDOffset)
		{
		}

		// Token: 0x06007605 RID: 30213 RVA: 0x00024717 File Offset: 0x00022917
		public static void AddNickName(FlatBufferBuilder builder, StringOffset nickNameOffset)
		{
		}

		// Token: 0x06007606 RID: 30214 RVA: 0x00024719 File Offset: 0x00022919
		public static void AddScore(FlatBufferBuilder builder, long score)
		{
		}

		// Token: 0x06007607 RID: 30215 RVA: 0x0002471B File Offset: 0x0002291B
		public static void AddRank(FlatBufferBuilder builder, long rank)
		{
		}

		// Token: 0x06007608 RID: 30216 RVA: 0x0002471D File Offset: 0x0002291D
		public static void AddIsMe(FlatBufferBuilder builder, bool isMe)
		{
		}

		// Token: 0x06007609 RID: 30217 RVA: 0x0002471F File Offset: 0x0002291F
		public static void AddImageUrl(FlatBufferBuilder builder, StringOffset imageUrlOffset)
		{
		}

		// Token: 0x0600760A RID: 30218 RVA: 0x00024721 File Offset: 0x00022921
		public static void AddImageID(FlatBufferBuilder builder, StringOffset imageIDOffset)
		{
		}

		// Token: 0x0600760B RID: 30219 RVA: 0x0002DD74 File Offset: 0x0002BF74
		public static Offset<GlobalLeaderboardPlayer> EndGlobalLeaderboardPlayer(FlatBufferBuilder builder)
		{
			return default(Offset<GlobalLeaderboardPlayer>);
		}

		// Token: 0x0400404D RID: 16461
		private Table __p;
	}
}
