using System;
using System.Collections.Generic;
using GameClient.Entities;
using Sfs2X.Entities.Data;

namespace GameClient.EntitiesUpdater
{
	// Token: 0x0200021B RID: 539
	public class CharacterFubenUpdater
	{
		// Token: 0x060010AC RID: 4268 RVA: 0x0004DAF4 File Offset: 0x0004BCF4
		public static CharacterFuben Convert(ISFSObject obj)
		{
			if (obj == null)
			{
				return null;
			}
			CharacterFuben characterFuben = new CharacterFuben();
			if (obj.ContainsKey("ID"))
			{
				characterFuben.ID = obj.GetInt("ID");
			}
			if (obj.ContainsKey("CharacterID"))
			{
				characterFuben.CharacterID = obj.GetInt("CharacterID");
			}
			if (obj.ContainsKey("FubenID"))
			{
				characterFuben.FubenID = obj.GetInt("FubenID");
			}
			if (obj.ContainsKey("Star1"))
			{
				characterFuben.Star1 = obj.GetInt("Star1");
			}
			if (obj.ContainsKey("Star2"))
			{
				characterFuben.Star2 = obj.GetInt("Star2");
			}
			if (obj.ContainsKey("Star3"))
			{
				characterFuben.Star3 = obj.GetInt("Star3");
			}
			if (obj.ContainsKey("Star"))
			{
				characterFuben.Star = obj.GetInt("Star");
			}
			if (obj.ContainsKey("IsReceive"))
			{
				characterFuben.IsReceive = obj.GetInt("IsReceive");
			}
			if (obj.ContainsKey("AppendTime"))
			{
				characterFuben.AppendTime = obj.GetUtfString("AppendTime");
			}
			if (obj.ContainsKey("ModifyTime"))
			{
				characterFuben.ModifyTime = obj.GetUtfString("ModifyTime");
			}
			if (obj.ContainsKey("Inure"))
			{
				characterFuben.Inure = obj.GetInt("Inure");
			}
			if (obj.ContainsKey("Effect"))
			{
				characterFuben.Effect = obj.GetInt("Effect");
			}
			return characterFuben;
		}

		// Token: 0x060010AD RID: 4269 RVA: 0x0004DC9C File Offset: 0x0004BE9C
		public static List<CharacterFuben> Convert(ISFSArray ary)
		{
			if (ary == null)
			{
				return null;
			}
			List<CharacterFuben> list = new List<CharacterFuben>();
			for (int i = 0; i < ary.Count; i++)
			{
				CharacterFuben characterFuben = CharacterFubenUpdater.Convert(ary.GetSFSObject(i));
				if (characterFuben != null)
				{
					list.Add(characterFuben);
				}
			}
			return list;
		}

		// Token: 0x060010AE RID: 4270 RVA: 0x0004DCEC File Offset: 0x0004BEEC
		public static bool Update(CharacterFuben model, ISFSObject obj)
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
			if (obj.ContainsKey("FubenID"))
			{
				flag = true;
				model.FubenID = obj.GetInt("FubenID");
			}
			if (obj.ContainsKey("Star1"))
			{
				flag = true;
				model.Star1 = obj.GetInt("Star1");
			}
			if (obj.ContainsKey("Star2"))
			{
				flag = true;
				model.Star2 = obj.GetInt("Star2");
			}
			if (obj.ContainsKey("Star3"))
			{
				flag = true;
				model.Star3 = obj.GetInt("Star3");
			}
			if (obj.ContainsKey("Star"))
			{
				flag = true;
				model.Star = obj.GetInt("Star");
			}
			if (obj.ContainsKey("IsReceive"))
			{
				flag = true;
				model.IsReceive = obj.GetInt("IsReceive");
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

		// Token: 0x060010AF RID: 4271 RVA: 0x0004DEC4 File Offset: 0x0004C0C4
		public static bool Update(List<CharacterFuben> list, ISFSObject obj)
		{
			if (list == null || obj == null)
			{
				return false;
			}
			bool flag = false;
			foreach (CharacterFuben characterFuben in list)
			{
				if (characterFuben.ID == obj.GetInt("ID"))
				{
					if (obj.ContainsKey("Inure") && obj.GetInt("Inure") == 0 && obj.ContainsKey("Effect") && obj.GetInt("Effect") == 0)
					{
						list.Remove(characterFuben);
						return true;
					}
					flag = true;
					return CharacterFubenUpdater.Update(characterFuben, obj);
				}
			}
			if (!flag)
			{
				list.Add(CharacterFubenUpdater.Convert(obj));
				return true;
			}
			return false;
		}

		// Token: 0x060010B0 RID: 4272 RVA: 0x0004DFB0 File Offset: 0x0004C1B0
		public static bool Update(List<CharacterFuben> list, ISFSArray ary)
		{
			if (list == null || ary == null || ary.Count == 0)
			{
				return false;
			}
			bool flag = false;
			for (int i = 0; i < ary.Size(); i++)
			{
				ISFSObject sfsobject = ary.GetSFSObject(i);
				flag = CharacterFubenUpdater.Update(list, sfsobject);
			}
			return flag;
		}
	}
}
