using System;
using Google.FlatBuffers;

namespace magicsort.schemas.v1.common
{
	// Token: 0x02000D11 RID: 3345
	public struct Int64KeyValuePair : IFlatbufferObject
	{
		// Token: 0x17001686 RID: 5766
		// (get) Token: 0x06007873 RID: 30835 RVA: 0x00024B4D File Offset: 0x00022D4D
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007874 RID: 30836 RVA: 0x00024B50 File Offset: 0x00022D50
		public static void ValidateVersion()
		{
		}

		// Token: 0x06007875 RID: 30837 RVA: 0x0002F0F4 File Offset: 0x0002D2F4
		public static Int64KeyValuePair GetRootAsInt64KeyValuePair(ByteBuffer _bb)
		{
			return default(Int64KeyValuePair);
		}

		// Token: 0x06007876 RID: 30838 RVA: 0x0002F10C File Offset: 0x0002D30C
		public static Int64KeyValuePair GetRootAsInt64KeyValuePair(ByteBuffer _bb, Int64KeyValuePair obj)
		{
			return default(Int64KeyValuePair);
		}

		// Token: 0x06007877 RID: 30839 RVA: 0x00024B52 File Offset: 0x00022D52
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x06007878 RID: 30840 RVA: 0x0002F124 File Offset: 0x0002D324
		public Int64KeyValuePair __assign(int _i, ByteBuffer _bb)
		{
			return default(Int64KeyValuePair);
		}

		// Token: 0x17001687 RID: 5767
		// (get) Token: 0x06007879 RID: 30841 RVA: 0x00024B54 File Offset: 0x00022D54
		public long Key
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x17001688 RID: 5768
		// (get) Token: 0x0600787A RID: 30842 RVA: 0x00024B58 File Offset: 0x00022D58
		public long Value
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x0600787B RID: 30843 RVA: 0x0002F13C File Offset: 0x0002D33C
		public static Offset<Int64KeyValuePair> CreateInt64KeyValuePair(FlatBufferBuilder builder, long key = 0L, long value = 0L)
		{
			return default(Offset<Int64KeyValuePair>);
		}

		// Token: 0x0600787C RID: 30844 RVA: 0x00024B5C File Offset: 0x00022D5C
		public static void StartInt64KeyValuePair(FlatBufferBuilder builder)
		{
		}

		// Token: 0x0600787D RID: 30845 RVA: 0x00024B5E File Offset: 0x00022D5E
		public static void AddKey(FlatBufferBuilder builder, long key)
		{
		}

		// Token: 0x0600787E RID: 30846 RVA: 0x00024B60 File Offset: 0x00022D60
		public static void AddValue(FlatBufferBuilder builder, long value)
		{
		}

		// Token: 0x0600787F RID: 30847 RVA: 0x0002F154 File Offset: 0x0002D354
		public static Offset<Int64KeyValuePair> EndInt64KeyValuePair(FlatBufferBuilder builder)
		{
			return default(Offset<Int64KeyValuePair>);
		}

		// Token: 0x04004070 RID: 16496
		private Table __p;
	}
}
