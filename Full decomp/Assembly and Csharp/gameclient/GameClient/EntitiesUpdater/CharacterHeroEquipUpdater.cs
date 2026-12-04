using System;
using System.Collections.Generic;
using GameClient.Entities;
using Sfs2X.Entities.Data;

namespace GameClient.EntitiesUpdater
{
	// Token: 0x0200021C RID: 540
	public class CharacterHeroEquipUpdater
	{
		// Token: 0x060010B2 RID: 4274 RVA: 0x0004E000 File Offset: 0x0004C200
		public static CharacterHeroEquip Convert(ISFSObject obj)
		{
			if (obj == null)
			{
				return null;
			}
			CharacterHeroEquip characterHeroEquip = new CharacterHeroEquip();
			if (obj.ContainsKey("ID"))
			{
				characterHeroEquip.ID = obj.GetInt("ID");
			}
			if (obj.ContainsKey("CharacterHeroID"))
			{
				characterHeroEquip.CharacterHeroID = obj.GetInt("CharacterHeroID");
			}
			if (obj.ContainsKey("EquipID"))
			{
				characterHeroEquip.EquipID = obj.GetInt("EquipID");
			}
			if (obj.ContainsKey("Type"))
			{
				characterHeroEquip.Type = obj.GetInt("Type");
			}
			if (obj.ContainsKey("AppendTime"))
			{
				characterHeroEquip.AppendTime = obj.GetUtfString("AppendTime");
			}
			if (obj.ContainsKey("ModifyTime"))
			{
				characterHeroEquip.ModifyTime = obj.GetUtfString("ModifyTime");
			}
			if (obj.ContainsKey("Inure"))
			{
				characterHeroEquip.Inure = obj.GetInt("Inure");
			}
			if (obj.ContainsKey("Effect"))
			{
				characterHeroEquip.Effect = obj.GetInt("Effect");
			}
			return characterHeroEquip;
		}

		// Token: 0x060010B3 RID: 4275 RVA: 0x0004E124 File Offset: 0x0004C324
		public static List<CharacterHeroEquip> Convert(ISFSArray ary)
		{
			if (ary == null)
			{
				return null;
			}
			List<CharacterHeroEquip> list = new List<CharacterHeroEquip>();
			for (int i = 0; i < ary.Count; i++)
			{
				CharacterHeroEquip characterHeroEquip = CharacterHeroEquipUpdater.Convert(ary.GetSFSObject(i));
				if (characterHeroEquip != null)
				{
					list.Add(characterHeroEquip);
				}
			}
			return list;
		}

		// Token: 0x060010B4 RID: 4276 RVA: 0x0004E174 File Offset: 0x0004C374
		public static bool Update(CharacterHeroEquip model, ISFSObject obj)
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
			if (obj.ContainsKey("CharacterHeroID"))
			{
				flag = true;
				model.CharacterHeroID = obj.GetInt("CharacterHeroID");
			}
			if (obj.ContainsKey("EquipID"))
			{
				flag = true;
				model.EquipID = obj.GetInt("EquipID");
			}
			if (obj.ContainsKey("Type"))
			{
				flag = true;
				model.Type = obj.GetInt("Type");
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
			return flag;
		}

		// Token: 0x060010B5 RID: 4277 RVA: 0x0004E2C0 File Offset: 0x0004C4C0
		public static bool Update(List<CharacterHeroEquip> list, ISFSObject obj)
		{
			if (list == null || obj == null)
			{
				return false;
			}
			bool flag = false;
			foreach (CharacterHeroEquip characterHeroEquip in list)
			{
				if (characterHeroEquip.ID == obj.GetInt("ID"))
				{
					if (obj.ContainsKey("Inure") && obj.GetInt("Inure") == 0 && obj.ContainsKey("Effect") && obj.GetInt("Effect") == 0)
					{
						list.Remove(characterHeroEquip);
						return true;
					}
					flag = true;
					return CharacterHeroEquipUpdater.Update(characterHeroEquip, obj);
				}
			}
			if (!flag)
			{
				list.Add(CharacterHeroEquipUpdater.Convert(obj));
				return true;
			}
			return false;
		}

		// Token: 0x060010B6 RID: 4278 RVA: 0x0004E3AC File Offset: 0x0004C5AC
		public static bool Update(List<CharacterHeroEquip> list, ISFSArray ary)
		{
			if (list == null || ary == null || ary.Count == 0)
			{
				return false;
			}
			bool flag = false;
			for (int i = 0; i < ary.Size(); i++)
			{
				ISFSObject sfsobject = ary.GetSFSObject(i);
				flag = CharacterHeroEquipUpdater.Update(list, sfsobject);
			}
			return flag;
		}
	}
}
