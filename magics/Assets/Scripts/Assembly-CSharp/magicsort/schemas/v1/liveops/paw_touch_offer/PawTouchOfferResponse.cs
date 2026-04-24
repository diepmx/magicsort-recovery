using System;
using Google.FlatBuffers;
using magicsort.schemas.v1.common;

namespace magicsort.schemas.v1.liveops.paw_touch_offer
{
	// Token: 0x02000CCD RID: 3277
	public struct PawTouchOfferResponse : IFlatbufferObject
	{
		// Token: 0x170015B3 RID: 5555
		// (get) Token: 0x060074E8 RID: 29928 RVA: 0x0002451E File Offset: 0x0002271E
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060074E9 RID: 29929 RVA: 0x00024521 File Offset: 0x00022721
		public static void ValidateVersion()
		{
		}

		// Token: 0x060074EA RID: 29930 RVA: 0x0002D4A4 File Offset: 0x0002B6A4
		public static PawTouchOfferResponse GetRootAsPawTouchOfferResponse(ByteBuffer _bb)
		{
			return default(PawTouchOfferResponse);
		}

		// Token: 0x060074EB RID: 29931 RVA: 0x0002D4BC File Offset: 0x0002B6BC
		public static PawTouchOfferResponse GetRootAsPawTouchOfferResponse(ByteBuffer _bb, PawTouchOfferResponse obj)
		{
			return default(PawTouchOfferResponse);
		}

		// Token: 0x060074EC RID: 29932 RVA: 0x00024523 File Offset: 0x00022723
		public static bool VerifyPawTouchOfferResponse(ByteBuffer _bb)
		{
			return false;
		}

		// Token: 0x060074ED RID: 29933 RVA: 0x00024526 File Offset: 0x00022726
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x060074EE RID: 29934 RVA: 0x0002D4D4 File Offset: 0x0002B6D4
		public PawTouchOfferResponse __assign(int _i, ByteBuffer _bb)
		{
			return default(PawTouchOfferResponse);
		}

		// Token: 0x170015B4 RID: 5556
		// (get) Token: 0x060074EF RID: 29935 RVA: 0x00024528 File Offset: 0x00022728
		public string EventId
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060074F0 RID: 29936 RVA: 0x0002D4EC File Offset: 0x0002B6EC
		public ArraySegment<byte>? GetEventIdBytes()
		{
			return null;
		}

		// Token: 0x060074F1 RID: 29937 RVA: 0x0002452B File Offset: 0x0002272B
		public byte[] GetEventIdArray()
		{
			return null;
		}

		// Token: 0x170015B5 RID: 5557
		// (get) Token: 0x060074F2 RID: 29938 RVA: 0x0002452E File Offset: 0x0002272E
		public long EventType
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x170015B6 RID: 5558
		// (get) Token: 0x060074F3 RID: 29939 RVA: 0x00024532 File Offset: 0x00022732
		public long EndTime
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x170015B7 RID: 5559
		// (get) Token: 0x060074F4 RID: 29940 RVA: 0x00024536 File Offset: 0x00022736
		public string Segment
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060074F5 RID: 29941 RVA: 0x0002D504 File Offset: 0x0002B704
		public ArraySegment<byte>? GetSegmentBytes()
		{
			return null;
		}

		// Token: 0x060074F6 RID: 29942 RVA: 0x00024539 File Offset: 0x00022739
		public byte[] GetSegmentArray()
		{
			return null;
		}

		// Token: 0x170015B8 RID: 5560
		// (get) Token: 0x060074F7 RID: 29943 RVA: 0x0002D51C File Offset: 0x0002B71C
		public SegmentedOfferPackage? SegmentedOfferPackage
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060074F8 RID: 29944 RVA: 0x0002D534 File Offset: 0x0002B734
		public static Offset<PawTouchOfferResponse> CreatePawTouchOfferResponse(FlatBufferBuilder builder, StringOffset event_idOffset = default(StringOffset), long event_type = 0L, long end_time = 0L, StringOffset segmentOffset = default(StringOffset), Offset<SegmentedOfferPackage> segmented_offer_packageOffset = default(Offset<SegmentedOfferPackage>))
		{
			return default(Offset<PawTouchOfferResponse>);
		}

		// Token: 0x060074F9 RID: 29945 RVA: 0x0002453C File Offset: 0x0002273C
		public static void StartPawTouchOfferResponse(FlatBufferBuilder builder)
		{
		}

		// Token: 0x060074FA RID: 29946 RVA: 0x0002453E File Offset: 0x0002273E
		public static void AddEventId(FlatBufferBuilder builder, StringOffset eventIdOffset)
		{
		}

		// Token: 0x060074FB RID: 29947 RVA: 0x00024540 File Offset: 0x00022740
		public static void AddEventType(FlatBufferBuilder builder, long eventType)
		{
		}

		// Token: 0x060074FC RID: 29948 RVA: 0x00024542 File Offset: 0x00022742
		public static void AddEndTime(FlatBufferBuilder builder, long endTime)
		{
		}

		// Token: 0x060074FD RID: 29949 RVA: 0x00024544 File Offset: 0x00022744
		public static void AddSegment(FlatBufferBuilder builder, StringOffset segmentOffset)
		{
		}

		// Token: 0x060074FE RID: 29950 RVA: 0x00024546 File Offset: 0x00022746
		public static void AddSegmentedOfferPackage(FlatBufferBuilder builder, Offset<SegmentedOfferPackage> segmentedOfferPackageOffset)
		{
		}

		// Token: 0x060074FF RID: 29951 RVA: 0x0002D54C File Offset: 0x0002B74C
		public static Offset<PawTouchOfferResponse> EndPawTouchOfferResponse(FlatBufferBuilder builder)
		{
			return default(Offset<PawTouchOfferResponse>);
		}

		// Token: 0x06007500 RID: 29952 RVA: 0x00024548 File Offset: 0x00022748
		public static void FinishPawTouchOfferResponseBuffer(FlatBufferBuilder builder, Offset<PawTouchOfferResponse> offset)
		{
		}

		// Token: 0x06007501 RID: 29953 RVA: 0x0002454A File Offset: 0x0002274A
		public static void FinishSizePrefixedPawTouchOfferResponseBuffer(FlatBufferBuilder builder, Offset<PawTouchOfferResponse> offset)
		{
		}

		// Token: 0x04004045 RID: 16453
		private Table __p;
	}
}
