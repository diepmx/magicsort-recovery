using System;
using Google.FlatBuffers;
using magicsort.schemas.v1.common;

namespace magicsort.schemas.v1.message
{
	// Token: 0x02000CA8 RID: 3240
	public struct MessageList : IFlatbufferObject
	{
		// Token: 0x17001545 RID: 5445
		// (get) Token: 0x060072E7 RID: 29415 RVA: 0x000241B5 File Offset: 0x000223B5
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060072E8 RID: 29416 RVA: 0x000241B8 File Offset: 0x000223B8
		public static void ValidateVersion()
		{
		}

		// Token: 0x060072E9 RID: 29417 RVA: 0x0002C424 File Offset: 0x0002A624
		public static MessageList GetRootAsMessageList(ByteBuffer _bb)
		{
			return default(MessageList);
		}

		// Token: 0x060072EA RID: 29418 RVA: 0x0002C43C File Offset: 0x0002A63C
		public static MessageList GetRootAsMessageList(ByteBuffer _bb, MessageList obj)
		{
			return default(MessageList);
		}

		// Token: 0x060072EB RID: 29419 RVA: 0x000241BA File Offset: 0x000223BA
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x060072EC RID: 29420 RVA: 0x0002C454 File Offset: 0x0002A654
		public MessageList __assign(int _i, ByteBuffer _bb)
		{
			return default(MessageList);
		}

		// Token: 0x060072ED RID: 29421 RVA: 0x0002C46C File Offset: 0x0002A66C
		public SocketMessage? Messages(int j)
		{
			return null;
		}

		// Token: 0x17001546 RID: 5446
		// (get) Token: 0x060072EE RID: 29422 RVA: 0x000241BC File Offset: 0x000223BC
		public int MessagesLength
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17001547 RID: 5447
		// (get) Token: 0x060072EF RID: 29423 RVA: 0x000241BF File Offset: 0x000223BF
		public string LastEvaluatedKey
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060072F0 RID: 29424 RVA: 0x0002C484 File Offset: 0x0002A684
		public ArraySegment<byte>? GetLastEvaluatedKeyBytes()
		{
			return null;
		}

		// Token: 0x060072F1 RID: 29425 RVA: 0x000241C2 File Offset: 0x000223C2
		public byte[] GetLastEvaluatedKeyArray()
		{
			return null;
		}

		// Token: 0x17001548 RID: 5448
		// (get) Token: 0x060072F2 RID: 29426 RVA: 0x0002C49C File Offset: 0x0002A69C
		public BaseResponse? Error
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060072F3 RID: 29427 RVA: 0x0002C4B4 File Offset: 0x0002A6B4
		public static Offset<MessageList> CreateMessageList(FlatBufferBuilder builder, VectorOffset messagesOffset = default(VectorOffset), StringOffset last_evaluated_keyOffset = default(StringOffset), Offset<BaseResponse> errorOffset = default(Offset<BaseResponse>))
		{
			return default(Offset<MessageList>);
		}

		// Token: 0x060072F4 RID: 29428 RVA: 0x000241C5 File Offset: 0x000223C5
		public static void StartMessageList(FlatBufferBuilder builder)
		{
		}

		// Token: 0x060072F5 RID: 29429 RVA: 0x000241C7 File Offset: 0x000223C7
		public static void AddMessages(FlatBufferBuilder builder, VectorOffset messagesOffset)
		{
		}

		// Token: 0x060072F6 RID: 29430 RVA: 0x0002C4CC File Offset: 0x0002A6CC
		public static VectorOffset CreateMessagesVector(FlatBufferBuilder builder, Offset<SocketMessage>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060072F7 RID: 29431 RVA: 0x0002C4E4 File Offset: 0x0002A6E4
		public static VectorOffset CreateMessagesVectorBlock(FlatBufferBuilder builder, Offset<SocketMessage>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060072F8 RID: 29432 RVA: 0x0002C4FC File Offset: 0x0002A6FC
		public static VectorOffset CreateMessagesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<SocketMessage>> data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060072F9 RID: 29433 RVA: 0x0002C514 File Offset: 0x0002A714
		public static VectorOffset CreateMessagesVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes)
		{
			return default(VectorOffset);
		}

		// Token: 0x060072FA RID: 29434 RVA: 0x000241C9 File Offset: 0x000223C9
		public static void StartMessagesVector(FlatBufferBuilder builder, int numElems)
		{
		}

		// Token: 0x060072FB RID: 29435 RVA: 0x000241CB File Offset: 0x000223CB
		public static void AddLastEvaluatedKey(FlatBufferBuilder builder, StringOffset lastEvaluatedKeyOffset)
		{
		}

		// Token: 0x060072FC RID: 29436 RVA: 0x000241CD File Offset: 0x000223CD
		public static void AddError(FlatBufferBuilder builder, Offset<BaseResponse> errorOffset)
		{
		}

		// Token: 0x060072FD RID: 29437 RVA: 0x0002C52C File Offset: 0x0002A72C
		public static Offset<MessageList> EndMessageList(FlatBufferBuilder builder)
		{
			return default(Offset<MessageList>);
		}

		// Token: 0x0400402D RID: 16429
		private Table __p;
	}
}
