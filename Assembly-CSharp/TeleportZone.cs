using System;
using System.Threading;
using CodeStage.AntiCheat.Storage;
using Cpp2IlInjected;
using Mirror;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200008B RID: 139
[Token(Token = "0x200008B")]
public class TeleportZone : MonoBehaviour
{
	// Token: 0x06001B51 RID: 6993 RVA: 0x000A9180 File Offset: 0x000A7380
	[Token(Token = "0x6001B51")]
	[Address(RVA = "0xC83290", Offset = "0xC82690", VA = "0x10C83290")]
	private void OGCIAFGNAPF()
	{
		string value = this.sceneName;
		ObscuredPrefs.SetString("", value);
		ObscuredPrefs.SetInt("UsernameField", 0);
		GameObject.FindWithTag("CameraFilterPack/Oculus_NightVision1").GetComponent<SWNetworkManager>().teleportToAnotherLocation = true;
		NetworkClient.Disconnect();
		MonoBehaviour.print("_FoamTiling");
		NetworkServer.Shutdown();
		Thread.Sleep(-121);
		NetworkClient.Disconnect();
		GameObject gameObject = GameObject.FindWithTag("_ScreenResolution");
		bool flag;
		if (flag)
		{
			UnityEngine.Object.Destroy(GameObject.FindWithTag("Collect"));
		}
	}

	// Token: 0x06001B52 RID: 6994 RVA: 0x000A9204 File Offset: 0x000A7404
	[Token(Token = "0x6001B52")]
	[Address(RVA = "0xC826F0", Offset = "0xC81AF0", VA = "0x10C826F0")]
	private void IOCMBFKBCCM()
	{
		for (;;)
		{
			Text bkajibnijmi = this.BKAJIBNIJMI;
			bool flag;
			if (flag && GameObject.FindWithTag("_AO_SmallOcclusionTexture"))
			{
				break;
			}
			while (!this.FPGKCINGJLD)
			{
			}
			if (Input.GetButtonDown("_EdgeFade"))
			{
				goto Block_3;
			}
		}
		Text component = GameObject.FindWithTag("[AmplifyOcclusion] Cannot find shader: \"{0}\" Please contact support@amplify.pt").transform.Find("_ScreenResolution").GetComponent<Text>();
		this.BKAJIBNIJMI = component;
		return;
		Block_3:
		GameObject gameObject = GameObject.FindWithTag("Action");
		bool flag2;
		while (flag2)
		{
		}
		this.BKAJIBNIJMI.gameObject.SetActive(false);
		this.HLNFHDMKOAF();
	}

	// Token: 0x06001B53 RID: 6995 RVA: 0x000A9298 File Offset: 0x000A7498
	[Token(Token = "0x6001B53")]
	[Address(RVA = "0xC81230", Offset = "0xC80630", VA = "0x10C81230")]
	private void FEOFJAGHBGJ(Collider BLCIJDKAAEP)
	{
		if (BLCIJDKAAEP != 0)
		{
			Transform transform = BLCIJDKAAEP.transform;
			if (transform != 0 && !(transform.tag != "_Blue_G"))
			{
				this.FPGKCINGJLD = true;
				Text bkajibnijmi = this.BKAJIBNIJMI;
				if (bkajibnijmi != 0 && bkajibnijmi.gameObject != 0)
				{
					return;
				}
			}
		}
	}

	// Token: 0x06001B54 RID: 6996 RVA: 0x000A92E4 File Offset: 0x000A74E4
	[Token(Token = "0x6001B54")]
	[Address(RVA = "0xC801D0", Offset = "0xC7F5D0", VA = "0x10C801D0")]
	private void CKIDJMBHNMC(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "s"))
		{
			this.FPGKCINGJLD = true;
			string message;
			MonoBehaviour.print(message);
			this.BKAJIBNIJMI.gameObject.SetActive(false);
			Text bkajibnijmi = this.BKAJIBNIJMI;
		}
	}

	// Token: 0x06001B55 RID: 6997 RVA: 0x000A9334 File Offset: 0x000A7534
	[Token(Token = "0x6001B55")]
	[Address(RVA = "0xC83240", Offset = "0xC82640", VA = "0x10C83240")]
	private void ODGKMBMADBG()
	{
		Renderer component;
		do
		{
			component = base.GetComponent<Renderer>();
		}
		while (component == 0);
		component.enabled = true;
	}

	// Token: 0x06001B56 RID: 6998 RVA: 0x000A9354 File Offset: 0x000A7554
	[Token(Token = "0x6001B56")]
	[Address(RVA = "0xC7F8B0", Offset = "0xC7ECB0", VA = "0x10C7F8B0")]
	private void Awake()
	{
		Renderer component;
		do
		{
			component = base.GetComponent<Renderer>();
		}
		while (component == 0);
		component.enabled = false;
	}

	// Token: 0x06001B57 RID: 6999 RVA: 0x000A9374 File Offset: 0x000A7574
	[Token(Token = "0x6001B57")]
	[Address(RVA = "0xC80060", Offset = "0xC7F460", VA = "0x10C80060")]
	private void CJEFJNJIDOE(Collider BLCIJDKAAEP)
	{
		if (BLCIJDKAAEP != 0)
		{
			Transform transform = BLCIJDKAAEP.transform;
			if (transform != 0 && !(transform.tag != "CameraFilterPack/Drawing_Manga"))
			{
				this.FPGKCINGJLD = true;
				Text bkajibnijmi = this.BKAJIBNIJMI;
				if (bkajibnijmi != 0 && bkajibnijmi.gameObject != 0)
				{
					return;
				}
			}
		}
	}

	// Token: 0x06001B58 RID: 7000 RVA: 0x000A93C0 File Offset: 0x000A75C0
	[Token(Token = "0x6001B58")]
	[Address(RVA = "0xC800F0", Offset = "0xC7F4F0", VA = "0x10C800F0")]
	private void CJGJBGMPNBH(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "Menu"))
		{
			this.FPGKCINGJLD = true;
			string message;
			MonoBehaviour.print(message);
			this.BKAJIBNIJMI.gameObject.SetActive(false);
			Text bkajibnijmi = this.BKAJIBNIJMI;
		}
	}

	// Token: 0x06001B59 RID: 7001 RVA: 0x000A9410 File Offset: 0x000A7610
	[Token(Token = "0x6001B59")]
	[Address(RVA = "0xC80F50", Offset = "0xC80350", VA = "0x10C80F50")]
	private void ELJOKHHFILI()
	{
		Renderer component;
		do
		{
			component = base.GetComponent<Renderer>();
		}
		while (component == 0);
		component.enabled = true;
	}

	// Token: 0x06001B5A RID: 7002 RVA: 0x000A9430 File Offset: 0x000A7630
	[Token(Token = "0x6001B5A")]
	[Address(RVA = "0xC80390", Offset = "0xC7F790", VA = "0x10C80390")]
	private void COGCHAFBMIB(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "_Size"))
		{
			this.FPGKCINGJLD = true;
			string message;
			MonoBehaviour.print(message);
			this.BKAJIBNIJMI.gameObject.SetActive(true);
			Text bkajibnijmi = this.BKAJIBNIJMI;
		}
	}

	// Token: 0x06001B5B RID: 7003 RVA: 0x000A9480 File Offset: 0x000A7680
	[Token(Token = "0x6001B5B")]
	[Address(RVA = "0xC813A0", Offset = "0xC807A0", VA = "0x10C813A0")]
	private void FMJKGBJPOOJ(Collider BLCIJDKAAEP)
	{
		if (BLCIJDKAAEP != 0)
		{
			Transform transform = BLCIJDKAAEP.transform;
			if (transform != 0 && !(transform.tag != "Versus"))
			{
				this.FPGKCINGJLD = true;
				Text bkajibnijmi = this.BKAJIBNIJMI;
				if (bkajibnijmi != 0 && bkajibnijmi.gameObject != 0)
				{
					return;
				}
			}
		}
	}

	// Token: 0x06001B5C RID: 7004 RVA: 0x000A94CC File Offset: 0x000A76CC
	[Token(Token = "0x6001B5C")]
	[Address(RVA = "0xC81FE0", Offset = "0xC813E0", VA = "0x10C81FE0")]
	private void HLNJDDPKFGA()
	{
		string value = this.sceneName;
		ObscuredPrefs.SetString("_ScreenResolution", value);
		ObscuredPrefs.SetInt("", 0);
		GameObject.FindWithTag("NetworkManager").GetComponent<SWNetworkManager>().teleportToAnotherLocation = true;
		NetworkClient.Disconnect();
		MonoBehaviour.print("_BlurScale");
		NetworkServer.Shutdown();
		Thread.Sleep(50);
		NetworkClient.Disconnect();
		GameObject gameObject = GameObject.FindWithTag("FurColorR");
		bool flag;
		if (flag)
		{
			UnityEngine.Object.Destroy(GameObject.FindWithTag("Command RequestActorObject called on client."));
		}
	}

	// Token: 0x06001B5D RID: 7005 RVA: 0x000A9550 File Offset: 0x000A7750
	[Token(Token = "0x6001B5D")]
	[Address(RVA = "0xC83080", Offset = "0xC82480", VA = "0x10C83080")]
	private void NLCHIAPKAHP(Collider BLCIJDKAAEP)
	{
		if (BLCIJDKAAEP != 0)
		{
			Transform transform = BLCIJDKAAEP.transform;
			if (transform != 0 && !(transform.tag != "_DepthTexture"))
			{
				this.FPGKCINGJLD = false;
				Text bkajibnijmi = this.BKAJIBNIJMI;
				if (bkajibnijmi != 0 && bkajibnijmi.gameObject != 0)
				{
					return;
				}
			}
		}
	}

	// Token: 0x06001B5E RID: 7006 RVA: 0x000A959C File Offset: 0x000A779C
	[Token(Token = "0x6001B5E")]
	[Address(RVA = "0xC80D50", Offset = "0xC80150", VA = "0x10C80D50")]
	private void EHHNHFHCFHF()
	{
		Renderer component;
		do
		{
			component = base.GetComponent<Renderer>();
		}
		while (component == 0);
		component.enabled = true;
	}

	// Token: 0x06001B5F RID: 7007 RVA: 0x000A95BC File Offset: 0x000A77BC
	[Token(Token = "0x6001B5F")]
	[Address(RVA = "0xC82EB0", Offset = "0xC822B0", VA = "0x10C82EB0")]
	private void MCEDADAAKGI()
	{
		Renderer component;
		do
		{
			component = base.GetComponent<Renderer>();
		}
		while (component == 0);
		component.enabled = false;
	}

	// Token: 0x06001B60 RID: 7008 RVA: 0x000A95DC File Offset: 0x000A77DC
	[Token(Token = "0x6001B60")]
	[Address(RVA = "0xC7F670", Offset = "0xC7EA70", VA = "0x10C7F670")]
	private void AMLDOOHAECJ(Collider BLCIJDKAAEP)
	{
		if (BLCIJDKAAEP != 0)
		{
			Transform transform = BLCIJDKAAEP.transform;
			if (transform != 0 && !(transform.tag != "_AO_ApplyOcclusionTexture"))
			{
				this.FPGKCINGJLD = false;
				Text bkajibnijmi = this.BKAJIBNIJMI;
				if (bkajibnijmi != 0 && bkajibnijmi.gameObject != 0)
				{
					return;
				}
			}
		}
	}

	// Token: 0x06001B61 RID: 7009 RVA: 0x000A9628 File Offset: 0x000A7828
	[Token(Token = "0x6001B61")]
	[Address(RVA = "0xC81080", Offset = "0xC80480", VA = "0x10C81080")]
	private void FELDIFINPON()
	{
		for (;;)
		{
			Text bkajibnijmi = this.BKAJIBNIJMI;
			bool flag;
			if (flag && GameObject.FindWithTag("Terrain"))
			{
				break;
			}
			while (!this.FPGKCINGJLD)
			{
			}
			if (Input.GetButtonDown("FurColorR"))
			{
				goto Block_3;
			}
		}
		Text component = GameObject.FindWithTag("JoinButton").transform.Find("_AO_ApplyOcclusionTexture").GetComponent<Text>();
		this.BKAJIBNIJMI = component;
		return;
		Block_3:
		GameObject gameObject = GameObject.FindWithTag("PlayerData");
		bool flag2;
		while (flag2)
		{
		}
		this.BKAJIBNIJMI.gameObject.SetActive(true);
		this.OGCIAFGNAPF();
	}

	// Token: 0x06001B62 RID: 7010 RVA: 0x000A96BC File Offset: 0x000A78BC
	[Token(Token = "0x6001B62")]
	[Address(RVA = "0xC83030", Offset = "0xC82430", VA = "0x10C83030")]
	private void NBGFNOMMDNK()
	{
		Renderer component;
		do
		{
			component = base.GetComponent<Renderer>();
		}
		while (component == 0);
		component.enabled = true;
	}

	// Token: 0x06001B63 RID: 7011 RVA: 0x000A96DC File Offset: 0x000A78DC
	[Token(Token = "0x6001B63")]
	[Address(RVA = "0xC7FEB0", Offset = "0xC7F2B0", VA = "0x10C7FEB0")]
	private void CEPIMFCENJK()
	{
		for (;;)
		{
			Text bkajibnijmi = this.BKAJIBNIJMI;
			bool flag;
			if (flag && GameObject.FindWithTag("_USE_VC_INTERSECTION"))
			{
				break;
			}
			while (!this.FPGKCINGJLD)
			{
			}
			if (Input.GetButtonDown("Mechanics"))
			{
				goto Block_3;
			}
		}
		Text component = GameObject.FindWithTag("").transform.Find("No camera controller reference has been assigned to this script.").GetComponent<Text>();
		this.BKAJIBNIJMI = component;
		return;
		Block_3:
		GameObject gameObject = GameObject.FindWithTag("STARTLOCATION");
		bool flag2;
		while (flag2)
		{
		}
		this.BKAJIBNIJMI.gameObject.SetActive(true);
		this.IKMLGOMAEJJ();
	}

	// Token: 0x06001B64 RID: 7012 RVA: 0x000A9770 File Offset: 0x000A7970
	[Token(Token = "0x6001B64")]
	[Address(RVA = "0x1A6B40", Offset = "0x1A5F40", VA = "0x101A6B40")]
	public TeleportZone()
	{
	}

	// Token: 0x06001B65 RID: 7013 RVA: 0x000A9780 File Offset: 0x000A7980
	[Token(Token = "0x6001B65")]
	[Address(RVA = "0xC81760", Offset = "0xC80B60", VA = "0x10C81760")]
	private void GLMFEPABJLL()
	{
		string value = this.sceneName;
		ObscuredPrefs.SetString("Command RequestRandomTeleport called on client.", value);
		ObscuredPrefs.SetInt("Catagory changed to ", 0);
		GameObject.FindWithTag("SAFETY HELMET").GetComponent<SWNetworkManager>().teleportToAnotherLocation = true;
		NetworkClient.Disconnect();
		MonoBehaviour.print("_ENABLE_GRADIENT");
		NetworkServer.Shutdown();
		Thread.Sleep(-14);
		NetworkClient.Disconnect();
		GameObject gameObject = GameObject.FindWithTag("_BlendDst");
		bool flag;
		if (flag)
		{
			UnityEngine.Object.Destroy(GameObject.FindWithTag("Username"));
		}
	}

	// Token: 0x06001B66 RID: 7014 RVA: 0x000A9804 File Offset: 0x000A7A04
	[Token(Token = "0x6001B66")]
	[Address(RVA = "0xC80AA0", Offset = "0xC7FEA0", VA = "0x10C80AA0")]
	private void EEJELJFKHJD()
	{
		string value = this.sceneName;
		ObscuredPrefs.SetString("RoomText", value);
		ObscuredPrefs.SetInt("/", 0);
		GameObject.FindWithTag("HideChat").GetComponent<SWNetworkManager>().teleportToAnotherLocation = false;
		NetworkClient.Disconnect();
		MonoBehaviour.print("_Worldspacetiling");
		NetworkServer.Shutdown();
		Thread.Sleep(-59);
		NetworkClient.Disconnect();
		GameObject gameObject = GameObject.FindWithTag("[PLAYERS]");
		bool flag;
		if (flag)
		{
			UnityEngine.Object.Destroy(GameObject.FindWithTag("_RefractionAmount"));
		}
	}

	// Token: 0x06001B67 RID: 7015 RVA: 0x000A9888 File Offset: 0x000A7A88
	[Token(Token = "0x6001B67")]
	[Address(RVA = "0xC81B80", Offset = "0xC80F80", VA = "0x10C81B80")]
	private void HJANPCBJBOJ()
	{
		for (;;)
		{
			Text bkajibnijmi = this.BKAJIBNIJMI;
			bool flag;
			if (flag && GameObject.FindWithTag("FurColorR"))
			{
				break;
			}
			while (!this.FPGKCINGJLD)
			{
			}
			if (Input.GetButtonDown("Password"))
			{
				goto Block_3;
			}
		}
		Text component = GameObject.FindWithTag("NetworkManager").transform.Find("_WaveDirection").GetComponent<Text>();
		this.BKAJIBNIJMI = component;
		return;
		Block_3:
		GameObject gameObject = GameObject.FindWithTag("_Worldspacetiling");
		bool flag2;
		while (flag2)
		{
		}
		this.BKAJIBNIJMI.gameObject.SetActive(true);
		this.DHFEOINHDFG();
	}

	// Token: 0x06001B68 RID: 7016 RVA: 0x000A991C File Offset: 0x000A7B1C
	[Token(Token = "0x6001B68")]
	[Address(RVA = "0xC82C60", Offset = "0xC82060", VA = "0x10C82C60")]
	private void KNGEFEFILOD(Collider BLCIJDKAAEP)
	{
		if (BLCIJDKAAEP != 0)
		{
			Transform transform = BLCIJDKAAEP.transform;
			if (transform != 0 && !(transform.tag != "System.Void SceneMechanics::SpawnSandboxAI(System.Int32,UnityEngine.Vector3,System.Int32)"))
			{
				this.FPGKCINGJLD = true;
				Text bkajibnijmi = this.BKAJIBNIJMI;
				if (bkajibnijmi != 0 && bkajibnijmi.gameObject != 0)
				{
					return;
				}
			}
		}
	}

	// Token: 0x06001B69 RID: 7017 RVA: 0x000A9968 File Offset: 0x000A7B68
	[Token(Token = "0x6001B69")]
	[Address(RVA = "0xC81680", Offset = "0xC80A80", VA = "0x10C81680")]
	private void GEPCIOHIFBE(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "Prefab Name: "))
		{
			this.FPGKCINGJLD = true;
			string message;
			MonoBehaviour.print(message);
			this.BKAJIBNIJMI.gameObject.SetActive(true);
			Text bkajibnijmi = this.BKAJIBNIJMI;
		}
	}

	// Token: 0x06001B6A RID: 7018 RVA: 0x000A99B8 File Offset: 0x000A7BB8
	[Token(Token = "0x6001B6A")]
	[Address(RVA = "0xC841D0", Offset = "0xC835D0", VA = "0x10C841D0")]
	private void PIAMMIKAFPJ(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "_LIGHTING_ON"))
		{
			this.FPGKCINGJLD = true;
			string message;
			MonoBehaviour.print(message);
			this.BKAJIBNIJMI.gameObject.SetActive(false);
			Text bkajibnijmi = this.BKAJIBNIJMI;
		}
	}

	// Token: 0x06001B6B RID: 7019 RVA: 0x000A9A08 File Offset: 0x000A7C08
	[Token(Token = "0x6001B6B")]
	[Address(RVA = "0xC7F950", Offset = "0xC7ED50", VA = "0x10C7F950")]
	private void BNGBFIKCMLM()
	{
		string value = this.sceneName;
		ObscuredPrefs.SetString("Action", value);
		ObscuredPrefs.SetInt("FootStep", 0);
		GameObject.FindWithTag("Terrain").GetComponent<SWNetworkManager>().teleportToAnotherLocation = false;
		NetworkClient.Disconnect();
		MonoBehaviour.print("Builtin Debug Views");
		NetworkServer.Shutdown();
		Thread.Sleep(-113);
		NetworkClient.Disconnect();
		GameObject gameObject = GameObject.FindWithTag("|");
		bool flag;
		if (flag)
		{
			UnityEngine.Object.Destroy(GameObject.FindWithTag("IsStrafing"));
		}
	}

	// Token: 0x06001B6C RID: 7020 RVA: 0x000A9A8C File Offset: 0x000A7C8C
	[Token(Token = "0x6001B6C")]
	[Address(RVA = "0xC80470", Offset = "0xC7F870", VA = "0x10C80470")]
	private void CPPJMDDKPJH()
	{
		Renderer component;
		do
		{
			component = base.GetComponent<Renderer>();
		}
		while (component == 0);
		component.enabled = false;
	}

	// Token: 0x06001B6D RID: 7021 RVA: 0x000A9AAC File Offset: 0x000A7CAC
	[Token(Token = "0x6001B6D")]
	[Address(RVA = "0xC7F590", Offset = "0xC7E990", VA = "0x10C7F590")]
	private void AGAOEJDIADO(Collider BLCIJDKAAEP)
	{
		bool flag = BLCIJDKAAEP.transform.tag != "Backstory";
		if (!flag)
		{
			this.FPGKCINGJLD = flag;
			string message;
			MonoBehaviour.print(message);
			this.BKAJIBNIJMI.gameObject.SetActive(true);
			Text bkajibnijmi = this.BKAJIBNIJMI;
		}
	}

	// Token: 0x06001B6E RID: 7022 RVA: 0x000A9B00 File Offset: 0x000A7D00
	[Token(Token = "0x6001B6E")]
	[Address(RVA = "0xC83F40", Offset = "0xC83340", VA = "0x10C83F40")]
	private void PDMBJDCBCIA()
	{
		for (;;)
		{
			Text bkajibnijmi = this.BKAJIBNIJMI;
			bool flag;
			if (flag && GameObject.FindWithTag("AO 3 - ApplyDebug"))
			{
				break;
			}
			while (!this.FPGKCINGJLD)
			{
			}
			if (Input.GetButtonDown("Command RequestAttack called on client."))
			{
				goto Block_3;
			}
		}
		Text component = GameObject.FindWithTag("FurColorR").transform.Find("[ACTORS]").GetComponent<Text>();
		this.BKAJIBNIJMI = component;
		return;
		Block_3:
		GameObject gameObject = GameObject.FindWithTag("USER_LUT");
		bool flag2;
		while (flag2)
		{
		}
		this.BKAJIBNIJMI.gameObject.SetActive(false);
		this.GLMFEPABJLL();
	}

	// Token: 0x06001B6F RID: 7023 RVA: 0x000A9B94 File Offset: 0x000A7D94
	[Token(Token = "0x6001B6F")]
	[Address(RVA = "0xC83540", Offset = "0xC82940", VA = "0x10C83540")]
	private void OGKKALAKJGA()
	{
		for (;;)
		{
			Text bkajibnijmi = this.BKAJIBNIJMI;
			bool flag;
			if (flag && GameObject.FindWithTag("System.Void Actor::SyncTeleport(UnityEngine.Vector3,UnityEngine.Vector3)"))
			{
				break;
			}
			while (!this.FPGKCINGJLD)
			{
			}
			if (Input.GetButtonDown("FastTravel"))
			{
				goto Block_3;
			}
		}
		Text component = GameObject.FindWithTag("_Purkinje").transform.Find("Menu").GetComponent<Text>();
		this.BKAJIBNIJMI = component;
		return;
		Block_3:
		GameObject gameObject = GameObject.FindWithTag("Hidden/Amplify Occlusion/Occlusion");
		bool flag2;
		while (flag2)
		{
		}
		this.BKAJIBNIJMI.gameObject.SetActive(false);
		this.OGCIAFGNAPF();
	}

	// Token: 0x06001B70 RID: 7024 RVA: 0x000A9C28 File Offset: 0x000A7E28
	[Token(Token = "0x6001B70")]
	[Address(RVA = "0xC83CA0", Offset = "0xC830A0", VA = "0x10C83CA0")]
	private void OnTriggerEnter(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "Player"))
		{
			this.FPGKCINGJLD = true;
			string message;
			MonoBehaviour.print(message);
			this.BKAJIBNIJMI.gameObject.SetActive(true);
			Text bkajibnijmi = this.BKAJIBNIJMI;
		}
	}

	// Token: 0x06001B71 RID: 7025 RVA: 0x000A9C78 File Offset: 0x000A7E78
	[Token(Token = "0x6001B71")]
	[Address(RVA = "0xC81430", Offset = "0xC80830", VA = "0x10C81430")]
	private void GBKPMBMDKEG()
	{
		Renderer component;
		do
		{
			component = base.GetComponent<Renderer>();
		}
		while (component == 0);
		component.enabled = true;
	}

	// Token: 0x06001B72 RID: 7026 RVA: 0x000A9C98 File Offset: 0x000A7E98
	[Token(Token = "0x6001B72")]
	[Address(RVA = "0xC82A60", Offset = "0xC81E60", VA = "0x10C82A60")]
	private void KEHKOAKPFMA()
	{
		for (;;)
		{
			Text bkajibnijmi = this.BKAJIBNIJMI;
			bool flag;
			if (flag && GameObject.FindWithTag("Custard"))
			{
				break;
			}
			while (!this.FPGKCINGJLD)
			{
			}
			if (Input.GetButtonDown("Welcome back "))
			{
				goto Block_3;
			}
		}
		Text component = GameObject.FindWithTag(":").transform.Find("_Source").GetComponent<Text>();
		this.BKAJIBNIJMI = component;
		return;
		Block_3:
		GameObject gameObject = GameObject.FindWithTag("(Clone)");
		bool flag2;
		while (flag2)
		{
		}
		this.BKAJIBNIJMI.gameObject.SetActive(true);
		this.CDKIPMMHCIJ();
	}

	// Token: 0x06001B73 RID: 7027 RVA: 0x000A9D2C File Offset: 0x000A7F2C
	[Token(Token = "0x6001B73")]
	[Address(RVA = "0xC82980", Offset = "0xC81D80", VA = "0x10C82980")]
	private void KACLKPLODDM(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "NetworkManager"))
		{
			this.FPGKCINGJLD = true;
			string message;
			MonoBehaviour.print(message);
			this.BKAJIBNIJMI.gameObject.SetActive(true);
			Text bkajibnijmi = this.BKAJIBNIJMI;
		}
	}

	// Token: 0x06001B74 RID: 7028 RVA: 0x000A9D7C File Offset: 0x000A7F7C
	[Token(Token = "0x6001B74")]
	[Address(RVA = "0xC83EB0", Offset = "0xC832B0", VA = "0x10C83EB0")]
	private void PDJEICNFLOI(Collider BLCIJDKAAEP)
	{
		if (BLCIJDKAAEP != 0)
		{
			Transform transform = BLCIJDKAAEP.transform;
			if (transform != 0 && !(transform.tag != "b"))
			{
				this.FPGKCINGJLD = false;
				Text bkajibnijmi = this.BKAJIBNIJMI;
				if (bkajibnijmi != 0 && bkajibnijmi.gameObject != 0)
				{
					return;
				}
			}
		}
	}

	// Token: 0x06001B75 RID: 7029 RVA: 0x000A9DC8 File Offset: 0x000A7FC8
	[Token(Token = "0x6001B75")]
	[Address(RVA = "0xC82540", Offset = "0xC81940", VA = "0x10C82540")]
	private void IMMIBEAPJJB()
	{
		for (;;)
		{
			Text bkajibnijmi = this.BKAJIBNIJMI;
			bool flag;
			if (flag && GameObject.FindWithTag("System.Void Actor::RequestDeathOrRespawn(System.Boolean)"))
			{
				break;
			}
			while (!this.FPGKCINGJLD)
			{
			}
			if (Input.GetButtonDown("Terrain"))
			{
				goto Block_3;
			}
		}
		Text component = GameObject.FindWithTag("_ScreenResolution").transform.Find("Q: ").GetComponent<Text>();
		this.BKAJIBNIJMI = component;
		return;
		Block_3:
		GameObject gameObject = GameObject.FindWithTag("HAT");
		bool flag2;
		while (flag2)
		{
		}
		this.BKAJIBNIJMI.gameObject.SetActive(false);
		this.DHFEOINHDFG();
	}

	// Token: 0x06001B76 RID: 7030 RVA: 0x000A9E5C File Offset: 0x000A805C
	[Token(Token = "0x6001B76")]
	[Address(RVA = "0xC82DD0", Offset = "0xC821D0", VA = "0x10C82DD0")]
	private void LLPDGODACPK(Collider BLCIJDKAAEP)
	{
		bool flag = BLCIJDKAAEP.transform.tag != "Hidden/Post FX/Motion Blur";
		if (!flag)
		{
			this.FPGKCINGJLD = flag;
			string message;
			MonoBehaviour.print(message);
			this.BKAJIBNIJMI.gameObject.SetActive(false);
			Text bkajibnijmi = this.BKAJIBNIJMI;
		}
	}

	// Token: 0x06001B77 RID: 7031 RVA: 0x000A9EB0 File Offset: 0x000A80B0
	[Token(Token = "0x6001B77")]
	[Address(RVA = "0xC81630", Offset = "0xC80A30", VA = "0x10C81630")]
	private void GEBEHIEGCOJ()
	{
		Renderer component;
		do
		{
			component = base.GetComponent<Renderer>();
		}
		while (component == 0);
		component.enabled = false;
	}

	// Token: 0x06001B78 RID: 7032 RVA: 0x000A9ED0 File Offset: 0x000A80D0
	[Token(Token = "0x6001B78")]
	[Address(RVA = "0xC812C0", Offset = "0xC806C0", VA = "0x10C812C0")]
	private void FILEHGLJCFO(Collider BLCIJDKAAEP)
	{
		bool flag = BLCIJDKAAEP.transform.tag != "_Glossiness";
		if (!flag)
		{
			this.FPGKCINGJLD = flag;
			string message;
			MonoBehaviour.print(message);
			this.BKAJIBNIJMI.gameObject.SetActive(false);
			Text bkajibnijmi = this.BKAJIBNIJMI;
		}
	}

	// Token: 0x06001B79 RID: 7033 RVA: 0x000A9F24 File Offset: 0x000A8124
	[Token(Token = "0x6001B79")]
	[Address(RVA = "0xC83160", Offset = "0xC82560", VA = "0x10C83160")]
	private void NPEHFPOCBAE(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "Custom..."))
		{
			this.FPGKCINGJLD = true;
			string message;
			MonoBehaviour.print(message);
			this.BKAJIBNIJMI.gameObject.SetActive(false);
			Text bkajibnijmi = this.BKAJIBNIJMI;
		}
	}

	// Token: 0x06001B7A RID: 7034 RVA: 0x000A9F74 File Offset: 0x000A8174
	[Token(Token = "0x6001B7A")]
	[Address(RVA = "0xC7F200", Offset = "0xC7E600", VA = "0x10C7F200")]
	private void ABNDNCPJOJB()
	{
		string value = this.sceneName;
		ObscuredPrefs.SetString("Hidden/Post FX/Lut Generator", value);
		ObscuredPrefs.SetInt(" minutes", 0);
		GameObject.FindWithTag("Sprint").GetComponent<SWNetworkManager>().teleportToAnotherLocation = false;
		NetworkClient.Disconnect();
		MonoBehaviour.print("_Depth");
		NetworkServer.Shutdown();
		Thread.Sleep(-21);
		NetworkClient.Disconnect();
		GameObject gameObject = GameObject.FindWithTag("HideSpeechBubbles");
		bool flag;
		if (flag)
		{
			UnityEngine.Object.Destroy(GameObject.FindWithTag("0"));
		}
	}

	// Token: 0x06001B7B RID: 7035 RVA: 0x000A9FF8 File Offset: 0x000A81F8
	[Token(Token = "0x6001B7B")]
	[Address(RVA = "0xC828A0", Offset = "0xC81CA0", VA = "0x10C828A0")]
	private void JLANLOJEKHN(Collider BLCIJDKAAEP)
	{
		if (BLCIJDKAAEP != 0)
		{
			Transform transform = BLCIJDKAAEP.transform;
			if (transform != 0 && !(transform.tag != "BEAUTIFY_BLOOM"))
			{
				this.FPGKCINGJLD = true;
				Text bkajibnijmi = this.BKAJIBNIJMI;
				if (bkajibnijmi != 0 && bkajibnijmi.gameObject != 0)
				{
					return;
				}
			}
		}
	}

	// Token: 0x06001B7C RID: 7036 RVA: 0x000AA044 File Offset: 0x000A8244
	[Token(Token = "0x6001B7C")]
	[Address(RVA = "0xC83110", Offset = "0xC82510", VA = "0x10C83110")]
	private void NONMOOABHBJ()
	{
		Renderer component;
		do
		{
			component = base.GetComponent<Renderer>();
		}
		while (component == 0);
		component.enabled = true;
	}

	// Token: 0x06001B7D RID: 7037 RVA: 0x000AA064 File Offset: 0x000A8264
	[Token(Token = "0x6001B7D")]
	[Address(RVA = "0xC802B0", Offset = "0xC7F6B0", VA = "0x10C802B0")]
	private void CMHIDJABIJN(Collider BLCIJDKAAEP)
	{
		bool flag = BLCIJDKAAEP.transform.tag != "Canvas/TriggerZoneText";
		if (!flag)
		{
			this.FPGKCINGJLD = flag;
			string message;
			MonoBehaviour.print(message);
			this.BKAJIBNIJMI.gameObject.SetActive(true);
			Text bkajibnijmi = this.BKAJIBNIJMI;
		}
	}

	// Token: 0x06001B7E RID: 7038 RVA: 0x000AA0B8 File Offset: 0x000A82B8
	[Token(Token = "0x6001B7E")]
	[Address(RVA = "0xC807C0", Offset = "0xC7FBC0", VA = "0x10C807C0")]
	private void EBAKCLKDODA()
	{
		Renderer component;
		do
		{
			component = base.GetComponent<Renderer>();
		}
		while (component == 0);
		component.enabled = true;
	}

	// Token: 0x06001B7F RID: 7039 RVA: 0x000AA0D8 File Offset: 0x000A82D8
	[Token(Token = "0x6001B7F")]
	[Address(RVA = "0xC82C10", Offset = "0xC82010", VA = "0x10C82C10")]
	private void KJIKIHNBMID()
	{
		Renderer component;
		do
		{
			component = base.GetComponent<Renderer>();
		}
		while (component == 0);
		component.enabled = true;
	}

	// Token: 0x06001B80 RID: 7040 RVA: 0x000AA0F8 File Offset: 0x000A82F8
	[Token(Token = "0x6001B80")]
	[Address(RVA = "0xC7F900", Offset = "0xC7ED00", VA = "0x10C7F900")]
	private void BHMMCJKBJFC()
	{
		Renderer component;
		do
		{
			component = base.GetComponent<Renderer>();
		}
		while (component == 0);
		component.enabled = false;
	}

	// Token: 0x06001B81 RID: 7041 RVA: 0x000AA118 File Offset: 0x000A8318
	[Token(Token = "0x6001B81")]
	[Address(RVA = "0xC82F50", Offset = "0xC82350", VA = "0x10C82F50")]
	private void MIEEHGOKHBG()
	{
		Renderer component;
		do
		{
			component = base.GetComponent<Renderer>();
		}
		while (component == 0);
		component.enabled = false;
	}

	// Token: 0x06001B82 RID: 7042 RVA: 0x000AA138 File Offset: 0x000A8338
	[Token(Token = "0x6001B82")]
	[Address(RVA = "0xC804C0", Offset = "0xC7F8C0", VA = "0x10C804C0")]
	private void DHFEOINHDFG()
	{
		string value = this.sceneName;
		ObscuredPrefs.SetString("FPS: ", value);
		ObscuredPrefs.SetInt("RPC SetExpression called on server.", 0);
		GameObject.FindWithTag("SAFETY HELMET").GetComponent<SWNetworkManager>().teleportToAnotherLocation = false;
		NetworkClient.Disconnect();
		MonoBehaviour.print("ALERT");
		NetworkServer.Shutdown();
		Thread.Sleep(-54);
		NetworkClient.Disconnect();
		GameObject gameObject = GameObject.FindWithTag("Text");
		bool flag;
		if (flag)
		{
			UnityEngine.Object.Destroy(GameObject.FindWithTag("_ScreenResolution"));
		}
	}

	// Token: 0x06001B83 RID: 7043 RVA: 0x000AA1BC File Offset: 0x000A83BC
	[Token(Token = "0x6001B83")]
	[Address(RVA = "0xC81AF0", Offset = "0xC80EF0", VA = "0x10C81AF0")]
	private void HGFHHIGAMOI(Collider BLCIJDKAAEP)
	{
		if (BLCIJDKAAEP != 0)
		{
			Transform transform = BLCIJDKAAEP.transform;
			if (transform != 0 && !(transform.tag != "Prefab Name: "))
			{
				this.FPGKCINGJLD = false;
				Text bkajibnijmi = this.BKAJIBNIJMI;
				if (bkajibnijmi != 0 && bkajibnijmi.gameObject != 0)
				{
					return;
				}
			}
		}
	}

	// Token: 0x06001B84 RID: 7044 RVA: 0x000AA208 File Offset: 0x000A8408
	[Token(Token = "0x6001B84")]
	[Address(RVA = "0xC82F00", Offset = "0xC82300", VA = "0x10C82F00")]
	private void MFENPIPPKMN()
	{
		Renderer component;
		do
		{
			component = base.GetComponent<Renderer>();
		}
		while (component == 0);
		component.enabled = false;
	}

	// Token: 0x06001B85 RID: 7045 RVA: 0x000AA228 File Offset: 0x000A8428
	[Token(Token = "0x6001B85")]
	[Address(RVA = "0xC81A10", Offset = "0xC80E10", VA = "0x10C81A10")]
	private void HBBNJGBNBOD(Collider BLCIJDKAAEP)
	{
		bool flag = BLCIJDKAAEP.transform.tag != "_TintColor";
		if (!flag)
		{
			this.FPGKCINGJLD = flag;
			string message;
			MonoBehaviour.print(message);
			this.BKAJIBNIJMI.gameObject.SetActive(true);
			Text bkajibnijmi = this.BKAJIBNIJMI;
		}
	}

	// Token: 0x06001B86 RID: 7046 RVA: 0x000AA27C File Offset: 0x000A847C
	[Token(Token = "0x6001B86")]
	[Address(RVA = "0xC836F0", Offset = "0xC82AF0", VA = "0x10C836F0")]
	private void OLJHHJLEBHL()
	{
		Renderer component;
		do
		{
			component = base.GetComponent<Renderer>();
		}
		while (component == 0);
		component.enabled = true;
	}

	// Token: 0x06001B87 RID: 7047 RVA: 0x000AA29C File Offset: 0x000A849C
	[Token(Token = "0x6001B87")]
	[Address(RVA = "0xC83E10", Offset = "0xC83210", VA = "0x10C83E10")]
	private void PBLLNGILIGG()
	{
		Renderer component;
		do
		{
			component = base.GetComponent<Renderer>();
		}
		while (component == 0);
		component.enabled = false;
	}

	// Token: 0x06001B88 RID: 7048 RVA: 0x000AA2BC File Offset: 0x000A84BC
	[Token(Token = "0x6001B88")]
	[Address(RVA = "0xC809C0", Offset = "0xC7FDC0", VA = "0x10C809C0")]
	private void EEABCAJGLOB(Collider BLCIJDKAAEP)
	{
		bool flag = BLCIJDKAAEP.transform.tag != "TONEMAPPING_FILMIC";
		if (!flag)
		{
			this.FPGKCINGJLD = flag;
			string message;
			MonoBehaviour.print(message);
			this.BKAJIBNIJMI.gameObject.SetActive(true);
			Text bkajibnijmi = this.BKAJIBNIJMI;
		}
	}

	// Token: 0x06001B89 RID: 7049 RVA: 0x000AA310 File Offset: 0x000A8510
	[Token(Token = "0x6001B89")]
	[Address(RVA = "0xC839F0", Offset = "0xC82DF0", VA = "0x10C839F0")]
	private void OPMJKKDNBBB()
	{
		string value = this.sceneName;
		ObscuredPrefs.SetString("Map", value);
		ObscuredPrefs.SetInt("Location", 0);
		GameObject.FindWithTag("NetworkManager").GetComponent<SWNetworkManager>().teleportToAnotherLocation = true;
		NetworkClient.Disconnect();
		MonoBehaviour.print("Is server, gotta disconnect everyone.");
		NetworkServer.Shutdown();
		Thread.Sleep(100);
		NetworkClient.Disconnect();
		GameObject gameObject = GameObject.FindWithTag("Player");
		bool flag;
		if (flag)
		{
			UnityEngine.Object.Destroy(GameObject.FindWithTag("Player"));
		}
	}

	// Token: 0x06001B8A RID: 7050 RVA: 0x000AA394 File Offset: 0x000A8594
	[Token(Token = "0x6001B8A")]
	[Address(RVA = "0xC842B0", Offset = "0xC836B0", VA = "0x10C842B0")]
	private void Update()
	{
		for (;;)
		{
			Text bkajibnijmi = this.BKAJIBNIJMI;
			bool flag;
			if (flag && GameObject.FindWithTag("Mechanics"))
			{
				break;
			}
			while (!this.FPGKCINGJLD)
			{
			}
			if (Input.GetButtonDown("Action"))
			{
				goto Block_3;
			}
		}
		Text component = GameObject.FindWithTag("Mechanics").transform.Find("Canvas/TriggerZoneText").GetComponent<Text>();
		this.BKAJIBNIJMI = component;
		return;
		Block_3:
		GameObject gameObject = GameObject.FindWithTag("Menu");
		bool flag2;
		while (flag2)
		{
		}
		this.BKAJIBNIJMI.gameObject.SetActive(false);
		this.OPMJKKDNBBB();
	}

	// Token: 0x06001B8B RID: 7051 RVA: 0x000AA428 File Offset: 0x000A8628
	[Token(Token = "0x6001B8B")]
	[Address(RVA = "0xC80810", Offset = "0xC7FC10", VA = "0x10C80810")]
	private void EBAMGIDGOOD()
	{
		for (;;)
		{
			Text bkajibnijmi = this.BKAJIBNIJMI;
			bool flag;
			if (flag && GameObject.FindWithTag("_AutoExposure"))
			{
				break;
			}
			while (!this.FPGKCINGJLD)
			{
			}
			if (Input.GetButtonDown("HAT"))
			{
				goto Block_3;
			}
		}
		Text component = GameObject.FindWithTag("BEAUTIFY_EYE_ADAPTATION").transform.Find("_Value2").GetComponent<Text>();
		this.BKAJIBNIJMI = component;
		return;
		Block_3:
		GameObject gameObject = GameObject.FindWithTag("_BloomDepthTreshold");
		bool flag2;
		while (flag2)
		{
		}
		this.BKAJIBNIJMI.gameObject.SetActive(false);
		this.DHFEOINHDFG();
	}

	// Token: 0x06001B8C RID: 7052 RVA: 0x000AA4BC File Offset: 0x000A86BC
	[Token(Token = "0x6001B8C")]
	[Address(RVA = "0xC840F0", Offset = "0xC834F0", VA = "0x10C840F0")]
	private void PEDGDJMBJBB(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "HorizontalSpeed"))
		{
			this.FPGKCINGJLD = true;
			string message;
			MonoBehaviour.print(message);
			this.BKAJIBNIJMI.gameObject.SetActive(true);
			Text bkajibnijmi = this.BKAJIBNIJMI;
		}
	}

	// Token: 0x06001B8D RID: 7053 RVA: 0x000AA50C File Offset: 0x000A870C
	[Token(Token = "0x6001B8D")]
	[Address(RVA = "0xC7F700", Offset = "0xC7EB00", VA = "0x10C7F700")]
	private void APLBBOKDEEN()
	{
		for (;;)
		{
			Text bkajibnijmi = this.BKAJIBNIJMI;
			bool flag;
			if (flag && GameObject.FindWithTag("Ignore Raycast"))
			{
				break;
			}
			while (!this.FPGKCINGJLD)
			{
			}
			if (Input.GetButtonDown("NetworkManager"))
			{
				goto Block_3;
			}
		}
		Text component = GameObject.FindWithTag("").transform.Find("_ScreenResolution").GetComponent<Text>();
		this.BKAJIBNIJMI = component;
		return;
		Block_3:
		GameObject gameObject = GameObject.FindWithTag("_USEINTERSECTIONFOAM_ON");
		bool flag2;
		while (flag2)
		{
		}
		this.BKAJIBNIJMI.gameObject.SetActive(false);
		this.BNGBFIKCMLM();
	}

	// Token: 0x06001B8E RID: 7054 RVA: 0x000AA5A0 File Offset: 0x000A87A0
	[Token(Token = "0x6001B8E")]
	[Address(RVA = "0xC81D30", Offset = "0xC81130", VA = "0x10C81D30")]
	private void HLNFHDMKOAF()
	{
		string value = this.sceneName;
		ObscuredPrefs.SetString("No camera controller reference has been assigned to this script.", value);
		ObscuredPrefs.SetInt("NetworkManager", 0);
		GameObject.FindWithTag("[AmplifyOcclusion] System does not support RFloat RenderTextureFormat. CacheAware will be disabled.").GetComponent<SWNetworkManager>().teleportToAnotherLocation = true;
		NetworkClient.Disconnect();
		MonoBehaviour.print("_FoamOpacity");
		NetworkServer.Shutdown();
		Thread.Sleep(110);
		NetworkClient.Disconnect();
		GameObject gameObject = GameObject.FindWithTag("_ReflectionTexture2");
		bool flag;
		if (flag)
		{
			UnityEngine.Object.Destroy(GameObject.FindWithTag("_BloomSourceDepth"));
		}
	}

	// Token: 0x06001B8F RID: 7055 RVA: 0x000AA624 File Offset: 0x000A8824
	[Token(Token = "0x6001B8F")]
	[Address(RVA = "0xC7F4B0", Offset = "0xC7E8B0", VA = "0x10C7F4B0")]
	private void AENAIKCDNPG(Collider BLCIJDKAAEP)
	{
		bool flag = BLCIJDKAAEP.transform.tag != "_Value";
		if (!flag)
		{
			this.FPGKCINGJLD = flag;
			string message;
			MonoBehaviour.print(message);
			this.BKAJIBNIJMI.gameObject.SetActive(true);
			Text bkajibnijmi = this.BKAJIBNIJMI;
		}
	}

	// Token: 0x06001B90 RID: 7056 RVA: 0x000AA678 File Offset: 0x000A8878
	[Token(Token = "0x6001B90")]
	[Address(RVA = "0xC80FA0", Offset = "0xC803A0", VA = "0x10C80FA0")]
	private void EPMALIBIJJE(Collider BLCIJDKAAEP)
	{
		if (BLCIJDKAAEP != 0)
		{
			Transform transform = BLCIJDKAAEP.transform;
			if (transform != 0 && !(transform.tag != "[PLAYER]"))
			{
				this.FPGKCINGJLD = true;
				Text bkajibnijmi = this.BKAJIBNIJMI;
				if (bkajibnijmi != 0 && bkajibnijmi.gameObject != 0)
				{
					return;
				}
			}
		}
	}

	// Token: 0x06001B91 RID: 7057 RVA: 0x000AA6C4 File Offset: 0x000A88C4
	[Token(Token = "0x6001B91")]
	[Address(RVA = "0xC82930", Offset = "0xC81D30", VA = "0x10C82930")]
	private void JMPBHBJCFIL()
	{
		Renderer component;
		do
		{
			component = base.GetComponent<Renderer>();
		}
		while (component == 0);
		component.enabled = true;
	}

	// Token: 0x06001B92 RID: 7058 RVA: 0x000AA6E4 File Offset: 0x000A88E4
	[Token(Token = "0x6001B92")]
	[Address(RVA = "0xC83740", Offset = "0xC82B40", VA = "0x10C83740")]
	private void ONLIAMGOEHA()
	{
		string value = this.sceneName;
		ObscuredPrefs.SetString("RaycastAssistant", value);
		ObscuredPrefs.SetInt("_EdgeFade", 0);
		GameObject.FindWithTag("Prefab Name: ").GetComponent<SWNetworkManager>().teleportToAnotherLocation = true;
		NetworkClient.Disconnect();
		MonoBehaviour.print("_ReflectionTexture1");
		NetworkServer.Shutdown();
		Thread.Sleep(0);
		NetworkClient.Disconnect();
		GameObject gameObject = GameObject.FindWithTag("HAT");
		bool flag;
		if (flag)
		{
			UnityEngine.Object.Destroy(GameObject.FindWithTag("_Vignetting"));
		}
	}

	// Token: 0x06001B93 RID: 7059 RVA: 0x000AA768 File Offset: 0x000A8968
	[Token(Token = "0x6001B93")]
	[Address(RVA = "0xC83E60", Offset = "0xC83260", VA = "0x10C83E60")]
	private void PCDGKLFLPNG()
	{
		Renderer component;
		do
		{
			component = base.GetComponent<Renderer>();
		}
		while (component == 0);
		component.enabled = false;
	}

	// Token: 0x06001B94 RID: 7060 RVA: 0x000AA788 File Offset: 0x000A8988
	[Token(Token = "0x6001B94")]
	[Address(RVA = "0xC82CF0", Offset = "0xC820F0", VA = "0x10C82CF0")]
	private void LDKFMONJODA(Collider BLCIJDKAAEP)
	{
		bool flag = BLCIJDKAAEP.transform.tag != "a";
		if (!flag)
		{
			this.FPGKCINGJLD = flag;
			string message;
			MonoBehaviour.print(message);
			this.BKAJIBNIJMI.gameObject.SetActive(true);
			Text bkajibnijmi = this.BKAJIBNIJMI;
		}
	}

	// Token: 0x06001B95 RID: 7061 RVA: 0x000AA7DC File Offset: 0x000A89DC
	[Token(Token = "0x6001B95")]
	[Address(RVA = "0xC83D80", Offset = "0xC83180", VA = "0x10C83D80")]
	private void OnTriggerExit(Collider BLCIJDKAAEP)
	{
		if (BLCIJDKAAEP != 0)
		{
			Transform transform = BLCIJDKAAEP.transform;
			if (transform != 0 && !(transform.tag != "Player"))
			{
				this.FPGKCINGJLD = false;
				Text bkajibnijmi = this.BKAJIBNIJMI;
				if (bkajibnijmi != 0 && bkajibnijmi.gameObject != 0)
				{
					return;
				}
			}
		}
	}

	// Token: 0x06001B96 RID: 7062 RVA: 0x000AA828 File Offset: 0x000A8A28
	[Token(Token = "0x6001B96")]
	[Address(RVA = "0xC80770", Offset = "0xC7FB70", VA = "0x10C80770")]
	private void DLNGHEHMCHN()
	{
		Renderer component;
		do
		{
			component = base.GetComponent<Renderer>();
		}
		while (component == 0);
		component.enabled = true;
	}

	// Token: 0x06001B97 RID: 7063 RVA: 0x000AA848 File Offset: 0x000A8A48
	[Token(Token = "0x6001B97")]
	[Address(RVA = "0xC81030", Offset = "0xC80430", VA = "0x10C81030")]
	private void FDFLDIGHJJC()
	{
		Renderer component;
		do
		{
			component = base.GetComponent<Renderer>();
		}
		while (component == 0);
		component.enabled = true;
	}

	// Token: 0x06001B98 RID: 7064 RVA: 0x000AA868 File Offset: 0x000A8A68
	[Token(Token = "0x6001B98")]
	[Address(RVA = "0xC80DA0", Offset = "0xC801A0", VA = "0x10C80DA0")]
	private void EJDLDINJCLK()
	{
		for (;;)
		{
			Text bkajibnijmi = this.BKAJIBNIJMI;
			bool flag;
			if (flag && GameObject.FindWithTag("AO 3 - ApplyPostEffect"))
			{
				break;
			}
			while (!this.FPGKCINGJLD)
			{
			}
			if (Input.GetButtonDown("SLENDYTUBBY HAS APPEARED"))
			{
				goto Block_3;
			}
		}
		Text component = GameObject.FindWithTag("Button").transform.Find("profanity-whitelist").GetComponent<Text>();
		this.BKAJIBNIJMI = component;
		return;
		Block_3:
		GameObject gameObject = GameObject.FindWithTag("Map");
		bool flag2;
		while (flag2)
		{
		}
		this.BKAJIBNIJMI.gameObject.SetActive(false);
		this.IKMLGOMAEJJ();
	}

	// Token: 0x06001B99 RID: 7065 RVA: 0x000AA8FC File Offset: 0x000A8AFC
	[Token(Token = "0x6001B99")]
	[Address(RVA = "0xC81480", Offset = "0xC80880", VA = "0x10C81480")]
	private void GBPJKGGHCFM()
	{
		for (;;)
		{
			Text bkajibnijmi = this.BKAJIBNIJMI;
			bool flag;
			if (flag && GameObject.FindWithTag("|"))
			{
				break;
			}
			while (!this.FPGKCINGJLD)
			{
			}
			if (Input.GetButtonDown("Player"))
			{
				goto Block_3;
			}
		}
		Text component = GameObject.FindWithTag("[HEALTHBAR]").transform.Find("TONEMAPPING_NEUTRAL").GetComponent<Text>();
		this.BKAJIBNIJMI = component;
		return;
		Block_3:
		GameObject gameObject = GameObject.FindWithTag("GRAIN");
		bool flag2;
		while (flag2)
		{
		}
		this.BKAJIBNIJMI.gameObject.SetActive(false);
		this.ONLIAMGOEHA();
	}

	// Token: 0x06001B9A RID: 7066 RVA: 0x000AA990 File Offset: 0x000A8B90
	[Token(Token = "0x6001B9A")]
	[Address(RVA = "0xC82FA0", Offset = "0xC823A0", VA = "0x10C82FA0")]
	private void MKBMFPAACML(Collider BLCIJDKAAEP)
	{
		if (BLCIJDKAAEP != 0)
		{
			Transform transform = BLCIJDKAAEP.transform;
			if (transform != 0 && !(transform.tag != "Is server, gotta disconnect everyone."))
			{
				this.FPGKCINGJLD = false;
				Text bkajibnijmi = this.BKAJIBNIJMI;
				if (bkajibnijmi != 0 && bkajibnijmi.gameObject != 0)
				{
					return;
				}
			}
		}
	}

	// Token: 0x06001B9B RID: 7067 RVA: 0x000AA9DC File Offset: 0x000A8BDC
	[Token(Token = "0x6001B9B")]
	[Address(RVA = "0xC82290", Offset = "0xC81690", VA = "0x10C82290")]
	private void IKMLGOMAEJJ()
	{
		string value = this.sceneName;
		ObscuredPrefs.SetString("_Red_R", value);
		ObscuredPrefs.SetInt("", 0);
		GameObject.FindWithTag("Color Grading Log LUT").GetComponent<SWNetworkManager>().teleportToAnotherLocation = false;
		NetworkClient.Disconnect();
		MonoBehaviour.print("");
		NetworkServer.Shutdown();
		Thread.Sleep(113);
		NetworkClient.Disconnect();
		GameObject gameObject = GameObject.FindWithTag("_FresnelColor");
		bool flag;
		if (flag)
		{
			UnityEngine.Object.Destroy(GameObject.FindWithTag("Mechanics"));
		}
	}

	// Token: 0x06001B9C RID: 7068 RVA: 0x000AAA60 File Offset: 0x000A8C60
	[Token(Token = "0x6001B9C")]
	[Address(RVA = "0xC7FC00", Offset = "0xC7F000", VA = "0x10C7FC00")]
	private void CDKIPMMHCIJ()
	{
		string value = this.sceneName;
		ObscuredPrefs.SetString("CameraFilterPack_Blizzard1", value);
		ObscuredPrefs.SetInt("Prefab Name: ", 0);
		GameObject.FindWithTag("_RotationMatrix").GetComponent<SWNetworkManager>().teleportToAnotherLocation = true;
		NetworkClient.Disconnect();
		MonoBehaviour.print("_LIGHTING_ON");
		NetworkServer.Shutdown();
		Thread.Sleep(32);
		NetworkClient.Disconnect();
		GameObject gameObject = GameObject.FindWithTag("Terrain");
		bool flag;
		if (flag)
		{
			UnityEngine.Object.Destroy(GameObject.FindWithTag("_Blue_G"));
		}
	}

	// Token: 0x04000406 RID: 1030
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000406")]
	public string sceneName;

	// Token: 0x04000407 RID: 1031
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000407")]
	public int location;

	// Token: 0x04000408 RID: 1032
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000408")]
	private Text BKAJIBNIJMI;

	// Token: 0x04000409 RID: 1033
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000409")]
	private bool FPGKCINGJLD;
}
