using System;
using CMF;
using CodeStage.AntiCheat.Storage;
using Cpp2IlInjected;
using Mirror;
using Mirror.RemoteCalls;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000046 RID: 70
[Token(Token = "0x2000046")]
public class PlayerData : NetworkBehaviour
{
	// Token: 0x06000A5C RID: 2652 RVA: 0x00047014 File Offset: 0x00045214
	[Token(Token = "0x6000A5C")]
	[Address(RVA = "0xA4BB90", Offset = "0xA4AF90", VA = "0x10A4BB90")]
	private void DBLBNDIMHFD()
	{
		GameObject gameObject;
		do
		{
			gameObject = GameObject.FindWithTag("_OverlayTex");
		}
		while (gameObject == 0);
		MainMechanics component = gameObject.GetComponent<MainMechanics>();
		this.KNMNPDMKMFF = component;
	}

	// Token: 0x06000A5D RID: 2653 RVA: 0x00047040 File Offset: 0x00045240
	[Token(Token = "0x6000A5D")]
	[Address(RVA = "0xA4EBB0", Offset = "0xA4DFB0", VA = "0x10A4EBB0")]
	public void JDJNJDAPKDG(NetworkConnection GDPPLHOADIF, NetworkIdentity BJHFAPEGOEH, string EIJENNIHPLI, bool HKDLBEKKKJJ)
	{
	}

	// Token: 0x06000A5E RID: 2654 RVA: 0x00047050 File Offset: 0x00045250
	[Token(Token = "0x6000A5E")]
	[Address(RVA = "0xA4EF80", Offset = "0xA4E380", VA = "0x10A4EF80")]
	private void KDDMHKCOJKJ()
	{
		GameObject gameObject;
		do
		{
			gameObject = GameObject.FindWithTag("_ScreenResolution");
		}
		while (gameObject == 0);
		MainMechanics component = gameObject.GetComponent<MainMechanics>();
		this.KNMNPDMKMFF = component;
	}

	// Token: 0x06000A5F RID: 2655 RVA: 0x0004707C File Offset: 0x0004527C
	[Token(Token = "0x6000A5F")]
	[Address(RVA = "0xA4C7A0", Offset = "0xA4BBA0", VA = "0x10A4C7A0")]
	protected static void EGIEMMOLEDM(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		string text = AFFOKNMECNJ.ReadString();
		bool flag = AFFOKNMECNJ.ReadBool();
		Transform transform;
		GameObject gameObject = transform.gameObject;
		NetworkConnectionToClient connectionToClient = EJHILPCIFDP.connectionToClient;
		NetworkServer.Spawn(gameObject, connectionToClient);
		NetworkConnectionToClient connectionToClient2 = EJHILPCIFDP.connectionToClient;
		NetworkIdentity component = gameObject.GetComponent<NetworkIdentity>();
	}

	// Token: 0x06000A60 RID: 2656 RVA: 0x000470D0 File Offset: 0x000452D0
	[Token(Token = "0x6000A60")]
	[Address(RVA = "0xA51070", Offset = "0xA50470", VA = "0x10A51070")]
	protected static void OKBPLHFCEKJ(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		string text = AFFOKNMECNJ.ReadString();
		bool flag = AFFOKNMECNJ.ReadBool();
	}

	// Token: 0x06000A61 RID: 2657 RVA: 0x000470FC File Offset: 0x000452FC
	[Token(Token = "0x6000A61")]
	[Address(RVA = "0xA4EC40", Offset = "0xA4E040", VA = "0x10A4EC40")]
	protected static void JDKMBPFENCI(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		if (NetworkClient.active)
		{
			NetworkConnection <connection>k__BackingField = NetworkClient.<connection>k__BackingField;
			NetworkIdentity networkIdentity = AFFOKNMECNJ.ReadNetworkIdentity();
			string text = AFFOKNMECNJ.ReadString();
			bool flag = AFFOKNMECNJ.ReadBool();
			return;
		}
		Debug.LogError("_RotationMatrix");
	}

	// Token: 0x06000A62 RID: 2658 RVA: 0x00047140 File Offset: 0x00045340
	[Token(Token = "0x6000A62")]
	[Address(RVA = "0xA4EDB0", Offset = "0xA4E1B0", VA = "0x10A4EDB0")]
	public void JMEALGEJOLL(NetworkConnection GDPPLHOADIF, NetworkIdentity BJHFAPEGOEH, string EIJENNIHPLI, bool HKDLBEKKKJJ)
	{
	}

	// Token: 0x06000A63 RID: 2659 RVA: 0x00047150 File Offset: 0x00045350
	[Token(Token = "0x6000A63")]
	[Address(RVA = "0xA50D50", Offset = "0xA50150", VA = "0x10A50D50")]
	private void NPEEIOKAMGJ()
	{
		GameObject gameObject;
		do
		{
			gameObject = GameObject.FindWithTag("AO 2b - Combine");
		}
		while (gameObject == 0);
		MainMechanics component = gameObject.GetComponent<MainMechanics>();
		this.KNMNPDMKMFF = component;
	}

	// Token: 0x06000A64 RID: 2660 RVA: 0x0004717C File Offset: 0x0004537C
	[Token(Token = "0x6000A64")]
	[Address(RVA = "0xA509B0", Offset = "0xA4FDB0", VA = "0x10A509B0")]
	protected static void NEOJAGKJLFI(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		if (NetworkClient.active)
		{
			NetworkIdentity networkIdentity = AFFOKNMECNJ.ReadNetworkIdentity();
			string name = AFFOKNMECNJ.ReadString();
			bool flag = AFFOKNMECNJ.ReadBool();
			if (GameObject.Find(name))
			{
				GameObject.Find(name).GetComponent<ActorParent>().BHHFCLOLCJD(networkIdentity);
				bool flag2;
				if (flag2)
				{
					Actor component = networkIdentity.GetComponent<Actor>();
				}
			}
			return;
		}
		Debug.LogError("CameraFilterPack/Drawing_Manga_Color");
	}

	// Token: 0x06000A65 RID: 2661 RVA: 0x000471E4 File Offset: 0x000453E4
	[Token(Token = "0x6000A65")]
	[Address(RVA = "0xA51600", Offset = "0xA50A00", VA = "0x10A51600")]
	public void POAPHOHEDJF(string EIJENNIHPLI, bool HKDLBEKKKJJ)
	{
	}

	// Token: 0x06000A66 RID: 2662 RVA: 0x000471F4 File Offset: 0x000453F4
	[Token(Token = "0x6000A66")]
	[Address(RVA = "0xA4EE40", Offset = "0xA4E240", VA = "0x10A4EE40")]
	private void JOAMHKKAGLB()
	{
		GameObject gameObject;
		do
		{
			gameObject = GameObject.FindWithTag("HAT");
		}
		while (gameObject == 0);
		MainMechanics component = gameObject.GetComponent<MainMechanics>();
		this.KNMNPDMKMFF = component;
	}

	// Token: 0x06000A67 RID: 2663 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000A67")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void NFKEEDGIFLL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000A68 RID: 2664 RVA: 0x00047220 File Offset: 0x00045420
	[Token(Token = "0x6000A68")]
	[Address(RVA = "0xA4C580", Offset = "0xA4B980", VA = "0x10A4C580")]
	protected void DOHLAOCAHGA(NetworkConnection GDPPLHOADIF, NetworkIdentity BJHFAPEGOEH, string EIJENNIHPLI, bool HKDLBEKKKJJ)
	{
		if (GameObject.Find(EIJENNIHPLI))
		{
			GameObject.Find(EIJENNIHPLI).GetComponent<ActorParent>().BHHFCLOLCJD(BJHFAPEGOEH);
			Actor actor = this.playerActor;
			bool flag;
			if (flag)
			{
				Actor component = BJHFAPEGOEH.GetComponent<Actor>();
				this.playerActor = component;
			}
		}
	}

	// Token: 0x06000A69 RID: 2665 RVA: 0x0004726C File Offset: 0x0004546C
	[Token(Token = "0x6000A69")]
	[Address(RVA = "0xA512F0", Offset = "0xA506F0", VA = "0x10A512F0")]
	protected void PGBGHHHOMLF(string EIJENNIHPLI, bool HKDLBEKKKJJ)
	{
		Transform transform = this.actorPrefab;
		Transform transform2;
		GameObject gameObject = transform2.gameObject;
		NetworkConnectionToClient connectionToClient = base.connectionToClient;
		NetworkServer.Spawn(gameObject, connectionToClient);
		NetworkConnectionToClient connectionToClient2 = base.connectionToClient;
		NetworkIdentity component = gameObject.GetComponent<NetworkIdentity>();
		this.SendActorObject(connectionToClient2, component, EIJENNIHPLI, HKDLBEKKKJJ);
	}

	// Token: 0x06000A6A RID: 2666 RVA: 0x000472B8 File Offset: 0x000454B8
	[Token(Token = "0x6000A6A")]
	[Address(RVA = "0xA4BDA0", Offset = "0xA4B1A0", VA = "0x10A4BDA0")]
	protected static void DKEMDPAFMOH(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		string text = AFFOKNMECNJ.ReadString();
		bool flag = AFFOKNMECNJ.ReadBool();
	}

	// Token: 0x06000A6B RID: 2667 RVA: 0x000472E4 File Offset: 0x000454E4
	[Token(Token = "0x6000A6B")]
	[Address(RVA = "0xA501F0", Offset = "0xA4F5F0", VA = "0x10A501F0")]
	protected static void LODIAJHDJDE(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		string text = AFFOKNMECNJ.ReadString();
		bool flag = AFFOKNMECNJ.ReadBool();
		Transform transform;
		GameObject gameObject = transform.gameObject;
		NetworkConnectionToClient connectionToClient = EJHILPCIFDP.connectionToClient;
		NetworkServer.Spawn(gameObject, connectionToClient);
		NetworkConnectionToClient connectionToClient2 = EJHILPCIFDP.connectionToClient;
		NetworkIdentity component = gameObject.GetComponent<NetworkIdentity>();
	}

	// Token: 0x06000A6C RID: 2668 RVA: 0x00047338 File Offset: 0x00045538
	[Token(Token = "0x6000A6C")]
	[Address(RVA = "0xA4B5B0", Offset = "0xA4A9B0", VA = "0x10A4B5B0")]
	protected static void CBKHJJEAFHL(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		string text = AFFOKNMECNJ.ReadString();
		bool flag = AFFOKNMECNJ.ReadBool();
	}

	// Token: 0x06000A6D RID: 2669 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000A6D")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void CPCBEFAPFEI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000A6E RID: 2670 RVA: 0x00047364 File Offset: 0x00045564
	[Token(Token = "0x6000A6E")]
	[Address(RVA = "0xA51720", Offset = "0xA50B20", VA = "0x10A51720")]
	[TargetRpc]
	public void SendActorObject(NetworkConnection GDPPLHOADIF, NetworkIdentity BJHFAPEGOEH, string EIJENNIHPLI, bool HKDLBEKKKJJ)
	{
	}

	// Token: 0x06000A6F RID: 2671 RVA: 0x00047374 File Offset: 0x00045574
	[Token(Token = "0x6000A6F")]
	[Address(RVA = "0xA4C680", Offset = "0xA4BA80", VA = "0x10A4C680")]
	public void EEMNOBBHHJG(string EIJENNIHPLI, bool HKDLBEKKKJJ)
	{
	}

	// Token: 0x06000A70 RID: 2672 RVA: 0x00047384 File Offset: 0x00045584
	[Token(Token = "0x6000A70")]
	[Address(RVA = "0xA4DE70", Offset = "0xA4D270", VA = "0x10A4DE70")]
	public void HMNKFNGFCNL(string EIJENNIHPLI, bool HKDLBEKKKJJ)
	{
	}

	// Token: 0x06000A71 RID: 2673 RVA: 0x00047394 File Offset: 0x00045594
	[Token(Token = "0x6000A71")]
	[Address(RVA = "0xA50EE0", Offset = "0xA502E0", VA = "0x10A50EE0")]
	public void OGINIOJDFEA(string EIJENNIHPLI, bool HKDLBEKKKJJ)
	{
	}

	// Token: 0x06000A72 RID: 2674 RVA: 0x000473A4 File Offset: 0x000455A4
	[Token(Token = "0x6000A72")]
	[Address(RVA = "0xA4FCD0", Offset = "0xA4F0D0", VA = "0x10A4FCD0")]
	protected void LGAFOFLEPAI(string EIJENNIHPLI, bool HKDLBEKKKJJ)
	{
		Transform transform = this.actorPrefab;
		Transform transform2;
		GameObject gameObject = transform2.gameObject;
		NetworkConnectionToClient connectionToClient = base.connectionToClient;
		NetworkServer.Spawn(gameObject, connectionToClient);
		NetworkConnectionToClient connectionToClient2 = base.connectionToClient;
		NetworkIdentity component = gameObject.GetComponent<NetworkIdentity>();
	}

	// Token: 0x06000A73 RID: 2675 RVA: 0x000473E4 File Offset: 0x000455E4
	[Token(Token = "0x6000A73")]
	[Address(RVA = "0xA4DF90", Offset = "0xA4D390", VA = "0x10A4DF90")]
	public void HOLCNIGMOAL(NetworkConnection GDPPLHOADIF, NetworkIdentity BJHFAPEGOEH, string EIJENNIHPLI, bool HKDLBEKKKJJ)
	{
	}

	// Token: 0x06000A74 RID: 2676 RVA: 0x000473F4 File Offset: 0x000455F4
	[Token(Token = "0x6000A74")]
	[Address(RVA = "0xA4C990", Offset = "0xA4BD90", VA = "0x10A4C990")]
	protected static void EKIPCJCHBAJ(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		if (NetworkClient.active)
		{
			NetworkIdentity networkIdentity = AFFOKNMECNJ.ReadNetworkIdentity();
			string name = AFFOKNMECNJ.ReadString();
			bool flag = AFFOKNMECNJ.ReadBool();
			if (GameObject.Find(name))
			{
				GameObject.Find(name).GetComponent<ActorParent>().AHGKFCKIOPF(networkIdentity);
				bool flag2;
				if (flag2)
				{
					Actor component = networkIdentity.GetComponent<Actor>();
				}
			}
			return;
		}
		Debug.LogError("Menu");
	}

	// Token: 0x06000A75 RID: 2677 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000A75")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void DNCBMLOJAPP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000A76 RID: 2678 RVA: 0x0004745C File Offset: 0x0004565C
	[Token(Token = "0x6000A76")]
	[Address(RVA = "0xA4B280", Offset = "0xA4A680", VA = "0x10A4B280")]
	private void Awake()
	{
		GameObject gameObject;
		do
		{
			gameObject = GameObject.FindWithTag("Mechanics");
		}
		while (gameObject == 0);
		MainMechanics component = gameObject.GetComponent<MainMechanics>();
		this.KNMNPDMKMFF = component;
	}

	// Token: 0x06000A77 RID: 2679 RVA: 0x00047488 File Offset: 0x00045688
	[Token(Token = "0x6000A77")]
	[Address(RVA = "0xA50460", Offset = "0xA4F860", VA = "0x10A50460")]
	protected void MELFHOCJBJN(NetworkConnection GDPPLHOADIF, NetworkIdentity BJHFAPEGOEH, string EIJENNIHPLI, bool HKDLBEKKKJJ)
	{
		if (GameObject.Find(EIJENNIHPLI))
		{
			GameObject.Find(EIJENNIHPLI).GetComponent<ActorParent>().AHGKFCKIOPF(BJHFAPEGOEH);
			Actor actor = this.playerActor;
			bool flag;
			if (flag)
			{
				Actor component = BJHFAPEGOEH.GetComponent<Actor>();
				this.playerActor = component;
			}
		}
	}

	// Token: 0x06000A78 RID: 2680 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000A78")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void EHOBIEPIECB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000A79 RID: 2681 RVA: 0x000474D4 File Offset: 0x000456D4
	[Token(Token = "0x6000A79")]
	[Address(RVA = "0xA4F400", Offset = "0xA4E800", VA = "0x10A4F400")]
	protected void KLNDJILKBPI(string EIJENNIHPLI, bool HKDLBEKKKJJ)
	{
		Transform transform = this.actorPrefab;
		Transform transform2;
		GameObject gameObject = transform2.gameObject;
		NetworkConnectionToClient connectionToClient = base.connectionToClient;
		NetworkServer.Spawn(gameObject, connectionToClient);
		NetworkConnectionToClient connectionToClient2 = base.connectionToClient;
		NetworkIdentity component = gameObject.GetComponent<NetworkIdentity>();
		this.CBJKEMJCBFP(connectionToClient2, component, EIJENNIHPLI, HKDLBEKKKJJ);
	}

	// Token: 0x06000A7A RID: 2682 RVA: 0x00047520 File Offset: 0x00045720
	[Token(Token = "0x6000A7A")]
	[Address(RVA = "0xA4B9E0", Offset = "0xA4ADE0", VA = "0x10A4B9E0")]
	private void CPPJMDDKPJH()
	{
		GameObject gameObject;
		do
		{
			gameObject = GameObject.FindWithTag("{0}.{1}.{2}");
		}
		while (gameObject == 0);
		MainMechanics component = gameObject.GetComponent<MainMechanics>();
		this.KNMNPDMKMFF = component;
	}

	// Token: 0x06000A7B RID: 2683 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000A7B")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void PLJEFFGFOND()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000A7C RID: 2684 RVA: 0x0004754C File Offset: 0x0004574C
	[Token(Token = "0x6000A7C")]
	[Address(RVA = "0xA4CF20", Offset = "0xA4C320", VA = "0x10A4CF20")]
	private void GKAOBGBNCCL()
	{
		GameObject gameObject;
		do
		{
			gameObject = GameObject.FindWithTag("");
		}
		while (gameObject == 0);
		MainMechanics component = gameObject.GetComponent<MainMechanics>();
		this.KNMNPDMKMFF = component;
	}

	// Token: 0x06000A7D RID: 2685 RVA: 0x00047578 File Offset: 0x00045778
	[Token(Token = "0x6000A7D")]
	[Address(RVA = "0xA511A0", Offset = "0xA505A0", VA = "0x10A511A0")]
	private void PDLJPLFJNBG()
	{
		GameObject gameObject = base.gameObject;
		NetworkIdentity <netIdentity>k__BackingField = this.<netIdentity>k__BackingField;
		string str;
		string name = "Password" + str;
		gameObject.name = name;
		if (GameObject.Find("_Wavetint"))
		{
			Transform transform = base.transform;
			Transform transform2 = GameObject.Find("XFrame/XFrame Sharp").transform;
			transform.parent = transform2;
		}
		if (!base.isOwned)
		{
			base.transform.tag = "BEAUTIFY_EYE_ADAPTATION";
			return;
		}
		Transform transform3;
		transform3.tag = "Enemy";
	}

	// Token: 0x06000A7E RID: 2686 RVA: 0x00047608 File Offset: 0x00045808
	[Token(Token = "0x6000A7E")]
	[Address(RVA = "0xA4CDB0", Offset = "0xA4C1B0", VA = "0x10A4CDB0")]
	protected static void FODHGHCAGJA(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		if (NetworkClient.active)
		{
			NetworkConnection <connection>k__BackingField = NetworkClient.<connection>k__BackingField;
			NetworkIdentity networkIdentity = AFFOKNMECNJ.ReadNetworkIdentity();
			string text = AFFOKNMECNJ.ReadString();
			bool flag = AFFOKNMECNJ.ReadBool();
			return;
		}
		Debug.LogError("Disconnected from relay!");
	}

	// Token: 0x06000A7F RID: 2687 RVA: 0x0004764C File Offset: 0x0004584C
	[Token(Token = "0x6000A7F")]
	[Address(RVA = "0xA4F4E0", Offset = "0xA4E8E0", VA = "0x10A4F4E0")]
	protected static void KMBKLACKFNP(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		string text = AFFOKNMECNJ.ReadString();
		bool flag = AFFOKNMECNJ.ReadBool();
	}

	// Token: 0x06000A80 RID: 2688 RVA: 0x00047678 File Offset: 0x00045878
	[Token(Token = "0x6000A80")]
	[Address(RVA = "0xA500A0", Offset = "0xA4F4A0", VA = "0x10A500A0")]
	private void LNHKHFBOLCP()
	{
		GameObject gameObject = base.gameObject;
		NetworkIdentity <netIdentity>k__BackingField = this.<netIdentity>k__BackingField;
		string str;
		string name = "OnMouseDown" + str;
		gameObject.name = name;
		if (GameObject.Find("Player"))
		{
			Transform transform = base.transform;
			Transform transform2 = GameObject.Find("_DotSize").transform;
			transform.parent = transform2;
		}
		if (!base.isOwned)
		{
			base.transform.tag = "_Noise";
			return;
		}
		Transform transform3;
		transform3.tag = "_TimeX";
	}

	// Token: 0x06000A81 RID: 2689 RVA: 0x00047708 File Offset: 0x00045908
	[Token(Token = "0x6000A81")]
	[Address(RVA = "0xA4E4F0", Offset = "0xA4D8F0", VA = "0x10A4E4F0")]
	private void IMMIBEAPJJB()
	{
		if (base.isOwned)
		{
			GameObject nbidalgedak = this.NBIDALGEDAK;
			bool flag;
			if (!flag)
			{
				Actor actor = this.BBMIADBOBCB.actorParent.actor;
				bool flag2;
				if (flag2)
				{
					CharacterModelData characterModelData = this.BBMIADBOBCB.actorParent.actor.characterModelData;
					bool flag3;
					if (flag3)
					{
						CharacterModelData characterModelData2 = this.BBMIADBOBCB.actorParent.actor.characterModelData;
						float fbnegjbamlj = this.FBNEGJBAMLJ;
						float hlepafjnihm = this.HLEPAFJNIHM;
						float deltaTime = Time.deltaTime;
						float hlepafjnihm2 = hlepafjnihm;
						this.HLEPAFJNIHM = hlepafjnihm2;
						this.HLEPAFJNIHM = 781f;
						if (!this.OEIMGGBPCKO)
						{
							this.BBMIADBOBCB.actorParent.actor.RequestDeathOrRespawn(false);
							float hlepafjnihm3 = this.HLEPAFJNIHM;
							this.OEIMGGBPCKO = true;
						}
						CanvasGroup healthBarUI = this.KNMNPDMKMFF.healthBarUI;
						CanvasGroup healthBarUI2 = this.KNMNPDMKMFF.healthBarUI;
						this.HLEPAFJNIHM = 1822f;
						this.OEIMGGBPCKO = false;
						ulong num;
						ulong fbnegjbamlj2 = num;
						MainMechanics knmnpdmkmff = this.KNMNPDMKMFF;
						this.FBNEGJBAMLJ = (float)fbnegjbamlj2;
						Image healthBar = knmnpdmkmff.healthBar;
						float fillAmount = this.KNMNPDMKMFF.healthBarWhite.m_FillAmount;
						float deltaTime2 = Time.deltaTime;
						return;
					}
				}
				this.KNMNPDMKMFF.healthBarUI.alpha = 0f;
				return;
			}
			Vector3 zero = Vector3.zero;
			Vector3 zero2 = Vector3.zero;
			int @int = ObscuredPrefs.GetInt("No character input script has been attached to this gameobject", 1);
			GameObject[] startLocations = this.KNMNPDMKMFF.startLocations;
			int length = startLocations.Length;
			int num2 = 0;
			if (num2 < length)
			{
				GameObject gameObject = startLocations[num2];
				float z = gameObject.transform.position.z;
				Vector3 eulerAngles = gameObject.transform.eulerAngles;
				if (GameObject.FindWithTag("Command RequestRandomTeleport called on client."))
				{
					GameObject gameObject2 = GameObject.FindWithTag("System.Void Actor::SyncTeleport(UnityEngine.Vector3,UnityEngine.Vector3)");
				}
				Transform transform = this.playerPrefab;
				Vector3 zero3 = Vector3.zero;
				Transform transform2;
				GameObject gameObject3 = transform2.gameObject;
				this.NBIDALGEDAK = gameObject3;
				gameObject3.transform.Find("FurColorB").GetComponent<CameraController>().GFNCLPAOAME(0f, 0f);
				Transform transform3 = this.NBIDALGEDAK.transform.Find("Flashlight_Light");
				Vector3 localEulerAngles;
				transform3.localEulerAngles = localEulerAngles;
				PlayerController component = this.NBIDALGEDAK.GetComponent<PlayerController>();
				this.BBMIADBOBCB = component;
				component.playerData = this;
				return;
			}
			throw new IndexOutOfRangeException();
		}
	}

	// Token: 0x06000A82 RID: 2690 RVA: 0x0004797C File Offset: 0x00045B7C
	[Token(Token = "0x6000A82")]
	[Address(RVA = "0xA4A8C0", Offset = "0xA49CC0", VA = "0x10A4A8C0")]
	protected void AIMEHAKKCOA(string EIJENNIHPLI, bool HKDLBEKKKJJ)
	{
		Transform transform = this.actorPrefab;
		Transform transform2;
		GameObject gameObject = transform2.gameObject;
		NetworkConnectionToClient connectionToClient = base.connectionToClient;
		NetworkServer.Spawn(gameObject, connectionToClient);
		NetworkConnectionToClient connectionToClient2 = base.connectionToClient;
		NetworkIdentity component = gameObject.GetComponent<NetworkIdentity>();
		this.CBJKEMJCBFP(connectionToClient2, component, EIJENNIHPLI, HKDLBEKKKJJ);
	}

	// Token: 0x06000A83 RID: 2691 RVA: 0x000479C8 File Offset: 0x00045BC8
	[Token(Token = "0x6000A83")]
	[Address(RVA = "0xA50DB0", Offset = "0xA501B0", VA = "0x10A50DB0")]
	protected static void ODPHNCOPDDB(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		string text = AFFOKNMECNJ.ReadString();
		bool flag = AFFOKNMECNJ.ReadBool();
	}

	// Token: 0x06000A84 RID: 2692 RVA: 0x000479F4 File Offset: 0x00045BF4
	[Token(Token = "0x6000A84")]
	[Address(RVA = "0xA4BED0", Offset = "0xA4B2D0", VA = "0x10A4BED0")]
	private void DOGJCBOBBED()
	{
		if (base.isOwned)
		{
			GameObject nbidalgedak = this.NBIDALGEDAK;
			bool flag;
			if (!flag)
			{
				Actor actor = this.BBMIADBOBCB.actorParent.actor;
				bool flag2;
				if (flag2)
				{
					CharacterModelData characterModelData = this.BBMIADBOBCB.actorParent.actor.characterModelData;
					bool flag3;
					if (flag3)
					{
						CharacterModelData characterModelData2 = this.BBMIADBOBCB.actorParent.actor.characterModelData;
						float fbnegjbamlj = this.FBNEGJBAMLJ;
						float hlepafjnihm = this.HLEPAFJNIHM;
						float deltaTime = Time.deltaTime;
						float hlepafjnihm2 = hlepafjnihm;
						this.HLEPAFJNIHM = hlepafjnihm2;
						this.HLEPAFJNIHM = 1785f;
						if (!this.OEIMGGBPCKO)
						{
							this.BBMIADBOBCB.actorParent.actor.RequestDeathOrRespawn(true);
							float hlepafjnihm3 = this.HLEPAFJNIHM;
							this.OEIMGGBPCKO = true;
							CanvasGroup healthBarUI = this.KNMNPDMKMFF.healthBarUI;
							CanvasGroup healthBarUI2 = this.KNMNPDMKMFF.healthBarUI;
							this.HLEPAFJNIHM = 1651f;
							this.OEIMGGBPCKO = false;
						}
						ulong num;
						ulong fbnegjbamlj2 = num;
						MainMechanics knmnpdmkmff = this.KNMNPDMKMFF;
						this.FBNEGJBAMLJ = (float)fbnegjbamlj2;
						Image healthBar = knmnpdmkmff.healthBar;
						float fillAmount = this.KNMNPDMKMFF.healthBarWhite.m_FillAmount;
						float deltaTime2 = Time.deltaTime;
						return;
					}
				}
				this.KNMNPDMKMFF.healthBarUI.alpha = 0f;
				return;
			}
			Vector3 zero = Vector3.zero;
			Vector3 zero2 = Vector3.zero;
			int @int = ObscuredPrefs.GetInt("_RefractionTex", 0);
			GameObject[] startLocations = this.KNMNPDMKMFF.startLocations;
			int length = startLocations.Length;
			int num2 = 0;
			if (num2 < length)
			{
				GameObject gameObject = startLocations[num2];
				float z = gameObject.transform.position.z;
				Vector3 eulerAngles = gameObject.transform.eulerAngles;
				if (GameObject.FindWithTag("FactoryTempTexture"))
				{
					GameObject gameObject2 = GameObject.FindWithTag("TOP HAT");
				}
				Transform transform = this.playerPrefab;
				Vector3 zero3 = Vector3.zero;
				Transform transform2;
				GameObject gameObject3 = transform2.gameObject;
				this.NBIDALGEDAK = gameObject3;
				gameObject3.transform.Find("Menu").GetComponent<CameraController>().PACKPCMEMMG(0f, 0f);
				Transform transform3 = this.NBIDALGEDAK.transform.Find("_TimeX");
				Vector3 localEulerAngles;
				transform3.localEulerAngles = localEulerAngles;
				PlayerController component = this.NBIDALGEDAK.GetComponent<PlayerController>();
				this.BBMIADBOBCB = component;
				component.playerData = this;
				return;
			}
			throw new IndexOutOfRangeException();
		}
	}

	// Token: 0x06000A85 RID: 2693 RVA: 0x00047C68 File Offset: 0x00045E68
	[Token(Token = "0x6000A85")]
	[Address(RVA = "0xA4B8E0", Offset = "0xA4ACE0", VA = "0x10A4B8E0")]
	protected void CPIICGONGNJ(NetworkConnection GDPPLHOADIF, NetworkIdentity BJHFAPEGOEH, string EIJENNIHPLI, bool HKDLBEKKKJJ)
	{
		if (GameObject.Find(EIJENNIHPLI))
		{
			GameObject.Find(EIJENNIHPLI).GetComponent<ActorParent>().SetActorObject(BJHFAPEGOEH);
			Actor actor = this.playerActor;
			bool flag;
			if (flag)
			{
				Actor component = BJHFAPEGOEH.GetComponent<Actor>();
				this.playerActor = component;
			}
		}
	}

	// Token: 0x06000A86 RID: 2694 RVA: 0x00047CB4 File Offset: 0x00045EB4
	[Token(Token = "0x6000A86")]
	[Address(RVA = "0xA4F220", Offset = "0xA4E620", VA = "0x10A4F220")]
	private void KHCFIHLCDNF()
	{
		GameObject gameObject = base.gameObject;
		NetworkIdentity <netIdentity>k__BackingField = this.<netIdentity>k__BackingField;
		string str;
		string name = "PlayerData" + str;
		gameObject.name = name;
		if (GameObject.Find("_GradientTex"))
		{
			Transform transform = base.transform;
			Transform transform2 = GameObject.Find("Hue").transform;
			transform.parent = transform2;
		}
		if (!base.isOwned)
		{
			base.transform.tag = "Prefab Name: ";
			return;
		}
		Transform transform3;
		transform3.tag = "No character input script has been attached to this gameobject";
	}

	// Token: 0x06000A87 RID: 2695 RVA: 0x00047D44 File Offset: 0x00045F44
	[Token(Token = "0x6000A87")]
	[Address(RVA = "0xA4F610", Offset = "0xA4EA10", VA = "0x10A4F610")]
	private void LEJIMLDKLMB()
	{
		if (base.isOwned)
		{
			GameObject nbidalgedak = this.NBIDALGEDAK;
			bool flag;
			if (!flag)
			{
				Actor actor = this.BBMIADBOBCB.actorParent.actor;
				bool flag2;
				if (flag2)
				{
					CharacterModelData characterModelData = this.BBMIADBOBCB.actorParent.actor.characterModelData;
					bool flag3;
					if (flag3)
					{
						CharacterModelData characterModelData2 = this.BBMIADBOBCB.actorParent.actor.characterModelData;
						float fbnegjbamlj = this.FBNEGJBAMLJ;
						float hlepafjnihm = this.HLEPAFJNIHM;
						float deltaTime = Time.deltaTime;
						float hlepafjnihm2 = hlepafjnihm;
						this.HLEPAFJNIHM = hlepafjnihm2;
						this.HLEPAFJNIHM = 1243f;
						if (!this.OEIMGGBPCKO)
						{
							this.BBMIADBOBCB.actorParent.actor.RequestDeathOrRespawn(false);
							float hlepafjnihm3 = this.HLEPAFJNIHM;
							this.OEIMGGBPCKO = true;
						}
						CanvasGroup healthBarUI = this.KNMNPDMKMFF.healthBarUI;
						CanvasGroup healthBarUI2 = this.KNMNPDMKMFF.healthBarUI;
						this.HLEPAFJNIHM = 217f;
						this.OEIMGGBPCKO = false;
						ulong num;
						ulong fbnegjbamlj2 = num;
						MainMechanics knmnpdmkmff = this.KNMNPDMKMFF;
						this.FBNEGJBAMLJ = (float)fbnegjbamlj2;
						Image healthBar = knmnpdmkmff.healthBar;
						float fillAmount = this.KNMNPDMKMFF.healthBarWhite.m_FillAmount;
						float deltaTime2 = Time.deltaTime;
						return;
					}
				}
				this.KNMNPDMKMFF.healthBarUI.alpha = 0f;
				return;
			}
			Vector3 zero = Vector3.zero;
			Vector3 zero2 = Vector3.zero;
			int @int = ObscuredPrefs.GetInt("Attempting reconnect!", 1);
			GameObject[] startLocations = this.KNMNPDMKMFF.startLocations;
			int length = startLocations.Length;
			int num2 = 0;
			if (num2 < length)
			{
				GameObject gameObject = startLocations[num2];
				float z = gameObject.transform.position.z;
				Vector3 eulerAngles = gameObject.transform.eulerAngles;
				if (GameObject.FindWithTag("Is server, gotta disconnect everyone."))
				{
					GameObject gameObject2 = GameObject.FindWithTag("Enemy");
				}
				Transform transform = this.playerPrefab;
				Vector3 zero3 = Vector3.zero;
				Transform transform2;
				GameObject gameObject3 = transform2.gameObject;
				this.NBIDALGEDAK = gameObject3;
				gameObject3.transform.Find("Fullscreen set to ").GetComponent<CameraController>().PACKPCMEMMG(0f, 0f);
				Transform transform3 = this.NBIDALGEDAK.transform.Find("BEAUTIFY_VIGNETTING");
				Vector3 localEulerAngles;
				transform3.localEulerAngles = localEulerAngles;
				PlayerController component = this.NBIDALGEDAK.GetComponent<PlayerController>();
				this.BBMIADBOBCB = component;
				component.playerData = this;
				return;
			}
			throw new IndexOutOfRangeException();
		}
	}

	// Token: 0x06000A88 RID: 2696 RVA: 0x00047FB8 File Offset: 0x000461B8
	[Token(Token = "0x6000A88")]
	[Address(RVA = "0xA4E2A0", Offset = "0xA4D6A0", VA = "0x10A4E2A0")]
	private void IFJLGAFICOF()
	{
		GameObject gameObject;
		do
		{
			gameObject = GameObject.FindWithTag(":");
		}
		while (gameObject == 0);
		MainMechanics component = gameObject.GetComponent<MainMechanics>();
		this.KNMNPDMKMFF = component;
	}

	// Token: 0x06000A89 RID: 2697 RVA: 0x00047FE4 File Offset: 0x000461E4
	[Token(Token = "0x6000A89")]
	[Address(RVA = "0xA4D640", Offset = "0xA4CA40", VA = "0x10A4D640")]
	protected static void HJBKDFCHMPI(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		if (NetworkClient.active)
		{
			NetworkConnection <connection>k__BackingField = NetworkClient.<connection>k__BackingField;
			NetworkIdentity networkIdentity = AFFOKNMECNJ.ReadNetworkIdentity();
			string text = AFFOKNMECNJ.ReadString();
			bool flag = AFFOKNMECNJ.ReadBool();
			return;
		}
		Debug.LogError("_BlurScale");
	}

	// Token: 0x06000A8A RID: 2698 RVA: 0x00048028 File Offset: 0x00046228
	[Token(Token = "0x6000A8A")]
	[Address(RVA = "0xA4B770", Offset = "0xA4AB70", VA = "0x10A4B770")]
	public void CEGIICHAKOF(string EIJENNIHPLI, bool HKDLBEKKKJJ)
	{
	}

	// Token: 0x06000A8B RID: 2699 RVA: 0x00048038 File Offset: 0x00046238
	[Token(Token = "0x6000A8B")]
	[Address(RVA = "0xA4A310", Offset = "0xA49710", VA = "0x10A4A310")]
	protected static void ACAGKBFEEHO(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		if (NetworkClient.active)
		{
			NetworkIdentity networkIdentity = AFFOKNMECNJ.ReadNetworkIdentity();
			string name = AFFOKNMECNJ.ReadString();
			bool flag = AFFOKNMECNJ.ReadBool();
			if (GameObject.Find(name))
			{
				GameObject.Find(name).GetComponent<ActorParent>().SetActorObject(networkIdentity);
				bool flag2;
				if (flag2)
				{
					Actor component = networkIdentity.GetComponent<Actor>();
				}
			}
			return;
		}
		Debug.LogError("Hidden/Post FX/Fog");
	}

	// Token: 0x06000A8C RID: 2700 RVA: 0x000480A0 File Offset: 0x000462A0
	[Token(Token = "0x6000A8C")]
	[Address(RVA = "0xA4A680", Offset = "0xA49A80", VA = "0x10A4A680")]
	public void AHJGPOPDFOG(NetworkConnection GDPPLHOADIF, NetworkIdentity BJHFAPEGOEH, string EIJENNIHPLI, bool HKDLBEKKKJJ)
	{
	}

	// Token: 0x06000A8D RID: 2701 RVA: 0x000480B0 File Offset: 0x000462B0
	[Token(Token = "0x6000A8D")]
	[Address(RVA = "0xA51900", Offset = "0xA50D00", VA = "0x10A51900")]
	private void Update()
	{
		if (base.isOwned)
		{
			GameObject nbidalgedak = this.NBIDALGEDAK;
			bool flag;
			if (!flag)
			{
				Actor actor = this.BBMIADBOBCB.actorParent.actor;
				bool flag2;
				if (flag2)
				{
					CharacterModelData characterModelData = this.BBMIADBOBCB.actorParent.actor.characterModelData;
					bool flag3;
					if (flag3)
					{
						CharacterModelData characterModelData2 = this.BBMIADBOBCB.actorParent.actor.characterModelData;
						float fbnegjbamlj = this.FBNEGJBAMLJ;
						float hlepafjnihm = this.HLEPAFJNIHM;
						float deltaTime = Time.deltaTime;
						float hlepafjnihm2 = hlepafjnihm;
						this.HLEPAFJNIHM = hlepafjnihm2;
						this.HLEPAFJNIHM = 0f;
						if (!this.OEIMGGBPCKO)
						{
							this.BBMIADBOBCB.actorParent.actor.RequestDeathOrRespawn(false);
							float hlepafjnihm3 = this.HLEPAFJNIHM;
							this.OEIMGGBPCKO = true;
						}
						CanvasGroup healthBarUI = this.KNMNPDMKMFF.healthBarUI;
						CanvasGroup healthBarUI2 = this.KNMNPDMKMFF.healthBarUI;
						this.HLEPAFJNIHM = 6f;
						this.OEIMGGBPCKO = false;
						ulong num;
						ulong fbnegjbamlj2 = num;
						MainMechanics knmnpdmkmff = this.KNMNPDMKMFF;
						this.FBNEGJBAMLJ = (float)fbnegjbamlj2;
						Image healthBar = knmnpdmkmff.healthBar;
						float fillAmount = this.KNMNPDMKMFF.healthBarWhite.m_FillAmount;
						float deltaTime2 = Time.deltaTime;
						return;
					}
				}
				this.KNMNPDMKMFF.healthBarUI.alpha = 0f;
				return;
			}
			Vector3 zero = Vector3.zero;
			Vector3 zero2 = Vector3.zero;
			int @int = ObscuredPrefs.GetInt("Location", 0);
			GameObject[] startLocations = this.KNMNPDMKMFF.startLocations;
			int length = startLocations.Length;
			int num2 = 0;
			if (num2 < length)
			{
				GameObject gameObject = startLocations[num2];
				float z = gameObject.transform.position.z;
				Vector3 eulerAngles = gameObject.transform.eulerAngles;
				if (GameObject.FindWithTag("Player"))
				{
					GameObject gameObject2 = GameObject.FindWithTag("Player");
				}
				Transform transform = this.playerPrefab;
				Vector3 zero3 = Vector3.zero;
				Transform transform2;
				GameObject gameObject3 = transform2.gameObject;
				this.NBIDALGEDAK = gameObject3;
				gameObject3.transform.Find("CameraRoot/CameraControls").GetComponent<CameraController>().SetRotationAngles(0f, 0f);
				Transform transform3 = this.NBIDALGEDAK.transform.Find("ModelRoot");
				Vector3 localEulerAngles;
				transform3.localEulerAngles = localEulerAngles;
				PlayerController component = this.NBIDALGEDAK.GetComponent<PlayerController>();
				this.BBMIADBOBCB = component;
				component.playerData = this;
				return;
			}
			throw new IndexOutOfRangeException();
		}
	}

	// Token: 0x06000A8E RID: 2702 RVA: 0x00048328 File Offset: 0x00046528
	[Token(Token = "0x6000A8E")]
	[Address(RVA = "0xA4A770", Offset = "0xA49B70", VA = "0x10A4A770")]
	private void AHLDGJKGJIM()
	{
		GameObject gameObject = base.gameObject;
		NetworkIdentity <netIdentity>k__BackingField = this.<netIdentity>k__BackingField;
		string str;
		string name = "i" + str;
		gameObject.name = name;
		if (GameObject.Find("FurColorB"))
		{
			Transform transform = base.transform;
			Transform transform2 = GameObject.Find("_Blue_R").transform;
			transform.parent = transform2;
		}
		if (!base.isOwned)
		{
			base.transform.tag = "";
			return;
		}
		Transform transform3;
		transform3.tag = "_ScreenResolution";
	}

	// Token: 0x06000A8F RID: 2703 RVA: 0x000483B8 File Offset: 0x000465B8
	[Token(Token = "0x6000A8F")]
	[Address(RVA = "0xA50CF0", Offset = "0xA500F0", VA = "0x10A50CF0")]
	private void NMHGMDEIEPD()
	{
		GameObject gameObject;
		do
		{
			gameObject = GameObject.FindWithTag("_BokehData2");
		}
		while (gameObject == 0);
		MainMechanics component = gameObject.GetComponent<MainMechanics>();
		this.KNMNPDMKMFF = component;
	}

	// Token: 0x06000A90 RID: 2704 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000A90")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void EAGPJPGOMFM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000A91 RID: 2705 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000A91")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void GMNNDCDGJHF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000A92 RID: 2706 RVA: 0x000483E4 File Offset: 0x000465E4
	[Token(Token = "0x6000A92")]
	[Address(RVA = "0xA50F70", Offset = "0xA50370", VA = "0x10A50F70")]
	protected void OIOHGHELPLG(NetworkConnection GDPPLHOADIF, NetworkIdentity BJHFAPEGOEH, string EIJENNIHPLI, bool HKDLBEKKKJJ)
	{
		if (GameObject.Find(EIJENNIHPLI))
		{
			GameObject.Find(EIJENNIHPLI).GetComponent<ActorParent>().OLFHNLLEEOH(BJHFAPEGOEH);
			Actor actor = this.playerActor;
			bool flag;
			if (flag)
			{
				Actor component = BJHFAPEGOEH.GetComponent<Actor>();
				this.playerActor = component;
			}
		}
	}

	// Token: 0x06000A93 RID: 2707 RVA: 0x00048430 File Offset: 0x00046630
	[Token(Token = "0x6000A93")]
	[Address(RVA = "0xA4EEA0", Offset = "0xA4E2A0", VA = "0x10A4EEA0")]
	protected void KAONDEBDFJO(string EIJENNIHPLI, bool HKDLBEKKKJJ)
	{
		Transform transform = this.actorPrefab;
		Transform transform2;
		GameObject gameObject = transform2.gameObject;
		NetworkConnectionToClient connectionToClient = base.connectionToClient;
		NetworkServer.Spawn(gameObject, connectionToClient);
		NetworkConnectionToClient connectionToClient2 = base.connectionToClient;
		NetworkIdentity component = gameObject.GetComponent<NetworkIdentity>();
		this.HOLCNIGMOAL(connectionToClient2, component, EIJENNIHPLI, HKDLBEKKKJJ);
	}

	// Token: 0x06000A94 RID: 2708 RVA: 0x0004847C File Offset: 0x0004667C
	[Token(Token = "0x6000A94")]
	[Address(RVA = "0xA514B0", Offset = "0xA508B0", VA = "0x10A514B0")]
	private void PLHMKNDMFNG()
	{
		GameObject gameObject = base.gameObject;
		NetworkIdentity <netIdentity>k__BackingField = this.<netIdentity>k__BackingField;
		string str;
		string name = "\r\n|\r|\n" + str;
		gameObject.name = name;
		if (GameObject.Find(":"))
		{
			Transform transform = base.transform;
			Transform transform2 = GameObject.Find("DetectionEvent").transform;
			transform.parent = transform2;
		}
		if (!base.isOwned)
		{
			base.transform.tag = "_Value";
			return;
		}
		Transform transform3;
		transform3.tag = "_Val";
	}

	// Token: 0x06000A95 RID: 2709 RVA: 0x0004850C File Offset: 0x0004670C
	[Token(Token = "0x6000A95")]
	[Address(RVA = "0xA4FE30", Offset = "0xA4F230", VA = "0x10A4FE30")]
	private void LJAHGDHCIIC()
	{
		GameObject gameObject;
		do
		{
			gameObject = GameObject.FindWithTag("RoomText");
		}
		while (gameObject == 0);
		MainMechanics component = gameObject.GetComponent<MainMechanics>();
		this.KNMNPDMKMFF = component;
	}

	// Token: 0x06000A96 RID: 2710 RVA: 0x00048538 File Offset: 0x00046738
	[Token(Token = "0x6000A96")]
	[Address(RVA = "0xA507E0", Offset = "0xA4FBE0", VA = "0x10A507E0")]
	protected static void MNLICOGKEON(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		if (NetworkClient.active)
		{
			NetworkConnection <connection>k__BackingField = NetworkClient.<connection>k__BackingField;
			NetworkIdentity networkIdentity = AFFOKNMECNJ.ReadNetworkIdentity();
			string text = AFFOKNMECNJ.ReadString();
			bool flag = AFFOKNMECNJ.ReadBool();
			return;
		}
		Debug.LogError("AmplifyOcclusion_Apply_");
	}

	// Token: 0x06000A97 RID: 2711 RVA: 0x0004857C File Offset: 0x0004677C
	[Token(Token = "0x6000A97")]
	[Address(RVA = "0xA4A9A0", Offset = "0xA49DA0", VA = "0x10A4A9A0")]
	protected void ALMEIFGENAI(NetworkConnection GDPPLHOADIF, NetworkIdentity BJHFAPEGOEH, string EIJENNIHPLI, bool HKDLBEKKKJJ)
	{
		if (GameObject.Find(EIJENNIHPLI))
		{
			GameObject.Find(EIJENNIHPLI).GetComponent<ActorParent>().FDLCPHIAHGN(BJHFAPEGOEH);
			Actor actor = this.playerActor;
			bool flag;
			if (flag)
			{
				Actor component = BJHFAPEGOEH.GetComponent<Actor>();
				this.playerActor = component;
			}
		}
	}

	// Token: 0x06000A98 RID: 2712 RVA: 0x000485C8 File Offset: 0x000467C8
	[Token(Token = "0x6000A98")]
	[Address(RVA = "0xA4B2E0", Offset = "0xA4A6E0", VA = "0x10A4B2E0")]
	protected void BAABBJLKPAH(string EIJENNIHPLI, bool HKDLBEKKKJJ)
	{
		Transform transform = this.actorPrefab;
		Transform transform2;
		GameObject gameObject = transform2.gameObject;
		NetworkConnectionToClient connectionToClient = base.connectionToClient;
		NetworkServer.Spawn(gameObject, connectionToClient);
		NetworkConnectionToClient connectionToClient2 = base.connectionToClient;
		NetworkIdentity component = gameObject.GetComponent<NetworkIdentity>();
	}

	// Token: 0x06000A99 RID: 2713 RVA: 0x00048608 File Offset: 0x00046808
	[Token(Token = "0x6000A99")]
	[Address(RVA = "0xA4CBD0", Offset = "0xA4BFD0", VA = "0x10A4CBD0")]
	protected void FDODNKDCAIC(string EIJENNIHPLI, bool HKDLBEKKKJJ)
	{
		Transform transform = this.actorPrefab;
		Transform transform2;
		GameObject gameObject = transform2.gameObject;
		NetworkConnectionToClient connectionToClient = base.connectionToClient;
		NetworkServer.Spawn(gameObject, connectionToClient);
		NetworkConnectionToClient connectionToClient2 = base.connectionToClient;
		NetworkIdentity component = gameObject.GetComponent<NetworkIdentity>();
		this.CBJKEMJCBFP(connectionToClient2, component, EIJENNIHPLI, HKDLBEKKKJJ);
	}

	// Token: 0x06000A9A RID: 2714 RVA: 0x00048654 File Offset: 0x00046854
	[Token(Token = "0x6000A9A")]
	[Address(RVA = "0xA4BBF0", Offset = "0xA4AFF0", VA = "0x10A4BBF0")]
	private void DDOALKJNOKO()
	{
		GameObject gameObject = base.gameObject;
		NetworkIdentity <netIdentity>k__BackingField = this.<netIdentity>k__BackingField;
		string str;
		string name = "_FurColor" + str;
		gameObject.name = name;
		if (GameObject.Find("[WEBGL-OPTIMIZATION]"))
		{
			Transform transform = base.transform;
			Transform transform2 = GameObject.Find("_").transform;
			transform.parent = transform2;
		}
		if (!base.isOwned)
		{
			base.transform.tag = "Move";
			return;
		}
		Transform transform3;
		transform3.tag = "_FoamOpacity";
	}

	// Token: 0x06000A9B RID: 2715 RVA: 0x000486E4 File Offset: 0x000468E4
	[Token(Token = "0x6000A9B")]
	[Address(RVA = "0xA4BA40", Offset = "0xA4AE40", VA = "0x10A4BA40")]
	private void DADJDHLPIHF()
	{
		GameObject gameObject = base.gameObject;
		NetworkIdentity <netIdentity>k__BackingField = this.<netIdentity>k__BackingField;
		string str;
		string name = "Map" + str;
		gameObject.name = name;
		if (GameObject.Find("Prefab Name: "))
		{
			Transform transform = base.transform;
			Transform transform2 = GameObject.Find("").transform;
			transform.parent = transform2;
		}
		if (!base.isOwned)
		{
			base.transform.tag = "Total AI: ";
			return;
		}
		Transform transform3;
		transform3.tag = "CloseRoomButton";
	}

	// Token: 0x06000A9C RID: 2716 RVA: 0x00048774 File Offset: 0x00046974
	[Token(Token = "0x6000A9C")]
	[Address(RVA = "0xA520A0", Offset = "0xA514A0", VA = "0x10A520A0")]
	public PlayerData()
	{
	}

	// Token: 0x06000A9D RID: 2717 RVA: 0x0004878C File Offset: 0x0004698C
	[Token(Token = "0x6000A9D")]
	[Address(RVA = "0xA4B6E0", Offset = "0xA4AAE0", VA = "0x10A4B6E0")]
	public void CCIHCMKJPNF(string EIJENNIHPLI, bool HKDLBEKKKJJ)
	{
	}

	// Token: 0x06000A9E RID: 2718 RVA: 0x0004879C File Offset: 0x0004699C
	[Token(Token = "0x6000A9E")]
	[Address(RVA = "0xA50560", Offset = "0xA4F960", VA = "0x10A50560")]
	public void MIOHCICHICI(string EIJENNIHPLI, bool HKDLBEKKKJJ)
	{
	}

	// Token: 0x06000A9F RID: 2719 RVA: 0x000487AC File Offset: 0x000469AC
	[Token(Token = "0x6000A9F")]
	[Address(RVA = "0xA50950", Offset = "0xA4FD50", VA = "0x10A50950")]
	private void MPBKAFGPIHC()
	{
		GameObject gameObject;
		do
		{
			gameObject = GameObject.FindWithTag("CameraFilterPack/Drawing_EnhancedComics");
		}
		while (gameObject == 0);
		MainMechanics component = gameObject.GetComponent<MainMechanics>();
		this.KNMNPDMKMFF = component;
	}

	// Token: 0x06000AA0 RID: 2720 RVA: 0x000487D8 File Offset: 0x000469D8
	[Token(Token = "0x6000AA0")]
	[Address(RVA = "0xA51FC0", Offset = "0xA513C0", VA = "0x10A51FC0")]
	static PlayerData()
	{
		RemoteCallDelegate func;
		RemoteProcedureCalls.RegisterCommand(typeof(PlayerData), "System.Void PlayerData::RequestActorObject(System.String,System.Boolean)", func, true);
		Type componentType;
		RemoteCallDelegate func2;
		RemoteProcedureCalls.RegisterRpc(componentType, "System.Void PlayerData::SendActorObject(Mirror.NetworkConnection,Mirror.NetworkIdentity,System.String,System.Boolean)", func2);
	}

	// Token: 0x06000AA1 RID: 2721 RVA: 0x00048808 File Offset: 0x00046A08
	[Token(Token = "0x6000AA1")]
	[Address(RVA = "0xA4D7B0", Offset = "0xA4CBB0", VA = "0x10A4D7B0")]
	private void HMGFDCPGLNF()
	{
		if (base.isOwned)
		{
			GameObject nbidalgedak = this.NBIDALGEDAK;
			bool flag;
			if (!flag)
			{
				Actor actor = this.BBMIADBOBCB.actorParent.actor;
				bool flag2;
				if (flag2)
				{
					CharacterModelData characterModelData = this.BBMIADBOBCB.actorParent.actor.characterModelData;
					bool flag3;
					if (flag3)
					{
						CharacterModelData characterModelData2 = this.BBMIADBOBCB.actorParent.actor.characterModelData;
						float fbnegjbamlj = this.FBNEGJBAMLJ;
						float hlepafjnihm = this.HLEPAFJNIHM;
						float deltaTime = Time.deltaTime;
						float hlepafjnihm2 = hlepafjnihm;
						this.HLEPAFJNIHM = hlepafjnihm2;
						this.HLEPAFJNIHM = 1893f;
						if (!this.OEIMGGBPCKO)
						{
							this.BBMIADBOBCB.actorParent.actor.RequestDeathOrRespawn(false);
							float hlepafjnihm3 = this.HLEPAFJNIHM;
							this.OEIMGGBPCKO = true;
							CanvasGroup healthBarUI = this.KNMNPDMKMFF.healthBarUI;
							CanvasGroup healthBarUI2 = this.KNMNPDMKMFF.healthBarUI;
							this.HLEPAFJNIHM = 1953f;
							this.OEIMGGBPCKO = false;
						}
						ulong num;
						ulong fbnegjbamlj2 = num;
						MainMechanics knmnpdmkmff = this.KNMNPDMKMFF;
						this.FBNEGJBAMLJ = (float)fbnegjbamlj2;
						Image healthBar = knmnpdmkmff.healthBar;
						float fillAmount = this.KNMNPDMKMFF.healthBarWhite.m_FillAmount;
						float deltaTime2 = Time.deltaTime;
						return;
					}
				}
				this.KNMNPDMKMFF.healthBarUI.alpha = 0f;
				return;
			}
			Vector3 zero = Vector3.zero;
			Vector3 zero2 = Vector3.zero;
			int @int = ObscuredPrefs.GetInt("_RimColor", 0);
			int length = this.KNMNPDMKMFF.startLocations.Length;
			if ((uint)1 < (uint)length)
			{
				GameObject gameObject;
				float z = gameObject.transform.position.z;
				Vector3 eulerAngles = gameObject.transform.eulerAngles;
				if (GameObject.FindWithTag("_TimeX"))
				{
					GameObject gameObject2 = GameObject.FindWithTag("CameraFilterPack/Film_Grain");
				}
				Transform transform = this.playerPrefab;
				Vector3 zero3 = Vector3.zero;
				Transform transform2;
				GameObject gameObject3 = transform2.gameObject;
				this.NBIDALGEDAK = gameObject3;
				gameObject3.transform.Find("USER_LUT").GetComponent<CameraController>().SetRotationAngles(0f, 0f);
				Transform transform3 = this.NBIDALGEDAK.transform.Find("_ScreenResolution");
				Vector3 localEulerAngles;
				transform3.localEulerAngles = localEulerAngles;
				PlayerController component = this.NBIDALGEDAK.GetComponent<PlayerController>();
				this.BBMIADBOBCB = component;
				component.playerData = this;
				return;
			}
			throw new IndexOutOfRangeException();
		}
	}

	// Token: 0x06000AA2 RID: 2722 RVA: 0x00048A68 File Offset: 0x00046C68
	[Token(Token = "0x6000AA2")]
	[Address(RVA = "0xA4EFE0", Offset = "0xA4E3E0", VA = "0x10A4EFE0")]
	protected static void KDNENIPEDPE(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		if (NetworkClient.active)
		{
			NetworkIdentity networkIdentity = AFFOKNMECNJ.ReadNetworkIdentity();
			string name = AFFOKNMECNJ.ReadString();
			bool flag = AFFOKNMECNJ.ReadBool();
			if (GameObject.Find(name))
			{
				GameObject.Find(name).GetComponent<ActorParent>().SetActorObject(networkIdentity);
				bool flag2;
				if (flag2)
				{
					Actor component = networkIdentity.GetComponent<Actor>();
				}
			}
			return;
		}
		Debug.LogError("TargetRPC SendActorObject called on server.");
	}

	// Token: 0x06000AA3 RID: 2723 RVA: 0x00048AD0 File Offset: 0x00046CD0
	[Token(Token = "0x6000AA3")]
	[Address(RVA = "0xA4B440", Offset = "0xA4A840", VA = "0x10A4B440")]
	protected void BKHCPGKDPCG(string EIJENNIHPLI, bool HKDLBEKKKJJ)
	{
		Transform transform = this.actorPrefab;
		Transform transform2;
		GameObject gameObject = transform2.gameObject;
		NetworkConnectionToClient connectionToClient = base.connectionToClient;
		NetworkServer.Spawn(gameObject, connectionToClient);
		NetworkConnectionToClient connectionToClient2 = base.connectionToClient;
		NetworkIdentity component = gameObject.GetComponent<NetworkIdentity>();
		this.SendActorObject(connectionToClient2, component, EIJENNIHPLI, HKDLBEKKKJJ);
	}

	// Token: 0x06000AA4 RID: 2724 RVA: 0x00048B1C File Offset: 0x00046D1C
	[Token(Token = "0x6000AA4")]
	[Address(RVA = "0xA4FE90", Offset = "0xA4F290", VA = "0x10A4FE90")]
	protected void LJDIAOEJEFL(string EIJENNIHPLI, bool HKDLBEKKKJJ)
	{
		Transform transform = this.actorPrefab;
		Transform transform2;
		GameObject gameObject = transform2.gameObject;
		NetworkConnectionToClient connectionToClient = base.connectionToClient;
		NetworkServer.Spawn(gameObject, connectionToClient);
		NetworkConnectionToClient connectionToClient2 = base.connectionToClient;
		NetworkIdentity component = gameObject.GetComponent<NetworkIdentity>();
		this.SendActorObject(connectionToClient2, component, EIJENNIHPLI, HKDLBEKKKJJ);
	}

	// Token: 0x06000AA5 RID: 2725 RVA: 0x00048B68 File Offset: 0x00046D68
	[Token(Token = "0x6000AA5")]
	[Address(RVA = "0xA4E300", Offset = "0xA4D700", VA = "0x10A4E300")]
	protected static void IGLIMCKCFDA(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		string text = AFFOKNMECNJ.ReadString();
		bool flag = AFFOKNMECNJ.ReadBool();
		Transform transform;
		GameObject gameObject = transform.gameObject;
		NetworkConnectionToClient connectionToClient = EJHILPCIFDP.connectionToClient;
		NetworkServer.Spawn(gameObject, connectionToClient);
		NetworkConnectionToClient connectionToClient2 = EJHILPCIFDP.connectionToClient;
		NetworkIdentity component = gameObject.GetComponent<NetworkIdentity>();
	}

	// Token: 0x06000AA6 RID: 2726 RVA: 0x00048BBC File Offset: 0x00046DBC
	[Token(Token = "0x6000AA6")]
	[Address(RVA = "0xA513D0", Offset = "0xA507D0", VA = "0x10A513D0")]
	protected void PLEECNOMGEM(string EIJENNIHPLI, bool HKDLBEKKKJJ)
	{
		Transform transform = this.actorPrefab;
		Transform transform2;
		GameObject gameObject = transform2.gameObject;
		NetworkConnectionToClient connectionToClient = base.connectionToClient;
		NetworkServer.Spawn(gameObject, connectionToClient);
		NetworkConnectionToClient connectionToClient2 = base.connectionToClient;
		NetworkIdentity component = gameObject.GetComponent<NetworkIdentity>();
		this.HOLCNIGMOAL(connectionToClient2, component, EIJENNIHPLI, HKDLBEKKKJJ);
	}

	// Token: 0x06000AA7 RID: 2727 RVA: 0x00048C08 File Offset: 0x00046E08
	[Token(Token = "0x6000AA7")]
	[Address(RVA = "0xA4ABD0", Offset = "0xA49FD0", VA = "0x10A4ABD0")]
	private void APLBBOKDEEN()
	{
		if (base.isOwned)
		{
			GameObject nbidalgedak = this.NBIDALGEDAK;
			bool flag;
			if (!flag)
			{
				Actor actor = this.BBMIADBOBCB.actorParent.actor;
				bool flag2;
				if (flag2)
				{
					CharacterModelData characterModelData = this.BBMIADBOBCB.actorParent.actor.characterModelData;
					bool flag3;
					if (flag3)
					{
						CharacterModelData characterModelData2 = this.BBMIADBOBCB.actorParent.actor.characterModelData;
						float fbnegjbamlj = this.FBNEGJBAMLJ;
						float hlepafjnihm = this.HLEPAFJNIHM;
						float deltaTime = Time.deltaTime;
						float hlepafjnihm2 = hlepafjnihm;
						this.HLEPAFJNIHM = hlepafjnihm2;
						this.HLEPAFJNIHM = 1491f;
						if (!this.OEIMGGBPCKO)
						{
							this.BBMIADBOBCB.actorParent.actor.RequestDeathOrRespawn(true);
							float hlepafjnihm3 = this.HLEPAFJNIHM;
							this.OEIMGGBPCKO = true;
							CanvasGroup healthBarUI = this.KNMNPDMKMFF.healthBarUI;
							CanvasGroup healthBarUI2 = this.KNMNPDMKMFF.healthBarUI;
							this.HLEPAFJNIHM = 207f;
							this.OEIMGGBPCKO = true;
						}
						ulong num;
						ulong fbnegjbamlj2 = num;
						MainMechanics knmnpdmkmff = this.KNMNPDMKMFF;
						this.FBNEGJBAMLJ = (float)fbnegjbamlj2;
						Image healthBar = knmnpdmkmff.healthBar;
						float fillAmount = this.KNMNPDMKMFF.healthBarWhite.m_FillAmount;
						float deltaTime2 = Time.deltaTime;
						return;
					}
				}
				this.KNMNPDMKMFF.healthBarUI.alpha = 0f;
				return;
			}
			Vector3 zero = Vector3.zero;
			Vector3 zero2 = Vector3.zero;
			int @int = ObscuredPrefs.GetInt("No waypoints have been assigned to 'MovingPlatform'!", 1);
			GameObject[] startLocations = this.KNMNPDMKMFF.startLocations;
			int length = startLocations.Length;
			int num2 = 0;
			if (num2 < length)
			{
				GameObject gameObject = startLocations[num2];
				float z = gameObject.transform.position.z;
				Vector3 eulerAngles = gameObject.transform.eulerAngles;
				if (GameObject.FindWithTag("AO 3 - ApplyDebug"))
				{
					GameObject gameObject2 = GameObject.FindWithTag("_USEINTERSECTIONFOAM_ON");
				}
				Transform transform = this.playerPrefab;
				Vector3 zero3 = Vector3.zero;
				Transform transform2;
				GameObject gameObject3 = transform2.gameObject;
				this.NBIDALGEDAK = gameObject3;
				gameObject3.transform.Find("").GetComponent<CameraController>().SetRotationAngles(0f, 0f);
				Transform transform3 = this.NBIDALGEDAK.transform.Find("_FXColor");
				Vector3 localEulerAngles;
				transform3.localEulerAngles = localEulerAngles;
				PlayerController component = this.NBIDALGEDAK.GetComponent<PlayerController>();
				this.BBMIADBOBCB = component;
				component.playerData = this;
				return;
			}
			throw new IndexOutOfRangeException();
		}
	}

	// Token: 0x06000AA8 RID: 2728 RVA: 0x00048E7C File Offset: 0x0004707C
	[Token(Token = "0x6000AA8")]
	[Address(RVA = "0xA4CCB0", Offset = "0xA4C0B0", VA = "0x10A4CCB0")]
	protected void FNIOFPOBGCG(NetworkConnection GDPPLHOADIF, NetworkIdentity BJHFAPEGOEH, string EIJENNIHPLI, bool HKDLBEKKKJJ)
	{
		if (GameObject.Find(EIJENNIHPLI))
		{
			GameObject.Find(EIJENNIHPLI).GetComponent<ActorParent>().GGKDELBPEHO(BJHFAPEGOEH);
			Actor actor = this.playerActor;
			bool flag;
			if (flag)
			{
				Actor component = BJHFAPEGOEH.GetComponent<Actor>();
				this.playerActor = component;
			}
		}
	}

	// Token: 0x06000AA9 RID: 2729 RVA: 0x00048EC8 File Offset: 0x000470C8
	[Token(Token = "0x6000AA9")]
	[Address(RVA = "0xA4CF80", Offset = "0xA4C380", VA = "0x10A4CF80")]
	private void GLPLLKLPLDH()
	{
		if (base.isOwned)
		{
			GameObject nbidalgedak = this.NBIDALGEDAK;
			bool flag;
			if (!flag)
			{
				Actor actor = this.BBMIADBOBCB.actorParent.actor;
				bool flag2;
				if (flag2)
				{
					CharacterModelData characterModelData = this.BBMIADBOBCB.actorParent.actor.characterModelData;
					bool flag3;
					if (flag3)
					{
						CharacterModelData characterModelData2 = this.BBMIADBOBCB.actorParent.actor.characterModelData;
						float fbnegjbamlj = this.FBNEGJBAMLJ;
						float hlepafjnihm = this.HLEPAFJNIHM;
						float deltaTime = Time.deltaTime;
						float hlepafjnihm2 = hlepafjnihm;
						this.HLEPAFJNIHM = hlepafjnihm2;
						this.HLEPAFJNIHM = 1633f;
						if (!this.OEIMGGBPCKO)
						{
							this.BBMIADBOBCB.actorParent.actor.RequestDeathOrRespawn(true);
							float hlepafjnihm3 = this.HLEPAFJNIHM;
							this.OEIMGGBPCKO = false;
							CanvasGroup healthBarUI = this.KNMNPDMKMFF.healthBarUI;
							CanvasGroup healthBarUI2 = this.KNMNPDMKMFF.healthBarUI;
							this.HLEPAFJNIHM = 22f;
							this.OEIMGGBPCKO = true;
						}
						ulong num;
						ulong fbnegjbamlj2 = num;
						MainMechanics knmnpdmkmff = this.KNMNPDMKMFF;
						this.FBNEGJBAMLJ = (float)fbnegjbamlj2;
						Image healthBar = knmnpdmkmff.healthBar;
						float fillAmount = this.KNMNPDMKMFF.healthBarWhite.m_FillAmount;
						float deltaTime2 = Time.deltaTime;
						return;
					}
				}
				this.KNMNPDMKMFF.healthBarUI.alpha = 0f;
				return;
			}
			Vector3 zero = Vector3.zero;
			Vector3 zero2 = Vector3.zero;
			int @int = ObscuredPrefs.GetInt("profanity-blacklist", 1);
			int length = this.KNMNPDMKMFF.startLocations.Length;
			if ((uint)1 < (uint)length)
			{
				GameObject gameObject;
				float z = gameObject.transform.position.z;
				Vector3 eulerAngles = gameObject.transform.eulerAngles;
				if (GameObject.FindWithTag("4"))
				{
					GameObject gameObject2 = GameObject.FindWithTag("!");
				}
				Transform transform = this.playerPrefab;
				Vector3 zero3 = Vector3.zero;
				Transform transform2;
				GameObject gameObject3 = transform2.gameObject;
				this.NBIDALGEDAK = gameObject3;
				gameObject3.transform.Find("_ScaleOffsetRes").GetComponent<CameraController>().SetRotationAngles(0f, 0f);
				Transform transform3 = this.NBIDALGEDAK.transform.Find("_BlurScale");
				Vector3 localEulerAngles;
				transform3.localEulerAngles = localEulerAngles;
				PlayerController component = this.NBIDALGEDAK.GetComponent<PlayerController>();
				this.BBMIADBOBCB = component;
				component.playerData = this;
				return;
			}
			throw new IndexOutOfRangeException();
		}
	}

	// Token: 0x06000AAA RID: 2730 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000AAA")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void NPFJNIOAMBC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000AAB RID: 2731 RVA: 0x00049128 File Offset: 0x00047328
	[Token(Token = "0x6000AAB")]
	[Address(RVA = "0xA4B520", Offset = "0xA4A920", VA = "0x10A4B520")]
	public void CBJKEMJCBFP(NetworkConnection GDPPLHOADIF, NetworkIdentity BJHFAPEGOEH, string EIJENNIHPLI, bool HKDLBEKKKJJ)
	{
	}

	// Token: 0x06000AAC RID: 2732 RVA: 0x00049138 File Offset: 0x00047338
	[Token(Token = "0x6000AAC")]
	[Address(RVA = "0xA4AAA0", Offset = "0xA49EA0", VA = "0x10A4AAA0")]
	protected static void ANBFIDPNLCG(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		string text = AFFOKNMECNJ.ReadString();
		bool flag = AFFOKNMECNJ.ReadBool();
	}

	// Token: 0x06000AAD RID: 2733 RVA: 0x00049164 File Offset: 0x00047364
	[Token(Token = "0x6000AAD")]
	[Address(RVA = "0xA4FF70", Offset = "0xA4F370", VA = "0x10A4FF70")]
	protected static void LMDMLAKJMHI(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		string text = AFFOKNMECNJ.ReadString();
		bool flag = AFFOKNMECNJ.ReadBool();
	}

	// Token: 0x06000AAE RID: 2734 RVA: 0x00049190 File Offset: 0x00047390
	[Token(Token = "0x6000AAE")]
	[Address(RVA = "0xA4E0B0", Offset = "0xA4D4B0", VA = "0x10A4E0B0")]
	protected static void IFFLPLEDJIF(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		string text = AFFOKNMECNJ.ReadString();
		bool flag = AFFOKNMECNJ.ReadBool();
		Transform transform;
		GameObject gameObject = transform.gameObject;
		NetworkConnectionToClient connectionToClient = EJHILPCIFDP.connectionToClient;
		NetworkServer.Spawn(gameObject, connectionToClient);
		NetworkConnectionToClient connectionToClient2 = EJHILPCIFDP.connectionToClient;
		NetworkIdentity component = gameObject.GetComponent<NetworkIdentity>();
	}

	// Token: 0x06000AAF RID: 2735 RVA: 0x000491E4 File Offset: 0x000473E4
	[Token(Token = "0x6000AAF")]
	[Address(RVA = "0xA505F0", Offset = "0xA4F9F0", VA = "0x10A505F0")]
	protected static void MJMJCNFHHGB(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		string text = AFFOKNMECNJ.ReadString();
		bool flag = AFFOKNMECNJ.ReadBool();
		Transform transform;
		GameObject gameObject = transform.gameObject;
		NetworkConnectionToClient connectionToClient = EJHILPCIFDP.connectionToClient;
		NetworkServer.Spawn(gameObject, connectionToClient);
		NetworkConnectionToClient connectionToClient2 = EJHILPCIFDP.connectionToClient;
		NetworkIdentity component = gameObject.GetComponent<NetworkIdentity>();
	}

	// Token: 0x06000AB0 RID: 2736 RVA: 0x00049238 File Offset: 0x00047438
	[Token(Token = "0x6000AB0")]
	[Address(RVA = "0xA4A710", Offset = "0xA49B10", VA = "0x10A4A710")]
	private void AHJJOJPNACA()
	{
		GameObject gameObject;
		do
		{
			gameObject = GameObject.FindWithTag("_WaterShallowColor");
		}
		while (gameObject == 0);
		MainMechanics component = gameObject.GetComponent<MainMechanics>();
		this.KNMNPDMKMFF = component;
	}

	// Token: 0x06000AB1 RID: 2737 RVA: 0x00049264 File Offset: 0x00047464
	[Token(Token = "0x6000AB1")]
	[Address(RVA = "0xA51690", Offset = "0xA50A90", VA = "0x10A51690")]
	[Command]
	public void RequestActorObject(string EIJENNIHPLI, bool HKDLBEKKKJJ)
	{
	}

	// Token: 0x06000AB2 RID: 2738 RVA: 0x00049274 File Offset: 0x00047474
	[Token(Token = "0x6000AB2")]
	[Address(RVA = "0xA4E020", Offset = "0xA4D420", VA = "0x10A4E020")]
	public void IBEGKMFGDNP(string EIJENNIHPLI, bool HKDLBEKKKJJ)
	{
	}

	// Token: 0x06000AB3 RID: 2739 RVA: 0x00049284 File Offset: 0x00047484
	[Token(Token = "0x6000AB3")]
	[Address(RVA = "0xA4B800", Offset = "0xA4AC00", VA = "0x10A4B800")]
	protected void CKJNOAMCJOG(string EIJENNIHPLI, bool HKDLBEKKKJJ)
	{
		Transform transform = this.actorPrefab;
		Transform transform2;
		GameObject gameObject = transform2.gameObject;
		NetworkConnectionToClient connectionToClient = base.connectionToClient;
		NetworkServer.Spawn(gameObject, connectionToClient);
		NetworkConnectionToClient connectionToClient2 = base.connectionToClient;
		NetworkIdentity component = gameObject.GetComponent<NetworkIdentity>();
		this.CBJKEMJCBFP(connectionToClient2, component, EIJENNIHPLI, HKDLBEKKKJJ);
	}

	// Token: 0x06000AB4 RID: 2740 RVA: 0x000492D0 File Offset: 0x000474D0
	[Token(Token = "0x6000AB4")]
	[Address(RVA = "0xA50BF0", Offset = "0xA4FFF0", VA = "0x10A50BF0")]
	protected void NLJMFPLABMI(NetworkConnection GDPPLHOADIF, NetworkIdentity BJHFAPEGOEH, string EIJENNIHPLI, bool HKDLBEKKKJJ)
	{
		if (GameObject.Find(EIJENNIHPLI))
		{
			GameObject.Find(EIJENNIHPLI).GetComponent<ActorParent>().SetActorObject(BJHFAPEGOEH);
			Actor actor = this.playerActor;
			bool flag;
			if (flag)
			{
				Actor component = BJHFAPEGOEH.GetComponent<Actor>();
				this.playerActor = component;
			}
		}
	}

	// Token: 0x06000AB5 RID: 2741 RVA: 0x0004931C File Offset: 0x0004751C
	[Token(Token = "0x6000AB5")]
	[Address(RVA = "0xA4BD40", Offset = "0xA4B140", VA = "0x10A4BD40")]
	private void DFDHAABLJBM()
	{
		GameObject gameObject;
		do
		{
			gameObject = GameObject.FindWithTag("MapNameText");
		}
		while (gameObject == 0);
		MainMechanics component = gameObject.GetComponent<MainMechanics>();
		this.KNMNPDMKMFF = component;
	}

	// Token: 0x06000AB6 RID: 2742 RVA: 0x00049348 File Offset: 0x00047548
	[Token(Token = "0x6000AB6")]
	[Address(RVA = "0xA517B0", Offset = "0xA50BB0", VA = "0x10A517B0")]
	private void Start()
	{
		GameObject gameObject = base.gameObject;
		NetworkIdentity <netIdentity>k__BackingField = this.<netIdentity>k__BackingField;
		string str;
		string name = "[PLAYER]" + str;
		gameObject.name = name;
		if (GameObject.Find("[PLAYERS]"))
		{
			Transform transform = base.transform;
			Transform transform2 = GameObject.Find("[PLAYERS]").transform;
			transform.parent = transform2;
		}
		if (!base.isOwned)
		{
			base.transform.tag = "OtherPlayerData";
			return;
		}
		Transform transform3;
		transform3.tag = "PlayerData";
	}

	// Token: 0x06000AB7 RID: 2743 RVA: 0x000493D8 File Offset: 0x000475D8
	[Token(Token = "0x6000AB7")]
	[Address(RVA = "0xA4F370", Offset = "0xA4E770", VA = "0x10A4F370")]
	public void KJCANDKAJNC(string EIJENNIHPLI, bool HKDLBEKKKJJ)
	{
	}

	// Token: 0x06000AB8 RID: 2744 RVA: 0x000493E8 File Offset: 0x000475E8
	[Token(Token = "0x6000AB8")]
	[Address(RVA = "0xA4DF00", Offset = "0xA4D300", VA = "0x10A4DF00")]
	public void HNIOLAAIKKL(string EIJENNIHPLI, bool HKDLBEKKKJJ)
	{
	}

	// Token: 0x06000AB9 RID: 2745 RVA: 0x000493F8 File Offset: 0x000475F8
	[Token(Token = "0x6000AB9")]
	[Address(RVA = "0xA4C710", Offset = "0xA4BB10", VA = "0x10A4C710")]
	public void EFFCJLIHPCI(string EIJENNIHPLI, bool HKDLBEKKKJJ)
	{
	}

	// Token: 0x06000ABA RID: 2746 RVA: 0x00049408 File Offset: 0x00047608
	[Token(Token = "0x6000ABA")]
	[Address(RVA = "0xA4A550", Offset = "0xA49950", VA = "0x10A4A550")]
	protected static void AEGBEGLABCB(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		string text = AFFOKNMECNJ.ReadString();
		bool flag = AFFOKNMECNJ.ReadBool();
	}

	// Token: 0x06000ABB RID: 2747 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000ABB")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void PNLJNHJHKKO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x0400022A RID: 554
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400022A")]
	[HideInInspector]
	public string playerName;

	// Token: 0x0400022B RID: 555
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x400022B")]
	public Transform actorPrefab;

	// Token: 0x0400022C RID: 556
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400022C")]
	public Transform playerPrefab;

	// Token: 0x0400022D RID: 557
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x400022D")]
	private GameObject NBIDALGEDAK;

	// Token: 0x0400022E RID: 558
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400022E")]
	private PlayerController BBMIADBOBCB;

	// Token: 0x0400022F RID: 559
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x400022F")]
	[HideInInspector]
	public Actor playerActor;

	// Token: 0x04000230 RID: 560
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000230")]
	private MainMechanics KNMNPDMKMFF;

	// Token: 0x04000231 RID: 561
	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x4000231")]
	private float FBNEGJBAMLJ = 1f;

	// Token: 0x04000232 RID: 562
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000232")]
	private float HLEPAFJNIHM;

	// Token: 0x04000233 RID: 563
	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x4000233")]
	private bool OEIMGGBPCKO;
}
