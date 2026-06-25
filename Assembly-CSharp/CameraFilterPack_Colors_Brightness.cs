using System;
using Cpp2IlInjected;
using Mono;
using UnityEngine;

// Token: 0x0200005F RID: 95
[Token(Token = "0x200005F")]
[ExecuteInEditMode]
[Attribute(Name = "AddComponentMenu", RVA = "0x26650", Offset = "0x25A50")]
public class CameraFilterPack_Colors_Brightness : MonoBehaviour
{
	// Token: 0x06000F37 RID: 3895 RVA: 0x00064334 File Offset: 0x00062534
	[Token(Token = "0x6000F37")]
	[Address(RVA = "0xEE6180", Offset = "0xEE5580", VA = "0x10EE6180")]
	private Material INPGELMAHHM()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)126L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000F38 RID: 3896 RVA: 0x00064378 File Offset: 0x00062578
	[Token(Token = "0x6000F38")]
	[Address(RVA = "0xEE8470", Offset = "0xEE7870", VA = "0x10EE8470")]
	private void PCKHAFJOGBP()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
		Shader scshader = Shader.Find("_Sharpen");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000F39 RID: 3897 RVA: 0x000643B4 File Offset: 0x000625B4
	[Token(Token = "0x6000F39")]
	[Address(RVA = "0xEE5600", Offset = "0xEE4A00", VA = "0x10EE5600")]
	private void GNAHMJIOIHH()
	{
		if (Application.isPlaying)
		{
			float changeBrightness = CameraFilterPack_Colors_Brightness.ChangeBrightness;
			this._Brightness = changeBrightness;
		}
	}

	// Token: 0x06000F3A RID: 3898 RVA: 0x000643D8 File Offset: 0x000625D8
	[Token(Token = "0x6000F3A")]
	[Address(RVA = "0xEE6A00", Offset = "0xEE5E00", VA = "0x10EE6A00")]
	private void KOKOPOPBHPI()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
	}

	// Token: 0x06000F3B RID: 3899 RVA: 0x000643F0 File Offset: 0x000625F0
	[Token(Token = "0x6000F3B")]
	[Address(RVA = "0xEE84D0", Offset = "0xEE78D0", VA = "0x10EE84D0")]
	private Material PCOABKKOCMN()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)3L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000F3C RID: 3900 RVA: 0x00064430 File Offset: 0x00062630
	[Token(Token = "0x6000F3C")]
	[Address(RVA = "0xEE5040", Offset = "0xEE4440", VA = "0x10EE5040")]
	private Material GGOPBKMCNFL()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-14L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000F3D RID: 3901 RVA: 0x00064474 File Offset: 0x00062674
	[Token(Token = "0x6000F3D")]
	[Address(RVA = "0xEE7670", Offset = "0xEE6A70", VA = "0x10EE7670")]
	private void NIDAMJCDNAE()
	{
		if (Application.isPlaying)
		{
			float changeBrightness = CameraFilterPack_Colors_Brightness.ChangeBrightness;
			this._Brightness = changeBrightness;
		}
	}

	// Token: 0x06000F3E RID: 3902 RVA: 0x00064498 File Offset: 0x00062698
	[Token(Token = "0x6000F3E")]
	[Address(RVA = "0xEE3280", Offset = "0xEE2680", VA = "0x10EE3280")]
	private void ALFILFKFECA()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
		Shader scshader = Shader.Find("|");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000F3F RID: 3903 RVA: 0x000644D4 File Offset: 0x000626D4
	[Token(Token = "0x6000F3F")]
	[Address(RVA = "0xEE46C0", Offset = "0xEE3AC0", VA = "0x10EE46C0")]
	private void EBKCOAGKMDN(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		Material material = this.KODNIEAKHEN();
		float brightness = this._Brightness;
		material.SetFloat("_Parasite", 0f);
		Material mat = this.BEMIAJGFDMJ();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000F40 RID: 3904 RVA: 0x0006452C File Offset: 0x0006272C
	[Token(Token = "0x6000F40")]
	[Address(RVA = "0xEE3400", Offset = "0xEE2800", VA = "0x10EE3400")]
	private void BAPOMLIHNLK()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000F41 RID: 3905 RVA: 0x00064554 File Offset: 0x00062754
	[Token(Token = "0x6000F41")]
	[Address(RVA = "0xEE4340", Offset = "0xEE3740", VA = "0x10EE4340")]
	private void DNHDJANFEAA(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		Material material = this.BEMIAJGFDMJ();
		float brightness = this._Brightness;
		material.SetFloat("_NORMAL_MAP_ON", 0f);
		Material mat = this.HBJLGIPCPFF();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000F42 RID: 3906 RVA: 0x000645AC File Offset: 0x000627AC
	[Token(Token = "0x6000F42")]
	[Address(RVA = "0xEE4CA0", Offset = "0xEE40A0", VA = "0x10EE4CA0")]
	private void FGJMAKDIEAG()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000F43 RID: 3907 RVA: 0x000645D4 File Offset: 0x000627D4
	[Token(Token = "0x6000F43")]
	[Address(RVA = "0xEE4630", Offset = "0xEE3A30", VA = "0x10EE4630")]
	private void EACABAEFIHC()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000F44 RID: 3908 RVA: 0x000645FC File Offset: 0x000627FC
	[Token(Token = "0x6000F44")]
	[Address(RVA = "0xEE3490", Offset = "0xEE2890", VA = "0x10EE3490")]
	private void BCCLABECKDG()
	{
		if (Application.isPlaying)
		{
			float changeBrightness = CameraFilterPack_Colors_Brightness.ChangeBrightness;
			this._Brightness = changeBrightness;
		}
	}

	// Token: 0x06000F45 RID: 3909 RVA: 0x00064620 File Offset: 0x00062820
	[Token(Token = "0x6000F45")]
	[Address(RVA = "0xEE4DB0", Offset = "0xEE41B0", VA = "0x10EE4DB0")]
	private Material FPPICGNEHEM()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)90L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000F46 RID: 3910 RVA: 0x00064664 File Offset: 0x00062864
	[Token(Token = "0x6000F46")]
	[Address(RVA = "0xEE6E00", Offset = "0xEE6200", VA = "0x10EE6E00")]
	private void LGKEONMMCPB()
	{
		if (Application.isPlaying)
		{
			float changeBrightness = CameraFilterPack_Colors_Brightness.ChangeBrightness;
			this._Brightness = changeBrightness;
		}
	}

	// Token: 0x06000F47 RID: 3911 RVA: 0x00064688 File Offset: 0x00062888
	[Token(Token = "0x6000F47")]
	[Address(RVA = "0xEE8670", Offset = "0xEE7A70", VA = "0x10EE8670")]
	private void PEGHDHAMKID()
	{
		if (Application.isPlaying)
		{
			float changeBrightness = CameraFilterPack_Colors_Brightness.ChangeBrightness;
			this._Brightness = changeBrightness;
		}
	}

	// Token: 0x06000F48 RID: 3912 RVA: 0x000646AC File Offset: 0x000628AC
	[Token(Token = "0x6000F48")]
	[Address(RVA = "0xEE7390", Offset = "0xEE6790", VA = "0x10EE7390")]
	private Material MLANPPCLKMM()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-35L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000F49 RID: 3913 RVA: 0x000646F0 File Offset: 0x000628F0
	[Token(Token = "0x6000F49")]
	[Address(RVA = "0xEE6BE0", Offset = "0xEE5FE0", VA = "0x10EE6BE0")]
	private void LBJEFIPNBHG()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
	}

	// Token: 0x06000F4A RID: 3914 RVA: 0x00064708 File Offset: 0x00062908
	[Token(Token = "0x6000F4A")]
	[Address(RVA = "0xEE6770", Offset = "0xEE5B70", VA = "0x10EE6770")]
	private void KANMFIEOAKI()
	{
		if (Application.isPlaying)
		{
			float changeBrightness = CameraFilterPack_Colors_Brightness.ChangeBrightness;
			this._Brightness = changeBrightness;
		}
	}

	// Token: 0x06000F4B RID: 3915 RVA: 0x0006472C File Offset: 0x0006292C
	[Token(Token = "0x6000F4B")]
	[Address(RVA = "0xEE5650", Offset = "0xEE4A50", VA = "0x10EE5650")]
	private Material HBJLGIPCPFF()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)48L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000F4C RID: 3916 RVA: 0x00064770 File Offset: 0x00062970
	[Token(Token = "0x6000F4C")]
	[Address(RVA = "0xEE8900", Offset = "0xEE7D00", VA = "0x10EE8900")]
	public CameraFilterPack_Colors_Brightness()
	{
	}

	// Token: 0x06000F4D RID: 3917 RVA: 0x00064788 File Offset: 0x00062988
	[Token(Token = "0x6000F4D")]
	[Address(RVA = "0xEE7570", Offset = "0xEE6970", VA = "0x10EE7570")]
	private void NGHCAPAOKEI(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		Material material = this.HBJLGIPCPFF();
		float brightness = this._Brightness;
		material.SetFloat("_GlobalStrength", 0f);
		Material mat = this.KODNIEAKHEN();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000F4E RID: 3918 RVA: 0x000647E0 File Offset: 0x000629E0
	[Token(Token = "0x6000F4E")]
	[Address(RVA = "0xEE6220", Offset = "0xEE5620", VA = "0x10EE6220")]
	private Material IPKCKDGLNBJ()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-99L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000F4F RID: 3919 RVA: 0x00064824 File Offset: 0x00062A24
	[Token(Token = "0x6000F4F")]
	[Address(RVA = "0xEE4810", Offset = "0xEE3C10", VA = "0x10EE4810")]
	private Material EFCLGAGNGOH()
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

	// Token: 0x06000F50 RID: 3920 RVA: 0x00064868 File Offset: 0x00062A68
	[Token(Token = "0x6000F50")]
	[Address(RVA = "0xEE68C0", Offset = "0xEE5CC0", VA = "0x10EE68C0")]
	private Material KMBDAEKNIJA()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)48L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000F51 RID: 3921 RVA: 0x000648AC File Offset: 0x00062AAC
	[Token(Token = "0x6000F51")]
	[Address(RVA = "0xEE65B0", Offset = "0xEE59B0", VA = "0x10EE65B0")]
	private Material JOFMDDODFIA()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-44L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000F52 RID: 3922 RVA: 0x000648F0 File Offset: 0x00062AF0
	[Token(Token = "0x6000F52")]
	[Address(RVA = "0xEE4440", Offset = "0xEE3840", VA = "0x10EE4440")]
	private void DOCGICADJCF()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
		Shader scshader = Shader.Find("_AO_ApplyOcclusionTexture");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000F53 RID: 3923 RVA: 0x0006492C File Offset: 0x00062B2C
	[Token(Token = "0x6000F53")]
	[Address(RVA = "0xEE44A0", Offset = "0xEE38A0", VA = "0x10EE44A0")]
	private Material DODHBLGFOEE()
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

	// Token: 0x06000F54 RID: 3924 RVA: 0x00064970 File Offset: 0x00062B70
	[Token(Token = "0x6000F54")]
	[Address(RVA = "0xEE63C0", Offset = "0xEE57C0", VA = "0x10EE63C0")]
	private void JGGFGALMMEE()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
		Shader scshader = Shader.Find("renderScale");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000F55 RID: 3925 RVA: 0x000649AC File Offset: 0x00062BAC
	[Token(Token = "0x6000F55")]
	[Address(RVA = "0xEE4F50", Offset = "0xEE4350", VA = "0x10EE4F50")]
	private void GENMHOHMCPA()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
		Shader scshader = Shader.Find("Attempting to remove a RenderTexture that was not allocated: {0}");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000F56 RID: 3926 RVA: 0x000649E8 File Offset: 0x00062BE8
	[Token(Token = "0x6000F56")]
	[Address(RVA = "0xEE6C20", Offset = "0xEE6020", VA = "0x10EE6C20")]
	private void LBPCBKPIKFE()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
	}

	// Token: 0x06000F57 RID: 3927 RVA: 0x00064A00 File Offset: 0x00062C00
	[Token(Token = "0x6000F57")]
	[Address(RVA = "0xEE3540", Offset = "0xEE2940", VA = "0x10EE3540")]
	private Material BDNOHGAGFHA()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-90L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000F58 RID: 3928 RVA: 0x00064A44 File Offset: 0x00062C44
	[Token(Token = "0x6000F58")]
	[Address(RVA = "0xEE5870", Offset = "0xEE4C70", VA = "0x10EE5870")]
	private Material HIGEHFMBBCI()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-126L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000F59 RID: 3929 RVA: 0x00064A88 File Offset: 0x00062C88
	[Token(Token = "0x6000F59")]
	[Address(RVA = "0xEE7A00", Offset = "0xEE6E00", VA = "0x10EE7A00")]
	private void ODOAGINKMKN()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000F5A RID: 3930 RVA: 0x00064AB0 File Offset: 0x00062CB0
	[Token(Token = "0x6000F5A")]
	[Address(RVA = "0xEE5F30", Offset = "0xEE5330", VA = "0x10EE5F30")]
	private void IEBCHMGKNFN()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
		Shader scshader = Shader.Find("USER_LUT");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000F5B RID: 3931 RVA: 0x00064AEC File Offset: 0x00062CEC
	[Token(Token = "0x6000F5B")]
	[Address(RVA = "0xEE4AA0", Offset = "0xEE3EA0", VA = "0x10EE4AA0")]
	private Material EOHAJOIDKHF()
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

	// Token: 0x06000F5C RID: 3932 RVA: 0x00064B30 File Offset: 0x00062D30
	[Token(Token = "0x6000F5C")]
	[Address(RVA = "0xEE3E90", Offset = "0xEE3290", VA = "0x10EE3E90")]
	private void CNCCPDNPCMA()
	{
		if (Application.isPlaying)
		{
			float changeBrightness = CameraFilterPack_Colors_Brightness.ChangeBrightness;
			this._Brightness = changeBrightness;
		}
	}

	// Token: 0x06000F5D RID: 3933 RVA: 0x00064B54 File Offset: 0x00062D54
	[Token(Token = "0x6000F5D")]
	[Address(RVA = "0xEE5910", Offset = "0xEE4D10", VA = "0x10EE5910")]
	private void HIHKPMDNPDD(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		Material material = this.BDNOHGAGFHA();
		float brightness = this._Brightness;
		material.SetFloat("|", 0f);
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag2;
		if (flag2)
		{
			Material material2 = new Material(this.SCShader);
			this.LGOAMFKNNBF = material2;
			material2.hideFlags = (HideFlags)((ulong)-99L);
		}
		Material lgoamfknnbf2 = this.LGOAMFKNNBF;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, lgoamfknnbf2);
	}

	// Token: 0x06000F5E RID: 3934 RVA: 0x00064BD8 File Offset: 0x00062DD8
	[Token(Token = "0x6000F5E")]
	[Address(RVA = "0xEE6A40", Offset = "0xEE5E40", VA = "0x10EE6A40")]
	private Material KPCHEJMAEEP()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)120L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000F5F RID: 3935 RVA: 0x00064C1C File Offset: 0x00062E1C
	[Token(Token = "0x6000F5F")]
	[Address(RVA = "0xEE42E0", Offset = "0xEE36E0", VA = "0x10EE42E0")]
	private void DNBJGCADJMH()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
		Shader scshader = Shader.Find("_FadeFX");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000F60 RID: 3936 RVA: 0x00064C58 File Offset: 0x00062E58
	[Token(Token = "0x6000F60")]
	[Address(RVA = "0xEE5D90", Offset = "0xEE5190", VA = "0x10EE5D90")]
	private void IDPBIKPEFHB(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		Material material = this.IEBBKMIJBOA();
		float brightness = this._Brightness;
		material.SetFloat("Command RequestEquipmentID called on client.", 0f);
		Material mat = this.GGOPBKMCNFL();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000F61 RID: 3937 RVA: 0x00064CB0 File Offset: 0x00062EB0
	[Token(Token = "0x6000F61")]
	[Address(RVA = "0xEE45D0", Offset = "0xEE39D0", VA = "0x10EE45D0")]
	private void DPBNPLIMMHG()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
		Shader scshader = Shader.Find("Large");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000F62 RID: 3938 RVA: 0x00064CEC File Offset: 0x00062EEC
	[Token(Token = "0x6000F62")]
	[Address(RVA = "0xEE8850", Offset = "0xEE7C50", VA = "0x10EE8850")]
	private void Start()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
		Shader scshader = Shader.Find("CameraFilterPack/Colors_Brightness");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000F63 RID: 3939 RVA: 0x00064D28 File Offset: 0x00062F28
	[Token(Token = "0x6000F63")]
	[Address(RVA = "0xEE5B30", Offset = "0xEE4F30", VA = "0x10EE5B30")]
	private void IAFLPGAOEEE()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
	}

	// Token: 0x06000F64 RID: 3940 RVA: 0x00064D40 File Offset: 0x00062F40
	[Token(Token = "0x6000F64")]
	[Address(RVA = "0xEE4540", Offset = "0xEE3940", VA = "0x10EE4540")]
	private void DOGEBGBAKEP()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000F65 RID: 3941 RVA: 0x00064D68 File Offset: 0x00062F68
	[Token(Token = "0x6000F65")]
	[Address(RVA = "0xEE5F90", Offset = "0xEE5390", VA = "0x10EE5F90")]
	private void IHIAAAJPOHO()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000F66 RID: 3942 RVA: 0x00064D90 File Offset: 0x00062F90
	[Token(Token = "0x6000F66")]
	[Address(RVA = "0xEE3070", Offset = "0xEE2470", VA = "0x10EE3070")]
	private void ADANDEMALCM()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000F67 RID: 3943 RVA: 0x00064DB8 File Offset: 0x00062FB8
	[Token(Token = "0x6000F67")]
	[Address(RVA = "0xEE3CC0", Offset = "0xEE30C0", VA = "0x10EE3CC0")]
	private void CGMIEDMCEIP(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		Material material = this.FFPCKHIAGLP();
		float brightness = this._Brightness;
		material.SetFloat("PlayerData", 0f);
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag2;
		if (flag2)
		{
			Material material2 = new Material(this.SCShader);
			this.LGOAMFKNNBF = material2;
			material2.hideFlags = (HideFlags)((ulong)116L);
		}
		Material lgoamfknnbf2 = this.LGOAMFKNNBF;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, lgoamfknnbf2);
	}

	// Token: 0x06000F68 RID: 3944 RVA: 0x00064E3C File Offset: 0x0006303C
	[Token(Token = "0x6000F68")]
	[Address(RVA = "0xEE7510", Offset = "0xEE6910", VA = "0x10EE7510")]
	private void NFKADFJKGJO()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
		Shader scshader = Shader.Find("_BloomLayerZBias");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000F69 RID: 3945 RVA: 0x00064E78 File Offset: 0x00063078
	[Token(Token = "0x6000F69")]
	[Address(RVA = "0xEE4C40", Offset = "0xEE4040", VA = "0x10EE4C40")]
	private void FGJJBAPLOHO()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
		Shader scshader = Shader.Find("g");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000F6A RID: 3946 RVA: 0x00064EB4 File Offset: 0x000630B4
	[Token(Token = "0x6000F6A")]
	[Address(RVA = "0xEE35E0", Offset = "0xEE29E0", VA = "0x10EE35E0")]
	private void BEAHADPMIIF()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
		Shader scshader = Shader.Find("_FadeFX");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000F6B RID: 3947 RVA: 0x00064EF0 File Offset: 0x000630F0
	[Token(Token = "0x6000F6B")]
	[Address(RVA = "0xEE47C0", Offset = "0xEE3BC0", VA = "0x10EE47C0")]
	private void EDGPGGLMHAP()
	{
		if (Application.isPlaying)
		{
			float changeBrightness = CameraFilterPack_Colors_Brightness.ChangeBrightness;
			this._Brightness = changeBrightness;
		}
	}

	// Token: 0x06000F6C RID: 3948 RVA: 0x00064F14 File Offset: 0x00063114
	[Token(Token = "0x6000F6C")]
	[Address(RVA = "0xEE7B20", Offset = "0xEE6F20", VA = "0x10EE7B20")]
	private void OIEIDAHOGIM()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
	}

	// Token: 0x06000F6D RID: 3949 RVA: 0x00064F2C File Offset: 0x0006312C
	[Token(Token = "0x6000F6D")]
	[Address(RVA = "0xEE6320", Offset = "0xEE5720", VA = "0x10EE6320")]
	private Material JCIIOGKHEOG()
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

	// Token: 0x06000F6E RID: 3950 RVA: 0x00064F70 File Offset: 0x00063170
	[Token(Token = "0x6000F6E")]
	[Address(RVA = "0xEE4040", Offset = "0xEE3440", VA = "0x10EE4040")]
	private void DGHPBKPHBPA(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag2;
		if (flag2)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-123L);
		}
		Material lgoamfknnbf2 = this.LGOAMFKNNBF;
		float brightness = this._Brightness;
		lgoamfknnbf2.SetFloat(" <color=red>PVP</color>", 0f);
		Material lgoamfknnbf3 = this.LGOAMFKNNBF;
		bool flag3;
		if (flag3)
		{
			Material material2 = new Material(this.SCShader);
			this.LGOAMFKNNBF = material2;
			material2.hideFlags = (HideFlags)((ulong)-82L);
		}
		Material lgoamfknnbf4 = this.LGOAMFKNNBF;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, lgoamfknnbf4);
	}

	// Token: 0x06000F6F RID: 3951 RVA: 0x00065020 File Offset: 0x00063220
	[Token(Token = "0x6000F6F")]
	[Address(RVA = "0xEE8760", Offset = "0xEE7B60", VA = "0x10EE8760")]
	private Material PKAHBNKAOGK()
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

	// Token: 0x06000F70 RID: 3952 RVA: 0x00065064 File Offset: 0x00063264
	[Token(Token = "0x6000F70")]
	[Address(RVA = "0xEE5A90", Offset = "0xEE4E90", VA = "0x10EE5A90")]
	private void HODPHBDECEG()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
	}

	// Token: 0x06000F71 RID: 3953 RVA: 0x0006507C File Offset: 0x0006327C
	[Token(Token = "0x6000F71")]
	[Address(RVA = "0xEE3370", Offset = "0xEE2770", VA = "0x10EE3370")]
	private void BAPNPAOAENI()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000F72 RID: 3954 RVA: 0x000650A4 File Offset: 0x000632A4
	[Token(Token = "0x6000F72")]
	[Address(RVA = "0xEE6820", Offset = "0xEE5C20", VA = "0x10EE6820")]
	private Material KKAOEAPEIMM()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-123L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000F73 RID: 3955 RVA: 0x000650E8 File Offset: 0x000632E8
	[Token(Token = "0x6000F73")]
	[Address(RVA = "0xEE3B30", Offset = "0xEE2F30", VA = "0x10EE3B30")]
	private Material CDHKKAKMGCE()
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

	// Token: 0x06000F74 RID: 3956 RVA: 0x0006512C File Offset: 0x0006332C
	[Token(Token = "0x6000F74")]
	[Address(RVA = "0xEE3E40", Offset = "0xEE3240", VA = "0x10EE3E40")]
	private void CHDEHBCMFPL()
	{
		if (Application.isPlaying)
		{
			float changeBrightness = CameraFilterPack_Colors_Brightness.ChangeBrightness;
			this._Brightness = changeBrightness;
		}
	}

	// Token: 0x06000F75 RID: 3957 RVA: 0x00065150 File Offset: 0x00063350
	[Token(Token = "0x6000F75")]
	[Address(RVA = "0xEE80D0", Offset = "0xEE74D0", VA = "0x10EE80D0")]
	private void OPIKLPBPHMA()
	{
		if (Application.isPlaying)
		{
			float changeBrightness = CameraFilterPack_Colors_Brightness.ChangeBrightness;
			this._Brightness = changeBrightness;
		}
	}

	// Token: 0x06000F76 RID: 3958 RVA: 0x00065174 File Offset: 0x00063374
	[Token(Token = "0x6000F76")]
	[Address(RVA = "0xEE5280", Offset = "0xEE4680", VA = "0x10EE5280")]
	private void GJPDHEFIHKE(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		Material material = this.GGOPBKMCNFL();
		float brightness = this._Brightness;
		material.SetFloat("ConnectingFade", 0f);
		Material mat = this.KODNIEAKHEN();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000F77 RID: 3959 RVA: 0x000651CC File Offset: 0x000633CC
	[Token(Token = "0x6000F77")]
	[Address(RVA = "0xEE5B70", Offset = "0xEE4F70", VA = "0x10EE5B70")]
	private void IBEIPGOMMJP(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		Material material = this.BDNOHGAGFHA();
		float brightness = this._Brightness;
		material.SetFloat("_AO_SmallOcclusionTexture", 0f);
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag2;
		if (flag2)
		{
			Material material2 = new Material(this.SCShader);
			this.LGOAMFKNNBF = material2;
			material2.hideFlags = (HideFlags)((ulong)22L);
		}
		Material lgoamfknnbf2 = this.LGOAMFKNNBF;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, lgoamfknnbf2);
	}

	// Token: 0x06000F78 RID: 3960 RVA: 0x00065250 File Offset: 0x00063450
	[Token(Token = "0x6000F78")]
	[Address(RVA = "0xEE79C0", Offset = "0xEE6DC0", VA = "0x10EE79C0")]
	private void OCHDIKPNFEL()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
	}

	// Token: 0x06000F79 RID: 3961 RVA: 0x00065268 File Offset: 0x00063468
	[Token(Token = "0x6000F79")]
	[Address(RVA = "0xEE86C0", Offset = "0xEE7AC0", VA = "0x10EE86C0")]
	private Material PGMHNAFOBOD()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)36L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000F7A RID: 3962 RVA: 0x000652AC File Offset: 0x000634AC
	[Token(Token = "0x6000F7A")]
	[Address(RVA = "0xEE4280", Offset = "0xEE3680", VA = "0x10EE4280")]
	private void DIDEOIDOMMN()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
		Shader scshader = Shader.Find("XFrame/XFrame Unlit");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000F7B RID: 3963 RVA: 0x000652E8 File Offset: 0x000634E8
	[Token(Token = "0x6000F7B")]
	[Address(RVA = "0xEE6960", Offset = "0xEE5D60", VA = "0x10EE6960")]
	private Material KODNIEAKHEN()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-96L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000F7C RID: 3964 RVA: 0x0006532C File Offset: 0x0006352C
	[Token(Token = "0x6000F7C")]
	[Address(RVA = "0xEE5380", Offset = "0xEE4780", VA = "0x10EE5380")]
	private void GLAEAIAMHNP()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
		Shader scshader = Shader.Find("XFrameManager not initialized - add X-Frame to the main camera or remove XFrameCamera gameobject.");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000F7D RID: 3965 RVA: 0x00065368 File Offset: 0x00063568
	[Token(Token = "0x6000F7D")]
	[Address(RVA = "0xEE88B0", Offset = "0xEE7CB0", VA = "0x10EE88B0")]
	private void Update()
	{
		if (Application.isPlaying)
		{
			float changeBrightness = CameraFilterPack_Colors_Brightness.ChangeBrightness;
			this._Brightness = changeBrightness;
		}
	}

	// Token: 0x06000F7E RID: 3966 RVA: 0x0006538C File Offset: 0x0006358C
	[Token(Token = "0x6000F7E")]
	[Address(RVA = "0xEE7960", Offset = "0xEE6D60", VA = "0x10EE7960")]
	private void NPPKJHBNGHK()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
		Shader scshader = Shader.Find("ALERT");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000F7F RID: 3967 RVA: 0x000653C8 File Offset: 0x000635C8
	[Token(Token = "0x6000F7F")]
	[Address(RVA = "0xEE6AE0", Offset = "0xEE5EE0", VA = "0x10EE6AE0")]
	private void LAPFDGEGMHO(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		Material material = this.DODHBLGFOEE();
		float brightness = this._Brightness;
		material.SetFloat("_Unlit", 0f);
		Material mat = this.IEBBKMIJBOA();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000F80 RID: 3968 RVA: 0x00065420 File Offset: 0x00063620
	[Token(Token = "0x6000F80")]
	[Address(RVA = "0xEE7800", Offset = "0xEE6C00", VA = "0x10EE7800")]
	private void NOELEADLHPM()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
		Shader scshader = Shader.Find("Legacy Shaders/Transparent/Diffuse");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000F81 RID: 3969 RVA: 0x0006545C File Offset: 0x0006365C
	[Token(Token = "0x6000F81")]
	[Address(RVA = "0xEE6D60", Offset = "0xEE6160", VA = "0x10EE6D60")]
	private Material LDLKOBCJPGN()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-65L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000F82 RID: 3970 RVA: 0x000654A0 File Offset: 0x000636A0
	[Token(Token = "0x6000F82")]
	[Address(RVA = "0xEE6C60", Offset = "0xEE6060", VA = "0x10EE6C60")]
	private void LDGAGCOOBEC(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		Material material = this.KODNIEAKHEN();
		float brightness = this._Brightness;
		material.SetFloat("STARTLOCATION", 0f);
		Material mat = this.BGMKEAIHOOD();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000F83 RID: 3971 RVA: 0x000654F8 File Offset: 0x000636F8
	[Token(Token = "0x6000F83")]
	[Address(RVA = "0xEE4BA0", Offset = "0xEE3FA0", VA = "0x10EE4BA0")]
	private Material FFPCKHIAGLP()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-11L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000F84 RID: 3972 RVA: 0x0006553C File Offset: 0x0006373C
	[Token(Token = "0x6000F84")]
	[Address(RVA = "0xEE71D0", Offset = "0xEE65D0", VA = "0x10EE71D0")]
	private void MDAOCAOCLDJ(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		Material material = this.EGNDFMHIDOA();
		float brightness = this._Brightness;
		material.SetFloat("MILITARY", 0f);
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag2;
		if (flag2)
		{
			Material material2 = new Material(this.SCShader);
			this.LGOAMFKNNBF = material2;
			material2.hideFlags = (HideFlags)((ulong)36L);
		}
		Material lgoamfknnbf2 = this.LGOAMFKNNBF;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, lgoamfknnbf2);
	}

	// Token: 0x06000F85 RID: 3973 RVA: 0x000655C0 File Offset: 0x000637C0
	[Token(Token = "0x6000F85")]
	[Address(RVA = "0xEE7DA0", Offset = "0xEE71A0", VA = "0x10EE7DA0")]
	private void OLJJBDMPFAM(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		Material material = this.KPCHEJMAEEP();
		float brightness = this._Brightness;
		material.SetFloat("No target has been assigned.", 0f);
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag2;
		if (flag2)
		{
			Material material2 = new Material(this.SCShader);
			this.LGOAMFKNNBF = material2;
			material2.hideFlags = (HideFlags)((ulong)3L);
		}
		Material lgoamfknnbf2 = this.LGOAMFKNNBF;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, lgoamfknnbf2);
	}

	// Token: 0x06000F86 RID: 3974 RVA: 0x00065644 File Offset: 0x00063844
	[Token(Token = "0x6000F86")]
	[Address(RVA = "0xEE64C0", Offset = "0xEE58C0", VA = "0x10EE64C0")]
	private void JJLLLLKAPCD()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
		Shader scshader = Shader.Find("");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000F87 RID: 3975 RVA: 0x00065680 File Offset: 0x00063880
	[Token(Token = "0x6000F87")]
	[Address(RVA = "0xEE7F60", Offset = "0xEE7360", VA = "0x10EE7F60")]
	private void OPCPFEJCGGH(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag2;
		if (flag2)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-100L);
		}
		Material lgoamfknnbf2 = this.LGOAMFKNNBF;
		float brightness = this._Brightness;
		lgoamfknnbf2.SetFloat("LOBBY - ", 0f);
		Material mat = this.DODHBLGFOEE();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000F88 RID: 3976 RVA: 0x00065704 File Offset: 0x00063904
	[Token(Token = "0x6000F88")]
	[Address(RVA = "0xEE4D70", Offset = "0xEE4170", VA = "0x10EE4D70")]
	private void FLAEGCDDDPN()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
	}

	// Token: 0x06000F89 RID: 3977 RVA: 0x0006571C File Offset: 0x0006391C
	[Token(Token = "0x6000F89")]
	[Address(RVA = "0xEE70D0", Offset = "0xEE64D0", VA = "0x10EE70D0")]
	private void MBHENDGAEJK(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		Material material = this.EFCLGAGNGOH();
		float brightness = this._Brightness;
		material.SetFloat("!", 0f);
		Material mat = this.EFCLGAGNGOH();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000F8A RID: 3978 RVA: 0x00065774 File Offset: 0x00063974
	[Token(Token = "0x6000F8A")]
	[Address(RVA = "0xEE7760", Offset = "0xEE6B60", VA = "0x10EE7760")]
	private Material NODJJKKGIKG()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-35L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000F8B RID: 3979 RVA: 0x000657B8 File Offset: 0x000639B8
	[Token(Token = "0x6000F8B")]
	[Address(RVA = "0xEE8120", Offset = "0xEE7520", VA = "0x10EE8120")]
	private void OnDisable()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000F8C RID: 3980 RVA: 0x000657E0 File Offset: 0x000639E0
	[Token(Token = "0x6000F8C")]
	[Address(RVA = "0xEE4D30", Offset = "0xEE4130", VA = "0x10EE4D30")]
	private void FKCLBDCIMPL()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
	}

	// Token: 0x06000F8D RID: 3981 RVA: 0x000657F8 File Offset: 0x000639F8
	[Token(Token = "0x6000F8D")]
	[Address(RVA = "0xEE4EB0", Offset = "0xEE42B0", VA = "0x10EE4EB0")]
	private Material GDOHMJCFECC()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-29L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000F8E RID: 3982 RVA: 0x0006583C File Offset: 0x00063A3C
	[Token(Token = "0x6000F8E")]
	[Address(RVA = "0xEE7B60", Offset = "0xEE6F60", VA = "0x10EE7B60")]
	private void OIPHOPNNHEB()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
		Shader scshader = Shader.Find("BEAUTIFY_PURKINJE");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000F8F RID: 3983 RVA: 0x00065878 File Offset: 0x00063A78
	[Token(Token = "0x6000F8F")]
	[Address(RVA = "0xEE67C0", Offset = "0xEE5BC0", VA = "0x10EE67C0")]
	private void KJCJPPLLNNK()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
		Shader scshader = Shader.Find("_NORMAL_MAP_ON");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000F90 RID: 3984 RVA: 0x000658B4 File Offset: 0x00063AB4
	[Token(Token = "0x6000F90")]
	[Address(RVA = "0xEE36A0", Offset = "0xEE2AA0", VA = "0x10EE36A0")]
	private Material BEMIAJGFDMJ()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-124L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000F91 RID: 3985 RVA: 0x000658F8 File Offset: 0x00063AF8
	[Token(Token = "0x6000F91")]
	[Address(RVA = "0xEE49A0", Offset = "0xEE3DA0", VA = "0x10EE49A0")]
	private void EJJFEMFINGL(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		Material material = this.FFPCKHIAGLP();
		float brightness = this._Brightness;
		material.SetFloat("Enemy", 0f);
		Material mat = this.GJLMAMHDLEB();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000F92 RID: 3986 RVA: 0x00065950 File Offset: 0x00063B50
	[Token(Token = "0x6000F92")]
	[Address(RVA = "0xEE4B40", Offset = "0xEE3F40", VA = "0x10EE4B40")]
	private void FANBCMGNHID()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
		Shader scshader = Shader.Find("Ally");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000F93 RID: 3987 RVA: 0x0006598C File Offset: 0x00063B8C
	[Token(Token = "0x6000F93")]
	[Address(RVA = "0xEE3880", Offset = "0xEE2C80", VA = "0x10EE3880")]
	private void BHJNMMJGCBF(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag2;
		if (flag2)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)11L);
		}
		Material lgoamfknnbf2 = this.LGOAMFKNNBF;
		float brightness = this._Brightness;
		lgoamfknnbf2.SetFloat("Mechanics", 0f);
		Material lgoamfknnbf3 = this.LGOAMFKNNBF;
		bool flag3;
		if (flag3)
		{
			Material material2 = new Material(this.SCShader);
			this.LGOAMFKNNBF = material2;
			material2.hideFlags = (HideFlags)((ulong)-44L);
		}
		Material lgoamfknnbf4 = this.LGOAMFKNNBF;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, lgoamfknnbf4);
	}

	// Token: 0x06000F94 RID: 3988 RVA: 0x00065A3C File Offset: 0x00063C3C
	[Token(Token = "0x6000F94")]
	[Address(RVA = "0xEE32E0", Offset = "0xEE26E0", VA = "0x10EE32E0")]
	private void AOPHBJCKKLH()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000F95 RID: 3989 RVA: 0x00065A64 File Offset: 0x00063C64
	[Token(Token = "0x6000F95")]
	[Address(RVA = "0xEE3AD0", Offset = "0xEE2ED0", VA = "0x10EE3AD0")]
	private void BPMPJKCHIJN()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
		Shader scshader = Shader.Find("_ColorRGB");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000F96 RID: 3990 RVA: 0x00065AA0 File Offset: 0x00063CA0
	[Token(Token = "0x6000F96")]
	[Address(RVA = "0xEE3A70", Offset = "0xEE2E70", VA = "0x10EE3A70")]
	private void BNGAOCKMLAP()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
		Shader scshader = Shader.Find("_MACRO_WAVES_ON");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000F97 RID: 3991 RVA: 0x00065ADC File Offset: 0x00063CDC
	[Token(Token = "0x6000F97")]
	[Address(RVA = "0xEE51E0", Offset = "0xEE45E0", VA = "0x10EE51E0")]
	private Material GJLMAMHDLEB()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)55L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000F98 RID: 3992 RVA: 0x00065B20 File Offset: 0x00063D20
	[Token(Token = "0x6000F98")]
	[Address(RVA = "0xEE48B0", Offset = "0xEE3CB0", VA = "0x10EE48B0")]
	private Material EGNDFMHIDOA()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-77L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000F99 RID: 3993 RVA: 0x00065B64 File Offset: 0x00063D64
	[Token(Token = "0x6000F99")]
	[Address(RVA = "0xEE56F0", Offset = "0xEE4AF0", VA = "0x10EE56F0")]
	private void HCAGBPCOHAA()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
	}

	// Token: 0x06000F9A RID: 3994 RVA: 0x00065B7C File Offset: 0x00063D7C
	[Token(Token = "0x6000F9A")]
	[Address(RVA = "0xEE7430", Offset = "0xEE6830", VA = "0x10EE7430")]
	private Material MNAHOCOHHIM()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-100L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000F9B RID: 3995 RVA: 0x00065BC0 File Offset: 0x00063DC0
	[Token(Token = "0x6000F9B")]
	[Address(RVA = "0xEE4950", Offset = "0xEE3D50", VA = "0x10EE4950")]
	private void EGOGOFDIFJA()
	{
		if (Application.isPlaying)
		{
			float changeBrightness = CameraFilterPack_Colors_Brightness.ChangeBrightness;
			this._Brightness = changeBrightness;
		}
	}

	// Token: 0x06000F9C RID: 3996 RVA: 0x00065BE4 File Offset: 0x00063DE4
	[Token(Token = "0x6000F9C")]
	[Address(RVA = "0xEE4FB0", Offset = "0xEE43B0", VA = "0x10EE4FB0")]
	private void GFDIBAFAFNA()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000F9D RID: 3997 RVA: 0x00065C0C File Offset: 0x00063E0C
	[Token(Token = "0x6000F9D")]
	[Address(RVA = "0xEE5780", Offset = "0xEE4B80", VA = "0x10EE5780")]
	private void HDDNPPLHDLJ()
	{
		if (Application.isPlaying)
		{
			float changeBrightness = CameraFilterPack_Colors_Brightness.ChangeBrightness;
			this._Brightness = changeBrightness;
		}
	}

	// Token: 0x06000F9E RID: 3998 RVA: 0x00065C30 File Offset: 0x00063E30
	[Token(Token = "0x6000F9E")]
	[Address(RVA = "0xEE5480", Offset = "0xEE4880", VA = "0x10EE5480")]
	private void GLLNKFCGMJB(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		Material material = this.GGOPBKMCNFL();
		float brightness = this._Brightness;
		material.SetFloat("SOURCE_GBUFFER", 0f);
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag2;
		if (flag2)
		{
			Material material2 = new Material(this.SCShader);
			this.LGOAMFKNNBF = material2;
			material2.hideFlags = (HideFlags)((ulong)-82L);
		}
		Material lgoamfknnbf2 = this.LGOAMFKNNBF;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, lgoamfknnbf2);
	}

	// Token: 0x06000F9F RID: 3999 RVA: 0x00065CB4 File Offset: 0x00063EB4
	[Token(Token = "0x6000F9F")]
	[Address(RVA = "0xEE7BC0", Offset = "0xEE6FC0", VA = "0x10EE7BC0")]
	private void OJLDCPPDBFC()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
		Shader scshader = Shader.Find("NetworkManager");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000FA0 RID: 4000 RVA: 0x00065CF0 File Offset: 0x00063EF0
	[Token(Token = "0x6000FA0")]
	[Address(RVA = "0xEE6520", Offset = "0xEE5920", VA = "0x10EE6520")]
	private void JNDLHEDHFLN()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000FA1 RID: 4001 RVA: 0x00065D18 File Offset: 0x00063F18
	[Token(Token = "0x6000FA1")]
	[Address(RVA = "0xEE3EE0", Offset = "0xEE32E0", VA = "0x10EE3EE0")]
	private void DAIMNDAMMME()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
		Shader scshader = Shader.Find("Player");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000FA2 RID: 4002 RVA: 0x00065D54 File Offset: 0x00063F54
	[Token(Token = "0x6000FA2")]
	[Address(RVA = "0xEE4230", Offset = "0xEE3630", VA = "0x10EE4230")]
	private void DHFAMOBNPCA()
	{
		if (Application.isPlaying)
		{
			float changeBrightness = CameraFilterPack_Colors_Brightness.ChangeBrightness;
			this._Brightness = changeBrightness;
		}
	}

	// Token: 0x06000FA3 RID: 4003 RVA: 0x00065D78 File Offset: 0x00063F78
	[Token(Token = "0x6000FA3")]
	[Address(RVA = "0xEE3BD0", Offset = "0xEE2FD0", VA = "0x10EE3BD0")]
	private void CEPIMFCENJK()
	{
		if (Application.isPlaying)
		{
			float changeBrightness = CameraFilterPack_Colors_Brightness.ChangeBrightness;
			this._Brightness = changeBrightness;
		}
	}

	// Token: 0x06000FA4 RID: 4004 RVA: 0x00065D9C File Offset: 0x00063F9C
	[Token(Token = "0x6000FA4")]
	[Address(RVA = "0xEE5E90", Offset = "0xEE5290", VA = "0x10EE5E90")]
	private Material IEBBKMIJBOA()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)100L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000FA5 RID: 4005 RVA: 0x00065DE0 File Offset: 0x00063FE0
	[Token(Token = "0x6000FA5")]
	[Address(RVA = "0xEE82F0", Offset = "0xEE76F0", VA = "0x10EE82F0")]
	private void PBEPMOKLAFP(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		Material material = this.JCIIOGKHEOG();
		float brightness = this._Brightness;
		material.SetFloat("Hue/Knob", 0f);
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag2;
		if (flag2)
		{
			Material material2 = new Material(this.SCShader);
			this.LGOAMFKNNBF = material2;
			material2.hideFlags = (HideFlags)((ulong)-29L);
		}
		Material lgoamfknnbf2 = this.LGOAMFKNNBF;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, lgoamfknnbf2);
	}

	// Token: 0x06000FA6 RID: 4006 RVA: 0x00065E64 File Offset: 0x00064064
	[Token(Token = "0x6000FA6")]
	[Address(RVA = "0xEE3140", Offset = "0xEE2540", VA = "0x10EE3140")]
	private Material AKBNDPHGEIA()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)24L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000FA7 RID: 4007 RVA: 0x00065EA8 File Offset: 0x000640A8
	[Token(Token = "0x6000FA7")]
	[Address(RVA = "0xEE76C0", Offset = "0xEE6AC0", VA = "0x10EE76C0")]
	private void NLDNOEJCDHN()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
	}

	// Token: 0x06000FA8 RID: 4008 RVA: 0x00065EC0 File Offset: 0x000640C0
	[Token(Token = "0x6000FA8")]
	[Address(RVA = "0xEE3FE0", Offset = "0xEE33E0", VA = "0x10EE3FE0")]
	private void DEKNIDFFEKB()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
		Shader scshader = Shader.Find("Command SetPlayerName called on client.");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000FA9 RID: 4009 RVA: 0x00065EFC File Offset: 0x000640FC
	[Token(Token = "0x6000FA9")]
	[Address(RVA = "0xEE7A90", Offset = "0xEE6E90", VA = "0x10EE7A90")]
	private void OFIAINIOACF()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000FAA RID: 4010 RVA: 0x00065F24 File Offset: 0x00064124
	[Token(Token = "0x6000FAA")]
	[Address(RVA = "0xEE7F20", Offset = "0xEE7320", VA = "0x10EE7F20")]
	private void OPBJGFICDGH()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
	}

	// Token: 0x06000FAB RID: 4011 RVA: 0x00065F3C File Offset: 0x0006413C
	[Token(Token = "0x6000FAB")]
	[Address(RVA = "0xEE37E0", Offset = "0xEE2BE0", VA = "0x10EE37E0")]
	private Material BGMKEAIHOOD()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)39L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000FAC RID: 4012 RVA: 0x00065F80 File Offset: 0x00064180
	[Token(Token = "0x6000FAC")]
	[Address(RVA = "0xEE5AD0", Offset = "0xEE4ED0", VA = "0x10EE5AD0")]
	private void HOIOLOKGDNE()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
		Shader scshader = Shader.Find("FurColorB");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x17000031 RID: 49
	// (get) Token: 0x06000FAD RID: 4013 RVA: 0x00065FBC File Offset: 0x000641BC
	[Token(Token = "0x17000031")]
	private Material GGAPELFPMPD
	{
		[Token(Token = "0x6000FAD")]
		[Address(RVA = "0xEE6420", Offset = "0xEE5820", VA = "0x10EE6420")]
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

	// Token: 0x06000FAE RID: 4014 RVA: 0x00066000 File Offset: 0x00064200
	[Token(Token = "0x6000FAE")]
	[Address(RVA = "0xEE6F90", Offset = "0xEE6390", VA = "0x10EE6F90")]
	private void MAGDPFPADFB(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		Material material = this.JCIIOGKHEOG();
		float brightness = this._Brightness;
		material.SetFloat("GameModeText", 0f);
		Material mat = this.BDNOHGAGFHA();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000FAF RID: 4015 RVA: 0x00066058 File Offset: 0x00064258
	[Token(Token = "0x6000FAF")]
	[Address(RVA = "0xEE7090", Offset = "0xEE6490", VA = "0x10EE7090")]
	private void MAHDPPMFJDO()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
	}

	// Token: 0x06000FB0 RID: 4016 RVA: 0x00066070 File Offset: 0x00064270
	[Token(Token = "0x6000FB0")]
	[Address(RVA = "0xEE53E0", Offset = "0xEE47E0", VA = "0x10EE53E0")]
	private Material GLLCIFEFMDE()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)72L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000FB1 RID: 4017 RVA: 0x000660B4 File Offset: 0x000642B4
	[Token(Token = "0x6000FB1")]
	[Address(RVA = "0xEE6650", Offset = "0xEE5A50", VA = "0x10EE6650")]
	private void JOHIHDKNMNE()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000FB2 RID: 4018 RVA: 0x000660DC File Offset: 0x000642DC
	[Token(Token = "0x6000FB2")]
	[Address(RVA = "0xEE6020", Offset = "0xEE5420", VA = "0x10EE6020")]
	private void IKNFBKPPKAI(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		Material material = this.GGAPELFPMPD;
		float brightness = this._Brightness;
		material.SetFloat("PlayerData", 0f);
		Material mat = this.GLLCIFEFMDE();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000FB3 RID: 4019 RVA: 0x00066134 File Offset: 0x00064334
	[Token(Token = "0x6000FB3")]
	[Address(RVA = "0xEE57D0", Offset = "0xEE4BD0", VA = "0x10EE57D0")]
	private Material HHDHHLGCGKE()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)115L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000FB4 RID: 4020 RVA: 0x00066178 File Offset: 0x00064378
	[Token(Token = "0x6000FB4")]
	[Address(RVA = "0xEE66E0", Offset = "0xEE5AE0", VA = "0x10EE66E0")]
	private void JPECGAFJAEI()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000FB5 RID: 4021 RVA: 0x000661A0 File Offset: 0x000643A0
	[Token(Token = "0x6000FB5")]
	[Address(RVA = "0xEE3F80", Offset = "0xEE3380", VA = "0x10EE3F80")]
	private void DDOALKJNOKO()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
		Shader scshader = Shader.Find("");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000FB6 RID: 4022 RVA: 0x000661DC File Offset: 0x000643DC
	[Token(Token = "0x6000FB6")]
	[Address(RVA = "0xEE81B0", Offset = "0xEE75B0", VA = "0x10EE81B0")]
	private void OnRenderImage(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		Material material = this.GGAPELFPMPD;
		float brightness = this._Brightness;
		material.SetFloat("_Val", 0f);
		Material mat = this.GGAPELFPMPD;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000FB7 RID: 4023 RVA: 0x00066234 File Offset: 0x00064434
	[Token(Token = "0x6000FB7")]
	[Address(RVA = "0xEE3F40", Offset = "0xEE3340", VA = "0x10EE3F40")]
	private void DBFIGOGJPKG()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
	}

	// Token: 0x06000FB8 RID: 4024 RVA: 0x0006624C File Offset: 0x0006444C
	[Token(Token = "0x6000FB8")]
	[Address(RVA = "0xEE7C20", Offset = "0xEE7020", VA = "0x10EE7C20")]
	private void OLBKDBMIBDJ(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		Material material = this.KODNIEAKHEN();
		float brightness = this._Brightness;
		material.SetFloat("Hidden/Post FX/Motion Blur", 0f);
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag2;
		if (flag2)
		{
			Material material2 = new Material(this.SCShader);
			this.LGOAMFKNNBF = material2;
			material2.hideFlags = (HideFlags)((ulong)-16L);
		}
		Material lgoamfknnbf2 = this.LGOAMFKNNBF;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, lgoamfknnbf2);
	}

	// Token: 0x06000FB9 RID: 4025 RVA: 0x000662D0 File Offset: 0x000644D0
	[Token(Token = "0x6000FB9")]
	[Address(RVA = "0xEE7700", Offset = "0xEE6B00", VA = "0x10EE7700")]
	private void NMFOCNCNFPA()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
		Shader scshader = Shader.Find("DEPTH_OF_FIELD");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000FBA RID: 4026 RVA: 0x0006630C File Offset: 0x0006450C
	[Token(Token = "0x6000FBA")]
	[Address(RVA = "0xEE8570", Offset = "0xEE7970", VA = "0x10EE8570")]
	private void PEFOGIGEONH(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		Material material = this.KPCHEJMAEEP();
		float brightness = this._Brightness;
		material.SetFloat("_BlendDst", 0f);
		Material mat = this.EGNDFMHIDOA();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000FBB RID: 4027 RVA: 0x00066364 File Offset: 0x00064564
	[Token(Token = "0x6000FBB")]
	[Address(RVA = "0xEE4E50", Offset = "0xEE4250", VA = "0x10EE4E50")]
	private void GDJHNIHCHKJ()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
		Shader scshader = Shader.Find("PlayerName");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000FBC RID: 4028 RVA: 0x000663A0 File Offset: 0x000645A0
	[Token(Token = "0x6000FBC")]
	[Address(RVA = "0xEE34E0", Offset = "0xEE28E0", VA = "0x10EE34E0")]
	private void BCFCKHPDDOK()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
		Shader scshader = Shader.Find("AO 2b - Combine");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000FBD RID: 4029 RVA: 0x000663DC File Offset: 0x000645DC
	[Token(Token = "0x6000FBD")]
	[Address(RVA = "0xEE82B0", Offset = "0xEE76B0", VA = "0x10EE82B0")]
	private void OnValidate()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
	}

	// Token: 0x06000FBE RID: 4030 RVA: 0x000663F4 File Offset: 0x000645F4
	[Token(Token = "0x6000FBE")]
	[Address(RVA = "0xEE3740", Offset = "0xEE2B40", VA = "0x10EE3740")]
	private Material BENEDMLLJJC()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)116L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000FBF RID: 4031 RVA: 0x00066438 File Offset: 0x00064638
	[Token(Token = "0x6000FBF")]
	[Address(RVA = "0xEE3640", Offset = "0xEE2A40", VA = "0x10EE3640")]
	private void BEJOBANBGGO()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
		Shader scshader = Shader.Find("DepthCamera");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000FC0 RID: 4032 RVA: 0x00066474 File Offset: 0x00064674
	[Token(Token = "0x6000FC0")]
	[Address(RVA = "0xEE7350", Offset = "0xEE6750", VA = "0x10EE7350")]
	private void MDCJFEPBGBE()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
	}

	// Token: 0x06000FC1 RID: 4033 RVA: 0x0006648C File Offset: 0x0006468C
	[Token(Token = "0x6000FC1")]
	[Address(RVA = "0xEE6EF0", Offset = "0xEE62F0", VA = "0x10EE6EF0")]
	private void LKCICNBPBEL()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
	}

	// Token: 0x06000FC2 RID: 4034 RVA: 0x000664A4 File Offset: 0x000646A4
	[Token(Token = "0x6000FC2")]
	[Address(RVA = "0xEE5CF0", Offset = "0xEE50F0", VA = "0x10EE5CF0")]
	private Material ICJFAJJGHEG()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-16L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000FC3 RID: 4035 RVA: 0x000664E8 File Offset: 0x000646E8
	[Token(Token = "0x6000FC3")]
	[Address(RVA = "0xEE8800", Offset = "0xEE7C00", VA = "0x10EE8800")]
	private void PNHCOEMKBLH()
	{
		if (Application.isPlaying)
		{
			float changeBrightness = CameraFilterPack_Colors_Brightness.ChangeBrightness;
			this._Brightness = changeBrightness;
		}
	}

	// Token: 0x06000FC4 RID: 4036 RVA: 0x0006650C File Offset: 0x0006470C
	[Token(Token = "0x6000FC4")]
	[Address(RVA = "0xEE3100", Offset = "0xEE2500", VA = "0x10EE3100")]
	private void AEBKNEKICGF()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
	}

	// Token: 0x06000FC5 RID: 4037 RVA: 0x00066524 File Offset: 0x00064724
	[Token(Token = "0x6000FC5")]
	[Address(RVA = "0xEE50E0", Offset = "0xEE44E0", VA = "0x10EE50E0")]
	private void GJLFPBFNGFM(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		Material material = this.BGMKEAIHOOD();
		float brightness = this._Brightness;
		material.SetFloat("_FlareTex", 0f);
		Material mat = this.DODHBLGFOEE();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000FC6 RID: 4038 RVA: 0x0006657C File Offset: 0x0006477C
	[Token(Token = "0x6000FC6")]
	[Address(RVA = "0xEE31E0", Offset = "0xEE25E0", VA = "0x10EE31E0")]
	private Material AKLJJOPPCAL()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)67L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000FC7 RID: 4039 RVA: 0x000665C0 File Offset: 0x000647C0
	[Token(Token = "0x6000FC7")]
	[Address(RVA = "0xEE3C20", Offset = "0xEE3020", VA = "0x10EE3C20")]
	private Material CFBGIPOJFGF()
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

	// Token: 0x06000FC8 RID: 4040 RVA: 0x00066604 File Offset: 0x00064804
	[Token(Token = "0x6000FC8")]
	[Address(RVA = "0xEE6F30", Offset = "0xEE6330", VA = "0x10EE6F30")]
	private void LNAKPEOHKDA()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
		Shader scshader = Shader.Find("_MainTex");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000FC9 RID: 4041 RVA: 0x00066640 File Offset: 0x00064840
	[Token(Token = "0x6000FC9")]
	[Address(RVA = "0xEE6120", Offset = "0xEE5520", VA = "0x10EE6120")]
	private void ILHNLCDALCO()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
		Shader scshader = Shader.Find("_Blue_G");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000FCA RID: 4042 RVA: 0x0006667C File Offset: 0x0006487C
	[Token(Token = "0x6000FCA")]
	[Address(RVA = "0xEE62C0", Offset = "0xEE56C0", VA = "0x10EE62C0")]
	private void JBMJGKJPFJM()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
		Shader scshader = Shader.Find("OnMouseDown");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000FCB RID: 4043 RVA: 0x000666B8 File Offset: 0x000648B8
	[Token(Token = "0x6000FCB")]
	[Address(RVA = "0xEE74D0", Offset = "0xEE68D0", VA = "0x10EE74D0")]
	private void MOCPENMCCKI()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
	}

	// Token: 0x06000FCC RID: 4044 RVA: 0x000666D0 File Offset: 0x000648D0
	[Token(Token = "0x6000FCC")]
	[Address(RVA = "0xEE6E50", Offset = "0xEE6250", VA = "0x10EE6E50")]
	private Material LIAAPOPKABG()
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

	// Token: 0x06000FCD RID: 4045 RVA: 0x00066714 File Offset: 0x00064914
	[Token(Token = "0x6000FCD")]
	[Address(RVA = "0xEE7860", Offset = "0xEE6C60", VA = "0x10EE7860")]
	private void NPDFBNKEMME(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		Material material = this.GLLCIFEFMDE();
		float brightness = this._Brightness;
		material.SetFloat("Menu", 0f);
		Material mat = this.GJLMAMHDLEB();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000FCE RID: 4046 RVA: 0x0006676C File Offset: 0x0006496C
	[Token(Token = "0x6000FCE")]
	[Address(RVA = "0xEE5730", Offset = "0xEE4B30", VA = "0x10EE5730")]
	private void HCNAMBEKLPJ()
	{
		if (Application.isPlaying)
		{
			float changeBrightness = CameraFilterPack_Colors_Brightness.ChangeBrightness;
			this._Brightness = changeBrightness;
		}
	}

	// Token: 0x06000FCF RID: 4047 RVA: 0x00066790 File Offset: 0x00064990
	[Token(Token = "0x6000FCF")]
	[Address(RVA = "0xEE3030", Offset = "0xEE2430", VA = "0x10EE3030")]
	private void AAAGOJBHHCH()
	{
		CameraFilterPack_Colors_Brightness.ChangeBrightness = this._Brightness;
	}

	// Token: 0x040002DF RID: 735
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x40002DF")]
	public Shader SCShader;

	// Token: 0x040002E0 RID: 736
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40002E0")]
	[Attribute(Name = "RangeAttribute", RVA = "0x25C20", Offset = "0x25020")]
	public float _Brightness = 1.5f;

	// Token: 0x040002E1 RID: 737
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40002E1")]
	private Material LGOAMFKNNBF;

	// Token: 0x040002E2 RID: 738
	[Token(Token = "0x40002E2")]
	public static float ChangeBrightness;
}
