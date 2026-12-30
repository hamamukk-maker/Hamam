using System;
using System.Collections.Generic;
using UnityEngine;

namespace Extra
{
	public class Wrapper
	{
		private static readonly string DEBUG_CLASS = "debug.Debug";

		private static readonly string CLASS_LANGUAGE = "debug.Language";

		private static readonly string METHOD_GET_LANGUAGE = "GetLanguageIndex";

		private static readonly int[] UPGRADE_PRICES = new int[6] { 0, 500, 1500, 2000, 2500, 3000 };

		private static GameObject mFriends = null;

		private static GameObject mFacebook = null;

		private static bool mShopPositionSet = false;

		private static int mLanguage = -1;

		public static int GetLanguageIndex()
		{
			return 1; // کۆردی سۆرانی
		}

		public static void MoveOffscreen(GameObject inObject)
		{
			try
			{
				if (inObject != null)
				{
					Vector3 position = inObject.transform.position;
					if (position.x > -100f)
					{
						inObject.transform.position = new Vector3(-200f, position.y, position.z);
					}
				}
			}
			catch (Exception)
			{
			}
		}

		public static void DumpCharacters()
		{
			try
			{
				Dictionary<Characters.CharacterType, Characters.Model> dictionary = new Dictionary<Characters.CharacterType, Characters.Model>();
				foreach (KeyValuePair<Characters.CharacterType, Characters.Model> characterDatum in Characters.characterData)
				{
					Characters.Model value;
					if (Characters.characterData.TryGetValue(characterDatum.Key, out value))
					{
						switch (characterDatum.Value.modelName)
						{
						case "Yutani":
							value.Price = 5;
							break;
						case "Spike":
							value.Price = 5;
							break;
						case "Fresh":
							value.Price = 5;
							break;
						case "Tricky":
							value.Price = 5;
							break;
						case "Frank":
							value.Price = 2500;
							break;
						case "Frizzy":
							value.Price = 4000;
							break;
						case "King":
							value.Price = 2500;
							break;
						case "Lucy":
							value.Price = 3000;
							break;
						case "Ninja":
							value.Price = 2500;
							break;
						case "Tagbot":
							value.Price = 1000;
							break;
						case "Tasha":
							value.Price = 3000;
							break;
						case "Zoe":
							value.Price = 2500;
							break;
						case "Brody":
							value.Price = 2000;
							break;
						case "Prince K":
							value.Price = 3000;
							break;
						case "Zombie Jake":
							value.Price = 4000;
							break;
						}
						dictionary.Add(characterDatum.Key, value);
					}
				}
				Characters.characterData = dictionary;
			}
			catch (Exception)
			{
			}
		}

		public static void DumpUpgrades()
		{
			try
			{
				Dictionary<PowerupType, Upgrade> dictionary = new Dictionary<PowerupType, Upgrade>();
				foreach (KeyValuePair<PowerupType, Upgrade> upgrade in Upgrades.upgrades)
				{
					Upgrade value;
					if (Upgrades.upgrades.TryGetValue(upgrade.Key, out value))
					{
						switch (upgrade.Key)
						{
						case PowerupType.jetpack:
						case PowerupType.supersneakers:
						case PowerupType.coinmagnet:
						case PowerupType.doubleMultiplier:
							value.pricesRaw = UPGRADE_PRICES;
							break;
						}
					}
					dictionary.Add(upgrade.Key, value);
				}
				Upgrades.upgrades = dictionary;
			}
			catch (Exception)
			{
			}
		}

		public static void DumpMissions()
		{
			try
			{
				Dictionary<Missions.MissionType, MissionTemplate> dictionary = new Dictionary<Missions.MissionType, MissionTemplate>();
				foreach (KeyValuePair<Missions.MissionType, MissionTemplate> missionTemplate in Missions.missionTemplates)
				{
					MissionTemplate value;
					if (Missions.missionTemplates.TryGetValue(missionTemplate.Key, out value))
					{
						if (missionTemplate.Value.descriptionSingle != null)
						{
							value.descriptionSingle = "#M#" + Text.TranslateMission("" + missionTemplate.Key, value.descriptionSingle);
							value.description = "#M#" + Text.TranslateMission("" + missionTemplate.Key, value.description);
							value.ultraShortDescriptionSingle = "#M#" + Text.TranslateMission("" + missionTemplate.Key, value.ultraShortDescriptionSingle);
							value.ultraShortDescription = "#M#" + Text.TranslateMission("" + missionTemplate.Key, value.ultraShortDescription);
						}
						dictionary.Add(missionTemplate.Key, value);
					}
				}
				Missions.missionTemplates = dictionary;
			}
			catch (Exception)
			{
			}
		}

		public static string ProcessText(MonoBehaviour inMonoBehaviour, string inText)
		{
			try
			{
				if (inText == null || inText.Length == 0)
				{
					return inText;
				}
				if (inText.StartsWith("#M#"))
				{
					return inText.Substring(3);
				}
				return Text.Translate(inMonoBehaviour.gameObject.name, inText);
			}
			catch (Exception)
			{
				return inText;
			}
		}

		public static string GetTextSeeTrophyCollection()
		{
			switch (GetLanguageIndex())
			{
				default:
					return "کۆکراوەکەت لە لیستی جامەکاندا ببینە";
			}
		}

		public static string GetTextCoins()
		{
			switch (GetLanguageIndex())
			{
				default:
					return " دراو";
			}
		}

		public static string GetTextCollectMore()
		{
			switch (GetLanguageIndex())
			{
				default:
					return "{0} دراوی تریش کۆبکەرەوە بۆ کردنەوەی {1}";
			}
		}

		public static string GetTextYouUnlocked()
		{
			switch (GetLanguageIndex())
			{
				default:
					return "تۆ بەدەستت هێنا: ";
			}
		}

		public static string GetTextNotEnough()
		{
			switch (GetLanguageIndex())
			{
				default:
					return "دراوەکانت بەس نییە!";
			}
		}

		public static string GetTextYouNeedMoreCoins()
		{
			switch (GetLanguageIndex())
			{
				default:
					return "بۆ تەواوکردنی کڕینەکەت پێویستت بە {0} دراوی تریشە!";
			}
		}

		public static string GetTextExitDialog()
		{
			switch (GetLanguageIndex())
			{
				default:
					return "دڵنیایت دەتەوێت لە یارییەکە بچیتە دەرەوە؟";
			}
		}

		public static string GetTextQuit()
		{
			switch (GetLanguageIndex())
			{
				default:
					return "دەرچوون";
			}
		}

		public static string GetTextReturn()
		{
			switch (GetLanguageIndex())
			{
				default:
					return "گەڕانەوە";
			}
		}

		public static void DumpGameObject(MonoBehaviour inMonoBehaviour)
		{
			DumpGameObject(inMonoBehaviour.gameObject, null, null, "");
		}

		public static void DumpGameObject(string inLocation, MonoBehaviour inMonoBehaviour)
		{
			try
			{
				DumpGameObject(inLocation, inMonoBehaviour.gameObject);
			}
			catch (Exception)
			{
			}
		}

		public static void DumpGameObject(GameObject gameObject)
		{
			try
			{
				DumpGameObject(gameObject, null, null, "");
			}
			catch (Exception)
			{
			}
		}

		public static void DumpGameObject(string inLocation, GameObject gameObject)
		{
			try
			{
				DumpGameObject(gameObject, null, null, "");
			}
			catch (Exception)
			{
			}
		}

		private static bool CheckDumpGameObject(GameObject inChild, GameObject inParent, string inName, string inNameParent)
		{
			if (inChild.name.Equals(inName) && inParent.name.Equals(inNameParent) && inChild.active)
			{
				inChild.SetActiveRecursively(false);
				return true;
			}
			return false;
		}

		private static bool CheckDumpGameObject(GameObject inChild, GameObject inParent, GameObject inGrandParent, string inName, string inNameParent, string inNameGrandParent)
		{
			if (inChild.name.Equals(inName) && inParent.name.Equals(inNameParent) && inGrandParent.name.Equals(inNameGrandParent))
			{
				if (inChild.active)
				{
					inChild.SetActiveRecursively(false);
				}
				return true;
			}
			return false;
		}

		private static bool CheckGameObject(GameObject inChild, GameObject inParent, GameObject inGrandParent, string inName, string inNameParent, string inNameGrandParent)
		{
			if (inChild.name.Equals(inName) && inParent.name.Equals(inNameParent) && inGrandParent.name.Equals(inNameGrandParent))
			{
				return true;
			}
			return false;
		}

		private static Vector3 SetNegativeX(Vector3 inPosition)
		{
			if (inPosition.x > 0f)
			{
				return new Vector3(0f - inPosition.x, inPosition.y, inPosition.z);
			}
			return inPosition;
		}

		private static bool DumpGameObject(GameObject inChild, GameObject inParent, GameObject inGrandParent, string indent)
		{
			try
			{
				bool result = false;
				if (mFacebook != null && mFacebook.active)
				{
					float x = mFacebook.transform.position.x;
					if (x > -100f)
					{
						mFacebook.transform.position = new Vector3(x - 200f, mFacebook.transform.position.y, mFacebook.transform.position.z);
					}
				}
				if (mFriends != null && mFriends.active)
				{
					mFriends.SetActiveRecursively(false);
				}
				CheckDumpGameObject(inChild, inParent, "discount", "4CoinsButton");
				CheckDumpGameObject(inChild, inParent, "4CoinsButton", "ShopFooter");
				CheckDumpGameObject(inChild, inParent, "4CoinsButton", "ShopFooter(Clone)");
				CheckDumpGameObject(inChild, inParent, "3DoubleCoin", "GameoverUI(Clone)");
				CheckDumpGameObject(inChild, inParent, "2 Message", "4Grid");
				CheckDumpGameObject(inChild, inParent, "4 Invite Friends", "4Grid");
				if (CheckDumpGameObject(inChild, inParent, inGrandParent, "FriendsButton", "tween", "3Anchor - BottomLeft"))
				{
					result = true;
					mFriends = inGrandParent;
				}
				if (CheckDumpGameObject(inChild, inParent, "FacebookButton", "8Offline"))
				{
					result = true;
					mFacebook = inParent;
				}
				if (!mShopPositionSet && CheckGameObject(inChild, inParent, inGrandParent, "ShopButton", "tween", "4Anchor - BottomRight"))
				{
					mShopPositionSet = true;
					inChild.transform.position = SetNegativeX(inChild.transform.position);
					inParent.transform.position = SetNegativeX(inParent.transform.position);
					inGrandParent.transform.position = SetNegativeX(inGrandParent.transform.position);
				}
				foreach (Transform item in inChild.transform)
				{
					if (DumpGameObject(item.gameObject, inChild, inParent, "") && inChild.active)
					{
						inChild.SetActiveRecursively(false);
					}
				}
				return result;
			}
			catch (Exception)
			{
				return false;
			}
		}

		public static void Debug(string inLine)
		{
		}

		public static void Debug(string inLine, int inValue)
		{
		}

		public static void Debug(string inLine, bool inValue)
		{
		}

		public static void Exception(string inLine)
		{
		}

		private static void DoJavaCall(string inMethod)
		{
			DoJavaCall(inMethod, new object[0]);
		}

		private static void DoJavaCall(string inMethod, int inValue)
		{
			DoJavaCall(inMethod, new object[1] { inValue });
		}

		private static int DoJavaCallReturnInt(string inClass, string inMethod)
		{
			AndroidJNI.AttachCurrentThread();
			AndroidJNI.PushLocalFrame(0);
			try
			{
				using (AndroidJavaObject androidJavaObject = new AndroidJavaClass(inClass))
				{
					int result = androidJavaObject.CallStatic<int>(inMethod, new object[0]);
					((IDisposable)androidJavaObject).Dispose();
					return result;
				}
			}
			catch (Exception)
			{
				Exception("EXCEPTION: DoJavaCall: " + inClass + "." + inMethod + "(...)");
			}
			finally
			{
				AndroidJNI.PopLocalFrame(IntPtr.Zero);
			}
			return 0;
		}

		private static void DoJavaCall(string inMethod, object[] inParameters)
		{
			DoJavaCall(DEBUG_CLASS, inMethod, inParameters);
		}

		private static void DoJavaCall(string inClass, string inMethod, object[] inParameters)
		{
			AndroidJNI.AttachCurrentThread();
			AndroidJNI.PushLocalFrame(0);
			try
			{
				using (AndroidJavaObject androidJavaObject = new AndroidJavaClass(inClass))
				{
					androidJavaObject.CallStatic(inMethod, inParameters);
					((IDisposable)androidJavaObject).Dispose();
				}
			}
			catch (Exception)
			{
				Exception("EXCEPTION: DoJavaCall: " + inClass + "." + inMethod + "(...)");
			}
			finally
			{
				AndroidJNI.PopLocalFrame(IntPtr.Zero);
			}
		}
	}
}
