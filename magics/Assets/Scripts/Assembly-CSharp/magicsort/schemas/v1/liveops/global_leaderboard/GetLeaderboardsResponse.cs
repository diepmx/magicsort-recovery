using System;
using Google.FlatBuffers;

namespace magicsort.schemas.v1.liveops.global_leaderboard
{
	// Token: 0x02000CDB RID: 3291
	public struct GetLeaderboardsResponse : IFlatbufferObject
	{
		// Token: 0x170015EB RID: 5611
		// (get) Token: 0x060075CC RID: 30156 RVA: 0x000246C0 File Offset: 0x000228C0
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060075CD RID: 30157 RVA: 0x000246C3 File Offset: 0x000228C3
		public static void ValidateVersion()
		{
		}

		// Token: 0x060075CE RID: 30158 RVA: 0x0002DB34 File Offset: 0x0002BD34
		public static GetLeaderboardsResponse GetRootAsGetLeaderboardsResponse(ByteBuffer _bb)
		{
			return default(GetLeaderboardsResponse);
		}

		// Token: 0x060075CF RID: 30159 RVA: 0x0002DB4C File Offset: 0x0002BD4C
		public static GetLeaderboardsResponse GetRootAsGetLeaderboardsResponse(ByteBuffer _bb, GetLeaderboardsResponse obj)
		{
			return default(GetLeaderboardsResponse);
		}

		// Token: 0x060075D0 RID: 30160 RVA: 0x000246C5 File Offset: 0x000228C5
		public static bool VerifyGetLeaderboardsResponse(ByteBuffer _bb)
		{
			return false;
		}

		// Token: 0x060075D1 RID: 30161 RVA: 0x000246C8 File Offset: 0x000228C8
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x060075D2 RID: 30162 RVA: 0x0002DB64 File Offset: 0x0002BD64
		public GetLeaderboardsResponse __assign(int _i, ByteBuffer _bb)
		{
			return default(GetLeaderboardsResponse);
		}

		// Token: 0x060075D3 RID: 30163 RVA: 0x0002DB7C File Offset: 0x0002BD7C
		public GlobalLeaderboardPlayer? GlobalPlayers(int j)
		{
			return null;
		}

		// Token: 0x170015EC RID: 5612
		// (get) Token: 0x060075D4 RID: 30164 RVA: 0x000246CA File Offset: 0x000228CA
		public int GlobalPlayersLength
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x060075D5 RID: 30165 RVA: 0x0002DB94 File Offset: 0x0002BD94
		public GlobalLeaderboardPlayer? CountryPlayers(int j)
		{
			return null;
		}

		// Token: 0x170015ED RID: 5613
		// (get) Token: 0x060075D6 RID: 30166 RVA: 0x000246CD File Offset: 0x000228CD
		public int CountryPlayersLength
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x170015EE RID: 5614
		// (get) Token: 0x060075D7 RID: 30167 RVA: 0x000246D0 File Offset: 0x000228D0
		public string Country
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060075D8 RID: 30168 RVA: 0x0002DBAC File Offset: 0x0002BDAC
		public ArraySegment<byte>? GetCountryBytes()
		{
			return null;
		}

		// Token: 0x060075D9 RID: 30169 RVA: 0x000246D3 File Offset: 0x000228D3
		public byte[] GetCountryArray()
		{
			return null;
		}

		// Token: 0x060075DA RID: 30170 RVA: 0x0002DBC4 File Offset: 0x0002BDC4
		public static Offset<GetLeaderboardsResponse> CreateGetLeaderboardsResponse(FlatBufferBuilder builder, VectorOffset globalPlayersOffset = default(VectorOffset), VectorOffset countryPlayersOffset = default(VectorOffset), StringOffset countryOffset = default(StringOffset))
		{
			return default(Offset<GetLeaderboardsResponse>);
		}

		// Token: 0x060075DB RID: 30171 RVA: 0x000246D6 File Offset: 0x000228D6
		public static void StartGetLeaderboardsResponse(FlatBufferBuilder builder)
		{
		}

		// Token: 0x060075DC RID: 30172 RVA: 0x000246D8 File Offset: 0x000228D8
		public static void AddGlobalPlayers(FlatBufferBuilder builder, VectorOffset globalPlayersOffset)
		{
		}

		// Token: 0x060075DD RID: 30173 RVA: 0x0002DBDC File Offset: 0x0002BDDC
		public static VectorOffset CreateGlobalPlayersVector(FlatBufferBuilder builder, Offset<GlobalLeaderboardPlayer>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060075DE RID: 30174 RVA: 0x0002DBF4 File Offset: 0x0002BDF4
		public static VectorOffset CreateGlobalPlayersVectorBlock(FlatBufferBuilder builder, Offset<GlobalLeaderboardPlayer>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060075DF RID: 30175 RVA: 0x0002DC0C File Offset: 0x0002BE0C
		public static VectorOffset CreateGlobalPlayersVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<GlobalLeaderboardPlayer>> data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060075E0 RID: 30176 RVA: 0x0002DC24 File Offset: 0x0002BE24
		public static VectorOffset CreateGlobalPlayersVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes)
		{
			return default(VectorOffset);
		}

		// Token: 0x060075E1 RID: 30177 RVA: 0x000246DA File Offset: 0x000228DA
		public static void StartGlobalPlayersVector(FlatBufferBuilder builder, int numElems)
		{
		}

		// Token: 0x060075E2 RID: 30178 RVA: 0x000246DC File Offset: 0x000228DC
		public static void AddCountryPlayers(FlatBufferBuilder builder, VectorOffset countryPlayersOffset)
		{
		}

		// Token: 0x060075E3 RID: 30179 RVA: 0x0002DC3C File Offset: 0x0002BE3C
		public static VectorOffset CreateCountryPlayersVector(FlatBufferBuilder builder, Offset<GlobalLeaderboardPlayer>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060075E4 RID: 30180 RVA: 0x0002DC54 File Offset: 0x0002BE54
		public static VectorOffset CreateCountryPlayersVectorBlock(FlatBufferBuilder builder, Offset<GlobalLeaderboardPlayer>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060075E5 RID: 30181 RVA: 0x0002DC6C File Offset: 0x0002BE6C
		public static VectorOffset CreateCountryPlayersVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<GlobalLeaderboardPlayer>> data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060075E6 RID: 30182 RVA: 0x0002DC84 File Offset: 0x0002BE84
		public static VectorOffset CreateCountryPlayersVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes)
		{
			return default(VectorOffset);
		}

		// Token: 0x060075E7 RID: 30183 RVA: 0x000246DE File Offset: 0x000228DE
		public static void StartCountryPlayersVector(FlatBufferBuilder builder, int numElems)
		{
		}

		// Token: 0x060075E8 RID: 30184 RVA: 0x000246E0 File Offset: 0x000228E0
		public static void AddCountry(FlatBufferBuilder builder, StringOffset countryOffset)
		{
		}

		// Token: 0x060075E9 RID: 30185 RVA: 0x0002DC9C File Offset: 0x0002BE9C
		public static Offset<GetLeaderboardsResponse> EndGetLeaderboardsResponse(FlatBufferBuilder builder)
		{
			return default(Offset<GetLeaderboardsResponse>);
		}

		// Token: 0x060075EA RID: 30186 RVA: 0x000246E2 File Offset: 0x000228E2
		public static void FinishGetLeaderboardsResponseBuffer(FlatBufferBuilder builder, Offset<GetLeaderboardsResponse> offset)
		{
		}

		// Token: 0x060075EB RID: 30187 RVA: 0x000246E4 File Offset: 0x000228E4
		public static void FinishSizePrefixedGetLeaderboardsResponseBuffer(FlatBufferBuilder builder, Offset<GetLeaderboardsResponse> offset)
		{
		}

		// Token: 0x0400404C RID: 16460
		private Table __p;
	}
}
