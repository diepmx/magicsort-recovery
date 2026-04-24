using System;
using Google.FlatBuffers;
using magicsort.schemas.v1.common;

namespace magicsort.schemas.v1.team
{
	// Token: 0x02000C82 RID: 3202
	public struct GetMyTeamResponse : IFlatbufferObject
	{
		// Token: 0x170014C2 RID: 5314
		// (get) Token: 0x06007099 RID: 28825 RVA: 0x00023DC0 File Offset: 0x00021FC0
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600709A RID: 28826 RVA: 0x00023DC3 File Offset: 0x00021FC3
		public static void ValidateVersion()
		{
		}

		// Token: 0x0600709B RID: 28827 RVA: 0x0002B194 File Offset: 0x00029394
		public static GetMyTeamResponse GetRootAsGetMyTeamResponse(ByteBuffer _bb)
		{
			return default(GetMyTeamResponse);
		}

		// Token: 0x0600709C RID: 28828 RVA: 0x0002B1AC File Offset: 0x000293AC
		public static GetMyTeamResponse GetRootAsGetMyTeamResponse(ByteBuffer _bb, GetMyTeamResponse obj)
		{
			return default(GetMyTeamResponse);
		}

		// Token: 0x0600709D RID: 28829 RVA: 0x00023DC5 File Offset: 0x00021FC5
		public static bool VerifyGetMyTeamResponse(ByteBuffer _bb)
		{
			return false;
		}

		// Token: 0x0600709E RID: 28830 RVA: 0x00023DC8 File Offset: 0x00021FC8
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x0600709F RID: 28831 RVA: 0x0002B1C4 File Offset: 0x000293C4
		public GetMyTeamResponse __assign(int _i, ByteBuffer _bb)
		{
			return default(GetMyTeamResponse);
		}

		// Token: 0x170014C3 RID: 5315
		// (get) Token: 0x060070A0 RID: 28832 RVA: 0x0002B1DC File Offset: 0x000293DC
		public TeamSummary? Team
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170014C4 RID: 5316
		// (get) Token: 0x060070A1 RID: 28833 RVA: 0x00023DCA File Offset: 0x00021FCA
		public long CurrentRole
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x170014C5 RID: 5317
		// (get) Token: 0x060070A2 RID: 28834 RVA: 0x00023DCE File Offset: 0x00021FCE
		public string FbImageURL
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060070A3 RID: 28835 RVA: 0x0002B1F4 File Offset: 0x000293F4
		public ArraySegment<byte>? GetFbImageURLBytes()
		{
			return null;
		}

		// Token: 0x060070A4 RID: 28836 RVA: 0x00023DD1 File Offset: 0x00021FD1
		public byte[] GetFbImageURLArray()
		{
			return null;
		}

		// Token: 0x170014C6 RID: 5318
		// (get) Token: 0x060070A5 RID: 28837 RVA: 0x00023DD4 File Offset: 0x00021FD4
		public long HelpRequestRemainingTime
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x170014C7 RID: 5319
		// (get) Token: 0x060070A6 RID: 28838 RVA: 0x0002B20C File Offset: 0x0002940C
		public BaseResponse? BaseResponse
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170014C8 RID: 5320
		// (get) Token: 0x060070A7 RID: 28839 RVA: 0x00023DD8 File Offset: 0x00021FD8
		public long TeamRequestCount
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x170014C9 RID: 5321
		// (get) Token: 0x060070A8 RID: 28840 RVA: 0x00023DDC File Offset: 0x00021FDC
		public long CardRequestRemainingTime
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x170014CA RID: 5322
		// (get) Token: 0x060070A9 RID: 28841 RVA: 0x00023DE0 File Offset: 0x00021FE0
		public long SentCardCountForTheDay
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x170014CB RID: 5323
		// (get) Token: 0x060070AA RID: 28842 RVA: 0x00023DE4 File Offset: 0x00021FE4
		public long RemainingTimeForEndOfDay
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x060070AB RID: 28843 RVA: 0x0002B224 File Offset: 0x00029424
		public static Offset<GetMyTeamResponse> CreateGetMyTeamResponse(FlatBufferBuilder builder, Offset<TeamSummary> teamOffset = default(Offset<TeamSummary>), long currentRole = 0L, StringOffset fbImageURLOffset = default(StringOffset), long helpRequestRemainingTime = 0L, Offset<BaseResponse> baseResponseOffset = default(Offset<BaseResponse>), long teamRequestCount = 0L, long cardRequestRemainingTime = 0L, long sentCardCountForTheDay = 0L, long remainingTimeForEndOfDay = 0L)
		{
			return default(Offset<GetMyTeamResponse>);
		}

		// Token: 0x060070AC RID: 28844 RVA: 0x00023DE8 File Offset: 0x00021FE8
		public static void StartGetMyTeamResponse(FlatBufferBuilder builder)
		{
		}

		// Token: 0x060070AD RID: 28845 RVA: 0x00023DEA File Offset: 0x00021FEA
		public static void AddTeam(FlatBufferBuilder builder, Offset<TeamSummary> teamOffset)
		{
		}

		// Token: 0x060070AE RID: 28846 RVA: 0x00023DEC File Offset: 0x00021FEC
		public static void AddCurrentRole(FlatBufferBuilder builder, long currentRole)
		{
		}

		// Token: 0x060070AF RID: 28847 RVA: 0x00023DEE File Offset: 0x00021FEE
		public static void AddFbImageURL(FlatBufferBuilder builder, StringOffset fbImageURLOffset)
		{
		}

		// Token: 0x060070B0 RID: 28848 RVA: 0x00023DF0 File Offset: 0x00021FF0
		public static void AddHelpRequestRemainingTime(FlatBufferBuilder builder, long helpRequestRemainingTime)
		{
		}

		// Token: 0x060070B1 RID: 28849 RVA: 0x00023DF2 File Offset: 0x00021FF2
		public static void AddBaseResponse(FlatBufferBuilder builder, Offset<BaseResponse> baseResponseOffset)
		{
		}

		// Token: 0x060070B2 RID: 28850 RVA: 0x00023DF4 File Offset: 0x00021FF4
		public static void AddTeamRequestCount(FlatBufferBuilder builder, long teamRequestCount)
		{
		}

		// Token: 0x060070B3 RID: 28851 RVA: 0x00023DF6 File Offset: 0x00021FF6
		public static void AddCardRequestRemainingTime(FlatBufferBuilder builder, long cardRequestRemainingTime)
		{
		}

		// Token: 0x060070B4 RID: 28852 RVA: 0x00023DF8 File Offset: 0x00021FF8
		public static void AddSentCardCountForTheDay(FlatBufferBuilder builder, long sentCardCountForTheDay)
		{
		}

		// Token: 0x060070B5 RID: 28853 RVA: 0x00023DFA File Offset: 0x00021FFA
		public static void AddRemainingTimeForEndOfDay(FlatBufferBuilder builder, long remainingTimeForEndOfDay)
		{
		}

		// Token: 0x060070B6 RID: 28854 RVA: 0x0002B23C File Offset: 0x0002943C
		public static Offset<GetMyTeamResponse> EndGetMyTeamResponse(FlatBufferBuilder builder)
		{
			return default(Offset<GetMyTeamResponse>);
		}

		// Token: 0x060070B7 RID: 28855 RVA: 0x00023DFC File Offset: 0x00021FFC
		public static void FinishGetMyTeamResponseBuffer(FlatBufferBuilder builder, Offset<GetMyTeamResponse> offset)
		{
		}

		// Token: 0x060070B8 RID: 28856 RVA: 0x00023DFE File Offset: 0x00021FFE
		public static void FinishSizePrefixedGetMyTeamResponseBuffer(FlatBufferBuilder builder, Offset<GetMyTeamResponse> offset)
		{
		}

		// Token: 0x04004017 RID: 16407
		private Table __p;
	}
}
