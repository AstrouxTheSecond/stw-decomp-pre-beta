using System;
using Cpp2IlInjected;
using Mono;
using UnityEngine;

// Token: 0x02000060 RID: 96
[Token(Token = "0x2000060")]
[ExecuteInEditMode]
[Attribute(Name = "AddComponentMenu", RVA = "0x267C0", Offset = "0x25BC0")]
public class CameraFilterPack_Drawing_Comics : MonoBehaviour
{
	// Token: 0x06000FD0 RID: 4048 RVA: 0x000667A8 File Offset: 0x000649A8
	[Token(Token = "0x6000FD0")]
	[Address(RVA = "0xEE91F0", Offset = "0xEE85F0", VA = "0x10EE91F0")]
	private void EPOJILFANLN()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000FD1 RID: 4049 RVA: 0x000667D0 File Offset: 0x000649D0
	[Token(Token = "0x6000FD1")]
	[Address(RVA = "0xEE9CA0", Offset = "0xEE90A0", VA = "0x10EE9CA0")]
	private void JMFLEIEHBGO()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000FD2 RID: 4050 RVA: 0x000667F8 File Offset: 0x000649F8
	[Token(Token = "0x6000FD2")]
	[Address(RVA = "0xEEA7B0", Offset = "0xEE9BB0", VA = "0x10EEA7B0")]
	private void MFBBDHKJPIP()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Comics.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x06000FD3 RID: 4051 RVA: 0x0006681C File Offset: 0x00064A1C
	[Token(Token = "0x6000FD3")]
	[Address(RVA = "0xEEA760", Offset = "0xEE9B60", VA = "0x10EEA760")]
	private void MDHIEEKHMIK()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Comics.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x06000FD4 RID: 4052 RVA: 0x00066840 File Offset: 0x00064A40
	[Token(Token = "0x6000FD4")]
	[Address(RVA = "0xEE9400", Offset = "0xEE8800", VA = "0x10EE9400")]
	private void GEFHNLLHMMH(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1723f)
		{
			this.FOIGFDCKBGP = 1753f;
		}
		Material material = this.DJOGGEDJPPM();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("LobbySample", 0f);
		Material material2 = this.JACDJIOOLOD();
		float dotSize = this.DotSize;
		material2.SetFloat("_Circle", 0f);
		Material mat = this.DJOGGEDJPPM();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000FD5 RID: 4053 RVA: 0x000668E4 File Offset: 0x00064AE4
	[Token(Token = "0x6000FD5")]
	[Address(RVA = "0xEE9D30", Offset = "0xEE9130", VA = "0x10EE9D30")]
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
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 1492f)
		{
			this.FOIGFDCKBGP = 665f;
		}
		Material material = this.ACGFGPPAGEO();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_VignettingMask", 0f);
		Material material2 = this.OACLIIBNAJG();
		float dotSize = this.DotSize;
		material2.SetFloat("_ScreenResolution", 0f);
		Material mat = this.BBJKFJCAFMI();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000FD6 RID: 4054 RVA: 0x00066988 File Offset: 0x00064B88
	[Token(Token = "0x6000FD6")]
	[Address(RVA = "0xEE9110", Offset = "0xEE8510", VA = "0x10EE9110")]
	private void DIJMEPCLGOL()
	{
		CameraFilterPack_Drawing_Comics.ChangeDotSize = this.DotSize;
	}

	// Token: 0x06000FD7 RID: 4055 RVA: 0x000669A0 File Offset: 0x00064BA0
	[Token(Token = "0x6000FD7")]
	[Address(RVA = "0xEEAC60", Offset = "0xEEA060", VA = "0x10EEAC60")]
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
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 1934f)
		{
			this.FOIGFDCKBGP = 91f;
		}
		Material material = this.JACDJIOOLOD();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_ReflectionStrength", 0f);
		Material material2 = this.BBJKFJCAFMI();
		float dotSize = this.DotSize;
		material2.SetFloat("9", 0f);
		Material mat = this.OACLIIBNAJG();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000FD8 RID: 4056 RVA: 0x00066A44 File Offset: 0x00064C44
	[Token(Token = "0x6000FD8")]
	[Address(RVA = "0xEE9C10", Offset = "0xEE9010", VA = "0x10EE9C10")]
	private void JLDBNICFKOL()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000FD9 RID: 4057 RVA: 0x00066A6C File Offset: 0x00064C6C
	[Token(Token = "0x6000FD9")]
	[Address(RVA = "0xEE8D80", Offset = "0xEE8180", VA = "0x10EE8D80")]
	private void BGIIFEMMEBM(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1020f)
		{
			this.FOIGFDCKBGP = 797f;
		}
		Material material = this.LIAAPOPKABG();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Hidden/Post FX/Builtin Debug Views", 0f);
		Material material2 = this.LIAAPOPKABG();
		float dotSize = this.DotSize;
		material2.SetFloat("Mechanics", 0f);
		Material mat = this.BBJKFJCAFMI();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000FDA RID: 4058 RVA: 0x00066B10 File Offset: 0x00064D10
	[Token(Token = "0x6000FDA")]
	[Address(RVA = "0xEEA6A0", Offset = "0xEE9AA0", VA = "0x10EEA6A0")]
	private void LNHKHFBOLCP()
	{
		CameraFilterPack_Drawing_Comics.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("x");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000FDB RID: 4059 RVA: 0x00066B4C File Offset: 0x00064D4C
	[Token(Token = "0x6000FDB")]
	[Address(RVA = "0xEE99A0", Offset = "0xEE8DA0", VA = "0x10EE99A0")]
	private Material JACDJIOOLOD()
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

	// Token: 0x06000FDC RID: 4060 RVA: 0x00066B90 File Offset: 0x00064D90
	[Token(Token = "0x6000FDC")]
	[Address(RVA = "0xEE9A40", Offset = "0xEE8E40", VA = "0x10EE9A40")]
	private void JBMJGKJPFJM()
	{
		CameraFilterPack_Drawing_Comics.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("CameraFilterPack/Color_RGB");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000FDD RID: 4061 RVA: 0x00066BCC File Offset: 0x00064DCC
	[Token(Token = "0x6000FDD")]
	[Address(RVA = "0xEEA300", Offset = "0xEE9700", VA = "0x10EEA300")]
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
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 681f)
		{
			this.FOIGFDCKBGP = 1110f;
		}
		Material material = this.GGAPELFPMPD;
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_BeautifyDepthBias", 0f);
		Material material2 = this.OACLIIBNAJG();
		float dotSize = this.DotSize;
		material2.SetFloat("Map", 0f);
		Material mat = this.GGAPELFPMPD;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000FDE RID: 4062 RVA: 0x00066C70 File Offset: 0x00064E70
	[Token(Token = "0x6000FDE")]
	[Address(RVA = "0xEE9280", Offset = "0xEE8680", VA = "0x10EE9280")]
	private void FGCCHKBEKEH()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x17000032 RID: 50
	// (get) Token: 0x06000FDF RID: 4063 RVA: 0x00066C98 File Offset: 0x00064E98
	[Token(Token = "0x17000032")]
	private Material GGAPELFPMPD
	{
		[Token(Token = "0x6000FDF")]
		[Address(RVA = "0xEE9B70", Offset = "0xEE8F70", VA = "0x10EE9B70")]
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

	// Token: 0x06000FE0 RID: 4064 RVA: 0x00066CDC File Offset: 0x00064EDC
	[Token(Token = "0x6000FE0")]
	[Address(RVA = "0xEEA4B0", Offset = "0xEE98B0", VA = "0x10EEA4B0")]
	private void LCMHFBIHCBN()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000FE1 RID: 4065 RVA: 0x00066D04 File Offset: 0x00064F04
	[Token(Token = "0x6000FE1")]
	[Address(RVA = "0xEEB090", Offset = "0xEEA490", VA = "0x10EEB090")]
	private void PGHNMFHOFEP()
	{
		CameraFilterPack_Drawing_Comics.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("_FresnelColor");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000FE2 RID: 4066 RVA: 0x00066D40 File Offset: 0x00064F40
	[Token(Token = "0x6000FE2")]
	[Address(RVA = "0xEE8EE0", Offset = "0xEE82E0", VA = "0x10EE8EE0")]
	private void BIDMALEOECC()
	{
		CameraFilterPack_Drawing_Comics.ChangeDotSize = this.DotSize;
	}

	// Token: 0x06000FE3 RID: 4067 RVA: 0x00066D58 File Offset: 0x00064F58
	[Token(Token = "0x6000FE3")]
	[Address(RVA = "0xEEA5A0", Offset = "0xEE99A0", VA = "0x10EEA5A0")]
	private Material LIAAPOPKABG()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)79L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000FE4 RID: 4068 RVA: 0x00066D9C File Offset: 0x00064F9C
	[Token(Token = "0x6000FE4")]
	[Address(RVA = "0xEE8BB0", Offset = "0xEE7FB0", VA = "0x10EE8BB0")]
	private void AJEDJMMHPBG()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000FE5 RID: 4069 RVA: 0x00066DC4 File Offset: 0x00064FC4
	[Token(Token = "0x6000FE5")]
	[Address(RVA = "0xEE9560", Offset = "0xEE8960", VA = "0x10EE9560")]
	private void GJCICEPDOMD()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000FE6 RID: 4070 RVA: 0x00066DEC File Offset: 0x00064FEC
	[Token(Token = "0x6000FE6")]
	[Address(RVA = "0xEEAB40", Offset = "0xEE9F40", VA = "0x10EEAB40")]
	private Material OACLIIBNAJG()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-56L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000FE7 RID: 4071 RVA: 0x00066E30 File Offset: 0x00065030
	[Token(Token = "0x6000FE7")]
	[Address(RVA = "0xEE9700", Offset = "0xEE8B00", VA = "0x10EE9700")]
	private Material HFMNMBMJCLJ()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)112L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000FE8 RID: 4072 RVA: 0x00066E74 File Offset: 0x00065074
	[Token(Token = "0x6000FE8")]
	[Address(RVA = "0xEE96C0", Offset = "0xEE8AC0", VA = "0x10EE96C0")]
	private void HFMJHHNJKAC()
	{
		CameraFilterPack_Drawing_Comics.ChangeDotSize = this.DotSize;
	}

	// Token: 0x06000FE9 RID: 4073 RVA: 0x00066E8C File Offset: 0x0006508C
	[Token(Token = "0x6000FE9")]
	[Address(RVA = "0xEEA640", Offset = "0xEE9A40", VA = "0x10EEA640")]
	private void LNAKPEOHKDA()
	{
		CameraFilterPack_Drawing_Comics.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("Mechanics");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000FEA RID: 4074 RVA: 0x00066EC8 File Offset: 0x000650C8
	[Token(Token = "0x6000FEA")]
	[Address(RVA = "0xEEAEF0", Offset = "0xEEA2F0", VA = "0x10EEAEF0")]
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
		Material mat = this.GGAPELFPMPD;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000FEB RID: 4075 RVA: 0x00066F6C File Offset: 0x0006516C
	[Token(Token = "0x6000FEB")]
	[Address(RVA = "0xEE9050", Offset = "0xEE8450", VA = "0x10EE9050")]
	private void BPINOALOAMP()
	{
		CameraFilterPack_Drawing_Comics.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("Medium");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000FEC RID: 4076 RVA: 0x00066FA8 File Offset: 0x000651A8
	[Token(Token = "0x6000FEC")]
	[Address(RVA = "0xEE9310", Offset = "0xEE8710", VA = "0x10EE9310")]
	private void FGJMAKDIEAG()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000FED RID: 4077 RVA: 0x00066FD0 File Offset: 0x000651D0
	[Token(Token = "0x6000FED")]
	[Address(RVA = "0xEEB150", Offset = "0xEEA550", VA = "0x10EEB150")]
	private void Update()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Comics.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x06000FEE RID: 4078 RVA: 0x00066FF4 File Offset: 0x000651F4
	[Token(Token = "0x6000FEE")]
	[Address(RVA = "0xEEA540", Offset = "0xEE9940", VA = "0x10EEA540")]
	private void LDGGALIDJLM()
	{
		CameraFilterPack_Drawing_Comics.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("_TimeX");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000FEF RID: 4079 RVA: 0x00067030 File Offset: 0x00065230
	[Token(Token = "0x6000FEF")]
	[Address(RVA = "0xEE9B30", Offset = "0xEE8F30", VA = "0x10EE9B30")]
	private void JFCBHECOLCC()
	{
		CameraFilterPack_Drawing_Comics.ChangeDotSize = this.DotSize;
	}

	// Token: 0x06000FF0 RID: 4080 RVA: 0x00067048 File Offset: 0x00065248
	[Token(Token = "0x6000FF0")]
	[Address(RVA = "0xEE9E90", Offset = "0xEE9290", VA = "0x10EE9E90")]
	private void JNLPNAIHABJ(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1006f)
		{
			this.FOIGFDCKBGP = 1056f;
		}
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag2;
		if (flag2)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)112L);
		}
		Material lgoamfknnbf2 = this.LGOAMFKNNBF;
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		lgoamfknnbf2.SetFloat("", 0f);
		Material material2 = this.BKCPFGKFNGH();
		float dotSize = this.DotSize;
		material2.SetFloat("NetworkManager", 0f);
		Material mat = this.BENEDMLLJJC();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000FF1 RID: 4081 RVA: 0x00067118 File Offset: 0x00065318
	[Token(Token = "0x6000FF1")]
	[Address(RVA = "0xEE95F0", Offset = "0xEE89F0", VA = "0x10EE95F0")]
	private void GJJHOLPNDIC()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000FF2 RID: 4082 RVA: 0x00067140 File Offset: 0x00065340
	[Token(Token = "0x6000FF2")]
	[Address(RVA = "0xEE8A80", Offset = "0xEE7E80", VA = "0x10EE8A80")]
	private Material ACGFGPPAGEO()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-36L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000FF3 RID: 4083 RVA: 0x00067184 File Offset: 0x00065384
	[Token(Token = "0x6000FF3")]
	[Address(RVA = "0xEEB050", Offset = "0xEEA450", VA = "0x10EEB050")]
	private void OnValidate()
	{
		CameraFilterPack_Drawing_Comics.ChangeDotSize = this.DotSize;
	}

	// Token: 0x06000FF4 RID: 4084 RVA: 0x0006719C File Offset: 0x0006539C
	[Token(Token = "0x6000FF4")]
	[Address(RVA = "0xEEAA60", Offset = "0xEE9E60", VA = "0x10EEAA60")]
	private void NFAIINOFCNL()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000FF5 RID: 4085 RVA: 0x000671C4 File Offset: 0x000653C4
	[Token(Token = "0x6000FF5")]
	[Address(RVA = "0xEEA270", Offset = "0xEE9670", VA = "0x10EEA270")]
	private void KLNGOJBOJNF()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000FF6 RID: 4086 RVA: 0x000671EC File Offset: 0x000653EC
	[Token(Token = "0x6000FF6")]
	[Address(RVA = "0xEEB0F0", Offset = "0xEEA4F0", VA = "0x10EEB0F0")]
	private void Start()
	{
		CameraFilterPack_Drawing_Comics.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("CameraFilterPack/Drawing_Comics");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000FF7 RID: 4087 RVA: 0x00067228 File Offset: 0x00065428
	[Token(Token = "0x6000FF7")]
	[Address(RVA = "0xEEA9E0", Offset = "0xEE9DE0", VA = "0x10EEA9E0")]
	private void NAEMIHNDHPE()
	{
		CameraFilterPack_Drawing_Comics.ChangeDotSize = this.DotSize;
	}

	// Token: 0x06000FF8 RID: 4088 RVA: 0x00067240 File Offset: 0x00065440
	[Token(Token = "0x6000FF8")]
	[Address(RVA = "0xEEA1D0", Offset = "0xEE95D0", VA = "0x10EEA1D0")]
	private void KIIJGKFPFOD()
	{
		CameraFilterPack_Drawing_Comics.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("Refreshed server list!");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000FF9 RID: 4089 RVA: 0x0006727C File Offset: 0x0006547C
	[Token(Token = "0x6000FF9")]
	[Address(RVA = "0xEEA800", Offset = "0xEE9C00", VA = "0x10EEA800")]
	private void NACJKFOGNLB(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1316f)
		{
			this.FOIGFDCKBGP = 1537f;
		}
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag2;
		if (flag2)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-13L);
		}
		Material lgoamfknnbf2 = this.LGOAMFKNNBF;
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		lgoamfknnbf2.SetFloat("Q: ", 0f);
		Material material2 = this.JACDJIOOLOD();
		float dotSize = this.DotSize;
		material2.SetFloat("MRTBlending", 0f);
		Material mat = this.JACDJIOOLOD();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000FFA RID: 4090 RVA: 0x0006734C File Offset: 0x0006554C
	[Token(Token = "0x6000FFA")]
	[Address(RVA = "0xEEAE60", Offset = "0xEEA260", VA = "0x10EEAE60")]
	private void OnDisable()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000FFB RID: 4091 RVA: 0x00067374 File Offset: 0x00065574
	[Token(Token = "0x6000FFB")]
	[Address(RVA = "0xEE9150", Offset = "0xEE8550", VA = "0x10EE9150")]
	private Material DJOGGEDJPPM()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)122L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000FFC RID: 4092 RVA: 0x000673B8 File Offset: 0x000655B8
	[Token(Token = "0x6000FFC")]
	[Address(RVA = "0xEEADC0", Offset = "0xEEA1C0", VA = "0x10EEADC0")]
	private Material OPBEOHPODBH()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-13L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000FFD RID: 4093 RVA: 0x000673FC File Offset: 0x000655FC
	[Token(Token = "0x6000FFD")]
	[Address(RVA = "0xEE9AA0", Offset = "0xEE8EA0", VA = "0x10EE9AA0")]
	private void JCLDPOFBBDK()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000FFE RID: 4094 RVA: 0x00067424 File Offset: 0x00065624
	[Token(Token = "0x6000FFE")]
	[Address(RVA = "0xEE97A0", Offset = "0xEE8BA0", VA = "0x10EE97A0")]
	private void IEEJAEFJECG()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Comics.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x06000FFF RID: 4095 RVA: 0x00067448 File Offset: 0x00065648
	[Token(Token = "0x6000FFF")]
	[Address(RVA = "0xEEA700", Offset = "0xEE9B00", VA = "0x10EEA700")]
	private void MBDHMFLGMNG()
	{
		CameraFilterPack_Drawing_Comics.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("Prefab Name: ");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001000 RID: 4096 RVA: 0x00067484 File Offset: 0x00065684
	[Token(Token = "0x6001000")]
	[Address(RVA = "0xEEA460", Offset = "0xEE9860", VA = "0x10EEA460")]
	private void LBCJJLBBILI()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Comics.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x06001001 RID: 4097 RVA: 0x000674A8 File Offset: 0x000656A8
	[Token(Token = "0x6001001")]
	[Address(RVA = "0xEEB1A0", Offset = "0xEEA5A0", VA = "0x10EEB1A0")]
	public CameraFilterPack_Drawing_Comics()
	{
	}

	// Token: 0x06001002 RID: 4098 RVA: 0x000674CC File Offset: 0x000656CC
	[Token(Token = "0x6001002")]
	[Address(RVA = "0xEE9840", Offset = "0xEE8C40", VA = "0x10EE9840")]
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
		if (num > 134f)
		{
			this.FOIGFDCKBGP = 1342f;
		}
		Material material = this.ACGFGPPAGEO();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Mechanics", 0f);
		Material material2 = this.BENEDMLLJJC();
		float dotSize = this.DotSize;
		material2.SetFloat("Mechanics", 0f);
		Material mat = this.DJOGGEDJPPM();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001003 RID: 4099 RVA: 0x00067570 File Offset: 0x00065770
	[Token(Token = "0x6001003")]
	[Address(RVA = "0xEE9680", Offset = "0xEE8A80", VA = "0x10EE9680")]
	private void HELGILMJPNM()
	{
		CameraFilterPack_Drawing_Comics.ChangeDotSize = this.DotSize;
	}

	// Token: 0x06001004 RID: 4100 RVA: 0x00067588 File Offset: 0x00065788
	[Token(Token = "0x6001004")]
	[Address(RVA = "0xEE93A0", Offset = "0xEE87A0", VA = "0x10EE93A0")]
	private void GDJHNIHCHKJ()
	{
		CameraFilterPack_Drawing_Comics.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("mm':'ss");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06001005 RID: 4101 RVA: 0x000675C4 File Offset: 0x000657C4
	[Token(Token = "0x6001005")]
	[Address(RVA = "0xEEABE0", Offset = "0xEE9FE0", VA = "0x10EEABE0")]
	private void OCHDIKPNFEL()
	{
		CameraFilterPack_Drawing_Comics.ChangeDotSize = this.DotSize;
	}

	// Token: 0x06001006 RID: 4102 RVA: 0x000675DC File Offset: 0x000657DC
	[Token(Token = "0x6001006")]
	[Address(RVA = "0xEEA230", Offset = "0xEE9630", VA = "0x10EEA230")]
	private void KJJHBPAKNNJ()
	{
		CameraFilterPack_Drawing_Comics.ChangeDotSize = this.DotSize;
	}

	// Token: 0x06001007 RID: 4103 RVA: 0x000675F4 File Offset: 0x000657F4
	[Token(Token = "0x6001007")]
	[Address(RVA = "0xEEAA20", Offset = "0xEE9E20", VA = "0x10EEAA20")]
	private void NBCFHHPFDDD()
	{
		CameraFilterPack_Drawing_Comics.ChangeDotSize = this.DotSize;
	}

	// Token: 0x06001008 RID: 4104 RVA: 0x0006760C File Offset: 0x0006580C
	[Token(Token = "0x6001008")]
	[Address(RVA = "0xEE97F0", Offset = "0xEE8BF0", VA = "0x10EE97F0")]
	private void IFKACGOKHNF()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Comics.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x06001009 RID: 4105 RVA: 0x00067630 File Offset: 0x00065830
	[Token(Token = "0x6001009")]
	[Address(RVA = "0xEE8C40", Offset = "0xEE8040", VA = "0x10EE8C40")]
	private Material BBJKFJCAFMI()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)88L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x0600100A RID: 4106 RVA: 0x00067674 File Offset: 0x00065874
	[Token(Token = "0x600100A")]
	[Address(RVA = "0xEEAAF0", Offset = "0xEE9EF0", VA = "0x10EEAAF0")]
	private void NHBMDJHDCAC()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Comics.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x0600100B RID: 4107 RVA: 0x00067698 File Offset: 0x00065898
	[Token(Token = "0x600100B")]
	[Address(RVA = "0xEE8F20", Offset = "0xEE8320", VA = "0x10EE8F20")]
	private Material BKCPFGKFNGH()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-118L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x0600100C RID: 4108 RVA: 0x000676DC File Offset: 0x000658DC
	[Token(Token = "0x600100C")]
	[Address(RVA = "0xEE8920", Offset = "0xEE7D20", VA = "0x10EE8920")]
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
		if (num > 297f)
		{
			this.FOIGFDCKBGP = 1646f;
		}
		Material material = this.BENEDMLLJJC();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("%", 0f);
		Material material2 = this.BKCPFGKFNGH();
		float dotSize = this.DotSize;
		material2.SetFloat("Player", 0f);
		Material mat = this.BENEDMLLJJC();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600100D RID: 4109 RVA: 0x00067780 File Offset: 0x00065980
	[Token(Token = "0x600100D")]
	[Address(RVA = "0xEEAC20", Offset = "0xEEA020", VA = "0x10EEAC20")]
	private void OIEIDAHOGIM()
	{
		CameraFilterPack_Drawing_Comics.ChangeDotSize = this.DotSize;
	}

	// Token: 0x0600100E RID: 4110 RVA: 0x00067798 File Offset: 0x00065998
	[Token(Token = "0x600100E")]
	[Address(RVA = "0xEE8B20", Offset = "0xEE7F20", VA = "0x10EE8B20")]
	private void AFHAAPHBCBC()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600100F RID: 4111 RVA: 0x000677C0 File Offset: 0x000659C0
	[Token(Token = "0x600100F")]
	[Address(RVA = "0xEE8CE0", Offset = "0xEE80E0", VA = "0x10EE8CE0")]
	private Material BENEDMLLJJC()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-75L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001010 RID: 4112 RVA: 0x00067804 File Offset: 0x00065A04
	[Token(Token = "0x6001010")]
	[Address(RVA = "0xEE8FC0", Offset = "0xEE83C0", VA = "0x10EE8FC0")]
	private void BPENGEBLIKI()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001011 RID: 4113 RVA: 0x0006782C File Offset: 0x00065A2C
	[Token(Token = "0x6001011")]
	[Address(RVA = "0xEE90B0", Offset = "0xEE84B0", VA = "0x10EE90B0")]
	private void DDEBJBKMBNB()
	{
		CameraFilterPack_Drawing_Comics.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("TRUE");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06001012 RID: 4114 RVA: 0x00067868 File Offset: 0x00065A68
	[Token(Token = "0x6001012")]
	[Address(RVA = "0xEEA070", Offset = "0xEE9470", VA = "0x10EEA070")]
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
		if (num > 720f)
		{
			this.FOIGFDCKBGP = 1898f;
		}
		Material material = this.LIAAPOPKABG();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_Red_G", 0f);
		Material material2 = this.BKCPFGKFNGH();
		float dotSize = this.DotSize;
		material2.SetFloat("SWS_IntersectionMask", 0f);
		Material mat = this.ACGFGPPAGEO();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x040002E3 RID: 739
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x40002E3")]
	public Shader SCShader;

	// Token: 0x040002E4 RID: 740
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40002E4")]
	private float FOIGFDCKBGP = 1f;

	// Token: 0x040002E5 RID: 741
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40002E5")]
	private Material LGOAMFKNNBF;

	// Token: 0x040002E6 RID: 742
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40002E6")]
	[Attribute(Name = "RangeAttribute", RVA = "0x25E60", Offset = "0x25260")]
	public float DotSize = 0.5f;

	// Token: 0x040002E7 RID: 743
	[Token(Token = "0x40002E7")]
	public static float ChangeDotSize;
}
