using System;

namespace GameClient.Entities
{
	// Token: 0x020001FC RID: 508
	public class Hero
	{
		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x06000E1E RID: 3614 RVA: 0x00011B68 File Offset: 0x0000FD68
		// (set) Token: 0x06000E1F RID: 3615 RVA: 0x00011B70 File Offset: 0x0000FD70
		public int ID { get; set; }

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x06000E20 RID: 3616 RVA: 0x00011B79 File Offset: 0x0000FD79
		// (set) Token: 0x06000E21 RID: 3617 RVA: 0x00011B81 File Offset: 0x0000FD81
		public int WeaponId { get; set; }

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x06000E22 RID: 3618 RVA: 0x00011B8A File Offset: 0x0000FD8A
		// (set) Token: 0x06000E23 RID: 3619 RVA: 0x00011B92 File Offset: 0x0000FD92
		public int TireId { get; set; }

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x06000E24 RID: 3620 RVA: 0x00011B9B File Offset: 0x0000FD9B
		// (set) Token: 0x06000E25 RID: 3621 RVA: 0x00011BA3 File Offset: 0x0000FDA3
		public int ClothId { get; set; }

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x06000E26 RID: 3622 RVA: 0x00011BAC File Offset: 0x0000FDAC
		// (set) Token: 0x06000E27 RID: 3623 RVA: 0x00011BB4 File Offset: 0x0000FDB4
		public int ShoesId { get; set; }

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x06000E28 RID: 3624 RVA: 0x00011BBD File Offset: 0x0000FDBD
		// (set) Token: 0x06000E29 RID: 3625 RVA: 0x00011BC5 File Offset: 0x0000FDC5
		public int ModelID { get; set; }

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x06000E2A RID: 3626 RVA: 0x00011BCE File Offset: 0x0000FDCE
		// (set) Token: 0x06000E2B RID: 3627 RVA: 0x00011BD6 File Offset: 0x0000FDD6
		public string AppendTime { get; set; }

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x06000E2C RID: 3628 RVA: 0x00011BDF File Offset: 0x0000FDDF
		// (set) Token: 0x06000E2D RID: 3629 RVA: 0x00011BE7 File Offset: 0x0000FDE7
		public string ModifyTime { get; set; }

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x06000E2E RID: 3630 RVA: 0x00011BF0 File Offset: 0x0000FDF0
		// (set) Token: 0x06000E2F RID: 3631 RVA: 0x00011BF8 File Offset: 0x0000FDF8
		public int Inure { get; set; }

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x06000E30 RID: 3632 RVA: 0x00011C01 File Offset: 0x0000FE01
		// (set) Token: 0x06000E31 RID: 3633 RVA: 0x00011C09 File Offset: 0x0000FE09
		public int Effect { get; set; }
	}
}
