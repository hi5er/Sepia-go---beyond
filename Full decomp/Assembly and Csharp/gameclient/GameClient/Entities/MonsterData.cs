using System;

namespace GameClient.Entities
{
	// Token: 0x02000206 RID: 518
	public class MonsterData
	{
		// Token: 0x17000328 RID: 808
		// (get) Token: 0x06000F0B RID: 3851 RVA: 0x000122FA File Offset: 0x000104FA
		// (set) Token: 0x06000F0C RID: 3852 RVA: 0x00012302 File Offset: 0x00010502
		public int ID { get; set; }

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x06000F0D RID: 3853 RVA: 0x0001230B File Offset: 0x0001050B
		// (set) Token: 0x06000F0E RID: 3854 RVA: 0x00012313 File Offset: 0x00010513
		public string Name { get; set; }

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x06000F0F RID: 3855 RVA: 0x0001231C File Offset: 0x0001051C
		// (set) Token: 0x06000F10 RID: 3856 RVA: 0x00012324 File Offset: 0x00010524
		public int Tpye { get; set; }

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x06000F11 RID: 3857 RVA: 0x0001232D File Offset: 0x0001052D
		// (set) Token: 0x06000F12 RID: 3858 RVA: 0x00012335 File Offset: 0x00010535
		public int Level { get; set; }

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x06000F13 RID: 3859 RVA: 0x0001233E File Offset: 0x0001053E
		// (set) Token: 0x06000F14 RID: 3860 RVA: 0x00012346 File Offset: 0x00010546
		public int Hp { get; set; }

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x06000F15 RID: 3861 RVA: 0x0001234F File Offset: 0x0001054F
		// (set) Token: 0x06000F16 RID: 3862 RVA: 0x00012357 File Offset: 0x00010557
		public int Camp { get; set; }

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x06000F17 RID: 3863 RVA: 0x00012360 File Offset: 0x00010560
		// (set) Token: 0x06000F18 RID: 3864 RVA: 0x00012368 File Offset: 0x00010568
		public int MoveSpeed { get; set; }

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x06000F19 RID: 3865 RVA: 0x00012371 File Offset: 0x00010571
		// (set) Token: 0x06000F1A RID: 3866 RVA: 0x00012379 File Offset: 0x00010579
		public int DamageType { get; set; }

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x06000F1B RID: 3867 RVA: 0x00012382 File Offset: 0x00010582
		// (set) Token: 0x06000F1C RID: 3868 RVA: 0x0001238A File Offset: 0x0001058A
		public int ViewType { get; set; }

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x06000F1D RID: 3869 RVA: 0x00012393 File Offset: 0x00010593
		// (set) Token: 0x06000F1E RID: 3870 RVA: 0x0001239B File Offset: 0x0001059B
		public int ViewAngle { get; set; }

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x06000F1F RID: 3871 RVA: 0x000123A4 File Offset: 0x000105A4
		// (set) Token: 0x06000F20 RID: 3872 RVA: 0x000123AC File Offset: 0x000105AC
		public int ViewRange { get; set; }

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x06000F21 RID: 3873 RVA: 0x000123B5 File Offset: 0x000105B5
		// (set) Token: 0x06000F22 RID: 3874 RVA: 0x000123BD File Offset: 0x000105BD
		public int Vigilance { get; set; }

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x06000F23 RID: 3875 RVA: 0x000123C6 File Offset: 0x000105C6
		// (set) Token: 0x06000F24 RID: 3876 RVA: 0x000123CE File Offset: 0x000105CE
		public int AttackRange { get; set; }

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x06000F25 RID: 3877 RVA: 0x000123D7 File Offset: 0x000105D7
		// (set) Token: 0x06000F26 RID: 3878 RVA: 0x000123DF File Offset: 0x000105DF
		public int Rotationalspeed { get; set; }

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x06000F27 RID: 3879 RVA: 0x000123E8 File Offset: 0x000105E8
		// (set) Token: 0x06000F28 RID: 3880 RVA: 0x000123F0 File Offset: 0x000105F0
		public int FriendAreaMoveMarkUp { get; set; }

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x06000F29 RID: 3881 RVA: 0x000123F9 File Offset: 0x000105F9
		// (set) Token: 0x06000F2A RID: 3882 RVA: 0x00012401 File Offset: 0x00010601
		public int EnemyAreaMoveMarkDown { get; set; }

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x06000F2B RID: 3883 RVA: 0x0001240A File Offset: 0x0001060A
		// (set) Token: 0x06000F2C RID: 3884 RVA: 0x00012412 File Offset: 0x00010612
		public int CanPaint { get; set; }

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x06000F2D RID: 3885 RVA: 0x0001241B File Offset: 0x0001061B
		// (set) Token: 0x06000F2E RID: 3886 RVA: 0x00012423 File Offset: 0x00010623
		public int HPRecover { get; set; }

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x06000F2F RID: 3887 RVA: 0x0001242C File Offset: 0x0001062C
		// (set) Token: 0x06000F30 RID: 3888 RVA: 0x00012434 File Offset: 0x00010634
		public int GunDataID { get; set; }

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x06000F31 RID: 3889 RVA: 0x0001243D File Offset: 0x0001063D
		// (set) Token: 0x06000F32 RID: 3890 RVA: 0x00012445 File Offset: 0x00010645
		public int RebirthTime { get; set; }

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x06000F33 RID: 3891 RVA: 0x0001244E File Offset: 0x0001064E
		// (set) Token: 0x06000F34 RID: 3892 RVA: 0x00012456 File Offset: 0x00010656
		public int IconID { get; set; }

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x06000F35 RID: 3893 RVA: 0x0001245F File Offset: 0x0001065F
		// (set) Token: 0x06000F36 RID: 3894 RVA: 0x00012467 File Offset: 0x00010667
		public int IfDropCoin { get; set; }

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x06000F37 RID: 3895 RVA: 0x00012470 File Offset: 0x00010670
		// (set) Token: 0x06000F38 RID: 3896 RVA: 0x00012478 File Offset: 0x00010678
		public int DropCoinMin { get; set; }

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x06000F39 RID: 3897 RVA: 0x00012481 File Offset: 0x00010681
		// (set) Token: 0x06000F3A RID: 3898 RVA: 0x00012489 File Offset: 0x00010689
		public int DropCoinMax { get; set; }

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x06000F3B RID: 3899 RVA: 0x00012492 File Offset: 0x00010692
		// (set) Token: 0x06000F3C RID: 3900 RVA: 0x0001249A File Offset: 0x0001069A
		public int MonsterModel { get; set; }

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x06000F3D RID: 3901 RVA: 0x000124A3 File Offset: 0x000106A3
		// (set) Token: 0x06000F3E RID: 3902 RVA: 0x000124AB File Offset: 0x000106AB
		public string AppendTime { get; set; }

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x06000F3F RID: 3903 RVA: 0x000124B4 File Offset: 0x000106B4
		// (set) Token: 0x06000F40 RID: 3904 RVA: 0x000124BC File Offset: 0x000106BC
		public string ModifyTime { get; set; }

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x06000F41 RID: 3905 RVA: 0x000124C5 File Offset: 0x000106C5
		// (set) Token: 0x06000F42 RID: 3906 RVA: 0x000124CD File Offset: 0x000106CD
		public int Inure { get; set; }

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x06000F43 RID: 3907 RVA: 0x000124D6 File Offset: 0x000106D6
		// (set) Token: 0x06000F44 RID: 3908 RVA: 0x000124DE File Offset: 0x000106DE
		public int Effect { get; set; }
	}
}
