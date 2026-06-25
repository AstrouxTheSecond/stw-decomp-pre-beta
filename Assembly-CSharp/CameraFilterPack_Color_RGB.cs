using System;
using Cpp2IlInjected;
using Mono;
using UnityEngine;

// Token: 0x0200005B RID: 91
[Token(Token = "0x200005B")]
[ExecuteInEditMode]
[Attribute(Name = "AddComponentMenu", RVA = "0x26450", Offset = "0x25850")]
public class CameraFilterPack_Color_RGB : MonoBehaviour
{
	// Token: 0x06000E53 RID: 3667 RVA: 0x0005F078 File Offset: 0x0005D278
	[Token(Token = "0x6000E53")]
	[Address(RVA = "0xD64720", Offset = "0xD63B20", VA = "0x10D64720")]
	private void GLPLLKLPLDH()
	{
		if (Application.isPlaying)
		{
			Color changeColorRGB = CameraFilterPack_Color_RGB.ChangeColorRGB;
			this.ColorRGB = changeColorRGB;
		}
	}

	// Token: 0x06000E54 RID: 3668 RVA: 0x0005F09C File Offset: 0x0005D29C
	[Token(Token = "0x6000E54")]
	[Address(RVA = "0xD636D0", Offset = "0xD62AD0", VA = "0x10D636D0")]
	private void CEPIMFCENJK()
	{
		if (Application.isPlaying)
		{
			Color changeColorRGB = CameraFilterPack_Color_RGB.ChangeColorRGB;
			this.ColorRGB = changeColorRGB;
		}
	}

	// Token: 0x06000E55 RID: 3669 RVA: 0x0005F0C0 File Offset: 0x0005D2C0
	[Token(Token = "0x6000E55")]
	[Address(RVA = "0xD648E0", Offset = "0xD63CE0", VA = "0x10D648E0")]
	private void HMEIKAPHPBJ()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000E56 RID: 3670 RVA: 0x0005F0E8 File Offset: 0x0005D2E8
	[Token(Token = "0x6000E56")]
	[Address(RVA = "0xD654F0", Offset = "0xD648F0", VA = "0x10D654F0")]
	private void KLOEHMMCKOI()
	{
		if (Application.isPlaying)
		{
			Color changeColorRGB = CameraFilterPack_Color_RGB.ChangeColorRGB;
			this.ColorRGB = changeColorRGB;
		}
	}

	// Token: 0x06000E57 RID: 3671 RVA: 0x0005F10C File Offset: 0x0005D30C
	[Token(Token = "0x6000E57")]
	[Address(RVA = "0xD672D0", Offset = "0xD666D0", VA = "0x10D672D0")]
	private void OnValidate()
	{
		CameraFilterPack_Color_RGB.ChangeColorRGB = this.ColorRGB;
	}

	// Token: 0x06000E58 RID: 3672 RVA: 0x0005F124 File Offset: 0x0005D324
	[Token(Token = "0x6000E58")]
	[Address(RVA = "0xD65920", Offset = "0xD64D20", VA = "0x10D65920")]
	private Material LDLKOBCJPGN()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-51L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000E59 RID: 3673 RVA: 0x0005F168 File Offset: 0x0005D368
	[Token(Token = "0x6000E59")]
	[Address(RVA = "0xD65E60", Offset = "0xD65260", VA = "0x10D65E60")]
	private void MCIEKAMNGNI()
	{
		CameraFilterPack_Color_RGB.ChangeColorRGB = this.ColorRGB;
		Shader scshader = Shader.Find("ConnectingFade");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000E5A RID: 3674 RVA: 0x0005F1A4 File Offset: 0x0005D3A4
	[Token(Token = "0x6000E5A")]
	[Address(RVA = "0xD662B0", Offset = "0xD656B0", VA = "0x10D662B0")]
	private void NGHCAPAOKEI(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 936f)
		{
			this.FOIGFDCKBGP = 253f;
		}
		Material material = this.OPBEOHPODBH();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_ScaleOffsetRes", 0f);
		Color value;
		this.KMBDAEKNIJA().SetColor("_Blue_G", value);
		Material material2 = this.BKMIBDENPPN();
		Material mat = this.KMBDAEKNIJA();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x1700002E RID: 46
	// (get) Token: 0x06000E5B RID: 3675 RVA: 0x0005F248 File Offset: 0x0005D448
	[Token(Token = "0x1700002E")]
	private Material GGAPELFPMPD
	{
		[Token(Token = "0x6000E5B")]
		[Address(RVA = "0xD64D90", Offset = "0xD64190", VA = "0x10D64D90")]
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

	// Token: 0x06000E5C RID: 3676 RVA: 0x0005F28C File Offset: 0x0005D48C
	[Token(Token = "0x6000E5C")]
	[Address(RVA = "0xD64140", Offset = "0xD63540", VA = "0x10D64140")]
	private void FKCECNALPPF(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 171f)
		{
			this.FOIGFDCKBGP = 3f;
		}
		Material material = this.OPBEOHPODBH();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Hidden/Post FX/Builtin Debug Views", 0f);
		Color value;
		this.GGAPELFPMPD.SetColor("CameraFilterPack/FX_8bits", value);
		Material material2 = this.EBCDKJKOLNL();
		Material mat = this.OBIMIGNILLC();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000E5D RID: 3677 RVA: 0x0005F330 File Offset: 0x0005D530
	[Token(Token = "0x6000E5D")]
	[Address(RVA = "0xD66D10", Offset = "0xD66110", VA = "0x10D66D10")]
	private void OFJLDPHPAGE()
	{
		CameraFilterPack_Color_RGB.ChangeColorRGB = this.ColorRGB;
		Shader scshader = Shader.Find("");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000E5E RID: 3678 RVA: 0x0005F36C File Offset: 0x0005D56C
	[Token(Token = "0x6000E5E")]
	[Address(RVA = "0xD63530", Offset = "0xD62930", VA = "0x10D63530")]
	private void BMAGPPPNNDO()
	{
		CameraFilterPack_Color_RGB.ChangeColorRGB = this.ColorRGB;
	}

	// Token: 0x06000E5F RID: 3679 RVA: 0x0005F384 File Offset: 0x0005D584
	[Token(Token = "0x6000E5F")]
	[Address(RVA = "0xD67790", Offset = "0xD66B90", VA = "0x10D67790")]
	public CameraFilterPack_Color_RGB()
	{
		int num = 0;
		this.FOIGFDCKBGP = 1f;
		int colorRGB = num;
		this.ColorRGB = colorRGB;
	}

	// Token: 0x06000E60 RID: 3680 RVA: 0x0005F3AC File Offset: 0x0005D5AC
	[Token(Token = "0x6000E60")]
	[Address(RVA = "0xD63160", Offset = "0xD62560", VA = "0x10D63160")]
	private void APLBBOKDEEN()
	{
		if (Application.isPlaying)
		{
			Color changeColorRGB = CameraFilterPack_Color_RGB.ChangeColorRGB;
			this.ColorRGB = changeColorRGB;
		}
	}

	// Token: 0x06000E61 RID: 3681 RVA: 0x0005F3D0 File Offset: 0x0005D5D0
	[Token(Token = "0x6000E61")]
	[Address(RVA = "0xD645D0", Offset = "0xD639D0", VA = "0x10D645D0")]
	private void GEKJMKPBKJF()
	{
		if (Application.isPlaying)
		{
			Color changeColorRGB = CameraFilterPack_Color_RGB.ChangeColorRGB;
			this.ColorRGB = changeColorRGB;
		}
	}

	// Token: 0x06000E62 RID: 3682 RVA: 0x0005F3F4 File Offset: 0x0005D5F4
	[Token(Token = "0x6000E62")]
	[Address(RVA = "0xD63720", Offset = "0xD62B20", VA = "0x10D63720")]
	private void CGBIKPCCIEN()
	{
		CameraFilterPack_Color_RGB.ChangeColorRGB = this.ColorRGB;
	}

	// Token: 0x06000E63 RID: 3683 RVA: 0x0005F40C File Offset: 0x0005D60C
	[Token(Token = "0x6000E63")]
	[Address(RVA = "0xD637B0", Offset = "0xD62BB0", VA = "0x10D637B0")]
	private void CKCHPDBPLGO()
	{
		CameraFilterPack_Color_RGB.ChangeColorRGB = this.ColorRGB;
		Shader scshader = Shader.Find("Catagory changed to ");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000E64 RID: 3684 RVA: 0x0005F448 File Offset: 0x0005D648
	[Token(Token = "0x6000E64")]
	[Address(RVA = "0xD664C0", Offset = "0xD658C0", VA = "0x10D664C0")]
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
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 1355f)
		{
			this.FOIGFDCKBGP = 378f;
		}
		Material material = this.KMBDAEKNIJA();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Is server, gotta disconnect everyone.", 0f);
		Color value;
		this.GDLJALBBKHB().SetColor("Map", value);
		Material material2 = this.BKMIBDENPPN();
		Material mat = this.GDLJALBBKHB();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000E65 RID: 3685 RVA: 0x0005F4EC File Offset: 0x0005D6EC
	[Token(Token = "0x6000E65")]
	[Address(RVA = "0xD63000", Offset = "0xD62400", VA = "0x10D63000")]
	private void AJEDJMMHPBG()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000E66 RID: 3686 RVA: 0x0005F514 File Offset: 0x0005D714
	[Token(Token = "0x6000E66")]
	[Address(RVA = "0xD64350", Offset = "0xD63750", VA = "0x10D64350")]
	private void FPIEJLMBANE()
	{
		CameraFilterPack_Color_RGB.ChangeColorRGB = this.ColorRGB;
	}

	// Token: 0x06000E67 RID: 3687 RVA: 0x0005F52C File Offset: 0x0005D72C
	[Token(Token = "0x6000E67")]
	[Address(RVA = "0xD653D0", Offset = "0xD647D0", VA = "0x10D653D0")]
	private void KJCJPPLLNNK()
	{
		CameraFilterPack_Color_RGB.ChangeColorRGB = this.ColorRGB;
		Shader scshader = Shader.Find("Hidden/Post FX/Builtin Debug Views");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000E68 RID: 3688 RVA: 0x0005F568 File Offset: 0x0005D768
	[Token(Token = "0x6000E68")]
	[Address(RVA = "0xD65860", Offset = "0xD64C60", VA = "0x10D65860")]
	private void LCHCPIKFBFJ()
	{
		if (Application.isPlaying)
		{
			Color changeColorRGB = CameraFilterPack_Color_RGB.ChangeColorRGB;
			this.ColorRGB = changeColorRGB;
		}
	}

	// Token: 0x06000E69 RID: 3689 RVA: 0x0005F58C File Offset: 0x0005D78C
	[Token(Token = "0x6000E69")]
	[Address(RVA = "0xD63570", Offset = "0xD62970", VA = "0x10D63570")]
	private void BNADOBELFCG()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000E6A RID: 3690 RVA: 0x0005F5B4 File Offset: 0x0005D7B4
	[Token(Token = "0x6000E6A")]
	[Address(RVA = "0xD67530", Offset = "0xD66930", VA = "0x10D67530")]
	private void PGHNMFHOFEP()
	{
		CameraFilterPack_Color_RGB.ChangeColorRGB = this.ColorRGB;
		Shader scshader = Shader.Find("FurColorG");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000E6B RID: 3691 RVA: 0x0005F5F0 File Offset: 0x0005D7F0
	[Token(Token = "0x6000E6B")]
	[Address(RVA = "0xD66C10", Offset = "0xD66010", VA = "0x10D66C10")]
	private void OFEEACNPCAJ()
	{
		CameraFilterPack_Color_RGB.ChangeColorRGB = this.ColorRGB;
		Shader scshader = Shader.Find("VictoryText");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000E6C RID: 3692 RVA: 0x0005F62C File Offset: 0x0005D82C
	[Token(Token = "0x6000E6C")]
	[Address(RVA = "0xD63AC0", Offset = "0xD62EC0", VA = "0x10D63AC0")]
	private void EACABAEFIHC()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000E6D RID: 3693 RVA: 0x0005F654 File Offset: 0x0005D854
	[Token(Token = "0x6000E6D")]
	[Address(RVA = "0xD64850", Offset = "0xD63C50", VA = "0x10D64850")]
	private void HKHIBHNDGCF()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000E6E RID: 3694 RVA: 0x0005F67C File Offset: 0x0005D87C
	[Token(Token = "0x6000E6E")]
	[Address(RVA = "0xD67030", Offset = "0xD66430", VA = "0x10D67030")]
	private void OnDisable()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000E6F RID: 3695 RVA: 0x0005F6A4 File Offset: 0x0005D8A4
	[Token(Token = "0x6000E6F")]
	[Address(RVA = "0xD65440", Offset = "0xD64840", VA = "0x10D65440")]
	private void KKLPECEBEJC()
	{
		CameraFilterPack_Color_RGB.ChangeColorRGB = this.ColorRGB;
		Shader scshader = Shader.Find("Command RequestAttack called on client.");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000E70 RID: 3696 RVA: 0x0005F6E0 File Offset: 0x0005D8E0
	[Token(Token = "0x6000E70")]
	[Address(RVA = "0xD654B0", Offset = "0xD648B0", VA = "0x10D654B0")]
	private void KLNLIPHJNNE()
	{
		CameraFilterPack_Color_RGB.ChangeColorRGB = this.ColorRGB;
	}

	// Token: 0x06000E71 RID: 3697 RVA: 0x0005F6F8 File Offset: 0x0005D8F8
	[Token(Token = "0x6000E71")]
	[Address(RVA = "0xD666D0", Offset = "0xD65AD0", VA = "0x10D666D0")]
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
		if (num > 1694f)
		{
			this.FOIGFDCKBGP = 1866f;
		}
		Material material = this.OBIMIGNILLC();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_TimeX", 0f);
		Color value;
		this.OPBEOHPODBH().SetColor("_TimeX", value);
		Material material2 = this.LIAAPOPKABG();
		Material mat = this.OBIMIGNILLC();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000E72 RID: 3698 RVA: 0x0005F79C File Offset: 0x0005D99C
	[Token(Token = "0x6000E72")]
	[Address(RVA = "0xD63090", Offset = "0xD62490", VA = "0x10D63090")]
	private void AJOMMNDPNOJ()
	{
		CameraFilterPack_Color_RGB.ChangeColorRGB = this.ColorRGB;
	}

	// Token: 0x06000E73 RID: 3699 RVA: 0x0005F7B4 File Offset: 0x0005D9B4
	[Token(Token = "0x6000E73")]
	[Address(RVA = "0xD67740", Offset = "0xD66B40", VA = "0x10D67740")]
	private void Update()
	{
		if (Application.isPlaying)
		{
			Color changeColorRGB = CameraFilterPack_Color_RGB.ChangeColorRGB;
			this.ColorRGB = changeColorRGB;
		}
	}

	// Token: 0x06000E74 RID: 3700 RVA: 0x0005F7D8 File Offset: 0x0005D9D8
	[Token(Token = "0x6000E74")]
	[Address(RVA = "0xD66170", Offset = "0xD65570", VA = "0x10D66170")]
	private void NAEMIHNDHPE()
	{
		CameraFilterPack_Color_RGB.ChangeColorRGB = this.ColorRGB;
	}

	// Token: 0x06000E75 RID: 3701 RVA: 0x0005F7F0 File Offset: 0x0005D9F0
	[Token(Token = "0x6000E75")]
	[Address(RVA = "0xD63690", Offset = "0xD62A90", VA = "0x10D63690")]
	private void BPKOJDEOKGC()
	{
		CameraFilterPack_Color_RGB.ChangeColorRGB = this.ColorRGB;
	}

	// Token: 0x06000E76 RID: 3702 RVA: 0x0005F808 File Offset: 0x0005DA08
	[Token(Token = "0x6000E76")]
	[Address(RVA = "0xD640D0", Offset = "0xD634D0", VA = "0x10D640D0")]
	private void FINNGPICAFL()
	{
		CameraFilterPack_Color_RGB.ChangeColorRGB = this.ColorRGB;
		Shader scshader = Shader.Find("_WaveSize");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000E77 RID: 3703 RVA: 0x0005F844 File Offset: 0x0005DA44
	[Token(Token = "0x6000E77")]
	[Address(RVA = "0xD631B0", Offset = "0xD625B0", VA = "0x10D631B0")]
	private void BBEFGAJNBLN()
	{
		CameraFilterPack_Color_RGB.ChangeColorRGB = this.ColorRGB;
	}

	// Token: 0x06000E78 RID: 3704 RVA: 0x0005F85C File Offset: 0x0005DA5C
	[Token(Token = "0x6000E78")]
	[Address(RVA = "0xD64E30", Offset = "0xD64230", VA = "0x10D64E30")]
	private void JNFJCAKPOMH(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 936f)
		{
			this.FOIGFDCKBGP = 679f;
		}
		Material material = this.PCOABKKOCMN();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("*", 0f);
		Color value;
		this.OPBEOHPODBH().SetColor("Mechanics", value);
		Material material2 = this.BKMIBDENPPN();
		Material mat = this.PGMHNAFOBOD();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000E79 RID: 3705 RVA: 0x0005F900 File Offset: 0x0005DB00
	[Token(Token = "0x6000E79")]
	[Address(RVA = "0xD63F30", Offset = "0xD63330", VA = "0x10D63F30")]
	private Material EGNDFMHIDOA()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)7L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000E7A RID: 3706 RVA: 0x0005F940 File Offset: 0x0005DB40
	[Token(Token = "0x6000E7A")]
	[Address(RVA = "0xD639C0", Offset = "0xD62DC0", VA = "0x10D639C0")]
	private void DHICKIBOPGA()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000E7B RID: 3707 RVA: 0x0005F968 File Offset: 0x0005DB68
	[Token(Token = "0x6000E7B")]
	[Address(RVA = "0xD65B90", Offset = "0xD64F90", VA = "0x10D65B90")]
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
		if (num > 1562f)
		{
			this.FOIGFDCKBGP = 793f;
		}
		Material material = this.KMBDAEKNIJA();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("CameraFilterPack/Edge_Edge_filter", 0f);
		Color value;
		this.PGMHNAFOBOD().SetColor("IsModerator", value);
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag2;
		if (flag2)
		{
			Material material2 = new Material(this.SCShader);
			this.LGOAMFKNNBF = material2;
			material2.hideFlags = (HideFlags)((ulong)100L);
		}
		Material lgoamfknnbf2 = this.LGOAMFKNNBF;
		Material mat = this.JACDJIOOLOD();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000E7C RID: 3708 RVA: 0x0005FA38 File Offset: 0x0005DC38
	[Token(Token = "0x6000E7C")]
	[Address(RVA = "0xD649B0", Offset = "0xD63DB0", VA = "0x10D649B0")]
	private void IEBCHMGKNFN()
	{
		CameraFilterPack_Color_RGB.ChangeColorRGB = this.ColorRGB;
		Shader scshader = Shader.Find("_Angle");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000E7D RID: 3709 RVA: 0x0005FA74 File Offset: 0x0005DC74
	[Token(Token = "0x6000E7D")]
	[Address(RVA = "0xD676D0", Offset = "0xD66AD0", VA = "0x10D676D0")]
	private void Start()
	{
		CameraFilterPack_Color_RGB.ChangeColorRGB = this.ColorRGB;
		Shader scshader = Shader.Find("CameraFilterPack/Color_RGB");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000E7E RID: 3710 RVA: 0x0005FAB0 File Offset: 0x0005DCB0
	[Token(Token = "0x6000E7E")]
	[Address(RVA = "0xD655E0", Offset = "0xD649E0", VA = "0x10D655E0")]
	private void LAPFDGEGMHO(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 462f)
		{
			this.FOIGFDCKBGP = 857f;
		}
		Material material = this.LDLKOBCJPGN();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_Value", 0f);
		Color value;
		this.GGAPELFPMPD.SetColor("Total AI: ", value);
		Material material2 = this.JACDJIOOLOD();
		Material mat = this.GDLJALBBKHB();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000E7F RID: 3711 RVA: 0x0005FB54 File Offset: 0x0005DD54
	[Token(Token = "0x6000E7F")]
	[Address(RVA = "0xD67440", Offset = "0xD66840", VA = "0x10D67440")]
	private void PDJDNOELDNM()
	{
		if (Application.isPlaying)
		{
			Color changeColorRGB = CameraFilterPack_Color_RGB.ChangeColorRGB;
			this.ColorRGB = changeColorRGB;
		}
	}

	// Token: 0x06000E80 RID: 3712 RVA: 0x0005FB78 File Offset: 0x0005DD78
	[Token(Token = "0x6000E80")]
	[Address(RVA = "0xD64420", Offset = "0xD63820", VA = "0x10D64420")]
	private void GBCGDFPPEEL()
	{
		CameraFilterPack_Color_RGB.ChangeColorRGB = this.ColorRGB;
		Shader scshader = Shader.Find("System.Void ChatSystem::RequestMessage(System.Int32,System.String,System.Int32,System.Boolean)");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000E81 RID: 3713 RVA: 0x0005FBB4 File Offset: 0x0005DDB4
	[Token(Token = "0x6000E81")]
	[Address(RVA = "0xD62D70", Offset = "0xD62170", VA = "0x10D62D70")]
	private void AAAGOJBHHCH()
	{
		CameraFilterPack_Color_RGB.ChangeColorRGB = this.ColorRGB;
	}

	// Token: 0x06000E82 RID: 3714 RVA: 0x0005FBCC File Offset: 0x0005DDCC
	[Token(Token = "0x6000E82")]
	[Address(RVA = "0xD63970", Offset = "0xD62D70", VA = "0x10D63970")]
	private void DHHBHCLLHLO()
	{
		if (Application.isPlaying)
		{
			Color changeColorRGB = CameraFilterPack_Color_RGB.ChangeColorRGB;
			this.ColorRGB = changeColorRGB;
		}
	}

	// Token: 0x06000E83 RID: 3715 RVA: 0x0005FBF0 File Offset: 0x0005DDF0
	[Token(Token = "0x6000E83")]
	[Address(RVA = "0xD65B40", Offset = "0xD64F40", VA = "0x10D65B40")]
	private void LNELGMMGGKB()
	{
		if (Application.isPlaying)
		{
			Color changeColorRGB = CameraFilterPack_Color_RGB.ChangeColorRGB;
			this.ColorRGB = changeColorRGB;
		}
	}

	// Token: 0x06000E84 RID: 3716 RVA: 0x0005FC14 File Offset: 0x0005DE14
	[Token(Token = "0x6000E84")]
	[Address(RVA = "0xD65540", Offset = "0xD64940", VA = "0x10D65540")]
	private Material KMBDAEKNIJA()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)86L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000E85 RID: 3717 RVA: 0x0005FC58 File Offset: 0x0005DE58
	[Token(Token = "0x6000E85")]
	[Address(RVA = "0xD65100", Offset = "0xD64500", VA = "0x10D65100")]
	private void KEHKOAKPFMA()
	{
		if (Application.isPlaying)
		{
			Color changeColorRGB = CameraFilterPack_Color_RGB.ChangeColorRGB;
			this.ColorRGB = changeColorRGB;
		}
	}

	// Token: 0x06000E86 RID: 3718 RVA: 0x0005FC7C File Offset: 0x0005DE7C
	[Token(Token = "0x6000E86")]
	[Address(RVA = "0xD66C80", Offset = "0xD66080", VA = "0x10D66C80")]
	private void OFIAINIOACF()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000E87 RID: 3719 RVA: 0x0005FCA4 File Offset: 0x0005DEA4
	[Token(Token = "0x6000E87")]
	[Address(RVA = "0xD64690", Offset = "0xD63A90", VA = "0x10D64690")]
	private void GFONPDEFMDO()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000E88 RID: 3720 RVA: 0x0005FCCC File Offset: 0x0005DECC
	[Token(Token = "0x6000E88")]
	[Address(RVA = "0xD675A0", Offset = "0xD669A0", VA = "0x10D675A0")]
	private Material PGMHNAFOBOD()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-80L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000E89 RID: 3721 RVA: 0x0005FD10 File Offset: 0x0005DF10
	[Token(Token = "0x6000E89")]
	[Address(RVA = "0xD63E00", Offset = "0xD63200", VA = "0x10D63E00")]
	private Material EFJFBBOFCKH()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)114L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000E8A RID: 3722 RVA: 0x0005FD54 File Offset: 0x0005DF54
	[Token(Token = "0x6000E8A")]
	[Address(RVA = "0xD66B90", Offset = "0xD65F90", VA = "0x10D66B90")]
	private void OCHDIKPNFEL()
	{
		CameraFilterPack_Color_RGB.ChangeColorRGB = this.ColorRGB;
	}

	// Token: 0x06000E8B RID: 3723 RVA: 0x0005FD6C File Offset: 0x0005DF6C
	[Token(Token = "0x6000E8B")]
	[Address(RVA = "0xD63FD0", Offset = "0xD633D0", VA = "0x10D63FD0")]
	private void EPKEOFJMIAK()
	{
		CameraFilterPack_Color_RGB.ChangeColorRGB = this.ColorRGB;
		Shader scshader = Shader.Find("Prefab Name: ");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000E8C RID: 3724 RVA: 0x0005FDA8 File Offset: 0x0005DFA8
	[Token(Token = "0x6000E8C")]
	[Address(RVA = "0xD65ED0", Offset = "0xD652D0", VA = "0x10D65ED0")]
	private void MPJHJOFDAII()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000E8D RID: 3725 RVA: 0x0005FDD0 File Offset: 0x0005DFD0
	[Token(Token = "0x6000E8D")]
	[Address(RVA = "0xD64040", Offset = "0xD63440", VA = "0x10D64040")]
	private void FGJMAKDIEAG()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000E8E RID: 3726 RVA: 0x0005FDF8 File Offset: 0x0005DFF8
	[Token(Token = "0x6000E8E")]
	[Address(RVA = "0xD64620", Offset = "0xD63A20", VA = "0x10D64620")]
	private void GENMHOHMCPA()
	{
		CameraFilterPack_Color_RGB.ChangeColorRGB = this.ColorRGB;
		Shader scshader = Shader.Find("CloseRoomButton");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000E8F RID: 3727 RVA: 0x0005FE34 File Offset: 0x0005E034
	[Token(Token = "0x6000E8F")]
	[Address(RVA = "0xD647B0", Offset = "0xD63BB0", VA = "0x10D647B0")]
	private Material HECEOAFCMFD()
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

	// Token: 0x06000E90 RID: 3728 RVA: 0x0005FE78 File Offset: 0x0005E078
	[Token(Token = "0x6000E90")]
	[Address(RVA = "0xD657F0", Offset = "0xD64BF0", VA = "0x10D657F0")]
	private void LBGJKBAKNJL()
	{
		CameraFilterPack_Color_RGB.ChangeColorRGB = this.ColorRGB;
		Shader scshader = Shader.Find("PlayerData");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000E91 RID: 3729 RVA: 0x0005FEB4 File Offset: 0x0005E0B4
	[Token(Token = "0x6000E91")]
	[Address(RVA = "0xD63B50", Offset = "0xD62F50", VA = "0x10D63B50")]
	private Material EBCDKJKOLNL()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)12L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000E92 RID: 3730 RVA: 0x0005FEF8 File Offset: 0x0005E0F8
	[Token(Token = "0x6000E92")]
	[Address(RVA = "0xD65F60", Offset = "0xD65360", VA = "0x10D65F60")]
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
		if (num > 1190f)
		{
			this.FOIGFDCKBGP = 8f;
		}
		Material material = this.EGNDFMHIDOA();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("", 0f);
		Color value;
		this.KMBDAEKNIJA().SetColor("System.Void Actor::RequestRandomTeleport(UnityEngine.Vector3)", value);
		Material material2 = this.BKMIBDENPPN();
		Material mat = this.OPBEOHPODBH();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000E93 RID: 3731 RVA: 0x0005FF9C File Offset: 0x0005E19C
	[Token(Token = "0x6000E93")]
	[Address(RVA = "0xD67640", Offset = "0xD66A40", VA = "0x10D67640")]
	private void POMAPPANCHA()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000E94 RID: 3732 RVA: 0x0005FFC4 File Offset: 0x0005E1C4
	[Token(Token = "0x6000E94")]
	[Address(RVA = "0xD65150", Offset = "0xD64550", VA = "0x10D65150")]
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
		if (num > 1542f)
		{
			this.FOIGFDCKBGP = 980f;
		}
		Material material = this.EGNDFMHIDOA();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Hidden/Post FX/Screen Space Reflection", 0f);
		Color value;
		this.LIAAPOPKABG().SetColor("Universal Rendering Pipeline is not enabled in Graphics or Quality Settings. Reverting to Second Camera Billboard mode.", value);
		Material material2 = this.PCOABKKOCMN();
		Material mat = this.LDLKOBCJPGN();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000E95 RID: 3733 RVA: 0x00060068 File Offset: 0x0005E268
	[Token(Token = "0x6000E95")]
	[Address(RVA = "0xD64A20", Offset = "0xD63E20", VA = "0x10D64A20")]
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
		if (num > 1216f)
		{
			this.FOIGFDCKBGP = 193f;
		}
		Material material = this.GGAPELFPMPD;
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("No camera has been assigned to this controller!", 0f);
		Color value;
		this.EFJFBBOFCKH().SetColor("Open World", value);
		Material material2 = this.EGNDFMHIDOA();
		Material mat = this.EGNDFMHIDOA();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000E96 RID: 3734 RVA: 0x0006010C File Offset: 0x0005E30C
	[Token(Token = "0x6000E96")]
	[Address(RVA = "0xD63EA0", Offset = "0xD632A0", VA = "0x10D63EA0")]
	private void EFMJLBFIHEH()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000E97 RID: 3735 RVA: 0x00060134 File Offset: 0x0005E334
	[Token(Token = "0x6000E97")]
	[Address(RVA = "0xD63820", Offset = "0xD62C20", VA = "0x10D63820")]
	private void CKIOCPGLDFJ()
	{
		CameraFilterPack_Color_RGB.ChangeColorRGB = this.ColorRGB;
		Shader scshader = Shader.Find("HAT");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000E98 RID: 3736 RVA: 0x00060170 File Offset: 0x0005E370
	[Token(Token = "0x6000E98")]
	[Address(RVA = "0xD63890", Offset = "0xD62C90", VA = "0x10D63890")]
	private void DAIMNDAMMME()
	{
		CameraFilterPack_Color_RGB.ChangeColorRGB = this.ColorRGB;
		Shader scshader = Shader.Find("BEAUTIFY_DEPTH_OF_FIELD_TRANSPARENT");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000E99 RID: 3737 RVA: 0x000601AC File Offset: 0x0005E3AC
	[Token(Token = "0x6000E99")]
	[Address(RVA = "0xD64490", Offset = "0xD63890", VA = "0x10D64490")]
	private Material GDLJALBBKHB()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)117L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000E9A RID: 3738 RVA: 0x000601F0 File Offset: 0x0005E3F0
	[Token(Token = "0x6000E9A")]
	[Address(RVA = "0xD65A30", Offset = "0xD64E30", VA = "0x10D65A30")]
	private Material LIAAPOPKABG()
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

	// Token: 0x06000E9B RID: 3739 RVA: 0x00060234 File Offset: 0x0005E434
	[Token(Token = "0x6000E9B")]
	[Address(RVA = "0xD62DB0", Offset = "0xD621B0", VA = "0x10D62DB0")]
	private void ABHKFFAKBBI()
	{
		CameraFilterPack_Color_RGB.ChangeColorRGB = this.ColorRGB;
	}

	// Token: 0x06000E9C RID: 3740 RVA: 0x0006024C File Offset: 0x0005E44C
	[Token(Token = "0x6000E9C")]
	[Address(RVA = "0xD63900", Offset = "0xD62D00", VA = "0x10D63900")]
	private void DDHMCFAEEDB()
	{
		CameraFilterPack_Color_RGB.ChangeColorRGB = this.ColorRGB;
		Shader scshader = Shader.Find("BEAUTIFY_OUTLINE");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000E9D RID: 3741 RVA: 0x00060288 File Offset: 0x0005E488
	[Token(Token = "0x6000E9D")]
	[Address(RVA = "0xD64D20", Offset = "0xD64120", VA = "0x10D64D20")]
	private void JBMJGKJPFJM()
	{
		CameraFilterPack_Color_RGB.ChangeColorRGB = this.ColorRGB;
		Shader scshader = Shader.Find("Mechanics");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000E9E RID: 3742 RVA: 0x000602C4 File Offset: 0x0005E4C4
	[Token(Token = "0x6000E9E")]
	[Address(RVA = "0xD670C0", Offset = "0xD664C0", VA = "0x10D670C0")]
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
		Color value;
		this.GGAPELFPMPD.SetColor("_ColorRGB", value);
		Material material2 = this.GGAPELFPMPD;
		Material mat = this.GGAPELFPMPD;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000E9F RID: 3743 RVA: 0x00060368 File Offset: 0x0005E568
	[Token(Token = "0x6000E9F")]
	[Address(RVA = "0xD668E0", Offset = "0xD65CE0", VA = "0x10D668E0")]
	private void NPNKPABFNAH(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1029f)
		{
			this.FOIGFDCKBGP = 1327f;
		}
		Material material = this.OBIMIGNILLC();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Fullscreen set to ", 0f);
		Color value;
		this.EGNDFMHIDOA().SetColor("XFrameBillboardInstanced", value);
		Material material2 = this.LIAAPOPKABG();
		Material mat = this.PGMHNAFOBOD();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000EA0 RID: 3744 RVA: 0x0006040C File Offset: 0x0005E60C
	[Token(Token = "0x6000EA0")]
	[Address(RVA = "0xD658B0", Offset = "0xD64CB0", VA = "0x10D658B0")]
	private void LDGGALIDJLM()
	{
		CameraFilterPack_Color_RGB.ChangeColorRGB = this.ColorRGB;
		Shader scshader = Shader.Find("Collect");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000EA1 RID: 3745 RVA: 0x00060448 File Offset: 0x0005E648
	[Token(Token = "0x6000EA1")]
	[Address(RVA = "0xD63760", Offset = "0xD62B60", VA = "0x10D63760")]
	private void CGKEJKFEOAL()
	{
		if (Application.isPlaying)
		{
			Color changeColorRGB = CameraFilterPack_Color_RGB.ChangeColorRGB;
			this.ColorRGB = changeColorRGB;
		}
	}

	// Token: 0x06000EA2 RID: 3746 RVA: 0x0006046C File Offset: 0x0005E66C
	[Token(Token = "0x6000EA2")]
	[Address(RVA = "0xD65360", Offset = "0xD64760", VA = "0x10D65360")]
	private void KHCFIHLCDNF()
	{
		CameraFilterPack_Color_RGB.ChangeColorRGB = this.ColorRGB;
		Shader scshader = Shader.Find("_Blue_B");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000EA3 RID: 3747 RVA: 0x000604A8 File Offset: 0x0005E6A8
	[Token(Token = "0x6000EA3")]
	[Address(RVA = "0xD64530", Offset = "0xD63930", VA = "0x10D64530")]
	private Material GDOHMJCFECC()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)85L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000EA4 RID: 3748 RVA: 0x000604EC File Offset: 0x0005E6EC
	[Token(Token = "0x6000EA4")]
	[Address(RVA = "0xD659C0", Offset = "0xD64DC0", VA = "0x10D659C0")]
	private void LEIAILPOLGN()
	{
		CameraFilterPack_Color_RGB.ChangeColorRGB = this.ColorRGB;
		Shader scshader = Shader.Find("_ReflectionTexture2");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000EA5 RID: 3749 RVA: 0x00060528 File Offset: 0x0005E728
	[Token(Token = "0x6000EA5")]
	[Address(RVA = "0xD65090", Offset = "0xD64490", VA = "0x10D65090")]
	private void KBGEDECKCPE()
	{
		CameraFilterPack_Color_RGB.ChangeColorRGB = this.ColorRGB;
		Shader scshader = Shader.Find("CameraFilterPack/TV_Artefact");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000EA6 RID: 3750 RVA: 0x00060564 File Offset: 0x0005E764
	[Token(Token = "0x6000EA6")]
	[Address(RVA = "0xD67310", Offset = "0xD66710", VA = "0x10D67310")]
	private void PCDHJIAEGOI()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000EA7 RID: 3751 RVA: 0x0006058C File Offset: 0x0005E78C
	[Token(Token = "0x6000EA7")]
	[Address(RVA = "0xD631F0", Offset = "0xD625F0", VA = "0x10D631F0")]
	private void BHCJMEFEDPJ(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 28f)
		{
			this.FOIGFDCKBGP = 1568f;
		}
		Material material = this.EBCDKJKOLNL();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("2", 0f);
		Color value;
		this.EBCDKJKOLNL().SetColor("__WaterRefraction", value);
		Material material2 = this.EFJFBBOFCKH();
		Material mat = this.GGAPELFPMPD;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000EA8 RID: 3752 RVA: 0x00060630 File Offset: 0x0005E830
	[Token(Token = "0x6000EA8")]
	[Address(RVA = "0xD62DF0", Offset = "0xD621F0", VA = "0x10D62DF0")]
	private void AGHLDCDBFJN(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 615f)
		{
			this.FOIGFDCKBGP = 902f;
		}
		Material material = this.GDOHMJCFECC();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("AO 2 - Blur", 0f);
		Color value;
		this.EBCDKJKOLNL().SetColor("Menu", value);
		Material material2 = this.GGAPELFPMPD;
		Material mat = this.LIAAPOPKABG();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000EA9 RID: 3753 RVA: 0x000606D4 File Offset: 0x0005E8D4
	[Token(Token = "0x6000EA9")]
	[Address(RVA = "0xD66BD0", Offset = "0xD65FD0", VA = "0x10D66BD0")]
	private void OFBLBCCLKCM()
	{
		CameraFilterPack_Color_RGB.ChangeColorRGB = this.ColorRGB;
	}

	// Token: 0x06000EAA RID: 3754 RVA: 0x000606EC File Offset: 0x0005E8EC
	[Token(Token = "0x6000EAA")]
	[Address(RVA = "0xD66E20", Offset = "0xD66220", VA = "0x10D66E20")]
	private void OPOLNGKIFEN(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 369f)
		{
			this.FOIGFDCKBGP = 78f;
		}
		Material material = this.GDLJALBBKHB();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_ReflectionFresnel", 0f);
		Color value;
		this.GGAPELFPMPD.SetColor("_AO_TmpMip_", value);
		Material material2 = this.JACDJIOOLOD();
		Material mat = this.JACDJIOOLOD();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000EAB RID: 3755 RVA: 0x00060790 File Offset: 0x0005E990
	[Token(Token = "0x6000EAB")]
	[Address(RVA = "0xD66240", Offset = "0xD65640", VA = "0x10D66240")]
	private void NCOFDHOMKBN()
	{
		CameraFilterPack_Color_RGB.ChangeColorRGB = this.ColorRGB;
		Shader scshader = Shader.Find(" Custards Remaining...");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000EAC RID: 3756 RVA: 0x000607CC File Offset: 0x0005E9CC
	[Token(Token = "0x6000EAC")]
	[Address(RVA = "0xD661B0", Offset = "0xD655B0", VA = "0x10D661B0")]
	private void NBPGMLIDHEE()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000EAD RID: 3757 RVA: 0x000607F4 File Offset: 0x0005E9F4
	[Token(Token = "0x6000EAD")]
	[Address(RVA = "0xD64970", Offset = "0xD63D70", VA = "0x10D64970")]
	private void IAAALCOOKOP()
	{
		CameraFilterPack_Color_RGB.ChangeColorRGB = this.ColorRGB;
	}

	// Token: 0x06000EAE RID: 3758 RVA: 0x0006080C File Offset: 0x0005EA0C
	[Token(Token = "0x6000EAE")]
	[Address(RVA = "0xD66D80", Offset = "0xD66180", VA = "0x10D66D80")]
	private Material OPBEOHPODBH()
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

	// Token: 0x06000EAF RID: 3759 RVA: 0x00060850 File Offset: 0x0005EA50
	[Token(Token = "0x6000EAF")]
	[Address(RVA = "0xD674E0", Offset = "0xD668E0", VA = "0x10D674E0")]
	private void PGAGKAPMOJP()
	{
		if (Application.isPlaying)
		{
			Color changeColorRGB = CameraFilterPack_Color_RGB.ChangeColorRGB;
			this.ColorRGB = changeColorRGB;
		}
	}

	// Token: 0x06000EB0 RID: 3760 RVA: 0x00060874 File Offset: 0x0005EA74
	[Token(Token = "0x6000EB0")]
	[Address(RVA = "0xD64C30", Offset = "0xD64030", VA = "0x10D64C30")]
	private void ILHALAAMGPA()
	{
		if (Application.isPlaying)
		{
			Color changeColorRGB = CameraFilterPack_Color_RGB.ChangeColorRGB;
			this.ColorRGB = changeColorRGB;
		}
	}

	// Token: 0x06000EB1 RID: 3761 RVA: 0x00060898 File Offset: 0x0005EA98
	[Token(Token = "0x6000EB1")]
	[Address(RVA = "0xD63490", Offset = "0xD62890", VA = "0x10D63490")]
	private Material BKMIBDENPPN()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-15L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000EB2 RID: 3762 RVA: 0x000608DC File Offset: 0x0005EADC
	[Token(Token = "0x6000EB2")]
	[Address(RVA = "0xD64390", Offset = "0xD63790", VA = "0x10D64390")]
	private void GAODEPHLGBI()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000EB3 RID: 3763 RVA: 0x00060904 File Offset: 0x0005EB04
	[Token(Token = "0x6000EB3")]
	[Address(RVA = "0xD65040", Offset = "0xD64440", VA = "0x10D65040")]
	private void KAGCCIFHLCP()
	{
		if (Application.isPlaying)
		{
			Color changeColorRGB = CameraFilterPack_Color_RGB.ChangeColorRGB;
			this.ColorRGB = changeColorRGB;
		}
	}

	// Token: 0x06000EB4 RID: 3764 RVA: 0x00060928 File Offset: 0x0005EB28
	[Token(Token = "0x6000EB4")]
	[Address(RVA = "0xD63400", Offset = "0xD62800", VA = "0x10D63400")]
	private void BJJOLJONGOM()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000EB5 RID: 3765 RVA: 0x00060950 File Offset: 0x0005EB50
	[Token(Token = "0x6000EB5")]
	[Address(RVA = "0xD65E20", Offset = "0xD65220", VA = "0x10D65E20")]
	private void MBEHCBLPNEA()
	{
		CameraFilterPack_Color_RGB.ChangeColorRGB = this.ColorRGB;
	}

	// Token: 0x06000EB6 RID: 3766 RVA: 0x00060968 File Offset: 0x0005EB68
	[Token(Token = "0x6000EB6")]
	[Address(RVA = "0xD630D0", Offset = "0xD624D0", VA = "0x10D630D0")]
	private void AOPHBJCKKLH()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000EB7 RID: 3767 RVA: 0x00060990 File Offset: 0x0005EB90
	[Token(Token = "0x6000EB7")]
	[Address(RVA = "0xD64C80", Offset = "0xD64080", VA = "0x10D64C80")]
	private Material JACDJIOOLOD()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-20L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000EB8 RID: 3768 RVA: 0x000609D4 File Offset: 0x0005EBD4
	[Token(Token = "0x6000EB8")]
	[Address(RVA = "0xD66AF0", Offset = "0xD65EF0", VA = "0x10D66AF0")]
	private Material OBIMIGNILLC()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-117L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000EB9 RID: 3769 RVA: 0x00060A18 File Offset: 0x0005EC18
	[Token(Token = "0x6000EB9")]
	[Address(RVA = "0xD64770", Offset = "0xD63B70", VA = "0x10D64770")]
	private void GOLMLPEOMGE()
	{
		CameraFilterPack_Color_RGB.ChangeColorRGB = this.ColorRGB;
	}

	// Token: 0x06000EBA RID: 3770 RVA: 0x00060A30 File Offset: 0x0005EC30
	[Token(Token = "0x6000EBA")]
	[Address(RVA = "0xD673A0", Offset = "0xD667A0", VA = "0x10D673A0")]
	private Material PCOABKKOCMN()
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

	// Token: 0x06000EBB RID: 3771 RVA: 0x00060A74 File Offset: 0x0005EC74
	[Token(Token = "0x6000EBB")]
	[Address(RVA = "0xD63600", Offset = "0xD62A00", VA = "0x10D63600")]
	private void BPENGEBLIKI()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000EBC RID: 3772 RVA: 0x00060A9C File Offset: 0x0005EC9C
	[Token(Token = "0x6000EBC")]
	[Address(RVA = "0xD63A50", Offset = "0xD62E50", VA = "0x10D63A50")]
	private void DNEIHBEMOBF()
	{
		CameraFilterPack_Color_RGB.ChangeColorRGB = this.ColorRGB;
		Shader scshader = Shader.Find("Player");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000EBD RID: 3773 RVA: 0x00060AD8 File Offset: 0x0005ECD8
	[Token(Token = "0x6000EBD")]
	[Address(RVA = "0xD65AD0", Offset = "0xD64ED0", VA = "0x10D65AD0")]
	private void LNAKPEOHKDA()
	{
		CameraFilterPack_Color_RGB.ChangeColorRGB = this.ColorRGB;
		Shader scshader = Shader.Find("System.Void Actor::RequestScream()");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000EBE RID: 3774 RVA: 0x00060B14 File Offset: 0x0005ED14
	[Token(Token = "0x6000EBE")]
	[Address(RVA = "0xD63BF0", Offset = "0xD62FF0", VA = "0x10D63BF0")]
	private void EEFIAECINLE(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1787f)
		{
			this.FOIGFDCKBGP = 39f;
		}
		Material material = this.LDLKOBCJPGN();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("RPC SetMovement called on server.", 0f);
		Color value;
		this.GDOHMJCFECC().SetColor("_WaveDirection", value);
		Material material2 = this.PGMHNAFOBOD();
		Material mat = this.KMBDAEKNIJA();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000EBF RID: 3775 RVA: 0x00060BB8 File Offset: 0x0005EDB8
	[Token(Token = "0x6000EBF")]
	[Address(RVA = "0xD67490", Offset = "0xD66890", VA = "0x10D67490")]
	private void PEGHDHAMKID()
	{
		if (Application.isPlaying)
		{
			Color changeColorRGB = CameraFilterPack_Color_RGB.ChangeColorRGB;
			this.ColorRGB = changeColorRGB;
		}
	}

	// Token: 0x040002AA RID: 682
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x40002AA")]
	public Shader SCShader;

	// Token: 0x040002AB RID: 683
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40002AB")]
	private float FOIGFDCKBGP;

	// Token: 0x040002AC RID: 684
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40002AC")]
	private Vector4 JJFIFJJMGGK;

	// Token: 0x040002AD RID: 685
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40002AD")]
	private Material LGOAMFKNNBF;

	// Token: 0x040002AE RID: 686
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40002AE")]
	public Color ColorRGB;

	// Token: 0x040002AF RID: 687
	[Token(Token = "0x40002AF")]
	public static Color ChangeColorRGB;
}
