using System;
using Google.FlatBuffers;

namespace magicsort.schemas.v1.common
{
	// Token: 0x02000D19 RID: 3353
	public struct StreakLeaderboardPlayer : IFlatbufferObject
	{
		// Token: 0x170016A9 RID: 5801
		// (get) Token: 0x060078FB RID: 30971 RVA: 0x00024C4F File Offset: 0x00022E4F
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060078FC RID: 30972 RVA: 0x00024C52 File Offset: 0x00022E52
		public static void ValidateVersion()
		{
		}

		// Token: 0x060078FD RID: 30973 RVA: 0x0002F4CC File Offset: 0x0002D6CC
		public static StreakLeaderboardPlayer GetRootAsStreakLeaderboardPlayer(ByteBuffer _bb)
		{
			return default(StreakLeaderboardPlayer);
		}

		// Token: 0x060078FE RID: 30974 RVA: 0x0002F4E4 File Offset: 0x0002D6E4
		public static StreakLeaderboardPlayer GetRootAsStreakLeaderboardPlayer(ByteBuffer _bb, StreakLeaderboardPlayer obj)
		{
			return default(StreakLeaderboardPlayer);
		}

		// Token: 0x060078FF RID: 30975 RVA: 0x00024C54 File Offset: 0x00022E54
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x06007900 RID: 30976 RVA: 0x0002F4FC File Offset: 0x0002D6FC
		public StreakLeaderboardPlayer __assign(int _i, ByteBuffer _bb)
		{
			return default(StreakLeaderboardPlayer);
		}

		// Token: 0x170016AA RID: 5802
		// (get) Token: 0x06007901 RID: 30977 RVA: 0x00024C56 File Offset: 0x00022E56
		public string PublicID
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007902 RID: 30978 RVA: 0x0002F514 File Offset: 0x0002D714
		public ArraySegment<byte>? GetPublicIDBytes()
		{
			return null;
		}

		// Token: 0x06007903 RID: 30979 RVA: 0x00024C59 File Offset: 0x00022E59
		public byte[] GetPublicIDArray()
		{
			return null;
		}

		// Token: 0x170016AB RID: 5803
		// (get) Token: 0x06007904 RID: 30980 RVA: 0x00024C5C File Offset: 0x00022E5C
		public string Nickname
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007905 RID: 30981 RVA: 0x0002F52C File Offset: 0x0002D72C
		public ArraySegment<byte>? GetNicknameBytes()
		{
			return null;
		}

		// Token: 0x06007906 RID: 30982 RVA: 0x00024C5F File Offset: 0x00022E5F
		public byte[] GetNicknameArray()
		{
			return null;
		}

		// Token: 0x170016AC RID: 5804
		// (get) Token: 0x06007907 RID: 30983 RVA: 0x00024C62 File Offset: 0x00022E62
		public long Score
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x170016AD RID: 5805
		// (get) Token: 0x06007908 RID: 30984 RVA: 0x00024C66 File Offset: 0x00022E66
		public long Rank
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x170016AE RID: 5806
		// (get) Token: 0x06007909 RID: 30985 RVA: 0x00024C6A File Offset: 0x00022E6A
		public bool IsBot
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170016AF RID: 5807
		// (get) Token: 0x0600790A RID: 30986 RVA: 0x00024C6D File Offset: 0x00022E6D
		public bool IsMe
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170016B0 RID: 5808
		// (get) Token: 0x0600790B RID: 30987 RVA: 0x00024C70 File Offset: 0x00022E70
		public string ImageUrl
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600790C RID: 30988 RVA: 0x0002F544 File Offset: 0x0002D744
		public ArraySegment<byte>? GetImageUrlBytes()
		{
			return null;
		}

		// Token: 0x0600790D RID: 30989 RVA: 0x00024C73 File Offset: 0x00022E73
		public byte[] GetImageUrlArray()
		{
			return null;
		}

		// Token: 0x170016B1 RID: 5809
		// (get) Token: 0x0600790E RID: 30990 RVA: 0x00024C76 File Offset: 0x00022E76
		public string ImageID
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600790F RID: 30991 RVA: 0x0002F55C File Offset: 0x0002D75C
		public ArraySegment<byte>? GetImageIDBytes()
		{
			return null;
		}

		// Token: 0x06007910 RID: 30992 RVA: 0x00024C79 File Offset: 0x00022E79
		public byte[] GetImageIDArray()
		{
			return null;
		}

		// Token: 0x06007911 RID: 30993 RVA: 0x0002F574 File Offset: 0x0002D774
		public static Offset<StreakLeaderboardPlayer> CreateStreakLeaderboardPlayer(FlatBufferBuilder builder, StringOffset PublicIDOffset = default(StringOffset), StringOffset NicknameOffset = default(StringOffset), long Score = 0L, long Rank = 0L, bool IsBot = false, bool IsMe = false, StringOffset ImageUrlOffset = default(StringOffset), StringOffset ImageIDOffset = default(StringOffset))
		{
			return default(Offset<StreakLeaderboardPlayer>);
		}

		// Token: 0x06007912 RID: 30994 RVA: 0x00024C7C File Offset: 0x00022E7C
		public static void StartStreakLeaderboardPlayer(FlatBufferBuilder builder)
		{
		}

		// Token: 0x06007913 RID: 30995 RVA: 0x00024C7E File Offset: 0x00022E7E
		public static void AddPublicID(FlatBufferBuilder builder, StringOffset publicIDOffset)
		{
		}

		// Token: 0x06007914 RID: 30996 RVA: 0x00024C80 File Offset: 0x00022E80
		public static void AddNickname(FlatBufferBuilder builder, StringOffset nicknameOffset)
		{
		}

		// Token: 0x06007915 RID: 30997 RVA: 0x00024C82 File Offset: 0x00022E82
		public static void AddScore(FlatBufferBuilder builder, long score)
		{
		}

		// Token: 0x06007916 RID: 30998 RVA: 0x00024C84 File Offset: 0x00022E84
		public static void AddRank(FlatBufferBuilder builder, long rank)
		{
		}

		// Token: 0x06007917 RID: 30999 RVA: 0x00024C86 File Offset: 0x00022E86
		public static void AddIsBot(FlatBufferBuilder builder, bool isBot)
		{
		}

		// Token: 0x06007918 RID: 31000 RVA: 0x00024C88 File Offset: 0x00022E88
		public static void AddIsMe(FlatBufferBuilder builder, bool isMe)
		{
		}

		// Token: 0x06007919 RID: 31001 RVA: 0x00024C8A File Offset: 0x00022E8A
		public static void AddImageUrl(FlatBufferBuilder builder, StringOffset imageUrlOffset)
		{
		}

		// Token: 0x0600791A RID: 31002 RVA: 0x00024C8C File Offset: 0x00022E8C
		public static void AddImageID(FlatBufferBuilder builder, StringOffset imageIDOffset)
		{
		}

		// Token: 0x0600791B RID: 31003 RVA: 0x0002F58C File Offset: 0x0002D78C
		public static Offset<StreakLeaderboardPlayer> EndStreakLeaderboardPlayer(FlatBufferBuilder builder)
		{
			return default(Offset<StreakLeaderboardPlayer>);
		}

		// Token: 0x04004074 RID: 16500
		private Table __p;
	}
}
