using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.Rendering;

namespace BeautifyEffect
{
	// Token: 0x0200010A RID: 266
	[Token(Token = "0x200010A")]
	[ExecuteInEditMode]
	[ImageEffectAllowedInSceneView]
	[Attribute(Name = "AddComponentMenu", RVA = "0x36F30", Offset = "0x36330")]
	[RequireComponent(typeof(Camera))]
	public class Beautify : MonoBehaviour
	{
		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06002C72 RID: 11378 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002D48 RID: 11592 RVA: 0x000F4E5C File Offset: 0x000F305C
		[Token(Token = "0x170000DA")]
		public float JBOBENDAEEB
		{
			[Token(Token = "0x6002C72")]
			[Address(RVA = "0x1A2060", Offset = "0x1A1460", VA = "0x101A2060")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002D48")]
			[Address(RVA = "0x1A3300", Offset = "0x1A2700", VA = "0x101A3300")]
			set
			{
				this._bloomWeight3 = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x06002C73 RID: 11379 RVA: 0x000F1800 File Offset: 0x000EFA00
		[Token(Token = "0x6002C73")]
		[Address(RVA = "0x19A3D0", Offset = "0x1997D0", VA = "0x1019A3D0")]
		private void CHPNIJBIAEE()
		{
			Camera mbkmnabamcp2;
			if (!this._depthOfFieldAutofocus)
			{
				Transform depthOfFieldTargetFocus = this._depthOfFieldTargetFocus;
				bool flag;
				if (!flag)
				{
				}
				Transform depthOfFieldTargetFocus2 = this._depthOfFieldTargetFocus;
				Camera mbkmnabamcp = this.MBKMNABAMCP;
				float z = depthOfFieldTargetFocus2.position.z;
				mbkmnabamcp2 = this.MBKMNABAMCP;
				Vector3 position = mbkmnabamcp2.transform.position;
				Vector3 position2 = this._depthOfFieldTargetFocus.position;
			}
			float z2 = this.MBKMNABAMCP.transform.position.z;
			Vector3 forward = this.MBKMNABAMCP.transform.forward;
			int num = 0;
			float z3 = forward.z;
			forward.z = z3;
			forward.z = z2;
			float farClipPlane = this.MBKMNABAMCP.farClipPlane;
			IntPtr intPtr = (IntPtr)0;
			int value = num;
			intPtr.m_value = value;
			bool flag2;
			if (!flag2)
			{
				float farClipPlane2 = this.MBKMNABAMCP.farClipPlane;
			}
			float depthOfFieldAutofocusMinDistance = this._depthOfFieldAutofocusMinDistance;
			float depthOfFieldAutofocusMaxDistance = this._depthOfFieldAutofocusMaxDistance;
			float num2 = Mathf.Clamp(0f, flag2, flag2);
			float num3 = depthOfFieldAutofocusMinDistance;
			int num4 = 0;
			this.MKAFDDBFCGK = num3;
			if (num3 <= (float)num4)
			{
				float farClipPlane3 = mbkmnabamcp2.farClipPlane;
			}
			float klhgceikcap = this.KLHGCEIKCAP;
			if (Application.isPlaying)
			{
				float depthOfFieldFocusSpeed = this._depthOfFieldFocusSpeed;
				float deltaTime = Time.deltaTime;
			}
			float num5 = Mathf.Lerp(0f, 0f, 0f);
			this.KLHGCEIKCAP = this;
			float depthOfFieldFocalLength = this._depthOfFieldFocalLength;
			float num6 = Mathf.Max(0f, 0f);
			int num7 = 0;
			float klhgceikcap2 = this.KLHGCEIKCAP;
			int eapcoielpbc = num7;
			Material material = this.bMat;
			this.EAPCOIELPBC = eapcoielpbc;
			Material material2 = this.bMat;
			if (this._depthOfFieldForegroundBlur)
			{
			}
			float farClipPlane4 = this.MBKMNABAMCP.farClipPlane;
			float depthOfFieldBokehIntensity = this._depthOfFieldBokehIntensity;
			float depthOfFieldBokehThreshold = this._depthOfFieldBokehThreshold;
			Material material3 = this.bMat;
			float depthOfFieldMaxBrightness = this._depthOfFieldMaxBrightness;
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06002C74 RID: 11380 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002C80 RID: 11392 RVA: 0x000F2604 File Offset: 0x000F0804
		[Token(Token = "0x17000126")]
		public float NMEOJHOGMMJ
		{
			[Token(Token = "0x6002C74")]
			[Address(RVA = "0x1A2720", Offset = "0x1A1B20", VA = "0x101A2720")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002C80")]
			[Address(RVA = "0x1A5520", Offset = "0x1A4920", VA = "0x101A5520")]
			set
			{
				this._sunFlaresGhosts3Brightness = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x06002C75 RID: 11381 RVA: 0x000F19E8 File Offset: 0x000EFBE8
		[Token(Token = "0x6002C75")]
		[Address(RVA = "0x199E80", Offset = "0x199280", VA = "0x10199E80")]
		private void BNNEEIBCODP()
		{
			Camera hfjefdemjmh = this.HFJEFDEMJMH;
			bool flag;
			if (flag)
			{
				GameObject akpiipdglpg = this.AKPIIPDGLPG;
				bool flag2;
				if (!flag2)
				{
					Camera component = this.AKPIIPDGLPG.GetComponent<Camera>();
					this.HFJEFDEMJMH = component;
					bool flag3;
					if (flag3)
					{
						UnityEngine.Object.DestroyImmediate(this.AKPIIPDGLPG);
						this.AKPIIPDGLPG = (ulong)0L;
						return;
					}
				}
				else
				{
					GameObject gameObject = new GameObject("DepthCamera");
					this.AKPIIPDGLPG = gameObject;
					gameObject.hideFlags = (HideFlags)((ulong)61L);
					Camera camera = this.AKPIIPDGLPG.AddComponent<Camera>();
					this.HFJEFDEMJMH = camera;
					camera.enabled = false;
				}
			}
			Camera hfjefdemjmh2 = this.HFJEFDEMJMH;
			this.HFJEFDEMJMH.depthTextureMode = (DepthTextureMode)((ulong)0L);
			this.HFJEFDEMJMH.allowMSAA = false;
			this.HFJEFDEMJMH.allowHDR = false;
			if (this._quality != DJHLJBJEMBN.BestPerformance && this._bloomUltra)
			{
				int pixelHeight = this.MBKMNABAMCP.pixelHeight;
			}
			int pixelHeight2 = this.MBKMNABAMCP.pixelHeight;
			int pixelWidth = this.MBKMNABAMCP.pixelWidth;
			uint width;
			int height;
			RenderTexture temporary = RenderTexture.GetTemporary((int)width, height, 0, (RenderTextureFormat)((ulong)0L));
			this.JKKNBIIOMDD = temporary;
			RenderTexture jkknbiiomdd = this.JKKNBIIOMDD;
			RenderTexture pijakiicnhl;
			this.PIJAKIICNHL = pijakiicnhl;
			this.HFJEFDEMJMH.clearFlags = (CameraClearFlags)((ulong)2L);
			this.HFJEFDEMJMH.stereoTargetEye = (StereoTargetEyeMask)((ulong)0L);
			this.HFJEFDEMJMH.renderingPath = (RenderingPath)((ulong)1L);
			Camera hfjefdemjmh3 = this.HFJEFDEMJMH;
			Color black = Color.black;
			RenderTexture jkknbiiomdd2 = this.JKKNBIIOMDD;
			Camera hfjefdemjmh4 = this.HFJEFDEMJMH;
			RenderBuffer colorBuffer = jkknbiiomdd2.colorBuffer;
			RenderBuffer depthBuffer = this.PIJAKIICNHL.depthBuffer;
			Camera hfjefdemjmh5 = this.HFJEFDEMJMH;
			IntPtr cullingMask = (IntPtr)0;
			hfjefdemjmh5.cullingMask = (int)cullingMask;
			this.HFJEFDEMJMH.Render();
			Material material = this.bMat;
			Material material2 = this.bMat;
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06002C9E RID: 11422 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002C76 RID: 11382 RVA: 0x000F1BA0 File Offset: 0x000EFDA0
		[Token(Token = "0x17000107")]
		public float GCJDDOKOGDA
		{
			[Token(Token = "0x6002C9E")]
			[Address(RVA = "0x1A22E0", Offset = "0x1A16E0", VA = "0x101A22E0")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002C76")]
			[Address(RVA = "0x1A43B0", Offset = "0x1A37B0", VA = "0x101A43B0")]
			set
			{
				float num = Mathf.Clamp01(0f);
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06002CCB RID: 11467 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002C77 RID: 11383 RVA: 0x000F1BD0 File Offset: 0x000EFDD0
		[Token(Token = "0x17000129")]
		public float LCACHJFEFCI
		{
			[Token(Token = "0x6002CCB")]
			[Address(RVA = "0x1A2760", Offset = "0x1A1B60", VA = "0x101A2760")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002C77")]
			[Address(RVA = "0x1A5610", Offset = "0x1A4A10", VA = "0x101A5610")]
			set
			{
				this._sunFlaresGhosts4Offset = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x06002C78 RID: 11384 RVA: 0x000F1BFC File Offset: 0x000EFDFC
		[Token(Token = "0x6002C78")]
		[Address(RVA = "0x19CBD0", Offset = "0x19BFD0", VA = "0x1019CBD0", Slot = "4")]
		protected virtual void OnRenderImage(RenderTexture DIJGMPMCAGF, RenderTexture IAEBEHKHHPL)
		{
			/*
An exception occurred when decompiling this method (06002C78)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void BeautifyEffect.Beautify::OnRenderImage(UnityEngine.RenderTexture,UnityEngine.RenderTexture)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	IL_941:; 	stloc:class [UnityEngine.CoreModule]UnityEngine.RenderTexture[](var_285_94A, newarr:class [UnityEngine.CoreModule]UnityEngine.RenderTexture[]([UnityEngine.CoreModule]UnityEngine.RenderTexture, ldloc:RenderTexture[exp:int32](var_284_936))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06002C79 RID: 11385 RVA: 0x000F2558 File Offset: 0x000F0758
		// (set) Token: 0x06002DAE RID: 11694 RVA: 0x000F5CA8 File Offset: 0x000F3EA8
		[Token(Token = "0x170000D5")]
		public bool IDOJAGDINNF
		{
			[Token(Token = "0x6002C79")]
			[Address(RVA = "0x1A1FA0", Offset = "0x1A13A0", VA = "0x101A1FA0")]
			get
			{
				return this._bloomCustomize;
			}
			[Token(Token = "0x6002DAE")]
			[Address(RVA = "0x1A2E90", Offset = "0x1A2290", VA = "0x101A2E90")]
			set
			{
				if (this._bloomCustomize != value)
				{
					this._bloomCustomize = value;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06002DA9 RID: 11689 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002C7A RID: 11386 RVA: 0x000F256C File Offset: 0x000F076C
		[Token(Token = "0x17000113")]
		public float DMMCGHAFOCG
		{
			[Token(Token = "0x6002DA9")]
			[Address(RVA = "0x1A2800", Offset = "0x1A1C00", VA = "0x101A2800")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002C7A")]
			[Address(RVA = "0x1A5930", Offset = "0x1A4D30", VA = "0x101A5930")]
			set
			{
				this._sunFlaresSunIntensity = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x06002C7B RID: 11387 RVA: 0x000F2598 File Offset: 0x000F0798
		// (set) Token: 0x06002CFA RID: 11514 RVA: 0x000F414C File Offset: 0x000F234C
		[Token(Token = "0x1700010B")]
		public MKFOEJEPKMJ BIBDMDOHONK
		{
			[Token(Token = "0x6002C7B")]
			[Address(RVA = "0x1A28A0", Offset = "0x1A1CA0", VA = "0x101A28A0")]
			get
			{
				return this._tonemap;
			}
			[Token(Token = "0x6002CFA")]
			[Address(RVA = "0x1A5C30", Offset = "0x1A5030", VA = "0x101A5C30")]
			set
			{
				if (this._tonemap != value)
				{
					this._tonemap = value;
					if (value == MKFOEJEPKMJ.ACES)
					{
						this._saturate = 0f;
						this._contrast = 1f;
					}
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06002C7C RID: 11388 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002D5E RID: 11614 RVA: 0x000F512C File Offset: 0x000F332C
		[Token(Token = "0x170000B2")]
		public Color JCLDDIDCGNO
		{
			[Token(Token = "0x6002C7C")]
			[Address(RVA = "0x1A28E0", Offset = "0x1A1CE0", VA = "0x101A28E0")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002D5E")]
			[Address(RVA = "0x1A5D70", Offset = "0x1A5170", VA = "0x101A5D70")]
			set
			{
				bool flag;
				if (flag)
				{
					this._vignettingColor = value;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06002D66 RID: 11622 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002C7D RID: 11389 RVA: 0x000F25AC File Offset: 0x000F07AC
		[Token(Token = "0x170000D1")]
		public float CDAMADCOPEE
		{
			[Token(Token = "0x6002D66")]
			[Address(RVA = "0x1A1F80", Offset = "0x1A1380", VA = "0x101A1F80")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002C7D")]
			[Address(RVA = "0x1A2DE0", Offset = "0x1A21E0", VA = "0x101A2DE0")]
			set
			{
				this._bloomBoost5 = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06002D27 RID: 11559 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002C7E RID: 11390 RVA: 0x000F25D8 File Offset: 0x000F07D8
		[Token(Token = "0x170000D9")]
		public float FGCEMKLKHIB
		{
			[Token(Token = "0x6002D27")]
			[Address(RVA = "0x1A2050", Offset = "0x1A1450", VA = "0x101A2050")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002C7E")]
			[Address(RVA = "0x1A32B0", Offset = "0x1A26B0", VA = "0x101A32B0")]
			set
			{
				this._bloomWeight2 = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06002C7F RID: 11391 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002C86 RID: 11398 RVA: 0x000F2710 File Offset: 0x000F0910
		[Token(Token = "0x170000A5")]
		public float FDGMALIMHIH
		{
			[Token(Token = "0x6002C7F")]
			[Address(RVA = "0x1A2600", Offset = "0x1A1A00", VA = "0x101A2600")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002C86")]
			[Address(RVA = "0x1A4F10", Offset = "0x1A4310", VA = "0x101A4F10")]
			set
			{
				this._sharpenMinDepth = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06002C81 RID: 11393 RVA: 0x000F2630 File Offset: 0x000F0830
		// (set) Token: 0x06002CEC RID: 11500 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000F1")]
		public LayerMask GABJBOGFHJO
		{
			[Token(Token = "0x6002C81")]
			[Address(RVA = "0x1A21F0", Offset = "0x1A15F0", VA = "0x101A21F0")]
			get
			{
				return this._depthOfFieldExclusionLayerMask;
			}
			[Token(Token = "0x6002CEC")]
			[Address(RVA = "0x1A3C40", Offset = "0x1A3040", VA = "0x101A3C40")]
			set
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06002CD1 RID: 11473 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002C82 RID: 11394 RVA: 0x000F2644 File Offset: 0x000F0844
		[Token(Token = "0x1700010A")]
		public float KIAEOJAPICC
		{
			[Token(Token = "0x6002CD1")]
			[Address(RVA = "0x1A2590", Offset = "0x1A1990", VA = "0x101A2590")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002C82")]
			[Address(RVA = "0x1A4C50", Offset = "0x1A4050", VA = "0x101A4C50")]
			set
			{
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x06002C83 RID: 11395 RVA: 0x000F2668 File Offset: 0x000F0868
		[Token(Token = "0x6002C83")]
		[Address(RVA = "0x19C6B0", Offset = "0x19BAB0", VA = "0x1019C6B0")]
		private void OnEnable()
		{
			Camera component = base.GetComponent<Camera>();
			this.MBKMNABAMCP = component;
			if (QualitySettings.GetQualityLevel() == 0 && this._quality != DJHLJBJEMBN.Basic)
			{
				this._quality = (DJHLJBJEMBN)((ulong)2L);
				this.isDirty = true;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
				}
				this.FFPMHEJMJMP = true;
			}
			BeautifyProfile profile = this._profile;
			bool flag;
			if (flag)
			{
				this._profile.BGOHJLDPJAH(this);
			}
			this.UpdateMaterialPropertiesNow();
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06002C90 RID: 11408 RVA: 0x000F2854 File Offset: 0x000F0A54
		// (set) Token: 0x06002C84 RID: 11396 RVA: 0x000F26DC File Offset: 0x000F08DC
		[Token(Token = "0x170000E9")]
		public bool KMEBAKKLEJM
		{
			[Token(Token = "0x6002C90")]
			[Address(RVA = "0x1A22B0", Offset = "0x1A16B0", VA = "0x101A22B0")]
			get
			{
				return this._depthOfField;
			}
			[Token(Token = "0x6002C84")]
			[Address(RVA = "0x1A4180", Offset = "0x1A3580", VA = "0x101A4180")]
			set
			{
				if (this._depthOfField != value)
				{
					this._depthOfField = value;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06002C85 RID: 11397 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002D74 RID: 11636 RVA: 0x000F5394 File Offset: 0x000F3594
		[Token(Token = "0x170000DB")]
		public float DGBMDFMJEGD
		{
			[Token(Token = "0x6002C85")]
			[Address(RVA = "0x1A2070", Offset = "0x1A1470", VA = "0x101A2070")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002D74")]
			[Address(RVA = "0x1A3350", Offset = "0x1A2750", VA = "0x101A3350")]
			set
			{
				this._bloomWeight4 = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06002C87 RID: 11399 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002CC8 RID: 11464 RVA: 0x000F37BC File Offset: 0x000F19BC
		[Token(Token = "0x170000AE")]
		public float HOMNMDOGPDM
		{
			[Token(Token = "0x6002C87")]
			[Address(RVA = "0x19BC10", Offset = "0x19B010", VA = "0x1019BC10")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002CC8")]
			[Address(RVA = "0x1A35A0", Offset = "0x1A29A0", VA = "0x101A35A0")]
			set
			{
				this._preset = (HHCOBAPHIBJ)((ulong)999L);
				this._contrast = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06002C88 RID: 11400 RVA: 0x000F273C File Offset: 0x000F093C
		// (set) Token: 0x06002CEE RID: 11502 RVA: 0x000F4078 File Offset: 0x000F2278
		[Token(Token = "0x170000B1")]
		public bool CEELKLPGJDM
		{
			[Token(Token = "0x6002C88")]
			[Address(RVA = "0x1A2920", Offset = "0x1A1D20", VA = "0x101A2920")]
			get
			{
				return this._vignetting;
			}
			[Token(Token = "0x6002CEE")]
			[Address(RVA = "0x1A5EB0", Offset = "0x1A52B0", VA = "0x101A5EB0")]
			set
			{
				if (this._vignetting != value)
				{
					this._vignetting = value;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06002D4B RID: 11595 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002C89 RID: 11401 RVA: 0x000F2750 File Offset: 0x000F0950
		[Token(Token = "0x170000A4")]
		public float KBPEFCJELEK
		{
			[Token(Token = "0x6002D4B")]
			[Address(RVA = "0x19ACB0", Offset = "0x19A0B0", VA = "0x1019ACB0")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002C89")]
			[Address(RVA = "0x1A41C0", Offset = "0x1A35C0", VA = "0x101A41C0")]
			set
			{
				this._preset = (HHCOBAPHIBJ)((ulong)999L);
				this._ditherDepth = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06002C8A RID: 11402 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002D31 RID: 11569 RVA: 0x000F4AA8 File Offset: 0x000F2CA8
		[Token(Token = "0x170000FF")]
		public float KIILJBDPBBB
		{
			[Token(Token = "0x6002C8A")]
			[Address(RVA = "0x1A2180", Offset = "0x1A1580", VA = "0x101A2180")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002D31")]
			[Address(RVA = "0x1A38B0", Offset = "0x1A2CB0", VA = "0x101A38B0")]
			set
			{
				float num = Mathf.Max(0f, 0f);
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06002C8B RID: 11403 RVA: 0x000F2788 File Offset: 0x000F0988
		// (set) Token: 0x06002CA4 RID: 11428 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000C8")]
		public LayerMask NDLDMCNOEBH
		{
			[Token(Token = "0x6002C8B")]
			[Address(RVA = "0x1A1F90", Offset = "0x1A1390", VA = "0x101A1F90")]
			get
			{
				return this._bloomCullingMask;
			}
			[Token(Token = "0x6002CA4")]
			[Address(RVA = "0x1A2E30", Offset = "0x1A2230", VA = "0x101A2E30")]
			set
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06002D34 RID: 11572 RVA: 0x000F4AF0 File Offset: 0x000F2CF0
		// (set) Token: 0x06002C8C RID: 11404 RVA: 0x000F279C File Offset: 0x000F099C
		[Token(Token = "0x170000A0")]
		public bool NANJKAHNLHO
		{
			[Token(Token = "0x6002D34")]
			[Address(RVA = "0x1A2100", Offset = "0x1A1500", VA = "0x101A2100")]
			get
			{
				return this._compareMode;
			}
			[Token(Token = "0x6002C8C")]
			[Address(RVA = "0x1A3560", Offset = "0x1A2960", VA = "0x101A3560")]
			set
			{
				if (this._compareMode != value)
				{
					this._compareMode = value;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06002C8D RID: 11405 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002DBC RID: 11708 RVA: 0x000F5EA4 File Offset: 0x000F40A4
		[Token(Token = "0x170000E1")]
		public float CBFJAPIHJKD
		{
			[Token(Token = "0x6002C8D")]
			[Address(RVA = "0x1A1EA0", Offset = "0x1A12A0", VA = "0x101A1EA0")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002DBC")]
			[Address(RVA = "0x1A29B0", Offset = "0x1A1DB0", VA = "0x101A29B0")]
			set
			{
				this._anamorphicFlaresIntensity = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06002D6E RID: 11630 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002C8E RID: 11406 RVA: 0x000F27D0 File Offset: 0x000F09D0
		[Token(Token = "0x170000CC")]
		public float EFBBNBNCEMK
		{
			[Token(Token = "0x6002D6E")]
			[Address(RVA = "0x1A1F30", Offset = "0x1A1330", VA = "0x101A1F30")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002C8E")]
			[Address(RVA = "0x1A2C50", Offset = "0x1A2050", VA = "0x101A2C50")]
			set
			{
				this._bloomBoost0 = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06002C8F RID: 11407 RVA: 0x000F27FC File Offset: 0x000F09FC
		[Token(Token = "0x17000133")]
		public static Beautify BCKIFBDNPEI
		{
			[Token(Token = "0x6002C8F")]
			[Address(RVA = "0x1A2350", Offset = "0x1A1750", VA = "0x101A2350")]
			get
			{
				Beautify dhmocjmgnai = Beautify.DHMOCJMGNAI;
				bool flag;
				if (flag)
				{
					Camera[] allCameras = Camera.allCameras;
					int num = 0;
					int num2 = 0;
					int length = allCameras.Length;
					if (num2 < length)
					{
						if (num >= length)
						{
							throw new IndexOutOfRangeException();
						}
						Beautify dhmocjmgnai2;
						Beautify.DHMOCJMGNAI = dhmocjmgnai2;
						bool flag2;
						if (!flag2)
						{
							num++;
						}
					}
				}
				return Beautify.DHMOCJMGNAI;
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06002C91 RID: 11409 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002DCA RID: 11722 RVA: 0x000F6088 File Offset: 0x000F4288
		[Token(Token = "0x170000CB")]
		public float JNFPHGIPMOL
		{
			[Token(Token = "0x6002C91")]
			[Address(RVA = "0x1A2000", Offset = "0x1A1400", VA = "0x101A2000")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002DCA")]
			[Address(RVA = "0x1A30F0", Offset = "0x1A24F0", VA = "0x101A30F0")]
			set
			{
				this._bloomMaxBrightness = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x06002C92 RID: 11410 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002D69 RID: 11625 RVA: 0x000F5260 File Offset: 0x000F3460
		[Token(Token = "0x17000119")]
		public float AIEKONFDFGM
		{
			[Token(Token = "0x6002C92")]
			[Address(RVA = "0x1A2660", Offset = "0x1A1A60", VA = "0x101A2660")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002D69")]
			[Address(RVA = "0x1A50F0", Offset = "0x1A44F0", VA = "0x101A50F0")]
			set
			{
				this._sunFlaresCoronaRays1Spread = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x06002C93 RID: 11411 RVA: 0x000F2868 File Offset: 0x000F0A68
		[Token(Token = "0x6002C93")]
		[Address(RVA = "0x1A18E0", Offset = "0x1A0CE0", VA = "0x101A18E0")]
		public void UpdateQualitySettings()
		{
			this.isDirty = true;
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06002D73 RID: 11635 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002C94 RID: 11412 RVA: 0x000F28C4 File Offset: 0x000F0AC4
		[Token(Token = "0x170000AA")]
		public float FECDDGOLMHC
		{
			[Token(Token = "0x6002D73")]
			[Address(RVA = "0x1A2620", Offset = "0x1A1A20", VA = "0x101A2620")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002C94")]
			[Address(RVA = "0x1A4FB0", Offset = "0x1A43B0", VA = "0x101A4FB0")]
			set
			{
				this._preset = (HHCOBAPHIBJ)((ulong)999L);
				this._sharpenRelaxation = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06002DC9 RID: 11721 RVA: 0x000F6074 File Offset: 0x000F4274
		// (set) Token: 0x06002C95 RID: 11413 RVA: 0x000F28FC File Offset: 0x000F0AFC
		[Token(Token = "0x170000C7")]
		public bool EHLEGPBPOLK
		{
			[Token(Token = "0x6002DC9")]
			[Address(RVA = "0x1A2090", Offset = "0x1A1490", VA = "0x101A2090")]
			get
			{
				return this._bloom;
			}
			[Token(Token = "0x6002C95")]
			[Address(RVA = "0x1A33F0", Offset = "0x1A27F0", VA = "0x101A33F0")]
			set
			{
				if (this._bloom != value)
				{
					this._bloom = value;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06002D10 RID: 11536 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002C96 RID: 11414 RVA: 0x000F2930 File Offset: 0x000F0B30
		[Token(Token = "0x170000C9")]
		public float KAMDCOCGGJP
		{
			[Token(Token = "0x6002D10")]
			[Address(RVA = "0x1A1FE0", Offset = "0x1A13E0", VA = "0x101A1FE0")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002C96")]
			[Address(RVA = "0x1A2FA0", Offset = "0x1A23A0", VA = "0x101A2FA0")]
			set
			{
				float num = Mathf.Max(0f, 0f);
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06002D47 RID: 11591 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002C97 RID: 11415 RVA: 0x000F2964 File Offset: 0x000F0B64
		[Token(Token = "0x170000AC")]
		public float LJDMMBKOJKD
		{
			[Token(Token = "0x6002D47")]
			[Address(RVA = "0x1A2610", Offset = "0x1A1A10", VA = "0x101A2610")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002C97")]
			[Address(RVA = "0x1A4F60", Offset = "0x1A4360", VA = "0x101A4F60")]
			set
			{
				this._sharpenMotionSensibility = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x06002C98 RID: 11416 RVA: 0x000F2990 File Offset: 0x000F0B90
		[Token(Token = "0x6002C98")]
		[Address(RVA = "0x19FE20", Offset = "0x19F220", VA = "0x1019FE20")]
		private void Reset()
		{
		}

		// Token: 0x06002C99 RID: 11417 RVA: 0x000F29A0 File Offset: 0x000F0BA0
		[Token(Token = "0x6002C99")]
		[Address(RVA = "0x19FE30", Offset = "0x19F230", VA = "0x1019FE30")]
		public void UpdateMaterialPropertiesNow()
		{
			/*
An exception occurred when decompiling this method (06002C99)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void BeautifyEffect.Beautify::UpdateMaterialPropertiesNow()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	IL_898:; 	stloc:class [mscorlib]System.Collections.Generic.List`1<string>(var_169_89E, ldfld:class [mscorlib]System.Collections.Generic.List`1<string>(Beautify::PFBPIDBJBPP, ldloc:Beautify(this))); 	stloc:Material(var_171_8AA, ldfld:Material(Beautify::bMat, ldloc:Beautify(this))); 	stloc:Material(var_173_8B6, ldfld:Material(Beautify::bMat, ldloc:Beautify(this))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06002C9A RID: 11418 RVA: 0x000F3264 File Offset: 0x000F1464
		// (set) Token: 0x06002D22 RID: 11554 RVA: 0x000F483C File Offset: 0x000F2A3C
		[Token(Token = "0x170000B8")]
		public bool JMHOCHIPNGB
		{
			[Token(Token = "0x6002C9A")]
			[Address(RVA = "0x1A2340", Offset = "0x1A1740", VA = "0x101A2340")]
			get
			{
				return this._frame;
			}
			[Token(Token = "0x6002D22")]
			[Address(RVA = "0x1A45F0", Offset = "0x1A39F0", VA = "0x101A45F0")]
			set
			{
				if (this._frame != value)
				{
					this._frame = value;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x06002CBE RID: 11454 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002C9B RID: 11419 RVA: 0x000F3278 File Offset: 0x000F1478
		[Token(Token = "0x17000114")]
		public float MLEHOHMJHFP
		{
			[Token(Token = "0x6002CBE")]
			[Address(RVA = "0x1A27F0", Offset = "0x1A1BF0", VA = "0x101A27F0")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002C9B")]
			[Address(RVA = "0x1A58E0", Offset = "0x1A4CE0", VA = "0x101A58E0")]
			set
			{
				this._sunFlaresSunDiskSize = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06002D4F RID: 11599 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002C9C RID: 11420 RVA: 0x000F32A4 File Offset: 0x000F14A4
		[Token(Token = "0x170000E5")]
		public float ELENOADLAMN
		{
			[Token(Token = "0x6002D4F")]
			[Address(RVA = "0x199E70", Offset = "0x199270", VA = "0x10199E70")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002C9C")]
			[Address(RVA = "0x1A2A40", Offset = "0x1A1E40", VA = "0x101A2A40")]
			set
			{
				this._anamorphicFlaresSpread = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06002DB2 RID: 11698 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002C9D RID: 11421 RVA: 0x000F32D0 File Offset: 0x000F14D0
		[Token(Token = "0x1700011E")]
		public float GBBACBGHIEK
		{
			[Token(Token = "0x6002DB2")]
			[Address(RVA = "0x1A2670", Offset = "0x1A1A70", VA = "0x101A2670")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002C9D")]
			[Address(RVA = "0x1A5180", Offset = "0x1A4580", VA = "0x101A5180")]
			set
			{
				this._sunFlaresCoronaRays2AngleOffset = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x06002C9F RID: 11423 RVA: 0x000F32FC File Offset: 0x000F14FC
		// (set) Token: 0x06002D08 RID: 11528 RVA: 0x000F4318 File Offset: 0x000F2518
		[Token(Token = "0x170000FB")]
		public bool DOKMLFJNAAB
		{
			[Token(Token = "0x6002C9F")]
			[Address(RVA = "0x1A2240", Offset = "0x1A1640", VA = "0x101A2240")]
			get
			{
				return this._depthOfFieldForegroundBlur;
			}
			[Token(Token = "0x6002D08")]
			[Address(RVA = "0x1A3E60", Offset = "0x1A3260", VA = "0x101A3E60")]
			set
			{
				if (this._depthOfFieldForegroundBlur != value)
				{
					this._depthOfFieldForegroundBlur = value;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x06002CA0 RID: 11424 RVA: 0x000F3310 File Offset: 0x000F1510
		// (set) Token: 0x06002DB0 RID: 11696 RVA: 0x000F5D08 File Offset: 0x000F3F08
		[Token(Token = "0x17000112")]
		public int GJPBPDAOAMB
		{
			[Token(Token = "0x6002CA0")]
			[Address(RVA = "0x1A26B0", Offset = "0x1A1AB0", VA = "0x101A26B0")]
			get
			{
				return this._sunFlaresDownsampling;
			}
			[Token(Token = "0x6002DB0")]
			[Address(RVA = "0x1A52B0", Offset = "0x1A46B0", VA = "0x101A52B0")]
			set
			{
				if (this._sunFlaresDownsampling != value)
				{
					int sunFlaresDownsampling = Mathf.Max(value, 1);
					this._sunFlaresDownsampling = sunFlaresDownsampling;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06002CA1 RID: 11425 RVA: 0x000F3324 File Offset: 0x000F1524
		// (set) Token: 0x06002D23 RID: 11555 RVA: 0x000F4870 File Offset: 0x000F2A70
		[Token(Token = "0x170000BD")]
		public Texture2D CILACACEJBD
		{
			[Token(Token = "0x6002CA1")]
			[Address(RVA = "0x1A24C0", Offset = "0x1A18C0", VA = "0x101A24C0")]
			get
			{
				return this._lutTexture;
			}
			[Token(Token = "0x6002D23")]
			[Address(RVA = "0x1A47B0", Offset = "0x1A3BB0", VA = "0x101A47B0")]
			set
			{
				if (this._lutTexture != value)
				{
					this._lutTexture = value;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x06002CA2 RID: 11426 RVA: 0x000F3338 File Offset: 0x000F1538
		[Token(Token = "0x6002CA2")]
		[Address(RVA = "0x19B1C0", Offset = "0x19A5C0", VA = "0x1019B1C0")]
		private void HDBNNOEIDCI(float FMKAFGDIKIJ)
		{
			Material material = this.bMat;
			float sharpenRelaxation = this._sharpenRelaxation;
			float sharpenClamp = this._sharpenClamp;
			float sharpenDepthThreshold = this._sharpenDepthThreshold;
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06002D55 RID: 11605 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002CA3 RID: 11427 RVA: 0x000F3370 File Offset: 0x000F1570
		[Token(Token = "0x1700012C")]
		public float JPHGKDJCNIA
		{
			[Token(Token = "0x6002D55")]
			[Address(RVA = "0x1A2780", Offset = "0x1A1B80", VA = "0x101A2780")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002CA3")]
			[Address(RVA = "0x1A56B0", Offset = "0x1A4AB0", VA = "0x101A56B0")]
			set
			{
				this._sunFlaresHaloAmplitude = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06002D7B RID: 11643 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002CA5 RID: 11429 RVA: 0x000F339C File Offset: 0x000F159C
		[Token(Token = "0x170000B9")]
		public Color BFMJPMEINCK
		{
			[Token(Token = "0x6002D7B")]
			[Address(RVA = "0x1A2310", Offset = "0x1A1710", VA = "0x101A2310")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002CA5")]
			[Address(RVA = "0x1A44F0", Offset = "0x1A38F0", VA = "0x101A44F0")]
			set
			{
				bool flag;
				if (flag)
				{
					this._frameColor = value;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06002D07 RID: 11527 RVA: 0x000F4304 File Offset: 0x000F2504
		// (set) Token: 0x06002CA6 RID: 11430 RVA: 0x000F33CC File Offset: 0x000F15CC
		[Token(Token = "0x170000BB")]
		public bool NCNDJAPKHHO
		{
			[Token(Token = "0x6002D07")]
			[Address(RVA = "0x1A24D0", Offset = "0x1A18D0", VA = "0x101A24D0")]
			get
			{
				return this._lut;
			}
			[Token(Token = "0x6002CA6")]
			[Address(RVA = "0x1A4840", Offset = "0x1A3C40", VA = "0x101A4840")]
			set
			{
				if (this._lut != value)
				{
					this._lut = value;
					if (value)
					{
						this._nightVision = false;
						this._thermalVision = false;
					}
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06002CF8 RID: 11512 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002CA7 RID: 11431 RVA: 0x000F3414 File Offset: 0x000F1614
		[Token(Token = "0x170000A9")]
		public Color DGJODOMGBLF
		{
			[Token(Token = "0x6002CF8")]
			[Address(RVA = "0x1A2880", Offset = "0x1A1C80", VA = "0x101A2880")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002CA7")]
			[Address(RVA = "0x1A5BD0", Offset = "0x1A4FD0", VA = "0x101A5BD0")]
			set
			{
				bool flag;
				if (flag)
				{
					this._tintColor = value;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x06002CA8 RID: 11432 RVA: 0x000F3444 File Offset: 0x000F1644
		[Token(Token = "0x6002CA8")]
		[Address(RVA = "0x199E30", Offset = "0x199230", VA = "0x10199E30")]
		public void BGLGCJCGJCO(bool JEHJNPJOLCO)
		{
			if (this._eyeAdaptation != JEHJNPJOLCO)
			{
				this._eyeAdaptation = JEHJNPJOLCO;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06002D14 RID: 11540 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002CA9 RID: 11433 RVA: 0x000F3478 File Offset: 0x000F1678
		[Token(Token = "0x170000CA")]
		public float LKDNKGLDFHG
		{
			[Token(Token = "0x6002D14")]
			[Address(RVA = "0x1A1FD0", Offset = "0x1A13D0", VA = "0x101A1FD0")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002CA9")]
			[Address(RVA = "0x1A2F10", Offset = "0x1A2310", VA = "0x101A2F10")]
			set
			{
				this._bloomIntensity = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06002CB1 RID: 11441 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002CAA RID: 11434 RVA: 0x000F34A4 File Offset: 0x000F16A4
		[Token(Token = "0x1700012B")]
		public float PIFNHHNMJAI
		{
			[Token(Token = "0x6002CB1")]
			[Address(RVA = "0x1A27A0", Offset = "0x1A1BA0", VA = "0x101A27A0")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002CAA")]
			[Address(RVA = "0x1A5750", Offset = "0x1A4B50", VA = "0x101A5750")]
			set
			{
				this._sunFlaresHaloOffset = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06002D0E RID: 11534 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002CAB RID: 11435 RVA: 0x000F34D0 File Offset: 0x000F16D0
		[Token(Token = "0x1700011D")]
		public float DJBCGGEKMGN
		{
			[Token(Token = "0x6002D0E")]
			[Address(RVA = "0x1A2690", Offset = "0x1A1A90", VA = "0x101A2690")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002CAB")]
			[Address(RVA = "0x1A5220", Offset = "0x1A4620", VA = "0x101A5220")]
			set
			{
				this._sunFlaresCoronaRays2Spread = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06002CAC RID: 11436 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002D9E RID: 11678 RVA: 0x000F5914 File Offset: 0x000F3B14
		[Token(Token = "0x170000D8")]
		public float OJMNJCLEBIH
		{
			[Token(Token = "0x6002CAC")]
			[Address(RVA = "0x1A2040", Offset = "0x1A1440", VA = "0x101A2040")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002D9E")]
			[Address(RVA = "0x1A3260", Offset = "0x1A2660", VA = "0x101A3260")]
			set
			{
				this._bloomWeight1 = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x06002CD9 RID: 11481 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002CAD RID: 11437 RVA: 0x000F34FC File Offset: 0x000F16FC
		[Token(Token = "0x170000DF")]
		public float EMHEBLJFFMC
		{
			[Token(Token = "0x6002CD9")]
			[Address(RVA = "0x1A1FF0", Offset = "0x1A13F0", VA = "0x101A1FF0")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002CAD")]
			[Address(RVA = "0x1A3040", Offset = "0x1A2440", VA = "0x101A3040")]
			set
			{
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06002D42 RID: 11586 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002CAE RID: 11438 RVA: 0x000F3520 File Offset: 0x000F1720
		[Token(Token = "0x17000124")]
		public float ANJMACCPBLN
		{
			[Token(Token = "0x6002D42")]
			[Address(RVA = "0x1A26F0", Offset = "0x1A1AF0", VA = "0x101A26F0")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002CAE")]
			[Address(RVA = "0x1A5430", Offset = "0x1A4830", VA = "0x101A5430")]
			set
			{
				this._sunFlaresGhosts2Brightness = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06002D26 RID: 11558 RVA: 0x000F4924 File Offset: 0x000F2B24
		// (set) Token: 0x06002CAF RID: 11439 RVA: 0x000F354C File Offset: 0x000F174C
		[Token(Token = "0x170000F7")]
		public int ECPBKECFKCE
		{
			[Token(Token = "0x6002D26")]
			[Address(RVA = "0x1A21C0", Offset = "0x1A15C0", VA = "0x101A21C0")]
			get
			{
				return this._depthOfFieldDownsampling;
			}
			[Token(Token = "0x6002CAF")]
			[Address(RVA = "0x1A3A70", Offset = "0x1A2E70", VA = "0x101A3A70")]
			set
			{
				if (this._depthOfFieldDownsampling != value)
				{
					int depthOfFieldDownsampling = Mathf.Max(value, 1);
					this._depthOfFieldDownsampling = depthOfFieldDownsampling;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06002CB0 RID: 11440 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002CE6 RID: 11494 RVA: 0x000F3B04 File Offset: 0x000F1D04
		[Token(Token = "0x170000A7")]
		public float FMKAFGDIKIJ
		{
			[Token(Token = "0x6002CB0")]
			[Address(RVA = "0x1A2630", Offset = "0x1A1A30", VA = "0x101A2630")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002CE6")]
			[Address(RVA = "0x1A5000", Offset = "0x1A4400", VA = "0x101A5000")]
			set
			{
				this._preset = (HHCOBAPHIBJ)((ulong)999L);
				this._sharpen = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06002CB2 RID: 11442 RVA: 0x000F3588 File Offset: 0x000F1788
		// (set) Token: 0x06002D2D RID: 11565 RVA: 0x000F49F0 File Offset: 0x000F2BF0
		[Token(Token = "0x170000C2")]
		public bool DNILPEBFNFG
		{
			[Token(Token = "0x6002CB2")]
			[Address(RVA = "0x1A2870", Offset = "0x1A1C70", VA = "0x101A2870")]
			get
			{
				return this._thermalVision;
			}
			[Token(Token = "0x6002D2D")]
			[Address(RVA = "0x1A5B10", Offset = "0x1A4F10", VA = "0x101A5B10")]
			set
			{
				if (this._thermalVision != value)
				{
					this._thermalVision = value;
					if (!value)
					{
						this._vignetting = value;
					}
					this._nightVision = false;
					this._lut = false;
					int num = 0;
					this._vignetting = true;
					this._vignettingFade = 0f;
					int vignettingColor = num;
					this._vignettingCircularShape = true;
					this._vignettingColor = vignettingColor;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06002D83 RID: 11651 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002CB3 RID: 11443 RVA: 0x000F359C File Offset: 0x000F179C
		[Token(Token = "0x17000130")]
		public float BKFGFOJKCEP
		{
			[Token(Token = "0x6002D83")]
			[Address(RVA = "0x1A20A0", Offset = "0x1A14A0", VA = "0x101A20A0")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002CB3")]
			[Address(RVA = "0x1A3430", Offset = "0x1A2830", VA = "0x101A3430")]
			set
			{
				this._blurIntensity = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x06002CB4 RID: 11444 RVA: 0x000F35C8 File Offset: 0x000F17C8
		// (set) Token: 0x06002D72 RID: 11634 RVA: 0x000F5360 File Offset: 0x000F3560
		[Token(Token = "0x17000103")]
		public bool ALOKFMKDFEA
		{
			[Token(Token = "0x6002CB4")]
			[Address(RVA = "0x1A2300", Offset = "0x1A1700", VA = "0x101A2300")]
			get
			{
				return this._eyeAdaptation;
			}
			[Token(Token = "0x6002D72")]
			[Address(RVA = "0x199E30", Offset = "0x199230", VA = "0x10199E30")]
			set
			{
				if (this._eyeAdaptation != value)
				{
					this._eyeAdaptation = value;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06002CB5 RID: 11445 RVA: 0x000F35DC File Offset: 0x000F17DC
		// (set) Token: 0x06002D64 RID: 11620 RVA: 0x000F51B8 File Offset: 0x000F33B8
		[Token(Token = "0x170000EA")]
		public bool ODBMMJDHKGC
		{
			[Token(Token = "0x6002CB5")]
			[Address(RVA = "0x1A22A0", Offset = "0x1A16A0", VA = "0x101A22A0")]
			get
			{
				return this._depthOfFieldTransparencySupport;
			}
			[Token(Token = "0x6002D64")]
			[Address(RVA = "0x1A4140", Offset = "0x1A3540", VA = "0x101A4140")]
			set
			{
				if (this._depthOfFieldTransparencySupport != value)
				{
					this._depthOfFieldTransparencySupport = value;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x06002CB6 RID: 11446 RVA: 0x000F35F0 File Offset: 0x000F17F0
		[Token(Token = "0x6002CB6")]
		[Address(RVA = "0x19ACC0", Offset = "0x19A0C0", VA = "0x1019ACC0")]
		public void GFIOOHJBBJN(bool JEHJNPJOLCO)
		{
			if (this._lensDirt != JEHJNPJOLCO)
			{
				this._lensDirt = JEHJNPJOLCO;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06002CB7 RID: 11447 RVA: 0x000F3624 File Offset: 0x000F1824
		// (set) Token: 0x06002D3F RID: 11583 RVA: 0x000F4D54 File Offset: 0x000F2F54
		[Token(Token = "0x170000FC")]
		public bool OPLPPDMPOMM
		{
			[Token(Token = "0x6002CB7")]
			[Address(RVA = "0x1A2230", Offset = "0x1A1630", VA = "0x101A2230")]
			get
			{
				return this._depthOfFieldForegroundBlurHQ;
			}
			[Token(Token = "0x6002D3F")]
			[Address(RVA = "0x1A3E20", Offset = "0x1A3220", VA = "0x101A3E20")]
			set
			{
				if (this._depthOfFieldForegroundBlurHQ != value)
				{
					this._depthOfFieldForegroundBlurHQ = value;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06002CB8 RID: 11448 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002CD7 RID: 11479 RVA: 0x000F39BC File Offset: 0x000F1BBC
		[Token(Token = "0x170000C5")]
		public float OAJAJMGIDFD
		{
			[Token(Token = "0x6002CB8")]
			[Address(RVA = "0x1A2470", Offset = "0x1A1870", VA = "0x101A2470")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002CD7")]
			[Address(RVA = "0x1A4630", Offset = "0x1A3A30", VA = "0x101A4630")]
			set
			{
				this._lensDirtIntensity = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06002CB9 RID: 11449 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002CE0 RID: 11488 RVA: 0x000F3A60 File Offset: 0x000F1C60
		[Token(Token = "0x170000FD")]
		public float EDFGEAFMLIG
		{
			[Token(Token = "0x6002CB9")]
			[Address(RVA = "0x1A2250", Offset = "0x1A1650", VA = "0x101A2250")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002CE0")]
			[Address(RVA = "0x1A3EA0", Offset = "0x1A32A0", VA = "0x101A3EA0")]
			set
			{
				this._depthOfFieldForegroundDistance = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x06002CBA RID: 11450 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002CBA")]
		[Address(RVA = "0x19ACB0", Offset = "0x19A0B0", VA = "0x1019ACB0")]
		public float FEOECABJEGB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x06002DB7 RID: 11703 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002CBB RID: 11451 RVA: 0x000F3638 File Offset: 0x000F1838
		[Token(Token = "0x170000F6")]
		public float NAIPHFFMIHH
		{
			[Token(Token = "0x6002DB7")]
			[Address(RVA = "0x1A2220", Offset = "0x1A1620", VA = "0x101A2220")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002CBB")]
			[Address(RVA = "0x1A3D70", Offset = "0x1A3170", VA = "0x101A3D70")]
			set
			{
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06002CBC RID: 11452 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002DB3 RID: 11699 RVA: 0x000F5D44 File Offset: 0x000F3F44
		[Token(Token = "0x170000C1")]
		public Color JLGJICAKDKN
		{
			[Token(Token = "0x6002CBC")]
			[Address(RVA = "0x1A2510", Offset = "0x1A1910", VA = "0x101A2510")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002DB3")]
			[Address(RVA = "0x1A49C0", Offset = "0x1A3DC0", VA = "0x101A49C0")]
			set
			{
				bool flag;
				if (flag)
				{
					this._outlineColor = value;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06002CBD RID: 11453 RVA: 0x000F365C File Offset: 0x000F185C
		// (set) Token: 0x06002CF2 RID: 11506 RVA: 0x000F4104 File Offset: 0x000F2304
		[Token(Token = "0x170000DD")]
		public bool AGCLJDHPHJL
		{
			[Token(Token = "0x6002CBD")]
			[Address(RVA = "0x1A1F20", Offset = "0x1A1320", VA = "0x101A1F20")]
			get
			{
				return this._bloomBlur;
			}
			[Token(Token = "0x6002CF2")]
			[Address(RVA = "0x1A2C10", Offset = "0x1A2010", VA = "0x101A2C10")]
			set
			{
				if (this._bloomBlur != value)
				{
					this._bloomBlur = value;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06002CBF RID: 11455 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002D81 RID: 11649 RVA: 0x000F548C File Offset: 0x000F368C
		[Token(Token = "0x170000DE")]
		public float ODALNDNOHOP
		{
			[Token(Token = "0x6002CBF")]
			[Address(RVA = "0x1A1FC0", Offset = "0x1A13C0", VA = "0x101A1FC0")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002D81")]
			[Address(RVA = "0x19C140", Offset = "0x19B540", VA = "0x1019C140")]
			set
			{
				this._bloomDepthAtten = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x06002D05 RID: 11525 RVA: 0x000F42F0 File Offset: 0x000F24F0
		// (set) Token: 0x06002CC0 RID: 11456 RVA: 0x000F3670 File Offset: 0x000F1870
		[Token(Token = "0x170000E8")]
		public bool PNGOOKAJBPJ
		{
			[Token(Token = "0x6002D05")]
			[Address(RVA = "0x1A1E90", Offset = "0x1A1290", VA = "0x101A1E90")]
			get
			{
				return this._anamorphicFlaresBlur;
			}
			[Token(Token = "0x6002CC0")]
			[Address(RVA = "0x1A2970", Offset = "0x1A1D70", VA = "0x101A2970")]
			set
			{
				if (this._anamorphicFlaresBlur != value)
				{
					this._anamorphicFlaresBlur = value;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06002CC1 RID: 11457 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002D92 RID: 11666 RVA: 0x000F5748 File Offset: 0x000F3948
		[Token(Token = "0x170000A1")]
		public float IAIPMKKDPFA
		{
			[Token(Token = "0x6002CC1")]
			[Address(RVA = "0x1A20E0", Offset = "0x1A14E0", VA = "0x101A20E0")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002D92")]
			[Address(RVA = "0x1A3510", Offset = "0x1A2910", VA = "0x101A3510")]
			set
			{
				this._compareLineAngle = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x06002CF3 RID: 11507 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002CC2 RID: 11458 RVA: 0x000F36A4 File Offset: 0x000F18A4
		[Token(Token = "0x17000100")]
		public float INPHKOIDIHL
		{
			[Token(Token = "0x6002CF3")]
			[Address(RVA = "0x1A2170", Offset = "0x1A1570", VA = "0x101A2170")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002CC2")]
			[Address(RVA = "0x1A3810", Offset = "0x1A2C10", VA = "0x101A3810")]
			set
			{
				float num = Mathf.Max(0f, 0f);
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06002D44 RID: 11588 RVA: 0x000F4E00 File Offset: 0x000F3000
		// (set) Token: 0x06002CC3 RID: 11459 RVA: 0x000F36D8 File Offset: 0x000F18D8
		[Token(Token = "0x1700012E")]
		public bool EAGJHFDDFCC
		{
			[Token(Token = "0x6002D44")]
			[Address(RVA = "0x1A27D0", Offset = "0x1A1BD0", VA = "0x101A27D0")]
			get
			{
				return this._sunFlaresRotationDeadZone;
			}
			[Token(Token = "0x6002CC3")]
			[Address(RVA = "0x1A5850", Offset = "0x1A4C50", VA = "0x101A5850")]
			set
			{
				if (this._sunFlaresRotationDeadZone != value)
				{
					this._sunFlaresRotationDeadZone = value;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06002CC4 RID: 11460 RVA: 0x000F370C File Offset: 0x000F190C
		// (set) Token: 0x06002DC5 RID: 11717 RVA: 0x000F6000 File Offset: 0x000F4200
		[Token(Token = "0x170000ED")]
		public bool LDLJBAHMOMA
		{
			[Token(Token = "0x6002CC4")]
			[Address(RVA = "0x1A2160", Offset = "0x1A1560", VA = "0x101A2160")]
			get
			{
				return this._depthOfFieldAutofocus;
			}
			[Token(Token = "0x6002DC5")]
			[Address(RVA = "0x1A37D0", Offset = "0x1A2BD0", VA = "0x101A37D0")]
			set
			{
				if (this._depthOfFieldAutofocus != value)
				{
					this._depthOfFieldAutofocus = value;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06002D17 RID: 11543 RVA: 0x000F46E0 File Offset: 0x000F28E0
		// (set) Token: 0x06002CC5 RID: 11461 RVA: 0x000F3720 File Offset: 0x000F1920
		[Token(Token = "0x170000EB")]
		public Transform JAFFECDGHHB
		{
			[Token(Token = "0x6002D17")]
			[Address(RVA = "0x1A2280", Offset = "0x1A1680", VA = "0x101A2280")]
			get
			{
				return this._depthOfFieldTargetFocus;
			}
			[Token(Token = "0x6002CC5")]
			[Address(RVA = "0x1A4010", Offset = "0x1A3410", VA = "0x101A4010")]
			set
			{
				if (this._depthOfFieldTargetFocus != value)
				{
					this._depthOfFieldTargetFocus = value;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x06002D6A RID: 11626 RVA: 0x000F528C File Offset: 0x000F348C
		// (set) Token: 0x06002CC6 RID: 11462 RVA: 0x000F375C File Offset: 0x000F195C
		[Token(Token = "0x17000108")]
		public bool ALNHJLOPFEA
		{
			[Token(Token = "0x6002D6A")]
			[Address(RVA = "0x1A25A0", Offset = "0x1A19A0", VA = "0x101A25A0")]
			get
			{
				return this._purkinje;
			}
			[Token(Token = "0x6002CC6")]
			[Address(RVA = "0x1A4D00", Offset = "0x1A4100", VA = "0x101A4D00")]
			set
			{
				if (this._purkinje != value)
				{
					this._purkinje = value;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06002D15 RID: 11541 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002CC7 RID: 11463 RVA: 0x000F3790 File Offset: 0x000F1990
		[Token(Token = "0x170000CD")]
		public float JNNNICOKNEF
		{
			[Token(Token = "0x6002D15")]
			[Address(RVA = "0x1A1F40", Offset = "0x1A1340", VA = "0x101A1F40")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002CC7")]
			[Address(RVA = "0x1A2CA0", Offset = "0x1A20A0", VA = "0x101A2CA0")]
			set
			{
				this._bloomBoost1 = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x06002D63 RID: 11619 RVA: 0x000F51A4 File Offset: 0x000F33A4
		// (set) Token: 0x06002CC9 RID: 11465 RVA: 0x000F37F4 File Offset: 0x000F19F4
		[Token(Token = "0x1700010D")]
		public Transform PNPDBOKCNLN
		{
			[Token(Token = "0x6002D63")]
			[Address(RVA = "0x1A2860", Offset = "0x1A1C60", VA = "0x101A2860")]
			get
			{
				return this._sun;
			}
			[Token(Token = "0x6002CC9")]
			[Address(RVA = "0x1A5A80", Offset = "0x1A4E80", VA = "0x101A5A80")]
			set
			{
				if (this._sun != value)
				{
					this._sun = value;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x06002CCA RID: 11466 RVA: 0x000F3830 File Offset: 0x000F1A30
		[Token(Token = "0x6002CCA")]
		[Address(RVA = "0x19B7F0", Offset = "0x19ABF0", VA = "0x1019B7F0")]
		private void JMIJBKLLBEF()
		{
			float bloomThreshold = this._bloomThreshold;
			ColorSpace activeColorSpace = QualitySettings.activeColorSpace;
			if (activeColorSpace == ColorSpace.Linear)
			{
			}
			Material material = this.bMat;
			float bloomIntensity = this._bloomIntensity;
			if (this._anamorphicFlares)
			{
			}
			int value__ = 0;
			activeColorSpace.value__ = value__;
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06002D35 RID: 11573 RVA: 0x000F4B04 File Offset: 0x000F2D04
		// (set) Token: 0x06002CCC RID: 11468 RVA: 0x000F387C File Offset: 0x000F1A7C
		[Token(Token = "0x170000E6")]
		public bool GODNAPCDNGM
		{
			[Token(Token = "0x6002D35")]
			[Address(RVA = "0x1A1EF0", Offset = "0x1A12F0", VA = "0x101A1EF0")]
			get
			{
				return this._anamorphicFlaresVertical;
			}
			[Token(Token = "0x6002CCC")]
			[Address(RVA = "0x1A2B90", Offset = "0x1A1F90", VA = "0x101A2B90")]
			set
			{
				if (this._anamorphicFlaresVertical != value)
				{
					this._anamorphicFlaresVertical = value;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x06002CCD RID: 11469 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002D9F RID: 11679 RVA: 0x000F5940 File Offset: 0x000F3B40
		[Token(Token = "0x170000F5")]
		public float ONFOJNPJAJO
		{
			[Token(Token = "0x6002CCD")]
			[Address(RVA = "0x1A21B0", Offset = "0x1A15B0", VA = "0x101A21B0")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002D9F")]
			[Address(RVA = "0x1A39D0", Offset = "0x1A2DD0", VA = "0x101A39D0")]
			set
			{
				float num = Mathf.Max(0f, 0f);
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06002CCE RID: 11470 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002D84 RID: 11652 RVA: 0x000F54B8 File Offset: 0x000F36B8
		[Token(Token = "0x1700011F")]
		public float MNHHKIMAPAI
		{
			[Token(Token = "0x6002CCE")]
			[Address(RVA = "0x1A26E0", Offset = "0x1A1AE0", VA = "0x101A26E0")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002D84")]
			[Address(RVA = "0x1A53E0", Offset = "0x1A47E0", VA = "0x101A53E0")]
			set
			{
				this._sunFlaresGhosts1Size = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06002D8B RID: 11659 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002CCF RID: 11471 RVA: 0x000F38B0 File Offset: 0x000F1AB0
		[Token(Token = "0x170000F4")]
		public float ANNNCGBLPDC
		{
			[Token(Token = "0x6002D8B")]
			[Address(RVA = "0x1A21D0", Offset = "0x1A15D0", VA = "0x101A21D0")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002CCF")]
			[Address(RVA = "0x1A3B00", Offset = "0x1A2F00", VA = "0x101A3B00")]
			set
			{
				float num = Mathf.Clamp01(0f);
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06002CD0 RID: 11472 RVA: 0x000F38E0 File Offset: 0x000F1AE0
		// (set) Token: 0x06002D46 RID: 11590 RVA: 0x000F4E28 File Offset: 0x000F3028
		[Token(Token = "0x170000B4")]
		public bool IELJFMNKKCP
		{
			[Token(Token = "0x6002CD0")]
			[Address(RVA = "0x1A28D0", Offset = "0x1A1CD0", VA = "0x101A28D0")]
			get
			{
				return this._vignettingCircularShape;
			}
			[Token(Token = "0x6002D46")]
			[Address(RVA = "0x1A5D30", Offset = "0x1A5130", VA = "0x101A5D30")]
			set
			{
				if (this._vignettingCircularShape != value)
				{
					this._vignettingCircularShape = value;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x06002CD2 RID: 11474 RVA: 0x000F38F4 File Offset: 0x000F1AF4
		// (set) Token: 0x06002D19 RID: 11545 RVA: 0x000F46F4 File Offset: 0x000F28F4
		[Token(Token = "0x1700010C")]
		public bool MIMKFPDLCDI
		{
			[Token(Token = "0x6002CD2")]
			[Address(RVA = "0x1A2850", Offset = "0x1A1C50", VA = "0x101A2850")]
			get
			{
				return this._sunFlares;
			}
			[Token(Token = "0x6002D19")]
			[Address(RVA = "0x1A5A40", Offset = "0x1A4E40", VA = "0x101A5A40")]
			set
			{
				if (this._sunFlares != value)
				{
					this._sunFlares = value;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x06002CD3 RID: 11475 RVA: 0x000F3908 File Offset: 0x000F1B08
		// (set) Token: 0x06002DCB RID: 11723 RVA: 0x000F60B4 File Offset: 0x000F42B4
		[Token(Token = "0x17000102")]
		public FilterMode GBFFPEPNFJK
		{
			[Token(Token = "0x6002CD3")]
			[Address(RVA = "0x1A2200", Offset = "0x1A1600", VA = "0x101A2200")]
			get
			{
				return this._depthOfFieldFilterMode;
			}
			[Token(Token = "0x6002DCB")]
			[Address(RVA = "0x1A3CA0", Offset = "0x1A30A0", VA = "0x101A3CA0")]
			set
			{
				if (this._depthOfFieldFilterMode != value)
				{
					this._depthOfFieldFilterMode = value;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x06002CD4 RID: 11476 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002DA4 RID: 11684 RVA: 0x000F59CC File Offset: 0x000F3BCC
		[Token(Token = "0x170000FA")]
		public float LEPPEFBCFHP
		{
			[Token(Token = "0x6002CD4")]
			[Address(RVA = "0x1A2120", Offset = "0x1A1520", VA = "0x101A2120")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002DA4")]
			[Address(RVA = "0x1A3640", Offset = "0x1A2A40", VA = "0x101A3640")]
			set
			{
				this._depthOfFieldAperture = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06002CEA RID: 11498 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002CD5 RID: 11477 RVA: 0x000F391C File Offset: 0x000F1B1C
		[Token(Token = "0x17000120")]
		public float GFDAMMMMKLA
		{
			[Token(Token = "0x6002CEA")]
			[Address(RVA = "0x1A26D0", Offset = "0x1A1AD0", VA = "0x101A26D0")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002CD5")]
			[Address(RVA = "0x1A5390", Offset = "0x1A4790", VA = "0x101A5390")]
			set
			{
				this._sunFlaresGhosts1Offset = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x06002CD6 RID: 11478 RVA: 0x000F3948 File Offset: 0x000F1B48
		[Token(Token = "0x6002CD6")]
		[Address(RVA = "0x19AEF0", Offset = "0x19A2F0", VA = "0x1019AEF0")]
		public Texture2D GenerateSepiaLUT()
		{
			Texture2D texture2D = new Texture2D(1024, 32, (TextureFormat)((ulong)5L), false, true);
			Color[] array = new Color[32768];
			int num = 0;
			num++;
			int num2 = 0;
			int x = num2;
			Vector3 vector;
			vector.x = (float)x;
			throw new IndexOutOfRangeException();
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06002CD8 RID: 11480 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002D29 RID: 11561 RVA: 0x000F4964 File Offset: 0x000F2B64
		[Token(Token = "0x170000BF")]
		public Color KMAEPKAGKGB
		{
			[Token(Token = "0x6002CD8")]
			[Address(RVA = "0x1A24E0", Offset = "0x1A18E0", VA = "0x101A24E0")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002D29")]
			[Address(RVA = "0x1A4890", Offset = "0x1A3C90", VA = "0x101A4890")]
			set
			{
				bool flag;
				if (flag)
				{
					this._nightVisionColor = value;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06002CDA RID: 11482 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002D7A RID: 11642 RVA: 0x000F5408 File Offset: 0x000F3608
		[Token(Token = "0x17000105")]
		public float EKFBMPOGMFN
		{
			[Token(Token = "0x6002CDA")]
			[Address(RVA = "0x1A22C0", Offset = "0x1A16C0", VA = "0x101A22C0")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002D7A")]
			[Address(RVA = "0x1A4260", Offset = "0x1A3660", VA = "0x101A4260")]
			set
			{
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06002DBE RID: 11710 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002CDB RID: 11483 RVA: 0x000F39E8 File Offset: 0x000F1BE8
		[Token(Token = "0x17000116")]
		public float NOFHIDELGOK
		{
			[Token(Token = "0x6002DBE")]
			[Address(RVA = "0x1A2820", Offset = "0x1A1C20", VA = "0x101A2820")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002CDB")]
			[Address(RVA = "0x19B2B0", Offset = "0x19A6B0", VA = "0x1019B2B0")]
			set
			{
				this._sunFlaresSunRayDiffractionThreshold = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06002CDC RID: 11484 RVA: 0x000F3A14 File Offset: 0x000F1C14
		// (set) Token: 0x06002DB8 RID: 11704 RVA: 0x000F5DF4 File Offset: 0x000F3FF4
		[Token(Token = "0x170000B7")]
		public Texture2D CNACJJDOLAJ
		{
			[Token(Token = "0x6002CDC")]
			[Address(RVA = "0x1A2910", Offset = "0x1A1D10", VA = "0x101A2910")]
			get
			{
				return this._vignettingMask;
			}
			[Token(Token = "0x6002DB8")]
			[Address(RVA = "0x1A5E20", Offset = "0x1A5220", VA = "0x101A5E20")]
			set
			{
				if (this._vignettingMask != value)
				{
					this._vignettingMask = value;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06002CDD RID: 11485 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002DB9 RID: 11705 RVA: 0x000F5E30 File Offset: 0x000F4030
		[Token(Token = "0x1700010F")]
		public float EMPMCOKGOIO
		{
			[Token(Token = "0x6002CDD")]
			[Address(RVA = "0x1A27B0", Offset = "0x1A1BB0", VA = "0x101A27B0")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002DB9")]
			[Address(RVA = "0x1A57A0", Offset = "0x1A4BA0", VA = "0x101A57A0")]
			set
			{
				this._sunFlaresIntensity = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06002CDE RID: 11486 RVA: 0x000F3A28 File Offset: 0x000F1C28
		// (set) Token: 0x06002DAC RID: 11692 RVA: 0x000F5B10 File Offset: 0x000F3D10
		[Token(Token = "0x17000132")]
		public bool NOGHKJMAHDJ
		{
			[Token(Token = "0x6002CDE")]
			[Address(RVA = "0x1A2550", Offset = "0x1A1950", VA = "0x101A2550")]
			get
			{
				return this._pixelateDownscale;
			}
			[Token(Token = "0x6002DAC")]
			[Address(RVA = "0x1A4A70", Offset = "0x1A3E70", VA = "0x101A4A70")]
			set
			{
				if (this._pixelateDownscale != value)
				{
					this._pixelateDownscale = value;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x06002D18 RID: 11544 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002CDF RID: 11487 RVA: 0x000F3A3C File Offset: 0x000F1C3C
		[Token(Token = "0x17000109")]
		public float KLDNKPIHLGC
		{
			[Token(Token = "0x6002D18")]
			[Address(RVA = "0x1A2580", Offset = "0x1A1980", VA = "0x101A2580")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002CDF")]
			[Address(RVA = "0x1A4BA0", Offset = "0x1A3FA0", VA = "0x101A4BA0")]
			set
			{
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06002CE1 RID: 11489 RVA: 0x000F3A8C File Offset: 0x000F1C8C
		// (set) Token: 0x06002D68 RID: 11624 RVA: 0x000F522C File Offset: 0x000F342C
		[Token(Token = "0x170000EC")]
		public bool CAPGJEIMHHN
		{
			[Token(Token = "0x6002CE1")]
			[Address(RVA = "0x1A21A0", Offset = "0x1A15A0", VA = "0x101A21A0")]
			get
			{
				return this._depthOfFieldDebug;
			}
			[Token(Token = "0x6002D68")]
			[Address(RVA = "0x1A3990", Offset = "0x1A2D90", VA = "0x101A3990")]
			set
			{
				if (this._depthOfFieldDebug != value)
				{
					this._depthOfFieldDebug = value;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06002D21 RID: 11553 RVA: 0x000F4828 File Offset: 0x000F2A28
		// (set) Token: 0x06002CE2 RID: 11490 RVA: 0x000F3AA0 File Offset: 0x000F1CA0
		[Token(Token = "0x170000D2")]
		public bool BOMCFOBIOHL
		{
			[Token(Token = "0x6002D21")]
			[Address(RVA = "0x1A1F10", Offset = "0x1A1310", VA = "0x101A1F10")]
			get
			{
				return this._bloomAntiflicker;
			}
			[Token(Token = "0x6002CE2")]
			[Address(RVA = "0x19FDE0", Offset = "0x19F1E0", VA = "0x1019FDE0")]
			set
			{
				if (this._bloomAntiflicker != value)
				{
					this._bloomAntiflicker = value;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06002CE3 RID: 11491 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002D56 RID: 11606 RVA: 0x000F4FF0 File Offset: 0x000F31F0
		[Token(Token = "0x170000D0")]
		public float DMBEPEKLKFH
		{
			[Token(Token = "0x6002CE3")]
			[Address(RVA = "0x1A1F70", Offset = "0x1A1370", VA = "0x101A1F70")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002D56")]
			[Address(RVA = "0x1A2D90", Offset = "0x1A2190", VA = "0x101A2D90")]
			set
			{
				this._bloomBoost4 = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06002CE4 RID: 11492 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002D5A RID: 11610 RVA: 0x000F5094 File Offset: 0x000F3294
		[Token(Token = "0x17000128")]
		public float AIMDJELHANM
		{
			[Token(Token = "0x6002CE4")]
			[Address(RVA = "0x1A2770", Offset = "0x1A1B70", VA = "0x101A2770")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002D5A")]
			[Address(RVA = "0x1A5660", Offset = "0x1A4A60", VA = "0x101A5660")]
			set
			{
				this._sunFlaresGhosts4Size = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x06002CE5 RID: 11493 RVA: 0x000F3AD4 File Offset: 0x000F1CD4
		[Token(Token = "0x6002CE5")]
		[Address(RVA = "0x19BA90", Offset = "0x19AE90", VA = "0x1019BA90")]
		private IEnumerator KFJMGMMGGIJ(float DOCEJCNGBAK, float JNDKHOKAHOP)
		{
			/*
An exception occurred when decompiling this method (06002CE5)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Collections.IEnumerator BeautifyEffect.Beautify::KFJMGMMGGIJ(System.Single,System.Single)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	call:void(HKCPGKOHNAL::System.IDisposable.Dispose, ldloc:HKCPGKOHNAL(var_0)); 	stfld:float32(HKCPGKOHNAL::duration, ldloc:HKCPGKOHNAL(var_0), ldloc:float32(DOCEJCNGBAK)); 	stfld:int32(HKCPGKOHNAL::<>1__state, ldloc:HKCPGKOHNAL(var_0), conv.u8:uint64[exp:int32](ldc.i8:int64[exp:uint64](0))); 	stfld:Beautify(HKCPGKOHNAL::<>4__this, ldloc:HKCPGKOHNAL(var_0), ldloc:Beautify(this)); 	stfld:float32(HKCPGKOHNAL::maxValue, ldloc:HKCPGKOHNAL(var_0), ldloc:float32(JNDKHOKAHOP)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06002D91 RID: 11665 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002CE7 RID: 11495 RVA: 0x000F3B3C File Offset: 0x000F1D3C
		[Token(Token = "0x17000106")]
		public float APHGBIJFODF
		{
			[Token(Token = "0x6002D91")]
			[Address(RVA = "0x1A22F0", Offset = "0x1A16F0", VA = "0x101A22F0")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002CE7")]
			[Address(RVA = "0x1A4450", Offset = "0x1A3850", VA = "0x101A4450")]
			set
			{
				float num = Mathf.Clamp01(0f);
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06002D4D RID: 11597 RVA: 0x000F4EF4 File Offset: 0x000F30F4
		// (set) Token: 0x06002CE8 RID: 11496 RVA: 0x000F3B6C File Offset: 0x000F1D6C
		[Token(Token = "0x170000BE")]
		public bool KLEOIMEBAPJ
		{
			[Token(Token = "0x6002D4D")]
			[Address(RVA = "0x1A2500", Offset = "0x1A1900", VA = "0x101A2500")]
			get
			{
				return this._nightVision;
			}
			[Token(Token = "0x6002CE8")]
			[Address(RVA = "0x1A4900", Offset = "0x1A3D00", VA = "0x101A4900")]
			set
			{
				if (this._nightVision != value)
				{
					this._nightVision = value;
					if (!value)
					{
						this._vignetting = value;
					}
					this._thermalVision = false;
					this._lut = false;
					int num = 0;
					this._vignetting = true;
					this._vignettingFade = 0f;
					int vignettingColor = num;
					this._vignettingCircularShape = true;
					this._vignettingColor = vignettingColor;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x06002CE9 RID: 11497 RVA: 0x000F3BE0 File Offset: 0x000F1DE0
		[Token(Token = "0x6002CE9")]
		[Address(RVA = "0x19C190", Offset = "0x19B590", VA = "0x1019C190")]
		private void OLLCEFLDIEH()
		{
			float anamorphicFlaresThreshold = this._anamorphicFlaresThreshold;
			ColorSpace activeColorSpace = QualitySettings.activeColorSpace;
			if (activeColorSpace == ColorSpace.Linear)
			{
			}
			int num = 0;
			Material material = this.bMat;
			float anamorphicFlaresIntensity = this._anamorphicFlaresIntensity;
			int value__ = num;
			activeColorSpace.value__ = value__;
		}

		// Token: 0x06002CEB RID: 11499 RVA: 0x000F3C24 File Offset: 0x000F1E24
		[Token(Token = "0x6002CEB")]
		[Address(RVA = "0x1A1950", Offset = "0x1A0D50", VA = "0x101A1950")]
		public Beautify()
		{
			int num = 0;
			this._preset = (HHCOBAPHIBJ)((ulong)20L);
			this._compareLineAngle = 1.4f;
			this._compareLineWidth = 0.002f;
			this._dither = 0.02f;
			this._sharpenMaxDepth = 0.999f;
			this._sharpen = 2f;
			this._sharpenDepthThreshold = 0.035f;
			int tintColor = num;
			this._sharpenRelaxation = 0.08f;
			this._sharpenClamp = 0.45f;
			this._tintColor = tintColor;
			this._sharpenMotionSensibility = 0.5f;
			int num2 = 0;
			this._saturate = 1f;
			this._contrast = 1.02f;
			this._brightness = 1.05f;
			int vignettingColor = num2;
			this._vignettingAspectRatio = 1f;
			this._vignettingColor = vignettingColor;
			int frameColor = 0;
			this._lutIntensity = 1f;
			this._frameColor = frameColor;
			int nightVisionColor = 0;
			this._nightVisionColor = nightVisionColor;
			int outlineColor = 0;
			this._outlineColor = outlineColor;
			this._lensDirtThreshold = 0.5f;
			this._lensDirtIntensity = 0.9f;
			IntPtr bloomCullingMask = (IntPtr)0;
			this._bloomCullingMask = bloomCullingMask;
			this._bloomLayerMaskDownsampling = 1f;
			int num3 = 0;
			this._bloomIntensity = 1f;
			this._bloomMaxBrightness = 1000f;
			this._bloomThreshold = 0.75f;
			this._bloomWeight0 = 0.5f;
			this._bloomWeight1 = 0.5f;
			this._bloomWeight2 = 0.5f;
			this._bloomWeight3 = 0.5f;
			this._bloomWeight4 = 0.5f;
			this._bloomWeight5 = 0.5f;
			this._bloomBlur = true;
			this._anamorphicFlaresIntensity = 1f;
			this._anamorphicFlaresThreshold = 0.75f;
			this._anamorphicFlaresSpread = 1f;
			int anamorphicFlaresTint = num3;
			this._anamorphicFlaresTint = anamorphicFlaresTint;
			this._anamorphicFlaresBlur = true;
			this._depthOfFieldAutofocusMaxDistance = 10000f;
			IntPtr depthOfFieldAutofocusLayerMask = (IntPtr)(-1);
			this._depthOfFieldAutofocusLayerMask = depthOfFieldAutofocusLayerMask;
			IntPtr depthOfFieldExclusionLayerMask = (IntPtr)0;
			this._depthOfFieldExclusionLayerMask = depthOfFieldExclusionLayerMask;
			this._depthOfFieldExclusionLayerMaskDownsampling = 1f;
			this._depthOfFieldTransparencySupportDownsampling = 1f;
			this._depthOfFieldExclusionBias = 0.99f;
			this._depthOfFieldDistance = 1f;
			this._depthOfFieldFocusSpeed = 1f;
			this._depthOfFieldDownsampling = (int)((ulong)2L);
			this._depthOfFieldMaxSamples = (int)((ulong)4L);
			this._depthOfFieldFocalLength = 0.05f;
			this._depthOfFieldAperture = 2.8f;
			this._depthOfFieldForegroundBlur = true;
			this._depthOfFieldForegroundDistance = 0.25f;
			this._depthOfFieldBokeh = true;
			this._depthOfFieldBokehThreshold = 1f;
			this._depthOfFieldBokehIntensity = 2f;
			this._depthOfFieldMaxBrightness = 1000f;
			this._depthOfFieldFilterMode = (FilterMode)((ulong)1L);
			this._eyeAdaptationMinExposure = 0.2f;
			this._eyeAdaptationMaxExposure = 5f;
			this._eyeAdaptationSpeedToLight = 0.4f;
			this._eyeAdaptationSpeedToDark = 0.2f;
			this._purkinjeAmount = 1f;
			this._purkinjeLuminanceThreshold = 0.15f;
			IntPtr sunFlaresLayerMask = (IntPtr)(-1);
			this._sunFlaresLayerMask = sunFlaresLayerMask;
			int num4 = 0;
			this._sunFlaresIntensity = 1f;
			this._sunFlaresSolarWindSpeed = 0.01f;
			int sunFlaresTint = num4;
			this._sunFlaresTint = sunFlaresTint;
			this._sunFlaresDownsampling = (int)((ulong)1L);
			this._sunFlaresSunIntensity = 0.1f;
			this._sunFlaresSunDiskSize = 0.05f;
			this._sunFlaresSunRayDiffractionIntensity = 3.5f;
			this._sunFlaresSunRayDiffractionThreshold = 0.13f;
			this._sunFlaresCoronaRays1Length = 0.02f;
			this._sunFlaresCoronaRays1Streaks = (int)((ulong)12L);
			this._sunFlaresCoronaRays1Spread = 0.001f;
			this._sunFlaresCoronaRays2Length = 0.05f;
			this._sunFlaresCoronaRays2Streaks = (int)((ulong)12L);
			this._sunFlaresCoronaRays2Spread = 0.1f;
			this._sunFlaresGhosts1Size = 0.03f;
			this._sunFlaresGhosts1Offset = 1.04f;
			this._sunFlaresGhosts1Brightness = 0.037f;
			this._sunFlaresGhosts2Size = 0.1f;
			this._sunFlaresGhosts2Offset = 0.71f;
			this._sunFlaresGhosts2Brightness = 0.03f;
			this._sunFlaresGhosts3Size = 0.24f;
			this._sunFlaresGhosts3Brightness = 0.025f;
			this._sunFlaresGhosts3Offset = 0.31f;
			this._sunFlaresGhosts4Size = 0.016f;
			this._sunFlaresGhosts4Brightness = 0.017f;
			this._sunFlaresHaloOffset = 0.22f;
			this._sunFlaresHaloAmplitude = 15.1415f;
			this._sunFlaresHaloIntensity = 0.01f;
			this._blurIntensity = 1f;
			this._pixelateAmount = (int)((ulong)1L);
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06002DC8 RID: 11720 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002CED RID: 11501 RVA: 0x000F404C File Offset: 0x000F224C
		[Token(Token = "0x170000B5")]
		public float DBOLLEDKMKC
		{
			[Token(Token = "0x6002DC8")]
			[Address(RVA = "0x1A28B0", Offset = "0x1A1CB0", VA = "0x101A28B0")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002CED")]
			[Address(RVA = "0x1A5C90", Offset = "0x1A5090", VA = "0x101A5C90")]
			set
			{
				this._vignettingAspectRatio = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x06002D2C RID: 11564 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002CEF RID: 11503 RVA: 0x000F40AC File Offset: 0x000F22AC
		[Token(Token = "0x1700011A")]
		public float OGKCKJABGEN
		{
			[Token(Token = "0x6002D2C")]
			[Address(RVA = "0x1A2640", Offset = "0x1A1A40", VA = "0x101A2640")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002CEF")]
			[Address(RVA = "0x1A5050", Offset = "0x1A4450", VA = "0x101A5050")]
			set
			{
				this._sunFlaresCoronaRays1AngleOffset = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06002CF0 RID: 11504 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002D9A RID: 11674 RVA: 0x000F58A0 File Offset: 0x000F3AA0
		[Token(Token = "0x17000127")]
		public float BEBIFJJECKJ
		{
			[Token(Token = "0x6002CF0")]
			[Address(RVA = "0x1A2730", Offset = "0x1A1B30", VA = "0x101A2730")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002D9A")]
			[Address(RVA = "0x1A5570", Offset = "0x1A4970", VA = "0x101A5570")]
			set
			{
				this._sunFlaresGhosts3Offset = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06002D61 RID: 11617 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002CF1 RID: 11505 RVA: 0x000F40D8 File Offset: 0x000F22D8
		[Token(Token = "0x170000EF")]
		public float GEGLLCJLDFJ
		{
			[Token(Token = "0x6002D61")]
			[Address(RVA = "0x1A2140", Offset = "0x1A1540", VA = "0x101A2140")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002CF1")]
			[Address(RVA = "0x1A3730", Offset = "0x1A2B30", VA = "0x101A3730")]
			set
			{
				this._depthOfFieldAutofocusMaxDistance = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06002CF4 RID: 11508 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002D53 RID: 11603 RVA: 0x000F4FB0 File Offset: 0x000F31B0
		[Token(Token = "0x1700011B")]
		public float HMFEPFHCMKL
		{
			[Token(Token = "0x6002CF4")]
			[Address(RVA = "0x1A2680", Offset = "0x1A1A80", VA = "0x101A2680")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002D53")]
			[Address(RVA = "0x1A51D0", Offset = "0x1A45D0", VA = "0x101A51D0")]
			set
			{
				this._sunFlaresCoronaRays2Length = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06002CF5 RID: 11509 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002D5B RID: 11611 RVA: 0x000F50C0 File Offset: 0x000F32C0
		[Token(Token = "0x170000AD")]
		public float FGGIKHEKHCI
		{
			[Token(Token = "0x6002CF5")]
			[Address(RVA = "0x1A25C0", Offset = "0x1A19C0", VA = "0x101A25C0")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002D5B")]
			[Address(RVA = "0x1A4DD0", Offset = "0x1A41D0", VA = "0x101A4DD0")]
			set
			{
				this._preset = (HHCOBAPHIBJ)((ulong)999L);
				this._saturate = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06002CF6 RID: 11510 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002DC3 RID: 11715 RVA: 0x000F5FA0 File Offset: 0x000F41A0
		[Token(Token = "0x1700012D")]
		public float HNKFOMEEBFE
		{
			[Token(Token = "0x6002CF6")]
			[Address(RVA = "0x1A2790", Offset = "0x1A1B90", VA = "0x101A2790")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002DC3")]
			[Address(RVA = "0x1A5700", Offset = "0x1A4B00", VA = "0x101A5700")]
			set
			{
				this._sunFlaresHaloIntensity = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x06002CF7 RID: 11511 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002D2E RID: 11566 RVA: 0x000F4A64 File Offset: 0x000F2C64
		[Token(Token = "0x17000111")]
		public Color NCLJBIADCJG
		{
			[Token(Token = "0x6002CF7")]
			[Address(RVA = "0x1A2830", Offset = "0x1A1C30", VA = "0x101A2830")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002D2E")]
			[Address(RVA = "0x1A59D0", Offset = "0x1A4DD0", VA = "0x101A59D0")]
			set
			{
				bool flag;
				if (flag)
				{
					this._sunFlaresTint = value;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06002CF9 RID: 11513 RVA: 0x000F4138 File Offset: 0x000F2338
		// (set) Token: 0x06002D1C RID: 11548 RVA: 0x000F4788 File Offset: 0x000F2988
		[Token(Token = "0x170000D3")]
		public bool EKHIIANMLAH
		{
			[Token(Token = "0x6002CF9")]
			[Address(RVA = "0x1A2020", Offset = "0x1A1420", VA = "0x101A2020")]
			get
			{
				return this._bloomUltra;
			}
			[Token(Token = "0x6002D1C")]
			[Address(RVA = "0x1A31D0", Offset = "0x1A25D0", VA = "0x101A31D0")]
			set
			{
				if (this._bloomUltra != value)
				{
					this._bloomUltra = value;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06002CFB RID: 11515 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002DAF RID: 11695 RVA: 0x000F5CDC File Offset: 0x000F3EDC
		[Token(Token = "0x170000A6")]
		public float AKOLBMDIGDJ
		{
			[Token(Token = "0x6002CFB")]
			[Address(RVA = "0x1A25F0", Offset = "0x1A19F0", VA = "0x101A25F0")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002DAF")]
			[Address(RVA = "0x1A4EC0", Offset = "0x1A42C0", VA = "0x101A4EC0")]
			set
			{
				this._sharpenMaxDepth = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06002D8E RID: 11662 RVA: 0x000F5734 File Offset: 0x000F3934
		// (set) Token: 0x06002CFC RID: 11516 RVA: 0x000F419C File Offset: 0x000F239C
		[Token(Token = "0x1700012F")]
		public bool DCNPHLHLJCO
		{
			[Token(Token = "0x6002D8E")]
			[Address(RVA = "0x1A20B0", Offset = "0x1A14B0", VA = "0x101A20B0")]
			get
			{
				return this._blur;
			}
			[Token(Token = "0x6002CFC")]
			[Address(RVA = "0x1A3480", Offset = "0x1A2880", VA = "0x101A3480")]
			set
			{
				if (this._blur != value)
				{
					this._blur = value;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x06002CFD RID: 11517 RVA: 0x000F41D0 File Offset: 0x000F23D0
		[Token(Token = "0x6002CFD")]
		[Address(RVA = "0x19AA90", Offset = "0x199E90", VA = "0x1019AA90")]
		private void FDDNPBDHOIB(RenderTexture PGNEDEJDEKN, int BPMKKDABNPI)
		{
			RenderTextureDescriptor renderTextureDescriptor;
			int <mipCount>k__BackingField = renderTextureDescriptor.<mipCount>k__BackingField;
			TextureDimension <dimension>k__BackingField = renderTextureDescriptor.<dimension>k__BackingField;
			RenderTexture renderTexture;
			renderTexture.filterMode = (FilterMode)((ulong)0L);
			Material material = this.bMat;
			Vector2 vector;
			ulong x;
			vector.x = (float)x;
			this.CNMDFANFCHL(vector);
			Vector2 gdnnffelofi;
			this.CNMDFANFCHL(gdnnffelofi);
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06002D85 RID: 11653 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002CFE RID: 11518 RVA: 0x000F4220 File Offset: 0x000F2420
		[Token(Token = "0x170000AF")]
		public float CIBPFIFBDFJ
		{
			[Token(Token = "0x6002D85")]
			[Address(RVA = "0x1A20C0", Offset = "0x1A14C0", VA = "0x101A20C0")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002CFE")]
			[Address(RVA = "0x1A34C0", Offset = "0x1A28C0", VA = "0x101A34C0")]
			set
			{
				this._preset = (HHCOBAPHIBJ)((ulong)999L);
				this._brightness = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06002D90 RID: 11664 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002CFF RID: 11519 RVA: 0x000F4258 File Offset: 0x000F2458
		[Token(Token = "0x170000E7")]
		public Color JKIEPOLOIOB
		{
			[Token(Token = "0x6002D90")]
			[Address(RVA = "0x1A1EC0", Offset = "0x1A12C0", VA = "0x101A1EC0")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002CFF")]
			[Address(RVA = "0x1A2AE0", Offset = "0x1A1EE0", VA = "0x101A2AE0")]
			set
			{
				bool flag;
				if (flag)
				{
					this._anamorphicFlaresTint = value;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06002D00 RID: 11520 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002D28 RID: 11560 RVA: 0x000F4938 File Offset: 0x000F2B38
		[Token(Token = "0x17000123")]
		public float PJDEKFMPMJI
		{
			[Token(Token = "0x6002D00")]
			[Address(RVA = "0x1A2700", Offset = "0x1A1B00", VA = "0x101A2700")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002D28")]
			[Address(RVA = "0x1A5480", Offset = "0x1A4880", VA = "0x101A5480")]
			set
			{
				this._sunFlaresGhosts2Offset = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06002D01 RID: 11521 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002D96 RID: 11670 RVA: 0x000F57E4 File Offset: 0x000F39E4
		[Token(Token = "0x170000CF")]
		public float FFDOFMPDHEL
		{
			[Token(Token = "0x6002D01")]
			[Address(RVA = "0x1A1F60", Offset = "0x1A1360", VA = "0x101A1F60")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002D96")]
			[Address(RVA = "0x1A2D40", Offset = "0x1A2140", VA = "0x101A2D40")]
			set
			{
				this._bloomBoost3 = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06002D40 RID: 11584 RVA: 0x000F4D88 File Offset: 0x000F2F88
		// (set) Token: 0x06002D02 RID: 11522 RVA: 0x000F4288 File Offset: 0x000F2488
		[Token(Token = "0x170000C6")]
		public Texture2D BABBJLILJOD
		{
			[Token(Token = "0x6002D40")]
			[Address(RVA = "0x1A2480", Offset = "0x1A1880", VA = "0x101A2480")]
			get
			{
				return this._lensDirtTexture;
			}
			[Token(Token = "0x6002D02")]
			[Address(RVA = "0x1A4680", Offset = "0x1A3A80", VA = "0x101A4680")]
			set
			{
				if (this._lensDirtTexture != value)
				{
					this._lensDirtTexture = value;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x06002D03 RID: 11523 RVA: 0x000F42C4 File Offset: 0x000F24C4
		[Token(Token = "0x6002D03")]
		[Address(RVA = "0x19C140", Offset = "0x19B540", VA = "0x1019C140")]
		public void NLFAIGLHGFM(float JEHJNPJOLCO)
		{
			this._bloomDepthAtten = JEHJNPJOLCO;
			if (!Application.isPlaying)
			{
				this.UpdateMaterialPropertiesNow();
				return;
			}
			this.FFPMHEJMJMP = true;
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06002D04 RID: 11524 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002D36 RID: 11574 RVA: 0x000F4B18 File Offset: 0x000F2D18
		[Token(Token = "0x170000BC")]
		public float KKLJBBBBNHN
		{
			[Token(Token = "0x6002D04")]
			[Address(RVA = "0x1A24B0", Offset = "0x1A18B0", VA = "0x101A24B0")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002D36")]
			[Address(RVA = "0x1A4760", Offset = "0x1A3B60", VA = "0x101A4760")]
			set
			{
				this._lutIntensity = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06002D06 RID: 11526 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002DC7 RID: 11719 RVA: 0x000F6048 File Offset: 0x000F4248
		[Token(Token = "0x17000117")]
		public float MPCJHNONJIE
		{
			[Token(Token = "0x6002D06")]
			[Address(RVA = "0x1A2650", Offset = "0x1A1A50", VA = "0x101A2650")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002DC7")]
			[Address(RVA = "0x1A50A0", Offset = "0x1A44A0", VA = "0x101A50A0")]
			set
			{
				this._sunFlaresCoronaRays1Length = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06002D95 RID: 11669 RVA: 0x000F57D0 File Offset: 0x000F39D0
		// (set) Token: 0x06002D09 RID: 11529 RVA: 0x000F434C File Offset: 0x000F254C
		[Token(Token = "0x1700009E")]
		public DJHLJBJEMBN IABFLKBNGLD
		{
			[Token(Token = "0x6002D95")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return this._quality;
			}
			[Token(Token = "0x6002D09")]
			[Address(RVA = "0x1A4D40", Offset = "0x1A4140", VA = "0x101A4D40")]
			set
			{
				if (this._quality != value)
				{
					this._quality = value;
					if (this._quality != value)
					{
						if (this._quality != value)
						{
							goto IL_58;
						}
						this._depthOfFieldDownsampling = (int)((ulong)2L);
						this._depthOfFieldMaxSamples = (int)((ulong)4L);
						this._sunFlaresDownsampling = (int)((ulong)2L);
					}
					this._depthOfFieldDownsampling = (int)((ulong)1L);
					this._depthOfFieldMaxSamples = (int)((ulong)8L);
					this._sunFlaresDownsampling = (int)((ulong)1L);
					IL_58:
					this.isDirty = true;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06002D60 RID: 11616 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002D0A RID: 11530 RVA: 0x000F43D0 File Offset: 0x000F25D0
		[Token(Token = "0x170000DC")]
		public float FGJLKDDLPID
		{
			[Token(Token = "0x6002D60")]
			[Address(RVA = "0x1A2080", Offset = "0x1A1480", VA = "0x101A2080")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002D0A")]
			[Address(RVA = "0x1A33A0", Offset = "0x1A27A0", VA = "0x101A33A0")]
			set
			{
				this._bloomWeight5 = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x06002D0B RID: 11531 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002DA5 RID: 11685 RVA: 0x000F59F8 File Offset: 0x000F3BF8
		[Token(Token = "0x17000104")]
		public float LMMALADFPMA
		{
			[Token(Token = "0x6002D0B")]
			[Address(RVA = "0x1A22D0", Offset = "0x1A16D0", VA = "0x101A22D0")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002DA5")]
			[Address(RVA = "0x1A4310", Offset = "0x1A3710", VA = "0x101A4310")]
			set
			{
				float num = Mathf.Clamp01(0f);
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x06002D0C RID: 11532 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002D0C")]
		[Address(RVA = "0x199E70", Offset = "0x199270", VA = "0x10199E70")]
		public float BIOENPMJGFC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06002D0D RID: 11533 RVA: 0x000F43FC File Offset: 0x000F25FC
		[Token(Token = "0x6002D0D")]
		[Address(RVA = "0x19C100", Offset = "0x19B500", VA = "0x1019C100")]
		public void MNPGDAGHJAB(int JEHJNPJOLCO)
		{
			if (this._pixelateAmount != JEHJNPJOLCO)
			{
				this._pixelateAmount = JEHJNPJOLCO;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06002D0F RID: 11535 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002D70 RID: 11632 RVA: 0x000F52E0 File Offset: 0x000F34E0
		[Token(Token = "0x170000A3")]
		public float POLDIEJJACG
		{
			[Token(Token = "0x6002D0F")]
			[Address(RVA = "0x19BA80", Offset = "0x19AE80", VA = "0x1019BA80")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002D70")]
			[Address(RVA = "0x1A4210", Offset = "0x1A3610", VA = "0x101A4210")]
			set
			{
				this._preset = (HHCOBAPHIBJ)((ulong)999L);
				this._dither = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x06002D11 RID: 11537 RVA: 0x000F4430 File Offset: 0x000F2630
		[Token(Token = "0x6002D11")]
		[Address(RVA = "0x19C420", Offset = "0x19B820", VA = "0x1019C420")]
		private void OnDestroy()
		{
			this.KBGOFBENEBA();
			GameObject akpiipdglpg = this.AKPIIPDGLPG;
			bool flag;
			if (flag)
			{
				UnityEngine.Object.DestroyImmediate(this.AKPIIPDGLPG);
				this.AKPIIPDGLPG = (ulong)0L;
			}
			RenderTexture lbcdodliddn = this.LBCDODLIDDN;
			bool flag2;
			if (flag2)
			{
				this.LBCDODLIDDN.Release();
			}
			RenderTexture lhgpidpbfpg = this.LHGPIDPBFPG;
			bool flag3;
			if (flag3)
			{
				this.LHGPIDPBFPG.Release();
			}
			Material nobfpljnkmm = this.NOBFPLJNKMM;
			bool flag4;
			if (flag4)
			{
				UnityEngine.Object.DestroyImmediate(this.NOBFPLJNKMM);
				this.NOBFPLJNKMM = (ulong)0L;
			}
			Material nnphfdcedgd = this.NNPHFDCEDGD;
			bool flag5;
			if (flag5)
			{
				UnityEngine.Object.DestroyImmediate(this.NNPHFDCEDGD);
				this.NNPHFDCEDGD = (ulong)0L;
			}
			Material dliigibpghj = this.DLIIGIBPGHJ;
			bool flag6;
			if (flag6)
			{
				UnityEngine.Object.DestroyImmediate(this.DLIIGIBPGHJ);
				this.DLIIGIBPGHJ = (ulong)0L;
			}
			this.bMat = (ulong)0L;
		}

		// Token: 0x06002D12 RID: 11538 RVA: 0x000F4504 File Offset: 0x000F2704
		[Token(Token = "0x6002D12")]
		[Address(RVA = "0x19B8D0", Offset = "0x19ACD0", VA = "0x1019B8D0")]
		private void KBGOFBENEBA()
		{
			RenderTexture cobjokgeioh = this.COBJOKGEIOH;
			bool flag;
			if (flag)
			{
				this.COBJOKGEIOH = (ulong)0L;
			}
			RenderTexture chokbecapdl = this.CHOKBECAPDL;
			bool flag2;
			if (flag2)
			{
				this.CHOKBECAPDL = (ulong)0L;
			}
			RenderTexture jkknbiiomdd = this.JKKNBIIOMDD;
			bool flag3;
			if (flag3)
			{
				this.JKKNBIIOMDD = (ulong)0L;
			}
			RenderTexture pijakiicnhl = this.PIJAKIICNHL;
			bool flag4;
			if (flag4)
			{
				this.PIJAKIICNHL = (ulong)0L;
			}
			RenderTexture nggmfmejigh = this.NGGMFMEJIGH;
			bool flag5;
			if (flag5)
			{
				this.NGGMFMEJIGH = (ulong)0L;
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x06002D13 RID: 11539 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002D59 RID: 11609 RVA: 0x000F5068 File Offset: 0x000F3268
		[Token(Token = "0x17000110")]
		public float NJILHDNJHBO
		{
			[Token(Token = "0x6002D13")]
			[Address(RVA = "0x1A27E0", Offset = "0x1A1BE0", VA = "0x101A27E0")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002D59")]
			[Address(RVA = "0x1A5890", Offset = "0x1A4C90", VA = "0x101A5890")]
			set
			{
				this._sunFlaresSolarWindSpeed = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x06002D16 RID: 11542 RVA: 0x000F457C File Offset: 0x000F277C
		[Token(Token = "0x6002D16")]
		[Address(RVA = "0x199A40", Offset = "0x198E40", VA = "0x10199A40")]
		private void APLHEFPPANG()
		{
			Camera hfjefdemjmh = this.HFJEFDEMJMH;
			bool flag;
			if (flag)
			{
				GameObject akpiipdglpg = this.AKPIIPDGLPG;
				bool flag2;
				if (!flag2)
				{
					Camera component = this.AKPIIPDGLPG.GetComponent<Camera>();
					this.HFJEFDEMJMH = component;
					bool flag3;
					if (flag3)
					{
						UnityEngine.Object.DestroyImmediate(this.AKPIIPDGLPG);
						this.AKPIIPDGLPG = (ulong)0L;
						return;
					}
				}
				else
				{
					GameObject gameObject = new GameObject("DepthCamera");
					this.AKPIIPDGLPG = gameObject;
					gameObject.hideFlags = (HideFlags)((ulong)61L);
					Camera camera = this.AKPIIPDGLPG.AddComponent<Camera>();
					this.HFJEFDEMJMH = camera;
					camera.enabled = false;
				}
			}
			Camera hfjefdemjmh2 = this.HFJEFDEMJMH;
			this.HFJEFDEMJMH.depthTextureMode = (DepthTextureMode)((ulong)0L);
			this.HFJEFDEMJMH.renderingPath = (RenderingPath)((ulong)1L);
			int pixelWidth = this.MBKMNABAMCP.pixelWidth;
			int pixelHeight = this.MBKMNABAMCP.pixelHeight;
			RenderTexture temporary = RenderTexture.GetTemporary(pixelHeight, pixelHeight, 16, (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)1L));
			this.CHOKBECAPDL = temporary;
			temporary.filterMode = (FilterMode)((ulong)0L);
			Camera hfjefdemjmh3 = this.HFJEFDEMJMH;
			this.HFJEFDEMJMH.clearFlags = (CameraClearFlags)((ulong)2L);
			Camera hfjefdemjmh4 = this.HFJEFDEMJMH;
			Camera hfjefdemjmh5 = this.HFJEFDEMJMH;
			IntPtr cullingMask = (IntPtr)0;
			hfjefdemjmh5.cullingMask = (int)cullingMask;
			Shader ppcfdicnkjg = this.PPCFDICNKJG;
			bool flag4;
			if (flag4)
			{
				Shader ppcfdicnkjg2 = Shader.Find("Beautify/CopyDepthBiased");
				this.PPCFDICNKJG = ppcfdicnkjg2;
			}
			Camera hfjefdemjmh6 = this.HFJEFDEMJMH;
			Material material = this.bMat;
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06002D54 RID: 11604 RVA: 0x000F4FDC File Offset: 0x000F31DC
		// (set) Token: 0x06002D1A RID: 11546 RVA: 0x000F4728 File Offset: 0x000F2928
		[Token(Token = "0x170000C0")]
		public bool BFEFGIFEKDO
		{
			[Token(Token = "0x6002D54")]
			[Address(RVA = "0x1A2530", Offset = "0x1A1930", VA = "0x101A2530")]
			get
			{
				return this._outline;
			}
			[Token(Token = "0x6002D1A")]
			[Address(RVA = "0x1A4A30", Offset = "0x1A3E30", VA = "0x101A4A30")]
			set
			{
				if (this._outline != value)
				{
					this._outline = value;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x06002D77 RID: 11639 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002D1B RID: 11547 RVA: 0x000F475C File Offset: 0x000F295C
		[Token(Token = "0x170000EE")]
		public float BBBIINONBDG
		{
			[Token(Token = "0x6002D77")]
			[Address(RVA = "0x1A2150", Offset = "0x1A1550", VA = "0x101A2150")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002D1B")]
			[Address(RVA = "0x1A3780", Offset = "0x1A2B80", VA = "0x101A3780")]
			set
			{
				this._depthOfFieldAutofocusMinDistance = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06002D1D RID: 11549 RVA: 0x000F47BC File Offset: 0x000F29BC
		// (set) Token: 0x06002DB4 RID: 11700 RVA: 0x000F5D74 File Offset: 0x000F3F74
		[Token(Token = "0x1700009D")]
		public HHCOBAPHIBJ JMJLANJJCEE
		{
			[Token(Token = "0x6002D1D")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return this._preset;
			}
			[Token(Token = "0x6002DB4")]
			[Address(RVA = "0x1A4AB0", Offset = "0x1A3EB0", VA = "0x101A4AB0")]
			set
			{
				if (this._preset != value)
				{
					this._preset = value;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06002D1E RID: 11550 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002DBF RID: 11711 RVA: 0x000F5F10 File Offset: 0x000F4110
		[Token(Token = "0x17000122")]
		public float LHEOFJFOHCJ
		{
			[Token(Token = "0x6002D1E")]
			[Address(RVA = "0x1A2710", Offset = "0x1A1B10", VA = "0x101A2710")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002DBF")]
			[Address(RVA = "0x1A54D0", Offset = "0x1A48D0", VA = "0x101A54D0")]
			set
			{
				this._sunFlaresGhosts2Size = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06002D4C RID: 11596 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002D1F RID: 11551 RVA: 0x000F47D0 File Offset: 0x000F29D0
		[Token(Token = "0x170000CE")]
		public float KLCGLKGDKNK
		{
			[Token(Token = "0x6002D4C")]
			[Address(RVA = "0x1A1F50", Offset = "0x1A1350", VA = "0x101A1F50")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002D1F")]
			[Address(RVA = "0x1A2CF0", Offset = "0x1A20F0", VA = "0x101A2CF0")]
			set
			{
				this._bloomBoost2 = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06002D32 RID: 11570 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002D20 RID: 11552 RVA: 0x000F47FC File Offset: 0x000F29FC
		[Token(Token = "0x1700012A")]
		public float AMLNAKECJMK
		{
			[Token(Token = "0x6002D32")]
			[Address(RVA = "0x1A2750", Offset = "0x1A1B50", VA = "0x101A2750")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002D20")]
			[Address(RVA = "0x1999F0", Offset = "0x198DF0", VA = "0x101999F0")]
			set
			{
				this._sunFlaresGhosts4Brightness = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x06002D24 RID: 11556 RVA: 0x000F48AC File Offset: 0x000F2AAC
		[Token(Token = "0x6002D24")]
		[Address(RVA = "0x19C790", Offset = "0x19BB90", VA = "0x1019C790")]
		private void OnPostRender()
		{
			if (this._pixelateDownscale && this._pixelateAmount > 1)
			{
				RenderTexture nggmfmejigh = this.NGGMFMEJIGH;
				bool flag;
				if (flag)
				{
					Camera mbkmnabamcp = this.MBKMNABAMCP;
					this.NGGMFMEJIGH.filterMode = (FilterMode)((ulong)0L);
					RenderTexture nggmfmejigh2 = this.NGGMFMEJIGH;
				}
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06002D75 RID: 11637 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002D25 RID: 11557 RVA: 0x000F48F8 File Offset: 0x000F2AF8
		[Token(Token = "0x170000B6")]
		public float CCLNKIFLOAJ
		{
			[Token(Token = "0x6002D75")]
			[Address(RVA = "0x1A28C0", Offset = "0x1A1CC0", VA = "0x101A28C0")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002D25")]
			[Address(RVA = "0x1A5CE0", Offset = "0x1A50E0", VA = "0x101A5CE0")]
			set
			{
				this._vignettingBlink = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06002D67 RID: 11623 RVA: 0x000F5218 File Offset: 0x000F3418
		// (set) Token: 0x06002D2A RID: 11562 RVA: 0x000F4994 File Offset: 0x000F2B94
		[Token(Token = "0x1700009F")]
		public BeautifyProfile GDBAMOMMCDI
		{
			[Token(Token = "0x6002D67")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return this._profile;
			}
			[Token(Token = "0x6002D2A")]
			[Address(RVA = "0x1A4AF0", Offset = "0x1A3EF0", VA = "0x101A4AF0")]
			set
			{
				if (this._profile != value)
				{
					this._profile = value;
					bool flag;
					if (flag)
					{
						this._profile.BGOHJLDPJAH(this);
						this._preset = (HHCOBAPHIBJ)((ulong)999L);
					}
				}
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x06002D2B RID: 11563 RVA: 0x000F49DC File Offset: 0x000F2BDC
		// (set) Token: 0x06002DBB RID: 11707 RVA: 0x000F5E70 File Offset: 0x000F4070
		[Token(Token = "0x17000118")]
		public int DCBLIKMAOHB
		{
			[Token(Token = "0x6002D2B")]
			[Address(RVA = "0x19BAF0", Offset = "0x19AEF0", VA = "0x1019BAF0")]
			get
			{
				return this._sunFlaresCoronaRays1Streaks;
			}
			[Token(Token = "0x6002DBB")]
			[Address(RVA = "0x1A5140", Offset = "0x1A4540", VA = "0x101A5140")]
			set
			{
				if (this._sunFlaresCoronaRays1Streaks != value)
				{
					this._sunFlaresCoronaRays1Streaks = value;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06002D2F RID: 11567 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002D41 RID: 11585 RVA: 0x000F4D9C File Offset: 0x000F2F9C
		[Token(Token = "0x170000AB")]
		public float MHPIMAENNNF
		{
			[Token(Token = "0x6002D2F")]
			[Address(RVA = "0x1A25D0", Offset = "0x1A19D0", VA = "0x101A25D0")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002D41")]
			[Address(RVA = "0x1A4E20", Offset = "0x1A4220", VA = "0x101A4E20")]
			set
			{
				this._preset = (HHCOBAPHIBJ)((ulong)999L);
				this._sharpenClamp = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06002D30 RID: 11568 RVA: 0x000F4A94 File Offset: 0x000F2C94
		// (set) Token: 0x06002D5F RID: 11615 RVA: 0x000F515C File Offset: 0x000F335C
		[Token(Token = "0x170000FE")]
		public bool NIOAPBLEKNE
		{
			[Token(Token = "0x6002D30")]
			[Address(RVA = "0x1A2190", Offset = "0x1A1590", VA = "0x101A2190")]
			get
			{
				return this._depthOfFieldBokeh;
			}
			[Token(Token = "0x6002D5F")]
			[Address(RVA = "0x1A3950", Offset = "0x1A2D50", VA = "0x101A3950")]
			set
			{
				if (this._depthOfFieldBokeh != value)
				{
					this._depthOfFieldBokeh = value;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x06002D33 RID: 11571 RVA: 0x000F4ADC File Offset: 0x000F2CDC
		[Token(Token = "0x6002D33")]
		[Address(RVA = "0x19BAF0", Offset = "0x19AEF0", VA = "0x1019BAF0")]
		public int KPPAEELGGEG()
		{
			return this._sunFlaresCoronaRays1Streaks;
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06002D37 RID: 11575 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002D9C RID: 11676 RVA: 0x000F58CC File Offset: 0x000F3ACC
		[Token(Token = "0x170000F3")]
		public float POANDECKEHG
		{
			[Token(Token = "0x6002D37")]
			[Address(RVA = "0x1A2290", Offset = "0x1A1690", VA = "0x101A2290")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002D9C")]
			[Address(RVA = "0x1A40A0", Offset = "0x1A34A0", VA = "0x101A40A0")]
			set
			{
				float num = Mathf.Max(0f, 0f);
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06002D38 RID: 11576 RVA: 0x000F4B44 File Offset: 0x000F2D44
		// (set) Token: 0x06002D76 RID: 11638 RVA: 0x000F53C0 File Offset: 0x000F35C0
		[Token(Token = "0x170000E2")]
		public bool OGPGOHKHHFB
		{
			[Token(Token = "0x6002D38")]
			[Address(RVA = "0x1A1E80", Offset = "0x1A1280", VA = "0x101A1E80")]
			get
			{
				return this._anamorphicFlaresAntiflicker;
			}
			[Token(Token = "0x6002D76")]
			[Address(RVA = "0x1A2930", Offset = "0x1A1D30", VA = "0x101A2930")]
			set
			{
				if (this._anamorphicFlaresAntiflicker != value)
				{
					this._anamorphicFlaresAntiflicker = value;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06002D8D RID: 11661 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002D39 RID: 11577 RVA: 0x000F4B58 File Offset: 0x000F2D58
		[Token(Token = "0x17000125")]
		public float FJBPNGLEIBM
		{
			[Token(Token = "0x6002D8D")]
			[Address(RVA = "0x1A2740", Offset = "0x1A1B40", VA = "0x101A2740")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002D39")]
			[Address(RVA = "0x1A55C0", Offset = "0x1A49C0", VA = "0x101A55C0")]
			set
			{
				this._sunFlaresGhosts3Size = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06002D3A RID: 11578 RVA: 0x000F4B84 File Offset: 0x000F2D84
		// (set) Token: 0x06002D8A RID: 11658 RVA: 0x000F56C4 File Offset: 0x000F38C4
		[Token(Token = "0x170000D6")]
		public bool CHHMBGJJNKK
		{
			[Token(Token = "0x6002D3A")]
			[Address(RVA = "0x1A1FB0", Offset = "0x1A13B0", VA = "0x101A1FB0")]
			get
			{
				return this._bloomDebug;
			}
			[Token(Token = "0x6002D8A")]
			[Address(RVA = "0x1A2ED0", Offset = "0x1A22D0", VA = "0x101A2ED0")]
			set
			{
				if (this._bloomDebug != value)
				{
					this._bloomDebug = value;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06002D45 RID: 11589 RVA: 0x000F4E14 File Offset: 0x000F3014
		// (set) Token: 0x06002D3B RID: 11579 RVA: 0x000F4B98 File Offset: 0x000F2D98
		[Token(Token = "0x170000F8")]
		public int FBKJHFHHBPB
		{
			[Token(Token = "0x6002D45")]
			[Address(RVA = "0x1A2270", Offset = "0x1A1670", VA = "0x101A2270")]
			get
			{
				return this._depthOfFieldMaxSamples;
			}
			[Token(Token = "0x6002D3B")]
			[Address(RVA = "0x1A3F80", Offset = "0x1A3380", VA = "0x101A3F80")]
			set
			{
				if (this._depthOfFieldMaxSamples != value)
				{
					int depthOfFieldMaxSamples = Mathf.Max(value, 2);
					this._depthOfFieldMaxSamples = depthOfFieldMaxSamples;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06002D6F RID: 11631 RVA: 0x000F52CC File Offset: 0x000F34CC
		// (set) Token: 0x06002D3C RID: 11580 RVA: 0x000F4BD4 File Offset: 0x000F2DD4
		[Token(Token = "0x170000C3")]
		public bool GKPPIBEKBLN
		{
			[Token(Token = "0x6002D6F")]
			[Address(RVA = "0x1A24A0", Offset = "0x1A18A0", VA = "0x101A24A0")]
			get
			{
				return this._lensDirt;
			}
			[Token(Token = "0x6002D3C")]
			[Address(RVA = "0x19ACC0", Offset = "0x19A0C0", VA = "0x1019ACC0")]
			set
			{
				if (this._lensDirt != value)
				{
					this._lensDirt = value;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06002D3D RID: 11581 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002D97 RID: 11671 RVA: 0x000F5810 File Offset: 0x000F3A10
		[Token(Token = "0x170000C4")]
		public float IPMJDCDDFLG
		{
			[Token(Token = "0x6002D3D")]
			[Address(RVA = "0x1A2490", Offset = "0x1A1890", VA = "0x101A2490")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002D97")]
			[Address(RVA = "0x1A4710", Offset = "0x1A3B10", VA = "0x101A4710")]
			set
			{
				this._lensDirtThreshold = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x06002D3E RID: 11582 RVA: 0x000F4C08 File Offset: 0x000F2E08
		[Token(Token = "0x6002D3E")]
		[Address(RVA = "0x19BC20", Offset = "0x19B020", VA = "0x1019BC20")]
		private void LateUpdate()
		{
			/*
An exception occurred when decompiling this method (06002D3E)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void BeautifyEffect.Beautify::LateUpdate()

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

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06002DB1 RID: 11697 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002D43 RID: 11587 RVA: 0x000F4DD4 File Offset: 0x000F2FD4
		[Token(Token = "0x17000115")]
		public float ANBPBBNMNLD
		{
			[Token(Token = "0x6002DB1")]
			[Address(RVA = "0x1A2810", Offset = "0x1A1C10", VA = "0x101A2810")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002D43")]
			[Address(RVA = "0x1A5980", Offset = "0x1A4D80", VA = "0x101A5980")]
			set
			{
				this._sunFlaresSunRayDiffractionIntensity = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x06002DAB RID: 11691 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002D49 RID: 11593 RVA: 0x000F4E88 File Offset: 0x000F3088
		[Token(Token = "0x170000F9")]
		public float KBDHNIKILNH
		{
			[Token(Token = "0x6002DAB")]
			[Address(RVA = "0x1A2210", Offset = "0x1A1610", VA = "0x101A2210")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002D49")]
			[Address(RVA = "0x1A3CE0", Offset = "0x1A30E0", VA = "0x101A3CE0")]
			set
			{
				this._depthOfFieldFocalLength = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x06002D4A RID: 11594 RVA: 0x000F4EB4 File Offset: 0x000F30B4
		[Token(Token = "0x6002D4A")]
		[Address(RVA = "0x19BB00", Offset = "0x19AF00", VA = "0x1019BB00")]
		private void LDBGDJONMJN(RenderTexture PGNEDEJDEKN, float KICEDPHEEEI = 1f)
		{
			RenderTexture renderTexture;
			renderTexture.filterMode = (FilterMode)((ulong)1L);
			this.bMat.SetFloat("_BlurScale", 0f);
			Material material = this.bMat;
			RenderTexture.ReleaseTemporary(renderTexture);
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06002DBA RID: 11706 RVA: 0x000F5E5C File Offset: 0x000F405C
		// (set) Token: 0x06002D4E RID: 11598 RVA: 0x000F4F08 File Offset: 0x000F3108
		[Token(Token = "0x1700011C")]
		public int BMHDOKPODDL
		{
			[Token(Token = "0x6002DBA")]
			[Address(RVA = "0x1A26A0", Offset = "0x1A1AA0", VA = "0x101A26A0")]
			get
			{
				return this._sunFlaresCoronaRays2Streaks;
			}
			[Token(Token = "0x6002D4E")]
			[Address(RVA = "0x1A5270", Offset = "0x1A4670", VA = "0x101A5270")]
			set
			{
				if (this._sunFlaresCoronaRays2Streaks != value)
				{
					this._sunFlaresCoronaRays2Streaks = value;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x06002D50 RID: 11600 RVA: 0x000F4F3C File Offset: 0x000F313C
		[Token(Token = "0x6002D50")]
		[Address(RVA = "0x19B260", Offset = "0x19A660", VA = "0x1019B260")]
		public void IBBINJDJLOC(float JEHJNPJOLCO)
		{
			this._compareLineWidth = JEHJNPJOLCO;
			if (!Application.isPlaying)
			{
				this.UpdateMaterialPropertiesNow();
				return;
			}
			this.FFPMHEJMJMP = true;
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06002D51 RID: 11601 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002D6D RID: 11629 RVA: 0x000F52A0 File Offset: 0x000F34A0
		[Token(Token = "0x170000B3")]
		public float AFLMKFJNCJC
		{
			[Token(Token = "0x6002D51")]
			[Address(RVA = "0x1A2900", Offset = "0x1A1D00", VA = "0x101A2900")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002D6D")]
			[Address(RVA = "0x1A5DD0", Offset = "0x1A51D0", VA = "0x101A5DD0")]
			set
			{
				this._vignettingFade = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x06002D52 RID: 11602 RVA: 0x000F4F68 File Offset: 0x000F3168
		[Token(Token = "0x6002D52")]
		[Address(RVA = "0x19B300", Offset = "0x19A700", VA = "0x1019B300")]
		private RenderTexture JBFOAILNFAK(RenderTexture PGNEDEJDEKN, bool CAAPBBJBFGM, float KICEDPHEEEI = 1f)
		{
			RenderTexture renderTexture;
			renderTexture.filterMode = (FilterMode)((ulong)1L);
			this.bMat.SetFloat("_BlurScale", 0f);
			Material mat = this.bMat;
			Graphics.Blit(PGNEDEJDEKN, renderTexture, mat, CAAPBBJBFGM ? 1 : 0);
			RenderTexture.ReleaseTemporary(PGNEDEJDEKN);
			return renderTexture;
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06002D57 RID: 11607 RVA: 0x000F501C File Offset: 0x000F321C
		// (set) Token: 0x06002DB5 RID: 11701 RVA: 0x000F5DA8 File Offset: 0x000F3FA8
		[Token(Token = "0x170000E3")]
		public bool HLOHKJJJNHO
		{
			[Token(Token = "0x6002D57")]
			[Address(RVA = "0x1A1EE0", Offset = "0x1A12E0", VA = "0x101A1EE0")]
			get
			{
				return this._anamorphicFlaresUltra;
			}
			[Token(Token = "0x6002DB5")]
			[Address(RVA = "0x1A2B50", Offset = "0x1A1F50", VA = "0x101A2B50")]
			set
			{
				if (this._anamorphicFlaresUltra != value)
				{
					this._anamorphicFlaresUltra = value;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06002DA2 RID: 11682 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002D58 RID: 11608 RVA: 0x000F5030 File Offset: 0x000F3230
		[Token(Token = "0x170000B0")]
		public float IIJLODNKHNK
		{
			[Token(Token = "0x6002DA2")]
			[Address(RVA = "0x1A2110", Offset = "0x1A1510", VA = "0x101A2110")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002D58")]
			[Address(RVA = "0x1A35F0", Offset = "0x1A29F0", VA = "0x101A35F0")]
			set
			{
				this._preset = (HHCOBAPHIBJ)((ulong)999L);
				this._daltonize = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06002D78 RID: 11640 RVA: 0x000F53F4 File Offset: 0x000F35F4
		// (set) Token: 0x06002D5C RID: 11612 RVA: 0x000F50F8 File Offset: 0x000F32F8
		[Token(Token = "0x17000131")]
		public int NDMPLDFPOBE
		{
			[Token(Token = "0x6002D78")]
			[Address(RVA = "0x1A2540", Offset = "0x1A1940", VA = "0x101A2540")]
			get
			{
				return this._pixelateAmount;
			}
			[Token(Token = "0x6002D5C")]
			[Address(RVA = "0x19C100", Offset = "0x19B500", VA = "0x1019C100")]
			set
			{
				if (this._pixelateAmount != value)
				{
					this._pixelateAmount = value;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x06002D5D RID: 11613 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002D5D")]
		[Address(RVA = "0x19BA80", Offset = "0x19AE80", VA = "0x1019BA80")]
		public float KBJIDAGBNAC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06002D62 RID: 11618 RVA: 0x000F5190 File Offset: 0x000F3390
		// (set) Token: 0x06002D80 RID: 11648 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000F0")]
		public LayerMask DONIPPGKGIE
		{
			[Token(Token = "0x6002D62")]
			[Address(RVA = "0x1A2130", Offset = "0x1A1530", VA = "0x101A2130")]
			get
			{
				return this._depthOfFieldAutofocusLayerMask;
			}
			[Token(Token = "0x6002D80")]
			[Address(RVA = "0x1A36D0", Offset = "0x1A2AD0", VA = "0x101A36D0")]
			set
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
		}

		// Token: 0x06002D65 RID: 11621 RVA: 0x000F51EC File Offset: 0x000F33EC
		[Token(Token = "0x6002D65")]
		[Address(RVA = "0x19B2B0", Offset = "0x19A6B0", VA = "0x1019B2B0")]
		public void IDCPABCNDGI(float JEHJNPJOLCO)
		{
			this._sunFlaresSunRayDiffractionThreshold = JEHJNPJOLCO;
			if (!Application.isPlaying)
			{
				this.UpdateMaterialPropertiesNow();
				return;
			}
			this.FFPMHEJMJMP = true;
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06002D6B RID: 11627 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002DC4 RID: 11716 RVA: 0x000F5FCC File Offset: 0x000F41CC
		[Token(Token = "0x170000F2")]
		public float KKALHIMJPPO
		{
			[Token(Token = "0x6002D6B")]
			[Address(RVA = "0x1A21E0", Offset = "0x1A15E0", VA = "0x101A21E0")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002DC4")]
			[Address(RVA = "0x1A3BA0", Offset = "0x1A2FA0", VA = "0x101A3BA0")]
			set
			{
				float num = Mathf.Max(0f, 0f);
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x06002D6C RID: 11628 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002DA0 RID: 11680 RVA: 0x000F5974 File Offset: 0x000F3B74
		[Token(Token = "0x17000101")]
		public float MKKDMCENHIP
		{
			[Token(Token = "0x6002D6C")]
			[Address(RVA = "0x1A2260", Offset = "0x1A1660", VA = "0x101A2260")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002DA0")]
			[Address(RVA = "0x1A3EF0", Offset = "0x1A32F0", VA = "0x101A3EF0")]
			set
			{
				this._depthOfFieldMaxBrightness = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x06002D71 RID: 11633 RVA: 0x000F5318 File Offset: 0x000F3518
		[Token(Token = "0x6002D71")]
		[Address(RVA = "0x19C270", Offset = "0x19B670", VA = "0x1019C270")]
		private void OLMENKBBGBL(RenderTexture PGNEDEJDEKN, RenderTexture DMOJILGOBDM, float KICEDPHEEEI = 1f)
		{
			RenderTextureDescriptor renderTextureDescriptor;
			int <mipCount>k__BackingField = renderTextureDescriptor.<mipCount>k__BackingField;
			TextureDimension <dimension>k__BackingField = renderTextureDescriptor.<dimension>k__BackingField;
			RenderTexture renderTexture;
			renderTexture.filterMode = (FilterMode)((ulong)1L);
			Material material = this.bMat;
			Material material2 = this.bMat;
			Material material3 = this.bMat;
			RenderTexture.ReleaseTemporary(renderTexture);
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06002D79 RID: 11641 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002D94 RID: 11668 RVA: 0x000F57A4 File Offset: 0x000F39A4
		[Token(Token = "0x170000E4")]
		public float GAJNNFONLNL
		{
			[Token(Token = "0x6002D79")]
			[Address(RVA = "0x1A1EB0", Offset = "0x1A12B0", VA = "0x101A1EB0")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002D94")]
			[Address(RVA = "0x1A2A90", Offset = "0x1A1E90", VA = "0x101A2A90")]
			set
			{
				this._anamorphicFlaresThreshold = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06002D82 RID: 11650 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002D7C RID: 11644 RVA: 0x000F542C File Offset: 0x000F362C
		[Token(Token = "0x17000121")]
		public float JLLHJHLBCFH
		{
			[Token(Token = "0x6002D82")]
			[Address(RVA = "0x1A26C0", Offset = "0x1A1AC0", VA = "0x101A26C0")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002D7C")]
			[Address(RVA = "0x1A5340", Offset = "0x1A4740", VA = "0x101A5340")]
			set
			{
				this._sunFlaresGhosts1Brightness = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06002D7D RID: 11645 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002D99 RID: 11673 RVA: 0x000F5874 File Offset: 0x000F3A74
		[Token(Token = "0x170000A2")]
		public float NFEEBDFFLOL
		{
			[Token(Token = "0x6002D7D")]
			[Address(RVA = "0x1A20F0", Offset = "0x1A14F0", VA = "0x101A20F0")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002D99")]
			[Address(RVA = "0x19B260", Offset = "0x19A660", VA = "0x1019B260")]
			set
			{
				this._compareLineWidth = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06002D7E RID: 11646 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002DAA RID: 11690 RVA: 0x000F5AE4 File Offset: 0x000F3CE4
		[Token(Token = "0x170000D4")]
		public float MOLDEILLEEA
		{
			[Token(Token = "0x6002D7E")]
			[Address(RVA = "0x1A2010", Offset = "0x1A1410", VA = "0x101A2010")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002DAA")]
			[Address(RVA = "0x1A3180", Offset = "0x1A2580", VA = "0x101A3180")]
			set
			{
				this._bloomThreshold = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x06002DC6 RID: 11718 RVA: 0x000F6034 File Offset: 0x000F4234
		// (set) Token: 0x06002D7F RID: 11647 RVA: 0x000F5458 File Offset: 0x000F3658
		[Token(Token = "0x170000E0")]
		public bool INNELJHFCNM
		{
			[Token(Token = "0x6002DC6")]
			[Address(RVA = "0x1A1F00", Offset = "0x1A1300", VA = "0x101A1F00")]
			get
			{
				return this._anamorphicFlares;
			}
			[Token(Token = "0x6002D7F")]
			[Address(RVA = "0x1A2BD0", Offset = "0x1A1FD0", VA = "0x101A2BD0")]
			set
			{
				if (this._anamorphicFlares != value)
				{
					this._anamorphicFlares = value;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x06002D86 RID: 11654 RVA: 0x000F54E4 File Offset: 0x000F36E4
		[Token(Token = "0x6002D86")]
		[Address(RVA = "0x1999F0", Offset = "0x198DF0", VA = "0x101999F0")]
		public void ANOMPJPPICB(float JEHJNPJOLCO)
		{
			this._sunFlaresGhosts4Brightness = JEHJNPJOLCO;
			if (!Application.isPlaying)
			{
				this.UpdateMaterialPropertiesNow();
				return;
			}
			this.FFPMHEJMJMP = true;
		}

		// Token: 0x06002D87 RID: 11655 RVA: 0x000F5510 File Offset: 0x000F3710
		[Token(Token = "0x6002D87")]
		[Address(RVA = "0x19FDE0", Offset = "0x19F1E0", VA = "0x1019FDE0")]
		public void PCJKDNDBOMB(bool JEHJNPJOLCO)
		{
			if (this._bloomAntiflicker != JEHJNPJOLCO)
			{
				this._bloomAntiflicker = JEHJNPJOLCO;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x06002D88 RID: 11656 RVA: 0x000F5544 File Offset: 0x000F3744
		[Token(Token = "0x6002D88")]
		[Address(RVA = "0x19CA10", Offset = "0x19BE10", VA = "0x1019CA10")]
		private void OnPreRender()
		{
			if (this._pixelateDownscale && this._pixelateAmount > 1 && this.COMKEHCIBAA > (ulong)1L)
			{
				RenderTextureMemoryless <memoryless>k__BackingField = this.COMKEHCIBAA.<memoryless>k__BackingField;
				Camera mbkmnabamcp = this.MBKMNABAMCP;
				int <mipCount>k__BackingField = this.COMKEHCIBAA.<mipCount>k__BackingField;
				TextureDimension <dimension>k__BackingField = this.COMKEHCIBAA.<dimension>k__BackingField;
				int num = mbkmnabamcp.pixelWidth;
				int num2 = Mathf.Max(1, num);
				Camera mbkmnabamcp2 = this.MBKMNABAMCP;
				int num3;
				num = num3;
				int pixelHeight = mbkmnabamcp2.pixelHeight;
				int pixelWidth = this.MBKMNABAMCP.pixelWidth;
				int b;
				int num4 = Mathf.Max(1, b);
				int value = num;
				num4.m_value = value;
				Camera mbkmnabamcp3 = this.MBKMNABAMCP;
				RenderTexture renderTexture;
				this.NGGMFMEJIGH = renderTexture;
				mbkmnabamcp3.targetTexture = renderTexture;
			}
		}

		// Token: 0x06002D89 RID: 11657 RVA: 0x000F5618 File Offset: 0x000F3818
		[Token(Token = "0x6002D89")]
		[Address(RVA = "0x19C880", Offset = "0x19BC80", VA = "0x1019C880")]
		private void OnPreCull()
		{
			if (this._bloom || !this._anamorphicFlares)
			{
			}
			IntPtr intPtr = (IntPtr)0;
			if (base.enabled && base.gameObject.activeSelf)
			{
				Camera mbkmnabamcp = this.MBKMNABAMCP;
				bool flag;
				if (!flag)
				{
					Material material = this.bMat;
					bool flag2;
					if (!flag2)
					{
						if (this._depthOfField == flag2)
						{
						}
						this.KBGOFBENEBA();
						int chfipniojhm = this.CHFIPNIOJHM;
						this.FFPMHEJMJMP = true;
						if (this._depthOfField && (this._depthOfFieldTransparencySupport || (IntPtr)0 != 0))
						{
							this.JFJCICPGGGD();
							this.APLHEFPPANG();
						}
						this.BNNEEIBCODP();
					}
				}
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06002D9D RID: 11677 RVA: 0x000F5900 File Offset: 0x000F3B00
		// (set) Token: 0x06002D8C RID: 11660 RVA: 0x000F56F8 File Offset: 0x000F38F8
		[Token(Token = "0x170000BA")]
		public Texture2D OBFBDJBLFGH
		{
			[Token(Token = "0x6002D9D")]
			[Address(RVA = "0x1A2330", Offset = "0x1A1730", VA = "0x101A2330")]
			get
			{
				return this._frameMask;
			}
			[Token(Token = "0x6002D8C")]
			[Address(RVA = "0x1A4560", Offset = "0x1A3960", VA = "0x101A4560")]
			set
			{
				if (this._frameMask != value)
				{
					this._frameMask = value;
					if (!Application.isPlaying)
					{
						this.UpdateMaterialPropertiesNow();
						return;
					}
					this.FFPMHEJMJMP = true;
				}
			}
		}

		// Token: 0x06002D8F RID: 11663 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002D8F")]
		[Address(RVA = "0x19BC10", Offset = "0x19B010", VA = "0x1019BC10")]
		public float LHAEIHCNMIP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06002D93 RID: 11667 RVA: 0x000F5774 File Offset: 0x000F3974
		[Token(Token = "0x6002D93")]
		[Address(RVA = "0x19A9C0", Offset = "0x199DC0", VA = "0x1019A9C0")]
		private void CNMDFANFCHL(Vector2 GDNNFFELOFI)
		{
			Vector2 z;
			this.EAPCOIELPBC.z = z;
			Material material = this.bMat;
			Vector4 eapcoielpbc = this.EAPCOIELPBC;
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06002D9B RID: 11675 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002D98 RID: 11672 RVA: 0x000F583C File Offset: 0x000F3A3C
		[Token(Token = "0x170000A8")]
		public float ALELLENNINA
		{
			[Token(Token = "0x6002D9B")]
			[Address(RVA = "0x1A25E0", Offset = "0x1A19E0", VA = "0x101A25E0")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002D98")]
			[Address(RVA = "0x1A4E70", Offset = "0x1A4270", VA = "0x101A4E70")]
			set
			{
				this._preset = (HHCOBAPHIBJ)((ulong)999L);
				this._sharpenDepthThreshold = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x06002DA3 RID: 11683 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002DA1 RID: 11681 RVA: 0x000F59A0 File Offset: 0x000F3BA0
		[Token(Token = "0x170000D7")]
		public float BBJIADLBCFP
		{
			[Token(Token = "0x6002DA3")]
			[Address(RVA = "0x1A2030", Offset = "0x1A1430", VA = "0x101A2030")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002DA1")]
			[Address(RVA = "0x1A3210", Offset = "0x1A2610", VA = "0x101A3210")]
			set
			{
				this._bloomWeight0 = value;
				if (!Application.isPlaying)
				{
					this.UpdateMaterialPropertiesNow();
					return;
				}
				this.FFPMHEJMJMP = true;
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x06002DC0 RID: 11712 RVA: 0x000F5F3C File Offset: 0x000F413C
		// (set) Token: 0x06002DA6 RID: 11686 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700010E")]
		public LayerMask EPMKAGNKGHA
		{
			[Token(Token = "0x6002DC0")]
			[Address(RVA = "0x1A27C0", Offset = "0x1A1BC0", VA = "0x101A27C0")]
			get
			{
				return this._sunFlaresLayerMask;
			}
			[Token(Token = "0x6002DA6")]
			[Address(RVA = "0x1A57F0", Offset = "0x1A4BF0", VA = "0x101A57F0")]
			set
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
		}

		// Token: 0x06002DA7 RID: 11687 RVA: 0x000F5A28 File Offset: 0x000F3C28
		[Token(Token = "0x6002DA7")]
		[Address(RVA = "0x19AD00", Offset = "0x19A100", VA = "0x1019AD00")]
		private void GIFEEOOHJNK()
		{
			float z = this.MBKMNABAMCP.transform.position.z;
			Vector3 forward = this.MBKMNABAMCP.transform.forward;
			int num = 0;
			float z2 = forward.z;
			forward.z = z2;
			forward.z = z;
			float farClipPlane = this.MBKMNABAMCP.farClipPlane;
			IntPtr intPtr = (IntPtr)0;
			int value = num;
			intPtr.m_value = value;
			bool flag;
			if (!flag)
			{
				float farClipPlane2 = this.MBKMNABAMCP.farClipPlane;
				return;
			}
			float depthOfFieldAutofocusMinDistance = this._depthOfFieldAutofocusMinDistance;
			float depthOfFieldAutofocusMaxDistance = this._depthOfFieldAutofocusMaxDistance;
			float num2 = Mathf.Clamp(0f, flag, flag);
		}

		// Token: 0x06002DA8 RID: 11688 RVA: 0x000F5AD0 File Offset: 0x000F3CD0
		[Token(Token = "0x6002DA8")]
		[Address(RVA = "0x19C0F0", Offset = "0x19B4F0", VA = "0x1019C0F0")]
		private void MLAOCDOLMKK()
		{
			this.FFPMHEJMJMP = true;
		}

		// Token: 0x06002DAD RID: 11693 RVA: 0x000F5B44 File Offset: 0x000F3D44
		[Token(Token = "0x6002DAD")]
		[Address(RVA = "0x19B400", Offset = "0x19A800", VA = "0x1019B400")]
		private void JFJCICPGGGD()
		{
			Camera hfjefdemjmh = this.HFJEFDEMJMH;
			bool flag;
			if (flag)
			{
				GameObject akpiipdglpg = this.AKPIIPDGLPG;
				bool flag2;
				if (!flag2)
				{
					Camera component = this.AKPIIPDGLPG.GetComponent<Camera>();
					this.HFJEFDEMJMH = component;
					bool flag3;
					if (flag3)
					{
						UnityEngine.Object.DestroyImmediate(this.AKPIIPDGLPG);
						this.AKPIIPDGLPG = (ulong)0L;
						return;
					}
				}
				else
				{
					GameObject gameObject = new GameObject("DepthCamera");
					this.AKPIIPDGLPG = gameObject;
					gameObject.hideFlags = (HideFlags)((ulong)61L);
					Camera camera = this.AKPIIPDGLPG.AddComponent<Camera>();
					this.HFJEFDEMJMH = camera;
					camera.enabled = false;
				}
			}
			Camera hfjefdemjmh2 = this.HFJEFDEMJMH;
			this.HFJEFDEMJMH.depthTextureMode = (DepthTextureMode)((ulong)0L);
			this.HFJEFDEMJMH.renderingPath = (RenderingPath)((ulong)1L);
			int pixelWidth = this.MBKMNABAMCP.pixelWidth;
			int pixelHeight = this.MBKMNABAMCP.pixelHeight;
			RenderTexture temporary = RenderTexture.GetTemporary(pixelHeight, pixelHeight, 16, (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)1L));
			this.COBJOKGEIOH = temporary;
			temporary.filterMode = (FilterMode)((ulong)0L);
			Camera hfjefdemjmh3 = this.HFJEFDEMJMH;
			this.HFJEFDEMJMH.clearFlags = (CameraClearFlags)((ulong)2L);
			Camera hfjefdemjmh4 = this.HFJEFDEMJMH;
			Camera hfjefdemjmh5 = this.HFJEFDEMJMH;
			IntPtr cullingMask = (IntPtr)0;
			hfjefdemjmh5.cullingMask = (int)cullingMask;
			Shader pccccnfknmk = this.PCCCCNFKNMK;
			bool flag4;
			if (flag4)
			{
				Shader pccccnfknmk2 = Shader.Find("Beautify/CopyDepth");
				this.PCCCCNFKNMK = pccccnfknmk2;
			}
			Camera hfjefdemjmh6 = this.HFJEFDEMJMH;
			Material material = this.bMat;
		}

		// Token: 0x06002DB6 RID: 11702 RVA: 0x000F5DDC File Offset: 0x000F3FDC
		[Token(Token = "0x6002DB6")]
		[Address(RVA = "0x1A18B0", Offset = "0x1A0CB0", VA = "0x101A18B0")]
		public void UpdateMaterialProperties()
		{
			if (!Application.isPlaying)
			{
				return;
			}
		}

		// Token: 0x06002DBD RID: 11709 RVA: 0x000F5ED0 File Offset: 0x000F40D0
		[Token(Token = "0x6002DBD")]
		[Address(RVA = "0x19BFE0", Offset = "0x19B3E0", VA = "0x1019BFE0")]
		private void MEEJELOOGLK(RenderTexture PGNEDEJDEKN, float KICEDPHEEEI = 1f)
		{
			RenderTexture renderTexture;
			renderTexture.filterMode = (FilterMode)((ulong)1L);
			this.bMat.SetFloat("_BlurScale", 0f);
			Material material = this.bMat;
			RenderTexture.ReleaseTemporary(renderTexture);
		}

		// Token: 0x06002DC1 RID: 11713 RVA: 0x000F5F50 File Offset: 0x000F4150
		[Token(Token = "0x6002DC1")]
		[Address(RVA = "0x19A360", Offset = "0x199760", VA = "0x1019A360")]
		public void Blink(float DOCEJCNGBAK, float JNDKHOKAHOP = 1f)
		{
			Beautify.HKCPGKOHNAL hkcpgkohnal;
			hkcpgkohnal.System.IDisposable.Dispose();
			hkcpgkohnal.duration = DOCEJCNGBAK;
			hkcpgkohnal.<>1__state = (int)((ulong)0L);
			hkcpgkohnal.<>4__this = this;
			hkcpgkohnal.maxValue = JNDKHOKAHOP;
			Coroutine coroutine = base.StartCoroutine(hkcpgkohnal);
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06002DC2 RID: 11714 RVA: 0x000F5F8C File Offset: 0x000F418C
		[Token(Token = "0x17000134")]
		public Camera AFHDFCMGCCM
		{
			[Token(Token = "0x6002DC2")]
			[Address(RVA = "0x1A20D0", Offset = "0x1A14D0", VA = "0x101A20D0")]
			get
			{
				return this.MBKMNABAMCP;
			}
		}

		// Token: 0x04000625 RID: 1573
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000625")]
		[SerializeField]
		private HHCOBAPHIBJ _preset;

		// Token: 0x04000626 RID: 1574
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000626")]
		[SerializeField]
		private DJHLJBJEMBN _quality;

		// Token: 0x04000627 RID: 1575
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000627")]
		[SerializeField]
		private BeautifyProfile _profile;

		// Token: 0x04000628 RID: 1576
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000628")]
		[SerializeField]
		private bool _compareMode;

		// Token: 0x04000629 RID: 1577
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000629")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x37150", Offset = "0x36550")]
		private float _compareLineAngle;

		// Token: 0x0400062A RID: 1578
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400062A")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x37420", Offset = "0x36820")]
		private float _compareLineWidth;

		// Token: 0x0400062B RID: 1579
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400062B")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x374F0", Offset = "0x368F0")]
		private float _dither;

		// Token: 0x0400062C RID: 1580
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400062C")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x375E0", Offset = "0x369E0")]
		private float _ditherDepth;

		// Token: 0x0400062D RID: 1581
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400062D")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x375E0", Offset = "0x369E0")]
		private float _sharpenMinDepth;

		// Token: 0x0400062E RID: 1582
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400062E")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x376D0", Offset = "0x36AD0")]
		private float _sharpenMaxDepth;

		// Token: 0x0400062F RID: 1583
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x400062F")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x37830", Offset = "0x36C30")]
		private float _sharpen;

		// Token: 0x04000630 RID: 1584
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000630")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x378D0", Offset = "0x36CD0")]
		private float _sharpenDepthThreshold;

		// Token: 0x04000631 RID: 1585
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000631")]
		[SerializeField]
		private Color _tintColor;

		// Token: 0x04000632 RID: 1586
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000632")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x374F0", Offset = "0x368F0")]
		private float _sharpenRelaxation;

		// Token: 0x04000633 RID: 1587
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000633")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x375E0", Offset = "0x369E0")]
		private float _sharpenClamp;

		// Token: 0x04000634 RID: 1588
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x4000634")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x24BA0", Offset = "0x23FA0")]
		private float _sharpenMotionSensibility;

		// Token: 0x04000635 RID: 1589
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000635")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x38F80", Offset = "0x38380")]
		private float _saturate;

		// Token: 0x04000636 RID: 1590
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x4000636")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x39070", Offset = "0x38470")]
		private float _contrast;

		// Token: 0x04000637 RID: 1591
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000637")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x390E0", Offset = "0x384E0")]
		private float _brightness;

		// Token: 0x04000638 RID: 1592
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x4000638")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x390E0", Offset = "0x384E0")]
		private float _daltonize;

		// Token: 0x04000639 RID: 1593
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x4000639")]
		[SerializeField]
		private bool _vignetting;

		// Token: 0x0400063A RID: 1594
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x400063A")]
		[SerializeField]
		private Color _vignettingColor;

		// Token: 0x0400063B RID: 1595
		[FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x400063B")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x375E0", Offset = "0x369E0")]
		private float _vignettingFade;

		// Token: 0x0400063C RID: 1596
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x400063C")]
		[SerializeField]
		private bool _vignettingCircularShape;

		// Token: 0x0400063D RID: 1597
		[FieldOffset(Offset = "0x84")]
		[Token(Token = "0x400063D")]
		[SerializeField]
		private float _vignettingAspectRatio;

		// Token: 0x0400063E RID: 1598
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x400063E")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x24BA0", Offset = "0x23FA0")]
		private float _vignettingBlink;

		// Token: 0x0400063F RID: 1599
		[FieldOffset(Offset = "0x8C")]
		[Token(Token = "0x400063F")]
		[SerializeField]
		private Texture2D _vignettingMask;

		// Token: 0x04000640 RID: 1600
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x4000640")]
		[SerializeField]
		private bool _frame;

		// Token: 0x04000641 RID: 1601
		[FieldOffset(Offset = "0x94")]
		[Token(Token = "0x4000641")]
		[SerializeField]
		private Color _frameColor;

		// Token: 0x04000642 RID: 1602
		[FieldOffset(Offset = "0xA4")]
		[Token(Token = "0x4000642")]
		[SerializeField]
		private Texture2D _frameMask;

		// Token: 0x04000643 RID: 1603
		[FieldOffset(Offset = "0xA8")]
		[Token(Token = "0x4000643")]
		[SerializeField]
		private bool _lut;

		// Token: 0x04000644 RID: 1604
		[FieldOffset(Offset = "0xAC")]
		[Token(Token = "0x4000644")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x375E0", Offset = "0x369E0")]
		private float _lutIntensity;

		// Token: 0x04000645 RID: 1605
		[FieldOffset(Offset = "0xB0")]
		[Token(Token = "0x4000645")]
		[SerializeField]
		private Texture2D _lutTexture;

		// Token: 0x04000646 RID: 1606
		[FieldOffset(Offset = "0xB4")]
		[Token(Token = "0x4000646")]
		[SerializeField]
		private bool _nightVision;

		// Token: 0x04000647 RID: 1607
		[FieldOffset(Offset = "0xB8")]
		[Token(Token = "0x4000647")]
		[SerializeField]
		private Color _nightVisionColor;

		// Token: 0x04000648 RID: 1608
		[FieldOffset(Offset = "0xC8")]
		[Token(Token = "0x4000648")]
		[SerializeField]
		private bool _outline;

		// Token: 0x04000649 RID: 1609
		[FieldOffset(Offset = "0xCC")]
		[Token(Token = "0x4000649")]
		[SerializeField]
		private Color _outlineColor;

		// Token: 0x0400064A RID: 1610
		[FieldOffset(Offset = "0xDC")]
		[Token(Token = "0x400064A")]
		[SerializeField]
		private bool _thermalVision;

		// Token: 0x0400064B RID: 1611
		[FieldOffset(Offset = "0xDD")]
		[Token(Token = "0x400064B")]
		[SerializeField]
		private bool _lensDirt;

		// Token: 0x0400064C RID: 1612
		[FieldOffset(Offset = "0xE0")]
		[Token(Token = "0x400064C")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x375E0", Offset = "0x369E0")]
		private float _lensDirtThreshold;

		// Token: 0x0400064D RID: 1613
		[FieldOffset(Offset = "0xE4")]
		[Token(Token = "0x400064D")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x375E0", Offset = "0x369E0")]
		private float _lensDirtIntensity;

		// Token: 0x0400064E RID: 1614
		[FieldOffset(Offset = "0xE8")]
		[Token(Token = "0x400064E")]
		[SerializeField]
		private Texture2D _lensDirtTexture;

		// Token: 0x0400064F RID: 1615
		[FieldOffset(Offset = "0xEC")]
		[Token(Token = "0x400064F")]
		[SerializeField]
		private bool _bloom;

		// Token: 0x04000650 RID: 1616
		[FieldOffset(Offset = "0xF0")]
		[Token(Token = "0x4000650")]
		[SerializeField]
		private LayerMask _bloomCullingMask;

		// Token: 0x04000651 RID: 1617
		[FieldOffset(Offset = "0xF4")]
		[Token(Token = "0x4000651")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x3BE00", Offset = "0x3B200")]
		private float _bloomLayerMaskDownsampling;

		// Token: 0x04000652 RID: 1618
		[FieldOffset(Offset = "0xF8")]
		[Token(Token = "0x4000652")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x3BE70", Offset = "0x3B270")]
		private float _bloomIntensity;

		// Token: 0x04000653 RID: 1619
		[FieldOffset(Offset = "0xFC")]
		[Token(Token = "0x4000653")]
		[SerializeField]
		private float _bloomMaxBrightness;

		// Token: 0x04000654 RID: 1620
		[FieldOffset(Offset = "0x100")]
		[Token(Token = "0x4000654")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x3BF90", Offset = "0x3B390")]
		private float _bloomBoost0;

		// Token: 0x04000655 RID: 1621
		[FieldOffset(Offset = "0x104")]
		[Token(Token = "0x4000655")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x3BF90", Offset = "0x3B390")]
		private float _bloomBoost1;

		// Token: 0x04000656 RID: 1622
		[FieldOffset(Offset = "0x108")]
		[Token(Token = "0x4000656")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x3BF90", Offset = "0x3B390")]
		private float _bloomBoost2;

		// Token: 0x04000657 RID: 1623
		[FieldOffset(Offset = "0x10C")]
		[Token(Token = "0x4000657")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x3BF90", Offset = "0x3B390")]
		private float _bloomBoost3;

		// Token: 0x04000658 RID: 1624
		[FieldOffset(Offset = "0x110")]
		[Token(Token = "0x4000658")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x3BF90", Offset = "0x3B390")]
		private float _bloomBoost4;

		// Token: 0x04000659 RID: 1625
		[FieldOffset(Offset = "0x114")]
		[Token(Token = "0x4000659")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x3C170", Offset = "0x3B570")]
		private float _bloomBoost5;

		// Token: 0x0400065A RID: 1626
		[FieldOffset(Offset = "0x118")]
		[Token(Token = "0x400065A")]
		[SerializeField]
		private bool _bloomAntiflicker;

		// Token: 0x0400065B RID: 1627
		[FieldOffset(Offset = "0x119")]
		[Token(Token = "0x400065B")]
		[SerializeField]
		private bool _bloomUltra;

		// Token: 0x0400065C RID: 1628
		[FieldOffset(Offset = "0x11C")]
		[Token(Token = "0x400065C")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x3C2C0", Offset = "0x3B6C0")]
		private float _bloomThreshold;

		// Token: 0x0400065D RID: 1629
		[FieldOffset(Offset = "0x120")]
		[Token(Token = "0x400065D")]
		[SerializeField]
		private bool _bloomCustomize;

		// Token: 0x0400065E RID: 1630
		[FieldOffset(Offset = "0x121")]
		[Token(Token = "0x400065E")]
		[SerializeField]
		private bool _bloomDebug;

		// Token: 0x0400065F RID: 1631
		[FieldOffset(Offset = "0x124")]
		[Token(Token = "0x400065F")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x375E0", Offset = "0x369E0")]
		private float _bloomWeight0;

		// Token: 0x04000660 RID: 1632
		[FieldOffset(Offset = "0x128")]
		[Token(Token = "0x4000660")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x375E0", Offset = "0x369E0")]
		private float _bloomWeight1;

		// Token: 0x04000661 RID: 1633
		[FieldOffset(Offset = "0x12C")]
		[Token(Token = "0x4000661")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x24BA0", Offset = "0x23FA0")]
		private float _bloomWeight2;

		// Token: 0x04000662 RID: 1634
		[FieldOffset(Offset = "0x130")]
		[Token(Token = "0x4000662")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x375E0", Offset = "0x369E0")]
		private float _bloomWeight3;

		// Token: 0x04000663 RID: 1635
		[FieldOffset(Offset = "0x134")]
		[Token(Token = "0x4000663")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x375E0", Offset = "0x369E0")]
		private float _bloomWeight4;

		// Token: 0x04000664 RID: 1636
		[FieldOffset(Offset = "0x138")]
		[Token(Token = "0x4000664")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x375E0", Offset = "0x369E0")]
		private float _bloomWeight5;

		// Token: 0x04000665 RID: 1637
		[FieldOffset(Offset = "0x13C")]
		[Token(Token = "0x4000665")]
		[SerializeField]
		private bool _bloomBlur;

		// Token: 0x04000666 RID: 1638
		[FieldOffset(Offset = "0x140")]
		[Token(Token = "0x4000666")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x375E0", Offset = "0x369E0")]
		private float _bloomDepthAtten;

		// Token: 0x04000667 RID: 1639
		[FieldOffset(Offset = "0x144")]
		[Token(Token = "0x4000667")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x3C750", Offset = "0x3BB50")]
		private float _bloomLayerZBias;

		// Token: 0x04000668 RID: 1640
		[FieldOffset(Offset = "0x148")]
		[Token(Token = "0x4000668")]
		[SerializeField]
		private bool _anamorphicFlares;

		// Token: 0x04000669 RID: 1641
		[FieldOffset(Offset = "0x14C")]
		[Token(Token = "0x4000669")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x3BE70", Offset = "0x3B270")]
		private float _anamorphicFlaresIntensity;

		// Token: 0x0400066A RID: 1642
		[FieldOffset(Offset = "0x150")]
		[Token(Token = "0x400066A")]
		[SerializeField]
		private bool _anamorphicFlaresAntiflicker;

		// Token: 0x0400066B RID: 1643
		[FieldOffset(Offset = "0x151")]
		[Token(Token = "0x400066B")]
		[SerializeField]
		private bool _anamorphicFlaresUltra;

		// Token: 0x0400066C RID: 1644
		[FieldOffset(Offset = "0x154")]
		[Token(Token = "0x400066C")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x3C2C0", Offset = "0x3B6C0")]
		private float _anamorphicFlaresThreshold;

		// Token: 0x0400066D RID: 1645
		[FieldOffset(Offset = "0x158")]
		[Token(Token = "0x400066D")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x3CA50", Offset = "0x3BE50")]
		private float _anamorphicFlaresSpread;

		// Token: 0x0400066E RID: 1646
		[FieldOffset(Offset = "0x15C")]
		[Token(Token = "0x400066E")]
		[SerializeField]
		private bool _anamorphicFlaresVertical;

		// Token: 0x0400066F RID: 1647
		[FieldOffset(Offset = "0x160")]
		[Token(Token = "0x400066F")]
		[SerializeField]
		private Color _anamorphicFlaresTint;

		// Token: 0x04000670 RID: 1648
		[FieldOffset(Offset = "0x170")]
		[Token(Token = "0x4000670")]
		[SerializeField]
		private bool _anamorphicFlaresBlur;

		// Token: 0x04000671 RID: 1649
		[FieldOffset(Offset = "0x171")]
		[Token(Token = "0x4000671")]
		[SerializeField]
		private bool _depthOfField;

		// Token: 0x04000672 RID: 1650
		[FieldOffset(Offset = "0x172")]
		[Token(Token = "0x4000672")]
		[SerializeField]
		private bool _depthOfFieldTransparencySupport;

		// Token: 0x04000673 RID: 1651
		[FieldOffset(Offset = "0x174")]
		[Token(Token = "0x4000673")]
		[SerializeField]
		private Transform _depthOfFieldTargetFocus;

		// Token: 0x04000674 RID: 1652
		[FieldOffset(Offset = "0x178")]
		[Token(Token = "0x4000674")]
		[SerializeField]
		private bool _depthOfFieldDebug;

		// Token: 0x04000675 RID: 1653
		[FieldOffset(Offset = "0x179")]
		[Token(Token = "0x4000675")]
		[SerializeField]
		private bool _depthOfFieldAutofocus;

		// Token: 0x04000676 RID: 1654
		[FieldOffset(Offset = "0x17C")]
		[Token(Token = "0x4000676")]
		[SerializeField]
		private float _depthOfFieldAutofocusMinDistance;

		// Token: 0x04000677 RID: 1655
		[FieldOffset(Offset = "0x180")]
		[Token(Token = "0x4000677")]
		[SerializeField]
		private float _depthOfFieldAutofocusMaxDistance;

		// Token: 0x04000678 RID: 1656
		[FieldOffset(Offset = "0x184")]
		[Token(Token = "0x4000678")]
		[SerializeField]
		private LayerMask _depthOfFieldAutofocusLayerMask;

		// Token: 0x04000679 RID: 1657
		[FieldOffset(Offset = "0x188")]
		[Token(Token = "0x4000679")]
		[SerializeField]
		private LayerMask _depthOfFieldExclusionLayerMask;

		// Token: 0x0400067A RID: 1658
		[FieldOffset(Offset = "0x18C")]
		[Token(Token = "0x400067A")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x3BE00", Offset = "0x3B200")]
		private float _depthOfFieldExclusionLayerMaskDownsampling;

		// Token: 0x0400067B RID: 1659
		[FieldOffset(Offset = "0x190")]
		[Token(Token = "0x400067B")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x3E150", Offset = "0x3D550")]
		private float _depthOfFieldTransparencySupportDownsampling;

		// Token: 0x0400067C RID: 1660
		[FieldOffset(Offset = "0x194")]
		[Token(Token = "0x400067C")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x3F370", Offset = "0x3E770")]
		private float _depthOfFieldExclusionBias;

		// Token: 0x0400067D RID: 1661
		[FieldOffset(Offset = "0x198")]
		[Token(Token = "0x400067D")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x3F3E0", Offset = "0x3E7E0")]
		private float _depthOfFieldDistance;

		// Token: 0x0400067E RID: 1662
		[FieldOffset(Offset = "0x19C")]
		[Token(Token = "0x400067E")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x3F4A0", Offset = "0x3E8A0")]
		private float _depthOfFieldFocusSpeed;

		// Token: 0x0400067F RID: 1663
		[FieldOffset(Offset = "0x1A0")]
		[Token(Token = "0x400067F")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0xC7E0", Offset = "0xBBE0")]
		private int _depthOfFieldDownsampling;

		// Token: 0x04000680 RID: 1664
		[FieldOffset(Offset = "0x1A4")]
		[Token(Token = "0x4000680")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x3F5A0", Offset = "0x3E9A0")]
		private int _depthOfFieldMaxSamples;

		// Token: 0x04000681 RID: 1665
		[FieldOffset(Offset = "0x1A8")]
		[Token(Token = "0x4000681")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x3F5E0", Offset = "0x3E9E0")]
		private float _depthOfFieldFocalLength;

		// Token: 0x04000682 RID: 1666
		[FieldOffset(Offset = "0x1AC")]
		[Token(Token = "0x4000682")]
		[SerializeField]
		private float _depthOfFieldAperture;

		// Token: 0x04000683 RID: 1667
		[FieldOffset(Offset = "0x1B0")]
		[Token(Token = "0x4000683")]
		[SerializeField]
		private bool _depthOfFieldForegroundBlur;

		// Token: 0x04000684 RID: 1668
		[FieldOffset(Offset = "0x1B1")]
		[Token(Token = "0x4000684")]
		[SerializeField]
		private bool _depthOfFieldForegroundBlurHQ;

		// Token: 0x04000685 RID: 1669
		[FieldOffset(Offset = "0x1B4")]
		[Token(Token = "0x4000685")]
		[SerializeField]
		private float _depthOfFieldForegroundDistance;

		// Token: 0x04000686 RID: 1670
		[FieldOffset(Offset = "0x1B8")]
		[Token(Token = "0x4000686")]
		[SerializeField]
		private bool _depthOfFieldBokeh;

		// Token: 0x04000687 RID: 1671
		[FieldOffset(Offset = "0x1BC")]
		[Token(Token = "0x4000687")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x3F6C0", Offset = "0x3EAC0")]
		private float _depthOfFieldBokehThreshold;

		// Token: 0x04000688 RID: 1672
		[FieldOffset(Offset = "0x1C0")]
		[Token(Token = "0x4000688")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x3F730", Offset = "0x3EB30")]
		private float _depthOfFieldBokehIntensity;

		// Token: 0x04000689 RID: 1673
		[FieldOffset(Offset = "0x1C4")]
		[Token(Token = "0x4000689")]
		[SerializeField]
		private float _depthOfFieldMaxBrightness;

		// Token: 0x0400068A RID: 1674
		[FieldOffset(Offset = "0x1C8")]
		[Token(Token = "0x400068A")]
		[SerializeField]
		private FilterMode _depthOfFieldFilterMode;

		// Token: 0x0400068B RID: 1675
		[FieldOffset(Offset = "0x1CC")]
		[Token(Token = "0x400068B")]
		[SerializeField]
		private bool _eyeAdaptation;

		// Token: 0x0400068C RID: 1676
		[FieldOffset(Offset = "0x1D0")]
		[Token(Token = "0x400068C")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x24BA0", Offset = "0x23FA0")]
		private float _eyeAdaptationMinExposure;

		// Token: 0x0400068D RID: 1677
		[FieldOffset(Offset = "0x1D4")]
		[Token(Token = "0x400068D")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x3F3E0", Offset = "0x3E7E0")]
		private float _eyeAdaptationMaxExposure;

		// Token: 0x0400068E RID: 1678
		[FieldOffset(Offset = "0x1D8")]
		[Token(Token = "0x400068E")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x375E0", Offset = "0x369E0")]
		private float _eyeAdaptationSpeedToLight;

		// Token: 0x0400068F RID: 1679
		[FieldOffset(Offset = "0x1DC")]
		[Token(Token = "0x400068F")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x375E0", Offset = "0x369E0")]
		private float _eyeAdaptationSpeedToDark;

		// Token: 0x04000690 RID: 1680
		[FieldOffset(Offset = "0x1E0")]
		[Token(Token = "0x4000690")]
		[SerializeField]
		private bool _purkinje;

		// Token: 0x04000691 RID: 1681
		[FieldOffset(Offset = "0x1E4")]
		[Token(Token = "0x4000691")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x3C2C0", Offset = "0x3B6C0")]
		private float _purkinjeAmount;

		// Token: 0x04000692 RID: 1682
		[FieldOffset(Offset = "0x1E8")]
		[Token(Token = "0x4000692")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x375E0", Offset = "0x369E0")]
		private float _purkinjeLuminanceThreshold;

		// Token: 0x04000693 RID: 1683
		[FieldOffset(Offset = "0x1EC")]
		[Token(Token = "0x4000693")]
		[SerializeField]
		private MKFOEJEPKMJ _tonemap;

		// Token: 0x04000694 RID: 1684
		[FieldOffset(Offset = "0x1F0")]
		[Token(Token = "0x4000694")]
		[SerializeField]
		private bool _sunFlares;

		// Token: 0x04000695 RID: 1685
		[FieldOffset(Offset = "0x1F4")]
		[Token(Token = "0x4000695")]
		[SerializeField]
		private Transform _sun;

		// Token: 0x04000696 RID: 1686
		[FieldOffset(Offset = "0x1F8")]
		[Token(Token = "0x4000696")]
		[SerializeField]
		private LayerMask _sunFlaresLayerMask;

		// Token: 0x04000697 RID: 1687
		[FieldOffset(Offset = "0x1FC")]
		[Token(Token = "0x4000697")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x375E0", Offset = "0x369E0")]
		private float _sunFlaresIntensity;

		// Token: 0x04000698 RID: 1688
		[FieldOffset(Offset = "0x200")]
		[Token(Token = "0x4000698")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x375E0", Offset = "0x369E0")]
		private float _sunFlaresSolarWindSpeed;

		// Token: 0x04000699 RID: 1689
		[FieldOffset(Offset = "0x204")]
		[Token(Token = "0x4000699")]
		[SerializeField]
		private Color _sunFlaresTint;

		// Token: 0x0400069A RID: 1690
		[FieldOffset(Offset = "0x214")]
		[Token(Token = "0x400069A")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x22E60", Offset = "0x22260")]
		private int _sunFlaresDownsampling;

		// Token: 0x0400069B RID: 1691
		[FieldOffset(Offset = "0x218")]
		[Token(Token = "0x400069B")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x375E0", Offset = "0x369E0")]
		private float _sunFlaresSunIntensity;

		// Token: 0x0400069C RID: 1692
		[FieldOffset(Offset = "0x21C")]
		[Token(Token = "0x400069C")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x375E0", Offset = "0x369E0")]
		private float _sunFlaresSunDiskSize;

		// Token: 0x0400069D RID: 1693
		[FieldOffset(Offset = "0x220")]
		[Token(Token = "0x400069D")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x3BE70", Offset = "0x3B270")]
		private float _sunFlaresSunRayDiffractionIntensity;

		// Token: 0x0400069E RID: 1694
		[FieldOffset(Offset = "0x224")]
		[Token(Token = "0x400069E")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x375E0", Offset = "0x369E0")]
		private float _sunFlaresSunRayDiffractionThreshold;

		// Token: 0x0400069F RID: 1695
		[FieldOffset(Offset = "0x228")]
		[Token(Token = "0x400069F")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x374F0", Offset = "0x368F0")]
		private float _sunFlaresCoronaRays1Length;

		// Token: 0x040006A0 RID: 1696
		[FieldOffset(Offset = "0x22C")]
		[Token(Token = "0x40006A0")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x40520", Offset = "0x3F920")]
		private int _sunFlaresCoronaRays1Streaks;

		// Token: 0x040006A1 RID: 1697
		[FieldOffset(Offset = "0x230")]
		[Token(Token = "0x40006A1")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x40620", Offset = "0x3FA20")]
		private float _sunFlaresCoronaRays1Spread;

		// Token: 0x040006A2 RID: 1698
		[FieldOffset(Offset = "0x234")]
		[Token(Token = "0x40006A2")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x407E0", Offset = "0x3FBE0")]
		private float _sunFlaresCoronaRays1AngleOffset;

		// Token: 0x040006A3 RID: 1699
		[FieldOffset(Offset = "0x238")]
		[Token(Token = "0x40006A3")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x374F0", Offset = "0x368F0")]
		private float _sunFlaresCoronaRays2Length;

		// Token: 0x040006A4 RID: 1700
		[FieldOffset(Offset = "0x23C")]
		[Token(Token = "0x40006A4")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x40930", Offset = "0x3FD30")]
		private int _sunFlaresCoronaRays2Streaks;

		// Token: 0x040006A5 RID: 1701
		[FieldOffset(Offset = "0x240")]
		[Token(Token = "0x40006A5")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x40620", Offset = "0x3FA20")]
		private float _sunFlaresCoronaRays2Spread;

		// Token: 0x040006A6 RID: 1702
		[FieldOffset(Offset = "0x244")]
		[Token(Token = "0x40006A6")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x407E0", Offset = "0x3FBE0")]
		private float _sunFlaresCoronaRays2AngleOffset;

		// Token: 0x040006A7 RID: 1703
		[FieldOffset(Offset = "0x248")]
		[Token(Token = "0x40006A7")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x375E0", Offset = "0x369E0")]
		private float _sunFlaresGhosts1Size;

		// Token: 0x040006A8 RID: 1704
		[FieldOffset(Offset = "0x24C")]
		[Token(Token = "0x40006A8")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x40D30", Offset = "0x40130")]
		private float _sunFlaresGhosts1Offset;

		// Token: 0x040006A9 RID: 1705
		[FieldOffset(Offset = "0x250")]
		[Token(Token = "0x40006A9")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x375E0", Offset = "0x369E0")]
		private float _sunFlaresGhosts1Brightness;

		// Token: 0x040006AA RID: 1706
		[FieldOffset(Offset = "0x254")]
		[Token(Token = "0x40006AA")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x375E0", Offset = "0x369E0")]
		private float _sunFlaresGhosts2Size;

		// Token: 0x040006AB RID: 1707
		[FieldOffset(Offset = "0x258")]
		[Token(Token = "0x40006AB")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x410F0", Offset = "0x404F0")]
		private float _sunFlaresGhosts2Offset;

		// Token: 0x040006AC RID: 1708
		[FieldOffset(Offset = "0x25C")]
		[Token(Token = "0x40006AC")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x375E0", Offset = "0x369E0")]
		private float _sunFlaresGhosts2Brightness;

		// Token: 0x040006AD RID: 1709
		[FieldOffset(Offset = "0x260")]
		[Token(Token = "0x40006AD")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x24BA0", Offset = "0x23FA0")]
		private float _sunFlaresGhosts3Size;

		// Token: 0x040006AE RID: 1710
		[FieldOffset(Offset = "0x264")]
		[Token(Token = "0x40006AE")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x410F0", Offset = "0x404F0")]
		private float _sunFlaresGhosts3Brightness;

		// Token: 0x040006AF RID: 1711
		[FieldOffset(Offset = "0x268")]
		[Token(Token = "0x40006AF")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x24BA0", Offset = "0x23FA0")]
		private float _sunFlaresGhosts3Offset;

		// Token: 0x040006B0 RID: 1712
		[FieldOffset(Offset = "0x26C")]
		[Token(Token = "0x40006B0")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x24BA0", Offset = "0x23FA0")]
		private float _sunFlaresGhosts4Size;

		// Token: 0x040006B1 RID: 1713
		[FieldOffset(Offset = "0x270")]
		[Token(Token = "0x40006B1")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x40D30", Offset = "0x40130")]
		private float _sunFlaresGhosts4Offset;

		// Token: 0x040006B2 RID: 1714
		[FieldOffset(Offset = "0x274")]
		[Token(Token = "0x40006B2")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x24BA0", Offset = "0x23FA0")]
		private float _sunFlaresGhosts4Brightness;

		// Token: 0x040006B3 RID: 1715
		[FieldOffset(Offset = "0x278")]
		[Token(Token = "0x40006B3")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x24BA0", Offset = "0x23FA0")]
		private float _sunFlaresHaloOffset;

		// Token: 0x040006B4 RID: 1716
		[FieldOffset(Offset = "0x27C")]
		[Token(Token = "0x40006B4")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x41880", Offset = "0x40C80")]
		private float _sunFlaresHaloAmplitude;

		// Token: 0x040006B5 RID: 1717
		[FieldOffset(Offset = "0x280")]
		[Token(Token = "0x40006B5")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x375E0", Offset = "0x369E0")]
		private float _sunFlaresHaloIntensity;

		// Token: 0x040006B6 RID: 1718
		[FieldOffset(Offset = "0x284")]
		[Token(Token = "0x40006B6")]
		[SerializeField]
		private bool _sunFlaresRotationDeadZone;

		// Token: 0x040006B7 RID: 1719
		[FieldOffset(Offset = "0x285")]
		[Token(Token = "0x40006B7")]
		[SerializeField]
		private bool _blur;

		// Token: 0x040006B8 RID: 1720
		[FieldOffset(Offset = "0x288")]
		[Token(Token = "0x40006B8")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0xC750", Offset = "0xBB50")]
		private float _blurIntensity;

		// Token: 0x040006B9 RID: 1721
		[FieldOffset(Offset = "0x28C")]
		[Token(Token = "0x40006B9")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x41A20", Offset = "0x40E20")]
		private int _pixelateAmount;

		// Token: 0x040006BA RID: 1722
		[FieldOffset(Offset = "0x290")]
		[Token(Token = "0x40006BA")]
		[SerializeField]
		private bool _pixelateDownscale;

		// Token: 0x040006BB RID: 1723
		[FieldOffset(Offset = "0x291")]
		[Token(Token = "0x40006BB")]
		public bool isDirty;

		// Token: 0x040006BC RID: 1724
		[Token(Token = "0x40006BC")]
		private static Beautify DHMOCJMGNAI;

		// Token: 0x040006BD RID: 1725
		[Token(Token = "0x40006BD")]
		public const string SKW_BLOOM = "BEAUTIFY_BLOOM";

		// Token: 0x040006BE RID: 1726
		[Token(Token = "0x40006BE")]
		public const string SKW_LUT = "BEAUTIFY_LUT";

		// Token: 0x040006BF RID: 1727
		[Token(Token = "0x40006BF")]
		public const string SKW_NIGHT_VISION = "BEAUTIFY_NIGHT_VISION";

		// Token: 0x040006C0 RID: 1728
		[Token(Token = "0x40006C0")]
		public const string SKW_THERMAL_VISION = "BEAUTIFY_THERMAL_VISION";

		// Token: 0x040006C1 RID: 1729
		[Token(Token = "0x40006C1")]
		public const string SKW_OUTLINE = "BEAUTIFY_OUTLINE";

		// Token: 0x040006C2 RID: 1730
		[Token(Token = "0x40006C2")]
		public const string SKW_FRAME = "BEAUTIFY_FRAME";

		// Token: 0x040006C3 RID: 1731
		[Token(Token = "0x40006C3")]
		public const string SKW_FRAME_MASK = "BEAUTIFY_FRAME_MASK";

		// Token: 0x040006C4 RID: 1732
		[Token(Token = "0x40006C4")]
		public const string SKW_DALTONIZE = "BEAUTIFY_DALTONIZE";

		// Token: 0x040006C5 RID: 1733
		[Token(Token = "0x40006C5")]
		public const string SKW_DIRT = "BEAUTIFY_DIRT";

		// Token: 0x040006C6 RID: 1734
		[Token(Token = "0x40006C6")]
		public const string SKW_VIGNETTING = "BEAUTIFY_VIGNETTING";

		// Token: 0x040006C7 RID: 1735
		[Token(Token = "0x40006C7")]
		public const string SKW_VIGNETTING_MASK = "BEAUTIFY_VIGNETTING_MASK";

		// Token: 0x040006C8 RID: 1736
		[Token(Token = "0x40006C8")]
		public const string SKW_DEPTH_OF_FIELD = "BEAUTIFY_DEPTH_OF_FIELD";

		// Token: 0x040006C9 RID: 1737
		[Token(Token = "0x40006C9")]
		public const string SKW_DEPTH_OF_FIELD_TRANSPARENT = "BEAUTIFY_DEPTH_OF_FIELD_TRANSPARENT";

		// Token: 0x040006CA RID: 1738
		[Token(Token = "0x40006CA")]
		public const string SKW_EYE_ADAPTATION = "BEAUTIFY_EYE_ADAPTATION";

		// Token: 0x040006CB RID: 1739
		[Token(Token = "0x40006CB")]
		public const string SKW_TONEMAP_ACES = "BEAUTIFY_TONEMAP_ACES";

		// Token: 0x040006CC RID: 1740
		[Token(Token = "0x40006CC")]
		public const string SKW_PURKINJE = "BEAUTIFY_PURKINJE";

		// Token: 0x040006CD RID: 1741
		[Token(Token = "0x40006CD")]
		public const string SKW_BLOOM_USE_DEPTH = "BEAUTIFY_BLOOM_USE_DEPTH";

		// Token: 0x040006CE RID: 1742
		[Token(Token = "0x40006CE")]
		public const string SKW_BLOOM_USE_LAYER = "BEAUTIFY_BLOOM_USE_LAYER";

		// Token: 0x040006CF RID: 1743
		[FieldOffset(Offset = "0x294")]
		[Token(Token = "0x40006CF")]
		private Material NOBFPLJNKMM;

		// Token: 0x040006D0 RID: 1744
		[FieldOffset(Offset = "0x298")]
		[Token(Token = "0x40006D0")]
		private Material NNPHFDCEDGD;

		// Token: 0x040006D1 RID: 1745
		[FieldOffset(Offset = "0x29C")]
		[Token(Token = "0x40006D1")]
		private Material DLIIGIBPGHJ;

		// Token: 0x040006D2 RID: 1746
		[FieldOffset(Offset = "0x2A0")]
		[Token(Token = "0x40006D2")]
		[SerializeField]
		private Material bMat;

		// Token: 0x040006D3 RID: 1747
		[FieldOffset(Offset = "0x2A4")]
		[Token(Token = "0x40006D3")]
		private Camera MBKMNABAMCP;

		// Token: 0x040006D4 RID: 1748
		[FieldOffset(Offset = "0x2A8")]
		[Token(Token = "0x40006D4")]
		private Vector3 HFJCDLIABDL;

		// Token: 0x040006D5 RID: 1749
		[FieldOffset(Offset = "0x2B4")]
		[Token(Token = "0x40006D5")]
		private Vector3 ACEFGOBENHF;

		// Token: 0x040006D6 RID: 1750
		[FieldOffset(Offset = "0x2C0")]
		[Token(Token = "0x40006D6")]
		private float LCLBAAKEGHG;

		// Token: 0x040006D7 RID: 1751
		[FieldOffset(Offset = "0x2C4")]
		[Token(Token = "0x40006D7")]
		private int BPMKKDABNPI;

		// Token: 0x040006D8 RID: 1752
		[FieldOffset(Offset = "0x2C8")]
		[Token(Token = "0x40006D8")]
		private RenderTextureFormat NAEDCMCCOFO;

		// Token: 0x040006D9 RID: 1753
		[FieldOffset(Offset = "0x2CC")]
		[Token(Token = "0x40006D9")]
		private RenderTexture[] PGNEDEJDEKN;

		// Token: 0x040006DA RID: 1754
		[FieldOffset(Offset = "0x2D0")]
		[Token(Token = "0x40006DA")]
		private RenderTexture[] FPJNGCADNDD;

		// Token: 0x040006DB RID: 1755
		[FieldOffset(Offset = "0x2D4")]
		[Token(Token = "0x40006DB")]
		private RenderTexture[] LIAOOKOPILN;

		// Token: 0x040006DC RID: 1756
		[FieldOffset(Offset = "0x2D8")]
		[Token(Token = "0x40006DC")]
		private RenderTexture LBCDODLIDDN;

		// Token: 0x040006DD RID: 1757
		[FieldOffset(Offset = "0x2DC")]
		[Token(Token = "0x40006DD")]
		private RenderTexture LHGPIDPBFPG;

		// Token: 0x040006DE RID: 1758
		[FieldOffset(Offset = "0x2E0")]
		[Token(Token = "0x40006DE")]
		private float KLHGCEIKCAP;

		// Token: 0x040006DF RID: 1759
		[FieldOffset(Offset = "0x2E4")]
		[Token(Token = "0x40006DF")]
		private float MKAFDDBFCGK;

		// Token: 0x040006E0 RID: 1760
		[FieldOffset(Offset = "0x2E8")]
		[Token(Token = "0x40006E0")]
		private Vector4 EAPCOIELPBC;

		// Token: 0x040006E1 RID: 1761
		[FieldOffset(Offset = "0x2F8")]
		[Token(Token = "0x40006E1")]
		private Camera MNFNFOJCBDF;

		// Token: 0x040006E2 RID: 1762
		[FieldOffset(Offset = "0x2FC")]
		[Token(Token = "0x40006E2")]
		private Camera HFJEFDEMJMH;

		// Token: 0x040006E3 RID: 1763
		[FieldOffset(Offset = "0x300")]
		[Token(Token = "0x40006E3")]
		private GameObject AKPIIPDGLPG;

		// Token: 0x040006E4 RID: 1764
		[FieldOffset(Offset = "0x304")]
		[Token(Token = "0x40006E4")]
		private List<string> PFBPIDBJBPP;

		// Token: 0x040006E5 RID: 1765
		[FieldOffset(Offset = "0x308")]
		[Token(Token = "0x40006E5")]
		private Shader PCCCCNFKNMK;

		// Token: 0x040006E6 RID: 1766
		[FieldOffset(Offset = "0x30C")]
		[Token(Token = "0x40006E6")]
		private Shader PPCFDICNKJG;

		// Token: 0x040006E7 RID: 1767
		[FieldOffset(Offset = "0x310")]
		[Token(Token = "0x40006E7")]
		private bool FFPMHEJMJMP;

		// Token: 0x040006E8 RID: 1768
		[Token(Token = "0x40006E8")]
		private const string IFPKMKBDBNO = "BeautifyBuildHint62RC1";

		// Token: 0x040006E9 RID: 1769
		[FieldOffset(Offset = "0x314")]
		[Token(Token = "0x40006E9")]
		private float AJDPCPGJHBA;

		// Token: 0x040006EA RID: 1770
		[FieldOffset(Offset = "0x318")]
		[Token(Token = "0x40006EA")]
		private Vector4 MHHPANDCGCO;

		// Token: 0x040006EB RID: 1771
		[FieldOffset(Offset = "0x328")]
		[Token(Token = "0x40006EB")]
		private float BLJOCFLANOB;

		// Token: 0x040006EC RID: 1772
		[FieldOffset(Offset = "0x32C")]
		[Token(Token = "0x40006EC")]
		private Texture2D EMOPKLLODIJ;

		// Token: 0x040006ED RID: 1773
		[FieldOffset(Offset = "0x330")]
		[Token(Token = "0x40006ED")]
		private RenderTexture COBJOKGEIOH;

		// Token: 0x040006EE RID: 1774
		[FieldOffset(Offset = "0x334")]
		[Token(Token = "0x40006EE")]
		private RenderTexture CHOKBECAPDL;

		// Token: 0x040006EF RID: 1775
		[FieldOffset(Offset = "0x338")]
		[Token(Token = "0x40006EF")]
		private RenderTexture JKKNBIIOMDD;

		// Token: 0x040006F0 RID: 1776
		[FieldOffset(Offset = "0x33C")]
		[Token(Token = "0x40006F0")]
		private RenderTexture PIJAKIICNHL;

		// Token: 0x040006F1 RID: 1777
		[FieldOffset(Offset = "0x340")]
		[Token(Token = "0x40006F1")]
		private RenderTexture NGGMFMEJIGH;

		// Token: 0x040006F2 RID: 1778
		[FieldOffset(Offset = "0x344")]
		[Token(Token = "0x40006F2")]
		private RenderTextureDescriptor COMKEHCIBAA;

		// Token: 0x040006F3 RID: 1779
		[FieldOffset(Offset = "0x378")]
		[Token(Token = "0x40006F3")]
		private float KHEPDGLENNA;

		// Token: 0x040006F4 RID: 1780
		[FieldOffset(Offset = "0x37C")]
		[Token(Token = "0x40006F4")]
		private int CHFIPNIOJHM;

		// Token: 0x0200010B RID: 267
		[Token(Token = "0x200010B")]
		[CompilerGenerated]
		private sealed class HKCPGKOHNAL : IEnumerator<object>, IEnumerator, IDisposable
		{
			// Token: 0x06002DCC RID: 11724 RVA: 0x000F60E8 File Offset: 0x000F42E8
			[Token(Token = "0x6002DCC")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			[DebuggerHidden]
			public HKCPGKOHNAL(int <>1__state)
			{
				this.System.IDisposable.Dispose();
				this.<>1__state = <>1__state;
			}

			// Token: 0x06002DCD RID: 11725 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002DCD")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x06002DCE RID: 11726 RVA: 0x000F6104 File Offset: 0x000F4304
			[Token(Token = "0x6002DCE")]
			[Address(RVA = "0x1A5EF0", Offset = "0x1A52F0", VA = "0x101A5EF0", Slot = "6")]
			private bool MoveNext()
			{
				Beautify beautify = this.<>4__this;
				this.<>1__state = (int)((ulong)4294967295L);
				this.<>1__state = (int)((ulong)4294967295L);
				float time = Time.time;
				float time2 = Time.time;
				this.<t>5__3 = this;
				this.<t>5__3 = 1f;
				float vignettingBlink;
				beautify._vignettingBlink = vignettingBlink;
				if (!Application.isPlaying)
				{
					beautify.UpdateMaterialPropertiesNow();
					WaitForEndOfFrame waitForEndOfFrame = this.<w>5__4;
					this.<>2__current = waitForEndOfFrame;
					this.<>1__state = (int)((ulong)2L);
				}
				beautify.FFPMHEJMJMP = true;
				WaitForEndOfFrame waitForEndOfFrame2 = this.<w>5__4;
				this.<>2__current = waitForEndOfFrame2;
				this.<>1__state = (int)((ulong)2L);
				this.<>1__state = (int)((ulong)4294967295L);
				float time3 = Time.time;
				this.<t>5__3 = 0f;
				WaitForEndOfFrame waitForEndOfFrame3 = new WaitForEndOfFrame();
				this.<w>5__4 = waitForEndOfFrame3;
				float time4 = Time.time;
				this.<t>5__3 = 1f;
				float vignettingBlink2;
				beautify._vignettingBlink = vignettingBlink2;
				if (!Application.isPlaying)
				{
					beautify.UpdateMaterialPropertiesNow();
					WaitForEndOfFrame waitForEndOfFrame4 = this.<w>5__4;
					this.<>2__current = waitForEndOfFrame4;
					this.<>1__state = (int)((ulong)1L);
				}
				beautify.FFPMHEJMJMP = true;
				WaitForEndOfFrame waitForEndOfFrame5 = this.<w>5__4;
				this.<>2__current = waitForEndOfFrame5;
				this.<>1__state = (int)((ulong)1L);
				throw new NullReferenceException();
			}

			// Token: 0x17000135 RID: 309
			// (get) Token: 0x06002DCF RID: 11727 RVA: 0x000F6240 File Offset: 0x000F4440
			[Token(Token = "0x17000135")]
			object IEnumerator<object>.Current
			{
				[Token(Token = "0x6002DCF")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return this.<>2__current;
				}
			}

			// Token: 0x06002DD0 RID: 11728 RVA: 0x000F6254 File Offset: 0x000F4454
			[Token(Token = "0x6002DD0")]
			[Address(RVA = "0x1A6100", Offset = "0x1A5500", VA = "0x101A6100", Slot = "8")]
			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				/*
An exception occurred when decompiling this method (06002DD0)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void BeautifyEffect.Beautify/HKCPGKOHNAL::System.Collections.IEnumerator.Reset()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:NotSupportedException(var_0_05, newobj:NotSupportedException(NotSupportedException::.ctor)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x17000136 RID: 310
			// (get) Token: 0x06002DD1 RID: 11729 RVA: 0x000F6268 File Offset: 0x000F4468
			[Token(Token = "0x17000136")]
			object IEnumerator.Current
			{
				[Token(Token = "0x6002DD1")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return this.<>2__current;
				}
			}

			// Token: 0x040006F5 RID: 1781
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40006F5")]
			private int <>1__state;

			// Token: 0x040006F6 RID: 1782
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40006F6")]
			private object <>2__current;

			// Token: 0x040006F7 RID: 1783
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40006F7")]
			public float duration;

			// Token: 0x040006F8 RID: 1784
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x40006F8")]
			public Beautify <>4__this;

			// Token: 0x040006F9 RID: 1785
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x40006F9")]
			public float maxValue;

			// Token: 0x040006FA RID: 1786
			[FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x40006FA")]
			private float <start>5__2;

			// Token: 0x040006FB RID: 1787
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x40006FB")]
			private float <t>5__3;

			// Token: 0x040006FC RID: 1788
			[FieldOffset(Offset = "0x24")]
			[Token(Token = "0x40006FC")]
			private WaitForEndOfFrame <w>5__4;
		}
	}
}
