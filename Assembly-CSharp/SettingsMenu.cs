using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.Storage;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000080 RID: 128
[Token(Token = "0x2000080")]
public class SettingsMenu : MonoBehaviour
{
	// Token: 0x0600190E RID: 6414 RVA: 0x000953EC File Offset: 0x000935EC
	[Token(Token = "0x600190E")]
	[Address(RVA = "0x4F8DB0", Offset = "0x4F81B0", VA = "0x104F8DB0")]
	public void AEAFABMDIDN()
	{
		Resolution[] resolutions = Screen.resolutions;
		int value = this.resolutionDropdown.m_Value;
		if (value < resolutions.Length)
		{
			int hashCode = value.GetHashCode();
			bool fullScreen = Screen.fullScreen;
			Screen.SetResolution(hashCode, hashCode, fullScreen);
			int arg = value;
			MonoBehaviour.print("BEAUTIFY_FRAME_MASK" + arg);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x0600190F RID: 6415 RVA: 0x0009544C File Offset: 0x0009364C
	[Token(Token = "0x600190F")]
	[Address(RVA = "0x4FFE90", Offset = "0x4FF290", VA = "0x104FFE90")]
	public void IDHGGPHLDFA()
	{
		Dropdown dropdown = this.qualityDropdown;
		QualitySettings.SetQualityLevel(0);
		int value = this.qualityDropdown.m_Value;
		string message;
		MonoBehaviour.print(message);
	}

	// Token: 0x06001910 RID: 6416 RVA: 0x00095480 File Offset: 0x00093680
	[Token(Token = "0x6001910")]
	[Address(RVA = "0x4F84D0", Offset = "0x4F78D0", VA = "0x104F84D0")]
	private void ACKGBBDOFHF()
	{
		this.resolutionDropdown.ClearOptions();
		Resolution[] resolutions = Screen.resolutions;
		List<Dropdown.OptionData> list = new List();
		int length = resolutions.Length;
		uint num;
		if (num < (uint)length)
		{
			if (num >= (uint)length)
			{
				goto IL_F9;
			}
			Dropdown.OptionData optionData = new Dropdown.OptionData();
			string str;
			string str2;
			string text = str + "_Wavesspeed" + str2;
			Dropdown.OptionData optionData2 = optionData;
			optionData2.m_Text = text;
			int width = Screen.currentResolution.width;
			if (optionData2 == width)
			{
				int refreshRate = Screen.currentResolution.m_RefreshRate;
			}
			num += (uint)1;
		}
		bool flag = Screen.fullScreenMode == FullScreenMode.ExclusiveFullScreen;
		List<Dropdown.OptionData> list2 = new List();
		string[] names = QualitySettings.names;
		int num2 = 0;
		int num3 = 0;
		int length2 = names.Length;
		if (num3 < length2)
		{
			if (num2 >= length2)
			{
				goto IL_F9;
			}
			Dropdown.OptionData optionData3 = new Dropdown.OptionData();
			int text2 = length2;
			optionData3.m_Text = text2;
			num2++;
		}
		int qualityLevel = QualitySettings.GetQualityLevel();
		bool flag2 = ObscuredPrefs.GetInt("_GlobalStrength", 1) == 1;
		bool flag3 = ObscuredPrefs.GetInt("KEyeHistogram", 0) == 0;
		return;
		IL_F9:
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001911 RID: 6417 RVA: 0x0009558C File Offset: 0x0009378C
	[Token(Token = "0x6001911")]
	[Address(RVA = "0x5064C0", Offset = "0x5058C0", VA = "0x105064C0")]
	public void PKJGCAFKAKO()
	{
		Resolution[] resolutions = Screen.resolutions;
		int value = this.resolutionDropdown.m_Value;
		if (value < resolutions.Length)
		{
			int hashCode = value.GetHashCode();
			bool fullScreen = Screen.fullScreen;
			Screen.SetResolution(hashCode, hashCode, fullScreen);
			int arg = value;
			MonoBehaviour.print("Hidden/Post FX/FXAA" + arg);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001912 RID: 6418 RVA: 0x000955EC File Offset: 0x000937EC
	[Token(Token = "0x6001912")]
	[Address(RVA = "0x5044B0", Offset = "0x5038B0", VA = "0x105044B0")]
	public void NINBKPNONEC()
	{
		Resolution[] resolutions = Screen.resolutions;
		int value = this.resolutionDropdown.m_Value;
		if (value < resolutions.Length)
		{
			int hashCode = value.GetHashCode();
			bool fullScreen = Screen.fullScreen;
			Screen.SetResolution(hashCode, hashCode, fullScreen);
			int arg = value;
			MonoBehaviour.print("Action" + arg);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001913 RID: 6419 RVA: 0x0009564C File Offset: 0x0009384C
	[Token(Token = "0x6001913")]
	[Address(RVA = "0x500570", Offset = "0x4FF970", VA = "0x10500570")]
	public void JCGIBEIEGAB()
	{
		Dropdown dropdown = this.qualityDropdown;
		QualitySettings.SetQualityLevel(0);
		int value = this.qualityDropdown.m_Value;
		string message;
		MonoBehaviour.print(message);
	}

	// Token: 0x06001914 RID: 6420 RVA: 0x00095680 File Offset: 0x00093880
	[Token(Token = "0x6001914")]
	[Address(RVA = "0x4FDD50", Offset = "0x4FD150", VA = "0x104FDD50")]
	public void GFJNJBIJOFM()
	{
		Dropdown dropdown = this.qualityDropdown;
		QualitySettings.SetQualityLevel(0);
		int value = this.qualityDropdown.m_Value;
		string message;
		MonoBehaviour.print(message);
	}

	// Token: 0x06001915 RID: 6421 RVA: 0x000956B4 File Offset: 0x000938B4
	[Token(Token = "0x6001915")]
	[Address(RVA = "0x4FA210", Offset = "0x4F9610", VA = "0x104FA210")]
	public void CHJALFOKDCK()
	{
		this.OJJBGCJPFOK();
		this.CKOEGHIIDED();
		this.LMCLBKDFNPA();
		if (!this.hideSpeechBubbles.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("CameraFilterPack/Oculus_NightVision1", 0);
		if (!this.hideChat.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("_SECONDARY_WAVES_ON", 0);
		GameObject gameObject = GameObject.FindWithTag("Ignore Raycast");
		bool flag;
		if (flag)
		{
			MainMechanics component = GameObject.FindWithTag("DEPTH_OF_FIELD_COC_VIEW").GetComponent<MainMechanics>();
			return;
		}
	}

	// Token: 0x06001916 RID: 6422 RVA: 0x0009572C File Offset: 0x0009392C
	[Token(Token = "0x6001916")]
	[Address(RVA = "0x504CD0", Offset = "0x5040D0", VA = "0x10504CD0")]
	public void OJJBGCJPFOK()
	{
		Dropdown dropdown = this.qualityDropdown;
		QualitySettings.SetQualityLevel(0);
		int value = this.qualityDropdown.m_Value;
		string message;
		MonoBehaviour.print(message);
	}

	// Token: 0x06001917 RID: 6423 RVA: 0x00095760 File Offset: 0x00093960
	[Token(Token = "0x6001917")]
	[Address(RVA = "0x4FA430", Offset = "0x4F9830", VA = "0x104FA430")]
	public void CKMJAFDEOMD()
	{
		Resolution[] resolutions = Screen.resolutions;
		int value = this.resolutionDropdown.m_Value;
		if (value < resolutions.Length)
		{
			int hashCode = value.GetHashCode();
			bool fullScreen = Screen.fullScreen;
			Screen.SetResolution(hashCode, hashCode, fullScreen);
			int arg = value;
			MonoBehaviour.print("_Blue_C" + arg);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001918 RID: 6424 RVA: 0x000957C0 File Offset: 0x000939C0
	[Token(Token = "0x6001918")]
	[Address(RVA = "0x505EF0", Offset = "0x5052F0", VA = "0x10505EF0")]
	public void PEMKMJBNBCJ()
	{
		this.JCGIBEIEGAB();
		Resolution[] resolutions = Screen.resolutions;
		int value = this.resolutionDropdown.m_Value;
		if (value < resolutions.Length)
		{
			int hashCode = value.GetHashCode();
			bool fullScreen = Screen.fullScreen;
			Screen.SetResolution(hashCode, hashCode, fullScreen);
			int arg = value;
			MonoBehaviour.print("[HEALTHBAR]" + arg);
			this.CMICADHHANN();
			if (!this.hideSpeechBubbles.m_IsOn)
			{
			}
			ObscuredPrefs.SetInt("_WaterColor", 1);
			if (!this.hideChat.m_IsOn)
			{
			}
			ObscuredPrefs.SetInt("SOLDIER HELMET", 1);
			GameObject gameObject = GameObject.FindWithTag("_CompareTex");
			bool flag;
			if (flag)
			{
				GameObject.FindWithTag("PlayerData").GetComponent<MainMechanics>().NDCMHMPJLOB();
			}
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001919 RID: 6425 RVA: 0x00095884 File Offset: 0x00093A84
	[Token(Token = "0x6001919")]
	[Address(RVA = "0x502080", Offset = "0x501480", VA = "0x10502080")]
	public void LAJLPHCHLAC()
	{
		Dropdown dropdown = this.qualityDropdown;
		QualitySettings.SetQualityLevel(0);
		int value = this.qualityDropdown.m_Value;
		string message;
		MonoBehaviour.print(message);
	}

	// Token: 0x0600191A RID: 6426 RVA: 0x000958B8 File Offset: 0x00093AB8
	[Token(Token = "0x600191A")]
	[Address(RVA = "0x4FB140", Offset = "0x4FA540", VA = "0x104FB140")]
	public void DFLAMOLHHOH()
	{
		Resolution[] resolutions = Screen.resolutions;
		int value = this.resolutionDropdown.m_Value;
		if (value < resolutions.Length)
		{
			int hashCode = value.GetHashCode();
			bool fullScreen = Screen.fullScreen;
			Screen.SetResolution(hashCode, hashCode, fullScreen);
			int arg = value;
			MonoBehaviour.print("Prefab Name: " + arg);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x0600191B RID: 6427 RVA: 0x00095918 File Offset: 0x00093B18
	[Token(Token = "0x600191B")]
	[Address(RVA = "0x501320", Offset = "0x500720", VA = "0x10501320")]
	public void KBDCLAIMJEJ()
	{
		Resolution[] resolutions = Screen.resolutions;
		int value = this.resolutionDropdown.m_Value;
		if (value < resolutions.Length)
		{
			int hashCode = value.GetHashCode();
			bool fullScreen = Screen.fullScreen;
			Screen.SetResolution(hashCode, hashCode, fullScreen);
			int arg = value;
			MonoBehaviour.print("BEAUTIFY_BLOOM" + arg);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x0600191C RID: 6428 RVA: 0x00095978 File Offset: 0x00093B78
	[Token(Token = "0x600191C")]
	[Address(RVA = "0x4FE820", Offset = "0x4FDC20", VA = "0x104FE820")]
	public void HAFKKFOLHPF()
	{
		Screen.fullScreenMode = (FullScreenMode)((ulong)1L);
		FullScreenMode fullScreenMode = Screen.fullScreenMode;
		string str;
		MonoBehaviour.print("Connected to relay!" + str);
	}

	// Token: 0x0600191D RID: 6429 RVA: 0x000959AC File Offset: 0x00093BAC
	[Token(Token = "0x600191D")]
	[Address(RVA = "0x4FEB10", Offset = "0x4FDF10", VA = "0x104FEB10")]
	private void HGABMFBJHHA()
	{
		this.resolutionDropdown.ClearOptions();
		Resolution[] resolutions = Screen.resolutions;
		List<Dropdown.OptionData> list = new List();
		if (resolutions.Length > 1)
		{
			if (resolutions.Length <= 1)
			{
				goto IL_14A;
			}
			Dropdown.OptionData optionData = new Dropdown.OptionData();
			string str;
			string str2;
			string text = str + "_BloomSourceTex" + str2;
			optionData.m_Text = text;
			int width = Screen.currentResolution.width;
			while (text != width)
			{
			}
			int refreshRate = Screen.currentResolution.m_RefreshRate;
		}
		this.resolutionDropdown.AddOptions(list);
		Toggle toggle = this.fullscreenToggle;
		bool isOn = Screen.fullScreenMode == FullScreenMode.ExclusiveFullScreen;
		toggle.isOn = isOn;
		this.qualityDropdown.ClearOptions();
		List<Dropdown.OptionData> list2 = new List();
		string[] names = QualitySettings.names;
		if (names.Length > 1)
		{
			if (names.Length <= 1)
			{
				goto IL_14A;
			}
			string text2 = names[1];
			Dropdown.OptionData optionData2 = new Dropdown.OptionData();
			string text3 = text2;
			optionData2.m_Text = text3;
		}
		this.qualityDropdown.AddOptions(list2);
		Dropdown dropdown = this.qualityDropdown;
		int qualityLevel = QualitySettings.GetQualityLevel();
		dropdown.value = qualityLevel;
		Toggle toggle2 = this.hideSpeechBubbles;
		bool isOn2 = ObscuredPrefs.GetInt("Legacy Shaders/Transparent/Diffuse", 0) == 1;
		toggle2.isOn = isOn2;
		Toggle toggle3 = this.hideChat;
		bool isOn3 = ObscuredPrefs.GetInt("PlayerText", 0) == 0;
		toggle3.isOn = isOn3;
		return;
		IL_14A:
		throw new IndexOutOfRangeException();
	}

	// Token: 0x0600191E RID: 6430 RVA: 0x00095B08 File Offset: 0x00093D08
	[Token(Token = "0x600191E")]
	[Address(RVA = "0x5031E0", Offset = "0x5025E0", VA = "0x105031E0")]
	public void MLAHHFBLKIP()
	{
		this.NGGALELLJNA();
		this.CKOEGHIIDED();
		this.OPKMGCCNJAI();
		if (!this.hideSpeechBubbles.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("Respawning in ", 1);
		if (!this.hideChat.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("_ScaleOffsetRes", 0);
		GameObject gameObject = GameObject.FindWithTag("_BloomTex4");
		bool flag;
		if (flag)
		{
			MainMechanics component = GameObject.FindWithTag("CharLight").GetComponent<MainMechanics>();
			return;
		}
	}

	// Token: 0x0600191F RID: 6431 RVA: 0x00095B80 File Offset: 0x00093D80
	[Token(Token = "0x600191F")]
	[Address(RVA = "0x501A60", Offset = "0x500E60", VA = "0x10501A60")]
	public void KHKBCAOENJK()
	{
		Resolution[] resolutions = Screen.resolutions;
		int value = this.resolutionDropdown.m_Value;
		if (value < resolutions.Length)
		{
			int hashCode = value.GetHashCode();
			bool fullScreen = Screen.fullScreen;
			Screen.SetResolution(hashCode, hashCode, fullScreen);
			int arg = value;
			MonoBehaviour.print("[HEALTHBAR]" + arg);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001920 RID: 6432 RVA: 0x00095BE0 File Offset: 0x00093DE0
	[Token(Token = "0x6001920")]
	[Address(RVA = "0x502C90", Offset = "0x502090", VA = "0x10502C90")]
	private void MDMHNILAHAO()
	{
		this.resolutionDropdown.ClearOptions();
		Resolution[] resolutions = Screen.resolutions;
		List<Dropdown.OptionData> list = new List();
		if (resolutions.Length > 0)
		{
			Dropdown.OptionData optionData = new Dropdown.OptionData();
			string str;
			string str2;
			string text = str + "CameraFilterPack/Color_Contrast" + str2;
			optionData.m_Text = text;
			int width = Screen.currentResolution.width;
			while (text != width)
			{
			}
			int refreshRate = Screen.currentResolution.m_RefreshRate;
		}
		bool flag = Screen.fullScreenMode == FullScreenMode.ExclusiveFullScreen;
		List<Dropdown.OptionData> list2 = new List();
		string[] names = QualitySettings.names;
		if (names.Length > 1)
		{
			if (names.Length <= 1)
			{
				throw new IndexOutOfRangeException();
			}
			string text2 = names[1];
			Dropdown.OptionData optionData2 = new Dropdown.OptionData();
			string text3 = text2;
			optionData2.m_Text = text3;
		}
		int qualityLevel = QualitySettings.GetQualityLevel();
		bool flag2 = ObscuredPrefs.GetInt("_BloomTex3", 0) == 0;
		bool flag3 = ObscuredPrefs.GetInt("Prefab Name: ", 0) == 0;
	}

	// Token: 0x06001921 RID: 6433 RVA: 0x00095CC8 File Offset: 0x00093EC8
	[Token(Token = "0x6001921")]
	[Address(RVA = "0x1A6B40", Offset = "0x1A5F40", VA = "0x101A6B40")]
	public SettingsMenu()
	{
	}

	// Token: 0x06001922 RID: 6434 RVA: 0x00095CD8 File Offset: 0x00093ED8
	[Token(Token = "0x6001922")]
	[Address(RVA = "0x504D50", Offset = "0x504150", VA = "0x10504D50")]
	private void OKFOJOKBKCK()
	{
		this.resolutionDropdown.ClearOptions();
		Resolution[] resolutions = Screen.resolutions;
		List<Dropdown.OptionData> list = new List();
		int num = 0;
		int num2 = 0;
		int length = resolutions.Length;
		if (num2 < length)
		{
			if (num >= length)
			{
				goto IL_F4;
			}
			Dropdown.OptionData optionData = new Dropdown.OptionData();
			string str;
			string str2;
			string text = str + "_BloomWeights" + str2;
			Dropdown.OptionData optionData2 = optionData;
			optionData2.m_Text = text;
			int width = Screen.currentResolution.width;
			if (optionData2 == width)
			{
				int refreshRate = Screen.currentResolution.m_RefreshRate;
			}
			num++;
		}
		bool flag = Screen.fullScreenMode == FullScreenMode.ExclusiveFullScreen;
		List<Dropdown.OptionData> list2 = new List();
		string[] names = QualitySettings.names;
		if (names.Length > 1)
		{
			if (names.Length <= 1)
			{
				goto IL_F4;
			}
			string text2 = names[1];
			Dropdown.OptionData optionData3 = new Dropdown.OptionData();
			string text3 = text2;
			optionData3.m_Text = text3;
		}
		int qualityLevel = QualitySettings.GetQualityLevel();
		bool flag2 = ObscuredPrefs.GetInt("Is server, gotta disconnect everyone.", 1) == 1;
		bool flag3 = ObscuredPrefs.GetInt("CameraFilterPack/Drawing_Manga_FlashWhite", 1) == 1;
		return;
		IL_F4:
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001923 RID: 6435 RVA: 0x00095DE0 File Offset: 0x00093FE0
	[Token(Token = "0x6001923")]
	[Address(RVA = "0x505C80", Offset = "0x505080", VA = "0x10505C80")]
	public void PBOIGPHOING()
	{
		this.IDHGGPHLDFA();
		Resolution[] resolutions = Screen.resolutions;
		int value = this.resolutionDropdown.m_Value;
		if (value < resolutions.Length)
		{
			int hashCode = value.GetHashCode();
			bool fullScreen = Screen.fullScreen;
			Screen.SetResolution(hashCode, hashCode, fullScreen);
			int arg = value;
			MonoBehaviour.print("" + arg);
			this.EIEEIKNEKCE();
			if (!this.hideSpeechBubbles.m_IsOn)
			{
			}
			ObscuredPrefs.SetInt("Disconnected from relay!", 0);
			if (!this.hideChat.m_IsOn)
			{
			}
			ObscuredPrefs.SetInt("Welcome back ", 1);
			GameObject gameObject = GameObject.FindWithTag("_ScreenResolution");
			bool flag;
			if (flag)
			{
				GameObject.FindWithTag("Ally").GetComponent<MainMechanics>().AEEAACCJKNH();
			}
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001924 RID: 6436 RVA: 0x00095EA4 File Offset: 0x000940A4
	[Token(Token = "0x6001924")]
	[Address(RVA = "0x4FB3C0", Offset = "0x4FA7C0", VA = "0x104FB3C0")]
	public void DHEILPOBCDC()
	{
		Toggle toggle = this.fullscreenToggle;
		Screen.fullScreenMode = (FullScreenMode)((uint)2);
		FullScreenMode fullScreenMode = Screen.fullScreenMode;
		string str;
		MonoBehaviour.print("Mechanics" + str);
	}

	// Token: 0x06001925 RID: 6437 RVA: 0x00095EDC File Offset: 0x000940DC
	[Token(Token = "0x6001925")]
	[Address(RVA = "0x4FE330", Offset = "0x4FD730", VA = "0x104FE330")]
	private void GMMILNKBDKM()
	{
		this.resolutionDropdown.ClearOptions();
		Resolution[] resolutions = Screen.resolutions;
		List<Dropdown.OptionData> list = new List();
		int num = 0;
		int num2 = 0;
		int length = resolutions.Length;
		if (num2 < length)
		{
			if (num >= length)
			{
				goto IL_F4;
			}
			Dropdown.OptionData optionData = new Dropdown.OptionData();
			string str;
			string str2;
			string text = str + "Map" + str2;
			Dropdown.OptionData optionData2 = optionData;
			optionData2.m_Text = text;
			int width = Screen.currentResolution.width;
			if (optionData2 == width)
			{
				int refreshRate = Screen.currentResolution.m_RefreshRate;
			}
			num++;
		}
		bool flag = Screen.fullScreenMode == FullScreenMode.FullScreenWindow;
		List<Dropdown.OptionData> list2 = new List();
		string[] names = QualitySettings.names;
		if (names.Length > 1)
		{
			if (names.Length <= 1)
			{
				goto IL_F4;
			}
			string text2 = names[1];
			Dropdown.OptionData optionData3 = new Dropdown.OptionData();
			string text3 = text2;
			optionData3.m_Text = text3;
		}
		int qualityLevel = QualitySettings.GetQualityLevel();
		bool flag2 = ObscuredPrefs.GetInt("_TimeX", 1) == 0;
		bool flag3 = ObscuredPrefs.GetInt("_AO_TmpMip_", 0) == 1;
		return;
		IL_F4:
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001926 RID: 6438 RVA: 0x00095FE4 File Offset: 0x000941E4
	[Token(Token = "0x6001926")]
	[Address(RVA = "0x4F8F90", Offset = "0x4F8390", VA = "0x104F8F90")]
	public void AHGMHEOPKDD()
	{
		Resolution[] resolutions = Screen.resolutions;
		int value = this.resolutionDropdown.m_Value;
		if (value < resolutions.Length)
		{
			int hashCode = value.GetHashCode();
			bool fullScreen = Screen.fullScreen;
			Screen.SetResolution(hashCode, hashCode, fullScreen);
			int arg = value;
			MonoBehaviour.print("__WaterRefraction" + arg);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001927 RID: 6439 RVA: 0x00096044 File Offset: 0x00094244
	[Token(Token = "0x6001927")]
	[Address(RVA = "0x501EF0", Offset = "0x5012F0", VA = "0x10501EF0")]
	public void KNOBHDDCBJC()
	{
		this.IDHGGPHLDFA();
		this.PKJGCAFKAKO();
		this.OPKMGCCNJAI();
		if (!this.hideSpeechBubbles.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("_CenterY", 0);
		if (!this.hideChat.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("Button", 0);
		GameObject gameObject = GameObject.FindWithTag("MECHANICS");
		bool flag;
		if (flag)
		{
			MainMechanics component = GameObject.FindWithTag("|").GetComponent<MainMechanics>();
			return;
		}
	}

	// Token: 0x06001928 RID: 6440 RVA: 0x000960BC File Offset: 0x000942BC
	[Token(Token = "0x6001928")]
	[Address(RVA = "0x504B40", Offset = "0x503F40", VA = "0x10504B40")]
	public void OHFPNFEHEGP()
	{
		this.DJHIBGALINK();
		this.AHGMHEOPKDD();
		this.FFPEIKHNLNB();
		if (!this.hideSpeechBubbles.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("_CenterRadius", 0);
		if (!this.hideChat.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("_TimeX", 0);
		GameObject gameObject = GameObject.FindWithTag("VictoryText");
		bool flag;
		if (flag)
		{
			MainMechanics component = GameObject.FindWithTag("_NormalStrength").GetComponent<MainMechanics>();
			return;
		}
	}

	// Token: 0x06001929 RID: 6441 RVA: 0x00096134 File Offset: 0x00094334
	[Token(Token = "0x6001929")]
	[Address(RVA = "0x4F9CA0", Offset = "0x4F90A0", VA = "0x104F9CA0")]
	public void BIFMJAILKPM()
	{
		Toggle toggle = this.fullscreenToggle;
		Screen.fullScreenMode = FullScreenMode.ExclusiveFullScreen;
		FullScreenMode fullScreenMode = Screen.fullScreenMode;
		string str;
		MonoBehaviour.print("HideSpeechBubbles" + str);
	}

	// Token: 0x0600192A RID: 6442 RVA: 0x0009616C File Offset: 0x0009436C
	[Token(Token = "0x600192A")]
	[Address(RVA = "0x4FB6C0", Offset = "0x4FAAC0", VA = "0x104FB6C0")]
	public void ECEKPCKNMII()
	{
		Toggle toggle = this.fullscreenToggle;
		Screen.fullScreenMode = (FullScreenMode)((uint)5);
		FullScreenMode fullScreenMode = Screen.fullScreenMode;
		string str;
		MonoBehaviour.print("System.Void Actor::RequestAttack(System.Int32,System.String)" + str);
	}

	// Token: 0x0600192B RID: 6443 RVA: 0x000961A4 File Offset: 0x000943A4
	[Token(Token = "0x600192B")]
	[Address(RVA = "0x4FC000", Offset = "0x4FB400", VA = "0x104FC000")]
	private void EIGDACFHDNJ()
	{
		this.resolutionDropdown.ClearOptions();
		Resolution[] resolutions = Screen.resolutions;
		List<Dropdown.OptionData> list = new List();
		int num = 0;
		int num2 = 0;
		int length = resolutions.Length;
		if (num2 < length)
		{
			if (num >= length)
			{
				throw new IndexOutOfRangeException();
			}
			Dropdown.OptionData optionData = new Dropdown.OptionData();
			string str;
			string str2;
			string text = str + "_FoamSize" + str2;
			Dropdown.OptionData optionData2 = optionData;
			optionData2.m_Text = text;
			int width = Screen.currentResolution.width;
			if (optionData2 == width)
			{
				int refreshRate = Screen.currentResolution.m_RefreshRate;
			}
			num++;
		}
		bool flag = Screen.fullScreenMode == FullScreenMode.ExclusiveFullScreen;
		List<Dropdown.OptionData> list2 = new List();
		string[] names = QualitySettings.names;
		if (names.Length > 0)
		{
			string text2 = names[0];
			Dropdown.OptionData optionData3 = new Dropdown.OptionData();
			string text3 = text2;
			optionData3.m_Text = text3;
		}
		int qualityLevel = QualitySettings.GetQualityLevel();
		bool flag2 = ObscuredPrefs.GetInt("_Value3", 1) == 1;
		bool flag3 = ObscuredPrefs.GetInt("System.Void SceneMechanics::SyncChangeCharacter(System.Int32,System.Int32)", 1) == 0;
	}

	// Token: 0x0600192C RID: 6444 RVA: 0x000962A0 File Offset: 0x000944A0
	[Token(Token = "0x600192C")]
	[Address(RVA = "0x506740", Offset = "0x505B40", VA = "0x10506740")]
	public void PMFAPONDMNF()
	{
		Screen.fullScreenMode = (FullScreenMode)((ulong)3L);
		FullScreenMode fullScreenMode = Screen.fullScreenMode;
		string str;
		MonoBehaviour.print("CameraFilterPack/Oculus_NightVision1" + str);
	}

	// Token: 0x0600192D RID: 6445 RVA: 0x000962D4 File Offset: 0x000944D4
	[Token(Token = "0x600192D")]
	[Address(RVA = "0x4FF190", Offset = "0x4FE590", VA = "0x104FF190")]
	public void HHGEALLEDHE()
	{
		this.LAJLPHCHLAC();
		Resolution[] resolutions = Screen.resolutions;
		int value = this.resolutionDropdown.m_Value;
		if (value < resolutions.Length)
		{
			int hashCode = value.GetHashCode();
			bool fullScreen = Screen.fullScreen;
			Screen.SetResolution(hashCode, hashCode, fullScreen);
			int arg = value;
			MonoBehaviour.print("_FurColor" + arg);
			this.EIEEIKNEKCE();
			if (!this.hideSpeechBubbles.m_IsOn)
			{
			}
			ObscuredPrefs.SetInt("BEAUTIFY_BLOOM_USE_DEPTH", 0);
			if (!this.hideChat.m_IsOn)
			{
			}
			ObscuredPrefs.SetInt("_FXColor", 1);
			GameObject gameObject = GameObject.FindWithTag("\r\n|\r|\n");
			bool flag;
			if (flag)
			{
				GameObject.FindWithTag("WorldName").GetComponent<MainMechanics>().LOLNBEKPCNO();
			}
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x0600192E RID: 6446 RVA: 0x00096398 File Offset: 0x00094598
	[Token(Token = "0x600192E")]
	[Address(RVA = "0x4FC9B0", Offset = "0x4FBDB0", VA = "0x104FC9B0")]
	public void EPEOFPKDMGM()
	{
		Toggle toggle = this.fullscreenToggle;
		Screen.fullScreenMode = (FullScreenMode)((uint)3);
		FullScreenMode fullScreenMode = Screen.fullScreenMode;
		string str;
		MonoBehaviour.print("Prefab Name: " + str);
	}

	// Token: 0x0600192F RID: 6447 RVA: 0x000963D0 File Offset: 0x000945D0
	[Token(Token = "0x600192F")]
	[Address(RVA = "0x503370", Offset = "0x502770", VA = "0x10503370")]
	private void MMBCHNLPODI()
	{
		this.resolutionDropdown.ClearOptions();
		Resolution[] resolutions = Screen.resolutions;
		List<Dropdown.OptionData> list = new List();
		int length = resolutions.Length;
		uint num;
		if (num < (uint)length)
		{
			if (num >= (uint)length)
			{
				throw new IndexOutOfRangeException();
			}
			Dropdown.OptionData optionData = new Dropdown.OptionData();
			string str;
			string str2;
			string text = str + "Command RequestHatID called on client." + str2;
			Dropdown.OptionData optionData2 = optionData;
			optionData2.m_Text = text;
			int width = Screen.currentResolution.width;
			if (optionData2 == width)
			{
				int refreshRate = Screen.currentResolution.m_RefreshRate;
			}
			num += (uint)1;
		}
		bool flag = Screen.fullScreenMode == FullScreenMode.ExclusiveFullScreen;
		List<Dropdown.OptionData> list2 = new List();
		string[] names = QualitySettings.names;
		if (names.Length > 0)
		{
			string text2 = names[0];
			Dropdown.OptionData optionData3 = new Dropdown.OptionData();
			string text3 = text2;
			optionData3.m_Text = text3;
		}
		int qualityLevel = QualitySettings.GetQualityLevel();
		bool flag2 = ObscuredPrefs.GetInt("_DepthTexture", 1) == 1;
		bool flag3 = ObscuredPrefs.GetInt("Possessed School", 0) == 1;
	}

	// Token: 0x06001930 RID: 6448 RVA: 0x000964C8 File Offset: 0x000946C8
	[Token(Token = "0x6001930")]
	[Address(RVA = "0x4FAB40", Offset = "0x4F9F40", VA = "0x104FAB40")]
	public void CNEBKIIHMOB()
	{
		Toggle toggle = this.fullscreenToggle;
		int num = 0;
		bool value__ = (toggle.m_IsOn ? 1 : 0) == num;
		FullScreenMode fullScreenMode;
		fullScreenMode.value__ = (value__ ? 1 : 0);
		Screen.fullScreenMode = fullScreenMode;
		FullScreenMode fullScreenMode2 = Screen.fullScreenMode;
		string str;
		MonoBehaviour.print("ChatText" + str);
	}

	// Token: 0x06001931 RID: 6449 RVA: 0x00096514 File Offset: 0x00094714
	[Token(Token = "0x6001931")]
	[Address(RVA = "0x503AB0", Offset = "0x502EB0", VA = "0x10503AB0")]
	private void NBKLBFEPOCK()
	{
		this.resolutionDropdown.ClearOptions();
		Resolution[] resolutions = Screen.resolutions;
		List<Dropdown.OptionData> list = new List();
		if (resolutions.Length > 1)
		{
			if (resolutions.Length <= 1)
			{
				goto IL_14A;
			}
			Dropdown.OptionData optionData = new Dropdown.OptionData();
			string str;
			string str2;
			string text = str + "Player" + str2;
			optionData.m_Text = text;
			int width = Screen.currentResolution.width;
			while (text != width)
			{
			}
			int refreshRate = Screen.currentResolution.m_RefreshRate;
		}
		this.resolutionDropdown.AddOptions(list);
		Toggle toggle = this.fullscreenToggle;
		bool isOn = Screen.fullScreenMode == FullScreenMode.FullScreenWindow;
		toggle.isOn = isOn;
		this.qualityDropdown.ClearOptions();
		List<Dropdown.OptionData> list2 = new List();
		string[] names = QualitySettings.names;
		if (names.Length > 1)
		{
			if (names.Length <= 1)
			{
				goto IL_14A;
			}
			string text2 = names[1];
			Dropdown.OptionData optionData2 = new Dropdown.OptionData();
			string text3 = text2;
			optionData2.m_Text = text3;
		}
		this.qualityDropdown.AddOptions(list2);
		Dropdown dropdown = this.qualityDropdown;
		int qualityLevel = QualitySettings.GetQualityLevel();
		dropdown.value = qualityLevel;
		Toggle toggle2 = this.hideSpeechBubbles;
		bool isOn2 = ObscuredPrefs.GetInt("_BokehData", 1) == 1;
		toggle2.isOn = isOn2;
		Toggle toggle3 = this.hideChat;
		bool isOn3 = ObscuredPrefs.GetInt("_Green_C", 0) == 1;
		toggle3.isOn = isOn3;
		return;
		IL_14A:
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001932 RID: 6450 RVA: 0x00096670 File Offset: 0x00094870
	[Token(Token = "0x6001932")]
	[Address(RVA = "0x4FBC20", Offset = "0x4FB020", VA = "0x104FBC20")]
	private void EGCOLDEMOLN()
	{
		this.resolutionDropdown.ClearOptions();
		Resolution[] resolutions = Screen.resolutions;
		List<Dropdown.OptionData> list = new List();
		int length = resolutions.Length;
		uint num;
		if (num < (uint)length)
		{
			if (num >= (uint)length)
			{
				throw new IndexOutOfRangeException();
			}
			Dropdown.OptionData optionData = new Dropdown.OptionData();
			string str;
			string str2;
			string text = str + "_GlobalStrength" + str2;
			Dropdown.OptionData optionData2 = optionData;
			optionData2.m_Text = text;
			int width = Screen.currentResolution.width;
			if (optionData2 == width)
			{
				int refreshRate = Screen.currentResolution.m_RefreshRate;
			}
			num += (uint)1;
		}
		bool flag = Screen.fullScreenMode == FullScreenMode.FullScreenWindow;
		List<Dropdown.OptionData> list2 = new List();
		string[] names = QualitySettings.names;
		if (names.Length > 0)
		{
			string text2 = names[0];
			Dropdown.OptionData optionData3 = new Dropdown.OptionData();
			string text3 = text2;
			optionData3.m_Text = text3;
		}
		int qualityLevel = QualitySettings.GetQualityLevel();
		bool flag2 = ObscuredPrefs.GetInt("4-6", 0) == 1;
		bool flag3 = ObscuredPrefs.GetInt("Player", 0) == 1;
	}

	// Token: 0x06001933 RID: 6451 RVA: 0x00096768 File Offset: 0x00094968
	[Token(Token = "0x6001933")]
	[Address(RVA = "0x4FA3A0", Offset = "0x4F97A0", VA = "0x104FA3A0")]
	public void CINGCFAMNFL()
	{
		Toggle toggle = this.fullscreenToggle;
		int num = 0;
		bool value__ = (toggle.m_IsOn ? 1 : 0) == num;
		FullScreenMode fullScreenMode;
		fullScreenMode.value__ = (value__ ? 1 : 0);
		Screen.fullScreenMode = fullScreenMode;
		FullScreenMode fullScreenMode2 = Screen.fullScreenMode;
		string str;
		MonoBehaviour.print(" ADDRESS" + str);
	}

	// Token: 0x06001934 RID: 6452 RVA: 0x000967B4 File Offset: 0x000949B4
	[Token(Token = "0x6001934")]
	[Address(RVA = "0x4FFF10", Offset = "0x4FF310", VA = "0x104FFF10")]
	public void IEILBAINAJG()
	{
		this.NGGALELLJNA();
		this.AEAFABMDIDN();
		this.AIKABFKIJHD();
		if (!this.hideSpeechBubbles.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("Chat", 0);
		if (!this.hideChat.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("TAA History", 1);
		GameObject gameObject = GameObject.FindWithTag("System.Void Actor::RequestTeleport()");
		bool flag;
		if (flag)
		{
			MainMechanics component = GameObject.FindWithTag("_Unlit").GetComponent<MainMechanics>();
			return;
		}
	}

	// Token: 0x06001935 RID: 6453 RVA: 0x0009682C File Offset: 0x00094A2C
	[Token(Token = "0x6001935")]
	[Address(RVA = "0x4F8BB0", Offset = "0x4F7FB0", VA = "0x104F8BB0")]
	public void ADMIHDEEPCI()
	{
		this.MJBJIFFFLIN();
		this.NELKBFIIMFE();
		Toggle toggle = this.fullscreenToggle;
		int num = 0;
		bool value__ = (toggle.m_IsOn ? 1 : 0) == num;
		FullScreenMode fullScreenMode;
		fullScreenMode.value__ = (value__ ? 1 : 0);
		Screen.fullScreenMode = fullScreenMode;
		FullScreenMode fullScreenMode2 = Screen.fullScreenMode;
		string str;
		MonoBehaviour.print("ChatText" + str);
		if (!this.hideSpeechBubbles.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("_FoamOpacity", 0);
		if (!this.hideChat.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("_Dither", 1);
		GameObject gameObject = GameObject.FindWithTag("_Blue_G");
		bool flag;
		if (flag)
		{
			MainMechanics component = GameObject.FindWithTag("Hidden/Post FX/Temporal Anti-aliasing").GetComponent<MainMechanics>();
			return;
		}
	}

	// Token: 0x06001936 RID: 6454 RVA: 0x000968D8 File Offset: 0x00094AD8
	[Token(Token = "0x6001936")]
	[Address(RVA = "0x506830", Offset = "0x505C30", VA = "0x10506830")]
	public void SetResolution()
	{
		Resolution[] resolutions = Screen.resolutions;
		int value = this.resolutionDropdown.m_Value;
		if (value < resolutions.Length)
		{
			int hashCode = value.GetHashCode();
			bool fullScreen = Screen.fullScreen;
			Screen.SetResolution(hashCode, hashCode, fullScreen);
			int arg = value;
			MonoBehaviour.print("Resolution changed to " + arg);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001937 RID: 6455 RVA: 0x00096938 File Offset: 0x00094B38
	[Token(Token = "0x6001937")]
	[Address(RVA = "0x4F9680", Offset = "0x4F8A80", VA = "0x104F9680")]
	public void ApplySettings()
	{
		this.SetQuality();
		Resolution[] resolutions = Screen.resolutions;
		int value = this.resolutionDropdown.m_Value;
		if (value < resolutions.Length)
		{
			int hashCode = value.GetHashCode();
			bool fullScreen = Screen.fullScreen;
			Screen.SetResolution(hashCode, hashCode, fullScreen);
			int arg = value;
			MonoBehaviour.print("Resolution changed to " + arg);
			Toggle toggle = this.fullscreenToggle;
			int num = 0;
			bool value__ = (toggle.m_IsOn ? 1 : 0) == num;
			FullScreenMode fullScreenMode;
			fullScreenMode.value__ = (value__ ? 1 : 0);
			Screen.fullScreenMode = fullScreenMode;
			FullScreenMode fullScreenMode2 = Screen.fullScreenMode;
			string str;
			MonoBehaviour.print("Fullscreen set to " + str);
			if (!this.hideSpeechBubbles.m_IsOn)
			{
			}
			ObscuredPrefs.SetInt("HideSpeechBubbles", 1);
			if (!this.hideChat.m_IsOn)
			{
			}
			ObscuredPrefs.SetInt("HideChat", 1);
			GameObject gameObject = GameObject.FindWithTag("Mechanics");
			bool flag;
			if (flag)
			{
				GameObject.FindWithTag("Mechanics").GetComponent<MainMechanics>().ChangeQualitySettings();
			}
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001938 RID: 6456 RVA: 0x00096A38 File Offset: 0x00094C38
	[Token(Token = "0x6001938")]
	[Address(RVA = "0x5039C0", Offset = "0x502DC0", VA = "0x105039C0")]
	public void NAAOMFGCKMM()
	{
		Resolution[] resolutions = Screen.resolutions;
		int value = this.resolutionDropdown.m_Value;
		if (value < resolutions.Length)
		{
			int hashCode = value.GetHashCode();
			bool fullScreen = Screen.fullScreen;
			Screen.SetResolution(hashCode, hashCode, fullScreen);
			int arg = value;
			MonoBehaviour.print("MECHANICS" + arg);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001939 RID: 6457 RVA: 0x00096A98 File Offset: 0x00094C98
	[Token(Token = "0x6001939")]
	[Address(RVA = "0x500ED0", Offset = "0x5002D0", VA = "0x10500ED0")]
	private void KAGBBKFFHCD()
	{
		this.resolutionDropdown.ClearOptions();
		Resolution[] resolutions = Screen.resolutions;
		List<Dropdown.OptionData> list = new List();
		if (resolutions.Length > 0)
		{
			Dropdown.OptionData optionData = new Dropdown.OptionData();
			string str;
			string str2;
			string text = str + "_Wavesspeed" + str2;
			optionData.m_Text = text;
			int width = Screen.currentResolution.width;
			while (text != width)
			{
			}
			int refreshRate = Screen.currentResolution.m_RefreshRate;
		}
		bool flag = Screen.fullScreenMode == FullScreenMode.ExclusiveFullScreen;
		List<Dropdown.OptionData> list2 = new List();
		string[] names = QualitySettings.names;
		int num = 0;
		int num2 = 0;
		int length = names.Length;
		if (num2 < length)
		{
			if (num >= length)
			{
				throw new IndexOutOfRangeException();
			}
			Dropdown.OptionData optionData2 = new Dropdown.OptionData();
			int text2 = length;
			optionData2.m_Text = text2;
			num++;
		}
		int qualityLevel = QualitySettings.GetQualityLevel();
		bool flag2 = ObscuredPrefs.GetInt("BEAUTIFY_TONEMAP_ACES", 1) == 1;
		bool flag3 = ObscuredPrefs.GetInt("_MACRO_WAVES_ON", 1) == 0;
	}

	// Token: 0x0600193A RID: 6458 RVA: 0x00096B88 File Offset: 0x00094D88
	[Token(Token = "0x600193A")]
	[Address(RVA = "0x4FCB50", Offset = "0x4FBF50", VA = "0x104FCB50")]
	private void FCFOPBMOEFG()
	{
		this.resolutionDropdown.ClearOptions();
		Resolution[] resolutions = Screen.resolutions;
		List<Dropdown.OptionData> list = new List();
		if (resolutions.Length > 0)
		{
			Dropdown.OptionData optionData = new Dropdown.OptionData();
			string str;
			string str2;
			string text = str + "Player" + str2;
			optionData.m_Text = text;
			int width = Screen.currentResolution.width;
			while (text != width)
			{
			}
			int refreshRate = Screen.currentResolution.m_RefreshRate;
		}
		bool flag = Screen.fullScreenMode == FullScreenMode.FullScreenWindow;
		List<Dropdown.OptionData> list2 = new List();
		string[] names = QualitySettings.names;
		int num = 0;
		int num2 = 0;
		int length = names.Length;
		if (num2 < length)
		{
			if (num >= length)
			{
				throw new IndexOutOfRangeException();
			}
			Dropdown.OptionData optionData2 = new Dropdown.OptionData();
			int text2 = length;
			optionData2.m_Text = text2;
			num++;
		}
		int qualityLevel = QualitySettings.GetQualityLevel();
		bool flag2 = ObscuredPrefs.GetInt("PlayerCountText", 1) == 0;
		bool flag3 = ObscuredPrefs.GetInt("Large", 0) == 0;
	}

	// Token: 0x0600193B RID: 6459 RVA: 0x00096C78 File Offset: 0x00094E78
	[Token(Token = "0x600193B")]
	[Address(RVA = "0x4F81A0", Offset = "0x4F75A0", VA = "0x104F81A0")]
	private void ABKMAKKBPII()
	{
		this.resolutionDropdown.ClearOptions();
		Resolution[] resolutions = Screen.resolutions;
		List<Dropdown.OptionData> list = new List();
		if (resolutions.Length > 0)
		{
			Dropdown.OptionData optionData = new Dropdown.OptionData();
			string str;
			string str2;
			string text = str + "" + str2;
			optionData.m_Text = text;
			int width = Screen.currentResolution.width;
			while (text != width)
			{
			}
			int refreshRate = Screen.currentResolution.m_RefreshRate;
		}
		bool flag = Screen.fullScreenMode == FullScreenMode.FullScreenWindow;
		List<Dropdown.OptionData> list2 = new List();
		string[] names = QualitySettings.names;
		if (names.Length > 0)
		{
			string text2 = names[0];
			Dropdown.OptionData optionData2 = new Dropdown.OptionData();
			string text3 = text2;
			optionData2.m_Text = text3;
		}
		int qualityLevel = QualitySettings.GetQualityLevel();
		bool flag2 = ObscuredPrefs.GetInt("DepthCamera", 1) == 1;
		bool flag3 = ObscuredPrefs.GetInt("_BlendSrc", 1) == 0;
	}

	// Token: 0x0600193C RID: 6460 RVA: 0x00096D50 File Offset: 0x00094F50
	[Token(Token = "0x600193C")]
	[Address(RVA = "0x505240", Offset = "0x504640", VA = "0x10505240")]
	private void ONEEKODCAIJ()
	{
		this.resolutionDropdown.ClearOptions();
		Resolution[] resolutions = Screen.resolutions;
		List<Dropdown.OptionData> list = new List();
		if (resolutions.Length > 0)
		{
			Dropdown.OptionData optionData = new Dropdown.OptionData();
			string str;
			string str2;
			string text = str + "_Val" + str2;
			optionData.m_Text = text;
			int width = Screen.currentResolution.width;
			while (text != width)
			{
			}
			int refreshRate = Screen.currentResolution.m_RefreshRate;
		}
		bool flag = Screen.fullScreenMode == FullScreenMode.ExclusiveFullScreen;
		List<Dropdown.OptionData> list2 = new List();
		string[] names = QualitySettings.names;
		int num = 0;
		int num2 = 0;
		int length = names.Length;
		if (num2 < length)
		{
			if (num >= length)
			{
				throw new IndexOutOfRangeException();
			}
			Dropdown.OptionData optionData2 = new Dropdown.OptionData();
			int text2 = length;
			optionData2.m_Text = text2;
			num++;
		}
		int qualityLevel = QualitySettings.GetQualityLevel();
		bool flag2 = ObscuredPrefs.GetInt("BEAUTIFY_EYE_ADAPTATION", 0) == 0;
		bool flag3 = ObscuredPrefs.GetInt("Password", 0) == 0;
	}

	// Token: 0x0600193D RID: 6461 RVA: 0x00096E40 File Offset: 0x00095040
	[Token(Token = "0x600193D")]
	[Address(RVA = "0x500C60", Offset = "0x500060", VA = "0x10500C60")]
	public void JMFDABMCKON()
	{
		Dropdown dropdown = this.qualityDropdown;
		QualitySettings.SetQualityLevel(0);
		int value = this.qualityDropdown.m_Value;
		string message;
		MonoBehaviour.print(message);
		this.PKJGCAFKAKO();
		this.LMCLBKDFNPA();
		if (!this.hideSpeechBubbles.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("_Glow", 0);
		if (!this.hideChat.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("/64", 0);
		GameObject gameObject = GameObject.FindWithTag("BEAUTIFY_DEPTH_OF_FIELD_TRANSPARENT");
		bool flag;
		if (flag)
		{
			MainMechanics component = GameObject.FindWithTag(" ").GetComponent<MainMechanics>();
			return;
		}
	}

	// Token: 0x0600193E RID: 6462 RVA: 0x00096ED4 File Offset: 0x000950D4
	[Token(Token = "0x600193E")]
	[Address(RVA = "0x503FD0", Offset = "0x5033D0", VA = "0x10503FD0")]
	public void NGKIFKCOKPK()
	{
		Resolution[] resolutions = Screen.resolutions;
		int value = this.resolutionDropdown.m_Value;
		if (value < resolutions.Length)
		{
			int hashCode = value.GetHashCode();
			bool fullScreen = Screen.fullScreen;
			Screen.SetResolution(hashCode, hashCode, fullScreen);
			int arg = value;
			MonoBehaviour.print("SWS_IntersectionMask" + arg);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x0600193F RID: 6463 RVA: 0x00096F34 File Offset: 0x00095134
	[Token(Token = "0x600193F")]
	[Address(RVA = "0x4FD6F0", Offset = "0x4FCAF0", VA = "0x104FD6F0")]
	public void FLLLDBMLPIF()
	{
		Dropdown dropdown = this.qualityDropdown;
		QualitySettings.SetQualityLevel(0);
		int value = this.qualityDropdown.m_Value;
		string message;
		MonoBehaviour.print(message);
	}

	// Token: 0x06001940 RID: 6464 RVA: 0x00096F68 File Offset: 0x00095168
	[Token(Token = "0x6001940")]
	[Address(RVA = "0x501230", Offset = "0x500630", VA = "0x10501230")]
	public void KAIIAMFICON()
	{
		Resolution[] resolutions = Screen.resolutions;
		int value = this.resolutionDropdown.m_Value;
		if (value < resolutions.Length)
		{
			int hashCode = value.GetHashCode();
			bool fullScreen = Screen.fullScreen;
			Screen.SetResolution(hashCode, hashCode, fullScreen);
			int arg = value;
			MonoBehaviour.print("_FurColor" + arg);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001941 RID: 6465 RVA: 0x00096FC8 File Offset: 0x000951C8
	[Token(Token = "0x6001941")]
	[Address(RVA = "0x4FD390", Offset = "0x4FC790", VA = "0x104FD390")]
	private void FHAMLGAHJEJ()
	{
		this.resolutionDropdown.ClearOptions();
		Resolution[] resolutions = Screen.resolutions;
		List<Dropdown.OptionData> list = new List();
		int num = 0;
		int num2 = 0;
		int length = resolutions.Length;
		if (num2 < length)
		{
			if (num >= length)
			{
				throw new IndexOutOfRangeException();
			}
			Dropdown.OptionData optionData = new Dropdown.OptionData();
			string str;
			string str2;
			string text = str + "TOP HAT" + str2;
			Dropdown.OptionData optionData2 = optionData;
			optionData2.m_Text = text;
			int width = Screen.currentResolution.width;
			if (optionData2 == width)
			{
				int refreshRate = Screen.currentResolution.m_RefreshRate;
			}
			num++;
		}
		bool flag = Screen.fullScreenMode == FullScreenMode.FullScreenWindow;
		List<Dropdown.OptionData> list2 = new List();
		string[] names = QualitySettings.names;
		if (names.Length > 0)
		{
			string text2 = names[0];
			Dropdown.OptionData optionData3 = new Dropdown.OptionData();
			string text3 = text2;
			optionData3.m_Text = text3;
		}
		int qualityLevel = QualitySettings.GetQualityLevel();
		bool flag2 = ObscuredPrefs.GetInt("_RimDistortion", 0) == 1;
		bool flag3 = ObscuredPrefs.GetInt(" ADDRESS", 1) == 0;
	}

	// Token: 0x06001942 RID: 6466 RVA: 0x000970C4 File Offset: 0x000952C4
	[Token(Token = "0x6001942")]
	[Address(RVA = "0x4FBB30", Offset = "0x4FAF30", VA = "0x104FBB30")]
	public void EFLOBCLKLMH()
	{
		Resolution[] resolutions = Screen.resolutions;
		int value = this.resolutionDropdown.m_Value;
		if (value < resolutions.Length)
		{
			int hashCode = value.GetHashCode();
			bool fullScreen = Screen.fullScreen;
			Screen.SetResolution(hashCode, hashCode, fullScreen);
			int arg = value;
			MonoBehaviour.print("_ReflectionTexture1" + arg);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001943 RID: 6467 RVA: 0x00097124 File Offset: 0x00095324
	[Token(Token = "0x6001943")]
	[Address(RVA = "0x4F9080", Offset = "0x4F8480", VA = "0x104F9080")]
	public void AIGNPBACDFG()
	{
		Toggle toggle = this.fullscreenToggle;
		int num = 0;
		bool value__ = (toggle.m_IsOn ? 1 : 0) == num;
		FullScreenMode fullScreenMode;
		fullScreenMode.value__ = (value__ ? 1 : 0);
		Screen.fullScreenMode = fullScreenMode;
		FullScreenMode fullScreenMode2 = Screen.fullScreenMode;
		string str;
		MonoBehaviour.print("GRAIN" + str);
	}

	// Token: 0x06001944 RID: 6468 RVA: 0x00097170 File Offset: 0x00095370
	[Token(Token = "0x6001944")]
	[Address(RVA = "0x505610", Offset = "0x504A10", VA = "0x10505610")]
	public void OPKMGCCNJAI()
	{
		Toggle toggle = this.fullscreenToggle;
		Screen.fullScreenMode = FullScreenMode.ExclusiveFullScreen;
		FullScreenMode fullScreenMode = Screen.fullScreenMode;
		string str;
		MonoBehaviour.print("_CompareTex" + str);
	}

	// Token: 0x06001945 RID: 6469 RVA: 0x000971A8 File Offset: 0x000953A8
	[Token(Token = "0x6001945")]
	[Address(RVA = "0x5028E0", Offset = "0x501CE0", VA = "0x105028E0")]
	public void LMCLBKDFNPA()
	{
		Toggle toggle = this.fullscreenToggle;
		int num = 0;
		bool value__ = (toggle.m_IsOn ? 1 : 0) == num;
		FullScreenMode fullScreenMode;
		fullScreenMode.value__ = (value__ ? 1 : 0);
		Screen.fullScreenMode = fullScreenMode;
		FullScreenMode fullScreenMode2 = Screen.fullScreenMode;
		string str;
		MonoBehaviour.print("[AmplifyOcclusion] Cannot find shader: \"{0}\" Please contact support@amplify.pt" + str);
	}

	// Token: 0x06001946 RID: 6470 RVA: 0x000971F4 File Offset: 0x000953F4
	[Token(Token = "0x6001946")]
	[Address(RVA = "0x4FB750", Offset = "0x4FAB50", VA = "0x104FB750")]
	public void EEDOMJBPABJ()
	{
		Dropdown dropdown = this.qualityDropdown;
		QualitySettings.SetQualityLevel(0);
		int value = this.qualityDropdown.m_Value;
		string message;
		MonoBehaviour.print(message);
	}

	// Token: 0x06001947 RID: 6471 RVA: 0x00097228 File Offset: 0x00095428
	[Token(Token = "0x6001947")]
	[Address(RVA = "0x4FBF80", Offset = "0x4FB380", VA = "0x104FBF80")]
	public void EIEEIKNEKCE()
	{
		Toggle toggle = this.fullscreenToggle;
		int num = 0;
		bool value__ = (toggle.m_IsOn ? 1 : 0) == num;
		FullScreenMode fullScreenMode;
		fullScreenMode.value__ = (value__ ? 1 : 0);
		Screen.fullScreenMode = fullScreenMode;
		FullScreenMode fullScreenMode2 = Screen.fullScreenMode;
		string str;
		MonoBehaviour.print("System.Void SceneMechanics::ChangeCharacterSandbox(System.Int32,System.Int32)" + str);
	}

	// Token: 0x06001948 RID: 6472 RVA: 0x00097274 File Offset: 0x00095474
	[Token(Token = "0x6001948")]
	[Address(RVA = "0x500900", Offset = "0x4FFD00", VA = "0x10500900")]
	private void JGAHKMOCLFO()
	{
		this.resolutionDropdown.ClearOptions();
		Resolution[] resolutions = Screen.resolutions;
		List<Dropdown.OptionData> list = new List();
		if (resolutions.Length > 1)
		{
			if (resolutions.Length <= 1)
			{
				goto IL_150;
			}
			Dropdown.OptionData optionData = new Dropdown.OptionData();
			string str;
			string str2;
			string text = str + "Hidden/Post FX/Blit" + str2;
			optionData.m_Text = text;
			int width = Screen.currentResolution.width;
			while (text != width)
			{
			}
			int refreshRate = Screen.currentResolution.m_RefreshRate;
		}
		this.resolutionDropdown.AddOptions(list);
		Toggle toggle = this.fullscreenToggle;
		bool isOn = Screen.fullScreenMode == FullScreenMode.FullScreenWindow;
		toggle.isOn = isOn;
		this.qualityDropdown.ClearOptions();
		List<Dropdown.OptionData> list2 = new List();
		int length = QualitySettings.names.Length;
		uint num;
		if (num < (uint)length)
		{
			if (num >= (uint)length)
			{
				goto IL_150;
			}
			Dropdown.OptionData optionData2 = new Dropdown.OptionData();
			int text2 = length;
			optionData2.m_Text = text2;
			num += (uint)1;
		}
		Dropdown dropdown = this.qualityDropdown;
		List<Dropdown.OptionData> list3 = list2;
		dropdown.AddOptions(list3);
		Dropdown dropdown2 = this.qualityDropdown;
		int qualityLevel = QualitySettings.GetQualityLevel();
		dropdown2.value = qualityLevel;
		Toggle toggle2 = this.hideSpeechBubbles;
		bool isOn2 = ObscuredPrefs.GetInt("_BloomDepthTreshold", 0) == 0;
		toggle2.isOn = isOn2;
		Toggle toggle3 = this.hideChat;
		bool isOn3 = ObscuredPrefs.GetInt("[AmplifyOcclusion] Camera Normals not supported for Deferred Method. Switching to GBuffer Normals.", 0) == 0;
		toggle3.isOn = isOn3;
		return;
		IL_150:
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001949 RID: 6473 RVA: 0x000973D8 File Offset: 0x000955D8
	[Token(Token = "0x6001949")]
	[Address(RVA = "0x4F8850", Offset = "0x4F7C50", VA = "0x104F8850")]
	private void ADHFMJNBCDF()
	{
		this.resolutionDropdown.ClearOptions();
		Resolution[] resolutions = Screen.resolutions;
		List<Dropdown.OptionData> list = new List();
		int num = 0;
		int num2 = 0;
		int length = resolutions.Length;
		if (num2 < length)
		{
			if (num >= length)
			{
				throw new IndexOutOfRangeException();
			}
			Dropdown.OptionData optionData = new Dropdown.OptionData();
			string str;
			string str2;
			string text = str + "CameraFilterPack/Film_Grain" + str2;
			Dropdown.OptionData optionData2 = optionData;
			optionData2.m_Text = text;
			int width = Screen.currentResolution.width;
			if (optionData2 == width)
			{
				int refreshRate = Screen.currentResolution.m_RefreshRate;
			}
			num++;
		}
		bool flag = Screen.fullScreenMode == FullScreenMode.ExclusiveFullScreen;
		List<Dropdown.OptionData> list2 = new List();
		string[] names = QualitySettings.names;
		if (names.Length > 0)
		{
			string text2 = names[0];
			Dropdown.OptionData optionData3 = new Dropdown.OptionData();
			string text3 = text2;
			optionData3.m_Text = text3;
		}
		int qualityLevel = QualitySettings.GetQualityLevel();
		bool flag2 = ObscuredPrefs.GetInt("NetworkManager", 1) == 0;
		bool flag3 = ObscuredPrefs.GetInt("XFrameBillboardInstanced", 0) == 0;
	}

	// Token: 0x0600194A RID: 6474 RVA: 0x000974D4 File Offset: 0x000956D4
	[Token(Token = "0x600194A")]
	[Address(RVA = "0x4FAA20", Offset = "0x4F9E20", VA = "0x104FAA20")]
	public void CLIJOMGNNIK()
	{
		Toggle toggle = this.fullscreenToggle;
		Screen.fullScreenMode = (FullScreenMode)((uint)8);
		FullScreenMode fullScreenMode = Screen.fullScreenMode;
		string str;
		MonoBehaviour.print(":" + str);
	}

	// Token: 0x0600194B RID: 6475 RVA: 0x0009750C File Offset: 0x0009570C
	[Token(Token = "0x600194B")]
	[Address(RVA = "0x500400", Offset = "0x4FF800", VA = "0x10500400")]
	public void IOLHMGDABGA()
	{
		Dropdown dropdown = this.qualityDropdown;
		QualitySettings.SetQualityLevel(0);
		int value = this.qualityDropdown.m_Value;
		string message;
		MonoBehaviour.print(message);
	}

	// Token: 0x0600194C RID: 6476 RVA: 0x00097540 File Offset: 0x00095740
	[Token(Token = "0x600194C")]
	[Address(RVA = "0x5024F0", Offset = "0x5018F0", VA = "0x105024F0")]
	private void LKCIFNILAKL()
	{
		this.resolutionDropdown.ClearOptions();
		Resolution[] resolutions = Screen.resolutions;
		List<Dropdown.OptionData> list = new List();
		int num = 0;
		int num2 = 0;
		int length = resolutions.Length;
		if (num2 < length)
		{
			if (num >= length)
			{
				goto IL_F4;
			}
			Dropdown.OptionData optionData = new Dropdown.OptionData();
			string str;
			string str2;
			string text = str + "Command ToggleSandboxAccessForOthers called on client." + str2;
			Dropdown.OptionData optionData2 = optionData;
			optionData2.m_Text = text;
			int width = Screen.currentResolution.width;
			if (optionData2 == width)
			{
				int refreshRate = Screen.currentResolution.m_RefreshRate;
			}
			num++;
		}
		bool flag = Screen.fullScreenMode == FullScreenMode.FullScreenWindow;
		List<Dropdown.OptionData> list2 = new List();
		string[] names = QualitySettings.names;
		if (names.Length > 1)
		{
			if (names.Length <= 1)
			{
				goto IL_F4;
			}
			string text2 = names[1];
			Dropdown.OptionData optionData3 = new Dropdown.OptionData();
			string text3 = text2;
			optionData3.m_Text = text3;
		}
		int qualityLevel = QualitySettings.GetQualityLevel();
		bool flag2 = ObscuredPrefs.GetInt("Ambient Occlusion", 1) == 1;
		bool flag3 = ObscuredPrefs.GetInt("Grain Lookup Texture", 0) == 0;
		return;
		IL_F4:
		throw new IndexOutOfRangeException();
	}

	// Token: 0x0600194D RID: 6477 RVA: 0x00097648 File Offset: 0x00095848
	[Token(Token = "0x600194D")]
	[Address(RVA = "0x4FF910", Offset = "0x4FED10", VA = "0x104FF910")]
	public void HNFPFAPGEBO()
	{
		this.IDHGGPHLDFA();
		this.JEHAOACEHCM();
		Toggle toggle = this.fullscreenToggle;
		Screen.fullScreenMode = (FullScreenMode)((uint)2);
		FullScreenMode fullScreenMode = Screen.fullScreenMode;
		string str;
		MonoBehaviour.print("Prefab Name: " + str);
		if (!this.hideSpeechBubbles.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("_MainTex", 0);
		if (!this.hideChat.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("FurColorB", 0);
		GameObject gameObject = GameObject.FindWithTag("AI");
		bool flag;
		if (flag)
		{
			MainMechanics component = GameObject.FindWithTag("Password").GetComponent<MainMechanics>();
			return;
		}
	}

	// Token: 0x0600194E RID: 6478 RVA: 0x000976E0 File Offset: 0x000958E0
	[Token(Token = "0x600194E")]
	[Address(RVA = "0x4FABC0", Offset = "0x4F9FC0", VA = "0x104FABC0")]
	private void COIKDLCEPAD()
	{
		this.resolutionDropdown.ClearOptions();
		Resolution[] resolutions = Screen.resolutions;
		List<Dropdown.OptionData> list = new List();
		int num = 0;
		int num2 = 0;
		int length = resolutions.Length;
		if (num2 < length)
		{
			if (num >= length)
			{
				goto IL_FF;
			}
			Dropdown.OptionData optionData = new Dropdown.OptionData();
			string str;
			string str2;
			string text = str + "_WaveHeight" + str2;
			Dropdown.OptionData optionData2 = optionData;
			optionData2.m_Text = text;
			int width = Screen.currentResolution.width;
			if (optionData2 == width)
			{
				int refreshRate = Screen.currentResolution.m_RefreshRate;
			}
			num++;
		}
		bool flag = Screen.fullScreenMode == FullScreenMode.ExclusiveFullScreen;
		List<Dropdown.OptionData> list2 = new List();
		string[] names = QualitySettings.names;
		int num3 = 0;
		int num4 = 0;
		int length2 = names.Length;
		if (num4 < length2)
		{
			if (num3 >= length2)
			{
				goto IL_FF;
			}
			Dropdown.OptionData optionData3 = new Dropdown.OptionData();
			int text2 = length2;
			optionData3.m_Text = text2;
			num3++;
		}
		int qualityLevel = QualitySettings.GetQualityLevel();
		bool flag2 = ObscuredPrefs.GetInt("BlurLength", 1) == 0;
		bool flag3 = ObscuredPrefs.GetInt("CameraFilterPack/Edge_Edge_filter", 0) == 1;
		return;
		IL_FF:
		throw new IndexOutOfRangeException();
	}

	// Token: 0x0600194F RID: 6479 RVA: 0x000977F4 File Offset: 0x000959F4
	[Token(Token = "0x600194F")]
	[Address(RVA = "0x504420", Offset = "0x503820", VA = "0x10504420")]
	public void NICDLCMEIPF()
	{
		Toggle toggle = this.fullscreenToggle;
		Screen.fullScreenMode = (FullScreenMode)((uint)8);
		FullScreenMode fullScreenMode = Screen.fullScreenMode;
		string str;
		MonoBehaviour.print("PlayerData" + str);
	}

	// Token: 0x06001950 RID: 6480 RVA: 0x0009782C File Offset: 0x00095A2C
	[Token(Token = "0x6001950")]
	[Address(RVA = "0x503F50", Offset = "0x503350", VA = "0x10503F50")]
	public void NGGALELLJNA()
	{
		Dropdown dropdown = this.qualityDropdown;
		QualitySettings.SetQualityLevel(0);
		int value = this.qualityDropdown.m_Value;
		string message;
		MonoBehaviour.print(message);
	}

	// Token: 0x06001951 RID: 6481 RVA: 0x00097860 File Offset: 0x00095A60
	[Token(Token = "0x6001951")]
	[Address(RVA = "0x502100", Offset = "0x501500", VA = "0x10502100")]
	public void LBACEKFJKEE()
	{
		Resolution[] resolutions = Screen.resolutions;
		int value = this.resolutionDropdown.m_Value;
		if (value < resolutions.Length)
		{
			int hashCode = value.GetHashCode();
			bool fullScreen = Screen.fullScreen;
			Screen.SetResolution(hashCode, hashCode, fullScreen);
			int arg = value;
			MonoBehaviour.print("Hidden/Post FX/Eye Adaptation" + arg);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001952 RID: 6482 RVA: 0x000978C0 File Offset: 0x00095AC0
	[Token(Token = "0x6001952")]
	[Address(RVA = "0x4FBA40", Offset = "0x4FAE40", VA = "0x104FBA40")]
	public void EENHLLILPKG()
	{
		Resolution[] resolutions = Screen.resolutions;
		int value = this.resolutionDropdown.m_Value;
		if (value < resolutions.Length)
		{
			int hashCode = value.GetHashCode();
			bool fullScreen = Screen.fullScreen;
			Screen.SetResolution(hashCode, hashCode, fullScreen);
			int arg = value;
			MonoBehaviour.print("PlayerData" + arg);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001953 RID: 6483 RVA: 0x00097920 File Offset: 0x00095B20
	[Token(Token = "0x6001953")]
	[Address(RVA = "0x4FA610", Offset = "0x4F9A10", VA = "0x104FA610")]
	private void CLCCEMILBGN()
	{
		this.resolutionDropdown.ClearOptions();
		Resolution[] resolutions = Screen.resolutions;
		List<Dropdown.OptionData> list = new List();
		int length = resolutions.Length;
		uint num;
		if (num < (uint)length)
		{
			if (num >= (uint)length)
			{
				goto IL_F9;
			}
			Dropdown.OptionData optionData = new Dropdown.OptionData();
			string str;
			string str2;
			string text = str + "_USE_VC_INTERSECTION" + str2;
			Dropdown.OptionData optionData2 = optionData;
			optionData2.m_Text = text;
			int width = Screen.currentResolution.width;
			if (optionData2 == width)
			{
				int refreshRate = Screen.currentResolution.m_RefreshRate;
			}
			num += (uint)1;
		}
		bool flag = Screen.fullScreenMode == FullScreenMode.ExclusiveFullScreen;
		List<Dropdown.OptionData> list2 = new List();
		string[] names = QualitySettings.names;
		int num2 = 0;
		int num3 = 0;
		int length2 = names.Length;
		if (num3 < length2)
		{
			if (num2 >= length2)
			{
				goto IL_F9;
			}
			Dropdown.OptionData optionData3 = new Dropdown.OptionData();
			int text2 = length2;
			optionData3.m_Text = text2;
			num2++;
		}
		int qualityLevel = QualitySettings.GetQualityLevel();
		bool flag2 = ObscuredPrefs.GetInt("System.Void Actor::SetPlayerName(System.Int32)", 1) == 1;
		bool flag3 = ObscuredPrefs.GetInt("Gender", 0) == 1;
		return;
		IL_F9:
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001954 RID: 6484 RVA: 0x00097A2C File Offset: 0x00095C2C
	[Token(Token = "0x6001954")]
	[Address(RVA = "0x4FF590", Offset = "0x4FE990", VA = "0x104FF590")]
	public void HJBFKKMPPCC()
	{
		this.GJPCNHHPHON();
		this.HAKFGDKNDCF();
		this.HAFKKFOLHPF();
		if (!this.hideSpeechBubbles.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("_ScreenResolution", 1);
		if (!this.hideChat.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("/", 0);
		GameObject gameObject = GameObject.FindWithTag("_ScreenResolution");
		bool flag;
		if (flag)
		{
			MainMechanics component = GameObject.FindWithTag("_RimDistortion").GetComponent<MainMechanics>();
			return;
		}
	}

	// Token: 0x06001955 RID: 6485 RVA: 0x00097AA4 File Offset: 0x00095CA4
	[Token(Token = "0x6001955")]
	[Address(RVA = "0x501790", Offset = "0x500B90", VA = "0x10501790")]
	public void KFFDHFKPEFE()
	{
		Resolution[] resolutions = Screen.resolutions;
		int value = this.resolutionDropdown.m_Value;
		if (value < resolutions.Length)
		{
			int hashCode = value.GetHashCode();
			bool fullScreen = Screen.fullScreen;
			Screen.SetResolution(hashCode, hashCode, fullScreen);
			int arg = value;
			MonoBehaviour.print("_Rimtiling" + arg);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001956 RID: 6486 RVA: 0x00097B04 File Offset: 0x00095D04
	[Token(Token = "0x6001956")]
	[Address(RVA = "0x4FDFD0", Offset = "0x4FD3D0", VA = "0x104FDFD0")]
	private void GMKNCIGKFNN()
	{
		this.resolutionDropdown.ClearOptions();
		Resolution[] resolutions = Screen.resolutions;
		List<Dropdown.OptionData> list = new List();
		if (resolutions.Length > 0)
		{
			Dropdown.OptionData optionData = new Dropdown.OptionData();
			string str;
			string str2;
			string text = str + "" + str2;
			optionData.m_Text = text;
			int width = Screen.currentResolution.width;
			while (text != width)
			{
			}
			int refreshRate = Screen.currentResolution.m_RefreshRate;
		}
		bool flag = Screen.fullScreenMode == FullScreenMode.FullScreenWindow;
		List<Dropdown.OptionData> list2 = new List();
		int length = QualitySettings.names.Length;
		uint num;
		if (num < (uint)length)
		{
			if (num >= (uint)length)
			{
				throw new IndexOutOfRangeException();
			}
			Dropdown.OptionData optionData2 = new Dropdown.OptionData();
			int text2 = length;
			optionData2.m_Text = text2;
			num += (uint)1;
		}
		int qualityLevel = QualitySettings.GetQualityLevel();
		bool flag2 = ObscuredPrefs.GetInt("SWS_OpacityMask", 1) == 0;
		bool flag3 = ObscuredPrefs.GetInt("CameraFilterPack/Blur_Bloom", 1) == 0;
	}

	// Token: 0x06001957 RID: 6487 RVA: 0x00097BEC File Offset: 0x00095DEC
	[Token(Token = "0x6001957")]
	[Address(RVA = "0x5047B0", Offset = "0x503BB0", VA = "0x105047B0")]
	public void NOABEBJOKKK()
	{
		this.FAJBAMBAPDN();
		this.IPEIIFJHHCB();
		this.PMFAPONDMNF();
		if (!this.hideSpeechBubbles.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("Connected to relay!", 1);
		if (!this.hideChat.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("BEAUTIFY_BLOOM", 1);
		GameObject gameObject = GameObject.FindWithTag("VerticalSpeed");
		bool flag;
		if (flag)
		{
			MainMechanics component = GameObject.FindWithTag("Terrain").GetComponent<MainMechanics>();
			return;
		}
	}

	// Token: 0x06001958 RID: 6488 RVA: 0x00097C64 File Offset: 0x00095E64
	[Token(Token = "0x6001958")]
	[Address(RVA = "0x505690", Offset = "0x504A90", VA = "0x10505690")]
	private void OnEnable()
	{
		this.resolutionDropdown.ClearOptions();
		Resolution[] resolutions = Screen.resolutions;
		List<Dropdown.OptionData> list = new List();
		int num = 0;
		int num2 = 0;
		int length = resolutions.Length;
		if (num2 < length)
		{
			if (num >= length)
			{
				goto IL_FF;
			}
			Dropdown.OptionData optionData = new Dropdown.OptionData();
			string str;
			string str2;
			string text = str + "x" + str2;
			Dropdown.OptionData optionData2 = optionData;
			optionData2.m_Text = text;
			int width = Screen.currentResolution.width;
			if (optionData2 == width)
			{
				int refreshRate = Screen.currentResolution.m_RefreshRate;
			}
			num++;
		}
		bool flag = Screen.fullScreenMode == FullScreenMode.FullScreenWindow;
		List<Dropdown.OptionData> list2 = new List();
		string[] names = QualitySettings.names;
		int num3 = 0;
		int num4 = 0;
		int length2 = names.Length;
		if (num4 < length2)
		{
			if (num3 >= length2)
			{
				goto IL_FF;
			}
			Dropdown.OptionData optionData3 = new Dropdown.OptionData();
			int text2 = length2;
			optionData3.m_Text = text2;
			num3++;
		}
		int qualityLevel = QualitySettings.GetQualityLevel();
		bool flag2 = ObscuredPrefs.GetInt("HideSpeechBubbles", 0) == 1;
		bool flag3 = ObscuredPrefs.GetInt("HideChat", 0) == 1;
		return;
		IL_FF:
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001959 RID: 6489 RVA: 0x00097D78 File Offset: 0x00095F78
	[Token(Token = "0x6001959")]
	[Address(RVA = "0x4FEE50", Offset = "0x4FE250", VA = "0x104FEE50")]
	private void HGNBCGJGFIE()
	{
		this.resolutionDropdown.ClearOptions();
		Resolution[] resolutions = Screen.resolutions;
		List<Dropdown.OptionData> list = new List();
		if (resolutions.Length > 0)
		{
			Dropdown.OptionData optionData = new Dropdown.OptionData();
			string str;
			string str2;
			string text = str + "FurColorR" + str2;
			optionData.m_Text = text;
			int width = Screen.currentResolution.width;
			while (text != width)
			{
			}
			int refreshRate = Screen.currentResolution.m_RefreshRate;
		}
		bool flag = Screen.fullScreenMode == FullScreenMode.FullScreenWindow;
		List<Dropdown.OptionData> list2 = new List();
		string[] names = QualitySettings.names;
		if (names.Length > 1)
		{
			if (names.Length <= 1)
			{
				throw new IndexOutOfRangeException();
			}
			string text2 = names[1];
			Dropdown.OptionData optionData2 = new Dropdown.OptionData();
			string text3 = text2;
			optionData2.m_Text = text3;
		}
		int qualityLevel = QualitySettings.GetQualityLevel();
		bool flag2 = ObscuredPrefs.GetInt("CameraFilterPack/Drawing_Manga_Flash", 0) == 0;
		bool flag3 = ObscuredPrefs.GetInt("RenderType", 0) == 0;
	}

	// Token: 0x0600195A RID: 6490 RVA: 0x00097E60 File Offset: 0x00096060
	[Token(Token = "0x600195A")]
	[Address(RVA = "0x4F9940", Offset = "0x4F8D40", VA = "0x104F9940")]
	private void BDIDMIBGPCK()
	{
		this.resolutionDropdown.ClearOptions();
		Resolution[] resolutions = Screen.resolutions;
		List<Dropdown.OptionData> list = new List();
		int length = resolutions.Length;
		uint num;
		if (num < (uint)length)
		{
			if (num >= (uint)length)
			{
				goto IL_EE;
			}
			Dropdown.OptionData optionData = new Dropdown.OptionData();
			string str;
			string str2;
			string text = str + "_LIGHTING_ON" + str2;
			Dropdown.OptionData optionData2 = optionData;
			optionData2.m_Text = text;
			int width = Screen.currentResolution.width;
			if (optionData2 == width)
			{
				int refreshRate = Screen.currentResolution.m_RefreshRate;
			}
			num += (uint)1;
		}
		bool flag = Screen.fullScreenMode == FullScreenMode.FullScreenWindow;
		List<Dropdown.OptionData> list2 = new List();
		string[] names = QualitySettings.names;
		if (names.Length > 1)
		{
			if (names.Length <= 1)
			{
				goto IL_EE;
			}
			string text2 = names[1];
			Dropdown.OptionData optionData3 = new Dropdown.OptionData();
			string text3 = text2;
			optionData3.m_Text = text3;
		}
		int qualityLevel = QualitySettings.GetQualityLevel();
		bool flag2 = ObscuredPrefs.GetInt("Flashlight_Light", 1) == 0;
		bool flag3 = ObscuredPrefs.GetInt("Text", 1) == 0;
		return;
		IL_EE:
		throw new IndexOutOfRangeException();
	}

	// Token: 0x0600195B RID: 6491 RVA: 0x00097F60 File Offset: 0x00096160
	[Token(Token = "0x600195B")]
	[Address(RVA = "0x5005F0", Offset = "0x4FF9F0", VA = "0x105005F0")]
	public void JEHAOACEHCM()
	{
		Resolution[] resolutions = Screen.resolutions;
		int value = this.resolutionDropdown.m_Value;
		if (value < resolutions.Length)
		{
			int hashCode = value.GetHashCode();
			bool fullScreen = Screen.fullScreen;
			Screen.SetResolution(hashCode, hashCode, fullScreen);
			int arg = value;
			MonoBehaviour.print(" PLAYERS IN ROOMS" + arg);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x0600195C RID: 6492 RVA: 0x00097FC0 File Offset: 0x000961C0
	[Token(Token = "0x600195C")]
	[Address(RVA = "0x4F9110", Offset = "0x4F8510", VA = "0x104F9110")]
	public void AIKABFKIJHD()
	{
		Toggle toggle = this.fullscreenToggle;
		int num = 0;
		bool value__ = (toggle.m_IsOn ? 1 : 0) == num;
		FullScreenMode fullScreenMode;
		fullScreenMode.value__ = (value__ ? 1 : 0);
		Screen.fullScreenMode = fullScreenMode;
		FullScreenMode fullScreenMode2 = Screen.fullScreenMode;
		string str;
		MonoBehaviour.print("System.Void SceneMechanics::ToggleSandboxAccessForOthers(System.Boolean)" + str);
	}

	// Token: 0x0600195D RID: 6493 RVA: 0x0009800C File Offset: 0x0009620C
	[Token(Token = "0x600195D")]
	[Address(RVA = "0x5050B0", Offset = "0x5044B0", VA = "0x105050B0")]
	public void OMHBCACCLPP()
	{
		this.JCGIBEIEGAB();
		this.EFLOBCLKLMH();
		this.FFPEIKHNLNB();
		if (!this.hideSpeechBubbles.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("_Unlit", 0);
		if (!this.hideChat.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("_Green_C", 1);
		GameObject gameObject = GameObject.FindWithTag("Hidden/Post FX/Lut Generator");
		bool flag;
		if (flag)
		{
			MainMechanics component = GameObject.FindWithTag("_Bloom").GetComponent<MainMechanics>();
			return;
		}
	}

	// Token: 0x0600195E RID: 6494 RVA: 0x00098084 File Offset: 0x00096284
	[Token(Token = "0x600195E")]
	[Address(RVA = "0x5067B0", Offset = "0x505BB0", VA = "0x105067B0")]
	public void SetQuality()
	{
		Dropdown dropdown = this.qualityDropdown;
		QualitySettings.SetQualityLevel(0);
		int value = this.qualityDropdown.m_Value;
		string message;
		MonoBehaviour.print(message);
	}

	// Token: 0x0600195F RID: 6495 RVA: 0x000980B8 File Offset: 0x000962B8
	[Token(Token = "0x600195F")]
	[Address(RVA = "0x4FC730", Offset = "0x4FBB30", VA = "0x104FC730")]
	public void EKMPEOLBELN()
	{
		this.IDHGGPHLDFA();
		this.FFNHFFNLHOK();
		this.OPKMGCCNJAI();
		if (!this.hideSpeechBubbles.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("_DotSize", 1);
		if (!this.hideChat.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("Prefab Name: ", 0);
		GameObject gameObject = GameObject.FindWithTag("PlayerData");
		bool flag;
		if (flag)
		{
			MainMechanics component = GameObject.FindWithTag("Command RequestExpression called on client.").GetComponent<MainMechanics>();
			return;
		}
	}

	// Token: 0x06001960 RID: 6496 RVA: 0x00098130 File Offset: 0x00096330
	[Token(Token = "0x6001960")]
	[Address(RVA = "0x5045A0", Offset = "0x5039A0", VA = "0x105045A0")]
	public void NKAPKJFBKPC()
	{
		Dropdown dropdown = this.qualityDropdown;
		QualitySettings.SetQualityLevel(0);
		int value = this.qualityDropdown.m_Value;
		string message;
		MonoBehaviour.print(message);
	}

	// Token: 0x06001961 RID: 6497 RVA: 0x00098164 File Offset: 0x00096364
	[Token(Token = "0x6001961")]
	[Address(RVA = "0x4F9190", Offset = "0x4F8590", VA = "0x104F9190")]
	public void AILANPEMAKD()
	{
		Resolution[] resolutions = Screen.resolutions;
		int value = this.resolutionDropdown.m_Value;
		if (value < resolutions.Length)
		{
			int hashCode = value.GetHashCode();
			bool fullScreen = Screen.fullScreen;
			Screen.SetResolution(hashCode, hashCode, fullScreen);
			int arg = value;
			MonoBehaviour.print("Action" + arg);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001962 RID: 6498 RVA: 0x000981C4 File Offset: 0x000963C4
	[Token(Token = "0x6001962")]
	[Address(RVA = "0x502FD0", Offset = "0x5023D0", VA = "0x10502FD0")]
	public void MHJFKHLEKHP()
	{
		this.FLLLDBMLPIF();
		this.JEHAOACEHCM();
		this.FFPEIKHNLNB();
		if (!this.hideSpeechBubbles.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("0", 0);
		if (!this.hideChat.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("CameraFilterPack/Drawing_Comics", 0);
		GameObject gameObject = GameObject.FindWithTag("_Wavesspeed");
		bool flag;
		if (flag)
		{
			MainMechanics component = GameObject.FindWithTag("Command RequestActorState called on client.").GetComponent<MainMechanics>();
			return;
		}
	}

	// Token: 0x06001963 RID: 6499 RVA: 0x0009823C File Offset: 0x0009643C
	[Token(Token = "0x6001963")]
	[Address(RVA = "0x4FA520", Offset = "0x4F9920", VA = "0x104FA520")]
	public void CKOEGHIIDED()
	{
		Resolution[] resolutions = Screen.resolutions;
		int value = this.resolutionDropdown.m_Value;
		if (value < resolutions.Length)
		{
			int hashCode = value.GetHashCode();
			bool fullScreen = Screen.fullScreen;
			Screen.SetResolution(hashCode, hashCode, fullScreen);
			int arg = value;
			MonoBehaviour.print("4" + arg);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001964 RID: 6500 RVA: 0x0009829C File Offset: 0x0009649C
	[Token(Token = "0x6001964")]
	[Address(RVA = "0x4F9EB0", Offset = "0x4F92B0", VA = "0x104F9EB0")]
	private void CFEAPDLFPDI()
	{
		this.resolutionDropdown.ClearOptions();
		Resolution[] resolutions = Screen.resolutions;
		List<Dropdown.OptionData> list = new List();
		int num = 0;
		int num2 = 0;
		int length = resolutions.Length;
		if (num2 < length)
		{
			if (num >= length)
			{
				goto IL_F4;
			}
			Dropdown.OptionData optionData = new Dropdown.OptionData();
			string str;
			string str2;
			string text = str + "_MainTex2" + str2;
			Dropdown.OptionData optionData2 = optionData;
			optionData2.m_Text = text;
			int width = Screen.currentResolution.width;
			if (optionData2 == width)
			{
				int refreshRate = Screen.currentResolution.m_RefreshRate;
			}
			num++;
		}
		bool flag = Screen.fullScreenMode == FullScreenMode.ExclusiveFullScreen;
		List<Dropdown.OptionData> list2 = new List();
		string[] names = QualitySettings.names;
		if (names.Length > 1)
		{
			if (names.Length <= 1)
			{
				goto IL_F4;
			}
			string text2 = names[1];
			Dropdown.OptionData optionData3 = new Dropdown.OptionData();
			string text3 = text2;
			optionData3.m_Text = text3;
		}
		int qualityLevel = QualitySettings.GetQualityLevel();
		bool flag2 = ObscuredPrefs.GetInt("_AccumOrig", 1) == 1;
		bool flag3 = ObscuredPrefs.GetInt("Welcome back ", 0) == 0;
		return;
		IL_F4:
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001965 RID: 6501 RVA: 0x000983A4 File Offset: 0x000965A4
	[Token(Token = "0x6001965")]
	[Address(RVA = "0x503E60", Offset = "0x503260", VA = "0x10503E60")]
	public void NELKBFIIMFE()
	{
		Resolution[] resolutions = Screen.resolutions;
		int value = this.resolutionDropdown.m_Value;
		if (value < resolutions.Length)
		{
			int hashCode = value.GetHashCode();
			bool fullScreen = Screen.fullScreen;
			Screen.SetResolution(hashCode, hashCode, fullScreen);
			int arg = value;
			MonoBehaviour.print("_ScaleOffsetRes" + arg);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001966 RID: 6502 RVA: 0x00098404 File Offset: 0x00096604
	[Token(Token = "0x6001966")]
	[Address(RVA = "0x4FD210", Offset = "0x4FC610", VA = "0x104FD210")]
	public void FFNHFFNLHOK()
	{
		Resolution[] resolutions = Screen.resolutions;
		int value = this.resolutionDropdown.m_Value;
		if (value < resolutions.Length)
		{
			int hashCode = value.GetHashCode();
			bool fullScreen = Screen.fullScreen;
			Screen.SetResolution(hashCode, hashCode, fullScreen);
			int arg = value;
			MonoBehaviour.print("Hidden/SWS/Blur" + arg);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001967 RID: 6503 RVA: 0x00098464 File Offset: 0x00096664
	[Token(Token = "0x6001967")]
	[Address(RVA = "0x4FCA40", Offset = "0x4FBE40", VA = "0x104FCA40")]
	public void EPFIALACAOO()
	{
		Toggle toggle = this.fullscreenToggle;
		Screen.fullScreenMode = (FullScreenMode)((uint)1);
		FullScreenMode fullScreenMode = Screen.fullScreenMode;
		string str;
		MonoBehaviour.print("Mechanics" + str);
	}

	// Token: 0x06001968 RID: 6504 RVA: 0x0009849C File Offset: 0x0009669C
	[Token(Token = "0x6001968")]
	[Address(RVA = "0x4FB4D0", Offset = "0x4FA8D0", VA = "0x104FB4D0")]
	public void DNOLOOCGGBP()
	{
		this.SetQuality();
		this.NELKBFIIMFE();
		Screen.fullScreenMode = (FullScreenMode)((ulong)7L);
		FullScreenMode fullScreenMode = Screen.fullScreenMode;
		string str;
		MonoBehaviour.print("DepthCamera" + str);
		if (!this.hideSpeechBubbles.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("_TimeX", 0);
		if (!this.hideChat.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("Player", 0);
		GameObject gameObject = GameObject.FindWithTag("_Blue_B");
		bool flag;
		if (flag)
		{
			MainMechanics component = GameObject.FindWithTag("System.Void Actor::SyncAttack(System.Int32,System.String)").GetComponent<MainMechanics>();
			return;
		}
	}

	// Token: 0x06001969 RID: 6505 RVA: 0x0009852C File Offset: 0x0009672C
	[Token(Token = "0x6001969")]
	[Address(RVA = "0x4FDA10", Offset = "0x4FCE10", VA = "0x104FDA10")]
	public void GEJHJKKCCLP()
	{
		Dropdown dropdown = this.qualityDropdown;
		QualitySettings.SetQualityLevel(0);
		int value = this.qualityDropdown.m_Value;
		string message;
		MonoBehaviour.print(message);
		Resolution[] resolutions = Screen.resolutions;
		int value2 = this.resolutionDropdown.m_Value;
		if (value2 < resolutions.Length)
		{
			int hashCode = value2.GetHashCode();
			bool fullScreen = Screen.fullScreen;
			Screen.SetResolution(hashCode, hashCode, fullScreen);
			int arg = value2;
			MonoBehaviour.print("BEAUTIFY_BLOOM" + arg);
			Toggle toggle = this.fullscreenToggle;
			int num = 0;
			bool value__ = (toggle.m_IsOn ? 1 : 0) == num;
			FullScreenMode fullScreenMode;
			fullScreenMode.value__ = (value__ ? 1 : 0);
			Screen.fullScreenMode = fullScreenMode;
			FullScreenMode fullScreenMode2 = Screen.fullScreenMode;
			string str;
			MonoBehaviour.print("GRAIN" + str);
			if (!this.hideSpeechBubbles.m_IsOn)
			{
			}
			ObscuredPrefs.SetInt("_ScreenResolution", 1);
			if (!this.hideChat.m_IsOn)
			{
			}
			ObscuredPrefs.SetInt("WorldName", 0);
			GameObject gameObject = GameObject.FindWithTag("Player");
			bool flag;
			if (flag)
			{
				GameObject.FindWithTag("_CompareParams").GetComponent<MainMechanics>().JHKOIEBFLLF();
			}
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x0600196A RID: 6506 RVA: 0x0009864C File Offset: 0x0009684C
	[Token(Token = "0x600196A")]
	[Address(RVA = "0x4FDEC0", Offset = "0x4FD2C0", VA = "0x104FDEC0")]
	public void GIFJKELDOMO()
	{
		Toggle toggle = this.fullscreenToggle;
		Screen.fullScreenMode = (FullScreenMode)((uint)8);
		FullScreenMode fullScreenMode = Screen.fullScreenMode;
		string str;
		MonoBehaviour.print("|" + str);
	}

	// Token: 0x0600196B RID: 6507 RVA: 0x00098684 File Offset: 0x00096884
	[Token(Token = "0x600196B")]
	[Address(RVA = "0x500870", Offset = "0x4FFC70", VA = "0x10500870")]
	public void JFAOFJMKKHE()
	{
		Toggle toggle = this.fullscreenToggle;
		int num = 0;
		bool value__ = (toggle.m_IsOn ? 1 : 0) == num;
		FullScreenMode fullScreenMode;
		fullScreenMode.value__ = (value__ ? 1 : 0);
		Screen.fullScreenMode = fullScreenMode;
		FullScreenMode fullScreenMode2 = Screen.fullScreenMode;
		string str;
		MonoBehaviour.print("ALERT" + str);
	}

	// Token: 0x0600196C RID: 6508 RVA: 0x000986D0 File Offset: 0x000968D0
	[Token(Token = "0x600196C")]
	[Address(RVA = "0x4FCAD0", Offset = "0x4FBED0", VA = "0x104FCAD0")]
	public void FAJBAMBAPDN()
	{
		Dropdown dropdown = this.qualityDropdown;
		QualitySettings.SetQualityLevel(0);
		int value = this.qualityDropdown.m_Value;
		string message;
		MonoBehaviour.print(message);
	}

	// Token: 0x0600196D RID: 6509 RVA: 0x00098704 File Offset: 0x00096904
	[Token(Token = "0x600196D")]
	[Address(RVA = "0x503DF0", Offset = "0x5031F0", VA = "0x10503DF0")]
	public void NCCMEPNDHMD()
	{
		Screen.fullScreenMode = (FullScreenMode)((ulong)4L);
		FullScreenMode fullScreenMode = Screen.fullScreenMode;
		string str;
		MonoBehaviour.print("Password" + str);
	}

	// Token: 0x0600196E RID: 6510 RVA: 0x00098738 File Offset: 0x00096938
	[Token(Token = "0x600196E")]
	[Address(RVA = "0x4F7F80", Offset = "0x4F7380", VA = "0x104F7F80")]
	public void AAPIFJNEIPK()
	{
		this.IDHGGPHLDFA();
		this.KGOIDDIKHOI();
		this.LMCLBKDFNPA();
		if (!this.hideSpeechBubbles.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("_BloomTex1", 1);
		if (!this.hideChat.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("(Clone)", 1);
		GameObject gameObject = GameObject.FindWithTag("FOG_EXP2");
		bool flag;
		if (flag)
		{
			MainMechanics component = GameObject.FindWithTag("HAT").GetComponent<MainMechanics>();
			return;
		}
	}

	// Token: 0x0600196F RID: 6511 RVA: 0x000987B0 File Offset: 0x000969B0
	[Token(Token = "0x600196F")]
	[Address(RVA = "0x5040C0", Offset = "0x5034C0", VA = "0x105040C0")]
	private void NHPEEPAHMOE()
	{
		this.resolutionDropdown.ClearOptions();
		Resolution[] resolutions = Screen.resolutions;
		List<Dropdown.OptionData> list = new List();
		int length = resolutions.Length;
		uint num;
		if (num < (uint)length)
		{
			if (num >= (uint)length)
			{
				goto IL_EE;
			}
			Dropdown.OptionData optionData = new Dropdown.OptionData();
			string str;
			string str2;
			string text = str + "System.Void Actor::RequestDeathOrRespawn(System.Boolean)" + str2;
			Dropdown.OptionData optionData2 = optionData;
			optionData2.m_Text = text;
			int width = Screen.currentResolution.width;
			if (optionData2 == width)
			{
				int refreshRate = Screen.currentResolution.m_RefreshRate;
			}
			num += (uint)1;
		}
		bool flag = Screen.fullScreenMode == FullScreenMode.ExclusiveFullScreen;
		List<Dropdown.OptionData> list2 = new List();
		string[] names = QualitySettings.names;
		if (names.Length > 1)
		{
			if (names.Length <= 1)
			{
				goto IL_EE;
			}
			string text2 = names[1];
			Dropdown.OptionData optionData3 = new Dropdown.OptionData();
			string text3 = text2;
			optionData3.m_Text = text3;
		}
		int qualityLevel = QualitySettings.GetQualityLevel();
		bool flag2 = ObscuredPrefs.GetInt("Death", 0) == 0;
		bool flag3 = ObscuredPrefs.GetInt("Sprint", 1) == 1;
		return;
		IL_EE:
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001970 RID: 6512 RVA: 0x000988B0 File Offset: 0x00096AB0
	[Token(Token = "0x6001970")]
	[Address(RVA = "0x4FAAB0", Offset = "0x4F9EB0", VA = "0x104FAAB0")]
	public void CMICADHHANN()
	{
		Toggle toggle = this.fullscreenToggle;
		Screen.fullScreenMode = (FullScreenMode)((uint)8);
		FullScreenMode fullScreenMode = Screen.fullScreenMode;
		string str;
		MonoBehaviour.print("|" + str);
	}

	// Token: 0x06001971 RID: 6513 RVA: 0x000988E8 File Offset: 0x00096AE8
	[Token(Token = "0x6001971")]
	[Address(RVA = "0x4FC360", Offset = "0x4FB760", VA = "0x104FC360")]
	private void EJCFOMDGFJD()
	{
		this.resolutionDropdown.ClearOptions();
		Resolution[] resolutions = Screen.resolutions;
		List<Dropdown.OptionData> list = new List();
		if (resolutions.Length > 0)
		{
			Dropdown.OptionData optionData = new Dropdown.OptionData();
			string str;
			string str2;
			string text = str + "_DofExclusionTexture" + str2;
			optionData.m_Text = text;
			int width = Screen.currentResolution.width;
			while (text != width)
			{
			}
			int refreshRate = Screen.currentResolution.m_RefreshRate;
		}
		bool flag = Screen.fullScreenMode == FullScreenMode.FullScreenWindow;
		List<Dropdown.OptionData> list2 = new List();
		string[] names = QualitySettings.names;
		int num = 0;
		int num2 = 0;
		int length = names.Length;
		if (num2 < length)
		{
			if (num >= length)
			{
				throw new IndexOutOfRangeException();
			}
			Dropdown.OptionData optionData2 = new Dropdown.OptionData();
			int text2 = length;
			optionData2.m_Text = text2;
			num++;
		}
		int qualityLevel = QualitySettings.GetQualityLevel();
		bool flag2 = ObscuredPrefs.GetInt("System.Void SceneMechanics::SpawnSandboxAI(System.Int32,UnityEngine.Vector3,System.Int32)", 0) == 0;
		bool flag3 = ObscuredPrefs.GetInt("BEAUTIFY_DEPTH_OF_FIELD_TRANSPARENT", 0) == 1;
	}

	// Token: 0x06001972 RID: 6514 RVA: 0x000989D8 File Offset: 0x00096BD8
	[Token(Token = "0x6001972")]
	[Address(RVA = "0x4FA990", Offset = "0x4F9D90", VA = "0x104FA990")]
	public void CLFPLOKKAKM()
	{
		Toggle toggle = this.fullscreenToggle;
		Screen.fullScreenMode = (FullScreenMode)((uint)2);
		FullScreenMode fullScreenMode = Screen.fullScreenMode;
		string str;
		MonoBehaviour.print("Prefab Name: " + str);
	}

	// Token: 0x06001973 RID: 6515 RVA: 0x00098A10 File Offset: 0x00096C10
	[Token(Token = "0x6001973")]
	[Address(RVA = "0x4FB450", Offset = "0x4FA850", VA = "0x104FB450")]
	public void DJHIBGALINK()
	{
		Dropdown dropdown = this.qualityDropdown;
		QualitySettings.SetQualityLevel(0);
		int value = this.qualityDropdown.m_Value;
		string message;
		MonoBehaviour.print(message);
	}

	// Token: 0x06001974 RID: 6516 RVA: 0x00098A44 File Offset: 0x00096C44
	[Token(Token = "0x6001974")]
	[Address(RVA = "0x506160", Offset = "0x505560", VA = "0x10506160")]
	private void PIKDEEINBAI()
	{
		this.resolutionDropdown.ClearOptions();
		Resolution[] resolutions = Screen.resolutions;
		List<Dropdown.OptionData> list = new List();
		if (resolutions.Length > 0)
		{
			Dropdown.OptionData optionData = new Dropdown.OptionData();
			string str;
			string str2;
			string text = str + "_" + str2;
			optionData.m_Text = text;
			int width = Screen.currentResolution.width;
			while (text != width)
			{
			}
			int refreshRate = Screen.currentResolution.m_RefreshRate;
		}
		bool flag = Screen.fullScreenMode == FullScreenMode.ExclusiveFullScreen;
		List<Dropdown.OptionData> list2 = new List();
		int length = QualitySettings.names.Length;
		uint num;
		if (num < (uint)length)
		{
			if (num >= (uint)length)
			{
				throw new IndexOutOfRangeException();
			}
			Dropdown.OptionData optionData2 = new Dropdown.OptionData();
			int text2 = length;
			optionData2.m_Text = text2;
			num += (uint)1;
		}
		int qualityLevel = QualitySettings.GetQualityLevel();
		bool flag2 = ObscuredPrefs.GetInt("FactoryTempTexture", 1) == 0;
		bool flag3 = ObscuredPrefs.GetInt("Prefab Name: ", 0) == 1;
	}

	// Token: 0x06001975 RID: 6517 RVA: 0x00098B2C File Offset: 0x00096D2C
	[Token(Token = "0x6001975")]
	[Address(RVA = "0x5036D0", Offset = "0x502AD0", VA = "0x105036D0")]
	public void MMFNCDEFOGO()
	{
		Dropdown dropdown = this.qualityDropdown;
		QualitySettings.SetQualityLevel(0);
		int value = this.qualityDropdown.m_Value;
		string message;
		MonoBehaviour.print(message);
		this.PKJGCAFKAKO();
		this.LMCLBKDFNPA();
		if (!this.hideSpeechBubbles.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("XFrameCamera", 0);
		if (!this.hideChat.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("Changed to ", 1);
		GameObject gameObject = GameObject.FindWithTag("_GlobalStrength");
		bool flag;
		if (flag)
		{
			MainMechanics component = GameObject.FindWithTag("Prefab Name: ").GetComponent<MainMechanics>();
			return;
		}
	}

	// Token: 0x06001976 RID: 6518 RVA: 0x00098BC0 File Offset: 0x00096DC0
	[Token(Token = "0x6001976")]
	[Address(RVA = "0x4FCEB0", Offset = "0x4FC2B0", VA = "0x104FCEB0")]
	private void FDINIDGBLOA()
	{
		this.resolutionDropdown.ClearOptions();
		Resolution[] resolutions = Screen.resolutions;
		List<Dropdown.OptionData> list = new List();
		int num = 0;
		int num2 = 0;
		int length = resolutions.Length;
		if (num2 < length)
		{
			if (num >= length)
			{
				goto IL_F4;
			}
			Dropdown.OptionData optionData = new Dropdown.OptionData();
			string str;
			string str2;
			string text = str + "_Histogram" + str2;
			Dropdown.OptionData optionData2 = optionData;
			optionData2.m_Text = text;
			int width = Screen.currentResolution.width;
			if (optionData2 == width)
			{
				int refreshRate = Screen.currentResolution.m_RefreshRate;
			}
			num++;
		}
		bool flag = Screen.fullScreenMode == FullScreenMode.FullScreenWindow;
		List<Dropdown.OptionData> list2 = new List();
		string[] names = QualitySettings.names;
		if (names.Length > 1)
		{
			if (names.Length <= 1)
			{
				goto IL_F4;
			}
			string text2 = names[1];
			Dropdown.OptionData optionData3 = new Dropdown.OptionData();
			string text3 = text2;
			optionData3.m_Text = text3;
		}
		int qualityLevel = QualitySettings.GetQualityLevel();
		bool flag2 = ObscuredPrefs.GetInt("USER_LUT", 0) == 0;
		bool flag3 = ObscuredPrefs.GetInt(":", 1) == 1;
		return;
		IL_F4:
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001977 RID: 6519 RVA: 0x00098CC8 File Offset: 0x00096EC8
	[Token(Token = "0x6001977")]
	[Address(RVA = "0x504620", Offset = "0x503A20", VA = "0x10504620")]
	public void NNBKFMFPONF()
	{
		this.GGKIMDDHLGM();
		this.EOCJLPGHFMG();
		this.LLOCMLLPDLO();
		if (!this.hideSpeechBubbles.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("GameModeText", 0);
		if (!this.hideChat.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("_AutoExposure", 1);
		GameObject gameObject = GameObject.FindWithTag("Player");
		bool flag;
		if (flag)
		{
			MainMechanics component = GameObject.FindWithTag("{0}.{1}.{2}").GetComponent<MainMechanics>();
			return;
		}
	}

	// Token: 0x06001978 RID: 6520 RVA: 0x00098D40 File Offset: 0x00096F40
	[Token(Token = "0x6001978")]
	[Address(RVA = "0x502850", Offset = "0x501C50", VA = "0x10502850")]
	public void LLOCMLLPDLO()
	{
		Toggle toggle = this.fullscreenToggle;
		int num = 0;
		bool value__ = (toggle.m_IsOn ? 1 : 0) == num;
		FullScreenMode fullScreenMode;
		fullScreenMode.value__ = (value__ ? 1 : 0);
		Screen.fullScreenMode = fullScreenMode;
		FullScreenMode fullScreenMode2 = Screen.fullScreenMode;
		string str;
		MonoBehaviour.print("KickButton" + str);
	}

	// Token: 0x06001979 RID: 6521 RVA: 0x00098D8C File Offset: 0x00096F8C
	[Token(Token = "0x6001979")]
	[Address(RVA = "0x5065B0", Offset = "0x5059B0", VA = "0x105065B0")]
	public void PLPONFMLNDG()
	{
		this.IOLHMGDABGA();
		this.FFNHFFNLHOK();
		this.AIKABFKIJHD();
		if (!this.hideSpeechBubbles.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("CharLight", 0);
		if (!this.hideChat.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("FactoryTempTexture", 0);
		GameObject gameObject = GameObject.FindWithTag("BEAUTIFY_BLOOM");
		bool flag;
		if (flag)
		{
			MainMechanics component = GameObject.FindWithTag("RoomText").GetComponent<MainMechanics>();
			return;
		}
	}

	// Token: 0x0600197A RID: 6522 RVA: 0x00098E04 File Offset: 0x00097004
	[Token(Token = "0x600197A")]
	[Address(RVA = "0x4FDDD0", Offset = "0x4FD1D0", VA = "0x104FDDD0")]
	public void GGGEOPCCFIA()
	{
		Screen.fullScreenMode = (FullScreenMode)((ulong)7L);
		FullScreenMode fullScreenMode = Screen.fullScreenMode;
		string str;
		MonoBehaviour.print("DepthCamera" + str);
	}

	// Token: 0x0600197B RID: 6523 RVA: 0x00098E38 File Offset: 0x00097038
	[Token(Token = "0x600197B")]
	[Address(RVA = "0x4F8EA0", Offset = "0x4F82A0", VA = "0x104F8EA0")]
	public void AGPOCIGAIOG()
	{
		Resolution[] resolutions = Screen.resolutions;
		int value = this.resolutionDropdown.m_Value;
		if (value < resolutions.Length)
		{
			int hashCode = value.GetHashCode();
			bool fullScreen = Screen.fullScreen;
			Screen.SetResolution(hashCode, hashCode, fullScreen);
			int arg = value;
			MonoBehaviour.print("{0}.{1}.{2}" + arg);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x0600197C RID: 6524 RVA: 0x00098E98 File Offset: 0x00097098
	[Token(Token = "0x600197C")]
	[Address(RVA = "0x501410", Offset = "0x500810", VA = "0x10501410")]
	public void KCAHBEPBPPC()
	{
		this.GJPCNHHPHON();
		this.EOCJLPGHFMG();
		Screen.fullScreenMode = (FullScreenMode)((ulong)7L);
		FullScreenMode fullScreenMode = Screen.fullScreenMode;
		string str;
		MonoBehaviour.print("CameraFilterPack/Color_BrightContrastSaturation" + str);
		if (!this.hideSpeechBubbles.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("Disconnected from relay!", 0);
		if (!this.hideChat.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("NetworkManager", 1);
		GameObject gameObject = GameObject.FindWithTag("HAT");
		bool flag;
		if (flag)
		{
			MainMechanics component = GameObject.FindWithTag("3").GetComponent<MainMechanics>();
			return;
		}
	}

	// Token: 0x0600197D RID: 6525 RVA: 0x00098F28 File Offset: 0x00097128
	[Token(Token = "0x600197D")]
	[Address(RVA = "0x5038D0", Offset = "0x502CD0", VA = "0x105038D0")]
	public void MPOFLJEKOHE()
	{
		Resolution[] resolutions = Screen.resolutions;
		int value = this.resolutionDropdown.m_Value;
		if (value < resolutions.Length)
		{
			int hashCode = value.GetHashCode();
			bool fullScreen = Screen.fullScreen;
			Screen.SetResolution(hashCode, hashCode, fullScreen);
			int arg = value;
			MonoBehaviour.print("Map" + arg);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x0600197E RID: 6526 RVA: 0x00098F88 File Offset: 0x00097188
	[Token(Token = "0x600197E")]
	[Address(RVA = "0x502B00", Offset = "0x501F00", VA = "0x10502B00")]
	public void LPPHAAFOGLN()
	{
		this.OOBLGDNFCCO();
		this.EFLOBCLKLMH();
		this.LLOCMLLPDLO();
		if (!this.hideSpeechBubbles.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("Prefab Name: ", 1);
		if (!this.hideChat.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("CameraFilterPack/Drawing_Comics", 1);
		GameObject gameObject = GameObject.FindWithTag("Death");
		bool flag;
		if (flag)
		{
			MainMechanics component = GameObject.FindWithTag("Ally").GetComponent<MainMechanics>();
			return;
		}
	}

	// Token: 0x0600197F RID: 6527 RVA: 0x00099000 File Offset: 0x00097200
	[Token(Token = "0x600197F")]
	[Address(RVA = "0x4FD990", Offset = "0x4FCD90", VA = "0x104FD990")]
	public void FullscreenToggle()
	{
		Toggle toggle = this.fullscreenToggle;
		int num = 0;
		bool value__ = (toggle.m_IsOn ? 1 : 0) == num;
		FullScreenMode fullScreenMode;
		fullScreenMode.value__ = (value__ ? 1 : 0);
		Screen.fullScreenMode = fullScreenMode;
		FullScreenMode fullScreenMode2 = Screen.fullScreenMode;
		string str;
		MonoBehaviour.print("Fullscreen set to " + str);
	}

	// Token: 0x06001980 RID: 6528 RVA: 0x0009904C File Offset: 0x0009724C
	[Token(Token = "0x6001980")]
	[Address(RVA = "0x502970", Offset = "0x501D70", VA = "0x10502970")]
	public void LMIBACLIONJ()
	{
		this.NGGALELLJNA();
		this.NAAOMFGCKMM();
		this.KJDFHEJFFBL();
		if (!this.hideSpeechBubbles.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("_ScreenResolution", 0);
		if (!this.hideChat.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("UsernameField", 0);
		GameObject gameObject = GameObject.FindWithTag("Backstory");
		bool flag;
		if (flag)
		{
			MainMechanics component = GameObject.FindWithTag("Player").GetComponent<MainMechanics>();
			return;
		}
	}

	// Token: 0x06001981 RID: 6529 RVA: 0x000990C4 File Offset: 0x000972C4
	[Token(Token = "0x6001981")]
	[Address(RVA = "0x501970", Offset = "0x500D70", VA = "0x10501970")]
	public void KHHNALJKNHD()
	{
		Resolution[] resolutions = Screen.resolutions;
		int value = this.resolutionDropdown.m_Value;
		if (value < resolutions.Length)
		{
			int hashCode = value.GetHashCode();
			bool fullScreen = Screen.fullScreen;
			Screen.SetResolution(hashCode, hashCode, fullScreen);
			int arg = value;
			MonoBehaviour.print("" + arg);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001982 RID: 6530 RVA: 0x00099124 File Offset: 0x00097324
	[Token(Token = "0x6001982")]
	[Address(RVA = "0x5000A0", Offset = "0x4FF4A0", VA = "0x105000A0")]
	private void IEPGBPPLGBA()
	{
		this.resolutionDropdown.ClearOptions();
		Resolution[] resolutions = Screen.resolutions;
		List<Dropdown.OptionData> list = new List();
		int num = 0;
		int num2 = 0;
		int length = resolutions.Length;
		if (num2 < length)
		{
			if (num >= length)
			{
				throw new IndexOutOfRangeException();
			}
			Dropdown.OptionData optionData = new Dropdown.OptionData();
			string str;
			string str2;
			string text = str + "_BloomWeights" + str2;
			Dropdown.OptionData optionData2 = optionData;
			optionData2.m_Text = text;
			int width = Screen.currentResolution.width;
			if (optionData2 == width)
			{
				int refreshRate = Screen.currentResolution.m_RefreshRate;
			}
			num++;
		}
		bool flag = Screen.fullScreenMode == FullScreenMode.ExclusiveFullScreen;
		List<Dropdown.OptionData> list2 = new List();
		string[] names = QualitySettings.names;
		if (names.Length > 0)
		{
			string text2 = names[0];
			Dropdown.OptionData optionData3 = new Dropdown.OptionData();
			string text3 = text2;
			optionData3.m_Text = text3;
		}
		int qualityLevel = QualitySettings.GetQualityLevel();
		bool flag2 = ObscuredPrefs.GetInt("_TimeX", 0) == 0;
		bool flag3 = ObscuredPrefs.GetInt("_BlurScale", 0) == 1;
	}

	// Token: 0x06001983 RID: 6531 RVA: 0x00099220 File Offset: 0x00097420
	[Token(Token = "0x6001983")]
	[Address(RVA = "0x4FE890", Offset = "0x4FDC90", VA = "0x104FE890")]
	public void HAKFGDKNDCF()
	{
		Resolution[] resolutions = Screen.resolutions;
		int value = this.resolutionDropdown.m_Value;
		if (value < resolutions.Length)
		{
			int hashCode = value.GetHashCode();
			bool fullScreen = Screen.fullScreen;
			Screen.SetResolution(hashCode, hashCode, fullScreen);
			int arg = value;
			MonoBehaviour.print("Menu" + arg);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001984 RID: 6532 RVA: 0x00099280 File Offset: 0x00097480
	[Token(Token = "0x6001984")]
	[Address(RVA = "0x501BD0", Offset = "0x500FD0", VA = "0x10501BD0")]
	public void KJJMJJOKIIG()
	{
		this.MJBJIFFFLIN();
		this.FFNHFFNLHOK();
		this.AIKABFKIJHD();
		if (!this.hideSpeechBubbles.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("[0-9]", 1);
		if (!this.hideChat.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("_SunGhosts3", 1);
		GameObject gameObject = GameObject.FindWithTag("g");
		bool flag;
		if (flag)
		{
			MainMechanics component = GameObject.FindWithTag("\r\n|\r|\n").GetComponent<MainMechanics>();
			return;
		}
	}

	// Token: 0x06001985 RID: 6533 RVA: 0x000992F8 File Offset: 0x000974F8
	[Token(Token = "0x6001985")]
	[Address(RVA = "0x500E60", Offset = "0x500260", VA = "0x10500E60")]
	public void JOIDADNKAND()
	{
		Screen.fullScreenMode = (FullScreenMode)((ulong)1L);
		FullScreenMode fullScreenMode = Screen.fullScreenMode;
		string str;
		MonoBehaviour.print("Prefab Name: " + str);
	}

	// Token: 0x06001986 RID: 6534 RVA: 0x0009932C File Offset: 0x0009752C
	[Token(Token = "0x6001986")]
	[Address(RVA = "0x5022E0", Offset = "0x5016E0", VA = "0x105022E0")]
	public void LJDCLJJMKOI()
	{
		Dropdown dropdown = this.qualityDropdown;
		QualitySettings.SetQualityLevel(0);
		int value = this.qualityDropdown.m_Value;
		string message;
		MonoBehaviour.print(message);
	}

	// Token: 0x06001987 RID: 6535 RVA: 0x00099360 File Offset: 0x00097560
	[Token(Token = "0x6001987")]
	[Address(RVA = "0x4FD300", Offset = "0x4FC700", VA = "0x104FD300")]
	public void FFPEIKHNLNB()
	{
		Toggle toggle = this.fullscreenToggle;
		Screen.fullScreenMode = (FullScreenMode)((uint)7);
		FullScreenMode fullScreenMode = Screen.fullScreenMode;
		string str;
		MonoBehaviour.print("_ENABLE_SHADOWS" + str);
	}

	// Token: 0x06001988 RID: 6536 RVA: 0x00099398 File Offset: 0x00097598
	[Token(Token = "0x6001988")]
	[Address(RVA = "0x505590", Offset = "0x504990", VA = "0x10505590")]
	public void OOBLGDNFCCO()
	{
		Dropdown dropdown = this.qualityDropdown;
		QualitySettings.SetQualityLevel(0);
		int value = this.qualityDropdown.m_Value;
		string message;
		MonoBehaviour.print(message);
	}

	// Token: 0x06001989 RID: 6537 RVA: 0x000993CC File Offset: 0x000975CC
	[Token(Token = "0x6001989")]
	[Address(RVA = "0x4FC6C0", Offset = "0x4FBAC0", VA = "0x104FC6C0")]
	public void EJPFCJIFDDJ()
	{
		Screen.fullScreenMode = (FullScreenMode)((ulong)7L);
		FullScreenMode fullScreenMode = Screen.fullScreenMode;
		string str;
		MonoBehaviour.print("CameraFilterPack/Color_BrightContrastSaturation" + str);
	}

	// Token: 0x0600198A RID: 6538 RVA: 0x00099400 File Offset: 0x00097600
	[Token(Token = "0x600198A")]
	[Address(RVA = "0x5006E0", Offset = "0x4FFAE0", VA = "0x105006E0")]
	public void JEKAKMMFIAH()
	{
		this.GFJNJBIJOFM();
		this.JEHAOACEHCM();
		this.DHEILPOBCDC();
		if (!this.hideSpeechBubbles.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("Ambient Occlusion", 0);
		if (!this.hideChat.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("1", 1);
		GameObject gameObject = GameObject.FindWithTag("CameraFilterPack/FX_8bits_gb");
		bool flag;
		if (flag)
		{
			MainMechanics component = GameObject.FindWithTag("Command SyncDamage called on client.").GetComponent<MainMechanics>();
			return;
		}
	}

	// Token: 0x0600198B RID: 6539 RVA: 0x00099478 File Offset: 0x00097678
	[Token(Token = "0x600198B")]
	[Address(RVA = "0x501600", Offset = "0x500A00", VA = "0x10501600")]
	public void KDALIOGDOEC()
	{
		this.OOBLGDNFCCO();
		this.AHGMHEOPKDD();
		this.EPFIALACAOO();
		if (!this.hideSpeechBubbles.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("FOG_EXP", 0);
		if (!this.hideChat.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("*", 0);
		GameObject gameObject = GameObject.FindWithTag("CameraFilterPack/TV_VHS");
		bool flag;
		if (flag)
		{
			MainMechanics component = GameObject.FindWithTag("Versus").GetComponent<MainMechanics>();
			return;
		}
	}

	// Token: 0x0600198C RID: 6540 RVA: 0x000994F0 File Offset: 0x000976F0
	[Token(Token = "0x600198C")]
	[Address(RVA = "0x4F9280", Offset = "0x4F8680", VA = "0x104F9280")]
	public void AIPKMCFAKMA()
	{
		this.FLLLDBMLPIF();
		this.JEHAOACEHCM();
		Toggle toggle = this.fullscreenToggle;
		Screen.fullScreenMode = (FullScreenMode)((uint)8);
		FullScreenMode fullScreenMode = Screen.fullScreenMode;
		string str;
		MonoBehaviour.print("|" + str);
		if (!this.hideSpeechBubbles.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("_Distortion", 0);
		if (!this.hideChat.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("Prefab Name: ", 1);
		GameObject gameObject = GameObject.FindWithTag("Text");
		bool flag;
		if (flag)
		{
			MainMechanics component = GameObject.FindWithTag(" UNLOCKED").GetComponent<MainMechanics>();
			return;
		}
	}

	// Token: 0x0600198D RID: 6541 RVA: 0x00099588 File Offset: 0x00097788
	[Token(Token = "0x600198D")]
	[Address(RVA = "0x505A10", Offset = "0x504E10", VA = "0x10505A10")]
	public void PAFKHBLGKAJ()
	{
		this.IOLHMGDABGA();
		Resolution[] resolutions = Screen.resolutions;
		int value = this.resolutionDropdown.m_Value;
		if (value < resolutions.Length)
		{
			int hashCode = value.GetHashCode();
			bool fullScreen = Screen.fullScreen;
			Screen.SetResolution(hashCode, hashCode, fullScreen);
			int arg = value;
			MonoBehaviour.print("PlayerData" + arg);
			this.PMFAPONDMNF();
			if (!this.hideSpeechBubbles.m_IsOn)
			{
			}
			ObscuredPrefs.SetInt("_TimeX", 0);
			if (!this.hideChat.m_IsOn)
			{
			}
			ObscuredPrefs.SetInt("_ReflectionStrength", 0);
			GameObject gameObject = GameObject.FindWithTag("Ally");
			bool flag;
			if (flag)
			{
				GameObject.FindWithTag("_Green_R").GetComponent<MainMechanics>().KEGENGFOAKB();
			}
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x0600198E RID: 6542 RVA: 0x0009964C File Offset: 0x0009784C
	[Token(Token = "0x600198E")]
	[Address(RVA = "0x4F9D20", Offset = "0x4F9120", VA = "0x104F9D20")]
	public void BMJAPMGMHGM()
	{
		Toggle toggle = this.fullscreenToggle;
		int num = 0;
		bool value__ = (toggle.m_IsOn ? 1 : 0) == num;
		FullScreenMode fullScreenMode;
		fullScreenMode.value__ = (value__ ? 1 : 0);
		Screen.fullScreenMode = fullScreenMode;
		FullScreenMode fullScreenMode2 = Screen.fullScreenMode;
		string str;
		MonoBehaviour.print("_Bloom" + str);
	}

	// Token: 0x0600198F RID: 6543 RVA: 0x00099698 File Offset: 0x00097898
	[Token(Token = "0x600198F")]
	[Address(RVA = "0x503160", Offset = "0x502560", VA = "0x10503160")]
	public void MJBJIFFFLIN()
	{
		Dropdown dropdown = this.qualityDropdown;
		QualitySettings.SetQualityLevel(0);
		int value = this.qualityDropdown.m_Value;
		string message;
		MonoBehaviour.print(message);
	}

	// Token: 0x06001990 RID: 6544 RVA: 0x000996CC File Offset: 0x000978CC
	[Token(Token = "0x6001990")]
	[Address(RVA = "0x4FDE40", Offset = "0x4FD240", VA = "0x104FDE40")]
	public void GGKIMDDHLGM()
	{
		Dropdown dropdown = this.qualityDropdown;
		QualitySettings.SetQualityLevel(0);
		int value = this.qualityDropdown.m_Value;
		string message;
		MonoBehaviour.print(message);
	}

	// Token: 0x06001991 RID: 6545 RVA: 0x00099700 File Offset: 0x00097900
	[Token(Token = "0x6001991")]
	[Address(RVA = "0x4FB7D0", Offset = "0x4FABD0", VA = "0x104FB7D0")]
	public void EEMEMFGKJLN()
	{
		this.SetQuality();
		Resolution[] resolutions = Screen.resolutions;
		int value = this.resolutionDropdown.m_Value;
		if (value < resolutions.Length)
		{
			int hashCode = value.GetHashCode();
			bool fullScreen = Screen.fullScreen;
			Screen.SetResolution(hashCode, hashCode, fullScreen);
			int arg = value;
			MonoBehaviour.print("_Blue_C" + arg);
			this.KJDFHEJFFBL();
			if (!this.hideSpeechBubbles.m_IsOn)
			{
			}
			ObscuredPrefs.SetInt("{0}.{1}.{2}", 1);
			if (!this.hideChat.m_IsOn)
			{
			}
			ObscuredPrefs.SetInt("System.Void Actor::SyncTeleport(UnityEngine.Vector3,UnityEngine.Vector3)", 1);
			GameObject gameObject = GameObject.FindWithTag("");
			bool flag;
			if (flag)
			{
				GameObject.FindWithTag("_TimeX").GetComponent<MainMechanics>().JHKOIEBFLLF();
			}
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001992 RID: 6546 RVA: 0x000997C4 File Offset: 0x000979C4
	[Token(Token = "0x6001992")]
	[Address(RVA = "0x5021F0", Offset = "0x5015F0", VA = "0x105021F0")]
	public void LHLFDKOBCAG()
	{
		Resolution[] resolutions = Screen.resolutions;
		int value = this.resolutionDropdown.m_Value;
		if (value < resolutions.Length)
		{
			int hashCode = value.GetHashCode();
			bool fullScreen = Screen.fullScreen;
			Screen.SetResolution(hashCode, hashCode, fullScreen);
			int arg = value;
			MonoBehaviour.print("RPC SetMovement called on server." + arg);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001993 RID: 6547 RVA: 0x00099824 File Offset: 0x00097A24
	[Token(Token = "0x6001993")]
	[Address(RVA = "0x4FF720", Offset = "0x4FEB20", VA = "0x104FF720")]
	public void HKHOGFDMKNI()
	{
		this.DJHIBGALINK();
		this.KGOIDDIKHOI();
		Screen.fullScreenMode = (FullScreenMode)((ulong)1L);
		FullScreenMode fullScreenMode = Screen.fullScreenMode;
		string str;
		MonoBehaviour.print("Prefab Name: " + str);
		if (!this.hideSpeechBubbles.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("Stopped Server!", 1);
		if (!this.hideChat.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("_EyeAdaptation", 1);
		GameObject gameObject = GameObject.FindWithTag("Hidden/Post FX/Ambient Occlusion");
		bool flag;
		if (flag)
		{
			MainMechanics component = GameObject.FindWithTag("_BlurScale").GetComponent<MainMechanics>();
			return;
		}
	}

	// Token: 0x06001994 RID: 6548 RVA: 0x000998B4 File Offset: 0x00097AB4
	[Token(Token = "0x6001994")]
	[Address(RVA = "0x4FC8C0", Offset = "0x4FBCC0", VA = "0x104FC8C0")]
	public void EOCJLPGHFMG()
	{
		Resolution[] resolutions = Screen.resolutions;
		int value = this.resolutionDropdown.m_Value;
		if (value < resolutions.Length)
		{
			int hashCode = value.GetHashCode();
			bool fullScreen = Screen.fullScreen;
			Screen.SetResolution(hashCode, hashCode, fullScreen);
			int arg = value;
			MonoBehaviour.print("Player " + arg);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001995 RID: 6549 RVA: 0x00099914 File Offset: 0x00097B14
	[Token(Token = "0x6001995")]
	[Address(RVA = "0x4F8110", Offset = "0x4F7510", VA = "0x104F8110")]
	public void ABIJGHEAEJD()
	{
		Toggle toggle = this.fullscreenToggle;
		Screen.fullScreenMode = (FullScreenMode)((uint)6);
		FullScreenMode fullScreenMode = Screen.fullScreenMode;
		string str;
		MonoBehaviour.print("System.Void Actor::RequestExpression(System.Int32,System.Int32)" + str);
	}

	// Token: 0x06001996 RID: 6550 RVA: 0x0009994C File Offset: 0x00097B4C
	[Token(Token = "0x6001996")]
	[Address(RVA = "0x504940", Offset = "0x503D40", VA = "0x10504940")]
	public void NPBIKIHIHBN()
	{
		this.IOLHMGDABGA();
		this.HAKFGDKNDCF();
		Toggle toggle = this.fullscreenToggle;
		int num = 0;
		bool value__ = (toggle.m_IsOn ? 1 : 0) != num;
		FullScreenMode fullScreenMode;
		fullScreenMode.value__ = (value__ ? 1 : 0);
		Screen.fullScreenMode = fullScreenMode;
		FullScreenMode fullScreenMode2 = Screen.fullScreenMode;
		string str;
		MonoBehaviour.print("_TimeX" + str);
		if (!this.hideSpeechBubbles.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("RPC SyncTeleport called on server.", 0);
		if (!this.hideChat.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("_SunGhosts1", 1);
		GameObject gameObject = GameObject.FindWithTag("Player");
		bool flag;
		if (flag)
		{
			MainMechanics component = GameObject.FindWithTag("_ReflectionTexture1").GetComponent<MainMechanics>();
			return;
		}
	}

	// Token: 0x06001997 RID: 6551 RVA: 0x000999FC File Offset: 0x00097BFC
	[Token(Token = "0x6001997")]
	[Address(RVA = "0x500480", Offset = "0x4FF880", VA = "0x10500480")]
	public void IPEIIFJHHCB()
	{
		Resolution[] resolutions = Screen.resolutions;
		int value = this.resolutionDropdown.m_Value;
		if (value < resolutions.Length)
		{
			int hashCode = value.GetHashCode();
			bool fullScreen = Screen.fullScreen;
			Screen.SetResolution(hashCode, hashCode, fullScreen);
			int arg = value;
			MonoBehaviour.print("Jump" + arg);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001998 RID: 6552 RVA: 0x00099A5C File Offset: 0x00097C5C
	[Token(Token = "0x6001998")]
	[Address(RVA = "0x4F9480", Offset = "0x4F8880", VA = "0x104F9480")]
	public void ALMLBNNMAFO()
	{
		this.OOBLGDNFCCO();
		this.EFLOBCLKLMH();
		Toggle toggle = this.fullscreenToggle;
		Screen.fullScreenMode = FullScreenMode.ExclusiveFullScreen;
		FullScreenMode fullScreenMode = Screen.fullScreenMode;
		string str;
		MonoBehaviour.print("HideSpeechBubbles" + str);
		if (!this.hideSpeechBubbles.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("Prefabs/XFrameBillboard", 0);
		if (!this.hideChat.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("_TimeX", 1);
		GameObject gameObject = GameObject.FindWithTag(" is null.");
		bool flag;
		if (flag)
		{
			MainMechanics component = GameObject.FindWithTag("Player").GetComponent<MainMechanics>();
			return;
		}
	}

	// Token: 0x06001999 RID: 6553 RVA: 0x00099AF4 File Offset: 0x00097CF4
	[Token(Token = "0x6001999")]
	[Address(RVA = "0x4F9E20", Offset = "0x4F9220", VA = "0x104F9E20")]
	public void CDJDLCJJLMC()
	{
		Toggle toggle = this.fullscreenToggle;
		int num = 0;
		bool value__ = (toggle.m_IsOn ? 1 : 0) != num;
		FullScreenMode fullScreenMode;
		fullScreenMode.value__ = (value__ ? 1 : 0);
		Screen.fullScreenMode = fullScreenMode;
		FullScreenMode fullScreenMode2 = Screen.fullScreenMode;
		string str;
		MonoBehaviour.print("_TimeX" + str);
	}

	// Token: 0x0600199A RID: 6554 RVA: 0x00099B44 File Offset: 0x00097D44
	[Token(Token = "0x600199A")]
	[Address(RVA = "0x4FD770", Offset = "0x4FCB70", VA = "0x104FD770")]
	public void FNOBGBOPPAB()
	{
		this.GFJNJBIJOFM();
		this.PKJGCAFKAKO();
		this.NCCMEPNDHMD();
		if (!this.hideSpeechBubbles.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("Hidden/Post FX/Builtin Debug Views", 1);
		if (!this.hideChat.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("FootStep", 0);
		GameObject gameObject = GameObject.FindWithTag("_BloomWeights");
		bool flag;
		if (flag)
		{
			MainMechanics component = GameObject.FindWithTag("No character input script has been attached to this gameobject").GetComponent<MainMechanics>();
			return;
		}
	}

	// Token: 0x0600199B RID: 6555 RVA: 0x00099BBC File Offset: 0x00097DBC
	[Token(Token = "0x600199B")]
	[Address(RVA = "0x4FD900", Offset = "0x4FCD00", VA = "0x104FD900")]
	public void FPJGEDPOCBE()
	{
		Toggle toggle = this.fullscreenToggle;
		Screen.fullScreenMode = (FullScreenMode)((uint)1);
		FullScreenMode fullScreenMode = Screen.fullScreenMode;
		string str;
		MonoBehaviour.print("Custards" + str);
	}

	// Token: 0x0600199C RID: 6556 RVA: 0x00099BF4 File Offset: 0x00097DF4
	[Token(Token = "0x600199C")]
	[Address(RVA = "0x4FE980", Offset = "0x4FDD80", VA = "0x104FE980")]
	public void HFKDCFIGIGH()
	{
		this.LAJLPHCHLAC();
		this.NAAOMFGCKMM();
		this.CMICADHHANN();
		if (!this.hideSpeechBubbles.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("Player", 1);
		if (!this.hideChat.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("System.Void Actor::RequestMovement(UnityEngine.Vector3,System.Int32)", 0);
		GameObject gameObject = GameObject.FindWithTag("Universal Rendering Pipeline is not enabled in Graphics or Quality Settings. Reverting to Second Camera Billboard mode.");
		bool flag;
		if (flag)
		{
			MainMechanics component = GameObject.FindWithTag("ForwardSpeed").GetComponent<MainMechanics>();
			return;
		}
	}

	// Token: 0x0600199D RID: 6557 RVA: 0x00099C6C File Offset: 0x00097E6C
	[Token(Token = "0x600199D")]
	[Address(RVA = "0x501D60", Offset = "0x501160", VA = "0x10501D60")]
	public void KMDJAIHHKFN()
	{
		this.MJBJIFFFLIN();
		this.AEAFABMDIDN();
		this.EPFIALACAOO();
		if (!this.hideSpeechBubbles.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("_Value", 0);
		if (!this.hideChat.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("|", 0);
		GameObject gameObject = GameObject.FindWithTag("_UseIntersectionFoam");
		bool flag;
		if (flag)
		{
			MainMechanics component = GameObject.FindWithTag("TIME IS UP").GetComponent<MainMechanics>();
			return;
		}
	}

	// Token: 0x0600199E RID: 6558 RVA: 0x00099CE4 File Offset: 0x00097EE4
	[Token(Token = "0x600199E")]
	[Address(RVA = "0x4FB230", Offset = "0x4FA630", VA = "0x104FB230")]
	public void DHDBLEIHFCF()
	{
		this.FAJBAMBAPDN();
		this.KGOIDDIKHOI();
		this.DHEILPOBCDC();
		if (!this.hideSpeechBubbles.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("Command ChangeMusicSandbox called on client.", 0);
		if (!this.hideChat.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("VictoryText", 0);
		GameObject gameObject = GameObject.FindWithTag("_SunTint");
		bool flag;
		if (flag)
		{
			MainMechanics component = GameObject.FindWithTag("_MACRO_WAVES_ON").GetComponent<MainMechanics>();
			return;
		}
	}

	// Token: 0x0600199F RID: 6559 RVA: 0x00099D5C File Offset: 0x00097F5C
	[Token(Token = "0x600199F")]
	[Address(RVA = "0x4FDF50", Offset = "0x4FD350", VA = "0x104FDF50")]
	public void GJPCNHHPHON()
	{
		Dropdown dropdown = this.qualityDropdown;
		QualitySettings.SetQualityLevel(0);
		int value = this.qualityDropdown.m_Value;
		string message;
		MonoBehaviour.print(message);
	}

	// Token: 0x060019A0 RID: 6560 RVA: 0x00099D90 File Offset: 0x00097F90
	[Token(Token = "0x60019A0")]
	[Address(RVA = "0x4FE690", Offset = "0x4FDA90", VA = "0x104FE690")]
	public void GOAOAJNCIMJ()
	{
		this.LAJLPHCHLAC();
		this.FFNHFFNLHOK();
		this.NCCMEPNDHMD();
		if (!this.hideSpeechBubbles.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("Resolution changed to ", 0);
		if (!this.hideChat.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("_TimeX", 1);
		GameObject gameObject = GameObject.FindWithTag("Flashlight_Light");
		bool flag;
		if (flag)
		{
			MainMechanics component = GameObject.FindWithTag("[PLAYER]").GetComponent<MainMechanics>();
			return;
		}
	}

	// Token: 0x060019A1 RID: 6561 RVA: 0x00099E08 File Offset: 0x00098008
	[Token(Token = "0x60019A1")]
	[Address(RVA = "0x501880", Offset = "0x500C80", VA = "0x10501880")]
	public void KGOIDDIKHOI()
	{
		Resolution[] resolutions = Screen.resolutions;
		int value = this.resolutionDropdown.m_Value;
		if (value < resolutions.Length)
		{
			int hashCode = value.GetHashCode();
			bool fullScreen = Screen.fullScreen;
			Screen.SetResolution(hashCode, hashCode, fullScreen);
			int arg = value;
			MonoBehaviour.print("Backstory" + arg);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x060019A2 RID: 6562 RVA: 0x00099E68 File Offset: 0x00098068
	[Token(Token = "0x60019A2")]
	[Address(RVA = "0x502360", Offset = "0x501760", VA = "0x10502360")]
	public void LJKBCEIJDCD()
	{
		this.OJJBGCJPFOK();
		this.CKOEGHIIDED();
		this.EIEEIKNEKCE();
		if (!this.hideSpeechBubbles.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("1", 0);
		if (!this.hideChat.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("Hidden/Amplify Occlusion/Apply", 1);
		GameObject gameObject = GameObject.FindWithTag("_ScreenResolution");
		bool flag;
		if (flag)
		{
			MainMechanics component = GameObject.FindWithTag("Menu").GetComponent<MainMechanics>();
			return;
		}
	}

	// Token: 0x060019A3 RID: 6563 RVA: 0x00099EE0 File Offset: 0x000980E0
	[Token(Token = "0x60019A3")]
	[Address(RVA = "0x4FFB10", Offset = "0x4FEF10", VA = "0x104FFB10")]
	private void IBEMKFPCGMB()
	{
		this.resolutionDropdown.ClearOptions();
		Resolution[] resolutions = Screen.resolutions;
		List<Dropdown.OptionData> list = new List();
		int length = resolutions.Length;
		uint num;
		if (num < (uint)length)
		{
			if (num >= (uint)length)
			{
				goto IL_F9;
			}
			Dropdown.OptionData optionData = new Dropdown.OptionData();
			string str;
			string str2;
			string text = str + "Untagged" + str2;
			Dropdown.OptionData optionData2 = optionData;
			optionData2.m_Text = text;
			int width = Screen.currentResolution.width;
			if (optionData2 == width)
			{
				int refreshRate = Screen.currentResolution.m_RefreshRate;
			}
			num += (uint)1;
		}
		bool flag = Screen.fullScreenMode == FullScreenMode.ExclusiveFullScreen;
		List<Dropdown.OptionData> list2 = new List();
		string[] names = QualitySettings.names;
		int num2 = 0;
		int num3 = 0;
		int length2 = names.Length;
		if (num3 < length2)
		{
			if (num2 >= length2)
			{
				goto IL_F9;
			}
			Dropdown.OptionData optionData3 = new Dropdown.OptionData();
			int text2 = length2;
			optionData3.m_Text = text2;
			num2++;
		}
		int qualityLevel = QualitySettings.GetQualityLevel();
		bool flag2 = ObscuredPrefs.GetInt("", 1) == 0;
		bool flag3 = ObscuredPrefs.GetInt("FOG_LINEAR", 0) == 1;
		return;
		IL_F9:
		throw new IndexOutOfRangeException();
	}

	// Token: 0x060019A4 RID: 6564 RVA: 0x00099FEC File Offset: 0x000981EC
	[Token(Token = "0x60019A4")]
	[Address(RVA = "0x501B50", Offset = "0x500F50", VA = "0x10501B50")]
	public void KJDFHEJFFBL()
	{
		Toggle toggle = this.fullscreenToggle;
		Screen.fullScreenMode = FullScreenMode.ExclusiveFullScreen;
		FullScreenMode fullScreenMode = Screen.fullScreenMode;
		string str;
		MonoBehaviour.print("CameraFilterPack/Drawing_Toon" + str);
	}

	// Token: 0x060019A5 RID: 6565 RVA: 0x0009A024 File Offset: 0x00098224
	[Token(Token = "0x60019A5")]
	[Address(RVA = "0x4FAF40", Offset = "0x4FA340", VA = "0x104FAF40")]
	public void DENHDCDFBIH()
	{
		this.GGKIMDDHLGM();
		this.JEHAOACEHCM();
		Toggle toggle = this.fullscreenToggle;
		Screen.fullScreenMode = (FullScreenMode)((uint)3);
		FullScreenMode fullScreenMode = Screen.fullScreenMode;
		string str;
		MonoBehaviour.print("Prefab Name: " + str);
		if (!this.hideSpeechBubbles.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("_Contrast", 1);
		if (!this.hideChat.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("FurColorR", 1);
		GameObject gameObject = GameObject.FindWithTag("PlayerData");
		bool flag;
		if (flag)
		{
			MainMechanics component = GameObject.FindWithTag("_ScreenResolution").GetComponent<MainMechanics>();
			return;
		}
	}

	// Token: 0x060019A6 RID: 6566 RVA: 0x0009A0BC File Offset: 0x000982BC
	[Token(Token = "0x60019A6")]
	[Address(RVA = "0x4F9DA0", Offset = "0x4F91A0", VA = "0x104F9DA0")]
	public void CCDMIIJOJMF()
	{
		Dropdown dropdown = this.qualityDropdown;
		QualitySettings.SetQualityLevel(0);
		int value = this.qualityDropdown.m_Value;
		string message;
		MonoBehaviour.print(message);
	}

	// Token: 0x060019A7 RID: 6567 RVA: 0x0009A0F0 File Offset: 0x000982F0
	[Token(Token = "0x60019A7")]
	[Address(RVA = "0x4FF400", Offset = "0x4FE800", VA = "0x104FF400")]
	public void HHJEIJHIJLI()
	{
		this.LAJLPHCHLAC();
		this.IPEIIFJHHCB();
		this.HAFKKFOLHPF();
		if (!this.hideSpeechBubbles.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("CameraFilterPack/Drawing_Manga_Flash", 0);
		if (!this.hideChat.m_IsOn)
		{
		}
		ObscuredPrefs.SetInt("CameraFilterPack/Blur_Blurry", 1);
		GameObject gameObject = GameObject.FindWithTag("CameraFilterPack/Blur_Bloom");
		bool flag;
		if (flag)
		{
			MainMechanics component = GameObject.FindWithTag("_Green_G").GetComponent<MainMechanics>();
			return;
		}
	}

	// Token: 0x040003C7 RID: 967
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x40003C7")]
	public Dropdown qualityDropdown;

	// Token: 0x040003C8 RID: 968
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40003C8")]
	public Dropdown resolutionDropdown;

	// Token: 0x040003C9 RID: 969
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40003C9")]
	public Toggle fullscreenToggle;

	// Token: 0x040003CA RID: 970
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40003CA")]
	public Toggle hideSpeechBubbles;

	// Token: 0x040003CB RID: 971
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40003CB")]
	public Toggle hideChat;
}
