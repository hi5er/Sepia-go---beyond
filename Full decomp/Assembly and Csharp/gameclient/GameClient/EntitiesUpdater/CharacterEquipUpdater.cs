using System;
using System.Collections.Generic;
using GameClient.Entities;
using Sfs2X.Entities.Data;

namespace GameClient.EntitiesUpdater
{
	// Token: 0x02000218 RID: 536
	public class CharacterEquipUpdater
	{
		// Token: 0x0600109A RID: 4250 RVA: 0x0004CC10 File Offset: 0x0004AE10
		public static CharacterEquip Convert(ISFSObject obj)
		{
			if (obj == null)
			{
				return null;
			}
			CharacterEquip characterEquip = new CharacterEquip();
			if (obj.ContainsKey("ID"))
			{
				characterEquip.ID = obj.GetInt("ID");
			}
			if (obj.ContainsKey("CharacterID"))
			{
				characterEquip.CharacterID = obj.GetInt("CharacterID");
			}
			if (obj.ContainsKey("EquipID"))
			{
				characterEquip.EquipID = obj.GetInt("EquipID");
			}
			if (obj.ContainsKey("Type"))
			{
				characterEquip.Type = obj.GetInt("Type");
			}
			if (obj.ContainsKey("AppendTime"))
			{
				characterEquip.AppendTime = obj.GetUtfString("AppendTime");
			}
			if (obj.ContainsKey("ModifyTime"))
			{
				characterEquip.ModifyTime = obj.GetUtfString("ModifyTime");
			}
			if (obj.ContainsKey("Inure"))
			{
				characterEquip.Inure = obj.GetInt("Inure");
			}
			if (obj.ContainsKey("Effect"))
			{
				characterEquip.Effect = obj.GetInt("Effect");
			}
			return characterEquip;
		}

		// Token: 0x0600109B RID: 4251 RVA: 0x0004CD34 File Offset: 0x0004AF34
		public static List<CharacterEquip> Convert(ISFSArray ary)
		{
			if (ary == null)
			{
				return null;
			}
			List<CharacterEquip> list = new List<CharacterEquip>();
			for (int i = 0; i < ary.Count; i++)
			{
				CharacterEquip characterEquip = CharacterEquipUpdater.Convert(ary.GetSFSObject(i));
				if (characterEquip != null)
				{
					list.Add(characterEquip);
				}
			}
			return list;
		}

		// Token: 0x0600109C RID: 4252 RVA: 0x0004CD84 File Offset: 0x0004AF84
		public static bool Update(CharacterEquip model, ISFSObject obj)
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

		// Token: 0x0600109D RID: 4253 RVA: 0x0004CED0 File Offset: 0x0004B0D0
		public static bool Update(List<CharacterEquip> list, ISFSObject obj)
		{
			if (list == null || obj == null)
			{
				return false;
			}
			bool flag = false;
			foreach (CharacterEquip characterEquip in list)
			{
				if (characterEquip.ID == obj.GetInt("ID"))
				{
					if (obj.ContainsKey("Inure") && obj.GetInt("Inure") == 0 && obj.ContainsKey("Effect") && obj.GetInt("Effect") == 0)
					{
						list.Remove(characterEquip);
						return true;
					}
					flag = true;
					return CharacterEquipUpdater.Update(characterEquip, obj);
				}
			}
			if (!flag)
			{
				list.Add(CharacterEquipUpdater.Convert(obj));
				return true;
			}
			return false;
		}

		// Token: 0x0600109E RID: 4254 RVA: 0x0004CFBC File Offset: 0x0004B1BC
		public static bool Update(List<CharacterEquip> list, ISFSArray ary)
		{
			if (list == null || ary == null || ary.Count == 0)
			{
				return false;
			}
			bool flag = false;
			for (int i = 0; i < ary.Size(); i++)
			{
				ISFSObject sfsobject = ary.GetSFSObject(i);
				flag = CharacterEquipUpdater.Update(list, sfsobject);
			}
			return flag;
		}
	}
}
