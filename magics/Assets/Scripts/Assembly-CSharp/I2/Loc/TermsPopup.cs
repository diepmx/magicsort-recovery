using System;
using UnityEngine;

namespace I2.Loc
{
	// Token: 0x02000C64 RID: 3172
	public class TermsPopup : PropertyAttribute
	{
		// Token: 0x06006FCB RID: 28619 RVA: 0x00023AC8 File Offset: 0x00021CC8
		public TermsPopup(string filter = "")
		{
		}

		// Token: 0x170014A1 RID: 5281
		// (get) Token: 0x06006FCC RID: 28620 RVA: 0x00023AD0 File Offset: 0x00021CD0
		// (set) Token: 0x06006FCD RID: 28621 RVA: 0x00023AD8 File Offset: 0x00021CD8
		public string Filter { get; private set; }
	}
}
