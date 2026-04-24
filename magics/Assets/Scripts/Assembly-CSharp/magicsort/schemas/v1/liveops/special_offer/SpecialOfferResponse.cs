using System;
using Google.FlatBuffers;
using magicsort.schemas.v1.common;

namespace magicsort.schemas.v1.liveops.special_offer
{
	public struct SpecialOfferResponse : IFlatbufferObject
	{
		private Table __p;

		public ByteBuffer ByteBuffer => null;

		public string EventId => null;

		public long EventType => 0L;

		public long EventStartTime => 0L;

		public long UiType => 0L;

		public long EventEndTime => 0L;

		public bool IsFinished => false;

		public bool IsClaimed => false;

		public string Segment => null;

		public SegmentedOfferPackage? SegmentedOfferPackage => null;

		public static void ValidateVersion()
		{
		}

		public static SpecialOfferResponse GetRootAsSpecialOfferResponse(ByteBuffer _bb)
		{
			return default(SpecialOfferResponse);
		}

		public static SpecialOfferResponse GetRootAsSpecialOfferResponse(ByteBuffer _bb, SpecialOfferResponse obj)
		{
			return default(SpecialOfferResponse);
		}

		public static bool VerifySpecialOfferResponse(ByteBuffer _bb)
		{
			return false;
		}

		public void __init(int _i, ByteBuffer _bb)
		{
		}

		public SpecialOfferResponse __assign(int _i, ByteBuffer _bb)
		{
			return default(SpecialOfferResponse);
		}

		public ArraySegment<byte>? GetEventIdBytes()
		{
			return null;
		}

		public byte[] GetEventIdArray()
		{
			return null;
		}

		public ArraySegment<byte>? GetSegmentBytes()
		{
			return null;
		}

		public byte[] GetSegmentArray()
		{
			return null;
		}

		public static Offset<SpecialOfferResponse> CreateSpecialOfferResponse(FlatBufferBuilder builder, StringOffset event_idOffset = default(StringOffset), long event_type = 0L, long event_start_time = 0L, long ui_type = 0L, long event_end_time = 0L, bool is_finished = false, bool is_claimed = false, StringOffset segmentOffset = default(StringOffset), Offset<SegmentedOfferPackage> segmented_offer_packageOffset = default(Offset<SegmentedOfferPackage>))
		{
			return default(Offset<SpecialOfferResponse>);
		}

		public static void StartSpecialOfferResponse(FlatBufferBuilder builder)
		{
		}

		public static void AddEventId(FlatBufferBuilder builder, StringOffset eventIdOffset)
		{
		}

		public static void AddEventType(FlatBufferBuilder builder, long eventType)
		{
		}

		public static void AddEventStartTime(FlatBufferBuilder builder, long eventStartTime)
		{
		}

		public static void AddUiType(FlatBufferBuilder builder, long uiType)
		{
		}

		public static void AddEventEndTime(FlatBufferBuilder builder, long eventEndTime)
		{
		}

		public static void AddIsFinished(FlatBufferBuilder builder, bool isFinished)
		{
		}

		public static void AddIsClaimed(FlatBufferBuilder builder, bool isClaimed)
		{
		}

		public static void AddSegment(FlatBufferBuilder builder, StringOffset segmentOffset)
		{
		}

		public static void AddSegmentedOfferPackage(FlatBufferBuilder builder, Offset<SegmentedOfferPackage> segmentedOfferPackageOffset)
		{
		}

		public static Offset<SpecialOfferResponse> EndSpecialOfferResponse(FlatBufferBuilder builder)
		{
			return default(Offset<SpecialOfferResponse>);
		}

		public static void FinishSpecialOfferResponseBuffer(FlatBufferBuilder builder, Offset<SpecialOfferResponse> offset)
		{
		}

		public static void FinishSizePrefixedSpecialOfferResponseBuffer(FlatBufferBuilder builder, Offset<SpecialOfferResponse> offset)
		{
		}
	}
}
