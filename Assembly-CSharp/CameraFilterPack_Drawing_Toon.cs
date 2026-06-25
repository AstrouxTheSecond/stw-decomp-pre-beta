using System;
using Cpp2IlInjected;
using Mono;
using UnityEngine;

// Token: 0x02000066 RID: 102
[Token(Token = "0x2000066")]
[ExecuteInEditMode]
[Attribute(Name = "AddComponentMenu", RVA = "0x26FA0", Offset = "0x263A0")]
public class CameraFilterPack_Drawing_Toon : MonoBehaviour
{
	// Token: 0x060011DD RID: 4573 RVA: 0x000700B4 File Offset: 0x0006E2B4
	[Token(Token = "0x60011DD")]
	[Address(RVA = "0xDF5250", Offset = "0xDF4650", VA = "0x10DF5250")]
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
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 661f)
		{
			this.FOIGFDCKBGP = 1983f;
		}
		Material material = this.DJOGGEDJPPM();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Create", 0f);
		Material material2 = this.HLFJFBIMKAI();
		float threshold = this.Threshold;
		material2.SetFloat("Prefab Name: ", 0f);
		Material material3 = this.HLFJFBIMKAI();
		float dotSize = this.DotSize;
		material3.SetFloat("TOP HAT", 0f);
		Material mat = this.CDHKKAKMGCE();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060011DE RID: 4574 RVA: 0x00070178 File Offset: 0x0006E378
	[Token(Token = "0x60011DE")]
	[Address(RVA = "0xDF4FE0", Offset = "0xDF43E0", VA = "0x10DF4FE0")]
	private void HEHPLPDKCNF()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060011DF RID: 4575 RVA: 0x000701A0 File Offset: 0x0006E3A0
	[Token(Token = "0x60011DF")]
	[Address(RVA = "0xDF4180", Offset = "0xDF3580", VA = "0x10DF4180")]
	private Material DHNEOFKBFJL()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-104L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060011E0 RID: 4576 RVA: 0x000701E4 File Offset: 0x0006E3E4
	[Token(Token = "0x60011E0")]
	[Address(RVA = "0xDF7F60", Offset = "0xDF7360", VA = "0x10DF7F60")]
	private void OnValidate()
	{
		CameraFilterPack_Drawing_Toon.ChangeThreshold = this.Threshold;
		CameraFilterPack_Drawing_Toon.ChangeDotSize = this.DotSize;
	}

	// Token: 0x060011E1 RID: 4577 RVA: 0x00070208 File Offset: 0x0006E408
	[Token(Token = "0x60011E1")]
	[Address(RVA = "0xDF44C0", Offset = "0xDF38C0", VA = "0x10DF44C0")]
	private Material EDCDEKHGELF()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)0L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060011E2 RID: 4578 RVA: 0x00070248 File Offset: 0x0006E448
	[Token(Token = "0x60011E2")]
	[Address(RVA = "0xDF4710", Offset = "0xDF3B10", VA = "0x10DF4710")]
	private void ELEFHLDPNNI()
	{
		CameraFilterPack_Drawing_Toon.ChangeThreshold = this.Threshold;
		CameraFilterPack_Drawing_Toon.ChangeDotSize = this.DotSize;
	}

	// Token: 0x060011E3 RID: 4579 RVA: 0x0007026C File Offset: 0x0006E46C
	[Token(Token = "0x60011E3")]
	[Address(RVA = "0xDF58B0", Offset = "0xDF4CB0", VA = "0x10DF58B0")]
	private void JHJLAHPJJDF()
	{
		if (Application.isPlaying)
		{
			float changeThreshold = CameraFilterPack_Drawing_Toon.ChangeThreshold;
			this.Threshold = changeThreshold;
			float changeDotSize = CameraFilterPack_Drawing_Toon.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x060011E4 RID: 4580 RVA: 0x0007029C File Offset: 0x0006E49C
	[Token(Token = "0x60011E4")]
	[Address(RVA = "0xDF6030", Offset = "0xDF5430", VA = "0x10DF6030")]
	private void KLNLIPHJNNE()
	{
		CameraFilterPack_Drawing_Toon.ChangeThreshold = this.Threshold;
		CameraFilterPack_Drawing_Toon.ChangeDotSize = this.DotSize;
	}

	// Token: 0x060011E5 RID: 4581 RVA: 0x000702C0 File Offset: 0x0006E4C0
	[Token(Token = "0x60011E5")]
	[Address(RVA = "0xDF5600", Offset = "0xDF4A00", VA = "0x10DF5600")]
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
		if (num > 1079f)
		{
			this.FOIGFDCKBGP = 1102f;
		}
		Material material = this.NODJJKKGIKG();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("", 0f);
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag2;
		if (flag2)
		{
			Material material2 = new Material(this.SCShader);
			this.LGOAMFKNNBF = material2;
			material2.hideFlags = (HideFlags)((ulong)92L);
		}
		Material lgoamfknnbf2 = this.LGOAMFKNNBF;
		float threshold = this.Threshold;
		lgoamfknnbf2.SetFloat("_FoamSize", 0f);
		Material material3 = this.EMNOCDBEGMC();
		float dotSize = this.DotSize;
		material3.SetFloat("_GradientTex", 0f);
		Material mat = this.BFLLPCJPPKA();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060011E6 RID: 4582 RVA: 0x000703B0 File Offset: 0x0006E5B0
	[Token(Token = "0x60011E6")]
	[Address(RVA = "0xDF79F0", Offset = "0xDF6DF0", VA = "0x10DF79F0")]
	private Material NODJJKKGIKG()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)64L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060011E7 RID: 4583 RVA: 0x000703F4 File Offset: 0x0006E5F4
	[Token(Token = "0x60011E7")]
	[Address(RVA = "0xDF7B70", Offset = "0xDF6F70", VA = "0x10DF7B70")]
	private void OLJJBDMPFAM(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 550f)
		{
			this.FOIGFDCKBGP = 935f;
		}
		Material material = this.KPCHEJMAEEP();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_ReflectionFresnel", 0f);
		Material material2 = this.CDHKKAKMGCE();
		float threshold = this.Threshold;
		material2.SetFloat("b", 0f);
		Material material3 = this.BOIDBBCIBLG();
		float dotSize = this.DotSize;
		material3.SetFloat("_Green_C", 0f);
		Material mat = this.CDHKKAKMGCE();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060011E8 RID: 4584 RVA: 0x000704B8 File Offset: 0x0006E6B8
	[Token(Token = "0x60011E8")]
	[Address(RVA = "0xDF7970", Offset = "0xDF6D70", VA = "0x10DF7970")]
	private void NLNEKFFENAK()
	{
		CameraFilterPack_Drawing_Toon.ChangeThreshold = this.Threshold;
		CameraFilterPack_Drawing_Toon.ChangeDotSize = this.DotSize;
	}

	// Token: 0x060011E9 RID: 4585 RVA: 0x000704DC File Offset: 0x0006E6DC
	[Token(Token = "0x60011E9")]
	[Address(RVA = "0xDF4880", Offset = "0xDF3C80", VA = "0x10DF4880")]
	private Material EOMAKGFPIBB()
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

	// Token: 0x060011EA RID: 4586 RVA: 0x00070520 File Offset: 0x0006E720
	[Token(Token = "0x60011EA")]
	[Address(RVA = "0xDF36A0", Offset = "0xDF2AA0", VA = "0x10DF36A0")]
	private void AOPHBJCKKLH()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060011EB RID: 4587 RVA: 0x00070548 File Offset: 0x0006E748
	[Token(Token = "0x60011EB")]
	[Address(RVA = "0xDF7FE0", Offset = "0xDF73E0", VA = "0x10DF7FE0")]
	private Material PGMHNAFOBOD()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)45L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060011EC RID: 4588 RVA: 0x0007058C File Offset: 0x0006E78C
	[Token(Token = "0x60011EC")]
	[Address(RVA = "0xDF4A40", Offset = "0xDF3E40", VA = "0x10DF4A40")]
	private void FJAAOKNMPIK()
	{
		if (Application.isPlaying)
		{
			float changeThreshold = CameraFilterPack_Drawing_Toon.ChangeThreshold;
			this.Threshold = changeThreshold;
			float changeDotSize = CameraFilterPack_Drawing_Toon.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x060011ED RID: 4589 RVA: 0x000705BC File Offset: 0x0006E7BC
	[Token(Token = "0x60011ED")]
	[Address(RVA = "0xDF69B0", Offset = "0xDF5DB0", VA = "0x10DF69B0")]
	private void LNHKHFBOLCP()
	{
		CameraFilterPack_Drawing_Toon.ChangeThreshold = this.Threshold;
		CameraFilterPack_Drawing_Toon.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("HideChat");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x060011EE RID: 4590 RVA: 0x00070604 File Offset: 0x0006E804
	[Token(Token = "0x60011EE")]
	[Address(RVA = "0xDF45F0", Offset = "0xDF39F0", VA = "0x10DF45F0")]
	private void EFMJLBFIHEH()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060011EF RID: 4591 RVA: 0x0007062C File Offset: 0x0006E82C
	[Token(Token = "0x60011EF")]
	[Address(RVA = "0xDF39F0", Offset = "0xDF2DF0", VA = "0x10DF39F0")]
	private void BJMHGDOIOIB()
	{
		CameraFilterPack_Drawing_Toon.ChangeThreshold = this.Threshold;
		CameraFilterPack_Drawing_Toon.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("[PLAYERS]");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x060011F0 RID: 4592 RVA: 0x00070674 File Offset: 0x0006E874
	[Token(Token = "0x60011F0")]
	[Address(RVA = "0xDF35C0", Offset = "0xDF29C0", VA = "0x10DF35C0")]
	private void AJMECFAPEPP()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060011F1 RID: 4593 RVA: 0x0007069C File Offset: 0x0006E89C
	[Token(Token = "0x60011F1")]
	[Address(RVA = "0xDF80F0", Offset = "0xDF74F0", VA = "0x10DF80F0")]
	private Material POCIKNMGKGD()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-32L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060011F2 RID: 4594 RVA: 0x000706E0 File Offset: 0x0006E8E0
	[Token(Token = "0x60011F2")]
	[Address(RVA = "0xDF6720", Offset = "0xDF5B20", VA = "0x10DF6720")]
	private void LGKJJCANIMC()
	{
		CameraFilterPack_Drawing_Toon.ChangeThreshold = this.Threshold;
		CameraFilterPack_Drawing_Toon.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("Hidden/Post FX/Blit");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x060011F3 RID: 4595 RVA: 0x00070728 File Offset: 0x0006E928
	[Token(Token = "0x60011F3")]
	[Address(RVA = "0xDF5FC0", Offset = "0xDF53C0", VA = "0x10DF5FC0")]
	private void KKLPECEBEJC()
	{
		CameraFilterPack_Drawing_Toon.ChangeThreshold = this.Threshold;
		CameraFilterPack_Drawing_Toon.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("Mechanics");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x060011F4 RID: 4596 RVA: 0x00070770 File Offset: 0x0006E970
	[Token(Token = "0x60011F4")]
	[Address(RVA = "0xDF7700", Offset = "0xDF6B00", VA = "0x10DF7700")]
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
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 445f)
		{
			this.FOIGFDCKBGP = 1214f;
		}
		Material material = this.HLFJFBIMKAI();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("XFrame/XFrame Default", 0f);
		Material material2 = this.DECPOPMJJPF();
		float threshold = this.Threshold;
		material2.SetFloat("Hidden/Post FX/Motion Blur", 0f);
		Material material3 = this.BFLLPCJPPKA();
		float dotSize = this.DotSize;
		material3.SetFloat("3", 0f);
		Material mat = this.CKDKKDJOENG();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060011F5 RID: 4597 RVA: 0x00070834 File Offset: 0x0006EA34
	[Token(Token = "0x60011F5")]
	[Address(RVA = "0xDF70A0", Offset = "0xDF64A0", VA = "0x10DF70A0")]
	private void MNCIOHPPKKL()
	{
		if (Application.isPlaying)
		{
			float changeThreshold = CameraFilterPack_Drawing_Toon.ChangeThreshold;
			this.Threshold = changeThreshold;
			float changeDotSize = CameraFilterPack_Drawing_Toon.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x060011F6 RID: 4598 RVA: 0x00070864 File Offset: 0x0006EA64
	[Token(Token = "0x60011F6")]
	[Address(RVA = "0xDF4EA0", Offset = "0xDF42A0", VA = "0x10DF4EA0")]
	private Material GLLCIFEFMDE()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)99L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060011F7 RID: 4599 RVA: 0x000708A8 File Offset: 0x0006EAA8
	[Token(Token = "0x60011F7")]
	[Address(RVA = "0xDF7D40", Offset = "0xDF7140", VA = "0x10DF7D40")]
	private void OnDisable()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060011F8 RID: 4600 RVA: 0x000708D0 File Offset: 0x0006EAD0
	[Token(Token = "0x60011F8")]
	[Address(RVA = "0xDF6370", Offset = "0xDF5770", VA = "0x10DF6370")]
	private void LCMHFBIHCBN()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060011F9 RID: 4601 RVA: 0x000708F8 File Offset: 0x0006EAF8
	[Token(Token = "0x60011F9")]
	[Address(RVA = "0xDF6F40", Offset = "0xDF6340", VA = "0x10DF6F40")]
	private void MGHKOGAMGGL()
	{
		CameraFilterPack_Drawing_Toon.ChangeThreshold = this.Threshold;
		CameraFilterPack_Drawing_Toon.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("Username");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x060011FA RID: 4602 RVA: 0x00070940 File Offset: 0x0006EB40
	[Token(Token = "0x60011FA")]
	[Address(RVA = "0xDF61E0", Offset = "0xDF55E0", VA = "0x10DF61E0")]
	private void LCJDEKCJOAL(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 794f)
		{
			this.FOIGFDCKBGP = 169f;
		}
		Material material = this.DECPOPMJJPF();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat(" Player Online", 0f);
		Material material2 = this.BFLLPCJPPKA();
		float threshold = this.Threshold;
		material2.SetFloat(" ADDRESS", 0f);
		Material material3 = this.NJBGFEKDLNB();
		float dotSize = this.DotSize;
		material3.SetFloat("_Shadermap", 0f);
		Material mat = this.CKDKKDJOENG();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060011FB RID: 4603 RVA: 0x00070A04 File Offset: 0x0006EC04
	[Token(Token = "0x60011FB")]
	[Address(RVA = "0xDF3DF0", Offset = "0xDF31F0", VA = "0x10DF3DF0")]
	private void CJPBECFLKOC()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060011FC RID: 4604 RVA: 0x00070A2C File Offset: 0x0006EC2C
	[Token(Token = "0x60011FC")]
	[Address(RVA = "0xDF79B0", Offset = "0xDF6DB0", VA = "0x10DF79B0")]
	private void NODAFNIHHCO()
	{
		CameraFilterPack_Drawing_Toon.ChangeThreshold = this.Threshold;
		CameraFilterPack_Drawing_Toon.ChangeDotSize = this.DotSize;
	}

	// Token: 0x060011FD RID: 4605 RVA: 0x00070A50 File Offset: 0x0006EC50
	[Token(Token = "0x60011FD")]
	[Address(RVA = "0xDF4070", Offset = "0xDF3470", VA = "0x10DF4070")]
	private void DDOALKJNOKO()
	{
		CameraFilterPack_Drawing_Toon.ChangeThreshold = this.Threshold;
		CameraFilterPack_Drawing_Toon.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("_Rimtiling");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x060011FE RID: 4606 RVA: 0x00070A98 File Offset: 0x0006EC98
	[Token(Token = "0x60011FE")]
	[Address(RVA = "0xDF5970", Offset = "0xDF4D70", VA = "0x10DF5970")]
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
		if (num > 1431f)
		{
			this.FOIGFDCKBGP = 1465f;
		}
		Material material = this.GLLCIFEFMDE();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Grab screen and blur", 0f);
		Material material2 = this.JOFMDDODFIA();
		float threshold = this.Threshold;
		material2.SetFloat("Prefab Name: ", 0f);
		Material material3 = this.CEECHNGFLPD();
		float dotSize = this.DotSize;
		material3.SetFloat("_BlurScale", 0f);
		Material mat = this.HLFJFBIMKAI();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060011FF RID: 4607 RVA: 0x00070B5C File Offset: 0x0006ED5C
	[Token(Token = "0x60011FF")]
	[Address(RVA = "0xDF4330", Offset = "0xDF3730", VA = "0x10DF4330")]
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
		if (num > 1647f)
		{
			this.FOIGFDCKBGP = 1989f;
		}
		Material material = this.GLLCIFEFMDE();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_AO_TemporalAccum_", 0f);
		Material material2 = this.ACGFGPPAGEO();
		float threshold = this.Threshold;
		material2.SetFloat("MALI-T720", 0f);
		Material material3 = this.GGAPELFPMPD;
		float dotSize = this.DotSize;
		material3.SetFloat("_ScreenResolution", 0f);
		Material mat = this.NJBGFEKDLNB();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001200 RID: 4608 RVA: 0x00070C20 File Offset: 0x0006EE20
	[Token(Token = "0x6001200")]
	[Address(RVA = "0xDF4560", Offset = "0xDF3960", VA = "0x10DF4560")]
	private void EDMEEAJDGLK()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001201 RID: 4609 RVA: 0x00070C48 File Offset: 0x0006EE48
	[Token(Token = "0x6001201")]
	[Address(RVA = "0xDF3E80", Offset = "0xDF3280", VA = "0x10DF3E80")]
	private Material CKDKKDJOENG()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)78L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001202 RID: 4610 RVA: 0x00070C8C File Offset: 0x0006EE8C
	[Token(Token = "0x6001202")]
	[Address(RVA = "0xDF40E0", Offset = "0xDF34E0", VA = "0x10DF40E0")]
	private Material DECPOPMJJPF()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-86L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001203 RID: 4611 RVA: 0x00070CD0 File Offset: 0x0006EED0
	[Token(Token = "0x6001203")]
	[Address(RVA = "0xDF8190", Offset = "0xDF7590", VA = "0x10DF8190")]
	private void POMAPPANCHA()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001204 RID: 4612 RVA: 0x00070CF8 File Offset: 0x0006EEF8
	[Token(Token = "0x6001204")]
	[Address(RVA = "0xDF4BE0", Offset = "0xDF3FE0", VA = "0x10DF4BE0")]
	private void GGMFMMKKBPF()
	{
		CameraFilterPack_Drawing_Toon.ChangeThreshold = this.Threshold;
		CameraFilterPack_Drawing_Toon.ChangeDotSize = this.DotSize;
	}

	// Token: 0x06001205 RID: 4613 RVA: 0x00070D1C File Offset: 0x0006EF1C
	[Token(Token = "0x6001205")]
	[Address(RVA = "0xDF5B00", Offset = "0xDF4F00", VA = "0x10DF5B00")]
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
		if (num > 1410f)
		{
			this.FOIGFDCKBGP = 670f;
		}
		Material material = this.EDCDEKHGELF();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Menu", 0f);
		Material material2 = this.KPCHEJMAEEP();
		float threshold = this.Threshold;
		material2.SetFloat("FurColorR", 0f);
		Material material3 = this.NODJJKKGIKG();
		float dotSize = this.DotSize;
		material3.SetFloat("_FadeFX", 0f);
		Material mat = this.MIBDFGDFFFM();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001206 RID: 4614 RVA: 0x00070DE0 File Offset: 0x0006EFE0
	[Token(Token = "0x6001206")]
	[Address(RVA = "0xDF7890", Offset = "0xDF6C90", VA = "0x10DF7890")]
	private Material NJBGFEKDLNB()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)45L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001207 RID: 4615 RVA: 0x00070E24 File Offset: 0x0006F024
	[Token(Token = "0x6001207")]
	[Address(RVA = "0xDF6BB0", Offset = "0xDF5FB0", VA = "0x10DF6BB0")]
	private void MBDHMFLGMNG()
	{
		CameraFilterPack_Drawing_Toon.ChangeThreshold = this.Threshold;
		CameraFilterPack_Drawing_Toon.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("LOBBY - ");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06001208 RID: 4616 RVA: 0x00070E6C File Offset: 0x0006F06C
	[Token(Token = "0x6001208")]
	[Address(RVA = "0xDF3B00", Offset = "0xDF2F00", VA = "0x10DF3B00")]
	private void BNEKGDPNDFD()
	{
		CameraFilterPack_Drawing_Toon.ChangeThreshold = this.Threshold;
		CameraFilterPack_Drawing_Toon.ChangeDotSize = this.DotSize;
	}

	// Token: 0x06001209 RID: 4617 RVA: 0x00070E90 File Offset: 0x0006F090
	[Token(Token = "0x6001209")]
	[Address(RVA = "0xDF5180", Offset = "0xDF4580", VA = "0x10DF5180")]
	private void IBJJIEFGKKE()
	{
		CameraFilterPack_Drawing_Toon.ChangeThreshold = this.Threshold;
		CameraFilterPack_Drawing_Toon.ChangeDotSize = this.DotSize;
	}

	// Token: 0x0600120A RID: 4618 RVA: 0x00070EB4 File Offset: 0x0006F0B4
	[Token(Token = "0x600120A")]
	[Address(RVA = "0xDF82E0", Offset = "0xDF76E0", VA = "0x10DF82E0")]
	public CameraFilterPack_Drawing_Toon()
	{
	}

	// Token: 0x0600120B RID: 4619 RVA: 0x00070EE4 File Offset: 0x0006F0E4
	[Token(Token = "0x600120B")]
	[Address(RVA = "0xDF6A20", Offset = "0xDF5E20", VA = "0x10DF6A20")]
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
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 550f)
		{
			this.FOIGFDCKBGP = 343f;
		}
		Material material = this.CEECHNGFLPD();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Shader not found ({0})", 0f);
		Material material2 = this.GGAPELFPMPD;
		float threshold = this.Threshold;
		material2.SetFloat("System.Void SceneMechanics::SendActor(Mirror.NetworkConnection,Mirror.NetworkIdentity,System.String)", 0f);
		Material material3 = this.EOMAKGFPIBB();
		float dotSize = this.DotSize;
		material3.SetFloat("OnPointerClick", 0f);
		Material mat = this.POCIKNMGKGD();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600120C RID: 4620 RVA: 0x00070FA8 File Offset: 0x0006F1A8
	[Token(Token = "0x600120C")]
	[Address(RVA = "0xDF5070", Offset = "0xDF4470", VA = "0x10DF5070")]
	private void HEIDCJBGHGL()
	{
		CameraFilterPack_Drawing_Toon.ChangeThreshold = this.Threshold;
		CameraFilterPack_Drawing_Toon.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("_Red_G");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x0600120D RID: 4621 RVA: 0x00070FF0 File Offset: 0x0006F1F0
	[Token(Token = "0x600120D")]
	[Address(RVA = "0xDF5F30", Offset = "0xDF5330", VA = "0x10DF5F30")]
	private void JPILGBFLAHE()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600120E RID: 4622 RVA: 0x00071018 File Offset: 0x0006F218
	[Token(Token = "0x600120E")]
	[Address(RVA = "0xDF6790", Offset = "0xDF5B90", VA = "0x10DF6790")]
	private void LLCBBBEOIJH()
	{
		if (Application.isPlaying)
		{
			float changeThreshold = CameraFilterPack_Drawing_Toon.ChangeThreshold;
			this.Threshold = changeThreshold;
			float changeDotSize = CameraFilterPack_Drawing_Toon.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x0600120F RID: 4623 RVA: 0x00071048 File Offset: 0x0006F248
	[Token(Token = "0x600120F")]
	[Address(RVA = "0xDF37C0", Offset = "0xDF2BC0", VA = "0x10DF37C0")]
	private Material BFLLPCJPPKA()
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

	// Token: 0x06001210 RID: 4624 RVA: 0x0007108C File Offset: 0x0006F28C
	[Token(Token = "0x6001210")]
	[Address(RVA = "0xDF49B0", Offset = "0xDF3DB0", VA = "0x10DF49B0")]
	private void FFINFJGPPCB()
	{
		CameraFilterPack_Drawing_Toon.ChangeThreshold = this.Threshold;
		CameraFilterPack_Drawing_Toon.ChangeDotSize = this.DotSize;
	}

	// Token: 0x06001211 RID: 4625 RVA: 0x000710B0 File Offset: 0x0006F2B0
	[Token(Token = "0x6001211")]
	[Address(RVA = "0xDF31F0", Offset = "0xDF25F0", VA = "0x10DF31F0")]
	private void ACFBIIDPHAC()
	{
		CameraFilterPack_Drawing_Toon.ChangeThreshold = this.Threshold;
		CameraFilterPack_Drawing_Toon.ChangeDotSize = this.DotSize;
	}

	// Token: 0x06001212 RID: 4626 RVA: 0x000710D4 File Offset: 0x0006F2D4
	[Token(Token = "0x6001212")]
	[Address(RVA = "0xDF5E90", Offset = "0xDF5290", VA = "0x10DF5E90")]
	private Material JOFMDDODFIA()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-97L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001213 RID: 4627 RVA: 0x00071118 File Offset: 0x0006F318
	[Token(Token = "0x6001213")]
	[Address(RVA = "0xDF7D00", Offset = "0xDF7100", VA = "0x10DF7D00")]
	private void OPBMKODPCFC()
	{
		CameraFilterPack_Drawing_Toon.ChangeThreshold = this.Threshold;
		CameraFilterPack_Drawing_Toon.ChangeDotSize = this.DotSize;
	}

	// Token: 0x06001214 RID: 4628 RVA: 0x0007113C File Offset: 0x0006F33C
	[Token(Token = "0x6001214")]
	[Address(RVA = "0xDF7930", Offset = "0xDF6D30", VA = "0x10DF7930")]
	private void NKKJJMBOHBA()
	{
		CameraFilterPack_Drawing_Toon.ChangeThreshold = this.Threshold;
		CameraFilterPack_Drawing_Toon.ChangeDotSize = this.DotSize;
	}

	// Token: 0x06001215 RID: 4629 RVA: 0x00071160 File Offset: 0x0006F360
	[Token(Token = "0x6001215")]
	[Address(RVA = "0xDF3650", Offset = "0xDF2A50", VA = "0x10DF3650")]
	private void AKNPDEOFLOP()
	{
		if (Application.isPlaying)
		{
			float changeThreshold = CameraFilterPack_Drawing_Toon.ChangeThreshold;
			this.Threshold = changeThreshold;
			float changeDotSize = CameraFilterPack_Drawing_Toon.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x06001216 RID: 4630 RVA: 0x00071190 File Offset: 0x0006F390
	[Token(Token = "0x6001216")]
	[Address(RVA = "0xDF6400", Offset = "0xDF5800", VA = "0x10DF6400")]
	private void LCPNFEJIBJJ(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1080f)
		{
			this.FOIGFDCKBGP = 1356f;
		}
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag2;
		if (flag2)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-122L);
		}
		Material lgoamfknnbf2 = this.LGOAMFKNNBF;
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		lgoamfknnbf2.SetFloat("Mechanics", 0f);
		Material material2 = this.HLFJFBIMKAI();
		float threshold = this.Threshold;
		material2.SetFloat("Hidden/Post FX/Builtin Debug Views", 0f);
		Material material3 = this.NODJJKKGIKG();
		float dotSize = this.DotSize;
		material3.SetFloat("_AO_tmpAlbedo", 0f);
		Material mat = this.DECPOPMJJPF();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001217 RID: 4631 RVA: 0x00071280 File Offset: 0x0006F480
	[Token(Token = "0x6001217")]
	[Address(RVA = "0xDF3BE0", Offset = "0xDF2FE0", VA = "0x10DF3BE0")]
	private void BPENGEBLIKI()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001218 RID: 4632 RVA: 0x000712A8 File Offset: 0x0006F4A8
	[Token(Token = "0x6001218")]
	[Address(RVA = "0xDF6690", Offset = "0xDF5A90", VA = "0x10DF6690")]
	private void LGJEFGKHGJE()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001219 RID: 4633 RVA: 0x000712D0 File Offset: 0x0006F4D0
	[Token(Token = "0x6001219")]
	[Address(RVA = "0xDF3860", Offset = "0xDF2C60", VA = "0x10DF3860")]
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
		if (num > 858f)
		{
			this.FOIGFDCKBGP = 1829f;
		}
		Material material = this.KPCHEJMAEEP();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_Value3", 0f);
		Material material2 = this.NODJJKKGIKG();
		float threshold = this.Threshold;
		material2.SetFloat("FurColorG", 0f);
		Material material3 = this.CKDKKDJOENG();
		float dotSize = this.DotSize;
		material3.SetFloat("_Red_B", 0f);
		Material mat = this.CKDKKDJOENG();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600121A RID: 4634 RVA: 0x00071394 File Offset: 0x0006F594
	[Token(Token = "0x600121A")]
	[Address(RVA = "0xDF50E0", Offset = "0xDF44E0", VA = "0x10DF50E0")]
	private Material HLFJFBIMKAI()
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

	// Token: 0x0600121B RID: 4635 RVA: 0x000713D8 File Offset: 0x0006F5D8
	[Token(Token = "0x600121B")]
	[Address(RVA = "0xDF7FA0", Offset = "0xDF73A0", VA = "0x10DF7FA0")]
	private void PDDGINJFLHA()
	{
		CameraFilterPack_Drawing_Toon.ChangeThreshold = this.Threshold;
		CameraFilterPack_Drawing_Toon.ChangeDotSize = this.DotSize;
	}

	// Token: 0x0600121C RID: 4636 RVA: 0x000713FC File Offset: 0x0006F5FC
	[Token(Token = "0x600121C")]
	[Address(RVA = "0xDF7280", Offset = "0xDF6680", VA = "0x10DF7280")]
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
		if (num > 435f)
		{
			this.FOIGFDCKBGP = 1421f;
		}
		Material material = this.CEECHNGFLPD();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("BEAUTIFY_NIGHT_VISION", 0f);
		Material material2 = this.PGMHNAFOBOD();
		float threshold = this.Threshold;
		material2.SetFloat("_BloomTex4", 0f);
		Material material3 = this.CKDKKDJOENG();
		float dotSize = this.DotSize;
		material3.SetFloat("Custard Amount: ", 0f);
		Material mat = this.NJBGFEKDLNB();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600121D RID: 4637 RVA: 0x000714C0 File Offset: 0x0006F6C0
	[Token(Token = "0x600121D")]
	[Address(RVA = "0xDF32D0", Offset = "0xDF26D0", VA = "0x10DF32D0")]
	private void ACJGJNOKJHK()
	{
		CameraFilterPack_Drawing_Toon.ChangeThreshold = this.Threshold;
		CameraFilterPack_Drawing_Toon.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("_Rimtiling");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x0600121E RID: 4638 RVA: 0x00071508 File Offset: 0x0006F708
	[Token(Token = "0x600121E")]
	[Address(RVA = "0xDF6DB0", Offset = "0xDF61B0", VA = "0x10DF6DB0")]
	private void MGEBBFMAFIO(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1961f)
		{
			this.FOIGFDCKBGP = 1431f;
		}
		Material material = this.PGMHNAFOBOD();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Password", 0f);
		Material material2 = this.CEECHNGFLPD();
		float threshold = this.Threshold;
		material2.SetFloat("_Value2", 0f);
		Material material3 = this.GGAPELFPMPD;
		float dotSize = this.DotSize;
		material3.SetFloat("_ScreenLum", 0f);
		Material mat = this.ACGFGPPAGEO();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600121F RID: 4639 RVA: 0x000715CC File Offset: 0x0006F7CC
	[Token(Token = "0x600121F")]
	[Address(RVA = "0xDF6070", Offset = "0xDF5470", VA = "0x10DF6070")]
	private void KOGNEFEKGPA()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001220 RID: 4640 RVA: 0x000715F4 File Offset: 0x0006F7F4
	[Token(Token = "0x6001220")]
	[Address(RVA = "0xDF3B40", Offset = "0xDF2F40", VA = "0x10DF3B40")]
	private Material BOIDBBCIBLG()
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

	// Token: 0x06001221 RID: 4641 RVA: 0x00071638 File Offset: 0x0006F838
	[Token(Token = "0x6001221")]
	[Address(RVA = "0xDF3A60", Offset = "0xDF2E60", VA = "0x10DF3A60")]
	private Material BLCLMGFNGPK()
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

	// Token: 0x06001222 RID: 4642 RVA: 0x0007167C File Offset: 0x0006F87C
	[Token(Token = "0x6001222")]
	[Address(RVA = "0xDF5900", Offset = "0xDF4D00", VA = "0x10DF5900")]
	private void JKIJHMBCDKO()
	{
		CameraFilterPack_Drawing_Toon.ChangeThreshold = this.Threshold;
		CameraFilterPack_Drawing_Toon.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("_AO_SmallOcclusionTexture");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06001223 RID: 4643 RVA: 0x000716C4 File Offset: 0x0006F8C4
	[Token(Token = "0x6001223")]
	[Address(RVA = "0xDF8080", Offset = "0xDF7480", VA = "0x10DF8080")]
	private void PLHMKNDMFNG()
	{
		CameraFilterPack_Drawing_Toon.ChangeThreshold = this.Threshold;
		CameraFilterPack_Drawing_Toon.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("System.Void Actor::SetPlayerName(System.Int32)");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06001224 RID: 4644 RVA: 0x0007170C File Offset: 0x0006F90C
	[Token(Token = "0x6001224")]
	[Address(RVA = "0xDF34D0", Offset = "0xDF28D0", VA = "0x10DF34D0")]
	private Material AFHINAGPOBJ()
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

	// Token: 0x06001225 RID: 4645 RVA: 0x00071750 File Offset: 0x0006F950
	[Token(Token = "0x6001225")]
	[Address(RVA = "0xDF6FB0", Offset = "0xDF63B0", VA = "0x10DF6FB0")]
	private Material MIBDFGDFFFM()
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

	// Token: 0x06001226 RID: 4646 RVA: 0x00071794 File Offset: 0x0006F994
	[Token(Token = "0x6001226")]
	[Address(RVA = "0xDF47E0", Offset = "0xDF3BE0", VA = "0x10DF47E0")]
	private Material EMNOCDBEGMC()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)84L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001227 RID: 4647 RVA: 0x000717D8 File Offset: 0x0006F9D8
	[Token(Token = "0x6001227")]
	[Address(RVA = "0xDF74E0", Offset = "0xDF68E0", VA = "0x10DF74E0")]
	private void NGFGANNNIDF()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001228 RID: 4648 RVA: 0x00071800 File Offset: 0x0006FA00
	[Token(Token = "0x6001228")]
	[Address(RVA = "0xDF5210", Offset = "0xDF4610", VA = "0x10DF5210")]
	private void IKFMCFNEEKD()
	{
		CameraFilterPack_Drawing_Toon.ChangeThreshold = this.Threshold;
		CameraFilterPack_Drawing_Toon.ChangeDotSize = this.DotSize;
	}

	// Token: 0x06001229 RID: 4649 RVA: 0x00071824 File Offset: 0x0006FA24
	[Token(Token = "0x6001229")]
	[Address(RVA = "0xDF4A90", Offset = "0xDF3E90", VA = "0x10DF4A90")]
	private void FKCLBDCIMPL()
	{
		CameraFilterPack_Drawing_Toon.ChangeThreshold = this.Threshold;
		CameraFilterPack_Drawing_Toon.ChangeDotSize = this.DotSize;
	}

	// Token: 0x0600122A RID: 4650 RVA: 0x00071848 File Offset: 0x0006FA48
	[Token(Token = "0x600122A")]
	[Address(RVA = "0xDF7570", Offset = "0xDF6970", VA = "0x10DF7570")]
	private void NGGIBLHBDKO(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 859f)
		{
			this.FOIGFDCKBGP = 47f;
		}
		Material material = this.GGAPELFPMPD;
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("RenderScale", 0f);
		Material material2 = this.DJOGGEDJPPM();
		float threshold = this.Threshold;
		material2.SetFloat("Menu", 0f);
		Material material3 = this.PGMHNAFOBOD();
		float dotSize = this.DotSize;
		material3.SetFloat("VictoryText", 0f);
		Material mat = this.EOMAKGFPIBB();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600122B RID: 4651 RVA: 0x0007190C File Offset: 0x0006FB0C
	[Token(Token = "0x600122B")]
	[Address(RVA = "0xDF7B20", Offset = "0xDF6F20", VA = "0x10DF7B20")]
	private void OAMIJAOOPPI()
	{
		if (Application.isPlaying)
		{
			float changeThreshold = CameraFilterPack_Drawing_Toon.ChangeThreshold;
			this.Threshold = changeThreshold;
			float changeDotSize = CameraFilterPack_Drawing_Toon.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x0600122C RID: 4652 RVA: 0x0007193C File Offset: 0x0006FB3C
	[Token(Token = "0x600122C")]
	[Address(RVA = "0xDF61A0", Offset = "0xDF55A0", VA = "0x10DF61A0")]
	private void LBJEFIPNBHG()
	{
		CameraFilterPack_Drawing_Toon.ChangeThreshold = this.Threshold;
		CameraFilterPack_Drawing_Toon.ChangeDotSize = this.DotSize;
	}

	// Token: 0x0600122D RID: 4653 RVA: 0x00071960 File Offset: 0x0006FB60
	[Token(Token = "0x600122D")]
	[Address(RVA = "0xDF4680", Offset = "0xDF3A80", VA = "0x10DF4680")]
	private void EJJFKEGHILJ()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600122E RID: 4654 RVA: 0x00071988 File Offset: 0x0006FB88
	[Token(Token = "0x600122E")]
	[Address(RVA = "0xDF7450", Offset = "0xDF6850", VA = "0x10DF7450")]
	private void NDMONICNBCH()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600122F RID: 4655 RVA: 0x000719B0 File Offset: 0x0006FBB0
	[Token(Token = "0x600122F")]
	[Address(RVA = "0xDF3F20", Offset = "0xDF3320", VA = "0x10DF3F20")]
	private void CMDFKNAJFFM()
	{
		CameraFilterPack_Drawing_Toon.ChangeThreshold = this.Threshold;
		CameraFilterPack_Drawing_Toon.ChangeDotSize = this.DotSize;
	}

	// Token: 0x06001230 RID: 4656 RVA: 0x000719D4 File Offset: 0x0006FBD4
	[Token(Token = "0x6001230")]
	[Address(RVA = "0xDF5C90", Offset = "0xDF5090", VA = "0x10DF5C90")]
	private void JNNPEAFNIFH(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1271f)
		{
			this.FOIGFDCKBGP = 460f;
		}
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag2;
		if (flag2)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-104L);
		}
		Material lgoamfknnbf2 = this.LGOAMFKNNBF;
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		lgoamfknnbf2.SetFloat("Beautify/BeautifyMobile", 0f);
		Material material2 = this.MIBDFGDFFFM();
		float threshold = this.Threshold;
		material2.SetFloat("Map", 0f);
		Material material3 = this.PGMHNAFOBOD();
		float dotSize = this.DotSize;
		material3.SetFloat("HAT", 0f);
		Material mat = this.MIBDFGDFFFM();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001231 RID: 4657 RVA: 0x00071AC4 File Offset: 0x0006FCC4
	[Token(Token = "0x6001231")]
	[Address(RVA = "0xDF4920", Offset = "0xDF3D20", VA = "0x10DF4920")]
	private void EOMBPJLJFCE()
	{
		CameraFilterPack_Drawing_Toon.ChangeThreshold = this.Threshold;
		CameraFilterPack_Drawing_Toon.ChangeDotSize = this.DotSize;
	}

	// Token: 0x06001232 RID: 4658 RVA: 0x00071AE8 File Offset: 0x0006FCE8
	[Token(Token = "0x6001232")]
	[Address(RVA = "0xDF3F60", Offset = "0xDF3360", VA = "0x10DF3F60")]
	private void COLABIKLPFF()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001233 RID: 4659 RVA: 0x00071B10 File Offset: 0x0006FD10
	[Token(Token = "0x6001233")]
	[Address(RVA = "0xDF4000", Offset = "0xDF3400", VA = "0x10DF4000")]
	private void DAIMNDAMMME()
	{
		CameraFilterPack_Drawing_Toon.ChangeThreshold = this.Threshold;
		CameraFilterPack_Drawing_Toon.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("[ACTORS]");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001234 RID: 4660 RVA: 0x00071B58 File Offset: 0x0006FD58
	[Token(Token = "0x6001234")]
	[Address(RVA = "0xDF4F40", Offset = "0xDF4340", VA = "0x10DF4F40")]
	private void GLPLLKLPLDH()
	{
		if (Application.isPlaying)
		{
			float changeThreshold = CameraFilterPack_Drawing_Toon.ChangeThreshold;
			this.Threshold = changeThreshold;
			float changeDotSize = CameraFilterPack_Drawing_Toon.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x06001235 RID: 4661 RVA: 0x00071B88 File Offset: 0x0006FD88
	[Token(Token = "0x6001235")]
	[Address(RVA = "0xDF5470", Offset = "0xDF4870", VA = "0x10DF5470")]
	private void INJODOEFCIK(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1684f)
		{
			this.FOIGFDCKBGP = 1959f;
		}
		Material material = this.PGMHNAFOBOD();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("FurColorR", 0f);
		Material material2 = this.MIBDFGDFFFM();
		float threshold = this.Threshold;
		material2.SetFloat("_Red_R", 0f);
		Material material3 = this.CEECHNGFLPD();
		float dotSize = this.DotSize;
		material3.SetFloat("_Value2", 0f);
		Material mat = this.JOFMDDODFIA();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001236 RID: 4662 RVA: 0x00071C4C File Offset: 0x0006FE4C
	[Token(Token = "0x6001236")]
	[Address(RVA = "0xDF51C0", Offset = "0xDF45C0", VA = "0x10DF51C0")]
	private void IFKACGOKHNF()
	{
		if (Application.isPlaying)
		{
			float changeThreshold = CameraFilterPack_Drawing_Toon.ChangeThreshold;
			this.Threshold = changeThreshold;
			float changeDotSize = CameraFilterPack_Drawing_Toon.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x06001237 RID: 4663 RVA: 0x00071C7C File Offset: 0x0006FE7C
	[Token(Token = "0x6001237")]
	[Address(RVA = "0xDF49F0", Offset = "0xDF3DF0", VA = "0x10DF49F0")]
	private void FHBCNJKAAAK()
	{
		if (Application.isPlaying)
		{
			float changeThreshold = CameraFilterPack_Drawing_Toon.ChangeThreshold;
			this.Threshold = changeThreshold;
			float changeDotSize = CameraFilterPack_Drawing_Toon.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x06001238 RID: 4664 RVA: 0x00071CAC File Offset: 0x0006FEAC
	[Token(Token = "0x6001238")]
	[Address(RVA = "0xDF3570", Offset = "0xDF2970", VA = "0x10DF3570")]
	private void AIHKILKOHCM()
	{
		if (Application.isPlaying)
		{
			float changeThreshold = CameraFilterPack_Drawing_Toon.ChangeThreshold;
			this.Threshold = changeThreshold;
			float changeDotSize = CameraFilterPack_Drawing_Toon.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x06001239 RID: 4665 RVA: 0x00071CDC File Offset: 0x0006FEDC
	[Token(Token = "0x6001239")]
	[Address(RVA = "0xDF3730", Offset = "0xDF2B30", VA = "0x10DF3730")]
	private void BFFKEGIKMEO()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600123A RID: 4666 RVA: 0x00071D04 File Offset: 0x0006FF04
	[Token(Token = "0x600123A")]
	[Address(RVA = "0xDF4B70", Offset = "0xDF3F70", VA = "0x10DF4B70")]
	private void GDJHNIHCHKJ()
	{
		CameraFilterPack_Drawing_Toon.ChangeThreshold = this.Threshold;
		CameraFilterPack_Drawing_Toon.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("_Value");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x0600123B RID: 4667 RVA: 0x00071D4C File Offset: 0x0006FF4C
	[Token(Token = "0x600123B")]
	[Address(RVA = "0xDF3D10", Offset = "0xDF3110", VA = "0x10DF3D10")]
	private Material CEECHNGFLPD()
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

	// Token: 0x0600123C RID: 4668 RVA: 0x00071D90 File Offset: 0x0006FF90
	[Token(Token = "0x600123C")]
	[Address(RVA = "0xDF3C70", Offset = "0xDF3070", VA = "0x10DF3C70")]
	private Material CDHKKAKMGCE()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)59L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x0600123D RID: 4669 RVA: 0x00071DD4 File Offset: 0x0006FFD4
	[Token(Token = "0x600123D")]
	[Address(RVA = "0xDF6600", Offset = "0xDF5A00", VA = "0x10DF6600")]
	private void LEENPAJEGPH()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600123E RID: 4670 RVA: 0x00071DFC File Offset: 0x0006FFFC
	[Token(Token = "0x600123E")]
	[Address(RVA = "0xDF7410", Offset = "0xDF6810", VA = "0x10DF7410")]
	private void NCECACHNFCI()
	{
		CameraFilterPack_Drawing_Toon.ChangeThreshold = this.Threshold;
		CameraFilterPack_Drawing_Toon.ChangeDotSize = this.DotSize;
	}

	// Token: 0x0600123F RID: 4671 RVA: 0x00071E20 File Offset: 0x00070020
	[Token(Token = "0x600123F")]
	[Address(RVA = "0xDF31B0", Offset = "0xDF25B0", VA = "0x10DF31B0")]
	private void ABHKFFAKBBI()
	{
		CameraFilterPack_Drawing_Toon.ChangeThreshold = this.Threshold;
		CameraFilterPack_Drawing_Toon.ChangeDotSize = this.DotSize;
	}

	// Token: 0x06001240 RID: 4672 RVA: 0x00071E44 File Offset: 0x00070044
	[Token(Token = "0x6001240")]
	[Address(RVA = "0xDF4750", Offset = "0xDF3B50", VA = "0x10DF4750")]
	private void ELHCBCFCJHB()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001241 RID: 4673 RVA: 0x00071E6C File Offset: 0x0007006C
	[Token(Token = "0x6001241")]
	[Address(RVA = "0xDF7050", Offset = "0xDF6450", VA = "0x10DF7050")]
	private void MMAELNELDLO()
	{
		if (Application.isPlaying)
		{
			float changeThreshold = CameraFilterPack_Drawing_Toon.ChangeThreshold;
			this.Threshold = changeThreshold;
			float changeDotSize = CameraFilterPack_Drawing_Toon.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x06001242 RID: 4674 RVA: 0x00071E9C File Offset: 0x0007009C
	[Token(Token = "0x6001242")]
	[Address(RVA = "0xDF4AD0", Offset = "0xDF3ED0", VA = "0x10DF4AD0")]
	private Material FOOCMMFGCFM()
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

	// Token: 0x06001243 RID: 4675 RVA: 0x00071EE0 File Offset: 0x000700E0
	[Token(Token = "0x6001243")]
	[Address(RVA = "0xDF8290", Offset = "0xDF7690", VA = "0x10DF8290")]
	private void Update()
	{
		if (Application.isPlaying)
		{
			float changeThreshold = CameraFilterPack_Drawing_Toon.ChangeThreshold;
			this.Threshold = changeThreshold;
			float changeDotSize = CameraFilterPack_Drawing_Toon.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x06001244 RID: 4676 RVA: 0x00071F10 File Offset: 0x00070110
	[Token(Token = "0x6001244")]
	[Address(RVA = "0xDF4960", Offset = "0xDF3D60", VA = "0x10DF4960")]
	private void FFCBLLCCPLP()
	{
		if (Application.isPlaying)
		{
			float changeThreshold = CameraFilterPack_Drawing_Toon.ChangeThreshold;
			this.Threshold = changeThreshold;
			float changeDotSize = CameraFilterPack_Drawing_Toon.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x06001245 RID: 4677 RVA: 0x00071F40 File Offset: 0x00070140
	[Token(Token = "0x6001245")]
	[Address(RVA = "0xDF42C0", Offset = "0xDF36C0", VA = "0x10DF42C0")]
	private void DOCGICADJCF()
	{
		CameraFilterPack_Drawing_Toon.ChangeThreshold = this.Threshold;
		CameraFilterPack_Drawing_Toon.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("_WaveDirection");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001246 RID: 4678 RVA: 0x00071F88 File Offset: 0x00070188
	[Token(Token = "0x6001246")]
	[Address(RVA = "0xDF6820", Offset = "0xDF5C20", VA = "0x10DF6820")]
	private void LLDOOCNHNHH(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 375f)
		{
			this.FOIGFDCKBGP = 551f;
		}
		Material material = this.GLLCIFEFMDE();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("TONEMAPPING_FILMIC", 0f);
		Material material2 = this.HLFJFBIMKAI();
		float threshold = this.Threshold;
		material2.SetFloat("STARTLOCATION", 0f);
		Material material3 = this.JOFMDDODFIA();
		float dotSize = this.DotSize;
		material3.SetFloat("AO 1 - ComputeOcclusion", 0f);
		Material mat = this.DJOGGEDJPPM();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001247 RID: 4679 RVA: 0x0007204C File Offset: 0x0007024C
	[Token(Token = "0x6001247")]
	[Address(RVA = "0xDF6100", Offset = "0xDF5500", VA = "0x10DF6100")]
	private Material KPCHEJMAEEP()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)64L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001248 RID: 4680 RVA: 0x00072090 File Offset: 0x00070290
	[Token(Token = "0x6001248")]
	[Address(RVA = "0xDF5420", Offset = "0xDF4820", VA = "0x10DF5420")]
	private void IMMIBEAPJJB()
	{
		if (Application.isPlaying)
		{
			float changeThreshold = CameraFilterPack_Drawing_Toon.ChangeThreshold;
			this.Threshold = changeThreshold;
			float changeDotSize = CameraFilterPack_Drawing_Toon.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x06001249 RID: 4681 RVA: 0x000720C0 File Offset: 0x000702C0
	[Token(Token = "0x6001249")]
	[Address(RVA = "0xDF7A90", Offset = "0xDF6E90", VA = "0x10DF7A90")]
	private void OABGDOHKDOK()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600124A RID: 4682 RVA: 0x000720E8 File Offset: 0x000702E8
	[Token(Token = "0x600124A")]
	[Address(RVA = "0xDF4E30", Offset = "0xDF4230", VA = "0x10DF4E30")]
	private void GLAEAIAMHNP()
	{
		CameraFilterPack_Drawing_Toon.ChangeThreshold = this.Threshold;
		CameraFilterPack_Drawing_Toon.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("/");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x0600124B RID: 4683 RVA: 0x00072130 File Offset: 0x00070330
	[Token(Token = "0x600124B")]
	[Address(RVA = "0xDF7DD0", Offset = "0xDF71D0", VA = "0x10DF7DD0")]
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
		float threshold = this.Threshold;
		material2.SetFloat("_Distortion", 0f);
		Material material3 = this.GGAPELFPMPD;
		float dotSize = this.DotSize;
		material3.SetFloat("_DotSize", 0f);
		Material mat = this.GGAPELFPMPD;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600124C RID: 4684 RVA: 0x000721F4 File Offset: 0x000703F4
	[Token(Token = "0x600124C")]
	[Address(RVA = "0xDF3DB0", Offset = "0xDF31B0", VA = "0x10DF3DB0")]
	private void CGPPMJINDJG()
	{
		CameraFilterPack_Drawing_Toon.ChangeThreshold = this.Threshold;
		CameraFilterPack_Drawing_Toon.ChangeDotSize = this.DotSize;
	}

	// Token: 0x0600124D RID: 4685 RVA: 0x00072218 File Offset: 0x00070418
	[Token(Token = "0x600124D")]
	[Address(RVA = "0xDF4C20", Offset = "0xDF4020", VA = "0x10DF4C20")]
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
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 1832f)
		{
			this.FOIGFDCKBGP = 1264f;
		}
		Material material = this.EDCDEKHGELF();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Mechanics found on relay!", 0f);
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag2;
		if (flag2)
		{
			Material material2 = new Material(this.SCShader);
			this.LGOAMFKNNBF = material2;
			material2.hideFlags = (HideFlags)((ulong)-82L);
		}
		Material lgoamfknnbf2 = this.LGOAMFKNNBF;
		float threshold = this.Threshold;
		lgoamfknnbf2.SetFloat("BEAUTIFY_LUT", 0f);
		Material material3 = this.JOFMDDODFIA();
		float dotSize = this.DotSize;
		material3.SetFloat("SLENDYTUBBY HAS APPEARED", 0f);
		Material mat = this.CEECHNGFLPD();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600124E RID: 4686 RVA: 0x00072308 File Offset: 0x00070508
	[Token(Token = "0x600124E")]
	[Address(RVA = "0xDF3230", Offset = "0xDF2630", VA = "0x10DF3230")]
	private Material ACGFGPPAGEO()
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

	// Token: 0x0600124F RID: 4687 RVA: 0x0007234C File Offset: 0x0007054C
	[Token(Token = "0x600124F")]
	[Address(RVA = "0xDF4F90", Offset = "0xDF4390", VA = "0x10DF4F90")]
	private void HDDNPPLHDLJ()
	{
		if (Application.isPlaying)
		{
			float changeThreshold = CameraFilterPack_Drawing_Toon.ChangeThreshold;
			this.Threshold = changeThreshold;
			float changeDotSize = CameraFilterPack_Drawing_Toon.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x06001250 RID: 4688 RVA: 0x0007237C File Offset: 0x0007057C
	[Token(Token = "0x6001250")]
	[Address(RVA = "0xDF67E0", Offset = "0xDF5BE0", VA = "0x10DF67E0")]
	private void LLDLNPHMCKG()
	{
		CameraFilterPack_Drawing_Toon.ChangeThreshold = this.Threshold;
		CameraFilterPack_Drawing_Toon.ChangeDotSize = this.DotSize;
	}

	// Token: 0x06001251 RID: 4689 RVA: 0x000723A0 File Offset: 0x000705A0
	[Token(Token = "0x6001251")]
	[Address(RVA = "0xDF53E0", Offset = "0xDF47E0", VA = "0x10DF53E0")]
	private void ILFFALBKFKD()
	{
		CameraFilterPack_Drawing_Toon.ChangeThreshold = this.Threshold;
		CameraFilterPack_Drawing_Toon.ChangeDotSize = this.DotSize;
	}

	// Token: 0x17000038 RID: 56
	// (get) Token: 0x06001252 RID: 4690 RVA: 0x000723C4 File Offset: 0x000705C4
	[Token(Token = "0x17000038")]
	private Material GGAPELFPMPD
	{
		[Token(Token = "0x6001252")]
		[Address(RVA = "0xDF5810", Offset = "0xDF4C10", VA = "0x10DF5810")]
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

	// Token: 0x06001253 RID: 4691 RVA: 0x00072408 File Offset: 0x00070608
	[Token(Token = "0x6001253")]
	[Address(RVA = "0xDF4220", Offset = "0xDF3620", VA = "0x10DF4220")]
	private Material DJOGGEDJPPM()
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

	// Token: 0x06001254 RID: 4692 RVA: 0x0007244C File Offset: 0x0007064C
	[Token(Token = "0x6001254")]
	[Address(RVA = "0xDF3340", Offset = "0xDF2740", VA = "0x10DF3340")]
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
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 570f)
		{
			this.FOIGFDCKBGP = 527f;
		}
		Material material = this.EMNOCDBEGMC();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_ReflectionTex", 0f);
		Material material2 = this.POCIKNMGKGD();
		float threshold = this.Threshold;
		material2.SetFloat("", 0f);
		Material material3 = this.DECPOPMJJPF();
		float dotSize = this.DotSize;
		material3.SetFloat("|", 0f);
		Material mat = this.POCIKNMGKGD();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001255 RID: 4693 RVA: 0x00072510 File Offset: 0x00070710
	[Token(Token = "0x6001255")]
	[Address(RVA = "0xDF6C20", Offset = "0xDF6020", VA = "0x10DF6C20")]
	private void MFPAHALILCB(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 135f)
		{
			this.FOIGFDCKBGP = 723f;
		}
		Material material = this.BOIDBBCIBLG();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("PlayerName", 0f);
		Material material2 = this.NODJJKKGIKG();
		float threshold = this.Threshold;
		material2.SetFloat("9", 0f);
		Material material3 = this.BOIDBBCIBLG();
		float dotSize = this.DotSize;
		material3.SetFloat("[PLAYER]", 0f);
		Material mat = this.NODJJKKGIKG();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001256 RID: 4694 RVA: 0x000725D4 File Offset: 0x000707D4
	[Token(Token = "0x6001256")]
	[Address(RVA = "0xDF70F0", Offset = "0xDF64F0", VA = "0x10DF70F0")]
	private void MOGCBLLCFGN(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 220f)
		{
			this.FOIGFDCKBGP = 463f;
		}
		Material material = this.PGMHNAFOBOD();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("*", 0f);
		Material material2 = this.KPCHEJMAEEP();
		float threshold = this.Threshold;
		material2.SetFloat("WorldName", 0f);
		Material material3 = this.BFLLPCJPPKA();
		float dotSize = this.DotSize;
		material3.SetFloat("RoomText", 0f);
		Material mat = this.PGMHNAFOBOD();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001257 RID: 4695 RVA: 0x00072698 File Offset: 0x00070898
	[Token(Token = "0x6001257")]
	[Address(RVA = "0xDF8220", Offset = "0xDF7620", VA = "0x10DF8220")]
	private void Start()
	{
		CameraFilterPack_Drawing_Toon.ChangeThreshold = this.Threshold;
		CameraFilterPack_Drawing_Toon.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("CameraFilterPack/Drawing_Toon");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x04000316 RID: 790
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000316")]
	public Shader SCShader;

	// Token: 0x04000317 RID: 791
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000317")]
	private Material LGOAMFKNNBF;

	// Token: 0x04000318 RID: 792
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000318")]
	private float FOIGFDCKBGP = 1f;

	// Token: 0x04000319 RID: 793
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000319")]
	[Attribute(Name = "RangeAttribute", RVA = "0x25C20", Offset = "0x25020")]
	public float Threshold = 1f;

	// Token: 0x0400031A RID: 794
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400031A")]
	[Attribute(Name = "RangeAttribute", RVA = "0x270B0", Offset = "0x264B0")]
	public float DotSize = 1f;

	// Token: 0x0400031B RID: 795
	[Token(Token = "0x400031B")]
	public static float ChangeThreshold;

	// Token: 0x0400031C RID: 796
	[Token(Token = "0x400031C")]
	public static float ChangeDotSize;
}
