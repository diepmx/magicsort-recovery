using System;
using Google.FlatBuffers;

namespace magicsort.schemas.v1.liveops.task_station
{
	// Token: 0x02000CBC RID: 3260
	public struct Task : IFlatbufferObject
	{
		// Token: 0x1700157F RID: 5503
		// (get) Token: 0x06007405 RID: 29701 RVA: 0x0002439B File Offset: 0x0002259B
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007406 RID: 29702 RVA: 0x0002439E File Offset: 0x0002259E
		public static void ValidateVersion()
		{
		}

		// Token: 0x06007407 RID: 29703 RVA: 0x0002CD3C File Offset: 0x0002AF3C
		public static Task GetRootAsTask(ByteBuffer _bb)
		{
			return default(Task);
		}

		// Token: 0x06007408 RID: 29704 RVA: 0x0002CD54 File Offset: 0x0002AF54
		public static Task GetRootAsTask(ByteBuffer _bb, Task obj)
		{
			return default(Task);
		}

		// Token: 0x06007409 RID: 29705 RVA: 0x000243A0 File Offset: 0x000225A0
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x0600740A RID: 29706 RVA: 0x0002CD6C File Offset: 0x0002AF6C
		public Task __assign(int _i, ByteBuffer _bb)
		{
			return default(Task);
		}

		// Token: 0x17001580 RID: 5504
		// (get) Token: 0x0600740B RID: 29707 RVA: 0x0002CD84 File Offset: 0x0002AF84
		public TaskType TaskType
		{
			get
			{
				return TaskType.UNKNOWN;
			}
		}

		// Token: 0x17001581 RID: 5505
		// (get) Token: 0x0600740C RID: 29708 RVA: 0x000243A2 File Offset: 0x000225A2
		public long Amount
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x0600740D RID: 29709 RVA: 0x0002CD9C File Offset: 0x0002AF9C
		public static Offset<Task> CreateTask(FlatBufferBuilder builder, TaskType task_type = TaskType.UNKNOWN, long amount = 0L)
		{
			return default(Offset<Task>);
		}

		// Token: 0x0600740E RID: 29710 RVA: 0x000243A6 File Offset: 0x000225A6
		public static void StartTask(FlatBufferBuilder builder)
		{
		}

		// Token: 0x0600740F RID: 29711 RVA: 0x000243A8 File Offset: 0x000225A8
		public static void AddTaskType(FlatBufferBuilder builder, TaskType taskType)
		{
		}

		// Token: 0x06007410 RID: 29712 RVA: 0x000243AA File Offset: 0x000225AA
		public static void AddAmount(FlatBufferBuilder builder, long amount)
		{
		}

		// Token: 0x06007411 RID: 29713 RVA: 0x0002CDB4 File Offset: 0x0002AFB4
		public static Offset<Task> EndTask(FlatBufferBuilder builder)
		{
			return default(Offset<Task>);
		}

		// Token: 0x04004037 RID: 16439
		private Table __p;
	}
}
