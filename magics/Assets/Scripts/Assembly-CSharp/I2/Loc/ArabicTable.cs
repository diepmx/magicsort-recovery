using System;
using System.Collections.Generic;

namespace I2.Loc
{
	// Token: 0x02000C75 RID: 3189
	internal class ArabicTable
	{
		// Token: 0x0600700D RID: 28685 RVA: 0x00023BD8 File Offset: 0x00021DD8
		private ArabicTable()
		{
		}

		// Token: 0x170014A4 RID: 5284
		// (get) Token: 0x0600700E RID: 28686 RVA: 0x00023BE0 File Offset: 0x00021DE0
		internal static ArabicTable ArabicMapper
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600700F RID: 28687 RVA: 0x00023BE3 File Offset: 0x00021DE3
		internal int Convert(int toBeConverted)
		{
			return 0;
		}

		// Token: 0x04004002 RID: 16386
		private static List<ArabicMapping> mapList;

		// Token: 0x04004003 RID: 16387
		private static ArabicTable arabicMapper;
	}
}
