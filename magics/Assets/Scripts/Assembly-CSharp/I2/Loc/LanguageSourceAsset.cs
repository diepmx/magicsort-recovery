using System;
using UnityEngine;

namespace I2.Loc
{
	// Token: 0x02000C46 RID: 3142
	[CreateAssetMenu(fileName = "I2Languages", menuName = "I2 Localization/LanguageSource", order = 1)]
	public class LanguageSourceAsset : ScriptableObject, ILanguageSource
	{
		// Token: 0x17001497 RID: 5271
		// (get) Token: 0x06006E63 RID: 28259 RVA: 0x00023671 File Offset: 0x00021871
		// (set) Token: 0x06006E64 RID: 28260 RVA: 0x00023674 File Offset: 0x00021874
		public LanguageSourceData SourceData
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x04003F1E RID: 16158
		public LanguageSourceData mSource;
	}
}
