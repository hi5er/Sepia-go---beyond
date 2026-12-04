using System;
using System.Collections.Generic;
using GameClient.Entities;
using Sfs2X.Entities.Data;

namespace GameClient.EntitiesUpdater
{
	// Token: 0x0200021D RID: 541
	public class CharacterHeroUpdater
	{
		// Token: 0x060010B8 RID: 4280 RVA: 0x0004E3FC File Offset: 0x0004C5FC
		public static CharacterHero Convert(ISFSObject obj)
		{
			if (obj == null)
			{
				return null;
			}
			CharacterHero characterHero = new CharacterHero();
			if (obj.ContainsKey("ID"))
			{
				characterHero.ID = obj.GetInt("ID");
			}
			if (obj.ContainsKey("CharacterID"))
			{
				characterHero.CharacterID = obj.GetInt("CharacterID");
			}
			if (obj.ContainsKey("HeroID"))
			{
				characterHero.HeroID = obj.GetInt("HeroID");
			}
			if (obj.ContainsKey("AppendTime"))
			{
				characterHero.AppendTime = obj.GetUtfString("AppendTime");
			}
			if (obj.ContainsKey("ModifyTime"))
			{
				characterHero.ModifyTime = obj.GetUtfString("ModifyTime");
			}
			if (obj.ContainsKey("Inure"))
			{
				characterHero.Inure = obj.GetInt("Inure");
			}
			if (obj.ContainsKey("Effect"))
			{
				characterHero.Effect = obj.GetInt("Effect");
			}
			if (obj.ContainsKey("CharacterHeroEquip"))
			{
				characterHero.CharacterHeroEquipList = CharacterHeroEquipUpdater.Convert(obj.GetSFSArray("CharacterHeroEquip"));
			}
			return characterHero;
		}

		// Token: 0x060010B9 RID: 4281 RVA: 0x0004E528 File Offset: 0x0004C728
		public static List<CharacterHero> Convert(ISFSArray ary)
		{
			if (ary == null)
			{
				return null;
			}
			List<CharacterHero> list = new List<CharacterHero>();
			for (int i = 0; i < ary.Count; i++)
			{
				CharacterHero characterHero = CharacterHeroUpdater.Convert(ary.GetSFSObject(i));
				if (characterHero != null)
				{
					list.Add(characterHero);
				}
			}
			return list;
		}

		// Token: 0x060010BA RID: 4282 RVA: 0x0004E578 File Offset: 0x0004C778
		public static bool Update(CharacterHero model, ISFSObject obj)
		{
			if (model == null || obj == null || model.ID != obj.GetInt("ID"))
			{
				return false;
			}
			bool flag = false;
			if (obj.ContainsKey("ID"))
			{
				flag = true;
				model.ID = obj.GetInt("ID");
			}
			if (obj.ContainsKey("CharacterID"))
			{
				flag = true;
				model.CharacterID = obj.GetInt("CharacterID");
			}
			if (obj.ContainsKey("HeroID"))
			{
				flag = true;
				model.HeroID = obj.GetInt("HeroID");
			}
			if (obj.ContainsKey("AppendTime"))
			{
				flag = true;
				model.AppendTime = obj.GetUtfString("AppendTime");
			}
			if (obj.ContainsKey("ModifyTime"))
			{
				flag = true;
				model.ModifyTime = obj.GetUtfString("ModifyTime");
			}
			if (obj.ContainsKey("Inure"))
			{
				flag = true;
				model.Inure = obj.GetInt("Inure");
			}
			if (obj.ContainsKey("Effect"))
			{
				flag = true;
				model.Effect = obj.GetInt("Effect");
			}
			if (obj.ContainsKey("CharacterHeroEquip"))
			{
				flag = true;
				if (model.CharacterHeroEquipList == null)
				{
					model.CharacterHeroEquipList = new List<CharacterHeroEquip>();
				}
				CharacterHeroEquipUpdater.Update(model.CharacterHeroEquipList, obj.GetSFSArray("CharacterHeroEquip"));
			}
			return flag;
		}

		// Token: 0x060010BB RID: 4283 RVA: 0x0004E6E0 File Offset: 0x0004C8E0
		public static bool Update(List<CharacterHero> list, ISFSObject obj)
		{
			if (list == null || obj == null)
			{
				return false;
			}
			bool flag = false;
			foreach (CharacterHero characterHero in list)
			{
				if (characterHero.ID == obj.GetInt("ID"))
				{
					if (obj.ContainsKey("Inure") && obj.GetInt("Inure") == 0 && obj.ContainsKey("Effect") && obj.GetInt("Effect") == 0)
					{
						list.Remove(characterHero);
						return true;
					}
					flag = true;
					return CharacterHeroUpdater.Update(characterHero, obj);
				}
			}
			if (!flag)
			{
				list.Add(CharacterHeroUpdater.Convert(obj));
				return true;
			}
			return false;
		}

		// Token: 0x060010BC RID: 4284 RVA: 0x0004E7CC File Offset: 0x0004C9CC
		public static bool Update(List<CharacterHero> list, ISFSArray ary)
		{
			if (list == null || ary == null || ary.Count == 0)
			{
				return false;
			}
			bool flag = false;
			for (int i = 0; i < ary.Size(); i++)
			{
				ISFSObject sfsobject = ary.GetSFSObject(i);
				flag = CharacterHeroUpdater.Update(list, sfsobject);
			}
			return flag;
		}
	}
}
