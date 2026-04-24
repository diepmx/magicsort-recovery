using System;
using Google.FlatBuffers;
using magicsort.schemas.v1.common;

namespace magicsort.schemas.v1.team
{
	// Token: 0x02000C90 RID: 3216
	public struct GetTeamWithMembersResponse : IFlatbufferObject
	{
		// Token: 0x170014E1 RID: 5345
		// (get) Token: 0x0600714F RID: 29007 RVA: 0x00023EB5 File Offset: 0x000220B5
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007150 RID: 29008 RVA: 0x00023EB8 File Offset: 0x000220B8
		public static void ValidateVersion()
		{
		}

		// Token: 0x06007151 RID: 29009 RVA: 0x0002B92C File Offset: 0x00029B2C
		public static GetTeamWithMembersResponse GetRootAsGetTeamWithMembersResponse(ByteBuffer _bb)
		{
			return default(GetTeamWithMembersResponse);
		}

		// Token: 0x06007152 RID: 29010 RVA: 0x0002B944 File Offset: 0x00029B44
		public static GetTeamWithMembersResponse GetRootAsGetTeamWithMembersResponse(ByteBuffer _bb, GetTeamWithMembersResponse obj)
		{
			return default(GetTeamWithMembersResponse);
		}

		// Token: 0x06007153 RID: 29011 RVA: 0x00023EBA File Offset: 0x000220BA
		public static bool VerifyGetTeamWithMembersResponse(ByteBuffer _bb)
		{
			return false;
		}

		// Token: 0x06007154 RID: 29012 RVA: 0x00023EBD File Offset: 0x000220BD
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x06007155 RID: 29013 RVA: 0x0002B95C File Offset: 0x00029B5C
		public GetTeamWithMembersResponse __assign(int _i, ByteBuffer _bb)
		{
			return default(GetTeamWithMembersResponse);
		}

		// Token: 0x170014E2 RID: 5346
		// (get) Token: 0x06007156 RID: 29014 RVA: 0x0002B974 File Offset: 0x00029B74
		public TeamWithMembers? Team
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170014E3 RID: 5347
		// (get) Token: 0x06007157 RID: 29015 RVA: 0x0002B98C File Offset: 0x00029B8C
		public BaseResponse? BaseResponse
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007158 RID: 29016 RVA: 0x0002B9A4 File Offset: 0x00029BA4
		public static Offset<GetTeamWithMembersResponse> CreateGetTeamWithMembersResponse(FlatBufferBuilder builder, Offset<TeamWithMembers> teamOffset = default(Offset<TeamWithMembers>), Offset<BaseResponse> baseResponseOffset = default(Offset<BaseResponse>))
		{
			return default(Offset<GetTeamWithMembersResponse>);
		}

		// Token: 0x06007159 RID: 29017 RVA: 0x00023EBF File Offset: 0x000220BF
		public static void StartGetTeamWithMembersResponse(FlatBufferBuilder builder)
		{
		}

		// Token: 0x0600715A RID: 29018 RVA: 0x00023EC1 File Offset: 0x000220C1
		public static void AddTeam(FlatBufferBuilder builder, Offset<TeamWithMembers> teamOffset)
		{
		}

		// Token: 0x0600715B RID: 29019 RVA: 0x00023EC3 File Offset: 0x000220C3
		public static void AddBaseResponse(FlatBufferBuilder builder, Offset<BaseResponse> baseResponseOffset)
		{
		}

		// Token: 0x0600715C RID: 29020 RVA: 0x0002B9BC File Offset: 0x00029BBC
		public static Offset<GetTeamWithMembersResponse> EndGetTeamWithMembersResponse(FlatBufferBuilder builder)
		{
			return default(Offset<GetTeamWithMembersResponse>);
		}

		// Token: 0x0600715D RID: 29021 RVA: 0x00023EC5 File Offset: 0x000220C5
		public static void FinishGetTeamWithMembersResponseBuffer(FlatBufferBuilder builder, Offset<GetTeamWithMembersResponse> offset)
		{
		}

		// Token: 0x0600715E RID: 29022 RVA: 0x00023EC7 File Offset: 0x000220C7
		public static void FinishSizePrefixedGetTeamWithMembersResponseBuffer(FlatBufferBuilder builder, Offset<GetTeamWithMembersResponse> offset)
		{
		}

		// Token: 0x0400401E RID: 16414
		private Table __p;
	}
}
