using System;
using Google.FlatBuffers;

namespace magicsort.schemas.v1.common
{
	// Token: 0x02000D0D RID: 3341
	public struct BaseResponse : IFlatbufferObject
	{
		// Token: 0x1700167D RID: 5757
		// (get) Token: 0x06007847 RID: 30791 RVA: 0x00024B06 File Offset: 0x00022D06
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007848 RID: 30792 RVA: 0x00024B09 File Offset: 0x00022D09
		public static void ValidateVersion()
		{
		}

		// Token: 0x06007849 RID: 30793 RVA: 0x0002EF5C File Offset: 0x0002D15C
		public static BaseResponse GetRootAsBaseResponse(ByteBuffer _bb)
		{
			return default(BaseResponse);
		}

		// Token: 0x0600784A RID: 30794 RVA: 0x0002EF74 File Offset: 0x0002D174
		public static BaseResponse GetRootAsBaseResponse(ByteBuffer _bb, BaseResponse obj)
		{
			return default(BaseResponse);
		}

		// Token: 0x0600784B RID: 30795 RVA: 0x00024B0B File Offset: 0x00022D0B
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x0600784C RID: 30796 RVA: 0x0002EF8C File Offset: 0x0002D18C
		public BaseResponse __assign(int _i, ByteBuffer _bb)
		{
			return default(BaseResponse);
		}

		// Token: 0x1700167E RID: 5758
		// (get) Token: 0x0600784D RID: 30797 RVA: 0x00024B0D File Offset: 0x00022D0D
		public long CustomError
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x1700167F RID: 5759
		// (get) Token: 0x0600784E RID: 30798 RVA: 0x00024B11 File Offset: 0x00022D11
		public string Message
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600784F RID: 30799 RVA: 0x0002EFA4 File Offset: 0x0002D1A4
		public ArraySegment<byte>? GetMessageBytes()
		{
			return null;
		}

		// Token: 0x06007850 RID: 30800 RVA: 0x00024B14 File Offset: 0x00022D14
		public byte[] GetMessageArray()
		{
			return null;
		}

		// Token: 0x06007851 RID: 30801 RVA: 0x0002EFBC File Offset: 0x0002D1BC
		public static Offset<BaseResponse> CreateBaseResponse(FlatBufferBuilder builder, long custom_error = 0L, StringOffset messageOffset = default(StringOffset))
		{
			return default(Offset<BaseResponse>);
		}

		// Token: 0x06007852 RID: 30802 RVA: 0x00024B17 File Offset: 0x00022D17
		public static void StartBaseResponse(FlatBufferBuilder builder)
		{
		}

		// Token: 0x06007853 RID: 30803 RVA: 0x00024B19 File Offset: 0x00022D19
		public static void AddCustomError(FlatBufferBuilder builder, long customError)
		{
		}

		// Token: 0x06007854 RID: 30804 RVA: 0x00024B1B File Offset: 0x00022D1B
		public static void AddMessage(FlatBufferBuilder builder, StringOffset messageOffset)
		{
		}

		// Token: 0x06007855 RID: 30805 RVA: 0x0002EFD4 File Offset: 0x0002D1D4
		public static Offset<BaseResponse> EndBaseResponse(FlatBufferBuilder builder)
		{
			return default(Offset<BaseResponse>);
		}

		// Token: 0x0400406E RID: 16494
		private Table __p;
	}
}
