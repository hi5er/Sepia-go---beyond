using System;

namespace GameClient.Entities
{
	// Token: 0x020001F6 RID: 502
	public class CharacterTask
	{
		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06000D74 RID: 3444 RVA: 0x000115F6 File Offset: 0x0000F7F6
		// (set) Token: 0x06000D75 RID: 3445 RVA: 0x000115FE File Offset: 0x0000F7FE
		public int ID { get; set; }

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x06000D76 RID: 3446 RVA: 0x00011607 File Offset: 0x0000F807
		// (set) Token: 0x06000D77 RID: 3447 RVA: 0x0001160F File Offset: 0x0000F80F
		public int CharacterID { get; set; }

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x06000D78 RID: 3448 RVA: 0x00011618 File Offset: 0x0000F818
		// (set) Token: 0x06000D79 RID: 3449 RVA: 0x00011620 File Offset: 0x0000F820
		public TaskBase TaskBase { get; set; }

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x06000D7A RID: 3450 RVA: 0x00011629 File Offset: 0x0000F829
		// (set) Token: 0x06000D7B RID: 3451 RVA: 0x00011631 File Offset: 0x0000F831
		public int Value { get; set; }

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06000D7C RID: 3452 RVA: 0x0001163A File Offset: 0x0000F83A
		// (set) Token: 0x06000D7D RID: 3453 RVA: 0x00011642 File Offset: 0x0000F842
		public int IsReceive { get; set; }

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x06000D7E RID: 3454 RVA: 0x0001164B File Offset: 0x0000F84B
		// (set) Token: 0x06000D7F RID: 3455 RVA: 0x00011653 File Offset: 0x0000F853
		public string OperateTime { get; set; }

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x06000D80 RID: 3456 RVA: 0x0001165C File Offset: 0x0000F85C
		// (set) Token: 0x06000D81 RID: 3457 RVA: 0x00011664 File Offset: 0x0000F864
		public string AppendTime { get; set; }

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06000D82 RID: 3458 RVA: 0x0001166D File Offset: 0x0000F86D
		// (set) Token: 0x06000D83 RID: 3459 RVA: 0x00011675 File Offset: 0x0000F875
		public string ModifyTime { get; set; }

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x06000D84 RID: 3460 RVA: 0x0001167E File Offset: 0x0000F87E
		// (set) Token: 0x06000D85 RID: 3461 RVA: 0x00011686 File Offset: 0x0000F886
		public int Inure { get; set; }

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x06000D86 RID: 3462 RVA: 0x0001168F File Offset: 0x0000F88F
		// (set) Token: 0x06000D87 RID: 3463 RVA: 0x00011697 File Offset: 0x0000F897
		public int Effect { get; set; }
	}
}
