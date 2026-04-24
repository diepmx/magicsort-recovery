using System;
using Google.FlatBuffers;

namespace magicsort.schemas.v1.iap
{
	// Token: 0x02000D09 RID: 3337
	public struct ValidateInAppPurchaseResponse : IFlatbufferObject
	{
		// Token: 0x17001669 RID: 5737
		// (get) Token: 0x06007809 RID: 30729 RVA: 0x00024A80 File Offset: 0x00022C80
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600780A RID: 30730 RVA: 0x00024A83 File Offset: 0x00022C83
		public static void ValidateVersion()
		{
		}

		// Token: 0x0600780B RID: 30731 RVA: 0x0002EE6C File Offset: 0x0002D06C
		public static ValidateInAppPurchaseResponse GetRootAsValidateInAppPurchaseResponse(ByteBuffer _bb)
		{
			return default(ValidateInAppPurchaseResponse);
		}

		// Token: 0x0600780C RID: 30732 RVA: 0x0002EE84 File Offset: 0x0002D084
		public static ValidateInAppPurchaseResponse GetRootAsValidateInAppPurchaseResponse(ByteBuffer _bb, ValidateInAppPurchaseResponse obj)
		{
			return default(ValidateInAppPurchaseResponse);
		}

		// Token: 0x0600780D RID: 30733 RVA: 0x00024A85 File Offset: 0x00022C85
		public static bool VerifyValidateInAppPurchaseResponse(ByteBuffer _bb)
		{
			return false;
		}

		// Token: 0x0600780E RID: 30734 RVA: 0x00024A88 File Offset: 0x00022C88
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x0600780F RID: 30735 RVA: 0x0002EE9C File Offset: 0x0002D09C
		public ValidateInAppPurchaseResponse __assign(int _i, ByteBuffer _bb)
		{
			return default(ValidateInAppPurchaseResponse);
		}

		// Token: 0x1700166A RID: 5738
		// (get) Token: 0x06007810 RID: 30736 RVA: 0x00024A8A File Offset: 0x00022C8A
		public bool IsInAppValid
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06007811 RID: 30737 RVA: 0x0002EEB4 File Offset: 0x0002D0B4
		public static Offset<ValidateInAppPurchaseResponse> CreateValidateInAppPurchaseResponse(FlatBufferBuilder builder, bool is_in_app_valid = false)
		{
			return default(Offset<ValidateInAppPurchaseResponse>);
		}

		// Token: 0x06007812 RID: 30738 RVA: 0x00024A8D File Offset: 0x00022C8D
		public static void StartValidateInAppPurchaseResponse(FlatBufferBuilder builder)
		{
		}

		// Token: 0x06007813 RID: 30739 RVA: 0x00024A8F File Offset: 0x00022C8F
		public static void AddIsInAppValid(FlatBufferBuilder builder, bool isInAppValid)
		{
		}

		// Token: 0x06007814 RID: 30740 RVA: 0x0002EECC File Offset: 0x0002D0CC
		public static Offset<ValidateInAppPurchaseResponse> EndValidateInAppPurchaseResponse(FlatBufferBuilder builder)
		{
			return default(Offset<ValidateInAppPurchaseResponse>);
		}

		// Token: 0x06007815 RID: 30741 RVA: 0x00024A91 File Offset: 0x00022C91
		public static void FinishValidateInAppPurchaseResponseBuffer(FlatBufferBuilder builder, Offset<ValidateInAppPurchaseResponse> offset)
		{
		}

		// Token: 0x06007816 RID: 30742 RVA: 0x00024A93 File Offset: 0x00022C93
		public static void FinishSizePrefixedValidateInAppPurchaseResponseBuffer(FlatBufferBuilder builder, Offset<ValidateInAppPurchaseResponse> offset)
		{
		}

		// Token: 0x0400406C RID: 16492
		private Table __p;
	}
}
