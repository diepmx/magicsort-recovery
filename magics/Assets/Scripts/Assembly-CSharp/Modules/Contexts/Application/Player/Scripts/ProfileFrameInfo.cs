using System;

namespace Modules.Contexts.Application.Player.Scripts
{
	// Token: 0x02000B9D RID: 2973
	public class ProfileFrameInfo : IEquatable<ProfileFrameInfo>
	{
		// Token: 0x1700131A RID: 4890
		// (get) Token: 0x06006651 RID: 26193 RVA: 0x000211AC File Offset: 0x0001F3AC
		// (set) Token: 0x06006652 RID: 26194 RVA: 0x000211B4 File Offset: 0x0001F3B4
		public string FrameId { get; set; }

		// Token: 0x1700131B RID: 4891
		// (get) Token: 0x06006653 RID: 26195 RVA: 0x000211BD File Offset: 0x0001F3BD
		// (set) Token: 0x06006654 RID: 26196 RVA: 0x000211C5 File Offset: 0x0001F3C5
		public long ExpireTime { get; set; }

		// Token: 0x1700131C RID: 4892
		// (get) Token: 0x06006655 RID: 26197 RVA: 0x000211CE File Offset: 0x0001F3CE
		public bool IsValid
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700131D RID: 4893
		// (get) Token: 0x06006656 RID: 26198 RVA: 0x000211D1 File Offset: 0x0001F3D1
		public bool IsTimeBased
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700131E RID: 4894
		// (get) Token: 0x06006657 RID: 26199 RVA: 0x000211D4 File Offset: 0x0001F3D4
		public static ProfileFrameInfo Default
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06006658 RID: 26200 RVA: 0x000211D7 File Offset: 0x0001F3D7
		public bool Equals(ProfileFrameInfo other)
		{
			return false;
		}

		// Token: 0x06006659 RID: 26201 RVA: 0x000211DA File Offset: 0x0001F3DA
		public override bool Equals(object obj)
		{
			return false;
		}

		// Token: 0x0600665A RID: 26202 RVA: 0x000211DD File Offset: 0x0001F3DD
		public override int GetHashCode()
		{
			return 0;
		}
	}
}
