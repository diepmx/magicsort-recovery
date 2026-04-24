using System;
using Google.FlatBuffers;
using magicsort.schemas.v1.common;

namespace magicsort.schemas.v1.team
{
	// Token: 0x02000C8C RID: 3212
	public struct GetTeamRequestsResponse : IFlatbufferObject
	{
		// Token: 0x170014DB RID: 5339
		// (get) Token: 0x06007121 RID: 28961 RVA: 0x00023E7D File Offset: 0x0002207D
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007122 RID: 28962 RVA: 0x00023E80 File Offset: 0x00022080
		public static void ValidateVersion()
		{
		}

		// Token: 0x06007123 RID: 28963 RVA: 0x0002B71C File Offset: 0x0002991C
		public static GetTeamRequestsResponse GetRootAsGetTeamRequestsResponse(ByteBuffer _bb)
		{
			return default(GetTeamRequestsResponse);
		}

		// Token: 0x06007124 RID: 28964 RVA: 0x0002B734 File Offset: 0x00029934
		public static GetTeamRequestsResponse GetRootAsGetTeamRequestsResponse(ByteBuffer _bb, GetTeamRequestsResponse obj)
		{
			return default(GetTeamRequestsResponse);
		}

		// Token: 0x06007125 RID: 28965 RVA: 0x00023E82 File Offset: 0x00022082
		public static bool VerifyGetTeamRequestsResponse(ByteBuffer _bb)
		{
			return false;
		}

		// Token: 0x06007126 RID: 28966 RVA: 0x00023E85 File Offset: 0x00022085
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x06007127 RID: 28967 RVA: 0x0002B74C File Offset: 0x0002994C
		public GetTeamRequestsResponse __assign(int _i, ByteBuffer _bb)
		{
			return default(GetTeamRequestsResponse);
		}

		// Token: 0x06007128 RID: 28968 RVA: 0x0002B764 File Offset: 0x00029964
		public TeamRequest? Requests(int j)
		{
			return null;
		}

		// Token: 0x170014DC RID: 5340
		// (get) Token: 0x06007129 RID: 28969 RVA: 0x00023E87 File Offset: 0x00022087
		public int RequestsLength
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x170014DD RID: 5341
		// (get) Token: 0x0600712A RID: 28970 RVA: 0x0002B77C File Offset: 0x0002997C
		public BaseResponse? BaseResponse
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600712B RID: 28971 RVA: 0x0002B794 File Offset: 0x00029994
		public static Offset<GetTeamRequestsResponse> CreateGetTeamRequestsResponse(FlatBufferBuilder builder, VectorOffset requestsOffset = default(VectorOffset), Offset<BaseResponse> baseResponseOffset = default(Offset<BaseResponse>))
		{
			return default(Offset<GetTeamRequestsResponse>);
		}

		// Token: 0x0600712C RID: 28972 RVA: 0x00023E8A File Offset: 0x0002208A
		public static void StartGetTeamRequestsResponse(FlatBufferBuilder builder)
		{
		}

		// Token: 0x0600712D RID: 28973 RVA: 0x00023E8C File Offset: 0x0002208C
		public static void AddRequests(FlatBufferBuilder builder, VectorOffset requestsOffset)
		{
		}

		// Token: 0x0600712E RID: 28974 RVA: 0x0002B7AC File Offset: 0x000299AC
		public static VectorOffset CreateRequestsVector(FlatBufferBuilder builder, Offset<TeamRequest>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x0600712F RID: 28975 RVA: 0x0002B7C4 File Offset: 0x000299C4
		public static VectorOffset CreateRequestsVectorBlock(FlatBufferBuilder builder, Offset<TeamRequest>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x06007130 RID: 28976 RVA: 0x0002B7DC File Offset: 0x000299DC
		public static VectorOffset CreateRequestsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<TeamRequest>> data)
		{
			return default(VectorOffset);
		}

		// Token: 0x06007131 RID: 28977 RVA: 0x0002B7F4 File Offset: 0x000299F4
		public static VectorOffset CreateRequestsVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes)
		{
			return default(VectorOffset);
		}

		// Token: 0x06007132 RID: 28978 RVA: 0x00023E8E File Offset: 0x0002208E
		public static void StartRequestsVector(FlatBufferBuilder builder, int numElems)
		{
		}

		// Token: 0x06007133 RID: 28979 RVA: 0x00023E90 File Offset: 0x00022090
		public static void AddBaseResponse(FlatBufferBuilder builder, Offset<BaseResponse> baseResponseOffset)
		{
		}

		// Token: 0x06007134 RID: 28980 RVA: 0x0002B80C File Offset: 0x00029A0C
		public static Offset<GetTeamRequestsResponse> EndGetTeamRequestsResponse(FlatBufferBuilder builder)
		{
			return default(Offset<GetTeamRequestsResponse>);
		}

		// Token: 0x06007135 RID: 28981 RVA: 0x00023E92 File Offset: 0x00022092
		public static void FinishGetTeamRequestsResponseBuffer(FlatBufferBuilder builder, Offset<GetTeamRequestsResponse> offset)
		{
		}

		// Token: 0x06007136 RID: 28982 RVA: 0x00023E94 File Offset: 0x00022094
		public static void FinishSizePrefixedGetTeamRequestsResponseBuffer(FlatBufferBuilder builder, Offset<GetTeamRequestsResponse> offset)
		{
		}

		// Token: 0x0400401C RID: 16412
		private Table __p;
	}
}
