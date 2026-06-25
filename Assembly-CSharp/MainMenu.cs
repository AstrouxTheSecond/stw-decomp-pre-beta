using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Security;
using CodeStage.AntiCheat.Storage;
using Cpp2IlInjected;
using UnityEngine;

// Token: 0x02000038 RID: 56
[Token(Token = "0x2000038")]
public class MainMenu : MonoBehaviour
{
	// Token: 0x06000788 RID: 1928 RVA: 0x0003A85C File Offset: 0x00038A5C
	[Token(Token = "0x6000788")]
	[Address(RVA = "0x9080F0", Offset = "0x9074F0", VA = "0x109080F0")]
	public void DBOGENIOHOC()
	{
		Application.Quit();
	}

	// Token: 0x06000789 RID: 1929 RVA: 0x0003A870 File Offset: 0x00038A70
	[Token(Token = "0x6000789")]
	[Address(RVA = "0x9080F0", Offset = "0x9074F0", VA = "0x109080F0")]
	public void DACPFOILKEH()
	{
		Application.Quit();
	}

	// Token: 0x0600078A RID: 1930 RVA: 0x0003A884 File Offset: 0x00038A84
	[Token(Token = "0x600078A")]
	[Address(RVA = "0x909D70", Offset = "0x909170", VA = "0x10909D70")]
	public void PJLJKAFPFIP()
	{
		Transform transform = this.mainMenu;
		this.customizationMenu = false;
		transform.gameObject.SetActive(false);
		this.characterCustomization.gameObject.SetActive(false);
	}

	// Token: 0x0600078B RID: 1931 RVA: 0x0003A8C4 File Offset: 0x00038AC4
	[Token(Token = "0x600078B")]
	[Address(RVA = "0x90D860", Offset = "0x90CC60", VA = "0x1090D860")]
	public void OpenWebsite()
	{
		Application.OpenURL("https://www.zeoworks.com/");
	}

	// Token: 0x0600078C RID: 1932 RVA: 0x0003A8DC File Offset: 0x00038ADC
	[Token(Token = "0x600078C")]
	[Address(RVA = "0x90A6B0", Offset = "0x909AB0", VA = "0x1090A6B0")]
	private void HPHDPIMCBNB()
	{
		Transform jeboicphnkp = this.JEBOICPHNKP;
		bool flag;
		if (flag)
		{
			UnityEngine.Object.Destroy(this.JEBOICPHNKP.gameObject);
		}
		CharacterCustomization characterCustomization = this.characterCustomization;
		int index;
		Transform child = this.hatDatabase.GetChild(index);
		Transform hatRoot = this.menuPlayerCharacter.hatRoot;
		Transform transform;
		this.JEBOICPHNKP = transform;
		transform.gameObject.SetActive(true);
	}

	// Token: 0x0600078D RID: 1933 RVA: 0x0003A944 File Offset: 0x00038B44
	[Token(Token = "0x600078D")]
	[Address(RVA = "0x90C9B0", Offset = "0x90BDB0", VA = "0x1090C9B0")]
	private void JIPLHPMOFAC()
	{
		Transform jeboicphnkp = this.JEBOICPHNKP;
		bool flag;
		if (flag)
		{
			UnityEngine.Object.Destroy(this.JEBOICPHNKP.gameObject);
		}
		CharacterCustomization characterCustomization = this.characterCustomization;
		int index;
		Transform child = this.hatDatabase.GetChild(index);
		Transform hatRoot = this.menuPlayerCharacter.hatRoot;
		Transform transform;
		this.JEBOICPHNKP = transform;
		transform.gameObject.SetActive(true);
	}

	// Token: 0x0600078E RID: 1934 RVA: 0x0003A9AC File Offset: 0x00038BAC
	[Token(Token = "0x600078E")]
	[Address(RVA = "0x90B970", Offset = "0x90AD70", VA = "0x1090B970")]
	private void IMMIBEAPJJB()
	{
		GameObject gameObject = this.backstoryGenerator.transform.GetChild(0).gameObject;
		bool active = !this.newsSystem.transform.GetChild(0).gameObject.activeSelf;
		gameObject.SetActive(active);
		GameObject gameObject2 = base.transform.GetChild(1).gameObject;
		bool active2 = this.newsSystem.transform.GetChild(0).gameObject.activeSelf;
		gameObject2.SetActive(active2);
		if (!this.LEPOFIEOHMF)
		{
			GameObject gameObject3 = GameObject.FindWithTag("Hidden/Post FX/Grain Generator");
			bool flag;
			if (!flag)
			{
				SWNetworkManager component = GameObject.FindWithTag("renderScale").GetComponent<SWNetworkManager>();
			}
			Transform transform = this.networkManagerPrefab;
			Transform transform2;
			SWNetworkManager component2 = transform2.GetComponent<SWNetworkManager>();
			this.GHEGIIDBECO = component2;
			this.blackScreen.gameObject.SetActive(true);
			this.mainMenuCanvas.gameObject.SetActive(false);
			if (ObscuredPrefs.GetInt("Attempt change to ", 0) == 0)
			{
				this.mainMenuCanvas.gameObject.SetActive(true);
				this.backstoryGenerator.gameObject.SetActive(true);
				this.mainMenu.gameObject.SetActive(false);
				this.worldListMenu.gameObject.SetActive(true);
				this.FOFFKCIAGAI = true;
			}
			this.LEPOFIEOHMF = true;
		}
		if (this.FOFFKCIAGAI && !this.backstoryGenerator.gameObject.activeSelf)
		{
			this.mainMenuCanvas.gameObject.SetActive(false);
			this.backstoryGenerator.gameObject.SetActive(false);
			ObscuredPrefs.SetInt("SANDBOX", 0);
			CharacterCustomization characterCustomization = this.characterCustomization;
			this.FOFFKCIAGAI = true;
			string @string = ObscuredPrefs.GetString("_Blood", "Mechanics");
			characterCustomization.currentHat = @string;
			this.MHPEKBCFCNF();
		}
		GameObject gameObject4 = this.menuPlayerCharacter.gameObject;
		if (!this.backstoryGenerator.gameObject.activeSelf && !this.newsSystem.transform.GetChild(1).gameObject.activeSelf)
		{
			bool activeSelf = this.creditsCanvas.gameObject.activeSelf;
		}
		gameObject4.SetActive(true);
		bool activeSelf2 = this.backstoryGenerator.gameObject.activeSelf;
		if (!activeSelf2 && this.customizationMenu != activeSelf2)
		{
			Material material = this.menuPlayerCharacter.transform.GetChild(0).GetComponent<SkinnedMeshRenderer>().GetMaterial();
			Color ahebnckehpg = this.characterCustomization.colorPicker.AHEBNCKEHPG;
			Color value;
			material.SetColor("_WaveHeight", value);
			Transform jeboicphnkp = this.JEBOICPHNKP;
			bool flag2;
			if (flag2)
			{
				string name = this.JEBOICPHNKP.name;
				CharacterCustomization characterCustomization2 = this.characterCustomization;
				string value2;
				if (!name.Contains(value2))
				{
					this.INIEKBEJJCN();
				}
			}
			bool activeSelf3 = this.characterCustomization.gameObject.activeSelf;
			if (!activeSelf3)
			{
				this.customizationMenu = activeSelf3;
				this.mainMenu.gameObject.SetActive(true);
			}
		}
	}

	// Token: 0x0600078F RID: 1935 RVA: 0x0003AC98 File Offset: 0x00038E98
	[Token(Token = "0x600078F")]
	[Address(RVA = "0x909BD0", Offset = "0x908FD0", VA = "0x10909BD0")]
	private void GNIJOAFBFIE()
	{
		Transform jeboicphnkp = this.JEBOICPHNKP;
		bool flag;
		if (flag)
		{
			UnityEngine.Object.Destroy(this.JEBOICPHNKP.gameObject);
		}
		CharacterCustomization characterCustomization = this.characterCustomization;
		int index;
		Transform child = this.hatDatabase.GetChild(index);
		Transform hatRoot = this.menuPlayerCharacter.hatRoot;
		Transform transform;
		this.JEBOICPHNKP = transform;
		transform.gameObject.SetActive(false);
	}

	// Token: 0x06000790 RID: 1936 RVA: 0x0003AD00 File Offset: 0x00038F00
	[Token(Token = "0x6000790")]
	[Address(RVA = "0x908A10", Offset = "0x907E10", VA = "0x10908A10")]
	public int DOJPNBPEBHK(string GKKLKEJEFCH)
	{
		int num = 0;
		int num2 = 0;
		int childCount = this.hatDatabase.childCount;
		if (num2 < childCount)
		{
			string name = this.hatDatabase.GetChild(num).name;
			if (string.Equals(name, name))
			{
				int childCount2 = this.hatDatabase.childCount;
			}
			Transform transform = this.hatDatabase;
			num++;
		}
		return childCount;
	}

	// Token: 0x06000791 RID: 1937 RVA: 0x0003AD60 File Offset: 0x00038F60
	[Token(Token = "0x6000791")]
	[Address(RVA = "0x90CCF0", Offset = "0x90C0F0", VA = "0x1090CCF0")]
	public void KPJDLPHPDOO(string OPBFPMOGHPE)
	{
		this.PDKHHKNNPNC = OPBFPMOGHPE;
		if (ObscuredPrefs.GetInt("_LUTTex", 0) != 0)
		{
			this.GHEGIIDBECO.JoinOpenWorld(false, OPBFPMOGHPE);
			return;
		}
		this.backstoryGenerator.gameObject.SetActive(true);
		this.mainMenu.gameObject.SetActive(false);
		this.worldListMenu.gameObject.SetActive(false);
		this.FOFFKCIAGAI = false;
	}

	// Token: 0x06000792 RID: 1938 RVA: 0x0003ADD0 File Offset: 0x00038FD0
	[Token(Token = "0x6000792")]
	[Address(RVA = "0x9068E0", Offset = "0x905CE0", VA = "0x109068E0")]
	private void AHONOLDDABG()
	{
		Transform jeboicphnkp = this.JEBOICPHNKP;
		bool flag;
		if (flag)
		{
			UnityEngine.Object.Destroy(this.JEBOICPHNKP.gameObject);
		}
		CharacterCustomization characterCustomization = this.characterCustomization;
		int index;
		Transform child = this.hatDatabase.GetChild(index);
		Transform hatRoot = this.menuPlayerCharacter.hatRoot;
		Transform transform;
		this.JEBOICPHNKP = transform;
		transform.gameObject.SetActive(true);
	}

	// Token: 0x06000793 RID: 1939 RVA: 0x0003AE38 File Offset: 0x00039038
	[Token(Token = "0x6000793")]
	[Address(RVA = "0x90CAF0", Offset = "0x90BEF0", VA = "0x1090CAF0")]
	public void JOPNJOOLEKM(string OPBFPMOGHPE)
	{
		this.PDKHHKNNPNC = OPBFPMOGHPE;
		if (ObscuredPrefs.GetInt("", 1) != 0)
		{
			this.GHEGIIDBECO.NGLHKGBPMGI(false, OPBFPMOGHPE);
			return;
		}
		this.backstoryGenerator.gameObject.SetActive(true);
		this.mainMenu.gameObject.SetActive(false);
		this.worldListMenu.gameObject.SetActive(false);
		this.FOFFKCIAGAI = true;
	}

	// Token: 0x06000794 RID: 1940 RVA: 0x0003AEA8 File Offset: 0x000390A8
	[Token(Token = "0x6000794")]
	[Address(RVA = "0x906800", Offset = "0x905C00", VA = "0x10906800")]
	public void AEMBFAICLPG()
	{
		this.settingsCanvas.gameObject.SetActive(false);
		this.lobbyCanvas.gameObject.SetActive(false);
		this.mainMenu.gameObject.SetActive(true);
	}

	// Token: 0x06000795 RID: 1941 RVA: 0x0003AEF0 File Offset: 0x000390F0
	[Token(Token = "0x6000795")]
	[Address(RVA = "0x90A650", Offset = "0x909A50", VA = "0x1090A650")]
	public void MNOKFHGFOKD()
	{
		this.settingsCanvas.gameObject.SetActive(true);
		this.mainMenu.gameObject.SetActive(false);
	}

	// Token: 0x06000796 RID: 1942 RVA: 0x0003AF28 File Offset: 0x00039128
	[Token(Token = "0x6000796")]
	[Address(RVA = "0x907F90", Offset = "0x907390", VA = "0x10907F90")]
	public void CKIJPLBEGIL(string OPBFPMOGHPE)
	{
		this.PDKHHKNNPNC = OPBFPMOGHPE;
		if (ObscuredPrefs.GetInt("", 1) != 0)
		{
			this.GHEGIIDBECO.EJHEMNACDAO(true, OPBFPMOGHPE);
			return;
		}
		this.backstoryGenerator.gameObject.SetActive(false);
		this.mainMenu.gameObject.SetActive(false);
		this.worldListMenu.gameObject.SetActive(true);
		this.FOFFKCIAGAI = false;
	}

	// Token: 0x06000797 RID: 1943 RVA: 0x0003AF98 File Offset: 0x00039198
	[Token(Token = "0x6000797")]
	[Address(RVA = "0x90D990", Offset = "0x90CD90", VA = "0x1090D990")]
	private void PGPNLKJIMHC()
	{
		Transform jeboicphnkp = this.JEBOICPHNKP;
		bool flag;
		if (flag)
		{
			UnityEngine.Object.Destroy(this.JEBOICPHNKP.gameObject);
		}
		CharacterCustomization characterCustomization = this.characterCustomization;
		int index;
		Transform child = this.hatDatabase.GetChild(index);
		Transform hatRoot = this.menuPlayerCharacter.hatRoot;
		Transform transform;
		this.JEBOICPHNKP = transform;
		transform.gameObject.SetActive(false);
	}

	// Token: 0x06000798 RID: 1944 RVA: 0x0003B000 File Offset: 0x00039200
	[Token(Token = "0x6000798")]
	[Address(RVA = "0x909DD0", Offset = "0x9091D0", VA = "0x10909DD0")]
	private void HCNAMBEKLPJ()
	{
		GameObject gameObject = this.backstoryGenerator.transform.GetChild(0).gameObject;
		bool active = !this.newsSystem.transform.GetChild(1).gameObject.activeSelf;
		gameObject.SetActive(active);
		GameObject gameObject2 = base.transform.GetChild(0).gameObject;
		bool active2 = !this.newsSystem.transform.GetChild(0).gameObject.activeSelf;
		gameObject2.SetActive(active2);
		if (!this.LEPOFIEOHMF)
		{
			GameObject gameObject3 = GameObject.FindWithTag("CameraFilterPack/TV_Old_Movie");
			bool flag;
			if (!flag)
			{
				SWNetworkManager component = GameObject.FindWithTag("Collect").GetComponent<SWNetworkManager>();
			}
			Transform transform = this.networkManagerPrefab;
			Transform transform2;
			SWNetworkManager component2 = transform2.GetComponent<SWNetworkManager>();
			this.GHEGIIDBECO = component2;
			this.blackScreen.gameObject.SetActive(false);
			this.mainMenuCanvas.gameObject.SetActive(true);
			if (ObscuredPrefs.GetInt("_ReflectionTex", 1) == 0)
			{
				this.mainMenuCanvas.gameObject.SetActive(true);
				this.backstoryGenerator.gameObject.SetActive(true);
				this.mainMenu.gameObject.SetActive(true);
				this.worldListMenu.gameObject.SetActive(true);
				this.FOFFKCIAGAI = true;
			}
			this.LEPOFIEOHMF = false;
		}
		if (this.FOFFKCIAGAI && !this.backstoryGenerator.gameObject.activeSelf)
		{
			this.mainMenuCanvas.gameObject.SetActive(false);
			this.backstoryGenerator.gameObject.SetActive(false);
			ObscuredPrefs.SetInt("Client disconnected!", 1);
			CharacterCustomization characterCustomization = this.characterCustomization;
			this.FOFFKCIAGAI = false;
			string @string = ObscuredPrefs.GetString("STARTLOCATION", "|");
			characterCustomization.currentHat = @string;
			Transform jeboicphnkp = this.JEBOICPHNKP;
			bool flag2;
			if (flag2)
			{
				UnityEngine.Object.Destroy(this.JEBOICPHNKP.gameObject);
			}
			CharacterCustomization characterCustomization2 = this.characterCustomization;
			int index;
			Transform child = this.hatDatabase.GetChild(index);
			Transform hatRoot = this.menuPlayerCharacter.hatRoot;
			Transform transform3;
			this.JEBOICPHNKP = transform3;
			transform3.gameObject.SetActive(false);
		}
		GameObject gameObject4 = this.menuPlayerCharacter.gameObject;
		if (!this.backstoryGenerator.gameObject.activeSelf && !this.newsSystem.transform.GetChild(0).gameObject.activeSelf)
		{
			bool activeSelf = this.creditsCanvas.gameObject.activeSelf;
		}
		gameObject4.SetActive(true);
		bool activeSelf2 = this.backstoryGenerator.gameObject.activeSelf;
		if (!activeSelf2 && this.customizationMenu != activeSelf2)
		{
			Material material = this.menuPlayerCharacter.transform.GetChild(0).GetComponent<SkinnedMeshRenderer>().GetMaterial();
			Color ahebnckehpg = this.characterCustomization.colorPicker.AHEBNCKEHPG;
			Color value;
			material.SetColor("Prefab Name: ", value);
			Transform jeboicphnkp2 = this.JEBOICPHNKP;
			bool flag3;
			if (flag3)
			{
				string name = this.JEBOICPHNKP.name;
				CharacterCustomization characterCustomization3 = this.characterCustomization;
				string value2;
				if (!name.Contains(value2))
				{
					this.HPHDPIMCBNB();
				}
			}
			if (!this.characterCustomization.gameObject.activeSelf)
			{
				Transform transform4 = this.mainMenu;
				this.customizationMenu = true;
				transform4.gameObject.SetActive(true);
			}
		}
	}

	// Token: 0x06000799 RID: 1945 RVA: 0x0003B340 File Offset: 0x00039540
	[Token(Token = "0x6000799")]
	[Address(RVA = "0x90A5F0", Offset = "0x9099F0", VA = "0x1090A5F0")]
	public void MAJCEJEPBDO()
	{
		this.lobbyCanvas.gameObject.SetActive(true);
		this.mainMenu.gameObject.SetActive(true);
	}

	// Token: 0x0600079A RID: 1946 RVA: 0x0003B378 File Offset: 0x00039578
	[Token(Token = "0x600079A")]
	[Address(RVA = "0x908AB0", Offset = "0x907EB0", VA = "0x10908AB0")]
	public void DPBLNEOGGMN()
	{
		Application.OpenURL("Player");
	}

	// Token: 0x0600079B RID: 1947 RVA: 0x0003B390 File Offset: 0x00039590
	[Token(Token = "0x600079B")]
	[Address(RVA = "0x909890", Offset = "0x908C90", VA = "0x10909890")]
	public void FKANGNBKIFG(string OPBFPMOGHPE)
	{
		this.PDKHHKNNPNC = OPBFPMOGHPE;
		if (ObscuredPrefs.GetInt("Connecting", 0) != 0)
		{
			this.GHEGIIDBECO.EJHEMNACDAO(true, OPBFPMOGHPE);
			return;
		}
		this.backstoryGenerator.gameObject.SetActive(false);
		this.mainMenu.gameObject.SetActive(true);
		this.worldListMenu.gameObject.SetActive(false);
		this.FOFFKCIAGAI = false;
	}

	// Token: 0x0600079C RID: 1948 RVA: 0x0003B400 File Offset: 0x00039600
	[Token(Token = "0x600079C")]
	[Address(RVA = "0x90CDF0", Offset = "0x90C1F0", VA = "0x1090CDF0")]
	private void MHPEKBCFCNF()
	{
		Transform jeboicphnkp = this.JEBOICPHNKP;
		bool flag;
		if (flag)
		{
			UnityEngine.Object.Destroy(this.JEBOICPHNKP.gameObject);
		}
		CharacterCustomization characterCustomization = this.characterCustomization;
		int index;
		Transform child = this.hatDatabase.GetChild(index);
		Transform hatRoot = this.menuPlayerCharacter.hatRoot;
		Transform transform;
		this.JEBOICPHNKP = transform;
		transform.gameObject.SetActive(true);
	}

	// Token: 0x0600079D RID: 1949 RVA: 0x0003B468 File Offset: 0x00039668
	[Token(Token = "0x600079D")]
	[Address(RVA = "0x908100", Offset = "0x907500", VA = "0x10908100")]
	public void LobbyMenu()
	{
		this.lobbyCanvas.gameObject.SetActive(true);
		this.mainMenu.gameObject.SetActive(false);
	}

	// Token: 0x0600079E RID: 1950 RVA: 0x0003B4A0 File Offset: 0x000396A0
	[Token(Token = "0x600079E")]
	[Address(RVA = "0x90D720", Offset = "0x90CB20", VA = "0x1090D720")]
	private void ONFMAPPAEAL()
	{
		Transform jeboicphnkp = this.JEBOICPHNKP;
		bool flag;
		if (flag)
		{
			UnityEngine.Object.Destroy(this.JEBOICPHNKP.gameObject);
		}
		CharacterCustomization characterCustomization = this.characterCustomization;
		int index;
		Transform child = this.hatDatabase.GetChild(index);
		Transform hatRoot = this.menuPlayerCharacter.hatRoot;
		Transform transform;
		this.JEBOICPHNKP = transform;
		transform.gameObject.SetActive(true);
	}

	// Token: 0x0600079F RID: 1951 RVA: 0x0003B508 File Offset: 0x00039708
	[Token(Token = "0x600079F")]
	[Address(RVA = "0x906880", Offset = "0x905C80", VA = "0x10906880")]
	public void AEODIPOOIBI()
	{
		this.lobbyCanvas.gameObject.SetActive(false);
		this.mainMenu.gameObject.SetActive(true);
	}

	// Token: 0x060007A0 RID: 1952 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60007A0")]
	[Address(RVA = "0x908220", Offset = "0x907620", VA = "0x10908220")]
	private void DFPPOALODOH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060007A1 RID: 1953 RVA: 0x0003B540 File Offset: 0x00039740
	[Token(Token = "0x60007A1")]
	[Address(RVA = "0x9080F0", Offset = "0x9074F0", VA = "0x109080F0")]
	public void QuitGame()
	{
		Application.Quit();
	}

	// Token: 0x060007A2 RID: 1954 RVA: 0x0003B554 File Offset: 0x00039754
	[Token(Token = "0x60007A2")]
	[Address(RVA = "0x906800", Offset = "0x905C00", VA = "0x10906800")]
	public void ReturnToMainMenu()
	{
		this.settingsCanvas.gameObject.SetActive(false);
		this.lobbyCanvas.gameObject.SetActive(false);
		this.mainMenu.gameObject.SetActive(true);
	}

	// Token: 0x060007A3 RID: 1955 RVA: 0x0003B59C File Offset: 0x0003979C
	[Token(Token = "0x60007A3")]
	[Address(RVA = "0x9095C0", Offset = "0x9089C0", VA = "0x109095C0")]
	public void ENFFIKPNFEO()
	{
		Transform transform = this.mainMenu;
		this.customizationMenu = true;
		transform.gameObject.SetActive(false);
		this.characterCustomization.gameObject.SetActive(false);
	}

	// Token: 0x060007A4 RID: 1956 RVA: 0x0003B5DC File Offset: 0x000397DC
	[Token(Token = "0x60007A4")]
	[Address(RVA = "0x90A650", Offset = "0x909A50", VA = "0x1090A650")]
	public void JJHGPNOFMNI()
	{
		this.settingsCanvas.gameObject.SetActive(true);
		this.mainMenu.gameObject.SetActive(false);
	}

	// Token: 0x060007A5 RID: 1957 RVA: 0x0003B614 File Offset: 0x00039814
	[Token(Token = "0x60007A5")]
	[Address(RVA = "0x90C060", Offset = "0x90B460", VA = "0x1090C060")]
	private void INIEKBEJJCN()
	{
		Transform jeboicphnkp = this.JEBOICPHNKP;
		bool flag;
		if (flag)
		{
			UnityEngine.Object.Destroy(this.JEBOICPHNKP.gameObject);
		}
		CharacterCustomization characterCustomization = this.characterCustomization;
		int index;
		Transform child = this.hatDatabase.GetChild(index);
		Transform hatRoot = this.menuPlayerCharacter.hatRoot;
		Transform transform;
		this.JEBOICPHNKP = transform;
		transform.gameObject.SetActive(false);
	}

	// Token: 0x060007A6 RID: 1958 RVA: 0x0003B67C File Offset: 0x0003987C
	[Token(Token = "0x60007A6")]
	[Address(RVA = "0x909D10", Offset = "0x909110", VA = "0x10909D10")]
	public void HAKHMJNEPGF()
	{
		Transform transform = this.mainMenu;
		this.customizationMenu = false;
		transform.gameObject.SetActive(true);
		this.characterCustomization.gameObject.SetActive(false);
	}

	// Token: 0x060007A7 RID: 1959 RVA: 0x0003B6BC File Offset: 0x000398BC
	[Token(Token = "0x60007A7")]
	[Address(RVA = "0x908AE0", Offset = "0x907EE0", VA = "0x10908AE0")]
	private void EBDPNIMGADJ()
	{
		Transform jeboicphnkp = this.JEBOICPHNKP;
		bool flag;
		if (flag)
		{
			UnityEngine.Object.Destroy(this.JEBOICPHNKP.gameObject);
		}
		CharacterCustomization characterCustomization = this.characterCustomization;
		int index;
		Transform child = this.hatDatabase.GetChild(index);
		Transform hatRoot = this.menuPlayerCharacter.hatRoot;
		Transform transform;
		this.JEBOICPHNKP = transform;
		transform.gameObject.SetActive(false);
	}

	// Token: 0x060007A8 RID: 1960 RVA: 0x0003B724 File Offset: 0x00039924
	[Token(Token = "0x60007A8")]
	[Address(RVA = "0x90B810", Offset = "0x90AC10", VA = "0x1090B810")]
	public void IHHBFMKHKAN(string OPBFPMOGHPE)
	{
		this.PDKHHKNNPNC = OPBFPMOGHPE;
		if (ObscuredPrefs.GetInt("Host stopped", 1) != 0)
		{
			this.GHEGIIDBECO.NGLHKGBPMGI(true, OPBFPMOGHPE);
			return;
		}
		this.backstoryGenerator.gameObject.SetActive(true);
		this.mainMenu.gameObject.SetActive(false);
		this.worldListMenu.gameObject.SetActive(false);
		this.FOFFKCIAGAI = false;
	}

	// Token: 0x060007A9 RID: 1961 RVA: 0x0003B794 File Offset: 0x00039994
	[Token(Token = "0x60007A9")]
	[Address(RVA = "0x90A5F0", Offset = "0x9099F0", VA = "0x1090A5F0")]
	public void HLEPAJAPALM()
	{
		this.lobbyCanvas.gameObject.SetActive(true);
		this.mainMenu.gameObject.SetActive(true);
	}

	// Token: 0x060007AA RID: 1962 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60007AA")]
	[Address(RVA = "0x907420", Offset = "0x906820", VA = "0x10907420")]
	private void Awake()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060007AB RID: 1963 RVA: 0x0003B7CC File Offset: 0x000399CC
	[Token(Token = "0x60007AB")]
	[Address(RVA = "0x90A650", Offset = "0x909A50", VA = "0x1090A650")]
	public void LDBBPGJBDEJ()
	{
		this.settingsCanvas.gameObject.SetActive(true);
		this.mainMenu.gameObject.SetActive(false);
	}

	// Token: 0x060007AC RID: 1964 RVA: 0x0003B804 File Offset: 0x00039A04
	[Token(Token = "0x60007AC")]
	[Address(RVA = "0x90A650", Offset = "0x909A50", VA = "0x1090A650")]
	public void SettingsMenu()
	{
		this.settingsCanvas.gameObject.SetActive(true);
		this.mainMenu.gameObject.SetActive(false);
	}

	// Token: 0x060007AD RID: 1965 RVA: 0x0003B83C File Offset: 0x00039A3C
	[Token(Token = "0x60007AD")]
	[Address(RVA = "0x909990", Offset = "0x908D90", VA = "0x10909990")]
	public void FNKJBPBFOLH()
	{
		this.settingsCanvas.gameObject.SetActive(true);
		this.lobbyCanvas.gameObject.SetActive(true);
		this.mainMenu.gameObject.SetActive(true);
	}

	// Token: 0x060007AE RID: 1966 RVA: 0x0003B884 File Offset: 0x00039A84
	[Token(Token = "0x60007AE")]
	[Address(RVA = "0x907C50", Offset = "0x907050", VA = "0x10907C50")]
	public void BPEDFBCDFIO(string OPBFPMOGHPE)
	{
		this.PDKHHKNNPNC = OPBFPMOGHPE;
		if (ObscuredPrefs.GetInt("HAT", 1) != 0)
		{
			this.GHEGIIDBECO.NGLHKGBPMGI(false, OPBFPMOGHPE);
			return;
		}
		this.backstoryGenerator.gameObject.SetActive(true);
		this.mainMenu.gameObject.SetActive(true);
		this.worldListMenu.gameObject.SetActive(false);
		this.FOFFKCIAGAI = false;
	}

	// Token: 0x060007AF RID: 1967 RVA: 0x0003B8F4 File Offset: 0x00039AF4
	[Token(Token = "0x60007AF")]
	[Address(RVA = "0x90A650", Offset = "0x909A50", VA = "0x1090A650")]
	public void HPEMMGDCOFD()
	{
		this.settingsCanvas.gameObject.SetActive(true);
		this.mainMenu.gameObject.SetActive(false);
	}

	// Token: 0x060007B0 RID: 1968 RVA: 0x0003B92C File Offset: 0x00039B2C
	[Token(Token = "0x60007B0")]
	[Address(RVA = "0x908100", Offset = "0x907500", VA = "0x10908100")]
	public void DAPEGLABHOP()
	{
		this.lobbyCanvas.gameObject.SetActive(true);
		this.mainMenu.gameObject.SetActive(false);
	}

	// Token: 0x060007B1 RID: 1969 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60007B1")]
	[Address(RVA = "0x90A7F0", Offset = "0x909BF0", VA = "0x1090A7F0")]
	private void IAFBIHHKKMD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060007B2 RID: 1970 RVA: 0x0003B964 File Offset: 0x00039B64
	[Token(Token = "0x60007B2")]
	[Address(RVA = "0x90E240", Offset = "0x90D640", VA = "0x1090E240")]
	public void PPCLPBFKDAI()
	{
		Application.OpenURL("ROOM ");
	}

	// Token: 0x060007B3 RID: 1971 RVA: 0x0003B97C File Offset: 0x00039B7C
	[Token(Token = "0x60007B3")]
	[Address(RVA = "0x9080F0", Offset = "0x9074F0", VA = "0x109080F0")]
	public void DHDCJPFIAML()
	{
		Application.Quit();
	}

	// Token: 0x060007B4 RID: 1972 RVA: 0x0003B990 File Offset: 0x00039B90
	[Token(Token = "0x60007B4")]
	[Address(RVA = "0x90A650", Offset = "0x909A50", VA = "0x1090A650")]
	public void LPCKCLMOMMK()
	{
		this.settingsCanvas.gameObject.SetActive(true);
		this.mainMenu.gameObject.SetActive(false);
	}

	// Token: 0x060007B5 RID: 1973 RVA: 0x0003B9C8 File Offset: 0x00039BC8
	[Token(Token = "0x60007B5")]
	[Address(RVA = "0x907D50", Offset = "0x907150", VA = "0x10907D50")]
	public void CBIDODAMMHM(string OPBFPMOGHPE)
	{
		this.PDKHHKNNPNC = OPBFPMOGHPE;
		if (ObscuredPrefs.GetInt("_TimeX", 1) != 0)
		{
			this.GHEGIIDBECO.JoinOpenWorld(true, OPBFPMOGHPE);
			return;
		}
		this.backstoryGenerator.gameObject.SetActive(true);
		this.mainMenu.gameObject.SetActive(false);
		this.worldListMenu.gameObject.SetActive(true);
		this.FOFFKCIAGAI = false;
	}

	// Token: 0x060007B6 RID: 1974 RVA: 0x0003BA38 File Offset: 0x00039C38
	[Token(Token = "0x60007B6")]
	[Address(RVA = "0x90A5F0", Offset = "0x9099F0", VA = "0x1090A5F0")]
	public void HGBPOOLPFOM()
	{
		this.lobbyCanvas.gameObject.SetActive(true);
		this.mainMenu.gameObject.SetActive(true);
	}

	// Token: 0x060007B7 RID: 1975 RVA: 0x0003BA70 File Offset: 0x00039C70
	[Token(Token = "0x60007B7")]
	[Address(RVA = "0x90E1C0", Offset = "0x90D5C0", VA = "0x1090E1C0")]
	public void PNMBNMIKEGP()
	{
		this.settingsCanvas.gameObject.SetActive(true);
		this.lobbyCanvas.gameObject.SetActive(false);
		this.mainMenu.gameObject.SetActive(false);
	}

	// Token: 0x060007B8 RID: 1976 RVA: 0x0003BAB8 File Offset: 0x00039CB8
	[Token(Token = "0x60007B8")]
	[Address(RVA = "0x9080F0", Offset = "0x9074F0", VA = "0x109080F0")]
	public void IFCKKFPOKDI()
	{
		Application.Quit();
	}

	// Token: 0x060007B9 RID: 1977 RVA: 0x0003BACC File Offset: 0x00039CCC
	[Token(Token = "0x60007B9")]
	[Address(RVA = "0x907380", Offset = "0x906780", VA = "0x10907380")]
	public int APGGOMHDKIP(string GKKLKEJEFCH)
	{
		int childCount = this.hatDatabase.childCount;
		if (1 < childCount)
		{
			string name = this.hatDatabase.GetChild(1).name;
			if (string.Equals(name, name))
			{
				int childCount2 = this.hatDatabase.childCount;
			}
			Transform transform = this.hatDatabase;
		}
		return childCount;
	}

	// Token: 0x060007BA RID: 1978 RVA: 0x0003BB20 File Offset: 0x00039D20
	[Token(Token = "0x60007BA")]
	[Address(RVA = "0x908A10", Offset = "0x907E10", VA = "0x10908A10")]
	public int GetHatIDByName(string GKKLKEJEFCH)
	{
		int num = 0;
		int num2 = 0;
		int childCount = this.hatDatabase.childCount;
		if (num2 < childCount)
		{
			string name = this.hatDatabase.GetChild(num).name;
			if (string.Equals(name, name))
			{
				int childCount2 = this.hatDatabase.childCount;
			}
			Transform transform = this.hatDatabase;
			num++;
		}
		return childCount;
	}

	// Token: 0x060007BB RID: 1979 RVA: 0x0003BB80 File Offset: 0x00039D80
	[Token(Token = "0x60007BB")]
	[Address(RVA = "0x909D70", Offset = "0x909170", VA = "0x10909D70")]
	public void HBJCHIECBDB()
	{
		Transform transform = this.mainMenu;
		this.customizationMenu = false;
		transform.gameObject.SetActive(false);
		this.characterCustomization.gameObject.SetActive(false);
	}

	// Token: 0x060007BC RID: 1980 RVA: 0x0003BBC0 File Offset: 0x00039DC0
	[Token(Token = "0x60007BC")]
	[Address(RVA = "0x909620", Offset = "0x908A20", VA = "0x10909620")]
	public void FFIAKFLLOEO()
	{
		Application.OpenURL("_UseIntersectionFoam");
	}

	// Token: 0x060007BD RID: 1981 RVA: 0x0003BBD8 File Offset: 0x00039DD8
	[Token(Token = "0x60007BD")]
	[Address(RVA = "0x90E270", Offset = "0x90D670", VA = "0x1090E270")]
	private void Update()
	{
		GameObject gameObject = this.backstoryGenerator.transform.GetChild(0).gameObject;
		bool active = !this.newsSystem.transform.GetChild(0).gameObject.activeSelf;
		gameObject.SetActive(active);
		GameObject gameObject2 = base.transform.GetChild(0).gameObject;
		bool active2 = !this.newsSystem.transform.GetChild(0).gameObject.activeSelf;
		gameObject2.SetActive(active2);
		if (!this.LEPOFIEOHMF)
		{
			GameObject gameObject3 = GameObject.FindWithTag("NetworkManager");
			bool flag;
			if (!flag)
			{
				SWNetworkManager component = GameObject.FindWithTag("NetworkManager").GetComponent<SWNetworkManager>();
			}
			Transform transform = this.networkManagerPrefab;
			Transform transform2;
			SWNetworkManager component2 = transform2.GetComponent<SWNetworkManager>();
			this.GHEGIIDBECO = component2;
			this.blackScreen.gameObject.SetActive(false);
			this.mainMenuCanvas.gameObject.SetActive(true);
			if (ObscuredPrefs.GetInt("Backstory", 0) == 0)
			{
				this.mainMenuCanvas.gameObject.SetActive(false);
				this.backstoryGenerator.gameObject.SetActive(true);
				this.mainMenu.gameObject.SetActive(false);
				this.worldListMenu.gameObject.SetActive(false);
				this.FOFFKCIAGAI = true;
			}
			this.LEPOFIEOHMF = true;
		}
		if (this.FOFFKCIAGAI && !this.backstoryGenerator.gameObject.activeSelf)
		{
			this.mainMenuCanvas.gameObject.SetActive(true);
			this.backstoryGenerator.gameObject.SetActive(false);
			ObscuredPrefs.SetInt("Backstory", 1);
			CharacterCustomization characterCustomization = this.characterCustomization;
			this.FOFFKCIAGAI = false;
			string @string = ObscuredPrefs.GetString("HAT", "");
			characterCustomization.currentHat = @string;
			this.ONFMAPPAEAL();
		}
		GameObject gameObject4 = this.menuPlayerCharacter.gameObject;
		if (!this.backstoryGenerator.gameObject.activeSelf && !this.newsSystem.transform.GetChild(0).gameObject.activeSelf)
		{
			bool activeSelf = this.creditsCanvas.gameObject.activeSelf;
		}
		int active3 = 0;
		gameObject4.SetActive(active3 != 0);
		bool activeSelf2 = this.backstoryGenerator.gameObject.activeSelf;
		if (!activeSelf2 && this.customizationMenu != activeSelf2)
		{
			Material material = this.menuPlayerCharacter.transform.GetChild(0).GetComponent<SkinnedMeshRenderer>().GetMaterial();
			Color ahebnckehpg = this.characterCustomization.colorPicker.AHEBNCKEHPG;
			Color value;
			material.SetColor("_FurColor", value);
			Transform jeboicphnkp = this.JEBOICPHNKP;
			bool flag2;
			if (flag2)
			{
				string name = this.JEBOICPHNKP.name;
				CharacterCustomization characterCustomization2 = this.characterCustomization;
				string value2;
				if (!name.Contains(value2))
				{
					this.ONFMAPPAEAL();
				}
			}
			bool activeSelf3 = this.characterCustomization.gameObject.activeSelf;
			if (!activeSelf3)
			{
				this.customizationMenu = activeSelf3;
				this.mainMenu.gameObject.SetActive(true);
			}
		}
	}

	// Token: 0x060007BE RID: 1982 RVA: 0x0003BEC8 File Offset: 0x0003A0C8
	[Token(Token = "0x60007BE")]
	[Address(RVA = "0x909A10", Offset = "0x908E10", VA = "0x10909A10")]
	private void GGILFPJAFAD()
	{
		Transform jeboicphnkp = this.JEBOICPHNKP;
		bool flag;
		if (flag)
		{
			UnityEngine.Object.Destroy(this.JEBOICPHNKP.gameObject);
		}
		CharacterCustomization characterCustomization = this.characterCustomization;
		int childCount = this.hatDatabase.childCount;
		if (1 < childCount)
		{
			string name = this.hatDatabase.GetChild(1).name;
			int num;
			if (string.Equals(name, name))
			{
				num = this.hatDatabase.childCount;
			}
			Transform transform = this.hatDatabase;
			num++;
		}
		Transform transform2 = this.hatDatabase;
		Transform hatRoot = this.menuPlayerCharacter.hatRoot;
		Transform transform3;
		this.JEBOICPHNKP = transform3;
		transform3.gameObject.SetActive(false);
	}

	// Token: 0x060007BF RID: 1983 RVA: 0x0003BF74 File Offset: 0x0003A174
	[Token(Token = "0x60007BF")]
	[Address(RVA = "0x906A20", Offset = "0x905E20", VA = "0x10906A20")]
	private void ANMJOCPPGON()
	{
		Transform jeboicphnkp = this.JEBOICPHNKP;
		bool flag;
		if (flag)
		{
			UnityEngine.Object.Destroy(this.JEBOICPHNKP.gameObject);
		}
		CharacterCustomization characterCustomization = this.characterCustomization;
		int index;
		Transform child = this.hatDatabase.GetChild(index);
		Transform hatRoot = this.menuPlayerCharacter.hatRoot;
		Transform transform;
		this.JEBOICPHNKP = transform;
		transform.gameObject.SetActive(true);
	}

	// Token: 0x060007C0 RID: 1984 RVA: 0x0003BFDC File Offset: 0x0003A1DC
	[Token(Token = "0x60007C0")]
	[Address(RVA = "0x90CF30", Offset = "0x90C330", VA = "0x1090CF30")]
	public void NOOCDIFHIFB(string OPBFPMOGHPE)
	{
		this.PDKHHKNNPNC = OPBFPMOGHPE;
		if (ObscuredPrefs.GetInt("FurColorR", 1) != 0)
		{
			this.GHEGIIDBECO.NGLHKGBPMGI(false, OPBFPMOGHPE);
			return;
		}
		this.backstoryGenerator.gameObject.SetActive(true);
		this.mainMenu.gameObject.SetActive(true);
		this.worldListMenu.gameObject.SetActive(true);
		this.FOFFKCIAGAI = false;
	}

	// Token: 0x060007C1 RID: 1985 RVA: 0x0003C04C File Offset: 0x0003A24C
	[Token(Token = "0x60007C1")]
	[Address(RVA = "0x906B60", Offset = "0x905F60", VA = "0x10906B60")]
	private void AOGOOHCJHEL()
	{
		GameObject gameObject = this.backstoryGenerator.transform.GetChild(0).gameObject;
		bool active = this.newsSystem.transform.GetChild(1).gameObject.activeSelf;
		gameObject.SetActive(active);
		GameObject gameObject2 = base.transform.GetChild(1).gameObject;
		bool active2 = !this.newsSystem.transform.GetChild(0).gameObject.activeSelf;
		gameObject2.SetActive(active2);
		if (!this.LEPOFIEOHMF)
		{
			GameObject gameObject3 = GameObject.FindWithTag("FactoryTempTexture");
			bool flag;
			if (!flag)
			{
				SWNetworkManager component = GameObject.FindWithTag("FurColorR").GetComponent<SWNetworkManager>();
			}
			Transform transform = this.networkManagerPrefab;
			Transform transform2;
			SWNetworkManager component2 = transform2.GetComponent<SWNetworkManager>();
			this.GHEGIIDBECO = component2;
			this.blackScreen.gameObject.SetActive(false);
			this.mainMenuCanvas.gameObject.SetActive(false);
			if (ObscuredPrefs.GetInt("Player", 1) == 0)
			{
				this.mainMenuCanvas.gameObject.SetActive(false);
				this.backstoryGenerator.gameObject.SetActive(false);
				this.mainMenu.gameObject.SetActive(true);
				this.worldListMenu.gameObject.SetActive(false);
				this.FOFFKCIAGAI = false;
			}
			this.LEPOFIEOHMF = false;
		}
		if (this.FOFFKCIAGAI && !this.backstoryGenerator.gameObject.activeSelf)
		{
			this.mainMenuCanvas.gameObject.SetActive(false);
			this.backstoryGenerator.gameObject.SetActive(false);
			ObscuredPrefs.SetInt("BEAUTIFY_OUTLINE", 0);
			CharacterCustomization characterCustomization = this.characterCustomization;
			this.FOFFKCIAGAI = false;
			string @string = ObscuredPrefs.GetString("XFrameBillboardInstanced", "Custards");
			characterCustomization.currentHat = @string;
			Transform jeboicphnkp = this.JEBOICPHNKP;
			bool flag2;
			if (flag2)
			{
				UnityEngine.Object.Destroy(this.JEBOICPHNKP.gameObject);
			}
			CharacterCustomization characterCustomization2 = this.characterCustomization;
			int index;
			Transform child = this.hatDatabase.GetChild(index);
			Transform hatRoot = this.menuPlayerCharacter.hatRoot;
			Transform transform3;
			this.JEBOICPHNKP = transform3;
			transform3.gameObject.SetActive(false);
		}
		GameObject gameObject4 = this.menuPlayerCharacter.gameObject;
		if (!this.backstoryGenerator.gameObject.activeSelf && !this.newsSystem.transform.GetChild(0).gameObject.activeSelf)
		{
			bool activeSelf = this.creditsCanvas.gameObject.activeSelf;
		}
		int active3 = 0;
		gameObject4.SetActive(active3 != 0);
		bool activeSelf2 = this.backstoryGenerator.gameObject.activeSelf;
		if (!activeSelf2 && this.customizationMenu != activeSelf2)
		{
			Material material = this.menuPlayerCharacter.transform.GetChild(1).GetComponent<SkinnedMeshRenderer>().GetMaterial();
			Color ahebnckehpg = this.characterCustomization.colorPicker.AHEBNCKEHPG;
			Color value;
			material.SetColor("Custard", value);
			Transform jeboicphnkp2 = this.JEBOICPHNKP;
			bool flag3;
			if (flag3)
			{
				string name = this.JEBOICPHNKP.name;
				CharacterCustomization characterCustomization3 = this.characterCustomization;
				string value2;
				if (!name.Contains(value2))
				{
					this.HPHDPIMCBNB();
				}
			}
			if (!this.characterCustomization.gameObject.activeSelf)
			{
				Transform transform4 = this.mainMenu;
				this.customizationMenu = true;
				transform4.gameObject.SetActive(true);
			}
		}
	}

	// Token: 0x060007C2 RID: 1986 RVA: 0x0003C390 File Offset: 0x0003A590
	[Token(Token = "0x60007C2")]
	[Address(RVA = "0x90D030", Offset = "0x90C430", VA = "0x1090D030")]
	private void ODPCHDMEINM()
	{
		GameObject gameObject = this.backstoryGenerator.transform.GetChild(0).gameObject;
		bool active = this.newsSystem.transform.GetChild(1).gameObject.activeSelf;
		gameObject.SetActive(active);
		GameObject gameObject2 = base.transform.GetChild(1).gameObject;
		bool active2 = this.newsSystem.transform.GetChild(0).gameObject.activeSelf;
		gameObject2.SetActive(active2);
		if (!this.LEPOFIEOHMF)
		{
			GameObject gameObject3 = GameObject.FindWithTag("_ScreenResolution");
			bool flag;
			if (!flag)
			{
				SWNetworkManager component = GameObject.FindWithTag("|").GetComponent<SWNetworkManager>();
			}
			Transform transform = this.networkManagerPrefab;
			Transform transform2;
			SWNetworkManager component2 = transform2.GetComponent<SWNetworkManager>();
			this.GHEGIIDBECO = component2;
			this.blackScreen.gameObject.SetActive(true);
			this.mainMenuCanvas.gameObject.SetActive(false);
			if (ObscuredPrefs.GetInt("*", 1) == 0)
			{
				this.mainMenuCanvas.gameObject.SetActive(true);
				this.backstoryGenerator.gameObject.SetActive(false);
				this.mainMenu.gameObject.SetActive(true);
				this.worldListMenu.gameObject.SetActive(false);
				this.FOFFKCIAGAI = false;
			}
			this.LEPOFIEOHMF = false;
		}
		if (this.FOFFKCIAGAI && !this.backstoryGenerator.gameObject.activeSelf)
		{
			this.mainMenuCanvas.gameObject.SetActive(true);
			this.backstoryGenerator.gameObject.SetActive(true);
			ObscuredPrefs.SetInt("Command ToggleSandboxAccessForOthers called on client.", 0);
			CharacterCustomization characterCustomization = this.characterCustomization;
			this.FOFFKCIAGAI = true;
			string @string = ObscuredPrefs.GetString("|", "PlayerData");
			characterCustomization.currentHat = @string;
			this.INIEKBEJJCN();
		}
		GameObject gameObject4 = this.menuPlayerCharacter.gameObject;
		if (!this.backstoryGenerator.gameObject.activeSelf && !this.newsSystem.transform.GetChild(1).gameObject.activeSelf)
		{
			bool activeSelf = this.creditsCanvas.gameObject.activeSelf;
		}
		int active3 = 0;
		gameObject4.SetActive(active3 != 0);
		bool activeSelf2 = this.backstoryGenerator.gameObject.activeSelf;
		if (!activeSelf2 && this.customizationMenu != activeSelf2)
		{
			Material material = this.menuPlayerCharacter.transform.GetChild(1).GetComponent<SkinnedMeshRenderer>().GetMaterial();
			Color ahebnckehpg = this.characterCustomization.colorPicker.AHEBNCKEHPG;
			Color value;
			material.SetColor("_BlurScale", value);
			Transform jeboicphnkp = this.JEBOICPHNKP;
			bool flag2;
			if (flag2)
			{
				string name = this.JEBOICPHNKP.name;
				CharacterCustomization characterCustomization2 = this.characterCustomization;
				string value2;
				if (!name.Contains(value2))
				{
					this.GGILFPJAFAD();
				}
			}
			bool activeSelf3 = this.characterCustomization.gameObject.activeSelf;
			if (!activeSelf3)
			{
				this.customizationMenu = activeSelf3;
				this.mainMenu.gameObject.SetActive(true);
			}
		}
	}

	// Token: 0x060007C3 RID: 1987 RVA: 0x0003C680 File Offset: 0x0003A880
	[Token(Token = "0x60007C3")]
	[Address(RVA = "0x1A6B40", Offset = "0x1A5F40", VA = "0x101A6B40")]
	public MainMenu()
	{
	}

	// Token: 0x060007C4 RID: 1988 RVA: 0x0003C690 File Offset: 0x0003A890
	[Token(Token = "0x60007C4")]
	[Address(RVA = "0x909450", Offset = "0x908850", VA = "0x10909450")]
	public void EIGKACHHEPL()
	{
		Application.OpenURL("SOLDIER HELMET");
	}

	// Token: 0x060007C5 RID: 1989 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60007C5")]
	[Address(RVA = "0x90C1A0", Offset = "0x90B5A0", VA = "0x1090C1A0")]
	private void JBANGJOEFHC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060007C6 RID: 1990 RVA: 0x0003C6A8 File Offset: 0x0003A8A8
	[Token(Token = "0x60007C6")]
	[Address(RVA = "0x90B910", Offset = "0x90AD10", VA = "0x1090B910")]
	public void OCGJAHDJEEL()
	{
		Transform transform = this.mainMenu;
		this.customizationMenu = false;
		transform.gameObject.SetActive(true);
		this.characterCustomization.gameObject.SetActive(true);
	}

	// Token: 0x060007C7 RID: 1991 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60007C7")]
	[Address(RVA = "0x908C20", Offset = "0x908020", VA = "0x10908C20")]
	private void EHHNHFHCFHF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060007C8 RID: 1992 RVA: 0x0003C6E8 File Offset: 0x0003A8E8
	[Token(Token = "0x60007C8")]
	[Address(RVA = "0x9080F0", Offset = "0x9074F0", VA = "0x109080F0")]
	public void IKLHEDEIJPN()
	{
		Application.Quit();
	}

	// Token: 0x060007C9 RID: 1993 RVA: 0x0003C6FC File Offset: 0x0003A8FC
	[Token(Token = "0x60007C9")]
	[Address(RVA = "0x90D890", Offset = "0x90CC90", VA = "0x1090D890")]
	public void OpenWorld(string OPBFPMOGHPE)
	{
		this.PDKHHKNNPNC = OPBFPMOGHPE;
		if (ObscuredPrefs.GetInt("Backstory", 0) != 0)
		{
			this.GHEGIIDBECO.JoinOpenWorld(false, OPBFPMOGHPE);
			return;
		}
		this.backstoryGenerator.gameObject.SetActive(true);
		this.mainMenu.gameObject.SetActive(false);
		this.worldListMenu.gameObject.SetActive(false);
		this.FOFFKCIAGAI = true;
	}

	// Token: 0x060007CA RID: 1994 RVA: 0x0003C76C File Offset: 0x0003A96C
	[Token(Token = "0x60007CA")]
	[Address(RVA = "0x90B120", Offset = "0x90A520", VA = "0x1090B120")]
	private void IEEJAEFJECG()
	{
		GameObject gameObject = this.backstoryGenerator.transform.GetChild(1).gameObject;
		bool active = this.newsSystem.transform.GetChild(1).gameObject.activeSelf;
		gameObject.SetActive(active);
		GameObject gameObject2 = base.transform.GetChild(1).gameObject;
		bool active2 = !this.newsSystem.transform.GetChild(1).gameObject.activeSelf;
		gameObject2.SetActive(active2);
		if (!this.LEPOFIEOHMF)
		{
			GameObject gameObject3 = GameObject.FindWithTag("");
			bool flag;
			if (!flag)
			{
				SWNetworkManager component = GameObject.FindWithTag("Maximum Players: ").GetComponent<SWNetworkManager>();
			}
			Transform transform = this.networkManagerPrefab;
			Transform transform2;
			SWNetworkManager component2 = transform2.GetComponent<SWNetworkManager>();
			this.GHEGIIDBECO = component2;
			this.blackScreen.gameObject.SetActive(false);
			this.mainMenuCanvas.gameObject.SetActive(true);
			if (ObscuredPrefs.GetInt("FactoryTempTexture", 1) == 0)
			{
				this.mainMenuCanvas.gameObject.SetActive(true);
				this.backstoryGenerator.gameObject.SetActive(false);
				this.mainMenu.gameObject.SetActive(false);
				this.worldListMenu.gameObject.SetActive(true);
				this.FOFFKCIAGAI = false;
			}
			this.LEPOFIEOHMF = true;
		}
		if (this.FOFFKCIAGAI && !this.backstoryGenerator.gameObject.activeSelf)
		{
			this.mainMenuCanvas.gameObject.SetActive(true);
			this.backstoryGenerator.gameObject.SetActive(false);
			ObscuredPrefs.SetInt("_WaveHeight", 1);
			CharacterCustomization characterCustomization = this.characterCustomization;
			this.FOFFKCIAGAI = true;
			string @string = ObscuredPrefs.GetString("_ENABLE_SHADOWS", "_Colorisation");
			characterCustomization.currentHat = @string;
			this.ONFMAPPAEAL();
		}
		GameObject gameObject4 = this.menuPlayerCharacter.gameObject;
		if (!this.backstoryGenerator.gameObject.activeSelf && !this.newsSystem.transform.GetChild(0).gameObject.activeSelf)
		{
			bool activeSelf = this.creditsCanvas.gameObject.activeSelf;
		}
		int active3 = 0;
		gameObject4.SetActive(active3 != 0);
		bool activeSelf2 = this.backstoryGenerator.gameObject.activeSelf;
		if (!activeSelf2 && this.customizationMenu != activeSelf2)
		{
			Material material = this.menuPlayerCharacter.transform.GetChild(0).GetComponent<SkinnedMeshRenderer>().GetMaterial();
			Color ahebnckehpg = this.characterCustomization.colorPicker.AHEBNCKEHPG;
			Color value;
			material.SetColor("SaturationValue/Knob", value);
			Transform jeboicphnkp = this.JEBOICPHNKP;
			bool flag2;
			if (flag2)
			{
				string name = this.JEBOICPHNKP.name;
				CharacterCustomization characterCustomization2 = this.characterCustomization;
				string value2;
				if (!name.Contains(value2))
				{
					this.AHONOLDDABG();
				}
			}
			if (!this.characterCustomization.gameObject.activeSelf)
			{
				Transform transform3 = this.mainMenu;
				this.customizationMenu = true;
				transform3.gameObject.SetActive(true);
			}
		}
	}

	// Token: 0x060007CB RID: 1995 RVA: 0x0003CA58 File Offset: 0x0003AC58
	[Token(Token = "0x60007CB")]
	[Address(RVA = "0x909480", Offset = "0x908880", VA = "0x10909480")]
	private void EIKLBAMADFI()
	{
		Transform jeboicphnkp = this.JEBOICPHNKP;
		bool flag;
		if (flag)
		{
			UnityEngine.Object.Destroy(this.JEBOICPHNKP.gameObject);
		}
		CharacterCustomization characterCustomization = this.characterCustomization;
		int index;
		Transform child = this.hatDatabase.GetChild(index);
		Transform hatRoot = this.menuPlayerCharacter.hatRoot;
		Transform transform;
		this.JEBOICPHNKP = transform;
		transform.gameObject.SetActive(false);
	}

	// Token: 0x060007CC RID: 1996 RVA: 0x0003CAC0 File Offset: 0x0003ACC0
	[Token(Token = "0x60007CC")]
	[Address(RVA = "0x908160", Offset = "0x907560", VA = "0x10908160")]
	public void DCOINPBBHAC()
	{
		this.lobbyCanvas.gameObject.SetActive(false);
		this.mainMenu.gameObject.SetActive(false);
	}

	// Token: 0x060007CD RID: 1997 RVA: 0x0003CAF8 File Offset: 0x0003ACF8
	[Token(Token = "0x60007CD")]
	[Address(RVA = "0x90B910", Offset = "0x90AD10", VA = "0x1090B910")]
	public void IJJICNFFKDP()
	{
		Transform transform = this.mainMenu;
		this.customizationMenu = false;
		transform.gameObject.SetActive(true);
		this.characterCustomization.gameObject.SetActive(true);
	}

	// Token: 0x060007CE RID: 1998 RVA: 0x0003CB38 File Offset: 0x0003AD38
	[Token(Token = "0x60007CE")]
	[Address(RVA = "0x907E50", Offset = "0x907250", VA = "0x10907E50")]
	private void CDEJMFJLCDA()
	{
		Transform jeboicphnkp = this.JEBOICPHNKP;
		bool flag;
		if (flag)
		{
			UnityEngine.Object.Destroy(this.JEBOICPHNKP.gameObject);
		}
		CharacterCustomization characterCustomization = this.characterCustomization;
		int index;
		Transform child = this.hatDatabase.GetChild(index);
		Transform hatRoot = this.menuPlayerCharacter.hatRoot;
		Transform transform;
		this.JEBOICPHNKP = transform;
		transform.gameObject.SetActive(true);
	}

	// Token: 0x060007CF RID: 1999 RVA: 0x0003CBA0 File Offset: 0x0003ADA0
	[Token(Token = "0x60007CF")]
	[Address(RVA = "0x908100", Offset = "0x907500", VA = "0x10908100")]
	public void HGHHEBGEDJL()
	{
		this.lobbyCanvas.gameObject.SetActive(true);
		this.mainMenu.gameObject.SetActive(false);
	}

	// Token: 0x060007D0 RID: 2000 RVA: 0x0003CBD8 File Offset: 0x0003ADD8
	[Token(Token = "0x60007D0")]
	[Address(RVA = "0x909650", Offset = "0x908A50", VA = "0x10909650")]
	private void FJCDFFONHKI()
	{
		Transform jeboicphnkp = this.JEBOICPHNKP;
		bool flag;
		if (flag)
		{
			UnityEngine.Object.Destroy(this.JEBOICPHNKP.gameObject);
		}
		CharacterCustomization characterCustomization = this.characterCustomization;
		int index;
		Transform child = this.hatDatabase.GetChild(index);
		Transform hatRoot = this.menuPlayerCharacter.hatRoot;
		Transform transform;
		this.JEBOICPHNKP = transform;
		transform.gameObject.SetActive(false);
	}

	// Token: 0x060007D1 RID: 2001 RVA: 0x0003CC40 File Offset: 0x0003AE40
	[Token(Token = "0x60007D1")]
	[Address(RVA = "0x908160", Offset = "0x907560", VA = "0x10908160")]
	public void NPAHHLHIEKP()
	{
		this.lobbyCanvas.gameObject.SetActive(false);
		this.mainMenu.gameObject.SetActive(false);
	}

	// Token: 0x060007D2 RID: 2002 RVA: 0x0003CC78 File Offset: 0x0003AE78
	[Token(Token = "0x60007D2")]
	[Address(RVA = "0x9080F0", Offset = "0x9074F0", VA = "0x109080F0")]
	public void HONHMKBFDGD()
	{
		Application.Quit();
	}

	// Token: 0x060007D3 RID: 2003 RVA: 0x0003CC8C File Offset: 0x0003AE8C
	[Token(Token = "0x60007D3")]
	[Address(RVA = "0x908090", Offset = "0x907490", VA = "0x10908090")]
	public void CharacterCustomizationMenu()
	{
		Transform transform = this.mainMenu;
		this.customizationMenu = true;
		transform.gameObject.SetActive(false);
		this.characterCustomization.gameObject.SetActive(true);
	}

	// Token: 0x060007D4 RID: 2004 RVA: 0x0003CCCC File Offset: 0x0003AECC
	[Token(Token = "0x60007D4")]
	[Address(RVA = "0x90DAD0", Offset = "0x90CED0", VA = "0x1090DAD0")]
	private void PHAOONHIBND()
	{
		GameObject gameObject = this.backstoryGenerator.transform.GetChild(0).gameObject;
		bool active = this.newsSystem.transform.GetChild(0).gameObject.activeSelf;
		gameObject.SetActive(active);
		GameObject gameObject2 = base.transform.GetChild(0).gameObject;
		bool active2 = this.newsSystem.transform.GetChild(0).gameObject.activeSelf;
		gameObject2.SetActive(active2);
		if (!this.LEPOFIEOHMF)
		{
			GameObject gameObject3 = GameObject.FindWithTag("Create");
			bool flag;
			if (!flag)
			{
				SWNetworkManager component = GameObject.FindWithTag("Hidden/Post FX/Temporal Anti-aliasing").GetComponent<SWNetworkManager>();
			}
			Transform transform = this.networkManagerPrefab;
			Transform transform2;
			SWNetworkManager component2 = transform2.GetComponent<SWNetworkManager>();
			this.GHEGIIDBECO = component2;
			this.blackScreen.gameObject.SetActive(false);
			this.mainMenuCanvas.gameObject.SetActive(false);
			if (ObscuredPrefs.GetInt("_ReflectionTex", 0) == 0)
			{
				this.mainMenuCanvas.gameObject.SetActive(true);
				this.backstoryGenerator.gameObject.SetActive(true);
				this.mainMenu.gameObject.SetActive(true);
				this.worldListMenu.gameObject.SetActive(false);
				this.FOFFKCIAGAI = false;
			}
			this.LEPOFIEOHMF = false;
		}
		if (this.FOFFKCIAGAI && !this.backstoryGenerator.gameObject.activeSelf)
		{
			this.mainMenuCanvas.gameObject.SetActive(true);
			this.backstoryGenerator.gameObject.SetActive(true);
			ObscuredPrefs.SetInt("XFrame/XFrame Unlit", 0);
			CharacterCustomization characterCustomization = this.characterCustomization;
			this.FOFFKCIAGAI = true;
			string @string = ObscuredPrefs.GetString("Shader not found ({0})", "BEAUTIFY_TONEMAP_ACES");
			characterCustomization.currentHat = @string;
			this.ONFMAPPAEAL();
		}
		GameObject gameObject4 = this.menuPlayerCharacter.gameObject;
		if (!this.backstoryGenerator.gameObject.activeSelf && !this.newsSystem.transform.GetChild(1).gameObject.activeSelf)
		{
			bool activeSelf = this.creditsCanvas.gameObject.activeSelf;
		}
		gameObject4.SetActive(true);
		bool activeSelf2 = this.backstoryGenerator.gameObject.activeSelf;
		if (!activeSelf2 && this.customizationMenu != activeSelf2)
		{
			Material material = this.menuPlayerCharacter.transform.GetChild(1).GetComponent<SkinnedMeshRenderer>().GetMaterial();
			Color ahebnckehpg = this.characterCustomization.colorPicker.AHEBNCKEHPG;
			Color value;
			material.SetColor("Username", value);
			Transform jeboicphnkp = this.JEBOICPHNKP;
			bool flag2;
			if (flag2)
			{
				string name = this.JEBOICPHNKP.name;
				CharacterCustomization characterCustomization2 = this.characterCustomization;
				string value2;
				if (!name.Contains(value2))
				{
					this.MHPEKBCFCNF();
				}
			}
			if (!this.characterCustomization.gameObject.activeSelf)
			{
				Transform transform3 = this.mainMenu;
				this.customizationMenu = true;
				transform3.gameObject.SetActive(false);
			}
		}
	}

	// Token: 0x060007D5 RID: 2005 RVA: 0x0003CFB4 File Offset: 0x0003B1B4
	[Token(Token = "0x60007D5")]
	[Address(RVA = "0x9081C0", Offset = "0x9075C0", VA = "0x109081C0")]
	public void DDJHDOMOJCK()
	{
		Transform transform = this.mainMenu;
		this.customizationMenu = true;
		transform.gameObject.SetActive(true);
		this.characterCustomization.gameObject.SetActive(true);
	}

	// Token: 0x060007D6 RID: 2006 RVA: 0x0003CFF4 File Offset: 0x0003B1F4
	[Token(Token = "0x60007D6")]
	[Address(RVA = "0x90CBF0", Offset = "0x90BFF0", VA = "0x1090CBF0")]
	public void KJPBGFEGPPI(string OPBFPMOGHPE)
	{
		this.PDKHHKNNPNC = OPBFPMOGHPE;
		if (ObscuredPrefs.GetInt("Customize", 0) != 0)
		{
			this.GHEGIIDBECO.EJHEMNACDAO(true, OPBFPMOGHPE);
			return;
		}
		this.backstoryGenerator.gameObject.SetActive(false);
		this.mainMenu.gameObject.SetActive(true);
		this.worldListMenu.gameObject.SetActive(true);
		this.FOFFKCIAGAI = false;
	}

	// Token: 0x060007D7 RID: 2007 RVA: 0x0003D064 File Offset: 0x0003B264
	[Token(Token = "0x60007D7")]
	[Address(RVA = "0x9080F0", Offset = "0x9074F0", VA = "0x109080F0")]
	public void LPDEPLMGKIA()
	{
		Application.Quit();
	}

	// Token: 0x060007D8 RID: 2008 RVA: 0x0003D078 File Offset: 0x0003B278
	[Token(Token = "0x60007D8")]
	[Address(RVA = "0x909790", Offset = "0x908B90", VA = "0x10909790")]
	public void FJIBJFAMLLD(string OPBFPMOGHPE)
	{
		this.PDKHHKNNPNC = OPBFPMOGHPE;
		if (ObscuredPrefs.GetInt("Quality level changed to ", 1) != 0)
		{
			this.GHEGIIDBECO.EJHEMNACDAO(true, OPBFPMOGHPE);
			return;
		}
		this.backstoryGenerator.gameObject.SetActive(true);
		this.mainMenu.gameObject.SetActive(false);
		this.worldListMenu.gameObject.SetActive(true);
		this.FOFFKCIAGAI = false;
	}

	// Token: 0x060007D9 RID: 2009 RVA: 0x0003D0E8 File Offset: 0x0003B2E8
	[Token(Token = "0x60007D9")]
	[Address(RVA = "0x907380", Offset = "0x906780", VA = "0x10907380")]
	public int CKKJEHJLELK(string GKKLKEJEFCH)
	{
		int childCount = this.hatDatabase.childCount;
		if (1 < childCount)
		{
			string name = this.hatDatabase.GetChild(1).name;
			if (string.Equals(name, name))
			{
				int childCount2 = this.hatDatabase.childCount;
			}
			Transform transform = this.hatDatabase;
		}
		return childCount;
	}

	// Token: 0x040001D9 RID: 473
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x40001D9")]
	public Transform anticheatPrefab;

	// Token: 0x040001DA RID: 474
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001DA")]
	public Transform networkManagerPrefab;

	// Token: 0x040001DB RID: 475
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40001DB")]
	public Transform authenticationClientPrefab;

	// Token: 0x040001DC RID: 476
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001DC")]
	private SWNetworkManager GHEGIIDBECO;

	// Token: 0x040001DD RID: 477
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40001DD")]
	public Transform mainMenu;

	// Token: 0x040001DE RID: 478
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001DE")]
	public Transform worldListMenu;

	// Token: 0x040001DF RID: 479
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40001DF")]
	public CharacterCustomization characterCustomization;

	// Token: 0x040001E0 RID: 480
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40001E0")]
	public CharacterModelData menuPlayerCharacter;

	// Token: 0x040001E1 RID: 481
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x40001E1")]
	public Transform lobbyCanvas;

	// Token: 0x040001E2 RID: 482
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40001E2")]
	public Transform settingsCanvas;

	// Token: 0x040001E3 RID: 483
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x40001E3")]
	public Transform mainMenuCanvas;

	// Token: 0x040001E4 RID: 484
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40001E4")]
	public Transform creditsCanvas;

	// Token: 0x040001E5 RID: 485
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x40001E5")]
	public Transform blackScreen;

	// Token: 0x040001E6 RID: 486
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40001E6")]
	public BackstoryGenerator backstoryGenerator;

	// Token: 0x040001E7 RID: 487
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x40001E7")]
	public NewsSystem newsSystem;

	// Token: 0x040001E8 RID: 488
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40001E8")]
	public Transform hatDatabase;

	// Token: 0x040001E9 RID: 489
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x40001E9")]
	private Transform JEBOICPHNKP;

	// Token: 0x040001EA RID: 490
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40001EA")]
	public Transform worldTemplate;

	// Token: 0x040001EB RID: 491
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x40001EB")]
	public List<MainMenu.WorldData> worlds;

	// Token: 0x040001EC RID: 492
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40001EC")]
	private bool LEPOFIEOHMF;

	// Token: 0x040001ED RID: 493
	[FieldOffset(Offset = "0x59")]
	[Token(Token = "0x40001ED")]
	private bool FOFFKCIAGAI;

	// Token: 0x040001EE RID: 494
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x40001EE")]
	private string PDKHHKNNPNC;

	// Token: 0x040001EF RID: 495
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40001EF")]
	public bool customizationMenu;

	// Token: 0x02000039 RID: 57
	[Token(Token = "0x2000039")]
	[Serializable]
	public class WorldData
	{
		// Token: 0x060007DA RID: 2010 RVA: 0x0003D13C File Offset: 0x0003B33C
		[Token(Token = "0x60007DA")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public WorldData()
		{
			SecurityManager.EnsureElevatedPermissions();
		}

		// Token: 0x040001F0 RID: 496
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001F0")]
		public string worldName;

		// Token: 0x040001F1 RID: 497
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40001F1")]
		public Sprite worldIcon;
	}

	// Token: 0x0200003A RID: 58
	[Token(Token = "0x200003A")]
	[CompilerGenerated]
	private sealed class NFHBOJAPMII
	{
		// Token: 0x060007DB RID: 2011 RVA: 0x0003D150 File Offset: 0x0003B350
		[Token(Token = "0x60007DB")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public NFHBOJAPMII()
		{
			SecurityManager.EnsureElevatedPermissions();
		}

		// Token: 0x060007DC RID: 2012 RVA: 0x0003D164 File Offset: 0x0003B364
		[Token(Token = "0x60007DC")]
		[Address(RVA = "0x40C4F0", Offset = "0x40B8F0", VA = "0x1040C4F0")]
		internal void FGOCLLMIKGO()
		{
			MainMenu mainMenu = this.<>4__this;
			string name = this.newWorld.name;
			mainMenu.OpenWorld(name);
		}

		// Token: 0x040001F2 RID: 498
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001F2")]
		public Transform newWorld;

		// Token: 0x040001F3 RID: 499
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40001F3")]
		public MainMenu <>4__this;
	}
}
