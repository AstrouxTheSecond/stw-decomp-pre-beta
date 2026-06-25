using System;
using Cpp2IlInjected;
using Mono;
using UnityEngine;

// Token: 0x02000068 RID: 104
[Token(Token = "0x2000068")]
[ExecuteInEditMode]
[Attribute(Name = "AddComponentMenu", RVA = "0x27230", Offset = "0x26630")]
public class CameraFilterPack_FX_8bits : MonoBehaviour
{
	// Token: 0x06001295 RID: 4757 RVA: 0x00073A28 File Offset: 0x00071C28
	[Token(Token = "0x6001295")]
	[Address(RVA = "0xDFB580", Offset = "0xDFA980", VA = "0x10DFB580")]
	private void EDGPGGLMHAP()
	{
		if (Application.isPlaying)
		{
			float changeBrightness = CameraFilterPack_FX_8bits.ChangeBrightness;
			this.Brightness = changeBrightness;
			int changeResolutionX = CameraFilterPack_FX_8bits.ChangeResolutionX;
			this.ResolutionX = changeResolutionX;
			int changeResolutionY = CameraFilterPack_FX_8bits.ChangeResolutionY;
			this.ResolutionY = changeResolutionY;
		}
	}

	// Token: 0x06001296 RID: 4758 RVA: 0x00073A64 File Offset: 0x00071C64
	[Token(Token = "0x6001296")]
	[Address(RVA = "0xDFC640", Offset = "0xDFBA40", VA = "0x10DFC640")]
	private void PLMPGOFEIKD()
	{
		if (Application.isPlaying)
		{
			float changeBrightness = CameraFilterPack_FX_8bits.ChangeBrightness;
			this.Brightness = changeBrightness;
			int changeResolutionX = CameraFilterPack_FX_8bits.ChangeResolutionX;
			this.ResolutionX = changeResolutionX;
			int changeResolutionY = CameraFilterPack_FX_8bits.ChangeResolutionY;
			this.ResolutionY = changeResolutionY;
		}
	}

	// Token: 0x06001297 RID: 4759 RVA: 0x00073AA0 File Offset: 0x00071CA0
	[Token(Token = "0x6001297")]
	[Address(RVA = "0xDFC7B0", Offset = "0xDFBBB0", VA = "0x10DFC7B0")]
	private void Update()
	{
		if (Application.isPlaying)
		{
			float changeBrightness = CameraFilterPack_FX_8bits.ChangeBrightness;
			this.Brightness = changeBrightness;
			int changeResolutionX = CameraFilterPack_FX_8bits.ChangeResolutionX;
			this.ResolutionX = changeResolutionX;
			int changeResolutionY = CameraFilterPack_FX_8bits.ChangeResolutionY;
			this.ResolutionY = changeResolutionY;
		}
	}

	// Token: 0x06001298 RID: 4760 RVA: 0x00073ADC File Offset: 0x00071CDC
	[Token(Token = "0x6001298")]
	[Address(RVA = "0xDFB0F0", Offset = "0xDFA4F0", VA = "0x10DFB0F0")]
	private void AJMECFAPEPP()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001299 RID: 4761 RVA: 0x00073B04 File Offset: 0x00071D04
	[Token(Token = "0x6001299")]
	[Address(RVA = "0xDFAEF0", Offset = "0xDFA2F0", VA = "0x10DFAEF0")]
	private void ABCFNHGFAKD(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 783f)
		{
			this.FOIGFDCKBGP = 1839f;
		}
		Material material = this.GGAPELFPMPD;
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_Glow", 0f);
		this.Brightness = 1860f;
		Material material2 = this.BKCPFGKFNGH();
		float brightness = this.Brightness;
		material2.SetFloat("g", 0f);
		RenderTexture temporary = RenderTexture.GetTemporary(1, 0, 0);
		Material mat = this.LIAAPOPKABG();
		Graphics.Blit(ADNLKPAKHJO, temporary, mat);
		temporary.filterMode = (FilterMode)((ulong)0L);
		Graphics.Blit(temporary, BAOPFBGPPPO);
		RenderTexture.ReleaseTemporary(temporary);
	}

	// Token: 0x0600129A RID: 4762 RVA: 0x00073BD8 File Offset: 0x00071DD8
	[Token(Token = "0x600129A")]
	[Address(RVA = "0xDFB180", Offset = "0xDFA580", VA = "0x10DFB180")]
	private Material BKCPFGKFNGH()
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

	// Token: 0x0600129B RID: 4763 RVA: 0x00073C1C File Offset: 0x00071E1C
	[Token(Token = "0x600129B")]
	[Address(RVA = "0xDFBCF0", Offset = "0xDFB0F0", VA = "0x10DFBCF0")]
	private Material KKAOEAPEIMM()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)21L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x0600129C RID: 4764 RVA: 0x00073C60 File Offset: 0x00071E60
	[Token(Token = "0x600129C")]
	[Address(RVA = "0xDFB5E0", Offset = "0xDFA9E0", VA = "0x10DFB5E0")]
	private void ELEFHLDPNNI()
	{
		CameraFilterPack_FX_8bits.ChangeBrightness = this.Brightness;
		CameraFilterPack_FX_8bits.ChangeResolutionX = this.ResolutionX;
		CameraFilterPack_FX_8bits.ChangeResolutionY = this.ResolutionY;
	}

	// Token: 0x0600129D RID: 4765 RVA: 0x00073C90 File Offset: 0x00071E90
	[Token(Token = "0x600129D")]
	[Address(RVA = "0xDFBCA0", Offset = "0xDFB0A0", VA = "0x10DFBCA0")]
	private void KAPHLOMIHFN()
	{
		CameraFilterPack_FX_8bits.ChangeBrightness = this.Brightness;
		CameraFilterPack_FX_8bits.ChangeResolutionX = this.ResolutionX;
		CameraFilterPack_FX_8bits.ChangeResolutionY = this.ResolutionY;
	}

	// Token: 0x0600129E RID: 4766 RVA: 0x00073CC0 File Offset: 0x00071EC0
	[Token(Token = "0x600129E")]
	[Address(RVA = "0xDFB520", Offset = "0xDFA920", VA = "0x10DFB520")]
	private void EBAMGIDGOOD()
	{
		if (Application.isPlaying)
		{
			float changeBrightness = CameraFilterPack_FX_8bits.ChangeBrightness;
			this.Brightness = changeBrightness;
			int changeResolutionX = CameraFilterPack_FX_8bits.ChangeResolutionX;
			this.ResolutionX = changeResolutionX;
			int changeResolutionY = CameraFilterPack_FX_8bits.ChangeResolutionY;
			this.ResolutionY = changeResolutionY;
		}
	}

	// Token: 0x0600129F RID: 4767 RVA: 0x00073CFC File Offset: 0x00071EFC
	[Token(Token = "0x600129F")]
	[Address(RVA = "0xDFC6A0", Offset = "0xDFBAA0", VA = "0x10DFC6A0")]
	private void POMAPPANCHA()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060012A0 RID: 4768 RVA: 0x00073D24 File Offset: 0x00071F24
	[Token(Token = "0x60012A0")]
	[Address(RVA = "0xDFBD90", Offset = "0xDFB190", VA = "0x10DFBD90")]
	private void LDGGALIDJLM()
	{
		CameraFilterPack_FX_8bits.ChangeBrightness = this.Brightness;
		CameraFilterPack_FX_8bits.ChangeResolutionX = this.ResolutionX;
		CameraFilterPack_FX_8bits.ChangeResolutionY = this.ResolutionY;
		Shader scshader = Shader.Find("");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x060012A1 RID: 4769 RVA: 0x00073D74 File Offset: 0x00071F74
	[Token(Token = "0x60012A1")]
	[Address(RVA = "0xDFB850", Offset = "0xDFAC50", VA = "0x10DFB850")]
	private void HPPCOBHICCM()
	{
		if (Application.isPlaying)
		{
			float changeBrightness = CameraFilterPack_FX_8bits.ChangeBrightness;
			this.Brightness = changeBrightness;
			int changeResolutionX = CameraFilterPack_FX_8bits.ChangeResolutionX;
			this.ResolutionX = changeResolutionX;
			int changeResolutionY = CameraFilterPack_FX_8bits.ChangeResolutionY;
			this.ResolutionY = changeResolutionY;
		}
	}

	// Token: 0x060012A2 RID: 4770 RVA: 0x00073DB0 File Offset: 0x00071FB0
	[Token(Token = "0x60012A2")]
	[Address(RVA = "0xDFC070", Offset = "0xDFB470", VA = "0x10DFC070")]
	private void NDCKKKFDBOH()
	{
		if (Application.isPlaying)
		{
			float changeBrightness = CameraFilterPack_FX_8bits.ChangeBrightness;
			this.Brightness = changeBrightness;
			int changeResolutionX = CameraFilterPack_FX_8bits.ChangeResolutionX;
			this.ResolutionX = changeResolutionX;
			int changeResolutionY = CameraFilterPack_FX_8bits.ChangeResolutionY;
			this.ResolutionY = changeResolutionY;
		}
	}

	// Token: 0x060012A3 RID: 4771 RVA: 0x00073DEC File Offset: 0x00071FEC
	[Token(Token = "0x60012A3")]
	[Address(RVA = "0xDFBE10", Offset = "0xDFB210", VA = "0x10DFBE10")]
	private void LEENPAJEGPH()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060012A4 RID: 4772 RVA: 0x00073E14 File Offset: 0x00072014
	[Token(Token = "0x60012A4")]
	[Address(RVA = "0xDFC4C0", Offset = "0xDFB8C0", VA = "0x10DFC4C0")]
	private void OnValidate()
	{
		CameraFilterPack_FX_8bits.ChangeBrightness = this.Brightness;
		CameraFilterPack_FX_8bits.ChangeResolutionX = this.ResolutionX;
		CameraFilterPack_FX_8bits.ChangeResolutionY = this.ResolutionY;
	}

	// Token: 0x060012A5 RID: 4773 RVA: 0x00073E44 File Offset: 0x00072044
	[Token(Token = "0x60012A5")]
	[Address(RVA = "0xDFBF90", Offset = "0xDFB390", VA = "0x10DFBF90")]
	private void LJCJBNIBJEM()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060012A6 RID: 4774 RVA: 0x00073E6C File Offset: 0x0007206C
	[Token(Token = "0x60012A6")]
	[Address(RVA = "0xDFBC10", Offset = "0xDFB010", VA = "0x10DFBC10")]
	private void JPECGAFJAEI()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060012A7 RID: 4775 RVA: 0x00073E94 File Offset: 0x00072094
	[Token(Token = "0x60012A7")]
	[Address(RVA = "0xDFB7B0", Offset = "0xDFABB0", VA = "0x10DFB7B0")]
	private Material HHDHHLGCGKE()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-28L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060012A8 RID: 4776 RVA: 0x00073ED8 File Offset: 0x000720D8
	[Token(Token = "0x60012A8")]
	[Address(RVA = "0xDFB630", Offset = "0xDFAA30", VA = "0x10DFB630")]
	private void FFCBLLCCPLP()
	{
		if (Application.isPlaying)
		{
			float changeBrightness = CameraFilterPack_FX_8bits.ChangeBrightness;
			this.Brightness = changeBrightness;
			int changeResolutionX = CameraFilterPack_FX_8bits.ChangeResolutionX;
			this.ResolutionX = changeResolutionX;
			int changeResolutionY = CameraFilterPack_FX_8bits.ChangeResolutionY;
			this.ResolutionY = changeResolutionY;
		}
	}

	// Token: 0x060012A9 RID: 4777 RVA: 0x00073F14 File Offset: 0x00072114
	[Token(Token = "0x60012A9")]
	[Address(RVA = "0xDFC310", Offset = "0xDFB710", VA = "0x10DFC310")]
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
		RenderTexture temporary = RenderTexture.GetTemporary(0, 0, 0);
		Material mat = this.GGAPELFPMPD;
		Graphics.Blit(ADNLKPAKHJO, temporary, mat);
		temporary.filterMode = (FilterMode)((ulong)0L);
		Graphics.Blit(temporary, BAOPFBGPPPO);
		RenderTexture.ReleaseTemporary(temporary);
	}

	// Token: 0x060012AA RID: 4778 RVA: 0x00073FE8 File Offset: 0x000721E8
	[Token(Token = "0x60012AA")]
	[Address(RVA = "0xDFC5B0", Offset = "0xDFB9B0", VA = "0x10DFC5B0")]
	private void PKCDHGGFFFA()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060012AB RID: 4779 RVA: 0x00074010 File Offset: 0x00072210
	[Token(Token = "0x60012AB")]
	[Address(RVA = "0xDFB8B0", Offset = "0xDFACB0", VA = "0x10DFB8B0")]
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
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 1992f)
		{
			this.FOIGFDCKBGP = 390f;
		}
		Material material = this.GGAPELFPMPD;
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_RefractionTex", 0f);
		this.Brightness = 661f;
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag2;
		if (flag2)
		{
			Material material2 = new Material(this.SCShader);
			this.LGOAMFKNNBF = material2;
			material2.hideFlags = (HideFlags)((ulong)-28L);
		}
		Material lgoamfknnbf2 = this.LGOAMFKNNBF;
		float brightness = this.Brightness;
		lgoamfknnbf2.SetFloat("Connecting", 0f);
		RenderTexture temporary = RenderTexture.GetTemporary(1, 0, 0);
		Material mat = this.LIAAPOPKABG();
		Graphics.Blit(ADNLKPAKHJO, temporary, mat);
		temporary.filterMode = (FilterMode)((ulong)0L);
		Graphics.Blit(temporary, BAOPFBGPPPO);
		RenderTexture.ReleaseTemporary(temporary);
	}

	// Token: 0x060012AC RID: 4780 RVA: 0x00074110 File Offset: 0x00072310
	[Token(Token = "0x60012AC")]
	[Address(RVA = "0xDFB690", Offset = "0xDFAA90", VA = "0x10DFB690")]
	private void FGCCHKBEKEH()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060012AD RID: 4781 RVA: 0x00074138 File Offset: 0x00072338
	[Token(Token = "0x60012AD")]
	[Address(RVA = "0xDFB720", Offset = "0xDFAB20", VA = "0x10DFB720")]
	private void HDJGIBLBKFG()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060012AE RID: 4782 RVA: 0x00074160 File Offset: 0x00072360
	[Token(Token = "0x60012AE")]
	[Address(RVA = "0xDFC150", Offset = "0xDFB550", VA = "0x10DFC150")]
	private void OFEEACNPCAJ()
	{
		CameraFilterPack_FX_8bits.ChangeBrightness = this.Brightness;
		CameraFilterPack_FX_8bits.ChangeResolutionX = this.ResolutionX;
		CameraFilterPack_FX_8bits.ChangeResolutionY = this.ResolutionY;
		Shader scshader = Shader.Find("");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x060012AF RID: 4783 RVA: 0x000741B0 File Offset: 0x000723B0
	[Token(Token = "0x60012AF")]
	[Address(RVA = "0xDFAEA0", Offset = "0xDFA2A0", VA = "0x10DFAEA0")]
	private void AAAGOJBHHCH()
	{
		CameraFilterPack_FX_8bits.ChangeBrightness = this.Brightness;
		CameraFilterPack_FX_8bits.ChangeResolutionX = this.ResolutionX;
		CameraFilterPack_FX_8bits.ChangeResolutionY = this.ResolutionY;
	}

	// Token: 0x060012B0 RID: 4784 RVA: 0x000741E0 File Offset: 0x000723E0
	[Token(Token = "0x60012B0")]
	[Address(RVA = "0xDFBEA0", Offset = "0xDFB2A0", VA = "0x10DFBEA0")]
	private void LEFEKEAFMAJ()
	{
		CameraFilterPack_FX_8bits.ChangeBrightness = this.Brightness;
		CameraFilterPack_FX_8bits.ChangeResolutionX = this.ResolutionX;
		CameraFilterPack_FX_8bits.ChangeResolutionY = this.ResolutionY;
	}

	// Token: 0x060012B1 RID: 4785 RVA: 0x00074210 File Offset: 0x00072410
	[Token(Token = "0x60012B1")]
	[Address(RVA = "0xDFC810", Offset = "0xDFBC10", VA = "0x10DFC810")]
	public CameraFilterPack_FX_8bits()
	{
	}

	// Token: 0x060012B2 RID: 4786 RVA: 0x00074244 File Offset: 0x00072444
	[Token(Token = "0x60012B2")]
	[Address(RVA = "0xDFB220", Offset = "0xDFA620", VA = "0x10DFB220")]
	private void CMDFKNAJFFM()
	{
		CameraFilterPack_FX_8bits.ChangeBrightness = this.Brightness;
		CameraFilterPack_FX_8bits.ChangeResolutionX = this.ResolutionX;
		CameraFilterPack_FX_8bits.ChangeResolutionY = this.ResolutionY;
	}

	// Token: 0x060012B3 RID: 4787 RVA: 0x00074274 File Offset: 0x00072474
	[Token(Token = "0x60012B3")]
	[Address(RVA = "0xDFC0D0", Offset = "0xDFB4D0", VA = "0x10DFC0D0")]
	private void OEBHPLBBLOO()
	{
		CameraFilterPack_FX_8bits.ChangeBrightness = this.Brightness;
		CameraFilterPack_FX_8bits.ChangeResolutionX = this.ResolutionX;
		CameraFilterPack_FX_8bits.ChangeResolutionY = this.ResolutionY;
		Shader scshader = Shader.Find("FurColorR");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x060012B4 RID: 4788 RVA: 0x000742C4 File Offset: 0x000724C4
	[Token(Token = "0x60012B4")]
	[Address(RVA = "0xDFBEF0", Offset = "0xDFB2F0", VA = "0x10DFBEF0")]
	private Material LIAAPOPKABG()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-114L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060012B5 RID: 4789 RVA: 0x00074308 File Offset: 0x00072508
	[Token(Token = "0x60012B5")]
	[Address(RVA = "0xDFC730", Offset = "0xDFBB30", VA = "0x10DFC730")]
	private void Start()
	{
		CameraFilterPack_FX_8bits.ChangeBrightness = this.Brightness;
		CameraFilterPack_FX_8bits.ChangeResolutionX = this.ResolutionX;
		CameraFilterPack_FX_8bits.ChangeResolutionY = this.ResolutionY;
		Shader scshader = Shader.Find("CameraFilterPack/FX_8bits");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x060012B6 RID: 4790 RVA: 0x00074358 File Offset: 0x00072558
	[Token(Token = "0x60012B6")]
	[Address(RVA = "0xDFBB80", Offset = "0xDFAF80", VA = "0x10DFBB80")]
	private void JLDBNICFKOL()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060012B7 RID: 4791 RVA: 0x00074380 File Offset: 0x00072580
	[Token(Token = "0x60012B7")]
	[Address(RVA = "0xDFC510", Offset = "0xDFB910", VA = "0x10DFC510")]
	private Material PDDBBFBENID()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)18L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060012B8 RID: 4792 RVA: 0x000743C4 File Offset: 0x000725C4
	[Token(Token = "0x60012B8")]
	[Address(RVA = "0xDFB0A0", Offset = "0xDFA4A0", VA = "0x10DFB0A0")]
	private void ACFBIIDPHAC()
	{
		CameraFilterPack_FX_8bits.ChangeBrightness = this.Brightness;
		CameraFilterPack_FX_8bits.ChangeResolutionX = this.ResolutionX;
		CameraFilterPack_FX_8bits.ChangeResolutionY = this.ResolutionY;
	}

	// Token: 0x060012B9 RID: 4793 RVA: 0x000743F4 File Offset: 0x000725F4
	[Token(Token = "0x60012B9")]
	[Address(RVA = "0xDFB4A0", Offset = "0xDFA8A0", VA = "0x10DFB4A0")]
	private void DDEBJBKMBNB()
	{
		CameraFilterPack_FX_8bits.ChangeBrightness = this.Brightness;
		CameraFilterPack_FX_8bits.ChangeResolutionX = this.ResolutionX;
		CameraFilterPack_FX_8bits.ChangeResolutionY = this.ResolutionY;
		Shader scshader = Shader.Find("_SmoothStart");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x060012BA RID: 4794 RVA: 0x00074444 File Offset: 0x00072644
	[Token(Token = "0x60012BA")]
	[Address(RVA = "0xDFC1D0", Offset = "0xDFB5D0", VA = "0x10DFC1D0")]
	private void OMMCKLLMABK()
	{
		if (Application.isPlaying)
		{
			float changeBrightness = CameraFilterPack_FX_8bits.ChangeBrightness;
			this.Brightness = changeBrightness;
			int changeResolutionX = CameraFilterPack_FX_8bits.ChangeResolutionX;
			this.ResolutionX = changeResolutionX;
			int changeResolutionY = CameraFilterPack_FX_8bits.ChangeResolutionY;
			this.ResolutionY = changeResolutionY;
		}
	}

	// Token: 0x060012BB RID: 4795 RVA: 0x00074480 File Offset: 0x00072680
	[Token(Token = "0x60012BB")]
	[Address(RVA = "0xDFB270", Offset = "0xDFA670", VA = "0x10DFB270")]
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
		if (num > 1141f)
		{
			this.FOIGFDCKBGP = 1045f;
		}
		Material material = this.GGAPELFPMPD;
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_Value4", 0f);
		this.Brightness = 611f;
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag2;
		if (flag2)
		{
			Material material2 = new Material(this.SCShader);
			this.LGOAMFKNNBF = material2;
			material2.hideFlags = (HideFlags)((ulong)21L);
		}
		Material lgoamfknnbf2 = this.LGOAMFKNNBF;
		float brightness = this.Brightness;
		lgoamfknnbf2.SetFloat("|", 0f);
		RenderTexture temporary = RenderTexture.GetTemporary(0, 0, 0);
		Material mat = this.BKCPFGKFNGH();
		Graphics.Blit(ADNLKPAKHJO, temporary, mat);
		temporary.filterMode = (FilterMode)((ulong)1L);
		Graphics.Blit(temporary, BAOPFBGPPPO);
		RenderTexture.ReleaseTemporary(temporary);
	}

	// Token: 0x060012BC RID: 4796 RVA: 0x00074580 File Offset: 0x00072780
	[Token(Token = "0x60012BC")]
	[Address(RVA = "0xDFC230", Offset = "0xDFB630", VA = "0x10DFC230")]
	private void OPBJGFICDGH()
	{
		CameraFilterPack_FX_8bits.ChangeBrightness = this.Brightness;
		CameraFilterPack_FX_8bits.ChangeResolutionX = this.ResolutionX;
		CameraFilterPack_FX_8bits.ChangeResolutionY = this.ResolutionY;
	}

	// Token: 0x060012BD RID: 4797 RVA: 0x000745B0 File Offset: 0x000727B0
	[Token(Token = "0x60012BD")]
	[Address(RVA = "0xDFC280", Offset = "0xDFB680", VA = "0x10DFC280")]
	private void OnDisable()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x1700003A RID: 58
	// (get) Token: 0x060012BE RID: 4798 RVA: 0x000745D8 File Offset: 0x000727D8
	[Token(Token = "0x1700003A")]
	private Material GGAPELFPMPD
	{
		[Token(Token = "0x60012BE")]
		[Address(RVA = "0xDFBAE0", Offset = "0xDFAEE0", VA = "0x10DFBAE0")]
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

	// Token: 0x060012BF RID: 4799 RVA: 0x0007461C File Offset: 0x0007281C
	[Token(Token = "0x60012BF")]
	[Address(RVA = "0xDFC020", Offset = "0xDFB420", VA = "0x10DFC020")]
	private void NAEMIHNDHPE()
	{
		CameraFilterPack_FX_8bits.ChangeBrightness = this.Brightness;
		CameraFilterPack_FX_8bits.ChangeResolutionX = this.ResolutionX;
		CameraFilterPack_FX_8bits.ChangeResolutionY = this.ResolutionY;
	}

	// Token: 0x04000327 RID: 807
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000327")]
	public Shader SCShader;

	// Token: 0x04000328 RID: 808
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000328")]
	private float FOIGFDCKBGP = 1f;

	// Token: 0x04000329 RID: 809
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000329")]
	private Material LGOAMFKNNBF;

	// Token: 0x0400032A RID: 810
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400032A")]
	[Attribute(Name = "RangeAttribute", RVA = "0x1D380", Offset = "0x1C780")]
	public float Brightness;

	// Token: 0x0400032B RID: 811
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400032B")]
	[Attribute(Name = "RangeAttribute", RVA = "0x272D0", Offset = "0x266D0")]
	public int ResolutionX = (int)((ulong)160L);

	// Token: 0x0400032C RID: 812
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400032C")]
	[Attribute(Name = "RangeAttribute", RVA = "0x27300", Offset = "0x26700")]
	public int ResolutionY = (int)((ulong)240L);

	// Token: 0x0400032D RID: 813
	[Token(Token = "0x400032D")]
	public static float ChangeBrightness;

	// Token: 0x0400032E RID: 814
	[Token(Token = "0x400032E")]
	public static int ChangeResolutionX;

	// Token: 0x0400032F RID: 815
	[Token(Token = "0x400032F")]
	public static int ChangeResolutionY;
}
