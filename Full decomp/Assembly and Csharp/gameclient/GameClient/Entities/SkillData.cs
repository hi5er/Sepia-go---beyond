using System;

namespace GameClient.Entities
{
	// Token: 0x02000210 RID: 528
	public class SkillData
	{
		// Token: 0x17000398 RID: 920
		// (get) Token: 0x06000FF5 RID: 4085 RVA: 0x00012A6A File Offset: 0x00010C6A
		// (set) Token: 0x06000FF6 RID: 4086 RVA: 0x00012A72 File Offset: 0x00010C72
		public int ID { get; set; }

		// Token: 0x17000399 RID: 921
		// (get) Token: 0x06000FF7 RID: 4087 RVA: 0x00012A7B File Offset: 0x00010C7B
		// (set) Token: 0x06000FF8 RID: 4088 RVA: 0x00012A83 File Offset: 0x00010C83
		public string Name { get; set; }

		// Token: 0x1700039A RID: 922
		// (get) Token: 0x06000FF9 RID: 4089 RVA: 0x00012A8C File Offset: 0x00010C8C
		// (set) Token: 0x06000FFA RID: 4090 RVA: 0x00012A94 File Offset: 0x00010C94
		public string Desc { get; set; }

		// Token: 0x1700039B RID: 923
		// (get) Token: 0x06000FFB RID: 4091 RVA: 0x00012A9D File Offset: 0x00010C9D
		// (set) Token: 0x06000FFC RID: 4092 RVA: 0x00012AA5 File Offset: 0x00010CA5
		public int SkillEnum { get; set; }

		// Token: 0x1700039C RID: 924
		// (get) Token: 0x06000FFD RID: 4093 RVA: 0x00012AAE File Offset: 0x00010CAE
		// (set) Token: 0x06000FFE RID: 4094 RVA: 0x00012AB6 File Offset: 0x00010CB6
		public int SkillType { get; set; }

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x06000FFF RID: 4095 RVA: 0x00012ABF File Offset: 0x00010CBF
		// (set) Token: 0x06001000 RID: 4096 RVA: 0x00012AC7 File Offset: 0x00010CC7
		public int CostType { get; set; }

		// Token: 0x1700039E RID: 926
		// (get) Token: 0x06001001 RID: 4097 RVA: 0x00012AD0 File Offset: 0x00010CD0
		// (set) Token: 0x06001002 RID: 4098 RVA: 0x00012AD8 File Offset: 0x00010CD8
		public float CostNum { get; set; }

		// Token: 0x1700039F RID: 927
		// (get) Token: 0x06001003 RID: 4099 RVA: 0x00012AE1 File Offset: 0x00010CE1
		// (set) Token: 0x06001004 RID: 4100 RVA: 0x00012AE9 File Offset: 0x00010CE9
		public float CostTime { get; set; }

		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x06001005 RID: 4101 RVA: 0x00012AF2 File Offset: 0x00010CF2
		// (set) Token: 0x06001006 RID: 4102 RVA: 0x00012AFA File Offset: 0x00010CFA
		public float KeepTime { get; set; }

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x06001007 RID: 4103 RVA: 0x00012B03 File Offset: 0x00010D03
		// (set) Token: 0x06001008 RID: 4104 RVA: 0x00012B0B File Offset: 0x00010D0B
		public float EffectTime { get; set; }

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x06001009 RID: 4105 RVA: 0x00012B14 File Offset: 0x00010D14
		// (set) Token: 0x0600100A RID: 4106 RVA: 0x00012B1C File Offset: 0x00010D1C
		public int BuffID { get; set; }

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x0600100B RID: 4107 RVA: 0x00012B25 File Offset: 0x00010D25
		// (set) Token: 0x0600100C RID: 4108 RVA: 0x00012B2D File Offset: 0x00010D2D
		public float RollDamage { get; set; }

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x0600100D RID: 4109 RVA: 0x00012B36 File Offset: 0x00010D36
		// (set) Token: 0x0600100E RID: 4110 RVA: 0x00012B3E File Offset: 0x00010D3E
		public int RangeL { get; set; }

		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x0600100F RID: 4111 RVA: 0x00012B47 File Offset: 0x00010D47
		// (set) Token: 0x06001010 RID: 4112 RVA: 0x00012B4F File Offset: 0x00010D4F
		public int RangeW { get; set; }

		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x06001011 RID: 4113 RVA: 0x00012B58 File Offset: 0x00010D58
		// (set) Token: 0x06001012 RID: 4114 RVA: 0x00012B60 File Offset: 0x00010D60
		public int RangeH { get; set; }

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x06001013 RID: 4115 RVA: 0x00012B69 File Offset: 0x00010D69
		// (set) Token: 0x06001014 RID: 4116 RVA: 0x00012B71 File Offset: 0x00010D71
		public int FloatType { get; set; }

		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x06001015 RID: 4117 RVA: 0x00012B7A File Offset: 0x00010D7A
		// (set) Token: 0x06001016 RID: 4118 RVA: 0x00012B82 File Offset: 0x00010D82
		public string FloatRang { get; set; }

		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x06001017 RID: 4119 RVA: 0x00012B8B File Offset: 0x00010D8B
		// (set) Token: 0x06001018 RID: 4120 RVA: 0x00012B93 File Offset: 0x00010D93
		public int SkillIcon { get; set; }

		// Token: 0x170003AA RID: 938
		// (get) Token: 0x06001019 RID: 4121 RVA: 0x00012B9C File Offset: 0x00010D9C
		// (set) Token: 0x0600101A RID: 4122 RVA: 0x00012BA4 File Offset: 0x00010DA4
		public int SkillEffect1 { get; set; }

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x0600101B RID: 4123 RVA: 0x00012BAD File Offset: 0x00010DAD
		// (set) Token: 0x0600101C RID: 4124 RVA: 0x00012BB5 File Offset: 0x00010DB5
		public int SkillEffect2 { get; set; }

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x0600101D RID: 4125 RVA: 0x00012BBE File Offset: 0x00010DBE
		// (set) Token: 0x0600101E RID: 4126 RVA: 0x00012BC6 File Offset: 0x00010DC6
		public int SkillEffect3 { get; set; }

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x0600101F RID: 4127 RVA: 0x00012BCF File Offset: 0x00010DCF
		// (set) Token: 0x06001020 RID: 4128 RVA: 0x00012BD7 File Offset: 0x00010DD7
		public string AppendTime { get; set; }

		// Token: 0x170003AE RID: 942
		// (get) Token: 0x06001021 RID: 4129 RVA: 0x00012BE0 File Offset: 0x00010DE0
		// (set) Token: 0x06001022 RID: 4130 RVA: 0x00012BE8 File Offset: 0x00010DE8
		public string ModifyTime { get; set; }

		// Token: 0x170003AF RID: 943
		// (get) Token: 0x06001023 RID: 4131 RVA: 0x00012BF1 File Offset: 0x00010DF1
		// (set) Token: 0x06001024 RID: 4132 RVA: 0x00012BF9 File Offset: 0x00010DF9
		public int Inure { get; set; }

		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x06001025 RID: 4133 RVA: 0x00012C02 File Offset: 0x00010E02
		// (set) Token: 0x06001026 RID: 4134 RVA: 0x00012C0A File Offset: 0x00010E0A
		public int Effect { get; set; }
	}
}
