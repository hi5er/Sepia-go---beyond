using System;
using System.Collections.Generic;
using GameClient.Entities;
using Sfs2X.Entities.Data;

namespace GameClient.EntitiesUpdater
{
	// Token: 0x02000225 RID: 549
	public class ItemUpdater
	{
		// Token: 0x060010E8 RID: 4328 RVA: 0x000512B0 File Offset: 0x0004F4B0
		public static Item Convert(ISFSObject obj)
		{
			if (obj == null)
			{
				return null;
			}
			Item item = new Item();
			if (obj.ContainsKey("ID"))
			{
				item.ID = obj.GetInt("ID");
			}
			if (obj.ContainsKey("Name"))
			{
				item.Name = obj.GetUtfString("Name");
			}
			if (obj.ContainsKey("Desc"))
			{
				item.Desc = obj.GetUtfString("Desc");
			}
			if (obj.ContainsKey("Model"))
			{
				item.Model = obj.GetInt("Model");
			}
			if (obj.ContainsKey("Icon"))
			{
				item.Icon = obj.GetInt("Icon");
			}
			if (obj.ContainsKey("Level"))
			{
				item.Level = obj.GetInt("Level");
			}
			if (obj.ContainsKey("Color"))
			{
				item.Color = obj.GetInt("Color");
			}
			if (obj.ContainsKey("ArmsType"))
			{
				item.ArmsType = obj.GetInt("ArmsType");
			}
			if (obj.ContainsKey("Type"))
			{
				item.Type = obj.GetInt("Type");
			}
			if (obj.ContainsKey("HatType"))
			{
				item.HatType = obj.GetInt("HatType");
			}
			if (obj.ContainsKey("sex"))
			{
				item.sex = obj.GetInt("sex");
			}
			if (obj.ContainsKey("Speed1"))
			{
				item.Speed1 = obj.GetFloat("Speed1");
			}
			if (obj.ContainsKey("Speed2"))
			{
				item.Speed2 = obj.GetFloat("Speed2");
			}
			if (obj.ContainsKey("AttackSpeed"))
			{
				item.AttackSpeed = obj.GetInt("AttackSpeed");
			}
			if (obj.ContainsKey("InkConsumption"))
			{
				item.InkConsumption = obj.GetInt("InkConsumption");
			}
			if (obj.ContainsKey("CoatingArea"))
			{
				item.CoatingArea = obj.GetInt("CoatingArea");
			}
			if (obj.ContainsKey("WeaponType"))
			{
				item.WeaponType = obj.GetInt("WeaponType");
			}
			if (obj.ContainsKey("FuncNo"))
			{
				item.FuncNo = obj.GetInt("FuncNo");
			}
			if (obj.ContainsKey("FuncParam"))
			{
				item.FuncParam = obj.GetInt("FuncParam");
			}
			if (obj.ContainsKey("FuncID"))
			{
				item.FuncID = obj.GetInt("FuncID");
			}
			if (obj.ContainsKey("SkillID1"))
			{
				item.SkillID1 = obj.GetInt("SkillID1");
			}
			if (obj.ContainsKey("SkillID2"))
			{
				item.SkillID2 = obj.GetInt("SkillID2");
			}
			if (obj.ContainsKey("SkillID3"))
			{
				item.SkillID3 = obj.GetInt("SkillID3");
			}
			if (obj.ContainsKey("SkillID4"))
			{
				item.SkillID4 = obj.GetInt("SkillID4");
			}
			if (obj.ContainsKey("AppendTime"))
			{
				item.AppendTime = obj.GetUtfString("AppendTime");
			}
			if (obj.ContainsKey("ModifyTime"))
			{
				item.ModifyTime = obj.GetUtfString("ModifyTime");
			}
			if (obj.ContainsKey("Inure"))
			{
				item.Inure = obj.GetInt("Inure");
			}
			if (obj.ContainsKey("Effect"))
			{
				item.Effect = obj.GetInt("Effect");
			}
			return item;
		}

		// Token: 0x060010E9 RID: 4329 RVA: 0x00051668 File Offset: 0x0004F868
		public static List<Item> Convert(ISFSArray ary)
		{
			if (ary == null)
			{
				return null;
			}
			List<Item> list = new List<Item>();
			for (int i = 0; i < ary.Count; i++)
			{
				Item item = ItemUpdater.Convert(ary.GetSFSObject(i));
				if (item != null)
				{
					list.Add(item);
				}
			}
			return list;
		}

		// Token: 0x060010EA RID: 4330 RVA: 0x000516B8 File Offset: 0x0004F8B8
		public static bool Update(Item model, ISFSObject obj)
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
			if (obj.ContainsKey("Name"))
			{
				flag = true;
				model.Name = obj.GetUtfString("Name");
			}
			if (obj.ContainsKey("Desc"))
			{
				flag = true;
				model.Desc = obj.GetUtfString("Desc");
			}
			if (obj.ContainsKey("Model"))
			{
				flag = true;
				model.Model = obj.GetInt("Model");
			}
			if (obj.ContainsKey("Icon"))
			{
				flag = true;
				model.Icon = obj.GetInt("Icon");
			}
			if (obj.ContainsKey("Level"))
			{
				flag = true;
				model.Level = obj.GetInt("Level");
			}
			if (obj.ContainsKey("Color"))
			{
				flag = true;
				model.Color = obj.GetInt("Color");
			}
			if (obj.ContainsKey("ArmsType"))
			{
				flag = true;
				model.ArmsType = obj.GetInt("ArmsType");
			}
			if (obj.ContainsKey("Type"))
			{
				flag = true;
				model.Type = obj.GetInt("Type");
			}
			if (obj.ContainsKey("HatType"))
			{
				flag = true;
				model.HatType = obj.GetInt("HatType");
			}
			if (obj.ContainsKey("sex"))
			{
				flag = true;
				model.sex = obj.GetInt("sex");
			}
			if (obj.ContainsKey("Speed1"))
			{
				flag = true;
				model.Speed1 = obj.GetFloat("Speed1");
			}
			if (obj.ContainsKey("Speed2"))
			{
				flag = true;
				model.Speed2 = obj.GetFloat("Speed2");
			}
			if (obj.ContainsKey("AttackSpeed"))
			{
				flag = true;
				model.AttackSpeed = obj.GetInt("AttackSpeed");
			}
			if (obj.ContainsKey("InkConsumption"))
			{
				flag = true;
				model.InkConsumption = obj.GetInt("InkConsumption");
			}
			if (obj.ContainsKey("CoatingArea"))
			{
				flag = true;
				model.CoatingArea = obj.GetInt("CoatingArea");
			}
			if (obj.ContainsKey("WeaponType"))
			{
				flag = true;
				model.WeaponType = obj.GetInt("WeaponType");
			}
			if (obj.ContainsKey("FuncNo"))
			{
				flag = true;
				model.FuncNo = obj.GetInt("FuncNo");
			}
			if (obj.ContainsKey("FuncParam"))
			{
				flag = true;
				model.FuncParam = obj.GetInt("FuncParam");
			}
			if (obj.ContainsKey("FuncID"))
			{
				flag = true;
				model.FuncID = obj.GetInt("FuncID");
			}
			if (obj.ContainsKey("SkillID1"))
			{
				flag = true;
				model.SkillID1 = obj.GetInt("SkillID1");
			}
			if (obj.ContainsKey("SkillID2"))
			{
				flag = true;
				model.SkillID2 = obj.GetInt("SkillID2");
			}
			if (obj.ContainsKey("SkillID3"))
			{
				flag = true;
				model.SkillID3 = obj.GetInt("SkillID3");
			}
			if (obj.ContainsKey("SkillID4"))
			{
				flag = true;
				model.SkillID4 = obj.GetInt("SkillID4");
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

		// Token: 0x060010EB RID: 4331 RVA: 0x00051AC0 File Offset: 0x0004FCC0
		public static bool Update(List<Item> list, ISFSObject obj)
		{
			if (list == null || obj == null)
			{
				return false;
			}
			bool flag = false;
			foreach (Item item in list)
			{
				if (item.ID == obj.GetInt("ID"))
				{
					if (obj.ContainsKey("Inure") && obj.GetInt("Inure") == 0 && obj.ContainsKey("Effect") && obj.GetInt("Effect") == 0)
					{
						list.Remove(item);
						return true;
					}
					flag = true;
					return ItemUpdater.Update(item, obj);
				}
			}
			if (!flag)
			{
				list.Add(ItemUpdater.Convert(obj));
				return true;
			}
			return false;
		}

		// Token: 0x060010EC RID: 4332 RVA: 0x00051BAC File Offset: 0x0004FDAC
		public static bool Update(List<Item> list, ISFSArray ary)
		{
			if (list == null || ary == null || ary.Count == 0)
			{
				return false;
			}
			bool flag = false;
			for (int i = 0; i < ary.Size(); i++)
			{
				ISFSObject sfsobject = ary.GetSFSObject(i);
				flag = ItemUpdater.Update(list, sfsobject);
			}
			return flag;
		}
	}
}
