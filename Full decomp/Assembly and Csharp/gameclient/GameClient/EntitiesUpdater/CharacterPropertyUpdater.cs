using System;
using System.Collections.Generic;
using GameClient.Entities;
using Sfs2X.Entities.Data;

namespace GameClient.EntitiesUpdater
{
	// Token: 0x02000221 RID: 545
	public class CharacterPropertyUpdater
	{
		// Token: 0x060010D0 RID: 4304 RVA: 0x0004F768 File Offset: 0x0004D968
		public static CharacterProperty Convert(ISFSObject obj)
		{
			if (obj == null)
			{
				return null;
			}
			CharacterProperty characterProperty = new CharacterProperty();
			if (obj.ContainsKey("ID"))
			{
				characterProperty.ID = obj.GetInt("ID");
			}
			if (obj.ContainsKey("CharacterID"))
			{
				characterProperty.CharacterID = obj.GetInt("CharacterID");
			}
			if (obj.ContainsKey("Name"))
			{
				characterProperty.Name = obj.GetInt("Name");
			}
			if (obj.ContainsKey("Value"))
			{
				characterProperty.Value = obj.GetUtfString("Value");
			}
			if (obj.ContainsKey("Param"))
			{
				characterProperty.Param = obj.GetUtfString("Param");
			}
			if (obj.ContainsKey("OperateTime"))
			{
				characterProperty.OperateTime = obj.GetUtfString("OperateTime");
			}
			if (obj.ContainsKey("AppendTime"))
			{
				characterProperty.AppendTime = obj.GetUtfString("AppendTime");
			}
			if (obj.ContainsKey("ModifyTime"))
			{
				characterProperty.ModifyTime = obj.GetUtfString("ModifyTime");
			}
			if (obj.ContainsKey("Inure"))
			{
				characterProperty.Inure = obj.GetInt("Inure");
			}
			if (obj.ContainsKey("Effect"))
			{
				characterProperty.Effect = obj.GetInt("Effect");
			}
			return characterProperty;
		}

		// Token: 0x060010D1 RID: 4305 RVA: 0x0004F8D0 File Offset: 0x0004DAD0
		public static List<CharacterProperty> Convert(ISFSArray ary)
		{
			if (ary == null)
			{
				return null;
			}
			List<CharacterProperty> list = new List<CharacterProperty>();
			for (int i = 0; i < ary.Count; i++)
			{
				CharacterProperty characterProperty = CharacterPropertyUpdater.Convert(ary.GetSFSObject(i));
				if (characterProperty != null)
				{
					list.Add(characterProperty);
				}
			}
			return list;
		}

		// Token: 0x060010D2 RID: 4306 RVA: 0x0004F920 File Offset: 0x0004DB20
		public static bool Update(CharacterProperty model, ISFSObject obj)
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
			if (obj.ContainsKey("Name"))
			{
				flag = true;
				model.Name = obj.GetInt("Name");
			}
			if (obj.ContainsKey("Value"))
			{
				flag = true;
				model.Value = obj.GetUtfString("Value");
			}
			if (obj.ContainsKey("Param"))
			{
				flag = true;
				model.Param = obj.GetUtfString("Param");
			}
			if (obj.ContainsKey("OperateTime"))
			{
				flag = true;
				model.OperateTime = obj.GetUtfString("OperateTime");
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

		// Token: 0x060010D3 RID: 4307 RVA: 0x0004FAB4 File Offset: 0x0004DCB4
		public static bool Update(List<CharacterProperty> list, ISFSObject obj)
		{
			if (list == null || obj == null)
			{
				return false;
			}
			bool flag = false;
			foreach (CharacterProperty characterProperty in list)
			{
				if (characterProperty.ID == obj.GetInt("ID"))
				{
					if (obj.ContainsKey("Inure") && obj.GetInt("Inure") == 0 && obj.ContainsKey("Effect") && obj.GetInt("Effect") == 0)
					{
						list.Remove(characterProperty);
						return true;
					}
					flag = true;
					return CharacterPropertyUpdater.Update(characterProperty, obj);
				}
			}
			if (!flag)
			{
				list.Add(CharacterPropertyUpdater.Convert(obj));
				return true;
			}
			return false;
		}

		// Token: 0x060010D4 RID: 4308 RVA: 0x0004FBA0 File Offset: 0x0004DDA0
		public static bool Update(List<CharacterProperty> list, ISFSArray ary)
		{
			if (list == null || ary == null || ary.Count == 0)
			{
				return false;
			}
			bool flag = false;
			for (int i = 0; i < ary.Size(); i++)
			{
				ISFSObject sfsobject = ary.GetSFSObject(i);
				flag = CharacterPropertyUpdater.Update(list, sfsobject);
			}
			return flag;
		}
	}
}
