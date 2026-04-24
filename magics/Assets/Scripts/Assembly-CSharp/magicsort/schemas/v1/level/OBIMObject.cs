using System;
using Google.FlatBuffers;

namespace magicsort.schemas.v1.level
{
	// Token: 0x02000D04 RID: 3332
	public struct OBIMObject : IFlatbufferObject
	{
		// Token: 0x1700165C RID: 5724
		// (get) Token: 0x060077E0 RID: 30688 RVA: 0x00024A22 File Offset: 0x00022C22
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060077E1 RID: 30689 RVA: 0x00024A25 File Offset: 0x00022C25
		public static void ValidateVersion()
		{
		}

		// Token: 0x060077E2 RID: 30690 RVA: 0x0002ED34 File Offset: 0x0002CF34
		public static OBIMObject GetRootAsOBIMObject(ByteBuffer _bb)
		{
			return default(OBIMObject);
		}

		// Token: 0x060077E3 RID: 30691 RVA: 0x0002ED4C File Offset: 0x0002CF4C
		public static OBIMObject GetRootAsOBIMObject(ByteBuffer _bb, OBIMObject obj)
		{
			return default(OBIMObject);
		}

		// Token: 0x060077E4 RID: 30692 RVA: 0x00024A27 File Offset: 0x00022C27
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x060077E5 RID: 30693 RVA: 0x0002ED64 File Offset: 0x0002CF64
		public OBIMObject __assign(int _i, ByteBuffer _bb)
		{
			return default(OBIMObject);
		}

		// Token: 0x1700165D RID: 5725
		// (get) Token: 0x060077E6 RID: 30694 RVA: 0x00024A29 File Offset: 0x00022C29
		public int Id
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x1700165E RID: 5726
		// (get) Token: 0x060077E7 RID: 30695 RVA: 0x00024A2C File Offset: 0x00022C2C
		public int TA
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x1700165F RID: 5727
		// (get) Token: 0x060077E8 RID: 30696 RVA: 0x00024A2F File Offset: 0x00022C2F
		public int CI
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x060077E9 RID: 30697 RVA: 0x0002ED7C File Offset: 0x0002CF7C
		public static Offset<OBIMObject> CreateOBIMObject(FlatBufferBuilder builder, int Id = 0, int TA = 0, int CI = 0)
		{
			return default(Offset<OBIMObject>);
		}

		// Token: 0x060077EA RID: 30698 RVA: 0x00024A32 File Offset: 0x00022C32
		public static void StartOBIMObject(FlatBufferBuilder builder)
		{
		}

		// Token: 0x060077EB RID: 30699 RVA: 0x00024A34 File Offset: 0x00022C34
		public static void AddId(FlatBufferBuilder builder, int id)
		{
		}

		// Token: 0x060077EC RID: 30700 RVA: 0x00024A36 File Offset: 0x00022C36
		public static void AddTA(FlatBufferBuilder builder, int tA)
		{
		}

		// Token: 0x060077ED RID: 30701 RVA: 0x00024A38 File Offset: 0x00022C38
		public static void AddCI(FlatBufferBuilder builder, int cI)
		{
		}

		// Token: 0x060077EE RID: 30702 RVA: 0x0002ED94 File Offset: 0x0002CF94
		public static Offset<OBIMObject> EndOBIMObject(FlatBufferBuilder builder)
		{
			return default(Offset<OBIMObject>);
		}

		// Token: 0x04004069 RID: 16489
		private Table __p;
	}
}
