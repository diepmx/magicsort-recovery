using System;
using Google.FlatBuffers;

namespace magicsort.schemas.v1.liveops.task_station
{
	// Token: 0x02000CBA RID: 3258
	public struct GetTaskStationEventResponse : IFlatbufferObject
	{
		// Token: 0x17001578 RID: 5496
		// (get) Token: 0x060073E2 RID: 29666 RVA: 0x0002435F File Offset: 0x0002255F
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060073E3 RID: 29667 RVA: 0x00024362 File Offset: 0x00022562
		public static void ValidateVersion()
		{
		}

		// Token: 0x060073E4 RID: 29668 RVA: 0x0002CC1C File Offset: 0x0002AE1C
		public static GetTaskStationEventResponse GetRootAsGetTaskStationEventResponse(ByteBuffer _bb)
		{
			return default(GetTaskStationEventResponse);
		}

		// Token: 0x060073E5 RID: 29669 RVA: 0x0002CC34 File Offset: 0x0002AE34
		public static GetTaskStationEventResponse GetRootAsGetTaskStationEventResponse(ByteBuffer _bb, GetTaskStationEventResponse obj)
		{
			return default(GetTaskStationEventResponse);
		}

		// Token: 0x060073E6 RID: 29670 RVA: 0x00024364 File Offset: 0x00022564
		public static bool VerifyGetTaskStationEventResponse(ByteBuffer _bb)
		{
			return false;
		}

		// Token: 0x060073E7 RID: 29671 RVA: 0x00024367 File Offset: 0x00022567
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x060073E8 RID: 29672 RVA: 0x0002CC4C File Offset: 0x0002AE4C
		public GetTaskStationEventResponse __assign(int _i, ByteBuffer _bb)
		{
			return default(GetTaskStationEventResponse);
		}

		// Token: 0x17001579 RID: 5497
		// (get) Token: 0x060073E9 RID: 29673 RVA: 0x00024369 File Offset: 0x00022569
		public string EventId
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060073EA RID: 29674 RVA: 0x0002CC64 File Offset: 0x0002AE64
		public ArraySegment<byte>? GetEventIdBytes()
		{
			return null;
		}

		// Token: 0x060073EB RID: 29675 RVA: 0x0002436C File Offset: 0x0002256C
		public byte[] GetEventIdArray()
		{
			return null;
		}

		// Token: 0x1700157A RID: 5498
		// (get) Token: 0x060073EC RID: 29676 RVA: 0x0002436F File Offset: 0x0002256F
		public long EventType
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x1700157B RID: 5499
		// (get) Token: 0x060073ED RID: 29677 RVA: 0x00024373 File Offset: 0x00022573
		public long StartTime
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x1700157C RID: 5500
		// (get) Token: 0x060073EE RID: 29678 RVA: 0x00024377 File Offset: 0x00022577
		public long FinishTime
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x1700157D RID: 5501
		// (get) Token: 0x060073EF RID: 29679 RVA: 0x0002437B File Offset: 0x0002257B
		public string Segment
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060073F0 RID: 29680 RVA: 0x0002CC7C File Offset: 0x0002AE7C
		public ArraySegment<byte>? GetSegmentBytes()
		{
			return null;
		}

		// Token: 0x060073F1 RID: 29681 RVA: 0x0002437E File Offset: 0x0002257E
		public byte[] GetSegmentArray()
		{
			return null;
		}

		// Token: 0x060073F2 RID: 29682 RVA: 0x0002CC94 File Offset: 0x0002AE94
		public TaskStationPlayerStage? Stages(int j)
		{
			return null;
		}

		// Token: 0x1700157E RID: 5502
		// (get) Token: 0x060073F3 RID: 29683 RVA: 0x00024381 File Offset: 0x00022581
		public int StagesLength
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x060073F4 RID: 29684 RVA: 0x0002CCAC File Offset: 0x0002AEAC
		public static Offset<GetTaskStationEventResponse> CreateGetTaskStationEventResponse(FlatBufferBuilder builder, StringOffset event_idOffset = default(StringOffset), long event_type = 0L, long start_time = 0L, long finish_time = 0L, StringOffset segmentOffset = default(StringOffset), VectorOffset stagesOffset = default(VectorOffset))
		{
			return default(Offset<GetTaskStationEventResponse>);
		}

		// Token: 0x060073F5 RID: 29685 RVA: 0x00024384 File Offset: 0x00022584
		public static void StartGetTaskStationEventResponse(FlatBufferBuilder builder)
		{
		}

		// Token: 0x060073F6 RID: 29686 RVA: 0x00024386 File Offset: 0x00022586
		public static void AddEventId(FlatBufferBuilder builder, StringOffset eventIdOffset)
		{
		}

		// Token: 0x060073F7 RID: 29687 RVA: 0x00024388 File Offset: 0x00022588
		public static void AddEventType(FlatBufferBuilder builder, long eventType)
		{
		}

		// Token: 0x060073F8 RID: 29688 RVA: 0x0002438A File Offset: 0x0002258A
		public static void AddStartTime(FlatBufferBuilder builder, long startTime)
		{
		}

		// Token: 0x060073F9 RID: 29689 RVA: 0x0002438C File Offset: 0x0002258C
		public static void AddFinishTime(FlatBufferBuilder builder, long finishTime)
		{
		}

		// Token: 0x060073FA RID: 29690 RVA: 0x0002438E File Offset: 0x0002258E
		public static void AddSegment(FlatBufferBuilder builder, StringOffset segmentOffset)
		{
		}

		// Token: 0x060073FB RID: 29691 RVA: 0x00024390 File Offset: 0x00022590
		public static void AddStages(FlatBufferBuilder builder, VectorOffset stagesOffset)
		{
		}

		// Token: 0x060073FC RID: 29692 RVA: 0x0002CCC4 File Offset: 0x0002AEC4
		public static VectorOffset CreateStagesVector(FlatBufferBuilder builder, Offset<TaskStationPlayerStage>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060073FD RID: 29693 RVA: 0x0002CCDC File Offset: 0x0002AEDC
		public static VectorOffset CreateStagesVectorBlock(FlatBufferBuilder builder, Offset<TaskStationPlayerStage>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060073FE RID: 29694 RVA: 0x0002CCF4 File Offset: 0x0002AEF4
		public static VectorOffset CreateStagesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<TaskStationPlayerStage>> data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060073FF RID: 29695 RVA: 0x0002CD0C File Offset: 0x0002AF0C
		public static VectorOffset CreateStagesVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes)
		{
			return default(VectorOffset);
		}

		// Token: 0x06007400 RID: 29696 RVA: 0x00024392 File Offset: 0x00022592
		public static void StartStagesVector(FlatBufferBuilder builder, int numElems)
		{
		}

		// Token: 0x06007401 RID: 29697 RVA: 0x0002CD24 File Offset: 0x0002AF24
		public static Offset<GetTaskStationEventResponse> EndGetTaskStationEventResponse(FlatBufferBuilder builder)
		{
			return default(Offset<GetTaskStationEventResponse>);
		}

		// Token: 0x06007402 RID: 29698 RVA: 0x00024394 File Offset: 0x00022594
		public static void FinishGetTaskStationEventResponseBuffer(FlatBufferBuilder builder, Offset<GetTaskStationEventResponse> offset)
		{
		}

		// Token: 0x06007403 RID: 29699 RVA: 0x00024396 File Offset: 0x00022596
		public static void FinishSizePrefixedGetTaskStationEventResponseBuffer(FlatBufferBuilder builder, Offset<GetTaskStationEventResponse> offset)
		{
		}

		// Token: 0x04004036 RID: 16438
		private Table __p;
	}
}
