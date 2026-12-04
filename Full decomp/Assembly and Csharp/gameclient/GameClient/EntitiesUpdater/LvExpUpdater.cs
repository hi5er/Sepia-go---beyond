using System;
using System.Collections.Generic;
using GameClient.Entities;
using Sfs2X.Entities.Data;

namespace GameClient.EntitiesUpdater
{
	// Token: 0x02000226 RID: 550
	public class LvExpUpdater
	{
		// Token: 0x060010EE RID: 4334 RVA: 0x00051BFC File Offset: 0x0004FDFC
		public static LvExp Convert(ISFSObject obj)
		{
			if (obj == null)
			{
				return null;
			}
			LvExp lvExp = new LvExp();
			if (obj.ContainsKey("ID"))
			{
				lvExp.ID = obj.GetInt("ID");
			}
			if (obj.ContainsKey("Grade"))
			{
				lvExp.Grade = obj.GetInt("Grade");
			}
			if (obj.ContainsKey("UpExp"))
			{
				lvExp.UpExp = obj.GetInt("UpExp");
			}
			if (obj.ContainsKey("WinExp"))
			{
				lvExp.WinExp = obj.GetInt("WinExp");
			}
			if (obj.ContainsKey("FailureExp"))
			{
				lvExp.FailureExp = obj.GetInt("FailureExp");
			}
			if (obj.ContainsKey("WinCoin"))
			{
				lvExp.WinCoin = obj.GetInt("WinCoin");
			}
			if (obj.ContainsKey("FailureCoin"))
			{
				lvExp.FailureCoin = obj.GetInt("FailureCoin");
			}
			if (obj.ContainsKey("AppendTime"))
			{
				lvExp.AppendTime = obj.GetUtfString("AppendTime");
			}
			if (obj.ContainsKey("ModifyTime"))
			{
				lvExp.ModifyTime = obj.GetUtfString("ModifyTime");
			}
			if (obj.ContainsKey("Inure"))
			{
				lvExp.Inure = obj.GetInt("Inure");
			}
			if (obj.ContainsKey("Effect"))
			{
				lvExp.Effect = obj.GetInt("Effect");
			}
			return lvExp;
		}

		// Token: 0x060010EF RID: 4335 RVA: 0x00051D84 File Offset: 0x0004FF84
		public static List<LvExp> Convert(ISFSArray ary)
		{
			if (ary == null)
			{
				return null;
			}
			List<LvExp> list = new List<LvExp>();
			for (int i = 0; i < ary.Count; i++)
			{
				LvExp lvExp = LvExpUpdater.Convert(ary.GetSFSObject(i));
				if (lvExp != null)
				{
					list.Add(lvExp);
				}
			}
			return list;
		}

		// Token: 0x060010F0 RID: 4336 RVA: 0x00051DD4 File Offset: 0x0004FFD4
		public static bool Update(LvExp model, ISFSObject obj)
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
			if (obj.ContainsKey("Grade"))
			{
				flag = true;
				model.Grade = obj.GetInt("Grade");
			}
			if (obj.ContainsKey("UpExp"))
			{
				flag = true;
				model.UpExp = obj.GetInt("UpExp");
			}
			if (obj.ContainsKey("WinExp"))
			{
				flag = true;
				model.WinExp = obj.GetInt("WinExp");
			}
			if (obj.ContainsKey("FailureExp"))
			{
				flag = true;
				model.FailureExp = obj.GetInt("FailureExp");
			}
			if (obj.ContainsKey("WinCoin"))
			{
				flag = true;
				model.WinCoin = obj.GetInt("WinCoin");
			}
			if (obj.ContainsKey("FailureCoin"))
			{
				flag = true;
				model.FailureCoin = obj.GetInt("FailureCoin");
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

		// Token: 0x060010F1 RID: 4337 RVA: 0x00051F8C File Offset: 0x0005018C
		public static bool Update(List<LvExp> list, ISFSObject obj)
		{
			if (list == null || obj == null)
			{
				return false;
			}
			bool flag = false;
			foreach (LvExp lvExp in list)
			{
				if (lvExp.ID == obj.GetInt("ID"))
				{
					if (obj.ContainsKey("Inure") && obj.GetInt("Inure") == 0 && obj.ContainsKey("Effect") && obj.GetInt("Effect") == 0)
					{
						list.Remove(lvExp);
						return true;
					}
					flag = true;
					return LvExpUpdater.Update(lvExp, obj);
				}
			}
			if (!flag)
			{
				list.Add(LvExpUpdater.Convert(obj));
				return true;
			}
			return false;
		}

		// Token: 0x060010F2 RID: 4338 RVA: 0x00052078 File Offset: 0x00050278
		public static bool Update(List<LvExp> list, ISFSArray ary)
		{
			if (list == null || ary == null || ary.Count == 0)
			{
				return false;
			}
			bool flag = false;
			for (int i = 0; i < ary.Size(); i++)
			{
				ISFSObject sfsobject = ary.GetSFSObject(i);
				flag = LvExpUpdater.Update(list, sfsobject);
			}
			return flag;
		}
	}
}
