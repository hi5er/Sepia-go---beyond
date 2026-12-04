using System;

namespace GameClient.Entities
{
	// Token: 0x02000203 RID: 515
	public class Mail
	{
		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x06000EA6 RID: 3750 RVA: 0x00011FB9 File Offset: 0x000101B9
		// (set) Token: 0x06000EA7 RID: 3751 RVA: 0x00011FC1 File Offset: 0x000101C1
		public int ID { get; set; }

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x06000EA8 RID: 3752 RVA: 0x00011FCA File Offset: 0x000101CA
		// (set) Token: 0x06000EA9 RID: 3753 RVA: 0x00011FD2 File Offset: 0x000101D2
		public string Recipients { get; set; }

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x06000EAA RID: 3754 RVA: 0x00011FDB File Offset: 0x000101DB
		// (set) Token: 0x06000EAB RID: 3755 RVA: 0x00011FE3 File Offset: 0x000101E3
		public int Type { get; set; }

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x06000EAC RID: 3756 RVA: 0x00011FEC File Offset: 0x000101EC
		// (set) Token: 0x06000EAD RID: 3757 RVA: 0x00011FF4 File Offset: 0x000101F4
		public string MailTitle { get; set; }

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x06000EAE RID: 3758 RVA: 0x00011FFD File Offset: 0x000101FD
		// (set) Token: 0x06000EAF RID: 3759 RVA: 0x00012005 File Offset: 0x00010205
		public string Sender { get; set; }

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06000EB0 RID: 3760 RVA: 0x0001200E File Offset: 0x0001020E
		// (set) Token: 0x06000EB1 RID: 3761 RVA: 0x00012016 File Offset: 0x00010216
		public string Content { get; set; }

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06000EB2 RID: 3762 RVA: 0x0001201F File Offset: 0x0001021F
		// (set) Token: 0x06000EB3 RID: 3763 RVA: 0x00012027 File Offset: 0x00010227
		public int Rewards01 { get; set; }

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06000EB4 RID: 3764 RVA: 0x00012030 File Offset: 0x00010230
		// (set) Token: 0x06000EB5 RID: 3765 RVA: 0x00012038 File Offset: 0x00010238
		public int ExpirationTime { get; set; }

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06000EB6 RID: 3766 RVA: 0x00012041 File Offset: 0x00010241
		// (set) Token: 0x06000EB7 RID: 3767 RVA: 0x00012049 File Offset: 0x00010249
		public int RewardsIcon { get; set; }

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x06000EB8 RID: 3768 RVA: 0x00012052 File Offset: 0x00010252
		// (set) Token: 0x06000EB9 RID: 3769 RVA: 0x0001205A File Offset: 0x0001025A
		public string AppendTime { get; set; }

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06000EBA RID: 3770 RVA: 0x00012063 File Offset: 0x00010263
		// (set) Token: 0x06000EBB RID: 3771 RVA: 0x0001206B File Offset: 0x0001026B
		public string ModifyTime { get; set; }

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x06000EBC RID: 3772 RVA: 0x00012074 File Offset: 0x00010274
		// (set) Token: 0x06000EBD RID: 3773 RVA: 0x0001207C File Offset: 0x0001027C
		public int Inure { get; set; }

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06000EBE RID: 3774 RVA: 0x00012085 File Offset: 0x00010285
		// (set) Token: 0x06000EBF RID: 3775 RVA: 0x0001208D File Offset: 0x0001028D
		public int Effect { get; set; }
	}
}
