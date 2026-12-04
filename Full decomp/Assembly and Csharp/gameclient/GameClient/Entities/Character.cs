using System;
using System.Collections.Generic;

namespace GameClient.Entities
{
	// Token: 0x020001E9 RID: 489
	public class Character
	{
		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x06000C0F RID: 3087 RVA: 0x00010A8A File Offset: 0x0000EC8A
		// (set) Token: 0x06000C10 RID: 3088 RVA: 0x00010A92 File Offset: 0x0000EC92
		public int ID { get; set; }

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06000C11 RID: 3089 RVA: 0x00010A9B File Offset: 0x0000EC9B
		// (set) Token: 0x06000C12 RID: 3090 RVA: 0x00010AA3 File Offset: 0x0000ECA3
		public int GameUserID { get; set; }

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x06000C13 RID: 3091 RVA: 0x00010AAC File Offset: 0x0000ECAC
		// (set) Token: 0x06000C14 RID: 3092 RVA: 0x00010AB4 File Offset: 0x0000ECB4
		public string ServerFlag { get; set; }

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x06000C15 RID: 3093 RVA: 0x00010ABD File Offset: 0x0000ECBD
		// (set) Token: 0x06000C16 RID: 3094 RVA: 0x00010AC5 File Offset: 0x0000ECC5
		public string OtherServerKey { get; set; }

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x06000C17 RID: 3095 RVA: 0x00010ACE File Offset: 0x0000ECCE
		// (set) Token: 0x06000C18 RID: 3096 RVA: 0x00010AD6 File Offset: 0x0000ECD6
		public string Name { get; set; }

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x06000C19 RID: 3097 RVA: 0x00010ADF File Offset: 0x0000ECDF
		// (set) Token: 0x06000C1A RID: 3098 RVA: 0x00010AE7 File Offset: 0x0000ECE7
		public int Sex { get; set; }

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x06000C1B RID: 3099 RVA: 0x00010AF0 File Offset: 0x0000ECF0
		// (set) Token: 0x06000C1C RID: 3100 RVA: 0x00010AF8 File Offset: 0x0000ECF8
		public int CharacterColor { get; set; }

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000C1D RID: 3101 RVA: 0x00010B01 File Offset: 0x0000ED01
		// (set) Token: 0x06000C1E RID: 3102 RVA: 0x00010B09 File Offset: 0x0000ED09
		public int EyesColor { get; set; }

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06000C1F RID: 3103 RVA: 0x00010B12 File Offset: 0x0000ED12
		// (set) Token: 0x06000C20 RID: 3104 RVA: 0x00010B1A File Offset: 0x0000ED1A
		public string HeadPic { get; set; }

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06000C21 RID: 3105 RVA: 0x00010B23 File Offset: 0x0000ED23
		// (set) Token: 0x06000C22 RID: 3106 RVA: 0x00010B2B File Offset: 0x0000ED2B
		public int Grade { get; set; }

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06000C23 RID: 3107 RVA: 0x00010B34 File Offset: 0x0000ED34
		// (set) Token: 0x06000C24 RID: 3108 RVA: 0x00010B3C File Offset: 0x0000ED3C
		public int Step { get; set; }

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06000C25 RID: 3109 RVA: 0x00010B45 File Offset: 0x0000ED45
		// (set) Token: 0x06000C26 RID: 3110 RVA: 0x00010B4D File Offset: 0x0000ED4D
		public int Func { get; set; }

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000C27 RID: 3111 RVA: 0x00010B56 File Offset: 0x0000ED56
		// (set) Token: 0x06000C28 RID: 3112 RVA: 0x00010B5E File Offset: 0x0000ED5E
		public int UpStep { get; set; }

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x06000C29 RID: 3113 RVA: 0x00010B67 File Offset: 0x0000ED67
		// (set) Token: 0x06000C2A RID: 3114 RVA: 0x00010B6F File Offset: 0x0000ED6F
		public int HiddenPoints { get; set; }

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x06000C2B RID: 3115 RVA: 0x00010B78 File Offset: 0x0000ED78
		// (set) Token: 0x06000C2C RID: 3116 RVA: 0x00010B80 File Offset: 0x0000ED80
		public int Exp { get; set; }

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06000C2D RID: 3117 RVA: 0x00010B89 File Offset: 0x0000ED89
		// (set) Token: 0x06000C2E RID: 3118 RVA: 0x00010B91 File Offset: 0x0000ED91
		public int StepExp { get; set; }

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x06000C2F RID: 3119 RVA: 0x00010B9A File Offset: 0x0000ED9A
		// (set) Token: 0x06000C30 RID: 3120 RVA: 0x00010BA2 File Offset: 0x0000EDA2
		public int UpExp { get; set; }

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x06000C31 RID: 3121 RVA: 0x00010BAB File Offset: 0x0000EDAB
		// (set) Token: 0x06000C32 RID: 3122 RVA: 0x00010BB3 File Offset: 0x0000EDB3
		public int Money { get; set; }

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x06000C33 RID: 3123 RVA: 0x00010BBC File Offset: 0x0000EDBC
		// (set) Token: 0x06000C34 RID: 3124 RVA: 0x00010BC4 File Offset: 0x0000EDC4
		public int GameGold { get; set; }

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06000C35 RID: 3125 RVA: 0x00010BCD File Offset: 0x0000EDCD
		// (set) Token: 0x06000C36 RID: 3126 RVA: 0x00010BD5 File Offset: 0x0000EDD5
		public int TotalGameGold { get; set; }

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06000C37 RID: 3127 RVA: 0x00010BDE File Offset: 0x0000EDDE
		// (set) Token: 0x06000C38 RID: 3128 RVA: 0x00010BE6 File Offset: 0x0000EDE6
		public int TotalPay { get; set; }

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x06000C39 RID: 3129 RVA: 0x00010BEF File Offset: 0x0000EDEF
		// (set) Token: 0x06000C3A RID: 3130 RVA: 0x00010BF7 File Offset: 0x0000EDF7
		public int TotalPayGold { get; set; }

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x06000C3B RID: 3131 RVA: 0x00010C00 File Offset: 0x0000EE00
		// (set) Token: 0x06000C3C RID: 3132 RVA: 0x00010C08 File Offset: 0x0000EE08
		public string VipDeadline { get; set; }

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06000C3D RID: 3133 RVA: 0x00010C11 File Offset: 0x0000EE11
		// (set) Token: 0x06000C3E RID: 3134 RVA: 0x00010C19 File Offset: 0x0000EE19
		public int VipGrade { get; set; }

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06000C3F RID: 3135 RVA: 0x00010C22 File Offset: 0x0000EE22
		// (set) Token: 0x06000C40 RID: 3136 RVA: 0x00010C2A File Offset: 0x0000EE2A
		public string LoginTime { get; set; }

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06000C41 RID: 3137 RVA: 0x00010C33 File Offset: 0x0000EE33
		// (set) Token: 0x06000C42 RID: 3138 RVA: 0x00010C3B File Offset: 0x0000EE3B
		public string OffTime { get; set; }

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x06000C43 RID: 3139 RVA: 0x00010C44 File Offset: 0x0000EE44
		// (set) Token: 0x06000C44 RID: 3140 RVA: 0x00010C4C File Offset: 0x0000EE4C
		public int Status { get; set; }

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x06000C45 RID: 3141 RVA: 0x00010C55 File Offset: 0x0000EE55
		// (set) Token: 0x06000C46 RID: 3142 RVA: 0x00010C5D File Offset: 0x0000EE5D
		public string AppendTime { get; set; }

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x06000C47 RID: 3143 RVA: 0x00010C66 File Offset: 0x0000EE66
		// (set) Token: 0x06000C48 RID: 3144 RVA: 0x00010C6E File Offset: 0x0000EE6E
		public string ModifyTime { get; set; }

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x06000C49 RID: 3145 RVA: 0x00010C77 File Offset: 0x0000EE77
		// (set) Token: 0x06000C4A RID: 3146 RVA: 0x00010C7F File Offset: 0x0000EE7F
		public int Inure { get; set; }

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06000C4B RID: 3147 RVA: 0x00010C88 File Offset: 0x0000EE88
		// (set) Token: 0x06000C4C RID: 3148 RVA: 0x00010C90 File Offset: 0x0000EE90
		public int Effect { get; set; }

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x06000C4D RID: 3149 RVA: 0x00010C99 File Offset: 0x0000EE99
		// (set) Token: 0x06000C4E RID: 3150 RVA: 0x00010CA1 File Offset: 0x0000EEA1
		public List<CharacterItem> CharacterItemList { get; set; }

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000C4F RID: 3151 RVA: 0x00010CAA File Offset: 0x0000EEAA
		// (set) Token: 0x06000C50 RID: 3152 RVA: 0x00010CB2 File Offset: 0x0000EEB2
		public List<CharacterFriend> CharacterFriendList { get; set; }

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x06000C51 RID: 3153 RVA: 0x00010CBB File Offset: 0x0000EEBB
		// (set) Token: 0x06000C52 RID: 3154 RVA: 0x00010CC3 File Offset: 0x0000EEC3
		public List<CharacterEvent> CharacterEventList { get; set; }

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x06000C53 RID: 3155 RVA: 0x00010CCC File Offset: 0x0000EECC
		// (set) Token: 0x06000C54 RID: 3156 RVA: 0x00010CD4 File Offset: 0x0000EED4
		public List<CharacterEquip> CharacterEquipList { get; set; }

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x06000C55 RID: 3157 RVA: 0x00010CDD File Offset: 0x0000EEDD
		// (set) Token: 0x06000C56 RID: 3158 RVA: 0x00010CE5 File Offset: 0x0000EEE5
		public List<CharacterFuben> CharacterFubenList { get; set; }

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06000C57 RID: 3159 RVA: 0x00010CEE File Offset: 0x0000EEEE
		// (set) Token: 0x06000C58 RID: 3160 RVA: 0x00010CF6 File Offset: 0x0000EEF6
		public List<CharacterMail> CharacterMailList { get; set; }

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06000C59 RID: 3161 RVA: 0x00010CFF File Offset: 0x0000EEFF
		// (set) Token: 0x06000C5A RID: 3162 RVA: 0x00010D07 File Offset: 0x0000EF07
		public List<CharacterProperty> CharacterPropertyList { get; set; }

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06000C5B RID: 3163 RVA: 0x00010D10 File Offset: 0x0000EF10
		// (set) Token: 0x06000C5C RID: 3164 RVA: 0x00010D18 File Offset: 0x0000EF18
		public List<CharacterTask> CharacterTaskList { get; set; }

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x06000C5D RID: 3165 RVA: 0x00010D21 File Offset: 0x0000EF21
		// (set) Token: 0x06000C5E RID: 3166 RVA: 0x00010D29 File Offset: 0x0000EF29
		public List<CharacterAchieve> CharacterAchieveList { get; set; }

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000C5F RID: 3167 RVA: 0x00010D32 File Offset: 0x0000EF32
		// (set) Token: 0x06000C60 RID: 3168 RVA: 0x00010D3A File Offset: 0x0000EF3A
		public List<CharacterTitle> CharacterTitleList { get; set; }

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06000C61 RID: 3169 RVA: 0x00010D43 File Offset: 0x0000EF43
		// (set) Token: 0x06000C62 RID: 3170 RVA: 0x00010D4B File Offset: 0x0000EF4B
		public List<CharacterAchieveRecord> CharacterAchieveRecordList { get; set; }
	}
}
