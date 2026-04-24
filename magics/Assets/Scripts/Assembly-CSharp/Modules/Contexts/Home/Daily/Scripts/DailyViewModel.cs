using System;

namespace Modules.Contexts.Home.Daily.Scripts
{
	// Token: 0x02000B25 RID: 2853
	public struct DailyViewModel
	{
		// Token: 0x1700129E RID: 4766
		// (get) Token: 0x06006261 RID: 25185 RVA: 0x00020116 File Offset: 0x0001E316
		// (set) Token: 0x06006262 RID: 25186 RVA: 0x0002011E File Offset: 0x0001E31E
		public bool IsNextMonthExist { readonly get; set; }

		// Token: 0x1700129F RID: 4767
		// (get) Token: 0x06006263 RID: 25187 RVA: 0x00020127 File Offset: 0x0001E327
		// (set) Token: 0x06006264 RID: 25188 RVA: 0x0002012F File Offset: 0x0001E32F
		public bool IsPreviousMonthExist { readonly get; set; }

		// Token: 0x170012A0 RID: 4768
		// (get) Token: 0x06006265 RID: 25189 RVA: 0x00020138 File Offset: 0x0001E338
		// (set) Token: 0x06006266 RID: 25190 RVA: 0x00020140 File Offset: 0x0001E340
		public bool IsTodayClaimed { readonly get; set; }

		// Token: 0x170012A1 RID: 4769
		// (get) Token: 0x06006267 RID: 25191 RVA: 0x00020149 File Offset: 0x0001E349
		// (set) Token: 0x06006268 RID: 25192 RVA: 0x00020151 File Offset: 0x0001E351
		public DateTime SelectedDate { readonly get; set; }

		// Token: 0x170012A2 RID: 4770
		// (get) Token: 0x06006269 RID: 25193 RVA: 0x0002015A File Offset: 0x0001E35A
		// (set) Token: 0x0600626A RID: 25194 RVA: 0x00020162 File Offset: 0x0001E362
		public DailyDateModel[] DailyDateModels { readonly get; set; }

		// Token: 0x170012A3 RID: 4771
		// (get) Token: 0x0600626B RID: 25195 RVA: 0x0002016B File Offset: 0x0001E36B
		// (set) Token: 0x0600626C RID: 25196 RVA: 0x00020173 File Offset: 0x0001E373
		public int CurrentProgress { readonly get; set; }

		// Token: 0x170012A4 RID: 4772
		// (get) Token: 0x0600626D RID: 25197 RVA: 0x0002017C File Offset: 0x0001E37C
		// (set) Token: 0x0600626E RID: 25198 RVA: 0x00020184 File Offset: 0x0001E384
		public int MaxProgress { readonly get; set; }
	}
}
