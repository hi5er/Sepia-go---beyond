using System;

namespace GameClient.Entities
{
	// Token: 0x020001F1 RID: 497
	public class CharacterHeroEquip
	{
		// Token: 0x1700022E RID: 558
		// (get) Token: 0x06000D03 RID: 3331 RVA: 0x00011260 File Offset: 0x0000F460
		// (set) Token: 0x06000D04 RID: 3332 RVA: 0x00011268 File Offset: 0x0000F468
		public int ID { get; set; }

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x06000D05 RID: 3333 RVA: 0x00011271 File Offset: 0x0000F471
		// (set) Token: 0x06000D06 RID: 3334 RVA: 0x00011279 File Offset: 0x0000F479
		public int CharacterHeroID { get; set; }

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x06000D07 RID: 3335 RVA: 0x00011282 File Offset: 0x0000F482
		// (set) Token: 0x06000D08 RID: 3336 RVA: 0x0001128A File Offset: 0x0000F48A
		public int EquipID { get; set; }

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x06000D09 RID: 3337 RVA: 0x00011293 File Offset: 0x0000F493
		// (set) Token: 0x06000D0A RID: 3338 RVA: 0x0001129B File Offset: 0x0000F49B
		public int Type { get; set; }

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x06000D0B RID: 3339 RVA: 0x000112A4 File Offset: 0x0000F4A4
		// (set) Token: 0x06000D0C RID: 3340 RVA: 0x000112AC File Offset: 0x0000F4AC
		public string AppendTime { get; set; }

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06000D0D RID: 3341 RVA: 0x000112B5 File Offset: 0x0000F4B5
		// (set) Token: 0x06000D0E RID: 3342 RVA: 0x000112BD File Offset: 0x0000F4BD
		public string ModifyTime { get; set; }

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x06000D0F RID: 3343 RVA: 0x000112C6 File Offset: 0x0000F4C6
		// (set) Token: 0x06000D10 RID: 3344 RVA: 0x000112CE File Offset: 0x0000F4CE
		public int Inure { get; set; }

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x06000D11 RID: 3345 RVA: 0x000112D7 File Offset: 0x0000F4D7
		// (set) Token: 0x06000D12 RID: 3346 RVA: 0x000112DF File Offset: 0x0000F4DF
		public int Effect { get; set; }
	}
}
