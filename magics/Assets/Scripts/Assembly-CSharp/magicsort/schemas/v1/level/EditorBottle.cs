using System;
using Google.FlatBuffers;

namespace magicsort.schemas.v1.level
{
	// Token: 0x02000CFC RID: 3324
	public struct EditorBottle : IFlatbufferObject
	{
		// Token: 0x1700164C RID: 5708
		// (get) Token: 0x0600777E RID: 30590 RVA: 0x000249A8 File Offset: 0x00022BA8
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600777F RID: 30591 RVA: 0x000249AB File Offset: 0x00022BAB
		public static void ValidateVersion()
		{
		}

		// Token: 0x06007780 RID: 30592 RVA: 0x0002E8CC File Offset: 0x0002CACC
		public static EditorBottle GetRootAsEditorBottle(ByteBuffer _bb)
		{
			return default(EditorBottle);
		}

		// Token: 0x06007781 RID: 30593 RVA: 0x0002E8E4 File Offset: 0x0002CAE4
		public static EditorBottle GetRootAsEditorBottle(ByteBuffer _bb, EditorBottle obj)
		{
			return default(EditorBottle);
		}

		// Token: 0x06007782 RID: 30594 RVA: 0x000249AD File Offset: 0x00022BAD
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x06007783 RID: 30595 RVA: 0x0002E8FC File Offset: 0x0002CAFC
		public EditorBottle __assign(int _i, ByteBuffer _bb)
		{
			return default(EditorBottle);
		}

		// Token: 0x1700164D RID: 5709
		// (get) Token: 0x06007784 RID: 30596 RVA: 0x000249AF File Offset: 0x00022BAF
		public int Id
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x1700164E RID: 5710
		// (get) Token: 0x06007785 RID: 30597 RVA: 0x0002E914 File Offset: 0x0002CB14
		public Position? P
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007786 RID: 30598 RVA: 0x0002E92C File Offset: 0x0002CB2C
		public Cell? C(int j)
		{
			return null;
		}

		// Token: 0x1700164F RID: 5711
		// (get) Token: 0x06007787 RID: 30599 RVA: 0x000249B2 File Offset: 0x00022BB2
		public int CLength
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17001650 RID: 5712
		// (get) Token: 0x06007788 RID: 30600 RVA: 0x0002E944 File Offset: 0x0002CB44
		public LinkBoardItemModel? LBIM
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007789 RID: 30601 RVA: 0x0002E95C File Offset: 0x0002CB5C
		public OverBoardItemModel? OBIM(int j)
		{
			return null;
		}

		// Token: 0x17001651 RID: 5713
		// (get) Token: 0x0600778A RID: 30602 RVA: 0x000249B5 File Offset: 0x00022BB5
		public int OBIMLength
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x0600778B RID: 30603 RVA: 0x000249B8 File Offset: 0x00022BB8
		public static void StartEditorBottle(FlatBufferBuilder builder)
		{
		}

		// Token: 0x0600778C RID: 30604 RVA: 0x000249BA File Offset: 0x00022BBA
		public static void AddId(FlatBufferBuilder builder, int id)
		{
		}

		// Token: 0x0600778D RID: 30605 RVA: 0x000249BC File Offset: 0x00022BBC
		public static void AddP(FlatBufferBuilder builder, Offset<Position> pOffset)
		{
		}

		// Token: 0x0600778E RID: 30606 RVA: 0x000249BE File Offset: 0x00022BBE
		public static void AddC(FlatBufferBuilder builder, VectorOffset cOffset)
		{
		}

		// Token: 0x0600778F RID: 30607 RVA: 0x0002E974 File Offset: 0x0002CB74
		public static VectorOffset CreateCVector(FlatBufferBuilder builder, Offset<Cell>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x06007790 RID: 30608 RVA: 0x0002E98C File Offset: 0x0002CB8C
		public static VectorOffset CreateCVectorBlock(FlatBufferBuilder builder, Offset<Cell>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x06007791 RID: 30609 RVA: 0x0002E9A4 File Offset: 0x0002CBA4
		public static VectorOffset CreateCVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<Cell>> data)
		{
			return default(VectorOffset);
		}

		// Token: 0x06007792 RID: 30610 RVA: 0x0002E9BC File Offset: 0x0002CBBC
		public static VectorOffset CreateCVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes)
		{
			return default(VectorOffset);
		}

		// Token: 0x06007793 RID: 30611 RVA: 0x000249C0 File Offset: 0x00022BC0
		public static void StartCVector(FlatBufferBuilder builder, int numElems)
		{
		}

		// Token: 0x06007794 RID: 30612 RVA: 0x000249C2 File Offset: 0x00022BC2
		public static void AddLBIM(FlatBufferBuilder builder, Offset<LinkBoardItemModel> lBIMOffset)
		{
		}

		// Token: 0x06007795 RID: 30613 RVA: 0x000249C4 File Offset: 0x00022BC4
		public static void AddOBIM(FlatBufferBuilder builder, VectorOffset oBIMOffset)
		{
		}

		// Token: 0x06007796 RID: 30614 RVA: 0x0002E9D4 File Offset: 0x0002CBD4
		public static VectorOffset CreateOBIMVector(FlatBufferBuilder builder, Offset<OverBoardItemModel>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x06007797 RID: 30615 RVA: 0x0002E9EC File Offset: 0x0002CBEC
		public static VectorOffset CreateOBIMVectorBlock(FlatBufferBuilder builder, Offset<OverBoardItemModel>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x06007798 RID: 30616 RVA: 0x0002EA04 File Offset: 0x0002CC04
		public static VectorOffset CreateOBIMVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<OverBoardItemModel>> data)
		{
			return default(VectorOffset);
		}

		// Token: 0x06007799 RID: 30617 RVA: 0x0002EA1C File Offset: 0x0002CC1C
		public static VectorOffset CreateOBIMVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes)
		{
			return default(VectorOffset);
		}

		// Token: 0x0600779A RID: 30618 RVA: 0x000249C6 File Offset: 0x00022BC6
		public static void StartOBIMVector(FlatBufferBuilder builder, int numElems)
		{
		}

		// Token: 0x0600779B RID: 30619 RVA: 0x0002EA34 File Offset: 0x0002CC34
		public static Offset<EditorBottle> EndEditorBottle(FlatBufferBuilder builder)
		{
			return default(Offset<EditorBottle>);
		}

		// Token: 0x04004065 RID: 16485
		private Table __p;
	}
}
