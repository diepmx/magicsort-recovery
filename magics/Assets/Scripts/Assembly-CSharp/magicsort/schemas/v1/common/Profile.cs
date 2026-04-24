using System;
using Google.FlatBuffers;

namespace magicsort.schemas.v1.common
{
	// Token: 0x02000D13 RID: 3347
	public struct Profile : IFlatbufferObject
	{
		// Token: 0x17001689 RID: 5769
		// (get) Token: 0x06007881 RID: 30849 RVA: 0x00024B65 File Offset: 0x00022D65
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007882 RID: 30850 RVA: 0x00024B68 File Offset: 0x00022D68
		public static void ValidateVersion()
		{
		}

		// Token: 0x06007883 RID: 30851 RVA: 0x0002F16C File Offset: 0x0002D36C
		public static Profile GetRootAsProfile(ByteBuffer _bb)
		{
			return default(Profile);
		}

		// Token: 0x06007884 RID: 30852 RVA: 0x0002F184 File Offset: 0x0002D384
		public static Profile GetRootAsProfile(ByteBuffer _bb, Profile obj)
		{
			return default(Profile);
		}

		// Token: 0x06007885 RID: 30853 RVA: 0x00024B6A File Offset: 0x00022D6A
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x06007886 RID: 30854 RVA: 0x0002F19C File Offset: 0x0002D39C
		public Profile __assign(int _i, ByteBuffer _bb)
		{
			return default(Profile);
		}

		// Token: 0x1700168A RID: 5770
		// (get) Token: 0x06007887 RID: 30855 RVA: 0x00024B6C File Offset: 0x00022D6C
		public string UserPublicID
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007888 RID: 30856 RVA: 0x0002F1B4 File Offset: 0x0002D3B4
		public ArraySegment<byte>? GetUserPublicIDBytes()
		{
			return null;
		}

		// Token: 0x06007889 RID: 30857 RVA: 0x00024B6F File Offset: 0x00022D6F
		public byte[] GetUserPublicIDArray()
		{
			return null;
		}

		// Token: 0x1700168B RID: 5771
		// (get) Token: 0x0600788A RID: 30858 RVA: 0x00024B72 File Offset: 0x00022D72
		public string UserName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600788B RID: 30859 RVA: 0x0002F1CC File Offset: 0x0002D3CC
		public ArraySegment<byte>? GetUserNameBytes()
		{
			return null;
		}

		// Token: 0x0600788C RID: 30860 RVA: 0x00024B75 File Offset: 0x00022D75
		public byte[] GetUserNameArray()
		{
			return null;
		}

		// Token: 0x1700168C RID: 5772
		// (get) Token: 0x0600788D RID: 30861 RVA: 0x00024B78 File Offset: 0x00022D78
		public long Level
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x1700168D RID: 5773
		// (get) Token: 0x0600788E RID: 30862 RVA: 0x00024B7C File Offset: 0x00022D7C
		public long FirstTryWinCount
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x1700168E RID: 5774
		// (get) Token: 0x0600788F RID: 30863 RVA: 0x00024B80 File Offset: 0x00022D80
		public long WeeklyWinCount
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x1700168F RID: 5775
		// (get) Token: 0x06007890 RID: 30864 RVA: 0x00024B84 File Offset: 0x00022D84
		public long MagicStreakWinCount
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x17001690 RID: 5776
		// (get) Token: 0x06007891 RID: 30865 RVA: 0x00024B88 File Offset: 0x00022D88
		public long BroomMaxWinStreak
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x17001691 RID: 5777
		// (get) Token: 0x06007892 RID: 30866 RVA: 0x00024B8C File Offset: 0x00022D8C
		public long JetpackWinCount
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x17001692 RID: 5778
		// (get) Token: 0x06007893 RID: 30867 RVA: 0x00024B90 File Offset: 0x00022D90
		public long SkyJumpWinCount
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x17001693 RID: 5779
		// (get) Token: 0x06007894 RID: 30868 RVA: 0x00024B94 File Offset: 0x00022D94
		public long ChampionsBronzeWins
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x17001694 RID: 5780
		// (get) Token: 0x06007895 RID: 30869 RVA: 0x00024B98 File Offset: 0x00022D98
		public long ChampionsSilverWins
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x17001695 RID: 5781
		// (get) Token: 0x06007896 RID: 30870 RVA: 0x00024B9C File Offset: 0x00022D9C
		public long ChampionsGoldWins
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x17001696 RID: 5782
		// (get) Token: 0x06007897 RID: 30871 RVA: 0x00024BA0 File Offset: 0x00022DA0
		public long ChampionsEmeraldWins
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x17001697 RID: 5783
		// (get) Token: 0x06007898 RID: 30872 RVA: 0x00024BA4 File Offset: 0x00022DA4
		public long ChampionsDiamondWins
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x17001698 RID: 5784
		// (get) Token: 0x06007899 RID: 30873 RVA: 0x00024BA8 File Offset: 0x00022DA8
		public string ImageID
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600789A RID: 30874 RVA: 0x0002F1E4 File Offset: 0x0002D3E4
		public ArraySegment<byte>? GetImageIDBytes()
		{
			return null;
		}

		// Token: 0x0600789B RID: 30875 RVA: 0x00024BAB File Offset: 0x00022DAB
		public byte[] GetImageIDArray()
		{
			return null;
		}

		// Token: 0x17001699 RID: 5785
		// (get) Token: 0x0600789C RID: 30876 RVA: 0x00024BAE File Offset: 0x00022DAE
		public string ImageUrl
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600789D RID: 30877 RVA: 0x0002F1FC File Offset: 0x0002D3FC
		public ArraySegment<byte>? GetImageUrlBytes()
		{
			return null;
		}

		// Token: 0x0600789E RID: 30878 RVA: 0x00024BB1 File Offset: 0x00022DB1
		public byte[] GetImageUrlArray()
		{
			return null;
		}

		// Token: 0x1700169A RID: 5786
		// (get) Token: 0x0600789F RID: 30879 RVA: 0x00024BB4 File Offset: 0x00022DB4
		public string CurrentTeamID
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060078A0 RID: 30880 RVA: 0x0002F214 File Offset: 0x0002D414
		public ArraySegment<byte>? GetCurrentTeamIDBytes()
		{
			return null;
		}

		// Token: 0x060078A1 RID: 30881 RVA: 0x00024BB7 File Offset: 0x00022DB7
		public byte[] GetCurrentTeamIDArray()
		{
			return null;
		}

		// Token: 0x1700169B RID: 5787
		// (get) Token: 0x060078A2 RID: 30882 RVA: 0x00024BBA File Offset: 0x00022DBA
		public string CurrentTeamName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060078A3 RID: 30883 RVA: 0x0002F22C File Offset: 0x0002D42C
		public ArraySegment<byte>? GetCurrentTeamNameBytes()
		{
			return null;
		}

		// Token: 0x060078A4 RID: 30884 RVA: 0x00024BBD File Offset: 0x00022DBD
		public byte[] GetCurrentTeamNameArray()
		{
			return null;
		}

		// Token: 0x1700169C RID: 5788
		// (get) Token: 0x060078A5 RID: 30885 RVA: 0x00024BC0 File Offset: 0x00022DC0
		public long CurrentTeamBadge
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x1700169D RID: 5789
		// (get) Token: 0x060078A6 RID: 30886 RVA: 0x00024BC4 File Offset: 0x00022DC4
		public string TokenID
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060078A7 RID: 30887 RVA: 0x0002F244 File Offset: 0x0002D444
		public ArraySegment<byte>? GetTokenIDBytes()
		{
			return null;
		}

		// Token: 0x060078A8 RID: 30888 RVA: 0x00024BC7 File Offset: 0x00022DC7
		public byte[] GetTokenIDArray()
		{
			return null;
		}

		// Token: 0x1700169E RID: 5790
		// (get) Token: 0x060078A9 RID: 30889 RVA: 0x00024BCA File Offset: 0x00022DCA
		public string FrameID
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060078AA RID: 30890 RVA: 0x0002F25C File Offset: 0x0002D45C
		public ArraySegment<byte>? GetFrameIDBytes()
		{
			return null;
		}

		// Token: 0x060078AB RID: 30891 RVA: 0x00024BCD File Offset: 0x00022DCD
		public byte[] GetFrameIDArray()
		{
			return null;
		}

		// Token: 0x1700169F RID: 5791
		// (get) Token: 0x060078AC RID: 30892 RVA: 0x00024BD0 File Offset: 0x00022DD0
		public string NameStyle
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060078AD RID: 30893 RVA: 0x0002F274 File Offset: 0x0002D474
		public ArraySegment<byte>? GetNameStyleBytes()
		{
			return null;
		}

		// Token: 0x060078AE RID: 30894 RVA: 0x00024BD3 File Offset: 0x00022DD3
		public byte[] GetNameStyleArray()
		{
			return null;
		}

		// Token: 0x060078AF RID: 30895 RVA: 0x0002F28C File Offset: 0x0002D48C
		public static Offset<Profile> CreateProfile(FlatBufferBuilder builder, StringOffset userPublicIDOffset = default(StringOffset), StringOffset userNameOffset = default(StringOffset), long level = 0L, long firstTryWinCount = 0L, long weeklyWinCount = 0L, long magicStreakWinCount = 0L, long broomMaxWinStreak = 0L, long jetpackWinCount = 0L, long skyJumpWinCount = 0L, long championsBronzeWins = 0L, long championsSilverWins = 0L, long championsGoldWins = 0L, long championsEmeraldWins = 0L, long championsDiamondWins = 0L, StringOffset imageIDOffset = default(StringOffset), StringOffset imageUrlOffset = default(StringOffset), StringOffset currentTeamIDOffset = default(StringOffset), StringOffset currentTeamNameOffset = default(StringOffset), long currentTeamBadge = 0L, StringOffset tokenIDOffset = default(StringOffset), StringOffset frameIDOffset = default(StringOffset), StringOffset nameStyleOffset = default(StringOffset))
		{
			return default(Offset<Profile>);
		}

		// Token: 0x060078B0 RID: 30896 RVA: 0x00024BD6 File Offset: 0x00022DD6
		public static void StartProfile(FlatBufferBuilder builder)
		{
		}

		// Token: 0x060078B1 RID: 30897 RVA: 0x00024BD8 File Offset: 0x00022DD8
		public static void AddUserPublicID(FlatBufferBuilder builder, StringOffset userPublicIDOffset)
		{
		}

		// Token: 0x060078B2 RID: 30898 RVA: 0x00024BDA File Offset: 0x00022DDA
		public static void AddUserName(FlatBufferBuilder builder, StringOffset userNameOffset)
		{
		}

		// Token: 0x060078B3 RID: 30899 RVA: 0x00024BDC File Offset: 0x00022DDC
		public static void AddLevel(FlatBufferBuilder builder, long level)
		{
		}

		// Token: 0x060078B4 RID: 30900 RVA: 0x00024BDE File Offset: 0x00022DDE
		public static void AddFirstTryWinCount(FlatBufferBuilder builder, long firstTryWinCount)
		{
		}

		// Token: 0x060078B5 RID: 30901 RVA: 0x00024BE0 File Offset: 0x00022DE0
		public static void AddWeeklyWinCount(FlatBufferBuilder builder, long weeklyWinCount)
		{
		}

		// Token: 0x060078B6 RID: 30902 RVA: 0x00024BE2 File Offset: 0x00022DE2
		public static void AddMagicStreakWinCount(FlatBufferBuilder builder, long magicStreakWinCount)
		{
		}

		// Token: 0x060078B7 RID: 30903 RVA: 0x00024BE4 File Offset: 0x00022DE4
		public static void AddBroomMaxWinStreak(FlatBufferBuilder builder, long broomMaxWinStreak)
		{
		}

		// Token: 0x060078B8 RID: 30904 RVA: 0x00024BE6 File Offset: 0x00022DE6
		public static void AddJetpackWinCount(FlatBufferBuilder builder, long jetpackWinCount)
		{
		}

		// Token: 0x060078B9 RID: 30905 RVA: 0x00024BE8 File Offset: 0x00022DE8
		public static void AddSkyJumpWinCount(FlatBufferBuilder builder, long skyJumpWinCount)
		{
		}

		// Token: 0x060078BA RID: 30906 RVA: 0x00024BEA File Offset: 0x00022DEA
		public static void AddChampionsBronzeWins(FlatBufferBuilder builder, long championsBronzeWins)
		{
		}

		// Token: 0x060078BB RID: 30907 RVA: 0x00024BEC File Offset: 0x00022DEC
		public static void AddChampionsSilverWins(FlatBufferBuilder builder, long championsSilverWins)
		{
		}

		// Token: 0x060078BC RID: 30908 RVA: 0x00024BEE File Offset: 0x00022DEE
		public static void AddChampionsGoldWins(FlatBufferBuilder builder, long championsGoldWins)
		{
		}

		// Token: 0x060078BD RID: 30909 RVA: 0x00024BF0 File Offset: 0x00022DF0
		public static void AddChampionsEmeraldWins(FlatBufferBuilder builder, long championsEmeraldWins)
		{
		}

		// Token: 0x060078BE RID: 30910 RVA: 0x00024BF2 File Offset: 0x00022DF2
		public static void AddChampionsDiamondWins(FlatBufferBuilder builder, long championsDiamondWins)
		{
		}

		// Token: 0x060078BF RID: 30911 RVA: 0x00024BF4 File Offset: 0x00022DF4
		public static void AddImageID(FlatBufferBuilder builder, StringOffset imageIDOffset)
		{
		}

		// Token: 0x060078C0 RID: 30912 RVA: 0x00024BF6 File Offset: 0x00022DF6
		public static void AddImageUrl(FlatBufferBuilder builder, StringOffset imageUrlOffset)
		{
		}

		// Token: 0x060078C1 RID: 30913 RVA: 0x00024BF8 File Offset: 0x00022DF8
		public static void AddCurrentTeamID(FlatBufferBuilder builder, StringOffset currentTeamIDOffset)
		{
		}

		// Token: 0x060078C2 RID: 30914 RVA: 0x00024BFA File Offset: 0x00022DFA
		public static void AddCurrentTeamName(FlatBufferBuilder builder, StringOffset currentTeamNameOffset)
		{
		}

		// Token: 0x060078C3 RID: 30915 RVA: 0x00024BFC File Offset: 0x00022DFC
		public static void AddCurrentTeamBadge(FlatBufferBuilder builder, long currentTeamBadge)
		{
		}

		// Token: 0x060078C4 RID: 30916 RVA: 0x00024BFE File Offset: 0x00022DFE
		public static void AddTokenID(FlatBufferBuilder builder, StringOffset tokenIDOffset)
		{
		}

		// Token: 0x060078C5 RID: 30917 RVA: 0x00024C00 File Offset: 0x00022E00
		public static void AddFrameID(FlatBufferBuilder builder, StringOffset frameIDOffset)
		{
		}

		// Token: 0x060078C6 RID: 30918 RVA: 0x00024C02 File Offset: 0x00022E02
		public static void AddNameStyle(FlatBufferBuilder builder, StringOffset nameStyleOffset)
		{
		}

		// Token: 0x060078C7 RID: 30919 RVA: 0x0002F2A4 File Offset: 0x0002D4A4
		public static Offset<Profile> EndProfile(FlatBufferBuilder builder)
		{
			return default(Offset<Profile>);
		}

		// Token: 0x04004071 RID: 16497
		private Table __p;
	}
}
