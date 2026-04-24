using System;
using Google.FlatBuffers;
using magicsort.schemas.v1.common;

namespace magicsort.schemas.v1.liveops.choose_one_offer
{
	// Token: 0x02000CED RID: 3309
	public struct ChooseOneOfferResponse : IFlatbufferObject
	{
		// Token: 0x17001617 RID: 5655
		// (get) Token: 0x060076AB RID: 30379 RVA: 0x0002483D File Offset: 0x00022A3D
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060076AC RID: 30380 RVA: 0x00024840 File Offset: 0x00022A40
		public static void ValidateVersion()
		{
		}

		// Token: 0x060076AD RID: 30381 RVA: 0x0002E23C File Offset: 0x0002C43C
		public static ChooseOneOfferResponse GetRootAsChooseOneOfferResponse(ByteBuffer _bb)
		{
			return default(ChooseOneOfferResponse);
		}

		// Token: 0x060076AE RID: 30382 RVA: 0x0002E254 File Offset: 0x0002C454
		public static ChooseOneOfferResponse GetRootAsChooseOneOfferResponse(ByteBuffer _bb, ChooseOneOfferResponse obj)
		{
			return default(ChooseOneOfferResponse);
		}

		// Token: 0x060076AF RID: 30383 RVA: 0x00024842 File Offset: 0x00022A42
		public static bool VerifyChooseOneOfferResponse(ByteBuffer _bb)
		{
			return false;
		}

		// Token: 0x060076B0 RID: 30384 RVA: 0x00024845 File Offset: 0x00022A45
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x060076B1 RID: 30385 RVA: 0x0002E26C File Offset: 0x0002C46C
		public ChooseOneOfferResponse __assign(int _i, ByteBuffer _bb)
		{
			return default(ChooseOneOfferResponse);
		}

		// Token: 0x17001618 RID: 5656
		// (get) Token: 0x060076B2 RID: 30386 RVA: 0x00024847 File Offset: 0x00022A47
		public string EventId
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060076B3 RID: 30387 RVA: 0x0002E284 File Offset: 0x0002C484
		public ArraySegment<byte>? GetEventIdBytes()
		{
			return null;
		}

		// Token: 0x060076B4 RID: 30388 RVA: 0x0002484A File Offset: 0x00022A4A
		public byte[] GetEventIdArray()
		{
			return null;
		}

		// Token: 0x17001619 RID: 5657
		// (get) Token: 0x060076B5 RID: 30389 RVA: 0x0002484D File Offset: 0x00022A4D
		public long EventType
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x1700161A RID: 5658
		// (get) Token: 0x060076B6 RID: 30390 RVA: 0x00024851 File Offset: 0x00022A51
		public long EventStartTime
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x1700161B RID: 5659
		// (get) Token: 0x060076B7 RID: 30391 RVA: 0x00024855 File Offset: 0x00022A55
		public long EventEndTime
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x1700161C RID: 5660
		// (get) Token: 0x060076B8 RID: 30392 RVA: 0x00024859 File Offset: 0x00022A59
		public bool IsFinished
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700161D RID: 5661
		// (get) Token: 0x060076B9 RID: 30393 RVA: 0x0002485C File Offset: 0x00022A5C
		public bool IsClaimed
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700161E RID: 5662
		// (get) Token: 0x060076BA RID: 30394 RVA: 0x0002485F File Offset: 0x00022A5F
		public string Segment
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060076BB RID: 30395 RVA: 0x0002E29C File Offset: 0x0002C49C
		public ArraySegment<byte>? GetSegmentBytes()
		{
			return null;
		}

		// Token: 0x060076BC RID: 30396 RVA: 0x00024862 File Offset: 0x00022A62
		public byte[] GetSegmentArray()
		{
			return null;
		}

		// Token: 0x060076BD RID: 30397 RVA: 0x0002E2B4 File Offset: 0x0002C4B4
		public SegmentedOfferPackageWithID? SegmentedOfferPackages(int j)
		{
			return null;
		}

		// Token: 0x1700161F RID: 5663
		// (get) Token: 0x060076BE RID: 30398 RVA: 0x00024865 File Offset: 0x00022A65
		public int SegmentedOfferPackagesLength
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17001620 RID: 5664
		// (get) Token: 0x060076BF RID: 30399 RVA: 0x0002E2CC File Offset: 0x0002C4CC
		public SegmentedOfferPackageWithID? AllSegmentedOfferPackage
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060076C0 RID: 30400 RVA: 0x0002E2E4 File Offset: 0x0002C4E4
		public static Offset<ChooseOneOfferResponse> CreateChooseOneOfferResponse(FlatBufferBuilder builder, StringOffset event_idOffset = default(StringOffset), long event_type = 0L, long event_start_time = 0L, long event_end_time = 0L, bool is_finished = false, bool is_claimed = false, StringOffset segmentOffset = default(StringOffset), VectorOffset segmented_offer_packagesOffset = default(VectorOffset), Offset<SegmentedOfferPackageWithID> all_segmented_offer_packageOffset = default(Offset<SegmentedOfferPackageWithID>))
		{
			return default(Offset<ChooseOneOfferResponse>);
		}

		// Token: 0x060076C1 RID: 30401 RVA: 0x00024868 File Offset: 0x00022A68
		public static void StartChooseOneOfferResponse(FlatBufferBuilder builder)
		{
		}

		// Token: 0x060076C2 RID: 30402 RVA: 0x0002486A File Offset: 0x00022A6A
		public static void AddEventId(FlatBufferBuilder builder, StringOffset eventIdOffset)
		{
		}

		// Token: 0x060076C3 RID: 30403 RVA: 0x0002486C File Offset: 0x00022A6C
		public static void AddEventType(FlatBufferBuilder builder, long eventType)
		{
		}

		// Token: 0x060076C4 RID: 30404 RVA: 0x0002486E File Offset: 0x00022A6E
		public static void AddEventStartTime(FlatBufferBuilder builder, long eventStartTime)
		{
		}

		// Token: 0x060076C5 RID: 30405 RVA: 0x00024870 File Offset: 0x00022A70
		public static void AddEventEndTime(FlatBufferBuilder builder, long eventEndTime)
		{
		}

		// Token: 0x060076C6 RID: 30406 RVA: 0x00024872 File Offset: 0x00022A72
		public static void AddIsFinished(FlatBufferBuilder builder, bool isFinished)
		{
		}

		// Token: 0x060076C7 RID: 30407 RVA: 0x00024874 File Offset: 0x00022A74
		public static void AddIsClaimed(FlatBufferBuilder builder, bool isClaimed)
		{
		}

		// Token: 0x060076C8 RID: 30408 RVA: 0x00024876 File Offset: 0x00022A76
		public static void AddSegment(FlatBufferBuilder builder, StringOffset segmentOffset)
		{
		}

		// Token: 0x060076C9 RID: 30409 RVA: 0x00024878 File Offset: 0x00022A78
		public static void AddSegmentedOfferPackages(FlatBufferBuilder builder, VectorOffset segmentedOfferPackagesOffset)
		{
		}

		// Token: 0x060076CA RID: 30410 RVA: 0x0002E2FC File Offset: 0x0002C4FC
		public static VectorOffset CreateSegmentedOfferPackagesVector(FlatBufferBuilder builder, Offset<SegmentedOfferPackageWithID>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060076CB RID: 30411 RVA: 0x0002E314 File Offset: 0x0002C514
		public static VectorOffset CreateSegmentedOfferPackagesVectorBlock(FlatBufferBuilder builder, Offset<SegmentedOfferPackageWithID>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060076CC RID: 30412 RVA: 0x0002E32C File Offset: 0x0002C52C
		public static VectorOffset CreateSegmentedOfferPackagesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<SegmentedOfferPackageWithID>> data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060076CD RID: 30413 RVA: 0x0002E344 File Offset: 0x0002C544
		public static VectorOffset CreateSegmentedOfferPackagesVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes)
		{
			return default(VectorOffset);
		}

		// Token: 0x060076CE RID: 30414 RVA: 0x0002487A File Offset: 0x00022A7A
		public static void StartSegmentedOfferPackagesVector(FlatBufferBuilder builder, int numElems)
		{
		}

		// Token: 0x060076CF RID: 30415 RVA: 0x0002487C File Offset: 0x00022A7C
		public static void AddAllSegmentedOfferPackage(FlatBufferBuilder builder, Offset<SegmentedOfferPackageWithID> allSegmentedOfferPackageOffset)
		{
		}

		// Token: 0x060076D0 RID: 30416 RVA: 0x0002E35C File Offset: 0x0002C55C
		public static Offset<ChooseOneOfferResponse> EndChooseOneOfferResponse(FlatBufferBuilder builder)
		{
			return default(Offset<ChooseOneOfferResponse>);
		}

		// Token: 0x060076D1 RID: 30417 RVA: 0x0002487E File Offset: 0x00022A7E
		public static void FinishChooseOneOfferResponseBuffer(FlatBufferBuilder builder, Offset<ChooseOneOfferResponse> offset)
		{
		}

		// Token: 0x060076D2 RID: 30418 RVA: 0x00024880 File Offset: 0x00022A80
		public static void FinishSizePrefixedChooseOneOfferResponseBuffer(FlatBufferBuilder builder, Offset<ChooseOneOfferResponse> offset)
		{
		}

		// Token: 0x04004055 RID: 16469
		private Table __p;
	}
}
