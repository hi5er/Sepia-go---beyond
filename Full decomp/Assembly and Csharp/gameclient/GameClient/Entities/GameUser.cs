using System;
using System.Collections.Generic;

namespace GameClient.Entities
{
	// Token: 0x020001FA RID: 506
	public class GameUser
	{
		// Token: 0x17000294 RID: 660
		// (get) Token: 0x06000DD8 RID: 3544 RVA: 0x00011926 File Offset: 0x0000FB26
		// (set) Token: 0x06000DD9 RID: 3545 RVA: 0x0001192E File Offset: 0x0000FB2E
		public int ID { get; set; }

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x06000DDA RID: 3546 RVA: 0x00011937 File Offset: 0x0000FB37
		// (set) Token: 0x06000DDB RID: 3547 RVA: 0x0001193F File Offset: 0x0000FB3F
		public string OtherServerKey { get; set; }

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x06000DDC RID: 3548 RVA: 0x00011948 File Offset: 0x0000FB48
		// (set) Token: 0x06000DDD RID: 3549 RVA: 0x00011950 File Offset: 0x0000FB50
		public string UserAccount { get; set; }

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x06000DDE RID: 3550 RVA: 0x00011959 File Offset: 0x0000FB59
		// (set) Token: 0x06000DDF RID: 3551 RVA: 0x00011961 File Offset: 0x0000FB61
		public string Pwd { get; set; }

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x06000DE0 RID: 3552 RVA: 0x0001196A File Offset: 0x0000FB6A
		// (set) Token: 0x06000DE1 RID: 3553 RVA: 0x00011972 File Offset: 0x0000FB72
		public string ComputerNO { get; set; }

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x06000DE2 RID: 3554 RVA: 0x0001197B File Offset: 0x0000FB7B
		// (set) Token: 0x06000DE3 RID: 3555 RVA: 0x00011983 File Offset: 0x0000FB83
		public string UserName { get; set; }

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x06000DE4 RID: 3556 RVA: 0x0001198C File Offset: 0x0000FB8C
		// (set) Token: 0x06000DE5 RID: 3557 RVA: 0x00011994 File Offset: 0x0000FB94
		public int Sex { get; set; }

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x06000DE6 RID: 3558 RVA: 0x0001199D File Offset: 0x0000FB9D
		// (set) Token: 0x06000DE7 RID: 3559 RVA: 0x000119A5 File Offset: 0x0000FBA5
		public string Email { get; set; }

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x06000DE8 RID: 3560 RVA: 0x000119AE File Offset: 0x0000FBAE
		// (set) Token: 0x06000DE9 RID: 3561 RVA: 0x000119B6 File Offset: 0x0000FBB6
		public string Phone { get; set; }

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x06000DEA RID: 3562 RVA: 0x000119BF File Offset: 0x0000FBBF
		// (set) Token: 0x06000DEB RID: 3563 RVA: 0x000119C7 File Offset: 0x0000FBC7
		public string LoginTime { get; set; }

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x06000DEC RID: 3564 RVA: 0x000119D0 File Offset: 0x0000FBD0
		// (set) Token: 0x06000DED RID: 3565 RVA: 0x000119D8 File Offset: 0x0000FBD8
		public string OffTime { get; set; }

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x06000DEE RID: 3566 RVA: 0x000119E1 File Offset: 0x0000FBE1
		// (set) Token: 0x06000DEF RID: 3567 RVA: 0x000119E9 File Offset: 0x0000FBE9
		public string AppendTime { get; set; }

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x06000DF0 RID: 3568 RVA: 0x000119F2 File Offset: 0x0000FBF2
		// (set) Token: 0x06000DF1 RID: 3569 RVA: 0x000119FA File Offset: 0x0000FBFA
		public string ModifyTime { get; set; }

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x06000DF2 RID: 3570 RVA: 0x00011A03 File Offset: 0x0000FC03
		// (set) Token: 0x06000DF3 RID: 3571 RVA: 0x00011A0B File Offset: 0x0000FC0B
		public int Inure { get; set; }

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x06000DF4 RID: 3572 RVA: 0x00011A14 File Offset: 0x0000FC14
		// (set) Token: 0x06000DF5 RID: 3573 RVA: 0x00011A1C File Offset: 0x0000FC1C
		public int Effect { get; set; }

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x06000DF6 RID: 3574 RVA: 0x00011A25 File Offset: 0x0000FC25
		// (set) Token: 0x06000DF7 RID: 3575 RVA: 0x00011A2D File Offset: 0x0000FC2D
		public List<Character> CharacterList { get; set; }
	}
}
