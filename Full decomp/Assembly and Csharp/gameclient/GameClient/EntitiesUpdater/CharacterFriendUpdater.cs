using System;
using System.Collections.Generic;
using GameClient.Entities;
using Sfs2X.Entities.Data;

namespace GameClient.EntitiesUpdater
{
	// Token: 0x0200021A RID: 538
	public class CharacterFriendUpdater
	{
		// Token: 0x060010A6 RID: 4262 RVA: 0x0004D518 File Offset: 0x0004B718
		public static CharacterFriend Convert(ISFSObject obj)
		{
			if (obj == null)
			{
				return null;
			}
			CharacterFriend characterFriend = new CharacterFriend();
			if (obj.ContainsKey("ID"))
			{
				characterFriend.ID = obj.GetInt("ID");
			}
			if (obj.ContainsKey("CharacterID"))
			{
				characterFriend.CharacterID = obj.GetInt("CharacterID");
			}
			if (obj.ContainsKey("FriendID"))
			{
				characterFriend.FriendID = obj.GetInt("FriendID");
			}
			if (obj.ContainsKey("Name"))
			{
				characterFriend.Name = obj.GetUtfString("Name");
			}
			if (obj.ContainsKey("HeadPic"))
			{
				characterFriend.HeadPic = obj.GetUtfString("HeadPic");
			}
			if (obj.ContainsKey("Grade"))
			{
				characterFriend.Grade = obj.GetInt("Grade");
			}
			if (obj.ContainsKey("Step"))
			{
				characterFriend.Step = obj.GetInt("Step");
			}
			if (obj.ContainsKey("Type"))
			{
				characterFriend.Type = obj.GetInt("Type");
			}
			if (obj.ContainsKey("State"))
			{
				characterFriend.State = obj.GetInt("State");
			}
			if (obj.ContainsKey("LoginTime"))
			{
				characterFriend.LoginTime = obj.GetUtfString("LoginTime");
			}
			if (obj.ContainsKey("OffTime"))
			{
				characterFriend.OffTime = obj.GetUtfString("OffTime");
			}
			if (obj.ContainsKey("AppendTime"))
			{
				characterFriend.AppendTime = obj.GetUtfString("AppendTime");
			}
			if (obj.ContainsKey("ModifyTime"))
			{
				characterFriend.ModifyTime = obj.GetUtfString("ModifyTime");
			}
			if (obj.ContainsKey("Inure"))
			{
				characterFriend.Inure = obj.GetInt("Inure");
			}
			if (obj.ContainsKey("Effect"))
			{
				characterFriend.Effect = obj.GetInt("Effect");
			}
			return characterFriend;
		}

		// Token: 0x060010A7 RID: 4263 RVA: 0x0004D724 File Offset: 0x0004B924
		public static List<CharacterFriend> Convert(ISFSArray ary)
		{
			if (ary == null)
			{
				return null;
			}
			List<CharacterFriend> list = new List<CharacterFriend>();
			for (int i = 0; i < ary.Count; i++)
			{
				CharacterFriend characterFriend = CharacterFriendUpdater.Convert(ary.GetSFSObject(i));
				if (characterFriend != null)
				{
					list.Add(characterFriend);
				}
			}
			return list;
		}

		// Token: 0x060010A8 RID: 4264 RVA: 0x0004D774 File Offset: 0x0004B974
		public static bool Update(CharacterFriend model, ISFSObject obj)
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
			if (obj.ContainsKey("FriendID"))
			{
				flag = true;
				model.FriendID = obj.GetInt("FriendID");
			}
			if (obj.ContainsKey("Name"))
			{
				flag = true;
				model.Name = obj.GetUtfString("Name");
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
			if (obj.ContainsKey("Type"))
			{
				flag = true;
				model.Type = obj.GetInt("Type");
			}
			if (obj.ContainsKey("State"))
			{
				flag = true;
				model.State = obj.GetInt("State");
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

		// Token: 0x060010A9 RID: 4265 RVA: 0x0004D9B8 File Offset: 0x0004BBB8
		public static bool Update(List<CharacterFriend> list, ISFSObject obj)
		{
			if (list == null || obj == null)
			{
				return false;
			}
			bool flag = false;
			foreach (CharacterFriend characterFriend in list)
			{
				if (characterFriend.ID == obj.GetInt("ID"))
				{
					if (obj.ContainsKey("Inure") && obj.GetInt("Inure") == 0 && obj.ContainsKey("Effect") && obj.GetInt("Effect") == 0)
					{
						list.Remove(characterFriend);
						return true;
					}
					flag = true;
					return CharacterFriendUpdater.Update(characterFriend, obj);
				}
			}
			if (!flag)
			{
				list.Add(CharacterFriendUpdater.Convert(obj));
				return true;
			}
			return false;
		}

		// Token: 0x060010AA RID: 4266 RVA: 0x0004DAA4 File Offset: 0x0004BCA4
		public static bool Update(List<CharacterFriend> list, ISFSArray ary)
		{
			if (list == null || ary == null || ary.Count == 0)
			{
				return false;
			}
			bool flag = false;
			for (int i = 0; i < ary.Size(); i++)
			{
				ISFSObject sfsobject = ary.GetSFSObject(i);
				flag = CharacterFriendUpdater.Update(list, sfsobject);
			}
			return flag;
		}
	}
}
