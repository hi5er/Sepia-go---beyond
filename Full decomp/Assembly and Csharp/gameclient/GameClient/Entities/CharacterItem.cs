using System;

namespace GameClient.Entities
{
	// Token: 0x020001F2 RID: 498
	public class CharacterItem
	{
		// Token: 0x17000236 RID: 566
		// (get) Token: 0x06000D14 RID: 3348 RVA: 0x000112E8 File Offset: 0x0000F4E8
		// (set) Token: 0x06000D15 RID: 3349 RVA: 0x000112F0 File Offset: 0x0000F4F0
		public int ID { get; set; }

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x06000D16 RID: 3350 RVA: 0x000112F9 File Offset: 0x0000F4F9
		// (set) Token: 0x06000D17 RID: 3351 RVA: 0x00011301 File Offset: 0x0000F501
		public int CharacterID { get; set; }

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x06000D18 RID: 3352 RVA: 0x0001130A File Offset: 0x0000F50A
		// (set) Token: 0x06000D19 RID: 3353 RVA: 0x00011312 File Offset: 0x0000F512
		public int ItemID { get; set; }

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x06000D1A RID: 3354 RVA: 0x0001131B File Offset: 0x0000F51B
		// (set) Token: 0x06000D1B RID: 3355 RVA: 0x00011323 File Offset: 0x0000F523
		public int Qty { get; set; }

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x06000D1C RID: 3356 RVA: 0x0001132C File Offset: 0x0000F52C
		// (set) Token: 0x06000D1D RID: 3357 RVA: 0x00011334 File Offset: 0x0000F534
		public int Wear { get; set; }

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06000D1E RID: 3358 RVA: 0x0001133D File Offset: 0x0000F53D
		// (set) Token: 0x06000D1F RID: 3359 RVA: 0x00011345 File Offset: 0x0000F545
		public int WearNumber { get; set; }

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x06000D20 RID: 3360 RVA: 0x0001134E File Offset: 0x0000F54E
		// (set) Token: 0x06000D21 RID: 3361 RVA: 0x00011356 File Offset: 0x0000F556
		public string GetItemTime { get; set; }

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06000D22 RID: 3362 RVA: 0x0001135F File Offset: 0x0000F55F
		// (set) Token: 0x06000D23 RID: 3363 RVA: 0x00011367 File Offset: 0x0000F567
		public int ResidueTime { get; set; }

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x06000D24 RID: 3364 RVA: 0x00011370 File Offset: 0x0000F570
		// (set) Token: 0x06000D25 RID: 3365 RVA: 0x00011378 File Offset: 0x0000F578
		public string AppendTime { get; set; }

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x06000D26 RID: 3366 RVA: 0x00011381 File Offset: 0x0000F581
		// (set) Token: 0x06000D27 RID: 3367 RVA: 0x00011389 File Offset: 0x0000F589
		public string ModifyTime { get; set; }

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x06000D28 RID: 3368 RVA: 0x00011392 File Offset: 0x0000F592
		// (set) Token: 0x06000D29 RID: 3369 RVA: 0x0001139A File Offset: 0x0000F59A
		public int Inure { get; set; }

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06000D2A RID: 3370 RVA: 0x000113A3 File Offset: 0x0000F5A3
		// (set) Token: 0x06000D2B RID: 3371 RVA: 0x000113AB File Offset: 0x0000F5AB
		public int Effect { get; set; }
	}
}
