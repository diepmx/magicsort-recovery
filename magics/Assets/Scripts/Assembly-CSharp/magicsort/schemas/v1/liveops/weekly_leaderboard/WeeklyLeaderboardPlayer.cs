using System;
using Google.FlatBuffers;

namespace magicsort.schemas.v1.liveops.weekly_leaderboard
{
	// Token: 0x02000CB8 RID: 3256
	public struct WeeklyLeaderboardPlayer : IFlatbufferObject
	{
		// Token: 0x1700156F RID: 5487
		// (get) Token: 0x060073C0 RID: 29632 RVA: 0x0002431D File Offset: 0x0002251D
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060073C1 RID: 29633 RVA: 0x00024320 File Offset: 0x00022520
		public static void ValidateVersion()
		{
		}

		// Token: 0x060073C2 RID: 29634 RVA: 0x0002CB44 File Offset: 0x0002AD44
		public static WeeklyLeaderboardPlayer GetRootAsWeeklyLeaderboardPlayer(ByteBuffer _bb)
		{
			return default(WeeklyLeaderboardPlayer);
		}

		// Token: 0x060073C3 RID: 29635 RVA: 0x0002CB5C File Offset: 0x0002AD5C
		public static WeeklyLeaderboardPlayer GetRootAsWeeklyLeaderboardPlayer(ByteBuffer _bb, WeeklyLeaderboardPlayer obj)
		{
			return default(WeeklyLeaderboardPlayer);
		}

		// Token: 0x060073C4 RID: 29636 RVA: 0x00024322 File Offset: 0x00022522
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x060073C5 RID: 29637 RVA: 0x0002CB74 File Offset: 0x0002AD74
		public WeeklyLeaderboardPlayer __assign(int _i, ByteBuffer _bb)
		{
			return default(WeeklyLeaderboardPlayer);
		}

		// Token: 0x17001570 RID: 5488
		// (get) Token: 0x060073C6 RID: 29638 RVA: 0x00024324 File Offset: 0x00022524
		public string PublicID
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060073C7 RID: 29639 RVA: 0x0002CB8C File Offset: 0x0002AD8C
		public ArraySegment<byte>? GetPublicIDBytes()
		{
			return null;
		}

		// Token: 0x060073C8 RID: 29640 RVA: 0x00024327 File Offset: 0x00022527
		public byte[] GetPublicIDArray()
		{
			return null;
		}

		// Token: 0x17001571 RID: 5489
		// (get) Token: 0x060073C9 RID: 29641 RVA: 0x0002432A File Offset: 0x0002252A
		public string Nickname
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060073CA RID: 29642 RVA: 0x0002CBA4 File Offset: 0x0002ADA4
		public ArraySegment<byte>? GetNicknameBytes()
		{
			return null;
		}

		// Token: 0x060073CB RID: 29643 RVA: 0x0002432D File Offset: 0x0002252D
		public byte[] GetNicknameArray()
		{
			return null;
		}

		// Token: 0x17001572 RID: 5490
		// (get) Token: 0x060073CC RID: 29644 RVA: 0x00024330 File Offset: 0x00022530
		public long Score
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x17001573 RID: 5491
		// (get) Token: 0x060073CD RID: 29645 RVA: 0x00024334 File Offset: 0x00022534
		public long Rank
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x17001574 RID: 5492
		// (get) Token: 0x060073CE RID: 29646 RVA: 0x00024338 File Offset: 0x00022538
		public bool IsBot
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001575 RID: 5493
		// (get) Token: 0x060073CF RID: 29647 RVA: 0x0002433B File Offset: 0x0002253B
		public bool IsMe
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001576 RID: 5494
		// (get) Token: 0x060073D0 RID: 29648 RVA: 0x0002433E File Offset: 0x0002253E
		public string ImageUrl
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060073D1 RID: 29649 RVA: 0x0002CBBC File Offset: 0x0002ADBC
		public ArraySegment<byte>? GetImageUrlBytes()
		{
			return null;
		}

		// Token: 0x060073D2 RID: 29650 RVA: 0x00024341 File Offset: 0x00022541
		public byte[] GetImageUrlArray()
		{
			return null;
		}

		// Token: 0x17001577 RID: 5495
		// (get) Token: 0x060073D3 RID: 29651 RVA: 0x00024344 File Offset: 0x00022544
		public string ImageID
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060073D4 RID: 29652 RVA: 0x0002CBD4 File Offset: 0x0002ADD4
		public ArraySegment<byte>? GetImageIDBytes()
		{
			return null;
		}

		// Token: 0x060073D5 RID: 29653 RVA: 0x00024347 File Offset: 0x00022547
		public byte[] GetImageIDArray()
		{
			return null;
		}

		// Token: 0x060073D6 RID: 29654 RVA: 0x0002CBEC File Offset: 0x0002ADEC
		public static Offset<WeeklyLeaderboardPlayer> CreateWeeklyLeaderboardPlayer(FlatBufferBuilder builder, StringOffset PublicIDOffset = default(StringOffset), StringOffset NicknameOffset = default(StringOffset), long Score = 0L, long Rank = 0L, bool IsBot = false, bool IsMe = false, StringOffset ImageUrlOffset = default(StringOffset), StringOffset ImageIDOffset = default(StringOffset))
		{
			return default(Offset<WeeklyLeaderboardPlayer>);
		}

		// Token: 0x060073D7 RID: 29655 RVA: 0x0002434A File Offset: 0x0002254A
		public static void StartWeeklyLeaderboardPlayer(FlatBufferBuilder builder)
		{
		}

		// Token: 0x060073D8 RID: 29656 RVA: 0x0002434C File Offset: 0x0002254C
		public static void AddPublicID(FlatBufferBuilder builder, StringOffset publicIDOffset)
		{
		}

		// Token: 0x060073D9 RID: 29657 RVA: 0x0002434E File Offset: 0x0002254E
		public static void AddNickname(FlatBufferBuilder builder, StringOffset nicknameOffset)
		{
		}

		// Token: 0x060073DA RID: 29658 RVA: 0x00024350 File Offset: 0x00022550
		public static void AddScore(FlatBufferBuilder builder, long score)
		{
		}

		// Token: 0x060073DB RID: 29659 RVA: 0x00024352 File Offset: 0x00022552
		public static void AddRank(FlatBufferBuilder builder, long rank)
		{
		}

		// Token: 0x060073DC RID: 29660 RVA: 0x00024354 File Offset: 0x00022554
		public static void AddIsBot(FlatBufferBuilder builder, bool isBot)
		{
		}

		// Token: 0x060073DD RID: 29661 RVA: 0x00024356 File Offset: 0x00022556
		public static void AddIsMe(FlatBufferBuilder builder, bool isMe)
		{
		}

		// Token: 0x060073DE RID: 29662 RVA: 0x00024358 File Offset: 0x00022558
		public static void AddImageUrl(FlatBufferBuilder builder, StringOffset imageUrlOffset)
		{
		}

		// Token: 0x060073DF RID: 29663 RVA: 0x0002435A File Offset: 0x0002255A
		public static void AddImageID(FlatBufferBuilder builder, StringOffset imageIDOffset)
		{
		}

		// Token: 0x060073E0 RID: 29664 RVA: 0x0002CC04 File Offset: 0x0002AE04
		public static Offset<WeeklyLeaderboardPlayer> EndWeeklyLeaderboardPlayer(FlatBufferBuilder builder)
		{
			return default(Offset<WeeklyLeaderboardPlayer>);
		}

		// Token: 0x04004035 RID: 16437
		private Table __p;
	}
}
