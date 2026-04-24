using System;
using Google.FlatBuffers;

namespace magicsort.schemas.v1.liveops.champions_league
{
	public struct ChampionsLeagueLeaderboardPlayer : IFlatbufferObject
	{
		private Table __p;

		public ByteBuffer ByteBuffer => null;

		public string UserPublicId => null;

		public string UserPublicIdClient => null;

		public string Nickname => null;

		public long Score => 0L;

		public long Rank => 0L;

		public bool IsBot => false;

		public bool IsMe => false;

		public bool IsInDemote => false;

		public bool IsInPromote => false;

		public string ImageUrl => null;

		public string ImageId => null;

		public static void ValidateVersion()
		{
		}

		public static ChampionsLeagueLeaderboardPlayer GetRootAsChampionsLeagueLeaderboardPlayer(ByteBuffer _bb)
		{
			return default(ChampionsLeagueLeaderboardPlayer);
		}

		public static ChampionsLeagueLeaderboardPlayer GetRootAsChampionsLeagueLeaderboardPlayer(ByteBuffer _bb, ChampionsLeagueLeaderboardPlayer obj)
		{
			return default(ChampionsLeagueLeaderboardPlayer);
		}

		public void __init(int _i, ByteBuffer _bb)
		{
		}

		public ChampionsLeagueLeaderboardPlayer __assign(int _i, ByteBuffer _bb)
		{
			return default(ChampionsLeagueLeaderboardPlayer);
		}

		public ArraySegment<byte>? GetUserPublicIdBytes()
		{
			return null;
		}

		public byte[] GetUserPublicIdArray()
		{
			return null;
		}

		public ArraySegment<byte>? GetUserPublicIdClientBytes()
		{
			return null;
		}

		public byte[] GetUserPublicIdClientArray()
		{
			return null;
		}

		public ArraySegment<byte>? GetNicknameBytes()
		{
			return null;
		}

		public byte[] GetNicknameArray()
		{
			return null;
		}

		public ArraySegment<byte>? GetImageUrlBytes()
		{
			return null;
		}

		public byte[] GetImageUrlArray()
		{
			return null;
		}

		public ArraySegment<byte>? GetImageIdBytes()
		{
			return null;
		}

		public byte[] GetImageIdArray()
		{
			return null;
		}

		public static Offset<ChampionsLeagueLeaderboardPlayer> CreateChampionsLeagueLeaderboardPlayer(FlatBufferBuilder builder, StringOffset user_public_idOffset = default(StringOffset), StringOffset user_public_id_clientOffset = default(StringOffset), StringOffset nicknameOffset = default(StringOffset), long score = 0L, long rank = 0L, bool is_bot = false, bool is_me = false, bool is_in_demote = false, bool is_in_promote = false, StringOffset image_urlOffset = default(StringOffset), StringOffset image_idOffset = default(StringOffset))
		{
			return default(Offset<ChampionsLeagueLeaderboardPlayer>);
		}

		public static void StartChampionsLeagueLeaderboardPlayer(FlatBufferBuilder builder)
		{
		}

		public static void AddUserPublicId(FlatBufferBuilder builder, StringOffset userPublicIdOffset)
		{
		}

		public static void AddUserPublicIdClient(FlatBufferBuilder builder, StringOffset userPublicIdClientOffset)
		{
		}

		public static void AddNickname(FlatBufferBuilder builder, StringOffset nicknameOffset)
		{
		}

		public static void AddScore(FlatBufferBuilder builder, long score)
		{
		}

		public static void AddRank(FlatBufferBuilder builder, long rank)
		{
		}

		public static void AddIsBot(FlatBufferBuilder builder, bool isBot)
		{
		}

		public static void AddIsMe(FlatBufferBuilder builder, bool isMe)
		{
		}

		public static void AddIsInDemote(FlatBufferBuilder builder, bool isInDemote)
		{
		}

		public static void AddIsInPromote(FlatBufferBuilder builder, bool isInPromote)
		{
		}

		public static void AddImageUrl(FlatBufferBuilder builder, StringOffset imageUrlOffset)
		{
		}

		public static void AddImageId(FlatBufferBuilder builder, StringOffset imageIdOffset)
		{
		}

		public static Offset<ChampionsLeagueLeaderboardPlayer> EndChampionsLeagueLeaderboardPlayer(FlatBufferBuilder builder)
		{
			return default(Offset<ChampionsLeagueLeaderboardPlayer>);
		}
	}
}
