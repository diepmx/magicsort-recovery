using System;

namespace I2.Loc
{
	// Token: 0x02000C6C RID: 3180
	[Serializable]
	public struct LocalizedString
	{
		// Token: 0x06006FF1 RID: 28657 RVA: 0x00023B5F File Offset: 0x00021D5F
		public static implicit operator string(LocalizedString s)
		{
			return null;
		}

		// Token: 0x06006FF2 RID: 28658 RVA: 0x0002B134 File Offset: 0x00029334
		public static implicit operator LocalizedString(string term)
		{
			return default(LocalizedString);
		}

		// Token: 0x06006FF3 RID: 28659 RVA: 0x00023B62 File Offset: 0x00021D62
		public LocalizedString(LocalizedString str)
		{
			this.mTerm = null;
			this.mRTL_IgnoreArabicFix = false;
			this.mRTL_MaxLineLength = 0;
			this.mRTL_ConvertNumbers = false;
			this.m_DontLocalizeParameters = false;
		}

		// Token: 0x06006FF4 RID: 28660 RVA: 0x00023B87 File Offset: 0x00021D87
		public override string ToString()
		{
			return null;
		}

		// Token: 0x04003FA3 RID: 16291
		public string mTerm;

		// Token: 0x04003FA4 RID: 16292
		public bool mRTL_IgnoreArabicFix;

		// Token: 0x04003FA5 RID: 16293
		public int mRTL_MaxLineLength;

		// Token: 0x04003FA6 RID: 16294
		public bool mRTL_ConvertNumbers;

		// Token: 0x04003FA7 RID: 16295
		public bool m_DontLocalizeParameters;
	}
}
