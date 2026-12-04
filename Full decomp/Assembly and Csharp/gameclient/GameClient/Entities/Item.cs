using System;

namespace GameClient.Entities
{
	// Token: 0x02000200 RID: 512
	public class Item
	{
		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x06000E47 RID: 3655 RVA: 0x00011CAB File Offset: 0x0000FEAB
		// (set) Token: 0x06000E48 RID: 3656 RVA: 0x00011CB3 File Offset: 0x0000FEB3
		public int ID { get; set; }

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x06000E49 RID: 3657 RVA: 0x00011CBC File Offset: 0x0000FEBC
		// (set) Token: 0x06000E4A RID: 3658 RVA: 0x00011CC4 File Offset: 0x0000FEC4
		public string Name { get; set; }

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x06000E4B RID: 3659 RVA: 0x00011CCD File Offset: 0x0000FECD
		// (set) Token: 0x06000E4C RID: 3660 RVA: 0x00011CD5 File Offset: 0x0000FED5
		public string Desc { get; set; }

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x06000E4D RID: 3661 RVA: 0x00011CDE File Offset: 0x0000FEDE
		// (set) Token: 0x06000E4E RID: 3662 RVA: 0x00011CE6 File Offset: 0x0000FEE6
		public int Model { get; set; }

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x06000E4F RID: 3663 RVA: 0x00011CEF File Offset: 0x0000FEEF
		// (set) Token: 0x06000E50 RID: 3664 RVA: 0x00011CF7 File Offset: 0x0000FEF7
		public int Icon { get; set; }

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x06000E51 RID: 3665 RVA: 0x00011D00 File Offset: 0x0000FF00
		// (set) Token: 0x06000E52 RID: 3666 RVA: 0x00011D08 File Offset: 0x0000FF08
		public int Level { get; set; }

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x06000E53 RID: 3667 RVA: 0x00011D11 File Offset: 0x0000FF11
		// (set) Token: 0x06000E54 RID: 3668 RVA: 0x00011D19 File Offset: 0x0000FF19
		public int Color { get; set; }

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x06000E55 RID: 3669 RVA: 0x00011D22 File Offset: 0x0000FF22
		// (set) Token: 0x06000E56 RID: 3670 RVA: 0x00011D2A File Offset: 0x0000FF2A
		public int ArmsType { get; set; }

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x06000E57 RID: 3671 RVA: 0x00011D33 File Offset: 0x0000FF33
		// (set) Token: 0x06000E58 RID: 3672 RVA: 0x00011D3B File Offset: 0x0000FF3B
		public int Type { get; set; }

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x06000E59 RID: 3673 RVA: 0x00011D44 File Offset: 0x0000FF44
		// (set) Token: 0x06000E5A RID: 3674 RVA: 0x00011D4C File Offset: 0x0000FF4C
		public int HatType { get; set; }

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x06000E5B RID: 3675 RVA: 0x00011D55 File Offset: 0x0000FF55
		// (set) Token: 0x06000E5C RID: 3676 RVA: 0x00011D5D File Offset: 0x0000FF5D
		public int sex { get; set; }

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x06000E5D RID: 3677 RVA: 0x00011D66 File Offset: 0x0000FF66
		// (set) Token: 0x06000E5E RID: 3678 RVA: 0x00011D6E File Offset: 0x0000FF6E
		public float Speed1 { get; set; }

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x06000E5F RID: 3679 RVA: 0x00011D77 File Offset: 0x0000FF77
		// (set) Token: 0x06000E60 RID: 3680 RVA: 0x00011D7F File Offset: 0x0000FF7F
		public float Speed2 { get; set; }

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x06000E61 RID: 3681 RVA: 0x00011D88 File Offset: 0x0000FF88
		// (set) Token: 0x06000E62 RID: 3682 RVA: 0x00011D90 File Offset: 0x0000FF90
		public int AttackSpeed { get; set; }

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x06000E63 RID: 3683 RVA: 0x00011D99 File Offset: 0x0000FF99
		// (set) Token: 0x06000E64 RID: 3684 RVA: 0x00011DA1 File Offset: 0x0000FFA1
		public int InkConsumption { get; set; }

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x06000E65 RID: 3685 RVA: 0x00011DAA File Offset: 0x0000FFAA
		// (set) Token: 0x06000E66 RID: 3686 RVA: 0x00011DB2 File Offset: 0x0000FFB2
		public int CoatingArea { get; set; }

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x06000E67 RID: 3687 RVA: 0x00011DBB File Offset: 0x0000FFBB
		// (set) Token: 0x06000E68 RID: 3688 RVA: 0x00011DC3 File Offset: 0x0000FFC3
		public int WeaponType { get; set; }

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x06000E69 RID: 3689 RVA: 0x00011DCC File Offset: 0x0000FFCC
		// (set) Token: 0x06000E6A RID: 3690 RVA: 0x00011DD4 File Offset: 0x0000FFD4
		public int FuncNo { get; set; }

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x06000E6B RID: 3691 RVA: 0x00011DDD File Offset: 0x0000FFDD
		// (set) Token: 0x06000E6C RID: 3692 RVA: 0x00011DE5 File Offset: 0x0000FFE5
		public int FuncParam { get; set; }

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06000E6D RID: 3693 RVA: 0x00011DEE File Offset: 0x0000FFEE
		// (set) Token: 0x06000E6E RID: 3694 RVA: 0x00011DF6 File Offset: 0x0000FFF6
		public int FuncID { get; set; }

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06000E6F RID: 3695 RVA: 0x00011DFF File Offset: 0x0000FFFF
		// (set) Token: 0x06000E70 RID: 3696 RVA: 0x00011E07 File Offset: 0x00010007
		public int SkillID1 { get; set; }

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06000E71 RID: 3697 RVA: 0x00011E10 File Offset: 0x00010010
		// (set) Token: 0x06000E72 RID: 3698 RVA: 0x00011E18 File Offset: 0x00010018
		public int SkillID2 { get; set; }

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06000E73 RID: 3699 RVA: 0x00011E21 File Offset: 0x00010021
		// (set) Token: 0x06000E74 RID: 3700 RVA: 0x00011E29 File Offset: 0x00010029
		public int SkillID3 { get; set; }

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x06000E75 RID: 3701 RVA: 0x00011E32 File Offset: 0x00010032
		// (set) Token: 0x06000E76 RID: 3702 RVA: 0x00011E3A File Offset: 0x0001003A
		public int SkillID4 { get; set; }

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x06000E77 RID: 3703 RVA: 0x00011E43 File Offset: 0x00010043
		// (set) Token: 0x06000E78 RID: 3704 RVA: 0x00011E4B File Offset: 0x0001004B
		public string AppendTime { get; set; }

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x06000E79 RID: 3705 RVA: 0x00011E54 File Offset: 0x00010054
		// (set) Token: 0x06000E7A RID: 3706 RVA: 0x00011E5C File Offset: 0x0001005C
		public string ModifyTime { get; set; }

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06000E7B RID: 3707 RVA: 0x00011E65 File Offset: 0x00010065
		// (set) Token: 0x06000E7C RID: 3708 RVA: 0x00011E6D File Offset: 0x0001006D
		public int Inure { get; set; }

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06000E7D RID: 3709 RVA: 0x00011E76 File Offset: 0x00010076
		// (set) Token: 0x06000E7E RID: 3710 RVA: 0x00011E7E File Offset: 0x0001007E
		public int Effect { get; set; }
	}
}
