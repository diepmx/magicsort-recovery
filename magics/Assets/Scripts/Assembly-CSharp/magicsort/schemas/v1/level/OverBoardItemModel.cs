using System;
using Google.FlatBuffers;

namespace magicsort.schemas.v1.level
{
	// Token: 0x02000D06 RID: 3334
	public struct OverBoardItemModel : IFlatbufferObject
	{
		// Token: 0x17001660 RID: 5728
		// (get) Token: 0x060077F0 RID: 30704 RVA: 0x00024A3D File Offset: 0x00022C3D
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060077F1 RID: 30705 RVA: 0x00024A40 File Offset: 0x00022C40
		public static void ValidateVersion()
		{
		}

		// Token: 0x060077F2 RID: 30706 RVA: 0x0002EDAC File Offset: 0x0002CFAC
		public static OverBoardItemModel GetRootAsOverBoardItemModel(ByteBuffer _bb)
		{
			return default(OverBoardItemModel);
		}

		// Token: 0x060077F3 RID: 30707 RVA: 0x0002EDC4 File Offset: 0x0002CFC4
		public static OverBoardItemModel GetRootAsOverBoardItemModel(ByteBuffer _bb, OverBoardItemModel obj)
		{
			return default(OverBoardItemModel);
		}

		// Token: 0x060077F4 RID: 30708 RVA: 0x00024A42 File Offset: 0x00022C42
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x060077F5 RID: 30709 RVA: 0x0002EDDC File Offset: 0x0002CFDC
		public OverBoardItemModel __assign(int _i, ByteBuffer _bb)
		{
			return default(OverBoardItemModel);
		}

		// Token: 0x17001661 RID: 5729
		// (get) Token: 0x060077F6 RID: 30710 RVA: 0x00024A44 File Offset: 0x00022C44
		public int Id
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17001662 RID: 5730
		// (get) Token: 0x060077F7 RID: 30711 RVA: 0x0002EDF4 File Offset: 0x0002CFF4
		public OBIMObject? Obj
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001663 RID: 5731
		// (get) Token: 0x060077F8 RID: 30712 RVA: 0x00024A47 File Offset: 0x00022C47
		public int CI
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17001664 RID: 5732
		// (get) Token: 0x060077F9 RID: 30713 RVA: 0x00024A4A File Offset: 0x00022C4A
		public int KLT
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x060077FA RID: 30714 RVA: 0x0002EE0C File Offset: 0x0002D00C
		public static Offset<OverBoardItemModel> CreateOverBoardItemModel(FlatBufferBuilder builder, int Id = 0, Offset<OBIMObject> ObjOffset = default(Offset<OBIMObject>), int CI = 0, int KLT = 0)
		{
			return default(Offset<OverBoardItemModel>);
		}

		// Token: 0x060077FB RID: 30715 RVA: 0x00024A4D File Offset: 0x00022C4D
		public static void StartOverBoardItemModel(FlatBufferBuilder builder)
		{
		}

		// Token: 0x060077FC RID: 30716 RVA: 0x00024A4F File Offset: 0x00022C4F
		public static void AddId(FlatBufferBuilder builder, int id)
		{
		}

		// Token: 0x060077FD RID: 30717 RVA: 0x00024A51 File Offset: 0x00022C51
		public static void AddObj(FlatBufferBuilder builder, Offset<OBIMObject> objOffset)
		{
		}

		// Token: 0x060077FE RID: 30718 RVA: 0x00024A53 File Offset: 0x00022C53
		public static void AddCI(FlatBufferBuilder builder, int cI)
		{
		}

		// Token: 0x060077FF RID: 30719 RVA: 0x00024A55 File Offset: 0x00022C55
		public static void AddKLT(FlatBufferBuilder builder, int kLT)
		{
		}

		// Token: 0x06007800 RID: 30720 RVA: 0x0002EE24 File Offset: 0x0002D024
		public static Offset<OverBoardItemModel> EndOverBoardItemModel(FlatBufferBuilder builder)
		{
			return default(Offset<OverBoardItemModel>);
		}

		// Token: 0x0400406A RID: 16490
		private Table __p;
	}
}
