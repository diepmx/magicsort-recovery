using System;
using Google.FlatBuffers;

namespace magicsort.schemas.v1.level
{
	// Token: 0x02000CFA RID: 3322
	public struct CellBoardItemModel : IFlatbufferObject
	{
		// Token: 0x17001649 RID: 5705
		// (get) Token: 0x06007770 RID: 30576 RVA: 0x00024992 File Offset: 0x00022B92
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007771 RID: 30577 RVA: 0x00024995 File Offset: 0x00022B95
		public static void ValidateVersion()
		{
		}

		// Token: 0x06007772 RID: 30578 RVA: 0x0002E854 File Offset: 0x0002CA54
		public static CellBoardItemModel GetRootAsCellBoardItemModel(ByteBuffer _bb)
		{
			return default(CellBoardItemModel);
		}

		// Token: 0x06007773 RID: 30579 RVA: 0x0002E86C File Offset: 0x0002CA6C
		public static CellBoardItemModel GetRootAsCellBoardItemModel(ByteBuffer _bb, CellBoardItemModel obj)
		{
			return default(CellBoardItemModel);
		}

		// Token: 0x06007774 RID: 30580 RVA: 0x00024997 File Offset: 0x00022B97
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x06007775 RID: 30581 RVA: 0x0002E884 File Offset: 0x0002CA84
		public CellBoardItemModel __assign(int _i, ByteBuffer _bb)
		{
			return default(CellBoardItemModel);
		}

		// Token: 0x1700164A RID: 5706
		// (get) Token: 0x06007776 RID: 30582 RVA: 0x00024999 File Offset: 0x00022B99
		public int Id
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x1700164B RID: 5707
		// (get) Token: 0x06007777 RID: 30583 RVA: 0x0002499C File Offset: 0x00022B9C
		public int KLT
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x06007778 RID: 30584 RVA: 0x0002E89C File Offset: 0x0002CA9C
		public static Offset<CellBoardItemModel> CreateCellBoardItemModel(FlatBufferBuilder builder, int Id = 0, int KLT = 0)
		{
			return default(Offset<CellBoardItemModel>);
		}

		// Token: 0x06007779 RID: 30585 RVA: 0x0002499F File Offset: 0x00022B9F
		public static void StartCellBoardItemModel(FlatBufferBuilder builder)
		{
		}

		// Token: 0x0600777A RID: 30586 RVA: 0x000249A1 File Offset: 0x00022BA1
		public static void AddId(FlatBufferBuilder builder, int id)
		{
		}

		// Token: 0x0600777B RID: 30587 RVA: 0x000249A3 File Offset: 0x00022BA3
		public static void AddKLT(FlatBufferBuilder builder, int kLT)
		{
		}

		// Token: 0x0600777C RID: 30588 RVA: 0x0002E8B4 File Offset: 0x0002CAB4
		public static Offset<CellBoardItemModel> EndCellBoardItemModel(FlatBufferBuilder builder)
		{
			return default(Offset<CellBoardItemModel>);
		}

		// Token: 0x04004064 RID: 16484
		private Table __p;
	}
}
