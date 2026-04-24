using System;
using Google.FlatBuffers;
using magicsort.schemas.v1.common;

namespace magicsort.schemas.v1.team
{
	// Token: 0x02000C86 RID: 3206
	public struct GetTeamHelpsResponse : IFlatbufferObject
	{
		// Token: 0x170014D0 RID: 5328
		// (get) Token: 0x060070D9 RID: 28889 RVA: 0x00023E26 File Offset: 0x00022026
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060070DA RID: 28890 RVA: 0x00023E29 File Offset: 0x00022029
		public static void ValidateVersion()
		{
		}

		// Token: 0x060070DB RID: 28891 RVA: 0x0002B3D4 File Offset: 0x000295D4
		public static GetTeamHelpsResponse GetRootAsGetTeamHelpsResponse(ByteBuffer _bb)
		{
			return default(GetTeamHelpsResponse);
		}

		// Token: 0x060070DC RID: 28892 RVA: 0x0002B3EC File Offset: 0x000295EC
		public static GetTeamHelpsResponse GetRootAsGetTeamHelpsResponse(ByteBuffer _bb, GetTeamHelpsResponse obj)
		{
			return default(GetTeamHelpsResponse);
		}

		// Token: 0x060070DD RID: 28893 RVA: 0x00023E2B File Offset: 0x0002202B
		public static bool VerifyGetTeamHelpsResponse(ByteBuffer _bb)
		{
			return false;
		}

		// Token: 0x060070DE RID: 28894 RVA: 0x00023E2E File Offset: 0x0002202E
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x060070DF RID: 28895 RVA: 0x0002B404 File Offset: 0x00029604
		public GetTeamHelpsResponse __assign(int _i, ByteBuffer _bb)
		{
			return default(GetTeamHelpsResponse);
		}

		// Token: 0x060070E0 RID: 28896 RVA: 0x0002B41C File Offset: 0x0002961C
		public TeamHelp? Helps(int j)
		{
			return null;
		}

		// Token: 0x170014D1 RID: 5329
		// (get) Token: 0x060070E1 RID: 28897 RVA: 0x00023E30 File Offset: 0x00022030
		public int HelpsLength
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x170014D2 RID: 5330
		// (get) Token: 0x060070E2 RID: 28898 RVA: 0x0002B434 File Offset: 0x00029634
		public BaseResponse? BaseResponse
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060070E3 RID: 28899 RVA: 0x0002B44C File Offset: 0x0002964C
		public static Offset<GetTeamHelpsResponse> CreateGetTeamHelpsResponse(FlatBufferBuilder builder, VectorOffset helpsOffset = default(VectorOffset), Offset<BaseResponse> baseResponseOffset = default(Offset<BaseResponse>))
		{
			return default(Offset<GetTeamHelpsResponse>);
		}

		// Token: 0x060070E4 RID: 28900 RVA: 0x00023E33 File Offset: 0x00022033
		public static void StartGetTeamHelpsResponse(FlatBufferBuilder builder)
		{
		}

		// Token: 0x060070E5 RID: 28901 RVA: 0x00023E35 File Offset: 0x00022035
		public static void AddHelps(FlatBufferBuilder builder, VectorOffset helpsOffset)
		{
		}

		// Token: 0x060070E6 RID: 28902 RVA: 0x0002B464 File Offset: 0x00029664
		public static VectorOffset CreateHelpsVector(FlatBufferBuilder builder, Offset<TeamHelp>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060070E7 RID: 28903 RVA: 0x0002B47C File Offset: 0x0002967C
		public static VectorOffset CreateHelpsVectorBlock(FlatBufferBuilder builder, Offset<TeamHelp>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060070E8 RID: 28904 RVA: 0x0002B494 File Offset: 0x00029694
		public static VectorOffset CreateHelpsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<TeamHelp>> data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060070E9 RID: 28905 RVA: 0x0002B4AC File Offset: 0x000296AC
		public static VectorOffset CreateHelpsVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes)
		{
			return default(VectorOffset);
		}

		// Token: 0x060070EA RID: 28906 RVA: 0x00023E37 File Offset: 0x00022037
		public static void StartHelpsVector(FlatBufferBuilder builder, int numElems)
		{
		}

		// Token: 0x060070EB RID: 28907 RVA: 0x00023E39 File Offset: 0x00022039
		public static void AddBaseResponse(FlatBufferBuilder builder, Offset<BaseResponse> baseResponseOffset)
		{
		}

		// Token: 0x060070EC RID: 28908 RVA: 0x0002B4C4 File Offset: 0x000296C4
		public static Offset<GetTeamHelpsResponse> EndGetTeamHelpsResponse(FlatBufferBuilder builder)
		{
			return default(Offset<GetTeamHelpsResponse>);
		}

		// Token: 0x060070ED RID: 28909 RVA: 0x00023E3B File Offset: 0x0002203B
		public static void FinishGetTeamHelpsResponseBuffer(FlatBufferBuilder builder, Offset<GetTeamHelpsResponse> offset)
		{
		}

		// Token: 0x060070EE RID: 28910 RVA: 0x00023E3D File Offset: 0x0002203D
		public static void FinishSizePrefixedGetTeamHelpsResponseBuffer(FlatBufferBuilder builder, Offset<GetTeamHelpsResponse> offset)
		{
		}

		// Token: 0x04004019 RID: 16409
		private Table __p;
	}
}
