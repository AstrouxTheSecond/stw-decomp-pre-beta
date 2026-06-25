using System;
using System.Collections.Generic;
using System.Security;
using System.Threading;
using CodeStage.AntiCheat.Storage;
using Cpp2IlInjected;
using Mirror;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000088 RID: 136
[Token(Token = "0x2000088")]
public class TeleportTransport : MonoBehaviour
{
	// Token: 0x06001A9A RID: 6810 RVA: 0x000A53A4 File Offset: 0x000A35A4
	[Token(Token = "0x6001A9A")]
	[Address(RVA = "0xC7C5D0", Offset = "0xC7B9D0", VA = "0x10C7C5D0")]
	private void KEKOKBBBEGE(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "o"))
		{
			this.canvas.gameObject.SetActive(false);
			this.BKAJIBNIJMI.SetActive(true);
			this.withinTrigger = true;
		}
	}

	// Token: 0x06001A9B RID: 6811 RVA: 0x000A53F4 File Offset: 0x000A35F4
	[Token(Token = "0x6001A9B")]
	[Address(RVA = "0xC78EA0", Offset = "0xC782A0", VA = "0x10C78EA0")]
	private void FGIPLNDIMHA()
	{
		if (this.withinTrigger && Input.GetButtonDown("_NormalTiling"))
		{
			GameObject gameObject = GameObject.FindWithTag("|");
			bool flag;
			if (!flag)
			{
				this.BKAJIBNIJMI.SetActive(true);
				this.canvas.gameObject.SetActive(false);
			}
		}
	}

	// Token: 0x06001A9C RID: 6812 RVA: 0x000A544C File Offset: 0x000A364C
	[Token(Token = "0x6001A9C")]
	[Address(RVA = "0xC7DE80", Offset = "0xC7D280", VA = "0x10C7DE80")]
	private void OIJALBOIPIP()
	{
		if (this.withinTrigger && Input.GetButtonDown("_BloomTex"))
		{
			GameObject gameObject = GameObject.FindWithTag("0");
			bool flag;
			if (!flag)
			{
				this.BKAJIBNIJMI.SetActive(true);
				this.canvas.gameObject.SetActive(true);
			}
		}
	}

	// Token: 0x06001A9D RID: 6813 RVA: 0x000A54A4 File Offset: 0x000A36A4
	[Token(Token = "0x6001A9D")]
	[Address(RVA = "0xC76E20", Offset = "0xC76220", VA = "0x10C76E20")]
	public void LHHKOPFNJKO()
	{
		GameObject gameObject;
		for (;;)
		{
			Transform transform = this.canvas;
			if (transform != 0)
			{
				gameObject = transform.gameObject;
				if (gameObject != 0)
				{
					break;
				}
			}
		}
		gameObject.SetActive(false);
	}

	// Token: 0x06001A9E RID: 6814 RVA: 0x000A54D0 File Offset: 0x000A36D0
	[Token(Token = "0x6001A9E")]
	[Address(RVA = "0xC760B0", Offset = "0xC754B0", VA = "0x10C760B0")]
	private void AIIBGDNLEAD()
	{
		do
		{
			int childCount = this.buttonTemplate.parent.childCount;
			if (1 < childCount)
			{
				UnityEngine.Object.Destroy(this.buttonTemplate.parent.GetChild(1).gameObject);
				Transform transform = this.buttonTemplate;
			}
			List<TeleportTransport.Location> list = this.locations;
			Transform parent = this.buttonTemplate.parent;
			Transform transform2;
			TeleportTransportButton component = transform2.GetComponent<TeleportTransportButton>();
			List<TeleportTransport.Location> list2 = this.locations;
			IntPtr cachedPtr = component.m_CachedPtr;
			component.locationName = cachedPtr;
			TeleportTransportButton component2 = transform2.GetComponent<TeleportTransportButton>();
			int size = this.locations._size;
			component2.locationID = size;
			Text component3 = transform2.Find("CameraFilterPack/Blizzard").GetComponent<Text>();
			List<TeleportTransport.Location> list3 = this.locations;
			List<TeleportTransport.Location> list4 = this.locations;
			transform2.GetComponent<Button>().interactable = true;
			transform2.gameObject.SetActive(false);
		}
		while (this.locations != 0);
		GameObject gameObject = GameObject.FindWithTag("_AO_DepthMipmap").transform.Find("_TimeX").gameObject;
		this.BKAJIBNIJMI = gameObject;
	}

	// Token: 0x06001A9F RID: 6815 RVA: 0x000A55E0 File Offset: 0x000A37E0
	[Token(Token = "0x6001A9F")]
	[Address(RVA = "0xC7B5E0", Offset = "0xC7A9E0", VA = "0x10C7B5E0")]
	private void JDICEBCEEEA(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "_TimeX"))
		{
			this.canvas.gameObject.SetActive(false);
			this.BKAJIBNIJMI.SetActive(false);
			this.withinTrigger = true;
		}
	}

	// Token: 0x06001AA0 RID: 6816 RVA: 0x000A5630 File Offset: 0x000A3830
	[Token(Token = "0x6001AA0")]
	[Address(RVA = "0xC7B2D0", Offset = "0xC7A6D0", VA = "0x10C7B2D0")]
	private void JBEJHIAEACL()
	{
		int childCount = this.buttonTemplate.parent.childCount;
		if (1 < childCount)
		{
			UnityEngine.Object.Destroy(this.buttonTemplate.parent.GetChild(1).gameObject);
			Transform transform = this.buttonTemplate;
		}
		List<TeleportTransport.Location> list = this.locations;
		int num = 0;
		Transform parent = this.buttonTemplate.parent;
		Transform transform2;
		TeleportTransportButton component = transform2.GetComponent<TeleportTransportButton>();
		List<TeleportTransport.Location> list2 = this.locations;
		TeleportTransportButton teleportTransportButton = component;
		IntPtr cachedPtr = component.m_CachedPtr;
		teleportTransportButton.locationName = cachedPtr;
		TeleportTransportButton component2 = transform2.GetComponent<TeleportTransportButton>();
		List<TeleportTransport.Location> list3 = this.locations;
		TeleportTransportButton teleportTransportButton2 = component2;
		int size = list3._size;
		teleportTransportButton2.locationID = size;
		Text component3 = transform2.Find("Mechanics").GetComponent<Text>();
		List<TeleportTransport.Location> list4 = this.locations;
		List<TeleportTransport.Location> list5 = this.locations;
		transform2.GetComponent<Button>().interactable = true;
		transform2.gameObject.SetActive(false);
		List<TeleportTransport.Location> list6 = this.locations;
		num++;
		while (list6 != 0)
		{
		}
		GameObject gameObject = GameObject.FindWithTag("PlayerData").transform.Find("Beautify/CopyDepthBiased").gameObject;
		this.BKAJIBNIJMI = gameObject;
	}

	// Token: 0x06001AA1 RID: 6817 RVA: 0x000A5760 File Offset: 0x000A3960
	[Token(Token = "0x6001AA1")]
	[Address(RVA = "0xC7EA60", Offset = "0xC7DE60", VA = "0x10C7EA60")]
	private void PDMBJDCBCIA()
	{
		if (this.withinTrigger && Input.GetButtonDown(""))
		{
			GameObject gameObject = GameObject.FindWithTag("_Green_C");
			bool flag;
			if (!flag)
			{
				this.BKAJIBNIJMI.SetActive(true);
				this.canvas.gameObject.SetActive(true);
			}
		}
	}

	// Token: 0x06001AA2 RID: 6818 RVA: 0x000A57B8 File Offset: 0x000A39B8
	[Token(Token = "0x6001AA2")]
	[Address(RVA = "0xC78DE0", Offset = "0xC781E0", VA = "0x10C78DE0")]
	private void ENMHFNLNBJN(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "FurColorB"))
		{
			Text component = this.BKAJIBNIJMI.GetComponent<Text>();
			this.BKAJIBNIJMI.SetActive(true);
			this.withinTrigger = true;
		}
	}

	// Token: 0x06001AA3 RID: 6819 RVA: 0x000A5804 File Offset: 0x000A3A04
	[Token(Token = "0x6001AA3")]
	[Address(RVA = "0xC7D430", Offset = "0xC7C830", VA = "0x10C7D430")]
	private void NIDIJONIBDG(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "_Val"))
		{
			this.canvas.gameObject.SetActive(false);
			this.BKAJIBNIJMI.SetActive(false);
			this.withinTrigger = false;
		}
	}

	// Token: 0x06001AA4 RID: 6820 RVA: 0x000A5854 File Offset: 0x000A3A54
	[Token(Token = "0x6001AA4")]
	[Address(RVA = "0xC7E530", Offset = "0xC7D930", VA = "0x10C7E530")]
	public void ONJCINNHLIO(string JFLHFAFBHAM, int MJNHLLHMHHH)
	{
		this.canvas.gameObject.SetActive(true);
		ObscuredPrefs.SetString("_Value2", JFLHFAFBHAM);
		ObscuredPrefs.SetInt("_WaterColor", MJNHLLHMHHH);
		GameObject.FindWithTag("RoomNameText").GetComponent<SWNetworkManager>().teleportToAnotherLocation = false;
		NetworkClient.Disconnect();
		MonoBehaviour.print("Welcome back ");
		NetworkServer.Shutdown();
		Thread.Sleep(123);
		NetworkClient.Disconnect();
		GameObject gameObject = GameObject.FindWithTag("Backstory");
		bool flag;
		if (flag)
		{
			UnityEngine.Object.Destroy(GameObject.FindWithTag("_SWS_RENDERTEX"));
		}
	}

	// Token: 0x06001AA5 RID: 6821 RVA: 0x000A58E4 File Offset: 0x000A3AE4
	[Token(Token = "0x6001AA5")]
	[Address(RVA = "0xC76BF0", Offset = "0xC75FF0", VA = "0x10C76BF0")]
	public void NOPOFBMEOPG()
	{
		GameObject gameObject;
		for (;;)
		{
			Transform transform = this.canvas;
			if (transform != 0)
			{
				gameObject = transform.gameObject;
				if (gameObject != 0)
				{
					break;
				}
			}
		}
		gameObject.SetActive(true);
	}

	// Token: 0x06001AA6 RID: 6822 RVA: 0x000A5910 File Offset: 0x000A3B10
	[Token(Token = "0x6001AA6")]
	[Address(RVA = "0xC76E20", Offset = "0xC76220", VA = "0x10C76E20")]
	public void PFJJGMNKGHF()
	{
		GameObject gameObject;
		for (;;)
		{
			Transform transform = this.canvas;
			if (transform != 0)
			{
				gameObject = transform.gameObject;
				if (gameObject != 0)
				{
					break;
				}
			}
		}
		gameObject.SetActive(false);
	}

	// Token: 0x06001AA7 RID: 6823 RVA: 0x000A593C File Offset: 0x000A3B3C
	[Token(Token = "0x6001AA7")]
	[Address(RVA = "0xC7DDE0", Offset = "0xC7D1E0", VA = "0x10C7DDE0")]
	private void OGGDIBDBLCF(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "Ally"))
		{
			this.canvas.gameObject.SetActive(true);
			this.BKAJIBNIJMI.SetActive(false);
			this.withinTrigger = false;
		}
	}

	// Token: 0x06001AA8 RID: 6824 RVA: 0x000A598C File Offset: 0x000A3B8C
	[Token(Token = "0x6001AA8")]
	[Address(RVA = "0xC7CAC0", Offset = "0xC7BEC0", VA = "0x10C7CAC0")]
	private void LNHELNIHMOC(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "CameraFilterPack/Drawing_Manga_Color"))
		{
			this.canvas.gameObject.SetActive(true);
			this.BKAJIBNIJMI.SetActive(true);
			this.withinTrigger = false;
		}
	}

	// Token: 0x06001AA9 RID: 6825 RVA: 0x000A59DC File Offset: 0x000A3BDC
	[Token(Token = "0x6001AA9")]
	[Address(RVA = "0xC764A0", Offset = "0xC758A0", VA = "0x10C764A0")]
	private void AMLDOOHAECJ(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "Stopped client!"))
		{
			this.canvas.gameObject.SetActive(true);
			this.BKAJIBNIJMI.SetActive(false);
			this.withinTrigger = false;
		}
	}

	// Token: 0x06001AAA RID: 6826 RVA: 0x000A5A2C File Offset: 0x000A3C2C
	[Token(Token = "0x6001AAA")]
	[Address(RVA = "0xC7D340", Offset = "0xC7C740", VA = "0x10C7D340")]
	private void NHBMDJHDCAC()
	{
		if (this.withinTrigger && Input.GetButtonDown("NetworkManager"))
		{
			GameObject gameObject = GameObject.FindWithTag("Press 'E' to travel to ");
			bool flag;
			if (!flag)
			{
				this.BKAJIBNIJMI.SetActive(true);
				this.canvas.gameObject.SetActive(true);
			}
		}
	}

	// Token: 0x06001AAB RID: 6827 RVA: 0x000A5A84 File Offset: 0x000A3C84
	[Token(Token = "0x6001AAB")]
	[Address(RVA = "0xC76540", Offset = "0xC75940", VA = "0x10C76540")]
	private void ANAFECBDJLK(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "XFrameCameraInstanced"))
		{
			Text component = this.BKAJIBNIJMI.GetComponent<Text>();
			this.BKAJIBNIJMI.SetActive(false);
			this.withinTrigger = false;
		}
	}

	// Token: 0x06001AAC RID: 6828 RVA: 0x000A5AD0 File Offset: 0x000A3CD0
	[Token(Token = "0x6001AAC")]
	[Address(RVA = "0xC791B0", Offset = "0xC785B0", VA = "0x10C791B0")]
	private void FOMHOPGCEIB(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "IsGrounded"))
		{
			this.canvas.gameObject.SetActive(true);
			this.BKAJIBNIJMI.SetActive(true);
			this.withinTrigger = false;
		}
	}

	// Token: 0x06001AAD RID: 6829 RVA: 0x000A5B20 File Offset: 0x000A3D20
	[Token(Token = "0x6001AAD")]
	[Address(RVA = "0xC76D80", Offset = "0xC76180", VA = "0x10C76D80")]
	private void BDNNJJDCBDO(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "_AO_TemporalAccum_"))
		{
			this.canvas.gameObject.SetActive(false);
			this.BKAJIBNIJMI.SetActive(true);
			this.withinTrigger = false;
		}
	}

	// Token: 0x06001AAE RID: 6830 RVA: 0x000A5B70 File Offset: 0x000A3D70
	[Token(Token = "0x6001AAE")]
	[Address(RVA = "0xC7BCE0", Offset = "0xC7B0E0", VA = "0x10C7BCE0")]
	private void JLANLOJEKHN(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "2"))
		{
			this.canvas.gameObject.SetActive(true);
			this.BKAJIBNIJMI.SetActive(false);
			this.withinTrigger = true;
		}
	}

	// Token: 0x06001AAF RID: 6831 RVA: 0x000A5BC0 File Offset: 0x000A3DC0
	[Token(Token = "0x6001AAF")]
	[Address(RVA = "0xC784D0", Offset = "0xC778D0", VA = "0x10C784D0")]
	private void EJFFDIEKJMH(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "KickButton"))
		{
			this.canvas.gameObject.SetActive(false);
			this.BKAJIBNIJMI.SetActive(true);
			this.withinTrigger = true;
		}
	}

	// Token: 0x06001AB0 RID: 6832 RVA: 0x000A5C10 File Offset: 0x000A3E10
	[Token(Token = "0x6001AB0")]
	[Address(RVA = "0xC7D060", Offset = "0xC7C460", VA = "0x10C7D060")]
	private void MPBMMAKEPPD(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "4"))
		{
			Text component = this.BKAJIBNIJMI.GetComponent<Text>();
			this.BKAJIBNIJMI.SetActive(true);
			this.withinTrigger = true;
		}
	}

	// Token: 0x06001AB1 RID: 6833 RVA: 0x000A5C5C File Offset: 0x000A3E5C
	[Token(Token = "0x6001AB1")]
	[Address(RVA = "0xC7A000", Offset = "0xC79400", VA = "0x10C7A000")]
	private void HMNKDDNGLOH()
	{
		do
		{
			int num = 0;
			int num2 = 0;
			int childCount = this.buttonTemplate.parent.childCount;
			if (num < childCount)
			{
				UnityEngine.Object.Destroy(this.buttonTemplate.parent.GetChild(num2).gameObject);
				Transform transform = this.buttonTemplate;
				num2++;
			}
			List<TeleportTransport.Location> list = this.locations;
			Transform parent = this.buttonTemplate.parent;
			Transform transform2;
			TeleportTransportButton component = transform2.GetComponent<TeleportTransportButton>();
			List<TeleportTransport.Location> list2 = this.locations;
			IntPtr cachedPtr = component.m_CachedPtr;
			component.locationName = cachedPtr;
			TeleportTransportButton component2 = transform2.GetComponent<TeleportTransportButton>();
			int size = this.locations._size;
			component2.locationID = size;
			Text component3 = transform2.Find("_FurColor").GetComponent<Text>();
			List<TeleportTransport.Location> list3 = this.locations;
			List<TeleportTransport.Location> list4 = this.locations;
			transform2.GetComponent<Button>().interactable = true;
			transform2.gameObject.SetActive(false);
		}
		while (this.locations != 0);
		GameObject gameObject = GameObject.FindWithTag("AO 2b - Combine").transform.Find("4").gameObject;
		this.BKAJIBNIJMI = gameObject;
	}

	// Token: 0x06001AB2 RID: 6834 RVA: 0x000A5D78 File Offset: 0x000A3F78
	[Token(Token = "0x6001AB2")]
	[Address(RVA = "0xC76BF0", Offset = "0xC75FF0", VA = "0x10C76BF0")]
	public void MHEABHEFCCB()
	{
		GameObject gameObject;
		for (;;)
		{
			Transform transform = this.canvas;
			if (transform != 0)
			{
				gameObject = transform.gameObject;
				if (gameObject != 0)
				{
					break;
				}
			}
		}
		gameObject.SetActive(true);
	}

	// Token: 0x06001AB3 RID: 6835 RVA: 0x000A5DA4 File Offset: 0x000A3FA4
	[Token(Token = "0x6001AB3")]
	[Address(RVA = "0xC76CE0", Offset = "0xC760E0", VA = "0x10C76CE0")]
	private void BCMKLELLDMC(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "VictoryText"))
		{
			this.canvas.gameObject.SetActive(true);
			this.BKAJIBNIJMI.SetActive(false);
			this.withinTrigger = false;
		}
	}

	// Token: 0x06001AB4 RID: 6836 RVA: 0x000A5DF4 File Offset: 0x000A3FF4
	[Token(Token = "0x6001AB4")]
	[Address(RVA = "0xC78060", Offset = "0xC77460", VA = "0x10C78060")]
	private void DEGCEDEILHB(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "System.Void Actor::RequestRandomTeleport(UnityEngine.Vector3)"))
		{
			Text component = this.BKAJIBNIJMI.GetComponent<Text>();
			this.BKAJIBNIJMI.SetActive(false);
			this.withinTrigger = true;
		}
	}

	// Token: 0x06001AB5 RID: 6837 RVA: 0x000A5E40 File Offset: 0x000A4040
	[Token(Token = "0x6001AB5")]
	[Address(RVA = "0xC7A6A0", Offset = "0xC79AA0", VA = "0x10C7A6A0")]
	private void IFAKBNDOCFD(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "_Colorisation"))
		{
			Text component = this.BKAJIBNIJMI.GetComponent<Text>();
			this.BKAJIBNIJMI.SetActive(true);
			this.withinTrigger = true;
		}
	}

	// Token: 0x06001AB6 RID: 6838 RVA: 0x000A5E8C File Offset: 0x000A408C
	[Token(Token = "0x6001AB6")]
	[Address(RVA = "0xC76E20", Offset = "0xC76220", VA = "0x10C76E20")]
	public void BFJNHMGENAG()
	{
		GameObject gameObject;
		for (;;)
		{
			Transform transform = this.canvas;
			if (transform != 0)
			{
				gameObject = transform.gameObject;
				if (gameObject != 0)
				{
					break;
				}
			}
		}
		gameObject.SetActive(false);
	}

	// Token: 0x06001AB7 RID: 6839 RVA: 0x000A5EB8 File Offset: 0x000A40B8
	[Token(Token = "0x6001AB7")]
	[Address(RVA = "0xC76E20", Offset = "0xC76220", VA = "0x10C76E20")]
	public void HHBEENNDMHA()
	{
		GameObject gameObject;
		for (;;)
		{
			Transform transform = this.canvas;
			if (transform != 0)
			{
				gameObject = transform.gameObject;
				if (gameObject != 0)
				{
					break;
				}
			}
		}
		gameObject.SetActive(false);
	}

	// Token: 0x06001AB8 RID: 6840 RVA: 0x000A5EE4 File Offset: 0x000A40E4
	[Token(Token = "0x6001AB8")]
	[Address(RVA = "0xC7C530", Offset = "0xC7B930", VA = "0x10C7C530")]
	private void KAEMOMFLGON(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "_FXColor"))
		{
			this.canvas.gameObject.SetActive(false);
			this.BKAJIBNIJMI.SetActive(false);
			this.withinTrigger = false;
		}
	}

	// Token: 0x06001AB9 RID: 6841 RVA: 0x000A5F34 File Offset: 0x000A4134
	[Token(Token = "0x6001AB9")]
	[Address(RVA = "0xC7ED30", Offset = "0xC7E130", VA = "0x10C7ED30")]
	private void PNHCOEMKBLH()
	{
		if (this.withinTrigger && Input.GetButtonDown("PlayerName"))
		{
			GameObject gameObject = GameObject.FindWithTag("TOP HAT");
			bool flag;
			if (!flag)
			{
				this.BKAJIBNIJMI.SetActive(false);
				this.canvas.gameObject.SetActive(true);
			}
		}
	}

	// Token: 0x06001ABA RID: 6842 RVA: 0x000A5F8C File Offset: 0x000A418C
	[Token(Token = "0x6001ABA")]
	[Address(RVA = "0xC7AA00", Offset = "0xC79E00", VA = "0x10C7AA00")]
	public void INCDFFOILIB(string JFLHFAFBHAM, int MJNHLLHMHHH)
	{
		this.canvas.gameObject.SetActive(true);
		ObscuredPrefs.SetString("_BloomTex4", JFLHFAFBHAM);
		ObscuredPrefs.SetInt("_FresnelColor", MJNHLLHMHHH);
		GameObject.FindWithTag(" Players in area").GetComponent<SWNetworkManager>().teleportToAnotherLocation = false;
		NetworkClient.Disconnect();
		MonoBehaviour.print("FurColorR");
		NetworkServer.Shutdown();
		Thread.Sleep(-41);
		NetworkClient.Disconnect();
		GameObject gameObject = GameObject.FindWithTag("_Green_R");
		bool flag;
		if (flag)
		{
			UnityEngine.Object.Destroy(GameObject.FindWithTag("Fog"));
		}
	}

	// Token: 0x06001ABB RID: 6843 RVA: 0x000A601C File Offset: 0x000A421C
	[Token(Token = "0x6001ABB")]
	[Address(RVA = "0xC778F0", Offset = "0xC76CF0", VA = "0x10C778F0")]
	public void CCHIECJGPHM(string JFLHFAFBHAM, int MJNHLLHMHHH)
	{
		this.canvas.gameObject.SetActive(false);
		ObscuredPrefs.SetString("Enemy", JFLHFAFBHAM);
		ObscuredPrefs.SetInt("Text", MJNHLLHMHHH);
		GameObject.FindWithTag("Console enabled for others: ").GetComponent<SWNetworkManager>().teleportToAnotherLocation = true;
		NetworkClient.Disconnect();
		MonoBehaviour.print("_Blue_R");
		NetworkServer.Shutdown();
		Thread.Sleep(-76);
		NetworkClient.Disconnect();
		GameObject gameObject = GameObject.FindWithTag("AmplifyOcclusion_Parameters_");
		bool flag;
		if (flag)
		{
			UnityEngine.Object.Destroy(GameObject.FindWithTag("CameraFilterPack/Color_BrightContrastSaturation"));
		}
	}

	// Token: 0x06001ABC RID: 6844 RVA: 0x000A60AC File Offset: 0x000A42AC
	[Token(Token = "0x6001ABC")]
	[Address(RVA = "0xC77610", Offset = "0xC76A10", VA = "0x10C77610")]
	public void CAKOJNMCDHJ(string JFLHFAFBHAM, int MJNHLLHMHHH)
	{
		this.canvas.gameObject.SetActive(true);
		ObscuredPrefs.SetString("_TimeX", JFLHFAFBHAM);
		ObscuredPrefs.SetInt("_BloomTex1", MJNHLLHMHHH);
		GameObject.FindWithTag("_Value").GetComponent<SWNetworkManager>().teleportToAnotherLocation = true;
		NetworkClient.Disconnect();
		MonoBehaviour.print("_Histogram");
		NetworkServer.Shutdown();
		Thread.Sleep(72);
		NetworkClient.Disconnect();
		GameObject gameObject = GameObject.FindWithTag("Username");
		bool flag;
		if (flag)
		{
			UnityEngine.Object.Destroy(GameObject.FindWithTag("Command SetPlayerName called on client."));
		}
	}

	// Token: 0x06001ABD RID: 6845 RVA: 0x000A613C File Offset: 0x000A433C
	[Token(Token = "0x6001ABD")]
	[Address(RVA = "0xC79050", Offset = "0xC78450", VA = "0x10C79050")]
	private void FIJALPMKCIA(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "_TimeX"))
		{
			this.canvas.gameObject.SetActive(true);
			this.BKAJIBNIJMI.SetActive(true);
			this.withinTrigger = true;
		}
	}

	// Token: 0x06001ABE RID: 6846 RVA: 0x000A618C File Offset: 0x000A438C
	[Token(Token = "0x6001ABE")]
	[Address(RVA = "0xC7DF70", Offset = "0xC7D370", VA = "0x10C7DF70")]
	public void OMFKIACGHGF(string JFLHFAFBHAM, int MJNHLLHMHHH)
	{
		this.canvas.gameObject.SetActive(true);
		ObscuredPrefs.SetString("/", JFLHFAFBHAM);
		ObscuredPrefs.SetInt("_TimeX", MJNHLLHMHHH);
		GameObject.FindWithTag("CameraFilterPack/Blur_Focus").GetComponent<SWNetworkManager>().teleportToAnotherLocation = false;
		NetworkClient.Disconnect();
		MonoBehaviour.print("_CenterX");
		NetworkServer.Shutdown();
		Thread.Sleep(30);
		NetworkClient.Disconnect();
		GameObject gameObject = GameObject.FindWithTag("_EyeAdaptation");
		bool flag;
		if (flag)
		{
			UnityEngine.Object.Destroy(GameObject.FindWithTag("_SunGhosts1"));
		}
	}

	// Token: 0x06001ABF RID: 6847 RVA: 0x000A621C File Offset: 0x000A441C
	[Token(Token = "0x6001ABF")]
	[Address(RVA = "0xC7D6B0", Offset = "0xC7CAB0", VA = "0x10C7D6B0")]
	private void NNAAFNGIOEO(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "_Normals"))
		{
			this.canvas.gameObject.SetActive(true);
			this.BKAJIBNIJMI.SetActive(false);
			this.withinTrigger = false;
		}
	}

	// Token: 0x06001AC0 RID: 6848 RVA: 0x000A626C File Offset: 0x000A446C
	[Token(Token = "0x6001AC0")]
	[Address(RVA = "0xC75740", Offset = "0xC74B40", VA = "0x10C75740")]
	private void ADPGHEHHPME()
	{
		do
		{
			if (this.buttonTemplate.parent.childCount > 1)
			{
				UnityEngine.Object.Destroy(this.buttonTemplate.parent.GetChild(1).gameObject);
				Transform transform = this.buttonTemplate;
			}
			List<TeleportTransport.Location> list = this.locations;
			Transform parent = this.buttonTemplate.parent;
			Transform transform2;
			TeleportTransportButton component = transform2.GetComponent<TeleportTransportButton>();
			List<TeleportTransport.Location> list2 = this.locations;
			IntPtr cachedPtr = component.m_CachedPtr;
			component.locationName = cachedPtr;
			TeleportTransportButton component2 = transform2.GetComponent<TeleportTransportButton>();
			int size = this.locations._size;
			component2.locationID = size;
			Text component3 = transform2.Find("[PLAYER]").GetComponent<Text>();
			List<TeleportTransport.Location> list3 = this.locations;
			List<TeleportTransport.Location> list4 = this.locations;
			transform2.GetComponent<Button>().interactable = true;
			transform2.gameObject.SetActive(false);
		}
		while (this.locations != 0);
		GameObject gameObject = GameObject.FindWithTag("_BloomTex").transform.Find("FurColorR").gameObject;
		this.BKAJIBNIJMI = gameObject;
	}

	// Token: 0x06001AC1 RID: 6849 RVA: 0x000A6378 File Offset: 0x000A4578
	[Token(Token = "0x6001AC1")]
	[Address(RVA = "0xC79540", Offset = "0xC78940", VA = "0x10C79540")]
	private void GBJNHMFKCBI(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "_AO_ApplyOcclusionTexture"))
		{
			this.canvas.gameObject.SetActive(false);
			this.BKAJIBNIJMI.SetActive(false);
			this.withinTrigger = false;
		}
	}

	// Token: 0x06001AC2 RID: 6850 RVA: 0x000A63C8 File Offset: 0x000A45C8
	[Token(Token = "0x6001AC2")]
	[Address(RVA = "0xC7E8D0", Offset = "0xC7DCD0", VA = "0x10C7E8D0")]
	private void OnTriggerExit(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "Player"))
		{
			this.canvas.gameObject.SetActive(false);
			this.BKAJIBNIJMI.SetActive(false);
			this.withinTrigger = false;
		}
	}

	// Token: 0x06001AC3 RID: 6851 RVA: 0x000A6418 File Offset: 0x000A4618
	[Token(Token = "0x6001AC3")]
	[Address(RVA = "0xC774D0", Offset = "0xC768D0", VA = "0x10C774D0")]
	private void BJFAPGDBJAB(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "_Frame"))
		{
			this.canvas.gameObject.SetActive(false);
			this.BKAJIBNIJMI.SetActive(false);
			this.withinTrigger = false;
		}
	}

	// Token: 0x06001AC4 RID: 6852 RVA: 0x000A6468 File Offset: 0x000A4668
	[Token(Token = "0x6001AC4")]
	[Address(RVA = "0xC7B960", Offset = "0xC7AD60", VA = "0x10C7B960")]
	private void JECHKMOIJKC(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "_SmoothStart"))
		{
			this.canvas.gameObject.SetActive(false);
			this.BKAJIBNIJMI.SetActive(false);
			this.withinTrigger = false;
		}
	}

	// Token: 0x06001AC5 RID: 6853 RVA: 0x000A64B8 File Offset: 0x000A46B8
	[Token(Token = "0x6001AC5")]
	[Address(RVA = "0xC76E20", Offset = "0xC76220", VA = "0x10C76E20")]
	public void LNOEHFIBJFE()
	{
		GameObject gameObject;
		for (;;)
		{
			Transform transform = this.canvas;
			if (transform != 0)
			{
				gameObject = transform.gameObject;
				if (gameObject != 0)
				{
					break;
				}
			}
		}
		gameObject.SetActive(false);
	}

	// Token: 0x06001AC6 RID: 6854 RVA: 0x000A64E4 File Offset: 0x000A46E4
	[Token(Token = "0x6001AC6")]
	[Address(RVA = "0xC7EB50", Offset = "0xC7DF50", VA = "0x10C7EB50")]
	private void PDPEGBKPMOB()
	{
		if (this.withinTrigger && Input.GetButtonDown("_TimeX"))
		{
			GameObject gameObject = GameObject.FindWithTag("Ally");
			bool flag;
			if (!flag)
			{
				this.BKAJIBNIJMI.SetActive(true);
				this.canvas.gameObject.SetActive(false);
			}
		}
	}

	// Token: 0x06001AC7 RID: 6855 RVA: 0x000A653C File Offset: 0x000A473C
	[Token(Token = "0x6001AC7")]
	[Address(RVA = "0x1A6B40", Offset = "0x1A5F40", VA = "0x101A6B40")]
	public TeleportTransport()
	{
	}

	// Token: 0x06001AC8 RID: 6856 RVA: 0x000A654C File Offset: 0x000A474C
	[Token(Token = "0x6001AC8")]
	[Address(RVA = "0xC75A30", Offset = "0xC74E30", VA = "0x10C75A30")]
	private void AGALDBLJCGB(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "BEAUTIFY_EYE_ADAPTATION"))
		{
			this.canvas.gameObject.SetActive(false);
			this.BKAJIBNIJMI.SetActive(true);
			this.withinTrigger = false;
		}
	}

	// Token: 0x06001AC9 RID: 6857 RVA: 0x000A659C File Offset: 0x000A479C
	[Token(Token = "0x6001AC9")]
	[Address(RVA = "0xC76BF0", Offset = "0xC75FF0", VA = "0x10C76BF0")]
	public void BBNJGCPDOFF()
	{
		GameObject gameObject;
		for (;;)
		{
			Transform transform = this.canvas;
			if (transform != 0)
			{
				gameObject = transform.gameObject;
				if (gameObject != 0)
				{
					break;
				}
			}
		}
		gameObject.SetActive(true);
	}

	// Token: 0x06001ACA RID: 6858 RVA: 0x000A65C8 File Offset: 0x000A47C8
	[Token(Token = "0x6001ACA")]
	[Address(RVA = "0xC7D280", Offset = "0xC7C680", VA = "0x10C7D280")]
	private void NDILGIECOPF(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "_Value"))
		{
			Text component = this.BKAJIBNIJMI.GetComponent<Text>();
			this.BKAJIBNIJMI.SetActive(true);
			this.withinTrigger = false;
		}
	}

	// Token: 0x06001ACB RID: 6859 RVA: 0x000A6614 File Offset: 0x000A4814
	[Token(Token = "0x6001ACB")]
	[Address(RVA = "0xC76BF0", Offset = "0xC75FF0", VA = "0x10C76BF0")]
	public void OENHBGAGNGE()
	{
		GameObject gameObject;
		for (;;)
		{
			Transform transform = this.canvas;
			if (transform != 0)
			{
				gameObject = transform.gameObject;
				if (gameObject != 0)
				{
					break;
				}
			}
		}
		gameObject.SetActive(true);
	}

	// Token: 0x06001ACC RID: 6860 RVA: 0x000A6640 File Offset: 0x000A4840
	[Token(Token = "0x6001ACC")]
	[Address(RVA = "0xC76910", Offset = "0xC75D10", VA = "0x10C76910")]
	public void BABNOKKMCAL(string JFLHFAFBHAM, int MJNHLLHMHHH)
	{
		this.canvas.gameObject.SetActive(true);
		ObscuredPrefs.SetString("OtherPlayerData", JFLHFAFBHAM);
		ObscuredPrefs.SetInt("None", MJNHLLHMHHH);
		GameObject.FindWithTag("XFrameCamera").GetComponent<SWNetworkManager>().teleportToAnotherLocation = false;
		NetworkClient.Disconnect();
		MonoBehaviour.print("Untagged");
		NetworkServer.Shutdown();
		Thread.Sleep(58);
		NetworkClient.Disconnect();
		GameObject gameObject = GameObject.FindWithTag("|");
		bool flag;
		if (flag)
		{
			UnityEngine.Object.Destroy(GameObject.FindWithTag("3"));
		}
	}

	// Token: 0x06001ACD RID: 6861 RVA: 0x000A66D0 File Offset: 0x000A48D0
	[Token(Token = "0x6001ACD")]
	[Address(RVA = "0xC76BF0", Offset = "0xC75FF0", VA = "0x10C76BF0")]
	public void DANLOMCCMBD()
	{
		GameObject gameObject;
		for (;;)
		{
			Transform transform = this.canvas;
			if (transform != 0)
			{
				gameObject = transform.gameObject;
				if (gameObject != 0)
				{
					break;
				}
			}
		}
		gameObject.SetActive(true);
	}

	// Token: 0x06001ACE RID: 6862 RVA: 0x000A66FC File Offset: 0x000A48FC
	[Token(Token = "0x6001ACE")]
	[Address(RVA = "0xC789F0", Offset = "0xC77DF0", VA = "0x10C789F0")]
	private void EMKBKGNKLJB()
	{
		if (this.buttonTemplate.parent.childCount > 0)
		{
			UnityEngine.Object.Destroy(this.buttonTemplate.parent.GetChild(0).gameObject);
			Transform transform = this.buttonTemplate;
		}
		List<TeleportTransport.Location> list = this.locations;
		int num = 0;
		Transform parent = this.buttonTemplate.parent;
		Transform transform2;
		TeleportTransportButton component = transform2.GetComponent<TeleportTransportButton>();
		List<TeleportTransport.Location> list2 = this.locations;
		TeleportTransportButton teleportTransportButton = component;
		IntPtr cachedPtr = component.m_CachedPtr;
		teleportTransportButton.locationName = cachedPtr;
		TeleportTransportButton component2 = transform2.GetComponent<TeleportTransportButton>();
		List<TeleportTransport.Location> list3 = this.locations;
		TeleportTransportButton teleportTransportButton2 = component2;
		int size = list3._size;
		teleportTransportButton2.locationID = size;
		Text component3 = transform2.Find("Command SetPlayerName called on client.").GetComponent<Text>();
		List<TeleportTransport.Location> list4 = this.locations;
		List<TeleportTransport.Location> list5 = this.locations;
		transform2.GetComponent<Button>().interactable = false;
		transform2.gameObject.SetActive(false);
		List<TeleportTransport.Location> list6 = this.locations;
		num++;
		while (list6 != 0)
		{
		}
		GameObject gameObject = GameObject.FindWithTag("FurColorB").transform.Find("_ScreenResolution").gameObject;
		this.BKAJIBNIJMI = gameObject;
	}

	// Token: 0x06001ACF RID: 6863 RVA: 0x000A6828 File Offset: 0x000A4A28
	[Token(Token = "0x6001ACF")]
	[Address(RVA = "0xC7CFA0", Offset = "0xC7C3A0", VA = "0x10C7CFA0")]
	private void MOAKENDLANA(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "Clouds"))
		{
			Text component = this.BKAJIBNIJMI.GetComponent<Text>();
			this.BKAJIBNIJMI.SetActive(false);
			this.withinTrigger = false;
		}
	}

	// Token: 0x06001AD0 RID: 6864 RVA: 0x000A6874 File Offset: 0x000A4A74
	[Token(Token = "0x6001AD0")]
	[Address(RVA = "0xC7E810", Offset = "0xC7DC10", VA = "0x10C7E810")]
	private void OnTriggerEnter(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "Player"))
		{
			Text component = this.BKAJIBNIJMI.GetComponent<Text>();
			this.BKAJIBNIJMI.SetActive(true);
			this.withinTrigger = true;
		}
	}

	// Token: 0x06001AD1 RID: 6865 RVA: 0x000A68C0 File Offset: 0x000A4AC0
	[Token(Token = "0x6001AD1")]
	[Address(RVA = "0xC7D750", Offset = "0xC7CB50", VA = "0x10C7D750")]
	private void NNLEECPIPOB()
	{
		do
		{
			int childCount = this.buttonTemplate.parent.childCount;
			if (1 < childCount)
			{
				UnityEngine.Object.Destroy(this.buttonTemplate.parent.GetChild(1).gameObject);
				Transform transform = this.buttonTemplate;
			}
			List<TeleportTransport.Location> list = this.locations;
			Transform parent = this.buttonTemplate.parent;
			Transform transform2;
			TeleportTransportButton component = transform2.GetComponent<TeleportTransportButton>();
			List<TeleportTransport.Location> list2 = this.locations;
			TeleportTransportButton teleportTransportButton = component;
			IntPtr cachedPtr = component.m_CachedPtr;
			teleportTransportButton.locationName = cachedPtr;
			TeleportTransportButton component2 = transform2.GetComponent<TeleportTransportButton>();
			List<TeleportTransport.Location> list3 = this.locations;
			TeleportTransportButton teleportTransportButton2 = component2;
			int size = list3._size;
			teleportTransportButton2.locationID = size;
			Text component3 = transform2.Find("_SunData").GetComponent<Text>();
			List<TeleportTransport.Location> list4 = this.locations;
			List<TeleportTransport.Location> list5 = this.locations;
			transform2.GetComponent<Button>().interactable = true;
			transform2.gameObject.SetActive(true);
		}
		while (this.locations != 0);
		GameObject gameObject = GameObject.FindWithTag("System.Void Actor::RequestScream()").transform.Find("_AO_TemporalAccum_").gameObject;
		this.BKAJIBNIJMI = gameObject;
	}

	// Token: 0x06001AD2 RID: 6866 RVA: 0x000A69E0 File Offset: 0x000A4BE0
	[Token(Token = "0x6001AD2")]
	[Address(RVA = "0xC7CF00", Offset = "0xC7C300", VA = "0x10C7CF00")]
	private void MNOKKIOIAPM(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "Mechanics"))
		{
			this.canvas.gameObject.SetActive(true);
			this.BKAJIBNIJMI.SetActive(false);
			this.withinTrigger = false;
		}
	}

	// Token: 0x06001AD3 RID: 6867 RVA: 0x000A6A30 File Offset: 0x000A4C30
	[Token(Token = "0x6001AD3")]
	[Address(RVA = "0xC76BF0", Offset = "0xC75FF0", VA = "0x10C76BF0")]
	public void JEIKBGKOLIB()
	{
		GameObject gameObject;
		for (;;)
		{
			Transform transform = this.canvas;
			if (transform != 0)
			{
				gameObject = transform.gameObject;
				if (gameObject != 0)
				{
					break;
				}
			}
		}
		gameObject.SetActive(true);
	}

	// Token: 0x06001AD4 RID: 6868 RVA: 0x000A6A5C File Offset: 0x000A4C5C
	[Token(Token = "0x6001AD4")]
	[Address(RVA = "0xC7CE40", Offset = "0xC7C240", VA = "0x10C7CE40")]
	private void MIOMKACLMKC(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "_BeautifyDepthBias"))
		{
			Text component = this.BKAJIBNIJMI.GetComponent<Text>();
			this.BKAJIBNIJMI.SetActive(true);
			this.withinTrigger = false;
		}
	}

	// Token: 0x06001AD5 RID: 6869 RVA: 0x000A6AA8 File Offset: 0x000A4CA8
	[Token(Token = "0x6001AD5")]
	[Address(RVA = "0xC7E250", Offset = "0xC7D650", VA = "0x10C7E250")]
	public void OMOKAGNCJGK(string JFLHFAFBHAM, int MJNHLLHMHHH)
	{
		this.canvas.gameObject.SetActive(false);
		ObscuredPrefs.SetString("Connected!", JFLHFAFBHAM);
		ObscuredPrefs.SetInt("|", MJNHLLHMHHH);
		GameObject.FindWithTag("_CompareTex").GetComponent<SWNetworkManager>().teleportToAnotherLocation = true;
		NetworkClient.Disconnect();
		MonoBehaviour.print("CharLight");
		NetworkServer.Shutdown();
		Thread.Sleep(-100);
		NetworkClient.Disconnect();
		GameObject gameObject = GameObject.FindWithTag("FurColorR");
		bool flag;
		if (flag)
		{
			UnityEngine.Object.Destroy(GameObject.FindWithTag("Custards"));
		}
	}

	// Token: 0x06001AD6 RID: 6870 RVA: 0x000A6B38 File Offset: 0x000A4D38
	[Token(Token = "0x6001AD6")]
	[Address(RVA = "0xC7AFD0", Offset = "0xC7A3D0", VA = "0x10C7AFD0")]
	private void JBANGJOEFHC()
	{
		do
		{
			int childCount = this.buttonTemplate.parent.childCount;
			if (1 < childCount)
			{
				UnityEngine.Object.Destroy(this.buttonTemplate.parent.GetChild(1).gameObject);
				Transform transform = this.buttonTemplate;
			}
			List<TeleportTransport.Location> list = this.locations;
			Transform parent = this.buttonTemplate.parent;
			Transform transform2;
			TeleportTransportButton component = transform2.GetComponent<TeleportTransportButton>();
			List<TeleportTransport.Location> list2 = this.locations;
			IntPtr cachedPtr = component.m_CachedPtr;
			component.locationName = cachedPtr;
			TeleportTransportButton component2 = transform2.GetComponent<TeleportTransportButton>();
			int size = this.locations._size;
			component2.locationID = size;
			Text component3 = transform2.Find("o").GetComponent<Text>();
			List<TeleportTransport.Location> list3 = this.locations;
			List<TeleportTransport.Location> list4 = this.locations;
			transform2.GetComponent<Button>().interactable = false;
			transform2.gameObject.SetActive(false);
		}
		while (this.locations != 0);
		GameObject gameObject = GameObject.FindWithTag("Mechanics").transform.Find("CameraFilterPack/FX_8bits_gb").gameObject;
		this.BKAJIBNIJMI = gameObject;
	}

	// Token: 0x06001AD7 RID: 6871 RVA: 0x000A6C48 File Offset: 0x000A4E48
	[Token(Token = "0x6001AD7")]
	[Address(RVA = "0xC78F90", Offset = "0xC78390", VA = "0x10C78F90")]
	private void FHOKDPKGJDE(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "OnPointerClick"))
		{
			Text component = this.BKAJIBNIJMI.GetComponent<Text>();
			this.BKAJIBNIJMI.SetActive(false);
			this.withinTrigger = true;
		}
	}

	// Token: 0x06001AD8 RID: 6872 RVA: 0x000A6C94 File Offset: 0x000A4E94
	[Token(Token = "0x6001AD8")]
	[Address(RVA = "0xC78CF0", Offset = "0xC780F0", VA = "0x10C78CF0")]
	private void EMONKAOOCOE()
	{
		if (this.withinTrigger && Input.GetButtonDown("HideChat"))
		{
			GameObject gameObject = GameObject.FindWithTag("Username");
			bool flag;
			if (!flag)
			{
				this.BKAJIBNIJMI.SetActive(false);
				this.canvas.gameObject.SetActive(false);
			}
		}
	}

	// Token: 0x06001AD9 RID: 6873 RVA: 0x000A6CEC File Offset: 0x000A4EEC
	[Token(Token = "0x6001AD9")]
	[Address(RVA = "0xC7A850", Offset = "0xC79C50", VA = "0x10C7A850")]
	private void ILPGCIGJFCD()
	{
		if (this.withinTrigger && Input.GetButtonDown("_SWS_RENDERTEX_POS"))
		{
			GameObject gameObject = GameObject.FindWithTag("_AO_tmpAlbedo");
			bool flag;
			if (!flag)
			{
				this.BKAJIBNIJMI.SetActive(false);
				this.canvas.gameObject.SetActive(true);
			}
		}
	}

	// Token: 0x06001ADA RID: 6874 RVA: 0x000A6D44 File Offset: 0x000A4F44
	[Token(Token = "0x6001ADA")]
	[Address(RVA = "0xC78120", Offset = "0xC77520", VA = "0x10C78120")]
	private void EBJLHBKMFDB()
	{
		do
		{
			int num = 0;
			int num2 = 0;
			int childCount = this.buttonTemplate.parent.childCount;
			if (num < childCount)
			{
				UnityEngine.Object.Destroy(this.buttonTemplate.parent.GetChild(num2).gameObject);
				Transform transform = this.buttonTemplate;
				num2++;
			}
			List<TeleportTransport.Location> list = this.locations;
			Transform parent = this.buttonTemplate.parent;
			Transform transform2;
			TeleportTransportButton component = transform2.GetComponent<TeleportTransportButton>();
			List<TeleportTransport.Location> list2 = this.locations;
			TeleportTransportButton teleportTransportButton = component;
			IntPtr cachedPtr = component.m_CachedPtr;
			teleportTransportButton.locationName = cachedPtr;
			TeleportTransportButton component2 = transform2.GetComponent<TeleportTransportButton>();
			List<TeleportTransport.Location> list3 = this.locations;
			TeleportTransportButton teleportTransportButton2 = component2;
			int size = list3._size;
			teleportTransportButton2.locationID = size;
			Text component3 = transform2.Find("XFrameBillboardInstanced").GetComponent<Text>();
			List<TeleportTransport.Location> list4 = this.locations;
			List<TeleportTransport.Location> list5 = this.locations;
			transform2.GetComponent<Button>().interactable = true;
			transform2.gameObject.SetActive(false);
		}
		while (this.locations != 0);
		GameObject gameObject = GameObject.FindWithTag("Mechanics").transform.Find("__WaterRefraction").gameObject;
		this.BKAJIBNIJMI = gameObject;
	}

	// Token: 0x06001ADB RID: 6875 RVA: 0x000A6E70 File Offset: 0x000A5070
	[Token(Token = "0x6001ADB")]
	[Address(RVA = "0xC763B0", Offset = "0xC757B0", VA = "0x10C763B0")]
	private void AKINBLDOMKE()
	{
		if (this.withinTrigger && Input.GetButtonDown("_SunGhosts1"))
		{
			GameObject gameObject = GameObject.FindWithTag("Mechanics");
			bool flag;
			if (!flag)
			{
				this.BKAJIBNIJMI.SetActive(true);
				this.canvas.gameObject.SetActive(false);
			}
		}
	}

	// Token: 0x06001ADC RID: 6876 RVA: 0x000A6EC8 File Offset: 0x000A50C8
	[Token(Token = "0x6001ADC")]
	[Address(RVA = "0xC7CB60", Offset = "0xC7BF60", VA = "0x10C7CB60")]
	public void MEHBOLNCPIA(string JFLHFAFBHAM, int MJNHLLHMHHH)
	{
		this.canvas.gameObject.SetActive(true);
		ObscuredPrefs.SetString("_DotSize", JFLHFAFBHAM);
		ObscuredPrefs.SetInt("_Value3", MJNHLLHMHHH);
		GameObject.FindWithTag("BEAUTIFY_LUT").GetComponent<SWNetworkManager>().teleportToAnotherLocation = true;
		NetworkClient.Disconnect();
		MonoBehaviour.print("_Wavetint");
		NetworkServer.Shutdown();
		Thread.Sleep(-54);
		NetworkClient.Disconnect();
		GameObject gameObject = GameObject.FindWithTag("FPS: ");
		bool flag;
		if (flag)
		{
			UnityEngine.Object.Destroy(GameObject.FindWithTag("_TimeX"));
		}
	}

	// Token: 0x06001ADD RID: 6877 RVA: 0x000A6F58 File Offset: 0x000A5158
	[Token(Token = "0x6001ADD")]
	[Address(RVA = "0xC7D4D0", Offset = "0xC7C8D0", VA = "0x10C7D4D0")]
	private void NIFCHKLBEAI()
	{
		if (this.withinTrigger && Input.GetButtonDown("_Size"))
		{
			GameObject gameObject = GameObject.FindWithTag("New scene! Do all requests here for syncing...");
			bool flag;
			if (!flag)
			{
				this.BKAJIBNIJMI.SetActive(true);
				this.canvas.gameObject.SetActive(true);
			}
		}
	}

	// Token: 0x06001ADE RID: 6878 RVA: 0x000A6FB0 File Offset: 0x000A51B0
	[Token(Token = "0x6001ADE")]
	[Address(RVA = "0xC77FA0", Offset = "0xC773A0", VA = "0x10C77FA0")]
	private void CHMAIJHIKIA(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != ""))
		{
			Text component = this.BKAJIBNIJMI.GetComponent<Text>();
			this.BKAJIBNIJMI.SetActive(false);
			this.withinTrigger = true;
		}
	}

	// Token: 0x06001ADF RID: 6879 RVA: 0x000A6FFC File Offset: 0x000A51FC
	[Token(Token = "0x6001ADF")]
	[Address(RVA = "0xC7EC40", Offset = "0xC7E040", VA = "0x10C7EC40")]
	private void PGAGKAPMOJP()
	{
		if (this.withinTrigger && Input.GetButtonDown("FurColorR"))
		{
			GameObject gameObject = GameObject.FindWithTag(" ADDRESS");
			bool flag;
			if (!flag)
			{
				this.BKAJIBNIJMI.SetActive(true);
				this.canvas.gameObject.SetActive(false);
			}
		}
	}

	// Token: 0x06001AE0 RID: 6880 RVA: 0x000A7054 File Offset: 0x000A5254
	[Token(Token = "0x6001AE0")]
	[Address(RVA = "0xC7E970", Offset = "0xC7DD70", VA = "0x10C7E970")]
	private void PDJDNOELDNM()
	{
		if (this.withinTrigger && Input.GetButtonDown("_ScreenResolution"))
		{
			GameObject gameObject = GameObject.FindWithTag("CameraFilterPack/Drawing_Manga_Flash");
			bool flag;
			if (!flag)
			{
				this.BKAJIBNIJMI.SetActive(true);
				this.canvas.gameObject.SetActive(true);
			}
		}
	}

	// Token: 0x06001AE1 RID: 6881 RVA: 0x000A70AC File Offset: 0x000A52AC
	[Token(Token = "0x6001AE1")]
	[Address(RVA = "0xC76E50", Offset = "0xC76250", VA = "0x10C76E50")]
	private void BGGKHOIFLKG()
	{
		do
		{
			int childCount = this.buttonTemplate.parent.childCount;
			if (1 < childCount)
			{
				UnityEngine.Object.Destroy(this.buttonTemplate.parent.GetChild(1).gameObject);
				Transform transform = this.buttonTemplate;
			}
			List<TeleportTransport.Location> list = this.locations;
			Transform parent = this.buttonTemplate.parent;
			Transform transform2;
			TeleportTransportButton component = transform2.GetComponent<TeleportTransportButton>();
			List<TeleportTransport.Location> list2 = this.locations;
			IntPtr cachedPtr = component.m_CachedPtr;
			component.locationName = cachedPtr;
			TeleportTransportButton component2 = transform2.GetComponent<TeleportTransportButton>();
			int size = this.locations._size;
			component2.locationID = size;
			Text component3 = transform2.Find("[AmplifyOcclusion] Target platform does not meet the minimum requirements for this effect to work properly.").GetComponent<Text>();
			List<TeleportTransport.Location> list3 = this.locations;
			List<TeleportTransport.Location> list4 = this.locations;
			transform2.GetComponent<Button>().interactable = true;
			transform2.gameObject.SetActive(false);
		}
		while (this.locations != 0);
		GameObject gameObject = GameObject.FindWithTag("System.Void ChatSystem::SendMessage(System.Int32,System.String,System.Int32,System.Boolean)").transform.Find("FurColorR").gameObject;
		this.BKAJIBNIJMI = gameObject;
	}

	// Token: 0x06001AE2 RID: 6882 RVA: 0x000A71BC File Offset: 0x000A53BC
	[Token(Token = "0x6001AE2")]
	[Address(RVA = "0xC75AD0", Offset = "0xC74ED0", VA = "0x10C75AD0")]
	private void AHDEMJNOKLA()
	{
		do
		{
			if (this.buttonTemplate.parent.childCount > 0)
			{
				UnityEngine.Object.Destroy(this.buttonTemplate.parent.GetChild(0).gameObject);
				Transform transform = this.buttonTemplate;
			}
			List<TeleportTransport.Location> list = this.locations;
			Transform parent = this.buttonTemplate.parent;
			Transform transform2;
			TeleportTransportButton component = transform2.GetComponent<TeleportTransportButton>();
			List<TeleportTransport.Location> list2 = this.locations;
			IntPtr cachedPtr = component.m_CachedPtr;
			component.locationName = cachedPtr;
			TeleportTransportButton component2 = transform2.GetComponent<TeleportTransportButton>();
			int size = this.locations._size;
			component2.locationID = size;
			Text component3 = transform2.Find("5").GetComponent<Text>();
			List<TeleportTransport.Location> list3 = this.locations;
			List<TeleportTransport.Location> list4 = this.locations;
			transform2.GetComponent<Button>().interactable = false;
			transform2.gameObject.SetActive(true);
		}
		while (this.locations != 0);
		GameObject gameObject = GameObject.FindWithTag("HAT").transform.Find("_ScreenResolution").gameObject;
		this.BKAJIBNIJMI = gameObject;
	}

	// Token: 0x06001AE3 RID: 6883 RVA: 0x000A72C8 File Offset: 0x000A54C8
	[Token(Token = "0x6001AE3")]
	[Address(RVA = "0xC76BF0", Offset = "0xC75FF0", VA = "0x10C76BF0")]
	public void NHIPJACGEON()
	{
		GameObject gameObject;
		for (;;)
		{
			Transform transform = this.canvas;
			if (transform != 0)
			{
				gameObject = transform.gameObject;
				if (gameObject != 0)
				{
					break;
				}
			}
		}
		gameObject.SetActive(true);
	}

	// Token: 0x06001AE4 RID: 6884 RVA: 0x000A72F4 File Offset: 0x000A54F4
	[Token(Token = "0x6001AE4")]
	[Address(RVA = "0xC7F110", Offset = "0xC7E510", VA = "0x10C7F110")]
	private void Update()
	{
		if (this.withinTrigger && Input.GetButtonDown("Action"))
		{
			GameObject gameObject = GameObject.FindWithTag("Menu");
			bool flag;
			if (!flag)
			{
				this.BKAJIBNIJMI.SetActive(false);
				this.canvas.gameObject.SetActive(true);
			}
		}
	}

	// Token: 0x06001AE5 RID: 6885 RVA: 0x000A734C File Offset: 0x000A554C
	[Token(Token = "0x6001AE5")]
	[Address(RVA = "0xC795E0", Offset = "0xC789E0", VA = "0x10C795E0")]
	private void GEPCIOHIFBE(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "profanity-blacklist"))
		{
			Text component = this.BKAJIBNIJMI.GetComponent<Text>();
			this.BKAJIBNIJMI.SetActive(false);
			this.withinTrigger = false;
		}
	}

	// Token: 0x06001AE6 RID: 6886 RVA: 0x000A7398 File Offset: 0x000A5598
	[Token(Token = "0x6001AE6")]
	[Address(RVA = "0xC76E20", Offset = "0xC76220", VA = "0x10C76E20")]
	public void OHNDNONANOH()
	{
		GameObject gameObject;
		for (;;)
		{
			Transform transform = this.canvas;
			if (transform != 0)
			{
				gameObject = transform.gameObject;
				if (gameObject != 0)
				{
					break;
				}
			}
		}
		gameObject.SetActive(false);
	}

	// Token: 0x06001AE7 RID: 6887 RVA: 0x000A73C4 File Offset: 0x000A55C4
	[Token(Token = "0x6001AE7")]
	[Address(RVA = "0xC7C670", Offset = "0xC7BA70", VA = "0x10C7C670")]
	private void KFKDIFCAKLK()
	{
		do
		{
			if (this.buttonTemplate.parent.childCount > 0)
			{
				UnityEngine.Object.Destroy(this.buttonTemplate.parent.GetChild(0).gameObject);
				Transform transform = this.buttonTemplate;
			}
			List<TeleportTransport.Location> list = this.locations;
			Transform parent = this.buttonTemplate.parent;
			Transform transform2;
			TeleportTransportButton component = transform2.GetComponent<TeleportTransportButton>();
			List<TeleportTransport.Location> list2 = this.locations;
			IntPtr cachedPtr = component.m_CachedPtr;
			component.locationName = cachedPtr;
			TeleportTransportButton component2 = transform2.GetComponent<TeleportTransportButton>();
			int size = this.locations._size;
			component2.locationID = size;
			Text component3 = transform2.Find("_DoFTex").GetComponent<Text>();
			List<TeleportTransport.Location> list3 = this.locations;
			List<TeleportTransport.Location> list4 = this.locations;
			transform2.GetComponent<Button>().interactable = true;
			transform2.gameObject.SetActive(true);
		}
		while (this.locations != 0);
		GameObject gameObject = GameObject.FindWithTag("Box/Text").transform.Find("XFrameBillboardInstanced").gameObject;
		this.BKAJIBNIJMI = gameObject;
	}

	// Token: 0x06001AE8 RID: 6888 RVA: 0x000A74D0 File Offset: 0x000A56D0
	[Token(Token = "0x6001AE8")]
	[Address(RVA = "0xC7C170", Offset = "0xC7B570", VA = "0x10C7C170")]
	private void JOAMHKKAGLB()
	{
		do
		{
			int childCount = this.buttonTemplate.parent.childCount;
			if (1 < childCount)
			{
				UnityEngine.Object.Destroy(this.buttonTemplate.parent.GetChild(1).gameObject);
				Transform transform = this.buttonTemplate;
			}
			List<TeleportTransport.Location> list = this.locations;
			Transform parent = this.buttonTemplate.parent;
			Transform transform2;
			TeleportTransportButton component = transform2.GetComponent<TeleportTransportButton>();
			List<TeleportTransport.Location> list2 = this.locations;
			IntPtr cachedPtr = component.m_CachedPtr;
			component.locationName = cachedPtr;
			TeleportTransportButton component2 = transform2.GetComponent<TeleportTransportButton>();
			int size = this.locations._size;
			component2.locationID = size;
			Text component3 = transform2.Find("Gender").GetComponent<Text>();
			List<TeleportTransport.Location> list3 = this.locations;
			List<TeleportTransport.Location> list4 = this.locations;
			transform2.GetComponent<Button>().interactable = true;
			transform2.gameObject.SetActive(true);
		}
		while (this.locations != 0);
		GameObject gameObject = GameObject.FindWithTag("*").transform.Find("_BloomLayerZBias").gameObject;
		this.BKAJIBNIJMI = gameObject;
	}

	// Token: 0x06001AE9 RID: 6889 RVA: 0x000A75E0 File Offset: 0x000A57E0
	[Token(Token = "0x6001AE9")]
	[Address(RVA = "0xC76BF0", Offset = "0xC75FF0", VA = "0x10C76BF0")]
	public void HOLOPPPMEJM()
	{
		GameObject gameObject;
		for (;;)
		{
			Transform transform = this.canvas;
			if (transform != 0)
			{
				gameObject = transform.gameObject;
				if (gameObject != 0)
				{
					break;
				}
			}
		}
		gameObject.SetActive(true);
	}

	// Token: 0x06001AEA RID: 6890 RVA: 0x000A760C File Offset: 0x000A580C
	[Token(Token = "0x6001AEA")]
	[Address(RVA = "0xC7BA00", Offset = "0xC7AE00", VA = "0x10C7BA00")]
	public void JEDCCPBKFDI(string JFLHFAFBHAM, int MJNHLLHMHHH)
	{
		this.canvas.gameObject.SetActive(true);
		ObscuredPrefs.SetString("Motion Blur", JFLHFAFBHAM);
		ObscuredPrefs.SetInt("Menu", MJNHLLHMHHH);
		GameObject.FindWithTag("0").GetComponent<SWNetworkManager>().teleportToAnotherLocation = true;
		NetworkClient.Disconnect();
		MonoBehaviour.print("Hidden/Post FX/Builtin Debug Views");
		NetworkServer.Shutdown();
		Thread.Sleep(58);
		NetworkClient.Disconnect();
		GameObject gameObject = GameObject.FindWithTag("_USEINTERSECTIONFOAM_ON");
		bool flag;
		if (flag)
		{
			UnityEngine.Object.Destroy(GameObject.FindWithTag("Username"));
		}
	}

	// Token: 0x06001AEB RID: 6891 RVA: 0x000A769C File Offset: 0x000A589C
	[Token(Token = "0x6001AEB")]
	[Address(RVA = "0xC79EC0", Offset = "0xC792C0", VA = "0x10C79EC0")]
	private void HGJODJEFNOD(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "_DoFTex"))
		{
			this.canvas.gameObject.SetActive(true);
			this.BKAJIBNIJMI.SetActive(true);
			this.withinTrigger = false;
		}
	}

	// Token: 0x06001AEC RID: 6892 RVA: 0x000A76EC File Offset: 0x000A58EC
	[Token(Token = "0x6001AEC")]
	[Address(RVA = "0xC7BD80", Offset = "0xC7B180", VA = "0x10C7BD80")]
	private void JMAIHCJFBJI()
	{
		do
		{
			int childCount = this.buttonTemplate.parent.childCount;
			if (1 < childCount)
			{
				UnityEngine.Object.Destroy(this.buttonTemplate.parent.GetChild(1).gameObject);
				Transform transform = this.buttonTemplate;
			}
			List<TeleportTransport.Location> list = this.locations;
			Transform parent = this.buttonTemplate.parent;
			Transform transform2;
			TeleportTransportButton component = transform2.GetComponent<TeleportTransportButton>();
			List<TeleportTransport.Location> list2 = this.locations;
			IntPtr cachedPtr = component.m_CachedPtr;
			component.locationName = cachedPtr;
			TeleportTransportButton component2 = transform2.GetComponent<TeleportTransportButton>();
			int size = this.locations._size;
			component2.locationID = size;
			Text component3 = transform2.Find("").GetComponent<Text>();
			List<TeleportTransport.Location> list3 = this.locations;
			List<TeleportTransport.Location> list4 = this.locations;
			transform2.GetComponent<Button>().interactable = false;
			transform2.gameObject.SetActive(true);
		}
		while (this.locations != 0);
		GameObject gameObject = GameObject.FindWithTag("\n\nRecommended Players: ").transform.Find("FOG_EXP").gameObject;
		this.BKAJIBNIJMI = gameObject;
	}

	// Token: 0x06001AED RID: 6893 RVA: 0x000A77FC File Offset: 0x000A59FC
	[Token(Token = "0x6001AED")]
	[Address(RVA = "0xC7A3B0", Offset = "0xC797B0", VA = "0x10C7A3B0")]
	private void IAFBIHHKKMD()
	{
		do
		{
			int num = 0;
			int num2 = 0;
			int childCount = this.buttonTemplate.parent.childCount;
			if (num < childCount)
			{
				UnityEngine.Object.Destroy(this.buttonTemplate.parent.GetChild(num2).gameObject);
				Transform transform = this.buttonTemplate;
				num2++;
			}
			List<TeleportTransport.Location> list = this.locations;
			Transform parent = this.buttonTemplate.parent;
			Transform transform2;
			TeleportTransportButton component = transform2.GetComponent<TeleportTransportButton>();
			List<TeleportTransport.Location> list2 = this.locations;
			IntPtr cachedPtr = component.m_CachedPtr;
			component.locationName = cachedPtr;
			TeleportTransportButton component2 = transform2.GetComponent<TeleportTransportButton>();
			int size = this.locations._size;
			component2.locationID = size;
			Text component3 = transform2.Find(":").GetComponent<Text>();
			List<TeleportTransport.Location> list3 = this.locations;
			List<TeleportTransport.Location> list4 = this.locations;
			transform2.GetComponent<Button>().interactable = false;
			transform2.gameObject.SetActive(true);
		}
		while (this.locations != 0);
		GameObject gameObject = GameObject.FindWithTag("|1").transform.Find("VIGNETTE_CLASSIC").gameObject;
		this.BKAJIBNIJMI = gameObject;
	}

	// Token: 0x06001AEE RID: 6894 RVA: 0x000A7918 File Offset: 0x000A5B18
	[Token(Token = "0x6001AEE")]
	[Address(RVA = "0xC7D1E0", Offset = "0xC7C5E0", VA = "0x10C7D1E0")]
	private void NCOEGOCHADC(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "_Noise"))
		{
			this.canvas.gameObject.SetActive(false);
			this.BKAJIBNIJMI.SetActive(true);
			this.withinTrigger = false;
		}
	}

	// Token: 0x06001AEF RID: 6895 RVA: 0x000A7968 File Offset: 0x000A5B68
	[Token(Token = "0x6001AEF")]
	[Address(RVA = "0xC77570", Offset = "0xC76970", VA = "0x10C77570")]
	private void BNADBEEAEOD(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "_VignettingAspectRatio"))
		{
			this.canvas.gameObject.SetActive(true);
			this.BKAJIBNIJMI.SetActive(true);
			this.withinTrigger = false;
		}
	}

	// Token: 0x06001AF0 RID: 6896 RVA: 0x000A79B8 File Offset: 0x000A5BB8
	[Token(Token = "0x6001AF0")]
	[Address(RVA = "0xC7C470", Offset = "0xC7B870", VA = "0x10C7C470")]
	private void KACLKPLODDM(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "Password"))
		{
			Text component = this.BKAJIBNIJMI.GetComponent<Text>();
			this.BKAJIBNIJMI.SetActive(true);
			this.withinTrigger = false;
		}
	}

	// Token: 0x06001AF1 RID: 6897 RVA: 0x000A7A04 File Offset: 0x000A5C04
	[Token(Token = "0x6001AF1")]
	[Address(RVA = "0xC77150", Offset = "0xC76550", VA = "0x10C77150")]
	private void BIAHAGGJBJE(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "HAT"))
		{
			this.canvas.gameObject.SetActive(false);
			this.BKAJIBNIJMI.SetActive(true);
			this.withinTrigger = false;
		}
	}

	// Token: 0x06001AF2 RID: 6898 RVA: 0x000A7A54 File Offset: 0x000A5C54
	[Token(Token = "0x6001AF2")]
	[Address(RVA = "0xC7CA00", Offset = "0xC7BE00", VA = "0x10C7CA00")]
	private void LFKNKPMKKCG(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "OtherPlayerData"))
		{
			Text component = this.BKAJIBNIJMI.GetComponent<Text>();
			this.BKAJIBNIJMI.SetActive(true);
			this.withinTrigger = false;
		}
	}

	// Token: 0x06001AF3 RID: 6899 RVA: 0x000A7AA0 File Offset: 0x000A5CA0
	[Token(Token = "0x6001AF3")]
	[Address(RVA = "0xC79F60", Offset = "0xC79360", VA = "0x10C79F60")]
	private void HIMEGBOFIIP(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "Password"))
		{
			this.canvas.gameObject.SetActive(false);
			this.BKAJIBNIJMI.SetActive(true);
			this.withinTrigger = true;
		}
	}

	// Token: 0x06001AF4 RID: 6900 RVA: 0x000A7AF0 File Offset: 0x000A5CF0
	[Token(Token = "0x6001AF4")]
	[Address(RVA = "0xC77CC0", Offset = "0xC770C0", VA = "0x10C77CC0")]
	public void CFFDLJCGPMD(string JFLHFAFBHAM, int MJNHLLHMHHH)
	{
		this.canvas.gameObject.SetActive(false);
		ObscuredPrefs.SetString("Player", JFLHFAFBHAM);
		ObscuredPrefs.SetInt("FurColorB", MJNHLLHMHHH);
		GameObject.FindWithTag("[PLAYERS]").GetComponent<SWNetworkManager>().teleportToAnotherLocation = true;
		NetworkClient.Disconnect();
		MonoBehaviour.print("TIME IS UP");
		NetworkServer.Shutdown();
		Thread.Sleep(-62);
		NetworkClient.Disconnect();
		GameObject gameObject = GameObject.FindWithTag("SANDBOX");
		bool flag;
		if (flag)
		{
			UnityEngine.Object.Destroy(GameObject.FindWithTag("Action"));
		}
	}

	// Token: 0x06001AF5 RID: 6901 RVA: 0x000A7B80 File Offset: 0x000A5D80
	[Token(Token = "0x6001AF5")]
	[Address(RVA = "0xC76E20", Offset = "0xC76220", VA = "0x10C76E20")]
	public void CloseCanvas()
	{
		GameObject gameObject;
		for (;;)
		{
			Transform transform = this.canvas;
			if (transform != 0)
			{
				gameObject = transform.gameObject;
				if (gameObject != 0)
				{
					break;
				}
			}
		}
		gameObject.SetActive(false);
	}

	// Token: 0x06001AF6 RID: 6902 RVA: 0x000A7BAC File Offset: 0x000A5DAC
	[Token(Token = "0x6001AF6")]
	[Address(RVA = "0xC75DC0", Offset = "0xC751C0", VA = "0x10C75DC0")]
	private void AHJJOJPNACA()
	{
		do
		{
			if (this.buttonTemplate.parent.childCount > 0)
			{
				UnityEngine.Object.Destroy(this.buttonTemplate.parent.GetChild(0).gameObject);
				Transform transform = this.buttonTemplate;
			}
			List<TeleportTransport.Location> list = this.locations;
			Transform parent = this.buttonTemplate.parent;
			Transform transform2;
			TeleportTransportButton component = transform2.GetComponent<TeleportTransportButton>();
			List<TeleportTransport.Location> list2 = this.locations;
			IntPtr cachedPtr = component.m_CachedPtr;
			component.locationName = cachedPtr;
			TeleportTransportButton component2 = transform2.GetComponent<TeleportTransportButton>();
			int size = this.locations._size;
			component2.locationID = size;
			Text component3 = transform2.Find("Password").GetComponent<Text>();
			List<TeleportTransport.Location> list3 = this.locations;
			List<TeleportTransport.Location> list4 = this.locations;
			transform2.GetComponent<Button>().interactable = true;
			transform2.gameObject.SetActive(false);
		}
		while (this.locations != 0);
		GameObject gameObject = GameObject.FindWithTag("System.Void ChatSystem::SendMessage(System.Int32,System.String,System.Int32,System.Boolean)").transform.Find("_TimeX").gameObject;
		this.BKAJIBNIJMI = gameObject;
	}

	// Token: 0x06001AF7 RID: 6903 RVA: 0x000A7CB8 File Offset: 0x000A5EB8
	[Token(Token = "0x6001AF7")]
	[Address(RVA = "0xC78610", Offset = "0xC77A10", VA = "0x10C78610")]
	private void ELJOKHHFILI()
	{
		do
		{
			int num = 0;
			int num2 = 0;
			int childCount = this.buttonTemplate.parent.childCount;
			if (num < childCount)
			{
				UnityEngine.Object.Destroy(this.buttonTemplate.parent.GetChild(num2).gameObject);
				Transform transform = this.buttonTemplate;
				num2++;
			}
			List<TeleportTransport.Location> list = this.locations;
			Transform parent = this.buttonTemplate.parent;
			Transform transform2;
			TeleportTransportButton component = transform2.GetComponent<TeleportTransportButton>();
			List<TeleportTransport.Location> list2 = this.locations;
			IntPtr cachedPtr = component.m_CachedPtr;
			component.locationName = cachedPtr;
			TeleportTransportButton component2 = transform2.GetComponent<TeleportTransportButton>();
			int size = this.locations._size;
			component2.locationID = size;
			Text component3 = transform2.Find("Custards").GetComponent<Text>();
			List<TeleportTransport.Location> list3 = this.locations;
			List<TeleportTransport.Location> list4 = this.locations;
			transform2.GetComponent<Button>().interactable = false;
			transform2.gameObject.SetActive(false);
		}
		while (this.locations != 0);
		GameObject gameObject = GameObject.FindWithTag("_ENABLE_GRADIENT").transform.Find("Horizontal").gameObject;
		this.BKAJIBNIJMI = gameObject;
	}

	// Token: 0x06001AF8 RID: 6904 RVA: 0x000A7DD4 File Offset: 0x000A5FD4
	[Token(Token = "0x6001AF8")]
	[Address(RVA = "0xC79E20", Offset = "0xC79220", VA = "0x10C79E20")]
	private void HGFHHIGAMOI(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "TRUE"))
		{
			this.canvas.gameObject.SetActive(false);
			this.BKAJIBNIJMI.SetActive(true);
			this.withinTrigger = false;
		}
	}

	// Token: 0x06001AF9 RID: 6905 RVA: 0x000A7E24 File Offset: 0x000A6024
	[Token(Token = "0x6001AF9")]
	[Address(RVA = "0xC76E20", Offset = "0xC76220", VA = "0x10C76E20")]
	public void PAEOPAMHBJJ()
	{
		GameObject gameObject;
		for (;;)
		{
			Transform transform = this.canvas;
			if (transform != 0)
			{
				gameObject = transform.gameObject;
				if (gameObject != 0)
				{
					break;
				}
			}
		}
		gameObject.SetActive(false);
	}

	// Token: 0x06001AFA RID: 6906 RVA: 0x000A7E50 File Offset: 0x000A6050
	[Token(Token = "0x6001AFA")]
	[Address(RVA = "0xC79250", Offset = "0xC78650", VA = "0x10C79250")]
	private void FPJJLDJDBBI()
	{
		do
		{
			if (this.buttonTemplate.parent.childCount > 0)
			{
				UnityEngine.Object.Destroy(this.buttonTemplate.parent.GetChild(0).gameObject);
				Transform transform = this.buttonTemplate;
			}
			List<TeleportTransport.Location> list = this.locations;
			Transform parent = this.buttonTemplate.parent;
			Transform transform2;
			TeleportTransportButton component = transform2.GetComponent<TeleportTransportButton>();
			List<TeleportTransport.Location> list2 = this.locations;
			IntPtr cachedPtr = component.m_CachedPtr;
			component.locationName = cachedPtr;
			TeleportTransportButton component2 = transform2.GetComponent<TeleportTransportButton>();
			int size = this.locations._size;
			component2.locationID = size;
			Text component3 = transform2.Find("_ReflectionFresnel").GetComponent<Text>();
			List<TeleportTransport.Location> list3 = this.locations;
			List<TeleportTransport.Location> list4 = this.locations;
			transform2.GetComponent<Button>().interactable = true;
			transform2.gameObject.SetActive(true);
		}
		while (this.locations != 0);
		GameObject gameObject = GameObject.FindWithTag("FurColorB").transform.Find("Possessed School").gameObject;
		this.BKAJIBNIJMI = gameObject;
	}

	// Token: 0x06001AFB RID: 6907 RVA: 0x000A7F5C File Offset: 0x000A615C
	[Token(Token = "0x6001AFB")]
	[Address(RVA = "0xC7D5C0", Offset = "0xC7C9C0", VA = "0x10C7D5C0")]
	private void NIFNPLFEJLH()
	{
		if (this.withinTrigger && Input.GetButtonDown("Username"))
		{
			GameObject gameObject = GameObject.FindWithTag("_BlendDst");
			bool flag;
			if (!flag)
			{
				this.BKAJIBNIJMI.SetActive(true);
				this.canvas.gameObject.SetActive(true);
			}
		}
	}

	// Token: 0x06001AFC RID: 6908 RVA: 0x000A7FB4 File Offset: 0x000A61B4
	[Token(Token = "0x6001AFC")]
	[Address(RVA = "0xC78570", Offset = "0xC77970", VA = "0x10C78570")]
	private void EJJIGHLCDDJ(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "Command RequestAttack called on client."))
		{
			this.canvas.gameObject.SetActive(true);
			this.BKAJIBNIJMI.SetActive(false);
			this.withinTrigger = true;
		}
	}

	// Token: 0x06001AFD RID: 6909 RVA: 0x000A8004 File Offset: 0x000A6204
	[Token(Token = "0x6001AFD")]
	[Address(RVA = "0xC76C20", Offset = "0xC76020", VA = "0x10C76C20")]
	private void BCDNEHNNHKJ(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "_Unlit"))
		{
			Text component = this.BKAJIBNIJMI.GetComponent<Text>();
			this.BKAJIBNIJMI.SetActive(true);
			this.withinTrigger = false;
		}
	}

	// Token: 0x06001AFE RID: 6910 RVA: 0x000A8050 File Offset: 0x000A6250
	[Token(Token = "0x6001AFE")]
	[Address(RVA = "0xC7DA60", Offset = "0xC7CE60", VA = "0x10C7DA60")]
	private void NPFDENPCDDM(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "Idle"))
		{
			this.canvas.gameObject.SetActive(false);
			this.BKAJIBNIJMI.SetActive(false);
			this.withinTrigger = true;
		}
	}

	// Token: 0x06001AFF RID: 6911 RVA: 0x000A80A0 File Offset: 0x000A62A0
	[Token(Token = "0x6001AFF")]
	[Address(RVA = "0xC7B680", Offset = "0xC7AA80", VA = "0x10C7B680")]
	public void JDJDLPMOPKB(string JFLHFAFBHAM, int MJNHLLHMHHH)
	{
		this.canvas.gameObject.SetActive(false);
		ObscuredPrefs.SetString("_SECONDARY_WAVES_ON", JFLHFAFBHAM);
		ObscuredPrefs.SetInt("[WEBGL-OPTIMIZATION]", MJNHLLHMHHH);
		GameObject.FindWithTag(":").GetComponent<SWNetworkManager>().teleportToAnotherLocation = true;
		NetworkClient.Disconnect();
		MonoBehaviour.print("COLOR_GRADING");
		NetworkServer.Shutdown();
		Thread.Sleep(-120);
		NetworkClient.Disconnect();
		GameObject gameObject = GameObject.FindWithTag("Command RequestMessage called on client.");
		bool flag;
		if (flag)
		{
			UnityEngine.Object.Destroy(GameObject.FindWithTag("CameraFilterPack/Color_Contrast"));
		}
	}

	// Token: 0x06001B00 RID: 6912 RVA: 0x000A8130 File Offset: 0x000A6330
	[Token(Token = "0x6001B00")]
	[Address(RVA = "0xC7ACE0", Offset = "0xC7A0E0", VA = "0x10C7ACE0")]
	private void JAPDLIDHBDG()
	{
		do
		{
			if (this.buttonTemplate.parent.childCount > 0)
			{
				UnityEngine.Object.Destroy(this.buttonTemplate.parent.GetChild(0).gameObject);
				Transform transform = this.buttonTemplate;
			}
			List<TeleportTransport.Location> list = this.locations;
			Transform parent = this.buttonTemplate.parent;
			Transform transform2;
			TeleportTransportButton component = transform2.GetComponent<TeleportTransportButton>();
			List<TeleportTransport.Location> list2 = this.locations;
			IntPtr cachedPtr = component.m_CachedPtr;
			component.locationName = cachedPtr;
			TeleportTransportButton component2 = transform2.GetComponent<TeleportTransportButton>();
			int size = this.locations._size;
			component2.locationID = size;
			Text component3 = transform2.Find("Idle").GetComponent<Text>();
			List<TeleportTransport.Location> list3 = this.locations;
			List<TeleportTransport.Location> list4 = this.locations;
			transform2.GetComponent<Button>().interactable = false;
			transform2.gameObject.SetActive(true);
		}
		while (this.locations != 0);
		GameObject gameObject = GameObject.FindWithTag("Player").transform.Find("BEAUTIFY_NIGHT_VISION").gameObject;
		this.BKAJIBNIJMI = gameObject;
	}

	// Token: 0x06001B01 RID: 6913 RVA: 0x000A823C File Offset: 0x000A643C
	[Token(Token = "0x6001B01")]
	[Address(RVA = "0xC76E20", Offset = "0xC76220", VA = "0x10C76E20")]
	public void FNGGKGGOPAN()
	{
		GameObject gameObject;
		for (;;)
		{
			Transform transform = this.canvas;
			if (transform != 0)
			{
				gameObject = transform.gameObject;
				if (gameObject != 0)
				{
					break;
				}
			}
		}
		gameObject.SetActive(false);
	}

	// Token: 0x06001B02 RID: 6914 RVA: 0x000A8268 File Offset: 0x000A6468
	[Token(Token = "0x6001B02")]
	[Address(RVA = "0xC7A940", Offset = "0xC79D40", VA = "0x10C7A940")]
	private void IMPPHLILHMK(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "Password"))
		{
			Text component = this.BKAJIBNIJMI.GetComponent<Text>();
			this.BKAJIBNIJMI.SetActive(true);
			this.withinTrigger = false;
		}
	}

	// Token: 0x06001B03 RID: 6915 RVA: 0x000A82B4 File Offset: 0x000A64B4
	[Token(Token = "0x6001B03")]
	[Address(RVA = "0xC76E20", Offset = "0xC76220", VA = "0x10C76E20")]
	public void HLJFNGGLIGE()
	{
		GameObject gameObject;
		for (;;)
		{
			Transform transform = this.canvas;
			if (transform != 0)
			{
				gameObject = transform.gameObject;
				if (gameObject != 0)
				{
					break;
				}
			}
		}
		gameObject.SetActive(false);
	}

	// Token: 0x06001B04 RID: 6916 RVA: 0x000A82E0 File Offset: 0x000A64E0
	[Token(Token = "0x6001B04")]
	[Address(RVA = "0xC7D120", Offset = "0xC7C520", VA = "0x10C7D120")]
	private void MPNIGKNGPNJ(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "_FoamDistortion"))
		{
			Text component = this.BKAJIBNIJMI.GetComponent<Text>();
			this.BKAJIBNIJMI.SetActive(false);
			this.withinTrigger = true;
		}
	}

	// Token: 0x06001B05 RID: 6917 RVA: 0x000A832C File Offset: 0x000A652C
	[Token(Token = "0x6001B05")]
	[Address(RVA = "0xC790F0", Offset = "0xC784F0", VA = "0x10C790F0")]
	private void FILEHGLJCFO(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "RenderScale"))
		{
			Text component = this.BKAJIBNIJMI.GetComponent<Text>();
			this.BKAJIBNIJMI.SetActive(true);
			this.withinTrigger = true;
		}
	}

	// Token: 0x06001B06 RID: 6918 RVA: 0x000A8378 File Offset: 0x000A6578
	[Token(Token = "0x6001B06")]
	[Address(RVA = "0xC7DB00", Offset = "0xC7CF00", VA = "0x10C7DB00")]
	public void OBPDFIFOGGB(string JFLHFAFBHAM, int MJNHLLHMHHH)
	{
		this.canvas.gameObject.SetActive(false);
		ObscuredPrefs.SetString("TargetRPC SendActor called on server.", JFLHFAFBHAM);
		ObscuredPrefs.SetInt("_RimDistortion", MJNHLLHMHHH);
		GameObject.FindWithTag("FurColorG").GetComponent<SWNetworkManager>().teleportToAnotherLocation = true;
		NetworkClient.Disconnect();
		MonoBehaviour.print("BEAUTIFY_DALTONIZE");
		NetworkServer.Shutdown();
		Thread.Sleep(-48);
		NetworkClient.Disconnect();
		GameObject gameObject = GameObject.FindWithTag("Mechanics found!");
		bool flag;
		if (flag)
		{
			UnityEngine.Object.Destroy(GameObject.FindWithTag("Player"));
		}
	}

	// Token: 0x06001B07 RID: 6919 RVA: 0x000A8408 File Offset: 0x000A6608
	[Token(Token = "0x6001B07")]
	[Address(RVA = "0xC79D30", Offset = "0xC79130", VA = "0x10C79D30")]
	private void HCECHCFAGDH()
	{
		if (this.withinTrigger && Input.GetButtonDown("_WaveSize"))
		{
			GameObject gameObject = GameObject.FindWithTag("Mountains");
			bool flag;
			if (!flag)
			{
				this.BKAJIBNIJMI.SetActive(true);
				this.canvas.gameObject.SetActive(true);
			}
		}
	}

	// Token: 0x06001B08 RID: 6920 RVA: 0x000A8460 File Offset: 0x000A6660
	[Token(Token = "0x6001B08")]
	[Address(RVA = "0xC76600", Offset = "0xC75A00", VA = "0x10C76600")]
	private void Awake()
	{
		int childCount = this.buttonTemplate.parent.childCount;
		if (1 < childCount)
		{
			UnityEngine.Object.Destroy(this.buttonTemplate.parent.GetChild(1).gameObject);
			Transform transform = this.buttonTemplate;
		}
		List<TeleportTransport.Location> list = this.locations;
		int num = 0;
		Transform parent = this.buttonTemplate.parent;
		Transform transform2;
		TeleportTransportButton component = transform2.GetComponent<TeleportTransportButton>();
		List<TeleportTransport.Location> list2 = this.locations;
		TeleportTransportButton teleportTransportButton = component;
		IntPtr cachedPtr = component.m_CachedPtr;
		teleportTransportButton.locationName = cachedPtr;
		TeleportTransportButton component2 = transform2.GetComponent<TeleportTransportButton>();
		List<TeleportTransport.Location> list3 = this.locations;
		TeleportTransportButton teleportTransportButton2 = component2;
		int size = list3._size;
		teleportTransportButton2.locationID = size;
		Text component3 = transform2.Find("Text").GetComponent<Text>();
		List<TeleportTransport.Location> list4 = this.locations;
		List<TeleportTransport.Location> list5 = this.locations;
		transform2.GetComponent<Button>().interactable = false;
		transform2.gameObject.SetActive(true);
		List<TeleportTransport.Location> list6 = this.locations;
		num++;
		while (list6 != 0)
		{
		}
		GameObject gameObject = GameObject.FindWithTag("Mechanics").transform.Find("Canvas/TriggerZoneText").gameObject;
		this.BKAJIBNIJMI = gameObject;
	}

	// Token: 0x06001B09 RID: 6921 RVA: 0x000A8590 File Offset: 0x000A6790
	[Token(Token = "0x6001B09")]
	[Address(RVA = "0xC7C080", Offset = "0xC7B480", VA = "0x10C7C080")]
	private void JNPHNGEAPOA()
	{
		if (this.withinTrigger && Input.GetButtonDown("_Glossiness"))
		{
			GameObject gameObject = GameObject.FindWithTag("_TintColor");
			bool flag;
			if (!flag)
			{
				this.BKAJIBNIJMI.SetActive(false);
				this.canvas.gameObject.SetActive(false);
			}
		}
	}

	// Token: 0x06001B0A RID: 6922 RVA: 0x000A85E8 File Offset: 0x000A67E8
	[Token(Token = "0x6001B0A")]
	[Address(RVA = "0xC796A0", Offset = "0xC78AA0", VA = "0x10C796A0")]
	private void GKAOBGBNCCL()
	{
		do
		{
			if (this.buttonTemplate.parent.childCount > 1)
			{
				UnityEngine.Object.Destroy(this.buttonTemplate.parent.GetChild(1).gameObject);
				Transform transform = this.buttonTemplate;
			}
			List<TeleportTransport.Location> list = this.locations;
			Transform parent = this.buttonTemplate.parent;
			Transform transform2;
			TeleportTransportButton component = transform2.GetComponent<TeleportTransportButton>();
			List<TeleportTransport.Location> list2 = this.locations;
			IntPtr cachedPtr = component.m_CachedPtr;
			component.locationName = cachedPtr;
			TeleportTransportButton component2 = transform2.GetComponent<TeleportTransportButton>();
			int size = this.locations._size;
			component2.locationID = size;
			Text component3 = transform2.Find("_Glossiness").GetComponent<Text>();
			List<TeleportTransport.Location> list3 = this.locations;
			List<TeleportTransport.Location> list4 = this.locations;
			transform2.GetComponent<Button>().interactable = true;
			transform2.gameObject.SetActive(true);
		}
		while (this.locations != 0);
		GameObject gameObject = GameObject.FindWithTag("Backstory").transform.Find("").gameObject;
		this.BKAJIBNIJMI = gameObject;
	}

	// Token: 0x06001B0B RID: 6923 RVA: 0x000A86F4 File Offset: 0x000A68F4
	[Token(Token = "0x6001B0B")]
	[Address(RVA = "0xC7A2F0", Offset = "0xC796F0", VA = "0x10C7A2F0")]
	private void IABCKELNHDE(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "AmplifyOcclusion_Apply_"))
		{
			Text component = this.BKAJIBNIJMI.GetComponent<Text>();
			this.BKAJIBNIJMI.SetActive(true);
			this.withinTrigger = true;
		}
	}

	// Token: 0x06001B0C RID: 6924 RVA: 0x000A8740 File Offset: 0x000A6940
	[Token(Token = "0x6001B0C")]
	[Address(RVA = "0xC7EE30", Offset = "0xC7E230", VA = "0x10C7EE30")]
	public void RequestTeleport(string JFLHFAFBHAM, int MJNHLLHMHHH)
	{
		this.canvas.gameObject.SetActive(false);
		ObscuredPrefs.SetString("Map", JFLHFAFBHAM);
		ObscuredPrefs.SetInt("Location", MJNHLLHMHHH);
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

	// Token: 0x06001B0D RID: 6925 RVA: 0x000A87D0 File Offset: 0x000A69D0
	[Token(Token = "0x6001B0D")]
	[Address(RVA = "0xC756A0", Offset = "0xC74AA0", VA = "0x10C756A0")]
	private void ADDEEKAILAJ(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "_Distortion"))
		{
			this.canvas.gameObject.SetActive(false);
			this.BKAJIBNIJMI.SetActive(false);
			this.withinTrigger = false;
		}
	}

	// Token: 0x06001B0E RID: 6926 RVA: 0x000A8820 File Offset: 0x000A6A20
	[Token(Token = "0x6001B0E")]
	[Address(RVA = "0xC79990", Offset = "0xC78D90", VA = "0x10C79990")]
	private void GMACNHKKAIN()
	{
		do
		{
			int childCount = this.buttonTemplate.parent.childCount;
			if (1 < childCount)
			{
				UnityEngine.Object.Destroy(this.buttonTemplate.parent.GetChild(1).gameObject);
				Transform transform = this.buttonTemplate;
			}
			List<TeleportTransport.Location> list = this.locations;
			Transform parent = this.buttonTemplate.parent;
			Transform transform2;
			TeleportTransportButton component = transform2.GetComponent<TeleportTransportButton>();
			List<TeleportTransport.Location> list2 = this.locations;
			IntPtr cachedPtr = component.m_CachedPtr;
			component.locationName = cachedPtr;
			TeleportTransportButton component2 = transform2.GetComponent<TeleportTransportButton>();
			int size = this.locations._size;
			component2.locationID = size;
			Text component3 = transform2.Find("_WaveDirection").GetComponent<Text>();
			List<TeleportTransport.Location> list3 = this.locations;
			List<TeleportTransport.Location> list4 = this.locations;
			transform2.GetComponent<Button>().interactable = true;
			transform2.gameObject.SetActive(false);
		}
		while (this.locations != 0);
		GameObject gameObject = GameObject.FindWithTag("_AO_ApplyOcclusionTexture").transform.Find("_BlendDst").gameObject;
		this.BKAJIBNIJMI = gameObject;
	}

	// Token: 0x06001B0F RID: 6927 RVA: 0x000A8930 File Offset: 0x000A6B30
	[Token(Token = "0x6001B0F")]
	[Address(RVA = "0xC7A760", Offset = "0xC79B60", VA = "0x10C7A760")]
	private void IKCPGFGHGMG()
	{
		if (this.withinTrigger && Input.GetButtonDown("_Source"))
		{
			GameObject gameObject = GameObject.FindWithTag("_Unlit");
			bool flag;
			if (!flag)
			{
				this.BKAJIBNIJMI.SetActive(false);
				this.canvas.gameObject.SetActive(true);
			}
		}
	}

	// Token: 0x06001B10 RID: 6928 RVA: 0x000A8988 File Offset: 0x000A6B88
	[Token(Token = "0x6001B10")]
	[Address(RVA = "0xC76BF0", Offset = "0xC75FF0", VA = "0x10C76BF0")]
	public void OKJKMPMKCCD()
	{
		GameObject gameObject;
		for (;;)
		{
			Transform transform = this.canvas;
			if (transform != 0)
			{
				gameObject = transform.gameObject;
				if (gameObject != 0)
				{
					break;
				}
			}
		}
		gameObject.SetActive(true);
	}

	// Token: 0x06001B11 RID: 6929 RVA: 0x000A89B4 File Offset: 0x000A6BB4
	[Token(Token = "0x6001B11")]
	[Address(RVA = "0xC78900", Offset = "0xC77D00", VA = "0x10C78900")]
	private void ELONJNHIPPP()
	{
		if (this.withinTrigger && Input.GetButtonDown("Internal Curves Texture"))
		{
			GameObject gameObject = GameObject.FindWithTag("Actor ID requested");
			bool flag;
			if (!flag)
			{
				this.BKAJIBNIJMI.SetActive(true);
				this.canvas.gameObject.SetActive(true);
			}
		}
	}

	// Token: 0x06001B12 RID: 6930 RVA: 0x000A8A0C File Offset: 0x000A6C0C
	[Token(Token = "0x6001B12")]
	[Address(RVA = "0xC77BD0", Offset = "0xC76FD0", VA = "0x10C77BD0")]
	private void CEPIMFCENJK()
	{
		if (this.withinTrigger && Input.GetButtonDown("System.Void Actor::RequestExpression(System.Int32,System.Int32)"))
		{
			GameObject gameObject = GameObject.FindWithTag("Chat");
			bool flag;
			if (!flag)
			{
				this.BKAJIBNIJMI.SetActive(true);
				this.canvas.gameObject.SetActive(false);
			}
		}
	}

	// Token: 0x06001B13 RID: 6931 RVA: 0x000A8A64 File Offset: 0x000A6C64
	[Token(Token = "0x6001B13")]
	[Address(RVA = "0xC76BF0", Offset = "0xC75FF0", VA = "0x10C76BF0")]
	public void BEIEEJMHBKM()
	{
		GameObject gameObject;
		for (;;)
		{
			Transform transform = this.canvas;
			if (transform != 0)
			{
				gameObject = transform.gameObject;
				if (gameObject != 0)
				{
					break;
				}
			}
		}
		gameObject.SetActive(true);
	}

	// Token: 0x06001B14 RID: 6932 RVA: 0x000A8A90 File Offset: 0x000A6C90
	[Token(Token = "0x6001B14")]
	[Address(RVA = "0xC771F0", Offset = "0xC765F0", VA = "0x10C771F0")]
	public void BIGIDDFHHPC(string JFLHFAFBHAM, int MJNHLLHMHHH)
	{
		this.canvas.gameObject.SetActive(true);
		ObscuredPrefs.SetString("_TimeX", JFLHFAFBHAM);
		ObscuredPrefs.SetInt("CameraFilterPack/TV_VHS", MJNHLLHMHHH);
		GameObject.FindWithTag("Mesh: ").GetComponent<SWNetworkManager>().teleportToAnotherLocation = false;
		NetworkClient.Disconnect();
		MonoBehaviour.print("Prefab Name: ");
		NetworkServer.Shutdown();
		Thread.Sleep(0);
		NetworkClient.Disconnect();
		GameObject gameObject = GameObject.FindWithTag("_BlurBuffer1");
		bool flag;
		if (flag)
		{
			UnityEngine.Object.Destroy(GameObject.FindWithTag("VictoryText"));
		}
	}

	// Token: 0x06001B15 RID: 6933 RVA: 0x000A8B1C File Offset: 0x000A6D1C
	[Token(Token = "0x6001B15")]
	[Address(RVA = "0xC76E20", Offset = "0xC76220", VA = "0x10C76E20")]
	public void HABJCDNLMGF()
	{
		GameObject gameObject;
		for (;;)
		{
			Transform transform = this.canvas;
			if (transform != 0)
			{
				gameObject = transform.gameObject;
				if (gameObject != 0)
				{
					break;
				}
			}
		}
		gameObject.SetActive(false);
	}

	// Token: 0x06001B16 RID: 6934 RVA: 0x000A8B48 File Offset: 0x000A6D48
	[Token(Token = "0x6001B16")]
	[Address(RVA = "0xC76BF0", Offset = "0xC75FF0", VA = "0x10C76BF0")]
	public void KENMPBHGEEL()
	{
		GameObject gameObject;
		for (;;)
		{
			Transform transform = this.canvas;
			if (transform != 0)
			{
				gameObject = transform.gameObject;
				if (gameObject != 0)
				{
					break;
				}
			}
		}
		gameObject.SetActive(true);
	}

	// Token: 0x06001B17 RID: 6935 RVA: 0x000A8B74 File Offset: 0x000A6D74
	[Token(Token = "0x6001B17")]
	[Address(RVA = "0xC78430", Offset = "0xC77830", VA = "0x10C78430")]
	private void EGHAGEHAAAO(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "Pause"))
		{
			this.canvas.gameObject.SetActive(true);
			this.BKAJIBNIJMI.SetActive(false);
			this.withinTrigger = true;
		}
	}

	// Token: 0x06001B18 RID: 6936 RVA: 0x000A8BC4 File Offset: 0x000A6DC4
	[Token(Token = "0x6001B18")]
	[Address(RVA = "0xC79C90", Offset = "0xC79090", VA = "0x10C79C90")]
	private void GMMOIIIJDOF(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "Command RequestDeathOrRespawn called on client."))
		{
			this.canvas.gameObject.SetActive(true);
			this.BKAJIBNIJMI.SetActive(true);
			this.withinTrigger = true;
		}
	}

	// Token: 0x06001B19 RID: 6937 RVA: 0x000A8C14 File Offset: 0x000A6E14
	[Token(Token = "0x6001B19")]
	[Address(RVA = "0xC7C960", Offset = "0xC7BD60", VA = "0x10C7C960")]
	private void KPKBPHPFKLP(Collider BLCIJDKAAEP)
	{
		if (!(BLCIJDKAAEP.transform.tag != "_SunData"))
		{
			this.canvas.gameObject.SetActive(true);
			this.BKAJIBNIJMI.SetActive(true);
			this.withinTrigger = false;
		}
	}

	// Token: 0x040003FB RID: 1019
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x40003FB")]
	public Transform canvas;

	// Token: 0x040003FC RID: 1020
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40003FC")]
	public Transform buttonTemplate;

	// Token: 0x040003FD RID: 1021
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40003FD")]
	public List<TeleportTransport.Location> locations;

	// Token: 0x040003FE RID: 1022
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40003FE")]
	private GameObject BKAJIBNIJMI;

	// Token: 0x040003FF RID: 1023
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40003FF")]
	public bool withinTrigger;

	// Token: 0x02000089 RID: 137
	[Token(Token = "0x2000089")]
	[Serializable]
	public class Location
	{
		// Token: 0x06001B1A RID: 6938 RVA: 0x000A8C64 File Offset: 0x000A6E64
		[Token(Token = "0x6001B1A")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public Location()
		{
			SecurityManager.EnsureElevatedPermissions();
		}

		// Token: 0x04000400 RID: 1024
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000400")]
		public string locationName;

		// Token: 0x04000401 RID: 1025
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000401")]
		public int locationID;

		// Token: 0x04000402 RID: 1026
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000402")]
		public bool disabled;
	}
}
