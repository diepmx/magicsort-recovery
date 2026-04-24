using System;
using Google.FlatBuffers;

namespace magicsort.schemas.v1.common
{
	// Token: 0x02000D1B RID: 3355
	public struct StringKeyValuePair : IFlatbufferObject
	{
		// Token: 0x170016B2 RID: 5810
		// (get) Token: 0x0600791D RID: 31005 RVA: 0x00024C91 File Offset: 0x00022E91
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600791E RID: 31006 RVA: 0x00024C94 File Offset: 0x00022E94
		public static void ValidateVersion()
		{
		}

		// Token: 0x0600791F RID: 31007 RVA: 0x0002F5A4 File Offset: 0x0002D7A4
		public static StringKeyValuePair GetRootAsStringKeyValuePair(ByteBuffer _bb)
		{
			return default(StringKeyValuePair);
		}

		// Token: 0x06007920 RID: 31008 RVA: 0x0002F5BC File Offset: 0x0002D7BC
		public static StringKeyValuePair GetRootAsStringKeyValuePair(ByteBuffer _bb, StringKeyValuePair obj)
		{
			return default(StringKeyValuePair);
		}

		// Token: 0x06007921 RID: 31009 RVA: 0x00024C96 File Offset: 0x00022E96
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x06007922 RID: 31010 RVA: 0x0002F5D4 File Offset: 0x0002D7D4
		public StringKeyValuePair __assign(int _i, ByteBuffer _bb)
		{
			return default(StringKeyValuePair);
		}

		// Token: 0x170016B3 RID: 5811
		// (get) Token: 0x06007923 RID: 31011 RVA: 0x00024C98 File Offset: 0x00022E98
		public string Key
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007924 RID: 31012 RVA: 0x0002F5EC File Offset: 0x0002D7EC
		public ArraySegment<byte>? GetKeyBytes()
		{
			return null;
		}

		// Token: 0x06007925 RID: 31013 RVA: 0x00024C9B File Offset: 0x00022E9B
		public byte[] GetKeyArray()
		{
			return null;
		}

		// Token: 0x170016B4 RID: 5812
		// (get) Token: 0x06007926 RID: 31014 RVA: 0x00024C9E File Offset: 0x00022E9E
		public string Value
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007927 RID: 31015 RVA: 0x0002F604 File Offset: 0x0002D804
		public ArraySegment<byte>? GetValueBytes()
		{
			return null;
		}

		// Token: 0x06007928 RID: 31016 RVA: 0x00024CA1 File Offset: 0x00022EA1
		public byte[] GetValueArray()
		{
			return null;
		}

		// Token: 0x06007929 RID: 31017 RVA: 0x0002F61C File Offset: 0x0002D81C
		public static Offset<StringKeyValuePair> CreateStringKeyValuePair(FlatBufferBuilder builder, StringOffset keyOffset = default(StringOffset), StringOffset valueOffset = default(StringOffset))
		{
			return default(Offset<StringKeyValuePair>);
		}

		// Token: 0x0600792A RID: 31018 RVA: 0x00024CA4 File Offset: 0x00022EA4
		public static void StartStringKeyValuePair(FlatBufferBuilder builder)
		{
		}

		// Token: 0x0600792B RID: 31019 RVA: 0x00024CA6 File Offset: 0x00022EA6
		public static void AddKey(FlatBufferBuilder builder, StringOffset keyOffset)
		{
		}

		// Token: 0x0600792C RID: 31020 RVA: 0x00024CA8 File Offset: 0x00022EA8
		public static void AddValue(FlatBufferBuilder builder, StringOffset valueOffset)
		{
		}

		// Token: 0x0600792D RID: 31021 RVA: 0x0002F634 File Offset: 0x0002D834
		public static Offset<StringKeyValuePair> EndStringKeyValuePair(FlatBufferBuilder builder)
		{
			return default(Offset<StringKeyValuePair>);
		}

		// Token: 0x04004075 RID: 16501
		private Table __p;
	}
}
