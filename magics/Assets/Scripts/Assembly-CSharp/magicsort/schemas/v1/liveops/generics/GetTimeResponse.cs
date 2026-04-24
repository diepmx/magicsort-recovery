using System;
using Google.FlatBuffers;

namespace magicsort.schemas.v1.liveops.generics
{
	// Token: 0x02000CDF RID: 3295
	public struct GetTimeResponse : IFlatbufferObject
	{
		// Token: 0x170015F7 RID: 5623
		// (get) Token: 0x0600760D RID: 30221 RVA: 0x00024726 File Offset: 0x00022926
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600760E RID: 30222 RVA: 0x00024729 File Offset: 0x00022929
		public static void ValidateVersion()
		{
		}

		// Token: 0x0600760F RID: 30223 RVA: 0x0002DD8C File Offset: 0x0002BF8C
		public static GetTimeResponse GetRootAsGetTimeResponse(ByteBuffer _bb)
		{
			return default(GetTimeResponse);
		}

		// Token: 0x06007610 RID: 30224 RVA: 0x0002DDA4 File Offset: 0x0002BFA4
		public static GetTimeResponse GetRootAsGetTimeResponse(ByteBuffer _bb, GetTimeResponse obj)
		{
			return default(GetTimeResponse);
		}

		// Token: 0x06007611 RID: 30225 RVA: 0x0002472B File Offset: 0x0002292B
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x06007612 RID: 30226 RVA: 0x0002DDBC File Offset: 0x0002BFBC
		public GetTimeResponse __assign(int _i, ByteBuffer _bb)
		{
			return default(GetTimeResponse);
		}

		// Token: 0x170015F8 RID: 5624
		// (get) Token: 0x06007613 RID: 30227 RVA: 0x0002472D File Offset: 0x0002292D
		public long CurrentTime
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x06007614 RID: 30228 RVA: 0x0002DDD4 File Offset: 0x0002BFD4
		public static Offset<GetTimeResponse> CreateGetTimeResponse(FlatBufferBuilder builder, long current_time = 0L)
		{
			return default(Offset<GetTimeResponse>);
		}

		// Token: 0x06007615 RID: 30229 RVA: 0x00024731 File Offset: 0x00022931
		public static void StartGetTimeResponse(FlatBufferBuilder builder)
		{
		}

		// Token: 0x06007616 RID: 30230 RVA: 0x00024733 File Offset: 0x00022933
		public static void AddCurrentTime(FlatBufferBuilder builder, long currentTime)
		{
		}

		// Token: 0x06007617 RID: 30231 RVA: 0x0002DDEC File Offset: 0x0002BFEC
		public static Offset<GetTimeResponse> EndGetTimeResponse(FlatBufferBuilder builder)
		{
			return default(Offset<GetTimeResponse>);
		}

		// Token: 0x0400404E RID: 16462
		private Table __p;
	}
}
