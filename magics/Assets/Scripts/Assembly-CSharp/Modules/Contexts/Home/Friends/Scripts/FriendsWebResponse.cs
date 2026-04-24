using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Friends.Scripts
{
	// Token: 0x020009DB RID: 2523
	public class FriendsWebResponse
	{
		// Token: 0x17000FF3 RID: 4083
		// (get) Token: 0x06005559 RID: 21849 RVA: 0x0001BDC6 File Offset: 0x00019FC6
		[JsonIgnore]
		public bool IsOk
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000FF4 RID: 4084
		// (get) Token: 0x0600555A RID: 21850 RVA: 0x0001BDC9 File Offset: 0x00019FC9
		// (set) Token: 0x0600555B RID: 21851 RVA: 0x0001BDD1 File Offset: 0x00019FD1
		[JsonProperty("custom_error")]
		public int ErrorCode { get; set; }

		// Token: 0x17000FF5 RID: 4085
		// (get) Token: 0x0600555C RID: 21852 RVA: 0x0001BDDA File Offset: 0x00019FDA
		// (set) Token: 0x0600555D RID: 21853 RVA: 0x0001BDE2 File Offset: 0x00019FE2
		[JsonProperty("message")]
		public string Message { get; set; }

		// Token: 0x0400310B RID: 12555
		[JsonIgnore]
		public static readonly FriendsWebResponse UnknownFail;
	}
}
