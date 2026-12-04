using System;

namespace GameClient.Entities
{
	// Token: 0x02000205 RID: 517
	public class Map
	{
		// Token: 0x1700030F RID: 783
		// (get) Token: 0x06000ED8 RID: 3800 RVA: 0x00012151 File Offset: 0x00010351
		// (set) Token: 0x06000ED9 RID: 3801 RVA: 0x00012159 File Offset: 0x00010359
		public int ID { get; set; }

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x06000EDA RID: 3802 RVA: 0x00012162 File Offset: 0x00010362
		// (set) Token: 0x06000EDB RID: 3803 RVA: 0x0001216A File Offset: 0x0001036A
		public int Time { get; set; }

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x06000EDC RID: 3804 RVA: 0x00012173 File Offset: 0x00010373
		// (set) Token: 0x06000EDD RID: 3805 RVA: 0x0001217B File Offset: 0x0001037B
		public string Name { get; set; }

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x06000EDE RID: 3806 RVA: 0x00012184 File Offset: 0x00010384
		// (set) Token: 0x06000EDF RID: 3807 RVA: 0x0001218C File Offset: 0x0001038C
		public string Type { get; set; }

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x06000EE0 RID: 3808 RVA: 0x00012195 File Offset: 0x00010395
		// (set) Token: 0x06000EE1 RID: 3809 RVA: 0x0001219D File Offset: 0x0001039D
		public int Level { get; set; }

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x06000EE2 RID: 3810 RVA: 0x000121A6 File Offset: 0x000103A6
		// (set) Token: 0x06000EE3 RID: 3811 RVA: 0x000121AE File Offset: 0x000103AE
		public int Chapter { get; set; }

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x06000EE4 RID: 3812 RVA: 0x000121B7 File Offset: 0x000103B7
		// (set) Token: 0x06000EE5 RID: 3813 RVA: 0x000121BF File Offset: 0x000103BF
		public int RaidID { get; set; }

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x06000EE6 RID: 3814 RVA: 0x000121C8 File Offset: 0x000103C8
		// (set) Token: 0x06000EE7 RID: 3815 RVA: 0x000121D0 File Offset: 0x000103D0
		public string MonsterList { get; set; }

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x06000EE8 RID: 3816 RVA: 0x000121D9 File Offset: 0x000103D9
		// (set) Token: 0x06000EE9 RID: 3817 RVA: 0x000121E1 File Offset: 0x000103E1
		public string Desc { get; set; }

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x06000EEA RID: 3818 RVA: 0x000121EA File Offset: 0x000103EA
		// (set) Token: 0x06000EEB RID: 3819 RVA: 0x000121F2 File Offset: 0x000103F2
		public int Stars { get; set; }

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x06000EEC RID: 3820 RVA: 0x000121FB File Offset: 0x000103FB
		// (set) Token: 0x06000EED RID: 3821 RVA: 0x00012203 File Offset: 0x00010403
		public int Minimap { get; set; }

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x06000EEE RID: 3822 RVA: 0x0001220C File Offset: 0x0001040C
		// (set) Token: 0x06000EEF RID: 3823 RVA: 0x00012214 File Offset: 0x00010414
		public int Revealmap { get; set; }

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x06000EF0 RID: 3824 RVA: 0x0001221D File Offset: 0x0001041D
		// (set) Token: 0x06000EF1 RID: 3825 RVA: 0x00012225 File Offset: 0x00010425
		public int Url { get; set; }

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x06000EF2 RID: 3826 RVA: 0x0001222E File Offset: 0x0001042E
		// (set) Token: 0x06000EF3 RID: 3827 RVA: 0x00012236 File Offset: 0x00010436
		public int GetStarCondition01 { get; set; }

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x06000EF4 RID: 3828 RVA: 0x0001223F File Offset: 0x0001043F
		// (set) Token: 0x06000EF5 RID: 3829 RVA: 0x00012247 File Offset: 0x00010447
		public int GetStarCondition02 { get; set; }

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x06000EF6 RID: 3830 RVA: 0x00012250 File Offset: 0x00010450
		// (set) Token: 0x06000EF7 RID: 3831 RVA: 0x00012258 File Offset: 0x00010458
		public int VerificationCoin { get; set; }

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x06000EF8 RID: 3832 RVA: 0x00012261 File Offset: 0x00010461
		// (set) Token: 0x06000EF9 RID: 3833 RVA: 0x00012269 File Offset: 0x00010469
		public int GetStarCondition03 { get; set; }

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x06000EFA RID: 3834 RVA: 0x00012272 File Offset: 0x00010472
		// (set) Token: 0x06000EFB RID: 3835 RVA: 0x0001227A File Offset: 0x0001047A
		public int PassJewel { get; set; }

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x06000EFC RID: 3836 RVA: 0x00012283 File Offset: 0x00010483
		// (set) Token: 0x06000EFD RID: 3837 RVA: 0x0001228B File Offset: 0x0001048B
		public int PassCoin { get; set; }

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x06000EFE RID: 3838 RVA: 0x00012294 File Offset: 0x00010494
		// (set) Token: 0x06000EFF RID: 3839 RVA: 0x0001229C File Offset: 0x0001049C
		public string Passitem { get; set; }

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x06000F00 RID: 3840 RVA: 0x000122A5 File Offset: 0x000104A5
		// (set) Token: 0x06000F01 RID: 3841 RVA: 0x000122AD File Offset: 0x000104AD
		public int UserTime { get; set; }

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x06000F02 RID: 3842 RVA: 0x000122B6 File Offset: 0x000104B6
		// (set) Token: 0x06000F03 RID: 3843 RVA: 0x000122BE File Offset: 0x000104BE
		public string AppendTime { get; set; }

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x06000F04 RID: 3844 RVA: 0x000122C7 File Offset: 0x000104C7
		// (set) Token: 0x06000F05 RID: 3845 RVA: 0x000122CF File Offset: 0x000104CF
		public string ModifyTime { get; set; }

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x06000F06 RID: 3846 RVA: 0x000122D8 File Offset: 0x000104D8
		// (set) Token: 0x06000F07 RID: 3847 RVA: 0x000122E0 File Offset: 0x000104E0
		public int Inure { get; set; }

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x06000F08 RID: 3848 RVA: 0x000122E9 File Offset: 0x000104E9
		// (set) Token: 0x06000F09 RID: 3849 RVA: 0x000122F1 File Offset: 0x000104F1
		public int Effect { get; set; }
	}
}
