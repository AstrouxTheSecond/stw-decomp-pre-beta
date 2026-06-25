using System;
using Cpp2IlInjected;
using Mono;
using UnityEngine;

// Token: 0x02000067 RID: 103
[Token(Token = "0x2000067")]
[ExecuteInEditMode]
[Attribute(Name = "AddComponentMenu", RVA = "0x27140", Offset = "0x26540")]
public class CameraFilterPack_Edge_Edge_filter : MonoBehaviour
{
	// Token: 0x06001258 RID: 4696 RVA: 0x000726E0 File Offset: 0x000708E0
	[Token(Token = "0x6001258")]
	[Address(RVA = "0xDF9740", Offset = "0xDF8B40", VA = "0x10DF9740")]
	private void MCACCFHMIIJ()
	{
		CameraFilterPack_Edge_Edge_filter.ChangeRedAmplifier = this.RedAmplifier;
		CameraFilterPack_Edge_Edge_filter.ChangeGreenAmplifier = this.GreenAmplifier;
		CameraFilterPack_Edge_Edge_filter.ChangeBlueAmplifier = this.BlueAmplifier;
		Shader scshader = Shader.Find("_Green_C");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001259 RID: 4697 RVA: 0x00072730 File Offset: 0x00070930
	[Token(Token = "0x6001259")]
	[Address(RVA = "0xDF8D90", Offset = "0xDF8190", VA = "0x10DF8D90")]
	private void HKHIBHNDGCF()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600125A RID: 4698 RVA: 0x00072758 File Offset: 0x00070958
	[Token(Token = "0x600125A")]
	[Address(RVA = "0xDF9240", Offset = "0xDF8640", VA = "0x10DF9240")]
	private void JPDCCAOPEDF()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600125B RID: 4699 RVA: 0x00072780 File Offset: 0x00070980
	[Token(Token = "0x600125B")]
	[Address(RVA = "0xDF97C0", Offset = "0xDF8BC0", VA = "0x10DF97C0")]
	private Material MDAPMLMGOCJ()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)69L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x0600125C RID: 4700 RVA: 0x000727C4 File Offset: 0x000709C4
	[Token(Token = "0x600125C")]
	[Address(RVA = "0xDF83F0", Offset = "0xDF77F0", VA = "0x10DF83F0")]
	private void AJEDJMMHPBG()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600125D RID: 4701 RVA: 0x000727EC File Offset: 0x000709EC
	[Token(Token = "0x600125D")]
	[Address(RVA = "0xDF9FB0", Offset = "0xDF93B0", VA = "0x10DF9FB0")]
	private Material NGOFFLDLPGC()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)101L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x0600125E RID: 4702 RVA: 0x00072830 File Offset: 0x00070A30
	[Token(Token = "0x600125E")]
	[Address(RVA = "0xDFAAD0", Offset = "0xDF9ED0", VA = "0x10DFAAD0")]
	private void PLMPGOFEIKD()
	{
		if (Application.isPlaying)
		{
			float changeRedAmplifier = CameraFilterPack_Edge_Edge_filter.ChangeRedAmplifier;
			this.RedAmplifier = changeRedAmplifier;
			float changeGreenAmplifier = CameraFilterPack_Edge_Edge_filter.ChangeGreenAmplifier;
			this.GreenAmplifier = changeGreenAmplifier;
			float changeBlueAmplifier = CameraFilterPack_Edge_Edge_filter.ChangeBlueAmplifier;
			this.BlueAmplifier = changeBlueAmplifier;
		}
	}

	// Token: 0x0600125F RID: 4703 RVA: 0x0007286C File Offset: 0x00070A6C
	[Token(Token = "0x600125F")]
	[Address(RVA = "0xDF8510", Offset = "0xDF7910", VA = "0x10DF8510")]
	private void BEJOBANBGGO()
	{
		CameraFilterPack_Edge_Edge_filter.ChangeRedAmplifier = this.RedAmplifier;
		CameraFilterPack_Edge_Edge_filter.ChangeGreenAmplifier = this.GreenAmplifier;
		CameraFilterPack_Edge_Edge_filter.ChangeBlueAmplifier = this.BlueAmplifier;
		Shader scshader = Shader.Find("IsStrafing");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06001260 RID: 4704 RVA: 0x000728BC File Offset: 0x00070ABC
	[Token(Token = "0x6001260")]
	[Address(RVA = "0xDFAD90", Offset = "0xDFA190", VA = "0x10DFAD90")]
	private void Start()
	{
		CameraFilterPack_Edge_Edge_filter.ChangeRedAmplifier = this.RedAmplifier;
		CameraFilterPack_Edge_Edge_filter.ChangeGreenAmplifier = this.GreenAmplifier;
		CameraFilterPack_Edge_Edge_filter.ChangeBlueAmplifier = this.BlueAmplifier;
		Shader scshader = Shader.Find("CameraFilterPack/Edge_Edge_filter");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001261 RID: 4705 RVA: 0x0007290C File Offset: 0x00070B0C
	[Token(Token = "0x6001261")]
	[Address(RVA = "0xDFAB30", Offset = "0xDF9F30", VA = "0x10DFAB30")]
	private void PPJDAFMDAAK(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 1104f)
		{
			this.FOIGFDCKBGP = 867f;
		}
		Material material = this.MDAPMLMGOCJ();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("System.Void SceneMechanics::ChangeMusicSandbox(System.Int32)", 0f);
		Material material2 = this.MNAHOCOHHIM();
		float redAmplifier = this.RedAmplifier;
		material2.SetFloat("HideChat", 0f);
		Material material3 = this.NGOFFLDLPGC();
		float greenAmplifier = this.GreenAmplifier;
		material3.SetFloat("Attempt change to ", 0f);
		Material material4 = this.GJLMAMHDLEB();
		float blueAmplifier = this.BlueAmplifier;
		material4.SetFloat("[WEBGL-OPTIMIZATION]", 0f);
		Material material5 = this.MDAPMLMGOCJ();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.MNAHOCOHHIM();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001262 RID: 4706 RVA: 0x00072A0C File Offset: 0x00070C0C
	[Token(Token = "0x6001262")]
	[Address(RVA = "0xDFA9F0", Offset = "0xDF9DF0", VA = "0x10DFA9F0")]
	private void PKCDHGGFFFA()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001263 RID: 4707 RVA: 0x00072A34 File Offset: 0x00070C34
	[Token(Token = "0x6001263")]
	[Address(RVA = "0xDF9ED0", Offset = "0xDF92D0", VA = "0x10DF9ED0")]
	private void NBCFHHPFDDD()
	{
		CameraFilterPack_Edge_Edge_filter.ChangeRedAmplifier = this.RedAmplifier;
		CameraFilterPack_Edge_Edge_filter.ChangeGreenAmplifier = this.GreenAmplifier;
		CameraFilterPack_Edge_Edge_filter.ChangeBlueAmplifier = this.BlueAmplifier;
	}

	// Token: 0x06001264 RID: 4708 RVA: 0x00072A64 File Offset: 0x00070C64
	[Token(Token = "0x6001264")]
	[Address(RVA = "0xDF8B80", Offset = "0xDF7F80", VA = "0x10DF8B80")]
	private void GHMFGJIKOAH()
	{
		CameraFilterPack_Edge_Edge_filter.ChangeRedAmplifier = this.RedAmplifier;
		CameraFilterPack_Edge_Edge_filter.ChangeGreenAmplifier = this.GreenAmplifier;
		CameraFilterPack_Edge_Edge_filter.ChangeBlueAmplifier = this.BlueAmplifier;
		Shader scshader = Shader.Find("_DotSize");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06001265 RID: 4709 RVA: 0x00072AB4 File Offset: 0x00070CB4
	[Token(Token = "0x6001265")]
	[Address(RVA = "0xDF8E80", Offset = "0xDF8280", VA = "0x10DF8E80")]
	private void IFPHAKBMAGM()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001266 RID: 4710 RVA: 0x00072ADC File Offset: 0x00070CDC
	[Token(Token = "0x6001266")]
	[Address(RVA = "0xDF8480", Offset = "0xDF7880", VA = "0x10DF8480")]
	private void AOPHBJCKKLH()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001267 RID: 4711 RVA: 0x00072B04 File Offset: 0x00070D04
	[Token(Token = "0x6001267")]
	[Address(RVA = "0xDFA8D0", Offset = "0xDF9CD0", VA = "0x10DFA8D0")]
	private void PEINFNLMDBB()
	{
		CameraFilterPack_Edge_Edge_filter.ChangeRedAmplifier = this.RedAmplifier;
		CameraFilterPack_Edge_Edge_filter.ChangeGreenAmplifier = this.GreenAmplifier;
		CameraFilterPack_Edge_Edge_filter.ChangeBlueAmplifier = this.BlueAmplifier;
	}

	// Token: 0x06001268 RID: 4712 RVA: 0x00072B34 File Offset: 0x00070D34
	[Token(Token = "0x6001268")]
	[Address(RVA = "0xDF9F20", Offset = "0xDF9320", VA = "0x10DF9F20")]
	private void NEFMIPCAHGI()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001269 RID: 4713 RVA: 0x00072B5C File Offset: 0x00070D5C
	[Token(Token = "0x6001269")]
	[Address(RVA = "0xDF86B0", Offset = "0xDF7AB0", VA = "0x10DF86B0")]
	private Material CGAKEEBPJJM()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-68L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x0600126A RID: 4714 RVA: 0x00072BA0 File Offset: 0x00070DA0
	[Token(Token = "0x600126A")]
	[Address(RVA = "0xDFA590", Offset = "0xDF9990", VA = "0x10DFA590")]
	private void OnDisable()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600126B RID: 4715 RVA: 0x00072BC8 File Offset: 0x00070DC8
	[Token(Token = "0x600126B")]
	[Address(RVA = "0xDFA920", Offset = "0xDF9D20", VA = "0x10DFA920")]
	private void PHLILFCGNGF()
	{
		CameraFilterPack_Edge_Edge_filter.ChangeRedAmplifier = this.RedAmplifier;
		CameraFilterPack_Edge_Edge_filter.ChangeGreenAmplifier = this.GreenAmplifier;
		CameraFilterPack_Edge_Edge_filter.ChangeBlueAmplifier = this.BlueAmplifier;
	}

	// Token: 0x0600126C RID: 4716 RVA: 0x00072BF8 File Offset: 0x00070DF8
	[Token(Token = "0x600126C")]
	[Address(RVA = "0xDF8FD0", Offset = "0xDF83D0", VA = "0x10DF8FD0")]
	private Material JACDJIOOLOD()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-52L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x0600126D RID: 4717 RVA: 0x00072C3C File Offset: 0x00070E3C
	[Token(Token = "0x600126D")]
	[Address(RVA = "0xDF93F0", Offset = "0xDF87F0", VA = "0x10DF93F0")]
	private void LEFEKEAFMAJ()
	{
		CameraFilterPack_Edge_Edge_filter.ChangeRedAmplifier = this.RedAmplifier;
		CameraFilterPack_Edge_Edge_filter.ChangeGreenAmplifier = this.GreenAmplifier;
		CameraFilterPack_Edge_Edge_filter.ChangeBlueAmplifier = this.BlueAmplifier;
	}

	// Token: 0x0600126E RID: 4718 RVA: 0x00072C6C File Offset: 0x00070E6C
	[Token(Token = "0x600126E")]
	[Address(RVA = "0xDFA620", Offset = "0xDF9A20", VA = "0x10DFA620")]
	private void OnRenderImage(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 100f)
		{
			this.FOIGFDCKBGP = 0f;
		}
		Material material = this.GGAPELFPMPD;
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_TimeX", 0f);
		Material material2 = this.GGAPELFPMPD;
		float redAmplifier = this.RedAmplifier;
		material2.SetFloat("_RedAmplifier", 0f);
		Material material3 = this.GGAPELFPMPD;
		float greenAmplifier = this.GreenAmplifier;
		material3.SetFloat("_GreenAmplifier", 0f);
		Material material4 = this.GGAPELFPMPD;
		float blueAmplifier = this.BlueAmplifier;
		material4.SetFloat("_BlueAmplifier", 0f);
		Material material5 = this.GGAPELFPMPD;
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.GGAPELFPMPD;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600126F RID: 4719 RVA: 0x00072D6C File Offset: 0x00070F6C
	[Token(Token = "0x600126F")]
	[Address(RVA = "0xDFA3A0", Offset = "0xDF97A0", VA = "0x10DFA3A0")]
	private void OFEEACNPCAJ()
	{
		CameraFilterPack_Edge_Edge_filter.ChangeRedAmplifier = this.RedAmplifier;
		CameraFilterPack_Edge_Edge_filter.ChangeGreenAmplifier = this.GreenAmplifier;
		CameraFilterPack_Edge_Edge_filter.ChangeBlueAmplifier = this.BlueAmplifier;
		Shader scshader = Shader.Find("MRTBlending");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001270 RID: 4720 RVA: 0x00072DBC File Offset: 0x00070FBC
	[Token(Token = "0x6001270")]
	[Address(RVA = "0xDF8AB0", Offset = "0xDF7EB0", VA = "0x10DF8AB0")]
	private void FLAEGCDDDPN()
	{
		CameraFilterPack_Edge_Edge_filter.ChangeRedAmplifier = this.RedAmplifier;
		CameraFilterPack_Edge_Edge_filter.ChangeGreenAmplifier = this.GreenAmplifier;
		CameraFilterPack_Edge_Edge_filter.ChangeBlueAmplifier = this.BlueAmplifier;
	}

	// Token: 0x06001271 RID: 4721 RVA: 0x00072DEC File Offset: 0x00070FEC
	[Token(Token = "0x6001271")]
	[Address(RVA = "0xDF8F70", Offset = "0xDF8370", VA = "0x10DF8F70")]
	private void IOCMBFKBCCM()
	{
		if (Application.isPlaying)
		{
			float changeRedAmplifier = CameraFilterPack_Edge_Edge_filter.ChangeRedAmplifier;
			this.RedAmplifier = changeRedAmplifier;
			float changeGreenAmplifier = CameraFilterPack_Edge_Edge_filter.ChangeGreenAmplifier;
			this.GreenAmplifier = changeGreenAmplifier;
			float changeBlueAmplifier = CameraFilterPack_Edge_Edge_filter.ChangeBlueAmplifier;
			this.BlueAmplifier = changeBlueAmplifier;
		}
	}

	// Token: 0x06001272 RID: 4722 RVA: 0x00072E28 File Offset: 0x00071028
	[Token(Token = "0x6001272")]
	[Address(RVA = "0xDF9DA0", Offset = "0xDF91A0", VA = "0x10DF9DA0")]
	private Material MNAHOCOHHIM()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-87L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001273 RID: 4723 RVA: 0x00072E6C File Offset: 0x0007106C
	[Token(Token = "0x6001273")]
	[Address(RVA = "0xDF9860", Offset = "0xDF8C60", VA = "0x10DF9860")]
	private void MMDCEPFMKJK(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 260f)
		{
			this.FOIGFDCKBGP = 1186f;
		}
		Material material = this.OBPDBMOIIIN();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("mm':'ss", 0f);
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag2;
		if (flag2)
		{
			Material material2 = new Material(this.SCShader);
			this.LGOAMFKNNBF = material2;
			material2.hideFlags = (HideFlags)((ulong)108L);
		}
		Material lgoamfknnbf2 = this.LGOAMFKNNBF;
		float redAmplifier = this.RedAmplifier;
		lgoamfknnbf2.SetFloat("_Contrast", 0f);
		Material material3 = this.GJLMAMHDLEB();
		float greenAmplifier = this.GreenAmplifier;
		material3.SetFloat("PlayerName", 0f);
		Material material4 = this.NGOFFLDLPGC();
		float blueAmplifier = this.BlueAmplifier;
		material4.SetFloat("_AO_SmallOcclusionTexture", 0f);
		Material material5 = this.JACDJIOOLOD();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.DJGLJKEHDFG();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001274 RID: 4724 RVA: 0x00072F98 File Offset: 0x00071198
	[Token(Token = "0x6001274")]
	[Address(RVA = "0xDF87F0", Offset = "0xDF7BF0", VA = "0x10DF87F0")]
	private void EBKCOAGKMDN(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 1827f)
		{
			this.FOIGFDCKBGP = 1164f;
		}
		Material material = this.GLLCIFEFMDE();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_Value4", 0f);
		Material material2 = this.JACDJIOOLOD();
		float redAmplifier = this.RedAmplifier;
		material2.SetFloat("", 0f);
		Material material3 = this.CGAKEEBPJJM();
		float greenAmplifier = this.GreenAmplifier;
		material3.SetFloat("LOBBY - ", 0f);
		Material material4 = this.CGAKEEBPJJM();
		float blueAmplifier = this.BlueAmplifier;
		material4.SetFloat("", 0f);
		Material material5 = this.MNAHOCOHHIM();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.GJLMAMHDLEB();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001275 RID: 4725 RVA: 0x00073098 File Offset: 0x00071298
	[Token(Token = "0x6001275")]
	[Address(RVA = "0xDF8310", Offset = "0xDF7710", VA = "0x10DF8310")]
	private void AFGLDOGHLJG()
	{
		CameraFilterPack_Edge_Edge_filter.ChangeRedAmplifier = this.RedAmplifier;
		CameraFilterPack_Edge_Edge_filter.ChangeGreenAmplifier = this.GreenAmplifier;
		CameraFilterPack_Edge_Edge_filter.ChangeBlueAmplifier = this.BlueAmplifier;
	}

	// Token: 0x06001276 RID: 4726 RVA: 0x000730C8 File Offset: 0x000712C8
	[Token(Token = "0x6001276")]
	[Address(RVA = "0xDF92D0", Offset = "0xDF86D0", VA = "0x10DF92D0")]
	private void LDGGALIDJLM()
	{
		CameraFilterPack_Edge_Edge_filter.ChangeRedAmplifier = this.RedAmplifier;
		CameraFilterPack_Edge_Edge_filter.ChangeGreenAmplifier = this.GreenAmplifier;
		CameraFilterPack_Edge_Edge_filter.ChangeBlueAmplifier = this.BlueAmplifier;
		Shader scshader = Shader.Find("Hidden/Post FX/Fog");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001277 RID: 4727 RVA: 0x00073118 File Offset: 0x00071318
	[Token(Token = "0x6001277")]
	[Address(RVA = "0xDF8C00", Offset = "0xDF8000", VA = "0x10DF8C00")]
	private Material GJLMAMHDLEB()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-69L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001278 RID: 4728 RVA: 0x0007315C File Offset: 0x0007135C
	[Token(Token = "0x6001278")]
	[Address(RVA = "0xDFA880", Offset = "0xDF9C80", VA = "0x10DFA880")]
	private void OnValidate()
	{
		CameraFilterPack_Edge_Edge_filter.ChangeRedAmplifier = this.RedAmplifier;
		CameraFilterPack_Edge_Edge_filter.ChangeGreenAmplifier = this.GreenAmplifier;
		CameraFilterPack_Edge_Edge_filter.ChangeBlueAmplifier = this.BlueAmplifier;
	}

	// Token: 0x06001279 RID: 4729 RVA: 0x0007318C File Offset: 0x0007138C
	[Token(Token = "0x6001279")]
	[Address(RVA = "0xDF8A50", Offset = "0xDF7E50", VA = "0x10DF8A50")]
	private void FELDIFINPON()
	{
		if (Application.isPlaying)
		{
			float changeRedAmplifier = CameraFilterPack_Edge_Edge_filter.ChangeRedAmplifier;
			this.RedAmplifier = changeRedAmplifier;
			float changeGreenAmplifier = CameraFilterPack_Edge_Edge_filter.ChangeGreenAmplifier;
			this.GreenAmplifier = changeGreenAmplifier;
			float changeBlueAmplifier = CameraFilterPack_Edge_Edge_filter.ChangeBlueAmplifier;
			this.BlueAmplifier = changeBlueAmplifier;
		}
	}

	// Token: 0x0600127A RID: 4730 RVA: 0x000731C8 File Offset: 0x000713C8
	[Token(Token = "0x600127A")]
	[Address(RVA = "0xDF8E20", Offset = "0xDF8220", VA = "0x10DF8E20")]
	private void HPPCOBHICCM()
	{
		if (Application.isPlaying)
		{
			float changeRedAmplifier = CameraFilterPack_Edge_Edge_filter.ChangeRedAmplifier;
			this.RedAmplifier = changeRedAmplifier;
			float changeGreenAmplifier = CameraFilterPack_Edge_Edge_filter.ChangeGreenAmplifier;
			this.GreenAmplifier = changeGreenAmplifier;
			float changeBlueAmplifier = CameraFilterPack_Edge_Edge_filter.ChangeBlueAmplifier;
			this.BlueAmplifier = changeBlueAmplifier;
		}
	}

	// Token: 0x17000039 RID: 57
	// (get) Token: 0x0600127B RID: 4731 RVA: 0x00073204 File Offset: 0x00071404
	[Token(Token = "0x17000039")]
	private Material GGAPELFPMPD
	{
		[Token(Token = "0x600127B")]
		[Address(RVA = "0xDF9110", Offset = "0xDF8510", VA = "0x10DF9110")]
		get
		{
			Material lgoamfknnbf = this.LGOAMFKNNBF;
			bool flag;
			if (flag)
			{
				Material material = new Material(this.SCShader);
				this.LGOAMFKNNBF = material;
				material.hideFlags = (HideFlags)((ulong)61L);
			}
			return this.LGOAMFKNNBF;
		}
	}

	// Token: 0x0600127C RID: 4732 RVA: 0x00073248 File Offset: 0x00071448
	[Token(Token = "0x600127C")]
	[Address(RVA = "0xDFA050", Offset = "0xDF9450", VA = "0x10DFA050")]
	private void NHCMMCIODJK(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 1558f)
		{
			this.FOIGFDCKBGP = 1215f;
		}
		Material material = this.DJGLJKEHDFG();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_TimeX", 0f);
		Material material2 = this.DJGLJKEHDFG();
		float redAmplifier = this.RedAmplifier;
		material2.SetFloat("_FXColor", 0f);
		Material material3 = this.JFIKMFAFHGF();
		float greenAmplifier = this.GreenAmplifier;
		material3.SetFloat("_Fresnelexponent", 0f);
		Material material4 = this.CGAKEEBPJJM();
		float blueAmplifier = this.BlueAmplifier;
		material4.SetFloat("RoomNameText", 0f);
		Material material5 = this.OBPDBMOIIIN();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.NGOFFLDLPGC();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600127D RID: 4733 RVA: 0x00073348 File Offset: 0x00071548
	[Token(Token = "0x600127D")]
	[Address(RVA = "0xDFA970", Offset = "0xDF9D70", VA = "0x10DFA970")]
	private void PJJCFDEOGHN()
	{
		CameraFilterPack_Edge_Edge_filter.ChangeRedAmplifier = this.RedAmplifier;
		CameraFilterPack_Edge_Edge_filter.ChangeGreenAmplifier = this.GreenAmplifier;
		CameraFilterPack_Edge_Edge_filter.ChangeBlueAmplifier = this.BlueAmplifier;
		Shader scshader = Shader.Find("BEAUTIFY_TONEMAP_ACES");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x0600127E RID: 4734 RVA: 0x00073398 File Offset: 0x00071598
	[Token(Token = "0x600127E")]
	[Address(RVA = "0xDF8CA0", Offset = "0xDF80A0", VA = "0x10DF8CA0")]
	private Material GLLCIFEFMDE()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)105L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x0600127F RID: 4735 RVA: 0x000733DC File Offset: 0x000715DC
	[Token(Token = "0x600127F")]
	[Address(RVA = "0xDFA480", Offset = "0xDF9880", VA = "0x10DFA480")]
	private void OIPHOPNNHEB()
	{
		CameraFilterPack_Edge_Edge_filter.ChangeRedAmplifier = this.RedAmplifier;
		CameraFilterPack_Edge_Edge_filter.ChangeGreenAmplifier = this.GreenAmplifier;
		CameraFilterPack_Edge_Edge_filter.ChangeBlueAmplifier = this.BlueAmplifier;
		Shader scshader = Shader.Find("Flashlight_Light");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001280 RID: 4736 RVA: 0x0007342C File Offset: 0x0007162C
	[Token(Token = "0x6001280")]
	[Address(RVA = "0xDF9070", Offset = "0xDF8470", VA = "0x10DF9070")]
	private Material JFIKMFAFHGF()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)83L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001281 RID: 4737 RVA: 0x00073470 File Offset: 0x00071670
	[Token(Token = "0x6001281")]
	[Address(RVA = "0xDFA500", Offset = "0xDF9900", VA = "0x10DFA500")]
	private void OLFCCCMHBGO()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001282 RID: 4738 RVA: 0x00073498 File Offset: 0x00071698
	[Token(Token = "0x6001282")]
	[Address(RVA = "0xDF8750", Offset = "0xDF7B50", VA = "0x10DF8750")]
	private Material DJGLJKEHDFG()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-82L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001283 RID: 4739 RVA: 0x000734DC File Offset: 0x000716DC
	[Token(Token = "0x6001283")]
	[Address(RVA = "0xDF8590", Offset = "0xDF7990", VA = "0x10DF8590")]
	private void BFFKEGIKMEO()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001284 RID: 4740 RVA: 0x00073504 File Offset: 0x00071704
	[Token(Token = "0x6001284")]
	[Address(RVA = "0xDF91B0", Offset = "0xDF85B0", VA = "0x10DF91B0")]
	private void JNDLHEDHFLN()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001285 RID: 4741 RVA: 0x0007352C File Offset: 0x0007172C
	[Token(Token = "0x6001285")]
	[Address(RVA = "0xDFAE70", Offset = "0xDFA270", VA = "0x10DFAE70")]
	public CameraFilterPack_Edge_Edge_filter()
	{
	}

	// Token: 0x06001286 RID: 4742 RVA: 0x00073550 File Offset: 0x00071750
	[Token(Token = "0x6001286")]
	[Address(RVA = "0xDF8B00", Offset = "0xDF7F00", VA = "0x10DF8B00")]
	private void GENMHOHMCPA()
	{
		CameraFilterPack_Edge_Edge_filter.ChangeRedAmplifier = this.RedAmplifier;
		CameraFilterPack_Edge_Edge_filter.ChangeGreenAmplifier = this.GreenAmplifier;
		CameraFilterPack_Edge_Edge_filter.ChangeBlueAmplifier = this.BlueAmplifier;
		Shader scshader = Shader.Find("Image");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001287 RID: 4743 RVA: 0x000735A0 File Offset: 0x000717A0
	[Token(Token = "0x6001287")]
	[Address(RVA = "0xDF94E0", Offset = "0xDF88E0", VA = "0x10DF94E0")]
	private void MBPNGBNEMAB(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 1601f)
		{
			this.FOIGFDCKBGP = 1328f;
		}
		Material material = this.JFIKMFAFHGF();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("System.Void SceneMechanics::ChangeMusicSandbox(System.Int32)", 0f);
		Material material2 = this.GLLCIFEFMDE();
		float redAmplifier = this.RedAmplifier;
		material2.SetFloat("CameraFilterPack/Blur_Bloom", 0f);
		Material material3 = this.MNAHOCOHHIM();
		float greenAmplifier = this.GreenAmplifier;
		material3.SetFloat("_ReflectionTexture1", 0f);
		Material material4 = this.MNAHOCOHHIM();
		float blueAmplifier = this.BlueAmplifier;
		material4.SetFloat("_MacroBlendDistance", 0f);
		Material material5 = this.OBPDBMOIIIN();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.MDAPMLMGOCJ();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001288 RID: 4744 RVA: 0x000736A0 File Offset: 0x000718A0
	[Token(Token = "0x6001288")]
	[Address(RVA = "0xDFA350", Offset = "0xDF9750", VA = "0x10DFA350")]
	private void OCJHJKDLPHP()
	{
		CameraFilterPack_Edge_Edge_filter.ChangeRedAmplifier = this.RedAmplifier;
		CameraFilterPack_Edge_Edge_filter.ChangeGreenAmplifier = this.GreenAmplifier;
		CameraFilterPack_Edge_Edge_filter.ChangeBlueAmplifier = this.BlueAmplifier;
	}

	// Token: 0x06001289 RID: 4745 RVA: 0x000736D0 File Offset: 0x000718D0
	[Token(Token = "0x6001289")]
	[Address(RVA = "0xDF9E40", Offset = "0xDF9240", VA = "0x10DF9E40")]
	private void MOPOGOIKEAE()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600128A RID: 4746 RVA: 0x000736F8 File Offset: 0x000718F8
	[Token(Token = "0x600128A")]
	[Address(RVA = "0xDF8F10", Offset = "0xDF8310", VA = "0x10DF8F10")]
	private void ILKDMKGCPMN()
	{
		if (Application.isPlaying)
		{
			float changeRedAmplifier = CameraFilterPack_Edge_Edge_filter.ChangeRedAmplifier;
			this.RedAmplifier = changeRedAmplifier;
			float changeGreenAmplifier = CameraFilterPack_Edge_Edge_filter.ChangeGreenAmplifier;
			this.GreenAmplifier = changeGreenAmplifier;
			float changeBlueAmplifier = CameraFilterPack_Edge_Edge_filter.ChangeBlueAmplifier;
			this.BlueAmplifier = changeBlueAmplifier;
		}
	}

	// Token: 0x0600128B RID: 4747 RVA: 0x00073734 File Offset: 0x00071934
	[Token(Token = "0x600128B")]
	[Address(RVA = "0xDFAA80", Offset = "0xDF9E80", VA = "0x10DFAA80")]
	private void PKJDOLHMHHM()
	{
		CameraFilterPack_Edge_Edge_filter.ChangeRedAmplifier = this.RedAmplifier;
		CameraFilterPack_Edge_Edge_filter.ChangeGreenAmplifier = this.GreenAmplifier;
		CameraFilterPack_Edge_Edge_filter.ChangeBlueAmplifier = this.BlueAmplifier;
	}

	// Token: 0x0600128C RID: 4748 RVA: 0x00073764 File Offset: 0x00071964
	[Token(Token = "0x600128C")]
	[Address(RVA = "0xDF9440", Offset = "0xDF8840", VA = "0x10DF9440")]
	private Material LIAAPOPKABG()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)108L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x0600128D RID: 4749 RVA: 0x000737A8 File Offset: 0x000719A8
	[Token(Token = "0x600128D")]
	[Address(RVA = "0xDFAE10", Offset = "0xDFA210", VA = "0x10DFAE10")]
	private void Update()
	{
		if (Application.isPlaying)
		{
			float changeRedAmplifier = CameraFilterPack_Edge_Edge_filter.ChangeRedAmplifier;
			this.RedAmplifier = changeRedAmplifier;
			float changeGreenAmplifier = CameraFilterPack_Edge_Edge_filter.ChangeGreenAmplifier;
			this.GreenAmplifier = changeGreenAmplifier;
			float changeBlueAmplifier = CameraFilterPack_Edge_Edge_filter.ChangeBlueAmplifier;
			this.BlueAmplifier = changeBlueAmplifier;
		}
	}

	// Token: 0x0600128E RID: 4750 RVA: 0x000737E4 File Offset: 0x000719E4
	[Token(Token = "0x600128E")]
	[Address(RVA = "0xDF8D40", Offset = "0xDF8140", VA = "0x10DF8D40")]
	private void GMFABGAJDOP()
	{
		CameraFilterPack_Edge_Edge_filter.ChangeRedAmplifier = this.RedAmplifier;
		CameraFilterPack_Edge_Edge_filter.ChangeGreenAmplifier = this.GreenAmplifier;
		CameraFilterPack_Edge_Edge_filter.ChangeBlueAmplifier = this.BlueAmplifier;
	}

	// Token: 0x0600128F RID: 4751 RVA: 0x00073814 File Offset: 0x00071A14
	[Token(Token = "0x600128F")]
	[Address(RVA = "0xDFA2B0", Offset = "0xDF96B0", VA = "0x10DFA2B0")]
	private Material OBPDBMOIIIN()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)16L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001290 RID: 4752 RVA: 0x00073858 File Offset: 0x00071A58
	[Token(Token = "0x6001290")]
	[Address(RVA = "0xDF8620", Offset = "0xDF7A20", VA = "0x10DF8620")]
	private void BNADOBELFCG()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001291 RID: 4753 RVA: 0x00073880 File Offset: 0x00071A80
	[Token(Token = "0x6001291")]
	[Address(RVA = "0xDF9350", Offset = "0xDF8750", VA = "0x10DF9350")]
	private Material LDLKOBCJPGN()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)75L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001292 RID: 4754 RVA: 0x000738C4 File Offset: 0x00071AC4
	[Token(Token = "0x6001292")]
	[Address(RVA = "0xDF8360", Offset = "0xDF7760", VA = "0x10DF8360")]
	private void AFHAAPHBCBC()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001293 RID: 4755 RVA: 0x000738EC File Offset: 0x00071AEC
	[Token(Token = "0x6001293")]
	[Address(RVA = "0xDF9B40", Offset = "0xDF8F40", VA = "0x10DF9B40")]
	private void MMLHAMDKOOL(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 91f)
		{
			this.FOIGFDCKBGP = 1285f;
		}
		Material material = this.GLLCIFEFMDE();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("BEAUTIFY_BLOOM_USE_DEPTH", 0f);
		Material material2 = this.JACDJIOOLOD();
		float redAmplifier = this.RedAmplifier;
		material2.SetFloat("FurColorR", 0f);
		Material material3 = this.MDAPMLMGOCJ();
		float greenAmplifier = this.GreenAmplifier;
		material3.SetFloat("_EdgeFade", 0f);
		Material material4 = this.JACDJIOOLOD();
		float blueAmplifier = this.BlueAmplifier;
		material4.SetFloat("3", 0f);
		Material material5 = this.CGAKEEBPJJM();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.JFIKMFAFHGF();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001294 RID: 4756 RVA: 0x000739EC File Offset: 0x00071BEC
	[Token(Token = "0x6001294")]
	[Address(RVA = "0xDFA420", Offset = "0xDF9820", VA = "0x10DFA420")]
	private void OFMDKHEGBJG()
	{
		if (Application.isPlaying)
		{
			float changeRedAmplifier = CameraFilterPack_Edge_Edge_filter.ChangeRedAmplifier;
			this.RedAmplifier = changeRedAmplifier;
			float changeGreenAmplifier = CameraFilterPack_Edge_Edge_filter.ChangeGreenAmplifier;
			this.GreenAmplifier = changeGreenAmplifier;
			float changeBlueAmplifier = CameraFilterPack_Edge_Edge_filter.ChangeBlueAmplifier;
			this.BlueAmplifier = changeBlueAmplifier;
		}
	}

	// Token: 0x0400031D RID: 797
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x400031D")]
	public Shader SCShader;

	// Token: 0x0400031E RID: 798
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400031E")]
	private float FOIGFDCKBGP = 1f;

	// Token: 0x0400031F RID: 799
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400031F")]
	private Vector4 JJFIFJJMGGK;

	// Token: 0x04000320 RID: 800
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000320")]
	private Material LGOAMFKNNBF;

	// Token: 0x04000321 RID: 801
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000321")]
	[Attribute(Name = "RangeAttribute", RVA = "0x25D60", Offset = "0x25160")]
	public float RedAmplifier;

	// Token: 0x04000322 RID: 802
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000322")]
	[Attribute(Name = "RangeAttribute", RVA = "0x25D60", Offset = "0x25160")]
	public float GreenAmplifier = 2f;

	// Token: 0x04000323 RID: 803
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000323")]
	[Attribute(Name = "RangeAttribute", RVA = "0x25D60", Offset = "0x25160")]
	public float BlueAmplifier;

	// Token: 0x04000324 RID: 804
	[Token(Token = "0x4000324")]
	public static float ChangeRedAmplifier;

	// Token: 0x04000325 RID: 805
	[Token(Token = "0x4000325")]
	public static float ChangeGreenAmplifier;

	// Token: 0x04000326 RID: 806
	[Token(Token = "0x4000326")]
	public static float ChangeBlueAmplifier;
}
