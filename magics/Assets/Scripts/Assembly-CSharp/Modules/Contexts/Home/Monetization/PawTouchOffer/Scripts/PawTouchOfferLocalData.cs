using System;

namespace Modules.Contexts.Home.Monetization.PawTouchOffer.Scripts
{
	// Token: 0x020007B8 RID: 1976
	[Serializable]
	public class PawTouchOfferLocalData
	{
		// Token: 0x17000B82 RID: 2946
		// (get) Token: 0x06003F0B RID: 16139 RVA: 0x00014BB5 File Offset: 0x00012DB5
		// (set) Token: 0x06003F0C RID: 16140 RVA: 0x00014BBD File Offset: 0x00012DBD
		public int EventType { get; set; }

		// Token: 0x17000B83 RID: 2947
		// (get) Token: 0x06003F0D RID: 16141 RVA: 0x00014BC6 File Offset: 0x00012DC6
		// (set) Token: 0x06003F0E RID: 16142 RVA: 0x00014BCE File Offset: 0x00012DCE
		public string Segment { get; set; }

		// Token: 0x17000B84 RID: 2948
		// (get) Token: 0x06003F0F RID: 16143 RVA: 0x00014BD7 File Offset: 0x00012DD7
		// (set) Token: 0x06003F10 RID: 16144 RVA: 0x00014BDF File Offset: 0x00012DDF
		public long EndDate { get; set; }

		// Token: 0x17000B85 RID: 2949
		// (get) Token: 0x06003F11 RID: 16145 RVA: 0x00014BE8 File Offset: 0x00012DE8
		// (set) Token: 0x06003F12 RID: 16146 RVA: 0x00014BF0 File Offset: 0x00012DF0
		public PawTouchOfferPackage OfferPackage { get; set; }
	}
}
