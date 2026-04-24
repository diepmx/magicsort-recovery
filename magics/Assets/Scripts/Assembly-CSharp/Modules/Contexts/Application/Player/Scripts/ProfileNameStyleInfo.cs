using System;

namespace Modules.Contexts.Application.Player.Scripts
{
	// Token: 0x02000B9E RID: 2974
	public class ProfileNameStyleInfo : IEquatable<ProfileNameStyleInfo>
	{
		// Token: 0x1700131F RID: 4895
		// (get) Token: 0x0600665C RID: 26204 RVA: 0x000211E8 File Offset: 0x0001F3E8
		// (set) Token: 0x0600665D RID: 26205 RVA: 0x000211F0 File Offset: 0x0001F3F0
		public string NameStyleId { get; set; }

		// Token: 0x17001320 RID: 4896
		// (get) Token: 0x0600665E RID: 26206 RVA: 0x000211F9 File Offset: 0x0001F3F9
		// (set) Token: 0x0600665F RID: 26207 RVA: 0x00021201 File Offset: 0x0001F401
		public long ExpireTime { get; set; }

		// Token: 0x17001321 RID: 4897
		// (get) Token: 0x06006660 RID: 26208 RVA: 0x0002120A File Offset: 0x0001F40A
		public bool IsValid
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001322 RID: 4898
		// (get) Token: 0x06006661 RID: 26209 RVA: 0x0002120D File Offset: 0x0001F40D
		public bool IsTimeBased
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001323 RID: 4899
		// (get) Token: 0x06006662 RID: 26210 RVA: 0x00021210 File Offset: 0x0001F410
		public static ProfileNameStyleInfo Default
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06006663 RID: 26211 RVA: 0x00021213 File Offset: 0x0001F413
		public bool Equals(ProfileNameStyleInfo other)
		{
			return false;
		}

		// Token: 0x06006664 RID: 26212 RVA: 0x00021216 File Offset: 0x0001F416
		public override bool Equals(object obj)
		{
			return false;
		}

		// Token: 0x06006665 RID: 26213 RVA: 0x00021219 File Offset: 0x0001F419
		public override int GetHashCode()
		{
			return 0;
		}
	}
}
