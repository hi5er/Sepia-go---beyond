using System;

namespace GameClient.Entities
{
	// Token: 0x0200020E RID: 526
	public class Shop
	{
		// Token: 0x1700036B RID: 875
		// (get) Token: 0x06000F99 RID: 3993 RVA: 0x0001276D File Offset: 0x0001096D
		// (set) Token: 0x06000F9A RID: 3994 RVA: 0x00012775 File Offset: 0x00010975
		public int ID { get; set; }

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x06000F9B RID: 3995 RVA: 0x0001277E File Offset: 0x0001097E
		// (set) Token: 0x06000F9C RID: 3996 RVA: 0x00012786 File Offset: 0x00010986
		public int ShopType { get; set; }

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x06000F9D RID: 3997 RVA: 0x0001278F File Offset: 0x0001098F
		// (set) Token: 0x06000F9E RID: 3998 RVA: 0x00012797 File Offset: 0x00010997
		public string Name { get; set; }

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x06000F9F RID: 3999 RVA: 0x000127A0 File Offset: 0x000109A0
		// (set) Token: 0x06000FA0 RID: 4000 RVA: 0x000127A8 File Offset: 0x000109A8
		public string Desc { get; set; }

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x06000FA1 RID: 4001 RVA: 0x000127B1 File Offset: 0x000109B1
		// (set) Token: 0x06000FA2 RID: 4002 RVA: 0x000127B9 File Offset: 0x000109B9
		public string Icon { get; set; }

		// Token: 0x17000370 RID: 880
		// (get) Token: 0x06000FA3 RID: 4003 RVA: 0x000127C2 File Offset: 0x000109C2
		// (set) Token: 0x06000FA4 RID: 4004 RVA: 0x000127CA File Offset: 0x000109CA
		public string ItemPara { get; set; }

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x06000FA5 RID: 4005 RVA: 0x000127D3 File Offset: 0x000109D3
		// (set) Token: 0x06000FA6 RID: 4006 RVA: 0x000127DB File Offset: 0x000109DB
		public int ItemType { get; set; }

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x06000FA7 RID: 4007 RVA: 0x000127E4 File Offset: 0x000109E4
		// (set) Token: 0x06000FA8 RID: 4008 RVA: 0x000127EC File Offset: 0x000109EC
		public int Sex { get; set; }

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x06000FA9 RID: 4009 RVA: 0x000127F5 File Offset: 0x000109F5
		// (set) Token: 0x06000FAA RID: 4010 RVA: 0x000127FD File Offset: 0x000109FD
		public string PriceType { get; set; }

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x06000FAB RID: 4011 RVA: 0x00012806 File Offset: 0x00010A06
		// (set) Token: 0x06000FAC RID: 4012 RVA: 0x0001280E File Offset: 0x00010A0E
		public string Date { get; set; }

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x06000FAD RID: 4013 RVA: 0x00012817 File Offset: 0x00010A17
		// (set) Token: 0x06000FAE RID: 4014 RVA: 0x0001281F File Offset: 0x00010A1F
		public string Price { get; set; }

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x06000FAF RID: 4015 RVA: 0x00012828 File Offset: 0x00010A28
		// (set) Token: 0x06000FB0 RID: 4016 RVA: 0x00012830 File Offset: 0x00010A30
		public int Grade { get; set; }

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x06000FB1 RID: 4017 RVA: 0x00012839 File Offset: 0x00010A39
		// (set) Token: 0x06000FB2 RID: 4018 RVA: 0x00012841 File Offset: 0x00010A41
		public int Step { get; set; }

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x06000FB3 RID: 4019 RVA: 0x0001284A File Offset: 0x00010A4A
		// (set) Token: 0x06000FB4 RID: 4020 RVA: 0x00012852 File Offset: 0x00010A52
		public int OnSale { get; set; }

		// Token: 0x17000379 RID: 889
		// (get) Token: 0x06000FB5 RID: 4021 RVA: 0x0001285B File Offset: 0x00010A5B
		// (set) Token: 0x06000FB6 RID: 4022 RVA: 0x00012863 File Offset: 0x00010A63
		public string RegisterDate { get; set; }

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x06000FB7 RID: 4023 RVA: 0x0001286C File Offset: 0x00010A6C
		// (set) Token: 0x06000FB8 RID: 4024 RVA: 0x00012874 File Offset: 0x00010A74
		public string ClosingTime { get; set; }

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x06000FB9 RID: 4025 RVA: 0x0001287D File Offset: 0x00010A7D
		// (set) Token: 0x06000FBA RID: 4026 RVA: 0x00012885 File Offset: 0x00010A85
		public string AppendTime { get; set; }

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x06000FBB RID: 4027 RVA: 0x0001288E File Offset: 0x00010A8E
		// (set) Token: 0x06000FBC RID: 4028 RVA: 0x00012896 File Offset: 0x00010A96
		public string ModifyTime { get; set; }

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x06000FBD RID: 4029 RVA: 0x0001289F File Offset: 0x00010A9F
		// (set) Token: 0x06000FBE RID: 4030 RVA: 0x000128A7 File Offset: 0x00010AA7
		public int Inure { get; set; }

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x06000FBF RID: 4031 RVA: 0x000128B0 File Offset: 0x00010AB0
		// (set) Token: 0x06000FC0 RID: 4032 RVA: 0x000128B8 File Offset: 0x00010AB8
		public int Effect { get; set; }
	}
}
