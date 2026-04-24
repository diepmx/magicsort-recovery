using System;
using Google.FlatBuffers;

namespace magicsort.schemas.v1.liveops.generics
{
	// Token: 0x02000CE1 RID: 3297
	public struct GetUserSegmentResponse : IFlatbufferObject
	{
		// Token: 0x170015F9 RID: 5625
		// (get) Token: 0x06007619 RID: 30233 RVA: 0x00024738 File Offset: 0x00022938
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600761A RID: 30234 RVA: 0x0002473B File Offset: 0x0002293B
		public static void ValidateVersion()
		{
		}

		// Token: 0x0600761B RID: 30235 RVA: 0x0002DE04 File Offset: 0x0002C004
		public static GetUserSegmentResponse GetRootAsGetUserSegmentResponse(ByteBuffer _bb)
		{
			return default(GetUserSegmentResponse);
		}

		// Token: 0x0600761C RID: 30236 RVA: 0x0002DE1C File Offset: 0x0002C01C
		public static GetUserSegmentResponse GetRootAsGetUserSegmentResponse(ByteBuffer _bb, GetUserSegmentResponse obj)
		{
			return default(GetUserSegmentResponse);
		}

		// Token: 0x0600761D RID: 30237 RVA: 0x0002473D File Offset: 0x0002293D
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x0600761E RID: 30238 RVA: 0x0002DE34 File Offset: 0x0002C034
		public GetUserSegmentResponse __assign(int _i, ByteBuffer _bb)
		{
			return default(GetUserSegmentResponse);
		}

		// Token: 0x170015FA RID: 5626
		// (get) Token: 0x0600761F RID: 30239 RVA: 0x0002473F File Offset: 0x0002293F
		public string Segment
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007620 RID: 30240 RVA: 0x0002DE4C File Offset: 0x0002C04C
		public ArraySegment<byte>? GetSegmentBytes()
		{
			return null;
		}

		// Token: 0x06007621 RID: 30241 RVA: 0x00024742 File Offset: 0x00022942
		public byte[] GetSegmentArray()
		{
			return null;
		}

		// Token: 0x170015FB RID: 5627
		// (get) Token: 0x06007622 RID: 30242 RVA: 0x00024745 File Offset: 0x00022945
		public bool IsAdsDisabled
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06007623 RID: 30243 RVA: 0x0002DE64 File Offset: 0x0002C064
		public static Offset<GetUserSegmentResponse> CreateGetUserSegmentResponse(FlatBufferBuilder builder, StringOffset segmentOffset = default(StringOffset), bool is_ads_disabled = false)
		{
			return default(Offset<GetUserSegmentResponse>);
		}

		// Token: 0x06007624 RID: 30244 RVA: 0x00024748 File Offset: 0x00022948
		public static void StartGetUserSegmentResponse(FlatBufferBuilder builder)
		{
		}

		// Token: 0x06007625 RID: 30245 RVA: 0x0002474A File Offset: 0x0002294A
		public static void AddSegment(FlatBufferBuilder builder, StringOffset segmentOffset)
		{
		}

		// Token: 0x06007626 RID: 30246 RVA: 0x0002474C File Offset: 0x0002294C
		public static void AddIsAdsDisabled(FlatBufferBuilder builder, bool isAdsDisabled)
		{
		}

		// Token: 0x06007627 RID: 30247 RVA: 0x0002DE7C File Offset: 0x0002C07C
		public static Offset<GetUserSegmentResponse> EndGetUserSegmentResponse(FlatBufferBuilder builder)
		{
			return default(Offset<GetUserSegmentResponse>);
		}

		// Token: 0x0400404F RID: 16463
		private Table __p;
	}
}
