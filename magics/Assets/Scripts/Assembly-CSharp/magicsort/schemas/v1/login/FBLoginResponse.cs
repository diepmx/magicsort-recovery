using System;
using Google.FlatBuffers;

namespace magicsort.schemas.v1.login
{
	// Token: 0x02000CAC RID: 3244
	public struct FBLoginResponse : IFlatbufferObject
	{
		// Token: 0x17001552 RID: 5458
		// (get) Token: 0x0600732A RID: 29482 RVA: 0x0002421D File Offset: 0x0002241D
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600732B RID: 29483 RVA: 0x00024220 File Offset: 0x00022420
		public static void ValidateVersion()
		{
		}

		// Token: 0x0600732C RID: 29484 RVA: 0x0002C694 File Offset: 0x0002A894
		public static FBLoginResponse GetRootAsFBLoginResponse(ByteBuffer _bb)
		{
			return default(FBLoginResponse);
		}

		// Token: 0x0600732D RID: 29485 RVA: 0x0002C6AC File Offset: 0x0002A8AC
		public static FBLoginResponse GetRootAsFBLoginResponse(ByteBuffer _bb, FBLoginResponse obj)
		{
			return default(FBLoginResponse);
		}

		// Token: 0x0600732E RID: 29486 RVA: 0x00024222 File Offset: 0x00022422
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x0600732F RID: 29487 RVA: 0x0002C6C4 File Offset: 0x0002A8C4
		public FBLoginResponse __assign(int _i, ByteBuffer _bb)
		{
			return default(FBLoginResponse);
		}

		// Token: 0x17001553 RID: 5459
		// (get) Token: 0x06007330 RID: 29488 RVA: 0x00024224 File Offset: 0x00022424
		public string UserId
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007331 RID: 29489 RVA: 0x0002C6DC File Offset: 0x0002A8DC
		public ArraySegment<byte>? GetUserIdBytes()
		{
			return null;
		}

		// Token: 0x06007332 RID: 29490 RVA: 0x00024227 File Offset: 0x00022427
		public byte[] GetUserIdArray()
		{
			return null;
		}

		// Token: 0x17001554 RID: 5460
		// (get) Token: 0x06007333 RID: 29491 RVA: 0x0002422A File Offset: 0x0002242A
		public string Username
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007334 RID: 29492 RVA: 0x0002C6F4 File Offset: 0x0002A8F4
		public ArraySegment<byte>? GetUsernameBytes()
		{
			return null;
		}

		// Token: 0x06007335 RID: 29493 RVA: 0x0002422D File Offset: 0x0002242D
		public byte[] GetUsernameArray()
		{
			return null;
		}

		// Token: 0x17001555 RID: 5461
		// (get) Token: 0x06007336 RID: 29494 RVA: 0x00024230 File Offset: 0x00022430
		public long Progress
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x06007337 RID: 29495 RVA: 0x0002C70C File Offset: 0x0002A90C
		public static Offset<FBLoginResponse> CreateFBLoginResponse(FlatBufferBuilder builder, StringOffset user_idOffset = default(StringOffset), StringOffset usernameOffset = default(StringOffset), long progress = 0L)
		{
			return default(Offset<FBLoginResponse>);
		}

		// Token: 0x06007338 RID: 29496 RVA: 0x00024234 File Offset: 0x00022434
		public static void StartFBLoginResponse(FlatBufferBuilder builder)
		{
		}

		// Token: 0x06007339 RID: 29497 RVA: 0x00024236 File Offset: 0x00022436
		public static void AddUserId(FlatBufferBuilder builder, StringOffset userIdOffset)
		{
		}

		// Token: 0x0600733A RID: 29498 RVA: 0x00024238 File Offset: 0x00022438
		public static void AddUsername(FlatBufferBuilder builder, StringOffset usernameOffset)
		{
		}

		// Token: 0x0600733B RID: 29499 RVA: 0x0002423A File Offset: 0x0002243A
		public static void AddProgress(FlatBufferBuilder builder, long progress)
		{
		}

		// Token: 0x0600733C RID: 29500 RVA: 0x0002C724 File Offset: 0x0002A924
		public static Offset<FBLoginResponse> EndFBLoginResponse(FlatBufferBuilder builder)
		{
			return default(Offset<FBLoginResponse>);
		}

		// Token: 0x0400402F RID: 16431
		private Table __p;
	}
}
