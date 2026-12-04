using System;
using System.Collections.Generic;
using GameClient.Entities;
using Sfs2X.Entities.Data;

namespace GameClient.EntitiesUpdater
{
	// Token: 0x0200021E RID: 542
	public class CharacterItemUpdater
	{
		// Token: 0x060010BE RID: 4286 RVA: 0x0004E81C File Offset: 0x0004CA1C
		public static CharacterItem Convert(ISFSObject obj)
		{
			if (obj == null)
			{
				return null;
			}
			CharacterItem characterItem = new CharacterItem();
			if (obj.ContainsKey("ID"))
			{
				characterItem.ID = obj.GetInt("ID");
			}
			if (obj.ContainsKey("CharacterID"))
			{
				characterItem.CharacterID = obj.GetInt("CharacterID");
			}
			if (obj.ContainsKey("ItemID"))
			{
				characterItem.ItemID = obj.GetInt("ItemID");
			}
			if (obj.ContainsKey("Qty"))
			{
				characterItem.Qty = obj.GetInt("Qty");
			}
			if (obj.ContainsKey("Wear"))
			{
				characterItem.Wear = obj.GetInt("Wear");
			}
			if (obj.ContainsKey("WearNumber"))
			{
				characterItem.WearNumber = obj.GetInt("WearNumber");
			}
			if (obj.ContainsKey("GetItemTime"))
			{
				characterItem.GetItemTime = obj.GetUtfString("GetItemTime");
			}
			if (obj.ContainsKey("ResidueTime"))
			{
				characterItem.ResidueTime = obj.GetInt("ResidueTime");
			}
			if (obj.ContainsKey("AppendTime"))
			{
				characterItem.AppendTime = obj.GetUtfString("AppendTime");
			}
			if (obj.ContainsKey("ModifyTime"))
			{
				characterItem.ModifyTime = obj.GetUtfString("ModifyTime");
			}
			if (obj.ContainsKey("Inure"))
			{
				characterItem.Inure = obj.GetInt("Inure");
			}
			if (obj.ContainsKey("Effect"))
			{
				characterItem.Effect = obj.GetInt("Effect");
			}
			return characterItem;
		}

		// Token: 0x060010BF RID: 4287 RVA: 0x0004E9C4 File Offset: 0x0004CBC4
		public static List<CharacterItem> Convert(ISFSArray ary)
		{
			if (ary == null)
			{
				return null;
			}
			List<CharacterItem> list = new List<CharacterItem>();
			for (int i = 0; i < ary.Count; i++)
			{
				CharacterItem characterItem = CharacterItemUpdater.Convert(ary.GetSFSObject(i));
				if (characterItem != null)
				{
					list.Add(characterItem);
				}
			}
			return list;
		}

		// Token: 0x060010C0 RID: 4288 RVA: 0x0004EA14 File Offset: 0x0004CC14
		public static bool Update(CharacterItem model, ISFSObject obj)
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
			if (obj.ContainsKey("ItemID"))
			{
				flag = true;
				model.ItemID = obj.GetInt("ItemID");
			}
			if (obj.ContainsKey("Qty"))
			{
				flag = true;
				model.Qty = obj.GetInt("Qty");
			}
			if (obj.ContainsKey("Wear"))
			{
				flag = true;
				model.Wear = obj.GetInt("Wear");
			}
			if (obj.ContainsKey("WearNumber"))
			{
				flag = true;
				model.WearNumber = obj.GetInt("WearNumber");
			}
			if (obj.ContainsKey("GetItemTime"))
			{
				flag = true;
				model.GetItemTime = obj.GetUtfString("GetItemTime");
			}
			if (obj.ContainsKey("ResidueTime"))
			{
				flag = true;
				model.ResidueTime = obj.GetInt("ResidueTime");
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

		// Token: 0x060010C1 RID: 4289 RVA: 0x0004EBEC File Offset: 0x0004CDEC
		public static bool Update(List<CharacterItem> list, ISFSObject obj)
		{
			if (list == null || obj == null)
			{
				return false;
			}
			bool flag = false;
			foreach (CharacterItem characterItem in list)
			{
				if (characterItem.ID == obj.GetInt("ID"))
				{
					if (obj.ContainsKey("Inure") && obj.GetInt("Inure") == 0 && obj.ContainsKey("Effect") && obj.GetInt("Effect") == 0)
					{
						list.Remove(characterItem);
						return true;
					}
					flag = true;
					return CharacterItemUpdater.Update(characterItem, obj);
				}
			}
			if (!flag)
			{
				list.Add(CharacterItemUpdater.Convert(obj));
				return true;
			}
			return false;
		}

		// Token: 0x060010C2 RID: 4290 RVA: 0x0004ECD8 File Offset: 0x0004CED8
		public static bool Update(List<CharacterItem> list, ISFSArray ary)
		{
			if (list == null || ary == null || ary.Count == 0)
			{
				return false;
			}
			bool flag = false;
			for (int i = 0; i < ary.Size(); i++)
			{
				ISFSObject sfsobject = ary.GetSFSObject(i);
				flag = CharacterItemUpdater.Update(list, sfsobject);
			}
			return flag;
		}
	}
}
