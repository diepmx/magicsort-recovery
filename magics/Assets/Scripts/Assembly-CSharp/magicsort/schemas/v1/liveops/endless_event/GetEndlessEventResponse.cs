using System;
using Google.FlatBuffers;

namespace magicsort.schemas.v1.liveops.endless_event
{
	// Token: 0x02000CE5 RID: 3301
	public struct GetEndlessEventResponse : IFlatbufferObject
	{
		// Token: 0x17001602 RID: 5634
		// (get) Token: 0x06007644 RID: 30276 RVA: 0x00024786 File Offset: 0x00022986
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007645 RID: 30277 RVA: 0x00024789 File Offset: 0x00022989
		public static void ValidateVersion()
		{
		}

		// Token: 0x06007646 RID: 30278 RVA: 0x0002DF3C File Offset: 0x0002C13C
		public static GetEndlessEventResponse GetRootAsGetEndlessEventResponse(ByteBuffer _bb)
		{
			return default(GetEndlessEventResponse);
		}

		// Token: 0x06007647 RID: 30279 RVA: 0x0002DF54 File Offset: 0x0002C154
		public static GetEndlessEventResponse GetRootAsGetEndlessEventResponse(ByteBuffer _bb, GetEndlessEventResponse obj)
		{
			return default(GetEndlessEventResponse);
		}

		// Token: 0x06007648 RID: 30280 RVA: 0x0002478B File Offset: 0x0002298B
		public static bool VerifyGetEndlessEventResponse(ByteBuffer _bb)
		{
			return false;
		}

		// Token: 0x06007649 RID: 30281 RVA: 0x0002478E File Offset: 0x0002298E
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x0600764A RID: 30282 RVA: 0x0002DF6C File Offset: 0x0002C16C
		public GetEndlessEventResponse __assign(int _i, ByteBuffer _bb)
		{
			return default(GetEndlessEventResponse);
		}

		// Token: 0x17001603 RID: 5635
		// (get) Token: 0x0600764B RID: 30283 RVA: 0x00024790 File Offset: 0x00022990
		public string EventId
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600764C RID: 30284 RVA: 0x0002DF84 File Offset: 0x0002C184
		public ArraySegment<byte>? GetEventIdBytes()
		{
			return null;
		}

		// Token: 0x0600764D RID: 30285 RVA: 0x00024793 File Offset: 0x00022993
		public byte[] GetEventIdArray()
		{
			return null;
		}

		// Token: 0x17001604 RID: 5636
		// (get) Token: 0x0600764E RID: 30286 RVA: 0x00024796 File Offset: 0x00022996
		public long EventType
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x17001605 RID: 5637
		// (get) Token: 0x0600764F RID: 30287 RVA: 0x0002479A File Offset: 0x0002299A
		public long EventStartTime
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x17001606 RID: 5638
		// (get) Token: 0x06007650 RID: 30288 RVA: 0x0002479E File Offset: 0x0002299E
		public long EventEndTime
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x17001607 RID: 5639
		// (get) Token: 0x06007651 RID: 30289 RVA: 0x000247A2 File Offset: 0x000229A2
		public bool IsFinished
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001608 RID: 5640
		// (get) Token: 0x06007652 RID: 30290 RVA: 0x000247A5 File Offset: 0x000229A5
		public bool IsClaimed
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001609 RID: 5641
		// (get) Token: 0x06007653 RID: 30291 RVA: 0x000247A8 File Offset: 0x000229A8
		public string Segment
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007654 RID: 30292 RVA: 0x0002DF9C File Offset: 0x0002C19C
		public ArraySegment<byte>? GetSegmentBytes()
		{
			return null;
		}

		// Token: 0x06007655 RID: 30293 RVA: 0x000247AB File Offset: 0x000229AB
		public byte[] GetSegmentArray()
		{
			return null;
		}

		// Token: 0x1700160A RID: 5642
		// (get) Token: 0x06007656 RID: 30294 RVA: 0x000247AE File Offset: 0x000229AE
		public string Steps
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007657 RID: 30295 RVA: 0x0002DFB4 File Offset: 0x0002C1B4
		public ArraySegment<byte>? GetStepsBytes()
		{
			return null;
		}

		// Token: 0x06007658 RID: 30296 RVA: 0x000247B1 File Offset: 0x000229B1
		public byte[] GetStepsArray()
		{
			return null;
		}

		// Token: 0x06007659 RID: 30297 RVA: 0x0002DFCC File Offset: 0x0002C1CC
		public static Offset<GetEndlessEventResponse> CreateGetEndlessEventResponse(FlatBufferBuilder builder, StringOffset event_idOffset = default(StringOffset), long event_type = 0L, long event_start_time = 0L, long event_end_time = 0L, bool is_finished = false, bool is_claimed = false, StringOffset segmentOffset = default(StringOffset), StringOffset stepsOffset = default(StringOffset))
		{
			return default(Offset<GetEndlessEventResponse>);
		}

		// Token: 0x0600765A RID: 30298 RVA: 0x000247B4 File Offset: 0x000229B4
		public static void StartGetEndlessEventResponse(FlatBufferBuilder builder)
		{
		}

		// Token: 0x0600765B RID: 30299 RVA: 0x000247B6 File Offset: 0x000229B6
		public static void AddEventId(FlatBufferBuilder builder, StringOffset eventIdOffset)
		{
		}

		// Token: 0x0600765C RID: 30300 RVA: 0x000247B8 File Offset: 0x000229B8
		public static void AddEventType(FlatBufferBuilder builder, long eventType)
		{
		}

		// Token: 0x0600765D RID: 30301 RVA: 0x000247BA File Offset: 0x000229BA
		public static void AddEventStartTime(FlatBufferBuilder builder, long eventStartTime)
		{
		}

		// Token: 0x0600765E RID: 30302 RVA: 0x000247BC File Offset: 0x000229BC
		public static void AddEventEndTime(FlatBufferBuilder builder, long eventEndTime)
		{
		}

		// Token: 0x0600765F RID: 30303 RVA: 0x000247BE File Offset: 0x000229BE
		public static void AddIsFinished(FlatBufferBuilder builder, bool isFinished)
		{
		}

		// Token: 0x06007660 RID: 30304 RVA: 0x000247C0 File Offset: 0x000229C0
		public static void AddIsClaimed(FlatBufferBuilder builder, bool isClaimed)
		{
		}

		// Token: 0x06007661 RID: 30305 RVA: 0x000247C2 File Offset: 0x000229C2
		public static void AddSegment(FlatBufferBuilder builder, StringOffset segmentOffset)
		{
		}

		// Token: 0x06007662 RID: 30306 RVA: 0x000247C4 File Offset: 0x000229C4
		public static void AddSteps(FlatBufferBuilder builder, StringOffset stepsOffset)
		{
		}

		// Token: 0x06007663 RID: 30307 RVA: 0x0002DFE4 File Offset: 0x0002C1E4
		public static Offset<GetEndlessEventResponse> EndGetEndlessEventResponse(FlatBufferBuilder builder)
		{
			return default(Offset<GetEndlessEventResponse>);
		}

		// Token: 0x06007664 RID: 30308 RVA: 0x000247C6 File Offset: 0x000229C6
		public static void FinishGetEndlessEventResponseBuffer(FlatBufferBuilder builder, Offset<GetEndlessEventResponse> offset)
		{
		}

		// Token: 0x06007665 RID: 30309 RVA: 0x000247C8 File Offset: 0x000229C8
		public static void FinishSizePrefixedGetEndlessEventResponseBuffer(FlatBufferBuilder builder, Offset<GetEndlessEventResponse> offset)
		{
		}

		// Token: 0x04004051 RID: 16465
		private Table __p;
	}
}
