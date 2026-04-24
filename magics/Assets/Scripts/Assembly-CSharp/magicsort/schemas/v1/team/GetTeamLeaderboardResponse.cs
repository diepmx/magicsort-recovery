using System;
using Google.FlatBuffers;
using magicsort.schemas.v1.common;

namespace magicsort.schemas.v1.team
{
	// Token: 0x02000C88 RID: 3208
	public struct GetTeamLeaderboardResponse : IFlatbufferObject
	{
		// Token: 0x170014D3 RID: 5331
		// (get) Token: 0x060070F0 RID: 28912 RVA: 0x00023E42 File Offset: 0x00022042
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060070F1 RID: 28913 RVA: 0x00023E45 File Offset: 0x00022045
		public static void ValidateVersion()
		{
		}

		// Token: 0x060070F2 RID: 28914 RVA: 0x0002B4DC File Offset: 0x000296DC
		public static GetTeamLeaderboardResponse GetRootAsGetTeamLeaderboardResponse(ByteBuffer _bb)
		{
			return default(GetTeamLeaderboardResponse);
		}

		// Token: 0x060070F3 RID: 28915 RVA: 0x0002B4F4 File Offset: 0x000296F4
		public static GetTeamLeaderboardResponse GetRootAsGetTeamLeaderboardResponse(ByteBuffer _bb, GetTeamLeaderboardResponse obj)
		{
			return default(GetTeamLeaderboardResponse);
		}

		// Token: 0x060070F4 RID: 28916 RVA: 0x00023E47 File Offset: 0x00022047
		public static bool VerifyGetTeamLeaderboardResponse(ByteBuffer _bb)
		{
			return false;
		}

		// Token: 0x060070F5 RID: 28917 RVA: 0x00023E4A File Offset: 0x0002204A
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x060070F6 RID: 28918 RVA: 0x0002B50C File Offset: 0x0002970C
		public GetTeamLeaderboardResponse __assign(int _i, ByteBuffer _bb)
		{
			return default(GetTeamLeaderboardResponse);
		}

		// Token: 0x060070F7 RID: 28919 RVA: 0x0002B524 File Offset: 0x00029724
		public TeamLeaderboardSummary? CountryTeamLeaderboard(int j)
		{
			return null;
		}

		// Token: 0x170014D4 RID: 5332
		// (get) Token: 0x060070F8 RID: 28920 RVA: 0x00023E4C File Offset: 0x0002204C
		public int CountryTeamLeaderboardLength
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x060070F9 RID: 28921 RVA: 0x0002B53C File Offset: 0x0002973C
		public TeamLeaderboardSummary? GlobalTeamLeaderboard(int j)
		{
			return null;
		}

		// Token: 0x170014D5 RID: 5333
		// (get) Token: 0x060070FA RID: 28922 RVA: 0x00023E4F File Offset: 0x0002204F
		public int GlobalTeamLeaderboardLength
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x170014D6 RID: 5334
		// (get) Token: 0x060070FB RID: 28923 RVA: 0x00023E52 File Offset: 0x00022052
		public string CountryCode
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060070FC RID: 28924 RVA: 0x0002B554 File Offset: 0x00029754
		public ArraySegment<byte>? GetCountryCodeBytes()
		{
			return null;
		}

		// Token: 0x060070FD RID: 28925 RVA: 0x00023E55 File Offset: 0x00022055
		public byte[] GetCountryCodeArray()
		{
			return null;
		}

		// Token: 0x170014D7 RID: 5335
		// (get) Token: 0x060070FE RID: 28926 RVA: 0x0002B56C File Offset: 0x0002976C
		public BaseResponse? BaseResponse
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060070FF RID: 28927 RVA: 0x0002B584 File Offset: 0x00029784
		public static Offset<GetTeamLeaderboardResponse> CreateGetTeamLeaderboardResponse(FlatBufferBuilder builder, VectorOffset countryTeamLeaderboardOffset = default(VectorOffset), VectorOffset globalTeamLeaderboardOffset = default(VectorOffset), StringOffset countryCodeOffset = default(StringOffset), Offset<BaseResponse> baseResponseOffset = default(Offset<BaseResponse>))
		{
			return default(Offset<GetTeamLeaderboardResponse>);
		}

		// Token: 0x06007100 RID: 28928 RVA: 0x00023E58 File Offset: 0x00022058
		public static void StartGetTeamLeaderboardResponse(FlatBufferBuilder builder)
		{
		}

		// Token: 0x06007101 RID: 28929 RVA: 0x00023E5A File Offset: 0x0002205A
		public static void AddCountryTeamLeaderboard(FlatBufferBuilder builder, VectorOffset countryTeamLeaderboardOffset)
		{
		}

		// Token: 0x06007102 RID: 28930 RVA: 0x0002B59C File Offset: 0x0002979C
		public static VectorOffset CreateCountryTeamLeaderboardVector(FlatBufferBuilder builder, Offset<TeamLeaderboardSummary>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x06007103 RID: 28931 RVA: 0x0002B5B4 File Offset: 0x000297B4
		public static VectorOffset CreateCountryTeamLeaderboardVectorBlock(FlatBufferBuilder builder, Offset<TeamLeaderboardSummary>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x06007104 RID: 28932 RVA: 0x0002B5CC File Offset: 0x000297CC
		public static VectorOffset CreateCountryTeamLeaderboardVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<TeamLeaderboardSummary>> data)
		{
			return default(VectorOffset);
		}

		// Token: 0x06007105 RID: 28933 RVA: 0x0002B5E4 File Offset: 0x000297E4
		public static VectorOffset CreateCountryTeamLeaderboardVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes)
		{
			return default(VectorOffset);
		}

		// Token: 0x06007106 RID: 28934 RVA: 0x00023E5C File Offset: 0x0002205C
		public static void StartCountryTeamLeaderboardVector(FlatBufferBuilder builder, int numElems)
		{
		}

		// Token: 0x06007107 RID: 28935 RVA: 0x00023E5E File Offset: 0x0002205E
		public static void AddGlobalTeamLeaderboard(FlatBufferBuilder builder, VectorOffset globalTeamLeaderboardOffset)
		{
		}

		// Token: 0x06007108 RID: 28936 RVA: 0x0002B5FC File Offset: 0x000297FC
		public static VectorOffset CreateGlobalTeamLeaderboardVector(FlatBufferBuilder builder, Offset<TeamLeaderboardSummary>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x06007109 RID: 28937 RVA: 0x0002B614 File Offset: 0x00029814
		public static VectorOffset CreateGlobalTeamLeaderboardVectorBlock(FlatBufferBuilder builder, Offset<TeamLeaderboardSummary>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x0600710A RID: 28938 RVA: 0x0002B62C File Offset: 0x0002982C
		public static VectorOffset CreateGlobalTeamLeaderboardVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<TeamLeaderboardSummary>> data)
		{
			return default(VectorOffset);
		}

		// Token: 0x0600710B RID: 28939 RVA: 0x0002B644 File Offset: 0x00029844
		public static VectorOffset CreateGlobalTeamLeaderboardVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes)
		{
			return default(VectorOffset);
		}

		// Token: 0x0600710C RID: 28940 RVA: 0x00023E60 File Offset: 0x00022060
		public static void StartGlobalTeamLeaderboardVector(FlatBufferBuilder builder, int numElems)
		{
		}

		// Token: 0x0600710D RID: 28941 RVA: 0x00023E62 File Offset: 0x00022062
		public static void AddCountryCode(FlatBufferBuilder builder, StringOffset countryCodeOffset)
		{
		}

		// Token: 0x0600710E RID: 28942 RVA: 0x00023E64 File Offset: 0x00022064
		public static void AddBaseResponse(FlatBufferBuilder builder, Offset<BaseResponse> baseResponseOffset)
		{
		}

		// Token: 0x0600710F RID: 28943 RVA: 0x0002B65C File Offset: 0x0002985C
		public static Offset<GetTeamLeaderboardResponse> EndGetTeamLeaderboardResponse(FlatBufferBuilder builder)
		{
			return default(Offset<GetTeamLeaderboardResponse>);
		}

		// Token: 0x06007110 RID: 28944 RVA: 0x00023E66 File Offset: 0x00022066
		public static void FinishGetTeamLeaderboardResponseBuffer(FlatBufferBuilder builder, Offset<GetTeamLeaderboardResponse> offset)
		{
		}

		// Token: 0x06007111 RID: 28945 RVA: 0x00023E68 File Offset: 0x00022068
		public static void FinishSizePrefixedGetTeamLeaderboardResponseBuffer(FlatBufferBuilder builder, Offset<GetTeamLeaderboardResponse> offset)
		{
		}

		// Token: 0x0400401A RID: 16410
		private Table __p;
	}
}
