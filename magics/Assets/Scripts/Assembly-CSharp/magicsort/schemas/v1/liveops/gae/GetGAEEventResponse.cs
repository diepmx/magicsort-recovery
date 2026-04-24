using System;
using Google.FlatBuffers;

namespace magicsort.schemas.v1.liveops.gae
{
	// Token: 0x02000CE3 RID: 3299
	public struct GetGAEEventResponse : IFlatbufferObject
	{
		// Token: 0x170015FC RID: 5628
		// (get) Token: 0x06007629 RID: 30249 RVA: 0x00024751 File Offset: 0x00022951
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600762A RID: 30250 RVA: 0x00024754 File Offset: 0x00022954
		public static void ValidateVersion()
		{
		}

		// Token: 0x0600762B RID: 30251 RVA: 0x0002DE94 File Offset: 0x0002C094
		public static GetGAEEventResponse GetRootAsGetGAEEventResponse(ByteBuffer _bb)
		{
			return default(GetGAEEventResponse);
		}

		// Token: 0x0600762C RID: 30252 RVA: 0x0002DEAC File Offset: 0x0002C0AC
		public static GetGAEEventResponse GetRootAsGetGAEEventResponse(ByteBuffer _bb, GetGAEEventResponse obj)
		{
			return default(GetGAEEventResponse);
		}

		// Token: 0x0600762D RID: 30253 RVA: 0x00024756 File Offset: 0x00022956
		public static bool VerifyGetGAEEventResponse(ByteBuffer _bb)
		{
			return false;
		}

		// Token: 0x0600762E RID: 30254 RVA: 0x00024759 File Offset: 0x00022959
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x0600762F RID: 30255 RVA: 0x0002DEC4 File Offset: 0x0002C0C4
		public GetGAEEventResponse __assign(int _i, ByteBuffer _bb)
		{
			return default(GetGAEEventResponse);
		}

		// Token: 0x170015FD RID: 5629
		// (get) Token: 0x06007630 RID: 30256 RVA: 0x0002475B File Offset: 0x0002295B
		public string EventID
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007631 RID: 30257 RVA: 0x0002DEDC File Offset: 0x0002C0DC
		public ArraySegment<byte>? GetEventIDBytes()
		{
			return null;
		}

		// Token: 0x06007632 RID: 30258 RVA: 0x0002475E File Offset: 0x0002295E
		public byte[] GetEventIDArray()
		{
			return null;
		}

		// Token: 0x170015FE RID: 5630
		// (get) Token: 0x06007633 RID: 30259 RVA: 0x00024761 File Offset: 0x00022961
		public long EventType
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x170015FF RID: 5631
		// (get) Token: 0x06007634 RID: 30260 RVA: 0x00024765 File Offset: 0x00022965
		public long StartTime
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x17001600 RID: 5632
		// (get) Token: 0x06007635 RID: 30261 RVA: 0x00024769 File Offset: 0x00022969
		public long FinishTime
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x17001601 RID: 5633
		// (get) Token: 0x06007636 RID: 30262 RVA: 0x0002476D File Offset: 0x0002296D
		public string Segment
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007637 RID: 30263 RVA: 0x0002DEF4 File Offset: 0x0002C0F4
		public ArraySegment<byte>? GetSegmentBytes()
		{
			return null;
		}

		// Token: 0x06007638 RID: 30264 RVA: 0x00024770 File Offset: 0x00022970
		public byte[] GetSegmentArray()
		{
			return null;
		}

		// Token: 0x06007639 RID: 30265 RVA: 0x0002DF0C File Offset: 0x0002C10C
		public static Offset<GetGAEEventResponse> CreateGetGAEEventResponse(FlatBufferBuilder builder, StringOffset eventIDOffset = default(StringOffset), long eventType = 0L, long startTime = 0L, long finishTime = 0L, StringOffset segmentOffset = default(StringOffset))
		{
			return default(Offset<GetGAEEventResponse>);
		}

		// Token: 0x0600763A RID: 30266 RVA: 0x00024773 File Offset: 0x00022973
		public static void StartGetGAEEventResponse(FlatBufferBuilder builder)
		{
		}

		// Token: 0x0600763B RID: 30267 RVA: 0x00024775 File Offset: 0x00022975
		public static void AddEventID(FlatBufferBuilder builder, StringOffset eventIDOffset)
		{
		}

		// Token: 0x0600763C RID: 30268 RVA: 0x00024777 File Offset: 0x00022977
		public static void AddEventType(FlatBufferBuilder builder, long eventType)
		{
		}

		// Token: 0x0600763D RID: 30269 RVA: 0x00024779 File Offset: 0x00022979
		public static void AddStartTime(FlatBufferBuilder builder, long startTime)
		{
		}

		// Token: 0x0600763E RID: 30270 RVA: 0x0002477B File Offset: 0x0002297B
		public static void AddFinishTime(FlatBufferBuilder builder, long finishTime)
		{
		}

		// Token: 0x0600763F RID: 30271 RVA: 0x0002477D File Offset: 0x0002297D
		public static void AddSegment(FlatBufferBuilder builder, StringOffset segmentOffset)
		{
		}

		// Token: 0x06007640 RID: 30272 RVA: 0x0002DF24 File Offset: 0x0002C124
		public static Offset<GetGAEEventResponse> EndGetGAEEventResponse(FlatBufferBuilder builder)
		{
			return default(Offset<GetGAEEventResponse>);
		}

		// Token: 0x06007641 RID: 30273 RVA: 0x0002477F File Offset: 0x0002297F
		public static void FinishGetGAEEventResponseBuffer(FlatBufferBuilder builder, Offset<GetGAEEventResponse> offset)
		{
		}

		// Token: 0x06007642 RID: 30274 RVA: 0x00024781 File Offset: 0x00022981
		public static void FinishSizePrefixedGetGAEEventResponseBuffer(FlatBufferBuilder builder, Offset<GetGAEEventResponse> offset)
		{
		}

		// Token: 0x04004050 RID: 16464
		private Table __p;
	}
}
