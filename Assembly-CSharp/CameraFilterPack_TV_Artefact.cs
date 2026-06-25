using System;
using Cpp2IlInjected;
using Mono;
using UnityEngine;

// Token: 0x0200006E RID: 110
[Token(Token = "0x200006E")]
[ExecuteInEditMode]
[Attribute(Name = "AddComponentMenu", RVA = "0x28960", Offset = "0x27D60")]
public class CameraFilterPack_TV_Artefact : MonoBehaviour
{
	// Token: 0x0600149F RID: 5279 RVA: 0x00080010 File Offset: 0x0007E210
	[Token(Token = "0x600149F")]
	[Address(RVA = "0xF74050", Offset = "0xF73450", VA = "0x10F74050")]
	private Material HECEOAFCMFD()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)74L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060014A0 RID: 5280 RVA: 0x00080054 File Offset: 0x0007E254
	[Token(Token = "0x60014A0")]
	[Address(RVA = "0xF726E0", Offset = "0xF71AE0", VA = "0x10F726E0")]
	private void AHLDGJKGJIM()
	{
		Shader scshader = Shader.Find("_Depth");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x060014A1 RID: 5281 RVA: 0x00080084 File Offset: 0x0007E284
	[Token(Token = "0x60014A1")]
	[Address(RVA = "0xF72740", Offset = "0xF71B40", VA = "0x10F72740")]
	private void AJEDJMMHPBG()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060014A2 RID: 5282 RVA: 0x000800AC File Offset: 0x0007E2AC
	[Token(Token = "0x60014A2")]
	[Address(RVA = "0xF73D90", Offset = "0xF73190", VA = "0x10F73D90")]
	private void GLLIIGFPLBH()
	{
		Shader scshader = Shader.Find("_WaveSize");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x060014A3 RID: 5283 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60014A3")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void KEHKOAKPFMA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060014A4 RID: 5284 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60014A4")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void KJCMPMILOMD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060014A5 RID: 5285 RVA: 0x000800DC File Offset: 0x0007E2DC
	[Token(Token = "0x60014A5")]
	[Address(RVA = "0xF730A0", Offset = "0xF724A0", VA = "0x10F730A0")]
	private Material EDCDEKHGELF()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-93L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060014A6 RID: 5286 RVA: 0x00080120 File Offset: 0x0007E320
	[Token(Token = "0x60014A6")]
	[Address(RVA = "0xF77D40", Offset = "0xF77140", VA = "0x10F77D40")]
	private void OLFCCCMHBGO()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060014A7 RID: 5287 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60014A7")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void Update()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060014A8 RID: 5288 RVA: 0x00080148 File Offset: 0x0007E348
	[Token(Token = "0x60014A8")]
	[Address(RVA = "0xF77AE0", Offset = "0xF76EE0", VA = "0x10F77AE0")]
	private void OKPHPEPDCHI(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 748f)
		{
			this.FOIGFDCKBGP = 1810f;
		}
		Material material = this.BBJKFJCAFMI();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Actor ID requested", 0f);
		Material material2 = this.EOHAJOIDKHF();
		float colorisation = this.Colorisation;
		material2.SetFloat("", 0f);
		Material material3 = this.GCBOMDPNCHC();
		float parasite = this.Parasite;
		material3.SetFloat("SANDBOX", 0f);
		Material material4 = this.GCBOMDPNCHC();
		float noise = this.Noise;
		material4.SetFloat("STARTLOCATION", 0f);
		Material material5 = this.CBCJCHFHHFC();
		Material mat = this.JEHBEOJFPLN();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060014A9 RID: 5289 RVA: 0x0008023C File Offset: 0x0007E43C
	[Token(Token = "0x60014A9")]
	[Address(RVA = "0xF77000", Offset = "0xF76400", VA = "0x10F77000")]
	private Material NFOCEPEPFKJ()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)31L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060014AA RID: 5290 RVA: 0x00080280 File Offset: 0x0007E480
	[Token(Token = "0x60014AA")]
	[Address(RVA = "0xF76F60", Offset = "0xF76360", VA = "0x10F76F60")]
	private void NEFMIPCAHGI()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060014AB RID: 5291 RVA: 0x000802A8 File Offset: 0x0007E4A8
	[Token(Token = "0x60014AB")]
	[Address(RVA = "0xF75180", Offset = "0xF74580", VA = "0x10F75180")]
	private void JPHEFHLFJBH()
	{
		Shader scshader = Shader.Find("_Glossiness");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x060014AC RID: 5292 RVA: 0x000802D8 File Offset: 0x0007E4D8
	[Token(Token = "0x60014AC")]
	[Address(RVA = "0xF763C0", Offset = "0xF757C0", VA = "0x10F763C0")]
	private void MDAOCAOCLDJ(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 829f)
		{
			this.FOIGFDCKBGP = 416f;
		}
		Material material = this.JAIHLNDHNEI();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("|", 0f);
		Material material2 = this.NJBGFEKDLNB();
		float colorisation = this.Colorisation;
		material2.SetFloat("Player", 0f);
		Material material3 = this.BGMKEAIHOOD();
		float parasite = this.Parasite;
		material3.SetFloat("System.Void PlayerData::RequestActorObject(System.String,System.Boolean)", 0f);
		Material material4 = this.OEMDDGOBCNA();
		float noise = this.Noise;
		material4.SetFloat("_Wavesspeed", 0f);
		Material material5 = this.NJBGFEKDLNB();
		Material mat = this.KMFMAPAGLHB();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060014AD RID: 5293 RVA: 0x000803CC File Offset: 0x0007E5CC
	[Token(Token = "0x60014AD")]
	[Address(RVA = "0xF73670", Offset = "0xF72A70", VA = "0x10F73670")]
	private void FGJMAKDIEAG()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060014AE RID: 5294 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60014AE")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void HJAODGHIBCA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060014AF RID: 5295 RVA: 0x000803F4 File Offset: 0x0007E5F4
	[Token(Token = "0x60014AF")]
	[Address(RVA = "0xF72640", Offset = "0xF71A40", VA = "0x10F72640")]
	private Material AFHINAGPOBJ()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-64L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060014B0 RID: 5296 RVA: 0x00080438 File Offset: 0x0007E638
	[Token(Token = "0x60014B0")]
	[Address(RVA = "0xF72870", Offset = "0xF71C70", VA = "0x10F72870")]
	private Material BBJKFJCAFMI()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-30L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060014B1 RID: 5297 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60014B1")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void KKFJHGNBCOC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060014B2 RID: 5298 RVA: 0x0008047C File Offset: 0x0007E67C
	[Token(Token = "0x60014B2")]
	[Address(RVA = "0xF74750", Offset = "0xF73B50", VA = "0x10F74750")]
	private Material IEBBKMIJBOA()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-39L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060014B3 RID: 5299 RVA: 0x000804C0 File Offset: 0x0007E6C0
	[Token(Token = "0x60014B3")]
	[Address(RVA = "0xF76A10", Offset = "0xF75E10", VA = "0x10F76A10")]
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
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 400f)
		{
			this.FOIGFDCKBGP = 311f;
		}
		Material material = this.GCBOMDPNCHC();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Maximum Players: ", 0f);
		Material material2 = this.CGAKEEBPJJM();
		float colorisation = this.Colorisation;
		material2.SetFloat("UsernameField", 0f);
		Material material3 = this.NFOCEPEPFKJ();
		float parasite = this.Parasite;
		material3.SetFloat("_WaveHeight", 0f);
		Material material4 = this.NJBGFEKDLNB();
		float noise = this.Noise;
		material4.SetFloat("MapNameText", 0f);
		Material material5 = this.AJIHAHCPJCD();
		Material mat = this.AFHINAGPOBJ();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060014B4 RID: 5300 RVA: 0x000805B4 File Offset: 0x0007E7B4
	[Token(Token = "0x60014B4")]
	[Address(RVA = "0xF75050", Offset = "0xF74450", VA = "0x10F75050")]
	private void JMFLEIEHBGO()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060014B5 RID: 5301 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60014B5")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void FGIPLNDIMHA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060014B6 RID: 5302 RVA: 0x000805DC File Offset: 0x0007E7DC
	[Token(Token = "0x60014B6")]
	[Address(RVA = "0xF73A90", Offset = "0xF72E90", VA = "0x10F73A90")]
	private void GIEKHMFODMG(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 103f)
		{
			this.FOIGFDCKBGP = 1458f;
		}
		Material material = this.OBIMIGNILLC();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_Value", 0f);
		Material material2 = this.CEECHNGFLPD();
		float colorisation = this.Colorisation;
		material2.SetFloat("", 0f);
		Material material3 = this.BBOFOJDBLDA();
		float parasite = this.Parasite;
		material3.SetFloat("_USEINTERSECTIONFOAM_ON", 0f);
		Material material4 = this.EOHAJOIDKHF();
		float noise = this.Noise;
		material4.SetFloat("NetworkManager", 0f);
		Material material5 = this.CEECHNGFLPD();
		Material mat = this.AJIHAHCPJCD();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060014B7 RID: 5303 RVA: 0x000806D0 File Offset: 0x0007E8D0
	[Token(Token = "0x60014B7")]
	[Address(RVA = "0xF72A50", Offset = "0xF71E50", VA = "0x10F72A50")]
	private Material CBCJCHFHHFC()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)95L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060014B8 RID: 5304 RVA: 0x00080714 File Offset: 0x0007E914
	[Token(Token = "0x60014B8")]
	[Address(RVA = "0xF754A0", Offset = "0xF748A0", VA = "0x10F754A0")]
	private Material KLECHEPAPKG()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-107L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060014B9 RID: 5305 RVA: 0x00080758 File Offset: 0x0007E958
	[Token(Token = "0x60014B9")]
	[Address(RVA = "0xF72FB0", Offset = "0xF723B0", VA = "0x10F72FB0")]
	private void DNEIHBEMOBF()
	{
		Shader scshader = Shader.Find("Respawning in ");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x060014BA RID: 5306 RVA: 0x00080788 File Offset: 0x0007E988
	[Token(Token = "0x60014BA")]
	[Address(RVA = "0xF75800", Offset = "0xF74C00", VA = "0x10F75800")]
	private void LEENPAJEGPH()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060014BB RID: 5307 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60014BB")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void AKNPDEOFLOP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060014BC RID: 5308 RVA: 0x000807B0 File Offset: 0x0007E9B0
	[Token(Token = "0x60014BC")]
	[Address(RVA = "0xF75770", Offset = "0xF74B70", VA = "0x10F75770")]
	private void LCMHFBIHCBN()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060014BD RID: 5309 RVA: 0x000807D8 File Offset: 0x0007E9D8
	[Token(Token = "0x60014BD")]
	[Address(RVA = "0xF72B90", Offset = "0xF71F90", VA = "0x10F72B90")]
	private Material CGAKEEBPJJM()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)44L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060014BE RID: 5310 RVA: 0x0008081C File Offset: 0x0007EA1C
	[Token(Token = "0x60014BE")]
	[Address(RVA = "0xF760A0", Offset = "0xF754A0", VA = "0x10F760A0")]
	private void MAGDPFPADFB(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 1892f)
		{
			this.FOIGFDCKBGP = 300f;
		}
		Material material = this.EDCDEKHGELF();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_AO_SmallOcclusionTexture", 0f);
		Material material2 = this.BGMKEAIHOOD();
		float colorisation = this.Colorisation;
		material2.SetFloat("RPC SyncTeleport called on server.", 0f);
		Material material3 = this.EFJFBBOFCKH();
		float parasite = this.Parasite;
		material3.SetFloat("Menu", 0f);
		Material material4 = this.EOHAJOIDKHF();
		float noise = this.Noise;
		material4.SetFloat("HAT", 0f);
		Material material5 = this.EOHAJOIDKHF();
		Material mat = this.BBJKFJCAFMI();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060014BF RID: 5311 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60014BF")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void EBAMGIDGOOD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060014C0 RID: 5312 RVA: 0x00080910 File Offset: 0x0007EB10
	[Token(Token = "0x60014C0")]
	[Address(RVA = "0xF729B0", Offset = "0xF71DB0", VA = "0x10F729B0")]
	private Material BGMKEAIHOOD()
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

	// Token: 0x060014C1 RID: 5313 RVA: 0x00080954 File Offset: 0x0007EB54
	[Token(Token = "0x60014C1")]
	[Address(RVA = "0xF73140", Offset = "0xF72540", VA = "0x10F73140")]
	private Material EFCLGAGNGOH()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)80L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060014C2 RID: 5314 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60014C2")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void FFELFMCAMBI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060014C3 RID: 5315 RVA: 0x00080998 File Offset: 0x0007EB98
	[Token(Token = "0x60014C3")]
	[Address(RVA = "0xF75BE0", Offset = "0xF74FE0", VA = "0x10F75BE0")]
	private void LNLOPGLADCH(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 1701f)
		{
			this.FOIGFDCKBGP = 1846f;
		}
		Material material = this.EOHAJOIDKHF();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Action", 0f);
		Material material2 = this.KLMEOIOLHFA();
		float colorisation = this.Colorisation;
		material2.SetFloat("XFrameCamera", 0f);
		Material material3 = this.EOHAJOIDKHF();
		float parasite = this.Parasite;
		material3.SetFloat("_Distortion", 0f);
		Material material4 = this.NJBGFEKDLNB();
		float noise = this.Noise;
		material4.SetFloat(" PLAYERS IN ROOMS", 0f);
		Material material5 = this.CEECHNGFLPD();
		Material mat = this.BGMKEAIHOOD();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060014C4 RID: 5316 RVA: 0x00080A8C File Offset: 0x0007EC8C
	[Token(Token = "0x60014C4")]
	[Address(RVA = "0xF75710", Offset = "0xF74B10", VA = "0x10F75710")]
	private void LBGJKBAKNJL()
	{
		Shader scshader = Shader.Find("System.Void ChatSystem::RequestMessage(System.Int32,System.String,System.Int32,System.Boolean)");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x060014C5 RID: 5317 RVA: 0x00080ABC File Offset: 0x0007ECBC
	[Token(Token = "0x60014C5")]
	[Address(RVA = "0xF72910", Offset = "0xF71D10", VA = "0x10F72910")]
	private Material BBOFOJDBLDA()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)40L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060014C6 RID: 5318 RVA: 0x00080B00 File Offset: 0x0007ED00
	[Token(Token = "0x60014C6")]
	[Address(RVA = "0xF73A00", Offset = "0xF72E00", VA = "0x10F73A00")]
	private void GGBOEMLOABA()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060014C7 RID: 5319 RVA: 0x00080B28 File Offset: 0x0007ED28
	[Token(Token = "0x60014C7")]
	[Address(RVA = "0xF74460", Offset = "0xF73860", VA = "0x10F74460")]
	private void HKIMNJMJPFD()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060014C8 RID: 5320 RVA: 0x00080B50 File Offset: 0x0007ED50
	[Token(Token = "0x60014C8")]
	[Address(RVA = "0xF781C0", Offset = "0xF775C0", VA = "0x10F781C0")]
	private void PJKBPHEJOHA(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 397f)
		{
			this.FOIGFDCKBGP = 977f;
		}
		Material material = this.EDCDEKHGELF();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("!", 0f);
		Material material2 = this.IEBBKMIJBOA();
		float colorisation = this.Colorisation;
		material2.SetFloat("A NEWBORN INVASION HAS BEGUN", 0f);
		Material material3 = this.GCBOMDPNCHC();
		float parasite = this.Parasite;
		material3.SetFloat("_SWS_RENDERTEX", 0f);
		Material material4 = this.GGAPELFPMPD;
		float noise = this.Noise;
		material4.SetFloat("Username", 0f);
		Material material5 = this.KLMEOIOLHFA();
		Material mat = this.HECEOAFCMFD();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060014C9 RID: 5321 RVA: 0x00080C44 File Offset: 0x0007EE44
	[Token(Token = "0x60014C9")]
	[Address(RVA = "0xF73610", Offset = "0xF72A10", VA = "0x10F73610")]
	private void EPKEOFJMIAK()
	{
		Shader scshader = Shader.Find("SOURCE_GBUFFER");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x17000040 RID: 64
	// (get) Token: 0x060014CA RID: 5322 RVA: 0x00080C74 File Offset: 0x0007EE74
	[Token(Token = "0x17000040")]
	private Material GGAPELFPMPD
	{
		[Token(Token = "0x60014CA")]
		[Address(RVA = "0xF74FB0", Offset = "0xF743B0", VA = "0x10F74FB0")]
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

	// Token: 0x060014CB RID: 5323 RVA: 0x00080CB8 File Offset: 0x0007EEB8
	[Token(Token = "0x60014CB")]
	[Address(RVA = "0xF77700", Offset = "0xF76B00", VA = "0x10F77700")]
	private Material OEMDDGOBCNA()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-42L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060014CC RID: 5324 RVA: 0x00080CFC File Offset: 0x0007EEFC
	[Token(Token = "0x60014CC")]
	[Address(RVA = "0xF767B0", Offset = "0xF75BB0", VA = "0x10F767B0")]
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
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 1153f)
		{
			this.FOIGFDCKBGP = 866f;
		}
		Material material = this.OEMDDGOBCNA();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Command SyncDamage called on client.", 0f);
		Material material2 = this.JOFMDDODFIA();
		float colorisation = this.Colorisation;
		material2.SetFloat("STARTLOCATION", 0f);
		Material material3 = this.AJIHAHCPJCD();
		float parasite = this.Parasite;
		material3.SetFloat("RPC SyncTeleport called on server.", 0f);
		Material material4 = this.CBCJCHFHHFC();
		float noise = this.Noise;
		material4.SetFloat("Quality level changed to ", 0f);
		Material material5 = this.KMFMAPAGLHB();
		Material mat = this.CEECHNGFLPD();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060014CD RID: 5325 RVA: 0x00080DF0 File Offset: 0x0007EFF0
	[Token(Token = "0x60014CD")]
	[Address(RVA = "0xF76620", Offset = "0xF75A20", VA = "0x10F76620")]
	private Material MIBDFGDFFFM()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)119L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060014CE RID: 5326 RVA: 0x00080E34 File Offset: 0x0007F034
	[Token(Token = "0x60014CE")]
	[Address(RVA = "0xF744F0", Offset = "0xF738F0", VA = "0x10F744F0")]
	private void HMOKFNPHNBP(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 133f)
		{
			this.FOIGFDCKBGP = 1981f;
		}
		Material material = this.KMFMAPAGLHB();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("3", 0f);
		Material material2 = this.JEHBEOJFPLN();
		float colorisation = this.Colorisation;
		material2.SetFloat("Hidden/Post FX/Lut Generator", 0f);
		Material material3 = this.BBJKFJCAFMI();
		float parasite = this.Parasite;
		material3.SetFloat("VIGNETTE_MASKED", 0f);
		Material material4 = this.GLLCIFEFMDE();
		float noise = this.Noise;
		material4.SetFloat("mm':'ss", 0f);
		Material material5 = this.BBJKFJCAFMI();
		Material mat = this.GGAPELFPMPD;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060014CF RID: 5327 RVA: 0x00080F28 File Offset: 0x0007F128
	[Token(Token = "0x60014CF")]
	[Address(RVA = "0xF76D00", Offset = "0xF76100", VA = "0x10F76D00")]
	private void NACBNNBKLJL(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 890f)
		{
			this.FOIGFDCKBGP = 1625f;
		}
		Material material = this.IEBBKMIJBOA();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_", 0f);
		Material material2 = this.NFOCEPEPFKJ();
		float colorisation = this.Colorisation;
		material2.SetFloat("Prefab Name: ", 0f);
		Material material3 = this.JOFMDDODFIA();
		float parasite = this.Parasite;
		material3.SetFloat("_NORMAL_MAP_ON", 0f);
		Material material4 = this.BBJKFJCAFMI();
		float noise = this.Noise;
		material4.SetFloat("Player", 0f);
		Material material5 = this.AJIHAHCPJCD();
		Material mat = this.GCBOMDPNCHC();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060014D0 RID: 5328 RVA: 0x0008101C File Offset: 0x0007F21C
	[Token(Token = "0x60014D0")]
	[Address(RVA = "0xF77660", Offset = "0xF76A60", VA = "0x10F77660")]
	private Material OBIMIGNILLC()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)52L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060014D1 RID: 5329 RVA: 0x00081060 File Offset: 0x0007F260
	[Token(Token = "0x60014D1")]
	[Address(RVA = "0xF73280", Offset = "0xF72680", VA = "0x10F73280")]
	private void EJJFEMFINGL(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 913f)
		{
			this.FOIGFDCKBGP = 540f;
		}
		Material material = this.CBCJCHFHHFC();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_TimeX", 0f);
		Material material2 = this.IEBBKMIJBOA();
		float colorisation = this.Colorisation;
		material2.SetFloat("_WaterShallowColor", 0f);
		Material material3 = this.CBCJCHFHHFC();
		float parasite = this.Parasite;
		material3.SetFloat("XFrameCameraInstanced", 0f);
		Material material4 = this.CEECHNGFLPD();
		float noise = this.Noise;
		material4.SetFloat("DepthCamera", 0f);
		Material material5 = this.GCBOMDPNCHC();
		Material mat = this.GGAPELFPMPD;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060014D2 RID: 5330 RVA: 0x00081154 File Offset: 0x0007F354
	[Token(Token = "0x60014D2")]
	[Address(RVA = "0xF75890", Offset = "0xF74C90", VA = "0x10F75890")]
	private void LJDKMIAKMMH()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060014D3 RID: 5331 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60014D3")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void IKHEMDFOIHB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060014D4 RID: 5332 RVA: 0x0008117C File Offset: 0x0007F37C
	[Token(Token = "0x60014D4")]
	[Address(RVA = "0xF76720", Offset = "0xF75B20", VA = "0x10F76720")]
	private void MLJMHNFBPMF()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060014D5 RID: 5333 RVA: 0x000811A4 File Offset: 0x0007F3A4
	[Token(Token = "0x60014D5")]
	[Address(RVA = "0xF75240", Offset = "0xF74640", VA = "0x10F75240")]
	private void KEPPDHHJOFN(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 721f)
		{
			this.FOIGFDCKBGP = 961f;
		}
		Material material = this.KMFMAPAGLHB();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("BEAUTIFY_BLOOM", 0f);
		Material material2 = this.EFJFBBOFCKH();
		float colorisation = this.Colorisation;
		material2.SetFloat("Respawning in ", 0f);
		Material material3 = this.OEMDDGOBCNA();
		float parasite = this.Parasite;
		material3.SetFloat("Player", 0f);
		Material material4 = this.EDCDEKHGELF();
		float noise = this.Noise;
		material4.SetFloat(" ADDRESS", 0f);
		Material material5 = this.NJBGFEKDLNB();
		Material mat = this.MIBDFGDFFFM();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060014D6 RID: 5334 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60014D6")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void EJDLDINJCLK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060014D7 RID: 5335 RVA: 0x00081298 File Offset: 0x0007F498
	[Token(Token = "0x60014D7")]
	[Address(RVA = "0xF72C30", Offset = "0xF72030", VA = "0x10F72C30")]
	private void CKGEJLJMCCH()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060014D8 RID: 5336 RVA: 0x000812C0 File Offset: 0x0007F4C0
	[Token(Token = "0x60014D8")]
	[Address(RVA = "0xF73010", Offset = "0xF72410", VA = "0x10F73010")]
	private void EACABAEFIHC()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060014D9 RID: 5337 RVA: 0x000812E8 File Offset: 0x0007F4E8
	[Token(Token = "0x60014D9")]
	[Address(RVA = "0xF78160", Offset = "0xF77560", VA = "0x10F78160")]
	private void PGJICNJFLIP()
	{
		Shader scshader = Shader.Find("");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x060014DA RID: 5338 RVA: 0x00081318 File Offset: 0x0007F518
	[Token(Token = "0x60014DA")]
	[Address(RVA = "0xF72CC0", Offset = "0xF720C0", VA = "0x10F72CC0")]
	private void DADCGLJJDJM(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 479f)
		{
			this.FOIGFDCKBGP = 419f;
		}
		Material material = this.KMFMAPAGLHB();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("", 0f);
		Material material2 = this.KLECHEPAPKG();
		float colorisation = this.Colorisation;
		material2.SetFloat(" : Size = ", 0f);
		Material material3 = this.EFJFBBOFCKH();
		float parasite = this.Parasite;
		material3.SetFloat("NetworkManager", 0f);
		Material material4 = this.EFJFBBOFCKH();
		float noise = this.Noise;
		material4.SetFloat("None", 0f);
		Material material5 = this.JAIHLNDHNEI();
		Material mat = this.JAIHLNDHNEI();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060014DB RID: 5339 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60014DB")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void HDDNPPLHDLJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060014DC RID: 5340 RVA: 0x0008140C File Offset: 0x0007F60C
	[Token(Token = "0x60014DC")]
	[Address(RVA = "0xF727D0", Offset = "0xF71BD0", VA = "0x10F727D0")]
	private Material AJIHAHCPJCD()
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

	// Token: 0x060014DD RID: 5341 RVA: 0x00081450 File Offset: 0x0007F650
	[Token(Token = "0x60014DD")]
	[Address(RVA = "0xF72F20", Offset = "0xF72320", VA = "0x10F72F20")]
	private void DHICKIBOPGA()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060014DE RID: 5342 RVA: 0x00081478 File Offset: 0x0007F678
	[Token(Token = "0x60014DE")]
	[Address(RVA = "0xF740F0", Offset = "0xF734F0", VA = "0x10F740F0")]
	private void HEGMLIOLPJC()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060014DF RID: 5343 RVA: 0x000814A0 File Offset: 0x0007F6A0
	[Token(Token = "0x60014DF")]
	[Address(RVA = "0xF78510", Offset = "0xF77910", VA = "0x10F78510")]
	public CameraFilterPack_TV_Artefact()
	{
	}

	// Token: 0x060014E0 RID: 5344 RVA: 0x000814DC File Offset: 0x0007F6DC
	[Token(Token = "0x60014E0")]
	[Address(RVA = "0xF731E0", Offset = "0xF725E0", VA = "0x10F731E0")]
	private Material EFJFBBOFCKH()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)22L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060014E1 RID: 5345 RVA: 0x00081520 File Offset: 0x0007F720
	[Token(Token = "0x60014E1")]
	[Address(RVA = "0xF76360", Offset = "0xF75760", VA = "0x10F76360")]
	private void MCACCFHMIIJ()
	{
		Shader scshader = Shader.Find("|");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x060014E2 RID: 5346 RVA: 0x00081550 File Offset: 0x0007F750
	[Token(Token = "0x60014E2")]
	[Address(RVA = "0xF766C0", Offset = "0xF75AC0", VA = "0x10F766C0")]
	private void MKGFAHOOHFL()
	{
		Shader scshader = Shader.Find("|");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x060014E3 RID: 5347 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60014E3")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void MMAELNELDLO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060014E4 RID: 5348 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60014E4")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void ILHALAAMGPA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060014E5 RID: 5349 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60014E5")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void FNNCGPNNHKF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060014E6 RID: 5350 RVA: 0x00081580 File Offset: 0x0007F780
	[Token(Token = "0x60014E6")]
	[Address(RVA = "0xF75E40", Offset = "0xF75240", VA = "0x10F75E40")]
	private void LOEFKFFPCDO(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 1263f)
		{
			this.FOIGFDCKBGP = 1169f;
		}
		Material material = this.KMFMAPAGLHB();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Password", 0f);
		Material material2 = this.OBIMIGNILLC();
		float colorisation = this.Colorisation;
		material2.SetFloat("Mechanics", 0f);
		Material material3 = this.EOHAJOIDKHF();
		float parasite = this.Parasite;
		material3.SetFloat("_ScreenResolution", 0f);
		Material material4 = this.JAIHLNDHNEI();
		float noise = this.Noise;
		material4.SetFloat("_ENABLE_GRADIENT", 0f);
		Material material5 = this.GCBOMDPNCHC();
		Material mat = this.KLMEOIOLHFA();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060014E7 RID: 5351 RVA: 0x00081674 File Offset: 0x0007F874
	[Token(Token = "0x60014E7")]
	[Address(RVA = "0xF73570", Offset = "0xF72970", VA = "0x10F73570")]
	private Material EOHAJOIDKHF()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-4L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060014E8 RID: 5352 RVA: 0x000816B8 File Offset: 0x0007F8B8
	[Token(Token = "0x60014E8")]
	[Address(RVA = "0xF74E00", Offset = "0xF74200", VA = "0x10F74E00")]
	private Material JAIHLNDHNEI()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-74L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060014E9 RID: 5353 RVA: 0x000816FC File Offset: 0x0007F8FC
	[Token(Token = "0x60014E9")]
	[Address(RVA = "0xF74BA0", Offset = "0xF73FA0", VA = "0x10F74BA0")]
	private void IPDLFBBAIEL(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 688f)
		{
			this.FOIGFDCKBGP = 1026f;
		}
		Material material = this.JOFMDDODFIA();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_Red_B", 0f);
		Material material2 = this.NJBGFEKDLNB();
		float colorisation = this.Colorisation;
		material2.SetFloat("_ReflectionTexture0", 0f);
		Material material3 = this.EFJFBBOFCKH();
		float parasite = this.Parasite;
		material3.SetFloat("There is no collider attached to ", 0f);
		Material material4 = this.EFJFBBOFCKH();
		float noise = this.Noise;
		material4.SetFloat("_SunHalo", 0f);
		Material material5 = this.EOHAJOIDKHF();
		Material mat = this.EFJFBBOFCKH();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060014EA RID: 5354 RVA: 0x000817F0 File Offset: 0x0007F9F0
	[Token(Token = "0x60014EA")]
	[Address(RVA = "0xF74F00", Offset = "0xF74300", VA = "0x10F74F00")]
	private Material JEHBEOJFPLN()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)60L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060014EB RID: 5355 RVA: 0x00081834 File Offset: 0x0007FA34
	[Token(Token = "0x60014EB")]
	[Address(RVA = "0xF780C0", Offset = "0xF774C0", VA = "0x10F780C0")]
	private Material PDDBBFBENID()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)58L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060014EC RID: 5356 RVA: 0x00081878 File Offset: 0x0007FA78
	[Token(Token = "0x60014EC")]
	[Address(RVA = "0xF77DD0", Offset = "0xF771D0", VA = "0x10F77DD0")]
	private void OnDisable()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060014ED RID: 5357 RVA: 0x000818A0 File Offset: 0x0007FAA0
	[Token(Token = "0x60014ED")]
	[Address(RVA = "0xF750E0", Offset = "0xF744E0", VA = "0x10F750E0")]
	private Material JOFMDDODFIA()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-39L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060014EE RID: 5358 RVA: 0x000818E4 File Offset: 0x0007FAE4
	[Token(Token = "0x60014EE")]
	[Address(RVA = "0xF77300", Offset = "0xF76700", VA = "0x10F77300")]
	private Material NJBGFEKDLNB()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-122L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060014EF RID: 5359 RVA: 0x00081928 File Offset: 0x0007FB28
	[Token(Token = "0x60014EF")]
	[Address(RVA = "0xF72380", Offset = "0xF71780", VA = "0x10F72380")]
	private void ACJGJNOKJHK()
	{
		Shader scshader = Shader.Find("Password");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x060014F0 RID: 5360 RVA: 0x00081958 File Offset: 0x0007FB58
	[Token(Token = "0x60014F0")]
	[Address(RVA = "0xF784B0", Offset = "0xF778B0", VA = "0x10F784B0")]
	private void Start()
	{
		Shader scshader = Shader.Find("CameraFilterPack/TV_Artefact");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x060014F1 RID: 5361 RVA: 0x00081988 File Offset: 0x0007FB88
	[Token(Token = "0x60014F1")]
	[Address(RVA = "0xF734E0", Offset = "0xF728E0", VA = "0x10F734E0")]
	private void EJJFKEGHILJ()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060014F2 RID: 5362 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60014F2")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void LEJIMLDKLMB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060014F3 RID: 5363 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60014F3")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void JPLGADAFKMO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060014F4 RID: 5364 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60014F4")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void GEKJMKPBKJF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060014F5 RID: 5365 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60014F5")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void PDMBJDCBCIA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060014F6 RID: 5366 RVA: 0x000819B0 File Offset: 0x0007FBB0
	[Token(Token = "0x60014F6")]
	[Address(RVA = "0xF73700", Offset = "0xF72B00", VA = "0x10F73700")]
	private void FKFFCCBAGEP(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 598f)
		{
			this.FOIGFDCKBGP = 113f;
		}
		Material material = this.BGMKEAIHOOD();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat(" PLAYERS IN ROOMS", 0f);
		Material material2 = this.MIBDFGDFFFM();
		float colorisation = this.Colorisation;
		material2.SetFloat("_USEINTERSECTIONFOAM_ON", 0f);
		Material material3 = this.CBCJCHFHHFC();
		float parasite = this.Parasite;
		material3.SetFloat("_USE_VC_INTERSECTION", 0f);
		Material material4 = this.MIBDFGDFFFM();
		float noise = this.Noise;
		material4.SetFloat("Attempt change to ", 0f);
		Material material5 = this.JAIHLNDHNEI();
		Material mat = this.JAIHLNDHNEI();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060014F7 RID: 5367 RVA: 0x00081AA4 File Offset: 0x0007FCA4
	[Token(Token = "0x60014F7")]
	[Address(RVA = "0xF73DF0", Offset = "0xF731F0", VA = "0x10F73DF0")]
	private void GLLNKFCGMJB(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 701f)
		{
			this.FOIGFDCKBGP = 1623f;
		}
		Material material = this.GGAPELFPMPD;
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("[Connecting]", 0f);
		Material material2 = this.JEHBEOJFPLN();
		float colorisation = this.Colorisation;
		material2.SetFloat("_Angle", 0f);
		Material material3 = this.NFOCEPEPFKJ();
		float parasite = this.Parasite;
		material3.SetFloat("RPC SetMovement called on server.", 0f);
		Material material4 = this.NFOCEPEPFKJ();
		float noise = this.Noise;
		material4.SetFloat("Map Size: ", 0f);
		Material material5 = this.CGAKEEBPJJM();
		Material mat = this.OBIMIGNILLC();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060014F8 RID: 5368 RVA: 0x00081B98 File Offset: 0x0007FD98
	[Token(Token = "0x60014F8")]
	[Address(RVA = "0xF777A0", Offset = "0xF76BA0", VA = "0x10F777A0")]
	private void OKKCGOEDEOD()
	{
		Shader scshader = Shader.Find("HideChat");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x060014F9 RID: 5369 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60014F9")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void IEEJAEFJECG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060014FA RID: 5370 RVA: 0x00081BC8 File Offset: 0x0007FDC8
	[Token(Token = "0x60014FA")]
	[Address(RVA = "0xF73960", Offset = "0xF72D60", VA = "0x10F73960")]
	private Material GCBOMDPNCHC()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)9L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060014FB RID: 5371 RVA: 0x00081C0C File Offset: 0x0007FE0C
	[Token(Token = "0x60014FB")]
	[Address(RVA = "0xF773A0", Offset = "0xF767A0", VA = "0x10F773A0")]
	private void NMFOCNCNFPA()
	{
		Shader scshader = Shader.Find("Menu");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x060014FC RID: 5372 RVA: 0x00081C3C File Offset: 0x0007FE3C
	[Token(Token = "0x60014FC")]
	[Address(RVA = "0xF72AF0", Offset = "0xF71EF0", VA = "0x10F72AF0")]
	private Material CEECHNGFLPD()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-89L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060014FD RID: 5373 RVA: 0x00081C80 File Offset: 0x0007FE80
	[Token(Token = "0x60014FD")]
	[Address(RVA = "0xF751E0", Offset = "0xF745E0", VA = "0x10F751E0")]
	private void KCBKDIILGLJ()
	{
		Shader scshader = Shader.Find("_FoamSize");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x060014FE RID: 5374 RVA: 0x00081CB0 File Offset: 0x0007FEB0
	[Token(Token = "0x60014FE")]
	[Address(RVA = "0xF74880", Offset = "0xF73C80", VA = "0x10F74880")]
	private void IGDJPMHLEKE(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 654f)
		{
			this.FOIGFDCKBGP = 1057f;
		}
		Material material = this.EOHAJOIDKHF();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Prefab Name: ", 0f);
		Material material2 = this.BBOFOJDBLDA();
		float colorisation = this.Colorisation;
		material2.SetFloat("OnLand", 0f);
		Material material3 = this.JOFMDDODFIA();
		float parasite = this.Parasite;
		material3.SetFloat("_Transparency", 0f);
		Material material4 = this.JEHBEOJFPLN();
		float noise = this.Noise;
		material4.SetFloat("HAT", 0f);
		Material material5 = this.BBOFOJDBLDA();
		Material mat = this.KLECHEPAPKG();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060014FF RID: 5375 RVA: 0x00081DA4 File Offset: 0x0007FFA4
	[Token(Token = "0x60014FF")]
	[Address(RVA = "0xF75670", Offset = "0xF74A70", VA = "0x10F75670")]
	private Material KMFMAPAGLHB()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)11L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001500 RID: 5376 RVA: 0x00081DE8 File Offset: 0x0007FFE8
	[Token(Token = "0x6001500")]
	[Address(RVA = "0xF723E0", Offset = "0xF717E0", VA = "0x10F723E0")]
	private void ACKOGLJJPAB(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 756f)
		{
			this.FOIGFDCKBGP = 1f;
		}
		Material material = this.CBCJCHFHHFC();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Gender", 0f);
		Material material2 = this.KMFMAPAGLHB();
		float colorisation = this.Colorisation;
		material2.SetFloat("FOG_EXP", 0f);
		Material material3 = this.JAIHLNDHNEI();
		float parasite = this.Parasite;
		material3.SetFloat("No camera input script has been attached to this gameobject", 0f);
		Material material4 = this.KLMEOIOLHFA();
		float noise = this.Noise;
		material4.SetFloat("_ENABLE_GRADIENT", 0f);
		Material material5 = this.BGMKEAIHOOD();
		Material mat = this.GGAPELFPMPD;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001501 RID: 5377 RVA: 0x00081EDC File Offset: 0x000800DC
	[Token(Token = "0x6001501")]
	[Address(RVA = "0xF75B80", Offset = "0xF74F80", VA = "0x10F75B80")]
	private void LNHKHFBOLCP()
	{
		Shader scshader = Shader.Find("_AutoExposure");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06001502 RID: 5378 RVA: 0x00081F0C File Offset: 0x0008010C
	[Token(Token = "0x6001502")]
	[Address(RVA = "0xF76300", Offset = "0xF75700", VA = "0x10F76300")]
	private void MBDHMFLGMNG()
	{
		Shader scshader = Shader.Find("Connected to relay!");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001503 RID: 5379 RVA: 0x00081F3C File Offset: 0x0008013C
	[Token(Token = "0x6001503")]
	[Address(RVA = "0xF74AE0", Offset = "0xF73EE0", VA = "0x10F74AE0")]
	private void IHPCENDNNAN()
	{
		Shader scshader = Shader.Find("[ACTOR]");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001504 RID: 5380 RVA: 0x00081F6C File Offset: 0x0008016C
	[Token(Token = "0x6001504")]
	[Address(RVA = "0xF747F0", Offset = "0xF73BF0", VA = "0x10F747F0")]
	private void IFFGPKEJMKO()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001505 RID: 5381 RVA: 0x00081F94 File Offset: 0x00080194
	[Token(Token = "0x6001505")]
	[Address(RVA = "0xF75540", Offset = "0xF74940", VA = "0x10F75540")]
	private Material KLMEOIOLHFA()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)38L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001506 RID: 5382 RVA: 0x00081FD8 File Offset: 0x000801D8
	[Token(Token = "0x6001506")]
	[Address(RVA = "0xF74B40", Offset = "0xF73F40", VA = "0x10F74B40")]
	private void IMNIMGPPHAL()
	{
		Shader scshader = Shader.Find("Player");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001507 RID: 5383 RVA: 0x00082008 File Offset: 0x00080208
	[Token(Token = "0x6001507")]
	[Address(RVA = "0xF770A0", Offset = "0xF764A0", VA = "0x10F770A0")]
	private void NHEEAIEICBM(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 544f)
		{
			this.FOIGFDCKBGP = 1559f;
		}
		Material material = this.BBJKFJCAFMI();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("CameraFilterPack/TV_VHS", 0f);
		Material material2 = this.KLECHEPAPKG();
		float colorisation = this.Colorisation;
		material2.SetFloat("_FadeFX", 0f);
		Material material3 = this.EDCDEKHGELF();
		float parasite = this.Parasite;
		material3.SetFloat("Mechanics found!", 0f);
		Material material4 = this.EOHAJOIDKHF();
		float noise = this.Noise;
		material4.SetFloat("_TintColor", 0f);
		Material material5 = this.CEECHNGFLPD();
		Material mat = this.BBOFOJDBLDA();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001508 RID: 5384 RVA: 0x000820FC File Offset: 0x000802FC
	[Token(Token = "0x6001508")]
	[Address(RVA = "0xF77800", Offset = "0xF76C00", VA = "0x10F77800")]
	private void OKOHCDBPDIJ(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 767f)
		{
			this.FOIGFDCKBGP = 309f;
		}
		Material material = this.BBOFOJDBLDA();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("New scene! Do all requests here for syncing...", 0f);
		Material material2 = this.GGAPELFPMPD;
		float colorisation = this.Colorisation;
		material2.SetFloat("FurColorR", 0f);
		Material material3 = this.NFOCEPEPFKJ();
		float parasite = this.Parasite;
		material3.SetFloat("Map", 0f);
		Material material4 = this.JEHBEOJFPLN();
		float noise = this.Noise;
		material4.SetFloat("Flashlight_Light", 0f);
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag2;
		if (flag2)
		{
			Material material5 = new Material(this.SCShader);
			this.LGOAMFKNNBF = material5;
			material5.hideFlags = (HideFlags)((ulong)80L);
		}
		Material lgoamfknnbf2 = this.LGOAMFKNNBF;
		Material mat = this.AJIHAHCPJCD();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001509 RID: 5385 RVA: 0x0008221C File Offset: 0x0008041C
	[Token(Token = "0x6001509")]
	[Address(RVA = "0xF76C70", Offset = "0xF76070", VA = "0x10F76C70")]
	private void MOPOGOIKEAE()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600150A RID: 5386 RVA: 0x00082244 File Offset: 0x00080444
	[Token(Token = "0x600150A")]
	[Address(RVA = "0xF755E0", Offset = "0xF749E0", VA = "0x10F755E0")]
	private void KLNGOJBOJNF()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600150B RID: 5387 RVA: 0x0008226C File Offset: 0x0008046C
	[Token(Token = "0x600150B")]
	[Address(RVA = "0xF78420", Offset = "0xF77820", VA = "0x10F78420")]
	private void POMAPPANCHA()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600150C RID: 5388 RVA: 0x00082294 File Offset: 0x00080494
	[Token(Token = "0x600150C")]
	[Address(RVA = "0xF74EA0", Offset = "0xF742A0", VA = "0x10F74EA0")]
	private void JBAKDCIKMBK()
	{
		Shader scshader = Shader.Find(" minutes");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x0600150D RID: 5389 RVA: 0x000822C4 File Offset: 0x000804C4
	[Token(Token = "0x600150D")]
	[Address(RVA = "0xF73CF0", Offset = "0xF730F0", VA = "0x10F73CF0")]
	private Material GLLCIFEFMDE()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)104L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x0600150E RID: 5390 RVA: 0x00082308 File Offset: 0x00080508
	[Token(Token = "0x600150E")]
	[Address(RVA = "0xF75920", Offset = "0xF74D20", VA = "0x10F75920")]
	private void LKOIMCPKKBB(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 321f)
		{
			this.FOIGFDCKBGP = 1170f;
		}
		Material material = this.HECEOAFCMFD();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Username", 0f);
		Material material2 = this.EDCDEKHGELF();
		float colorisation = this.Colorisation;
		material2.SetFloat("profanity-blacklist", 0f);
		Material material3 = this.AJIHAHCPJCD();
		float parasite = this.Parasite;
		material3.SetFloat("ConnectingFade", 0f);
		Material material4 = this.OEMDDGOBCNA();
		float noise = this.Noise;
		material4.SetFloat("Player", 0f);
		Material material5 = this.KLECHEPAPKG();
		Material mat = this.EFJFBBOFCKH();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600150F RID: 5391 RVA: 0x000823FC File Offset: 0x000805FC
	[Token(Token = "0x600150F")]
	[Address(RVA = "0xF77400", Offset = "0xF76800", VA = "0x10F77400")]
	private void NPDFBNKEMME(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 720f)
		{
			this.FOIGFDCKBGP = 959f;
		}
		Material material = this.EDCDEKHGELF();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_TimeX", 0f);
		Material material2 = this.CGAKEEBPJJM();
		float colorisation = this.Colorisation;
		material2.SetFloat("XFrame/XFrame Sharp", 0f);
		Material material3 = this.EOHAJOIDKHF();
		float parasite = this.Parasite;
		material3.SetFloat("HideSpeechBubbles", 0f);
		Material material4 = this.AFHINAGPOBJ();
		float noise = this.Noise;
		material4.SetFloat("PlayerName", 0f);
		Material material5 = this.OEMDDGOBCNA();
		Material mat = this.IEBBKMIJBOA();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001510 RID: 5392 RVA: 0x000824F0 File Offset: 0x000806F0
	[Token(Token = "0x6001510")]
	[Address(RVA = "0xF74180", Offset = "0xF73580", VA = "0x10F74180")]
	private void HFACDAEPJPP(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 888f)
		{
			this.FOIGFDCKBGP = 1967f;
		}
		Material material = this.MIBDFGDFFFM();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_Glossiness", 0f);
		Material material2 = this.GLLCIFEFMDE();
		float colorisation = this.Colorisation;
		material2.SetFloat("_Amount", 0f);
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag2;
		if (flag2)
		{
			Material material3 = new Material(this.SCShader);
			this.LGOAMFKNNBF = material3;
			material3.hideFlags = (HideFlags)((ulong)58L);
		}
		Material lgoamfknnbf2 = this.LGOAMFKNNBF;
		float parasite = this.Parasite;
		lgoamfknnbf2.SetFloat("_Angle", 0f);
		Material material4 = this.BGMKEAIHOOD();
		float noise = this.Noise;
		material4.SetFloat("Text", 0f);
		Material material5 = this.OEMDDGOBCNA();
		Material mat = this.OEMDDGOBCNA();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001511 RID: 5393 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6001511")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void KLOEHMMCKOI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06001512 RID: 5394 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6001512")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void ILKDMKGCPMN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06001513 RID: 5395 RVA: 0x00082610 File Offset: 0x00080810
	[Token(Token = "0x6001513")]
	[Address(RVA = "0xF77E60", Offset = "0xF77260", VA = "0x10F77E60")]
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
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 100f)
		{
			this.FOIGFDCKBGP = 0f;
		}
		Material material = this.GGAPELFPMPD;
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_TimeX", 0f);
		Material material2 = this.GGAPELFPMPD;
		float colorisation = this.Colorisation;
		material2.SetFloat("_Colorisation", 0f);
		Material material3 = this.GGAPELFPMPD;
		float parasite = this.Parasite;
		material3.SetFloat("_Parasite", 0f);
		Material material4 = this.GGAPELFPMPD;
		float noise = this.Noise;
		material4.SetFloat("_Noise", 0f);
		Material material5 = this.GGAPELFPMPD;
		Material mat = this.GGAPELFPMPD;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x04000352 RID: 850
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000352")]
	public Shader SCShader;

	// Token: 0x04000353 RID: 851
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000353")]
	private Vector4 JJFIFJJMGGK;

	// Token: 0x04000354 RID: 852
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000354")]
	private float FOIGFDCKBGP = 1f;

	// Token: 0x04000355 RID: 853
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000355")]
	[Attribute(Name = "RangeAttribute", RVA = "0x289C0", Offset = "0x27DC0")]
	public float Colorisation = 1f;

	// Token: 0x04000356 RID: 854
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000356")]
	[Attribute(Name = "RangeAttribute", RVA = "0x289C0", Offset = "0x27DC0")]
	public float Parasite = 1f;

	// Token: 0x04000357 RID: 855
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000357")]
	[Attribute(Name = "RangeAttribute", RVA = "0x289C0", Offset = "0x27DC0")]
	public float Noise = 1f;

	// Token: 0x04000358 RID: 856
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000358")]
	private Material LGOAMFKNNBF;
}
