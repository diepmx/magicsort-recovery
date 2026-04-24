using System;
using Google.FlatBuffers;
using magicsort.schemas.v1.common;

namespace magicsort.schemas.v1.team
{
	// Token: 0x02000C8E RID: 3214
	public struct GetTeamsResponse : IFlatbufferObject
	{
		// Token: 0x170014DE RID: 5342
		// (get) Token: 0x06007138 RID: 28984 RVA: 0x00023E99 File Offset: 0x00022099
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007139 RID: 28985 RVA: 0x00023E9C File Offset: 0x0002209C
		public static void ValidateVersion()
		{
		}

		// Token: 0x0600713A RID: 28986 RVA: 0x0002B824 File Offset: 0x00029A24
		public static GetTeamsResponse GetRootAsGetTeamsResponse(ByteBuffer _bb)
		{
			return default(GetTeamsResponse);
		}

		// Token: 0x0600713B RID: 28987 RVA: 0x0002B83C File Offset: 0x00029A3C
		public static GetTeamsResponse GetRootAsGetTeamsResponse(ByteBuffer _bb, GetTeamsResponse obj)
		{
			return default(GetTeamsResponse);
		}

		// Token: 0x0600713C RID: 28988 RVA: 0x00023E9E File Offset: 0x0002209E
		public static bool VerifyGetTeamsResponse(ByteBuffer _bb)
		{
			return false;
		}

		// Token: 0x0600713D RID: 28989 RVA: 0x00023EA1 File Offset: 0x000220A1
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x0600713E RID: 28990 RVA: 0x0002B854 File Offset: 0x00029A54
		public GetTeamsResponse __assign(int _i, ByteBuffer _bb)
		{
			return default(GetTeamsResponse);
		}

		// Token: 0x0600713F RID: 28991 RVA: 0x0002B86C File Offset: 0x00029A6C
		public TeamSummary? Teams(int j)
		{
			return null;
		}

		// Token: 0x170014DF RID: 5343
		// (get) Token: 0x06007140 RID: 28992 RVA: 0x00023EA3 File Offset: 0x000220A3
		public int TeamsLength
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x170014E0 RID: 5344
		// (get) Token: 0x06007141 RID: 28993 RVA: 0x0002B884 File Offset: 0x00029A84
		public BaseResponse? BaseResponse
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007142 RID: 28994 RVA: 0x0002B89C File Offset: 0x00029A9C
		public static Offset<GetTeamsResponse> CreateGetTeamsResponse(FlatBufferBuilder builder, VectorOffset teamsOffset = default(VectorOffset), Offset<BaseResponse> baseResponseOffset = default(Offset<BaseResponse>))
		{
			return default(Offset<GetTeamsResponse>);
		}

		// Token: 0x06007143 RID: 28995 RVA: 0x00023EA6 File Offset: 0x000220A6
		public static void StartGetTeamsResponse(FlatBufferBuilder builder)
		{
		}

		// Token: 0x06007144 RID: 28996 RVA: 0x00023EA8 File Offset: 0x000220A8
		public static void AddTeams(FlatBufferBuilder builder, VectorOffset teamsOffset)
		{
		}

		// Token: 0x06007145 RID: 28997 RVA: 0x0002B8B4 File Offset: 0x00029AB4
		public static VectorOffset CreateTeamsVector(FlatBufferBuilder builder, Offset<TeamSummary>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x06007146 RID: 28998 RVA: 0x0002B8CC File Offset: 0x00029ACC
		public static VectorOffset CreateTeamsVectorBlock(FlatBufferBuilder builder, Offset<TeamSummary>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x06007147 RID: 28999 RVA: 0x0002B8E4 File Offset: 0x00029AE4
		public static VectorOffset CreateTeamsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<TeamSummary>> data)
		{
			return default(VectorOffset);
		}

		// Token: 0x06007148 RID: 29000 RVA: 0x0002B8FC File Offset: 0x00029AFC
		public static VectorOffset CreateTeamsVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes)
		{
			return default(VectorOffset);
		}

		// Token: 0x06007149 RID: 29001 RVA: 0x00023EAA File Offset: 0x000220AA
		public static void StartTeamsVector(FlatBufferBuilder builder, int numElems)
		{
		}

		// Token: 0x0600714A RID: 29002 RVA: 0x00023EAC File Offset: 0x000220AC
		public static void AddBaseResponse(FlatBufferBuilder builder, Offset<BaseResponse> baseResponseOffset)
		{
		}

		// Token: 0x0600714B RID: 29003 RVA: 0x0002B914 File Offset: 0x00029B14
		public static Offset<GetTeamsResponse> EndGetTeamsResponse(FlatBufferBuilder builder)
		{
			return default(Offset<GetTeamsResponse>);
		}

		// Token: 0x0600714C RID: 29004 RVA: 0x00023EAE File Offset: 0x000220AE
		public static void FinishGetTeamsResponseBuffer(FlatBufferBuilder builder, Offset<GetTeamsResponse> offset)
		{
		}

		// Token: 0x0600714D RID: 29005 RVA: 0x00023EB0 File Offset: 0x000220B0
		public static void FinishSizePrefixedGetTeamsResponseBuffer(FlatBufferBuilder builder, Offset<GetTeamsResponse> offset)
		{
		}

		// Token: 0x0400401D RID: 16413
		private Table __p;
	}
}
