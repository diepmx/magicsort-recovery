using System;
using UnityEngine.Purchasing;

namespace Modules.Contexts.Application.IAP.Scripts
{
	// Token: 0x02000BC5 RID: 3013
	[Serializable]
	public class IAPModel
	{
		// Token: 0x1700139E RID: 5022
		// (get) Token: 0x0600683F RID: 26687 RVA: 0x00021B9F File Offset: 0x0001FD9F
		// (set) Token: 0x06006840 RID: 26688 RVA: 0x00021BA7 File Offset: 0x0001FDA7
		public string ProductId { get; set; }

		// Token: 0x1700139F RID: 5023
		// (get) Token: 0x06006841 RID: 26689 RVA: 0x00021BB0 File Offset: 0x0001FDB0
		// (set) Token: 0x06006842 RID: 26690 RVA: 0x00021BB8 File Offset: 0x0001FDB8
		public ProductType ProductType { get; set; }

		// Token: 0x170013A0 RID: 5024
		// (get) Token: 0x06006843 RID: 26691 RVA: 0x00021BC1 File Offset: 0x0001FDC1
		// (set) Token: 0x06006844 RID: 26692 RVA: 0x00021BC9 File Offset: 0x0001FDC9
		public string PriceString { get; set; }

		// Token: 0x170013A1 RID: 5025
		// (get) Token: 0x06006845 RID: 26693 RVA: 0x00021BD2 File Offset: 0x0001FDD2
		// (set) Token: 0x06006846 RID: 26694 RVA: 0x00021BDA File Offset: 0x0001FDDA
		public string Title { get; set; }

		// Token: 0x170013A2 RID: 5026
		// (get) Token: 0x06006847 RID: 26695 RVA: 0x00021BE3 File Offset: 0x0001FDE3
		// (set) Token: 0x06006848 RID: 26696 RVA: 0x00021BEB File Offset: 0x0001FDEB
		public string Description { get; set; }

		// Token: 0x170013A3 RID: 5027
		// (get) Token: 0x06006849 RID: 26697 RVA: 0x00021BF4 File Offset: 0x0001FDF4
		// (set) Token: 0x0600684A RID: 26698 RVA: 0x00021BFC File Offset: 0x0001FDFC
		public string IsoCurrencyCode { get; set; }

		// Token: 0x170013A4 RID: 5028
		// (get) Token: 0x0600684B RID: 26699 RVA: 0x00021C05 File Offset: 0x0001FE05
		// (set) Token: 0x0600684C RID: 26700 RVA: 0x00021C0D File Offset: 0x0001FE0D
		public decimal LocalizedPrice { get; set; }

		// Token: 0x170013A5 RID: 5029
		// (get) Token: 0x0600684D RID: 26701 RVA: 0x00021C16 File Offset: 0x0001FE16
		// (set) Token: 0x0600684E RID: 26702 RVA: 0x00021C1E File Offset: 0x0001FE1E
		public float DollarEquivalent { get; set; }
	}
}
