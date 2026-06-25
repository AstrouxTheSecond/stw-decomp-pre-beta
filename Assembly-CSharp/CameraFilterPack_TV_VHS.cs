using System;
using Cpp2IlInjected;
using Mono;
using UnityEngine;

// Token: 0x02000071 RID: 113
[Token(Token = "0x2000071")]
[ExecuteInEditMode]
[Attribute(Name = "AddComponentMenu", RVA = "0x28DD0", Offset = "0x281D0")]
public class CameraFilterPack_TV_VHS : MonoBehaviour
{
	// Token: 0x060015FA RID: 5626 RVA: 0x00087854 File Offset: 0x00085A54
	[Token(Token = "0x60015FA")]
	[Address(RVA = "0xF83AD0", Offset = "0xF82ED0", VA = "0x10F83AD0")]
	private void BFFKEGIKMEO()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060015FB RID: 5627 RVA: 0x0008787C File Offset: 0x00085A7C
	[Token(Token = "0x60015FB")]
	[Address(RVA = "0xF84530", Offset = "0xF83930", VA = "0x10F84530")]
	private Material IEJDCCICPFI()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-85L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060015FC RID: 5628 RVA: 0x000878C0 File Offset: 0x00085AC0
	[Token(Token = "0x60015FC")]
	[Address(RVA = "0xF84800", Offset = "0xF83C00", VA = "0x10F84800")]
	private void KAPHLOMIHFN()
	{
		CameraFilterPack_TV_VHS.ChangeValue = this.Cryptage;
		CameraFilterPack_TV_VHS.ChangeValue2 = this.Parasite;
		CameraFilterPack_TV_VHS.ChangeValue3 = this.Calibrage;
		CameraFilterPack_TV_VHS.ChangeValue4 = this.WhiteParasite;
	}

	// Token: 0x060015FD RID: 5629 RVA: 0x000878FC File Offset: 0x00085AFC
	[Token(Token = "0x60015FD")]
	[Address(RVA = "0xF84D70", Offset = "0xF84170", VA = "0x10F84D70")]
	private void NDMONICNBCH()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060015FE RID: 5630 RVA: 0x00087924 File Offset: 0x00085B24
	[Token(Token = "0x60015FE")]
	[Address(RVA = "0xF83B60", Offset = "0xF82F60", VA = "0x10F83B60")]
	private Material CGAKEEBPJJM()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)93L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060015FF RID: 5631 RVA: 0x00087968 File Offset: 0x00085B68
	[Token(Token = "0x60015FF")]
	[Address(RVA = "0xF853B0", Offset = "0xF847B0", VA = "0x10F853B0")]
	private void Start()
	{
		CameraFilterPack_TV_VHS.ChangeValue = this.Cryptage;
		CameraFilterPack_TV_VHS.ChangeValue2 = this.Parasite;
		CameraFilterPack_TV_VHS.ChangeValue3 = this.Calibrage;
		CameraFilterPack_TV_VHS.ChangeValue4 = this.WhiteParasite;
		Shader scshader = Shader.Find("CameraFilterPack/TV_VHS");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001600 RID: 5632 RVA: 0x000879C4 File Offset: 0x00085BC4
	[Token(Token = "0x6001600")]
	[Address(RVA = "0xF85280", Offset = "0xF84680", VA = "0x10F85280")]
	private Material PDDBBFBENID()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-81L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001601 RID: 5633 RVA: 0x00087A08 File Offset: 0x00085C08
	[Token(Token = "0x6001601")]
	[Address(RVA = "0xF83E90", Offset = "0xF83290", VA = "0x10F83E90")]
	private void CNDNOJHMFMJ(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 188f)
		{
			this.FOIGFDCKBGP = 1927f;
		}
		Material material = this.PDDBBFBENID();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Requesting Actor ID, waiting response...", 0f);
		Material material2 = this.IEJDCCICPFI();
		float cryptage = this.Cryptage;
		material2.SetFloat("UsernameField", 0f);
		Material material3 = this.IEJDCCICPFI();
		float parasite = this.Parasite;
		material3.SetFloat("Text", 0f);
		Material material4 = this.KKAOEAPEIMM();
		float calibrage = this.Calibrage;
		material4.SetFloat("Builtin Debug Views", 0f);
		Material material5 = this.CGAKEEBPJJM();
		float whiteParasite = this.WhiteParasite;
		material5.SetFloat("Player", 0f);
		Material material6 = this.EOMAKGFPIBB();
		Material mat = this.EOMAKGFPIBB();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001602 RID: 5634 RVA: 0x00087B1C File Offset: 0x00085D1C
	[Token(Token = "0x6001602")]
	[Address(RVA = "0xF84F90", Offset = "0xF84390", VA = "0x10F84F90")]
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
		float cryptage = this.Cryptage;
		material2.SetFloat("_Value", 0f);
		Material material3 = this.GGAPELFPMPD;
		float parasite = this.Parasite;
		material3.SetFloat("_Value2", 0f);
		Material material4 = this.GGAPELFPMPD;
		float calibrage = this.Calibrage;
		material4.SetFloat("_Value3", 0f);
		Material material5 = this.GGAPELFPMPD;
		float whiteParasite = this.WhiteParasite;
		material5.SetFloat("_Value4", 0f);
		Material material6 = this.GGAPELFPMPD;
		Material mat = this.GGAPELFPMPD;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001603 RID: 5635 RVA: 0x00087C30 File Offset: 0x00085E30
	[Token(Token = "0x6001603")]
	[Address(RVA = "0xF84D10", Offset = "0xF84110", VA = "0x10F84D10")]
	private void NAEMIHNDHPE()
	{
		CameraFilterPack_TV_VHS.ChangeValue = this.Cryptage;
		CameraFilterPack_TV_VHS.ChangeValue2 = this.Parasite;
		CameraFilterPack_TV_VHS.ChangeValue3 = this.Calibrage;
		CameraFilterPack_TV_VHS.ChangeValue4 = this.WhiteParasite;
	}

	// Token: 0x06001604 RID: 5636 RVA: 0x00087C6C File Offset: 0x00085E6C
	[Token(Token = "0x6001604")]
	[Address(RVA = "0xF84190", Offset = "0xF83590", VA = "0x10F84190")]
	private Material EOMAKGFPIBB()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)92L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x17000043 RID: 67
	// (get) Token: 0x06001605 RID: 5637 RVA: 0x00087CB0 File Offset: 0x00085EB0
	[Token(Token = "0x17000043")]
	private Material GGAPELFPMPD
	{
		[Token(Token = "0x6001605")]
		[Address(RVA = "0xF84660", Offset = "0xF83A60", VA = "0x10F84660")]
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

	// Token: 0x06001606 RID: 5638 RVA: 0x00087CF4 File Offset: 0x00085EF4
	[Token(Token = "0x6001606")]
	[Address(RVA = "0xF85220", Offset = "0xF84620", VA = "0x10F85220")]
	private void OnValidate()
	{
		CameraFilterPack_TV_VHS.ChangeValue = this.Cryptage;
		CameraFilterPack_TV_VHS.ChangeValue2 = this.Parasite;
		CameraFilterPack_TV_VHS.ChangeValue3 = this.Calibrage;
		CameraFilterPack_TV_VHS.ChangeValue4 = this.WhiteParasite;
	}

	// Token: 0x06001607 RID: 5639 RVA: 0x00087D30 File Offset: 0x00085F30
	[Token(Token = "0x6001607")]
	[Address(RVA = "0xF85320", Offset = "0xF84720", VA = "0x10F85320")]
	private void PPPLNJCEDBM()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001608 RID: 5640 RVA: 0x00087D58 File Offset: 0x00085F58
	[Token(Token = "0x6001608")]
	[Address(RVA = "0xF854B0", Offset = "0xF848B0", VA = "0x10F854B0")]
	public CameraFilterPack_TV_VHS()
	{
	}

	// Token: 0x06001609 RID: 5641 RVA: 0x00087D94 File Offset: 0x00085F94
	[Token(Token = "0x6001609")]
	[Address(RVA = "0xF83C00", Offset = "0xF83000", VA = "0x10F83C00")]
	private void CLDIGEHDMIF(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1317f)
		{
			this.FOIGFDCKBGP = 1491f;
		}
		Material material = this.PDDBBFBENID();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_Value", 0f);
		Material material2 = this.IEJDCCICPFI();
		float cryptage = this.Cryptage;
		material2.SetFloat("_Fresnelexponent", 0f);
		Material material3 = this.KKAOEAPEIMM();
		float parasite = this.Parasite;
		material3.SetFloat("_ScreenResolution", 0f);
		Material material4 = this.CGAKEEBPJJM();
		float calibrage = this.Calibrage;
		material4.SetFloat("_BlendSrc", 0f);
		Material material5 = this.EOMAKGFPIBB();
		float whiteParasite = this.WhiteParasite;
		material5.SetFloat("[ACTORS]", 0f);
		Material material6 = this.CGAKEEBPJJM();
		Material mat = this.EOMAKGFPIBB();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600160A RID: 5642 RVA: 0x00087EA8 File Offset: 0x000860A8
	[Token(Token = "0x600160A")]
	[Address(RVA = "0xF84990", Offset = "0xF83D90", VA = "0x10F84990")]
	private void KOKOPOPBHPI()
	{
		CameraFilterPack_TV_VHS.ChangeValue = this.Cryptage;
		CameraFilterPack_TV_VHS.ChangeValue2 = this.Parasite;
		CameraFilterPack_TV_VHS.ChangeValue3 = this.Calibrage;
		CameraFilterPack_TV_VHS.ChangeValue4 = this.WhiteParasite;
	}

	// Token: 0x0600160B RID: 5643 RVA: 0x00087EE4 File Offset: 0x000860E4
	[Token(Token = "0x600160B")]
	[Address(RVA = "0xF84E00", Offset = "0xF84200", VA = "0x10F84E00")]
	private void NIDAMJCDNAE()
	{
		if (Application.isPlaying)
		{
			float changeValue = CameraFilterPack_TV_VHS.ChangeValue;
			this.Cryptage = changeValue;
			float changeValue2 = CameraFilterPack_TV_VHS.ChangeValue2;
			this.Parasite = changeValue2;
			float changeValue3 = CameraFilterPack_TV_VHS.ChangeValue3;
			this.Calibrage = changeValue3;
			float changeValue4 = CameraFilterPack_TV_VHS.ChangeValue4;
			this.WhiteParasite = changeValue4;
		}
	}

	// Token: 0x0600160C RID: 5644 RVA: 0x00087F30 File Offset: 0x00086130
	[Token(Token = "0x600160C")]
	[Address(RVA = "0xF842A0", Offset = "0xF836A0", VA = "0x10F842A0")]
	private void HCMJGFDPGPJ(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1597f)
		{
			this.FOIGFDCKBGP = 1289f;
		}
		Material material = this.EOMAKGFPIBB();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_BlurScale", 0f);
		Material material2 = this.CGAKEEBPJJM();
		float cryptage = this.Cryptage;
		material2.SetFloat("Command SyncDamage called on client.", 0f);
		Material material3 = this.PDDBBFBENID();
		float parasite = this.Parasite;
		material3.SetFloat("_FoamSpeed", 0f);
		Material material4 = this.EOMAKGFPIBB();
		float calibrage = this.Calibrage;
		material4.SetFloat("Player", 0f);
		Material material5 = this.CGAKEEBPJJM();
		float whiteParasite = this.WhiteParasite;
		material5.SetFloat("_Colorisation", 0f);
		Material material6 = this.IEJDCCICPFI();
		Material mat = this.CGAKEEBPJJM();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600160D RID: 5645 RVA: 0x00088044 File Offset: 0x00086244
	[Token(Token = "0x600160D")]
	[Address(RVA = "0xF83A40", Offset = "0xF82E40", VA = "0x10F83A40")]
	private void AJMECFAPEPP()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600160E RID: 5646 RVA: 0x0008806C File Offset: 0x0008626C
	[Token(Token = "0x600160E")]
	[Address(RVA = "0xF84F00", Offset = "0xF84300", VA = "0x10F84F00")]
	private void OnDisable()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600160F RID: 5647 RVA: 0x00088094 File Offset: 0x00086294
	[Token(Token = "0x600160F")]
	[Address(RVA = "0xF85440", Offset = "0xF84840", VA = "0x10F85440")]
	private void Update()
	{
		if (Application.isPlaying)
		{
			float changeValue = CameraFilterPack_TV_VHS.ChangeValue;
			this.Cryptage = changeValue;
			float changeValue2 = CameraFilterPack_TV_VHS.ChangeValue2;
			this.Parasite = changeValue2;
			float changeValue3 = CameraFilterPack_TV_VHS.ChangeValue3;
			this.Calibrage = changeValue3;
			float changeValue4 = CameraFilterPack_TV_VHS.ChangeValue4;
			this.WhiteParasite = changeValue4;
		}
	}

	// Token: 0x06001610 RID: 5648 RVA: 0x000880E0 File Offset: 0x000862E0
	[Token(Token = "0x6001610")]
	[Address(RVA = "0xF84E70", Offset = "0xF84270", VA = "0x10F84E70")]
	private void NNLLFLNCCKE()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001611 RID: 5649 RVA: 0x00088108 File Offset: 0x00086308
	[Token(Token = "0x6001611")]
	[Address(RVA = "0xF84860", Offset = "0xF83C60", VA = "0x10F84860")]
	private Material KKAOEAPEIMM()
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

	// Token: 0x06001612 RID: 5650 RVA: 0x0008814C File Offset: 0x0008634C
	[Token(Token = "0x6001612")]
	[Address(RVA = "0xF84A80", Offset = "0xF83E80", VA = "0x10F84A80")]
	private void MCPALECECAD(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1620f)
		{
			this.FOIGFDCKBGP = 1505f;
		}
		Material material = this.GGAPELFPMPD;
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("COLOR_GRADING_LOG_VIEW", 0f);
		Material material2 = this.IEJDCCICPFI();
		float cryptage = this.Cryptage;
		material2.SetFloat("_NormalStrength", 0f);
		Material material3 = this.GGAPELFPMPD;
		float parasite = this.Parasite;
		material3.SetFloat("Mechanics", 0f);
		Material material4 = this.EOMAKGFPIBB();
		float calibrage = this.Calibrage;
		material4.SetFloat("\n\nRecommended Players: ", 0f);
		Material material5 = this.GGAPELFPMPD;
		float whiteParasite = this.WhiteParasite;
		material5.SetFloat("_Vignette", 0f);
		Material material6 = this.GGAPELFPMPD;
		Material mat = this.KKAOEAPEIMM();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001613 RID: 5651 RVA: 0x00088260 File Offset: 0x00086460
	[Token(Token = "0x6001613")]
	[Address(RVA = "0xF84900", Offset = "0xF83D00", VA = "0x10F84900")]
	private void KLNGOJBOJNF()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001614 RID: 5652 RVA: 0x00088288 File Offset: 0x00086488
	[Token(Token = "0x6001614")]
	[Address(RVA = "0xF845D0", Offset = "0xF839D0", VA = "0x10F845D0")]
	private void IOPKCHAODFD()
	{
		CameraFilterPack_TV_VHS.ChangeValue = this.Cryptage;
		CameraFilterPack_TV_VHS.ChangeValue2 = this.Parasite;
		CameraFilterPack_TV_VHS.ChangeValue3 = this.Calibrage;
		CameraFilterPack_TV_VHS.ChangeValue4 = this.WhiteParasite;
		Shader scshader = Shader.Find("[ACTORS]");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06001615 RID: 5653 RVA: 0x000882E4 File Offset: 0x000864E4
	[Token(Token = "0x6001615")]
	[Address(RVA = "0xF84770", Offset = "0xF83B70", VA = "0x10F84770")]
	private void JPDCCAOPEDF()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001616 RID: 5654 RVA: 0x0008830C File Offset: 0x0008650C
	[Token(Token = "0x6001616")]
	[Address(RVA = "0xF84120", Offset = "0xF83520", VA = "0x10F84120")]
	private void DENDFOFMAAD()
	{
		if (Application.isPlaying)
		{
			float changeValue = CameraFilterPack_TV_VHS.ChangeValue;
			this.Cryptage = changeValue;
			float changeValue2 = CameraFilterPack_TV_VHS.ChangeValue2;
			this.Parasite = changeValue2;
			float changeValue3 = CameraFilterPack_TV_VHS.ChangeValue3;
			this.Calibrage = changeValue3;
			float changeValue4 = CameraFilterPack_TV_VHS.ChangeValue4;
			this.WhiteParasite = changeValue4;
		}
	}

	// Token: 0x06001617 RID: 5655 RVA: 0x00088358 File Offset: 0x00086558
	[Token(Token = "0x6001617")]
	[Address(RVA = "0xF849F0", Offset = "0xF83DF0", VA = "0x10F849F0")]
	private void LCIHBFKEPEL()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001618 RID: 5656 RVA: 0x00088380 File Offset: 0x00086580
	[Token(Token = "0x6001618")]
	[Address(RVA = "0xF84700", Offset = "0xF83B00", VA = "0x10F84700")]
	private void JNCMMINFHPD()
	{
		if (Application.isPlaying)
		{
			float changeValue = CameraFilterPack_TV_VHS.ChangeValue;
			this.Cryptage = changeValue;
			float changeValue2 = CameraFilterPack_TV_VHS.ChangeValue2;
			this.Parasite = changeValue2;
			float changeValue3 = CameraFilterPack_TV_VHS.ChangeValue3;
			this.Calibrage = changeValue3;
			float changeValue4 = CameraFilterPack_TV_VHS.ChangeValue4;
			this.WhiteParasite = changeValue4;
		}
	}

	// Token: 0x06001619 RID: 5657 RVA: 0x000883CC File Offset: 0x000865CC
	[Token(Token = "0x6001619")]
	[Address(RVA = "0xF84230", Offset = "0xF83630", VA = "0x10F84230")]
	private void FKKAMAJHLNG()
	{
		if (Application.isPlaying)
		{
			float changeValue = CameraFilterPack_TV_VHS.ChangeValue;
			this.Cryptage = changeValue;
			float changeValue2 = CameraFilterPack_TV_VHS.ChangeValue2;
			this.Parasite = changeValue2;
			float changeValue3 = CameraFilterPack_TV_VHS.ChangeValue3;
			this.Calibrage = changeValue3;
			float changeValue4 = CameraFilterPack_TV_VHS.ChangeValue4;
			this.WhiteParasite = changeValue4;
		}
	}

	// Token: 0x0400036A RID: 874
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x400036A")]
	public Shader SCShader;

	// Token: 0x0400036B RID: 875
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400036B")]
	private float FOIGFDCKBGP = 1f;

	// Token: 0x0400036C RID: 876
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400036C")]
	private Vector4 JJFIFJJMGGK;

	// Token: 0x0400036D RID: 877
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x400036D")]
	private Material LGOAMFKNNBF;

	// Token: 0x0400036E RID: 878
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400036E")]
	[Attribute(Name = "RangeAttribute", RVA = "0x28E50", Offset = "0x28250")]
	public float Cryptage = 64f;

	// Token: 0x0400036F RID: 879
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x400036F")]
	[Attribute(Name = "RangeAttribute", RVA = "0x28E80", Offset = "0x28280")]
	public float Parasite = 32f;

	// Token: 0x04000370 RID: 880
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000370")]
	[Attribute(Name = "RangeAttribute", RVA = "0x28EB0", Offset = "0x282B0")]
	public float Calibrage;

	// Token: 0x04000371 RID: 881
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000371")]
	[Attribute(Name = "RangeAttribute", RVA = "0x25E60", Offset = "0x25260")]
	public float WhiteParasite = 1f;

	// Token: 0x04000372 RID: 882
	[Token(Token = "0x4000372")]
	public static float ChangeValue;

	// Token: 0x04000373 RID: 883
	[Token(Token = "0x4000373")]
	public static float ChangeValue2;

	// Token: 0x04000374 RID: 884
	[Token(Token = "0x4000374")]
	public static float ChangeValue3;

	// Token: 0x04000375 RID: 885
	[Token(Token = "0x4000375")]
	public static float ChangeValue4;
}
