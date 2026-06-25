using System;
using Cpp2IlInjected;
using Mono;
using UnityEngine;

// Token: 0x02000061 RID: 97
[Token(Token = "0x2000061")]
[ExecuteInEditMode]
[Attribute(Name = "AddComponentMenu", RVA = "0x268E0", Offset = "0x25CE0")]
public class CameraFilterPack_Drawing_EnhancedComics : MonoBehaviour
{
	// Token: 0x06001013 RID: 4115 RVA: 0x0006790C File Offset: 0x00065B0C
	[Token(Token = "0x6001013")]
	[Address(RVA = "0xEED360", Offset = "0xEEC760", VA = "0x10EED360")]
	private void PDPEGBKPMOB()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_EnhancedComics.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x06001014 RID: 4116 RVA: 0x00067930 File Offset: 0x00065B30
	[Token(Token = "0x6001014")]
	[Address(RVA = "0xEECA40", Offset = "0xEEBE40", VA = "0x10EECA40")]
	private void MGHKOGAMGGL()
	{
		CameraFilterPack_Drawing_EnhancedComics.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("Idle");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06001015 RID: 4117 RVA: 0x0006796C File Offset: 0x00065B6C
	[Token(Token = "0x6001015")]
	[Address(RVA = "0xEECDB0", Offset = "0xEEC1B0", VA = "0x10EECDB0")]
	private void NDCKKKFDBOH()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_EnhancedComics.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x06001016 RID: 4118 RVA: 0x00067990 File Offset: 0x00065B90
	[Token(Token = "0x6001016")]
	[Address(RVA = "0xEEBF00", Offset = "0xEEB300", VA = "0x10EEBF00")]
	private Material IEBBKMIJBOA()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-91L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001017 RID: 4119 RVA: 0x000679D4 File Offset: 0x00065BD4
	[Token(Token = "0x6001017")]
	[Address(RVA = "0xEEBD80", Offset = "0xEEB180", VA = "0x10EEBD80")]
	private Material EFCLGAGNGOH()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)19L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001018 RID: 4120 RVA: 0x00067A18 File Offset: 0x00065C18
	[Token(Token = "0x6001018")]
	[Address(RVA = "0xEEBA70", Offset = "0xEEAE70", VA = "0x10EEBA70")]
	private Material DECPOPMJJPF()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)34L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001019 RID: 4121 RVA: 0x00067A5C File Offset: 0x00065C5C
	[Token(Token = "0x6001019")]
	[Address(RVA = "0xEEC470", Offset = "0xEEB870", VA = "0x10EEC470")]
	private void JNCMMINFHPD()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_EnhancedComics.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x0600101A RID: 4122 RVA: 0x00067A80 File Offset: 0x00065C80
	[Token(Token = "0x600101A")]
	[Address(RVA = "0xEEBFA0", Offset = "0xEEB3A0", VA = "0x10EEBFA0")]
	private void IKHEMDFOIHB()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_EnhancedComics.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x0600101B RID: 4123 RVA: 0x00067AA4 File Offset: 0x00065CA4
	[Token(Token = "0x600101B")]
	[Address(RVA = "0xEED4B0", Offset = "0xEEC8B0", VA = "0x10EED4B0")]
	public CameraFilterPack_Drawing_EnhancedComics()
	{
		int num = 0;
		this.FOIGFDCKBGP = 1f;
		this.DotSize = 0.15f;
		this._ColorR = 0.9f;
		this._ColorG = 0.4f;
		this._ColorB = 0.4f;
		this._Blood = 0.5f;
		this._SmoothStart = 0.02f;
		this._SmoothEnd = 0.1f;
		int colorRGB = num;
		this.ColorRGB = colorRGB;
	}

	// Token: 0x0600101C RID: 4124 RVA: 0x00067B18 File Offset: 0x00065D18
	[Token(Token = "0x600101C")]
	[Address(RVA = "0xEECE60", Offset = "0xEEC260", VA = "0x10EECE60")]
	private Material NODJJKKGIKG()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-37L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x0600101D RID: 4125 RVA: 0x00067B5C File Offset: 0x00065D5C
	[Token(Token = "0x600101D")]
	[Address(RVA = "0xEEC000", Offset = "0xEEB400", VA = "0x10EEC000")]
	private void ILPGCIGJFCD()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_EnhancedComics.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x0600101E RID: 4126 RVA: 0x00067B80 File Offset: 0x00065D80
	[Token(Token = "0x600101E")]
	[Address(RVA = "0xEECF50", Offset = "0xEEC350", VA = "0x10EECF50")]
	private void OnDisable()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600101F RID: 4127 RVA: 0x00067BA8 File Offset: 0x00065DA8
	[Token(Token = "0x600101F")]
	[Address(RVA = "0xEED400", Offset = "0xEEC800", VA = "0x10EED400")]
	private void Start()
	{
		CameraFilterPack_Drawing_EnhancedComics.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("CameraFilterPack/Drawing_EnhancedComics");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x17000033 RID: 51
	// (get) Token: 0x06001020 RID: 4128 RVA: 0x00067BE4 File Offset: 0x00065DE4
	[Token(Token = "0x17000033")]
	private Material GGAPELFPMPD
	{
		[Token(Token = "0x6001020")]
		[Address(RVA = "0xEEC3D0", Offset = "0xEEB7D0", VA = "0x10EEC3D0")]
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

	// Token: 0x06001021 RID: 4129 RVA: 0x00067C28 File Offset: 0x00065E28
	[Token(Token = "0x6001021")]
	[Address(RVA = "0xEECFF0", Offset = "0xEEC3F0", VA = "0x10EECFF0")]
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
		float dotSize = this.DotSize;
		material2.SetFloat("_DotSize", 0f);
		Material material3 = this.GGAPELFPMPD;
		float colorR = this._ColorR;
		material3.SetFloat("_ColorR", 0f);
		Material material4 = this.GGAPELFPMPD;
		float colorG = this._ColorG;
		material4.SetFloat("_ColorG", 0f);
		Material material5 = this.GGAPELFPMPD;
		float colorB = this._ColorB;
		material5.SetFloat("_ColorB", 0f);
		Material material6 = this.GGAPELFPMPD;
		float blood = this._Blood;
		material6.SetFloat("_Blood", 0f);
		Color value;
		this.GGAPELFPMPD.SetColor("_ColorRGB", value);
		Material material7 = this.GGAPELFPMPD;
		float smoothStart = this._SmoothStart;
		material7.SetFloat("_SmoothStart", 0f);
		Material material8 = this.GGAPELFPMPD;
		float smoothEnd = this._SmoothEnd;
		material8.SetFloat("_SmoothEnd", 0f);
		Material mat = this.GGAPELFPMPD;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001022 RID: 4130 RVA: 0x00067DA4 File Offset: 0x00065FA4
	[Token(Token = "0x6001022")]
	[Address(RVA = "0xEEC510", Offset = "0xEEB910", VA = "0x10EEC510")]
	private void KAPHLOMIHFN()
	{
		CameraFilterPack_Drawing_EnhancedComics.ChangeDotSize = this.DotSize;
	}

	// Token: 0x06001023 RID: 4131 RVA: 0x00067DBC File Offset: 0x00065FBC
	[Token(Token = "0x6001023")]
	[Address(RVA = "0xEEB280", Offset = "0xEEA680", VA = "0x10EEB280")]
	private Material BKCPFGKFNGH()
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

	// Token: 0x06001024 RID: 4132 RVA: 0x00067E00 File Offset: 0x00066000
	[Token(Token = "0x6001024")]
	[Address(RVA = "0xEEBEB0", Offset = "0xEEB2B0", VA = "0x10EEBEB0")]
	private void HDDNPPLHDLJ()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_EnhancedComics.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x06001025 RID: 4133 RVA: 0x00067E24 File Offset: 0x00066024
	[Token(Token = "0x6001025")]
	[Address(RVA = "0xEEBC40", Offset = "0xEEB040", VA = "0x10EEBC40")]
	private Material DLOBBBPOLIP()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)113L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001026 RID: 4134 RVA: 0x00067E68 File Offset: 0x00066068
	[Token(Token = "0x6001026")]
	[Address(RVA = "0xEEB450", Offset = "0xEEA850", VA = "0x10EEB450")]
	private void CMDFKNAJFFM()
	{
		CameraFilterPack_Drawing_EnhancedComics.ChangeDotSize = this.DotSize;
	}

	// Token: 0x06001027 RID: 4135 RVA: 0x00067E80 File Offset: 0x00066080
	[Token(Token = "0x6001027")]
	[Address(RVA = "0xEECF00", Offset = "0xEEC300", VA = "0x10EECF00")]
	private void OFMDKHEGBJG()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_EnhancedComics.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x06001028 RID: 4136 RVA: 0x00067EA4 File Offset: 0x000660A4
	[Token(Token = "0x6001028")]
	[Address(RVA = "0xEECE00", Offset = "0xEEC200", VA = "0x10EECE00")]
	private void NMFOCNCNFPA()
	{
		CameraFilterPack_Drawing_EnhancedComics.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("l");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001029 RID: 4137 RVA: 0x00067EE0 File Offset: 0x000660E0
	[Token(Token = "0x6001029")]
	[Address(RVA = "0xEEBCE0", Offset = "0xEEB0E0", VA = "0x10EEBCE0")]
	private Material ECPCEMBPODG()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-50L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x0600102A RID: 4138 RVA: 0x00067F24 File Offset: 0x00066124
	[Token(Token = "0x600102A")]
	[Address(RVA = "0xEEC900", Offset = "0xEEBD00", VA = "0x10EEC900")]
	private Material MDAPMLMGOCJ()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)23L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x0600102B RID: 4139 RVA: 0x00067F68 File Offset: 0x00066168
	[Token(Token = "0x600102B")]
	[Address(RVA = "0xEEC380", Offset = "0xEEB780", VA = "0x10EEC380")]
	private void JBDOGIJHDLI()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_EnhancedComics.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x0600102C RID: 4140 RVA: 0x00067F8C File Offset: 0x0006618C
	[Token(Token = "0x600102C")]
	[Address(RVA = "0xEEB220", Offset = "0xEEA620", VA = "0x10EEB220")]
	private void BEJOBANBGGO()
	{
		CameraFilterPack_Drawing_EnhancedComics.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("Prefab Name: ");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x0600102D RID: 4141 RVA: 0x00067FC8 File Offset: 0x000661C8
	[Token(Token = "0x600102D")]
	[Address(RVA = "0xEEC670", Offset = "0xEEBA70", VA = "0x10EEC670")]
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
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 944f)
		{
			this.FOIGFDCKBGP = 406f;
		}
		Material material = this.PDDBBFBENID();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("System.Void Actor::SetTeamID(System.Int32)", 0f);
		Material material2 = this.BKCPFGKFNGH();
		float dotSize = this.DotSize;
		material2.SetFloat("_AO_IntensityTmp", 0f);
		Material material3 = this.BKCPFGKFNGH();
		float colorR = this._ColorR;
		material3.SetFloat("_ReflectionTex", 0f);
		Material material4 = this.CGAKEEBPJJM();
		float colorG = this._ColorG;
		material4.SetFloat("PlayerName", 0f);
		Material material5 = this.DLOBBBPOLIP();
		float colorB = this._ColorB;
		material5.SetFloat("shadowDistance", 0f);
		Material material6 = this.EFCLGAGNGOH();
		float blood = this._Blood;
		material6.SetFloat("Possessed School", 0f);
		Color value;
		this.GGAPELFPMPD.SetColor("_NORMAL_MAP_ON", value);
		Material material7 = this.NODJJKKGIKG();
		float smoothStart = this._SmoothStart;
		material7.SetFloat("PlayerName", 0f);
		Material material8 = this.GGAPELFPMPD;
		float smoothEnd = this._SmoothEnd;
		material8.SetFloat("Custard", 0f);
		Material mat = this.EFCLGAGNGOH();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600102E RID: 4142 RVA: 0x00068144 File Offset: 0x00066344
	[Token(Token = "0x600102E")]
	[Address(RVA = "0xEEC620", Offset = "0xEEBA20", VA = "0x10EEC620")]
	private void LNELGMMGGKB()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_EnhancedComics.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x0600102F RID: 4143 RVA: 0x00068168 File Offset: 0x00066368
	[Token(Token = "0x600102F")]
	[Address(RVA = "0xEEBBB0", Offset = "0xEEAFB0", VA = "0x10EEBBB0")]
	private void DJACHDFJAHI()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001030 RID: 4144 RVA: 0x00068190 File Offset: 0x00066390
	[Token(Token = "0x6001030")]
	[Address(RVA = "0xEEC550", Offset = "0xEEB950", VA = "0x10EEC550")]
	private void KDJPODCNLBD()
	{
		CameraFilterPack_Drawing_EnhancedComics.ChangeDotSize = this.DotSize;
	}

	// Token: 0x06001031 RID: 4145 RVA: 0x000681A8 File Offset: 0x000663A8
	[Token(Token = "0x6001031")]
	[Address(RVA = "0xEEB1D0", Offset = "0xEEA5D0", VA = "0x10EEB1D0")]
	private void AIHKILKOHCM()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_EnhancedComics.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x06001032 RID: 4146 RVA: 0x000681CC File Offset: 0x000663CC
	[Token(Token = "0x6001032")]
	[Address(RVA = "0xEEBB10", Offset = "0xEEAF10", VA = "0x10EEBB10")]
	private Material DEEJKIJDGHN()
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

	// Token: 0x06001033 RID: 4147 RVA: 0x00068210 File Offset: 0x00066410
	[Token(Token = "0x6001033")]
	[Address(RVA = "0xEEC9A0", Offset = "0xEEBDA0", VA = "0x10EEC9A0")]
	private void MDHIEEKHMIK()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_EnhancedComics.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x06001034 RID: 4148 RVA: 0x00068234 File Offset: 0x00066434
	[Token(Token = "0x6001034")]
	[Address(RVA = "0xEECAA0", Offset = "0xEEBEA0", VA = "0x10EECAA0")]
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
		if (num > 1264f)
		{
			this.FOIGFDCKBGP = 951f;
		}
		Material material = this.CGAKEEBPJJM();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_Vignette", 0f);
		Material material2 = this.CGAKEEBPJJM();
		float dotSize = this.DotSize;
		material2.SetFloat("IsStrafing", 0f);
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag2;
		if (flag2)
		{
			Material material3 = new Material(this.SCShader);
			this.LGOAMFKNNBF = material3;
			material3.hideFlags = (HideFlags)((ulong)18L);
		}
		Material lgoamfknnbf2 = this.LGOAMFKNNBF;
		float colorR = this._ColorR;
		lgoamfknnbf2.SetFloat("Mechanics", 0f);
		Material material4 = this.MDAPMLMGOCJ();
		float colorG = this._ColorG;
		material4.SetFloat("CameraFilterPack/Oculus_NightVision1", 0f);
		Material material5 = this.DLOBBBPOLIP();
		float colorB = this._ColorB;
		material5.SetFloat("_ReflectionRefraction", 0f);
		Material material6 = this.IPKCKDGLNBJ();
		float blood = this._Blood;
		material6.SetFloat("Custard", 0f);
		Color value;
		this.PDDBBFBENID().SetColor("", value);
		Material material7 = this.ECPCEMBPODG();
		float smoothStart = this._SmoothStart;
		material7.SetFloat("_UseIntersectionFoam", 0f);
		Material material8 = this.CGAKEEBPJJM();
		float smoothEnd = this._SmoothEnd;
		material8.SetFloat("Refreshed server list!", 0f);
		Material mat = this.IPKCKDGLNBJ();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001035 RID: 4149 RVA: 0x000683DC File Offset: 0x000665DC
	[Token(Token = "0x6001035")]
	[Address(RVA = "0xEED2C0", Offset = "0xEEC6C0", VA = "0x10EED2C0")]
	private Material PDDBBFBENID()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-41L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001036 RID: 4150 RVA: 0x00068420 File Offset: 0x00066620
	[Token(Token = "0x6001036")]
	[Address(RVA = "0xEEC9F0", Offset = "0xEEBDF0", VA = "0x10EEC9F0")]
	private void MFBBDHKJPIP()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_EnhancedComics.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x06001037 RID: 4151 RVA: 0x00068444 File Offset: 0x00066644
	[Token(Token = "0x6001037")]
	[Address(RVA = "0xEEB320", Offset = "0xEEA720", VA = "0x10EEB320")]
	private void BPENGEBLIKI()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001038 RID: 4152 RVA: 0x0006846C File Offset: 0x0006666C
	[Token(Token = "0x6001038")]
	[Address(RVA = "0xEEB7A0", Offset = "0xEEABA0", VA = "0x10EEB7A0")]
	private void COMFEIHJONN()
	{
		CameraFilterPack_Drawing_EnhancedComics.ChangeDotSize = this.DotSize;
	}

	// Token: 0x06001039 RID: 4153 RVA: 0x00068484 File Offset: 0x00066684
	[Token(Token = "0x6001039")]
	[Address(RVA = "0xEEC590", Offset = "0xEEB990", VA = "0x10EEC590")]
	private void LEENPAJEGPH()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600103A RID: 4154 RVA: 0x000684AC File Offset: 0x000666AC
	[Token(Token = "0x600103A")]
	[Address(RVA = "0xEEBE20", Offset = "0xEEB220", VA = "0x10EEBE20")]
	private void GJJHOLPNDIC()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600103B RID: 4155 RVA: 0x000684D4 File Offset: 0x000666D4
	[Token(Token = "0x600103B")]
	[Address(RVA = "0xEEC050", Offset = "0xEEB450", VA = "0x10EEC050")]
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
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 246f)
		{
			this.FOIGFDCKBGP = 176f;
		}
		Material material = this.IPKCKDGLNBJ();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("System.Void PlayerData::SendActorObject(Mirror.NetworkConnection,Mirror.NetworkIdentity,System.String,System.Boolean)", 0f);
		Material material2 = this.EFCLGAGNGOH();
		float dotSize = this.DotSize;
		material2.SetFloat("|", 0f);
		Material material3 = this.IPKCKDGLNBJ();
		float colorR = this._ColorR;
		material3.SetFloat("e", 0f);
		Material material4 = this.NODJJKKGIKG();
		float colorG = this._ColorG;
		material4.SetFloat("Color Grading Log LUT", 0f);
		Material material5 = this.MDAPMLMGOCJ();
		float colorB = this._ColorB;
		material5.SetFloat("FurColorG", 0f);
		Material material6 = this.GGAPELFPMPD;
		float blood = this._Blood;
		material6.SetFloat("HAT", 0f);
		Color value;
		this.CGAKEEBPJJM().SetColor("_WaterColor", value);
		Material material7 = this.PDDBBFBENID();
		float smoothStart = this._SmoothStart;
		material7.SetFloat("Menu", 0f);
		Material material8 = this.NODJJKKGIKG();
		float smoothEnd = this._SmoothEnd;
		material8.SetFloat("FOG_OFF", 0f);
		Material mat = this.ECPCEMBPODG();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600103C RID: 4156 RVA: 0x00068650 File Offset: 0x00066850
	[Token(Token = "0x600103C")]
	[Address(RVA = "0xEED280", Offset = "0xEEC680", VA = "0x10EED280")]
	private void OnValidate()
	{
		CameraFilterPack_Drawing_EnhancedComics.ChangeDotSize = this.DotSize;
	}

	// Token: 0x0600103D RID: 4157 RVA: 0x00068668 File Offset: 0x00066868
	[Token(Token = "0x600103D")]
	[Address(RVA = "0xEEB490", Offset = "0xEEA890", VA = "0x10EEB490")]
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
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 1881f)
		{
			this.FOIGFDCKBGP = 1591f;
		}
		Material material = this.NODJJKKGIKG();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_Green_R", 0f);
		Material material2 = this.DECPOPMJJPF();
		float dotSize = this.DotSize;
		material2.SetFloat("Connecting", 0f);
		Material material3 = this.ECPCEMBPODG();
		float colorR = this._ColorR;
		material3.SetFloat("BEAUTIFY_FRAME", 0f);
		Material material4 = this.MDAPMLMGOCJ();
		float colorG = this._ColorG;
		material4.SetFloat("_Value4", 0f);
		Material material5 = this.NODJJKKGIKG();
		float colorB = this._ColorB;
		material5.SetFloat("Command SpawnSandboxAI called on client.", 0f);
		Material material6 = this.CGAKEEBPJJM();
		float blood = this._Blood;
		material6.SetFloat("_ColorRGB", 0f);
		Color value;
		this.DLOBBBPOLIP().SetColor("Menu", value);
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag2;
		if (flag2)
		{
			Material material7 = new Material(this.SCShader);
			this.LGOAMFKNNBF = material7;
			material7.hideFlags = (HideFlags)((ulong)-91L);
		}
		Material lgoamfknnbf2 = this.LGOAMFKNNBF;
		float smoothStart = this._SmoothStart;
		lgoamfknnbf2.SetFloat("Mechanics", 0f);
		Material material8 = this.NODJJKKGIKG();
		float smoothEnd = this._SmoothEnd;
		material8.SetFloat("FurColorR", 0f);
		Material mat = this.CGAKEEBPJJM();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600103E RID: 4158 RVA: 0x00068810 File Offset: 0x00066A10
	[Token(Token = "0x600103E")]
	[Address(RVA = "0xEED3B0", Offset = "0xEEC7B0", VA = "0x10EED3B0")]
	private void PLMPGOFEIKD()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_EnhancedComics.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x0600103F RID: 4159 RVA: 0x00068834 File Offset: 0x00066A34
	[Token(Token = "0x600103F")]
	[Address(RVA = "0xEEC4C0", Offset = "0xEEB8C0", VA = "0x10EEC4C0")]
	private void JPLGADAFKMO()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_EnhancedComics.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x06001040 RID: 4160 RVA: 0x00068858 File Offset: 0x00066A58
	[Token(Token = "0x6001040")]
	[Address(RVA = "0xEEB3B0", Offset = "0xEEA7B0", VA = "0x10EEB3B0")]
	private Material CGAKEEBPJJM()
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

	// Token: 0x06001041 RID: 4161 RVA: 0x0006889C File Offset: 0x00066A9C
	[Token(Token = "0x6001041")]
	[Address(RVA = "0xEEC2E0", Offset = "0xEEB6E0", VA = "0x10EEC2E0")]
	private Material IPKCKDGLNBJ()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-53L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001042 RID: 4162 RVA: 0x000688E0 File Offset: 0x00066AE0
	[Token(Token = "0x6001042")]
	[Address(RVA = "0xEEB7E0", Offset = "0xEEABE0", VA = "0x10EEB7E0")]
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
		if (num > 704f)
		{
			this.FOIGFDCKBGP = 860f;
		}
		Material material = this.PDDBBFBENID();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Player", 0f);
		Material material2 = this.DECPOPMJJPF();
		float dotSize = this.DotSize;
		material2.SetFloat("_LIGHTING_ON", 0f);
		Material material3 = this.PDDBBFBENID();
		float colorR = this._ColorR;
		material3.SetFloat("_Source", 0f);
		Material material4 = this.CGAKEEBPJJM();
		float colorG = this._ColorG;
		material4.SetFloat("Mechanics", 0f);
		Material material5 = this.CGAKEEBPJJM();
		float colorB = this._ColorB;
		material5.SetFloat("AO 1 - ComputeOcclusion", 0f);
		Material material6 = this.PDDBBFBENID();
		float blood = this._Blood;
		material6.SetFloat("FactoryTempTexture", 0f);
		Color value;
		this.IPKCKDGLNBJ().SetColor("_LIGHTING_ON", value);
		Material material7 = this.CGAKEEBPJJM();
		float smoothStart = this._SmoothStart;
		material7.SetFloat("SWS_OpacityMask", 0f);
		Material material8 = this.EFCLGAGNGOH();
		float smoothEnd = this._SmoothEnd;
		material8.SetFloat("_SunGhosts3", 0f);
		Material mat = this.IPKCKDGLNBJ();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001043 RID: 4163 RVA: 0x00068A5C File Offset: 0x00066C5C
	[Token(Token = "0x6001043")]
	[Address(RVA = "0xEED460", Offset = "0xEEC860", VA = "0x10EED460")]
	private void Update()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_EnhancedComics.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x040002E8 RID: 744
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x40002E8")]
	public Shader SCShader;

	// Token: 0x040002E9 RID: 745
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40002E9")]
	private float FOIGFDCKBGP;

	// Token: 0x040002EA RID: 746
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40002EA")]
	private Material LGOAMFKNNBF;

	// Token: 0x040002EB RID: 747
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40002EB")]
	[Attribute(Name = "RangeAttribute", RVA = "0x25E60", Offset = "0x25260")]
	public float DotSize;

	// Token: 0x040002EC RID: 748
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40002EC")]
	[Attribute(Name = "RangeAttribute", RVA = "0x25E60", Offset = "0x25260")]
	public float _ColorR;

	// Token: 0x040002ED RID: 749
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40002ED")]
	[Attribute(Name = "RangeAttribute", RVA = "0x25E60", Offset = "0x25260")]
	public float _ColorG;

	// Token: 0x040002EE RID: 750
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40002EE")]
	[Attribute(Name = "RangeAttribute", RVA = "0x25E60", Offset = "0x25260")]
	public float _ColorB;

	// Token: 0x040002EF RID: 751
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40002EF")]
	[Attribute(Name = "RangeAttribute", RVA = "0x25E60", Offset = "0x25260")]
	public float _Blood;

	// Token: 0x040002F0 RID: 752
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x40002F0")]
	[Attribute(Name = "RangeAttribute", RVA = "0x25E60", Offset = "0x25260")]
	public float _SmoothStart;

	// Token: 0x040002F1 RID: 753
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40002F1")]
	[Attribute(Name = "RangeAttribute", RVA = "0x25E60", Offset = "0x25260")]
	public float _SmoothEnd;

	// Token: 0x040002F2 RID: 754
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x40002F2")]
	public Color ColorRGB;

	// Token: 0x040002F3 RID: 755
	[Token(Token = "0x40002F3")]
	public static float ChangeDotSize;
}
