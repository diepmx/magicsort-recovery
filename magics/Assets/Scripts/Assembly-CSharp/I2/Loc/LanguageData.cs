using System;

namespace I2.Loc
{
	// Token: 0x02000C44 RID: 3140
	[Serializable]
	public class LanguageData
	{
		// Token: 0x06006E52 RID: 28242 RVA: 0x0002363E File Offset: 0x0002183E
		public bool IsEnabled()
		{
			return false;
		}

		// Token: 0x06006E53 RID: 28243 RVA: 0x00023641 File Offset: 0x00021841
		public void SetEnabled(bool bEnabled)
		{
		}

		// Token: 0x06006E54 RID: 28244 RVA: 0x00023643 File Offset: 0x00021843
		public bool IsLoaded()
		{
			return false;
		}

		// Token: 0x06006E55 RID: 28245 RVA: 0x00023646 File Offset: 0x00021846
		public bool CanBeUnloaded()
		{
			return false;
		}

		// Token: 0x06006E56 RID: 28246 RVA: 0x00023649 File Offset: 0x00021849
		public void SetLoaded(bool loaded)
		{
		}

		// Token: 0x06006E57 RID: 28247 RVA: 0x0002364B File Offset: 0x0002184B
		public void SetCanBeUnLoaded(bool allowUnloading)
		{
		}

		// Token: 0x04003F05 RID: 16133
		public string Name;

		// Token: 0x04003F06 RID: 16134
		public string Code;

		// Token: 0x04003F07 RID: 16135
		public byte Flags;

		// Token: 0x04003F08 RID: 16136
		[NonSerialized]
		public bool Compressed;
	}
}
