using System;
using CodeStage.AntiCheat.Storage;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000015 RID: 21
[Token(Token = "0x2000015")]
public class CharacterCustomization : MonoBehaviour
{
	// Token: 0x0600036C RID: 876 RVA: 0x0001C4E0 File Offset: 0x0001A6E0
	[Token(Token = "0x600036C")]
	[Address(RVA = "0x6B9480", Offset = "0x6B8880", VA = "0x106B9480")]
	public void OJCEHNOBJNB()
	{
		base.gameObject.SetActive(true);
		CUIColorPicker cuicolorPicker = this.colorPicker;
		float @float = ObscuredPrefs.GetFloat("_FurColor", 0f);
		float float2 = ObscuredPrefs.GetFloat("_TimeX", 0f);
		float float3 = ObscuredPrefs.GetFloat("_SECONDARY_WAVES_ON", 0f);
		string @string = ObscuredPrefs.GetString("Menu", "_BlurScale");
		this.currentHat = @string;
	}

	// Token: 0x0600036D RID: 877 RVA: 0x0001C558 File Offset: 0x0001A758
	[Token(Token = "0x600036D")]
	[Address(RVA = "0x6B50F0", Offset = "0x6B44F0", VA = "0x106B50F0")]
	public void IDDNAHEHFKM(Text KBHEIGGOEFO)
	{
		this.EPMJJKCFLKD();
	}

	// Token: 0x0600036E RID: 878 RVA: 0x0001C56C File Offset: 0x0001A76C
	[Token(Token = "0x600036E")]
	[Address(RVA = "0x6BA300", Offset = "0x6B9700", VA = "0x106BA300")]
	public void PCLCHKEEDKN()
	{
		ObscuredPrefs.SetInt("Menu", 0);
		ObscuredPrefs.SetInt("No controller reference has been assigned to this script.", 1);
		ObscuredPrefs.SetInt("Terrain", 1);
		string @string = ObscuredPrefs.GetString("VIGNETTE_MASKED", "_ScreenResolution");
		this.currentHat = @string;
		if (string.Equals(@string, @string))
		{
			this.currentHat = "CameraFilterPack/Blur_Blurry";
		}
	}

	// Token: 0x0600036F RID: 879 RVA: 0x0001C5C8 File Offset: 0x0001A7C8
	[Token(Token = "0x600036F")]
	[Address(RVA = "0x6B7C40", Offset = "0x6B7040", VA = "0x106B7C40")]
	public void LDHPDPAEICO()
	{
		ObscuredPrefs.SetInt("_ScreenResolution", 1);
		ObscuredPrefs.SetInt("[WEBGL-OPTIMIZATION]", 0);
		ObscuredPrefs.SetInt("_Contrast", 0);
		string @string = ObscuredPrefs.GetString("[PLAYERS]", "_OverlayTex");
		this.currentHat = @string;
		if (string.Equals(@string, @string))
		{
			this.currentHat = "Legacy Shaders/Transparent/Diffuse";
		}
	}

	// Token: 0x06000370 RID: 880 RVA: 0x0001C624 File Offset: 0x0001A824
	[Token(Token = "0x6000370")]
	[Address(RVA = "0x6B4100", Offset = "0x6B3500", VA = "0x106B4100")]
	public void FCKLFLFKFFC()
	{
		base.gameObject.SetActive(true);
		CUIColorPicker cuicolorPicker = this.colorPicker;
		float @float = ObscuredPrefs.GetFloat("BEAUTIFY_FRAME_MASK", 0f);
		float float2 = ObscuredPrefs.GetFloat("_RefractionAmount", 0f);
		float float3 = ObscuredPrefs.GetFloat("[PLAYERS]", 0f);
		string @string = ObscuredPrefs.GetString("/64", "2");
		this.currentHat = @string;
	}

	// Token: 0x06000371 RID: 881 RVA: 0x0001C69C File Offset: 0x0001A89C
	[Token(Token = "0x6000371")]
	[Address(RVA = "0x6AFBE0", Offset = "0x6AEFE0", VA = "0x106AFBE0")]
	public void ACPFEPIGJDH()
	{
		string value = this.currentHat;
		ObscuredPrefs.SetString("Shaders/EyeHistogram", value);
		Color ahebnckehpg = this.colorPicker.AHEBNCKEHPG;
		ObscuredPrefs.SetFloat("TRUE", 0f);
		float g = this.colorPicker.AHEBNCKEHPG.g;
		ObscuredPrefs.SetFloat("_RefractionAmount", 0f);
		float b = this.colorPicker.AHEBNCKEHPG.b;
		ObscuredPrefs.SetFloat("_RT_REFRACTION", 0f);
		base.gameObject.SetActive(true);
		if (UnityEngine.Object.FindObjectOfType<PlayerController>())
		{
			PlayerController playerController = UnityEngine.Object.FindObjectOfType<PlayerController>();
			Color ahebnckehpg2 = this.colorPicker.AHEBNCKEHPG;
		}
	}

	// Token: 0x06000372 RID: 882 RVA: 0x0001C74C File Offset: 0x0001A94C
	[Token(Token = "0x6000372")]
	[Address(RVA = "0x6B0150", Offset = "0x6AF550", VA = "0x106B0150")]
	public void ApplyCustomization()
	{
		string value = this.currentHat;
		ObscuredPrefs.SetString("HAT", value);
		Color ahebnckehpg = this.colorPicker.AHEBNCKEHPG;
		ObscuredPrefs.SetFloat("FurColorR", 0f);
		float g = this.colorPicker.AHEBNCKEHPG.g;
		ObscuredPrefs.SetFloat("FurColorG", 0f);
		float b = this.colorPicker.AHEBNCKEHPG.b;
		ObscuredPrefs.SetFloat("FurColorB", 0f);
		base.gameObject.SetActive(false);
		if (UnityEngine.Object.FindObjectOfType<PlayerController>())
		{
			PlayerController playerController = UnityEngine.Object.FindObjectOfType<PlayerController>();
			Color ahebnckehpg2 = this.colorPicker.AHEBNCKEHPG;
		}
	}

	// Token: 0x06000373 RID: 883 RVA: 0x0001C7FC File Offset: 0x0001A9FC
	[Token(Token = "0x6000373")]
	[Address(RVA = "0x1A6B40", Offset = "0x1A5F40", VA = "0x101A6B40")]
	public CharacterCustomization()
	{
	}

	// Token: 0x06000374 RID: 884 RVA: 0x0001C80C File Offset: 0x0001AA0C
	[Token(Token = "0x6000374")]
	[Address(RVA = "0x6B52B0", Offset = "0x6B46B0", VA = "0x106B52B0")]
	public void FNDGGABKEJD()
	{
		do
		{
			ObscuredPrefs.SetString("_Blue_G", "HideChat");
			string @string = ObscuredPrefs.GetString("_Value", "Command RequestAttack called on client.");
			this.currentHat = @string;
			int childCount = this.hatButtonTemplate.transform.parent.childCount;
			if (1 >= childCount)
			{
				break;
			}
			UnityEngine.Object.Destroy(this.hatButtonTemplate.transform.parent.GetChild(1).gameObject);
		}
		while (this.hatButtonTemplate != 0);
		if (this.hatDatabase.childCount > 0)
		{
			Transform transform = this.hatButtonTemplate.transform;
			Transform parent = this.hatButtonTemplate.transform.parent;
			Transform transform2;
			Button component = transform2.GetComponent<Button>();
			Text component2 = component.transform.GetChild(1).GetComponent<Text>();
			string name = this.hatDatabase.GetChild(0).name;
			component.gameObject.SetActive(true);
			string name2 = this.hatDatabase.GetChild(0).name.ToUpper();
			component.name = name2;
			if (ObscuredPrefs.GetInt(this.hatDatabase.GetChild(0).name, 1) != 0)
			{
				component.transform.SetSiblingIndex(0);
			}
			component.interactable = false;
			Text component3 = component.transform.GetChild(1).GetComponent<Text>();
			component.transform.SetAsLastSibling();
			string name3 = this.hatDatabase.GetChild(0).name;
			bool flag = string.Equals(name3, name3);
			if (flag)
			{
				Color selectedColor = component.m_Colors.m_SelectedColor;
				Color disabledColor = component.m_Colors.m_DisabledColor;
				flag.m_value = (selectedColor != null);
				Color pressedColor = component.m_Colors.m_PressedColor;
			}
			Transform transform3 = this.hatDatabase;
		}
	}

	// Token: 0x06000375 RID: 885 RVA: 0x0001C9C4 File Offset: 0x0001ABC4
	[Token(Token = "0x6000375")]
	[Address(RVA = "0x6B1690", Offset = "0x6B0A90", VA = "0x106B1690")]
	public void CFNEDMHMOFH()
	{
		while (this.colorPicker == 0)
		{
		}
	}

	// Token: 0x06000376 RID: 886 RVA: 0x0001C9DC File Offset: 0x0001ABDC
	[Token(Token = "0x6000376")]
	[Address(RVA = "0x6B96E0", Offset = "0x6B8AE0", VA = "0x106B96E0")]
	public void OONKBCFAHDG()
	{
		do
		{
			ObscuredPrefs.SetString("ROOM ", "Command SyncDamage called on client.");
			string @string = ObscuredPrefs.GetString("Prefab Name: ", "XFrameCamera");
			this.currentHat = @string;
			int childCount = this.hatButtonTemplate.transform.parent.childCount;
			if (1 >= childCount)
			{
				break;
			}
			UnityEngine.Object.Destroy(this.hatButtonTemplate.transform.parent.GetChild(1).gameObject);
		}
		while (this.hatButtonTemplate != 0);
		int childCount2 = this.hatDatabase.childCount;
		if (1 < childCount2)
		{
			Transform transform = this.hatButtonTemplate.transform;
			Transform parent = this.hatButtonTemplate.transform.parent;
			Transform transform2;
			Button component = transform2.GetComponent<Button>();
			Text component2 = component.transform.GetChild(1).GetComponent<Text>();
			string name = this.hatDatabase.GetChild(1).name;
			component.gameObject.SetActive(true);
			string name2 = this.hatDatabase.GetChild(1).name.ToUpper();
			component.name = name2;
			if (ObscuredPrefs.GetInt(this.hatDatabase.GetChild(1).name, 1) != 0)
			{
				Transform transform3 = component.transform;
			}
			component.interactable = false;
			Text component3 = component.transform.GetChild(1).GetComponent<Text>();
			component.transform.SetAsLastSibling();
			string name3 = this.hatDatabase.GetChild(1).name;
			bool flag = string.Equals(name3, name3);
			if (flag)
			{
				Color selectedColor = component.m_Colors.m_SelectedColor;
				Color disabledColor = component.m_Colors.m_DisabledColor;
				flag.m_value = (selectedColor != null);
				Color pressedColor = component.m_Colors.m_PressedColor;
			}
			Transform transform4 = this.hatDatabase;
		}
	}

	// Token: 0x06000377 RID: 887 RVA: 0x0001CB94 File Offset: 0x0001AD94
	[Token(Token = "0x6000377")]
	[Address(RVA = "0x6B46C0", Offset = "0x6B3AC0", VA = "0x106B46C0")]
	public void FFNLFLODDFA()
	{
		base.gameObject.SetActive(true);
		CUIColorPicker cuicolorPicker = this.colorPicker;
		float @float = ObscuredPrefs.GetFloat("Player", 0f);
		float float2 = ObscuredPrefs.GetFloat("_FresnelColor", 0f);
		float float3 = ObscuredPrefs.GetFloat("CameraFilterPack/FX_8bits", 0f);
		string @string = ObscuredPrefs.GetString("", "_Histogram");
		this.currentHat = @string;
	}

	// Token: 0x06000378 RID: 888 RVA: 0x0001CC0C File Offset: 0x0001AE0C
	[Token(Token = "0x6000378")]
	[Address(RVA = "0x6B1560", Offset = "0x6B0960", VA = "0x106B1560")]
	public void CDBBAJDEHBL()
	{
		base.gameObject.SetActive(true);
		CUIColorPicker cuicolorPicker = this.colorPicker;
		float @float = ObscuredPrefs.GetFloat("XFrameBillboardInstanced", 0f);
		float float2 = ObscuredPrefs.GetFloat("NEWSID", 0f);
		float float3 = ObscuredPrefs.GetFloat("_Value", 0f);
		string @string = ObscuredPrefs.GetString("Flashlight_Light", "_LIGHTING_ON");
		this.currentHat = @string;
	}

	// Token: 0x06000379 RID: 889 RVA: 0x0001CC84 File Offset: 0x0001AE84
	[Token(Token = "0x6000379")]
	[Address(RVA = "0x6B95B0", Offset = "0x6B89B0", VA = "0x106B95B0")]
	public void OKGLNJHKOKK()
	{
		base.gameObject.SetActive(false);
		CUIColorPicker cuicolorPicker = this.colorPicker;
		float @float = ObscuredPrefs.GetFloat("LOBBY - ", 0f);
		float float2 = ObscuredPrefs.GetFloat("", 0f);
		float float3 = ObscuredPrefs.GetFloat("Move", 0f);
		string @string = ObscuredPrefs.GetString("Prefab Name: ", "_FoamOpacity");
		this.currentHat = @string;
	}

	// Token: 0x0600037A RID: 890 RVA: 0x0001CCFC File Offset: 0x0001AEFC
	[Token(Token = "0x600037A")]
	[Address(RVA = "0x6B10C0", Offset = "0x6B04C0", VA = "0x106B10C0")]
	public void BOFJMILNPPA()
	{
		do
		{
			ObscuredPrefs.SetString(" PLAYERS IN ROOMS", "_BlendDst");
			string @string = ObscuredPrefs.GetString("_ScreenResolution", "System.Void Actor::SyncAttack(System.Int32,System.String)");
			this.currentHat = @string;
			int childCount = this.hatButtonTemplate.transform.parent.childCount;
			if (1 >= childCount)
			{
				break;
			}
			UnityEngine.Object.Destroy(this.hatButtonTemplate.transform.parent.GetChild(1).gameObject);
		}
		while (this.hatButtonTemplate != 0);
		Transform transform = this.hatDatabase;
		int num = 0;
		int num2 = 0;
		int childCount2 = transform.childCount;
		if (num2 < childCount2)
		{
			Transform transform2 = this.hatButtonTemplate.transform;
			Transform parent = this.hatButtonTemplate.transform.parent;
			Transform transform3;
			Button component = transform3.GetComponent<Button>();
			Text component2 = component.transform.GetChild(1).GetComponent<Text>();
			string name = this.hatDatabase.GetChild(num).name;
			component.gameObject.SetActive(false);
			string name2 = this.hatDatabase.GetChild(num).name.ToUpper();
			component.name = name2;
			if (ObscuredPrefs.GetInt(this.hatDatabase.GetChild(num).name, 0) != 0)
			{
				Transform transform4 = component.transform;
			}
			component.interactable = true;
			Text component3 = component.transform.GetChild(1).GetComponent<Text>();
			component.transform.SetAsLastSibling();
			string name3 = this.hatDatabase.GetChild(num).name;
			bool flag = string.Equals(name3, name3);
			if (flag)
			{
				Color selectedColor = component.m_Colors.m_SelectedColor;
				Color disabledColor = component.m_Colors.m_DisabledColor;
				flag.m_value = (selectedColor != null);
				Color pressedColor = component.m_Colors.m_PressedColor;
			}
			Transform transform5 = this.hatDatabase;
			num++;
		}
	}

	// Token: 0x0600037B RID: 891 RVA: 0x0001CEC4 File Offset: 0x0001B0C4
	[Token(Token = "0x600037B")]
	[Address(RVA = "0x6B0BF0", Offset = "0x6AFFF0", VA = "0x106B0BF0")]
	public void BHPAPPMOFAD(Text KBHEIGGOEFO)
	{
		this.EDMIOEPJBEI();
	}

	// Token: 0x0600037C RID: 892 RVA: 0x0001CED8 File Offset: 0x0001B0D8
	[Token(Token = "0x600037C")]
	[Address(RVA = "0x6B7E90", Offset = "0x6B7290", VA = "0x106B7E90")]
	public void LMMEHAHFEHB()
	{
		while (this.colorPicker == 0)
		{
		}
	}

	// Token: 0x0600037D RID: 893 RVA: 0x0001CEF0 File Offset: 0x0001B0F0
	[Token(Token = "0x600037D")]
	[Address(RVA = "0x6B5CF0", Offset = "0x6B50F0", VA = "0x106B5CF0")]
	public void GMKMEOLONBJ()
	{
		string value = this.currentHat;
		ObscuredPrefs.SetString("Hidden/Amplify Occlusion/Occlusion", value);
		Color ahebnckehpg = this.colorPicker.AHEBNCKEHPG;
		ObscuredPrefs.SetFloat("[PLAYER]", 0f);
		float g = this.colorPicker.AHEBNCKEHPG.g;
		ObscuredPrefs.SetFloat("[ACTOR]", 0f);
		float b = this.colorPicker.AHEBNCKEHPG.b;
		ObscuredPrefs.SetFloat("CloseRoomButton", 0f);
		base.gameObject.SetActive(false);
		if (UnityEngine.Object.FindObjectOfType<PlayerController>())
		{
			PlayerController playerController = UnityEngine.Object.FindObjectOfType<PlayerController>();
			Color ahebnckehpg2 = this.colorPicker.AHEBNCKEHPG;
		}
	}

	// Token: 0x0600037E RID: 894 RVA: 0x0001CFA0 File Offset: 0x0001B1A0
	[Token(Token = "0x600037E")]
	[Address(RVA = "0x6B9DE0", Offset = "0x6B91E0", VA = "0x106B9DE0")]
	public void PAJMJAHGABE()
	{
		ObscuredPrefs.SetInt("PlayerData", 1);
		ObscuredPrefs.SetInt("Text", 1);
		ObscuredPrefs.SetInt("TargetRPC SendActorObject called on server.", 0);
		string @string = ObscuredPrefs.GetString("Player", "Player ");
		this.currentHat = @string;
		if (string.Equals(@string, @string))
		{
			this.currentHat = "ModelRoot";
		}
	}

	// Token: 0x0600037F RID: 895 RVA: 0x0001CFFC File Offset: 0x0001B1FC
	[Token(Token = "0x600037F")]
	[Address(RVA = "0x6B1690", Offset = "0x6B0A90", VA = "0x106B1690")]
	public void DDAJLFILKFL()
	{
		while (this.colorPicker == 0)
		{
		}
	}

	// Token: 0x06000380 RID: 896 RVA: 0x0001D014 File Offset: 0x0001B214
	[Token(Token = "0x6000380")]
	[Address(RVA = "0x6B2090", Offset = "0x6B1490", VA = "0x106B2090")]
	public void FFINCOFDKBC()
	{
		while (this.colorPicker == 0)
		{
		}
	}

	// Token: 0x06000381 RID: 897 RVA: 0x0001D02C File Offset: 0x0001B22C
	[Token(Token = "0x6000381")]
	[Address(RVA = "0x6B16C0", Offset = "0x6B0AC0", VA = "0x106B16C0")]
	public void FEDLCGPPHEH()
	{
		while (this.colorPicker == 0)
		{
		}
	}

	// Token: 0x06000382 RID: 898 RVA: 0x0001D044 File Offset: 0x0001B244
	[Token(Token = "0x6000382")]
	[Address(RVA = "0x6B62D0", Offset = "0x6B56D0", VA = "0x106B62D0")]
	public void HGBMIOPIBBG()
	{
		ObscuredPrefs.SetInt("SaturationValue/Knob", 0);
		ObscuredPrefs.SetInt("Enemy", 1);
		ObscuredPrefs.SetInt("XFrameCameraInstanced", 0);
		string @string = ObscuredPrefs.GetString("Respawning in ", "BEAUTIFY_OUTLINE");
		this.currentHat = @string;
		if (string.Equals(@string, @string))
		{
			this.currentHat = "AO 3 - ApplyPostEffect";
		}
	}

	// Token: 0x06000383 RID: 899 RVA: 0x0001D0A0 File Offset: 0x0001B2A0
	[Token(Token = "0x6000383")]
	[Address(RVA = "0x6B1690", Offset = "0x6B0A90", VA = "0x106B1690")]
	public void MGMDOLOEMEP()
	{
		while (this.colorPicker == 0)
		{
		}
	}

	// Token: 0x06000384 RID: 900 RVA: 0x0001D0B8 File Offset: 0x0001B2B8
	[Token(Token = "0x6000384")]
	[Address(RVA = "0x6B2DE0", Offset = "0x6B21E0", VA = "0x106B2DE0")]
	public void EGFKMBKIFCJ()
	{
		string @string = ObscuredPrefs.GetString("_ScreenResolution", "*");
		this.currentHat = @string;
		if (string.Equals(@string, @string))
		{
			this.currentHat = " minutes";
		}
		this.FNDGGABKEJD();
		bool flag = ObscuredPrefs.HasKey("Backstory");
		CUIColorPicker cuicolorPicker = this.colorPicker;
		if (flag)
		{
			float @float = ObscuredPrefs.GetFloat("Player", 0f);
			float float2 = ObscuredPrefs.GetFloat("Player", 0f);
			float float3 = ObscuredPrefs.GetFloat("|", 0f);
			return;
		}
		Color defaultColor = cuicolorPicker.defaultColor;
		ObscuredPrefs.SetFloat("RPC SendMessage called on server.", 0f);
		float g = this.colorPicker.defaultColor.g;
		ObscuredPrefs.SetFloat("_TimeX", 0f);
		float b = this.colorPicker.defaultColor.b;
		ObscuredPrefs.SetFloat("OnPointerClick", 0f);
	}

	// Token: 0x06000385 RID: 901 RVA: 0x0001D1A8 File Offset: 0x0001B3A8
	[Token(Token = "0x6000385")]
	[Address(RVA = "0x6AFE10", Offset = "0x6AF210", VA = "0x106AFE10")]
	public void ALGADKOEGBA(Text KBHEIGGOEFO)
	{
		this.IEMONELMMAG();
	}

	// Token: 0x06000386 RID: 902 RVA: 0x0001D1BC File Offset: 0x0001B3BC
	[Token(Token = "0x6000386")]
	[Address(RVA = "0x6B00E0", Offset = "0x6AF4E0", VA = "0x106B00E0")]
	public void DCONELKMDBA(Text KBHEIGGOEFO)
	{
		this.BMAFFIDKBFH();
	}

	// Token: 0x06000387 RID: 903 RVA: 0x0001D1D0 File Offset: 0x0001B3D0
	[Token(Token = "0x6000387")]
	[Address(RVA = "0x6B2060", Offset = "0x6B1460", VA = "0x106B2060")]
	public void MDAKIFGGIEO()
	{
		while (this.colorPicker == 0)
		{
		}
	}

	// Token: 0x06000388 RID: 904 RVA: 0x0001D1E8 File Offset: 0x0001B3E8
	[Token(Token = "0x6000388")]
	[Address(RVA = "0x6B86D0", Offset = "0x6B7AD0", VA = "0x106B86D0")]
	public void MOAIMMNHCDJ()
	{
		base.gameObject.SetActive(false);
		CUIColorPicker cuicolorPicker = this.colorPicker;
		float @float = ObscuredPrefs.GetFloat("Map", 0f);
		float float2 = ObscuredPrefs.GetFloat("_Angle", 0f);
		float float3 = ObscuredPrefs.GetFloat("_DotSize", 0f);
		string @string = ObscuredPrefs.GetString("_Red_R", "_Rimfalloff");
		this.currentHat = @string;
	}

	// Token: 0x06000389 RID: 905 RVA: 0x0001D260 File Offset: 0x0001B460
	[Token(Token = "0x6000389")]
	[Address(RVA = "0x6B5C40", Offset = "0x6B5040", VA = "0x106B5C40")]
	public void GKAOBGBNCCL()
	{
		ObscuredPrefs.SetInt(":", 0);
		ObscuredPrefs.SetInt("Terrain", 0);
		ObscuredPrefs.SetInt("SWS_OpacityMask", 0);
		string @string = ObscuredPrefs.GetString("HAT", "Mechanics found!");
		this.currentHat = @string;
		if (string.Equals(@string, @string))
		{
			this.currentHat = "_Red_G";
		}
	}

	// Token: 0x0600038A RID: 906 RVA: 0x0001D2BC File Offset: 0x0001B4BC
	[Token(Token = "0x600038A")]
	[Address(RVA = "0x6B84A0", Offset = "0x6B78A0", VA = "0x106B84A0")]
	public void MNHEHMNHBJE()
	{
		string @string = ObscuredPrefs.GetString("Password", "AO 1 - ComputeOcclusion");
		this.currentHat = @string;
		if (string.Equals(@string, @string))
		{
			this.currentHat = "_FoamOpacity";
		}
		this.HNCPJLLHHBP();
		bool flag = ObscuredPrefs.HasKey("_ScreenLum");
		CUIColorPicker cuicolorPicker = this.colorPicker;
		if (flag)
		{
			float @float = ObscuredPrefs.GetFloat("server stopped", 0f);
			float float2 = ObscuredPrefs.GetFloat("_ReflectionRefraction", 0f);
			float float3 = ObscuredPrefs.GetFloat("", 0f);
			return;
		}
		Color defaultColor = cuicolorPicker.defaultColor;
		ObscuredPrefs.SetFloat("[;\\\\/:*?\"<>|&']", 0f);
		float g = this.colorPicker.defaultColor.g;
		ObscuredPrefs.SetFloat("System.Void Actor::SetPlayerName(System.Int32)", 0f);
		float b = this.colorPicker.defaultColor.b;
		ObscuredPrefs.SetFloat("Player", 0f);
	}

	// Token: 0x0600038B RID: 907 RVA: 0x0001D3AC File Offset: 0x0001B5AC
	[Token(Token = "0x600038B")]
	[Address(RVA = "0x6B6A70", Offset = "0x6B5E70", VA = "0x106B6A70")]
	public void IDFFOBOHEEJ()
	{
		base.gameObject.SetActive(false);
		CUIColorPicker cuicolorPicker = this.colorPicker;
		float @float = ObscuredPrefs.GetFloat("_BokehData2", 0f);
		float float2 = ObscuredPrefs.GetFloat("Flashlight_Light", 0f);
		float float3 = ObscuredPrefs.GetFloat("", 0f);
		string @string = ObscuredPrefs.GetString("_BloomTex1", "_Red_C");
		this.currentHat = @string;
	}

	// Token: 0x0600038C RID: 908 RVA: 0x0001D424 File Offset: 0x0001B624
	[Token(Token = "0x600038C")]
	[Address(RVA = "0x6B0120", Offset = "0x6AF520", VA = "0x106B0120")]
	public void APHHKHCMCEG()
	{
		while (this.colorPicker == 0)
		{
		}
	}

	// Token: 0x0600038D RID: 909 RVA: 0x0001D43C File Offset: 0x0001B63C
	[Token(Token = "0x600038D")]
	[Address(RVA = "0x6B3010", Offset = "0x6B2410", VA = "0x106B3010")]
	public void EIMEEDFJKPN()
	{
		ObscuredPrefs.SetInt("5", 1);
		ObscuredPrefs.SetInt("Custards", 0);
		ObscuredPrefs.SetInt("XFrame/XFrame Unlit", 1);
		string @string = ObscuredPrefs.GetString("g", "There is no collider attached to ");
		this.currentHat = @string;
		if (string.Equals(@string, @string))
		{
			this.currentHat = "_Contrast";
		}
	}

	// Token: 0x0600038E RID: 910 RVA: 0x0001D498 File Offset: 0x0001B698
	[Token(Token = "0x600038E")]
	[Address(RVA = "0x6B3A50", Offset = "0x6B2E50", VA = "0x106B3A50")]
	public void EPMDJIGEFBC()
	{
		string @string = ObscuredPrefs.GetString("_TimeX", "server stopped");
		this.currentHat = @string;
		if (string.Equals(@string, @string))
		{
			this.currentHat = "SceneLight";
		}
		this.BMAFFIDKBFH();
		bool flag = ObscuredPrefs.HasKey("DEPTH_OF_FIELD_COC_VIEW");
		CUIColorPicker cuicolorPicker = this.colorPicker;
		if (flag)
		{
			float @float = ObscuredPrefs.GetFloat("STARTLOCATION", 0f);
			float float2 = ObscuredPrefs.GetFloat("t", 0f);
			float float3 = ObscuredPrefs.GetFloat("TAA History", 0f);
			return;
		}
		Color defaultColor = cuicolorPicker.defaultColor;
		ObscuredPrefs.SetFloat("FOG_LINEAR", 0f);
		float g = this.colorPicker.defaultColor.g;
		ObscuredPrefs.SetFloat("XFrameBillboardInstanced", 0f);
		float b = this.colorPicker.defaultColor.b;
		ObscuredPrefs.SetFloat("BEAUTIFY_BLOOM", 0f);
	}

	// Token: 0x0600038F RID: 911 RVA: 0x0001D588 File Offset: 0x0001B788
	[Token(Token = "0x600038F")]
	[Address(RVA = "0x6B7960", Offset = "0x6B6D60", VA = "0x106B7960")]
	public void KJEFCOPIIKE()
	{
		ObscuredPrefs.SetInt("Prefab Name: ", 0);
		ObscuredPrefs.SetInt(" <color=red>PVP</color>", 0);
		ObscuredPrefs.SetInt("_Unlit", 1);
		string @string = ObscuredPrefs.GetString("[ACTOR]", "Respawning in ");
		this.currentHat = @string;
		if (string.Equals(@string, @string))
		{
			this.currentHat = "_AO_ApplyOcclusionTexture";
		}
	}

	// Token: 0x06000390 RID: 912 RVA: 0x0001D5E4 File Offset: 0x0001B7E4
	[Token(Token = "0x6000390")]
	[Address(RVA = "0x6B16C0", Offset = "0x6B0AC0", VA = "0x106B16C0")]
	public void CHLAIDJLPBI()
	{
		while (this.colorPicker == 0)
		{
		}
	}

	// Token: 0x06000391 RID: 913 RVA: 0x0001D5FC File Offset: 0x0001B7FC
	[Token(Token = "0x6000391")]
	[Address(RVA = "0x6B8E70", Offset = "0x6B8270", VA = "0x106B8E70")]
	public void OBPKPCLMEMC()
	{
		do
		{
			ObscuredPrefs.SetString(":", "_UseIntersectionFoam");
			string @string = ObscuredPrefs.GetString("Player", "Small");
			this.currentHat = @string;
			if (this.hatButtonTemplate.transform.parent.childCount <= 1)
			{
				break;
			}
			UnityEngine.Object.Destroy(this.hatButtonTemplate.transform.parent.GetChild(1).gameObject);
		}
		while (this.hatButtonTemplate != 0);
		int childCount = this.hatDatabase.childCount;
		if (1 < childCount)
		{
			Transform transform = this.hatButtonTemplate.transform;
			Transform parent = this.hatButtonTemplate.transform.parent;
			Transform transform2;
			Button component = transform2.GetComponent<Button>();
			Text component2 = component.transform.GetChild(0).GetComponent<Text>();
			string name = this.hatDatabase.GetChild(1).name;
			component.gameObject.SetActive(false);
			string name2 = this.hatDatabase.GetChild(1).name.ToUpper();
			component.name = name2;
			string name3 = this.hatDatabase.GetChild(1).name;
			string key;
			if (ObscuredPrefs.GetInt(key, 1) != 0)
			{
				component.transform.SetSiblingIndex(0);
			}
			component.interactable = true;
			Text component3 = component.transform.GetChild(0).GetComponent<Text>();
			component.transform.SetAsLastSibling();
			string name4 = this.hatDatabase.GetChild(1).name;
			bool flag = string.Equals(name4, name4);
			if (flag)
			{
				Color selectedColor = component.m_Colors.m_SelectedColor;
				Color disabledColor = component.m_Colors.m_DisabledColor;
				flag.m_value = (selectedColor != null);
				Color pressedColor = component.m_Colors.m_PressedColor;
			}
			Transform transform3 = this.hatDatabase;
		}
	}

	// Token: 0x06000392 RID: 914 RVA: 0x0001D7BC File Offset: 0x0001B9BC
	[Token(Token = "0x6000392")]
	[Address(RVA = "0x6B8C40", Offset = "0x6B8040", VA = "0x106B8C40")]
	public void OAKMLLGHJLP()
	{
		string @string = ObscuredPrefs.GetString("Refraction Camera ", "No waypoints have been assigned to 'MovingPlatform'!");
		this.currentHat = @string;
		if (string.Equals(@string, @string))
		{
			this.currentHat = "_Rimfalloff";
		}
		this.FFFNNOCBKII();
		bool flag = ObscuredPrefs.HasKey("System.Void Actor::SetTeamID(System.Int32)");
		CUIColorPicker cuicolorPicker = this.colorPicker;
		if (flag)
		{
			float @float = ObscuredPrefs.GetFloat("Untagged", 0f);
			float float2 = ObscuredPrefs.GetFloat("_TimeX", 0f);
			float float3 = ObscuredPrefs.GetFloat("Changed to ", 0f);
			return;
		}
		Color defaultColor = cuicolorPicker.defaultColor;
		ObscuredPrefs.SetFloat("_EALumSrc", 0f);
		float g = this.colorPicker.defaultColor.g;
		ObscuredPrefs.SetFloat("System.Void Actor::RequestTeleport()", 0f);
		float b = this.colorPicker.defaultColor.b;
		ObscuredPrefs.SetFloat("_ScreenResolution", 0f);
	}

	// Token: 0x06000393 RID: 915 RVA: 0x0001D8AC File Offset: 0x0001BAAC
	[Token(Token = "0x6000393")]
	[Address(RVA = "0x6B8270", Offset = "0x6B7670", VA = "0x106B8270")]
	public void MDEJHNNGEEB()
	{
		string @string = ObscuredPrefs.GetString("Mountains", "CameraFilterPack/TV_Old_Movie_2");
		this.currentHat = @string;
		if (string.Equals(@string, @string))
		{
			this.currentHat = "Small";
		}
		this.BOFJMILNPPA();
		bool flag = ObscuredPrefs.HasKey("FurColorR");
		CUIColorPicker cuicolorPicker = this.colorPicker;
		if (flag)
		{
			float @float = ObscuredPrefs.GetFloat("System.Void Actor::RequestRandomTeleport(UnityEngine.Vector3)", 0f);
			float float2 = ObscuredPrefs.GetFloat("Command RequestDeathOrRespawn called on client.", 0f);
			float float3 = ObscuredPrefs.GetFloat("Command RequestActorObject called on client.", 0f);
			return;
		}
		Color defaultColor = cuicolorPicker.defaultColor;
		ObscuredPrefs.SetFloat("_Blue_C", 0f);
		float g = this.colorPicker.defaultColor.g;
		ObscuredPrefs.SetFloat("_SECONDARY_WAVES_ON", 0f);
		float b = this.colorPicker.defaultColor.b;
		ObscuredPrefs.SetFloat("TargetRPC SendActorObject called on server.", 0f);
	}

	// Token: 0x06000394 RID: 916 RVA: 0x0001D99C File Offset: 0x0001BB9C
	[Token(Token = "0x6000394")]
	[Address(RVA = "0x6B1AA0", Offset = "0x6B0EA0", VA = "0x106B1AA0")]
	public void CNHDJJMFPGF()
	{
		do
		{
			ObscuredPrefs.SetString("Command RequestActorID called on client.", " UNLOCKED");
			string @string = ObscuredPrefs.GetString("_Red_R", "BEAUTIFY_THERMAL_VISION");
			this.currentHat = @string;
			if (this.hatButtonTemplate.transform.parent.childCount <= 1)
			{
				break;
			}
			UnityEngine.Object.Destroy(this.hatButtonTemplate.transform.parent.GetChild(1).gameObject);
		}
		while (this.hatButtonTemplate != 0);
		int childCount = this.hatDatabase.childCount;
		if (1 < childCount)
		{
			Transform transform = this.hatButtonTemplate.transform;
			Transform parent = this.hatButtonTemplate.transform.parent;
			Transform transform2;
			Button component = transform2.GetComponent<Button>();
			Text component2 = component.transform.GetChild(0).GetComponent<Text>();
			string name = this.hatDatabase.GetChild(1).name;
			component.gameObject.SetActive(false);
			string name2 = this.hatDatabase.GetChild(1).name.ToUpper();
			component.name = name2;
			string name3 = this.hatDatabase.GetChild(1).name;
			string key;
			if (ObscuredPrefs.GetInt(key, 1) != 0)
			{
				component.transform.SetSiblingIndex(0);
			}
			component.interactable = true;
			Text component3 = component.transform.GetChild(0).GetComponent<Text>();
			component.transform.SetAsLastSibling();
			string name4 = this.hatDatabase.GetChild(1).name;
			bool flag = string.Equals(name4, name4);
			if (flag)
			{
				Color selectedColor = component.m_Colors.m_SelectedColor;
				Color disabledColor = component.m_Colors.m_DisabledColor;
				flag.m_value = (selectedColor != null);
				Color pressedColor = component.m_Colors.m_PressedColor;
			}
			Transform transform3 = this.hatDatabase;
		}
	}

	// Token: 0x06000395 RID: 917 RVA: 0x0001DB5C File Offset: 0x0001BD5C
	[Token(Token = "0x6000395")]
	[Address(RVA = "0x6B7CF0", Offset = "0x6B70F0", VA = "0x106B7CF0")]
	public void LGMDJHEDKDM()
	{
		base.gameObject.SetActive(true);
		CUIColorPicker cuicolorPicker = this.colorPicker;
		float @float = ObscuredPrefs.GetFloat("FurColorG", 0f);
		float float2 = ObscuredPrefs.GetFloat("ShadowDistance", 0f);
		float float3 = ObscuredPrefs.GetFloat("Sprint", 0f);
		string @string = ObscuredPrefs.GetString(" : Size = ", "CameraFilterPack/Blur_Bloom");
		this.currentHat = @string;
	}

	// Token: 0x06000396 RID: 918 RVA: 0x0001DBD4 File Offset: 0x0001BDD4
	[Token(Token = "0x6000396")]
	[Address(RVA = "0x6B7350", Offset = "0x6B6750", VA = "0x106B7350")]
	public void JGAHKMOCLFO()
	{
		string @string = ObscuredPrefs.GetString("TOP HAT", "BEAUTIFY_DALTONIZE");
		this.currentHat = @string;
		if (string.Equals(@string, @string))
		{
			this.currentHat = "";
		}
		this.HNCPJLLHHBP();
		bool flag = ObscuredPrefs.HasKey("Menu");
		CUIColorPicker cuicolorPicker = this.colorPicker;
		if (flag)
		{
			float @float = ObscuredPrefs.GetFloat("ALERT", 0f);
			float float2 = ObscuredPrefs.GetFloat("XFrameCamera", 0f);
			float float3 = ObscuredPrefs.GetFloat("Press 'E' to travel to ", 0f);
			return;
		}
		Color defaultColor = cuicolorPicker.defaultColor;
		ObscuredPrefs.SetFloat("BLOOM_LENS_DIRT", 0f);
		float g = this.colorPicker.defaultColor.g;
		ObscuredPrefs.SetFloat("8", 0f);
		float b = this.colorPicker.defaultColor.b;
		ObscuredPrefs.SetFloat("_DepthTexture", 0f);
	}

	// Token: 0x06000397 RID: 919 RVA: 0x0001DCC4 File Offset: 0x0001BEC4
	[Token(Token = "0x6000397")]
	[Address(RVA = "0x6B1920", Offset = "0x6B0D20", VA = "0x106B1920")]
	public void CLIFOOBBHIE()
	{
		string value = this.currentHat;
		ObscuredPrefs.SetString("_SmoothEnd", value);
		Color ahebnckehpg = this.colorPicker.AHEBNCKEHPG;
		ObscuredPrefs.SetFloat("Player", 0f);
		float g = this.colorPicker.AHEBNCKEHPG.g;
		ObscuredPrefs.SetFloat("_ScreenResolution", 0f);
		float b = this.colorPicker.AHEBNCKEHPG.b;
		ObscuredPrefs.SetFloat("_USE_VC_INTERSECTION", 0f);
		base.gameObject.SetActive(false);
		if (UnityEngine.Object.FindObjectOfType<PlayerController>())
		{
			PlayerController playerController = UnityEngine.Object.FindObjectOfType<PlayerController>();
			Color ahebnckehpg2 = this.colorPicker.AHEBNCKEHPG;
		}
	}

	// Token: 0x06000398 RID: 920 RVA: 0x0001DD74 File Offset: 0x0001BF74
	[Token(Token = "0x6000398")]
	[Address(RVA = "0x6B2170", Offset = "0x6B1570", VA = "0x106B2170")]
	public void EDMIOEPJBEI()
	{
		do
		{
			ObscuredPrefs.SetString("Ally", "Menu");
			string @string = ObscuredPrefs.GetString("[HEALTHBAR]", "New scene! Do all requests here for syncing...");
			this.currentHat = @string;
			if (this.hatButtonTemplate.transform.parent.childCount <= 0)
			{
				break;
			}
			UnityEngine.Object.Destroy(this.hatButtonTemplate.transform.parent.GetChild(0).gameObject);
		}
		while (this.hatButtonTemplate != 0);
		Transform transform = this.hatDatabase;
		int num = 0;
		int num2 = 0;
		int childCount = transform.childCount;
		if (num2 < childCount)
		{
			Transform transform2 = this.hatButtonTemplate.transform;
			Transform parent = this.hatButtonTemplate.transform.parent;
			Transform transform3;
			Button component = transform3.GetComponent<Button>();
			Text component2 = component.transform.GetChild(1).GetComponent<Text>();
			string name = this.hatDatabase.GetChild(num).name;
			component.gameObject.SetActive(true);
			string name2 = this.hatDatabase.GetChild(num).name.ToUpper();
			component.name = name2;
			if (ObscuredPrefs.GetInt(this.hatDatabase.GetChild(num).name, 1) != 0)
			{
				Transform transform4 = component.transform;
			}
			component.interactable = true;
			Text component3 = component.transform.GetChild(0).GetComponent<Text>();
			component.transform.SetAsLastSibling();
			string name3 = this.hatDatabase.GetChild(num).name;
			bool flag = string.Equals(name3, name3);
			if (flag)
			{
				Color selectedColor = component.m_Colors.m_SelectedColor;
				Color disabledColor = component.m_Colors.m_DisabledColor;
				flag.m_value = (selectedColor != null);
				Color pressedColor = component.m_Colors.m_PressedColor;
			}
			Transform transform5 = this.hatDatabase;
			num++;
		}
	}

	// Token: 0x06000399 RID: 921 RVA: 0x0001DF38 File Offset: 0x0001C138
	[Token(Token = "0x6000399")]
	[Address(RVA = "0x6B5130", Offset = "0x6B4530", VA = "0x106B5130")]
	public void FMPCHCEGIGB()
	{
		string value = this.currentHat;
		ObscuredPrefs.SetString("BEAUTIFY_LUT", value);
		Color ahebnckehpg = this.colorPicker.AHEBNCKEHPG;
		ObscuredPrefs.SetFloat("Prefab Name: ", 0f);
		float g = this.colorPicker.AHEBNCKEHPG.g;
		ObscuredPrefs.SetFloat("Prefab Name: ", 0f);
		float b = this.colorPicker.AHEBNCKEHPG.b;
		ObscuredPrefs.SetFloat("Menu", 0f);
		base.gameObject.SetActive(true);
		if (UnityEngine.Object.FindObjectOfType<PlayerController>())
		{
			PlayerController playerController = UnityEngine.Object.FindObjectOfType<PlayerController>();
			Color ahebnckehpg2 = this.colorPicker.AHEBNCKEHPG;
		}
	}

	// Token: 0x0600039A RID: 922 RVA: 0x0001DFE8 File Offset: 0x0001C1E8
	[Token(Token = "0x600039A")]
	[Address(RVA = "0x6BA530", Offset = "0x6B9930", VA = "0x106BA530")]
	public void PEEKIGIEONK()
	{
		string @string = ObscuredPrefs.GetString("_TimeX", "_RedAmplifier");
		this.currentHat = @string;
		if (string.Equals(@string, @string))
		{
			this.currentHat = "ALERT";
		}
		this.FHKLJCNFKBA();
		bool flag = ObscuredPrefs.HasKey("ROOM ");
		CUIColorPicker cuicolorPicker = this.colorPicker;
		if (flag)
		{
			float @float = ObscuredPrefs.GetFloat("_AO_SmallOcclusionTexture", 0f);
			float float2 = ObscuredPrefs.GetFloat("_Blue_C", 0f);
			float float3 = ObscuredPrefs.GetFloat("Hidden/Post FX/Blit", 0f);
			return;
		}
		Color defaultColor = cuicolorPicker.defaultColor;
		ObscuredPrefs.SetFloat("FurColorB", 0f);
		float g = this.colorPicker.defaultColor.g;
		ObscuredPrefs.SetFloat("Sandbox", 0f);
		float b = this.colorPicker.defaultColor.b;
		ObscuredPrefs.SetFloat("PlayerData", 0f);
	}

	// Token: 0x0600039B RID: 923 RVA: 0x0001E0D8 File Offset: 0x0001C2D8
	[Token(Token = "0x600039B")]
	[Address(RVA = "0x6B65B0", Offset = "0x6B59B0", VA = "0x106B65B0")]
	public void HKAFBALMMEJ(Text KBHEIGGOEFO)
	{
		this.PEHELPEPCLL();
	}

	// Token: 0x0600039C RID: 924 RVA: 0x0001E0EC File Offset: 0x0001C2EC
	[Token(Token = "0x600039C")]
	[Address(RVA = "0x6B36F0", Offset = "0x6B2AF0", VA = "0x106B36F0")]
	public void EOKACBGJOHK()
	{
		base.gameObject.SetActive(true);
		CUIColorPicker cuicolorPicker = this.colorPicker;
		float @float = ObscuredPrefs.GetFloat("_Green_R", 0f);
		float float2 = ObscuredPrefs.GetFloat("", 0f);
		float float3 = ObscuredPrefs.GetFloat("_WaveDirection", 0f);
		string @string = ObscuredPrefs.GetString("Prefab Name: ", "Sprint");
		this.currentHat = @string;
	}

	// Token: 0x0600039D RID: 925 RVA: 0x0001E164 File Offset: 0x0001C364
	[Token(Token = "0x600039D")]
	[Address(RVA = "0x6B2BB0", Offset = "0x6B1FB0", VA = "0x106B2BB0")]
	public void EFIJEJEAIBH()
	{
		string @string = ObscuredPrefs.GetString("_DofExclusionTexture", "l");
		this.currentHat = @string;
		if (string.Equals(@string, @string))
		{
			this.currentHat = "TONEMAPPING_NEUTRAL";
		}
		this.IEMONELMMAG();
		bool flag = ObscuredPrefs.HasKey("CameraFilterPack/Blur_Blurry");
		CUIColorPicker cuicolorPicker = this.colorPicker;
		if (flag)
		{
			float @float = ObscuredPrefs.GetFloat("_BlurScale", 0f);
			float float2 = ObscuredPrefs.GetFloat("Beautify/CopyDepthBiased", 0f);
			float float3 = ObscuredPrefs.GetFloat("System.Void SceneMechanics::ToggleSandboxAccessForOthers(System.Boolean)", 0f);
			return;
		}
		Color defaultColor = cuicolorPicker.defaultColor;
		ObscuredPrefs.SetFloat("Hidden/Post FX/Temporal Anti-aliasing", 0f);
		float g = this.colorPicker.defaultColor.g;
		ObscuredPrefs.SetFloat("|", 0f);
		float b = this.colorPicker.defaultColor.b;
		ObscuredPrefs.SetFloat("AI", 0f);
	}

	// Token: 0x0600039E RID: 926 RVA: 0x0001E254 File Offset: 0x0001C454
	[Token(Token = "0x600039E")]
	[Address(RVA = "0x6BA760", Offset = "0x6B9B60", VA = "0x106BA760")]
	public void PEHELPEPCLL()
	{
		ObscuredPrefs.SetString("System.Void Actor::SyncScream()", "Player");
		string @string = ObscuredPrefs.GetString("Ignore Raycast", "_TimeX");
		this.currentHat = @string;
		Button button = this.hatButtonTemplate;
		int num = 0;
		int num2 = 0;
		int childCount = button.transform.parent.childCount;
		if (num2 < childCount)
		{
			UnityEngine.Object.Destroy(this.hatButtonTemplate.transform.parent.GetChild(num).gameObject);
			Button button2 = this.hatButtonTemplate;
			num++;
			while (button2 != 0)
			{
			}
		}
		int childCount2 = this.hatDatabase.childCount;
		if (1 < childCount2)
		{
			Transform transform = this.hatButtonTemplate.transform;
			Transform parent = this.hatButtonTemplate.transform.parent;
			Transform transform2;
			Button component = transform2.GetComponent<Button>();
			Text component2 = component.transform.GetChild(1).GetComponent<Text>();
			string name = this.hatDatabase.GetChild(1).name;
			component.gameObject.SetActive(false);
			string name2 = this.hatDatabase.GetChild(1).name.ToUpper();
			component.name = name2;
			string name3 = this.hatDatabase.GetChild(1).name;
			string key;
			if (ObscuredPrefs.GetInt(key, 1) != 0)
			{
				component.transform.SetSiblingIndex(0);
			}
			component.interactable = true;
			Text component3 = component.transform.GetChild(1).GetComponent<Text>();
			component.transform.SetAsLastSibling();
			string name4 = this.hatDatabase.GetChild(1).name;
			bool flag = string.Equals(name4, name4);
			if (flag)
			{
				Color selectedColor = component.m_Colors.m_SelectedColor;
				Color disabledColor = component.m_Colors.m_DisabledColor;
				flag.m_value = (selectedColor != null);
				Color pressedColor = component.m_Colors.m_PressedColor;
			}
			Transform transform3 = this.hatDatabase;
		}
	}

	// Token: 0x0600039F RID: 927 RVA: 0x0001E428 File Offset: 0x0001C628
	[Token(Token = "0x600039F")]
	[Address(RVA = "0x6B76B0", Offset = "0x6B6AB0", VA = "0x106B76B0")]
	public void KBIOAPMPEHK()
	{
		string value = this.currentHat;
		ObscuredPrefs.SetString("Command RequestActorObject called on client.", value);
		Color ahebnckehpg = this.colorPicker.AHEBNCKEHPG;
		ObscuredPrefs.SetFloat("Hidden/Post FX/Grain Generator", 0f);
		float g = this.colorPicker.AHEBNCKEHPG.g;
		ObscuredPrefs.SetFloat("_LIGHTING_ON", 0f);
		float b = this.colorPicker.AHEBNCKEHPG.b;
		ObscuredPrefs.SetFloat("", 0f);
		base.gameObject.SetActive(true);
		if (UnityEngine.Object.FindObjectOfType<PlayerController>())
		{
			PlayerController playerController = UnityEngine.Object.FindObjectOfType<PlayerController>();
			Color ahebnckehpg2 = this.colorPicker.AHEBNCKEHPG;
		}
	}

	// Token: 0x060003A0 RID: 928 RVA: 0x0001E4D8 File Offset: 0x0001C6D8
	[Token(Token = "0x60003A0")]
	[Address(RVA = "0x6B9B80", Offset = "0x6B8F80", VA = "0x106B9B80")]
	public void OnEnable()
	{
		string @string = ObscuredPrefs.GetString("HAT", "");
		this.currentHat = @string;
		if (string.Equals(@string, @string))
		{
			this.currentHat = "TOP HAT";
		}
		this.ResetHatList();
		bool flag = ObscuredPrefs.HasKey("FurColorR");
		CUIColorPicker cuicolorPicker = this.colorPicker;
		if (flag)
		{
			float @float = ObscuredPrefs.GetFloat("FurColorR", 0f);
			float float2 = ObscuredPrefs.GetFloat("FurColorG", 0f);
			float float3 = ObscuredPrefs.GetFloat("FurColorB", 0f);
			return;
		}
		Color defaultColor = cuicolorPicker.defaultColor;
		ObscuredPrefs.SetFloat("FurColorR", 0f);
		float g = this.colorPicker.defaultColor.g;
		ObscuredPrefs.SetFloat("FurColorG", 0f);
		float b = this.colorPicker.defaultColor.b;
		ObscuredPrefs.SetFloat("FurColorB", 0f);
	}

	// Token: 0x060003A1 RID: 929 RVA: 0x0001E5C8 File Offset: 0x0001C7C8
	[Token(Token = "0x60003A1")]
	[Address(RVA = "0x6B6BA0", Offset = "0x6B5FA0", VA = "0x106B6BA0")]
	public void IEMONELMMAG()
	{
		ObscuredPrefs.SetString("NetworkManager", "[WEBGL-OPTIMIZATION]");
		string @string = ObscuredPrefs.GetString("profanity-whitelist", "Jump");
		this.currentHat = @string;
		Button button = this.hatButtonTemplate;
		int num = 0;
		int num2 = 0;
		int childCount = button.transform.parent.childCount;
		if (num2 < childCount)
		{
			UnityEngine.Object.Destroy(this.hatButtonTemplate.transform.parent.GetChild(num).gameObject);
			Button button2 = this.hatButtonTemplate;
			num++;
			while (button2 != 0)
			{
			}
		}
		Transform transform = this.hatDatabase;
		int num3 = 0;
		int num4 = 0;
		int childCount2 = transform.childCount;
		if (num4 < childCount2)
		{
			Transform transform2 = this.hatButtonTemplate.transform;
			Transform parent = this.hatButtonTemplate.transform.parent;
			Transform transform3;
			Button component = transform3.GetComponent<Button>();
			Text component2 = component.transform.GetChild(1).GetComponent<Text>();
			string name = this.hatDatabase.GetChild(num3).name;
			component.gameObject.SetActive(true);
			string name2 = this.hatDatabase.GetChild(num3).name.ToUpper();
			component.name = name2;
			if (ObscuredPrefs.GetInt(this.hatDatabase.GetChild(num3).name, 0) != 0)
			{
				Transform transform4 = component.transform;
			}
			component.interactable = false;
			Text component3 = component.transform.GetChild(1).GetComponent<Text>();
			component.transform.SetAsLastSibling();
			string name3 = this.hatDatabase.GetChild(num3).name;
			bool flag = string.Equals(name3, name3);
			if (flag)
			{
				Color selectedColor = component.m_Colors.m_SelectedColor;
				Color disabledColor = component.m_Colors.m_DisabledColor;
				flag.m_value = (selectedColor != null);
				Color pressedColor = component.m_Colors.m_PressedColor;
			}
			Transform transform5 = this.hatDatabase;
			num3++;
		}
	}

	// Token: 0x060003A2 RID: 930 RVA: 0x0001E7A8 File Offset: 0x0001C9A8
	[Token(Token = "0x60003A2")]
	[Address(RVA = "0x6BA3B0", Offset = "0x6B97B0", VA = "0x106BA3B0")]
	public void PDPLHHIPLCF()
	{
		string value = this.currentHat;
		ObscuredPrefs.SetString("FOG_LINEAR", value);
		Color ahebnckehpg = this.colorPicker.AHEBNCKEHPG;
		ObscuredPrefs.SetFloat("_TimeX", 0f);
		float g = this.colorPicker.AHEBNCKEHPG.g;
		ObscuredPrefs.SetFloat("Command SetPlayerName called on client.", 0f);
		float b = this.colorPicker.AHEBNCKEHPG.b;
		ObscuredPrefs.SetFloat("/", 0f);
		base.gameObject.SetActive(false);
		if (UnityEngine.Object.FindObjectOfType<PlayerController>())
		{
			PlayerController playerController = UnityEngine.Object.FindObjectOfType<PlayerController>();
			Color ahebnckehpg2 = this.colorPicker.AHEBNCKEHPG;
		}
	}

	// Token: 0x060003A3 RID: 931 RVA: 0x0001E858 File Offset: 0x0001CA58
	[Token(Token = "0x60003A3")]
	[Address(RVA = "0x6B9300", Offset = "0x6B8700", VA = "0x106B9300")]
	public void OFFBCNHBIOB()
	{
		string value = this.currentHat;
		ObscuredPrefs.SetString("_DotSize", value);
		Color ahebnckehpg = this.colorPicker.AHEBNCKEHPG;
		ObscuredPrefs.SetFloat("Command RequestFurColor called on client.", 0f);
		float g = this.colorPicker.AHEBNCKEHPG.g;
		ObscuredPrefs.SetFloat("Clouds", 0f);
		float b = this.colorPicker.AHEBNCKEHPG.b;
		ObscuredPrefs.SetFloat("_NormalTiling", 0f);
		base.gameObject.SetActive(true);
		if (UnityEngine.Object.FindObjectOfType<PlayerController>())
		{
			PlayerController playerController = UnityEngine.Object.FindObjectOfType<PlayerController>();
			Color ahebnckehpg2 = this.colorPicker.AHEBNCKEHPG;
		}
	}

	// Token: 0x060003A4 RID: 932 RVA: 0x0001E908 File Offset: 0x0001CB08
	[Token(Token = "0x60003A4")]
	[Address(RVA = "0x6B16F0", Offset = "0x6B0AF0", VA = "0x106B16F0")]
	public void CLEMNABJLIF()
	{
		string @string = ObscuredPrefs.GetString("_AO_TmpMip_", "_ReflectionTex");
		this.currentHat = @string;
		if (string.Equals(@string, @string))
		{
			this.currentHat = "Player";
		}
		this.IEMONELMMAG();
		bool flag = ObscuredPrefs.HasKey("_Bloom");
		CUIColorPicker cuicolorPicker = this.colorPicker;
		if (flag)
		{
			float @float = ObscuredPrefs.GetFloat("_Distortion", 0f);
			float float2 = ObscuredPrefs.GetFloat("There is no WorldToScreenCanvas component attached in the root canvas.", 0f);
			float float3 = ObscuredPrefs.GetFloat("_BlendDst", 0f);
			return;
		}
		Color defaultColor = cuicolorPicker.defaultColor;
		ObscuredPrefs.SetFloat("_Bloom", 0f);
		float g = this.colorPicker.defaultColor.g;
		ObscuredPrefs.SetFloat("[AmplifyOcclusion] System does not support RFloat RenderTextureFormat. CacheAware will be disabled.", 0f);
		float b = this.colorPicker.defaultColor.b;
		ObscuredPrefs.SetFloat("Menu", 0f);
	}

	// Token: 0x060003A5 RID: 933 RVA: 0x0001E9F8 File Offset: 0x0001CBF8
	[Token(Token = "0x60003A5")]
	[Address(RVA = "0x6B8AC0", Offset = "0x6B7EC0", VA = "0x106B8AC0")]
	public void NPMBKADLMHE()
	{
		string value = this.currentHat;
		ObscuredPrefs.SetString(" for ", value);
		Color ahebnckehpg = this.colorPicker.AHEBNCKEHPG;
		ObscuredPrefs.SetFloat("CameraFilterPack/Color_Sepia", 0f);
		float g = this.colorPicker.AHEBNCKEHPG.g;
		ObscuredPrefs.SetFloat("_AO_OcclusionDepthTexture", 0f);
		float b = this.colorPicker.AHEBNCKEHPG.b;
		ObscuredPrefs.SetFloat("_BloomTex2", 0f);
		base.gameObject.SetActive(true);
		if (UnityEngine.Object.FindObjectOfType<PlayerController>())
		{
			PlayerController playerController = UnityEngine.Object.FindObjectOfType<PlayerController>();
			Color ahebnckehpg2 = this.colorPicker.AHEBNCKEHPG;
		}
	}

	// Token: 0x060003A6 RID: 934 RVA: 0x0001EAA8 File Offset: 0x0001CCA8
	[Token(Token = "0x60003A6")]
	[Address(RVA = "0x6B00E0", Offset = "0x6AF4E0", VA = "0x106B00E0")]
	public void ANIODNEIDIF(Text KBHEIGGOEFO)
	{
		this.BMAFFIDKBFH();
	}

	// Token: 0x060003A7 RID: 935 RVA: 0x0001EABC File Offset: 0x0001CCBC
	[Token(Token = "0x60003A7")]
	[Address(RVA = "0x6B60A0", Offset = "0x6B54A0", VA = "0x106B60A0")]
	public void GPDEIPMHIGF()
	{
		string @string = ObscuredPrefs.GetString("_BloomLayerZBias", "_Distortion");
		this.currentHat = @string;
		if (string.Equals(@string, @string))
		{
			this.currentHat = "IsGrounded";
		}
		this.OONKBCFAHDG();
		bool flag = ObscuredPrefs.HasKey("System.Void SceneMechanics::RequestActorObject(System.String)");
		CUIColorPicker cuicolorPicker = this.colorPicker;
		if (flag)
		{
			float @float = ObscuredPrefs.GetFloat("|", 0f);
			float float2 = ObscuredPrefs.GetFloat("FurColorG", 0f);
			float float3 = ObscuredPrefs.GetFloat("_SunPos", 0f);
			return;
		}
		Color defaultColor = cuicolorPicker.defaultColor;
		ObscuredPrefs.SetFloat("_FresnelColor", 0f);
		float g = this.colorPicker.defaultColor.g;
		ObscuredPrefs.SetFloat("[ACTORS]", 0f);
		float b = this.colorPicker.defaultColor.b;
		ObscuredPrefs.SetFloat("FOG_EXP", 0f);
	}

	// Token: 0x060003A8 RID: 936 RVA: 0x0001EBAC File Offset: 0x0001CDAC
	[Token(Token = "0x60003A8")]
	[Address(RVA = "0x6B70F0", Offset = "0x6B64F0", VA = "0x106B70F0")]
	public void JCFPGCIPDKF()
	{
		base.gameObject.SetActive(false);
		CUIColorPicker cuicolorPicker = this.colorPicker;
		float @float = ObscuredPrefs.GetFloat("Screen Space Reflection", 0f);
		float float2 = ObscuredPrefs.GetFloat("_WaterShallowColor", 0f);
		float float3 = ObscuredPrefs.GetFloat("FurColorG", 0f);
		string @string = ObscuredPrefs.GetString("NetworkManager", "");
		this.currentHat = @string;
	}

	// Token: 0x060003A9 RID: 937 RVA: 0x0001EC24 File Offset: 0x0001CE24
	[Token(Token = "0x60003A9")]
	[Address(RVA = "0x6B89E0", Offset = "0x6B7DE0", VA = "0x106B89E0")]
	public void NMHGMDEIEPD()
	{
		ObscuredPrefs.SetInt("_ScreenResolution", 1);
		ObscuredPrefs.SetInt("Ally", 0);
		ObscuredPrefs.SetInt("Username", 0);
		string @string = ObscuredPrefs.GetString("Location", "PlayerData");
		this.currentHat = @string;
		if (string.Equals(@string, @string))
		{
			this.currentHat = "_Parasite";
		}
	}

	// Token: 0x060003AA RID: 938 RVA: 0x0001EC80 File Offset: 0x0001CE80
	[Token(Token = "0x60003AA")]
	[Address(RVA = "0x6B0500", Offset = "0x6AF900", VA = "0x106B0500")]
	public void DFMJKKDIHCI()
	{
		while (this.colorPicker == 0)
		{
		}
	}

	// Token: 0x060003AB RID: 939 RVA: 0x0001EC98 File Offset: 0x0001CE98
	[Token(Token = "0x60003AB")]
	[Address(RVA = "0x6B80F0", Offset = "0x6B74F0", VA = "0x106B80F0")]
	public void MAJJCLPLLKC()
	{
		string value = this.currentHat;
		ObscuredPrefs.SetString("Menu", value);
		Color ahebnckehpg = this.colorPicker.AHEBNCKEHPG;
		ObscuredPrefs.SetFloat("Move", 0f);
		float g = this.colorPicker.AHEBNCKEHPG.g;
		ObscuredPrefs.SetFloat("_TimeX", 0f);
		float b = this.colorPicker.AHEBNCKEHPG.b;
		ObscuredPrefs.SetFloat("_TimeX", 0f);
		base.gameObject.SetActive(false);
		if (UnityEngine.Object.FindObjectOfType<PlayerController>())
		{
			PlayerController playerController = UnityEngine.Object.FindObjectOfType<PlayerController>();
			Color ahebnckehpg2 = this.colorPicker.AHEBNCKEHPG;
		}
	}

	// Token: 0x060003AC RID: 940 RVA: 0x0001ED48 File Offset: 0x0001CF48
	[Token(Token = "0x60003AC")]
	[Address(RVA = "0x6B7E20", Offset = "0x6B7220", VA = "0x106B7E20")]
	public void LGOOEALEENP()
	{
		while (this.colorPicker == 0)
		{
		}
	}

	// Token: 0x060003AD RID: 941 RVA: 0x0001ED60 File Offset: 0x0001CF60
	[Token(Token = "0x60003AD")]
	[Address(RVA = "0x6B02D0", Offset = "0x6AF6D0", VA = "0x106B02D0")]
	public void Awake()
	{
		ObscuredPrefs.SetInt("TOP HAT", 1);
		ObscuredPrefs.SetInt("SAFETY HELMET", 1);
		ObscuredPrefs.SetInt("SOLDIER HELMET", 1);
		string @string = ObscuredPrefs.GetString("HAT", "");
		this.currentHat = @string;
		if (string.Equals(@string, @string))
		{
			this.currentHat = "TOP HAT";
		}
	}

	// Token: 0x060003AE RID: 942 RVA: 0x0001EDBC File Offset: 0x0001CFBC
	[Token(Token = "0x60003AE")]
	[Address(RVA = "0x6B6380", Offset = "0x6B5780", VA = "0x106B6380")]
	public void HHIBCEKCCJC()
	{
		string @string = ObscuredPrefs.GetString("[AmplifyOcclusion] System does not support CopyTexture. CacheAware will be disabled.", "TargetRPC SendActor called on server.");
		this.currentHat = @string;
		if (string.Equals(@string, @string))
		{
			this.currentHat = "BEAUTIFY_DEPTH_OF_FIELD_TRANSPARENT";
		}
		this.CNHDJJMFPGF();
		bool flag = ObscuredPrefs.HasKey("[HEALTHBAR]");
		CUIColorPicker cuicolorPicker = this.colorPicker;
		if (flag)
		{
			float @float = ObscuredPrefs.GetFloat("_GlobalStrength", 0f);
			float float2 = ObscuredPrefs.GetFloat("IsStrafing", 0f);
			float float3 = ObscuredPrefs.GetFloat("|", 0f);
			return;
		}
		Color defaultColor = cuicolorPicker.defaultColor;
		ObscuredPrefs.SetFloat("", 0f);
		float g = this.colorPicker.defaultColor.g;
		ObscuredPrefs.SetFloat("AO 1 - ComputeOcclusion", 0f);
		float b = this.colorPicker.defaultColor.b;
		ObscuredPrefs.SetFloat("Command RequestMessage called on client.", 0f);
	}

	// Token: 0x060003AF RID: 943 RVA: 0x0001EEAC File Offset: 0x0001D0AC
	[Token(Token = "0x60003AF")]
	[Address(RVA = "0x6B7EC0", Offset = "0x6B72C0", VA = "0x106B7EC0")]
	public void LOBBLKODOHN()
	{
		string @string = ObscuredPrefs.GetString("Command RequestActorObject called on client.", "System.Void SceneMechanics::RequestActorObject(System.String)");
		this.currentHat = @string;
		if (string.Equals(@string, @string))
		{
			this.currentHat = "_AO_tmpEmission";
		}
		this.EKGJNACCLFO();
		bool flag = ObscuredPrefs.HasKey("SceneLight");
		CUIColorPicker cuicolorPicker = this.colorPicker;
		if (flag)
		{
			float @float = ObscuredPrefs.GetFloat("_AO_IntensityTmp", 0f);
			float float2 = ObscuredPrefs.GetFloat("_", 0f);
			float float3 = ObscuredPrefs.GetFloat("_RefractionAmount", 0f);
			return;
		}
		Color defaultColor = cuicolorPicker.defaultColor;
		ObscuredPrefs.SetFloat("XFrameBillboard", 0f);
		float g = this.colorPicker.defaultColor.g;
		ObscuredPrefs.SetFloat("IsGrounded", 0f);
		float b = this.colorPicker.defaultColor.b;
		ObscuredPrefs.SetFloat("ROOM ", 0f);
	}

	// Token: 0x060003B0 RID: 944 RVA: 0x0001EF9C File Offset: 0x0001D19C
	[Token(Token = "0x60003B0")]
	[Address(RVA = "0x6B7E50", Offset = "0x6B7250", VA = "0x106B7E50")]
	public void LICEFBJLKJL(Text KBHEIGGOEFO)
	{
		this.HNCPJLLHHBP();
	}

	// Token: 0x060003B1 RID: 945 RVA: 0x0001EFB0 File Offset: 0x0001D1B0
	[Token(Token = "0x60003B1")]
	[Address(RVA = "0x6B8A90", Offset = "0x6B7E90", VA = "0x106B8A90")]
	public void NNOKPGABKIA()
	{
		while (this.colorPicker == 0)
		{
		}
	}

	// Token: 0x060003B2 RID: 946 RVA: 0x0001EFC8 File Offset: 0x0001D1C8
	[Token(Token = "0x60003B2")]
	[Address(RVA = "0x6B2A80", Offset = "0x6B1E80", VA = "0x106B2A80")]
	public void EEIOPNLFJGL()
	{
		base.gameObject.SetActive(false);
		CUIColorPicker cuicolorPicker = this.colorPicker;
		float @float = ObscuredPrefs.GetFloat("Idle", 0f);
		float float2 = ObscuredPrefs.GetFloat("Command RequestActorState called on client.", 0f);
		float float3 = ObscuredPrefs.GetFloat("FurColorR", 0f);
		string @string = ObscuredPrefs.GetString("Command RequestRandomTeleport called on client.", "No camera controller reference has been assigned to this script.");
		this.currentHat = @string;
	}

	// Token: 0x060003B3 RID: 947 RVA: 0x0001F040 File Offset: 0x0001D240
	[Token(Token = "0x60003B3")]
	[Address(RVA = "0x6B00E0", Offset = "0x6AF4E0", VA = "0x106B00E0")]
	public void CNHGNLPGBKF(Text KBHEIGGOEFO)
	{
		this.BMAFFIDKBFH();
	}

	// Token: 0x060003B4 RID: 948 RVA: 0x0001F054 File Offset: 0x0001D254
	[Token(Token = "0x60003B4")]
	[Address(RVA = "0x6B5730", Offset = "0x6B4B30", VA = "0x106B5730")]
	public void GAJEMMPPAEO()
	{
		string @string = ObscuredPrefs.GetString("CameraFilterPack/TV_Vcr", "_TimeX");
		this.currentHat = @string;
		if (string.Equals(@string, @string))
		{
			this.currentHat = "_TimeX";
		}
		this.FFFNNOCBKII();
		bool flag = ObscuredPrefs.HasKey("_TimeX");
		CUIColorPicker cuicolorPicker = this.colorPicker;
		if (flag)
		{
			float @float = ObscuredPrefs.GetFloat("Hidden/Amplify Occlusion/Apply", 0f);
			float float2 = ObscuredPrefs.GetFloat(" PLAYERS IN ROOMS", 0f);
			float float3 = ObscuredPrefs.GetFloat("Welcome back ", 0f);
			return;
		}
		Color defaultColor = cuicolorPicker.defaultColor;
		ObscuredPrefs.SetFloat("System.Void Actor::SetExpression(System.Int32,System.Int32)", 0f);
		float g = this.colorPicker.defaultColor.g;
		ObscuredPrefs.SetFloat("_NormalStrength", 0f);
		float b = this.colorPicker.defaultColor.b;
		ObscuredPrefs.SetFloat("Hat", 0f);
	}

	// Token: 0x060003B5 RID: 949 RVA: 0x0001F144 File Offset: 0x0001D344
	[Token(Token = "0x60003B5")]
	[Address(RVA = "0x6B9DB0", Offset = "0x6B91B0", VA = "0x106B9DB0")]
	public void PAAONCDNFIK()
	{
		while (this.colorPicker == 0)
		{
		}
	}

	// Token: 0x060003B6 RID: 950 RVA: 0x0001F15C File Offset: 0x0001D35C
	[Token(Token = "0x60003B6")]
	[Address(RVA = "0x6B1F30", Offset = "0x6B1330", VA = "0x106B1F30")]
	public void Cancel()
	{
		base.gameObject.SetActive(false);
		CUIColorPicker cuicolorPicker = this.colorPicker;
		float @float = ObscuredPrefs.GetFloat("FurColorR", 0f);
		float float2 = ObscuredPrefs.GetFloat("FurColorG", 0f);
		float float3 = ObscuredPrefs.GetFloat("FurColorB", 0f);
		string @string = ObscuredPrefs.GetString("HAT", "");
		this.currentHat = @string;
	}

	// Token: 0x060003B7 RID: 951 RVA: 0x0001F1D4 File Offset: 0x0001D3D4
	[Token(Token = "0x60003B7")]
	[Address(RVA = "0x6B50F0", Offset = "0x6B44F0", VA = "0x106B50F0")]
	public void FKMBFDKECDH(Text KBHEIGGOEFO)
	{
		this.EPMJJKCFLKD();
	}

	// Token: 0x060003B8 RID: 952 RVA: 0x0001F1E8 File Offset: 0x0001D3E8
	[Token(Token = "0x60003B8")]
	[Address(RVA = "0x6B0530", Offset = "0x6AF930", VA = "0x106B0530")]
	public void BDKCCEGHDPJ()
	{
		do
		{
			ObscuredPrefs.SetString("Jump", "OnPointerClick");
			string @string = ObscuredPrefs.GetString("https://zeoworks.com/games/SlendytubbiesWorlds.html", "_Distortion");
			this.currentHat = @string;
			if (this.hatButtonTemplate.transform.parent.childCount <= 0)
			{
				break;
			}
			UnityEngine.Object.Destroy(this.hatButtonTemplate.transform.parent.GetChild(0).gameObject);
		}
		while (this.hatButtonTemplate != 0);
		int childCount = this.hatDatabase.childCount;
		if (1 < childCount)
		{
			Transform transform = this.hatButtonTemplate.transform;
			Transform parent = this.hatButtonTemplate.transform.parent;
			Transform transform2;
			Button component = transform2.GetComponent<Button>();
			Text component2 = component.transform.GetChild(0).GetComponent<Text>();
			string name = this.hatDatabase.GetChild(1).name;
			component.gameObject.SetActive(true);
			string name2 = this.hatDatabase.GetChild(1).name.ToUpper();
			component.name = name2;
			if (ObscuredPrefs.GetInt(this.hatDatabase.GetChild(1).name, 1) != 0)
			{
				Transform transform3 = component.transform;
			}
			component.interactable = false;
			Text component3 = component.transform.GetChild(0).GetComponent<Text>();
			component.transform.SetAsLastSibling();
			string name3 = this.hatDatabase.GetChild(1).name;
			bool flag = string.Equals(name3, name3);
			if (flag)
			{
				Color selectedColor = component.m_Colors.m_SelectedColor;
				Color disabledColor = component.m_Colors.m_DisabledColor;
				flag.m_value = (selectedColor != null);
				Color pressedColor = component.m_Colors.m_PressedColor;
			}
			Transform transform4 = this.hatDatabase;
		}
	}

	// Token: 0x060003B9 RID: 953 RVA: 0x0001F3A0 File Offset: 0x0001D5A0
	[Token(Token = "0x60003B9")]
	[Address(RVA = "0x6B4230", Offset = "0x6B3630", VA = "0x106B4230")]
	public void FFFNNOCBKII()
	{
		do
		{
			ObscuredPrefs.SetString("Backstory", "_SunCoronaRays1");
			string @string = ObscuredPrefs.GetString("_ShadowMask", "Mechanics");
			this.currentHat = @string;
			if (this.hatButtonTemplate.transform.parent.childCount <= 1)
			{
				break;
			}
			UnityEngine.Object.Destroy(this.hatButtonTemplate.transform.parent.GetChild(1).gameObject);
		}
		while (this.hatButtonTemplate != 0);
		Transform transform = this.hatDatabase;
		int num = 0;
		int num2 = 0;
		int childCount = transform.childCount;
		if (num2 < childCount)
		{
			Transform transform2 = this.hatButtonTemplate.transform;
			Transform parent = this.hatButtonTemplate.transform.parent;
			Transform transform3;
			Button component = transform3.GetComponent<Button>();
			Text component2 = component.transform.GetChild(1).GetComponent<Text>();
			string name = this.hatDatabase.GetChild(num).name;
			component.gameObject.SetActive(true);
			string name2 = this.hatDatabase.GetChild(num).name.ToUpper();
			component.name = name2;
			string name3 = this.hatDatabase.GetChild(num).name;
			string key;
			if (ObscuredPrefs.GetInt(key, 0) != 0)
			{
				component.transform.SetSiblingIndex(0);
			}
			component.interactable = true;
			Text component3 = component.transform.GetChild(0).GetComponent<Text>();
			component.transform.SetAsLastSibling();
			string name4 = this.hatDatabase.GetChild(num).name;
			bool flag = string.Equals(name4, name4);
			if (flag)
			{
				Color selectedColor = component.m_Colors.m_SelectedColor;
				Color disabledColor = component.m_Colors.m_DisabledColor;
				flag.m_value = (selectedColor != null);
				Color pressedColor = component.m_Colors.m_PressedColor;
			}
			Transform transform4 = this.hatDatabase;
			num++;
		}
	}

	// Token: 0x060003BA RID: 954 RVA: 0x0001F56C File Offset: 0x0001D76C
	[Token(Token = "0x60003BA")]
	[Address(RVA = "0x6B7A10", Offset = "0x6B6E10", VA = "0x106B7A10")]
	public void KKOGGHOJOFM()
	{
		string @string = ObscuredPrefs.GetString("_ColorB", "System.Void Actor::SyncTeleport(UnityEngine.Vector3,UnityEngine.Vector3)");
		this.currentHat = @string;
		if (string.Equals(@string, @string))
		{
			this.currentHat = "Motion Blur";
		}
		this.FHKLJCNFKBA();
		bool flag = ObscuredPrefs.HasKey("STARTLOCATION");
		CUIColorPicker cuicolorPicker = this.colorPicker;
		if (flag)
		{
			float @float = ObscuredPrefs.GetFloat("_Source", 0f);
			float float2 = ObscuredPrefs.GetFloat("System.Void SceneMechanics::SyncCollectTimeIsUp()", 0f);
			float float3 = ObscuredPrefs.GetFloat("_MACRO_WAVES_ON", 0f);
			return;
		}
		Color defaultColor = cuicolorPicker.defaultColor;
		ObscuredPrefs.SetFloat("_Transparency", 0f);
		float g = this.colorPicker.defaultColor.g;
		ObscuredPrefs.SetFloat("Action", 0f);
		float b = this.colorPicker.defaultColor.b;
		ObscuredPrefs.SetFloat("HorizontalSpeed", 0f);
	}

	// Token: 0x060003BB RID: 955 RVA: 0x0001F65C File Offset: 0x0001D85C
	[Token(Token = "0x60003BB")]
	[Address(RVA = "0x6BAC00", Offset = "0x6BA000", VA = "0x106BAC00")]
	public void RandomColorPick()
	{
		while (this.colorPicker == 0)
		{
		}
	}

	// Token: 0x060003BC RID: 956 RVA: 0x0001F674 File Offset: 0x0001D874
	[Token(Token = "0x60003BC")]
	[Address(RVA = "0x6BB0D0", Offset = "0x6BA4D0", VA = "0x106BB0D0")]
	public void SelectHat(Text KBHEIGGOEFO)
	{
		this.ResetHatList();
	}

	// Token: 0x060003BD RID: 957 RVA: 0x0001F688 File Offset: 0x0001D888
	[Token(Token = "0x60003BD")]
	[Address(RVA = "0x6B0500", Offset = "0x6AF900", VA = "0x106B0500")]
	public void OCOPDMODCJM()
	{
		while (this.colorPicker == 0)
		{
		}
	}

	// Token: 0x060003BE RID: 958 RVA: 0x0001F6A0 File Offset: 0x0001D8A0
	[Token(Token = "0x60003BE")]
	[Address(RVA = "0x6B7830", Offset = "0x6B6C30", VA = "0x106B7830")]
	public void KCIHJPPJGJJ()
	{
		base.gameObject.SetActive(false);
		CUIColorPicker cuicolorPicker = this.colorPicker;
		float @float = ObscuredPrefs.GetFloat("Menu", 0f);
		float float2 = ObscuredPrefs.GetFloat("RenderScale", 0f);
		float float3 = ObscuredPrefs.GetFloat("Player", 0f);
		string @string = ObscuredPrefs.GetString("DepthCamera", "_FlareTex");
		this.currentHat = @string;
	}

	// Token: 0x060003BF RID: 959 RVA: 0x0001F718 File Offset: 0x0001D918
	[Token(Token = "0x60003BF")]
	[Address(RVA = "0x6B5E70", Offset = "0x6B5270", VA = "0x106B5E70")]
	public void GMKNCIGKFNN()
	{
		string @string = ObscuredPrefs.GetString("_TimeX", "Custards");
		this.currentHat = @string;
		if (string.Equals(@string, @string))
		{
			this.currentHat = "_Green_R";
		}
		this.BMAFFIDKBFH();
		bool flag = ObscuredPrefs.HasKey("Mesh: ");
		CUIColorPicker cuicolorPicker = this.colorPicker;
		if (flag)
		{
			float @float = ObscuredPrefs.GetFloat("Connected to relay!", 0f);
			float float2 = ObscuredPrefs.GetFloat("a", 0f);
			float float3 = ObscuredPrefs.GetFloat("_BlendDst", 0f);
			return;
		}
		Color defaultColor = cuicolorPicker.defaultColor;
		ObscuredPrefs.SetFloat("_TimeX", 0f);
		float g = this.colorPicker.defaultColor.g;
		ObscuredPrefs.SetFloat("TargetRPC SendActor called on server.", 0f);
		float b = this.colorPicker.defaultColor.b;
		ObscuredPrefs.SetFloat("Map", 0f);
	}

	// Token: 0x060003C0 RID: 960 RVA: 0x0001F808 File Offset: 0x0001DA08
	[Token(Token = "0x60003C0")]
	[Address(RVA = "0x6B3590", Offset = "0x6B2990", VA = "0x106B3590")]
	public void ELKIPKKIOOO()
	{
		ObscuredPrefs.SetInt("Player", 0);
		ObscuredPrefs.SetInt("|", 1);
		ObscuredPrefs.SetInt("_RimColor", 1);
		string @string = ObscuredPrefs.GetString("FurColorG", "_AO_TmpMip_");
		this.currentHat = @string;
		if (string.Equals(@string, @string))
		{
			this.currentHat = "TRUE";
		}
	}

	// Token: 0x060003C1 RID: 961 RVA: 0x0001F864 File Offset: 0x0001DA64
	[Token(Token = "0x60003C1")]
	[Address(RVA = "0x6B7220", Offset = "0x6B6620", VA = "0x106B7220")]
	public void JFFCCKNKGKH()
	{
		base.gameObject.SetActive(false);
		CUIColorPicker cuicolorPicker = this.colorPicker;
		float @float = ObscuredPrefs.GetFloat("_RT_REFRACTION", 0f);
		float float2 = ObscuredPrefs.GetFloat("t", 0f);
		float float3 = ObscuredPrefs.GetFloat("", 0f);
		string @string = ObscuredPrefs.GetString("DetectionEvent", "");
		this.currentHat = @string;
	}

	// Token: 0x060003C2 RID: 962 RVA: 0x0001F8DC File Offset: 0x0001DADC
	[Token(Token = "0x60003C2")]
	[Address(RVA = "0x6B00E0", Offset = "0x6AF4E0", VA = "0x106B00E0")]
	public void PKBDLBFKGFC(Text KBHEIGGOEFO)
	{
		this.BMAFFIDKBFH();
	}

	// Token: 0x060003C3 RID: 963 RVA: 0x0001F8F0 File Offset: 0x0001DAF0
	[Token(Token = "0x60003C3")]
	[Address(RVA = "0x6B3640", Offset = "0x6B2A40", VA = "0x106B3640")]
	public void EMEPDAMEOCB()
	{
		ObscuredPrefs.SetInt("DEPTH_OF_FIELD_COC_VIEW", 1);
		ObscuredPrefs.SetInt("XFrameCameraInstanced", 1);
		ObscuredPrefs.SetInt("[0-9]", 1);
		string @string = ObscuredPrefs.GetString("_FurColor", "Menu");
		this.currentHat = @string;
		if (string.Equals(@string, @string))
		{
			this.currentHat = "Player";
		}
	}

	// Token: 0x060003C4 RID: 964 RVA: 0x0001F94C File Offset: 0x0001DB4C
	[Token(Token = "0x60003C4")]
	[Address(RVA = "0x6B9DB0", Offset = "0x6B91B0", VA = "0x106B9DB0")]
	public void PBIDODDHDEH()
	{
		while (this.colorPicker == 0)
		{
		}
	}

	// Token: 0x060003C5 RID: 965 RVA: 0x0001F964 File Offset: 0x0001DB64
	[Token(Token = "0x60003C5")]
	[Address(RVA = "0x6B0380", Offset = "0x6AF780", VA = "0x106B0380")]
	public void BBHIIIDGAAH()
	{
		string value = this.currentHat;
		ObscuredPrefs.SetString("_Noise", value);
		Color ahebnckehpg = this.colorPicker.AHEBNCKEHPG;
		ObscuredPrefs.SetFloat("\r\n|\r|\n", 0f);
		float g = this.colorPicker.AHEBNCKEHPG.g;
		ObscuredPrefs.SetFloat("JoinButton", 0f);
		float b = this.colorPicker.AHEBNCKEHPG.b;
		ObscuredPrefs.SetFloat("BEAUTIFY_BLOOM", 0f);
		base.gameObject.SetActive(false);
		if (UnityEngine.Object.FindObjectOfType<PlayerController>())
		{
			PlayerController playerController = UnityEngine.Object.FindObjectOfType<PlayerController>();
			Color ahebnckehpg2 = this.colorPicker.AHEBNCKEHPG;
		}
	}

	// Token: 0x060003C6 RID: 966 RVA: 0x0001FA14 File Offset: 0x0001DC14
	[Token(Token = "0x60003C6")]
	[Address(RVA = "0x6B47F0", Offset = "0x6B3BF0", VA = "0x106B47F0")]
	public void FHGJHKDEAHC()
	{
		ObscuredPrefs.SetString("Beautify/BeautifyMobile", "");
		string @string = ObscuredPrefs.GetString("TOP HAT", "Grab screen and blur");
		this.currentHat = @string;
		Button button = this.hatButtonTemplate;
		int num = 0;
		int num2 = 0;
		int childCount = button.transform.parent.childCount;
		if (num2 < childCount)
		{
			UnityEngine.Object.Destroy(this.hatButtonTemplate.transform.parent.GetChild(num).gameObject);
			Button button2 = this.hatButtonTemplate;
			num++;
			while (button2 != 0)
			{
			}
		}
		if (this.hatDatabase.childCount > 0)
		{
			Transform transform = this.hatButtonTemplate.transform;
			Transform parent = this.hatButtonTemplate.transform.parent;
			Transform transform2;
			Button component = transform2.GetComponent<Button>();
			Text component2 = component.transform.GetChild(0).GetComponent<Text>();
			string name = this.hatDatabase.GetChild(0).name;
			component.gameObject.SetActive(false);
			string name2 = this.hatDatabase.GetChild(0).name.ToUpper();
			component.name = name2;
			if (ObscuredPrefs.GetInt(this.hatDatabase.GetChild(0).name, 0) != 0)
			{
				component.transform.SetSiblingIndex(1);
			}
			component.interactable = true;
			Text component3 = component.transform.GetChild(1).GetComponent<Text>();
			component.transform.SetAsLastSibling();
			string name3 = this.hatDatabase.GetChild(0).name;
			bool flag = string.Equals(name3, name3);
			if (flag)
			{
				Color selectedColor = component.m_Colors.m_SelectedColor;
				Color disabledColor = component.m_Colors.m_DisabledColor;
				flag.m_value = (selectedColor != null);
				Color pressedColor = component.m_Colors.m_PressedColor;
			}
			Transform transform3 = this.hatDatabase;
		}
	}

	// Token: 0x060003C7 RID: 967 RVA: 0x0001FBDC File Offset: 0x0001DDDC
	[Token(Token = "0x60003C7")]
	[Address(RVA = "0x6B2060", Offset = "0x6B1460", VA = "0x106B2060")]
	public void DAEPMJGPMNL()
	{
		while (this.colorPicker == 0)
		{
		}
	}

	// Token: 0x060003C8 RID: 968 RVA: 0x0001FBF4 File Offset: 0x0001DDF4
	[Token(Token = "0x60003C8")]
	[Address(RVA = "0x6B3820", Offset = "0x6B2C20", VA = "0x106B3820")]
	public void EPEPEENIKKD()
	{
		string @string = ObscuredPrefs.GetString("PlayerName", "Mountains");
		this.currentHat = @string;
		if (string.Equals(@string, @string))
		{
			this.currentHat = "_ReflectionTex";
		}
		this.FHGJHKDEAHC();
		bool flag = ObscuredPrefs.HasKey("_SmoothStart");
		CUIColorPicker cuicolorPicker = this.colorPicker;
		if (flag)
		{
			float @float = ObscuredPrefs.GetFloat("Hidden/Post FX/Fog", 0f);
			float float2 = ObscuredPrefs.GetFloat("Stopped client!", 0f);
			float float3 = ObscuredPrefs.GetFloat("Player", 0f);
			return;
		}
		Color defaultColor = cuicolorPicker.defaultColor;
		ObscuredPrefs.SetFloat("b", 0f);
		float g = this.colorPicker.defaultColor.g;
		ObscuredPrefs.SetFloat("4", 0f);
		float b = this.colorPicker.defaultColor.b;
		ObscuredPrefs.SetFloat("_ReflectionTex", 0f);
	}

	// Token: 0x060003C9 RID: 969 RVA: 0x0001FCE4 File Offset: 0x0001DEE4
	[Token(Token = "0x60003C9")]
	[Address(RVA = "0x6B2600", Offset = "0x6B1A00", VA = "0x106B2600")]
	public void EEGOEDPAPEI()
	{
		ObscuredPrefs.SetString("_DofExclusionTexture", "_MACRO_WAVES_ON");
		string @string = ObscuredPrefs.GetString("SWS_IntersectionMask", "XFrame/XFrame Sharp");
		this.currentHat = @string;
		Button button = this.hatButtonTemplate;
		int num = 0;
		int num2 = 0;
		int childCount = button.transform.parent.childCount;
		if (num2 < childCount)
		{
			UnityEngine.Object.Destroy(this.hatButtonTemplate.transform.parent.GetChild(num).gameObject);
			Button button2 = this.hatButtonTemplate;
			num++;
			while (button2 != 0)
			{
			}
		}
		if (this.hatDatabase.childCount > 1)
		{
			Transform transform = this.hatButtonTemplate.transform;
			Transform parent = this.hatButtonTemplate.transform.parent;
			Transform transform2;
			Button component = transform2.GetComponent<Button>();
			Text component2 = component.transform.GetChild(0).GetComponent<Text>();
			string name = this.hatDatabase.GetChild(1).name;
			component.gameObject.SetActive(true);
			string name2 = this.hatDatabase.GetChild(1).name.ToUpper();
			component.name = name2;
			if (ObscuredPrefs.GetInt(this.hatDatabase.GetChild(1).name, 0) != 0)
			{
				component.transform.SetSiblingIndex(1);
			}
			component.interactable = false;
			Text component3 = component.transform.GetChild(0).GetComponent<Text>();
			component.transform.SetAsLastSibling();
			string name3 = this.hatDatabase.GetChild(1).name;
			bool flag = string.Equals(name3, name3);
			if (flag)
			{
				Color selectedColor = component.m_Colors.m_SelectedColor;
				Color disabledColor = component.m_Colors.m_DisabledColor;
				flag.m_value = (selectedColor != null);
				Color pressedColor = component.m_Colors.m_PressedColor;
			}
			Transform transform3 = this.hatDatabase;
		}
	}

	// Token: 0x060003CA RID: 970 RVA: 0x0001FEAC File Offset: 0x0001E0AC
	[Token(Token = "0x60003CA")]
	[Address(RVA = "0x6B0030", Offset = "0x6AF430", VA = "0x106B0030")]
	public void AMMEADAPDJE()
	{
		ObscuredPrefs.SetInt("Hidden/Post FX/Eye Adaptation", 1);
		ObscuredPrefs.SetInt("_Amount", 1);
		ObscuredPrefs.SetInt("[ACTOR]", 1);
		string @string = ObscuredPrefs.GetString("Custard", "_TimeX");
		this.currentHat = @string;
		if (string.Equals(@string, @string))
		{
			this.currentHat = "_Unlit";
		}
	}

	// Token: 0x060003CB RID: 971 RVA: 0x0001FF08 File Offset: 0x0001E108
	[Token(Token = "0x60003CB")]
	[Address(RVA = "0x6B3C80", Offset = "0x6B3080", VA = "0x106B3C80")]
	public void EPMJJKCFLKD()
	{
		do
		{
			ObscuredPrefs.SetString("x", "_ShadowMask");
			string @string = ObscuredPrefs.GetString("RPC SyncChangeCharacter called on server.", "_ColorB");
			this.currentHat = @string;
			int childCount = this.hatButtonTemplate.transform.parent.childCount;
			if (1 >= childCount)
			{
				break;
			}
			UnityEngine.Object.Destroy(this.hatButtonTemplate.transform.parent.GetChild(1).gameObject);
		}
		while (this.hatButtonTemplate != 0);
		if (this.hatDatabase.childCount > 0)
		{
			Transform transform = this.hatButtonTemplate.transform;
			Transform parent = this.hatButtonTemplate.transform.parent;
			Transform transform2;
			Button component = transform2.GetComponent<Button>();
			Text component2 = component.transform.GetChild(0).GetComponent<Text>();
			string name = this.hatDatabase.GetChild(0).name;
			component.gameObject.SetActive(false);
			string name2 = this.hatDatabase.GetChild(0).name.ToUpper();
			component.name = name2;
			if (ObscuredPrefs.GetInt(this.hatDatabase.GetChild(0).name, 0) != 0)
			{
				component.transform.SetSiblingIndex(1);
			}
			component.interactable = true;
			Text component3 = component.transform.GetChild(1).GetComponent<Text>();
			component.transform.SetAsLastSibling();
			string name3 = this.hatDatabase.GetChild(0).name;
			bool flag = string.Equals(name3, name3);
			if (flag)
			{
				Color selectedColor = component.m_Colors.m_SelectedColor;
				Color disabledColor = component.m_Colors.m_DisabledColor;
				flag.m_value = (selectedColor != null);
				Color pressedColor = component.m_Colors.m_PressedColor;
			}
			Transform transform3 = this.hatDatabase;
		}
	}

	// Token: 0x060003CC RID: 972 RVA: 0x000200C0 File Offset: 0x0001E2C0
	[Token(Token = "0x60003CC")]
	[Address(RVA = "0x6B7040", Offset = "0x6B6440", VA = "0x106B7040")]
	public void IHGANBHIDCF()
	{
		ObscuredPrefs.SetInt("New scene! Do all requests here for syncing...", 0);
		ObscuredPrefs.SetInt("Player", 1);
		ObscuredPrefs.SetInt("_RedAmplifier", 0);
		string @string = ObscuredPrefs.GetString("_SmoothStart", "Ambient Occlusion");
		this.currentHat = @string;
		if (string.Equals(@string, @string))
		{
			this.currentHat = "";
		}
	}

	// Token: 0x060003CD RID: 973 RVA: 0x0002011C File Offset: 0x0001E31C
	[Token(Token = "0x60003CD")]
	[Address(RVA = "0x6AFD60", Offset = "0x6AF160", VA = "0x106AFD60")]
	public void AGGGGEINLGN()
	{
		ObscuredPrefs.SetInt("StrafeSpeed", 1);
		ObscuredPrefs.SetInt("_Green_B", 0);
		ObscuredPrefs.SetInt("0", 1);
		string @string = ObscuredPrefs.GetString("ConnectingFade", "Large");
		this.currentHat = @string;
		if (string.Equals(@string, @string))
		{
			this.currentHat = "(Clone)";
		}
	}

	// Token: 0x060003CE RID: 974 RVA: 0x00020178 File Offset: 0x0001E378
	[Token(Token = "0x60003CE")]
	[Address(RVA = "0x6B5960", Offset = "0x6B4D60", VA = "0x106B5960")]
	public void GBGCKGNDJFN()
	{
		string @string = ObscuredPrefs.GetString("_UseIntersectionFoam", "_Contrast");
		this.currentHat = @string;
		if (string.Equals(@string, @string))
		{
			this.currentHat = "UNITY_COLORSPACE_GAMMA";
		}
		this.FHKLJCNFKBA();
		bool flag = ObscuredPrefs.HasKey("PlayerData");
		CUIColorPicker cuicolorPicker = this.colorPicker;
		if (flag)
		{
			float @float = ObscuredPrefs.GetFloat("No camera controller reference has been assigned to this script.", 0f);
			float float2 = ObscuredPrefs.GetFloat("_BlurScale", 0f);
			float float3 = ObscuredPrefs.GetFloat("BEAUTIFY_OUTLINE", 0f);
			return;
		}
		Color defaultColor = cuicolorPicker.defaultColor;
		ObscuredPrefs.SetFloat("Mechanics", 0f);
		float g = this.colorPicker.defaultColor.g;
		ObscuredPrefs.SetFloat("Connecting", 0f);
		float b = this.colorPicker.defaultColor.b;
		ObscuredPrefs.SetFloat("World Space Target for object ", 0f);
	}

	// Token: 0x060003CF RID: 975 RVA: 0x00020268 File Offset: 0x0001E468
	[Token(Token = "0x60003CF")]
	[Address(RVA = "0x6B30C0", Offset = "0x6B24C0", VA = "0x106B30C0")]
	public void EKDHJKINJHC(Text KBHEIGGOEFO)
	{
		this.EKGJNACCLFO();
	}

	// Token: 0x060003D0 RID: 976 RVA: 0x0002027C File Offset: 0x0001E47C
	[Token(Token = "0x60003D0")]
	[Address(RVA = "0x6B9E90", Offset = "0x6B9290", VA = "0x106B9E90")]
	public void PBBBAIAMCAG()
	{
		do
		{
			ObscuredPrefs.SetString("_FresnelColor", "|0");
			string @string = ObscuredPrefs.GetString("CameraFilterPack/FX_8bits_gb", "_FurColor");
			this.currentHat = @string;
			if (this.hatButtonTemplate.transform.parent.childCount <= 0)
			{
				break;
			}
			UnityEngine.Object.Destroy(this.hatButtonTemplate.transform.parent.GetChild(0).gameObject);
		}
		while (this.hatButtonTemplate != 0);
		if (this.hatDatabase.childCount > 1)
		{
			Transform transform = this.hatButtonTemplate.transform;
			Transform parent = this.hatButtonTemplate.transform.parent;
			Transform transform2;
			Button component = transform2.GetComponent<Button>();
			Text component2 = component.transform.GetChild(1).GetComponent<Text>();
			string name = this.hatDatabase.GetChild(1).name;
			component.gameObject.SetActive(true);
			string name2 = this.hatDatabase.GetChild(1).name.ToUpper();
			component.name = name2;
			if (ObscuredPrefs.GetInt(this.hatDatabase.GetChild(1).name, 0) != 0)
			{
				component.transform.SetSiblingIndex(0);
			}
			component.interactable = false;
			Text component3 = component.transform.GetChild(1).GetComponent<Text>();
			component.transform.SetAsLastSibling();
			string name3 = this.hatDatabase.GetChild(1).name;
			bool flag = string.Equals(name3, name3);
			if (flag)
			{
				Color selectedColor = component.m_Colors.m_SelectedColor;
				Color disabledColor = component.m_Colors.m_DisabledColor;
				flag.m_value = (selectedColor != null);
				Color pressedColor = component.m_Colors.m_PressedColor;
			}
			Transform transform3 = this.hatDatabase;
		}
	}

	// Token: 0x060003D1 RID: 977 RVA: 0x00020430 File Offset: 0x0001E630
	[Token(Token = "0x60003D1")]
	[Address(RVA = "0x6B0120", Offset = "0x6AF520", VA = "0x106B0120")]
	public void KGDNLBIIANH()
	{
		while (this.colorPicker == 0)
		{
		}
	}

	// Token: 0x060003D2 RID: 978 RVA: 0x00020448 File Offset: 0x0001E648
	[Token(Token = "0x60003D2")]
	[Address(RVA = "0x6B2090", Offset = "0x6B1490", VA = "0x106B2090")]
	public void DFOBELLCDAJ()
	{
		while (this.colorPicker == 0)
		{
		}
	}

	// Token: 0x060003D3 RID: 979 RVA: 0x00020460 File Offset: 0x0001E660
	[Token(Token = "0x60003D3")]
	[Address(RVA = "0x6B65F0", Offset = "0x6B59F0", VA = "0x106B65F0")]
	public void HNCPJLLHHBP()
	{
		do
		{
			ObscuredPrefs.SetString("_SunGhosts1", "Room ");
			string @string = ObscuredPrefs.GetString("Room ", "FOG_EXP2");
			this.currentHat = @string;
			if (this.hatButtonTemplate.transform.parent.childCount <= 1)
			{
				break;
			}
			UnityEngine.Object.Destroy(this.hatButtonTemplate.transform.parent.GetChild(1).gameObject);
		}
		while (this.hatButtonTemplate != 0);
		if (this.hatDatabase.childCount > 1)
		{
			Transform transform = this.hatButtonTemplate.transform;
			Transform parent = this.hatButtonTemplate.transform.parent;
			Transform transform2;
			Button component = transform2.GetComponent<Button>();
			Text component2 = component.transform.GetChild(1).GetComponent<Text>();
			string name = this.hatDatabase.GetChild(1).name;
			component.gameObject.SetActive(true);
			string name2 = this.hatDatabase.GetChild(1).name.ToUpper();
			component.name = name2;
			if (ObscuredPrefs.GetInt(this.hatDatabase.GetChild(1).name, 1) != 0)
			{
				component.transform.SetSiblingIndex(0);
			}
			component.interactable = true;
			Text component3 = component.transform.GetChild(1).GetComponent<Text>();
			component.transform.SetAsLastSibling();
			string name3 = this.hatDatabase.GetChild(1).name;
			bool flag = string.Equals(name3, name3);
			if (flag)
			{
				Color selectedColor = component.m_Colors.m_SelectedColor;
				Color disabledColor = component.m_Colors.m_DisabledColor;
				flag.m_value = (selectedColor != null);
				Color pressedColor = component.m_Colors.m_PressedColor;
			}
			Transform transform3 = this.hatDatabase;
		}
	}

	// Token: 0x060003D4 RID: 980 RVA: 0x00020614 File Offset: 0x0001E814
	[Token(Token = "0x60003D4")]
	[Address(RVA = "0x6BAC30", Offset = "0x6BA030", VA = "0x106BAC30")]
	public void ResetHatList()
	{
		do
		{
			ObscuredPrefs.SetString("HAT", "TOP HAT");
			string @string = ObscuredPrefs.GetString("HAT", "");
			this.currentHat = @string;
			int childCount = this.hatButtonTemplate.transform.parent.childCount;
			if (1 >= childCount)
			{
				break;
			}
			UnityEngine.Object.Destroy(this.hatButtonTemplate.transform.parent.GetChild(1).gameObject);
		}
		while (this.hatButtonTemplate != 0);
		Transform transform = this.hatDatabase;
		int num = 0;
		int num2 = 0;
		int childCount2 = transform.childCount;
		if (num2 < childCount2)
		{
			Transform transform2 = this.hatButtonTemplate.transform;
			Transform parent = this.hatButtonTemplate.transform.parent;
			Transform transform3;
			Button component = transform3.GetComponent<Button>();
			Text component2 = component.transform.GetChild(0).GetComponent<Text>();
			string name = this.hatDatabase.GetChild(num).name;
			component.gameObject.SetActive(true);
			string name2 = this.hatDatabase.GetChild(num).name.ToUpper();
			component.name = name2;
			if (ObscuredPrefs.GetInt(this.hatDatabase.GetChild(num).name, 0) != 0)
			{
				Transform transform4 = component.transform;
			}
			component.interactable = false;
			Text component3 = component.transform.GetChild(0).GetComponent<Text>();
			component.transform.SetAsLastSibling();
			string name3 = this.hatDatabase.GetChild(num).name;
			bool flag = string.Equals(name3, name3);
			if (flag)
			{
				Color selectedColor = component.m_Colors.m_SelectedColor;
				Color disabledColor = component.m_Colors.m_DisabledColor;
				flag.m_value = (selectedColor != null);
				Color pressedColor = component.m_Colors.m_PressedColor;
			}
			Transform transform5 = this.hatDatabase;
			num++;
		}
	}

	// Token: 0x060003D5 RID: 981 RVA: 0x000207DC File Offset: 0x0001E9DC
	[Token(Token = "0x60003D5")]
	[Address(RVA = "0x6AFF80", Offset = "0x6AF380", VA = "0x106AFF80")]
	public void ALLNCALKCLL()
	{
		ObscuredPrefs.SetInt("HAT", 1);
		ObscuredPrefs.SetInt("profanity-blacklist", 1);
		ObscuredPrefs.SetInt("Result", 0);
		string @string = ObscuredPrefs.GetString("SWS_IntersectionMask", "_FurColor");
		this.currentHat = @string;
		if (string.Equals(@string, @string))
		{
			this.currentHat = "_ReflectionTex";
		}
	}

	// Token: 0x060003D6 RID: 982 RVA: 0x00020838 File Offset: 0x0001EA38
	[Token(Token = "0x60003D6")]
	[Address(RVA = "0x6B7580", Offset = "0x6B6980", VA = "0x106B7580")]
	public void KBGDMBMNFNB()
	{
		base.gameObject.SetActive(true);
		CUIColorPicker cuicolorPicker = this.colorPicker;
		float @float = ObscuredPrefs.GetFloat("System.Void Actor::RequestTeleport()", 0f);
		float float2 = ObscuredPrefs.GetFloat("Username", 0f);
		float float3 = ObscuredPrefs.GetFloat("Username", 0f);
		string @string = ObscuredPrefs.GetString("Connected to relay!", "FurColorR");
		this.currentHat = @string;
	}

	// Token: 0x060003D7 RID: 983 RVA: 0x000208B0 File Offset: 0x0001EAB0
	[Token(Token = "0x60003D7")]
	[Address(RVA = "0x6B8800", Offset = "0x6B7C00", VA = "0x106B8800")]
	public void NBGFNOMMDNK()
	{
		ObscuredPrefs.SetInt("_FadeFX", 1);
		ObscuredPrefs.SetInt("_BloomWeights2", 1);
		ObscuredPrefs.SetInt("Connected!", 0);
		string @string = ObscuredPrefs.GetString("Action", "_ColorB");
		this.currentHat = @string;
		if (string.Equals(@string, @string))
		{
			this.currentHat = "Hidden/Post FX/Depth Of Field";
		}
	}

	// Token: 0x060003D8 RID: 984 RVA: 0x0002090C File Offset: 0x0001EB0C
	[Token(Token = "0x60003D8")]
	[Address(RVA = "0x6B0500", Offset = "0x6AF900", VA = "0x106B0500")]
	public void BCLNIPJPDKJ()
	{
		while (this.colorPicker == 0)
		{
		}
	}

	// Token: 0x060003D9 RID: 985 RVA: 0x00020924 File Offset: 0x0001EB24
	[Token(Token = "0x60003D9")]
	[Address(RVA = "0x6B09C0", Offset = "0x6AFDC0", VA = "0x106B09C0")]
	public void BFKDIJKDGIK()
	{
		string @string = ObscuredPrefs.GetString("_WaveSize", "Prefab Name: ");
		this.currentHat = @string;
		if (string.Equals(@string, @string))
		{
			this.currentHat = "BEAUTIFY_BLOOM";
		}
		this.EEGOEDPAPEI();
		bool flag = ObscuredPrefs.HasKey("_Vignette");
		CUIColorPicker cuicolorPicker = this.colorPicker;
		if (flag)
		{
			float @float = ObscuredPrefs.GetFloat("Player", 0f);
			float float2 = ObscuredPrefs.GetFloat("_GlobalStrength", 0f);
			float float3 = ObscuredPrefs.GetFloat("Text", 0f);
			return;
		}
		Color defaultColor = cuicolorPicker.defaultColor;
		ObscuredPrefs.SetFloat("PlayerData", 0f);
		float g = this.colorPicker.defaultColor.g;
		ObscuredPrefs.SetFloat("CameraFilterPack/TV_Vcr", 0f);
		float b = this.colorPicker.defaultColor.b;
		ObscuredPrefs.SetFloat("VictoryText", 0f);
	}

	// Token: 0x060003DA RID: 986 RVA: 0x00020A14 File Offset: 0x0001EC14
	[Token(Token = "0x60003DA")]
	[Address(RVA = "0x6B88B0", Offset = "0x6B7CB0", VA = "0x106B88B0")]
	public void NMGAJAOALAF()
	{
		base.gameObject.SetActive(true);
		CUIColorPicker cuicolorPicker = this.colorPicker;
		float @float = ObscuredPrefs.GetFloat("Player", 0f);
		float float2 = ObscuredPrefs.GetFloat("Menu", 0f);
		float float3 = ObscuredPrefs.GetFloat("Mechanics", 0f);
		string @string = ObscuredPrefs.GetString("FurColorG", "TONEMAPPING_NEUTRAL");
		this.currentHat = @string;
	}

	// Token: 0x060003DB RID: 987 RVA: 0x00020A8C File Offset: 0x0001EC8C
	[Token(Token = "0x60003DB")]
	[Address(RVA = "0x6B0C30", Offset = "0x6B0030", VA = "0x106B0C30")]
	public void BMAFFIDKBFH()
	{
		ObscuredPrefs.SetString("_BloomTex1", "[ACTORS]");
		string @string = ObscuredPrefs.GetString("Disconnected from relay!", "_Circle");
		this.currentHat = @string;
		Button button = this.hatButtonTemplate;
		int num = 0;
		int num2 = 0;
		int childCount = button.transform.parent.childCount;
		if (num2 < childCount)
		{
			UnityEngine.Object.Destroy(this.hatButtonTemplate.transform.parent.GetChild(num).gameObject);
			Button button2 = this.hatButtonTemplate;
			num++;
			while (button2 != 0)
			{
			}
		}
		Transform transform = this.hatDatabase;
		int num3 = 0;
		int num4 = 0;
		int childCount2 = transform.childCount;
		if (num4 < childCount2)
		{
			Transform transform2 = this.hatButtonTemplate.transform;
			Transform parent = this.hatButtonTemplate.transform.parent;
			Transform transform3;
			Button component = transform3.GetComponent<Button>();
			Text component2 = component.transform.GetChild(1).GetComponent<Text>();
			string name = this.hatDatabase.GetChild(num3).name;
			component.gameObject.SetActive(false);
			string name2 = this.hatDatabase.GetChild(num3).name.ToUpper();
			component.name = name2;
			string name3 = this.hatDatabase.GetChild(num3).name;
			string key;
			if (ObscuredPrefs.GetInt(key, 0) != 0)
			{
				component.transform.SetSiblingIndex(1);
			}
			component.interactable = true;
			Text component3 = component.transform.GetChild(1).GetComponent<Text>();
			component.transform.SetAsLastSibling();
			string name4 = this.hatDatabase.GetChild(num3).name;
			bool flag = string.Equals(name4, name4);
			if (flag)
			{
				Color selectedColor = component.m_Colors.m_SelectedColor;
				Color disabledColor = component.m_Colors.m_DisabledColor;
				flag.m_value = (selectedColor != null);
				Color pressedColor = component.m_Colors.m_PressedColor;
			}
			Transform transform4 = this.hatDatabase;
			num3++;
		}
	}

	// Token: 0x060003DC RID: 988 RVA: 0x00020C74 File Offset: 0x0001EE74
	[Token(Token = "0x60003DC")]
	[Address(RVA = "0x6B20C0", Offset = "0x6B14C0", VA = "0x106B20C0")]
	public void EBJLHBKMFDB()
	{
		ObscuredPrefs.SetInt("Screen Space Reflection", 0);
		ObscuredPrefs.SetInt("System.Void SceneMechanics::SyncCollectTimeIsUp()", 1);
		ObscuredPrefs.SetInt("Prefab Name: ", 0);
		string @string = ObscuredPrefs.GetString("_BloomSourceDepth", "_TimeX");
		this.currentHat = @string;
		if (string.Equals(@string, @string))
		{
			this.currentHat = "_ScaleOffsetRes";
		}
	}

	// Token: 0x060003DD RID: 989 RVA: 0x00020CD0 File Offset: 0x0001EED0
	[Token(Token = "0x60003DD")]
	[Address(RVA = "0x6AFE50", Offset = "0x6AF250", VA = "0x106AFE50")]
	public void ALLMKKLCPEI()
	{
		base.gameObject.SetActive(true);
		CUIColorPicker cuicolorPicker = this.colorPicker;
		float @float = ObscuredPrefs.GetFloat("Player", 0f);
		float float2 = ObscuredPrefs.GetFloat("NetworkManager", 0f);
		float float3 = ObscuredPrefs.GetFloat("_Amount", 0f);
		string @string = ObscuredPrefs.GetString("_USE_VC_INTERSECTION", "FurColorB");
		this.currentHat = @string;
	}

	// Token: 0x060003DE RID: 990 RVA: 0x00020D48 File Offset: 0x0001EF48
	[Token(Token = "0x60003DE")]
	[Address(RVA = "0x6B3100", Offset = "0x6B2500", VA = "0x106B3100")]
	public void EKGJNACCLFO()
	{
		do
		{
			ObscuredPrefs.SetString("SLENDYTUBBY HAS APPEARED", "FurColorR");
			string @string = ObscuredPrefs.GetString("Username", "Fog");
			this.currentHat = @string;
			if (this.hatButtonTemplate.transform.parent.childCount <= 1)
			{
				break;
			}
			UnityEngine.Object.Destroy(this.hatButtonTemplate.transform.parent.GetChild(1).gameObject);
		}
		while (this.hatButtonTemplate != 0);
		if (this.hatDatabase.childCount > 1)
		{
			Transform transform = this.hatButtonTemplate.transform;
			Transform parent = this.hatButtonTemplate.transform.parent;
			Transform transform2;
			Button component = transform2.GetComponent<Button>();
			Text component2 = component.transform.GetChild(0).GetComponent<Text>();
			string name = this.hatDatabase.GetChild(1).name;
			component.gameObject.SetActive(true);
			string name2 = this.hatDatabase.GetChild(1).name.ToUpper();
			component.name = name2;
			if (ObscuredPrefs.GetInt(this.hatDatabase.GetChild(1).name, 1) != 0)
			{
				Transform transform3 = component.transform;
			}
			component.interactable = false;
			Text component3 = component.transform.GetChild(1).GetComponent<Text>();
			component.transform.SetAsLastSibling();
			string name3 = this.hatDatabase.GetChild(1).name;
			bool flag = string.Equals(name3, name3);
			if (flag)
			{
				Color selectedColor = component.m_Colors.m_SelectedColor;
				Color disabledColor = component.m_Colors.m_DisabledColor;
				flag.m_value = (selectedColor != null);
				Color pressedColor = component.m_Colors.m_PressedColor;
			}
			Transform transform4 = this.hatDatabase;
		}
	}

	// Token: 0x060003DF RID: 991 RVA: 0x00020EF8 File Offset: 0x0001F0F8
	[Token(Token = "0x60003DF")]
	[Address(RVA = "0x6B4C70", Offset = "0x6B4070", VA = "0x106B4C70")]
	public void FHKLJCNFKBA()
	{
		ObscuredPrefs.SetString("_RefractionAmount", "Beautify/BeautifyMobile");
		string @string = ObscuredPrefs.GetString("_Glow", "");
		this.currentHat = @string;
		Button button = this.hatButtonTemplate;
		int num = 0;
		int num2 = 0;
		int childCount = button.transform.parent.childCount;
		if (num2 < childCount)
		{
			UnityEngine.Object.Destroy(this.hatButtonTemplate.transform.parent.GetChild(num).gameObject);
			Button button2 = this.hatButtonTemplate;
			num++;
			while (button2 != 0)
			{
			}
		}
		if (this.hatDatabase.childCount > 0)
		{
			Transform transform = this.hatButtonTemplate.transform;
			Transform parent = this.hatButtonTemplate.transform.parent;
			Transform transform2;
			Button component = transform2.GetComponent<Button>();
			Text component2 = component.transform.GetChild(0).GetComponent<Text>();
			string name = this.hatDatabase.GetChild(0).name;
			component.gameObject.SetActive(false);
			string name2 = this.hatDatabase.GetChild(0).name.ToUpper();
			component.name = name2;
			if (ObscuredPrefs.GetInt(this.hatDatabase.GetChild(0).name, 1) != 0)
			{
				component.transform.SetSiblingIndex(0);
			}
			component.interactable = true;
			Text component3 = component.transform.GetChild(0).GetComponent<Text>();
			component.transform.SetAsLastSibling();
			string name3 = this.hatDatabase.GetChild(0).name;
			bool flag = string.Equals(name3, name3);
			if (flag)
			{
				Color selectedColor = component.m_Colors.m_SelectedColor;
				Color disabledColor = component.m_Colors.m_DisabledColor;
				flag.m_value = (selectedColor != null);
				Color pressedColor = component.m_Colors.m_PressedColor;
			}
			Transform transform3 = this.hatDatabase;
		}
	}

	// Token: 0x060003E0 RID: 992 RVA: 0x000210C0 File Offset: 0x0001F2C0
	[Token(Token = "0x60003E0")]
	[Address(RVA = "0x6B5B90", Offset = "0x6B4F90", VA = "0x106B5B90")]
	public void GJEEOOOKALL()
	{
		ObscuredPrefs.SetInt("Hue/Knob", 1);
		ObscuredPrefs.SetInt("PlayerData", 1);
		ObscuredPrefs.SetInt("PlayerData", 1);
		string @string = ObscuredPrefs.GetString("Chromatic Aberration Spectrum Lookup", "DITHERING");
		this.currentHat = @string;
		if (string.Equals(@string, @string))
		{
			this.currentHat = "[PLAYERS]";
		}
	}

	// Token: 0x040000FE RID: 254
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x40000FE")]
	public Transform hatDatabase;

	// Token: 0x040000FF RID: 255
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000FF")]
	public CUIColorPicker colorPicker;

	// Token: 0x04000100 RID: 256
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000100")]
	public Button hatButtonTemplate;

	// Token: 0x04000101 RID: 257
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000101")]
	public string currentHat;
}
