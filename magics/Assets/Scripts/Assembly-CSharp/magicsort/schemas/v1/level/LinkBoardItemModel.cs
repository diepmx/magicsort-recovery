using System;
using Google.FlatBuffers;

namespace magicsort.schemas.v1.level
{
	// Token: 0x02000D02 RID: 3330
	public struct LinkBoardItemModel : IFlatbufferObject
	{
		// Token: 0x17001659 RID: 5721
		// (get) Token: 0x060077CC RID: 30668 RVA: 0x00024A0A File Offset: 0x00022C0A
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060077CD RID: 30669 RVA: 0x00024A0D File Offset: 0x00022C0D
		public static void ValidateVersion()
		{
		}

		// Token: 0x060077CE RID: 30670 RVA: 0x0002EC44 File Offset: 0x0002CE44
		public static LinkBoardItemModel GetRootAsLinkBoardItemModel(ByteBuffer _bb)
		{
			return default(LinkBoardItemModel);
		}

		// Token: 0x060077CF RID: 30671 RVA: 0x0002EC5C File Offset: 0x0002CE5C
		public static LinkBoardItemModel GetRootAsLinkBoardItemModel(ByteBuffer _bb, LinkBoardItemModel obj)
		{
			return default(LinkBoardItemModel);
		}

		// Token: 0x060077D0 RID: 30672 RVA: 0x00024A0F File Offset: 0x00022C0F
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x060077D1 RID: 30673 RVA: 0x0002EC74 File Offset: 0x0002CE74
		public LinkBoardItemModel __assign(int _i, ByteBuffer _bb)
		{
			return default(LinkBoardItemModel);
		}

		// Token: 0x1700165A RID: 5722
		// (get) Token: 0x060077D2 RID: 30674 RVA: 0x00024A11 File Offset: 0x00022C11
		public int Id
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x060077D3 RID: 30675 RVA: 0x0002EC8C File Offset: 0x0002CE8C
		public Cell? C(int j)
		{
			return null;
		}

		// Token: 0x1700165B RID: 5723
		// (get) Token: 0x060077D4 RID: 30676 RVA: 0x00024A14 File Offset: 0x00022C14
		public int CLength
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x060077D5 RID: 30677 RVA: 0x0002ECA4 File Offset: 0x0002CEA4
		public static Offset<LinkBoardItemModel> CreateLinkBoardItemModel(FlatBufferBuilder builder, int Id = 0, VectorOffset COffset = default(VectorOffset))
		{
			return default(Offset<LinkBoardItemModel>);
		}

		// Token: 0x060077D6 RID: 30678 RVA: 0x00024A17 File Offset: 0x00022C17
		public static void StartLinkBoardItemModel(FlatBufferBuilder builder)
		{
		}

		// Token: 0x060077D7 RID: 30679 RVA: 0x00024A19 File Offset: 0x00022C19
		public static void AddId(FlatBufferBuilder builder, int id)
		{
		}

		// Token: 0x060077D8 RID: 30680 RVA: 0x00024A1B File Offset: 0x00022C1B
		public static void AddC(FlatBufferBuilder builder, VectorOffset cOffset)
		{
		}

		// Token: 0x060077D9 RID: 30681 RVA: 0x0002ECBC File Offset: 0x0002CEBC
		public static VectorOffset CreateCVector(FlatBufferBuilder builder, Offset<Cell>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060077DA RID: 30682 RVA: 0x0002ECD4 File Offset: 0x0002CED4
		public static VectorOffset CreateCVectorBlock(FlatBufferBuilder builder, Offset<Cell>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060077DB RID: 30683 RVA: 0x0002ECEC File Offset: 0x0002CEEC
		public static VectorOffset CreateCVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<Cell>> data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060077DC RID: 30684 RVA: 0x0002ED04 File Offset: 0x0002CF04
		public static VectorOffset CreateCVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes)
		{
			return default(VectorOffset);
		}

		// Token: 0x060077DD RID: 30685 RVA: 0x00024A1D File Offset: 0x00022C1D
		public static void StartCVector(FlatBufferBuilder builder, int numElems)
		{
		}

		// Token: 0x060077DE RID: 30686 RVA: 0x0002ED1C File Offset: 0x0002CF1C
		public static Offset<LinkBoardItemModel> EndLinkBoardItemModel(FlatBufferBuilder builder)
		{
			return default(Offset<LinkBoardItemModel>);
		}

		// Token: 0x04004068 RID: 16488
		private Table __p;
	}
}
