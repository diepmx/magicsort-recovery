using System;
using Google.FlatBuffers;

namespace magicsort.schemas.v1.level
{
	// Token: 0x02000D08 RID: 3336
	public struct Position : IFlatbufferObject
	{
		// Token: 0x17001665 RID: 5733
		// (get) Token: 0x06007802 RID: 30722 RVA: 0x00024A5A File Offset: 0x00022C5A
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007803 RID: 30723 RVA: 0x00024A5D File Offset: 0x00022C5D
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x06007804 RID: 30724 RVA: 0x0002EE3C File Offset: 0x0002D03C
		public Position __assign(int _i, ByteBuffer _bb)
		{
			return default(Position);
		}

		// Token: 0x17001666 RID: 5734
		// (get) Token: 0x06007805 RID: 30725 RVA: 0x00024A5F File Offset: 0x00022C5F
		public double X
		{
			get
			{
				return 0.0;
			}
		}

		// Token: 0x17001667 RID: 5735
		// (get) Token: 0x06007806 RID: 30726 RVA: 0x00024A6A File Offset: 0x00022C6A
		public double Y
		{
			get
			{
				return 0.0;
			}
		}

		// Token: 0x17001668 RID: 5736
		// (get) Token: 0x06007807 RID: 30727 RVA: 0x00024A75 File Offset: 0x00022C75
		public double Z
		{
			get
			{
				return 0.0;
			}
		}

		// Token: 0x06007808 RID: 30728 RVA: 0x0002EE54 File Offset: 0x0002D054
		public static Offset<Position> CreatePosition(FlatBufferBuilder builder, double X, double Y, double Z)
		{
			return default(Offset<Position>);
		}

		// Token: 0x0400406B RID: 16491
		private Struct __p;
	}
}
