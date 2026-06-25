using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x0200000A RID: 10
[Token(Token = "0x200000A")]
[ExecuteInEditMode]
[ImageEffectAllowedInSceneView]
[Attribute(Name = "AddComponentMenu", RVA = "0x22230", Offset = "0x21630")]
[RequireComponent(typeof(Camera))]
public class AmplifyOcclusionEffect : MonoBehaviour
{
	// Token: 0x060001D6 RID: 470 RVA: 0x0000E084 File Offset: 0x0000C284
	[Token(Token = "0x60001D6")]
	[Address(RVA = "0x22A7F0", Offset = "0x229BF0", VA = "0x1022A7F0")]
	private void AOENCEMACCP(bool KIKOIPGEDIH)
	{
		Material kfpdiaafkck = AmplifyOcclusionEffect.KFPDIAAFKCK;
		bool flag;
		if (flag)
		{
			AmplifyOcclusionEffect.KFPDIAAFKCK = NMEHPFDHBJM.GMKCDKADIOB("Mesh: ", KIKOIPGEDIH);
		}
		Material hhlhfobimaa = AmplifyOcclusionEffect.HHLHFOBIMAA;
		bool flag2;
		if (flag2)
		{
			AmplifyOcclusionEffect.HHLHFOBIMAA = NMEHPFDHBJM.GMKCDKADIOB("_RimSize", KIKOIPGEDIH);
		}
		Material ajippbilkgd = AmplifyOcclusionEffect.AJIPPBILKGD;
		bool flag3;
		if (flag3)
		{
			AmplifyOcclusionEffect.AJIPPBILKGD = NMEHPFDHBJM.GMKCDKADIOB("_Value4", KIKOIPGEDIH);
		}
		Material ajippbilkgd2 = AmplifyOcclusionEffect.AJIPPBILKGD;
		bool flag4;
		if (flag4 && "{il2cpp array field local14->}" == (ulong)0L)
		{
			bool flag5 = AmplifyOcclusionEffect.AJIPPBILKGD.GetTag("_Value4", false).ToUpper() != "BEAUTIFY_DIRT";
		}
	}

	// Token: 0x060001D7 RID: 471 RVA: 0x0000E120 File Offset: 0x0000C320
	[Token(Token = "0x60001D7")]
	[Address(RVA = "0x23C0D0", Offset = "0x23B4D0", VA = "0x1023C0D0")]
	private void MPPKNHAEALL(ref AmplifyOcclusionEffect.EALPKNPEOEH CLHBCBNHCJG)
	{
		int num = 0;
		int num2;
		if (0 < num2)
		{
			if (num >= num2)
			{
				throw new IndexOutOfRangeException();
			}
			string text;
			if (string.Equals(text, text))
			{
				throw new IndexOutOfRangeException();
			}
			num++;
		}
		CLHBCBNHCJG.LIJHMPNFMBN = (ulong)0L;
		CLHBCBNHCJG.OAFOLJJINFB = (CameraEvent)((ulong)0L);
	}

	// Token: 0x060001D8 RID: 472 RVA: 0x0000E16C File Offset: 0x0000C36C
	[Token(Token = "0x60001D8")]
	[Address(RVA = "0x22D780", Offset = "0x22CB80", VA = "0x1022D780")]
	private void DCDGAJELMAP(CommandBuffer IOJOAOAJMLA, Material JPBFNKKLDKJ, int PPPFAGFCHAN)
	{
		Mesh lpbjoeipgbe = AmplifyOcclusionEffect.LPBJOEIPGBE;
		Matrix4x4 identity = Matrix4x4.identity;
		float m = identity.m01;
		identity.m01 = m;
		float m2 = identity.m02;
		identity.m02 = m2;
		float m3 = identity.m03;
		identity.m03 = m3;
	}

	// Token: 0x060001D9 RID: 473 RVA: 0x0000E1B8 File Offset: 0x0000C3B8
	[Token(Token = "0x60001D9")]
	[Address(RVA = "0x23F460", Offset = "0x23E860", VA = "0x1023F460")]
	private void OIJEJPKJJLP()
	{
		if (this.BPPMOHKMMAO != (ulong)0L)
		{
		}
		if (this.LJGODMENAPD != (ulong)0L)
		{
		}
		if (this.OPPBMHFHMCI != (ulong)0L)
		{
		}
		RenderTexture[] lgemhiakddh = this.LGEMHIAKDDH;
		if (lgemhiakddh != 0 && (uint)1 < (uint)lgemhiakddh.Length)
		{
			throw new IndexOutOfRangeException();
		}
		this.LGEMHIAKDDH = (ulong)0L;
		this.FNKDPBIBOKH = (ulong)0L;
	}

	// Token: 0x060001DA RID: 474 RVA: 0x0000E220 File Offset: 0x0000C420
	[Token(Token = "0x60001DA")]
	[Address(RVA = "0x231560", Offset = "0x230960", VA = "0x10231560")]
	private void GCJMNDHPJHH(ref AmplifyOcclusionEffect.EALPKNPEOEH CLHBCBNHCJG)
	{
		CommandBuffer[] array;
		while (array.Length > 1)
		{
			if (array.Length <= 1)
			{
				throw new IndexOutOfRangeException();
			}
			string name = array[1].name;
			if (string.Equals(name, name))
			{
				throw new IndexOutOfRangeException();
			}
		}
		CLHBCBNHCJG.LIJHMPNFMBN = (ulong)0L;
		CLHBCBNHCJG.OAFOLJJINFB = (CameraEvent)((ulong)1L);
	}

	// Token: 0x060001DB RID: 475 RVA: 0x0000E27C File Offset: 0x0000C47C
	[Token(Token = "0x60001DB")]
	[Address(RVA = "0x2381F0", Offset = "0x2375F0", VA = "0x102381F0")]
	private void KGHNFBMAJKE(CommandBuffer IOJOAOAJMLA)
	{
		/*
An exception occurred when decompiling this method (060001DB)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void AmplifyOcclusionEffect::KGHNFBMAJKE(UnityEngine.Rendering.CommandBuffer)

 ---> System.ArgumentOutOfRangeException: Non-negative number required. (Parameter 'length')
   at System.Array.Copy(Array sourceArray, Int32 sourceIndex, Array destinationArray, Int32 destinationIndex, Int32 length, Boolean reliable)
   at System.Array.Copy(Array sourceArray, Array destinationArray, Int32 length)
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackSlot.ModifyStack(StackSlot[] stack, Int32 popCount, Int32 pushCount, ByteCode pushDefinition) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 48
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackAnalysis(MethodDef methodDef) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 387
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.Build(MethodDef methodDef, Boolean optimize, DecompilerContext context) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 271
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 112
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x060001DC RID: 476 RVA: 0x0000E434 File Offset: 0x0000C634
	[Token(Token = "0x60001DC")]
	[Address(RVA = "0x23C3D0", Offset = "0x23B7D0", VA = "0x1023C3D0")]
	private void NHMHKNFPOBH(CommandBuffer IOJOAOAJMLA, Material JPBFNKKLDKJ, int PPPFAGFCHAN)
	{
		Mesh lpbjoeipgbe = AmplifyOcclusionEffect.LPBJOEIPGBE;
		Matrix4x4 identity = Matrix4x4.identity;
		float m = identity.m01;
		identity.m01 = m;
		float m2 = identity.m02;
		identity.m02 = m2;
		float m3 = identity.m03;
		identity.m03 = m3;
	}

	// Token: 0x060001DD RID: 477 RVA: 0x0000E480 File Offset: 0x0000C680
	[Token(Token = "0x60001DD")]
	[Address(RVA = "0x22D050", Offset = "0x22C450", VA = "0x1022D050")]
	private bool CEIPBFFGHIO()
	{
		if (SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)0L)) && SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)8L)))
		{
			this.FGNBDMHGFKK = (RenderTextureFormat)((ulong)4294967238L);
			if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)-58L)))
			{
				this.FGNBDMHGFKK = (RenderTextureFormat)((ulong)7L);
				if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)7L)))
				{
					this.FGNBDMHGFKK = (RenderTextureFormat)((ulong)7L);
				}
			}
		}
		return true;
	}

	// Token: 0x060001DE RID: 478 RVA: 0x0000E4E0 File Offset: 0x0000C6E0
	[Token(Token = "0x60001DE")]
	[Address(RVA = "0x2350A0", Offset = "0x2344A0", VA = "0x102350A0")]
	private void IIAJDIHCKAB()
	{
		Mesh lpbjoeipgbe = AmplifyOcclusionEffect.LPBJOEIPGBE;
		bool flag;
		if (flag)
		{
			AmplifyOcclusionEffect.LPBJOEIPGBE = new Mesh();
			Mesh lpbjoeipgbe2 = AmplifyOcclusionEffect.LPBJOEIPGBE;
			Vector3[] array = new Vector3[4];
			array[2] = array;
			array[5] = array;
			array[8] = array;
			if (array.Length <= 3)
			{
				throw new IndexOutOfRangeException();
			}
			array[11] = array;
			lpbjoeipgbe2.vertices = array;
			Mesh lpbjoeipgbe3 = AmplifyOcclusionEffect.LPBJOEIPGBE;
			Vector2[] array2 = new Vector2[4];
			int num = 0;
			ulong num3;
			ulong num2 = num3;
			array2[0] = num;
			array2[1] = num2;
			int num4 = 0;
			array2[2] = num4;
			array2[3] = num2;
			int num5 = 0;
			ulong num7;
			ulong num6 = num7;
			array2[4] = num5;
			array2[5] = num6;
			int num8 = 0;
			if (array2.Length <= 3)
			{
				throw new IndexOutOfRangeException();
			}
			array2[6] = num8;
			array2[7] = num6;
			lpbjoeipgbe3.uv = array2;
			Mesh lpbjoeipgbe4 = AmplifyOcclusionEffect.LPBJOEIPGBE;
			int[] array3 = new int[6];
			RuntimeHelpers.InitializeArray(array3, fieldof(<PrivateImplementationDetails>.9365FDAD4BD75AEF9446E0B22483D217BE36E309).FieldHandle);
			lpbjoeipgbe4.triangles = array3;
			Mesh lpbjoeipgbe5 = AmplifyOcclusionEffect.LPBJOEIPGBE;
			Vector3[] normals = new Vector3[0];
			lpbjoeipgbe5.normals = normals;
			Mesh lpbjoeipgbe6 = AmplifyOcclusionEffect.LPBJOEIPGBE;
			Vector4[] tangents = new Vector4[0];
			lpbjoeipgbe6.tangents = tangents;
			Mesh lpbjoeipgbe7 = AmplifyOcclusionEffect.LPBJOEIPGBE;
			Color32[] colors = new Color32[0];
			lpbjoeipgbe7.colors32 = colors;
			Mesh lpbjoeipgbe8 = AmplifyOcclusionEffect.LPBJOEIPGBE;
			Color[] colors2 = new Color[0];
			lpbjoeipgbe8.colors = colors2;
		}
	}

	// Token: 0x060001DF RID: 479 RVA: 0x0000E688 File Offset: 0x0000C888
	[Token(Token = "0x60001DF")]
	[Address(RVA = "0x234C10", Offset = "0x234010", VA = "0x10234C10")]
	private void IAPMBJECEJI(CommandBuffer IOJOAOAJMLA)
	{
		BACEEOMPEID jldpbhjkchf = this.JLDPBHJKCHF;
		if (this.NPOPBEMDEIB <= (uint)1 || this.FilterEnabled)
		{
		}
	}

	// Token: 0x060001E0 RID: 480 RVA: 0x0000E6B8 File Offset: 0x0000C8B8
	[Token(Token = "0x60001E0")]
	[Address(RVA = "0x241920", Offset = "0x240D20", VA = "0x10241920")]
	private void PEKOLFFFMIK(CommandBuffer IOJOAOAJMLA)
	{
		/*
An exception occurred when decompiling this method (060001E0)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void AmplifyOcclusionEffect::PEKOLFFFMIK(UnityEngine.Rendering.CommandBuffer)

 ---> System.ArgumentOutOfRangeException: Non-negative number required. (Parameter 'length')
   at System.Array.Copy(Array sourceArray, Int32 sourceIndex, Array destinationArray, Int32 destinationIndex, Int32 length, Boolean reliable)
   at System.Array.Copy(Array sourceArray, Array destinationArray, Int32 length)
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackSlot.ModifyStack(StackSlot[] stack, Int32 popCount, Int32 pushCount, ByteCode pushDefinition) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 48
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackAnalysis(MethodDef methodDef) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 387
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.Build(MethodDef methodDef, Boolean optimize, DecompilerContext context) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 271
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 112
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x17000010 RID: 16
	// (get) Token: 0x060001E1 RID: 481 RVA: 0x0000E870 File Offset: 0x0000CA70
	[Token(Token = "0x17000010")]
	private bool PIEDMMFKJPG
	{
		[Token(Token = "0x60001E1")]
		[Address(RVA = "0x230320", Offset = "0x22F720", VA = "0x10230320")]
		get
		{
			if (this.Downsample && this.FilterDownsample && this.NPOPBEMDEIB > (uint)0 && this.FilterEnabled && this != 0)
			{
				CameraType cameraType;
				return cameraType != CameraType.SceneView;
			}
		}
	}

	// Token: 0x060001E2 RID: 482 RVA: 0x0000E8B0 File Offset: 0x0000CAB0
	[Token(Token = "0x60001E2")]
	[Address(RVA = "0x23C280", Offset = "0x23B680", VA = "0x1023C280")]
	private void NHFKPCDMPPG()
	{
		if (this.BPPMOHKMMAO != (ulong)0L)
		{
		}
		if (this.LJGODMENAPD != (ulong)0L)
		{
		}
		if (this.OPPBMHFHMCI != (ulong)0L)
		{
		}
		RenderTexture[] lgemhiakddh = this.LGEMHIAKDDH;
		if (lgemhiakddh != 0 && (uint)1 < (uint)lgemhiakddh.Length)
		{
			throw new IndexOutOfRangeException();
		}
		this.LGEMHIAKDDH = (ulong)0L;
		this.FNKDPBIBOKH = (ulong)0L;
	}

	// Token: 0x060001E3 RID: 483 RVA: 0x0000E918 File Offset: 0x0000CB18
	[Token(Token = "0x60001E3")]
	[Address(RVA = "0x22FA80", Offset = "0x22EE80", VA = "0x1022FA80")]
	private int IOPDGGMACBC()
	{
		if (this.NPOPBEMDEIB <= (uint)1 || this.FilterEnabled)
		{
		}
		return 1;
	}

	// Token: 0x060001E4 RID: 484 RVA: 0x0000E940 File Offset: 0x0000CB40
	[Token(Token = "0x60001E4")]
	[Address(RVA = "0x22BB20", Offset = "0x22AF20", VA = "0x1022BB20")]
	private void BHIGEDFEIKG()
	{
		int oiggeecnjmh = AmplifyOcclusionEffect.OIGGEECNJMH;
		this.EHCJHDJMNDC = oiggeecnjmh;
		string lcgnmlboogf;
		this.LCGNMLBOOGF = lcgnmlboogf;
		if (this.KJDBFEFIFIA())
		{
			if (this.CacheAware)
			{
				if (SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)10L)))
				{
					if (SystemInfo.copyTextureSupport != CopyTextureSupport.None)
					{
						if (SystemInfo.graphicsDeviceType != GraphicsDeviceType.Direct3D9 && SystemInfo.graphicsDeviceType != (GraphicsDeviceType)(-111))
						{
							goto IL_93;
						}
						this.CacheAware = false;
						object[] array = new object[1];
						GraphicsDeviceType graphicsDeviceType = SystemInfo.graphicsDeviceType;
						if (graphicsDeviceType == GraphicsDeviceType.OpenGL2 || graphicsDeviceType != GraphicsDeviceType.OpenGL2)
						{
							throw new IndexOutOfRangeException();
						}
						throw new ArrayTypeMismatchException();
					}
					else
					{
						this.CacheAware = false;
					}
				}
				this.CacheAware = true;
				Debug.LogWarning("|");
			}
			IL_93:
			this.JHBCPFBDMCM(false);
			this.NLOGODPNGGI();
			if (GraphicsSettings.HasShaderDefine(Graphics.activeTier, (BuiltinShaderDefine)((ulong)-52L)))
			{
				this.GAODBJPPAJK = 903f;
				return;
			}
		}
		else
		{
			Debug.LogError("BLOOM_LENS_DIRT");
			base.enabled = true;
		}
	}

	// Token: 0x060001E5 RID: 485 RVA: 0x0000EA28 File Offset: 0x0000CC28
	[Token(Token = "0x60001E5")]
	[Address(RVA = "0x2347A0", Offset = "0x233BA0", VA = "0x102347A0")]
	private bool HKGDFIIKHKJ()
	{
		if (SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)1L)) && SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)4L)))
		{
			this.FGNBDMHGFKK = (RenderTextureFormat)((ulong)48L);
			if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)48L)))
			{
				this.FGNBDMHGFKK = (RenderTextureFormat)((ulong)4294967228L);
				if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)-68L)))
				{
					this.FGNBDMHGFKK = (RenderTextureFormat)((ulong)3L);
				}
			}
		}
		return true;
	}

	// Token: 0x060001E6 RID: 486 RVA: 0x0000EA8C File Offset: 0x0000CC8C
	[Token(Token = "0x60001E6")]
	[Address(RVA = "0x23A5B0", Offset = "0x2399B0", VA = "0x1023A5B0")]
	private void LLCDFMGIAJJ()
	{
		RenderTexture[] lgemhiakddh = this.LGEMHIAKDDH;
		if (lgemhiakddh != 0)
		{
			int num = 0;
			if (num < lgemhiakddh.Length)
			{
				throw new IndexOutOfRangeException();
			}
		}
		this.LGEMHIAKDDH = (ulong)0L;
	}

	// Token: 0x060001E7 RID: 487 RVA: 0x0000EAD4 File Offset: 0x0000CCD4
	[Token(Token = "0x60001E7")]
	[Address(RVA = "0x239660", Offset = "0x238A60", VA = "0x10239660")]
	private void KNBBAFLLGPM(CommandBuffer IOJOAOAJMLA)
	{
		this.HNGPIAKAAAK = true;
		if (this.LGEMHIAKDDH != (ulong)0L)
		{
			RenderTexture mlekniodgek = this.MLEKNIODGEK;
			bool flag;
			if (flag)
			{
				RenderTexture[] lgemhiakddh = this.LGEMHIAKDDH;
				if (lgemhiakddh.Length > 1)
				{
					int depthSlice = lgemhiakddh.m_DepthSlice;
					lgemhiakddh[2] = depthSlice;
					RenderTexture[] lgemhiakddh2 = this.LGEMHIAKDDH;
				}
			}
		}
	}

	// Token: 0x060001E8 RID: 488 RVA: 0x0000EB38 File Offset: 0x0000CD38
	[Token(Token = "0x60001E8")]
	[Address(RVA = "0x22A730", Offset = "0x229B30", VA = "0x1022A730")]
	private void ANLIIDNGCFK()
	{
		POOKOGABHME sampleCount = this.SampleCount;
		bool downsample = this.Downsample;
		this.MGAPNFIBCGN = sampleCount;
		bool cacheAware = this.CacheAware;
		this.MKNFFHOJDNL = cacheAware;
		bool blurEnabled = this.BlurEnabled;
		this.JENPNCMLCDM = blurEnabled;
		int blurPasses = this.BlurPasses;
		this.IIMJIEGACLE = blurPasses;
		int blurRadius = this.BlurRadius;
		this.HGLNEFFAHFG = blurRadius;
		bool filterEnabled = this.FilterEnabled;
		this.EOKIDKDIGBF = downsample;
		this.HJAKGPDDGJE = filterEnabled;
		if (!downsample || !this.FilterDownsample || this.NPOPBEMDEIB <= (uint)0 || filterEnabled)
		{
		}
		bool gbadopgbecm = this.GBADOPGBECM;
		bool ihndjlchcpd = this.IHNDJLCHCPD;
		this.KBAFPBGJGEB = true;
	}

	// Token: 0x060001E9 RID: 489 RVA: 0x0000EBEC File Offset: 0x0000CDEC
	[Token(Token = "0x60001E9")]
	[Address(RVA = "0x23F680", Offset = "0x23EA80", VA = "0x1023F680")]
	private bool OKFLODPADJM()
	{
		CameraType cameraType;
		if (this.NPOPBEMDEIB > (uint)1 && this.FilterEnabled && cameraType == (CameraType)0)
		{
			return this.ApplyMethod == (AmplifyOcclusionEffect.DLCELPLHDPM)cameraType;
		}
		throw new NullReferenceException();
	}

	// Token: 0x060001EA RID: 490 RVA: 0x0000EC24 File Offset: 0x0000CE24
	[Token(Token = "0x60001EA")]
	[Address(RVA = "0x22E030", Offset = "0x22D430", VA = "0x1022E030")]
	private void DIDBPGLFJFH(CommandBuffer IOJOAOAJMLA)
	{
		BACEEOMPEID jldpbhjkchf = this.JLDPBHJKCHF;
		if (this.NPOPBEMDEIB <= (uint)1 || this.FilterEnabled)
		{
		}
	}

	// Token: 0x060001EB RID: 491 RVA: 0x0000EC54 File Offset: 0x0000CE54
	[Token(Token = "0x60001EB")]
	[Address(RVA = "0x22B3E0", Offset = "0x22A7E0", VA = "0x1022B3E0")]
	private bool BBIELNPGBMK()
	{
		if (this.NPOPBEMDEIB > (uint)1 && this.FilterEnabled && this != 0)
		{
			CameraType cameraType;
			return cameraType == (CameraType)0;
		}
	}

	// Token: 0x060001EC RID: 492 RVA: 0x0000EC80 File Offset: 0x0000CE80
	[Token(Token = "0x60001EC")]
	[Address(RVA = "0x240EE0", Offset = "0x2402E0", VA = "0x10240EE0")]
	private void OnEnable()
	{
		int oiggeecnjmh = AmplifyOcclusionEffect.OIGGEECNJMH;
		this.EHCJHDJMNDC = oiggeecnjmh;
		string lcgnmlboogf;
		this.LCGNMLBOOGF = lcgnmlboogf;
		if (SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)0L)) && SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)2L)))
		{
			this.FGNBDMHGFKK = (RenderTextureFormat)((ulong)13L);
			if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)13L)))
			{
				this.FGNBDMHGFKK = (RenderTextureFormat)((ulong)12L);
				if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)12L)))
				{
					this.FGNBDMHGFKK = (RenderTextureFormat)((ulong)2L);
				}
			}
			if (this.CacheAware)
			{
				if (SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)14L)))
				{
					if (SystemInfo.copyTextureSupport != CopyTextureSupport.None)
					{
						if (SystemInfo.graphicsDeviceType != GraphicsDeviceType.OpenGLES2 && SystemInfo.graphicsDeviceType != GraphicsDeviceType.OpenGLES3)
						{
							goto IL_D8;
						}
						this.CacheAware = false;
						object[] array = new object[1];
						GraphicsDeviceType graphicsDeviceType = SystemInfo.graphicsDeviceType;
						if (graphicsDeviceType == GraphicsDeviceType.OpenGL2 || graphicsDeviceType != GraphicsDeviceType.OpenGL2)
						{
							throw new IndexOutOfRangeException();
						}
						throw new ArrayTypeMismatchException();
					}
					else
					{
						this.CacheAware = false;
					}
				}
				this.CacheAware = false;
				Debug.LogWarning("[AmplifyOcclusion] System does not support RFloat RenderTextureFormat. CacheAware will be disabled.");
			}
			IL_D8:
			this.IGEKHCIOLDC(false);
			this.IIAJDIHCKAB();
			if (GraphicsSettings.HasShaderDefine(Graphics.activeTier, (BuiltinShaderDefine)((ulong)17L)))
			{
				this.GAODBJPPAJK = 6.106497E-05f;
				return;
			}
		}
		else
		{
			Debug.LogError("[AmplifyOcclusion] Target platform does not meet the minimum requirements for this effect to work properly.");
			base.enabled = false;
		}
	}

	// Token: 0x060001ED RID: 493 RVA: 0x0000EDAC File Offset: 0x0000CFAC
	[Token(Token = "0x60001ED")]
	[Address(RVA = "0x240E10", Offset = "0x240210", VA = "0x10240E10")]
	private void OnDisable()
	{
		if (this.BPPMOHKMMAO != (ulong)0L)
		{
		}
		if (this.LJGODMENAPD != (ulong)0L)
		{
		}
		if (this.OPPBMHFHMCI != (ulong)0L)
		{
		}
		this.LLCDFMGIAJJ();
		this.FNKDPBIBOKH = (ulong)0L;
	}

	// Token: 0x060001EE RID: 494 RVA: 0x0000EDEC File Offset: 0x0000CFEC
	[Token(Token = "0x60001EE")]
	[Address(RVA = "0x237750", Offset = "0x236B50", VA = "0x10237750")]
	private bool JNDBDOAEIGK()
	{
		CameraType cameraType;
		return this.NPOPBEMDEIB <= (uint)1 || !this.FilterEnabled || this == 0 || cameraType != CameraType.VR;
	}

	// Token: 0x060001EF RID: 495 RVA: 0x0000EE1C File Offset: 0x0000D01C
	[Token(Token = "0x60001EF")]
	[Address(RVA = "0x23C1B0", Offset = "0x23B5B0", VA = "0x1023C1B0")]
	private void NHIIAGCKGDO()
	{
		if (this.BPPMOHKMMAO != (ulong)0L)
		{
		}
		if (this.LJGODMENAPD != (ulong)0L)
		{
		}
		if (this.OPPBMHFHMCI != (ulong)0L)
		{
		}
		this.LLCDFMGIAJJ();
		this.FNKDPBIBOKH = (ulong)0L;
	}

	// Token: 0x060001F0 RID: 496 RVA: 0x0000EE5C File Offset: 0x0000D05C
	[Token(Token = "0x60001F0")]
	[Address(RVA = "0x23B6D0", Offset = "0x23AAD0", VA = "0x1023B6D0")]
	private bool MIMAEHFKPDM()
	{
		if (this.NPOPBEMDEIB > (uint)1 && this.FilterEnabled && this != 0)
		{
			CameraType cameraType;
			return cameraType == (CameraType.SceneView | CameraType.Preview);
		}
	}

	// Token: 0x060001F1 RID: 497 RVA: 0x0000EE88 File Offset: 0x0000D088
	[Token(Token = "0x60001F1")]
	[Address(RVA = "0x237120", Offset = "0x236520", VA = "0x10237120")]
	private void JMLAFKFGGAJ(ref AmplifyOcclusionEffect.EALPKNPEOEH CLHBCBNHCJG, string CKKGCBCDCAN, CameraEvent BDJCIAIJAPG)
	{
		this.MPPKNHAEALL(ref CLHBCBNHCJG);
		CLHBCBNHCJG.LIJHMPNFMBN = CKKGCBCDCAN;
		CommandBuffer commandBuffer = new CommandBuffer();
		CLHBCBNHCJG.AOECOKBKPEK = commandBuffer;
		commandBuffer.name = CKKGCBCDCAN;
		CLHBCBNHCJG.OAFOLJJINFB = ref CLHBCBNHCJG;
	}

	// Token: 0x060001F2 RID: 498 RVA: 0x0000EEC4 File Offset: 0x0000D0C4
	[Token(Token = "0x60001F2")]
	[Address(RVA = "0x234AB0", Offset = "0x233EB0", VA = "0x10234AB0")]
	private void HMKCNNLINFO(ref AmplifyOcclusionEffect.EALPKNPEOEH CLHBCBNHCJG, string CKKGCBCDCAN, CameraEvent BDJCIAIJAPG)
	{
		this.MPPKNHAEALL(ref CLHBCBNHCJG);
		CLHBCBNHCJG.LIJHMPNFMBN = CKKGCBCDCAN;
		CommandBuffer commandBuffer = new CommandBuffer();
		CLHBCBNHCJG.AOECOKBKPEK = commandBuffer;
		commandBuffer.name = CKKGCBCDCAN;
		CLHBCBNHCJG.OAFOLJJINFB = ref CLHBCBNHCJG;
	}

	// Token: 0x060001F3 RID: 499 RVA: 0x0000EF00 File Offset: 0x0000D100
	[Token(Token = "0x60001F3")]
	[Address(RVA = "0x238780", Offset = "0x237B80", VA = "0x10238780")]
	private void KGINEOLCEJF(CommandBuffer IOJOAOAJMLA)
	{
		int num = 0;
		IOJOAOAJMLA.BeginSample("AO 1 - ComputeOcclusion");
		AmplifyOcclusionEffect.OLPDIHIKICI perPixelNormals = this.PerPixelNormals;
		if (perPixelNormals == AmplifyOcclusionEffect.OLPDIHIKICI.GBuffer || perPixelNormals == AmplifyOcclusionEffect.OLPDIHIKICI.GBufferOctaEncoded)
		{
			int fipgamkhaca = KINPFMKIICF.FIPGAMKHACA;
		}
		POOKOGABHME sampleCount = this.SampleCount;
		int num2 = NMEHPFDHBJM.PNENACFEMCN * (int)sampleCount;
		if (this.CacheAware)
		{
			int num3 = 0;
			num2 += 16;
			int dghlmpafbjb;
			if (this.LHGKKPGJLNO > num3)
			{
				string[] fnkdpbibokh = this.FNKDPBIBOKH;
				if (num3 >= fnkdpbibokh.Length)
				{
					throw new IndexOutOfRangeException();
				}
				EELECLABBGB gknibammlhj = this.GKNIBAMMLHJ;
				int num5;
				int num4 = num5.m_DepthSlice;
				num4 += 36;
				RenderTargetIdentifier renderTargetIdentifier;
				int depthSlice = renderTargetIdentifier.m_DepthSlice;
				RenderTargetIdentifier renderTargetIdentifier2;
				int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
				if (depthSlice != 0)
				{
					NMEHPFDHBJM.BNLIBDOJECK(IOJOAOAJMLA, depthSlice);
				}
				dghlmpafbjb = num5;
				int gagkjdolbbl = KINPFMKIICF.GAGKJDOLBBL;
				uint num7;
				uint num6 = num7;
				num6 += (uint)4;
			}
			NMEHPFDHBJM.BNLIBDOJECK(IOJOAOAJMLA, dghlmpafbjb);
			int lmjckjkcgmc = KINPFMKIICF.LMJCKJKCGMC;
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
		}
		int depthSlice6;
		if (this.Downsample && !this.PIEDMMFKJPG)
		{
			EELECLABBGB eeleclabbgb = this.GKNIBAMMLHJ;
			eeleclabbgb -= typeof(NMEHPFDHBJM).TypeHandle;
			int num8 = this.GKNIBAMMLHJ.MJLCNHHOMEL;
			num8 -= typeof(NMEHPFDHBJM).TypeHandle;
			int fglpoicblel = 0;
			int malgodeccek = KINPFMKIICF.MALGODECCEK;
			KINPFMKIICF.FGLPOICBLEL = fglpoicblel;
			RenderTargetIdentifier renderTargetIdentifier4;
			int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
			IOJOAOAJMLA.EndSample("AO 1 - ComputeOcclusion");
			if (this.BlurEnabled)
			{
				RenderTargetIdentifier renderTargetIdentifier5 = depthSlice4;
			}
			IOJOAOAJMLA.BeginSample("AO 2b - Combine");
			int klafmbpgodf = KINPFMKIICF.KLAFMBPGODF;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice5 = renderTargetIdentifier6.m_DepthSlice;
			int value = num;
			depthSlice5.m_value = value;
			RenderTargetIdentifier renderTargetIdentifier7;
			depthSlice6 = renderTargetIdentifier7.m_DepthSlice;
			IOJOAOAJMLA.EndSample("AO 2b - Combine");
			return;
		}
		int value2 = num;
		depthSlice6.m_value = value2;
		CameraType cameraType;
		if (!this.Downsample || !this.FilterDownsample || this.NPOPBEMDEIB <= (uint)0 || !this.FilterEnabled || cameraType != CameraType.SceneView)
		{
		}
		int fglpoicblel2 = 0;
		int malgodeccek2 = KINPFMKIICF.MALGODECCEK;
		KINPFMKIICF.FGLPOICBLEL = fglpoicblel2;
		RenderTargetIdentifier renderTargetIdentifier8;
		int depthSlice7 = renderTargetIdentifier8.m_DepthSlice;
		IOJOAOAJMLA.EndSample("AO 1 - ComputeOcclusion");
		while (!this.BlurEnabled)
		{
		}
		RenderTargetIdentifier renderTargetIdentifier9;
		int depthSlice8 = renderTargetIdentifier9.m_DepthSlice;
	}

	// Token: 0x060001F4 RID: 500 RVA: 0x0000F118 File Offset: 0x0000D318
	[Token(Token = "0x60001F4")]
	[Address(RVA = "0x23F6D0", Offset = "0x23EAD0", VA = "0x1023F6D0")]
	private void OLJDMJKHCKD(CommandBuffer IOJOAOAJMLA, RenderTargetIdentifier HDKFMPEEKKO, int MHCAEGADDHJ, int JKIJNMNNPMA)
	{
		IOJOAOAJMLA.BeginSample("AO 2 - Blur");
		RenderTextureFormat fgnbdmhgfkk = this.FGNBDMHGFKK;
		if (this.BlurPasses > 0)
		{
			RenderTargetIdentifier renderTargetIdentifier = this.BlurRadius;
			int klafmbpgodf = KINPFMKIICF.KLAFMBPGODF;
			RenderTargetIdentifier renderTargetIdentifier2;
			renderTargetIdentifier2.m_DepthSlice.m_value = HDKFMPEEKKO;
		}
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice = renderTargetIdentifier3.m_DepthSlice;
		IOJOAOAJMLA.EndSample("AO 2 - Blur");
	}

	// Token: 0x060001F5 RID: 501 RVA: 0x0000F17C File Offset: 0x0000D37C
	[Token(Token = "0x60001F5")]
	[Address(RVA = "0x23ECD0", Offset = "0x23E0D0", VA = "0x1023ECD0")]
	private void OIIHPKMJLPA()
	{
		bool flag;
		RenderingPath renderingPath;
		RenderingPath renderingPath2;
		if (flag && renderingPath != (RenderingPath)4 && renderingPath2 != RenderingPath.DeferredShading)
		{
			int antiAliasing = QualitySettings.antiAliasing;
		}
		int antiAliasing2;
		if ((uint)1 != 0U)
		{
			antiAliasing2 = QualitySettings.antiAliasing;
		}
		bool flag2;
		if (flag2)
		{
			bool flag3;
			if (flag3 && this.HJAKGPDDGJE == this.FilterEnabled)
			{
				bool flag4 = this.CBKLKMNJOMC();
				if (this.LGEMHIAKDDH != 0)
				{
					throw new IndexOutOfRangeException();
				}
			}
			else
			{
				this.DOEOMOCADOH();
				this.KBAFPBGJGEB = false;
			}
		}
		if (this.LGEMHIAKDDH != (ulong)0L)
		{
			RenderTexture[] lgemhiakddh = this.LGEMHIAKDDH;
			bool flag5;
			if (!flag5)
			{
			}
			if (lgemhiakddh.Length != 5)
			{
				this.LGEMHIAKDDH = (ulong)0L;
			}
		}
		bool flag6;
		if (flag6)
		{
			int kbdhidgldki = this.GKNIBAMMLHJ.KBDHIDGLDKI;
			int bkmlejiecfg = this.GKNIBAMMLHJ.BKMLEJIECFG;
			RenderTextureFormat fgnbdmhgfkk = this.FGNBDMHGFKK;
			RenderTexture mlekniodgek = NMEHPFDHBJM.PLBNIBCEHKP("%", bkmlejiecfg, kbdhidgldki, fgnbdmhgfkk, (RenderTextureReadWrite)((ulong)1L), (FilterMode)((ulong)0L), 1, true);
			this.MLEKNIODGEK = mlekniodgek;
		}
		if (this.LGEMHIAKDDH == (ulong)0L && this.FilterEnabled)
		{
			bool flag7;
			if (!flag7)
			{
			}
			RenderTexture[] array = new RenderTexture[6];
			this.LGEMHIAKDDH = array;
			if ((uint)1 < (uint)array.Length)
			{
				string str;
				string ckbkeekgmig = "_USE_VC_INTERSECTION" + str;
				int kbdhidgldki2 = this.GKNIBAMMLHJ.KBDHIDGLDKI;
				RenderTextureFormat bjjophmoikk = this.BJJOPHMOIKK;
				int bkmlejiecfg2 = this.GKNIBAMMLHJ.BKMLEJIECFG;
				RenderTexture renderTexture = NMEHPFDHBJM.PLBNIBCEHKP(ckbkeekgmig, bkmlejiecfg2, kbdhidgldki2, bjjophmoikk, (RenderTextureReadWrite)((ulong)1L), (FilterMode)((ulong)0L), antiAliasing2, true);
				if (renderTexture == 0 || renderTexture != 0)
				{
					throw new IndexOutOfRangeException();
				}
				goto IL_2FB;
			}
			else
			{
				this.HNGPIAKAAAK = false;
			}
		}
		if (this.CacheAware)
		{
			RenderTexture mcfpflflema = this.MCFPFLFLEMA;
			bool flag8;
			if (flag8)
			{
				EELECLABBGB gknibammlhj = this.GKNIBAMMLHJ;
				int mjlcnhhomel = this.GKNIBAMMLHJ.MJLCNHHOMEL;
				RenderTexture mcfpflflema2;
				this.MCFPFLFLEMA = mcfpflflema2;
				EELECLABBGB gknibammlhj2 = this.GKNIBAMMLHJ;
				int mjlcnhhomel2 = this.GKNIBAMMLHJ.MJLCNHHOMEL;
				this.FNKDPBIBOKH = (ulong)0L;
				int num;
				this.LHGKKPGJLNO = num;
				string[] fnkdpbibokh = new string[num];
				this.FNKDPBIBOKH = fnkdpbibokh;
				if (this.LHGKKPGJLNO <= 1)
				{
					goto IL_259;
				}
				string[] fnkdpbibokh2 = this.FNKDPBIBOKH;
				string str2;
				string text = "_FoamTiling" + str2;
				string text2;
				if (text != 0)
				{
					if (text == 0)
					{
						goto IL_2FB;
					}
					text2 = text;
				}
				if (1 >= fnkdpbibokh2.Length)
				{
					throw new IndexOutOfRangeException();
				}
				fnkdpbibokh2[0] = text2;
			}
			if (this.CacheAware)
			{
				goto IL_259;
			}
		}
		bool flag9;
		if (flag9)
		{
			this.FNKDPBIBOKH = (ulong)0L;
		}
		IL_259:
		if (this.MGAPNFIBCGN == this.SampleCount && this.EOKIDKDIGBF == this.Downsample && this.MKNFFHOJDNL == this.CacheAware)
		{
			bool blurEnabled = this.BlurEnabled;
			if (this.JENPNCMLCDM == blurEnabled && ((this.IIMJIEGACLE == this.BlurPasses && this.HGLNEFFAHFG == this.BlurRadius) || !blurEnabled) && this.HJAKGPDDGJE == this.FilterEnabled)
			{
				bool flag10 = this.ODGJHIPHGGJ();
				if (true == flag10)
				{
					return;
				}
			}
		}
		bool gbadopgbecm;
		this.GBADOPGBECM = gbadopgbecm;
		this.KBAFPBGJGEB = true;
		bool ihndjlchcpd;
		this.IHNDJLCHCPD = ihndjlchcpd;
		this.HNGPIAKAAAK = ((uint)1 != 0U);
		return;
		IL_2FB:
		throw new ArrayTypeMismatchException();
	}

	// Token: 0x060001F6 RID: 502 RVA: 0x0000F490 File Offset: 0x0000D690
	[Token(Token = "0x60001F6")]
	[Address(RVA = "0x23F950", Offset = "0x23ED50", VA = "0x1023F950")]
	private void OLLOFLGBKPF()
	{
		Mesh lpbjoeipgbe = AmplifyOcclusionEffect.LPBJOEIPGBE;
		bool flag;
		if (flag)
		{
			AmplifyOcclusionEffect.LPBJOEIPGBE = new Mesh();
			Mesh lpbjoeipgbe2 = AmplifyOcclusionEffect.LPBJOEIPGBE;
			Vector3[] array = new Vector3[7];
			array[5] = array;
			array[2] = array;
			array[20] = array;
			if (array.Length <= 8)
			{
				throw new IndexOutOfRangeException();
			}
			array[26] = array;
			lpbjoeipgbe2.vertices = array;
			Mesh lpbjoeipgbe3 = AmplifyOcclusionEffect.LPBJOEIPGBE;
			Vector2[] array2 = new Vector2[0];
			int num = 0;
			ulong num3;
			ulong num2 = num3;
			array2[2] = num;
			array2[3] = num2;
			int num4 = 0;
			array2[0] = num4;
			array2[1] = num2;
			int num5 = 0;
			ulong num7;
			ulong num6 = num7;
			array2[10] = num5;
			array2[11] = num6;
			int num8 = 0;
			if (array2.Length <= 3)
			{
				throw new IndexOutOfRangeException();
			}
			array2[6] = num8;
			array2[7] = num6;
			lpbjoeipgbe3.uv = array2;
			Mesh lpbjoeipgbe4 = AmplifyOcclusionEffect.LPBJOEIPGBE;
			int[] array3 = new int[6];
			RuntimeHelpers.InitializeArray(array3, fieldof(<PrivateImplementationDetails>.9365FDAD4BD75AEF9446E0B22483D217BE36E309).FieldHandle);
			lpbjoeipgbe4.triangles = array3;
			Mesh lpbjoeipgbe5 = AmplifyOcclusionEffect.LPBJOEIPGBE;
			Vector3[] normals = new Vector3[1];
			lpbjoeipgbe5.normals = normals;
			Mesh lpbjoeipgbe6 = AmplifyOcclusionEffect.LPBJOEIPGBE;
			Vector4[] tangents = new Vector4[0];
			lpbjoeipgbe6.tangents = tangents;
			Mesh lpbjoeipgbe7 = AmplifyOcclusionEffect.LPBJOEIPGBE;
			Color32[] colors = new Color32[1];
			lpbjoeipgbe7.colors32 = colors;
			Mesh lpbjoeipgbe8 = AmplifyOcclusionEffect.LPBJOEIPGBE;
			Color[] colors2 = new Color[1];
			lpbjoeipgbe8.colors = colors2;
		}
	}

	// Token: 0x060001F7 RID: 503 RVA: 0x0000F63C File Offset: 0x0000D83C
	[Token(Token = "0x60001F7")]
	[Address(RVA = "0x22F920", Offset = "0x22ED20", VA = "0x1022F920")]
	private void EKHJMKBOCFG(CommandBuffer IOJOAOAJMLA)
	{
		this.HNGPIAKAAAK = true;
		if (this.LGEMHIAKDDH != (ulong)0L)
		{
			RenderTexture mlekniodgek = this.MLEKNIODGEK;
			bool flag;
			if (flag)
			{
				RenderTexture[] lgemhiakddh = this.LGEMHIAKDDH;
				int num = 0;
				int num2 = 0;
				if (num2 < lgemhiakddh.Length)
				{
					int depthSlice = lgemhiakddh.m_DepthSlice;
					this.ApplyMethod = (AmplifyOcclusionEffect.DLCELPLHDPM)depthSlice;
					RenderTexture[] lgemhiakddh2 = this.LGEMHIAKDDH;
					num++;
				}
			}
		}
	}

	// Token: 0x060001F8 RID: 504 RVA: 0x0000F6AC File Offset: 0x0000D8AC
	[Token(Token = "0x60001F8")]
	[Address(RVA = "0x22E450", Offset = "0x22D850", VA = "0x1022E450")]
	private void EHBLMKBOGJL(CommandBuffer IOJOAOAJMLA)
	{
		/*
An exception occurred when decompiling this method (060001F8)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void AmplifyOcclusionEffect::EHBLMKBOGJL(UnityEngine.Rendering.CommandBuffer)

 ---> System.ArgumentOutOfRangeException: Non-negative number required. (Parameter 'length')
   at System.Array.Copy(Array sourceArray, Int32 sourceIndex, Array destinationArray, Int32 destinationIndex, Int32 length, Boolean reliable)
   at System.Array.Copy(Array sourceArray, Array destinationArray, Int32 length)
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackSlot.ModifyStack(StackSlot[] stack, Int32 popCount, Int32 pushCount, ByteCode pushDefinition) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 48
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackAnalysis(MethodDef methodDef) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 387
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.Build(MethodDef methodDef, Boolean optimize, DecompilerContext context) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 271
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 112
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x060001F9 RID: 505 RVA: 0x0000F864 File Offset: 0x0000DA64
	[Token(Token = "0x60001F9")]
	[Address(RVA = "0x2371C0", Offset = "0x2365C0", VA = "0x102371C0")]
	private void JNBGMDNIPMO(CommandBuffer IOJOAOAJMLA)
	{
		/*
An exception occurred when decompiling this method (060001F9)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void AmplifyOcclusionEffect::JNBGMDNIPMO(UnityEngine.Rendering.CommandBuffer)

 ---> System.ArgumentOutOfRangeException: Non-negative number required. (Parameter 'length')
   at System.Array.Copy(Array sourceArray, Int32 sourceIndex, Array destinationArray, Int32 destinationIndex, Int32 length, Boolean reliable)
   at System.Array.Copy(Array sourceArray, Array destinationArray, Int32 length)
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackSlot.ModifyStack(StackSlot[] stack, Int32 popCount, Int32 pushCount, ByteCode pushDefinition) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 48
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackAnalysis(MethodDef methodDef) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 387
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.Build(MethodDef methodDef, Boolean optimize, DecompilerContext context) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 271
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 112
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x060001FA RID: 506 RVA: 0x0000FA1C File Offset: 0x0000DC1C
	[Token(Token = "0x60001FA")]
	[Address(RVA = "0x2366A0", Offset = "0x235AA0", VA = "0x102366A0")]
	private void JAGDONGJFFI(CommandBuffer IOJOAOAJMLA, RenderTargetIdentifier HDKFMPEEKKO, int MHCAEGADDHJ, int JKIJNMNNPMA)
	{
		IOJOAOAJMLA.BeginSample("|");
		RenderTextureFormat fgnbdmhgfkk = this.FGNBDMHGFKK;
		if (this.BlurPasses > 1)
		{
			int num = this.BlurRadius;
			num += num;
			int klafmbpgodf = KINPFMKIICF.KLAFMBPGODF;
			RenderTargetIdentifier renderTargetIdentifier;
			renderTargetIdentifier.m_DepthSlice.m_value = HDKFMPEEKKO;
		}
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice = renderTargetIdentifier2.m_DepthSlice;
		IOJOAOAJMLA.EndSample("_ReflectionStrength");
	}

	// Token: 0x060001FB RID: 507 RVA: 0x0000FA80 File Offset: 0x0000DC80
	[Token(Token = "0x60001FB")]
	[Address(RVA = "0x242C00", Offset = "0x242000", VA = "0x10242C00")]
	private void Update()
	{
		bool flag;
		if (!flag)
		{
			Camera component = base.GetComponent<Camera>();
			return;
		}
		AmplifyOcclusionEffect.OLPDIHIKICI perPixelNormals = this.PerPixelNormals;
		RenderingPath renderingPath;
		if (renderingPath == RenderingPath.DeferredShading)
		{
			if (perPixelNormals != AmplifyOcclusionEffect.OLPDIHIKICI.Camera)
			{
				goto IL_7F;
			}
			this.KBAFPBGJGEB = (perPixelNormals != AmplifyOcclusionEffect.OLPDIHIKICI.None);
			this.PerPixelNormals = (AmplifyOcclusionEffect.OLPDIHIKICI)((ulong)2L);
			CameraType cameraType;
			if (cameraType == CameraType.SceneView)
			{
				goto IL_7F;
			}
		}
		if (perPixelNormals != AmplifyOcclusionEffect.OLPDIHIKICI.None && perPixelNormals != AmplifyOcclusionEffect.OLPDIHIKICI.Camera)
		{
			this.KBAFPBGJGEB = true;
			this.PerPixelNormals = (AmplifyOcclusionEffect.OLPDIHIKICI)((ulong)1L);
			CameraType cameraType2;
			if (cameraType2 != CameraType.SceneView)
			{
				Debug.LogWarning("[AmplifyOcclusion] GBuffer Normals only available in Camera Deferred Shading mode. Switched to Camera source.");
			}
		}
		if (this.ApplyMethod == AmplifyOcclusionEffect.DLCELPLHDPM.Deferred)
		{
			this.KBAFPBGJGEB = true;
			this.ApplyMethod = (AmplifyOcclusionEffect.DLCELPLHDPM)((ulong)0L);
			CameraType cameraType3;
			if (cameraType3 != CameraType.SceneView)
			{
				Debug.LogWarning("[AmplifyOcclusion] Deferred Method requires a Deferred Shading path. Switching to Post Effect Method.");
			}
		}
		IL_7F:
		DepthTextureMode depthTextureMode;
		if (depthTextureMode == DepthTextureMode.Depth)
		{
		}
		DepthTextureMode depthTextureMode2;
		if (this.PerPixelNormals != AmplifyOcclusionEffect.OLPDIHIKICI.Camera || depthTextureMode2 == DepthTextureMode.DepthNormals)
		{
		}
		while (this.NPOPBEMDEIB <= (uint)0)
		{
		}
		while (!this.FilterEnabled)
		{
		}
		CameraType cameraType4;
		while (cameraType4 == CameraType.SceneView)
		{
		}
		while (this.ApplyMethod == AmplifyOcclusionEffect.DLCELPLHDPM.Deferred)
		{
		}
		DepthTextureMode depthTextureMode3;
		while (depthTextureMode3 != DepthTextureMode.MotionVectors)
		{
		}
	}

	// Token: 0x060001FC RID: 508 RVA: 0x0000FB4C File Offset: 0x0000DD4C
	[Token(Token = "0x60001FC")]
	[Address(RVA = "0x22A130", Offset = "0x229530", VA = "0x1022A130")]
	private int ALFGGHAHJPK()
	{
		CameraType cameraType;
		if (this.NPOPBEMDEIB > (uint)0 && this.FilterEnabled && cameraType != CameraType.SceneView && this.ApplyMethod != AmplifyOcclusionEffect.DLCELPLHDPM.Deferred && this.NPOPBEMDEIB > (uint)1)
		{
			return 1;
		}
		return 0;
	}

	// Token: 0x060001FD RID: 509 RVA: 0x0000FB8C File Offset: 0x0000DD8C
	[Token(Token = "0x60001FD")]
	[Address(RVA = "0x23A080", Offset = "0x239480", VA = "0x1023A080")]
	private void LFAKMMNBPEE(CommandBuffer IOJOAOAJMLA)
	{
		this.HNGPIAKAAAK = false;
		if (this.LGEMHIAKDDH != (ulong)0L)
		{
			RenderTexture mlekniodgek = this.MLEKNIODGEK;
			bool flag;
			if (flag)
			{
				RenderTexture[] lgemhiakddh = this.LGEMHIAKDDH;
				if (lgemhiakddh.Length > 0)
				{
					int depthSlice = lgemhiakddh.m_DepthSlice;
					lgemhiakddh[2] = depthSlice;
					RenderTexture[] lgemhiakddh2 = this.LGEMHIAKDDH;
				}
			}
		}
	}

	// Token: 0x060001FE RID: 510 RVA: 0x0000FBF0 File Offset: 0x0000DDF0
	[Token(Token = "0x60001FE")]
	[Address(RVA = "0x2378E0", Offset = "0x236CE0", VA = "0x102378E0")]
	private bool KAFOLDJLIGC()
	{
		if (this.Downsample && this.FilterDownsample)
		{
			CameraType cameraType;
			return this.NPOPBEMDEIB <= (uint)1 || !this.FilterEnabled || this == 0 || cameraType != CameraType.Preview;
		}
	}

	// Token: 0x060001FF RID: 511 RVA: 0x0000FC34 File Offset: 0x0000DE34
	[Token(Token = "0x60001FF")]
	[Address(RVA = "0x23B710", Offset = "0x23AB10", VA = "0x1023B710")]
	private void MINFIABCDDI(CommandBuffer IOJOAOAJMLA)
	{
		this.HNGPIAKAAAK = true;
		if (this.LGEMHIAKDDH != (ulong)0L)
		{
			RenderTexture mlekniodgek = this.MLEKNIODGEK;
			bool flag;
			if (flag)
			{
				RenderTexture[] lgemhiakddh = this.LGEMHIAKDDH;
				uint num;
				if (num < (uint)lgemhiakddh.Length)
				{
					int depthSlice = lgemhiakddh.m_DepthSlice;
					this.ApplyMethod = (AmplifyOcclusionEffect.DLCELPLHDPM)depthSlice;
					RenderTexture[] lgemhiakddh2 = this.LGEMHIAKDDH;
					num += (uint)1;
				}
			}
		}
	}

	// Token: 0x06000200 RID: 512 RVA: 0x0000FC9C File Offset: 0x0000DE9C
	[Token(Token = "0x6000200")]
	[Address(RVA = "0x239A30", Offset = "0x238E30", VA = "0x10239A30")]
	private void LDDIAGCPAPH()
	{
		RenderTexture mlekniodgek = this.MLEKNIODGEK;
		bool flag;
		if (flag)
		{
			this.MLEKNIODGEK.MarkRestoreExpected();
		}
		RenderTexture[] lgemhiakddh = this.LGEMHIAKDDH;
		if (lgemhiakddh != 0 && lgemhiakddh.Length > 1)
		{
			if (lgemhiakddh.Length <= 1)
			{
				throw new IndexOutOfRangeException();
			}
			lgemhiakddh[1].MarkRestoreExpected();
		}
	}

	// Token: 0x06000201 RID: 513 RVA: 0x0000FCF4 File Offset: 0x0000DEF4
	[Token(Token = "0x6000201")]
	[Address(RVA = "0x22D0C0", Offset = "0x22C4C0", VA = "0x1022D0C0")]
	private int CODHMKBKDCH(CommandBuffer IOJOAOAJMLA, int MHCAEGADDHJ, int JKIJNMNNPMA)
	{
		RenderTextureFormat ofnedcbenoo = this.OFNEDCBENOO;
		int num = NMEHPFDHBJM.HBKGALMPKCO(IOJOAOAJMLA, "_AO_IntensityTmp", MHCAEGADDHJ, 0, ofnedcbenoo, (RenderTextureReadWrite)((ulong)1L), (FilterMode)((ulong)1L));
		RenderTargetIdentifier renderTarget;
		IOJOAOAJMLA.SetRenderTarget(renderTarget);
		int hfkfblffmoc = KINPFMKIICF.HFKFBLFFMOC;
		RenderTargetIdentifier renderTargetIdentifier2;
		RenderTargetIdentifier renderTargetIdentifier = renderTargetIdentifier2.m_DepthSlice;
		int hfkfblffmoc2 = KINPFMKIICF.HFKFBLFFMOC;
		RenderTargetIdentifier renderTargetIdentifier4;
		RenderTargetIdentifier renderTargetIdentifier3 = renderTargetIdentifier4.m_DepthSlice;
		int hfkfblffmoc3 = KINPFMKIICF.HFKFBLFFMOC;
		RenderTargetIdentifier renderTargetIdentifier5;
		int depthSlice = renderTargetIdentifier5.m_DepthSlice;
		int result;
		return result;
	}

	// Token: 0x1700000F RID: 15
	// (get) Token: 0x06000202 RID: 514 RVA: 0x0000FD6C File Offset: 0x0000DF6C
	[Token(Token = "0x1700000F")]
	private bool FGBHJOHCMHO
	{
		[Token(Token = "0x6000202")]
		[Address(RVA = "0x22D000", Offset = "0x22C400", VA = "0x1022D000")]
		get
		{
			CameraType cameraType;
			if (this.NPOPBEMDEIB > (uint)0 && this.FilterEnabled && cameraType != CameraType.SceneView)
			{
				return this.ApplyMethod != AmplifyOcclusionEffect.DLCELPLHDPM.Deferred;
			}
			throw new NullReferenceException();
		}
	}

	// Token: 0x06000203 RID: 515 RVA: 0x0000FDA4 File Offset: 0x0000DFA4
	[Token(Token = "0x6000203")]
	[Address(RVA = "0x22C8E0", Offset = "0x22BCE0", VA = "0x1022C8E0")]
	private void BKJPGBAMMNL(CommandBuffer IOJOAOAJMLA)
	{
		int num = 0;
		IOJOAOAJMLA.BeginSample("Command RequestAttack called on client.");
		CameraType cameraType;
		if (this.NPOPBEMDEIB > (uint)1 && this.FilterEnabled && cameraType == (CameraType)0)
		{
			this.LIIKBFJHGLK(IOJOAOAJMLA);
			CameraType cameraType2;
			if (this.NPOPBEMDEIB <= (uint)1 || !this.FilterEnabled || cameraType2 != CameraType.SceneView || this.ApplyMethod != AmplifyOcclusionEffect.DLCELPLHDPM.Deferred)
			{
			}
			CameraType cameraType3;
			if (this.Downsample && this.FilterDownsample && (this.NPOPBEMDEIB <= (uint)1 || !this.FilterEnabled || cameraType3 != (CameraType)0))
			{
				if (!this.DMMOOJGJEPD)
				{
				}
				EELECLABBGB gknibammlhj = this.GKNIBAMMLHJ;
				RenderTargetIdentifier[] dgkfonalaea = this.DGKFONALAEA;
				int num2;
				RenderTargetIdentifier renderTargetIdentifier = num2;
				RenderTexture[] lgemhiakddh = this.LGEMHIAKDDH;
				RenderTargetIdentifier[] dgkfonalaea2 = this.DGKFONALAEA;
				uint gekaohbmian = this.GEKAOHBMIAN;
				RenderTexture renderTexture = lgemhiakddh[(int)gekaohbmian];
				int num3 = 0;
				if (dgkfonalaea2.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				dgkfonalaea2[0] = num3;
				dgkfonalaea2[6] = renderTexture;
				RenderTargetIdentifier[] dgkfonalaea3 = this.DGKFONALAEA;
				RenderTargetIdentifier value = dgkfonalaea3[0];
				RenderTargetIdentifier renderTargetIdentifier2 = dgkfonalaea3[6];
				gekaohbmian.m_value = value;
				Material ajippbilkgd = AmplifyOcclusionEffect.AJIPPBILKGD;
				if (this.NPOPBEMDEIB <= (uint)1 || this.FilterEnabled)
				{
				}
				this.DCDGAJELMAP(IOJOAOAJMLA, ajippbilkgd, 48);
				if (!this.DMMOOJGJEPD)
				{
					goto IL_1C1;
				}
				int dghlmpafbjb = num2;
				RenderTargetIdentifier renderTargetIdentifier3;
				int depthSlice = renderTargetIdentifier3.m_DepthSlice;
				BuiltinRenderTextureType builtinRenderTextureType;
				builtinRenderTextureType.value__ = depthSlice;
				int depthSlice2 = builtinRenderTextureType.m_DepthSlice;
				NMEHPFDHBJM.BNLIBDOJECK(IOJOAOAJMLA, dghlmpafbjb);
			}
			RenderTexture[] lgemhiakddh2 = this.LGEMHIAKDDH;
			uint gekaohbmian2 = this.GEKAOHBMIAN;
			int value2 = num;
			gekaohbmian2.m_value = (uint)value2;
			Material kfpdiaafkck = AmplifyOcclusionEffect.KFPDIAAFKCK;
			int num4 = this.LGCNPIKHPHP();
			num4 += -66;
			this.GNBNJHHOIJL(IOJOAOAJMLA, kfpdiaafkck, num4);
			int value3 = num;
			gekaohbmian2.m_value = (uint)value3;
			RenderTargetIdentifier renderTargetIdentifier4;
			int depthSlice3 = renderTargetIdentifier4.m_DepthSlice;
			IL_1C1:
			CameraType cameraType4;
			if (this.NPOPBEMDEIB > (uint)1 && this.FilterEnabled && cameraType4 == CameraType.SceneView && this.ApplyMethod == AmplifyOcclusionEffect.DLCELPLHDPM.Deferred)
			{
				goto IL_20B;
			}
			NMEHPFDHBJM.BNLIBDOJECK(IOJOAOAJMLA, 0);
		}
		int klafmbpgodf = KINPFMKIICF.KLAFMBPGODF;
		RenderTargetIdentifier renderTargetIdentifier5;
		int depthSlice4 = renderTargetIdentifier5.m_DepthSlice;
		BuiltinRenderTextureType builtinRenderTextureType2;
		builtinRenderTextureType2.value__ = depthSlice4;
		RenderTargetIdentifier renderTargetIdentifier6 = builtinRenderTextureType2;
		IL_20B:
		RenderTargetIdentifier renderTargetIdentifier7;
		int depthSlice5 = renderTargetIdentifier7.m_DepthSlice;
		IOJOAOAJMLA.EndSample("YuME_tileGizmo");
	}

	// Token: 0x06000204 RID: 516 RVA: 0x0000FFF0 File Offset: 0x0000E1F0
	[Token(Token = "0x6000204")]
	[Address(RVA = "0x236EB0", Offset = "0x2362B0", VA = "0x10236EB0")]
	private void JLNHBJECIDH(CommandBuffer IOJOAOAJMLA, RenderTargetIdentifier HDKFMPEEKKO, int MHCAEGADDHJ, int JKIJNMNNPMA)
	{
		IOJOAOAJMLA.BeginSample("Command RequestMovement called on client.");
		RenderTextureFormat fgnbdmhgfkk = this.FGNBDMHGFKK;
		if (this.BlurPasses > 0)
		{
			int num = this.BlurRadius;
			num += -5;
			RenderTargetIdentifier renderTargetIdentifier = num;
			int klafmbpgodf = KINPFMKIICF.KLAFMBPGODF;
			RenderTargetIdentifier renderTargetIdentifier2;
			renderTargetIdentifier2.m_DepthSlice.m_value = HDKFMPEEKKO;
		}
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice = renderTargetIdentifier3.m_DepthSlice;
		IOJOAOAJMLA.EndSample("FurColorG");
	}

	// Token: 0x06000205 RID: 517 RVA: 0x0001005C File Offset: 0x0000E25C
	[Token(Token = "0x6000205")]
	[Address(RVA = "0x239AF0", Offset = "0x238EF0", VA = "0x10239AF0")]
	private void LDNCBLBPFBF(CommandBuffer IOJOAOAJMLA)
	{
		/*
An exception occurred when decompiling this method (06000205)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void AmplifyOcclusionEffect::LDNCBLBPFBF(UnityEngine.Rendering.CommandBuffer)

 ---> System.ArgumentOutOfRangeException: Non-negative number required. (Parameter 'length')
   at System.Array.Copy(Array sourceArray, Int32 sourceIndex, Array destinationArray, Int32 destinationIndex, Int32 length, Boolean reliable)
   at System.Array.Copy(Array sourceArray, Array destinationArray, Int32 length)
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackSlot.ModifyStack(StackSlot[] stack, Int32 popCount, Int32 pushCount, ByteCode pushDefinition) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 48
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackAnalysis(MethodDef methodDef) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 387
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.Build(MethodDef methodDef, Boolean optimize, DecompilerContext context) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 271
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 112
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x06000206 RID: 518 RVA: 0x00010214 File Offset: 0x0000E414
	[Token(Token = "0x6000206")]
	[Address(RVA = "0x235580", Offset = "0x234980", VA = "0x10235580")]
	private int IJPAFGLBDKP(CommandBuffer IOJOAOAJMLA, int MHCAEGADDHJ, int JKIJNMNNPMA)
	{
		RenderTextureFormat ofnedcbenoo = this.OFNEDCBENOO;
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		int value = 0;
		depthSlice.m_value = value;
		Vector4 vector;
		vector.y = (float)depthSlice;
		vector.z = (float)depthSlice;
		IOJOAOAJMLA.SetGlobalVector("RPC SyncScream called on server.", vector);
		int hfkfblffmoc = KINPFMKIICF.HFKFBLFFMOC;
		RenderTargetIdentifier renderTargetIdentifier3;
		RenderTargetIdentifier renderTargetIdentifier2 = renderTargetIdentifier3.m_DepthSlice;
		int hfkfblffmoc2 = KINPFMKIICF.HFKFBLFFMOC;
		RenderTargetIdentifier renderTargetIdentifier5;
		RenderTargetIdentifier renderTargetIdentifier4 = renderTargetIdentifier5.m_DepthSlice;
		int hfkfblffmoc3 = KINPFMKIICF.HFKFBLFFMOC;
		RenderTargetIdentifier renderTargetIdentifier6;
		int depthSlice2 = renderTargetIdentifier6.m_DepthSlice;
		int result;
		return result;
	}

	// Token: 0x06000207 RID: 519 RVA: 0x000102A0 File Offset: 0x0000E4A0
	[Token(Token = "0x6000207")]
	[Address(RVA = "0x230E70", Offset = "0x230270", VA = "0x10230E70")]
	private void GBIIPBLDEOL(CommandBuffer IOJOAOAJMLA)
	{
		int num = 0;
		IOJOAOAJMLA.BeginSample("Ignore Raycast");
		CameraType cameraType;
		if (this.NPOPBEMDEIB > (uint)1 && this.FilterEnabled && cameraType == (CameraType.SceneView | CameraType.Preview))
		{
			this.NLHJOOOJKPC(IOJOAOAJMLA);
			CameraType cameraType2;
			if (this.NPOPBEMDEIB <= (uint)1 || !this.FilterEnabled || cameraType2 != CameraType.SceneView || this.ApplyMethod != AmplifyOcclusionEffect.DLCELPLHDPM.Deferred)
			{
				int num2 = this.PAMFMBLPDKD(IOJOAOAJMLA, 0, 0);
			}
			CameraType cameraType3;
			if (this.Downsample && this.FilterDownsample && (this.NPOPBEMDEIB <= (uint)1 || !this.FilterEnabled || cameraType3 != CameraType.Preview))
			{
				RenderTexture[] lgemhiakddh = this.LGEMHIAKDDH;
				uint gekaohbmian = this.GEKAOHBMIAN;
				int value = num;
				gekaohbmian.m_value = (uint)value;
				RenderTargetIdentifier renderTarget;
				IOJOAOAJMLA.SetRenderTarget(renderTarget);
				Material kfpdiaafkck = AmplifyOcclusionEffect.KFPDIAAFKCK;
				int num3 = this.LGCNPIKHPHP();
				num3 += 6;
				this.GNBNJHHOIJL(IOJOAOAJMLA, kfpdiaafkck, num3);
				int value2 = num;
				gekaohbmian.m_value = (uint)value2;
				RenderTargetIdentifier renderTargetIdentifier;
				int depthSlice = renderTargetIdentifier.m_DepthSlice;
			}
			if (!this.DMMOOJGJEPD)
			{
				RenderTargetIdentifier[] dgkfonalaea = this.DGKFONALAEA;
			}
			EELECLABBGB gknibammlhj = this.GKNIBAMMLHJ;
			RenderTargetIdentifier[] dgkfonalaea2 = this.DGKFONALAEA;
			int num4;
			RenderTargetIdentifier renderTargetIdentifier2 = num4;
			RenderTexture[] lgemhiakddh2 = this.LGEMHIAKDDH;
			RenderTargetIdentifier[] dgkfonalaea3 = this.DGKFONALAEA;
			uint gekaohbmian2 = this.GEKAOHBMIAN;
			RenderTexture renderTexture = lgemhiakddh2[(int)gekaohbmian2];
			int num5 = 0;
			if (dgkfonalaea3.Length <= 1)
			{
				throw new IndexOutOfRangeException();
			}
			dgkfonalaea3[7] = num5;
			dgkfonalaea3[13] = renderTexture;
			RenderTargetIdentifier[] dgkfonalaea4 = this.DGKFONALAEA;
			RenderTargetIdentifier value3 = dgkfonalaea4[0];
			RenderTargetIdentifier renderTargetIdentifier3 = dgkfonalaea4[6];
			gekaohbmian2.m_value = value3;
			Material ajippbilkgd = AmplifyOcclusionEffect.AJIPPBILKGD;
			if (this.NPOPBEMDEIB <= (uint)1 || this.FilterEnabled)
			{
			}
			this.OKECPGNCPIE(IOJOAOAJMLA, ajippbilkgd, 58);
			if (this.DMMOOJGJEPD)
			{
				int dghlmpafbjb = num4;
				RenderTargetIdentifier renderTargetIdentifier4;
				int depthSlice2 = renderTargetIdentifier4.m_DepthSlice;
				BuiltinRenderTextureType builtinRenderTextureType;
				builtinRenderTextureType.value__ = depthSlice2;
				int depthSlice3 = builtinRenderTextureType.m_DepthSlice;
				NMEHPFDHBJM.BNLIBDOJECK(IOJOAOAJMLA, dghlmpafbjb);
			}
			CameraType cameraType4;
			if (this.NPOPBEMDEIB <= (uint)0 || !this.FilterEnabled || cameraType4 == CameraType.SceneView || this.ApplyMethod == AmplifyOcclusionEffect.DLCELPLHDPM.Deferred)
			{
				goto IL_21F;
			}
			NMEHPFDHBJM.BNLIBDOJECK(IOJOAOAJMLA, 0);
		}
		int klafmbpgodf = KINPFMKIICF.KLAFMBPGODF;
		RenderTargetIdentifier renderTargetIdentifier5;
		int depthSlice4 = renderTargetIdentifier5.m_DepthSlice;
		BuiltinRenderTextureType builtinRenderTextureType2;
		builtinRenderTextureType2.value__ = depthSlice4;
		RenderTargetIdentifier renderTargetIdentifier6 = builtinRenderTextureType2;
		IL_21F:
		RenderTargetIdentifier renderTargetIdentifier7;
		int depthSlice5 = renderTargetIdentifier7.m_DepthSlice;
		IOJOAOAJMLA.EndSample("RPC SetExpression called on server.");
	}

	// Token: 0x06000208 RID: 520 RVA: 0x00010500 File Offset: 0x0000E700
	[Token(Token = "0x6000208")]
	[Address(RVA = "0x2415C0", Offset = "0x2409C0", VA = "0x102415C0")]
	private int PAMFMBLPDKD(CommandBuffer IOJOAOAJMLA, int MHCAEGADDHJ, int JKIJNMNNPMA)
	{
		RenderTextureFormat ofnedcbenoo = this.OFNEDCBENOO;
		ulong num;
		num += num;
		int num2 = NMEHPFDHBJM.HBKGALMPKCO(IOJOAOAJMLA, "_ScreenResolution", (int)num, JKIJNMNNPMA, ofnedcbenoo, (RenderTextureReadWrite)((ulong)0L), (FilterMode)((ulong)0L));
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		IOJOAOAJMLA.SetRenderTarget(renderTargetIdentifier2);
		int type = 0;
		renderTargetIdentifier2.m_Type = (BuiltinRenderTextureType)type;
		int num3 = NMEHPFDHBJM.HBKGALMPKCO(IOJOAOAJMLA, "Menu", JKIJNMNNPMA, JKIJNMNNPMA, (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)1L), (FilterMode)((ulong)0L));
		int hfkfblffmoc = KINPFMKIICF.HFKFBLFFMOC;
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice2 = renderTargetIdentifier3.m_DepthSlice.m_DepthSlice;
		int hfkfblffmoc2 = KINPFMKIICF.HFKFBLFFMOC;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice3 = renderTargetIdentifier4.m_DepthSlice.m_DepthSlice;
		int hfkfblffmoc3 = KINPFMKIICF.HFKFBLFFMOC;
		RenderTargetIdentifier renderTargetIdentifier5;
		int depthSlice4 = renderTargetIdentifier5.m_DepthSlice;
		int result;
		return result;
	}

	// Token: 0x06000209 RID: 521 RVA: 0x000105B8 File Offset: 0x0000E7B8
	[Token(Token = "0x6000209")]
	[Address(RVA = "0x242880", Offset = "0x241C80", VA = "0x10242880")]
	private void PNHCOEMKBLH()
	{
		bool flag;
		if (!flag)
		{
			Camera component = base.GetComponent<Camera>();
			return;
		}
		AmplifyOcclusionEffect.OLPDIHIKICI perPixelNormals = this.PerPixelNormals;
		RenderingPath renderingPath;
		if (renderingPath == RenderingPath.VertexLit)
		{
			if (perPixelNormals != AmplifyOcclusionEffect.OLPDIHIKICI.None)
			{
				goto IL_7F;
			}
			this.KBAFPBGJGEB = true;
			this.PerPixelNormals = (AmplifyOcclusionEffect.OLPDIHIKICI)((ulong)6L);
			CameraType cameraType;
			if (cameraType == CameraType.SceneView)
			{
				goto IL_7F;
			}
		}
		if (perPixelNormals != AmplifyOcclusionEffect.OLPDIHIKICI.None && perPixelNormals != AmplifyOcclusionEffect.OLPDIHIKICI.Camera)
		{
			this.KBAFPBGJGEB = false;
			this.PerPixelNormals = (AmplifyOcclusionEffect.OLPDIHIKICI)((ulong)0L);
			CameraType cameraType2;
			if (cameraType2 != CameraType.VR)
			{
				Debug.LogWarning("[ACTORS]");
			}
		}
		if (this.ApplyMethod == AmplifyOcclusionEffect.DLCELPLHDPM.Deferred)
		{
			this.KBAFPBGJGEB = true;
			this.ApplyMethod = (AmplifyOcclusionEffect.DLCELPLHDPM)((ulong)0L);
			CameraType cameraType3;
			if (cameraType3 != (CameraType.Game | CameraType.Preview))
			{
				Debug.LogWarning("_Worldspacetiling");
			}
		}
		IL_7F:
		DepthTextureMode depthTextureMode;
		if (depthTextureMode == DepthTextureMode.Depth)
		{
		}
		DepthTextureMode depthTextureMode2;
		if (this.PerPixelNormals != AmplifyOcclusionEffect.OLPDIHIKICI.None || depthTextureMode2 == DepthTextureMode.Depth)
		{
		}
		CameraType cameraType4;
		if (this.NPOPBEMDEIB > (uint)1 && this.FilterEnabled && cameraType4 == (CameraType)0)
		{
			while (this.ApplyMethod == AmplifyOcclusionEffect.DLCELPLHDPM.Deferred)
			{
			}
		}
		DepthTextureMode depthTextureMode3;
		while (depthTextureMode3 != (DepthTextureMode.Depth | DepthTextureMode.DepthNormals))
		{
		}
	}

	// Token: 0x0600020A RID: 522 RVA: 0x00010684 File Offset: 0x0000E884
	[Token(Token = "0x600020A")]
	[Address(RVA = "0x242B40", Offset = "0x241F40", VA = "0x10242B40")]
	private void PPKDKJJGKEK()
	{
		POOKOGABHME sampleCount = this.SampleCount;
		bool downsample = this.Downsample;
		this.MGAPNFIBCGN = sampleCount;
		bool cacheAware = this.CacheAware;
		this.MKNFFHOJDNL = cacheAware;
		bool blurEnabled = this.BlurEnabled;
		this.JENPNCMLCDM = blurEnabled;
		int blurPasses = this.BlurPasses;
		this.IIMJIEGACLE = blurPasses;
		int blurRadius = this.BlurRadius;
		this.HGLNEFFAHFG = blurRadius;
		bool filterEnabled = this.FilterEnabled;
		this.EOKIDKDIGBF = downsample;
		this.HJAKGPDDGJE = filterEnabled;
		if (!downsample || !this.FilterDownsample || this.NPOPBEMDEIB <= (uint)0 || filterEnabled)
		{
		}
		bool gbadopgbecm = this.GBADOPGBECM;
		bool ihndjlchcpd = this.IHNDJLCHCPD;
		this.KBAFPBGJGEB = false;
	}

	// Token: 0x0600020B RID: 523 RVA: 0x00010738 File Offset: 0x0000E938
	[Token(Token = "0x600020B")]
	[Address(RVA = "0x234550", Offset = "0x233950", VA = "0x10234550")]
	private void HHIKBEJEBFC()
	{
		int oiggeecnjmh = AmplifyOcclusionEffect.OIGGEECNJMH;
		this.EHCJHDJMNDC = oiggeecnjmh;
		string lcgnmlboogf;
		this.LCGNMLBOOGF = lcgnmlboogf;
		if (this.KJDBFEFIFIA())
		{
			if (this.CacheAware)
			{
				if (SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)110L)))
				{
					if (SystemInfo.copyTextureSupport != CopyTextureSupport.None)
					{
						if (SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null && SystemInfo.graphicsDeviceType != (GraphicsDeviceType)(-5))
						{
							goto IL_93;
						}
						this.CacheAware = true;
						object[] array = new object[0];
						GraphicsDeviceType graphicsDeviceType = SystemInfo.graphicsDeviceType;
						if (graphicsDeviceType == GraphicsDeviceType.OpenGL2 || graphicsDeviceType != GraphicsDeviceType.OpenGL2)
						{
							throw new IndexOutOfRangeException();
						}
						throw new ArrayTypeMismatchException();
					}
					else
					{
						this.CacheAware = true;
					}
				}
				this.CacheAware = true;
				Debug.LogWarning("ConnectingFade");
			}
			IL_93:
			this.AOENCEMACCP(true);
			this.NLOGODPNGGI();
			if (GraphicsSettings.HasShaderDefine(Graphics.activeTier, (BuiltinShaderDefine)((ulong)58L)))
			{
				this.GAODBJPPAJK = 655f;
				return;
			}
		}
		else
		{
			Debug.LogError("__WaterRefraction");
			base.enabled = true;
		}
	}

	// Token: 0x0600020C RID: 524 RVA: 0x00010820 File Offset: 0x0000EA20
	[Token(Token = "0x600020C")]
	[Address(RVA = "0x242580", Offset = "0x241980", VA = "0x10242580")]
	private void PKIPKIOKHCL()
	{
		this.IGEKHCIOLDC(true);
		bool flag;
		if (!flag)
		{
			Camera component = base.GetComponent<Camera>();
			this.PNHCOEMKBLH();
			return;
		}
		BuiltinShaderMode shaderMode = GraphicsSettings.GetShaderMode((BuiltinShaderType)((ulong)1L));
		if (this.BMNJCINANDF != this.PerPixelNormals || this.GKEIBCCCDCN != this.ApplyMethod || this.BPPMOHKMMAO == 0 || this.LJGODMENAPD == (ulong)0L || this.OPPBMHFHMCI == (ulong)0L)
		{
			if (this.ApplyMethod == AmplifyOcclusionEffect.DLCELPLHDPM.Deferred)
			{
			}
			AmplifyOcclusionEffect.OLPDIHIKICI perPixelNormals = this.PerPixelNormals;
			this.BMNJCINANDF = perPixelNormals;
			AmplifyOcclusionEffect.DLCELPLHDPM applyMethod = this.ApplyMethod;
			this.GKEIBCCCDCN = applyMethod;
			this.KBAFPBGJGEB = false;
		}
		uint npopbemdeib = this.NPOPBEMDEIB;
		bool flag2;
		uint num;
		if (!flag2)
		{
			num -= npopbemdeib;
		}
		this.GEKAOHBMIAN = npopbemdeib;
		this.NDKJENFGBIM = num;
		this.DCFOGGMMFCN();
		if (this.KBAFPBGJGEB)
		{
			AmplifyOcclusionEffect.EALPKNPEOEH ljgodmenapd = this.LJGODMENAPD;
		}
		AmplifyOcclusionEffect.DLCELPLHDPM applyMethod2 = this.ApplyMethod;
		if (applyMethod2 != (AmplifyOcclusionEffect.DLCELPLHDPM)4 && applyMethod2 != AmplifyOcclusionEffect.DLCELPLHDPM.PostEffect)
		{
			bool flag3 = !this.GBADOPGBECM;
		}
		this.PPKDKJJGKEK();
	}

	// Token: 0x0600020D RID: 525 RVA: 0x00010920 File Offset: 0x0000EB20
	[Token(Token = "0x600020D")]
	[Address(RVA = "0x22C820", Offset = "0x22BC20", VA = "0x1022C820")]
	private void BIAFFIIEOGO()
	{
		POOKOGABHME sampleCount = this.SampleCount;
		bool downsample = this.Downsample;
		this.MGAPNFIBCGN = sampleCount;
		bool cacheAware = this.CacheAware;
		this.MKNFFHOJDNL = cacheAware;
		bool blurEnabled = this.BlurEnabled;
		this.JENPNCMLCDM = blurEnabled;
		int blurPasses = this.BlurPasses;
		this.IIMJIEGACLE = blurPasses;
		int blurRadius = this.BlurRadius;
		this.HGLNEFFAHFG = blurRadius;
		bool filterEnabled = this.FilterEnabled;
		this.EOKIDKDIGBF = downsample;
		this.HJAKGPDDGJE = filterEnabled;
		if (!downsample || !this.FilterDownsample || this.NPOPBEMDEIB <= (uint)1 || filterEnabled)
		{
		}
		bool gbadopgbecm = this.GBADOPGBECM;
		bool ihndjlchcpd = this.IHNDJLCHCPD;
		this.KBAFPBGJGEB = false;
	}

	// Token: 0x0600020E RID: 526 RVA: 0x000109D4 File Offset: 0x0000EBD4
	[Token(Token = "0x600020E")]
	[Address(RVA = "0x23C1B0", Offset = "0x23B5B0", VA = "0x1023C1B0")]
	private void NDMONICNBCH()
	{
		if (this.BPPMOHKMMAO != (ulong)0L)
		{
		}
		if (this.LJGODMENAPD != (ulong)0L)
		{
		}
		if (this.OPPBMHFHMCI != (ulong)0L)
		{
		}
		this.LLCDFMGIAJJ();
		this.FNKDPBIBOKH = (ulong)0L;
	}

	// Token: 0x0600020F RID: 527 RVA: 0x00010A14 File Offset: 0x0000EC14
	[Token(Token = "0x600020F")]
	[Address(RVA = "0x22E190", Offset = "0x22D590", VA = "0x1022E190")]
	private void DOEOMOCADOH()
	{
		RenderTexture[] lgemhiakddh = this.LGEMHIAKDDH;
		if (lgemhiakddh != 0 && lgemhiakddh.Length > 0)
		{
			throw new IndexOutOfRangeException();
		}
		this.LGEMHIAKDDH = (ulong)0L;
	}

	// Token: 0x06000210 RID: 528 RVA: 0x00010A54 File Offset: 0x0000EC54
	[Token(Token = "0x6000210")]
	[Address(RVA = "0x238130", Offset = "0x237530", VA = "0x10238130")]
	private void KEKPPMDLEMM(ref AmplifyOcclusionEffect.EALPKNPEOEH CLHBCBNHCJG)
	{
		CommandBuffer[] array;
		while (array.Length > 1)
		{
			if (array.Length <= 1)
			{
				throw new IndexOutOfRangeException();
			}
			string name = array[1].name;
			if (string.Equals(name, name))
			{
				throw new IndexOutOfRangeException();
			}
		}
		CLHBCBNHCJG.LIJHMPNFMBN = (ulong)0L;
		CLHBCBNHCJG.OAFOLJJINFB = (CameraEvent)((ulong)0L);
	}

	// Token: 0x06000211 RID: 529 RVA: 0x00010AB0 File Offset: 0x0000ECB0
	[Token(Token = "0x6000211")]
	[Address(RVA = "0x232AB0", Offset = "0x231EB0", VA = "0x10232AB0")]
	private void GIFKBCHGGDG(CommandBuffer IOJOAOAJMLA)
	{
		/*
An exception occurred when decompiling this method (06000211)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void AmplifyOcclusionEffect::GIFKBCHGGDG(UnityEngine.Rendering.CommandBuffer)

 ---> System.ArgumentOutOfRangeException: Non-negative number required. (Parameter 'length')
   at System.Array.Copy(Array sourceArray, Int32 sourceIndex, Array destinationArray, Int32 destinationIndex, Int32 length, Boolean reliable)
   at System.Array.Copy(Array sourceArray, Array destinationArray, Int32 length)
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackSlot.ModifyStack(StackSlot[] stack, Int32 popCount, Int32 pushCount, ByteCode pushDefinition) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 48
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackAnalysis(MethodDef methodDef) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 387
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.Build(MethodDef methodDef, Boolean optimize, DecompilerContext context) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 271
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 112
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x06000212 RID: 530 RVA: 0x00010C68 File Offset: 0x0000EE68
	[Token(Token = "0x6000212")]
	[Address(RVA = "0x241190", Offset = "0x240590", VA = "0x10241190")]
	private void OnPostRender()
	{
		RenderTexture mlekniodgek = this.MLEKNIODGEK;
		bool flag;
		if (flag)
		{
			this.MLEKNIODGEK.MarkRestoreExpected();
		}
		RenderTexture[] lgemhiakddh = this.LGEMHIAKDDH;
		if (lgemhiakddh != 0)
		{
			int num = 0;
			int num2 = 0;
			int length = lgemhiakddh.Length;
			if (num2 < length)
			{
				if (num >= length)
				{
					throw new IndexOutOfRangeException();
				}
				num++;
			}
		}
	}

	// Token: 0x06000213 RID: 531 RVA: 0x00010CC0 File Offset: 0x0000EEC0
	[Token(Token = "0x6000213")]
	[Address(RVA = "0x231B00", Offset = "0x230F00", VA = "0x10231B00")]
	private void GGAPFCDFBMJ(CommandBuffer IOJOAOAJMLA)
	{
		BACEEOMPEID jldpbhjkchf = this.JLDPBHJKCHF;
		if (this.NPOPBEMDEIB <= (uint)1 || this.FilterEnabled)
		{
		}
	}

	// Token: 0x06000214 RID: 532 RVA: 0x00010CF0 File Offset: 0x0000EEF0
	[Token(Token = "0x6000214")]
	[Address(RVA = "0x23CFC0", Offset = "0x23C3C0", VA = "0x1023CFC0")]
	private void OBLMBPEIKNF()
	{
		RenderTexture mlekniodgek = this.MLEKNIODGEK;
		bool flag;
		if (flag)
		{
			this.MLEKNIODGEK.MarkRestoreExpected();
		}
		RenderTexture[] lgemhiakddh = this.LGEMHIAKDDH;
		if (lgemhiakddh != 0)
		{
			int length = lgemhiakddh.Length;
			uint num;
			if (num < (uint)length)
			{
				if (num >= (uint)length)
				{
					throw new IndexOutOfRangeException();
				}
				num += (uint)1;
			}
		}
	}

	// Token: 0x06000215 RID: 533 RVA: 0x00010D44 File Offset: 0x0000EF44
	[Token(Token = "0x6000215")]
	[Address(RVA = "0x22E9E0", Offset = "0x22DDE0", VA = "0x1022E9E0")]
	private void EJGJIENHMIG(CommandBuffer IOJOAOAJMLA, bool LEOLADBHIEG)
	{
		int num = 0;
		IOJOAOAJMLA.BeginSample("HAT");
		EELECLABBGB gknibammlhj = this.GKNIBAMMLHJ;
		BuiltinRenderTextureType builtinRenderTextureType;
		int num2;
		builtinRenderTextureType.value__ = num2;
		int depthSlice = builtinRenderTextureType.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice2 = renderTargetIdentifier.m_DepthSlice;
		BuiltinRenderTextureType builtinRenderTextureType2;
		builtinRenderTextureType2.value__ = depthSlice2;
		int depthSlice3 = builtinRenderTextureType2.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice4 = renderTargetIdentifier2.m_DepthSlice;
		int jnbjglmcfok = KINPFMKIICF.JNBJGLMCFOK;
		int koalnojeaii = KINPFMKIICF.KOALNOJEAII;
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice5 = renderTargetIdentifier3.m_DepthSlice;
		CameraType cameraType;
		if (this.NPOPBEMDEIB > (uint)1 && this.FilterEnabled && cameraType == CameraType.VR)
		{
			int klafmbpgodf = KINPFMKIICF.KLAFMBPGODF;
			RenderTargetIdentifier[] jbpalppbllh = this.JBPALPPBLLH;
		}
		this.NLHJOOOJKPC(IOJOAOAJMLA);
		if (this.FGBHJOHCMHO)
		{
			int num3 = this.PAMFMBLPDKD(IOJOAOAJMLA, 0, 0);
		}
		if (this.ODGJHIPHGGJ())
		{
			RenderTexture[] lgemhiakddh = this.LGEMHIAKDDH;
			uint gekaohbmian = this.GEKAOHBMIAN;
			int value = num;
			gekaohbmian.m_value = (uint)value;
			Material kfpdiaafkck = AmplifyOcclusionEffect.KFPDIAAFKCK;
			int num4 = this.IOPDGGMACBC();
			num4 += 24;
			this.NKBPOJLGAAG(IOJOAOAJMLA, kfpdiaafkck, num4);
			int num5 = num;
			gekaohbmian.m_value = (uint)num5;
			RenderTargetIdentifier renderTargetIdentifier4;
			IOJOAOAJMLA.SetGlobalTexture(0, renderTargetIdentifier4);
			RenderTargetIdentifier[] jbpalppbllh2 = this.JBPALPPBLLH;
			jbpalppbllh2.m_Type = (BuiltinRenderTextureType)num5;
			jbpalppbllh2[2] = renderTargetIdentifier4;
		}
		RenderTargetIdentifier[] jbpalppbllh3 = this.JBPALPPBLLH;
		RenderTargetIdentifier[] lkclnibcbcm = this.LKCLNIBCBCM;
		RenderTargetIdentifier[] jbpalppbllh4 = this.JBPALPPBLLH;
		RenderTargetIdentifier[] lkclnibcbcm2 = this.LKCLNIBCBCM;
		RenderTexture[] lgemhiakddh2 = this.LGEMHIAKDDH;
		RenderTargetIdentifier[] lkclnibcbcm3 = this.LKCLNIBCBCM;
		uint gekaohbmian2 = this.GEKAOHBMIAN;
		RenderTexture renderTexture = lgemhiakddh2[(int)gekaohbmian2];
		int type = 0;
		RenderTargetIdentifier[] lkclnibcbcm4 = this.LKCLNIBCBCM;
		lkclnibcbcm4.m_Type = (BuiltinRenderTextureType)type;
		lkclnibcbcm4[2] = renderTexture;
		Material ajippbilkgd = AmplifyOcclusionEffect.AJIPPBILKGD;
		int num6 = this.LGCNPIKHPHP();
		num6 += 2;
		this.GNBNJHHOIJL(IOJOAOAJMLA, ajippbilkgd, num6);
		if (this.HCGLCHPFMHJ())
		{
			NMEHPFDHBJM.BNLIBDOJECK(IOJOAOAJMLA, 0);
		}
		int dghlmpafbjb;
		NMEHPFDHBJM.BNLIBDOJECK(IOJOAOAJMLA, dghlmpafbjb);
		NMEHPFDHBJM.BNLIBDOJECK(IOJOAOAJMLA, num2);
		CameraType cameraType2;
		if (this.NPOPBEMDEIB <= (uint)1 || !this.FilterEnabled || cameraType2 != CameraType.SceneView)
		{
			int klafmbpgodf2 = KINPFMKIICF.KLAFMBPGODF;
			RenderTargetIdentifier[] cclbdnofbgc = this.CCLBDNOFBGC;
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice6 = renderTargetIdentifier5.m_DepthSlice;
			IOJOAOAJMLA.EndSample("_ScreenResolution");
			return;
		}
		this.LIIKBFJHGLK(IOJOAOAJMLA);
		if (this.HAHDNCLMMOH())
		{
			int num7 = this.PAMFMBLPDKD(IOJOAOAJMLA, 0, 0);
		}
		if (this.EFNDCJFLENF())
		{
			RenderTexture[] lgemhiakddh3 = this.LGEMHIAKDDH;
			uint gekaohbmian3 = this.GEKAOHBMIAN;
			int value2 = num;
			gekaohbmian3.m_value = (uint)value2;
			RenderTargetIdentifier renderTarget;
			IOJOAOAJMLA.SetRenderTarget(renderTarget);
			Material kfpdiaafkck2 = AmplifyOcclusionEffect.KFPDIAAFKCK;
			int num8 = this.LGCNPIKHPHP();
			num8 += 61;
			this.OKECPGNCPIE(IOJOAOAJMLA, kfpdiaafkck2, num8);
			int num9 = num;
			gekaohbmian3.m_value = (uint)num9;
			this.CCLBDNOFBGC.m_Type = (BuiltinRenderTextureType)num9;
		}
		if (!this.DMMOOJGJEPD)
		{
			RenderTargetIdentifier[] cclbdnofbgc2 = this.CCLBDNOFBGC;
			RenderTargetIdentifier[] bfmphhmbdmk = this.BFMPHHMBDMK;
			RenderTargetIdentifier[] cclbdnofbgc3 = this.CCLBDNOFBGC;
			RenderTargetIdentifier[] bfmphhmbdmk2 = this.BFMPHHMBDMK;
			RenderTexture[] lgemhiakddh4 = this.LGEMHIAKDDH;
			RenderTargetIdentifier[] bfmphhmbdmk3 = this.BFMPHHMBDMK;
			throw new IndexOutOfRangeException();
		}
		EELECLABBGB gknibammlhj2 = this.GKNIBAMMLHJ;
		RenderTargetIdentifier[] jiokfbmlkaa = this.JIOKFBMLKAA;
		int nameID;
		RenderTargetIdentifier renderTargetIdentifier6 = nameID;
		RenderTexture[] lgemhiakddh5 = this.LGEMHIAKDDH;
		RenderTargetIdentifier[] jiokfbmlkaa2 = this.JIOKFBMLKAA;
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06000216 RID: 534 RVA: 0x00011158 File Offset: 0x0000F358
	[Token(Token = "0x6000216")]
	[Address(RVA = "0x23A1D0", Offset = "0x2395D0", VA = "0x1023A1D0")]
	private int LGCNPIKHPHP()
	{
		CameraType cameraType;
		if ((this.NPOPBEMDEIB <= (uint)1 || !this.FilterEnabled || cameraType != CameraType.SceneView || this.ApplyMethod != AmplifyOcclusionEffect.DLCELPLHDPM.Deferred) && this.NPOPBEMDEIB > (uint)0)
		{
			return 1;
		}
		return 0;
	}

	// Token: 0x06000217 RID: 535 RVA: 0x00011198 File Offset: 0x0000F398
	[Token(Token = "0x6000217")]
	[Address(RVA = "0x242ED0", Offset = "0x2422D0", VA = "0x10242ED0")]
	public AmplifyOcclusionEffect()
	{
		Color black = Color.black;
		this.Radius = 2f;
		this.PowerExponent = 1.8f;
		this.Bias = 0.05f;
		this.Thickness = 1f;
		this.Downsample = true;
		this.FadeStart = 100f;
		this.FadeLength = 50f;
		Color black2 = Color.black;
		this.FadeToRadius = 2f;
		this.FadeToPowerExponent = 1f;
		this.FadeToThickness = 1f;
		this.BlurEnabled = true;
		this.BlurRadius = (int)((ulong)3L);
		this.BlurPasses = (int)((ulong)1L);
		this.BlurSharpness = 15f;
		this.FilterEnabled = true;
		this.FilterBlending = 0.8f;
		this.FilterResponse = 0.5f;
		this.GBADOPGBECM = true;
		this.HJAKGPDDGJE = true;
		RenderTargetIdentifier[] ldbeboifgkg = new RenderTargetIdentifier[2];
		this.LDBEBOIFGKG = ldbeboifgkg;
		RenderTargetIdentifier[] lkclnibcbcm = new RenderTargetIdentifier[3];
		this.LKCLNIBCBCM = lkclnibcbcm;
		RenderTargetIdentifier[] bfmphhmbdmk = new RenderTargetIdentifier[3];
		this.BFMPHHMBDMK = bfmphhmbdmk;
		RenderTargetIdentifier[] jiokfbmlkaa = new RenderTargetIdentifier[2];
		this.JIOKFBMLKAA = jiokfbmlkaa;
		RenderTargetIdentifier[] dgkfonalaea = new RenderTargetIdentifier[2];
		this.DGKFONALAEA = dgkfonalaea;
		this.FGNBDMHGFKK = (RenderTextureFormat)((ulong)13L);
		this.BMFNLGKBHJB = (RenderTextureFormat)((ulong)8L);
		this.OFNEDCBENOO = (RenderTextureFormat)((ulong)16L);
		this.KBAFPBGJGEB = true;
		RenderTargetIdentifier[] array = new RenderTargetIdentifier[2];
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		array[6] = depthSlice;
		BuiltinRenderTextureType builtinRenderTextureType;
		builtinRenderTextureType.value__ = depthSlice;
		int depthSlice2 = builtinRenderTextureType.m_DepthSlice;
		if (array.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		array[13] = depthSlice2;
		this.CCLBDNOFBGC = array;
		RenderTargetIdentifier[] array2 = new RenderTargetIdentifier[2];
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice3 = renderTargetIdentifier2.m_DepthSlice;
		array2[6] = depthSlice3;
		BuiltinRenderTextureType builtinRenderTextureType2;
		builtinRenderTextureType2.value__ = depthSlice3;
		int depthSlice4 = builtinRenderTextureType2.m_DepthSlice;
		if (array2.Length > 1)
		{
			array2[13] = depthSlice4;
			this.JBPALPPBLLH = array2;
			BACEEOMPEID jldpbhjkchf = new BACEEOMPEID();
			this.JLDPBHJKCHF = jldpbhjkchf;
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06000218 RID: 536 RVA: 0x000113D0 File Offset: 0x0000F5D0
	[Token(Token = "0x6000218")]
	[Address(RVA = "0x22DFE0", Offset = "0x22D3E0", VA = "0x1022DFE0")]
	private bool DHFNABBKECI()
	{
		CameraType cameraType;
		return this.NPOPBEMDEIB <= (uint)1 || !this.FilterEnabled || cameraType != (CameraType.SceneView | CameraType.Preview) || this.ApplyMethod != AmplifyOcclusionEffect.DLCELPLHDPM.PostEffect;
	}

	// Token: 0x06000219 RID: 537 RVA: 0x00011408 File Offset: 0x0000F608
	[Token(Token = "0x6000219")]
	[Address(RVA = "0x2298B0", Offset = "0x228CB0", VA = "0x102298B0")]
	private void AEPOPKNHNJD(CommandBuffer IOJOAOAJMLA)
	{
		int num = 0;
		IOJOAOAJMLA.BeginSample("__WaterReflection");
		CameraType cameraType;
		if (this.NPOPBEMDEIB > (uint)0 && this.FilterEnabled && cameraType != CameraType.SceneView)
		{
			this.NLHJOOOJKPC(IOJOAOAJMLA);
			CameraType cameraType2;
			if (this.NPOPBEMDEIB > (uint)1 && this.FilterEnabled && cameraType2 == CameraType.SceneView && this.ApplyMethod == AmplifyOcclusionEffect.DLCELPLHDPM.Deferred)
			{
				int num2 = this.PAMFMBLPDKD(IOJOAOAJMLA, 0, 0);
			}
			CameraType cameraType3;
			if (this.Downsample && this.FilterDownsample && this.NPOPBEMDEIB > (uint)0 && this.FilterEnabled && cameraType3 != CameraType.SceneView)
			{
				RenderTexture[] lgemhiakddh = this.LGEMHIAKDDH;
				uint gekaohbmian = this.GEKAOHBMIAN;
				int value = num;
				gekaohbmian.m_value = (uint)value;
				RenderTargetIdentifier renderTarget;
				IOJOAOAJMLA.SetRenderTarget(renderTarget);
				Material kfpdiaafkck = AmplifyOcclusionEffect.KFPDIAAFKCK;
				int num3 = this.LGCNPIKHPHP();
				num3 += -8;
				this.MPIIILBMHCO(IOJOAOAJMLA, kfpdiaafkck, num3);
				int value2 = num;
				gekaohbmian.m_value = (uint)value2;
				RenderTargetIdentifier renderTargetIdentifier;
				int depthSlice = renderTargetIdentifier.m_DepthSlice;
			}
			RenderTargetIdentifier[] ldbeboifgkg = this.LDBEBOIFGKG;
			RenderTargetIdentifier renderTargetIdentifier2;
			int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
			if (ldbeboifgkg.Length <= 0)
			{
				throw new IndexOutOfRangeException();
			}
			ldbeboifgkg[6] = depthSlice2;
			RenderTexture[] lgemhiakddh2 = this.LGEMHIAKDDH;
			RenderTargetIdentifier[] ldbeboifgkg2 = this.LDBEBOIFGKG;
			uint gekaohbmian2 = this.GEKAOHBMIAN;
			RenderTexture renderTexture = lgemhiakddh2[(int)gekaohbmian2];
			int num4 = 0;
			if (ldbeboifgkg2.Length <= 1)
			{
				throw new IndexOutOfRangeException();
			}
			ldbeboifgkg2[7] = num4;
			ldbeboifgkg2[13] = renderTexture;
			RenderTargetIdentifier[] ldbeboifgkg3 = this.LDBEBOIFGKG;
			RenderTargetIdentifier value3 = ldbeboifgkg3[0];
			RenderTargetIdentifier renderTargetIdentifier3 = ldbeboifgkg3[6];
			gekaohbmian2.m_value = value3;
			Material ajippbilkgd = AmplifyOcclusionEffect.AJIPPBILKGD;
			if (this.NPOPBEMDEIB <= (uint)1 || this.FilterEnabled)
			{
			}
			this.OKECPGNCPIE(IOJOAOAJMLA, ajippbilkgd, 2);
			CameraType cameraType4;
			if (this.NPOPBEMDEIB > (uint)1 && this.FilterEnabled && cameraType4 == (CameraType.SceneView | CameraType.Preview) && this.ApplyMethod == AmplifyOcclusionEffect.DLCELPLHDPM.PostEffect)
			{
				goto IL_1E1;
			}
		}
		int klafmbpgodf = KINPFMKIICF.KLAFMBPGODF;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice3 = renderTargetIdentifier4.m_DepthSlice;
		BuiltinRenderTextureType builtinRenderTextureType;
		builtinRenderTextureType.value__ = depthSlice3;
		RenderTargetIdentifier renderTargetIdentifier5 = builtinRenderTextureType;
		IL_1E1:
		RenderTargetIdentifier renderTargetIdentifier6;
		int depthSlice4 = renderTargetIdentifier6.m_DepthSlice;
		IOJOAOAJMLA.EndSample("Beautify/BeautifyMobile");
	}

	// Token: 0x0600021A RID: 538 RVA: 0x00011630 File Offset: 0x0000F830
	[Token(Token = "0x600021A")]
	[Address(RVA = "0x233750", Offset = "0x232B50", VA = "0x10233750")]
	private void HAONCPOIIJA()
	{
		RenderTexture[] lgemhiakddh = this.LGEMHIAKDDH;
		if (lgemhiakddh != 0 && lgemhiakddh.Length > 1)
		{
			throw new IndexOutOfRangeException();
		}
		this.LGEMHIAKDDH = (ulong)0L;
	}

	// Token: 0x0600021B RID: 539 RVA: 0x00011670 File Offset: 0x0000F870
	[Token(Token = "0x600021B")]
	[Address(RVA = "0x23D0D0", Offset = "0x23C4D0", VA = "0x1023D0D0")]
	private void ODJNMDOJGAB(CommandBuffer IOJOAOAJMLA)
	{
		this.HNGPIAKAAAK = true;
		if (this.LGEMHIAKDDH != (ulong)0L)
		{
			RenderTexture mlekniodgek = this.MLEKNIODGEK;
			bool flag;
			if (flag)
			{
				RenderTexture[] lgemhiakddh = this.LGEMHIAKDDH;
				if (lgemhiakddh.Length > 1)
				{
					int depthSlice = lgemhiakddh.m_DepthSlice;
					lgemhiakddh[2] = depthSlice;
					RenderTexture[] lgemhiakddh2 = this.LGEMHIAKDDH;
				}
			}
		}
	}

	// Token: 0x0600021C RID: 540 RVA: 0x000116D4 File Offset: 0x0000F8D4
	[Token(Token = "0x600021C")]
	[Address(RVA = "0x228DC0", Offset = "0x2281C0", VA = "0x10228DC0")]
	private void ADKDDKAJOGB(CommandBuffer IOJOAOAJMLA)
	{
		int num = 0;
		IOJOAOAJMLA.BeginSample("TIME IS UP");
		AmplifyOcclusionEffect.OLPDIHIKICI perPixelNormals = this.PerPixelNormals;
		if (perPixelNormals == AmplifyOcclusionEffect.OLPDIHIKICI.None || perPixelNormals == (AmplifyOcclusionEffect.OLPDIHIKICI)5)
		{
			int fipgamkhaca = KINPFMKIICF.FIPGAMKHACA;
		}
		POOKOGABHME sampleCount = this.SampleCount;
		int pnenacfemcn = NMEHPFDHBJM.PNENACFEMCN;
		if (this.CacheAware)
		{
			uint num2;
			int dghlmpafbjb;
			if (this.LHGKKPGJLNO > (int)num2)
			{
				string[] fnkdpbibokh = this.FNKDPBIBOKH;
				if (num2 >= (uint)fnkdpbibokh.Length)
				{
					throw new IndexOutOfRangeException();
				}
				uint num3 = num2 + 1U;
				EELECLABBGB gknibammlhj = this.GKNIBAMMLHJ;
				int num4;
				int depthSlice = num4.m_DepthSlice;
				RenderTargetIdentifier renderTargetIdentifier;
				int depthSlice2 = renderTargetIdentifier.m_DepthSlice;
				RenderTargetIdentifier renderTargetIdentifier2;
				int depthSlice3 = renderTargetIdentifier2.m_DepthSlice;
				if (depthSlice2 != 0)
				{
					NMEHPFDHBJM.BNLIBDOJECK(IOJOAOAJMLA, depthSlice2);
				}
				dghlmpafbjb = num4;
				int gagkjdolbbl = KINPFMKIICF.GAGKJDOLBBL;
				uint num6;
				uint num5 = num6;
				num5 += (uint)4;
			}
			NMEHPFDHBJM.BNLIBDOJECK(IOJOAOAJMLA, dghlmpafbjb);
			int lmjckjkcgmc = KINPFMKIICF.LMJCKJKCGMC;
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice4 = renderTargetIdentifier3.m_DepthSlice;
		}
		int depthSlice7;
		if (this.Downsample && !this.ODGJHIPHGGJ())
		{
			int mjlcnhhomel = this.GKNIBAMMLHJ.MJLCNHHOMEL;
			ulong num7;
			num7 += num7;
			int fglpoicblel = 0;
			int malgodeccek = KINPFMKIICF.MALGODECCEK;
			KINPFMKIICF.FGLPOICBLEL = fglpoicblel;
			RenderTargetIdentifier renderTargetIdentifier4;
			int depthSlice5 = renderTargetIdentifier4.m_DepthSlice;
			IOJOAOAJMLA.EndSample("_Worldspacetiling");
			if (this.BlurEnabled)
			{
				RenderTargetIdentifier renderTargetIdentifier5 = depthSlice5;
			}
			IOJOAOAJMLA.BeginSample("_Blue_C");
			int klafmbpgodf = KINPFMKIICF.KLAFMBPGODF;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice6 = renderTargetIdentifier6.m_DepthSlice;
			int value = num;
			depthSlice6.m_value = value;
			RenderTargetIdentifier renderTargetIdentifier7;
			depthSlice7 = renderTargetIdentifier7.m_DepthSlice;
			IOJOAOAJMLA.EndSample("Menu");
			return;
		}
		int value2 = num;
		depthSlice7.m_value = value2;
		CameraType cameraType;
		if (this.Downsample && this.FilterDownsample && (this.NPOPBEMDEIB <= (uint)1 || !this.FilterEnabled || cameraType != CameraType.Preview))
		{
		}
		int fglpoicblel2 = 0;
		int malgodeccek2 = KINPFMKIICF.MALGODECCEK;
		KINPFMKIICF.FGLPOICBLEL = fglpoicblel2;
		RenderTargetIdentifier renderTargetIdentifier8;
		int depthSlice8 = renderTargetIdentifier8.m_DepthSlice;
		IOJOAOAJMLA.EndSample("");
		while (!this.BlurEnabled)
		{
		}
		RenderTargetIdentifier renderTargetIdentifier9;
		int depthSlice9 = renderTargetIdentifier9.m_DepthSlice;
	}

	// Token: 0x0600021D RID: 541 RVA: 0x000118CC File Offset: 0x0000FACC
	[Token(Token = "0x600021D")]
	[Address(RVA = "0x22B720", Offset = "0x22AB20", VA = "0x1022B720")]
	private void BDIOGDFACMD()
	{
		this.IGEKHCIOLDC(false);
		bool flag;
		if (!flag)
		{
			Camera component = base.GetComponent<Camera>();
			this.PNHCOEMKBLH();
			return;
		}
		BuiltinShaderMode shaderMode = GraphicsSettings.GetShaderMode((BuiltinShaderType)((ulong)0L));
		if (this.BMNJCINANDF != this.PerPixelNormals || this.GKEIBCCCDCN != this.ApplyMethod || this.BPPMOHKMMAO == (ulong)0L || this.LJGODMENAPD == (ulong)0L || this.OPPBMHFHMCI == (ulong)0L)
		{
			if (this.ApplyMethod == AmplifyOcclusionEffect.DLCELPLHDPM.Deferred)
			{
			}
			AmplifyOcclusionEffect.OLPDIHIKICI perPixelNormals = this.PerPixelNormals;
			this.BMNJCINANDF = perPixelNormals;
			AmplifyOcclusionEffect.DLCELPLHDPM applyMethod = this.ApplyMethod;
			this.GKEIBCCCDCN = applyMethod;
			this.KBAFPBGJGEB = true;
			if (this.BPPMOHKMMAO == (ulong)0L)
			{
				return;
			}
		}
		bool flag2;
		if (!flag2)
		{
		}
		uint npopbemdeib = this.NPOPBEMDEIB;
		this.GEKAOHBMIAN = npopbemdeib;
		this.NDKJENFGBIM = npopbemdeib;
		if (!this.Downsample || !this.FilterDownsample || this.NPOPBEMDEIB <= (uint)1 || this.FilterEnabled)
		{
		}
		BACEEOMPEID jldpbhjkchf = this.JLDPBHJKCHF;
		if (this.NPOPBEMDEIB <= (uint)0 || this.FilterEnabled)
		{
		}
		this.OIIHPKMJLPA();
		if (this.KBAFPBGJGEB)
		{
			AmplifyOcclusionEffect.EALPKNPEOEH ljgodmenapd = this.LJGODMENAPD;
		}
		if (this.ApplyMethod != AmplifyOcclusionEffect.DLCELPLHDPM.PostEffect)
		{
			bool flag3 = !this.GBADOPGBECM;
			this.ANLIIDNGCFK();
			return;
		}
		this.ANLIIDNGCFK();
	}

	// Token: 0x0600021E RID: 542 RVA: 0x00011A20 File Offset: 0x0000FC20
	[Token(Token = "0x600021E")]
	[Address(RVA = "0x231620", Offset = "0x230A20", VA = "0x10231620")]
	private void GFCGFIAHAAI()
	{
		Mesh lpbjoeipgbe = AmplifyOcclusionEffect.LPBJOEIPGBE;
		bool flag;
		if (flag)
		{
			AmplifyOcclusionEffect.LPBJOEIPGBE = new Mesh();
			Mesh lpbjoeipgbe2 = AmplifyOcclusionEffect.LPBJOEIPGBE;
			Vector3[] array = new Vector3[0];
			array[5] = array;
			array[5] = array;
			array[11] = array;
			if (array.Length <= 3)
			{
				throw new IndexOutOfRangeException();
			}
			array[11] = array;
			lpbjoeipgbe2.vertices = array;
			Mesh lpbjoeipgbe3 = AmplifyOcclusionEffect.LPBJOEIPGBE;
			Vector2[] array2 = new Vector2[2];
			int num = 0;
			ulong num3;
			ulong num2 = num3;
			array2[0] = num;
			array2[1] = num2;
			int num4 = 0;
			array2[2] = num4;
			array2[3] = num2;
			int num5 = 0;
			ulong num7;
			ulong num6 = num7;
			array2[0] = num5;
			array2[1] = num6;
			int num8 = 0;
			if (array2.Length <= 4)
			{
				throw new IndexOutOfRangeException();
			}
			array2[8] = num8;
			array2[9] = num6;
			lpbjoeipgbe3.uv = array2;
			Mesh lpbjoeipgbe4 = AmplifyOcclusionEffect.LPBJOEIPGBE;
			int[] array3 = new int[0];
			RuntimeHelpers.InitializeArray(array3, fieldof(<PrivateImplementationDetails>.9365FDAD4BD75AEF9446E0B22483D217BE36E309).FieldHandle);
			lpbjoeipgbe4.triangles = array3;
			Mesh lpbjoeipgbe5 = AmplifyOcclusionEffect.LPBJOEIPGBE;
			Vector3[] normals = new Vector3[0];
			lpbjoeipgbe5.normals = normals;
			Mesh lpbjoeipgbe6 = AmplifyOcclusionEffect.LPBJOEIPGBE;
			Vector4[] tangents = new Vector4[0];
			lpbjoeipgbe6.tangents = tangents;
			Mesh lpbjoeipgbe7 = AmplifyOcclusionEffect.LPBJOEIPGBE;
			Color32[] colors = new Color32[1];
			lpbjoeipgbe7.colors32 = colors;
			Mesh lpbjoeipgbe8 = AmplifyOcclusionEffect.LPBJOEIPGBE;
			Color[] colors2 = new Color[1];
			lpbjoeipgbe8.colors = colors2;
		}
	}

	// Token: 0x0600021F RID: 543 RVA: 0x00011BCC File Offset: 0x0000FDCC
	[Token(Token = "0x600021F")]
	[Address(RVA = "0x2392E0", Offset = "0x2386E0", VA = "0x102392E0")]
	private void KKLIADCMKOF(CommandBuffer IOJOAOAJMLA)
	{
		if (!this.Downsample || !this.FilterDownsample || this.NPOPBEMDEIB <= (uint)0 || this.FilterEnabled)
		{
		}
	}

	// Token: 0x06000220 RID: 544 RVA: 0x00011C04 File Offset: 0x0000FE04
	[Token(Token = "0x6000220")]
	[Address(RVA = "0x2337E0", Offset = "0x232BE0", VA = "0x102337E0")]
	private bool HCGLCHPFMHJ()
	{
		CameraType cameraType;
		if (this.NPOPBEMDEIB > (uint)1 && this.FilterEnabled && cameraType == CameraType.SceneView)
		{
			return this.ApplyMethod != AmplifyOcclusionEffect.DLCELPLHDPM.PostEffect;
		}
		throw new NullReferenceException();
	}

	// Token: 0x06000221 RID: 545 RVA: 0x00011C3C File Offset: 0x0000FE3C
	[Token(Token = "0x6000221")]
	[Address(RVA = "0x23DC50", Offset = "0x23D050", VA = "0x1023DC50")]
	private bool OHCLBILPHIH()
	{
		if (this.NPOPBEMDEIB > (uint)1 && this.FilterEnabled && this != 0)
		{
			CameraType cameraType;
			return cameraType == CameraType.SceneView;
		}
	}

	// Token: 0x06000222 RID: 546 RVA: 0x00011C68 File Offset: 0x0000FE68
	[Token(Token = "0x6000222")]
	[Address(RVA = "0x233700", Offset = "0x232B00", VA = "0x10233700")]
	private bool HAHDNCLMMOH()
	{
		CameraType cameraType;
		return this.NPOPBEMDEIB <= (uint)1 || !this.FilterEnabled || cameraType != (CameraType)0 || this.ApplyMethod != AmplifyOcclusionEffect.DLCELPLHDPM.Deferred;
	}

	// Token: 0x06000223 RID: 547 RVA: 0x00011CA0 File Offset: 0x0000FEA0
	[Token(Token = "0x6000223")]
	[Address(RVA = "0x229E50", Offset = "0x229250", VA = "0x10229E50")]
	private void AHECGOOJILB(CommandBuffer IOJOAOAJMLA)
	{
		RenderTexture[] lgemhiakddh2;
		if (this.HNGPIAKAAAK)
		{
			this.HNGPIAKAAAK = true;
			if (this.LGEMHIAKDDH != (ulong)0L)
			{
				RenderTexture mlekniodgek = this.MLEKNIODGEK;
				bool flag;
				if (flag)
				{
					RenderTexture[] lgemhiakddh = this.LGEMHIAKDDH;
					if (lgemhiakddh.Length > 1)
					{
						int depthSlice = lgemhiakddh.m_DepthSlice;
						lgemhiakddh[2] = depthSlice;
						lgemhiakddh2 = this.LGEMHIAKDDH;
					}
				}
			}
		}
		float filterBlending = this.FilterBlending;
		float filterResponse = this.FilterResponse;
		int klafmbpgodf = KINPFMKIICF.KLAFMBPGODF;
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice2 = renderTargetIdentifier.m_DepthSlice;
		lgemhiakddh2[2] = depthSlice2;
		RenderTexture[] lgemhiakddh3 = this.LGEMHIAKDDH;
		int blhdjfmemde = KINPFMKIICF.BLHDJFMEMDE;
		uint ndkjenfgbim = this.NDKJENFGBIM;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice3 = renderTargetIdentifier2.m_DepthSlice;
		lgemhiakddh3[2] = depthSlice3;
	}

	// Token: 0x06000224 RID: 548 RVA: 0x00011D60 File Offset: 0x0000FF60
	[Token(Token = "0x6000224")]
	[Address(RVA = "0x228D50", Offset = "0x228150", VA = "0x10228D50")]
	private bool ACKMGFICBJA()
	{
		if (SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)0L)) && SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)2L)))
		{
			this.FGNBDMHGFKK = (RenderTextureFormat)((ulong)13L);
			if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)13L)))
			{
				this.FGNBDMHGFKK = (RenderTextureFormat)((ulong)12L);
				if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)12L)))
				{
					this.FGNBDMHGFKK = (RenderTextureFormat)((ulong)2L);
				}
			}
			return true;
		}
	}

	// Token: 0x06000225 RID: 549 RVA: 0x00011DBC File Offset: 0x0000FFBC
	[Token(Token = "0x6000225")]
	[Address(RVA = "0x22D4C0", Offset = "0x22C8C0", VA = "0x1022D4C0")]
	private void CPHDHGLLKMB(CommandBuffer IOJOAOAJMLA, RenderTargetIdentifier HDKFMPEEKKO, int MHCAEGADDHJ, int JKIJNMNNPMA)
	{
		IOJOAOAJMLA.BeginSample("_Value3");
		RenderTextureFormat fgnbdmhgfkk = this.FGNBDMHGFKK;
		if (this.BlurPasses > 0)
		{
			RenderTargetIdentifier renderTargetIdentifier = this.BlurRadius;
			int klafmbpgodf = KINPFMKIICF.KLAFMBPGODF;
			RenderTargetIdentifier renderTargetIdentifier2;
			renderTargetIdentifier2.m_DepthSlice.m_value = HDKFMPEEKKO;
		}
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice = renderTargetIdentifier3.m_DepthSlice;
		IOJOAOAJMLA.EndSample("|");
	}

	// Token: 0x06000226 RID: 550 RVA: 0x00011E20 File Offset: 0x00010020
	[Token(Token = "0x6000226")]
	[Address(RVA = "0x23B140", Offset = "0x23A540", VA = "0x1023B140")]
	private void MICHADIFGNO(CommandBuffer IOJOAOAJMLA)
	{
		/*
An exception occurred when decompiling this method (06000226)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void AmplifyOcclusionEffect::MICHADIFGNO(UnityEngine.Rendering.CommandBuffer)

 ---> System.ArgumentOutOfRangeException: Non-negative number required. (Parameter 'length')
   at System.Array.Copy(Array sourceArray, Int32 sourceIndex, Array destinationArray, Int32 destinationIndex, Int32 length, Boolean reliable)
   at System.Array.Copy(Array sourceArray, Array destinationArray, Int32 length)
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackSlot.ModifyStack(StackSlot[] stack, Int32 popCount, Int32 pushCount, ByteCode pushDefinition) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 48
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackAnalysis(MethodDef methodDef) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 387
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.Build(MethodDef methodDef, Boolean optimize, DecompilerContext context) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 271
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 112
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x06000227 RID: 551 RVA: 0x00011FD8 File Offset: 0x000101D8
	[Token(Token = "0x6000227")]
	[Address(RVA = "0x22B090", Offset = "0x22A490", VA = "0x1022B090")]
	private bool APAGHPALNFJ()
	{
		CameraType cameraType;
		if (this.NPOPBEMDEIB > (uint)1 && this.FilterEnabled && cameraType == CameraType.SceneView)
		{
			return this.ApplyMethod == AmplifyOcclusionEffect.DLCELPLHDPM.Deferred;
		}
		throw new NullReferenceException();
	}

	// Token: 0x06000228 RID: 552 RVA: 0x00012010 File Offset: 0x00010210
	[Token(Token = "0x6000228")]
	[Address(RVA = "0x23A510", Offset = "0x239910", VA = "0x1023A510")]
	private void LKMFPGFCBKB(ref AmplifyOcclusionEffect.EALPKNPEOEH CLHBCBNHCJG, string CKKGCBCDCAN, CameraEvent BDJCIAIJAPG)
	{
		this.EBBOOGNOIGK(ref CLHBCBNHCJG);
		CLHBCBNHCJG.LIJHMPNFMBN = CKKGCBCDCAN;
		CommandBuffer commandBuffer = new CommandBuffer();
		CLHBCBNHCJG.AOECOKBKPEK = commandBuffer;
		commandBuffer.name = CKKGCBCDCAN;
		CLHBCBNHCJG.OAFOLJJINFB = ref CLHBCBNHCJG;
	}

	// Token: 0x06000229 RID: 553 RVA: 0x0001204C File Offset: 0x0001024C
	[Token(Token = "0x6000229")]
	[Address(RVA = "0x23C710", Offset = "0x23BB10", VA = "0x1023C710")]
	private void NKBPOJLGAAG(CommandBuffer IOJOAOAJMLA, Material JPBFNKKLDKJ, int PPPFAGFCHAN)
	{
		Mesh lpbjoeipgbe = AmplifyOcclusionEffect.LPBJOEIPGBE;
		Matrix4x4 identity = Matrix4x4.identity;
		float m = identity.m01;
		identity.m01 = m;
		float m2 = identity.m02;
		identity.m02 = m2;
		float m3 = identity.m03;
		identity.m03 = m3;
	}

	// Token: 0x0600022A RID: 554 RVA: 0x00012098 File Offset: 0x00010298
	[Token(Token = "0x600022A")]
	[Address(RVA = "0x241EB0", Offset = "0x2412B0", VA = "0x10241EB0")]
	private void PJEBLPILIHM(CommandBuffer IOJOAOAJMLA)
	{
		int num = 0;
		IOJOAOAJMLA.BeginSample("AO 3 - ApplyPostEffect");
		CameraType cameraType;
		if (this.NPOPBEMDEIB > (uint)0 && this.FilterEnabled && cameraType != CameraType.SceneView)
		{
			this.NLHJOOOJKPC(IOJOAOAJMLA);
			CameraType cameraType2;
			if (this.NPOPBEMDEIB > (uint)0 && this.FilterEnabled && cameraType2 != CameraType.SceneView && this.ApplyMethod != AmplifyOcclusionEffect.DLCELPLHDPM.Deferred)
			{
				int num2 = this.CODHMKBKDCH(IOJOAOAJMLA, 0, 0);
			}
			CameraType cameraType3;
			if (this.Downsample && this.FilterDownsample && this.NPOPBEMDEIB > (uint)0 && this.FilterEnabled && cameraType3 != CameraType.SceneView)
			{
				RenderTexture[] lgemhiakddh = this.LGEMHIAKDDH;
				uint gekaohbmian = this.GEKAOHBMIAN;
				int value = num;
				gekaohbmian.m_value = (uint)value;
				RenderTargetIdentifier renderTarget;
				IOJOAOAJMLA.SetRenderTarget(renderTarget);
				Material kfpdiaafkck = AmplifyOcclusionEffect.KFPDIAAFKCK;
				int num3 = this.ALFGGHAHJPK();
				num3 += 37;
				this.OKECPGNCPIE(IOJOAOAJMLA, kfpdiaafkck, num3);
				int value2 = num;
				gekaohbmian.m_value = (uint)value2;
				RenderTargetIdentifier renderTargetIdentifier;
				int depthSlice = renderTargetIdentifier.m_DepthSlice;
			}
			if (!this.DMMOOJGJEPD)
			{
			}
			EELECLABBGB gknibammlhj = this.GKNIBAMMLHJ;
			RenderTargetIdentifier[] dgkfonalaea = this.DGKFONALAEA;
			int num4;
			RenderTargetIdentifier renderTargetIdentifier2 = num4;
			RenderTexture[] lgemhiakddh2 = this.LGEMHIAKDDH;
			RenderTargetIdentifier[] dgkfonalaea2 = this.DGKFONALAEA;
			uint gekaohbmian2 = this.GEKAOHBMIAN;
			RenderTexture renderTexture = lgemhiakddh2[(int)gekaohbmian2];
			int num5 = 0;
			if (dgkfonalaea2.Length <= 1)
			{
				throw new IndexOutOfRangeException();
			}
			dgkfonalaea2[7] = num5;
			dgkfonalaea2[13] = renderTexture;
			RenderTargetIdentifier[] dgkfonalaea3 = this.DGKFONALAEA;
			RenderTargetIdentifier value3 = dgkfonalaea3[0];
			RenderTargetIdentifier renderTargetIdentifier3 = dgkfonalaea3[6];
			gekaohbmian2.m_value = value3;
			Material ajippbilkgd = AmplifyOcclusionEffect.AJIPPBILKGD;
			int num6 = this.ALFGGHAHJPK();
			num6 += 10;
			this.OKECPGNCPIE(IOJOAOAJMLA, ajippbilkgd, num6);
			if (this.DMMOOJGJEPD)
			{
				int dghlmpafbjb = num4;
				int depthSlice2 = num6.m_DepthSlice;
				BuiltinRenderTextureType builtinRenderTextureType;
				builtinRenderTextureType.value__ = depthSlice2;
				int depthSlice3 = builtinRenderTextureType.m_DepthSlice;
				NMEHPFDHBJM.BNLIBDOJECK(IOJOAOAJMLA, dghlmpafbjb);
			}
			CameraType cameraType4;
			if (this.NPOPBEMDEIB <= (uint)0 || !this.FilterEnabled || cameraType4 == CameraType.SceneView || this.ApplyMethod == AmplifyOcclusionEffect.DLCELPLHDPM.Deferred)
			{
				goto IL_219;
			}
			NMEHPFDHBJM.BNLIBDOJECK(IOJOAOAJMLA, 0);
		}
		int klafmbpgodf = KINPFMKIICF.KLAFMBPGODF;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
		BuiltinRenderTextureType builtinRenderTextureType2;
		builtinRenderTextureType2.value__ = depthSlice4;
		RenderTargetIdentifier renderTargetIdentifier5 = builtinRenderTextureType2;
		IL_219:
		RenderTargetIdentifier renderTargetIdentifier6;
		int depthSlice5 = renderTargetIdentifier6.m_DepthSlice;
		IOJOAOAJMLA.EndSample("AO 3 - ApplyPostEffect");
	}

	// Token: 0x0600022B RID: 555 RVA: 0x000122F0 File Offset: 0x000104F0
	[Token(Token = "0x600022B")]
	[Address(RVA = "0x240D70", Offset = "0x240170", VA = "0x10240D70")]
	private void OPBGFLKIDMA()
	{
		RenderTexture[] lgemhiakddh = this.LGEMHIAKDDH;
		if (lgemhiakddh != 0 && (uint)1 < (uint)lgemhiakddh.Length)
		{
			throw new IndexOutOfRangeException();
		}
		this.LGEMHIAKDDH = (ulong)0L;
	}

	// Token: 0x0600022C RID: 556 RVA: 0x00012330 File Offset: 0x00010530
	[Token(Token = "0x600022C")]
	[Address(RVA = "0x22CFB0", Offset = "0x22C3B0", VA = "0x1022CFB0")]
	private bool CBKLKMNJOMC()
	{
		if (this.Downsample && this.FilterDownsample && this.NPOPBEMDEIB > (uint)1 && this.FilterEnabled && this != 0)
		{
			CameraType cameraType;
			return cameraType == (CameraType.SceneView | CameraType.Preview);
		}
	}

	// Token: 0x0600022D RID: 557 RVA: 0x0001236C File Offset: 0x0001056C
	[Token(Token = "0x600022D")]
	[Address(RVA = "0x23ABE0", Offset = "0x239FE0", VA = "0x1023ABE0")]
	private void MCGGINKOOFP()
	{
		int oiggeecnjmh = AmplifyOcclusionEffect.OIGGEECNJMH;
		this.EHCJHDJMNDC = oiggeecnjmh;
		string lcgnmlboogf;
		this.LCGNMLBOOGF = lcgnmlboogf;
		if (this.CEIPBFFGHIO())
		{
			if (this.CacheAware)
			{
				if (SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)-52L)))
				{
					if (SystemInfo.copyTextureSupport != CopyTextureSupport.None)
					{
						if (SystemInfo.graphicsDeviceType != GraphicsDeviceType.Direct3D11 && SystemInfo.graphicsDeviceType != (GraphicsDeviceType)44)
						{
							goto IL_93;
						}
						this.CacheAware = false;
						object[] array = new object[0];
						GraphicsDeviceType graphicsDeviceType = SystemInfo.graphicsDeviceType;
						if (graphicsDeviceType == GraphicsDeviceType.OpenGL2 || graphicsDeviceType != GraphicsDeviceType.OpenGL2)
						{
							throw new IndexOutOfRangeException();
						}
						throw new ArrayTypeMismatchException();
					}
					else
					{
						this.CacheAware = true;
					}
				}
				this.CacheAware = true;
				Debug.LogWarning("_BlendSrc");
			}
			IL_93:
			this.AOENCEMACCP(true);
			this.OEALDLNAOPL();
			if (GraphicsSettings.HasShaderDefine(Graphics.activeTier, (BuiltinShaderDefine)((ulong)37L)))
			{
				this.GAODBJPPAJK = 1506f;
				return;
			}
		}
		else
		{
			Debug.LogError("System.Void Actor::SyncAttack(System.Int32,System.String)");
			base.enabled = true;
		}
	}

	// Token: 0x0600022E RID: 558 RVA: 0x00012454 File Offset: 0x00010654
	[Token(Token = "0x600022E")]
	[Address(RVA = "0x23E220", Offset = "0x23D620", VA = "0x1023E220")]
	private void OHKEBGEIIIF(CommandBuffer IOJOAOAJMLA)
	{
		int num = 0;
		IOJOAOAJMLA.BeginSample("_Size");
		if (this.PerPixelNormals == (AmplifyOcclusionEffect.OLPDIHIKICI)7)
		{
			int fipgamkhaca = KINPFMKIICF.FIPGAMKHACA;
		}
		POOKOGABHME sampleCount = this.SampleCount;
		int pnenacfemcn = NMEHPFDHBJM.PNENACFEMCN;
		int num2;
		if (this.CacheAware)
		{
			int dghlmpafbjb;
			if (this.LHGKKPGJLNO > 0)
			{
				string[] fnkdpbibokh = this.FNKDPBIBOKH;
				if (fnkdpbibokh.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				string text = fnkdpbibokh[0];
				EELECLABBGB gknibammlhj = this.GKNIBAMMLHJ;
				int mjlcnhhomel = this.GKNIBAMMLHJ.MJLCNHHOMEL;
				num2 = mjlcnhhomel;
				int num3;
				RenderTargetIdentifier renderTargetIdentifier = num3;
				RenderTargetIdentifier renderTargetIdentifier2;
				int depthSlice = renderTargetIdentifier2.m_DepthSlice;
				RenderTargetIdentifier renderTargetIdentifier3;
				int depthSlice2 = renderTargetIdentifier3.m_DepthSlice;
				uint num5;
				uint num4 = num5;
				if (num4 != (uint)0)
				{
					NMEHPFDHBJM.BNLIBDOJECK(IOJOAOAJMLA, (int)num4);
				}
				int num6 = num3;
				int gagkjdolbbl = KINPFMKIICF.GAGKJDOLBBL;
				dghlmpafbjb = num6;
			}
			NMEHPFDHBJM.BNLIBDOJECK(IOJOAOAJMLA, dghlmpafbjb);
			int lmjckjkcgmc = KINPFMKIICF.LMJCKJKCGMC;
		}
		int depthSlice5;
		if (this.Downsample && !this.EFNDCJFLENF())
		{
			EELECLABBGB eeleclabbgb = this.GKNIBAMMLHJ;
			int mjlcnhhomel2 = this.GKNIBAMMLHJ.MJLCNHHOMEL;
			eeleclabbgb += num2;
			ulong num7;
			num7 += num7;
			int fglpoicblel = 0;
			int malgodeccek = KINPFMKIICF.MALGODECCEK;
			KINPFMKIICF.FGLPOICBLEL = fglpoicblel;
			RenderTargetIdentifier renderTargetIdentifier4;
			int depthSlice3 = renderTargetIdentifier4.m_DepthSlice;
			IOJOAOAJMLA.EndSample("Command RequestMessage called on client.");
			if (this.BlurEnabled)
			{
				RenderTargetIdentifier renderTargetIdentifier5 = depthSlice3;
			}
			IOJOAOAJMLA.BeginSample("RPC SyncAttack called on server.");
			int klafmbpgodf = KINPFMKIICF.KLAFMBPGODF;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice4 = renderTargetIdentifier6.m_DepthSlice;
			int value = num;
			depthSlice4.m_value = value;
			RenderTargetIdentifier renderTargetIdentifier7;
			depthSlice5 = renderTargetIdentifier7.m_DepthSlice;
			IOJOAOAJMLA.EndSample("_SmoothEnd");
			return;
		}
		int value2 = num;
		depthSlice5.m_value = value2;
		CameraType cameraType;
		if (!this.Downsample || !this.FilterDownsample || this.NPOPBEMDEIB <= (uint)1 || !this.FilterEnabled || cameraType == (CameraType.SceneView | CameraType.Preview))
		{
		}
		int fglpoicblel2 = 0;
		int malgodeccek2 = KINPFMKIICF.MALGODECCEK;
		KINPFMKIICF.FGLPOICBLEL = fglpoicblel2;
		RenderTargetIdentifier renderTargetIdentifier8;
		int depthSlice6 = renderTargetIdentifier8.m_DepthSlice;
		IOJOAOAJMLA.EndSample("Hidden/Post FX/Blit");
		while (!this.BlurEnabled)
		{
		}
		RenderTargetIdentifier renderTargetIdentifier9;
		int depthSlice7 = renderTargetIdentifier9.m_DepthSlice;
	}

	// Token: 0x0600022F RID: 559 RVA: 0x00012654 File Offset: 0x00010854
	[Token(Token = "0x600022F")]
	[Address(RVA = "0x234810", Offset = "0x233C10", VA = "0x10234810")]
	private void HKKDEJLIADL()
	{
		int oiggeecnjmh = AmplifyOcclusionEffect.OIGGEECNJMH;
		this.EHCJHDJMNDC = oiggeecnjmh;
		string lcgnmlboogf;
		this.LCGNMLBOOGF = lcgnmlboogf;
		if (SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)1L)) && SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)4L)))
		{
			this.FGNBDMHGFKK = (RenderTextureFormat)((ulong)48L);
			if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)48L)))
			{
				this.FGNBDMHGFKK = (RenderTextureFormat)((ulong)4294967228L);
				if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)-68L)))
				{
					this.FGNBDMHGFKK = (RenderTextureFormat)((ulong)3L);
				}
			}
			Debug.LogError("Respawning in ");
			base.enabled = true;
			return;
		}
		if (this.CacheAware)
		{
			if (SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)3L)))
			{
				if (SystemInfo.copyTextureSupport != CopyTextureSupport.None)
				{
					if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.OpenGL2 || SystemInfo.graphicsDeviceType == (GraphicsDeviceType)(-29))
					{
						this.CacheAware = false;
						object[] array = new object[0];
						GraphicsDeviceType graphicsDeviceType = SystemInfo.graphicsDeviceType;
						throw new IndexOutOfRangeException();
					}
					goto IL_E1;
				}
				else
				{
					this.CacheAware = false;
				}
			}
			this.CacheAware = false;
			Debug.LogWarning("|");
		}
		IL_E1:
		this.AOENCEMACCP(true);
		this.OLLOFLGBKPF();
		if (GraphicsSettings.HasShaderDefine(Graphics.activeTier, (BuiltinShaderDefine)((ulong)-78L)))
		{
			this.GAODBJPPAJK = 152f;
		}
	}

	// Token: 0x06000230 RID: 560 RVA: 0x00012778 File Offset: 0x00010978
	[Token(Token = "0x6000230")]
	[Address(RVA = "0x22E2E0", Offset = "0x22D6E0", VA = "0x1022E2E0")]
	private bool EALFKPKGFKA()
	{
		CameraType cameraType;
		return this.NPOPBEMDEIB <= (uint)1 || !this.FilterEnabled || this == 0 || cameraType != CameraType.Preview;
	}

	// Token: 0x06000231 RID: 561 RVA: 0x000127A8 File Offset: 0x000109A8
	[Token(Token = "0x6000231")]
	[Address(RVA = "0x2397B0", Offset = "0x238BB0", VA = "0x102397B0")]
	private void KPLKDIEMAAG(CommandBuffer IOJOAOAJMLA, RenderTargetIdentifier HDKFMPEEKKO, int MHCAEGADDHJ, int JKIJNMNNPMA)
	{
		IOJOAOAJMLA.BeginSample("Is server, gotta disconnect everyone.");
		RenderTextureFormat fgnbdmhgfkk = this.FGNBDMHGFKK;
		if (this.BlurPasses > 0)
		{
			RenderTargetIdentifier renderTargetIdentifier = this.BlurRadius;
			int klafmbpgodf = KINPFMKIICF.KLAFMBPGODF;
			RenderTargetIdentifier renderTargetIdentifier2;
			int num = renderTargetIdentifier2.m_DepthSlice;
			int blurRadius = this.BlurRadius;
			num.m_value = HDKFMPEEKKO;
			num -= blurRadius;
			num++;
		}
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice = renderTargetIdentifier3.m_DepthSlice;
		IOJOAOAJMLA.EndSample("_BloomTex2");
	}

	// Token: 0x06000232 RID: 562 RVA: 0x00012824 File Offset: 0x00010A24
	[Token(Token = "0x6000232")]
	[Address(RVA = "0x241250", Offset = "0x240650", VA = "0x10241250")]
	private void OnPreRender()
	{
		this.IGEKHCIOLDC(true);
		bool flag;
		if (!flag)
		{
			Camera component = base.GetComponent<Camera>();
			this.Update();
			return;
		}
		BuiltinShaderMode shaderMode = GraphicsSettings.GetShaderMode((BuiltinShaderType)((ulong)1L));
		AmplifyOcclusionEffect.OLPDIHIKICI bmnjcinandf = this.BMNJCINANDF;
		bool flag2 = shaderMode != BuiltinShaderMode.Disabled;
		if (bmnjcinandf != this.PerPixelNormals || this.GKEIBCCCDCN != this.ApplyMethod || this.JMNCCBMJLKI != flag2 || this.BPPMOHKMMAO == (ulong)0L || this.LJGODMENAPD == (ulong)0L || this.OPPBMHFHMCI == (ulong)0L)
		{
			if (this.ApplyMethod == AmplifyOcclusionEffect.DLCELPLHDPM.Deferred)
			{
			}
			AmplifyOcclusionEffect.OLPDIHIKICI perPixelNormals = this.PerPixelNormals;
			this.BMNJCINANDF = perPixelNormals;
			AmplifyOcclusionEffect.DLCELPLHDPM applyMethod = this.ApplyMethod;
			this.GKEIBCCCDCN = applyMethod;
			bool jmnccbmjlki = flag2;
			this.JMNCCBMJLKI = jmnccbmjlki;
			this.KBAFPBGJGEB = true;
		}
		uint npopbemdeib = this.NPOPBEMDEIB;
		bool flag3;
		if (!flag3)
		{
		}
		uint num;
		flag3 = ((flag3 ? 1U : 0U) - num != 0U);
		num += (flag3 ? 1U : 0U);
		this.GEKAOHBMIAN = num;
		this.NDKJENFGBIM = (flag3 ? 1U : 0U);
		BACEEOMPEID jldpbhjkchf = this.JLDPBHJKCHF;
		if (this.NPOPBEMDEIB <= (uint)0 || this.FilterEnabled)
		{
		}
		this.HHHGGDFHPJJ();
		if (this.KBAFPBGJGEB)
		{
			AmplifyOcclusionEffect.EALPKNPEOEH ljgodmenapd = this.LJGODMENAPD;
		}
		AmplifyOcclusionEffect.DLCELPLHDPM applyMethod2 = this.ApplyMethod;
		if (applyMethod2 != AmplifyOcclusionEffect.DLCELPLHDPM.Debug && applyMethod2 != AmplifyOcclusionEffect.DLCELPLHDPM.PostEffect)
		{
			bool flag4 = !this.GBADOPGBECM;
		}
		this.PPKDKJJGKEK();
	}

	// Token: 0x06000233 RID: 563 RVA: 0x00012974 File Offset: 0x00010B74
	[Token(Token = "0x6000233")]
	[Address(RVA = "0x23B870", Offset = "0x23AC70", VA = "0x1023B870")]
	private void MIPBJPNAFNK()
	{
		bool flag;
		RenderingPath renderingPath;
		RenderingPath renderingPath2;
		if (flag && renderingPath != (RenderingPath)5 && renderingPath2 != (RenderingPath)6)
		{
			int antiAliasing = QualitySettings.antiAliasing;
		}
		int num = 0;
		int antiAliasing2;
		if (num != 0)
		{
			antiAliasing2 = QualitySettings.antiAliasing;
		}
		bool flag2;
		if (flag2)
		{
			bool flag3;
			if (flag3 && this.HJAKGPDDGJE == this.FilterEnabled)
			{
				bool flag4 = this.KAFOLDJLIGC();
				if (this.LGEMHIAKDDH != 0)
				{
					throw new IndexOutOfRangeException();
				}
			}
			else
			{
				this.DOEOMOCADOH();
				this.KBAFPBGJGEB = true;
			}
		}
		if (this.LGEMHIAKDDH != (ulong)0L)
		{
			RenderTexture[] lgemhiakddh = this.LGEMHIAKDDH;
			bool flag5;
			if (!flag5)
			{
			}
			if (lgemhiakddh.Length != 1)
			{
				this.LGEMHIAKDDH = (ulong)0L;
			}
		}
		bool flag6;
		if (flag6)
		{
			int kbdhidgldki = this.GKNIBAMMLHJ.KBDHIDGLDKI;
			int bkmlejiecfg = this.GKNIBAMMLHJ.BKMLEJIECFG;
			RenderTextureFormat fgnbdmhgfkk = this.FGNBDMHGFKK;
			RenderTexture mlekniodgek = NMEHPFDHBJM.PLBNIBCEHKP("FurColorB", bkmlejiecfg, kbdhidgldki, fgnbdmhgfkk, (RenderTextureReadWrite)((ulong)1L), (FilterMode)((ulong)1L), 0, false);
			this.MLEKNIODGEK = mlekniodgek;
		}
		if (this.LGEMHIAKDDH == (ulong)0L && this.FilterEnabled)
		{
			bool flag7;
			if (!flag7)
			{
			}
			RenderTexture[] array = new RenderTexture[6];
			this.LGEMHIAKDDH = array;
			if ((uint)1 < (uint)array.Length)
			{
				string str;
				string ckbkeekgmig = "_TimeX" + str;
				int kbdhidgldki2 = this.GKNIBAMMLHJ.KBDHIDGLDKI;
				RenderTextureFormat bjjophmoikk = this.BJJOPHMOIKK;
				int bkmlejiecfg2 = this.GKNIBAMMLHJ.BKMLEJIECFG;
				RenderTexture renderTexture = NMEHPFDHBJM.PLBNIBCEHKP(ckbkeekgmig, bkmlejiecfg2, kbdhidgldki2, bjjophmoikk, (RenderTextureReadWrite)((ulong)0L), (FilterMode)((ulong)1L), antiAliasing2, true);
				if (renderTexture == 0 || renderTexture != 0)
				{
					throw new IndexOutOfRangeException();
				}
				goto IL_315;
			}
			else
			{
				this.HNGPIAKAAAK = false;
			}
		}
		string[] fnkdpbibokh2;
		if (this.CacheAware)
		{
			RenderTexture mcfpflflema = this.MCFPFLFLEMA;
			bool flag8;
			if (flag8)
			{
				EELECLABBGB gknibammlhj = this.GKNIBAMMLHJ;
				int mjlcnhhomel = this.GKNIBAMMLHJ.MJLCNHHOMEL;
				RenderTexture mcfpflflema2;
				this.MCFPFLFLEMA = mcfpflflema2;
				EELECLABBGB gknibammlhj2 = this.GKNIBAMMLHJ;
				int mjlcnhhomel2 = this.GKNIBAMMLHJ.MJLCNHHOMEL;
				this.FNKDPBIBOKH = (ulong)0L;
				int num2;
				this.LHGKKPGJLNO = num2;
				string[] fnkdpbibokh = new string[num2];
				this.FNKDPBIBOKH = fnkdpbibokh;
				if (this.LHGKKPGJLNO <= 0)
				{
					goto IL_26A;
				}
				int num3 = 0;
				fnkdpbibokh2 = this.FNKDPBIBOKH;
				string str2;
				string text = "CameraFilterPack/VHS_Tracking" + str2;
				string text2;
				if (text != 0)
				{
					if (text == 0)
					{
						goto IL_315;
					}
					text2 = text;
				}
				if (num3 >= fnkdpbibokh2.Length)
				{
					throw new IndexOutOfRangeException();
				}
				fnkdpbibokh2[0] = text2;
				num3++;
			}
			if (this.CacheAware)
			{
				goto IL_26A;
			}
		}
		bool flag9;
		if (flag9)
		{
			this.FNKDPBIBOKH = (ulong)0L;
		}
		IL_26A:
		if (this.MGAPNFIBCGN == this.SampleCount && this.EOKIDKDIGBF == this.Downsample && this.MKNFFHOJDNL == this.CacheAware)
		{
			bool blurEnabled = this.BlurEnabled;
			if (this.JENPNCMLCDM == blurEnabled && ((this.IIMJIEGACLE == this.BlurPasses && this.HGLNEFFAHFG == this.BlurRadius) || !blurEnabled) && this.HJAKGPDDGJE == this.FilterEnabled)
			{
				bool flag10 = this.ODGJHIPHGGJ();
				if (fnkdpbibokh2 == flag10)
				{
					return;
				}
			}
		}
		bool gbadopgbecm;
		this.GBADOPGBECM = gbadopgbecm;
		this.KBAFPBGJGEB = false;
		int ihndjlchcpd = num;
		this.IHNDJLCHCPD = (ihndjlchcpd != 0);
		this.HNGPIAKAAAK = ((uint)1 != 0U);
		return;
		IL_315:
		throw new ArrayTypeMismatchException();
	}

	// Token: 0x06000234 RID: 564 RVA: 0x00012CA4 File Offset: 0x00010EA4
	[Token(Token = "0x6000234")]
	[Address(RVA = "0x23A650", Offset = "0x239A50", VA = "0x1023A650")]
	private void MAOHCDNMDJM(CommandBuffer IOJOAOAJMLA)
	{
		/*
An exception occurred when decompiling this method (06000234)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void AmplifyOcclusionEffect::MAOHCDNMDJM(UnityEngine.Rendering.CommandBuffer)

 ---> System.ArgumentOutOfRangeException: Non-negative number required. (Parameter 'length')
   at System.Array.Copy(Array sourceArray, Int32 sourceIndex, Array destinationArray, Int32 destinationIndex, Int32 length, Boolean reliable)
   at System.Array.Copy(Array sourceArray, Array destinationArray, Int32 length)
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackSlot.ModifyStack(StackSlot[] stack, Int32 popCount, Int32 pushCount, ByteCode pushDefinition) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 48
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackAnalysis(MethodDef methodDef) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 387
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.Build(MethodDef methodDef, Boolean optimize, DecompilerContext context) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 271
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 112
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x06000235 RID: 565 RVA: 0x00012E5C File Offset: 0x0001105C
	[Token(Token = "0x6000235")]
	[Address(RVA = "0x234D90", Offset = "0x234190", VA = "0x10234D90")]
	private void IGEKHCIOLDC(bool KIKOIPGEDIH)
	{
		Material kfpdiaafkck = AmplifyOcclusionEffect.KFPDIAAFKCK;
		bool flag;
		if (flag)
		{
			AmplifyOcclusionEffect.KFPDIAAFKCK = NMEHPFDHBJM.GMKCDKADIOB("Hidden/Amplify Occlusion/Occlusion", KIKOIPGEDIH);
		}
		Material hhlhfobimaa = AmplifyOcclusionEffect.HHLHFOBIMAA;
		bool flag2;
		if (flag2)
		{
			AmplifyOcclusionEffect.HHLHFOBIMAA = NMEHPFDHBJM.GMKCDKADIOB("Hidden/Amplify Occlusion/Blur", KIKOIPGEDIH);
		}
		Material ajippbilkgd = AmplifyOcclusionEffect.AJIPPBILKGD;
		bool flag3;
		if (flag3)
		{
			AmplifyOcclusionEffect.AJIPPBILKGD = NMEHPFDHBJM.GMKCDKADIOB("Hidden/Amplify Occlusion/Apply", KIKOIPGEDIH);
		}
		Material ajippbilkgd2 = AmplifyOcclusionEffect.AJIPPBILKGD;
		bool flag4;
		if (flag4 && "{il2cpp array field local14->}" == (ulong)0L)
		{
			bool flag5 = AmplifyOcclusionEffect.AJIPPBILKGD.GetTag("MRTBlending", false).ToUpper() != "TRUE";
		}
	}

	// Token: 0x06000236 RID: 566 RVA: 0x00012EF8 File Offset: 0x000110F8
	[Token(Token = "0x6000236")]
	[Address(RVA = "0x23F5B0", Offset = "0x23E9B0", VA = "0x1023F5B0")]
	private void OKECPGNCPIE(CommandBuffer IOJOAOAJMLA, Material JPBFNKKLDKJ, int PPPFAGFCHAN)
	{
		Mesh lpbjoeipgbe = AmplifyOcclusionEffect.LPBJOEIPGBE;
		Matrix4x4 identity = Matrix4x4.identity;
		float m = identity.m01;
		identity.m01 = m;
		float m2 = identity.m02;
		identity.m02 = m2;
		float m3 = identity.m03;
		identity.m03 = m3;
	}

	// Token: 0x06000237 RID: 567 RVA: 0x00012F44 File Offset: 0x00011144
	[Token(Token = "0x6000237")]
	[Address(RVA = "0x22B0E0", Offset = "0x22A4E0", VA = "0x1022B0E0")]
	private void BANHFCAIHLM()
	{
		this.IGEKHCIOLDC(false);
		bool flag;
		if (!flag)
		{
			Camera component = base.GetComponent<Camera>();
			this.PNHCOEMKBLH();
			return;
		}
		BuiltinShaderMode shaderMode = GraphicsSettings.GetShaderMode((BuiltinShaderType)((ulong)0L));
		if (this.BMNJCINANDF != this.PerPixelNormals || this.GKEIBCCCDCN != this.ApplyMethod || this.BPPMOHKMMAO == 0 || this.LJGODMENAPD == (ulong)0L || this.OPPBMHFHMCI == (ulong)0L)
		{
			if (this.ApplyMethod == AmplifyOcclusionEffect.DLCELPLHDPM.PostEffect)
			{
			}
			AmplifyOcclusionEffect.OLPDIHIKICI perPixelNormals = this.PerPixelNormals;
			this.BMNJCINANDF = perPixelNormals;
			AmplifyOcclusionEffect.DLCELPLHDPM applyMethod = this.ApplyMethod;
			this.GKEIBCCCDCN = applyMethod;
			this.KBAFPBGJGEB = false;
		}
		uint num = this.NPOPBEMDEIB;
		bool flag2;
		if (!flag2)
		{
		}
		num += num;
		this.GEKAOHBMIAN = num;
		this.NDKJENFGBIM = num;
		this.MIPBJPNAFNK();
		if (this.KBAFPBGJGEB)
		{
			AmplifyOcclusionEffect.EALPKNPEOEH ljgodmenapd = this.LJGODMENAPD;
		}
		AmplifyOcclusionEffect.DLCELPLHDPM applyMethod2 = this.ApplyMethod;
		if (applyMethod2 != (AmplifyOcclusionEffect.DLCELPLHDPM)7 && applyMethod2 != AmplifyOcclusionEffect.DLCELPLHDPM.PostEffect)
		{
			bool flag3 = this.GBADOPGBECM;
		}
		this.ANLIIDNGCFK();
	}

	// Token: 0x06000238 RID: 568 RVA: 0x00013044 File Offset: 0x00011244
	[Token(Token = "0x6000238")]
	[Address(RVA = "0x237ED0", Offset = "0x2372D0", VA = "0x10237ED0")]
	private void KEIPCAJKOMC()
	{
		int oiggeecnjmh = AmplifyOcclusionEffect.OIGGEECNJMH;
		this.EHCJHDJMNDC = oiggeecnjmh;
		string lcgnmlboogf;
		this.LCGNMLBOOGF = lcgnmlboogf;
		if (this.CEIPBFFGHIO())
		{
			if (this.CacheAware)
			{
				if (SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)21L)))
				{
					if (SystemInfo.copyTextureSupport != CopyTextureSupport.None)
					{
						if (SystemInfo.graphicsDeviceType != GraphicsDeviceType.PlayStation3 && SystemInfo.graphicsDeviceType != (GraphicsDeviceType)60)
						{
							goto IL_93;
						}
						this.CacheAware = true;
						object[] array = new object[0];
						GraphicsDeviceType graphicsDeviceType = SystemInfo.graphicsDeviceType;
						if (graphicsDeviceType == GraphicsDeviceType.OpenGL2 || graphicsDeviceType != GraphicsDeviceType.OpenGL2)
						{
							throw new IndexOutOfRangeException();
						}
						throw new ArrayTypeMismatchException();
					}
					else
					{
						this.CacheAware = true;
					}
				}
				this.CacheAware = true;
				Debug.LogWarning("Connected!");
			}
			IL_93:
			this.IGEKHCIOLDC(true);
			this.OLLOFLGBKPF();
			if (GraphicsSettings.HasShaderDefine(Graphics.activeTier, (BuiltinShaderDefine)((ulong)-42L)))
			{
				this.GAODBJPPAJK = 1718f;
				return;
			}
		}
		else
		{
			Debug.LogError("INVASION");
			base.enabled = false;
		}
	}

	// Token: 0x06000239 RID: 569 RVA: 0x0001312C File Offset: 0x0001132C
	[Token(Token = "0x6000239")]
	[Address(RVA = "0x22FA80", Offset = "0x22EE80", VA = "0x1022FA80")]
	private int FALPPMKAOAA()
	{
		if (this.NPOPBEMDEIB <= (uint)1 || this.FilterEnabled)
		{
		}
		return 1;
	}

	// Token: 0x0600023A RID: 570 RVA: 0x00013154 File Offset: 0x00011354
	[Token(Token = "0x600023A")]
	[Address(RVA = "0x233170", Offset = "0x232570", VA = "0x10233170")]
	private void GOHECLMPIGA(CommandBuffer IOJOAOAJMLA)
	{
		/*
An exception occurred when decompiling this method (0600023A)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void AmplifyOcclusionEffect::GOHECLMPIGA(UnityEngine.Rendering.CommandBuffer)

 ---> System.ArgumentOutOfRangeException: Non-negative number required. (Parameter 'length')
   at System.Array.Copy(Array sourceArray, Int32 sourceIndex, Array destinationArray, Int32 destinationIndex, Int32 length, Boolean reliable)
   at System.Array.Copy(Array sourceArray, Array destinationArray, Int32 length)
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackSlot.ModifyStack(StackSlot[] stack, Int32 popCount, Int32 pushCount, ByteCode pushDefinition) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 48
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackAnalysis(MethodDef methodDef) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 387
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.Build(MethodDef methodDef, Boolean optimize, DecompilerContext context) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 271
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 112
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x0600023B RID: 571 RVA: 0x0001330C File Offset: 0x0001150C
	[Token(Token = "0x600023B")]
	[Address(RVA = "0x2358E0", Offset = "0x234CE0", VA = "0x102358E0")]
	private void ILKOLAAGMCL(CommandBuffer IOJOAOAJMLA)
	{
		int num = 0;
		IOJOAOAJMLA.BeginSample("_Circle");
		AmplifyOcclusionEffect.OLPDIHIKICI perPixelNormals = this.PerPixelNormals;
		if (perPixelNormals == AmplifyOcclusionEffect.OLPDIHIKICI.GBuffer || perPixelNormals == (AmplifyOcclusionEffect.OLPDIHIKICI)8)
		{
			int fipgamkhaca = KINPFMKIICF.FIPGAMKHACA;
		}
		POOKOGABHME sampleCount = this.SampleCount;
		int pnenacfemcn = NMEHPFDHBJM.PNENACFEMCN;
		if (this.CacheAware)
		{
			uint num2;
			int dghlmpafbjb;
			if (this.LHGKKPGJLNO > (int)num2)
			{
				string[] fnkdpbibokh = this.FNKDPBIBOKH;
				if (num2 >= (uint)fnkdpbibokh.Length)
				{
					throw new IndexOutOfRangeException();
				}
				uint num3 = num2 + 1U;
				EELECLABBGB gknibammlhj = this.GKNIBAMMLHJ;
				int num4;
				int depthSlice = num4.m_DepthSlice;
				RenderTargetIdentifier renderTargetIdentifier;
				int depthSlice2 = renderTargetIdentifier.m_DepthSlice;
				RenderTargetIdentifier renderTargetIdentifier2;
				int depthSlice3 = renderTargetIdentifier2.m_DepthSlice;
				if (depthSlice2 != 0)
				{
					NMEHPFDHBJM.BNLIBDOJECK(IOJOAOAJMLA, depthSlice2);
				}
				dghlmpafbjb = num4;
				int gagkjdolbbl = KINPFMKIICF.GAGKJDOLBBL;
				uint num6;
				uint num5 = num6;
				num5 += (uint)4;
			}
			NMEHPFDHBJM.BNLIBDOJECK(IOJOAOAJMLA, dghlmpafbjb);
			int lmjckjkcgmc = KINPFMKIICF.LMJCKJKCGMC;
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice4 = renderTargetIdentifier3.m_DepthSlice;
		}
		int depthSlice7;
		if (this.Downsample && !this.IEFAOILJIED())
		{
			int fglpoicblel = 0;
			int malgodeccek = KINPFMKIICF.MALGODECCEK;
			KINPFMKIICF.FGLPOICBLEL = fglpoicblel;
			RenderTargetIdentifier renderTargetIdentifier4;
			int depthSlice5 = renderTargetIdentifier4.m_DepthSlice;
			IOJOAOAJMLA.EndSample("STARTLOCATION");
			if (this.BlurEnabled)
			{
				RenderTargetIdentifier renderTargetIdentifier5 = depthSlice5;
			}
			IOJOAOAJMLA.BeginSample("_Blue_R");
			int klafmbpgodf = KINPFMKIICF.KLAFMBPGODF;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice6 = renderTargetIdentifier6.m_DepthSlice;
			int value = num;
			depthSlice6.m_value = value;
			RenderTargetIdentifier renderTargetIdentifier7;
			depthSlice7 = renderTargetIdentifier7.m_DepthSlice;
			IOJOAOAJMLA.EndSample("|");
			return;
		}
		int value2 = num;
		depthSlice7.m_value = value2;
		CameraType cameraType;
		if (!this.Downsample || !this.FilterDownsample || this.NPOPBEMDEIB <= (uint)1 || !this.FilterEnabled || cameraType == (CameraType.SceneView | CameraType.Preview))
		{
		}
		int fglpoicblel2 = 0;
		int malgodeccek2 = KINPFMKIICF.MALGODECCEK;
		KINPFMKIICF.FGLPOICBLEL = fglpoicblel2;
		RenderTargetIdentifier renderTargetIdentifier8;
		int depthSlice8 = renderTargetIdentifier8.m_DepthSlice;
		IOJOAOAJMLA.EndSample("_Blood");
		while (!this.BlurEnabled)
		{
		}
		RenderTargetIdentifier renderTargetIdentifier9;
		int depthSlice9 = renderTargetIdentifier9.m_DepthSlice;
	}

	// Token: 0x0600023C RID: 572 RVA: 0x000134EC File Offset: 0x000116EC
	[Token(Token = "0x600023C")]
	[Address(RVA = "0x2304D0", Offset = "0x22F8D0", VA = "0x102304D0")]
	private void FGFCJPONLCP()
	{
		this.IGEKHCIOLDC(false);
		bool flag;
		if (!flag)
		{
			Camera component = base.GetComponent<Camera>();
			this.PNHCOEMKBLH();
			return;
		}
		BuiltinShaderMode shaderMode = GraphicsSettings.GetShaderMode((BuiltinShaderType)((ulong)1L));
		if (this.BMNJCINANDF != this.PerPixelNormals || this.GKEIBCCCDCN != this.ApplyMethod || this.BPPMOHKMMAO == 0 || this.LJGODMENAPD == (ulong)0L || this.OPPBMHFHMCI == (ulong)0L)
		{
			if (this.ApplyMethod == AmplifyOcclusionEffect.DLCELPLHDPM.Deferred)
			{
			}
			AmplifyOcclusionEffect.OLPDIHIKICI perPixelNormals = this.PerPixelNormals;
			this.BMNJCINANDF = perPixelNormals;
			AmplifyOcclusionEffect.DLCELPLHDPM applyMethod = this.ApplyMethod;
			this.GKEIBCCCDCN = applyMethod;
			this.KBAFPBGJGEB = true;
		}
		this.GEKAOHBMIAN = (uint)((ulong)0L);
		this.NDKJENFGBIM = (uint)((ulong)0L);
		this.DCFOGGMMFCN();
		if (this.KBAFPBGJGEB)
		{
			AmplifyOcclusionEffect.EALPKNPEOEH ljgodmenapd = this.LJGODMENAPD;
		}
		if (this.ApplyMethod != AmplifyOcclusionEffect.DLCELPLHDPM.PostEffect)
		{
			bool flag2 = !this.GBADOPGBECM;
			this.PPKDKJJGKEK();
			return;
		}
		this.PPKDKJJGKEK();
	}

	// Token: 0x0600023D RID: 573 RVA: 0x000135D8 File Offset: 0x000117D8
	[Token(Token = "0x600023D")]
	[Address(RVA = "0x22A190", Offset = "0x229590", VA = "0x1022A190")]
	private void AMMBMLHHMJN(CommandBuffer IOJOAOAJMLA)
	{
		int num = 0;
		IOJOAOAJMLA.BeginSample("");
		CameraType cameraType;
		if (this.NPOPBEMDEIB > (uint)1 && this.FilterEnabled && cameraType == CameraType.Preview)
		{
			int klafmbpgodf = KINPFMKIICF.KLAFMBPGODF;
			RenderTargetIdentifier renderTargetIdentifier;
			int depthSlice = renderTargetIdentifier.m_DepthSlice;
			BuiltinRenderTextureType builtinRenderTextureType;
			builtinRenderTextureType.value__ = depthSlice;
			RenderTargetIdentifier renderTargetIdentifier2 = builtinRenderTextureType;
		}
		this.NLHJOOOJKPC(IOJOAOAJMLA);
		CameraType cameraType2;
		if (this.NPOPBEMDEIB <= (uint)1 || !this.FilterEnabled || cameraType2 != (CameraType.SceneView | CameraType.Preview) || this.ApplyMethod != AmplifyOcclusionEffect.DLCELPLHDPM.PostEffect)
		{
			int num2 = this.IJPAFGLBDKP(IOJOAOAJMLA, 0, 0);
		}
		CameraType cameraType3;
		if (this.Downsample && this.FilterDownsample && this.NPOPBEMDEIB > (uint)1 && this.FilterEnabled && cameraType3 == (CameraType.SceneView | CameraType.Preview))
		{
			RenderTexture[] lgemhiakddh = this.LGEMHIAKDDH;
			uint gekaohbmian = this.GEKAOHBMIAN;
			int value = num;
			gekaohbmian.m_value = (uint)value;
			RenderTargetIdentifier renderTarget;
			IOJOAOAJMLA.SetRenderTarget(renderTarget);
			Material kfpdiaafkck = AmplifyOcclusionEffect.KFPDIAAFKCK;
			int num3 = this.LGCNPIKHPHP();
			num3 += 64;
			this.DCDGAJELMAP(IOJOAOAJMLA, kfpdiaafkck, num3);
			int value2 = num;
			gekaohbmian.m_value = (uint)value2;
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice2 = renderTargetIdentifier3.m_DepthSlice;
		}
		RenderTargetIdentifier[] ldbeboifgkg = this.LDBEBOIFGKG;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice3 = renderTargetIdentifier4.m_DepthSlice;
		if (ldbeboifgkg.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		ldbeboifgkg[6] = depthSlice3;
		RenderTexture[] lgemhiakddh2 = this.LGEMHIAKDDH;
		RenderTargetIdentifier[] ldbeboifgkg2 = this.LDBEBOIFGKG;
		uint gekaohbmian2 = this.GEKAOHBMIAN;
		RenderTexture renderTexture = lgemhiakddh2[(int)gekaohbmian2];
		int num4 = 0;
		if (ldbeboifgkg2.Length > 1)
		{
			ldbeboifgkg2[7] = num4;
			ldbeboifgkg2[13] = renderTexture;
			RenderTargetIdentifier[] ldbeboifgkg3 = this.LDBEBOIFGKG;
			RenderTargetIdentifier value3 = ldbeboifgkg3[0];
			RenderTargetIdentifier renderTargetIdentifier5 = ldbeboifgkg3[6];
			gekaohbmian2.m_value = value3;
			Material ajippbilkgd = AmplifyOcclusionEffect.AJIPPBILKGD;
			if (this.NPOPBEMDEIB <= (uint)1 || this.FilterEnabled)
			{
			}
			this.NHMHKNFPOBH(IOJOAOAJMLA, ajippbilkgd, 1);
			CameraType cameraType4;
			if (this.NPOPBEMDEIB <= (uint)1 || !this.FilterEnabled || cameraType4 != (CameraType.SceneView | CameraType.Preview) || this.ApplyMethod != AmplifyOcclusionEffect.DLCELPLHDPM.PostEffect)
			{
			}
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice4 = renderTargetIdentifier6.m_DepthSlice;
			IOJOAOAJMLA.EndSample("_Brightness");
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x0600023E RID: 574 RVA: 0x000137F8 File Offset: 0x000119F8
	[Token(Token = "0x600023E")]
	[Address(RVA = "0x23D080", Offset = "0x23C480", VA = "0x1023D080")]
	private bool ODGJHIPHGGJ()
	{
		if (this.Downsample && this.FilterDownsample && this.NPOPBEMDEIB > (uint)1 && this.FilterEnabled && this != 0)
		{
			CameraType cameraType;
			return cameraType == (CameraType)0;
		}
	}

	// Token: 0x0600023F RID: 575 RVA: 0x00013834 File Offset: 0x00011A34
	[Token(Token = "0x600023F")]
	[Address(RVA = "0x23AE30", Offset = "0x23A230", VA = "0x1023AE30")]
	private void MDEJHNNGEEB()
	{
		int oiggeecnjmh = AmplifyOcclusionEffect.OIGGEECNJMH;
		this.EHCJHDJMNDC = oiggeecnjmh;
		string lcgnmlboogf;
		this.LCGNMLBOOGF = lcgnmlboogf;
		if (this.KJDBFEFIFIA())
		{
			if (this.CacheAware)
			{
				if (SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)-110L)))
				{
					if (SystemInfo.copyTextureSupport != CopyTextureSupport.None)
					{
						if (SystemInfo.graphicsDeviceType != GraphicsDeviceType.OpenGL2 && SystemInfo.graphicsDeviceType != (GraphicsDeviceType)(-114))
						{
							goto IL_93;
						}
						this.CacheAware = true;
						object[] array = new object[0];
						GraphicsDeviceType graphicsDeviceType = SystemInfo.graphicsDeviceType;
						if (graphicsDeviceType == GraphicsDeviceType.OpenGL2 || graphicsDeviceType != GraphicsDeviceType.OpenGL2)
						{
							throw new IndexOutOfRangeException();
						}
						throw new ArrayTypeMismatchException();
					}
					else
					{
						this.CacheAware = false;
					}
				}
				this.CacheAware = true;
				Debug.LogWarning("Custards");
			}
			IL_93:
			this.IGEKHCIOLDC(true);
			this.GFCGFIAHAAI();
			if (GraphicsSettings.HasShaderDefine(Graphics.activeTier, (BuiltinShaderDefine)((ulong)74L)))
			{
				this.GAODBJPPAJK = 1406f;
				return;
			}
		}
		else
		{
			Debug.LogError(" ");
			base.enabled = false;
		}
	}

	// Token: 0x06000240 RID: 576 RVA: 0x0001391C File Offset: 0x00011B1C
	[Token(Token = "0x6000240")]
	[Address(RVA = "0x23A230", Offset = "0x239630", VA = "0x1023A230")]
	private void LIIKBFJHGLK(CommandBuffer IOJOAOAJMLA)
	{
		RenderTexture[] lgemhiakddh2;
		if (this.HNGPIAKAAAK)
		{
			this.HNGPIAKAAAK = false;
			if (this.LGEMHIAKDDH != (ulong)0L)
			{
				RenderTexture mlekniodgek = this.MLEKNIODGEK;
				bool flag;
				if (flag)
				{
					RenderTexture[] lgemhiakddh = this.LGEMHIAKDDH;
					if (lgemhiakddh.Length > 0)
					{
						int depthSlice = lgemhiakddh.m_DepthSlice;
						lgemhiakddh[2] = depthSlice;
						lgemhiakddh2 = this.LGEMHIAKDDH;
					}
				}
			}
		}
		float filterBlending = this.FilterBlending;
		float filterResponse = this.FilterResponse;
		int klafmbpgodf = KINPFMKIICF.KLAFMBPGODF;
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice2 = renderTargetIdentifier.m_DepthSlice;
		lgemhiakddh2[2] = depthSlice2;
		RenderTexture[] lgemhiakddh3 = this.LGEMHIAKDDH;
		int blhdjfmemde = KINPFMKIICF.BLHDJFMEMDE;
		uint ndkjenfgbim = this.NDKJENFGBIM;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice3 = renderTargetIdentifier2.m_DepthSlice;
		lgemhiakddh3[2] = depthSlice3;
	}

	// Token: 0x06000241 RID: 577 RVA: 0x000139DC File Offset: 0x00011BDC
	[Token(Token = "0x6000241")]
	[Address(RVA = "0x23CAE0", Offset = "0x23BEE0", VA = "0x1023CAE0")]
	private void NLOGODPNGGI()
	{
		Mesh lpbjoeipgbe = AmplifyOcclusionEffect.LPBJOEIPGBE;
		bool flag;
		if (flag)
		{
			AmplifyOcclusionEffect.LPBJOEIPGBE = new Mesh();
			Mesh lpbjoeipgbe2 = AmplifyOcclusionEffect.LPBJOEIPGBE;
			Vector3[] array = new Vector3[1];
			array[5] = array;
			array[2] = array;
			array[11] = array;
			if (array.Length <= 0)
			{
				throw new IndexOutOfRangeException();
			}
			array[2] = array;
			lpbjoeipgbe2.vertices = array;
			Mesh lpbjoeipgbe3 = AmplifyOcclusionEffect.LPBJOEIPGBE;
			Vector2[] array2 = new Vector2[5];
			int num = 0;
			ulong num3;
			ulong num2 = num3;
			array2[0] = num;
			array2[1] = num2;
			int num4 = 0;
			array2[0] = num4;
			array2[1] = num2;
			int num5 = 0;
			ulong num7;
			ulong num6 = num7;
			array2[4] = num5;
			array2[5] = num6;
			int num8 = 0;
			if (array2.Length <= 7)
			{
				throw new IndexOutOfRangeException();
			}
			array2[14] = num8;
			array2[15] = num6;
			lpbjoeipgbe3.uv = array2;
			Mesh lpbjoeipgbe4 = AmplifyOcclusionEffect.LPBJOEIPGBE;
			int[] array3 = new int[7];
			RuntimeHelpers.InitializeArray(array3, fieldof(<PrivateImplementationDetails>.9365FDAD4BD75AEF9446E0B22483D217BE36E309).FieldHandle);
			lpbjoeipgbe4.triangles = array3;
			Mesh lpbjoeipgbe5 = AmplifyOcclusionEffect.LPBJOEIPGBE;
			Vector3[] normals = new Vector3[1];
			lpbjoeipgbe5.normals = normals;
			Mesh lpbjoeipgbe6 = AmplifyOcclusionEffect.LPBJOEIPGBE;
			Vector4[] tangents = new Vector4[0];
			lpbjoeipgbe6.tangents = tangents;
			Mesh lpbjoeipgbe7 = AmplifyOcclusionEffect.LPBJOEIPGBE;
			Color32[] colors = new Color32[1];
			lpbjoeipgbe7.colors32 = colors;
			Mesh lpbjoeipgbe8 = AmplifyOcclusionEffect.LPBJOEIPGBE;
			Color[] colors2 = new Color[0];
			lpbjoeipgbe8.colors = colors2;
		}
	}

	// Token: 0x06000242 RID: 578 RVA: 0x00013B88 File Offset: 0x00011D88
	[Token(Token = "0x6000242")]
	[Address(RVA = "0x230370", Offset = "0x22F770", VA = "0x10230370")]
	private void FFPDDIAFGKP(CommandBuffer IOJOAOAJMLA)
	{
		this.HNGPIAKAAAK = false;
		if (this.LGEMHIAKDDH != (ulong)0L)
		{
			RenderTexture mlekniodgek = this.MLEKNIODGEK;
			bool flag;
			if (flag)
			{
				RenderTexture[] lgemhiakddh = this.LGEMHIAKDDH;
				int num = 0;
				int num2 = 0;
				if (num2 < lgemhiakddh.Length)
				{
					int depthSlice = lgemhiakddh.m_DepthSlice;
					this.ApplyMethod = (AmplifyOcclusionEffect.DLCELPLHDPM)depthSlice;
					RenderTexture[] lgemhiakddh2 = this.LGEMHIAKDDH;
					num++;
				}
			}
		}
	}

	// Token: 0x06000243 RID: 579 RVA: 0x00013BF8 File Offset: 0x00011DF8
	[Token(Token = "0x6000243")]
	[Address(RVA = "0x234C80", Offset = "0x234080", VA = "0x10234C80")]
	private bool IEFAOILJIED()
	{
		CameraType cameraType;
		return !this.Downsample || !this.FilterDownsample || this.NPOPBEMDEIB <= (uint)1 || !this.FilterEnabled || this == 0 || cameraType != CameraType.Preview;
	}

	// Token: 0x06000244 RID: 580 RVA: 0x00013C38 File Offset: 0x00011E38
	[Token(Token = "0x6000244")]
	[Address(RVA = "0x22E320", Offset = "0x22D720", VA = "0x1022E320")]
	private void EBBOOGNOIGK(ref AmplifyOcclusionEffect.EALPKNPEOEH CLHBCBNHCJG)
	{
		uint num;
		int num2;
		if (num < (uint)num2)
		{
			if (num >= (uint)num2)
			{
				throw new IndexOutOfRangeException();
			}
			string text;
			if (string.Equals(text, text))
			{
				throw new IndexOutOfRangeException();
			}
			num += (uint)1;
		}
		CLHBCBNHCJG.LIJHMPNFMBN = (ulong)0L;
		CLHBCBNHCJG.OAFOLJJINFB = (CameraEvent)((ulong)0L);
	}

	// Token: 0x06000245 RID: 581 RVA: 0x00013C80 File Offset: 0x00011E80
	[Token(Token = "0x6000245")]
	[Address(RVA = "0x240E10", Offset = "0x240210", VA = "0x10240E10")]
	private void Reset()
	{
		if (this.BPPMOHKMMAO != (ulong)0L)
		{
		}
		if (this.LJGODMENAPD != (ulong)0L)
		{
		}
		if (this.OPPBMHFHMCI != (ulong)0L)
		{
		}
		this.LLCDFMGIAJJ();
		this.FNKDPBIBOKH = (ulong)0L;
	}

	// Token: 0x06000246 RID: 582 RVA: 0x00013CC0 File Offset: 0x00011EC0
	[Token(Token = "0x6000246")]
	[Address(RVA = "0x228C80", Offset = "0x228080", VA = "0x10228C80")]
	private void ACCHPILLOPE()
	{
		if (this.BPPMOHKMMAO != (ulong)0L)
		{
		}
		if (this.LJGODMENAPD != (ulong)0L)
		{
		}
		if (this.OPPBMHFHMCI != (ulong)0L)
		{
		}
		this.HAONCPOIIJA();
		this.FNKDPBIBOKH = (ulong)0L;
	}

	// Token: 0x06000247 RID: 583 RVA: 0x00013D00 File Offset: 0x00011F00
	[Token(Token = "0x6000247")]
	[Address(RVA = "0x22E0A0", Offset = "0x22D4A0", VA = "0x1022E0A0")]
	private bool DKPIHKCLLCC()
	{
		CameraType cameraType;
		return this.NPOPBEMDEIB <= (uint)1 || !this.FilterEnabled || cameraType != CameraType.SceneView || this.ApplyMethod != AmplifyOcclusionEffect.DLCELPLHDPM.Deferred;
	}

	// Token: 0x06000248 RID: 584 RVA: 0x00013D38 File Offset: 0x00011F38
	[Token(Token = "0x6000248")]
	[Address(RVA = "0x228B00", Offset = "0x227F00", VA = "0x10228B00")]
	private void ABPNKPENEIB()
	{
		string name;
		do
		{
			if (this.BPPMOHKMMAO != (ulong)0L)
			{
			}
			if (this.LJGODMENAPD == (ulong)0L)
			{
				goto IL_6A;
			}
			CommandBuffer[] array;
			if (array.Length <= 1)
			{
				goto IL_45;
			}
			if (array.Length <= 1)
			{
				goto IL_8B;
			}
			name = array[1].name;
		}
		while (!string.Equals(name, name));
		throw new IndexOutOfRangeException();
		IL_45:
		this.LJGODMENAPD.LIJHMPNFMBN = (ulong)0L;
		this.LJGODMENAPD.OAFOLJJINFB = (CameraEvent)((ulong)0L);
		this.LJGODMENAPD = (ulong)0L;
		IL_6A:
		if (this.OPPBMHFHMCI != (ulong)0L)
		{
		}
		this.LLCDFMGIAJJ();
		this.FNKDPBIBOKH = (ulong)0L;
		return;
		IL_8B:
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06000249 RID: 585 RVA: 0x00013DD8 File Offset: 0x00011FD8
	[Token(Token = "0x6000249")]
	[Address(RVA = "0x2363D0", Offset = "0x2357D0", VA = "0x102363D0")]
	private void INAIBEHDADM()
	{
		bool flag;
		if (!flag)
		{
			Camera component = base.GetComponent<Camera>();
			return;
		}
		AmplifyOcclusionEffect.OLPDIHIKICI perPixelNormals = this.PerPixelNormals;
		RenderingPath renderingPath;
		if (renderingPath == (RenderingPath)7)
		{
			if (perPixelNormals != AmplifyOcclusionEffect.OLPDIHIKICI.None)
			{
				goto IL_7B;
			}
			this.KBAFPBGJGEB = (perPixelNormals != AmplifyOcclusionEffect.OLPDIHIKICI.None);
			this.PerPixelNormals = (AmplifyOcclusionEffect.OLPDIHIKICI)((ulong)2L);
			CameraType cameraType;
			if (cameraType == (CameraType.SceneView | CameraType.Preview))
			{
				goto IL_7B;
			}
		}
		if (perPixelNormals != AmplifyOcclusionEffect.OLPDIHIKICI.None)
		{
			this.KBAFPBGJGEB = true;
			this.PerPixelNormals = (AmplifyOcclusionEffect.OLPDIHIKICI)((ulong)1L);
			CameraType cameraType2;
			if (cameraType2 != CameraType.SceneView)
			{
				Debug.LogWarning("DITHERING");
			}
		}
		if (this.ApplyMethod == AmplifyOcclusionEffect.DLCELPLHDPM.Deferred)
		{
			this.KBAFPBGJGEB = true;
			this.ApplyMethod = (AmplifyOcclusionEffect.DLCELPLHDPM)((ulong)1L);
			CameraType cameraType3;
			if (cameraType3 != CameraType.Game)
			{
				Debug.LogWarning("Hue");
			}
		}
		IL_7B:
		DepthTextureMode depthTextureMode;
		if (depthTextureMode == DepthTextureMode.Depth)
		{
		}
		DepthTextureMode depthTextureMode2;
		if (this.PerPixelNormals != AmplifyOcclusionEffect.OLPDIHIKICI.None || depthTextureMode2 == (DepthTextureMode.DepthNormals | DepthTextureMode.MotionVectors))
		{
		}
		while (this.NPOPBEMDEIB <= (uint)1)
		{
		}
		while (!this.FilterEnabled)
		{
		}
		CameraType cameraType4;
		while (cameraType4 != (CameraType)0)
		{
		}
		while (this.ApplyMethod != (AmplifyOcclusionEffect.DLCELPLHDPM)cameraType4)
		{
		}
		DepthTextureMode depthTextureMode3;
		while (depthTextureMode3 != DepthTextureMode.Depth)
		{
		}
	}

	// Token: 0x0600024A RID: 586 RVA: 0x00002050 File Offset: 0x00000250
	// Note: this type is marked as 'beforefieldinit'.
	[Token(Token = "0x600024A")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	static AmplifyOcclusionEffect()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x0600024B RID: 587 RVA: 0x00013EA0 File Offset: 0x000120A0
	[Token(Token = "0x600024B")]
	[Address(RVA = "0x22FAC0", Offset = "0x22EEC0", VA = "0x1022FAC0")]
	private void FANMHPIGHEG()
	{
		bool flag;
		RenderingPath renderingPath;
		RenderingPath renderingPath2;
		if (flag && renderingPath != RenderingPath.DeferredShading && renderingPath2 != RenderingPath.DeferredLighting)
		{
			int antiAliasing = QualitySettings.antiAliasing;
		}
		int num = 0;
		int antiAliasing2;
		if (num != 0)
		{
			antiAliasing2 = QualitySettings.antiAliasing;
		}
		bool flag2;
		if (flag2)
		{
			bool flag3;
			if (flag3 && this.HJAKGPDDGJE == this.FilterEnabled)
			{
				bool flag4 = this.ODGJHIPHGGJ();
				if (this.LGEMHIAKDDH != 0)
				{
					throw new IndexOutOfRangeException();
				}
			}
			else
			{
				this.HAONCPOIIJA();
				this.KBAFPBGJGEB = true;
			}
		}
		if (this.LGEMHIAKDDH != (ulong)0L)
		{
			RenderTexture[] lgemhiakddh = this.LGEMHIAKDDH;
			bool flag5;
			if (!flag5)
			{
			}
			if (lgemhiakddh.Length != 6)
			{
				this.LGEMHIAKDDH = (ulong)0L;
			}
		}
		bool flag6;
		if (flag6)
		{
			int kbdhidgldki = this.GKNIBAMMLHJ.KBDHIDGLDKI;
			int bkmlejiecfg = this.GKNIBAMMLHJ.BKMLEJIECFG;
			RenderTextureFormat fgnbdmhgfkk = this.FGNBDMHGFKK;
			RenderTexture mlekniodgek = NMEHPFDHBJM.PLBNIBCEHKP("STARTLOCATION", bkmlejiecfg, kbdhidgldki, fgnbdmhgfkk, (RenderTextureReadWrite)((ulong)1L), (FilterMode)((ulong)0L), 1, false);
			this.MLEKNIODGEK = mlekniodgek;
		}
		if (this.LGEMHIAKDDH == (ulong)0L && this.FilterEnabled)
		{
			bool flag7;
			if (!flag7)
			{
			}
			RenderTexture[] array = new RenderTexture[2];
			this.LGEMHIAKDDH = array;
			if (0 < array.Length)
			{
				string str;
				string ckbkeekgmig = "Hidden/Post FX/FXAA" + str;
				int kbdhidgldki2 = this.GKNIBAMMLHJ.KBDHIDGLDKI;
				RenderTextureFormat bjjophmoikk = this.BJJOPHMOIKK;
				int bkmlejiecfg2 = this.GKNIBAMMLHJ.BKMLEJIECFG;
				RenderTexture renderTexture = NMEHPFDHBJM.PLBNIBCEHKP(ckbkeekgmig, bkmlejiecfg2, kbdhidgldki2, bjjophmoikk, (RenderTextureReadWrite)((ulong)1L), (FilterMode)((ulong)1L), antiAliasing2, false);
				if (renderTexture == 0 || renderTexture != 0)
				{
					throw new IndexOutOfRangeException();
				}
				goto IL_314;
			}
			else
			{
				this.HNGPIAKAAAK = true;
			}
		}
		string[] fnkdpbibokh2;
		if (this.CacheAware)
		{
			RenderTexture mcfpflflema = this.MCFPFLFLEMA;
			bool flag8;
			if (flag8)
			{
				EELECLABBGB gknibammlhj = this.GKNIBAMMLHJ;
				int mjlcnhhomel = this.GKNIBAMMLHJ.MJLCNHHOMEL;
				RenderTexture mcfpflflema2;
				this.MCFPFLFLEMA = mcfpflflema2;
				EELECLABBGB gknibammlhj2 = this.GKNIBAMMLHJ;
				int mjlcnhhomel2 = this.GKNIBAMMLHJ.MJLCNHHOMEL;
				this.FNKDPBIBOKH = (ulong)0L;
				int num2;
				this.LHGKKPGJLNO = num2;
				string[] fnkdpbibokh = new string[num2];
				this.FNKDPBIBOKH = fnkdpbibokh;
				if (this.LHGKKPGJLNO <= 0)
				{
					goto IL_269;
				}
				int num3 = 0;
				fnkdpbibokh2 = this.FNKDPBIBOKH;
				string str2;
				string text = "_ReflectionFresnel" + str2;
				string text2;
				if (text != 0)
				{
					if (text == 0)
					{
						goto IL_314;
					}
					text2 = text;
				}
				if (num3 >= fnkdpbibokh2.Length)
				{
					throw new IndexOutOfRangeException();
				}
				fnkdpbibokh2[0] = text2;
				num3++;
			}
			if (this.CacheAware)
			{
				goto IL_269;
			}
		}
		bool flag9;
		if (flag9)
		{
			this.FNKDPBIBOKH = (ulong)0L;
		}
		IL_269:
		if (this.MGAPNFIBCGN == this.SampleCount && this.EOKIDKDIGBF == this.Downsample && this.MKNFFHOJDNL == this.CacheAware)
		{
			bool blurEnabled = this.BlurEnabled;
			if (this.JENPNCMLCDM == blurEnabled && ((this.IIMJIEGACLE == this.BlurPasses && this.HGLNEFFAHFG == this.BlurRadius) || !blurEnabled) && this.HJAKGPDDGJE == this.FilterEnabled)
			{
				bool flag10 = this.CBKLKMNJOMC();
				if (fnkdpbibokh2 == flag10)
				{
					return;
				}
			}
		}
		bool gbadopgbecm;
		this.GBADOPGBECM = gbadopgbecm;
		this.KBAFPBGJGEB = false;
		int ihndjlchcpd = num;
		this.IHNDJLCHCPD = (ihndjlchcpd != 0);
		this.HNGPIAKAAAK = ((uint)1 != 0U);
		return;
		IL_314:
		throw new ArrayTypeMismatchException();
	}

	// Token: 0x0600024C RID: 588 RVA: 0x000141CC File Offset: 0x000123CC
	[Token(Token = "0x600024C")]
	[Address(RVA = "0x23FE30", Offset = "0x23F230", VA = "0x1023FE30")]
	private void OMEGMMKNNCA(CommandBuffer IOJOAOAJMLA, bool LEOLADBHIEG)
	{
		int num = 0;
		IOJOAOAJMLA.BeginSample("SceneLight");
		EELECLABBGB gknibammlhj = this.GKNIBAMMLHJ;
		BuiltinRenderTextureType builtinRenderTextureType;
		int num2;
		builtinRenderTextureType.value__ = num2;
		int depthSlice = builtinRenderTextureType.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice2 = renderTargetIdentifier.m_DepthSlice;
		BuiltinRenderTextureType builtinRenderTextureType2;
		builtinRenderTextureType2.value__ = depthSlice2;
		int depthSlice3 = builtinRenderTextureType2.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice4 = renderTargetIdentifier2.m_DepthSlice;
		int jnbjglmcfok = KINPFMKIICF.JNBJGLMCFOK;
		int koalnojeaii = KINPFMKIICF.KOALNOJEAII;
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice5 = renderTargetIdentifier3.m_DepthSlice;
		CameraType cameraType;
		if (this.NPOPBEMDEIB > (uint)1 && this.FilterEnabled && cameraType == CameraType.SceneView)
		{
			this.AHECGOOJILB(IOJOAOAJMLA);
			if (this.DKPIHKCLLCC())
			{
				int num3 = this.IJPAFGLBDKP(IOJOAOAJMLA, 0, 0);
			}
			if (this.PIEDMMFKJPG)
			{
				RenderTexture[] lgemhiakddh = this.LGEMHIAKDDH;
				uint gekaohbmian = this.GEKAOHBMIAN;
				int value = num;
				gekaohbmian.m_value = (uint)value;
				RenderTargetIdentifier renderTargetIdentifier4;
				renderTargetIdentifier4.m_DepthSlice = koalnojeaii;
				IOJOAOAJMLA.SetRenderTarget(renderTargetIdentifier4);
				Material kfpdiaafkck = AmplifyOcclusionEffect.KFPDIAAFKCK;
				int num4 = this.LGCNPIKHPHP();
				num4 += 44;
				this.NKBPOJLGAAG(IOJOAOAJMLA, kfpdiaafkck, num4);
				int num5 = num;
				gekaohbmian.m_value = (uint)num5;
				this.JBPALPPBLLH.m_Type = (BuiltinRenderTextureType)num5;
			}
			RenderTargetIdentifier[] jbpalppbllh = this.JBPALPPBLLH;
			RenderTargetIdentifier[] lkclnibcbcm = this.LKCLNIBCBCM;
			RenderTargetIdentifier[] jbpalppbllh2 = this.JBPALPPBLLH;
			RenderTargetIdentifier[] lkclnibcbcm2 = this.LKCLNIBCBCM;
			RenderTexture[] lgemhiakddh2 = this.LGEMHIAKDDH;
			RenderTargetIdentifier[] lkclnibcbcm3 = this.LKCLNIBCBCM;
			uint gekaohbmian2 = this.GEKAOHBMIAN;
			RenderTexture renderTexture = lgemhiakddh2[(int)gekaohbmian2];
			int type = 0;
			RenderTargetIdentifier[] lkclnibcbcm4 = this.LKCLNIBCBCM;
			lkclnibcbcm4.m_Type = (BuiltinRenderTextureType)type;
			lkclnibcbcm4[2] = renderTexture;
			Material ajippbilkgd = AmplifyOcclusionEffect.AJIPPBILKGD;
			int num6 = this.IOPDGGMACBC();
			num6 += 4;
			this.NHMHKNFPOBH(IOJOAOAJMLA, ajippbilkgd, num6);
			if (!this.APAGHPALNFJ())
			{
				goto IL_1B6;
			}
			NMEHPFDHBJM.BNLIBDOJECK(IOJOAOAJMLA, 0);
		}
		int klafmbpgodf = KINPFMKIICF.KLAFMBPGODF;
		RenderTargetIdentifier[] jbpalppbllh3 = this.JBPALPPBLLH;
		IL_1B6:
		NMEHPFDHBJM.BNLIBDOJECK(IOJOAOAJMLA, LEOLADBHIEG ? 1 : 0);
		NMEHPFDHBJM.BNLIBDOJECK(IOJOAOAJMLA, num2);
		CameraType cameraType2;
		if (this.NPOPBEMDEIB > (uint)1 && this.FilterEnabled && cameraType2 == CameraType.Preview)
		{
			int klafmbpgodf2 = KINPFMKIICF.KLAFMBPGODF;
			RenderTargetIdentifier[] cclbdnofbgc = this.CCLBDNOFBGC;
		}
		this.LIIKBFJHGLK(IOJOAOAJMLA);
		if (this.DKPIHKCLLCC())
		{
			int num7 = this.PAMFMBLPDKD(IOJOAOAJMLA, 0, 0);
		}
		if (this.EFNDCJFLENF())
		{
			RenderTexture[] lgemhiakddh3 = this.LGEMHIAKDDH;
			uint gekaohbmian3 = this.GEKAOHBMIAN;
			int value2 = num;
			gekaohbmian3.m_value = (uint)value2;
			RenderTargetIdentifier renderTarget;
			IOJOAOAJMLA.SetRenderTarget(renderTarget);
			Material kfpdiaafkck2 = AmplifyOcclusionEffect.KFPDIAAFKCK;
			int num8 = this.IOPDGGMACBC();
			num8 += -100;
			this.NKBPOJLGAAG(IOJOAOAJMLA, kfpdiaafkck2, num8);
			int num9 = num;
			gekaohbmian3.m_value = (uint)num9;
			this.CCLBDNOFBGC.m_Type = (BuiltinRenderTextureType)num9;
		}
		if (!this.DMMOOJGJEPD)
		{
			RenderTargetIdentifier[] cclbdnofbgc2 = this.CCLBDNOFBGC;
			RenderTargetIdentifier[] bfmphhmbdmk = this.BFMPHHMBDMK;
			RenderTargetIdentifier[] cclbdnofbgc3 = this.CCLBDNOFBGC;
			RenderTargetIdentifier[] bfmphhmbdmk2 = this.BFMPHHMBDMK;
			RenderTexture[] lgemhiakddh4 = this.LGEMHIAKDDH;
			RenderTargetIdentifier[] bfmphhmbdmk3 = this.BFMPHHMBDMK;
			throw new IndexOutOfRangeException();
		}
		EELECLABBGB gknibammlhj2 = this.GKNIBAMMLHJ;
		RenderTargetIdentifier[] jiokfbmlkaa = this.JIOKFBMLKAA;
		int nameID;
		RenderTargetIdentifier renderTargetIdentifier5 = nameID;
		RenderTexture[] lgemhiakddh5 = this.LGEMHIAKDDH;
		RenderTargetIdentifier[] jiokfbmlkaa2 = this.JIOKFBMLKAA;
		throw new IndexOutOfRangeException();
	}

	// Token: 0x0600024D RID: 589 RVA: 0x000145D0 File Offset: 0x000127D0
	[Token(Token = "0x600024D")]
	[Address(RVA = "0x233030", Offset = "0x232430", VA = "0x10233030")]
	private void GLIAEAGMHMK(CommandBuffer IOJOAOAJMLA)
	{
		BACEEOMPEID jldpbhjkchf = this.JLDPBHJKCHF;
		if (this.NPOPBEMDEIB <= (uint)0 || this.FilterEnabled)
		{
		}
	}

	// Token: 0x0600024E RID: 590 RVA: 0x00014600 File Offset: 0x00012800
	[Token(Token = "0x600024E")]
	[Address(RVA = "0x230240", Offset = "0x22F640", VA = "0x10230240")]
	private void FCAGCMDAFOI(ref AmplifyOcclusionEffect.EALPKNPEOEH CLHBCBNHCJG)
	{
		int num = 0;
		int num2;
		if (0 < num2)
		{
			if (num >= num2)
			{
				throw new IndexOutOfRangeException();
			}
			string text;
			if (string.Equals(text, text))
			{
				throw new IndexOutOfRangeException();
			}
			num++;
		}
		CLHBCBNHCJG.LIJHMPNFMBN = (ulong)0L;
		CLHBCBNHCJG.OAFOLJJINFB = (CameraEvent)((ulong)1L);
	}

	// Token: 0x0600024F RID: 591 RVA: 0x0001464C File Offset: 0x0001284C
	[Token(Token = "0x600024F")]
	[Address(RVA = "0x23B080", Offset = "0x23A480", VA = "0x1023B080")]
	private void MGLPCEIKJJP(CommandBuffer IOJOAOAJMLA)
	{
		if (!this.Downsample || !this.FilterDownsample || this.NPOPBEMDEIB <= (uint)0 || this.FilterEnabled)
		{
		}
	}

	// Token: 0x06000250 RID: 592 RVA: 0x00014684 File Offset: 0x00012884
	[Token(Token = "0x6000250")]
	[Address(RVA = "0x23C4A0", Offset = "0x23B8A0", VA = "0x1023C4A0")]
	private void NJJBNIJHBMH(CommandBuffer IOJOAOAJMLA, RenderTargetIdentifier HDKFMPEEKKO, int MHCAEGADDHJ, int JKIJNMNNPMA)
	{
		IOJOAOAJMLA.BeginSample("_Red_R");
		RenderTextureFormat fgnbdmhgfkk = this.FGNBDMHGFKK;
		if (this.BlurPasses > 0)
		{
			RenderTargetIdentifier renderTargetIdentifier = this.BlurRadius;
			int klafmbpgodf = KINPFMKIICF.KLAFMBPGODF;
			RenderTargetIdentifier renderTargetIdentifier2;
			renderTargetIdentifier2.m_DepthSlice.m_value = HDKFMPEEKKO;
		}
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice = renderTargetIdentifier3.m_DepthSlice;
		IOJOAOAJMLA.EndSample("HAT");
	}

	// Token: 0x06000251 RID: 593 RVA: 0x000146E8 File Offset: 0x000128E8
	[Token(Token = "0x6000251")]
	[Address(RVA = "0x237940", Offset = "0x236D40", VA = "0x10237940")]
	private void KAMDGDGEOON(CommandBuffer IOJOAOAJMLA)
	{
		/*
An exception occurred when decompiling this method (06000251)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void AmplifyOcclusionEffect::KAMDGDGEOON(UnityEngine.Rendering.CommandBuffer)

 ---> System.ArgumentOutOfRangeException: Non-negative number required. (Parameter 'length')
   at System.Array.Copy(Array sourceArray, Int32 sourceIndex, Array destinationArray, Int32 destinationIndex, Int32 length, Boolean reliable)
   at System.Array.Copy(Array sourceArray, Array destinationArray, Int32 length)
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackSlot.ModifyStack(StackSlot[] stack, Int32 popCount, Int32 pushCount, ByteCode pushDefinition) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 48
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackAnalysis(MethodDef methodDef) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 387
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.Build(MethodDef methodDef, Boolean optimize, DecompilerContext context) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 271
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 112
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x06000252 RID: 594 RVA: 0x000148A0 File Offset: 0x00012AA0
	[Token(Token = "0x6000252")]
	[Address(RVA = "0x23D220", Offset = "0x23C620", VA = "0x1023D220")]
	private void ODPJBMAELEJ(CommandBuffer IOJOAOAJMLA)
	{
		BACEEOMPEID jldpbhjkchf = this.JLDPBHJKCHF;
		if (this.NPOPBEMDEIB <= (uint)0 || this.FilterEnabled)
		{
		}
	}

	// Token: 0x06000253 RID: 595 RVA: 0x000148D0 File Offset: 0x00012AD0
	[Token(Token = "0x6000253")]
	[Address(RVA = "0x22AB00", Offset = "0x229F00", VA = "0x1022AB00")]
	private void AOMKADLHNJM(CommandBuffer IOJOAOAJMLA)
	{
		/*
An exception occurred when decompiling this method (06000253)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void AmplifyOcclusionEffect::AOMKADLHNJM(UnityEngine.Rendering.CommandBuffer)

 ---> System.ArgumentOutOfRangeException: Non-negative number required. (Parameter 'length')
   at System.Array.Copy(Array sourceArray, Int32 sourceIndex, Array destinationArray, Int32 destinationIndex, Int32 length, Boolean reliable)
   at System.Array.Copy(Array sourceArray, Array destinationArray, Int32 length)
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackSlot.ModifyStack(StackSlot[] stack, Int32 popCount, Int32 pushCount, ByteCode pushDefinition) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 48
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackAnalysis(MethodDef methodDef) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 387
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.Build(MethodDef methodDef, Boolean optimize, DecompilerContext context) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 271
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 112
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x06000254 RID: 596 RVA: 0x00014A88 File Offset: 0x00012C88
	[Token(Token = "0x6000254")]
	[Address(RVA = "0x230900", Offset = "0x22FD00", VA = "0x10230900")]
	private void FPFIBILPMIJ(CommandBuffer IOJOAOAJMLA)
	{
		int num = 0;
		IOJOAOAJMLA.BeginSample("CameraFilterPack/Drawing_Manga_Color");
		CameraType cameraType;
		if (this.NPOPBEMDEIB > (uint)1 && this.FilterEnabled && cameraType == CameraType.VR)
		{
			int klafmbpgodf = KINPFMKIICF.KLAFMBPGODF;
			RenderTargetIdentifier renderTargetIdentifier;
			int depthSlice = renderTargetIdentifier.m_DepthSlice;
			BuiltinRenderTextureType builtinRenderTextureType;
			builtinRenderTextureType.value__ = depthSlice;
			RenderTargetIdentifier renderTargetIdentifier2 = builtinRenderTextureType;
		}
		this.LIIKBFJHGLK(IOJOAOAJMLA);
		CameraType cameraType2;
		if (this.NPOPBEMDEIB <= (uint)1 || !this.FilterEnabled || cameraType2 != (CameraType)0 || this.ApplyMethod == (AmplifyOcclusionEffect.DLCELPLHDPM)cameraType2)
		{
		}
		CameraType cameraType3;
		if (this.Downsample && this.FilterDownsample && this.NPOPBEMDEIB > (uint)1 && this.FilterEnabled && cameraType3 == (CameraType)0)
		{
			RenderTexture[] lgemhiakddh = this.LGEMHIAKDDH;
			uint gekaohbmian = this.GEKAOHBMIAN;
			int value = num;
			gekaohbmian.m_value = (uint)value;
			RenderTargetIdentifier renderTarget;
			IOJOAOAJMLA.SetRenderTarget(renderTarget);
			Material kfpdiaafkck = AmplifyOcclusionEffect.KFPDIAAFKCK;
			int num2 = this.LGCNPIKHPHP();
			num2 += -39;
			this.NHMHKNFPOBH(IOJOAOAJMLA, kfpdiaafkck, num2);
			int value2 = num;
			gekaohbmian.m_value = (uint)value2;
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice2 = renderTargetIdentifier3.m_DepthSlice;
		}
		RenderTargetIdentifier[] ldbeboifgkg = this.LDBEBOIFGKG;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice3 = renderTargetIdentifier4.m_DepthSlice;
		if (ldbeboifgkg.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		ldbeboifgkg[6] = depthSlice3;
		RenderTexture[] lgemhiakddh2 = this.LGEMHIAKDDH;
		RenderTargetIdentifier[] ldbeboifgkg2 = this.LDBEBOIFGKG;
		uint gekaohbmian2 = this.GEKAOHBMIAN;
		RenderTexture renderTexture = lgemhiakddh2[(int)gekaohbmian2];
		int num3 = 0;
		if (ldbeboifgkg2.Length > 0)
		{
			ldbeboifgkg2[0] = num3;
			ldbeboifgkg2[6] = renderTexture;
			RenderTargetIdentifier[] ldbeboifgkg3 = this.LDBEBOIFGKG;
			RenderTargetIdentifier value3 = ldbeboifgkg3[0];
			RenderTargetIdentifier renderTargetIdentifier5 = ldbeboifgkg3[6];
			gekaohbmian2.m_value = value3;
			Material ajippbilkgd = AmplifyOcclusionEffect.AJIPPBILKGD;
			int pppfagfchan = this.ALFGGHAHJPK();
			this.DCDGAJELMAP(IOJOAOAJMLA, ajippbilkgd, pppfagfchan);
			CameraType cameraType4;
			if (this.NPOPBEMDEIB <= (uint)1 || !this.FilterEnabled || cameraType4 != (CameraType.SceneView | CameraType.Preview) || this.ApplyMethod != AmplifyOcclusionEffect.DLCELPLHDPM.PostEffect)
			{
			}
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice4 = renderTargetIdentifier6.m_DepthSlice;
			IOJOAOAJMLA.EndSample("XFrame/XFrame Default");
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06000255 RID: 597 RVA: 0x00014C90 File Offset: 0x00012E90
	[Token(Token = "0x6000255")]
	[Address(RVA = "0x22D3F0", Offset = "0x22C7F0", VA = "0x1022D3F0")]
	private void CONPFHBGMDE()
	{
		if (this.BPPMOHKMMAO != (ulong)0L)
		{
		}
		if (this.LJGODMENAPD != (ulong)0L)
		{
		}
		if (this.OPPBMHFHMCI != (ulong)0L)
		{
		}
		this.LLCDFMGIAJJ();
		this.FNKDPBIBOKH = (ulong)0L;
	}

	// Token: 0x06000256 RID: 598 RVA: 0x00014CD0 File Offset: 0x00012ED0
	[Token(Token = "0x6000256")]
	[Address(RVA = "0x2330A0", Offset = "0x2324A0", VA = "0x102330A0")]
	private void GNBNJHHOIJL(CommandBuffer IOJOAOAJMLA, Material JPBFNKKLDKJ, int PPPFAGFCHAN)
	{
		Mesh lpbjoeipgbe = AmplifyOcclusionEffect.LPBJOEIPGBE;
		Matrix4x4 identity = Matrix4x4.identity;
		float m = identity.m01;
		identity.m01 = m;
		float m2 = identity.m02;
		identity.m02 = m2;
		float m3 = identity.m03;
		identity.m03 = m3;
	}

	// Token: 0x06000257 RID: 599 RVA: 0x00014D1C File Offset: 0x00012F1C
	[Token(Token = "0x6000257")]
	[Address(RVA = "0x239270", Offset = "0x238670", VA = "0x10239270")]
	private bool KJDBFEFIFIA()
	{
		if (SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)1L)) && SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)6L)))
		{
			this.FGNBDMHGFKK = (RenderTextureFormat)((ulong)4294967191L);
			if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)-105L)))
			{
				this.FGNBDMHGFKK = (RenderTextureFormat)((ulong)73L);
				if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)73L)))
				{
					this.FGNBDMHGFKK = (RenderTextureFormat)((ulong)5L);
				}
			}
		}
		return true;
	}

	// Token: 0x06000258 RID: 600 RVA: 0x00014D80 File Offset: 0x00012F80
	[Token(Token = "0x6000258")]
	[Address(RVA = "0x236C30", Offset = "0x236030", VA = "0x10236C30")]
	private void JHKBILCJMKA(CommandBuffer IOJOAOAJMLA, RenderTargetIdentifier HDKFMPEEKKO, int MHCAEGADDHJ, int JKIJNMNNPMA)
	{
		IOJOAOAJMLA.BeginSample("_TintColor");
		RenderTextureFormat fgnbdmhgfkk = this.FGNBDMHGFKK;
		if (this.BlurPasses > 1)
		{
			int blurRadius = this.BlurRadius;
			int klafmbpgodf = KINPFMKIICF.KLAFMBPGODF;
			RenderTargetIdentifier renderTargetIdentifier;
			renderTargetIdentifier.m_DepthSlice.m_value = HDKFMPEEKKO;
		}
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice = renderTargetIdentifier2.m_DepthSlice;
		IOJOAOAJMLA.EndSample("NetworkManager");
	}

	// Token: 0x06000259 RID: 601 RVA: 0x00014DE0 File Offset: 0x00012FE0
	[Token(Token = "0x6000259")]
	[Address(RVA = "0x23C7E0", Offset = "0x23BBE0", VA = "0x1023C7E0")]
	private void NLHJOOOJKPC(CommandBuffer IOJOAOAJMLA)
	{
		if (this.HNGPIAKAAAK)
		{
			this.HNGPIAKAAAK = false;
			if (this.LGEMHIAKDDH != (ulong)0L)
			{
				RenderTexture mlekniodgek = this.MLEKNIODGEK;
				bool flag;
				if (flag)
				{
					RenderTexture[] lgemhiakddh = this.LGEMHIAKDDH;
					int num = 0;
					if (num < lgemhiakddh.Length)
					{
						int depthSlice = lgemhiakddh.m_DepthSlice;
						lgemhiakddh[2] = depthSlice;
						uint num3;
						uint num2 = num3;
						num++;
						RenderTexture[] lgemhiakddh2 = this.LGEMHIAKDDH;
						num2 += (uint)4;
					}
				}
			}
		}
		float filterBlending = this.FilterBlending;
		float num4 = Mathf.Lerp(0f, (float)0, (float)0);
		IOJOAOAJMLA.SetGlobalFloat(0, 0f);
		float filterResponse = this.FilterResponse;
		IOJOAOAJMLA.SetGlobalFloat(0, 0f);
		int klafmbpgodf = KINPFMKIICF.KLAFMBPGODF;
		RenderTexture[] lgemhiakddh3 = this.LGEMHIAKDDH;
		int blhdjfmemde = KINPFMKIICF.BLHDJFMEMDE;
		uint ndkjenfgbim = this.NDKJENFGBIM;
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice2 = renderTargetIdentifier.m_DepthSlice;
		lgemhiakddh3[2] = depthSlice2;
	}

	// Token: 0x0600025A RID: 602 RVA: 0x00014EC8 File Offset: 0x000130C8
	[Token(Token = "0x600025A")]
	[Address(RVA = "0x22BD80", Offset = "0x22B180", VA = "0x1022BD80")]
	private void BHIMAMHIKID(CommandBuffer IOJOAOAJMLA)
	{
		int num = 0;
		IOJOAOAJMLA.BeginSample("_ENABLE_GRADIENT");
		AmplifyOcclusionEffect.OLPDIHIKICI perPixelNormals = this.PerPixelNormals;
		if (perPixelNormals == (AmplifyOcclusionEffect.OLPDIHIKICI)7 || perPixelNormals == AmplifyOcclusionEffect.OLPDIHIKICI.GBufferOctaEncoded)
		{
			int fipgamkhaca = KINPFMKIICF.FIPGAMKHACA;
		}
		POOKOGABHME sampleCount = this.SampleCount;
		int num2 = NMEHPFDHBJM.PNENACFEMCN * (int)sampleCount;
		if (this.CacheAware)
		{
			num2 += 108;
			uint num3;
			int dghlmpafbjb;
			if (this.LHGKKPGJLNO > (int)num3)
			{
				string[] fnkdpbibokh = this.FNKDPBIBOKH;
				if (fnkdpbibokh.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				EELECLABBGB gknibammlhj = this.GKNIBAMMLHJ;
				string text = fnkdpbibokh[1];
				int mjlcnhhomel = this.GKNIBAMMLHJ.MJLCNHHOMEL;
				int num4;
				RenderTargetIdentifier renderTargetIdentifier = num4;
				RenderTargetIdentifier renderTargetIdentifier2;
				int depthSlice = renderTargetIdentifier2.m_DepthSlice;
				RenderTargetIdentifier renderTargetIdentifier3;
				int depthSlice2 = renderTargetIdentifier3.m_DepthSlice;
				uint num5 = num3;
				if (num5 != (uint)0)
				{
					NMEHPFDHBJM.BNLIBDOJECK(IOJOAOAJMLA, (int)num5);
				}
				int num6 = num4;
				int gagkjdolbbl = KINPFMKIICF.GAGKJDOLBBL;
				dghlmpafbjb = num6;
			}
			NMEHPFDHBJM.BNLIBDOJECK(IOJOAOAJMLA, dghlmpafbjb);
			int lmjckjkcgmc = KINPFMKIICF.LMJCKJKCGMC;
		}
		int depthSlice5;
		if (this.Downsample && !this.CBKLKMNJOMC())
		{
			EELECLABBGB gknibammlhj2 = this.GKNIBAMMLHJ;
			int fglpoicblel = 0;
			int malgodeccek = KINPFMKIICF.MALGODECCEK;
			KINPFMKIICF.FGLPOICBLEL = fglpoicblel;
			RenderTargetIdentifier renderTargetIdentifier4;
			int depthSlice3 = renderTargetIdentifier4.m_DepthSlice;
			IOJOAOAJMLA.EndSample("Mesh: ");
			if (this.BlurEnabled)
			{
				RenderTargetIdentifier renderTargetIdentifier5 = depthSlice3;
			}
			IOJOAOAJMLA.BeginSample("PlayerData");
			int klafmbpgodf = KINPFMKIICF.KLAFMBPGODF;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice4 = renderTargetIdentifier6.m_DepthSlice;
			int value = num;
			depthSlice4.m_value = value;
			RenderTargetIdentifier renderTargetIdentifier7;
			depthSlice5 = renderTargetIdentifier7.m_DepthSlice;
			IOJOAOAJMLA.EndSample("_FresnelColor");
			return;
		}
		int value2 = num;
		depthSlice5.m_value = value2;
		CameraType cameraType;
		if (!this.Downsample || !this.FilterDownsample || this.NPOPBEMDEIB <= (uint)1 || !this.FilterEnabled || cameraType == CameraType.Preview)
		{
		}
		int fglpoicblel2 = 0;
		int malgodeccek2 = KINPFMKIICF.MALGODECCEK;
		KINPFMKIICF.FGLPOICBLEL = fglpoicblel2;
		RenderTargetIdentifier renderTargetIdentifier8;
		int depthSlice6 = renderTargetIdentifier8.m_DepthSlice;
		IOJOAOAJMLA.EndSample("CameraFilterPack/Film_Grain");
		while (!this.BlurEnabled)
		{
		}
		RenderTargetIdentifier renderTargetIdentifier9;
		int depthSlice7 = renderTargetIdentifier9.m_DepthSlice;
	}

	// Token: 0x0600025B RID: 603 RVA: 0x000150BC File Offset: 0x000132BC
	[Token(Token = "0x600025B")]
	[Address(RVA = "0x234B50", Offset = "0x233F50", VA = "0x10234B50")]
	private void HNHNBPCLOOJ()
	{
		RenderTexture mlekniodgek = this.MLEKNIODGEK;
		bool flag;
		if (flag)
		{
			this.MLEKNIODGEK.MarkRestoreExpected();
		}
		RenderTexture[] lgemhiakddh = this.LGEMHIAKDDH;
		if (lgemhiakddh != 0 && lgemhiakddh.Length > 1)
		{
			if (lgemhiakddh.Length <= 1)
			{
				throw new IndexOutOfRangeException();
			}
			lgemhiakddh[1].MarkRestoreExpected();
		}
	}

	// Token: 0x0600025C RID: 604 RVA: 0x00015114 File Offset: 0x00013314
	[Token(Token = "0x600025C")]
	[Address(RVA = "0x22D740", Offset = "0x22CB40", VA = "0x1022D740")]
	private bool DADBMAOCGHO()
	{
		if (this.NPOPBEMDEIB > (uint)1 && this.FilterEnabled && this != 0)
		{
			CameraType cameraType;
			return cameraType != (CameraType.SceneView | CameraType.Preview);
		}
	}

	// Token: 0x0600025D RID: 605 RVA: 0x00015144 File Offset: 0x00013344
	[Token(Token = "0x600025D")]
	[Address(RVA = "0x233830", Offset = "0x232C30", VA = "0x10233830")]
	private void HCIGFDEIEHL(CommandBuffer IOJOAOAJMLA)
	{
		int num = 0;
		IOJOAOAJMLA.BeginSample("AO 3 - ApplyDebug");
		CameraType cameraType;
		if (this.NPOPBEMDEIB > (uint)0 && this.FilterEnabled && cameraType != CameraType.SceneView)
		{
			this.NLHJOOOJKPC(IOJOAOAJMLA);
			CameraType cameraType2;
			if (this.NPOPBEMDEIB > (uint)0 && this.FilterEnabled && cameraType2 != CameraType.SceneView && this.ApplyMethod != AmplifyOcclusionEffect.DLCELPLHDPM.Deferred)
			{
				int num2 = this.CODHMKBKDCH(IOJOAOAJMLA, 0, 0);
			}
			CameraType cameraType3;
			if (this.Downsample && this.FilterDownsample && this.NPOPBEMDEIB > (uint)0 && this.FilterEnabled && cameraType3 != CameraType.SceneView)
			{
				RenderTexture[] lgemhiakddh = this.LGEMHIAKDDH;
				uint gekaohbmian = this.GEKAOHBMIAN;
				int value = num;
				gekaohbmian.m_value = (uint)value;
				RenderTargetIdentifier renderTarget;
				IOJOAOAJMLA.SetRenderTarget(renderTarget);
				Material kfpdiaafkck = AmplifyOcclusionEffect.KFPDIAAFKCK;
				int num3 = this.ALFGGHAHJPK();
				num3 += 37;
				this.OKECPGNCPIE(IOJOAOAJMLA, kfpdiaafkck, num3);
				int value2 = num;
				gekaohbmian.m_value = (uint)value2;
				RenderTargetIdentifier renderTargetIdentifier;
				int depthSlice = renderTargetIdentifier.m_DepthSlice;
			}
			RenderTargetIdentifier[] ldbeboifgkg = this.LDBEBOIFGKG;
			RenderTargetIdentifier renderTargetIdentifier2;
			int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
			if (ldbeboifgkg.Length <= 0)
			{
				throw new IndexOutOfRangeException();
			}
			ldbeboifgkg[6] = depthSlice2;
			RenderTexture[] lgemhiakddh2 = this.LGEMHIAKDDH;
			RenderTargetIdentifier[] ldbeboifgkg2 = this.LDBEBOIFGKG;
			uint gekaohbmian2 = this.GEKAOHBMIAN;
			RenderTexture renderTexture = lgemhiakddh2[(int)gekaohbmian2];
			int num4 = 0;
			if (ldbeboifgkg2.Length <= 1)
			{
				throw new IndexOutOfRangeException();
			}
			ldbeboifgkg2[7] = num4;
			ldbeboifgkg2[13] = renderTexture;
			RenderTargetIdentifier[] ldbeboifgkg3 = this.LDBEBOIFGKG;
			RenderTargetIdentifier value3 = ldbeboifgkg3[0];
			RenderTargetIdentifier renderTargetIdentifier3 = ldbeboifgkg3[6];
			gekaohbmian2.m_value = value3;
			Material ajippbilkgd = AmplifyOcclusionEffect.AJIPPBILKGD;
			int num5 = this.ALFGGHAHJPK();
			num5++;
			this.OKECPGNCPIE(IOJOAOAJMLA, ajippbilkgd, num5);
			CameraType cameraType4;
			if (this.NPOPBEMDEIB <= (uint)0 || !this.FilterEnabled || cameraType4 == CameraType.SceneView || this.ApplyMethod == AmplifyOcclusionEffect.DLCELPLHDPM.Deferred)
			{
				goto IL_1DD;
			}
		}
		int klafmbpgodf = KINPFMKIICF.KLAFMBPGODF;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice3 = renderTargetIdentifier4.m_DepthSlice;
		BuiltinRenderTextureType builtinRenderTextureType;
		builtinRenderTextureType.value__ = depthSlice3;
		RenderTargetIdentifier renderTargetIdentifier5 = builtinRenderTextureType;
		IL_1DD:
		RenderTargetIdentifier renderTargetIdentifier6;
		int depthSlice4 = renderTargetIdentifier6.m_DepthSlice;
		IOJOAOAJMLA.EndSample("AO 3 - ApplyDebug");
	}

	// Token: 0x0600025E RID: 606 RVA: 0x00015368 File Offset: 0x00013568
	[Token(Token = "0x600025E")]
	[Address(RVA = "0x22E0F0", Offset = "0x22D4F0", VA = "0x1022E0F0")]
	private void DLNMLLIHPCK()
	{
		RenderTexture[] lgemhiakddh = this.LGEMHIAKDDH;
		if (lgemhiakddh != 0 && (uint)1 < (uint)lgemhiakddh.Length)
		{
			throw new IndexOutOfRangeException();
		}
		this.LGEMHIAKDDH = (ulong)0L;
	}

	// Token: 0x0600025F RID: 607 RVA: 0x000153A8 File Offset: 0x000135A8
	[Token(Token = "0x600025F")]
	[Address(RVA = "0x23D290", Offset = "0x23C690", VA = "0x1023D290")]
	private void OEALDLNAOPL()
	{
		Mesh lpbjoeipgbe = AmplifyOcclusionEffect.LPBJOEIPGBE;
		bool flag;
		if (flag)
		{
			AmplifyOcclusionEffect.LPBJOEIPGBE = new Mesh();
			Mesh lpbjoeipgbe2 = AmplifyOcclusionEffect.LPBJOEIPGBE;
			Vector3[] array = new Vector3[1];
			array[2] = array;
			array[2] = array;
			array[23] = array;
			if (array.Length <= 5)
			{
				throw new IndexOutOfRangeException();
			}
			array[17] = array;
			lpbjoeipgbe2.vertices = array;
			Mesh lpbjoeipgbe3 = AmplifyOcclusionEffect.LPBJOEIPGBE;
			Vector2[] array2 = new Vector2[0];
			int num = 0;
			ulong num3;
			ulong num2 = num3;
			array2[0] = num;
			array2[1] = num2;
			int num4 = 0;
			array2[2] = num4;
			array2[3] = num2;
			int num5 = 0;
			ulong num7;
			ulong num6 = num7;
			array2[12] = num5;
			array2[13] = num6;
			int num8 = 0;
			if (array2.Length <= 0)
			{
				throw new IndexOutOfRangeException();
			}
			array2[0] = num8;
			array2[1] = num6;
			lpbjoeipgbe3.uv = array2;
			Mesh lpbjoeipgbe4 = AmplifyOcclusionEffect.LPBJOEIPGBE;
			int[] array3 = new int[2];
			RuntimeHelpers.InitializeArray(array3, fieldof(<PrivateImplementationDetails>.9365FDAD4BD75AEF9446E0B22483D217BE36E309).FieldHandle);
			lpbjoeipgbe4.triangles = array3;
			Mesh lpbjoeipgbe5 = AmplifyOcclusionEffect.LPBJOEIPGBE;
			Vector3[] normals = new Vector3[1];
			lpbjoeipgbe5.normals = normals;
			Mesh lpbjoeipgbe6 = AmplifyOcclusionEffect.LPBJOEIPGBE;
			Vector4[] tangents = new Vector4[0];
			lpbjoeipgbe6.tangents = tangents;
			Mesh lpbjoeipgbe7 = AmplifyOcclusionEffect.LPBJOEIPGBE;
			Color32[] colors = new Color32[1];
			lpbjoeipgbe7.colors32 = colors;
			Mesh lpbjoeipgbe8 = AmplifyOcclusionEffect.LPBJOEIPGBE;
			Color[] colors2 = new Color[1];
			lpbjoeipgbe8.colors = colors2;
		}
	}

	// Token: 0x06000260 RID: 608 RVA: 0x00015554 File Offset: 0x00013754
	[Token(Token = "0x6000260")]
	[Address(RVA = "0x22A730", Offset = "0x229B30", VA = "0x1022A730")]
	private void JEPHJBDHFCA()
	{
		POOKOGABHME sampleCount = this.SampleCount;
		bool downsample = this.Downsample;
		this.MGAPNFIBCGN = sampleCount;
		bool cacheAware = this.CacheAware;
		this.MKNFFHOJDNL = cacheAware;
		bool blurEnabled = this.BlurEnabled;
		this.JENPNCMLCDM = blurEnabled;
		int blurPasses = this.BlurPasses;
		this.IIMJIEGACLE = blurPasses;
		int blurRadius = this.BlurRadius;
		this.HGLNEFFAHFG = blurRadius;
		bool filterEnabled = this.FilterEnabled;
		this.EOKIDKDIGBF = downsample;
		this.HJAKGPDDGJE = filterEnabled;
		if (!downsample || !this.FilterDownsample || this.NPOPBEMDEIB <= (uint)0 || filterEnabled)
		{
		}
		bool gbadopgbecm = this.GBADOPGBECM;
		bool ihndjlchcpd = this.IHNDJLCHCPD;
		this.KBAFPBGJGEB = true;
	}

	// Token: 0x06000261 RID: 609 RVA: 0x00015608 File Offset: 0x00013808
	[Token(Token = "0x6000261")]
	[Address(RVA = "0x231B70", Offset = "0x230F70", VA = "0x10231B70")]
	private void GHOHHCPMJMK(CommandBuffer IOJOAOAJMLA, bool LEOLADBHIEG)
	{
		int num = 0;
		IOJOAOAJMLA.BeginSample("AO 3 - ApplyDeferred");
		EELECLABBGB gknibammlhj = this.GKNIBAMMLHJ;
		BuiltinRenderTextureType builtinRenderTextureType;
		int num2;
		builtinRenderTextureType.value__ = num2;
		int depthSlice = builtinRenderTextureType.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice2 = renderTargetIdentifier.m_DepthSlice;
		BuiltinRenderTextureType builtinRenderTextureType2;
		builtinRenderTextureType2.value__ = depthSlice2;
		int depthSlice3 = builtinRenderTextureType2.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice4 = renderTargetIdentifier2.m_DepthSlice;
		int jnbjglmcfok = KINPFMKIICF.JNBJGLMCFOK;
		int koalnojeaii = KINPFMKIICF.KOALNOJEAII;
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice5 = renderTargetIdentifier3.m_DepthSlice;
		CameraType cameraType;
		if (this.NPOPBEMDEIB > (uint)0 && this.FilterEnabled && cameraType != CameraType.SceneView)
		{
			this.NLHJOOOJKPC(IOJOAOAJMLA);
			if (this.FGBHJOHCMHO)
			{
				int num3 = this.CODHMKBKDCH(IOJOAOAJMLA, 0, 0);
			}
			if (this.PIEDMMFKJPG)
			{
				RenderTexture[] lgemhiakddh = this.LGEMHIAKDDH;
				uint gekaohbmian = this.GEKAOHBMIAN;
				int value = num;
				gekaohbmian.m_value = (uint)value;
				RenderTargetIdentifier renderTargetIdentifier4;
				renderTargetIdentifier4.m_DepthSlice = koalnojeaii;
				IOJOAOAJMLA.SetRenderTarget(renderTargetIdentifier4);
				Material kfpdiaafkck = AmplifyOcclusionEffect.KFPDIAAFKCK;
				int num4 = this.ALFGGHAHJPK();
				num4 += 37;
				this.OKECPGNCPIE(IOJOAOAJMLA, kfpdiaafkck, num4);
				int num5 = num;
				gekaohbmian.m_value = (uint)num5;
				this.JBPALPPBLLH.m_Type = (BuiltinRenderTextureType)num5;
			}
			RenderTargetIdentifier[] jbpalppbllh = this.JBPALPPBLLH;
			RenderTargetIdentifier[] lkclnibcbcm = this.LKCLNIBCBCM;
			RenderTargetIdentifier[] jbpalppbllh2 = this.JBPALPPBLLH;
			RenderTargetIdentifier[] lkclnibcbcm2 = this.LKCLNIBCBCM;
			RenderTexture[] lgemhiakddh2 = this.LGEMHIAKDDH;
			RenderTargetIdentifier[] lkclnibcbcm3 = this.LKCLNIBCBCM;
			uint gekaohbmian2 = this.GEKAOHBMIAN;
			RenderTexture renderTexture = lgemhiakddh2[(int)gekaohbmian2];
			int type = 0;
			RenderTargetIdentifier[] lkclnibcbcm4 = this.LKCLNIBCBCM;
			lkclnibcbcm4.m_Type = (BuiltinRenderTextureType)type;
			lkclnibcbcm4[2] = renderTexture;
			Material ajippbilkgd = AmplifyOcclusionEffect.AJIPPBILKGD;
			int num6 = this.ALFGGHAHJPK();
			num6 += 7;
			this.OKECPGNCPIE(IOJOAOAJMLA, ajippbilkgd, num6);
			if (!this.FGBHJOHCMHO)
			{
				goto IL_1B6;
			}
			NMEHPFDHBJM.BNLIBDOJECK(IOJOAOAJMLA, 0);
		}
		int klafmbpgodf = KINPFMKIICF.KLAFMBPGODF;
		RenderTargetIdentifier[] jbpalppbllh3 = this.JBPALPPBLLH;
		IL_1B6:
		NMEHPFDHBJM.BNLIBDOJECK(IOJOAOAJMLA, LEOLADBHIEG ? 1 : 0);
		NMEHPFDHBJM.BNLIBDOJECK(IOJOAOAJMLA, num2);
		CameraType cameraType2;
		if (this.NPOPBEMDEIB <= (uint)0 || !this.FilterEnabled || cameraType2 == CameraType.SceneView)
		{
			int klafmbpgodf2 = KINPFMKIICF.KLAFMBPGODF;
			RenderTargetIdentifier[] cclbdnofbgc = this.CCLBDNOFBGC;
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice6 = renderTargetIdentifier5.m_DepthSlice;
			IOJOAOAJMLA.EndSample("AO 3 - ApplyDeferred");
			return;
		}
		this.NLHJOOOJKPC(IOJOAOAJMLA);
		if (this.FGBHJOHCMHO)
		{
			int num7 = this.CODHMKBKDCH(IOJOAOAJMLA, 0, 0);
		}
		if (this.PIEDMMFKJPG)
		{
			RenderTexture[] lgemhiakddh3 = this.LGEMHIAKDDH;
			uint gekaohbmian3 = this.GEKAOHBMIAN;
			int value2 = num;
			gekaohbmian3.m_value = (uint)value2;
			RenderTargetIdentifier renderTarget;
			IOJOAOAJMLA.SetRenderTarget(renderTarget);
			Material kfpdiaafkck2 = AmplifyOcclusionEffect.KFPDIAAFKCK;
			int num8 = this.ALFGGHAHJPK();
			num8 += 37;
			this.OKECPGNCPIE(IOJOAOAJMLA, kfpdiaafkck2, num8);
			int num9 = num;
			gekaohbmian3.m_value = (uint)num9;
			this.CCLBDNOFBGC.m_Type = (BuiltinRenderTextureType)num9;
		}
		if (!this.DMMOOJGJEPD)
		{
			RenderTargetIdentifier[] cclbdnofbgc2 = this.CCLBDNOFBGC;
			RenderTargetIdentifier[] bfmphhmbdmk = this.BFMPHHMBDMK;
			RenderTargetIdentifier[] cclbdnofbgc3 = this.CCLBDNOFBGC;
			RenderTargetIdentifier[] bfmphhmbdmk2 = this.BFMPHHMBDMK;
			RenderTexture[] lgemhiakddh4 = this.LGEMHIAKDDH;
			RenderTargetIdentifier[] bfmphhmbdmk3 = this.BFMPHHMBDMK;
			throw new IndexOutOfRangeException();
		}
		EELECLABBGB gknibammlhj2 = this.GKNIBAMMLHJ;
		RenderTargetIdentifier[] jiokfbmlkaa = this.JIOKFBMLKAA;
		int nameID;
		RenderTargetIdentifier renderTargetIdentifier6 = nameID;
		RenderTexture[] lgemhiakddh5 = this.LGEMHIAKDDH;
		RenderTargetIdentifier[] jiokfbmlkaa2 = this.JIOKFBMLKAA;
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06000262 RID: 610 RVA: 0x00015A0C File Offset: 0x00013C0C
	[Token(Token = "0x6000262")]
	[Address(RVA = "0x22D850", Offset = "0x22CC50", VA = "0x1022D850")]
	private void DCFOGGMMFCN()
	{
		bool flag;
		RenderingPath renderingPath;
		RenderingPath renderingPath2;
		if (flag && renderingPath != (RenderingPath)8 && renderingPath2 != RenderingPath.DeferredShading)
		{
			int antiAliasing = QualitySettings.antiAliasing;
		}
		int num = 0;
		int antiAliasing2;
		if (num != 0)
		{
			antiAliasing2 = QualitySettings.antiAliasing;
		}
		bool flag2;
		if (flag2)
		{
			bool flag3;
			if (flag3 && this.HJAKGPDDGJE == this.FilterEnabled)
			{
				bool flag4 = this.EFNDCJFLENF();
				if (this.LGEMHIAKDDH != 0)
				{
					throw new IndexOutOfRangeException();
				}
			}
			else
			{
				this.DOEOMOCADOH();
				this.KBAFPBGJGEB = false;
			}
		}
		if (this.LGEMHIAKDDH != (ulong)0L)
		{
			RenderTexture[] lgemhiakddh = this.LGEMHIAKDDH;
			bool flag5;
			if (!flag5)
			{
			}
			if (lgemhiakddh.Length != 4)
			{
				this.LGEMHIAKDDH = (ulong)0L;
			}
		}
		bool flag6;
		if (flag6)
		{
			int kbdhidgldki = this.GKNIBAMMLHJ.KBDHIDGLDKI;
			int bkmlejiecfg = this.GKNIBAMMLHJ.BKMLEJIECFG;
			RenderTextureFormat fgnbdmhgfkk = this.FGNBDMHGFKK;
			RenderTexture mlekniodgek = NMEHPFDHBJM.PLBNIBCEHKP("9", bkmlejiecfg, kbdhidgldki, fgnbdmhgfkk, (RenderTextureReadWrite)((ulong)1L), (FilterMode)((ulong)1L), 0, true);
			this.MLEKNIODGEK = mlekniodgek;
		}
		if (this.LGEMHIAKDDH == (ulong)0L && this.FilterEnabled)
		{
			bool flag7;
			if (!flag7)
			{
			}
			RenderTexture[] array = new RenderTexture[5];
			this.LGEMHIAKDDH = array;
			if ((uint)1 < (uint)array.Length)
			{
				string str;
				string ckbkeekgmig = "_TimeX" + str;
				int kbdhidgldki2 = this.GKNIBAMMLHJ.KBDHIDGLDKI;
				RenderTextureFormat bjjophmoikk = this.BJJOPHMOIKK;
				int bkmlejiecfg2 = this.GKNIBAMMLHJ.BKMLEJIECFG;
				RenderTexture renderTexture = NMEHPFDHBJM.PLBNIBCEHKP(ckbkeekgmig, bkmlejiecfg2, kbdhidgldki2, bjjophmoikk, (RenderTextureReadWrite)((ulong)0L), (FilterMode)((ulong)1L), antiAliasing2, true);
				if (renderTexture == 0 || renderTexture != 0)
				{
					throw new IndexOutOfRangeException();
				}
				goto IL_30C;
			}
			else
			{
				this.HNGPIAKAAAK = false;
			}
		}
		string[] fnkdpbibokh2;
		if (this.CacheAware)
		{
			RenderTexture mcfpflflema = this.MCFPFLFLEMA;
			bool flag8;
			if (flag8)
			{
				EELECLABBGB gknibammlhj = this.GKNIBAMMLHJ;
				int mjlcnhhomel = this.GKNIBAMMLHJ.MJLCNHHOMEL;
				RenderTexture mcfpflflema2;
				this.MCFPFLFLEMA = mcfpflflema2;
				EELECLABBGB gknibammlhj2 = this.GKNIBAMMLHJ;
				int mjlcnhhomel2 = this.GKNIBAMMLHJ.MJLCNHHOMEL;
				this.FNKDPBIBOKH = (ulong)0L;
				int num2;
				this.LHGKKPGJLNO = num2;
				string[] fnkdpbibokh = new string[num2];
				this.FNKDPBIBOKH = fnkdpbibokh;
				if (this.LHGKKPGJLNO <= 1)
				{
					goto IL_261;
				}
				fnkdpbibokh2 = this.FNKDPBIBOKH;
				string str2;
				string text = "PlayerData" + str2;
				string text2;
				if (text != 0)
				{
					if (text == 0)
					{
						goto IL_30C;
					}
					text2 = text;
				}
				if ((uint)1 >= (uint)fnkdpbibokh2.Length)
				{
					throw new IndexOutOfRangeException();
				}
				fnkdpbibokh2[0] = text2;
			}
			if (this.CacheAware)
			{
				goto IL_261;
			}
		}
		bool flag9;
		if (flag9)
		{
			this.FNKDPBIBOKH = (ulong)0L;
		}
		IL_261:
		if (this.MGAPNFIBCGN == this.SampleCount && this.EOKIDKDIGBF == this.Downsample && this.MKNFFHOJDNL == this.CacheAware)
		{
			bool blurEnabled = this.BlurEnabled;
			if (this.JENPNCMLCDM == blurEnabled && ((this.IIMJIEGACLE == this.BlurPasses && this.HGLNEFFAHFG == this.BlurRadius) || !blurEnabled) && this.HJAKGPDDGJE == this.FilterEnabled)
			{
				bool flag10 = this.CBKLKMNJOMC();
				if (fnkdpbibokh2 == flag10)
				{
					return;
				}
			}
		}
		bool gbadopgbecm;
		this.GBADOPGBECM = gbadopgbecm;
		this.KBAFPBGJGEB = true;
		int ihndjlchcpd = num;
		this.IHNDJLCHCPD = (ihndjlchcpd != 0);
		this.HNGPIAKAAAK = ((uint)1 != 0U);
		return;
		IL_30C:
		throw new ArrayTypeMismatchException();
	}

	// Token: 0x06000263 RID: 611 RVA: 0x00015D30 File Offset: 0x00013F30
	[Token(Token = "0x6000263")]
	[Address(RVA = "0x22B420", Offset = "0x22A820", VA = "0x1022B420")]
	private void BBIFJJFFOPI()
	{
		this.JHBCPFBDMCM(true);
		bool flag;
		if (!flag)
		{
			Camera component = base.GetComponent<Camera>();
			this.Update();
			return;
		}
		BuiltinShaderMode shaderMode = GraphicsSettings.GetShaderMode((BuiltinShaderType)((ulong)0L));
		AmplifyOcclusionEffect.OLPDIHIKICI bmnjcinandf = this.BMNJCINANDF;
		bool flag2 = shaderMode != BuiltinShaderMode.Disabled;
		if (bmnjcinandf != this.PerPixelNormals || this.GKEIBCCCDCN != this.ApplyMethod || this.BPPMOHKMMAO == 0 || this.LJGODMENAPD == (ulong)0L || this.OPPBMHFHMCI == (ulong)0L)
		{
			if (this.ApplyMethod == AmplifyOcclusionEffect.DLCELPLHDPM.PostEffect)
			{
			}
			AmplifyOcclusionEffect.OLPDIHIKICI perPixelNormals = this.PerPixelNormals;
			this.BMNJCINANDF = perPixelNormals;
			AmplifyOcclusionEffect.DLCELPLHDPM applyMethod = this.ApplyMethod;
			this.GKEIBCCCDCN = applyMethod;
			bool jmnccbmjlki;
			this.JMNCCBMJLKI = jmnccbmjlki;
			this.KBAFPBGJGEB = false;
		}
		uint npopbemdeib = this.NPOPBEMDEIB;
		bool flag3;
		if (!flag3)
		{
			uint num;
			num -= npopbemdeib;
		}
		this.GEKAOHBMIAN = npopbemdeib;
		this.NDKJENFGBIM = npopbemdeib;
		this.OIIHPKMJLPA();
		if (this.KBAFPBGJGEB)
		{
			AmplifyOcclusionEffect.EALPKNPEOEH ljgodmenapd = this.LJGODMENAPD;
		}
		AmplifyOcclusionEffect.DLCELPLHDPM applyMethod2 = this.ApplyMethod;
		if (applyMethod2 != (AmplifyOcclusionEffect.DLCELPLHDPM)5 && applyMethod2 != AmplifyOcclusionEffect.DLCELPLHDPM.PostEffect)
		{
			bool flag4 = !this.GBADOPGBECM;
			this.PPKDKJJGKEK();
			return;
		}
		this.PPKDKJJGKEK();
	}

	// Token: 0x06000264 RID: 612 RVA: 0x00015E4C File Offset: 0x0001404C
	[Token(Token = "0x6000264")]
	[Address(RVA = "0x2307B0", Offset = "0x22FBB0", VA = "0x102307B0")]
	private void FLGKPCJLJCC(CommandBuffer IOJOAOAJMLA)
	{
		this.HNGPIAKAAAK = false;
		if (this.LGEMHIAKDDH != (ulong)0L)
		{
			RenderTexture mlekniodgek = this.MLEKNIODGEK;
			bool flag;
			if (flag)
			{
				RenderTexture[] lgemhiakddh = this.LGEMHIAKDDH;
				if (lgemhiakddh.Length > 1)
				{
					int depthSlice = lgemhiakddh.m_DepthSlice;
					lgemhiakddh[2] = depthSlice;
					RenderTexture[] lgemhiakddh2 = this.LGEMHIAKDDH;
				}
			}
		}
	}

	// Token: 0x06000265 RID: 613 RVA: 0x00015EB0 File Offset: 0x000140B0
	[Token(Token = "0x6000265")]
	[Address(RVA = "0x22E220", Offset = "0x22D620", VA = "0x1022E220")]
	private void DOMICNKEIBH()
	{
		RenderTexture mlekniodgek = this.MLEKNIODGEK;
		bool flag;
		if (flag)
		{
			this.MLEKNIODGEK.MarkRestoreExpected();
		}
		RenderTexture[] lgemhiakddh = this.LGEMHIAKDDH;
		if (lgemhiakddh != 0 && lgemhiakddh.Length > 1)
		{
			if (lgemhiakddh.Length <= 1)
			{
				throw new IndexOutOfRangeException();
			}
			lgemhiakddh[1].MarkRestoreExpected();
		}
	}

	// Token: 0x06000266 RID: 614 RVA: 0x00015F08 File Offset: 0x00014108
	[Token(Token = "0x6000266")]
	[Address(RVA = "0x22A730", Offset = "0x229B30", VA = "0x1022A730")]
	private void FNCLGOLAMEF()
	{
		POOKOGABHME sampleCount = this.SampleCount;
		bool downsample = this.Downsample;
		this.MGAPNFIBCGN = sampleCount;
		bool cacheAware = this.CacheAware;
		this.MKNFFHOJDNL = cacheAware;
		bool blurEnabled = this.BlurEnabled;
		this.JENPNCMLCDM = blurEnabled;
		int blurPasses = this.BlurPasses;
		this.IIMJIEGACLE = blurPasses;
		int blurRadius = this.BlurRadius;
		this.HGLNEFFAHFG = blurRadius;
		bool filterEnabled = this.FilterEnabled;
		this.EOKIDKDIGBF = downsample;
		this.HJAKGPDDGJE = filterEnabled;
		if (!downsample || !this.FilterDownsample || this.NPOPBEMDEIB <= (uint)0 || filterEnabled)
		{
		}
		bool gbadopgbecm = this.GBADOPGBECM;
		bool ihndjlchcpd = this.IHNDJLCHCPD;
		this.KBAFPBGJGEB = true;
	}

	// Token: 0x06000267 RID: 615 RVA: 0x00015FBC File Offset: 0x000141BC
	[Token(Token = "0x6000267")]
	[Address(RVA = "0x23D770", Offset = "0x23CB70", VA = "0x1023D770")]
	private void OEPJFJFNBME()
	{
		Mesh lpbjoeipgbe = AmplifyOcclusionEffect.LPBJOEIPGBE;
		bool flag;
		if (flag)
		{
			AmplifyOcclusionEffect.LPBJOEIPGBE = new Mesh();
			Mesh lpbjoeipgbe2 = AmplifyOcclusionEffect.LPBJOEIPGBE;
			Vector3[] array = new Vector3[2];
			array[5] = array;
			array[5] = array;
			array[8] = array;
			if (array.Length <= 0)
			{
				throw new IndexOutOfRangeException();
			}
			array[2] = array;
			lpbjoeipgbe2.vertices = array;
			Mesh lpbjoeipgbe3 = AmplifyOcclusionEffect.LPBJOEIPGBE;
			Vector2[] array2 = new Vector2[5];
			int num = 0;
			ulong num3;
			ulong num2 = num3;
			array2[0] = num;
			array2[1] = num2;
			int num4 = 0;
			array2[0] = num4;
			array2[1] = num2;
			int num5 = 0;
			ulong num7;
			ulong num6 = num7;
			array2[2] = num5;
			array2[3] = num6;
			int num8 = 0;
			if (array2.Length <= 4)
			{
				throw new IndexOutOfRangeException();
			}
			array2[8] = num8;
			array2[9] = num6;
			lpbjoeipgbe3.uv = array2;
			Mesh lpbjoeipgbe4 = AmplifyOcclusionEffect.LPBJOEIPGBE;
			int[] array3 = new int[6];
			RuntimeHelpers.InitializeArray(array3, fieldof(<PrivateImplementationDetails>.9365FDAD4BD75AEF9446E0B22483D217BE36E309).FieldHandle);
			lpbjoeipgbe4.triangles = array3;
			Mesh lpbjoeipgbe5 = AmplifyOcclusionEffect.LPBJOEIPGBE;
			Vector3[] normals = new Vector3[0];
			lpbjoeipgbe5.normals = normals;
			Mesh lpbjoeipgbe6 = AmplifyOcclusionEffect.LPBJOEIPGBE;
			Vector4[] tangents = new Vector4[1];
			lpbjoeipgbe6.tangents = tangents;
			Mesh lpbjoeipgbe7 = AmplifyOcclusionEffect.LPBJOEIPGBE;
			Color32[] colors = new Color32[1];
			lpbjoeipgbe7.colors32 = colors;
			Mesh lpbjoeipgbe8 = AmplifyOcclusionEffect.LPBJOEIPGBE;
			Color[] colors2 = new Color[1];
			lpbjoeipgbe8.colors = colors2;
		}
	}

	// Token: 0x06000268 RID: 616 RVA: 0x00016164 File Offset: 0x00014364
	[Token(Token = "0x6000268")]
	[Address(RVA = "0x22E400", Offset = "0x22D800", VA = "0x1022E400")]
	private bool EFNDCJFLENF()
	{
		if (this.Downsample && this.FilterDownsample)
		{
			if (this.NPOPBEMDEIB > (uint)1 && this.FilterEnabled && this != 0)
			{
				CameraType cameraType;
				return cameraType == (CameraType)0;
			}
		}
		return true;
	}

	// Token: 0x06000269 RID: 617 RVA: 0x000161A4 File Offset: 0x000143A4
	[Token(Token = "0x6000269")]
	[Address(RVA = "0x2393A0", Offset = "0x2387A0", VA = "0x102393A0")]
	private void KLOEHMMCKOI()
	{
		bool flag;
		if (!flag)
		{
			Camera component = base.GetComponent<Camera>();
			return;
		}
		AmplifyOcclusionEffect.OLPDIHIKICI perPixelNormals = this.PerPixelNormals;
		RenderingPath renderingPath;
		if (renderingPath == RenderingPath.DeferredLighting)
		{
			if (perPixelNormals != AmplifyOcclusionEffect.OLPDIHIKICI.None)
			{
				goto IL_7B;
			}
			this.KBAFPBGJGEB = true;
			this.PerPixelNormals = (AmplifyOcclusionEffect.OLPDIHIKICI)((ulong)7L);
			CameraType cameraType;
			if (cameraType == (CameraType.Game | CameraType.SceneView))
			{
				goto IL_7B;
			}
		}
		if (perPixelNormals != AmplifyOcclusionEffect.OLPDIHIKICI.None)
		{
			this.KBAFPBGJGEB = true;
			this.PerPixelNormals = (AmplifyOcclusionEffect.OLPDIHIKICI)((ulong)1L);
			CameraType cameraType2;
			if (cameraType2 != (CameraType.Game | CameraType.Preview))
			{
				Debug.LogWarning("1-2");
			}
		}
		if (this.ApplyMethod == AmplifyOcclusionEffect.DLCELPLHDPM.PostEffect)
		{
			this.KBAFPBGJGEB = true;
			this.ApplyMethod = (AmplifyOcclusionEffect.DLCELPLHDPM)((ulong)0L);
			CameraType cameraType3;
			if (cameraType3 != (CameraType.Game | CameraType.SceneView))
			{
				Debug.LogWarning("_Blue_B");
			}
		}
		IL_7B:
		DepthTextureMode depthTextureMode;
		if (depthTextureMode == DepthTextureMode.Depth)
		{
		}
		DepthTextureMode depthTextureMode2;
		if (this.PerPixelNormals != AmplifyOcclusionEffect.OLPDIHIKICI.None || depthTextureMode2 == DepthTextureMode.DepthNormals)
		{
		}
		while (this.NPOPBEMDEIB <= (uint)1)
		{
		}
		while (!this.FilterEnabled)
		{
		}
		CameraType cameraType4;
		while (cameraType4 != (CameraType)0)
		{
		}
		while (this.ApplyMethod != (AmplifyOcclusionEffect.DLCELPLHDPM)cameraType4)
		{
		}
		DepthTextureMode depthTextureMode3;
		while (depthTextureMode3 != (DepthTextureMode)8)
		{
		}
	}

	// Token: 0x0600026A RID: 618 RVA: 0x0001626C File Offset: 0x0001446C
	[Token(Token = "0x600026A")]
	[Address(RVA = "0x23DC90", Offset = "0x23D090", VA = "0x1023DC90")]
	private void OHEGAPFMJJP(CommandBuffer IOJOAOAJMLA)
	{
		/*
An exception occurred when decompiling this method (0600026A)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void AmplifyOcclusionEffect::OHEGAPFMJJP(UnityEngine.Rendering.CommandBuffer)

 ---> System.ArgumentOutOfRangeException: Non-negative number required. (Parameter 'length')
   at System.Array.Copy(Array sourceArray, Int32 sourceIndex, Array destinationArray, Int32 destinationIndex, Int32 length, Boolean reliable)
   at System.Array.Copy(Array sourceArray, Array destinationArray, Int32 length)
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackSlot.ModifyStack(StackSlot[] stack, Int32 popCount, Int32 pushCount, ByteCode pushDefinition) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 48
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackAnalysis(MethodDef methodDef) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 387
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.Build(MethodDef methodDef, Boolean optimize, DecompilerContext context) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 271
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 112
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x0600026B RID: 619 RVA: 0x00016424 File Offset: 0x00014624
	[Token(Token = "0x600026B")]
	[Address(RVA = "0x228A50", Offset = "0x227E50", VA = "0x10228A50")]
	private void AAFBEMJDPOG(ref AmplifyOcclusionEffect.EALPKNPEOEH CLHBCBNHCJG)
	{
		CommandBuffer[] array;
		while (array.Length > 0)
		{
			string name = array[0].name;
			if (string.Equals(name, name))
			{
				throw new IndexOutOfRangeException();
			}
		}
		CLHBCBNHCJG.LIJHMPNFMBN = (ulong)0L;
		CLHBCBNHCJG.OAFOLJJINFB = (CameraEvent)((ulong)0L);
	}

	// Token: 0x0600026C RID: 620 RVA: 0x00016470 File Offset: 0x00014670
	[Token(Token = "0x600026C")]
	[Address(RVA = "0x23C000", Offset = "0x23B400", VA = "0x1023C000")]
	private void MPIIILBMHCO(CommandBuffer IOJOAOAJMLA, Material JPBFNKKLDKJ, int PPPFAGFCHAN)
	{
		Mesh lpbjoeipgbe = AmplifyOcclusionEffect.LPBJOEIPGBE;
		Matrix4x4 identity = Matrix4x4.identity;
		float m = identity.m01;
		identity.m01 = m;
		float m2 = identity.m02;
		identity.m02 = m2;
		float m3 = identity.m03;
		identity.m03 = m3;
	}

	// Token: 0x0600026D RID: 621 RVA: 0x000164BC File Offset: 0x000146BC
	[Token(Token = "0x600026D")]
	[Address(RVA = "0x234CD0", Offset = "0x2340D0", VA = "0x10234CD0")]
	private void IEOEPNFMEDA(CommandBuffer IOJOAOAJMLA)
	{
		if (!this.Downsample || !this.FilterDownsample || this.NPOPBEMDEIB <= (uint)1 || this.FilterEnabled)
		{
		}
	}

	// Token: 0x0600026E RID: 622 RVA: 0x000164F4 File Offset: 0x000146F4
	[Token(Token = "0x600026E")]
	[Address(RVA = "0x236920", Offset = "0x235D20", VA = "0x10236920")]
	private void JHBCPFBDMCM(bool KIKOIPGEDIH)
	{
		Material kfpdiaafkck = AmplifyOcclusionEffect.KFPDIAAFKCK;
		bool flag;
		if (flag)
		{
			AmplifyOcclusionEffect.KFPDIAAFKCK = NMEHPFDHBJM.GMKCDKADIOB("", KIKOIPGEDIH);
		}
		Material hhlhfobimaa = AmplifyOcclusionEffect.HHLHFOBIMAA;
		bool flag2;
		if (flag2)
		{
			AmplifyOcclusionEffect.HHLHFOBIMAA = NMEHPFDHBJM.GMKCDKADIOB("RenderType", KIKOIPGEDIH);
		}
		Material ajippbilkgd = AmplifyOcclusionEffect.AJIPPBILKGD;
		bool flag3;
		if (flag3)
		{
			AmplifyOcclusionEffect.AJIPPBILKGD = NMEHPFDHBJM.GMKCDKADIOB("Canvas/TriggerZoneText", KIKOIPGEDIH);
		}
		Material ajippbilkgd2 = AmplifyOcclusionEffect.AJIPPBILKGD;
		bool flag4;
		if (flag4 && "{il2cpp array field local14->}" == (ulong)0L)
		{
			bool flag5 = AmplifyOcclusionEffect.AJIPPBILKGD.GetTag("_Rimtiling", false).ToUpper() != "_FoamTiling";
		}
	}

	// Token: 0x1700000E RID: 14
	// (get) Token: 0x0600026F RID: 623 RVA: 0x00016590 File Offset: 0x00014790
	[Token(Token = "0x1700000E")]
	private bool JMEADNBBIAN
	{
		[Token(Token = "0x600026F")]
		[Address(RVA = "0x239230", Offset = "0x238630", VA = "0x10239230")]
		get
		{
			if (this.NPOPBEMDEIB > (uint)0 && this.FilterEnabled && this != 0)
			{
				CameraType cameraType;
				return cameraType != CameraType.SceneView;
			}
		}
	}

	// Token: 0x06000270 RID: 624 RVA: 0x000165C0 File Offset: 0x000147C0
	[Token(Token = "0x6000270")]
	[Address(RVA = "0x237790", Offset = "0x236B90", VA = "0x10237790")]
	private void JNOMKEJBAIJ(CommandBuffer IOJOAOAJMLA)
	{
		this.HNGPIAKAAAK = false;
		if (this.LGEMHIAKDDH != (ulong)0L)
		{
			RenderTexture mlekniodgek = this.MLEKNIODGEK;
			bool flag;
			if (flag)
			{
				RenderTexture[] lgemhiakddh = this.LGEMHIAKDDH;
				if (lgemhiakddh.Length > 0)
				{
					int depthSlice = lgemhiakddh.m_DepthSlice;
					lgemhiakddh[2] = depthSlice;
					RenderTexture[] lgemhiakddh2 = this.LGEMHIAKDDH;
				}
			}
		}
	}

	// Token: 0x06000271 RID: 625 RVA: 0x00016624 File Offset: 0x00014824
	[Token(Token = "0x6000271")]
	[Address(RVA = "0x233DC0", Offset = "0x2331C0", VA = "0x10233DC0")]
	private void HHHGGDFHPJJ()
	{
		bool flag;
		RenderingPath renderingPath;
		RenderingPath renderingPath2;
		if (flag && renderingPath != RenderingPath.DeferredLighting && renderingPath2 != RenderingPath.DeferredShading)
		{
			int antiAliasing = QualitySettings.antiAliasing;
		}
		int num = 0;
		int antiAliasing2;
		if (num != 0)
		{
			antiAliasing2 = QualitySettings.antiAliasing;
		}
		bool flag2;
		if (flag2)
		{
			bool flag3;
			if (flag3 && this.HJAKGPDDGJE == this.FilterEnabled)
			{
				bool flag4 = this.PIEDMMFKJPG;
				if (this.LGEMHIAKDDH != 0)
				{
					throw new IndexOutOfRangeException();
				}
			}
			else
			{
				this.LLCDFMGIAJJ();
				this.KBAFPBGJGEB = true;
			}
		}
		if (this.LGEMHIAKDDH != (ulong)0L)
		{
			RenderTexture[] lgemhiakddh = this.LGEMHIAKDDH;
			bool flag5;
			if (!flag5)
			{
			}
			if (lgemhiakddh.Length != 4)
			{
				this.LGEMHIAKDDH = (ulong)0L;
			}
		}
		bool flag6;
		if (flag6)
		{
			int kbdhidgldki = this.GKNIBAMMLHJ.KBDHIDGLDKI;
			int bkmlejiecfg = this.GKNIBAMMLHJ.BKMLEJIECFG;
			RenderTextureFormat fgnbdmhgfkk = this.FGNBDMHGFKK;
			RenderTexture mlekniodgek = NMEHPFDHBJM.PLBNIBCEHKP("_AO_OcclusionDepthTexture", bkmlejiecfg, kbdhidgldki, fgnbdmhgfkk, (RenderTextureReadWrite)((ulong)1L), (FilterMode)((ulong)1L), 1, false);
			this.MLEKNIODGEK = mlekniodgek;
		}
		if (this.LGEMHIAKDDH == (ulong)0L && this.FilterEnabled)
		{
			bool flag7;
			if (!flag7)
			{
			}
			RenderTexture[] array = new RenderTexture[4];
			this.LGEMHIAKDDH = array;
			if (0 < array.Length)
			{
				string str;
				string ckbkeekgmig = "_AO_TemporalAccum_" + str;
				int kbdhidgldki2 = this.GKNIBAMMLHJ.KBDHIDGLDKI;
				RenderTextureFormat bjjophmoikk = this.BJJOPHMOIKK;
				int bkmlejiecfg2 = this.GKNIBAMMLHJ.BKMLEJIECFG;
				RenderTexture renderTexture = NMEHPFDHBJM.PLBNIBCEHKP(ckbkeekgmig, bkmlejiecfg2, kbdhidgldki2, bjjophmoikk, (RenderTextureReadWrite)((ulong)1L), (FilterMode)((ulong)1L), antiAliasing2, false);
				if (renderTexture == 0 || renderTexture != 0)
				{
					throw new IndexOutOfRangeException();
				}
				goto IL_314;
			}
			else
			{
				this.HNGPIAKAAAK = true;
			}
		}
		string[] fnkdpbibokh2;
		if (this.CacheAware)
		{
			RenderTexture mcfpflflema = this.MCFPFLFLEMA;
			bool flag8;
			if (flag8)
			{
				EELECLABBGB gknibammlhj = this.GKNIBAMMLHJ;
				int mjlcnhhomel = this.GKNIBAMMLHJ.MJLCNHHOMEL;
				RenderTexture mcfpflflema2;
				this.MCFPFLFLEMA = mcfpflflema2;
				EELECLABBGB gknibammlhj2 = this.GKNIBAMMLHJ;
				int mjlcnhhomel2 = this.GKNIBAMMLHJ.MJLCNHHOMEL;
				this.FNKDPBIBOKH = (ulong)0L;
				int num2;
				this.LHGKKPGJLNO = num2;
				string[] fnkdpbibokh = new string[num2];
				this.FNKDPBIBOKH = fnkdpbibokh;
				if (this.LHGKKPGJLNO <= 0)
				{
					goto IL_269;
				}
				int num3 = 0;
				fnkdpbibokh2 = this.FNKDPBIBOKH;
				string str2;
				string text = "_AO_TmpMip_" + str2;
				string text2;
				if (text != 0)
				{
					if (text == 0)
					{
						goto IL_314;
					}
					text2 = text;
				}
				if (num3 >= fnkdpbibokh2.Length)
				{
					throw new IndexOutOfRangeException();
				}
				fnkdpbibokh2[0] = text2;
				num3++;
			}
			if (this.CacheAware)
			{
				goto IL_269;
			}
		}
		bool flag9;
		if (flag9)
		{
			this.FNKDPBIBOKH = (ulong)0L;
		}
		IL_269:
		if (this.MGAPNFIBCGN == this.SampleCount && this.EOKIDKDIGBF == this.Downsample && this.MKNFFHOJDNL == this.CacheAware)
		{
			bool blurEnabled = this.BlurEnabled;
			if (this.JENPNCMLCDM == blurEnabled && ((this.IIMJIEGACLE == this.BlurPasses && this.HGLNEFFAHFG == this.BlurRadius) || !blurEnabled) && this.HJAKGPDDGJE == this.FilterEnabled)
			{
				bool flag10 = this.PIEDMMFKJPG;
				if (fnkdpbibokh2 == flag10)
				{
					return;
				}
			}
		}
		bool gbadopgbecm;
		this.GBADOPGBECM = gbadopgbecm;
		this.KBAFPBGJGEB = true;
		int ihndjlchcpd = num;
		this.IHNDJLCHCPD = (ihndjlchcpd != 0);
		this.HNGPIAKAAAK = ((uint)1 != 0U);
		return;
		IL_314:
		throw new ArrayTypeMismatchException();
	}

	// Token: 0x04000078 RID: 120
	[Token(Token = "0x4000078")]
	private static int OIGGEECNJMH;

	// Token: 0x04000079 RID: 121
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000079")]
	private int EHCJHDJMNDC;

	// Token: 0x0400007A RID: 122
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400007A")]
	private string LCGNMLBOOGF;

	// Token: 0x0400007B RID: 123
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400007B")]
	private float GAODBJPPAJK = 1.5266243E-05f;

	// Token: 0x0400007C RID: 124
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400007C")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x224E0", Offset = "0x218E0")]
	[Attribute(Name = "TooltipAttribute", RVA = "0x224E0", Offset = "0x218E0")]
	public AmplifyOcclusionEffect.DLCELPLHDPM ApplyMethod;

	// Token: 0x0400007D RID: 125
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400007D")]
	[Attribute(Name = "TooltipAttribute", RVA = "0x225A0", Offset = "0x219A0")]
	public POOKOGABHME SampleCount = (POOKOGABHME)((ulong)1L);

	// Token: 0x0400007E RID: 126
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400007E")]
	[Attribute(Name = "TooltipAttribute", RVA = "0x22600", Offset = "0x21A00")]
	public AmplifyOcclusionEffect.OLPDIHIKICI PerPixelNormals = (AmplifyOcclusionEffect.OLPDIHIKICI)((ulong)1L);

	// Token: 0x0400007F RID: 127
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x400007F")]
	[Attribute(Name = "RangeAttribute", RVA = "0x22680", Offset = "0x21A80")]
	[Attribute(Name = "TooltipAttribute", RVA = "0x22680", Offset = "0x21A80")]
	public float Intensity = 1f;

	// Token: 0x04000080 RID: 128
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000080")]
	[Attribute(Name = "TooltipAttribute", RVA = "0x227A0", Offset = "0x21BA0")]
	public Color Tint;

	// Token: 0x04000081 RID: 129
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000081")]
	[Attribute(Name = "TooltipAttribute", RVA = "0x227D0", Offset = "0x21BD0")]
	public float Radius;

	// Token: 0x04000082 RID: 130
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000082")]
	[Attribute(Name = "TooltipAttribute", RVA = "0x22830", Offset = "0x21C30")]
	[Attribute(Name = "RangeAttribute", RVA = "0x22830", Offset = "0x21C30")]
	public float PowerExponent;

	// Token: 0x04000083 RID: 131
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000083")]
	[Attribute(Name = "TooltipAttribute", RVA = "0x22880", Offset = "0x21C80")]
	[Attribute(Name = "RangeAttribute", RVA = "0x22880", Offset = "0x21C80")]
	public float Bias;

	// Token: 0x04000084 RID: 132
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x4000084")]
	[Attribute(Name = "TooltipAttribute", RVA = "0x229B0", Offset = "0x21DB0")]
	[Attribute(Name = "RangeAttribute", RVA = "0x229B0", Offset = "0x21DB0")]
	public float Thickness;

	// Token: 0x04000085 RID: 133
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000085")]
	[Attribute(Name = "TooltipAttribute", RVA = "0x22A70", Offset = "0x21E70")]
	public bool Downsample;

	// Token: 0x04000086 RID: 134
	[FieldOffset(Offset = "0x49")]
	[Token(Token = "0x4000086")]
	[Attribute(Name = "TooltipAttribute", RVA = "0x22B10", Offset = "0x21F10")]
	public bool CacheAware;

	// Token: 0x04000087 RID: 135
	[FieldOffset(Offset = "0x4A")]
	[Token(Token = "0x4000087")]
	[Attribute(Name = "TooltipAttribute", RVA = "0x22BC0", Offset = "0x21FC0")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x22BC0", Offset = "0x21FC0")]
	public bool FadeEnabled;

	// Token: 0x04000088 RID: 136
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x4000088")]
	[Attribute(Name = "TooltipAttribute", RVA = "0x22D10", Offset = "0x22110")]
	public float FadeStart;

	// Token: 0x04000089 RID: 137
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000089")]
	[Attribute(Name = "TooltipAttribute", RVA = "0x22E30", Offset = "0x22230")]
	public float FadeLength;

	// Token: 0x0400008A RID: 138
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x400008A")]
	[Attribute(Name = "RangeAttribute", RVA = "0x22F40", Offset = "0x22340")]
	[Attribute(Name = "TooltipAttribute", RVA = "0x22F40", Offset = "0x22340")]
	public float FadeToIntensity;

	// Token: 0x0400008B RID: 139
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400008B")]
	public Color FadeToTint;

	// Token: 0x0400008C RID: 140
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x400008C")]
	[Attribute(Name = "TooltipAttribute", RVA = "0x22FD0", Offset = "0x223D0")]
	public float FadeToRadius;

	// Token: 0x0400008D RID: 141
	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x400008D")]
	[Attribute(Name = "RangeAttribute", RVA = "0x23030", Offset = "0x22430")]
	[Attribute(Name = "TooltipAttribute", RVA = "0x23030", Offset = "0x22430")]
	public float FadeToPowerExponent;

	// Token: 0x0400008E RID: 142
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x400008E")]
	[Attribute(Name = "RangeAttribute", RVA = "0x23100", Offset = "0x22500")]
	[Attribute(Name = "TooltipAttribute", RVA = "0x23100", Offset = "0x22500")]
	public float FadeToThickness;

	// Token: 0x0400008F RID: 143
	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x400008F")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x23180", Offset = "0x22580")]
	public bool BlurEnabled;

	// Token: 0x04000090 RID: 144
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000090")]
	[Attribute(Name = "RangeAttribute", RVA = "0x23220", Offset = "0x22620")]
	[Attribute(Name = "TooltipAttribute", RVA = "0x23220", Offset = "0x22620")]
	public int BlurRadius;

	// Token: 0x04000091 RID: 145
	[FieldOffset(Offset = "0x7C")]
	[Token(Token = "0x4000091")]
	[Attribute(Name = "TooltipAttribute", RVA = "0x232A0", Offset = "0x226A0")]
	[Attribute(Name = "RangeAttribute", RVA = "0x232A0", Offset = "0x226A0")]
	public int BlurPasses;

	// Token: 0x04000092 RID: 146
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000092")]
	[Attribute(Name = "TooltipAttribute", RVA = "0x23340", Offset = "0x22740")]
	[Attribute(Name = "RangeAttribute", RVA = "0x23340", Offset = "0x22740")]
	public float BlurSharpness;

	// Token: 0x04000093 RID: 147
	[FieldOffset(Offset = "0x84")]
	[Token(Token = "0x4000093")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x23400", Offset = "0x22800")]
	[Attribute(Name = "TooltipAttribute", RVA = "0x23400", Offset = "0x22800")]
	public bool FilterEnabled;

	// Token: 0x04000094 RID: 148
	[FieldOffset(Offset = "0x85")]
	[Token(Token = "0x4000094")]
	public bool FilterDownsample;

	// Token: 0x04000095 RID: 149
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000095")]
	[Attribute(Name = "TooltipAttribute", RVA = "0x23450", Offset = "0x22850")]
	[Attribute(Name = "RangeAttribute", RVA = "0x23450", Offset = "0x22850")]
	public float FilterBlending;

	// Token: 0x04000096 RID: 150
	[FieldOffset(Offset = "0x8C")]
	[Token(Token = "0x4000096")]
	[Attribute(Name = "TooltipAttribute", RVA = "0x234F0", Offset = "0x228F0")]
	[Attribute(Name = "RangeAttribute", RVA = "0x234F0", Offset = "0x228F0")]
	public float FilterResponse;

	// Token: 0x04000097 RID: 151
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000097")]
	private bool GBADOPGBECM;

	// Token: 0x04000098 RID: 152
	[FieldOffset(Offset = "0x91")]
	[Token(Token = "0x4000098")]
	private bool IHNDJLCHCPD;

	// Token: 0x04000099 RID: 153
	[FieldOffset(Offset = "0x94")]
	[Token(Token = "0x4000099")]
	private AmplifyOcclusionEffect.OLPDIHIKICI BMNJCINANDF;

	// Token: 0x0400009A RID: 154
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x400009A")]
	private AmplifyOcclusionEffect.DLCELPLHDPM GKEIBCCCDCN;

	// Token: 0x0400009B RID: 155
	[FieldOffset(Offset = "0x9C")]
	[Token(Token = "0x400009B")]
	private bool JMNCCBMJLKI;

	// Token: 0x0400009C RID: 156
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x400009C")]
	private POOKOGABHME MGAPNFIBCGN;

	// Token: 0x0400009D RID: 157
	[FieldOffset(Offset = "0xA4")]
	[Token(Token = "0x400009D")]
	private bool EOKIDKDIGBF;

	// Token: 0x0400009E RID: 158
	[FieldOffset(Offset = "0xA5")]
	[Token(Token = "0x400009E")]
	private bool MKNFFHOJDNL;

	// Token: 0x0400009F RID: 159
	[FieldOffset(Offset = "0xA6")]
	[Token(Token = "0x400009F")]
	private bool JENPNCMLCDM;

	// Token: 0x040000A0 RID: 160
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x40000A0")]
	private int HGLNEFFAHFG;

	// Token: 0x040000A1 RID: 161
	[FieldOffset(Offset = "0xAC")]
	[Token(Token = "0x40000A1")]
	private int IIMJIEGACLE;

	// Token: 0x040000A2 RID: 162
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x40000A2")]
	private bool HJAKGPDDGJE;

	// Token: 0x040000A3 RID: 163
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000A3")]
	private bool MOHJDBECADJ;

	// Token: 0x040000A4 RID: 164
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000A4")]
	private bool COHGFFALKDF;

	// Token: 0x040000A5 RID: 165
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000A5")]
	private bool CBBKDEMBPOE;

	// Token: 0x040000A6 RID: 166
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000A6")]
	private Camera AFNDFDNDMFA;

	// Token: 0x040000A7 RID: 167
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x40000A7")]
	private RenderTargetIdentifier[] LDBEBOIFGKG;

	// Token: 0x040000A8 RID: 168
	[FieldOffset(Offset = "0xBC")]
	[Token(Token = "0x40000A8")]
	private RenderTargetIdentifier[] LKCLNIBCBCM;

	// Token: 0x040000A9 RID: 169
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x40000A9")]
	private RenderTargetIdentifier[] BFMPHHMBDMK;

	// Token: 0x040000AA RID: 170
	[FieldOffset(Offset = "0xC4")]
	[Token(Token = "0x40000AA")]
	private RenderTargetIdentifier[] JIOKFBMLKAA;

	// Token: 0x040000AB RID: 171
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x40000AB")]
	private RenderTargetIdentifier[] DGKFONALAEA;

	// Token: 0x040000AC RID: 172
	[FieldOffset(Offset = "0xCC")]
	[Token(Token = "0x40000AC")]
	private bool DMMOOJGJEPD;

	// Token: 0x040000AD RID: 173
	[FieldOffset(Offset = "0xCD")]
	[Token(Token = "0x40000AD")]
	private bool FMFAPCCABML;

	// Token: 0x040000AE RID: 174
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x40000AE")]
	private AmplifyOcclusionEffect.EALPKNPEOEH BPPMOHKMMAO;

	// Token: 0x040000AF RID: 175
	[FieldOffset(Offset = "0xDC")]
	[Token(Token = "0x40000AF")]
	private AmplifyOcclusionEffect.EALPKNPEOEH LJGODMENAPD;

	// Token: 0x040000B0 RID: 176
	[FieldOffset(Offset = "0xE8")]
	[Token(Token = "0x40000B0")]
	private AmplifyOcclusionEffect.EALPKNPEOEH OPPBMHFHMCI;

	// Token: 0x040000B1 RID: 177
	[Token(Token = "0x40000B1")]
	private static Mesh LPBJOEIPGBE;

	// Token: 0x040000B2 RID: 178
	[Token(Token = "0x40000B2")]
	private static Material KFPDIAAFKCK;

	// Token: 0x040000B3 RID: 179
	[Token(Token = "0x40000B3")]
	private static Material HHLHFOBIMAA;

	// Token: 0x040000B4 RID: 180
	[Token(Token = "0x40000B4")]
	private static Material AJIPPBILKGD;

	// Token: 0x040000B5 RID: 181
	[FieldOffset(Offset = "0xF4")]
	[Token(Token = "0x40000B5")]
	private RenderTextureFormat FGNBDMHGFKK;

	// Token: 0x040000B6 RID: 182
	[FieldOffset(Offset = "0xF8")]
	[Token(Token = "0x40000B6")]
	private RenderTextureFormat BJJOPHMOIKK;

	// Token: 0x040000B7 RID: 183
	[FieldOffset(Offset = "0xFC")]
	[Token(Token = "0x40000B7")]
	private RenderTextureFormat BMFNLGKBHJB;

	// Token: 0x040000B8 RID: 184
	[FieldOffset(Offset = "0x100")]
	[Token(Token = "0x40000B8")]
	private RenderTextureFormat OFNEDCBENOO;

	// Token: 0x040000B9 RID: 185
	[FieldOffset(Offset = "0x104")]
	[Token(Token = "0x40000B9")]
	private bool KBAFPBGJGEB;

	// Token: 0x040000BA RID: 186
	[FieldOffset(Offset = "0x105")]
	[Token(Token = "0x40000BA")]
	private bool HNGPIAKAAAK;

	// Token: 0x040000BB RID: 187
	[FieldOffset(Offset = "0x108")]
	[Token(Token = "0x40000BB")]
	private RenderTexture MLEKNIODGEK;

	// Token: 0x040000BC RID: 188
	[FieldOffset(Offset = "0x10C")]
	[Token(Token = "0x40000BC")]
	private RenderTexture[] LGEMHIAKDDH;

	// Token: 0x040000BD RID: 189
	[FieldOffset(Offset = "0x110")]
	[Token(Token = "0x40000BD")]
	private RenderTexture MCFPFLFLEMA;

	// Token: 0x040000BE RID: 190
	[FieldOffset(Offset = "0x114")]
	[Token(Token = "0x40000BE")]
	private uint NPOPBEMDEIB;

	// Token: 0x040000BF RID: 191
	[FieldOffset(Offset = "0x118")]
	[Token(Token = "0x40000BF")]
	private uint GEKAOHBMIAN;

	// Token: 0x040000C0 RID: 192
	[FieldOffset(Offset = "0x11C")]
	[Token(Token = "0x40000C0")]
	private uint NDKJENFGBIM;

	// Token: 0x040000C1 RID: 193
	[FieldOffset(Offset = "0x120")]
	[Token(Token = "0x40000C1")]
	private string[] FNKDPBIBOKH;

	// Token: 0x040000C2 RID: 194
	[FieldOffset(Offset = "0x124")]
	[Token(Token = "0x40000C2")]
	private int LHGKKPGJLNO;

	// Token: 0x040000C3 RID: 195
	[FieldOffset(Offset = "0x128")]
	[Token(Token = "0x40000C3")]
	private readonly RenderTargetIdentifier[] CCLBDNOFBGC;

	// Token: 0x040000C4 RID: 196
	[FieldOffset(Offset = "0x12C")]
	[Token(Token = "0x40000C4")]
	private readonly RenderTargetIdentifier[] JBPALPPBLLH;

	// Token: 0x040000C5 RID: 197
	[FieldOffset(Offset = "0x130")]
	[Token(Token = "0x40000C5")]
	private EELECLABBGB GKNIBAMMLHJ;

	// Token: 0x040000C6 RID: 198
	[FieldOffset(Offset = "0x148")]
	[Token(Token = "0x40000C6")]
	private BACEEOMPEID JLDPBHJKCHF;

	// Token: 0x0200000B RID: 11
	[Token(Token = "0x200000B")]
	public enum DLCELPLHDPM
	{
		// Token: 0x040000C8 RID: 200
		[Token(Token = "0x40000C8")]
		PostEffect,
		// Token: 0x040000C9 RID: 201
		[Token(Token = "0x40000C9")]
		Deferred,
		// Token: 0x040000CA RID: 202
		[Token(Token = "0x40000CA")]
		Debug
	}

	// Token: 0x0200000C RID: 12
	[Token(Token = "0x200000C")]
	public enum OLPDIHIKICI
	{
		// Token: 0x040000CC RID: 204
		[Token(Token = "0x40000CC")]
		None,
		// Token: 0x040000CD RID: 205
		[Token(Token = "0x40000CD")]
		Camera,
		// Token: 0x040000CE RID: 206
		[Token(Token = "0x40000CE")]
		GBuffer,
		// Token: 0x040000CF RID: 207
		[Token(Token = "0x40000CF")]
		GBufferOctaEncoded
	}

	// Token: 0x0200000D RID: 13
	[Token(Token = "0x200000D")]
	private struct EALPKNPEOEH
	{
		// Token: 0x040000D0 RID: 208
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000D0")]
		public CommandBuffer AOECOKBKPEK;

		// Token: 0x040000D1 RID: 209
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40000D1")]
		public CameraEvent OAFOLJJINFB;

		// Token: 0x040000D2 RID: 210
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000D2")]
		public string LIJHMPNFMBN;
	}
}
