using System;
using System.Collections.Generic;
using GameClient.Entities;
using Sfs2X.Entities.Data;

namespace GameClient.EntitiesUpdater
{
	// Token: 0x02000224 RID: 548
	public class CharacterUpdater
	{
		// Token: 0x060010E2 RID: 4322 RVA: 0x0005043C File Offset: 0x0004E63C
		public static Character Convert(ISFSObject obj)
		{
			if (obj == null)
			{
				return null;
			}
			Character character = new Character();
			if (obj.ContainsKey("ID"))
			{
				character.ID = obj.GetInt("ID");
			}
			if (obj.ContainsKey("GameUserID"))
			{
				character.GameUserID = obj.GetInt("GameUserID");
			}
			if (obj.ContainsKey("ServerFlag"))
			{
				character.ServerFlag = obj.GetUtfString("ServerFlag");
			}
			if (obj.ContainsKey("OtherServerKey"))
			{
				character.OtherServerKey = obj.GetUtfString("OtherServerKey");
			}
			if (obj.ContainsKey("Name"))
			{
				character.Name = obj.GetUtfString("Name");
			}
			if (obj.ContainsKey("Sex"))
			{
				character.Sex = obj.GetInt("Sex");
			}
			if (obj.ContainsKey("CharacterColor"))
			{
				character.CharacterColor = obj.GetInt("CharacterColor");
			}
			if (obj.ContainsKey("EyesColor"))
			{
				character.EyesColor = obj.GetInt("EyesColor");
			}
			if (obj.ContainsKey("HeadPic"))
			{
				character.HeadPic = obj.GetUtfString("HeadPic");
			}
			if (obj.ContainsKey("Grade"))
			{
				character.Grade = obj.GetInt("Grade");
			}
			if (obj.ContainsKey("Step"))
			{
				character.Step = obj.GetInt("Step");
			}
			if (obj.ContainsKey("Func"))
			{
				character.Func = obj.GetInt("Func");
			}
			if (obj.ContainsKey("UpStep"))
			{
				character.UpStep = obj.GetInt("UpStep");
			}
			if (obj.ContainsKey("HiddenPoints"))
			{
				character.HiddenPoints = obj.GetInt("HiddenPoints");
			}
			if (obj.ContainsKey("Exp"))
			{
				character.Exp = obj.GetInt("Exp");
			}
			if (obj.ContainsKey("StepExp"))
			{
				character.StepExp = obj.GetInt("StepExp");
			}
			if (obj.ContainsKey("UpExp"))
			{
				character.UpExp = obj.GetInt("UpExp");
			}
			if (obj.ContainsKey("Money"))
			{
				character.Money = obj.GetInt("Money");
			}
			if (obj.ContainsKey("GameGold"))
			{
				character.GameGold = obj.GetInt("GameGold");
			}
			if (obj.ContainsKey("TotalGameGold"))
			{
				character.TotalGameGold = obj.GetInt("TotalGameGold");
			}
			if (obj.ContainsKey("TotalPay"))
			{
				character.TotalPay = obj.GetInt("TotalPay");
			}
			if (obj.ContainsKey("TotalPayGold"))
			{
				character.TotalPayGold = obj.GetInt("TotalPayGold");
			}
			if (obj.ContainsKey("VipDeadline"))
			{
				character.VipDeadline = obj.GetUtfString("VipDeadline");
			}
			if (obj.ContainsKey("VipGrade"))
			{
				character.VipGrade = obj.GetInt("VipGrade");
			}
			if (obj.ContainsKey("LoginTime"))
			{
				character.LoginTime = obj.GetUtfString("LoginTime");
			}
			if (obj.ContainsKey("OffTime"))
			{
				character.OffTime = obj.GetUtfString("OffTime");
			}
			if (obj.ContainsKey("Status"))
			{
				character.Status = obj.GetInt("Status");
			}
			if (obj.ContainsKey("AppendTime"))
			{
				character.AppendTime = obj.GetUtfString("AppendTime");
			}
			if (obj.ContainsKey("ModifyTime"))
			{
				character.ModifyTime = obj.GetUtfString("ModifyTime");
			}
			if (obj.ContainsKey("Inure"))
			{
				character.Inure = obj.GetInt("Inure");
			}
			if (obj.ContainsKey("Effect"))
			{
				character.Effect = obj.GetInt("Effect");
			}
			if (obj.ContainsKey("CharacterItem"))
			{
				character.CharacterItemList = CharacterItemUpdater.Convert(obj.GetSFSArray("CharacterItem"));
			}
			if (obj.ContainsKey("CharacterFriend"))
			{
				character.CharacterFriendList = CharacterFriendUpdater.Convert(obj.GetSFSArray("CharacterFriend"));
			}
			if (obj.ContainsKey("CharacterEvent"))
			{
				character.CharacterEventList = CharacterEventUpdater.Convert(obj.GetSFSArray("CharacterEvent"));
			}
			if (obj.ContainsKey("CharacterEquip"))
			{
				character.CharacterEquipList = CharacterEquipUpdater.Convert(obj.GetSFSArray("CharacterEquip"));
			}
			if (obj.ContainsKey("CharacterFuben"))
			{
				character.CharacterFubenList = CharacterFubenUpdater.Convert(obj.GetSFSArray("CharacterFuben"));
			}
			if (obj.ContainsKey("CharacterMail"))
			{
				character.CharacterMailList = CharacterMailUpdater.Convert(obj.GetSFSArray("CharacterMail"));
			}
			if (obj.ContainsKey("CharacterProperty"))
			{
				character.CharacterPropertyList = CharacterPropertyUpdater.Convert(obj.GetSFSArray("CharacterProperty"));
			}
			if (obj.ContainsKey("CharacterTask"))
			{
				character.CharacterTaskList = CharacterTaskUpdater.Convert(obj.GetSFSArray("CharacterTask"));
			}
			if (obj.ContainsKey("CharacterAchieve"))
			{
				character.CharacterAchieveList = CharacterAchieveUpdater.Convert(obj.GetSFSArray("CharacterAchieve"));
			}
			if (obj.ContainsKey("CharacterTitle"))
			{
				character.CharacterTitleList = CharacterTitleUpdater.Convert(obj.GetSFSArray("CharacterTitle"));
			}
			if (obj.ContainsKey("CharacterAchieveRecord"))
			{
				character.CharacterAchieveRecordList = CharacterAchieveRecordUpdater.Convert(obj.GetSFSArray("CharacterAchieveRecord"));
			}
			return character;
		}

		// Token: 0x060010E3 RID: 4323 RVA: 0x000509FC File Offset: 0x0004EBFC
		public static List<Character> Convert(ISFSArray ary)
		{
			if (ary == null)
			{
				return null;
			}
			List<Character> list = new List<Character>();
			for (int i = 0; i < ary.Count; i++)
			{
				Character character = CharacterUpdater.Convert(ary.GetSFSObject(i));
				if (character != null)
				{
					list.Add(character);
				}
			}
			return list;
		}

		// Token: 0x060010E4 RID: 4324 RVA: 0x00050A4C File Offset: 0x0004EC4C
		public static bool Update(Character model, ISFSObject obj)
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
			if (obj.ContainsKey("GameUserID"))
			{
				flag = true;
				model.GameUserID = obj.GetInt("GameUserID");
			}
			if (obj.ContainsKey("ServerFlag"))
			{
				flag = true;
				model.ServerFlag = obj.GetUtfString("ServerFlag");
			}
			if (obj.ContainsKey("OtherServerKey"))
			{
				flag = true;
				model.OtherServerKey = obj.GetUtfString("OtherServerKey");
			}
			if (obj.ContainsKey("Name"))
			{
				flag = true;
				model.Name = obj.GetUtfString("Name");
			}
			if (obj.ContainsKey("Sex"))
			{
				flag = true;
				model.Sex = obj.GetInt("Sex");
			}
			if (obj.ContainsKey("CharacterColor"))
			{
				flag = true;
				model.CharacterColor = obj.GetInt("CharacterColor");
			}
			if (obj.ContainsKey("EyesColor"))
			{
				flag = true;
				model.EyesColor = obj.GetInt("EyesColor");
			}
			if (obj.ContainsKey("HeadPic"))
			{
				flag = true;
				model.HeadPic = obj.GetUtfString("HeadPic");
			}
			if (obj.ContainsKey("Grade"))
			{
				flag = true;
				model.Grade = obj.GetInt("Grade");
			}
			if (obj.ContainsKey("Step"))
			{
				flag = true;
				model.Step = obj.GetInt("Step");
			}
			if (obj.ContainsKey("Func"))
			{
				flag = true;
				model.Func = obj.GetInt("Func");
			}
			if (obj.ContainsKey("UpStep"))
			{
				flag = true;
				model.UpStep = obj.GetInt("UpStep");
			}
			if (obj.ContainsKey("HiddenPoints"))
			{
				flag = true;
				model.HiddenPoints = obj.GetInt("HiddenPoints");
			}
			if (obj.ContainsKey("Exp"))
			{
				flag = true;
				model.Exp = obj.GetInt("Exp");
			}
			if (obj.ContainsKey("StepExp"))
			{
				flag = true;
				model.StepExp = obj.GetInt("StepExp");
			}
			if (obj.ContainsKey("UpExp"))
			{
				flag = true;
				model.UpExp = obj.GetInt("UpExp");
			}
			if (obj.ContainsKey("Money"))
			{
				flag = true;
				model.Money = obj.GetInt("Money");
			}
			if (obj.ContainsKey("GameGold"))
			{
				flag = true;
				model.GameGold = obj.GetInt("GameGold");
			}
			if (obj.ContainsKey("TotalGameGold"))
			{
				flag = true;
				model.TotalGameGold = obj.GetInt("TotalGameGold");
			}
			if (obj.ContainsKey("TotalPay"))
			{
				flag = true;
				model.TotalPay = obj.GetInt("TotalPay");
			}
			if (obj.ContainsKey("TotalPayGold"))
			{
				flag = true;
				model.TotalPayGold = obj.GetInt("TotalPayGold");
			}
			if (obj.ContainsKey("VipDeadline"))
			{
				flag = true;
				model.VipDeadline = obj.GetUtfString("VipDeadline");
			}
			if (obj.ContainsKey("VipGrade"))
			{
				flag = true;
				model.VipGrade = obj.GetInt("VipGrade");
			}
			if (obj.ContainsKey("LoginTime"))
			{
				flag = true;
				model.LoginTime = obj.GetUtfString("LoginTime");
			}
			if (obj.ContainsKey("OffTime"))
			{
				flag = true;
				model.OffTime = obj.GetUtfString("OffTime");
			}
			if (obj.ContainsKey("Status"))
			{
				flag = true;
				model.Status = obj.GetInt("Status");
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
			if (obj.ContainsKey("CharacterItem"))
			{
				flag = true;
				if (model.CharacterItemList == null)
				{
					model.CharacterItemList = new List<CharacterItem>();
				}
				CharacterItemUpdater.Update(model.CharacterItemList, obj.GetSFSArray("CharacterItem"));
			}
			if (obj.ContainsKey("CharacterFriend"))
			{
				flag = true;
				if (model.CharacterFriendList == null)
				{
					model.CharacterFriendList = new List<CharacterFriend>();
				}
				CharacterFriendUpdater.Update(model.CharacterFriendList, obj.GetSFSArray("CharacterFriend"));
			}
			if (obj.ContainsKey("CharacterEvent"))
			{
				flag = true;
				if (model.CharacterEventList == null)
				{
					model.CharacterEventList = new List<CharacterEvent>();
				}
				CharacterEventUpdater.Update(model.CharacterEventList, obj.GetSFSArray("CharacterEvent"));
			}
			if (obj.ContainsKey("CharacterEquip"))
			{
				flag = true;
				if (model.CharacterEquipList == null)
				{
					model.CharacterEquipList = new List<CharacterEquip>();
				}
				CharacterEquipUpdater.Update(model.CharacterEquipList, obj.GetSFSArray("CharacterEquip"));
			}
			if (obj.ContainsKey("CharacterFuben"))
			{
				flag = true;
				if (model.CharacterFubenList == null)
				{
					model.CharacterFubenList = new List<CharacterFuben>();
				}
				CharacterFubenUpdater.Update(model.CharacterFubenList, obj.GetSFSArray("CharacterFuben"));
			}
			if (obj.ContainsKey("CharacterMail"))
			{
				flag = true;
				if (model.CharacterMailList == null)
				{
					model.CharacterMailList = new List<CharacterMail>();
				}
				CharacterMailUpdater.Update(model.CharacterMailList, obj.GetSFSArray("CharacterMail"));
			}
			if (obj.ContainsKey("CharacterProperty"))
			{
				flag = true;
				if (model.CharacterPropertyList == null)
				{
					model.CharacterPropertyList = new List<CharacterProperty>();
				}
				CharacterPropertyUpdater.Update(model.CharacterPropertyList, obj.GetSFSArray("CharacterProperty"));
			}
			if (obj.ContainsKey("CharacterTask"))
			{
				flag = true;
				if (model.CharacterTaskList == null)
				{
					model.CharacterTaskList = new List<CharacterTask>();
				}
				CharacterTaskUpdater.Update(model.CharacterTaskList, obj.GetSFSArray("CharacterTask"));
			}
			if (obj.ContainsKey("CharacterAchieve"))
			{
				flag = true;
				if (model.CharacterAchieveList == null)
				{
					model.CharacterAchieveList = new List<CharacterAchieve>();
				}
				CharacterAchieveUpdater.Update(model.CharacterAchieveList, obj.GetSFSArray("CharacterAchieve"));
			}
			if (obj.ContainsKey("CharacterTitle"))
			{
				flag = true;
				if (model.CharacterTitleList == null)
				{
					model.CharacterTitleList = new List<CharacterTitle>();
				}
				CharacterTitleUpdater.Update(model.CharacterTitleList, obj.GetSFSArray("CharacterTitle"));
			}
			if (obj.ContainsKey("CharacterAchieveRecord"))
			{
				flag = true;
				if (model.CharacterAchieveRecordList == null)
				{
					model.CharacterAchieveRecordList = new List<CharacterAchieveRecord>();
				}
				CharacterAchieveRecordUpdater.Update(model.CharacterAchieveRecordList, obj.GetSFSArray("CharacterAchieveRecord"));
			}
			return flag;
		}

		// Token: 0x060010E5 RID: 4325 RVA: 0x00051174 File Offset: 0x0004F374
		public static bool Update(List<Character> list, ISFSObject obj)
		{
			if (list == null || obj == null)
			{
				return false;
			}
			bool flag = false;
			foreach (Character character in list)
			{
				if (character.ID == obj.GetInt("ID"))
				{
					if (obj.ContainsKey("Inure") && obj.GetInt("Inure") == 0 && obj.ContainsKey("Effect") && obj.GetInt("Effect") == 0)
					{
						list.Remove(character);
						return true;
					}
					flag = true;
					return CharacterUpdater.Update(character, obj);
				}
			}
			if (!flag)
			{
				list.Add(CharacterUpdater.Convert(obj));
				return true;
			}
			return false;
		}

		// Token: 0x060010E6 RID: 4326 RVA: 0x00051260 File Offset: 0x0004F460
		public static bool Update(List<Character> list, ISFSArray ary)
		{
			if (list == null || ary == null || ary.Count == 0)
			{
				return false;
			}
			bool flag = false;
			for (int i = 0; i < ary.Size(); i++)
			{
				ISFSObject sfsobject = ary.GetSFSObject(i);
				flag = CharacterUpdater.Update(list, sfsobject);
			}
			return flag;
		}
	}
}
