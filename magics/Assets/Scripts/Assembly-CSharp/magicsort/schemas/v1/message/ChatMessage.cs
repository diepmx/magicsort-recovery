using System;
using Google.FlatBuffers;

namespace magicsort.schemas.v1.message
{
	// Token: 0x02000CA2 RID: 3234
	public struct ChatMessage : IFlatbufferObject
	{
		// Token: 0x1700153A RID: 5434
		// (get) Token: 0x060072B3 RID: 29363 RVA: 0x00024157 File Offset: 0x00022357
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060072B4 RID: 29364 RVA: 0x0002415A File Offset: 0x0002235A
		public static void ValidateVersion()
		{
		}

		// Token: 0x060072B5 RID: 29365 RVA: 0x0002C2A4 File Offset: 0x0002A4A4
		public static ChatMessage GetRootAsChatMessage(ByteBuffer _bb)
		{
			return default(ChatMessage);
		}

		// Token: 0x060072B6 RID: 29366 RVA: 0x0002C2BC File Offset: 0x0002A4BC
		public static ChatMessage GetRootAsChatMessage(ByteBuffer _bb, ChatMessage obj)
		{
			return default(ChatMessage);
		}

		// Token: 0x060072B7 RID: 29367 RVA: 0x0002415C File Offset: 0x0002235C
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x060072B8 RID: 29368 RVA: 0x0002C2D4 File Offset: 0x0002A4D4
		public ChatMessage __assign(int _i, ByteBuffer _bb)
		{
			return default(ChatMessage);
		}

		// Token: 0x1700153B RID: 5435
		// (get) Token: 0x060072B9 RID: 29369 RVA: 0x0002415E File Offset: 0x0002235E
		public string Text
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060072BA RID: 29370 RVA: 0x0002C2EC File Offset: 0x0002A4EC
		public ArraySegment<byte>? GetTextBytes()
		{
			return null;
		}

		// Token: 0x060072BB RID: 29371 RVA: 0x00024161 File Offset: 0x00022361
		public byte[] GetTextArray()
		{
			return null;
		}

		// Token: 0x1700153C RID: 5436
		// (get) Token: 0x060072BC RID: 29372 RVA: 0x00024164 File Offset: 0x00022364
		public string SenderId
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060072BD RID: 29373 RVA: 0x0002C304 File Offset: 0x0002A504
		public ArraySegment<byte>? GetSenderIdBytes()
		{
			return null;
		}

		// Token: 0x060072BE RID: 29374 RVA: 0x00024167 File Offset: 0x00022367
		public byte[] GetSenderIdArray()
		{
			return null;
		}

		// Token: 0x1700153D RID: 5437
		// (get) Token: 0x060072BF RID: 29375 RVA: 0x0002416A File Offset: 0x0002236A
		public int Type
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x1700153E RID: 5438
		// (get) Token: 0x060072C0 RID: 29376 RVA: 0x0002416D File Offset: 0x0002236D
		public string UserName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060072C1 RID: 29377 RVA: 0x0002C31C File Offset: 0x0002A51C
		public ArraySegment<byte>? GetUserNameBytes()
		{
			return null;
		}

		// Token: 0x060072C2 RID: 29378 RVA: 0x00024170 File Offset: 0x00022370
		public byte[] GetUserNameArray()
		{
			return null;
		}

		// Token: 0x1700153F RID: 5439
		// (get) Token: 0x060072C3 RID: 29379 RVA: 0x00024173 File Offset: 0x00022373
		public long BadgeId
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x17001540 RID: 5440
		// (get) Token: 0x060072C4 RID: 29380 RVA: 0x00024177 File Offset: 0x00022377
		public string ImageUrl
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060072C5 RID: 29381 RVA: 0x0002C334 File Offset: 0x0002A534
		public ArraySegment<byte>? GetImageUrlBytes()
		{
			return null;
		}

		// Token: 0x060072C6 RID: 29382 RVA: 0x0002417A File Offset: 0x0002237A
		public byte[] GetImageUrlArray()
		{
			return null;
		}

		// Token: 0x17001541 RID: 5441
		// (get) Token: 0x060072C7 RID: 29383 RVA: 0x0002417D File Offset: 0x0002237D
		public string GeneralBadgeId
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060072C8 RID: 29384 RVA: 0x0002C34C File Offset: 0x0002A54C
		public ArraySegment<byte>? GetGeneralBadgeIdBytes()
		{
			return null;
		}

		// Token: 0x060072C9 RID: 29385 RVA: 0x00024180 File Offset: 0x00022380
		public byte[] GetGeneralBadgeIdArray()
		{
			return null;
		}

		// Token: 0x17001542 RID: 5442
		// (get) Token: 0x060072CA RID: 29386 RVA: 0x00024183 File Offset: 0x00022383
		public string FrameId
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060072CB RID: 29387 RVA: 0x0002C364 File Offset: 0x0002A564
		public ArraySegment<byte>? GetFrameIdBytes()
		{
			return null;
		}

		// Token: 0x060072CC RID: 29388 RVA: 0x00024186 File Offset: 0x00022386
		public byte[] GetFrameIdArray()
		{
			return null;
		}

		// Token: 0x17001543 RID: 5443
		// (get) Token: 0x060072CD RID: 29389 RVA: 0x00024189 File Offset: 0x00022389
		public string NameStyle
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060072CE RID: 29390 RVA: 0x0002C37C File Offset: 0x0002A57C
		public ArraySegment<byte>? GetNameStyleBytes()
		{
			return null;
		}

		// Token: 0x060072CF RID: 29391 RVA: 0x0002418C File Offset: 0x0002238C
		public byte[] GetNameStyleArray()
		{
			return null;
		}

		// Token: 0x060072D0 RID: 29392 RVA: 0x0002C394 File Offset: 0x0002A594
		public static Offset<ChatMessage> CreateChatMessage(FlatBufferBuilder builder, StringOffset textOffset = default(StringOffset), StringOffset sender_idOffset = default(StringOffset), int type = 0, StringOffset user_nameOffset = default(StringOffset), long badge_id = 0L, StringOffset image_urlOffset = default(StringOffset), StringOffset general_badge_idOffset = default(StringOffset), StringOffset frame_idOffset = default(StringOffset), StringOffset name_styleOffset = default(StringOffset))
		{
			return default(Offset<ChatMessage>);
		}

		// Token: 0x060072D1 RID: 29393 RVA: 0x0002418F File Offset: 0x0002238F
		public static void StartChatMessage(FlatBufferBuilder builder)
		{
		}

		// Token: 0x060072D2 RID: 29394 RVA: 0x00024191 File Offset: 0x00022391
		public static void AddText(FlatBufferBuilder builder, StringOffset textOffset)
		{
		}

		// Token: 0x060072D3 RID: 29395 RVA: 0x00024193 File Offset: 0x00022393
		public static void AddSenderId(FlatBufferBuilder builder, StringOffset senderIdOffset)
		{
		}

		// Token: 0x060072D4 RID: 29396 RVA: 0x00024195 File Offset: 0x00022395
		public static void AddType(FlatBufferBuilder builder, int type)
		{
		}

		// Token: 0x060072D5 RID: 29397 RVA: 0x00024197 File Offset: 0x00022397
		public static void AddUserName(FlatBufferBuilder builder, StringOffset userNameOffset)
		{
		}

		// Token: 0x060072D6 RID: 29398 RVA: 0x00024199 File Offset: 0x00022399
		public static void AddBadgeId(FlatBufferBuilder builder, long badgeId)
		{
		}

		// Token: 0x060072D7 RID: 29399 RVA: 0x0002419B File Offset: 0x0002239B
		public static void AddImageUrl(FlatBufferBuilder builder, StringOffset imageUrlOffset)
		{
		}

		// Token: 0x060072D8 RID: 29400 RVA: 0x0002419D File Offset: 0x0002239D
		public static void AddGeneralBadgeId(FlatBufferBuilder builder, StringOffset generalBadgeIdOffset)
		{
		}

		// Token: 0x060072D9 RID: 29401 RVA: 0x0002419F File Offset: 0x0002239F
		public static void AddFrameId(FlatBufferBuilder builder, StringOffset frameIdOffset)
		{
		}

		// Token: 0x060072DA RID: 29402 RVA: 0x000241A1 File Offset: 0x000223A1
		public static void AddNameStyle(FlatBufferBuilder builder, StringOffset nameStyleOffset)
		{
		}

		// Token: 0x060072DB RID: 29403 RVA: 0x0002C3AC File Offset: 0x0002A5AC
		public static Offset<ChatMessage> EndChatMessage(FlatBufferBuilder builder)
		{
			return default(Offset<ChatMessage>);
		}

		// Token: 0x04004027 RID: 16423
		private Table __p;
	}
}
