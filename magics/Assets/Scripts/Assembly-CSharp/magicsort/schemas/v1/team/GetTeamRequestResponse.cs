using System;
using Google.FlatBuffers;
using magicsort.schemas.v1.common;

namespace magicsort.schemas.v1.team
{
	// Token: 0x02000C8A RID: 3210
	public struct GetTeamRequestResponse : IFlatbufferObject
	{
		// Token: 0x170014D8 RID: 5336
		// (get) Token: 0x06007113 RID: 28947 RVA: 0x00023E6D File Offset: 0x0002206D
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007114 RID: 28948 RVA: 0x00023E70 File Offset: 0x00022070
		public static void ValidateVersion()
		{
		}

		// Token: 0x06007115 RID: 28949 RVA: 0x0002B674 File Offset: 0x00029874
		public static GetTeamRequestResponse GetRootAsGetTeamRequestResponse(ByteBuffer _bb)
		{
			return default(GetTeamRequestResponse);
		}

		// Token: 0x06007116 RID: 28950 RVA: 0x0002B68C File Offset: 0x0002988C
		public static GetTeamRequestResponse GetRootAsGetTeamRequestResponse(ByteBuffer _bb, GetTeamRequestResponse obj)
		{
			return default(GetTeamRequestResponse);
		}

		// Token: 0x06007117 RID: 28951 RVA: 0x00023E72 File Offset: 0x00022072
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x06007118 RID: 28952 RVA: 0x0002B6A4 File Offset: 0x000298A4
		public GetTeamRequestResponse __assign(int _i, ByteBuffer _bb)
		{
			return default(GetTeamRequestResponse);
		}

		// Token: 0x170014D9 RID: 5337
		// (get) Token: 0x06007119 RID: 28953 RVA: 0x0002B6BC File Offset: 0x000298BC
		public TeamRequest? Request
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170014DA RID: 5338
		// (get) Token: 0x0600711A RID: 28954 RVA: 0x0002B6D4 File Offset: 0x000298D4
		public BaseResponse? BaseResponse
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600711B RID: 28955 RVA: 0x0002B6EC File Offset: 0x000298EC
		public static Offset<GetTeamRequestResponse> CreateGetTeamRequestResponse(FlatBufferBuilder builder, Offset<TeamRequest> requestOffset = default(Offset<TeamRequest>), Offset<BaseResponse> baseResponseOffset = default(Offset<BaseResponse>))
		{
			return default(Offset<GetTeamRequestResponse>);
		}

		// Token: 0x0600711C RID: 28956 RVA: 0x00023E74 File Offset: 0x00022074
		public static void StartGetTeamRequestResponse(FlatBufferBuilder builder)
		{
		}

		// Token: 0x0600711D RID: 28957 RVA: 0x00023E76 File Offset: 0x00022076
		public static void AddRequest(FlatBufferBuilder builder, Offset<TeamRequest> requestOffset)
		{
		}

		// Token: 0x0600711E RID: 28958 RVA: 0x00023E78 File Offset: 0x00022078
		public static void AddBaseResponse(FlatBufferBuilder builder, Offset<BaseResponse> baseResponseOffset)
		{
		}

		// Token: 0x0600711F RID: 28959 RVA: 0x0002B704 File Offset: 0x00029904
		public static Offset<GetTeamRequestResponse> EndGetTeamRequestResponse(FlatBufferBuilder builder)
		{
			return default(Offset<GetTeamRequestResponse>);
		}

		// Token: 0x0400401B RID: 16411
		private Table __p;
	}
}
