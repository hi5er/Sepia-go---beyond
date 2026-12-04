using System;

namespace GameClient.Entities
{
	// Token: 0x020001F7 RID: 503
	public class CharacterTitle
	{
		// Token: 0x1700026E RID: 622
		// (get) Token: 0x06000D89 RID: 3465 RVA: 0x000116A0 File Offset: 0x0000F8A0
		// (set) Token: 0x06000D8A RID: 3466 RVA: 0x000116A8 File Offset: 0x0000F8A8
		public int ID { get; set; }

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x06000D8B RID: 3467 RVA: 0x000116B1 File Offset: 0x0000F8B1
		// (set) Token: 0x06000D8C RID: 3468 RVA: 0x000116B9 File Offset: 0x0000F8B9
		public int CharacterID { get; set; }

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x06000D8D RID: 3469 RVA: 0x000116C2 File Offset: 0x0000F8C2
		// (set) Token: 0x06000D8E RID: 3470 RVA: 0x000116CA File Offset: 0x0000F8CA
		public string TitleName { get; set; }

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x06000D8F RID: 3471 RVA: 0x000116D3 File Offset: 0x0000F8D3
		// (set) Token: 0x06000D90 RID: 3472 RVA: 0x000116DB File Offset: 0x0000F8DB
		public string AppendTime { get; set; }

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06000D91 RID: 3473 RVA: 0x000116E4 File Offset: 0x0000F8E4
		// (set) Token: 0x06000D92 RID: 3474 RVA: 0x000116EC File Offset: 0x0000F8EC
		public string ModifyTime { get; set; }

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000D93 RID: 3475 RVA: 0x000116F5 File Offset: 0x0000F8F5
		// (set) Token: 0x06000D94 RID: 3476 RVA: 0x000116FD File Offset: 0x0000F8FD
		public int Inure { get; set; }

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000D95 RID: 3477 RVA: 0x00011706 File Offset: 0x0000F906
		// (set) Token: 0x06000D96 RID: 3478 RVA: 0x0001170E File Offset: 0x0000F90E
		public int Effect { get; set; }
	}
}
