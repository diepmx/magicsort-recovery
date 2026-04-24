using System;
using System.IO;

namespace I2.Loc.SimpleJSON
{
	// Token: 0x02000C7F RID: 3199
	public class JSONData : JSONNode
	{
		// Token: 0x170014B9 RID: 5305
		// (get) Token: 0x06007075 RID: 28789 RVA: 0x00023D30 File Offset: 0x00021F30
		// (set) Token: 0x06007076 RID: 28790 RVA: 0x00023D33 File Offset: 0x00021F33
		public override string Value
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x06007077 RID: 28791 RVA: 0x00023D35 File Offset: 0x00021F35
		public JSONData(string aData)
		{
		}

		// Token: 0x06007078 RID: 28792 RVA: 0x00023D3D File Offset: 0x00021F3D
		public JSONData(float aData)
		{
		}

		// Token: 0x06007079 RID: 28793 RVA: 0x00023D45 File Offset: 0x00021F45
		public JSONData(double aData)
		{
		}

		// Token: 0x0600707A RID: 28794 RVA: 0x00023D4D File Offset: 0x00021F4D
		public JSONData(bool aData)
		{
		}

		// Token: 0x0600707B RID: 28795 RVA: 0x00023D55 File Offset: 0x00021F55
		public JSONData(int aData)
		{
		}

		// Token: 0x0600707C RID: 28796 RVA: 0x00023D5D File Offset: 0x00021F5D
		public override string ToString()
		{
			return null;
		}

		// Token: 0x0600707D RID: 28797 RVA: 0x00023D60 File Offset: 0x00021F60
		public override string ToString(string aPrefix)
		{
			return null;
		}

		// Token: 0x0600707E RID: 28798 RVA: 0x00023D63 File Offset: 0x00021F63
		public override void Serialize(BinaryWriter aWriter)
		{
		}

		// Token: 0x04004014 RID: 16404
		private string m_Data;
	}
}
