using System;
using UnityEngine;

namespace I2.Loc
{
	// Token: 0x02000C2E RID: 3118
	public class Example_LocalizedString : MonoBehaviour
	{
		// Token: 0x06006DD6 RID: 28118 RVA: 0x000234B3 File Offset: 0x000216B3
		public void Start()
		{
		}

		// Token: 0x04003ED0 RID: 16080
		public LocalizedString _MyLocalizedString;

		// Token: 0x04003ED1 RID: 16081
		public string _NormalString;

		// Token: 0x04003ED2 RID: 16082
		[TermsPopup(null)]
		public string _StringWithTermPopup;
	}
}
