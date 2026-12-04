using System;
using System.Collections.Generic;

namespace GameClient.Entities
{
	// Token: 0x020001F3 RID: 499
	public class CharacterMail
	{
		// Token: 0x17000242 RID: 578
		// (get) Token: 0x06000D2D RID: 3373 RVA: 0x000113B4 File Offset: 0x0000F5B4
		// (set) Token: 0x06000D2E RID: 3374 RVA: 0x000113BC File Offset: 0x0000F5BC
		public int ID { get; set; }

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x06000D2F RID: 3375 RVA: 0x000113C5 File Offset: 0x0000F5C5
		// (set) Token: 0x06000D30 RID: 3376 RVA: 0x000113CD File Offset: 0x0000F5CD
		public int CharacterID { get; set; }

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x06000D31 RID: 3377 RVA: 0x000113D6 File Offset: 0x0000F5D6
		// (set) Token: 0x06000D32 RID: 3378 RVA: 0x000113DE File Offset: 0x0000F5DE
		public int Image { get; set; }

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x06000D33 RID: 3379 RVA: 0x000113E7 File Offset: 0x0000F5E7
		// (set) Token: 0x06000D34 RID: 3380 RVA: 0x000113EF File Offset: 0x0000F5EF
		public string SendReceiveName { get; set; }

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x06000D35 RID: 3381 RVA: 0x000113F8 File Offset: 0x0000F5F8
		// (set) Token: 0x06000D36 RID: 3382 RVA: 0x00011400 File Offset: 0x0000F600
		public string Title { get; set; }

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x06000D37 RID: 3383 RVA: 0x00011409 File Offset: 0x0000F609
		// (set) Token: 0x06000D38 RID: 3384 RVA: 0x00011411 File Offset: 0x0000F611
		public string Content { get; set; }

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x06000D39 RID: 3385 RVA: 0x0001141A File Offset: 0x0000F61A
		// (set) Token: 0x06000D3A RID: 3386 RVA: 0x00011422 File Offset: 0x0000F622
		public string SendTime { get; set; }

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x06000D3B RID: 3387 RVA: 0x0001142B File Offset: 0x0000F62B
		// (set) Token: 0x06000D3C RID: 3388 RVA: 0x00011433 File Offset: 0x0000F633
		public string DelTime { get; set; }

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x06000D3D RID: 3389 RVA: 0x0001143C File Offset: 0x0000F63C
		// (set) Token: 0x06000D3E RID: 3390 RVA: 0x00011444 File Offset: 0x0000F644
		public int Read { get; set; }

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x06000D3F RID: 3391 RVA: 0x0001144D File Offset: 0x0000F64D
		// (set) Token: 0x06000D40 RID: 3392 RVA: 0x00011455 File Offset: 0x0000F655
		public string AppendTime { get; set; }

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x06000D41 RID: 3393 RVA: 0x0001145E File Offset: 0x0000F65E
		// (set) Token: 0x06000D42 RID: 3394 RVA: 0x00011466 File Offset: 0x0000F666
		public string ModifyTime { get; set; }

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x06000D43 RID: 3395 RVA: 0x0001146F File Offset: 0x0000F66F
		// (set) Token: 0x06000D44 RID: 3396 RVA: 0x00011477 File Offset: 0x0000F677
		public int Inure { get; set; }

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x06000D45 RID: 3397 RVA: 0x00011480 File Offset: 0x0000F680
		// (set) Token: 0x06000D46 RID: 3398 RVA: 0x00011488 File Offset: 0x0000F688
		public int Effect { get; set; }

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x06000D47 RID: 3399 RVA: 0x00011491 File Offset: 0x0000F691
		// (set) Token: 0x06000D48 RID: 3400 RVA: 0x00011499 File Offset: 0x0000F699
		public List<CharacterMailAttachments> CharacterMailAttachmentsList { get; set; }
	}
}
