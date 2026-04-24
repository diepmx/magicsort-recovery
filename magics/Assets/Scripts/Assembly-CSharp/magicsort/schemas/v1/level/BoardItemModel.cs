using System;
using Google.FlatBuffers;

namespace magicsort.schemas.v1.level
{
	// Token: 0x02000CF6 RID: 3318
	public struct BoardItemModel : IFlatbufferObject
	{
		// Token: 0x17001641 RID: 5697
		// (get) Token: 0x06007751 RID: 30545 RVA: 0x00024965 File Offset: 0x00022B65
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007752 RID: 30546 RVA: 0x00024968 File Offset: 0x00022B68
		public static void ValidateVersion()
		{
		}

		// Token: 0x06007753 RID: 30547 RVA: 0x0002E734 File Offset: 0x0002C934
		public static BoardItemModel GetRootAsBoardItemModel(ByteBuffer _bb)
		{
			return default(BoardItemModel);
		}

		// Token: 0x06007754 RID: 30548 RVA: 0x0002E74C File Offset: 0x0002C94C
		public static BoardItemModel GetRootAsBoardItemModel(ByteBuffer _bb, BoardItemModel obj)
		{
			return default(BoardItemModel);
		}

		// Token: 0x06007755 RID: 30549 RVA: 0x0002496A File Offset: 0x00022B6A
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x06007756 RID: 30550 RVA: 0x0002E764 File Offset: 0x0002C964
		public BoardItemModel __assign(int _i, ByteBuffer _bb)
		{
			return default(BoardItemModel);
		}

		// Token: 0x17001642 RID: 5698
		// (get) Token: 0x06007757 RID: 30551 RVA: 0x0002496C File Offset: 0x00022B6C
		public int Id
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17001643 RID: 5699
		// (get) Token: 0x06007758 RID: 30552 RVA: 0x0002496F File Offset: 0x00022B6F
		public int CI
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17001644 RID: 5700
		// (get) Token: 0x06007759 RID: 30553 RVA: 0x00024972 File Offset: 0x00022B72
		public bool V
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600775A RID: 30554 RVA: 0x0002E77C File Offset: 0x0002C97C
		public static Offset<BoardItemModel> CreateBoardItemModel(FlatBufferBuilder builder, int Id = 0, int CI = 0, bool V = false)
		{
			return default(Offset<BoardItemModel>);
		}

		// Token: 0x0600775B RID: 30555 RVA: 0x00024975 File Offset: 0x00022B75
		public static void StartBoardItemModel(FlatBufferBuilder builder)
		{
		}

		// Token: 0x0600775C RID: 30556 RVA: 0x00024977 File Offset: 0x00022B77
		public static void AddId(FlatBufferBuilder builder, int id)
		{
		}

		// Token: 0x0600775D RID: 30557 RVA: 0x00024979 File Offset: 0x00022B79
		public static void AddCI(FlatBufferBuilder builder, int cI)
		{
		}

		// Token: 0x0600775E RID: 30558 RVA: 0x0002497B File Offset: 0x00022B7B
		public static void AddV(FlatBufferBuilder builder, bool v)
		{
		}

		// Token: 0x0600775F RID: 30559 RVA: 0x0002E794 File Offset: 0x0002C994
		public static Offset<BoardItemModel> EndBoardItemModel(FlatBufferBuilder builder)
		{
			return default(Offset<BoardItemModel>);
		}

		// Token: 0x04004062 RID: 16482
		private Table __p;
	}
}
