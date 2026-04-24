using System;
using Google.FlatBuffers;

namespace magicsort.schemas.v1.liveops.daily_reward
{
	// Token: 0x02000CE7 RID: 3303
	public struct GetDailyRewardEventResponse : IFlatbufferObject
	{
		// Token: 0x1700160B RID: 5643
		// (get) Token: 0x06007667 RID: 30311 RVA: 0x000247CD File Offset: 0x000229CD
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007668 RID: 30312 RVA: 0x000247D0 File Offset: 0x000229D0
		public static void ValidateVersion()
		{
		}

		// Token: 0x06007669 RID: 30313 RVA: 0x0002DFFC File Offset: 0x0002C1FC
		public static GetDailyRewardEventResponse GetRootAsGetDailyRewardEventResponse(ByteBuffer _bb)
		{
			return default(GetDailyRewardEventResponse);
		}

		// Token: 0x0600766A RID: 30314 RVA: 0x0002E014 File Offset: 0x0002C214
		public static GetDailyRewardEventResponse GetRootAsGetDailyRewardEventResponse(ByteBuffer _bb, GetDailyRewardEventResponse obj)
		{
			return default(GetDailyRewardEventResponse);
		}

		// Token: 0x0600766B RID: 30315 RVA: 0x000247D2 File Offset: 0x000229D2
		public static bool VerifyGetDailyRewardEventResponse(ByteBuffer _bb)
		{
			return false;
		}

		// Token: 0x0600766C RID: 30316 RVA: 0x000247D5 File Offset: 0x000229D5
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x0600766D RID: 30317 RVA: 0x0002E02C File Offset: 0x0002C22C
		public GetDailyRewardEventResponse __assign(int _i, ByteBuffer _bb)
		{
			return default(GetDailyRewardEventResponse);
		}

		// Token: 0x1700160C RID: 5644
		// (get) Token: 0x0600766E RID: 30318 RVA: 0x000247D7 File Offset: 0x000229D7
		public string EventId
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600766F RID: 30319 RVA: 0x0002E044 File Offset: 0x0002C244
		public ArraySegment<byte>? GetEventIdBytes()
		{
			return null;
		}

		// Token: 0x06007670 RID: 30320 RVA: 0x000247DA File Offset: 0x000229DA
		public byte[] GetEventIdArray()
		{
			return null;
		}

		// Token: 0x1700160D RID: 5645
		// (get) Token: 0x06007671 RID: 30321 RVA: 0x000247DD File Offset: 0x000229DD
		public long EventType
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x1700160E RID: 5646
		// (get) Token: 0x06007672 RID: 30322 RVA: 0x000247E1 File Offset: 0x000229E1
		public long StartTime
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x1700160F RID: 5647
		// (get) Token: 0x06007673 RID: 30323 RVA: 0x000247E5 File Offset: 0x000229E5
		public long FinishTime
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x17001610 RID: 5648
		// (get) Token: 0x06007674 RID: 30324 RVA: 0x000247E9 File Offset: 0x000229E9
		public string Segment
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007675 RID: 30325 RVA: 0x0002E05C File Offset: 0x0002C25C
		public ArraySegment<byte>? GetSegmentBytes()
		{
			return null;
		}

		// Token: 0x06007676 RID: 30326 RVA: 0x000247EC File Offset: 0x000229EC
		public byte[] GetSegmentArray()
		{
			return null;
		}

		// Token: 0x06007677 RID: 30327 RVA: 0x0002E074 File Offset: 0x0002C274
		public static Offset<GetDailyRewardEventResponse> CreateGetDailyRewardEventResponse(FlatBufferBuilder builder, StringOffset event_idOffset = default(StringOffset), long event_type = 0L, long start_time = 0L, long finish_time = 0L, StringOffset segmentOffset = default(StringOffset))
		{
			return default(Offset<GetDailyRewardEventResponse>);
		}

		// Token: 0x06007678 RID: 30328 RVA: 0x000247EF File Offset: 0x000229EF
		public static void StartGetDailyRewardEventResponse(FlatBufferBuilder builder)
		{
		}

		// Token: 0x06007679 RID: 30329 RVA: 0x000247F1 File Offset: 0x000229F1
		public static void AddEventId(FlatBufferBuilder builder, StringOffset eventIdOffset)
		{
		}

		// Token: 0x0600767A RID: 30330 RVA: 0x000247F3 File Offset: 0x000229F3
		public static void AddEventType(FlatBufferBuilder builder, long eventType)
		{
		}

		// Token: 0x0600767B RID: 30331 RVA: 0x000247F5 File Offset: 0x000229F5
		public static void AddStartTime(FlatBufferBuilder builder, long startTime)
		{
		}

		// Token: 0x0600767C RID: 30332 RVA: 0x000247F7 File Offset: 0x000229F7
		public static void AddFinishTime(FlatBufferBuilder builder, long finishTime)
		{
		}

		// Token: 0x0600767D RID: 30333 RVA: 0x000247F9 File Offset: 0x000229F9
		public static void AddSegment(FlatBufferBuilder builder, StringOffset segmentOffset)
		{
		}

		// Token: 0x0600767E RID: 30334 RVA: 0x0002E08C File Offset: 0x0002C28C
		public static Offset<GetDailyRewardEventResponse> EndGetDailyRewardEventResponse(FlatBufferBuilder builder)
		{
			return default(Offset<GetDailyRewardEventResponse>);
		}

		// Token: 0x0600767F RID: 30335 RVA: 0x000247FB File Offset: 0x000229FB
		public static void FinishGetDailyRewardEventResponseBuffer(FlatBufferBuilder builder, Offset<GetDailyRewardEventResponse> offset)
		{
		}

		// Token: 0x06007680 RID: 30336 RVA: 0x000247FD File Offset: 0x000229FD
		public static void FinishSizePrefixedGetDailyRewardEventResponseBuffer(FlatBufferBuilder builder, Offset<GetDailyRewardEventResponse> offset)
		{
		}

		// Token: 0x04004052 RID: 16466
		private Table __p;
	}
}
