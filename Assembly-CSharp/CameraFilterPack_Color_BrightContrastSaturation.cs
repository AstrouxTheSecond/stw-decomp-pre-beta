using System;
using Cpp2IlInjected;
using Mono;
using UnityEngine;

// Token: 0x02000059 RID: 89
[Token(Token = "0x2000059")]
[ExecuteInEditMode]
[Attribute(Name = "AddComponentMenu", RVA = "0x26210", Offset = "0x25610")]
public class CameraFilterPack_Color_BrightContrastSaturation : MonoBehaviour
{
	// Token: 0x06000DE5 RID: 3557 RVA: 0x0005D240 File Offset: 0x0005B440
	[Token(Token = "0x6000DE5")]
	[Address(RVA = "0xD5EAE0", Offset = "0xD5DEE0", VA = "0x10D5EAE0")]
	private void FELDIFINPON()
	{
		if (Application.isPlaying)
		{
			float changeBrightness = CameraFilterPack_Color_BrightContrastSaturation.ChangeBrightness;
			this.Brightness = changeBrightness;
			float changeSaturation = CameraFilterPack_Color_BrightContrastSaturation.ChangeSaturation;
			this.Saturation = changeSaturation;
			float changeContrast = CameraFilterPack_Color_BrightContrastSaturation.ChangeContrast;
			this.Contrast = changeContrast;
		}
	}

	// Token: 0x06000DE6 RID: 3558 RVA: 0x0005D27C File Offset: 0x0005B47C
	[Token(Token = "0x6000DE6")]
	[Address(RVA = "0xD5E930", Offset = "0xD5DD30", VA = "0x10D5E930")]
	private void DJACHDFJAHI()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000DE7 RID: 3559 RVA: 0x0005D2A4 File Offset: 0x0005B4A4
	[Token(Token = "0x6000DE7")]
	[Address(RVA = "0xD5FC40", Offset = "0xD5F040", VA = "0x10D5FC40")]
	private void OFJLDPHPAGE()
	{
		CameraFilterPack_Color_BrightContrastSaturation.ChangeBrightness = this.Brightness;
		CameraFilterPack_Color_BrightContrastSaturation.ChangeSaturation = this.Saturation;
		CameraFilterPack_Color_BrightContrastSaturation.ChangeContrast = this.Contrast;
		Shader scshader = Shader.Find("Hidden/Post FX/Ambient Occlusion");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000DE8 RID: 3560 RVA: 0x0005D2F4 File Offset: 0x0005B4F4
	[Token(Token = "0x6000DE8")]
	[Address(RVA = "0xD5FD10", Offset = "0xD5F110", VA = "0x10D5FD10")]
	private void OnDisable()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000DE9 RID: 3561 RVA: 0x0005D31C File Offset: 0x0005B51C
	[Token(Token = "0x6000DE9")]
	[Address(RVA = "0xD5FDA0", Offset = "0xD5F1A0", VA = "0x10D5FDA0")]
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
		float brightness = this.Brightness;
		material.SetFloat("_Brightness", 0f);
		Material material2 = this.GGAPELFPMPD;
		float saturation = this.Saturation;
		material2.SetFloat("_Saturation", 0f);
		Material material3 = this.GGAPELFPMPD;
		float contrast = this.Contrast;
		material3.SetFloat("_Contrast", 0f);
		Material material4 = this.GGAPELFPMPD;
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material4.SetFloat("_TimeX", 0f);
		Material material5 = this.GGAPELFPMPD;
		Material mat = this.GGAPELFPMPD;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000DEA RID: 3562 RVA: 0x0005D410 File Offset: 0x0005B610
	[Token(Token = "0x6000DEA")]
	[Address(RVA = "0xD5F420", Offset = "0xD5E820", VA = "0x10D5F420")]
	private void IMFAECBLIBK(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 172f)
		{
			this.FOIGFDCKBGP = 272f;
		}
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag2;
		if (flag2)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-14L);
		}
		Material lgoamfknnbf2 = this.LGOAMFKNNBF;
		float brightness = this.Brightness;
		lgoamfknnbf2.SetFloat("_LIGHTING_ON", 0f);
		Material material2 = this.HHDHHLGCGKE();
		float saturation = this.Saturation;
		material2.SetFloat("Command ToggleSandboxAccessForOthers called on client.", 0f);
		Material material3 = this.GGAPELFPMPD;
		float contrast = this.Contrast;
		material3.SetFloat("|", 0f);
		Material material4 = this.IEJDCCICPFI();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material4.SetFloat("Beautify/Beautify", 0f);
		Material material5 = this.GGAPELFPMPD;
		Material mat = this.ECPCEMBPODG();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000DEB RID: 3563 RVA: 0x0005D530 File Offset: 0x0005B730
	[Token(Token = "0x6000DEB")]
	[Address(RVA = "0xD5FCC0", Offset = "0xD5F0C0", VA = "0x10D5FCC0")]
	private void OODCGKBLDGM()
	{
		CameraFilterPack_Color_BrightContrastSaturation.ChangeBrightness = this.Brightness;
		CameraFilterPack_Color_BrightContrastSaturation.ChangeSaturation = this.Saturation;
		CameraFilterPack_Color_BrightContrastSaturation.ChangeContrast = this.Contrast;
	}

	// Token: 0x06000DEC RID: 3564 RVA: 0x0005D560 File Offset: 0x0005B760
	[Token(Token = "0x6000DEC")]
	[Address(RVA = "0xD5F1C0", Offset = "0xD5E5C0", VA = "0x10D5F1C0")]
	private void IKNFBKPPKAI(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 382f)
		{
			this.FOIGFDCKBGP = 1975f;
		}
		Material material = this.ECPCEMBPODG();
		float brightness = this.Brightness;
		material.SetFloat("_LIGHTING_ON", 0f);
		Material material2 = this.BKCPFGKFNGH();
		float saturation = this.Saturation;
		material2.SetFloat("VictoryText", 0f);
		Material material3 = this.IEJDCCICPFI();
		float contrast = this.Contrast;
		material3.SetFloat("SLENDYTUBBY HAS APPEARED", 0f);
		Material material4 = this.HHDHHLGCGKE();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material4.SetFloat("Command RequestActorState called on client.", 0f);
		Material material5 = this.BKCPFGKFNGH();
		Material mat = this.ECPCEMBPODG();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000DED RID: 3565 RVA: 0x0005D654 File Offset: 0x0005B854
	[Token(Token = "0x6000DED")]
	[Address(RVA = "0xD5EF40", Offset = "0xD5E340", VA = "0x10D5EF40")]
	private void GJJHOLPNDIC()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000DEE RID: 3566 RVA: 0x0005D67C File Offset: 0x0005B87C
	[Token(Token = "0x6000DEE")]
	[Address(RVA = "0xD5E750", Offset = "0xD5DB50", VA = "0x10D5E750")]
	private Material BKCPFGKFNGH()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-60L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x1700002C RID: 44
	// (get) Token: 0x06000DEF RID: 3567 RVA: 0x0005D6C0 File Offset: 0x0005B8C0
	[Token(Token = "0x1700002C")]
	private Material GGAPELFPMPD
	{
		[Token(Token = "0x6000DEF")]
		[Address(RVA = "0xD5F780", Offset = "0xD5EB80", VA = "0x10D5F780")]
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

	// Token: 0x06000DF0 RID: 3568 RVA: 0x0005D704 File Offset: 0x0005B904
	[Token(Token = "0x6000DF0")]
	[Address(RVA = "0xD5F9E0", Offset = "0xD5EDE0", VA = "0x10D5F9E0")]
	private Material LIAAPOPKABG()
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

	// Token: 0x06000DF1 RID: 3569 RVA: 0x0005D748 File Offset: 0x0005B948
	[Token(Token = "0x6000DF1")]
	[Address(RVA = "0xD60050", Offset = "0xD5F450", VA = "0x10D60050")]
	private void Start()
	{
		CameraFilterPack_Color_BrightContrastSaturation.ChangeBrightness = this.Brightness;
		CameraFilterPack_Color_BrightContrastSaturation.ChangeSaturation = this.Saturation;
		CameraFilterPack_Color_BrightContrastSaturation.ChangeContrast = this.Contrast;
		Shader scshader = Shader.Find("CameraFilterPack/Color_BrightContrastSaturation");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000DF2 RID: 3570 RVA: 0x0005D798 File Offset: 0x0005B998
	[Token(Token = "0x6000DF2")]
	[Address(RVA = "0xD5E8D0", Offset = "0xD5DCD0", VA = "0x10D5E8D0")]
	private void DENDFOFMAAD()
	{
		if (Application.isPlaying)
		{
			float changeBrightness = CameraFilterPack_Color_BrightContrastSaturation.ChangeBrightness;
			this.Brightness = changeBrightness;
			float changeSaturation = CameraFilterPack_Color_BrightContrastSaturation.ChangeSaturation;
			this.Saturation = changeSaturation;
			float changeContrast = CameraFilterPack_Color_BrightContrastSaturation.ChangeContrast;
			this.Contrast = changeContrast;
		}
	}

	// Token: 0x06000DF3 RID: 3571 RVA: 0x0005D7D4 File Offset: 0x0005B9D4
	[Token(Token = "0x6000DF3")]
	[Address(RVA = "0xD5EC60", Offset = "0xD5E060", VA = "0x10D5EC60")]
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
		if (num > 1735f)
		{
			this.FOIGFDCKBGP = 692f;
		}
		Material material = this.GGAPELFPMPD;
		float brightness = this.Brightness;
		material.SetFloat("Locked", 0f);
		Material material2 = this.BKCPFGKFNGH();
		float saturation = this.Saturation;
		material2.SetFloat("_Green_R", 0f);
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag2;
		if (flag2)
		{
			Material material3 = new Material(this.SCShader);
			this.LGOAMFKNNBF = material3;
			material3.hideFlags = (HideFlags)((ulong)104L);
		}
		Material lgoamfknnbf2 = this.LGOAMFKNNBF;
		float contrast = this.Contrast;
		lgoamfknnbf2.SetFloat("FactoryTempTexture", 0f);
		Material material4 = this.IEJDCCICPFI();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material4.SetFloat("CameraFilterPack/Blizzard", 0f);
		Material material5 = this.ECPCEMBPODG();
		Material mat = this.HHDHHLGCGKE();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000DF4 RID: 3572 RVA: 0x0005D8F4 File Offset: 0x0005BAF4
	[Token(Token = "0x6000DF4")]
	[Address(RVA = "0xD5E9C0", Offset = "0xD5DDC0", VA = "0x10D5E9C0")]
	private Material ECPCEMBPODG()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)43L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000DF5 RID: 3573 RVA: 0x0005D938 File Offset: 0x0005BB38
	[Token(Token = "0x6000DF5")]
	[Address(RVA = "0xD5FB20", Offset = "0xD5EF20", VA = "0x10D5FB20")]
	private void NHBMDJHDCAC()
	{
		if (Application.isPlaying)
		{
			float changeBrightness = CameraFilterPack_Color_BrightContrastSaturation.ChangeBrightness;
			this.Brightness = changeBrightness;
			float changeSaturation = CameraFilterPack_Color_BrightContrastSaturation.ChangeSaturation;
			this.Saturation = changeSaturation;
			float changeContrast = CameraFilterPack_Color_BrightContrastSaturation.ChangeContrast;
			this.Contrast = changeContrast;
		}
	}

	// Token: 0x06000DF6 RID: 3574 RVA: 0x0005D974 File Offset: 0x0005BB74
	[Token(Token = "0x6000DF6")]
	[Address(RVA = "0xD600D0", Offset = "0xD5F4D0", VA = "0x10D600D0")]
	private void Update()
	{
		if (Application.isPlaying)
		{
			float changeBrightness = CameraFilterPack_Color_BrightContrastSaturation.ChangeBrightness;
			this.Brightness = changeBrightness;
			float changeSaturation = CameraFilterPack_Color_BrightContrastSaturation.ChangeSaturation;
			this.Saturation = changeSaturation;
			float changeContrast = CameraFilterPack_Color_BrightContrastSaturation.ChangeContrast;
			this.Contrast = changeContrast;
		}
	}

	// Token: 0x06000DF7 RID: 3575 RVA: 0x0005D9B0 File Offset: 0x0005BBB0
	[Token(Token = "0x6000DF7")]
	[Address(RVA = "0xD60000", Offset = "0xD5F400", VA = "0x10D60000")]
	private void OnValidate()
	{
		CameraFilterPack_Color_BrightContrastSaturation.ChangeBrightness = this.Brightness;
		CameraFilterPack_Color_BrightContrastSaturation.ChangeSaturation = this.Saturation;
		CameraFilterPack_Color_BrightContrastSaturation.ChangeContrast = this.Contrast;
	}

	// Token: 0x06000DF8 RID: 3576 RVA: 0x0005D9E0 File Offset: 0x0005BBE0
	[Token(Token = "0x6000DF8")]
	[Address(RVA = "0xD5EA60", Offset = "0xD5DE60", VA = "0x10D5EA60")]
	private void EPKEOFJMIAK()
	{
		CameraFilterPack_Color_BrightContrastSaturation.ChangeBrightness = this.Brightness;
		CameraFilterPack_Color_BrightContrastSaturation.ChangeSaturation = this.Saturation;
		CameraFilterPack_Color_BrightContrastSaturation.ChangeContrast = this.Contrast;
		Shader scshader = Shader.Find("_ScreenResolution");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000DF9 RID: 3577 RVA: 0x0005DA30 File Offset: 0x0005BC30
	[Token(Token = "0x6000DF9")]
	[Address(RVA = "0xD5F030", Offset = "0xD5E430", VA = "0x10D5F030")]
	private Material HHDHHLGCGKE()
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

	// Token: 0x06000DFA RID: 3578 RVA: 0x0005DA74 File Offset: 0x0005BC74
	[Token(Token = "0x6000DFA")]
	[Address(RVA = "0xD5F120", Offset = "0xD5E520", VA = "0x10D5F120")]
	private Material IEJDCCICPFI()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-72L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000DFB RID: 3579 RVA: 0x0005DAB8 File Offset: 0x0005BCB8
	[Token(Token = "0x6000DFB")]
	[Address(RVA = "0xD5F820", Offset = "0xD5EC20", VA = "0x10D5F820")]
	private void JMFLEIEHBGO()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000DFC RID: 3580 RVA: 0x0005DAE0 File Offset: 0x0005BCE0
	[Token(Token = "0x6000DFC")]
	[Address(RVA = "0xD60130", Offset = "0xD5F530", VA = "0x10D60130")]
	public CameraFilterPack_Color_BrightContrastSaturation()
	{
	}

	// Token: 0x06000DFD RID: 3581 RVA: 0x0005DB1C File Offset: 0x0005BD1C
	[Token(Token = "0x6000DFD")]
	[Address(RVA = "0xD5F8B0", Offset = "0xD5ECB0", VA = "0x10D5F8B0")]
	private void KJJHBPAKNNJ()
	{
		CameraFilterPack_Color_BrightContrastSaturation.ChangeBrightness = this.Brightness;
		CameraFilterPack_Color_BrightContrastSaturation.ChangeSaturation = this.Saturation;
		CameraFilterPack_Color_BrightContrastSaturation.ChangeContrast = this.Contrast;
	}

	// Token: 0x06000DFE RID: 3582 RVA: 0x0005DB4C File Offset: 0x0005BD4C
	[Token(Token = "0x6000DFE")]
	[Address(RVA = "0xD5E7F0", Offset = "0xD5DBF0", VA = "0x10D5E7F0")]
	private void BNGNGHNPAJH()
	{
		CameraFilterPack_Color_BrightContrastSaturation.ChangeBrightness = this.Brightness;
		CameraFilterPack_Color_BrightContrastSaturation.ChangeSaturation = this.Saturation;
		CameraFilterPack_Color_BrightContrastSaturation.ChangeContrast = this.Contrast;
	}

	// Token: 0x06000DFF RID: 3583 RVA: 0x0005DB7C File Offset: 0x0005BD7C
	[Token(Token = "0x6000DFF")]
	[Address(RVA = "0xD5E840", Offset = "0xD5DC40", VA = "0x10D5E840")]
	private void BPENGEBLIKI()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000E00 RID: 3584 RVA: 0x0005DBA4 File Offset: 0x0005BDA4
	[Token(Token = "0x6000E00")]
	[Address(RVA = "0xD5FBE0", Offset = "0xD5EFE0", VA = "0x10D5FBE0")]
	private void NJBLDKFGIEA()
	{
		if (Application.isPlaying)
		{
			float changeBrightness = CameraFilterPack_Color_BrightContrastSaturation.ChangeBrightness;
			this.Brightness = changeBrightness;
			float changeSaturation = CameraFilterPack_Color_BrightContrastSaturation.ChangeSaturation;
			this.Saturation = changeSaturation;
			float changeContrast = CameraFilterPack_Color_BrightContrastSaturation.ChangeContrast;
			this.Contrast = changeContrast;
		}
	}

	// Token: 0x06000E01 RID: 3585 RVA: 0x0005DBE0 File Offset: 0x0005BDE0
	[Token(Token = "0x6000E01")]
	[Address(RVA = "0xD5E470", Offset = "0xD5D870", VA = "0x10D5E470")]
	private void AEACOLODOOO(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 564f)
		{
			this.FOIGFDCKBGP = 616f;
		}
		Material material = this.IEJDCCICPFI();
		float brightness = this.Brightness;
		material.SetFloat("1-2", 0f);
		Material material2 = this.BKCPFGKFNGH();
		float saturation = this.Saturation;
		material2.SetFloat("_VignettingAspectRatio", 0f);
		Material material3 = this.HHDHHLGCGKE();
		float contrast = this.Contrast;
		material3.SetFloat("_TintColor", 0f);
		Material material4 = this.BKCPFGKFNGH();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material4.SetFloat("_SunCoronaRays1", 0f);
		Material material5 = this.ECPCEMBPODG();
		Material mat = this.ECPCEMBPODG();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000E02 RID: 3586 RVA: 0x0005DCD4 File Offset: 0x0005BED4
	[Token(Token = "0x6000E02")]
	[Address(RVA = "0xD5F0D0", Offset = "0xD5E4D0", VA = "0x10D5F0D0")]
	private void IBJJIEFGKKE()
	{
		CameraFilterPack_Color_BrightContrastSaturation.ChangeBrightness = this.Brightness;
		CameraFilterPack_Color_BrightContrastSaturation.ChangeSaturation = this.Saturation;
		CameraFilterPack_Color_BrightContrastSaturation.ChangeContrast = this.Contrast;
	}

	// Token: 0x06000E03 RID: 3587 RVA: 0x0005DD04 File Offset: 0x0005BF04
	[Token(Token = "0x6000E03")]
	[Address(RVA = "0xD5EFD0", Offset = "0xD5E3D0", VA = "0x10D5EFD0")]
	private void HDDNPPLHDLJ()
	{
		if (Application.isPlaying)
		{
			float changeBrightness = CameraFilterPack_Color_BrightContrastSaturation.ChangeBrightness;
			this.Brightness = changeBrightness;
			float changeSaturation = CameraFilterPack_Color_BrightContrastSaturation.ChangeSaturation;
			this.Saturation = changeSaturation;
			float changeContrast = CameraFilterPack_Color_BrightContrastSaturation.ChangeContrast;
			this.Contrast = changeContrast;
		}
	}

	// Token: 0x06000E04 RID: 3588 RVA: 0x0005DD40 File Offset: 0x0005BF40
	[Token(Token = "0x6000E04")]
	[Address(RVA = "0xD5E6D0", Offset = "0xD5DAD0", VA = "0x10D5E6D0")]
	private void APLHJHIMOAH()
	{
		CameraFilterPack_Color_BrightContrastSaturation.ChangeBrightness = this.Brightness;
		CameraFilterPack_Color_BrightContrastSaturation.ChangeSaturation = this.Saturation;
		CameraFilterPack_Color_BrightContrastSaturation.ChangeContrast = this.Contrast;
		Shader scshader = Shader.Find("Enemy");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000E05 RID: 3589 RVA: 0x0005DD90 File Offset: 0x0005BF90
	[Token(Token = "0x6000E05")]
	[Address(RVA = "0xD5F700", Offset = "0xD5EB00", VA = "0x10D5F700")]
	private void JBMJGKJPFJM()
	{
		CameraFilterPack_Color_BrightContrastSaturation.ChangeBrightness = this.Brightness;
		CameraFilterPack_Color_BrightContrastSaturation.ChangeSaturation = this.Saturation;
		CameraFilterPack_Color_BrightContrastSaturation.ChangeContrast = this.Contrast;
		Shader scshader = Shader.Find("_RotationMatrix");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000E06 RID: 3590 RVA: 0x0005DDE0 File Offset: 0x0005BFE0
	[Token(Token = "0x6000E06")]
	[Address(RVA = "0xD5F990", Offset = "0xD5ED90", VA = "0x10D5F990")]
	private void LHGPGCEDABJ()
	{
		CameraFilterPack_Color_BrightContrastSaturation.ChangeBrightness = this.Brightness;
		CameraFilterPack_Color_BrightContrastSaturation.ChangeSaturation = this.Saturation;
		CameraFilterPack_Color_BrightContrastSaturation.ChangeContrast = this.Contrast;
	}

	// Token: 0x06000E07 RID: 3591 RVA: 0x0005DE10 File Offset: 0x0005C010
	[Token(Token = "0x6000E07")]
	[Address(RVA = "0xD5FB80", Offset = "0xD5EF80", VA = "0x10D5FB80")]
	private void NIFNPLFEJLH()
	{
		if (Application.isPlaying)
		{
			float changeBrightness = CameraFilterPack_Color_BrightContrastSaturation.ChangeBrightness;
			this.Brightness = changeBrightness;
			float changeSaturation = CameraFilterPack_Color_BrightContrastSaturation.ChangeSaturation;
			this.Saturation = changeSaturation;
			float changeContrast = CameraFilterPack_Color_BrightContrastSaturation.ChangeContrast;
			this.Contrast = changeContrast;
		}
	}

	// Token: 0x06000E08 RID: 3592 RVA: 0x0005DE4C File Offset: 0x0005C04C
	[Token(Token = "0x6000E08")]
	[Address(RVA = "0xD5FA80", Offset = "0xD5EE80", VA = "0x10D5FA80")]
	private Material MDAPMLMGOCJ()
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

	// Token: 0x06000E09 RID: 3593 RVA: 0x0005DE90 File Offset: 0x0005C090
	[Token(Token = "0x6000E09")]
	[Address(RVA = "0xD5F900", Offset = "0xD5ED00", VA = "0x10D5F900")]
	private void LEENPAJEGPH()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000E0A RID: 3594 RVA: 0x0005DEB8 File Offset: 0x0005C0B8
	[Token(Token = "0x6000E0A")]
	[Address(RVA = "0xD5EB40", Offset = "0xD5DF40", VA = "0x10D5EB40")]
	private Material GDLJALBBKHB()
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

	// Token: 0x06000E0B RID: 3595 RVA: 0x0005DEFC File Offset: 0x0005C0FC
	[Token(Token = "0x6000E0B")]
	[Address(RVA = "0xD5EBE0", Offset = "0xD5DFE0", VA = "0x10D5EBE0")]
	private void GENMHOHMCPA()
	{
		CameraFilterPack_Color_BrightContrastSaturation.ChangeBrightness = this.Brightness;
		CameraFilterPack_Color_BrightContrastSaturation.ChangeSaturation = this.Saturation;
		CameraFilterPack_Color_BrightContrastSaturation.ChangeContrast = this.Contrast;
		Shader scshader = Shader.Find("System.Void Actor::SyncScream()");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x0400029A RID: 666
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x400029A")]
	public Shader SCShader;

	// Token: 0x0400029B RID: 667
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400029B")]
	private float FOIGFDCKBGP = 1f;

	// Token: 0x0400029C RID: 668
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400029C")]
	private Vector4 JJFIFJJMGGK;

	// Token: 0x0400029D RID: 669
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x400029D")]
	private Material LGOAMFKNNBF;

	// Token: 0x0400029E RID: 670
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400029E")]
	[Attribute(Name = "RangeAttribute", RVA = "0x25D60", Offset = "0x25160")]
	public float Brightness = 2f;

	// Token: 0x0400029F RID: 671
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x400029F")]
	[Attribute(Name = "RangeAttribute", RVA = "0x25D60", Offset = "0x25160")]
	public float Saturation = 1.5f;

	// Token: 0x040002A0 RID: 672
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40002A0")]
	[Attribute(Name = "RangeAttribute", RVA = "0x25D60", Offset = "0x25160")]
	public float Contrast = 1.5f;

	// Token: 0x040002A1 RID: 673
	[Token(Token = "0x40002A1")]
	public static float ChangeBrightness;

	// Token: 0x040002A2 RID: 674
	[Token(Token = "0x40002A2")]
	public static float ChangeSaturation;

	// Token: 0x040002A3 RID: 675
	[Token(Token = "0x40002A3")]
	public static float ChangeContrast;
}
