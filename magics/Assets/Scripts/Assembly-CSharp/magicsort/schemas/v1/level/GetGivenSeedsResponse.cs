using System;
using Google.FlatBuffers;

namespace magicsort.schemas.v1.level
{
	// Token: 0x02000D00 RID: 3328
	public struct GetGivenSeedsResponse : IFlatbufferObject
	{
		// Token: 0x17001657 RID: 5719
		// (get) Token: 0x060077B7 RID: 30647 RVA: 0x000249F0 File Offset: 0x00022BF0
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060077B8 RID: 30648 RVA: 0x000249F3 File Offset: 0x00022BF3
		public static void ValidateVersion()
		{
		}

		// Token: 0x060077B9 RID: 30649 RVA: 0x0002EB54 File Offset: 0x0002CD54
		public static GetGivenSeedsResponse GetRootAsGetGivenSeedsResponse(ByteBuffer _bb)
		{
			return default(GetGivenSeedsResponse);
		}

		// Token: 0x060077BA RID: 30650 RVA: 0x0002EB6C File Offset: 0x0002CD6C
		public static GetGivenSeedsResponse GetRootAsGetGivenSeedsResponse(ByteBuffer _bb, GetGivenSeedsResponse obj)
		{
			return default(GetGivenSeedsResponse);
		}

		// Token: 0x060077BB RID: 30651 RVA: 0x000249F5 File Offset: 0x00022BF5
		public static bool VerifyGetGivenSeedsResponse(ByteBuffer _bb)
		{
			return false;
		}

		// Token: 0x060077BC RID: 30652 RVA: 0x000249F8 File Offset: 0x00022BF8
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x060077BD RID: 30653 RVA: 0x0002EB84 File Offset: 0x0002CD84
		public GetGivenSeedsResponse __assign(int _i, ByteBuffer _bb)
		{
			return default(GetGivenSeedsResponse);
		}

		// Token: 0x060077BE RID: 30654 RVA: 0x0002EB9C File Offset: 0x0002CD9C
		public EditorJSON? Seeds(int j)
		{
			return null;
		}

		// Token: 0x17001658 RID: 5720
		// (get) Token: 0x060077BF RID: 30655 RVA: 0x000249FA File Offset: 0x00022BFA
		public int SeedsLength
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x060077C0 RID: 30656 RVA: 0x0002EBB4 File Offset: 0x0002CDB4
		public static Offset<GetGivenSeedsResponse> CreateGetGivenSeedsResponse(FlatBufferBuilder builder, VectorOffset seedsOffset = default(VectorOffset))
		{
			return default(Offset<GetGivenSeedsResponse>);
		}

		// Token: 0x060077C1 RID: 30657 RVA: 0x000249FD File Offset: 0x00022BFD
		public static void StartGetGivenSeedsResponse(FlatBufferBuilder builder)
		{
		}

		// Token: 0x060077C2 RID: 30658 RVA: 0x000249FF File Offset: 0x00022BFF
		public static void AddSeeds(FlatBufferBuilder builder, VectorOffset seedsOffset)
		{
		}

		// Token: 0x060077C3 RID: 30659 RVA: 0x0002EBCC File Offset: 0x0002CDCC
		public static VectorOffset CreateSeedsVector(FlatBufferBuilder builder, Offset<EditorJSON>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060077C4 RID: 30660 RVA: 0x0002EBE4 File Offset: 0x0002CDE4
		public static VectorOffset CreateSeedsVectorBlock(FlatBufferBuilder builder, Offset<EditorJSON>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060077C5 RID: 30661 RVA: 0x0002EBFC File Offset: 0x0002CDFC
		public static VectorOffset CreateSeedsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<EditorJSON>> data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060077C6 RID: 30662 RVA: 0x0002EC14 File Offset: 0x0002CE14
		public static VectorOffset CreateSeedsVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes)
		{
			return default(VectorOffset);
		}

		// Token: 0x060077C7 RID: 30663 RVA: 0x00024A01 File Offset: 0x00022C01
		public static void StartSeedsVector(FlatBufferBuilder builder, int numElems)
		{
		}

		// Token: 0x060077C8 RID: 30664 RVA: 0x0002EC2C File Offset: 0x0002CE2C
		public static Offset<GetGivenSeedsResponse> EndGetGivenSeedsResponse(FlatBufferBuilder builder)
		{
			return default(Offset<GetGivenSeedsResponse>);
		}

		// Token: 0x060077C9 RID: 30665 RVA: 0x00024A03 File Offset: 0x00022C03
		public static void FinishGetGivenSeedsResponseBuffer(FlatBufferBuilder builder, Offset<GetGivenSeedsResponse> offset)
		{
		}

		// Token: 0x060077CA RID: 30666 RVA: 0x00024A05 File Offset: 0x00022C05
		public static void FinishSizePrefixedGetGivenSeedsResponseBuffer(FlatBufferBuilder builder, Offset<GetGivenSeedsResponse> offset)
		{
		}

		// Token: 0x04004067 RID: 16487
		private Table __p;
	}
}
