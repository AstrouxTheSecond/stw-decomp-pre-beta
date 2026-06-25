using System;
using Cpp2IlInjected;
using Mono;
using UnityEngine;

// Token: 0x02000069 RID: 105
[Token(Token = "0x2000069")]
[ExecuteInEditMode]
[Attribute(Name = "AddComponentMenu", RVA = "0x27330", Offset = "0x26730")]
public class CameraFilterPack_FX_8bits_gb : MonoBehaviour
{
	// Token: 0x060012C0 RID: 4800 RVA: 0x0007464C File Offset: 0x0007284C
	[Token(Token = "0x60012C0")]
	[Address(RVA = "0xDFE060", Offset = "0xDFD460", VA = "0x10DFE060")]
	private void JOPBMPGACEJ(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1863f)
		{
			this.FOIGFDCKBGP = 1701f;
		}
		Material material = this.ECPCEMBPODG();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_AO_DepthMipmap", 0f);
		this.Brightness = 1602f;
		Material material2 = this.EDCDEKHGELF();
		float brightness = this.Brightness;
		material2.SetFloat("Command RequestCollect called on client.", 0f);
		RenderTexture temporary = RenderTexture.GetTemporary(99, -82, 1);
		Material mat = this.GGAPELFPMPD;
		Graphics.Blit(ADNLKPAKHJO, temporary, mat);
		temporary.filterMode = (FilterMode)((ulong)1L);
		Graphics.Blit(temporary, BAOPFBGPPPO);
		RenderTexture.ReleaseTemporary(temporary);
	}

	// Token: 0x060012C1 RID: 4801 RVA: 0x00074720 File Offset: 0x00072920
	[Token(Token = "0x60012C1")]
	[Address(RVA = "0xDFE9F0", Offset = "0xDFDDF0", VA = "0x10DFE9F0")]
	private void OPBJGFICDGH()
	{
		CameraFilterPack_FX_8bits_gb.ChangeBrightness = this.Brightness;
	}

	// Token: 0x060012C2 RID: 4802 RVA: 0x00074738 File Offset: 0x00072938
	[Token(Token = "0x60012C2")]
	[Address(RVA = "0xDFD160", Offset = "0xDFC560", VA = "0x10DFD160")]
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
		if (num > 1491f)
		{
			this.FOIGFDCKBGP = 586f;
		}
		Material material = this.PDDBBFBENID();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("[Stylized Water] Size of \"{0}\" is not uniform at {1}! Width and Length must be equal!", 0f);
		this.Brightness = 690f;
		Material material2 = this.IEBBKMIJBOA();
		float brightness = this.Brightness;
		material2.SetFloat("_AO_ApplyOcclusionTexture", 0f);
		RenderTexture temporary = RenderTexture.GetTemporary(187, -1610612736, 1);
		Material mat = this.OBIMIGNILLC();
		Graphics.Blit(ADNLKPAKHJO, temporary, mat);
		temporary.filterMode = (FilterMode)((ulong)0L);
		Graphics.Blit(temporary, BAOPFBGPPPO);
		RenderTexture.ReleaseTemporary(temporary);
	}

	// Token: 0x060012C3 RID: 4803 RVA: 0x00074814 File Offset: 0x00072A14
	[Token(Token = "0x60012C3")]
	[Address(RVA = "0xDFCC10", Offset = "0xDFC010", VA = "0x10DFCC10")]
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
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 1064f)
		{
			this.FOIGFDCKBGP = 56f;
		}
		Material material = this.EDCDEKHGELF();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Sprint", 0f);
		this.Brightness = 900f;
		Material material2 = this.IEBBKMIJBOA();
		float brightness = this.Brightness;
		material2.SetFloat("Enemy", 0f);
		RenderTexture temporary = RenderTexture.GetTemporary(8, -109, 0);
		Material mat = this.BENEDMLLJJC();
		Graphics.Blit(ADNLKPAKHJO, temporary, mat);
		temporary.filterMode = (FilterMode)((ulong)0L);
		Graphics.Blit(temporary, BAOPFBGPPPO);
		RenderTexture.ReleaseTemporary(temporary);
	}

	// Token: 0x060012C4 RID: 4804 RVA: 0x000748E8 File Offset: 0x00072AE8
	[Token(Token = "0x60012C4")]
	[Address(RVA = "0xDFDFD0", Offset = "0xDFD3D0", VA = "0x10DFDFD0")]
	private void JKPGHJNBPGC()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060012C5 RID: 4805 RVA: 0x00074910 File Offset: 0x00072B10
	[Token(Token = "0x60012C5")]
	[Address(RVA = "0xDFD4D0", Offset = "0xDFC8D0", VA = "0x10DFD4D0")]
	private void ELEFHLDPNNI()
	{
		CameraFilterPack_FX_8bits_gb.ChangeBrightness = this.Brightness;
	}

	// Token: 0x060012C6 RID: 4806 RVA: 0x00074928 File Offset: 0x00072B28
	[Token(Token = "0x60012C6")]
	[Address(RVA = "0xDFCB80", Offset = "0xDFBF80", VA = "0x10DFCB80")]
	private void BPENGEBLIKI()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060012C7 RID: 4807 RVA: 0x00074950 File Offset: 0x00072B50
	[Token(Token = "0x60012C7")]
	[Address(RVA = "0xDFDB40", Offset = "0xDFCF40", VA = "0x10DFDB40")]
	private Material IEBBKMIJBOA()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-120L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060012C8 RID: 4808 RVA: 0x00074994 File Offset: 0x00072B94
	[Token(Token = "0x60012C8")]
	[Address(RVA = "0xDFE3C0", Offset = "0xDFD7C0", VA = "0x10DFE3C0")]
	private void LJCJBNIBJEM()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060012C9 RID: 4809 RVA: 0x000749BC File Offset: 0x00072BBC
	[Token(Token = "0x60012C9")]
	[Address(RVA = "0xDFCA60", Offset = "0xDFBE60", VA = "0x10DFCA60")]
	private Material BENEDMLLJJC()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-46L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060012CA RID: 4810 RVA: 0x00074A00 File Offset: 0x00072C00
	[Token(Token = "0x60012CA")]
	[Address(RVA = "0x48B3A0", Offset = "0x48A7A0", VA = "0x1048B3A0")]
	public CameraFilterPack_FX_8bits_gb()
	{
	}

	// Token: 0x060012CB RID: 4811 RVA: 0x00074A18 File Offset: 0x00072C18
	[Token(Token = "0x60012CB")]
	[Address(RVA = "0xDFCF70", Offset = "0xDFC370", VA = "0x10DFCF70")]
	private void DGHPBKPHBPA(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1186f)
		{
			this.FOIGFDCKBGP = 1886f;
		}
		Material material = this.EDCDEKHGELF();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("FurColorB", 0f);
		this.Brightness = 1605f;
		Material material2 = this.ECPCEMBPODG();
		float brightness = this.Brightness;
		material2.SetFloat("0", 0f);
		RenderTexture temporary = RenderTexture.GetTemporary(-1610612736, 137, 1);
		Material mat = this.EDCDEKHGELF();
		Graphics.Blit(ADNLKPAKHJO, temporary, mat);
		temporary.filterMode = (FilterMode)((ulong)1L);
		Graphics.Blit(temporary, BAOPFBGPPPO);
		RenderTexture.ReleaseTemporary(temporary);
	}

	// Token: 0x060012CC RID: 4812 RVA: 0x00074AF4 File Offset: 0x00072CF4
	[Token(Token = "0x60012CC")]
	[Address(RVA = "0xDFC980", Offset = "0xDFBD80", VA = "0x10DFC980")]
	private void ANDHEAEGCAL()
	{
		if (Application.isPlaying)
		{
			float changeBrightness = CameraFilterPack_FX_8bits_gb.ChangeBrightness;
			this.Brightness = changeBrightness;
		}
	}

	// Token: 0x060012CD RID: 4813 RVA: 0x00074B18 File Offset: 0x00072D18
	[Token(Token = "0x60012CD")]
	[Address(RVA = "0xDFE2F0", Offset = "0xDFD6F0", VA = "0x10DFE2F0")]
	private void LEENPAJEGPH()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060012CE RID: 4814 RVA: 0x00074B40 File Offset: 0x00072D40
	[Token(Token = "0x60012CE")]
	[Address(RVA = "0xDFD310", Offset = "0xDFC710", VA = "0x10DFD310")]
	private Material ECPCEMBPODG()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-45L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060012CF RID: 4815 RVA: 0x00074B84 File Offset: 0x00072D84
	[Token(Token = "0x60012CF")]
	[Address(RVA = "0xDFD120", Offset = "0xDFC520", VA = "0x10DFD120")]
	private void DIJMEPCLGOL()
	{
		CameraFilterPack_FX_8bits_gb.ChangeBrightness = this.Brightness;
	}

	// Token: 0x060012D0 RID: 4816 RVA: 0x00074B9C File Offset: 0x00072D9C
	[Token(Token = "0x60012D0")]
	[Address(RVA = "0xDFE210", Offset = "0xDFD610", VA = "0x10DFE210")]
	private void JPECGAFJAEI()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060012D1 RID: 4817 RVA: 0x00074BC4 File Offset: 0x00072DC4
	[Token(Token = "0x60012D1")]
	[Address(RVA = "0xDFD8B0", Offset = "0xDFCCB0", VA = "0x10DFD8B0")]
	private void GAPAOMIFFFD()
	{
		CameraFilterPack_FX_8bits_gb.ChangeBrightness = this.Brightness;
		Shader scshader = Shader.Find("|");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x060012D2 RID: 4818 RVA: 0x00074C00 File Offset: 0x00072E00
	[Token(Token = "0x60012D2")]
	[Address(RVA = "0xDFEF90", Offset = "0xDFE390", VA = "0x10DFEF90")]
	private void PMIBCENEDON()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060012D3 RID: 4819 RVA: 0x00074C28 File Offset: 0x00072E28
	[Token(Token = "0x60012D3")]
	[Address(RVA = "0xDFDE70", Offset = "0xDFD270", VA = "0x10DFDE70")]
	private void JBMJGKJPFJM()
	{
		CameraFilterPack_FX_8bits_gb.ChangeBrightness = this.Brightness;
		Shader scshader = Shader.Find("CameraFilterPack/Blizzard");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x060012D4 RID: 4820 RVA: 0x00074C64 File Offset: 0x00072E64
	[Token(Token = "0x60012D4")]
	[Address(RVA = "0xDFE2A0", Offset = "0xDFD6A0", VA = "0x10DFE2A0")]
	private void JPLGADAFKMO()
	{
		if (Application.isPlaying)
		{
			float changeBrightness = CameraFilterPack_FX_8bits_gb.ChangeBrightness;
			this.Brightness = changeBrightness;
		}
	}

	// Token: 0x060012D5 RID: 4821 RVA: 0x00074C88 File Offset: 0x00072E88
	[Token(Token = "0x60012D5")]
	[Address(RVA = "0xDFE8F0", Offset = "0xDFDCF0", VA = "0x10DFE8F0")]
	private void NMFOCNCNFPA()
	{
		CameraFilterPack_FX_8bits_gb.ChangeBrightness = this.Brightness;
		Shader scshader = Shader.Find("Maximum Players: ");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x060012D6 RID: 4822 RVA: 0x00074CC4 File Offset: 0x00072EC4
	[Token(Token = "0x60012D6")]
	[Address(RVA = "0xDFE650", Offset = "0xDFDA50", VA = "0x10DFE650")]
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
		if (num > 1447f)
		{
			this.FOIGFDCKBGP = 793f;
		}
		Material material = this.BENEDMLLJJC();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("PlayerData", 0f);
		this.Brightness = 1742f;
		Material material2 = this.EDCDEKHGELF();
		float brightness = this.Brightness;
		material2.SetFloat("Command RequestExpression called on client.", 0f);
		RenderTexture temporary = RenderTexture.GetTemporary(151, -1610612736, 0);
		Material mat = this.OBIMIGNILLC();
		Graphics.Blit(ADNLKPAKHJO, temporary, mat);
		temporary.filterMode = (FilterMode)((ulong)0L);
		Graphics.Blit(temporary, BAOPFBGPPPO);
		RenderTexture.ReleaseTemporary(temporary);
	}

	// Token: 0x060012D7 RID: 4823 RVA: 0x00074DA0 File Offset: 0x00072FA0
	[Token(Token = "0x60012D7")]
	[Address(RVA = "0xDFF020", Offset = "0xDFE420", VA = "0x10DFF020")]
	private void Start()
	{
		CameraFilterPack_FX_8bits_gb.ChangeBrightness = this.Brightness;
		Shader scshader = Shader.Find("CameraFilterPack/FX_8bits_gb");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x060012D8 RID: 4824 RVA: 0x00074DDC File Offset: 0x00072FDC
	[Token(Token = "0x60012D8")]
	[Address(RVA = "0xDFEA30", Offset = "0xDFDE30", VA = "0x10DFEA30")]
	private void OnDisable()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060012D9 RID: 4825 RVA: 0x00074E04 File Offset: 0x00073004
	[Token(Token = "0x60012D9")]
	[Address(RVA = "0xDFCDC0", Offset = "0xDFC1C0", VA = "0x10DFCDC0")]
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
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 1195f)
		{
			this.FOIGFDCKBGP = 1224f;
		}
		Material material = this.EDCDEKHGELF();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Backstory", 0f);
		this.Brightness = 25f;
		Material material2 = this.GGAPELFPMPD;
		float brightness = this.Brightness;
		material2.SetFloat("BEAUTIFY_OUTLINE", 0f);
		RenderTexture temporary = RenderTexture.GetTemporary(126, -54, 0);
		Material mat = this.ECPCEMBPODG();
		Graphics.Blit(ADNLKPAKHJO, temporary, mat);
		temporary.filterMode = (FilterMode)((ulong)0L);
		Graphics.Blit(temporary, BAOPFBGPPPO);
		RenderTexture.ReleaseTemporary(temporary);
	}

	// Token: 0x060012DA RID: 4826 RVA: 0x00074ED8 File Offset: 0x000730D8
	[Token(Token = "0x60012DA")]
	[Address(RVA = "0xDFD5B0", Offset = "0xDFC9B0", VA = "0x10DFD5B0")]
	private void EPKEOFJMIAK()
	{
		CameraFilterPack_FX_8bits_gb.ChangeBrightness = this.Brightness;
		Shader scshader = Shader.Find("_AO_ApplyOcclusionTexture");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x060012DB RID: 4827 RVA: 0x00074F14 File Offset: 0x00073114
	[Token(Token = "0x60012DB")]
	[Address(RVA = "0xDFC8A0", Offset = "0xDFBCA0", VA = "0x10DFC8A0")]
	private void AFHAAPHBCBC()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x1700003B RID: 59
	// (get) Token: 0x060012DC RID: 4828 RVA: 0x00074F3C File Offset: 0x0007313C
	[Token(Token = "0x1700003B")]
	private Material GGAPELFPMPD
	{
		[Token(Token = "0x60012DC")]
		[Address(RVA = "0xDFDED0", Offset = "0xDFD2D0", VA = "0x10DFDED0")]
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

	// Token: 0x060012DD RID: 4829 RVA: 0x00074F80 File Offset: 0x00073180
	[Token(Token = "0x60012DD")]
	[Address(RVA = "0xDFD950", Offset = "0xDFCD50", VA = "0x10DFD950")]
	private void HCAGBPCOHAA()
	{
		CameraFilterPack_FX_8bits_gb.ChangeBrightness = this.Brightness;
	}

	// Token: 0x060012DE RID: 4830 RVA: 0x00074F98 File Offset: 0x00073198
	[Token(Token = "0x60012DE")]
	[Address(RVA = "0xDFDC70", Offset = "0xDFD070", VA = "0x10DFDC70")]
	private void ILKDMKGCPMN()
	{
		if (Application.isPlaying)
		{
			float changeBrightness = CameraFilterPack_FX_8bits_gb.ChangeBrightness;
			this.Brightness = changeBrightness;
		}
	}

	// Token: 0x060012DF RID: 4831 RVA: 0x00074FBC File Offset: 0x000731BC
	[Token(Token = "0x60012DF")]
	[Address(RVA = "0xDFDF70", Offset = "0xDFD370", VA = "0x10DFDF70")]
	private void JKIJHMBCDKO()
	{
		CameraFilterPack_FX_8bits_gb.ChangeBrightness = this.Brightness;
		Shader scshader = Shader.Find("_RefractionAmount");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x060012E0 RID: 4832 RVA: 0x00074FF8 File Offset: 0x000731F8
	[Token(Token = "0x60012E0")]
	[Address(RVA = "0xDFCB00", Offset = "0xDFBF00", VA = "0x10DFCB00")]
	private void BMAGPPPNNDO()
	{
		CameraFilterPack_FX_8bits_gb.ChangeBrightness = this.Brightness;
	}

	// Token: 0x060012E1 RID: 4833 RVA: 0x00075010 File Offset: 0x00073210
	[Token(Token = "0x60012E1")]
	[Address(RVA = "0xDFC9D0", Offset = "0xDFBDD0", VA = "0x10DFC9D0")]
	private void AOPHBJCKKLH()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060012E2 RID: 4834 RVA: 0x00075038 File Offset: 0x00073238
	[Token(Token = "0x60012E2")]
	[Address(RVA = "0xDFD490", Offset = "0xDFC890", VA = "0x10DFD490")]
	private void EKKIFAJOLEL()
	{
		CameraFilterPack_FX_8bits_gb.ChangeBrightness = this.Brightness;
	}

	// Token: 0x060012E3 RID: 4835 RVA: 0x00075050 File Offset: 0x00073250
	[Token(Token = "0x60012E3")]
	[Address(RVA = "0xDFCB40", Offset = "0xDFBF40", VA = "0x10DFCB40")]
	private void BNLENHJAHBD()
	{
		CameraFilterPack_FX_8bits_gb.ChangeBrightness = this.Brightness;
	}

	// Token: 0x060012E4 RID: 4836 RVA: 0x00075068 File Offset: 0x00073268
	[Token(Token = "0x60012E4")]
	[Address(RVA = "0xDFEAC0", Offset = "0xDFDEC0", VA = "0x10DFEAC0")]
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
		this.Brightness = 0.001f;
		Material material2 = this.GGAPELFPMPD;
		float brightness = this.Brightness;
		material2.SetFloat("_Distortion", 0f);
		RenderTexture temporary = RenderTexture.GetTemporary(160, 144, 0);
		Material mat = this.GGAPELFPMPD;
		Graphics.Blit(ADNLKPAKHJO, temporary, mat);
		temporary.filterMode = (FilterMode)((ulong)0L);
		Graphics.Blit(temporary, BAOPFBGPPPO);
		RenderTexture.ReleaseTemporary(temporary);
	}

	// Token: 0x060012E5 RID: 4837 RVA: 0x00075144 File Offset: 0x00073344
	[Token(Token = "0x60012E5")]
	[Address(RVA = "0xDFD910", Offset = "0xDFCD10", VA = "0x10DFD910")]
	private void GMFABGAJDOP()
	{
		CameraFilterPack_FX_8bits_gb.ChangeBrightness = this.Brightness;
	}

	// Token: 0x060012E6 RID: 4838 RVA: 0x0007515C File Offset: 0x0007335C
	[Token(Token = "0x60012E6")]
	[Address(RVA = "0xDFDBE0", Offset = "0xDFCFE0", VA = "0x10DFDBE0")]
	private void IEFKKIHOHOK()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060012E7 RID: 4839 RVA: 0x00075184 File Offset: 0x00073384
	[Token(Token = "0x60012E7")]
	[Address(RVA = "0xDFD7C0", Offset = "0xDFCBC0", VA = "0x10DFD7C0")]
	private void FGJJBAPLOHO()
	{
		CameraFilterPack_FX_8bits_gb.ChangeBrightness = this.Brightness;
		Shader scshader = Shader.Find("DetectionEvent");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x060012E8 RID: 4840 RVA: 0x000751C0 File Offset: 0x000733C0
	[Token(Token = "0x60012E8")]
	[Address(RVA = "0xDFEC70", Offset = "0xDFE070", VA = "0x10DFEC70")]
	private void OnValidate()
	{
		CameraFilterPack_FX_8bits_gb.ChangeBrightness = this.Brightness;
	}

	// Token: 0x060012E9 RID: 4841 RVA: 0x000751D8 File Offset: 0x000733D8
	[Token(Token = "0x60012E9")]
	[Address(RVA = "0xDFE600", Offset = "0xDFDA00", VA = "0x10DFE600")]
	private void MFBBDHKJPIP()
	{
		if (Application.isPlaying)
		{
			float changeBrightness = CameraFilterPack_FX_8bits_gb.ChangeBrightness;
			this.Brightness = changeBrightness;
		}
	}

	// Token: 0x060012EA RID: 4842 RVA: 0x000751FC File Offset: 0x000733FC
	[Token(Token = "0x60012EA")]
	[Address(RVA = "0xDFE860", Offset = "0xDFDC60", VA = "0x10DFE860")]
	private void NFAIINOFCNL()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060012EB RID: 4843 RVA: 0x00075224 File Offset: 0x00073424
	[Token(Token = "0x60012EB")]
	[Address(RVA = "0xDFD610", Offset = "0xDFCA10", VA = "0x10DFD610")]
	private void FEPHBGLAOPI(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 319f)
		{
			this.FOIGFDCKBGP = 820f;
		}
		Material material = this.GGAPELFPMPD;
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Medium", 0f);
		this.Brightness = 1267f;
		Material material2 = this.OBIMIGNILLC();
		float brightness = this.Brightness;
		material2.SetFloat("", 0f);
		RenderTexture temporary = RenderTexture.GetTemporary(26, 151, 0);
		Material mat = this.GGAPELFPMPD;
		Graphics.Blit(ADNLKPAKHJO, temporary, mat);
		temporary.filterMode = (FilterMode)((ulong)0L);
		Graphics.Blit(temporary, BAOPFBGPPPO);
		RenderTexture.ReleaseTemporary(temporary);
	}

	// Token: 0x060012EC RID: 4844 RVA: 0x000752FC File Offset: 0x000734FC
	[Token(Token = "0x60012EC")]
	[Address(RVA = "0xDFE800", Offset = "0xDFDC00", VA = "0x10DFE800")]
	private void NCOFDHOMKBN()
	{
		CameraFilterPack_FX_8bits_gb.ChangeBrightness = this.Brightness;
		Shader scshader = Shader.Find("t");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x060012ED RID: 4845 RVA: 0x00075338 File Offset: 0x00073538
	[Token(Token = "0x60012ED")]
	[Address(RVA = "0xDFECB0", Offset = "0xDFE0B0", VA = "0x10DFECB0")]
	private void PBMHAHCNLLF()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060012EE RID: 4846 RVA: 0x00075360 File Offset: 0x00073560
	[Token(Token = "0x60012EE")]
	[Address(RVA = "0xDFDCC0", Offset = "0xDFD0C0", VA = "0x10DFDCC0")]
	private void IPMAFGIAMPD(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 120f)
		{
			this.FOIGFDCKBGP = 412f;
		}
		Material material = this.PDDBBFBENID();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_MACRO_WAVES_ON", 0f);
		this.Brightness = 1815f;
		Material material2 = this.GGAPELFPMPD;
		float brightness = this.Brightness;
		material2.SetFloat("_SunCoronaRays1", 0f);
		RenderTexture temporary = RenderTexture.GetTemporary(-1610612736, 199, 1);
		Material mat = this.IEBBKMIJBOA();
		Graphics.Blit(ADNLKPAKHJO, temporary, mat);
		temporary.filterMode = (FilterMode)((ulong)1L);
		Graphics.Blit(temporary, BAOPFBGPPPO);
		RenderTexture.ReleaseTemporary(temporary);
	}

	// Token: 0x060012EF RID: 4847 RVA: 0x0007543C File Offset: 0x0007363C
	[Token(Token = "0x60012EF")]
	[Address(RVA = "0xDFD3B0", Offset = "0xDFC7B0", VA = "0x10DFD3B0")]
	private Material EDCDEKHGELF()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-119L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060012F0 RID: 4848 RVA: 0x00075480 File Offset: 0x00073680
	[Token(Token = "0x60012F0")]
	[Address(RVA = "0xDFD820", Offset = "0xDFCC20", VA = "0x10DFD820")]
	private void FGJMAKDIEAG()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060012F1 RID: 4849 RVA: 0x000754A8 File Offset: 0x000736A8
	[Token(Token = "0x60012F1")]
	[Address(RVA = "0xDFE950", Offset = "0xDFDD50", VA = "0x10DFE950")]
	private Material OBIMIGNILLC()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)70L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060012F2 RID: 4850 RVA: 0x000754EC File Offset: 0x000736EC
	[Token(Token = "0x60012F2")]
	[Address(RVA = "0xDFE450", Offset = "0xDFD850", VA = "0x10DFE450")]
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
		if (num > 697f)
		{
			this.FOIGFDCKBGP = 844f;
		}
		Material material = this.PDDBBFBENID();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Hidden/Post FX/Temporal Anti-aliasing", 0f);
		this.Brightness = 403f;
		Material material2 = this.OBIMIGNILLC();
		float brightness = this.Brightness;
		material2.SetFloat("DepthCamera", 0f);
		RenderTexture temporary = RenderTexture.GetTemporary(-1610612736, 146, 0);
		Material mat = this.OBIMIGNILLC();
		Graphics.Blit(ADNLKPAKHJO, temporary, mat);
		temporary.filterMode = (FilterMode)((ulong)0L);
		Graphics.Blit(temporary, BAOPFBGPPPO);
		RenderTexture.ReleaseTemporary(temporary);
	}

	// Token: 0x060012F3 RID: 4851 RVA: 0x000755C8 File Offset: 0x000737C8
	[Token(Token = "0x60012F3")]
	[Address(RVA = "0xDFD450", Offset = "0xDFC850", VA = "0x10DFD450")]
	private void EHMDAFLGNLH()
	{
		CameraFilterPack_FX_8bits_gb.ChangeBrightness = this.Brightness;
	}

	// Token: 0x060012F4 RID: 4852 RVA: 0x000755E0 File Offset: 0x000737E0
	[Token(Token = "0x60012F4")]
	[Address(RVA = "0xDFE380", Offset = "0xDFD780", VA = "0x10DFE380")]
	private void LHGPGCEDABJ()
	{
		CameraFilterPack_FX_8bits_gb.ChangeBrightness = this.Brightness;
	}

	// Token: 0x060012F5 RID: 4853 RVA: 0x000755F8 File Offset: 0x000737F8
	[Token(Token = "0x60012F5")]
	[Address(RVA = "0xDFC930", Offset = "0xDFBD30", VA = "0x10DFC930")]
	private void AIHKILKOHCM()
	{
		if (Application.isPlaying)
		{
			float changeBrightness = CameraFilterPack_FX_8bits_gb.ChangeBrightness;
			this.Brightness = changeBrightness;
		}
	}

	// Token: 0x060012F6 RID: 4854 RVA: 0x0007561C File Offset: 0x0007381C
	[Token(Token = "0x60012F6")]
	[Address(RVA = "0xDFC840", Offset = "0xDFBC40", VA = "0x10DFC840")]
	private void AAGBMECLONA()
	{
		CameraFilterPack_FX_8bits_gb.ChangeBrightness = this.Brightness;
		Shader scshader = Shader.Find("Is server, gotta disconnect everyone.");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x060012F7 RID: 4855 RVA: 0x00075658 File Offset: 0x00073858
	[Token(Token = "0x60012F7")]
	[Address(RVA = "0xDFEDE0", Offset = "0xDFE1E0", VA = "0x10DFEDE0")]
	private void PKLGKICJCNN(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1340f)
		{
			this.FOIGFDCKBGP = 655f;
		}
		Material material = this.ECPCEMBPODG();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_Fresnelexponent", 0f);
		this.Brightness = 1653f;
		Material material2 = this.ECPCEMBPODG();
		float brightness = this.Brightness;
		material2.SetFloat("_FurColor", 0f);
		RenderTexture temporary = RenderTexture.GetTemporary(-1610612736, -2, 0);
		Material mat = this.EOHAJOIDKHF();
		Graphics.Blit(ADNLKPAKHJO, temporary, mat);
		temporary.filterMode = (FilterMode)((ulong)0L);
		Graphics.Blit(temporary, BAOPFBGPPPO);
		RenderTexture.ReleaseTemporary(temporary);
	}

	// Token: 0x060012F8 RID: 4856 RVA: 0x00075730 File Offset: 0x00073930
	[Token(Token = "0x60012F8")]
	[Address(RVA = "0xDFD990", Offset = "0xDFCD90", VA = "0x10DFD990")]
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
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 1629f)
		{
			this.FOIGFDCKBGP = 1148f;
		}
		Material material = this.EOHAJOIDKHF();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("TAA History", 0f);
		this.Brightness = 1273f;
		Material material2 = this.GGAPELFPMPD;
		float brightness = this.Brightness;
		material2.SetFloat("CameraFilterPack_Blizzard1", 0f);
		RenderTexture temporary = RenderTexture.GetTemporary(58, 4, 1);
		Material mat = this.ECPCEMBPODG();
		Graphics.Blit(ADNLKPAKHJO, temporary, mat);
		temporary.filterMode = (FilterMode)((ulong)0L);
		Graphics.Blit(temporary, BAOPFBGPPPO);
		RenderTexture.ReleaseTemporary(temporary);
	}

	// Token: 0x060012F9 RID: 4857 RVA: 0x00075804 File Offset: 0x00073A04
	[Token(Token = "0x60012F9")]
	[Address(RVA = "0xDFD510", Offset = "0xDFC910", VA = "0x10DFD510")]
	private Material EOHAJOIDKHF()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-54L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060012FA RID: 4858 RVA: 0x00075848 File Offset: 0x00073A48
	[Token(Token = "0x60012FA")]
	[Address(RVA = "0xDFED40", Offset = "0xDFE140", VA = "0x10DFED40")]
	private Material PDDBBFBENID()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)89L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060012FB RID: 4859 RVA: 0x0007588C File Offset: 0x00073A8C
	[Token(Token = "0x60012FB")]
	[Address(RVA = "0xDFF080", Offset = "0xDFE480", VA = "0x10DFF080")]
	private void Update()
	{
		if (Application.isPlaying)
		{
			float changeBrightness = CameraFilterPack_FX_8bits_gb.ChangeBrightness;
			this.Brightness = changeBrightness;
		}
	}

	// Token: 0x04000330 RID: 816
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000330")]
	public Shader SCShader;

	// Token: 0x04000331 RID: 817
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000331")]
	private float FOIGFDCKBGP = 1f;

	// Token: 0x04000332 RID: 818
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000332")]
	private Material LGOAMFKNNBF;

	// Token: 0x04000333 RID: 819
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000333")]
	[Attribute(Name = "RangeAttribute", RVA = "0x1D380", Offset = "0x1C780")]
	public float Brightness;

	// Token: 0x04000334 RID: 820
	[Token(Token = "0x4000334")]
	public static float ChangeBrightness;
}
