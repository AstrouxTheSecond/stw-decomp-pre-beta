using System;
using System.Collections.Generic;
using System.Reflection;
using Cpp2IlInjected;
using Mirror;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace XFrameEffect
{
	// Token: 0x02000114 RID: 276
	[Token(Token = "0x2000114")]
	[ExecuteInEditMode]
	[RequireComponent(typeof(Camera))]
	[Attribute(Name = "AddComponentMenu", RVA = "0x47520", Offset = "0x46920")]
	[Attribute(Name = "DefaultExecutionOrder", RVA = "0x47520", Offset = "0x46920")]
	public class XFrameManager : MonoBehaviour
	{
		// Token: 0x06002F13 RID: 12051 RVA: 0x00111B98 File Offset: 0x0010FD98
		[Token(Token = "0x6002F13")]
		[Address(RVA = "0x1007690", Offset = "0x1006A90", VA = "0x11007690")]
		public void DCNNCBLGIEJ(IDFFHKJBJCC JEHJNPJOLCO)
		{
			if (this._method != JEHJNPJOLCO)
			{
				this._method = JEHJNPJOLCO;
				this.LLJDPBCAGEJ();
				this.LADDCNCHIPN();
				IDFFHKJBJCC method = this._method;
				if (method <= IDFFHKJBJCC.QuadDownsampling)
				{
					ushort id = MessagePacking.GetId();
					return;
				}
				this.MNIEPJMJDEG = 78f;
				this.MBPLCMIOPNN = 1630f;
				this.CEIBHBGAAMI = false;
				this.ECHKDOOPJKF();
				this.isDirty = true;
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06002F14 RID: 12052 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002F32 RID: 12082 RVA: 0x001121C0 File Offset: 0x001103C0
		[Token(Token = "0x17000144")]
		public float EDPPMJNDBLO
		{
			[Token(Token = "0x6002F14")]
			[Address(RVA = "0x8E96D0", Offset = "0x8E8AD0", VA = "0x108E96D0")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002F32")]
			[Address(RVA = "0x100E470", Offset = "0x100D870", VA = "0x1100E470")]
			set
			{
				this.isDirty = true;
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x06002F15 RID: 12053 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000158")]
		public float DCHMCHJEOOD
		{
			[Token(Token = "0x6002F15")]
			[Address(RVA = "0x1008B10", Offset = "0x1007F10", VA = "0x11008B10")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x06002F16 RID: 12054 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002F46 RID: 12102 RVA: 0x00112594 File Offset: 0x00110794
		[Token(Token = "0x17000153")]
		public Color EACNLNCCMCP
		{
			[Token(Token = "0x6002F16")]
			[Address(RVA = "0x1A28E0", Offset = "0x1A1CE0", VA = "0x101A28E0")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002F46")]
			[Address(RVA = "0x100E590", Offset = "0x100D990", VA = "0x1100E590")]
			set
			{
				bool flag;
				if (flag)
				{
					this.isDirty = true;
					this._fpsColor = value;
				}
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x06002F17 RID: 12055 RVA: 0x00111C5C File Offset: 0x0010FE5C
		// (set) Token: 0x06002FBD RID: 12221 RVA: 0x00115134 File Offset: 0x00113334
		[Token(Token = "0x17000154")]
		public NHPBJKLGFPN CIOKJADEDLO
		{
			[Token(Token = "0x6002F17")]
			[Address(RVA = "0x1AA070", Offset = "0x1A9470", VA = "0x101AA070")]
			get
			{
				return this._fpsLocation;
			}
			[Token(Token = "0x6002FBD")]
			[Address(RVA = "0x100E5F0", Offset = "0x100D9F0", VA = "0x1100E5F0")]
			set
			{
				if (this._fpsLocation != value)
				{
					this._fpsLocation = value;
					this.isDirty = true;
				}
			}
		}

		// Token: 0x06002F18 RID: 12056 RVA: 0x00111C70 File Offset: 0x0010FE70
		[Token(Token = "0x6002F18")]
		[Address(RVA = "0x1FDED0", Offset = "0x1FD2D0", VA = "0x101FDED0")]
		public int EPMGIOFHAGN()
		{
			return this._fpsFontSize;
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06002F1C RID: 12060 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002F19 RID: 12057 RVA: 0x00111C84 File Offset: 0x0010FE84
		[Token(Token = "0x17000140")]
		public float NAGEKGBEJJF
		{
			[Token(Token = "0x6002F1C")]
			[Address(RVA = "0x1A2600", Offset = "0x1A1A00", VA = "0x101A2600")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002F19")]
			[Address(RVA = "0x100E960", Offset = "0x100DD60", VA = "0x1100E960")]
			set
			{
				float num = this.COCANNJILEP(0f);
				this.isDirty = true;
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x06002F1A RID: 12058 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002FB2 RID: 12210 RVA: 0x00114A44 File Offset: 0x00112C44
		[Token(Token = "0x17000143")]
		public float LPDIPACLAED
		{
			[Token(Token = "0x6002F1A")]
			[Address(RVA = "0x1A25E0", Offset = "0x1A19E0", VA = "0x101A25E0")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002FB2")]
			[Address(RVA = "0x100E500", Offset = "0x100D900", VA = "0x1100E500")]
			set
			{
				this.isDirty = true;
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x06002F1B RID: 12059 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002F20 RID: 12064 RVA: 0x00111D64 File Offset: 0x0010FF64
		[Token(Token = "0x17000141")]
		public float JJFJCNPDANH
		{
			[Token(Token = "0x6002F1B")]
			[Address(RVA = "0x1A25F0", Offset = "0x1A19F0", VA = "0x101A25F0")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002F20")]
			[Address(RVA = "0x100E3A0", Offset = "0x100D7A0", VA = "0x1100E3A0")]
			set
			{
				float num = this.COCANNJILEP(0f);
				this.isDirty = true;
			}
		}

		// Token: 0x06002F1D RID: 12061 RVA: 0x00111CA4 File Offset: 0x0010FEA4
		[Token(Token = "0x6002F1D")]
		[Address(RVA = "0x10088E0", Offset = "0x1007CE0", VA = "0x110088E0")]
		private void GHMFGJIKOAH()
		{
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			int pixelLightCount = QualitySettings.pixelLightCount;
			this.NHCEIINIAIF = pixelLightCount;
			int vSyncCount = QualitySettings.vSyncCount;
			this.PEPFJFFPOFP = vSyncCount;
			int targetFrameRate = Application.targetFrameRate;
			this.PDADFBKHBPH = targetFrameRate;
			if (targetFrameRate == 0)
			{
				float shadowDistance = QualitySettings.shadowDistance;
			}
			PropertyInfo ccbmjaaicam = this.CCBMJAAICAM;
			this.JNJCNHFADOO = ccbmjaaicam;
			float lodBias = QualitySettings.lodBias;
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06002F1E RID: 12062 RVA: 0x00111D08 File Offset: 0x0010FF08
		// (set) Token: 0x06002F40 RID: 12096 RVA: 0x001123DC File Offset: 0x001105DC
		[Token(Token = "0x17000146")]
		public int INNFNFODABC
		{
			[Token(Token = "0x6002F1E")]
			[Address(RVA = "0x1DD2D0", Offset = "0x1DC6D0", VA = "0x101DD2D0")]
			get
			{
				return this._antialias;
			}
			[Token(Token = "0x6002F40")]
			[Address(RVA = "0x100E170", Offset = "0x100D570", VA = "0x1100E170")]
			set
			{
				if (this._antialias != value)
				{
					this._antialias = value;
					Camera camera = this.mainCamera;
					bool flag;
					if (flag)
					{
						RenderTexture targetTexture = this.mainCamera.targetTexture;
						bool flag2;
						if (flag2)
						{
							int antiAliasing = this.mainCamera.targetTexture.antiAliasing;
							int num = this.JGDBGFJENIP();
							if (antiAliasing != num)
							{
								this.LLJDPBCAGEJ();
								this.ECHKDOOPJKF();
							}
						}
					}
					this.isDirty = true;
				}
			}
		}

		// Token: 0x06002F1F RID: 12063 RVA: 0x00111D1C File Offset: 0x0010FF1C
		[Token(Token = "0x6002F1F")]
		[Address(RVA = "0x100D010", Offset = "0x100C410", VA = "0x1100D010")]
		public void OPBLDILFKPO(bool JEHJNPJOLCO)
		{
			if (this._reducePixelLights != JEHJNPJOLCO)
			{
				this._reducePixelLights = JEHJNPJOLCO;
				if (Application.isPlaying && !this._reducePixelLights)
				{
					int nhceiiniaif = this.NHCEIINIAIF;
					if (nhceiiniaif > 1)
					{
						QualitySettings.pixelLightCount = nhceiiniaif;
					}
				}
				this.isDirty = true;
			}
		}

		// Token: 0x06002F21 RID: 12065 RVA: 0x00111D84 File Offset: 0x0010FF84
		[Token(Token = "0x6002F21")]
		[Address(RVA = "0x100D490", Offset = "0x100C890", VA = "0x1100D490")]
		private void PNCDCMEKLJC()
		{
			RenderPipelineAsset currentRenderPipeline = GraphicsSettings.currentRenderPipeline;
			this.CPDJDLEFALJ = currentRenderPipeline;
			this.FODOIKDPFPJ = (ulong)0L;
			this.CCBMJAAICAM = (ulong)0L;
			bool flag;
			if (flag)
			{
				PropertyInfo property = this.CPDJDLEFALJ.GetType().GetProperty("renderScale");
				this.FODOIKDPFPJ = property;
				if (property == property)
				{
					PropertyInfo property2 = this.CPDJDLEFALJ.GetType().GetProperty("RenderScale");
					this.FODOIKDPFPJ = property2;
				}
				PropertyInfo property3 = this.CPDJDLEFALJ.GetType().GetProperty("shadowDistance");
				this.CCBMJAAICAM = property3;
				PropertyInfo property4;
				if (property3 == property3)
				{
					property4 = this.CPDJDLEFALJ.GetType().GetProperty("ShadowDistance");
					this.CCBMJAAICAM = property4;
				}
				if (property4 != 0)
				{
					this._compositingMethod = (ACGIDHEBCNL)((ulong)4L);
					if (property4 != 0)
					{
						PropertyInfo ccbmjaaicam = this.CCBMJAAICAM;
						this.JNJCNHFADOO = ccbmjaaicam;
					}
					Camera camera = this.mainCamera;
					bool flag2;
					if (flag2)
					{
						Camera camera2 = this.mainCamera;
						this.MBHEGNJABJI();
						return;
					}
					return;
				}
			}
			if (this._compositingMethod == ACGIDHEBCNL.UniversalRenderingPipeline)
			{
				Debug.LogWarning("Universal Rendering Pipeline is not enabled in Graphics or Quality Settings. Reverting to Second Camera Billboard mode.");
				this._compositingMethod = (ACGIDHEBCNL)((ulong)1L);
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x06002F22 RID: 12066 RVA: 0x00111EA8 File Offset: 0x001100A8
		// (set) Token: 0x06002F2F RID: 12079 RVA: 0x001120F8 File Offset: 0x001102F8
		[Token(Token = "0x1700014F")]
		public ACGIDHEBCNL GNNHLAONCCB
		{
			[Token(Token = "0x6002F22")]
			[Address(RVA = "0x2A2E60", Offset = "0x2A2260", VA = "0x102A2E60")]
			get
			{
				return this._compositingMethod;
			}
			[Token(Token = "0x6002F2F")]
			[Address(RVA = "0x100E360", Offset = "0x100D760", VA = "0x1100E360")]
			set
			{
				if (this._compositingMethod != value)
				{
					this._compositingMethod = value;
					this.PNCDCMEKLJC();
					this.AEODBONBKCG();
					this.CHOJGFJGCOO();
					this.isDirty = true;
				}
			}
		}

		// Token: 0x06002F23 RID: 12067 RVA: 0x00111EBC File Offset: 0x001100BC
		[Token(Token = "0x6002F23")]
		[Address(RVA = "0x1007B80", Offset = "0x1006F80", VA = "0x11007B80")]
		private void OnDestroy()
		{
			this.AEODBONBKCG();
		}

		// Token: 0x06002F24 RID: 12068 RVA: 0x00111ED0 File Offset: 0x001100D0
		[Token(Token = "0x6002F24")]
		[Address(RVA = "0x1007220", Offset = "0x1006620", VA = "0x11007220")]
		private float COCANNJILEP(float GKEGDCEHMPL)
		{
			float result;
			return result;
		}

		// Token: 0x06002F25 RID: 12069 RVA: 0x00111EE0 File Offset: 0x001100E0
		[Token(Token = "0x6002F25")]
		[Address(RVA = "0x1007BC0", Offset = "0x1006FC0", VA = "0x11007BC0")]
		public void DLKFBKPMFJE(bool JEHJNPJOLCO)
		{
			if (this._prewarm != JEHJNPJOLCO)
			{
				this._prewarm = JEHJNPJOLCO;
				this.isDirty = true;
			}
		}

		// Token: 0x06002F26 RID: 12070 RVA: 0x00111F04 File Offset: 0x00110104
		[Token(Token = "0x6002F26")]
		[Address(RVA = "0x1008340", Offset = "0x1007740", VA = "0x11008340")]
		private void EIGBCHHGBME(float KGPMIHBFBED)
		{
			GameObject gameObject = this.xFrameBillboardObj;
			bool flag;
			if (flag)
			{
				Vector3 localScale;
				this.xFrameBillboardObj.transform.localScale = localScale;
				Camera cmbehkioilc = this.CMBEHKIOILC;
				bool flag2;
				if (flag2)
				{
					this.CMBEHKIOILC.aspect = 0f;
				}
			}
		}

		// Token: 0x06002F27 RID: 12071 RVA: 0x00111F54 File Offset: 0x00110154
		[Token(Token = "0x6002F27")]
		[Address(RVA = "0x1006090", Offset = "0x1005490", VA = "0x11006090")]
		public void BENHKANGOGB(bool JEHJNPJOLCO)
		{
			if (this._sharpen != JEHJNPJOLCO)
			{
				this._sharpen = JEHJNPJOLCO;
				this.isDirty = true;
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06002F28 RID: 12072 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002F8C RID: 12172 RVA: 0x00113E58 File Offset: 0x00112058
		[Token(Token = "0x1700013F")]
		public float EJLICECIGIF
		{
			[Token(Token = "0x6002F28")]
			[Address(RVA = "0x19ACB0", Offset = "0x19A0B0", VA = "0x1019ACB0")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002F8C")]
			[Address(RVA = "0x1008AC0", Offset = "0x1007EC0", VA = "0x11008AC0")]
			set
			{
				float num = this.COCANNJILEP(0f);
				this.isDirty = true;
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06002FAF RID: 12207 RVA: 0x001149A4 File Offset: 0x00112BA4
		// (set) Token: 0x06002F29 RID: 12073 RVA: 0x00111F78 File Offset: 0x00110178
		[Token(Token = "0x17000137")]
		public IDFFHKJBJCC NINIMIKIFGH
		{
			[Token(Token = "0x6002FAF")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return this._method;
			}
			[Token(Token = "0x6002F29")]
			[Address(RVA = "0x100E770", Offset = "0x100DB70", VA = "0x1100E770")]
			set
			{
				if (this._method != value)
				{
					this._method = value;
					this.LLJDPBCAGEJ();
					this.LADDCNCHIPN();
					if (this._method <= IDFFHKJBJCC.QuadDownsampling)
					{
						ushort id = MessagePacking.GetId();
						return;
					}
					this.MNIEPJMJDEG = 0f;
					this.MBPLCMIOPNN = 1f;
					this.CEIBHBGAAMI = true;
					this.ECHKDOOPJKF();
					this.isDirty = true;
				}
			}
		}

		// Token: 0x06002F2A RID: 12074 RVA: 0x00112018 File Offset: 0x00110218
		[Token(Token = "0x6002F2A")]
		[Address(RVA = "0x1007BA0", Offset = "0x1006FA0", VA = "0x11007BA0")]
		public void DLHELPLJKNC(bool JEHJNPJOLCO)
		{
			if (this._boostFrameRate != JEHJNPJOLCO)
			{
				this._boostFrameRate = JEHJNPJOLCO;
				this.isDirty = false;
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x06002F87 RID: 12167 RVA: 0x00113D30 File Offset: 0x00111F30
		// (set) Token: 0x06002F2B RID: 12075 RVA: 0x0011203C File Offset: 0x0011023C
		[Token(Token = "0x17000155")]
		public bool MAHMIAMHGCI
		{
			[Token(Token = "0x6002F87")]
			[Address(RVA = "0x54F5A0", Offset = "0x54E9A0", VA = "0x1054F5A0")]
			get
			{
				return this._boostFrameRate;
			}
			[Token(Token = "0x6002F2B")]
			[Address(RVA = "0x100E2B0", Offset = "0x100D6B0", VA = "0x1100E2B0")]
			set
			{
				if (this._boostFrameRate != value)
				{
					this._boostFrameRate = value;
					this.isDirty = true;
				}
			}
		}

		// Token: 0x06002F2C RID: 12076 RVA: 0x00112060 File Offset: 0x00110260
		[Token(Token = "0x6002F2C")]
		[Address(RVA = "0x10085F0", Offset = "0x10079F0", VA = "0x110085F0")]
		public void FGDJODCLLKE(float JEHJNPJOLCO)
		{
			this._manageShadowsMinInterval = JEHJNPJOLCO;
			this.isDirty = false;
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x06002F77 RID: 12151 RVA: 0x00113800 File Offset: 0x00111A00
		// (set) Token: 0x06002F2D RID: 12077 RVA: 0x0011207C File Offset: 0x0011027C
		[Token(Token = "0x1700014C")]
		public bool MJDKPPMBMCG
		{
			[Token(Token = "0x6002F77")]
			[Address(RVA = "0x4A7280", Offset = "0x4A6680", VA = "0x104A7280")]
			get
			{
				return this._manageShadows;
			}
			[Token(Token = "0x6002F2D")]
			[Address(RVA = "0x100E740", Offset = "0x100DB40", VA = "0x1100E740")]
			set
			{
				if (this._manageShadows != value)
				{
					this._manageShadows = value;
					if (!value)
					{
						this.DAJCKMGHKNP();
					}
					this.isDirty = true;
				}
			}
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06002F3B RID: 12091 RVA: 0x00112280 File Offset: 0x00110480
		// (set) Token: 0x06002F2E RID: 12078 RVA: 0x001120AC File Offset: 0x001102AC
		[Token(Token = "0x17000149")]
		public bool DFENIGECHNM
		{
			[Token(Token = "0x6002F3B")]
			[Address(RVA = "0x39EAE0", Offset = "0x39DEE0", VA = "0x1039EAE0")]
			get
			{
				return this._manageLODBias;
			}
			[Token(Token = "0x6002F2E")]
			[Address(RVA = "0x100E6B0", Offset = "0x100DAB0", VA = "0x1100E6B0")]
			set
			{
				if (this._manageLODBias != value)
				{
					this._manageLODBias = value;
					if (Application.isPlaying && !this._manageLODBias && this.CDILHNBLAIA > 0f)
					{
						QualitySettings.lodBias = 0f;
					}
					this.isDirty = true;
				}
			}
		}

		// Token: 0x06002F30 RID: 12080 RVA: 0x00112130 File Offset: 0x00110330
		[Token(Token = "0x6002F30")]
		[Address(RVA = "0x1006D40", Offset = "0x1006140", VA = "0x11006D40")]
		private void CHKFODIPPPD()
		{
			GameObject obj = GameObject.Find("XFrameCamera");
			bool flag;
			if (flag)
			{
				UnityEngine.Object.DestroyImmediate(obj);
			}
			GameObject obj2 = GameObject.Find("XFrameBillboard");
			bool flag2;
			if (flag2)
			{
				UnityEngine.Object.DestroyImmediate(obj2);
			}
		}

		// Token: 0x06002F31 RID: 12081 RVA: 0x00112168 File Offset: 0x00110368
		[Token(Token = "0x6002F31")]
		[Address(RVA = "0x100D740", Offset = "0x100CB40", VA = "0x1100D740")]
		public RaycastResult Raycast(Camera PENOLHJOHED, Vector3 KENLIFEJIPB)
		{
			Vector3 vector;
			float z = vector.z;
			bool flag;
			if (flag)
			{
				Collider collider;
				IntPtr cachedPtr = collider.gameObject.m_CachedPtr;
				this._niceFPS = (int)cachedPtr;
				this._downsamplingMax = (float)cachedPtr;
				Vector3 vector2;
				vector2.y = (float)cachedPtr;
				vector2.z = (float)cachedPtr;
				Vector2 vector3 = vector2;
			}
			throw new NullReferenceException();
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x06002F6E RID: 12142 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002F33 RID: 12083 RVA: 0x001121D4 File Offset: 0x001103D4
		[Token(Token = "0x1700014B")]
		public float LBDALKJNBMB
		{
			[Token(Token = "0x6002F6E")]
			[Address(RVA = "0x1A25D0", Offset = "0x1A19D0", VA = "0x101A25D0")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002F33")]
			[Address(RVA = "0x100E610", Offset = "0x100DA10", VA = "0x1100E610")]
			set
			{
				float lodBiasMinimum = this._lodBiasMinimum;
				this._lodBiasMaximum = value;
				float num = Mathf.Max(0f, 0f);
				this.isDirty = true;
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06002F34 RID: 12084 RVA: 0x00112208 File Offset: 0x00110408
		// (set) Token: 0x06002F69 RID: 12137 RVA: 0x001131B4 File Offset: 0x001113B4
		[Token(Token = "0x1700013B")]
		public bool ILFOOGDIDCC
		{
			[Token(Token = "0x6002F34")]
			[Address(RVA = "0x1F1EE0", Offset = "0x1F12E0", VA = "0x101F1EE0")]
			get
			{
				return this._niceFPSEnabled;
			}
			[Token(Token = "0x6002F69")]
			[Address(RVA = "0x100E820", Offset = "0x100DC20", VA = "0x1100E820")]
			set
			{
				if (this._niceFPSEnabled != value)
				{
					this._niceFPSEnabled = value;
					this.isDirty = true;
				}
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x06002F35 RID: 12085 RVA: 0x0011221C File Offset: 0x0011041C
		[Token(Token = "0x17000157")]
		public int NFJJEBICOBH
		{
			[Token(Token = "0x6002F35")]
			[Address(RVA = "0x2232E0", Offset = "0x2226E0", VA = "0x102232E0")]
			get
			{
				return this.GFNJDOGPGCB;
			}
		}

		// Token: 0x06002F36 RID: 12086 RVA: 0x00112230 File Offset: 0x00110430
		[Token(Token = "0x6002F36")]
		[Address(RVA = "0x1009460", Offset = "0x1008860", VA = "0x11009460")]
		public bool IsPointerOverUIElement()
		{
			Vector2 mousePosition = Input.mousePosition;
			bool result;
			return result;
		}

		// Token: 0x06002F37 RID: 12087 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002F37")]
		[Address(RVA = "0x1A25E0", Offset = "0x1A19E0", VA = "0x101A25E0")]
		public float DDDFKFOKJKP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x06002F38 RID: 12088 RVA: 0x00112244 File Offset: 0x00110444
		[Token(Token = "0x1700015C")]
		private int GAJCGIHCHPI
		{
			[Token(Token = "0x6002F38")]
			[Address(RVA = "0x1007D70", Offset = "0x1007170", VA = "0x11007D70")]
			get
			{
				int height = Screen.height;
				Camera camera = this.mainCamera;
				Rect rect;
				float height2 = rect.height;
				throw new NullReferenceException();
			}
		}

		// Token: 0x06002F39 RID: 12089 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002F39")]
		[Address(RVA = "0x100A620", Offset = "0x1009A20", VA = "0x1100A620")]
		private void LBIACCPJEDL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06002F3A RID: 12090 RVA: 0x0011226C File Offset: 0x0011046C
		[Token(Token = "0x6002F3A")]
		[Address(RVA = "0x4A7280", Offset = "0x4A6680", VA = "0x104A7280")]
		public bool JIIFCLLMJMF()
		{
			return this._manageShadows;
		}

		// Token: 0x06002F3C RID: 12092 RVA: 0x00112294 File Offset: 0x00110494
		[Token(Token = "0x6002F3C")]
		[Address(RVA = "0x1008B00", Offset = "0x1007F00", VA = "0x11008B00")]
		private void OnEnable()
		{
		}

		// Token: 0x06002F3D RID: 12093 RVA: 0x001122A4 File Offset: 0x001104A4
		[Token(Token = "0x6002F3D")]
		[Address(RVA = "0x1009650", Offset = "0x1008A50", VA = "0x11009650")]
		private int JGDBGFJENIP()
		{
			return typeof(Mathf).TypeHandle;
		}

		// Token: 0x06002F3E RID: 12094 RVA: 0x001122B8 File Offset: 0x001104B8
		[Token(Token = "0x6002F3E")]
		[Address(RVA = "0x10069E0", Offset = "0x1005DE0", VA = "0x110069E0")]
		private void CAOFNIHGLLG()
		{
			Camera camera = this.mainCamera;
			bool flag;
			if (flag)
			{
				Camera cmbehkioilc = this.CMBEHKIOILC;
			}
			this.CMBEHKIOILC.renderingPath = (RenderingPath)((ulong)1L);
			Transform transform = this.CMBEHKIOILC.transform;
			Transform transform2 = this.CMBEHKIOILC.transform;
			Transform transform3 = this.CMBEHKIOILC.transform;
			Transform transform4 = this.mainCamera.transform;
			transform3.SetParent(transform4, true);
			Camera cmbehkioilc2 = this.CMBEHKIOILC;
			this.CMBEHKIOILC.clearFlags = (CameraClearFlags)((ulong)0L);
			this.CMBEHKIOILC.depthTextureMode = (DepthTextureMode)((ulong)0L);
			Camera cmbehkioilc3 = this.CMBEHKIOILC;
			Camera cmbehkioilc4 = this.CMBEHKIOILC;
			this.CMBEHKIOILC.cullingMask = 0;
			Camera cmbehkioilc5 = this.CMBEHKIOILC;
			bool allowMSAA = this._antialias > 1;
			cmbehkioilc5.allowMSAA = allowMSAA;
			this.CMBEHKIOILC.allowHDR = false;
			this.CMBEHKIOILC.useOcclusionCulling = false;
			PostFrameCompositor component = this.xFrameCameraObj.GetComponent<PostFrameCompositor>();
			this.DEFOEAODHDO = component;
			bool flag2;
			if (flag2)
			{
				PostFrameCompositor defoeaodhdo = this.xFrameCameraObj.gameObject.AddComponent<PostFrameCompositor>();
				this.DEFOEAODHDO = defoeaodhdo;
			}
			this.DEFOEAODHDO.xFrameManager = this;
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x06002F3F RID: 12095 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002F94 RID: 12180 RVA: 0x001140D0 File Offset: 0x001122D0
		[Token(Token = "0x1700014D")]
		public float GCFOOAOBPKP
		{
			[Token(Token = "0x6002F3F")]
			[Address(RVA = "0x1A25C0", Offset = "0x1A19C0", VA = "0x101A25C0")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002F94")]
			[Address(RVA = "0x1009EF0", Offset = "0x10092F0", VA = "0x11009EF0")]
			set
			{
				this._manageShadowsMinDistance = value;
				this.isDirty = true;
			}
		}

		// Token: 0x06002F41 RID: 12097 RVA: 0x00112450 File Offset: 0x00110650
		[Token(Token = "0x6002F41")]
		[Address(RVA = "0x100D060", Offset = "0x100C460", VA = "0x1100D060")]
		private void OnApplicationPause(bool KDDBLDDGPCD)
		{
		}

		// Token: 0x06002F42 RID: 12098 RVA: 0x00112460 File Offset: 0x00110660
		[Token(Token = "0x6002F42")]
		[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00")]
		public CameraClearFlags EADLGFHGCHK()
		{
			return this._cameraClearFlags;
		}

		// Token: 0x06002F43 RID: 12099 RVA: 0x00112474 File Offset: 0x00110674
		[Token(Token = "0x6002F43")]
		[Address(RVA = "0x10091C0", Offset = "0x10085C0", VA = "0x110091C0")]
		public bool IsPointerOverUIElement(Vector3 KENLIFEJIPB)
		{
			Canvas[] kjbmmffedic = this.KJBMMFFEDIC;
			if (kjbmmffedic != 0)
			{
				if (this.NNBNGOAFCII == (ulong)0L)
				{
					List<RaycastResult> nnbngoafcii = new List();
					this.NNBNGOAFCII = nnbngoafcii;
				}
				int num = 0;
				int num2 = 0;
				if (num2 < kjbmmffedic.Length)
				{
					if (num >= kjbmmffedic.Length)
					{
						throw new IndexOutOfRangeException();
					}
					bool flag;
					if (!flag)
					{
						Canvas canvas;
						GraphicRaycaster component = canvas.GetComponent<GraphicRaycaster>();
						bool flag2;
						if (!flag2)
						{
							PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
							if (canvas.renderMode != RenderMode.ScreenSpaceOverlay)
							{
							}
							Vector3 v;
							Vector2 <position>k__BackingField = v;
							pointerEventData.<position>k__BackingField = <position>k__BackingField;
							int y = num2;
							pointerEventData.<position>k__BackingField.y = (float)y;
						}
					}
					int num3 = num;
					uint num4;
					num4 += (uint)4;
					Canvas[] kjbmmffedic2 = this.KJBMMFFEDIC;
					num3++;
				}
			}
			throw new NullReferenceException();
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06002FC3 RID: 12227 RVA: 0x0011546C File Offset: 0x0011366C
		// (set) Token: 0x06002F44 RID: 12100 RVA: 0x0011253C File Offset: 0x0011073C
		[Token(Token = "0x1700013A")]
		public CameraClearFlags PHGIKMIPPBE
		{
			[Token(Token = "0x6002FC3")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00")]
			get
			{
				return this._cameraClearFlags;
			}
			[Token(Token = "0x6002F44")]
			[Address(RVA = "0x100E2D0", Offset = "0x100D6D0", VA = "0x1100E2D0")]
			set
			{
				if (this._cameraClearFlags != value)
				{
					this._cameraClearFlags = value;
					Camera cmbehkioilc = this.CMBEHKIOILC;
					bool flag;
					if (flag)
					{
						this.CMBEHKIOILC.clearFlags = (CameraClearFlags)((ulong)0L);
					}
					this.isDirty = true;
				}
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x06002F45 RID: 12101 RVA: 0x00112580 File Offset: 0x00110780
		// (set) Token: 0x06002FA7 RID: 12199 RVA: 0x00114804 File Offset: 0x00112A04
		[Token(Token = "0x17000145")]
		public bool FMKAFGDIKIJ
		{
			[Token(Token = "0x6002F45")]
			[Address(RVA = "0x4A2000", Offset = "0x4A1400", VA = "0x104A2000")]
			get
			{
				return this._sharpen;
			}
			[Token(Token = "0x6002FA7")]
			[Address(RVA = "0x1006090", Offset = "0x1005490", VA = "0x11006090")]
			set
			{
				if (this._sharpen != value)
				{
					this._sharpen = value;
					this.isDirty = true;
				}
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06002F47 RID: 12103 RVA: 0x001125B4 File Offset: 0x001107B4
		// (set) Token: 0x06002FAD RID: 12205 RVA: 0x00114938 File Offset: 0x00112B38
		[Token(Token = "0x1700013C")]
		public bool DFJGPFGCMBP
		{
			[Token(Token = "0x6002F47")]
			[Address(RVA = "0x39FE00", Offset = "0x39F200", VA = "0x1039FE00")]
			get
			{
				return this._prewarm;
			}
			[Token(Token = "0x6002FAD")]
			[Address(RVA = "0x1007BC0", Offset = "0x1006FC0", VA = "0x11007BC0")]
			set
			{
				if (this._prewarm != value)
				{
					this._prewarm = value;
					this.isDirty = true;
				}
			}
		}

		// Token: 0x06002F48 RID: 12104 RVA: 0x001125C8 File Offset: 0x001107C8
		[Token(Token = "0x6002F48")]
		[Address(RVA = "0x100D1C0", Offset = "0x100C5C0", VA = "0x1100D1C0")]
		private void OnPreRender()
		{
			if (this._compositingMethod != ACGIDHEBCNL.UniversalRenderingPipeline && !this.HILGELMCIPD)
			{
				if (Input.GetMouseButtonDown(0))
				{
					this.UpdateUICanvases();
				}
				Camera cmbehkioilc = this.CMBEHKIOILC;
				bool flag;
				if (flag)
				{
					if (this.CMBEHKIOILC.enabled && this._method == IDFFHKJBJCC.Disabled)
					{
						Camera cmbehkioilc2 = this.CMBEHKIOILC;
					}
					if (!this.CMBEHKIOILC.enabled && this._method != IDFFHKJBJCC.Disabled)
					{
						this.CMBEHKIOILC.enabled = true;
					}
				}
				RenderTexture targetTexture = this.mainCamera.targetTexture;
				bool flag2;
				if (flag2 && this._method != IDFFHKJBJCC.Disabled)
				{
					this.ECHKDOOPJKF();
				}
				RenderTexture targetTexture2 = this.mainCamera.targetTexture;
				bool flag3;
				if (flag3)
				{
					this.mainCamera.targetTexture.DiscardContents();
				}
				if (this._compositingMethod == ACGIDHEBCNL.SecondCameraBillboardWorldSpace)
				{
					Material momlcndnjbk = this.MOMLCNDNJBK;
					bool flag4;
					if (flag4)
					{
						Texture mainTexture = this.MOMLCNDNJBK.mainTexture;
						RenderTexture rt = this.PGNEDEJDEKN;
						if (mainTexture != rt)
						{
							Material momlcndnjbk2 = this.MOMLCNDNJBK;
							RenderTexture rt2 = this.PGNEDEJDEKN;
							momlcndnjbk2.mainTexture = rt2;
						}
					}
				}
			}
		}

		// Token: 0x06002F49 RID: 12105 RVA: 0x001126E0 File Offset: 0x001108E0
		[Token(Token = "0x6002F49")]
		[Address(RVA = "0x1008620", Offset = "0x1007A20", VA = "0x11008620")]
		public void RestoreUICanvases()
		{
			Canvas[] kjbmmffedic = this.KJBMMFFEDIC;
			if (kjbmmffedic != 0)
			{
				int num = 0;
				int num2 = 0;
				if (num2 < kjbmmffedic.Length)
				{
					Canvas[] kjbmmffedic2 = this.KJBMMFFEDIC;
					num++;
				}
			}
		}

		// Token: 0x06002F4A RID: 12106 RVA: 0x00112720 File Offset: 0x00110920
		[Token(Token = "0x6002F4A")]
		[Address(RVA = "0x4A7280", Offset = "0x4A6680", VA = "0x104A7280")]
		public bool MHOENABMHPB()
		{
			return this._manageShadows;
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x06002F4B RID: 12107 RVA: 0x00112734 File Offset: 0x00110934
		// (set) Token: 0x06002F8A RID: 12170 RVA: 0x00113D78 File Offset: 0x00111F78
		[Token(Token = "0x17000147")]
		public bool CGOPGJPKGEL
		{
			[Token(Token = "0x6002F4B")]
			[Address(RVA = "0x39EAF0", Offset = "0x39DEF0", VA = "0x1039EAF0")]
			get
			{
				return this._blendWithBackground;
			}
			[Token(Token = "0x6002F8A")]
			[Address(RVA = "0x100E280", Offset = "0x100D680", VA = "0x1100E280")]
			set
			{
				if (this._blendWithBackground != value)
				{
					this._blendWithBackground = value;
					this.CHOJGFJGCOO();
					this.isDirty = true;
				}
			}
		}

		// Token: 0x06002F4C RID: 12108 RVA: 0x00112748 File Offset: 0x00110948
		[Token(Token = "0x6002F4C")]
		[Address(RVA = "0x1009E00", Offset = "0x1009200", VA = "0x11009E00")]
		private void KAGLDAEAEGP(RenderTexture PGNEDEJDEKN)
		{
			bool flag;
			if (!flag)
			{
				if (this.mainCamera.targetTexture == PGNEDEJDEKN)
				{
					Camera camera = this.mainCamera;
					this.MBHEGNJABJI();
				}
				PGNEDEJDEKN.Release();
			}
		}

		// Token: 0x06002F4D RID: 12109 RVA: 0x00112788 File Offset: 0x00110988
		[Token(Token = "0x6002F4D")]
		[Address(RVA = "0x1007A40", Offset = "0x1006E40", VA = "0x11007A40")]
		private void DJACHDFJAHI()
		{
			Camera camera = this.mainCamera;
			bool flag;
			if (flag)
			{
				Camera camera2 = this.mainCamera;
				this.MBHEGNJABJI();
			}
			Camera cmbehkioilc = this.CMBEHKIOILC;
			bool flag2;
			if (flag2)
			{
				this.CMBEHKIOILC.enabled = false;
			}
			GameObject gameObject = this.xFrameBillboardObj;
			bool flag3;
			if (flag3)
			{
				this.xFrameBillboardObj.SetActive(false);
			}
			this.IKCFBKNKPNF();
			this.RestoreUICanvases();
			this.LLJDPBCAGEJ();
		}

		// Token: 0x06002F4E RID: 12110 RVA: 0x001127F8 File Offset: 0x001109F8
		[Token(Token = "0x6002F4E")]
		[Address(RVA = "0x1007140", Offset = "0x1006540", VA = "0x11007140")]
		private Vector3 CKHFDCFHFIP()
		{
			/*
An exception occurred when decompiling this method (06002F4E)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.Vector3 XFrameEffect.XFrameManager::CKHFDCFHFIP()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stfld:native int(Object::m_CachedPtr, ldloc:XFrameManager[exp:Object](this), conv.u8:uint64[exp:native int](ldc.i8:int64[exp:uint64](0))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x06002F4F RID: 12111 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002F4F")]
		[Address(RVA = "0x19BC10", Offset = "0x19B010", VA = "0x1019BC10")]
		public float GMGIFBHGDJD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06002F50 RID: 12112 RVA: 0x00112810 File Offset: 0x00110A10
		[Token(Token = "0x6002F50")]
		[Address(RVA = "0x1005350", Offset = "0x1004750", VA = "0x11005350")]
		public void ABHIOBELCCF(float JEHJNPJOLCO)
		{
			float lodBiasMinimum = this._lodBiasMinimum;
			this._lodBiasMaximum = JEHJNPJOLCO;
			float num = Mathf.Max(0f, 0f);
			this.isDirty = false;
		}

		// Token: 0x06002F51 RID: 12113 RVA: 0x00112844 File Offset: 0x00110A44
		[Token(Token = "0x6002F51")]
		[Address(RVA = "0x1005620", Offset = "0x1004A20", VA = "0x11005620")]
		public bool AKAHNBFMKOL(Vector3 KENLIFEJIPB)
		{
			Canvas[] kjbmmffedic = this.KJBMMFFEDIC;
			if (kjbmmffedic != 0)
			{
				if (this.NNBNGOAFCII == (ulong)0L)
				{
					List<RaycastResult> nnbngoafcii = new List();
					this.NNBNGOAFCII = nnbngoafcii;
				}
				uint num;
				if (num < (uint)kjbmmffedic.Length && num < (uint)kjbmmffedic.Length)
				{
					bool flag;
					if (!flag)
					{
						Canvas canvas;
						GraphicRaycaster component = canvas.GetComponent<GraphicRaycaster>();
						bool flag2;
						if (!flag2)
						{
							PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
							if (canvas.renderMode != RenderMode.ScreenSpaceOverlay)
							{
							}
							Vector3 v;
							Vector2 <position>k__BackingField = v;
							pointerEventData.<position>k__BackingField = <position>k__BackingField;
							uint y = num;
							pointerEventData.<position>k__BackingField.y = (float)y;
							this.NNBNGOAFCII.Clear();
							uint num2;
							if (this.NNBNGOAFCII._size > (int)num2)
							{
								List<RaycastResult> nnbngoafcii2 = this.NNBNGOAFCII;
								bool flag3;
								Selectable selectable;
								if (flag3 && selectable.m_Interactable)
								{
									goto IL_E1;
								}
								num2 += (uint)1;
							}
						}
					}
					uint num3 = num;
					Canvas[] kjbmmffedic2 = this.KJBMMFFEDIC;
					num3 += (uint)1;
					num = num3;
					IL_E1:;
				}
			}
			throw new IndexOutOfRangeException();
		}

		// Token: 0x06002F52 RID: 12114 RVA: 0x00112940 File Offset: 0x00110B40
		[Token(Token = "0x6002F52")]
		[Address(RVA = "0x100C990", Offset = "0x100BD90", VA = "0x1100C990")]
		private void NPJFKOBJHBA()
		{
			GameObject gameObject = this.xFrameCameraObj;
			bool flag;
			if (flag)
			{
				GameObject gameObject2 = this.DEBINOHMMPG("_ReflectionFresnel");
				this.xFrameCameraObj = gameObject2;
				this.CMBEHKIOILC = (ulong)0L;
			}
			GameObject gameObject3 = this.xFrameBillboardObj;
			bool flag2;
			if (flag2)
			{
				GameObject gameObject4 = this.DEBINOHMMPG("_Green_G");
				this.xFrameBillboardObj = gameObject4;
			}
			if (this._method == IDFFHKJBJCC.Disabled || this._compositingMethod == ACGIDHEBCNL.UniversalRenderingPipeline)
			{
				GameObject gameObject5 = this.xFrameCameraObj;
				bool flag3;
				if (flag3)
				{
					this.AEODBONBKCG();
				}
			}
			if (this._method != IDFFHKJBJCC.Disabled && this._compositingMethod != ACGIDHEBCNL.SecondCameraBlit)
			{
				GameObject gameObject6 = this.xFrameCameraObj;
				bool flag4;
				if (flag4)
				{
					GameObject gameObject7 = new GameObject(" Player Online");
					this.xFrameCameraObj = gameObject7;
					this.CMBEHKIOILC = (ulong)0L;
				}
				Camera cmbehkioilc = this.CMBEHKIOILC;
				bool flag5;
				if (flag5)
				{
					Camera component = this.xFrameCameraObj.GetComponent<Camera>();
					this.CMBEHKIOILC = component;
					bool flag6;
					if (flag6)
					{
						Camera cmbehkioilc2 = this.xFrameCameraObj.AddComponent<Camera>();
						this.CMBEHKIOILC = cmbehkioilc2;
					}
				}
				FlareLayer component2 = this.xFrameCameraObj.GetComponent<FlareLayer>();
				bool flag7;
				if (flag7)
				{
					FlareLayer flareLayer = this.xFrameCameraObj.AddComponent<FlareLayer>();
				}
				ACGIDHEBCNL compositingMethod = this._compositingMethod;
				if (compositingMethod == ACGIDHEBCNL.SecondCameraBillboardWorldSpace)
				{
					this.JGFEAHOIHAO();
					this.isDirty = true;
					return;
				}
				if (compositingMethod == (ACGIDHEBCNL)5)
				{
					this.ANEMINMOBCB();
				}
				this.isDirty = true;
			}
		}

		// Token: 0x06002F53 RID: 12115 RVA: 0x00112A8C File Offset: 0x00110C8C
		[Token(Token = "0x6002F53")]
		[Address(RVA = "0x100DBB0", Offset = "0x100CFB0", VA = "0x1100DBB0")]
		public void UpdateUICanvas(Canvas AIMJJKFJLDH)
		{
			bool flag;
			while (!flag)
			{
				if (AIMJJKFJLDH.renderMode == RenderMode.WorldSpace)
				{
					goto IL_31;
				}
				if (AIMJJKFJLDH.renderMode == RenderMode.ScreenSpaceCamera)
				{
					Camera worldCamera = AIMJJKFJLDH.worldCamera;
					Camera y = this.mainCamera;
					if (worldCamera == y)
					{
						goto IL_31;
					}
				}
				IL_43:
				Camera worldCamera2 = AIMJJKFJLDH.worldCamera;
				Camera y2 = this.mainCamera;
				if (!(worldCamera2 == y2))
				{
					Camera worldCamera3 = AIMJJKFJLDH.worldCamera;
					bool flag2;
					if (!flag2 && AIMJJKFJLDH.renderMode != RenderMode.ScreenSpaceOverlay)
					{
						break;
					}
				}
				GraphicRaycaster component = AIMJJKFJLDH.GetComponent<GraphicRaycaster>();
				bool flag3;
				if (flag3)
				{
					break;
				}
				GraphicRaycasterProxy component2 = AIMJJKFJLDH.GetComponent<GraphicRaycasterProxy>();
				bool flag4;
				if (flag4)
				{
					AIMJJKFJLDH.gameObject.AddComponent<GraphicRaycasterProxy>().xframe = this;
					break;
				}
				continue;
				IL_31:
				float mniepjmjdeg = this.MNIEPJMJDEG;
				AIMJJKFJLDH.scaleFactor = 0f;
				goto IL_43;
			}
		}

		// Token: 0x06002F54 RID: 12116 RVA: 0x00112B44 File Offset: 0x00110D44
		[Token(Token = "0x6002F54")]
		[Address(RVA = "0x1008DB0", Offset = "0x10081B0", VA = "0x11008DB0")]
		public bool IsPointerOverUIButton(Vector3 KENLIFEJIPB)
		{
			Canvas[] kjbmmffedic = this.KJBMMFFEDIC;
			if (kjbmmffedic != 0)
			{
				if (this.NNBNGOAFCII == (ulong)0L)
				{
					List<RaycastResult> nnbngoafcii = new List();
					this.NNBNGOAFCII = nnbngoafcii;
				}
				int num = 0;
				int num2 = 0;
				if (num2 < kjbmmffedic.Length)
				{
					if (num < kjbmmffedic.Length)
					{
						bool flag;
						if (!flag)
						{
							Canvas canvas;
							GraphicRaycaster component = canvas.GetComponent<GraphicRaycaster>();
							bool flag2;
							if (!flag2)
							{
								PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
								if (canvas.renderMode != RenderMode.ScreenSpaceOverlay)
								{
								}
								Vector3 v;
								Vector2 <position>k__BackingField = v;
								pointerEventData.<position>k__BackingField = <position>k__BackingField;
								int y = num2;
								pointerEventData.<position>k__BackingField.y = (float)y;
								this.NNBNGOAFCII.Clear();
								int size = this.NNBNGOAFCII._size;
								int num3 = 0;
								if (size > 0)
								{
									List<RaycastResult> nnbngoafcii2 = this.NNBNGOAFCII;
									bool flag3;
									Selectable selectable;
									if (flag3 && selectable.m_Interactable)
									{
										goto IL_E9;
									}
									num3++;
								}
							}
						}
						int num4 = num;
						Canvas[] kjbmmffedic2 = this.KJBMMFFEDIC;
						num4++;
					}
				}
			}
			IL_E9:
			throw new IndexOutOfRangeException();
		}

		// Token: 0x06002F55 RID: 12117 RVA: 0x00112C48 File Offset: 0x00110E48
		[Token(Token = "0x6002F55")]
		[Address(RVA = "0x1008D80", Offset = "0x1008180", VA = "0x11008D80")]
		public void IMGALPJFPOF(float JEHJNPJOLCO)
		{
			this._lodBiasMinimum = JEHJNPJOLCO;
			this.isDirty = true;
		}

		// Token: 0x06002F56 RID: 12118 RVA: 0x00112C64 File Offset: 0x00110E64
		[Token(Token = "0x6002F56")]
		[Address(RVA = "0x100A3F0", Offset = "0x10097F0", VA = "0x1100A3F0")]
		private void LBBPANPHGJD()
		{
			bool flag = Input.GetMouseButtonDown(0);
			flag = Input.GetMouseButtonUp(1);
			Camera camera = this.mainCamera;
			Vector2 mousePosition = Input.mousePosition;
			Vector3 vector;
			float z = vector.z;
			Vector3 vector2;
			float z2 = vector2.z;
			Vector3 vector3;
			float z3 = vector3.z;
			bool flag2;
			if (flag2)
			{
				Collider collider;
				GameObject gameObject = collider.gameObject;
				if (flag)
				{
					return;
				}
				if (flag)
				{
					gameObject.SendMessage("Player", (SendMessageOptions)((ulong)1L));
					PointerEventData pointerEventData;
					pointerEventData.<button>k__BackingField = (PointerEventData.InputButton)((ulong)0L);
					gameObject.SendMessage("_Red_C", pointerEventData, (SendMessageOptions)((ulong)1L));
				}
			}
		}

		// Token: 0x06002F57 RID: 12119 RVA: 0x00112CF0 File Offset: 0x00110EF0
		[Token(Token = "0x6002F57")]
		[Address(RVA = "0x10079E0", Offset = "0x1006DE0", VA = "0x110079E0")]
		public void DHDMHHLAEMN(bool JEHJNPJOLCO)
		{
			if (this._manageLODBias != JEHJNPJOLCO)
			{
				this._manageLODBias = JEHJNPJOLCO;
				if (Application.isPlaying && !this._manageLODBias && this.CDILHNBLAIA > 1269f)
				{
					QualitySettings.lodBias = 0f;
				}
				this.isDirty = true;
			}
		}

		// Token: 0x06002F58 RID: 12120 RVA: 0x00112D3C File Offset: 0x00110F3C
		[Token(Token = "0x6002F58")]
		[Address(RVA = "0x2232E0", Offset = "0x2226E0", VA = "0x102232E0")]
		public int LDLPHAOHFEL()
		{
			return this.GFNJDOGPGCB;
		}

		// Token: 0x06002F59 RID: 12121 RVA: 0x00112D50 File Offset: 0x00110F50
		[Token(Token = "0x6002F59")]
		[Address(RVA = "0x100DA30", Offset = "0x100CE30", VA = "0x1100DA30")]
		public Ray ScreenPointToRay(Camera PENOLHJOHED, Vector3 EINMEHMIECD)
		{
			Vector3 vector;
			float z = vector.z;
			throw new NullReferenceException();
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x06002FB8 RID: 12216 RVA: 0x00114F38 File Offset: 0x00113138
		// (set) Token: 0x06002F5A RID: 12122 RVA: 0x00112D6C File Offset: 0x00110F6C
		[Token(Token = "0x1700013D")]
		public int HDOHPJBBAKI
		{
			[Token(Token = "0x6002FB8")]
			[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0")]
			get
			{
				return this._niceFPS;
			}
			[Token(Token = "0x6002F5A")]
			[Address(RVA = "0x100E840", Offset = "0x100DC40", VA = "0x1100E840")]
			set
			{
				if (this._niceFPS != value)
				{
					if (this._method != IDFFHKJBJCC.AdaptativeDownsampling)
					{
					}
					int targetFPS = this._targetFPS;
					int niceFPS = Mathf.Clamp(value, targetFPS, 120);
					this._niceFPS = niceFPS;
					this.LADDCNCHIPN();
					this.isDirty = true;
				}
			}
		}

		// Token: 0x06002F5B RID: 12123 RVA: 0x00112DB0 File Offset: 0x00110FB0
		[Token(Token = "0x6002F5B")]
		[Address(RVA = "0x1009EF0", Offset = "0x10092F0", VA = "0x11009EF0")]
		public void KAPNGIJECBA(float JEHJNPJOLCO)
		{
			this._manageShadowsMinDistance = JEHJNPJOLCO;
			this.isDirty = true;
		}

		// Token: 0x06002F5C RID: 12124 RVA: 0x00112DCC File Offset: 0x00110FCC
		[Token(Token = "0x6002F5C")]
		[Address(RVA = "0x1007B80", Offset = "0x1006F80", VA = "0x11007B80")]
		private void DJMGDDJIJPI()
		{
			this.AEODBONBKCG();
		}

		// Token: 0x06002F5D RID: 12125 RVA: 0x00112DE0 File Offset: 0x00110FE0
		[Token(Token = "0x6002F5D")]
		[Address(RVA = "0x100C8E0", Offset = "0x100BCE0", VA = "0x1100C8E0")]
		private RenderTexture NMNAEBADCJJ(int BKMLEJIECFG, int KBDHIDGLDKI)
		{
			RenderTexture renderTexture = new RenderTexture(BKMLEJIECFG, KBDHIDGLDKI, 24, (RenderTextureFormat)((ulong)0L));
			renderTexture.isPowerOfTwo = false;
			renderTexture.hideFlags = (HideFlags)((ulong)52L);
			int num = 0;
			bool value__ = this._filtering == (COAJEKDNOKI)num;
			FilterMode filterMode;
			filterMode.value__ = (value__ ? 1 : 0);
			renderTexture.filterMode = filterMode;
			renderTexture.wrapMode = (TextureWrapMode)((ulong)1L);
			if (this._antialias > 1)
			{
				int antiAliasing = this.JGDBGFJENIP();
				renderTexture.antiAliasing = antiAliasing;
			}
			bool flag = renderTexture.Create();
			return renderTexture;
		}

		// Token: 0x06002F5E RID: 12126 RVA: 0x00112E58 File Offset: 0x00111058
		[Token(Token = "0x6002F5E")]
		[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
		public COAJEKDNOKI PEIBAKNGJJK()
		{
			return this._filtering;
		}

		// Token: 0x06002F5F RID: 12127 RVA: 0x00112E6C File Offset: 0x0011106C
		[Token(Token = "0x6002F5F")]
		[Address(RVA = "0x1008620", Offset = "0x1007A20", VA = "0x11008620")]
		public void FHNMCDMPHKH()
		{
			Canvas[] kjbmmffedic = this.KJBMMFFEDIC;
			if (kjbmmffedic != 0)
			{
				int num = 0;
				int num2 = 0;
				if (num2 < kjbmmffedic.Length)
				{
					Canvas[] kjbmmffedic2 = this.KJBMMFFEDIC;
					num++;
				}
			}
		}

		// Token: 0x06002F60 RID: 12128 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002F60")]
		[Address(RVA = "0x10074C0", Offset = "0x10068C0", VA = "0x110074C0")]
		private void DAJCKMGHKNP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06002F61 RID: 12129 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002F61")]
		[Address(RVA = "0x19BC10", Offset = "0x19B010", VA = "0x1019BC10")]
		public float HOGPHOPPLHK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x06002F62 RID: 12130 RVA: 0x00112EAC File Offset: 0x001110AC
		// (set) Token: 0x06002F95 RID: 12181 RVA: 0x001140EC File Offset: 0x001122EC
		[Token(Token = "0x17000148")]
		public bool HEPFPBJMOJN
		{
			[Token(Token = "0x6002F62")]
			[Address(RVA = "0x3008F0", Offset = "0x2FFCF0", VA = "0x103008F0")]
			get
			{
				return this._reducePixelLights;
			}
			[Token(Token = "0x6002F95")]
			[Address(RVA = "0x100E8E0", Offset = "0x100DCE0", VA = "0x1100E8E0")]
			set
			{
				if (this._reducePixelLights != value)
				{
					this._reducePixelLights = value;
					if (Application.isPlaying && !this._reducePixelLights)
					{
						int nhceiiniaif = this.NHCEIINIAIF;
						if (nhceiiniaif > 0)
						{
							QualitySettings.pixelLightCount = nhceiiniaif;
						}
					}
					this.isDirty = true;
				}
			}
		}

		// Token: 0x06002F63 RID: 12131 RVA: 0x00112EC0 File Offset: 0x001110C0
		[Token(Token = "0x6002F63")]
		[Address(RVA = "0x1007DE0", Offset = "0x10071E0", VA = "0x11007DE0")]
		private void ECHKDOOPJKF()
		{
			Camera camera = this.mainCamera;
			bool flag;
			if (!flag)
			{
				if (this._compositingMethod != ACGIDHEBCNL.UniversalRenderingPipeline)
				{
					if (this.HILGELMCIPD != flag)
					{
						return;
					}
					IDFFHKJBJCC idffhkjbjcc = this._method;
					int num = 0;
					idffhkjbjcc -= num;
					if (this.HILGELMCIPD != flag)
					{
						if (this.HILGELMCIPD != flag)
						{
							if (this.HILGELMCIPD != flag)
							{
								goto IL_103;
							}
							RenderTexture renderTexture = this.CPEHOFOALPJ();
							bool flag2;
							if (!flag2)
							{
								goto IL_103;
							}
							if (this.CEIBHBGAAMI)
							{
							}
							float downsampling = this._downsampling;
							this.MNIEPJMJDEG = downsampling;
							float aspect = this.mainCamera.aspect;
							this.mainCamera.aspect = 0f;
							this.KCAKHGPFLEH(0f);
						}
						RenderTexture renderTexture2 = this.NKBDDBJDLPO();
						bool flag3;
						if (flag3)
						{
							if (this.CEIBHBGAAMI)
							{
							}
							float downsampling2 = this._downsampling;
							this.MNIEPJMJDEG = downsampling2;
							float aspect2 = this.mainCamera.aspect;
							this.mainCamera.aspect = 0f;
							this.KCAKHGPFLEH(0f);
						}
						IL_103:
						if (this.mainCamera.targetTexture != this)
						{
							Camera camera2 = this.mainCamera;
							this.UpdateUICanvases();
							return;
						}
						return;
					}
					else
					{
						RenderTexture targetTexture = this.mainCamera.targetTexture;
						bool flag4;
						if (flag4)
						{
							float mbplcmiopnn = this.MBPLCMIOPNN;
							float mniepjmjdeg = this.MNIEPJMJDEG;
						}
						float mbplcmiopnn2 = this.MBPLCMIOPNN;
						float downsamplingMax = this._downsamplingMax;
						this.MBHEGNJABJI();
						RenderTexture renderTexture3 = this.ANGELBINNPP();
					}
				}
				this._method = (IDFFHKJBJCC)((ulong)1L);
				if (flag)
				{
					float mbplcmiopnn3 = this.MBPLCMIOPNN;
					float mniepjmjdeg2 = this.MNIEPJMJDEG;
					float mbplcmiopnn4 = this.MBPLCMIOPNN;
					float downsamplingMax2 = this._downsamplingMax;
					float num2 = Mathf.Min(0f, 0f);
					PropertyInfo fodoikdpfpj = this.FODOIKDPFPJ;
					float mniepjmjdeg3 = mbplcmiopnn4;
					this.MNIEPJMJDEG = mniepjmjdeg3;
					RenderPipelineAsset cpdjdlefalj = this.CPDJDLEFALJ;
				}
			}
		}

		// Token: 0x06002F64 RID: 12132 RVA: 0x001130B0 File Offset: 0x001112B0
		[Token(Token = "0x6002F64")]
		[Address(RVA = "0x100DDE0", Offset = "0x100D1E0", VA = "0x1100DDE0")]
		public void UpdateUICanvases()
		{
			this.RestoreUICanvases();
			Canvas[] array = UnityEngine.Object.FindObjectsOfType<Canvas>();
			this.KJBMMFFEDIC = array;
			int num = 0;
			int num2 = 0;
			if (num2 < array.Length)
			{
				Canvas[] kjbmmffedic = this.KJBMMFFEDIC;
				num++;
			}
		}

		// Token: 0x06002F65 RID: 12133 RVA: 0x001130F8 File Offset: 0x001112F8
		[Token(Token = "0x6002F65")]
		[Address(RVA = "0x1008B50", Offset = "0x1007F50", VA = "0x11008B50")]
		public bool IsPointerOverGameObject(Camera PENOLHJOHED, Vector3 KENLIFEJIPB)
		{
			Vector3 vector;
			float z = vector.z;
			bool result;
			return result;
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x06002FA8 RID: 12200 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002F66 RID: 12134 RVA: 0x00113114 File Offset: 0x00111314
		[Token(Token = "0x1700014A")]
		public float NJAJMMAPDBE
		{
			[Token(Token = "0x6002FA8")]
			[Address(RVA = "0x1A2620", Offset = "0x1A1A20", VA = "0x101A2620")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002F66")]
			[Address(RVA = "0x1008D80", Offset = "0x1008180", VA = "0x11008D80")]
			set
			{
				this._lodBiasMinimum = value;
				this.isDirty = true;
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06002F72 RID: 12146 RVA: 0x00113660 File Offset: 0x00111860
		// (set) Token: 0x06002F67 RID: 12135 RVA: 0x00113130 File Offset: 0x00111330
		[Token(Token = "0x17000150")]
		public bool NKLBCDGAEHC
		{
			[Token(Token = "0x6002F72")]
			[Address(RVA = "0x2DD180", Offset = "0x2DC580", VA = "0x102DD180")]
			get
			{
				return this._showFPS;
			}
			[Token(Token = "0x6002F67")]
			[Address(RVA = "0x100E930", Offset = "0x100DD30", VA = "0x1100E930")]
			set
			{
				if (this._showFPS != value)
				{
					this._showFPS = value;
					this.EMGCCOAHOJI();
					this.isDirty = true;
				}
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x06002F68 RID: 12136 RVA: 0x0011315C File Offset: 0x0011135C
		[Token(Token = "0x17000156")]
		public static XFrameManager BCKIFBDNPEI
		{
			[Token(Token = "0x6002F68")]
			[Address(RVA = "0x100DF80", Offset = "0x100D380", VA = "0x1100DF80")]
			get
			{
				XFrameManager jeoindionnp = XFrameManager.JEOINDIONNP;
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
						XFrameManager jeoindionnp2;
						XFrameManager.JEOINDIONNP = jeoindionnp2;
						bool flag2;
						if (!flag2)
						{
							num++;
						}
					}
				}
				return XFrameManager.JEOINDIONNP;
			}
		}

		// Token: 0x06002F6A RID: 12138 RVA: 0x001131D8 File Offset: 0x001113D8
		[Token(Token = "0x6002F6A")]
		[Address(RVA = "0x100A060", Offset = "0x1009460", VA = "0x1100A060")]
		public void KCBJPIMAOCD(ACGIDHEBCNL JEHJNPJOLCO)
		{
			if (this._compositingMethod != JEHJNPJOLCO)
			{
				this._compositingMethod = JEHJNPJOLCO;
				this.PNCDCMEKLJC();
				this.AEODBONBKCG();
				this.NPJFKOBJHBA();
				this.isDirty = true;
			}
		}

		// Token: 0x06002F6B RID: 12139 RVA: 0x00113210 File Offset: 0x00111410
		[Token(Token = "0x6002F6B")]
		[Address(RVA = "0x1007C60", Offset = "0x1007060", VA = "0x11007C60")]
		private void MBHEGNJABJI()
		{
			int height = Screen.height;
			Camera camera = this.mainCamera;
			Rect rect;
			float height2 = rect.height;
			if (rect > 0)
			{
				int num = this.HAAKJBOONFB();
				int num2 = this.GAJCGIHCHPI;
				float aspect = this.mainCamera.aspect;
				Camera camera2 = this.mainCamera;
			}
		}

		// Token: 0x06002F6C RID: 12140 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002F6C")]
		[Address(RVA = "0x1A25D0", Offset = "0x1A19D0", VA = "0x101A25D0")]
		public float FHDJBDJHAID()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06002F6D RID: 12141 RVA: 0x00113268 File Offset: 0x00111468
		[Token(Token = "0x6002F6D")]
		[Address(RVA = "0x100B6B0", Offset = "0x100AAB0", VA = "0x1100B6B0")]
		private void LateUpdate()
		{
			if (this.enableClickEvents)
			{
				this.MNPOHEMNKLB();
			}
			if (this._compositingMethod != ACGIDHEBCNL.UniversalRenderingPipeline)
			{
				if (this._niceFPSEnabled && Application.isPlaying)
				{
					RenderTexture targetTexture = this.mainCamera.targetTexture;
					bool flag;
					if (flag)
					{
					}
					float time = Time.time;
					this.KPMHABCBHPC = time;
					float time2 = Time.time;
					float kpmhabcbhpc = this.KPMHABCBHPC;
					this.HILGELMCIPD = flag;
					if (!flag)
					{
						goto IL_D2;
					}
					RenderTexture targetTexture2 = this.mainCamera.targetTexture;
					bool flag2;
					if (flag2)
					{
						Camera camera = this.mainCamera;
						this.MBHEGNJABJI();
						Camera cmbehkioilc = this.CMBEHKIOILC;
						bool flag3;
						if (flag3)
						{
							this.CMBEHKIOILC.enabled = false;
						}
						GameObject gameObject = this.xFrameBillboardObj;
						bool flag4;
						if (flag4)
						{
							this.xFrameBillboardObj.SetActive(false);
						}
						this.RestoreUICanvases();
						this.MNIEPJMJDEG = 1f;
					}
				}
				this.HILGELMCIPD = false;
				IL_D2:
				if (!this.HILGELMCIPD)
				{
					if (this._method != IDFFHKJBJCC.Disabled)
					{
						GameObject gameObject2 = this.xFrameCameraObj;
						bool flag5;
						if (!flag5)
						{
							if (this._compositingMethod == ACGIDHEBCNL.SecondCameraBlit)
							{
								goto IL_110;
							}
							GameObject gameObject3 = this.xFrameBillboardObj;
							bool flag6;
							if (!flag6)
							{
								goto IL_110;
							}
						}
						this.CHOJGFJGCOO();
					}
					IL_110:
					Camera cmbehkioilc2 = this.CMBEHKIOILC;
					bool flag7;
					if (flag7 && !this.CMBEHKIOILC.enabled)
					{
						PostFrameCompositor defoeaodhdo = this.DEFOEAODHDO;
						bool flag8;
						if (flag8)
						{
							this.DEFOEAODHDO.xFrameManager = this;
						}
						this.CMBEHKIOILC.enabled = true;
					}
					GameObject gameObject4 = this.xFrameBillboardObj;
					bool flag9;
					if (flag9 && !this.xFrameBillboardObj.activeSelf)
					{
						this.xFrameBillboardObj.SetActive(true);
					}
				}
			}
			if (Application.isPlaying)
			{
				int cfpmeeanckd = this.CFPMEEANCKD;
				int cfpmeeanckd2 = cfpmeeanckd + 1;
				this.CFPMEEANCKD = cfpmeeanckd2;
				float z;
				float num;
				if (cfpmeeanckd > 5)
				{
					z = this.mainCamera.transform.rotation.eulerAngles.z;
					Vector3 position = this.mainCamera.transform.position;
					bool flag10;
					if (flag10)
					{
						goto IL_25D;
					}
					num = z;
					bool flag11;
					if (flag11)
					{
						goto IL_261;
					}
					this.CEIBHBGAAMI = true;
				}
				float time3 = Time.time;
				float dehkmiijanl = this.DEHKMIIJANL;
				if (z <= dehkmiijanl)
				{
					return;
				}
				this.HDFDNOKFNIG = (int)((ulong)0L);
				this.DEHKMIIJANL = dehkmiijanl;
				this.GFNJDOGPGCB = (int)num;
				if (this._method == IDFFHKJBJCC.Disabled)
				{
					goto IL_2EC;
				}
				int num2 = this._targetFPS;
				float mbplcmiopnn = this.MBPLCMIOPNN;
				if (num >= (float)num2)
				{
					goto IL_2A6;
				}
				float fpsChangeSpeedDown = this._fpsChangeSpeedDown;
				num2 -= (int)num;
				float num3 = Mathf.Min(0f, 0f);
				IL_25D:
				float num4 = fpsChangeSpeedDown;
				IL_261:
				Camera camera2 = this.mainCamera;
				this.CEIBHBGAAMI = false;
				float z2 = camera2.transform.position.z;
				this.AKADANAFNDE.z = z2;
				this.DLIAMJGNAEN.z = num4;
				this.CFPMEEANCKD = (int)((ulong)0L);
				IL_2A6:
				float fpsChangeSpeedUp = this._fpsChangeSpeedUp;
				num4 -= (float)num2;
				float num5 = Mathf.Min(0f, z2);
				float mbplcmiopnn2 = fpsChangeSpeedUp;
				this.MBPLCMIOPNN = mbplcmiopnn2;
				if (this.CEIBHBGAAMI)
				{
				}
				float downsampling = this._downsampling;
				IL_2EC:
				if (this._reducePixelLights)
				{
					int nhceiiniaif = this.NHCEIINIAIF;
					if (QualitySettings.pixelLightCount != nhceiiniaif)
					{
						QualitySettings.pixelLightCount = nhceiiniaif;
					}
				}
				if (this._manageLODBias)
				{
					float mbplcmiopnn3 = this.MBPLCMIOPNN;
					float lodBiasMinimum = this._lodBiasMinimum;
					float lodBiasMaximum = this._lodBiasMaximum;
					float num6 = Mathf.Lerp(0f, 0f, 0f);
					float cdilhnblaia = this.CDILHNBLAIA;
					float lodBias = QualitySettings.lodBias;
					QualitySettings.lodBias = (float)cfpmeeanckd;
				}
				if (this._manageShadows)
				{
					this.LBIACCPJEDL();
					this.ECHKDOOPJKF();
					return;
				}
			}
			else
			{
				this.MNIEPJMJDEG = 0f;
				this.MBPLCMIOPNN = 1f;
				this.CEIBHBGAAMI = true;
			}
			this.ECHKDOOPJKF();
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x06002F6F RID: 12143 RVA: 0x0011361C File Offset: 0x0011181C
		[Token(Token = "0x17000159")]
		public RenderTexture PGNEDEJDEKN
		{
			[Token(Token = "0x6002F6F")]
			[Address(RVA = "0x100E0D0", Offset = "0x100D4D0", VA = "0x1100E0D0")]
			get
			{
				Camera camera = this.mainCamera;
				bool flag;
				if (!flag)
				{
					Camera camera2 = this.mainCamera;
					return camera.targetTexture;
				}
				throw new NullReferenceException();
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06002F70 RID: 12144 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002F9A RID: 12186 RVA: 0x0011451C File Offset: 0x0011271C
		[Token(Token = "0x17000142")]
		public float KALJBKBDBMN
		{
			[Token(Token = "0x6002F70")]
			[Address(RVA = "0x1A2630", Offset = "0x1A1A30", VA = "0x101A2630")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002F9A")]
			[Address(RVA = "0x100E3E0", Offset = "0x100D7E0", VA = "0x1100E3E0")]
			set
			{
				float num = this.COCANNJILEP(0f);
				this.isDirty = true;
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x06002F71 RID: 12145 RVA: 0x0011364C File Offset: 0x0011184C
		// (set) Token: 0x06002FAB RID: 12203 RVA: 0x001148C0 File Offset: 0x00112AC0
		[Token(Token = "0x17000151")]
		public bool BPOOEJMBFGM
		{
			[Token(Token = "0x6002F71")]
			[Address(RVA = "0x100E160", Offset = "0x100D560", VA = "0x1100E160")]
			get
			{
				return this._showQuality;
			}
			[Token(Token = "0x6002FAB")]
			[Address(RVA = "0x1008480", Offset = "0x1007880", VA = "0x11008480")]
			set
			{
				if (this._showQuality != value)
				{
					this._showQuality = value;
					this.EMGCCOAHOJI();
					this.isDirty = true;
				}
			}
		}

		// Token: 0x06002F73 RID: 12147 RVA: 0x00113674 File Offset: 0x00111874
		[Token(Token = "0x6002F73")]
		[Address(RVA = "0x1006E60", Offset = "0x1006260", VA = "0x11006E60")]
		private void CHOJGFJGCOO()
		{
			GameObject gameObject = this.xFrameCameraObj;
			bool flag;
			if (flag)
			{
				GameObject gameObject2 = this.DEBINOHMMPG("XFrameCameraInstanced");
				this.xFrameCameraObj = gameObject2;
				this.CMBEHKIOILC = (ulong)0L;
			}
			GameObject gameObject3 = this.xFrameBillboardObj;
			bool flag2;
			if (flag2)
			{
				GameObject gameObject4 = this.DEBINOHMMPG("XFrameBillboardInstanced");
				this.xFrameBillboardObj = gameObject4;
			}
			if (this._method == IDFFHKJBJCC.Disabled || this._compositingMethod == ACGIDHEBCNL.UniversalRenderingPipeline)
			{
				GameObject gameObject5 = this.xFrameCameraObj;
				bool flag3;
				if (flag3)
				{
					this.AEODBONBKCG();
				}
			}
			if (this._method != IDFFHKJBJCC.Disabled && this._compositingMethod != ACGIDHEBCNL.UniversalRenderingPipeline)
			{
				GameObject gameObject6 = this.xFrameCameraObj;
				bool flag4;
				if (flag4)
				{
					GameObject gameObject7 = new GameObject("XFrameCameraInstanced");
					this.xFrameCameraObj = gameObject7;
					this.CMBEHKIOILC = (ulong)0L;
				}
				Camera cmbehkioilc = this.CMBEHKIOILC;
				bool flag5;
				if (flag5)
				{
					Camera component = this.xFrameCameraObj.GetComponent<Camera>();
					this.CMBEHKIOILC = component;
					bool flag6;
					if (flag6)
					{
						Camera cmbehkioilc2 = this.xFrameCameraObj.AddComponent<Camera>();
						this.CMBEHKIOILC = cmbehkioilc2;
					}
				}
				FlareLayer component2 = this.xFrameCameraObj.GetComponent<FlareLayer>();
				bool flag7;
				if (flag7)
				{
					FlareLayer flareLayer = this.xFrameCameraObj.AddComponent<FlareLayer>();
				}
				ACGIDHEBCNL compositingMethod = this._compositingMethod;
				if (compositingMethod == ACGIDHEBCNL.SecondCameraBillboardWorldSpace)
				{
					this.JGFEAHOIHAO();
					this.isDirty = true;
					return;
				}
				if (compositingMethod == ACGIDHEBCNL.SecondCameraBlit)
				{
					this.CAOFNIHGLLG();
				}
				this.isDirty = true;
			}
		}

		// Token: 0x06002F74 RID: 12148 RVA: 0x001137C0 File Offset: 0x001119C0
		[Token(Token = "0x6002F74")]
		[Address(RVA = "0x39EAF0", Offset = "0x39DEF0", VA = "0x1039EAF0")]
		public bool PKFMLJIECFI()
		{
			return this._blendWithBackground;
		}

		// Token: 0x06002F75 RID: 12149 RVA: 0x001137D4 File Offset: 0x001119D4
		[Token(Token = "0x6002F75")]
		[Address(RVA = "0x1008B20", Offset = "0x1007F20", VA = "0x11008B20")]
		public void HHNMBGLFMHH(bool JEHJNPJOLCO)
		{
			if (this._blendWithBackground != JEHJNPJOLCO)
			{
				this._blendWithBackground = JEHJNPJOLCO;
				this.NPJFKOBJHBA();
				this.isDirty = false;
			}
		}

		// Token: 0x06002F76 RID: 12150 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002F76")]
		[Address(RVA = "0x8E96D0", Offset = "0x8E8AD0", VA = "0x108E96D0")]
		public float PKDBODLBBOF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06002F78 RID: 12152 RVA: 0x00113814 File Offset: 0x00111A14
		[Token(Token = "0x6002F78")]
		[Address(RVA = "0x100AC70", Offset = "0x100A070", VA = "0x1100AC70")]
		private void LLJDPBCAGEJ()
		{
			if (this.JHHFHFOKPHC == (ulong)0L)
			{
				RenderTexture[] jhhfhfokphc = new RenderTexture[10];
				this.JHHFHFOKPHC = jhhfhfokphc;
				return;
			}
			Camera camera = this.mainCamera;
			bool flag;
			if (flag)
			{
				Camera camera2 = this.mainCamera;
				this.MBHEGNJABJI();
			}
			RenderTexture[] jhhfhfokphc2 = this.JHHFHFOKPHC;
			int num = 0;
			int num2 = 0;
			if (num2 < jhhfhfokphc2.Length)
			{
				RenderTexture[] jhhfhfokphc3 = this.JHHFHFOKPHC;
				if (num >= jhhfhfokphc3.Length)
				{
					throw new IndexOutOfRangeException();
				}
				num++;
				RenderTexture[] jhhfhfokphc4 = this.JHHFHFOKPHC;
			}
		}

		// Token: 0x06002F79 RID: 12153 RVA: 0x001138A0 File Offset: 0x00111AA0
		[Token(Token = "0x6002F79")]
		[Address(RVA = "0x1008B00", Offset = "0x1007F00", VA = "0x11008B00")]
		private void HDLBGJIELEM()
		{
		}

		// Token: 0x06002F7A RID: 12154 RVA: 0x001138B0 File Offset: 0x00111AB0
		[Token(Token = "0x6002F7A")]
		[Address(RVA = "0x1008A50", Offset = "0x1007E50", VA = "0x11008A50")]
		private int HAAKJBOONFB()
		{
			int width = Screen.width;
			Camera camera = this.mainCamera;
			Rect rect;
			float width2 = rect.width;
			throw new NullReferenceException();
		}

		// Token: 0x06002F7B RID: 12155 RVA: 0x001138D8 File Offset: 0x00111AD8
		[Token(Token = "0x6002F7B")]
		[Address(RVA = "0x1009F20", Offset = "0x1009320", VA = "0x11009F20")]
		private void KCAKHGPFLEH(float KGPMIHBFBED)
		{
			GameObject gameObject = this.xFrameBillboardObj;
			bool flag;
			if (flag)
			{
				Vector3 localScale;
				this.xFrameBillboardObj.transform.localScale = localScale;
				Camera cmbehkioilc = this.CMBEHKIOILC;
				bool flag2;
				if (flag2)
				{
					this.CMBEHKIOILC.aspect = 0f;
				}
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06002F98 RID: 12184 RVA: 0x001144F4 File Offset: 0x001126F4
		// (set) Token: 0x06002F7C RID: 12156 RVA: 0x00113928 File Offset: 0x00111B28
		[Token(Token = "0x17000138")]
		public COAJEKDNOKI FCEEBGOMOHE
		{
			[Token(Token = "0x6002F98")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return this._filtering;
			}
			[Token(Token = "0x6002F7C")]
			[Address(RVA = "0x100E420", Offset = "0x100D820", VA = "0x1100E420")]
			set
			{
				if (this._filtering != value)
				{
					this._filtering = value;
					this.LLJDPBCAGEJ();
					this.LADDCNCHIPN();
					this.MNIEPJMJDEG = 0f;
					this.ECHKDOOPJKF();
					this.isDirty = true;
				}
			}
		}

		// Token: 0x06002F7D RID: 12157 RVA: 0x0011396C File Offset: 0x00111B6C
		[Token(Token = "0x6002F7D")]
		[Address(RVA = "0x100DAB0", Offset = "0x100CEB0", VA = "0x1100DAB0")]
		private void Start()
		{
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			int pixelLightCount = QualitySettings.pixelLightCount;
			this.NHCEIINIAIF = pixelLightCount;
			int vSyncCount = QualitySettings.vSyncCount;
			this.PEPFJFFPOFP = vSyncCount;
			int targetFrameRate = Application.targetFrameRate;
			this.PDADFBKHBPH = targetFrameRate;
			if (targetFrameRate == 0)
			{
				float shadowDistance = QualitySettings.shadowDistance;
			}
			PropertyInfo ccbmjaaicam = this.CCBMJAAICAM;
			this.JNJCNHFADOO = ccbmjaaicam;
			float lodBias = QualitySettings.lodBias;
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x06002FC1 RID: 12225 RVA: 0x001151E8 File Offset: 0x001133E8
		// (set) Token: 0x06002F7E RID: 12158 RVA: 0x001139D0 File Offset: 0x00111BD0
		[Token(Token = "0x17000152")]
		public int KIFNMEGHLOO
		{
			[Token(Token = "0x6002FC1")]
			[Address(RVA = "0x1FDED0", Offset = "0x1FD2D0", VA = "0x101FDED0")]
			get
			{
				return this._fpsFontSize;
			}
			[Token(Token = "0x6002F7E")]
			[Address(RVA = "0x100E5D0", Offset = "0x100D9D0", VA = "0x1100E5D0")]
			set
			{
				if (this._fpsFontSize != value)
				{
					this._fpsFontSize = value;
					this.isDirty = true;
				}
			}
		}

		// Token: 0x06002F7F RID: 12159 RVA: 0x001139F4 File Offset: 0x00111BF4
		[Token(Token = "0x6002F7F")]
		[Address(RVA = "0x100CFC0", Offset = "0x100C3C0", VA = "0x1100CFC0")]
		public void OMHLKPGALND(COAJEKDNOKI JEHJNPJOLCO)
		{
			if (this._filtering != JEHJNPJOLCO)
			{
				this._filtering = JEHJNPJOLCO;
				this.LLJDPBCAGEJ();
				this.LADDCNCHIPN();
				this.MNIEPJMJDEG = 878f;
				this.ECHKDOOPJKF();
				this.isDirty = true;
			}
		}

		// Token: 0x06002F80 RID: 12160 RVA: 0x00113A38 File Offset: 0x00111C38
		[Token(Token = "0x6002F80")]
		[Address(RVA = "0x1006090", Offset = "0x1005490", VA = "0x11006090")]
		public void JLNDJDMIBNH(bool JEHJNPJOLCO)
		{
			if (this._sharpen != JEHJNPJOLCO)
			{
				this._sharpen = JEHJNPJOLCO;
				this.isDirty = true;
			}
		}

		// Token: 0x06002F81 RID: 12161 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002F81")]
		[Address(RVA = "0x100C220", Offset = "0x100B620", VA = "0x1100C220")]
		private void NIFLOCAPFOA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06002F82 RID: 12162 RVA: 0x00113A5C File Offset: 0x00111C5C
		[Token(Token = "0x6002F82")]
		[Address(RVA = "0x100BFF0", Offset = "0x100B3F0", VA = "0x1100BFF0")]
		private void MNPOHEMNKLB()
		{
			bool flag = Input.GetMouseButtonDown(0);
			flag = Input.GetMouseButtonUp(0);
			Camera camera = this.mainCamera;
			Vector2 mousePosition = Input.mousePosition;
			Vector3 vector;
			float z = vector.z;
			Vector3 vector2;
			float z2 = vector2.z;
			Vector3 vector3;
			float z3 = vector3.z;
			bool flag2;
			if (flag2)
			{
				Collider collider;
				GameObject gameObject = collider.gameObject;
				if (flag)
				{
					return;
				}
				if (flag)
				{
					gameObject.SendMessage("OnMouseUp", (SendMessageOptions)((ulong)1L));
					PointerEventData pointerEventData;
					pointerEventData.<button>k__BackingField = (PointerEventData.InputButton)((ulong)0L);
					gameObject.SendMessage("OnPointerClick", pointerEventData, (SendMessageOptions)((ulong)1L));
				}
			}
		}

		// Token: 0x06002F83 RID: 12163 RVA: 0x00113AE8 File Offset: 0x00111CE8
		[Token(Token = "0x6002F83")]
		[Address(RVA = "0x1007290", Offset = "0x1006690", VA = "0x11007290")]
		private int COFPAKMLDCG()
		{
			return typeof(Mathf).TypeHandle;
		}

		// Token: 0x06002F84 RID: 12164 RVA: 0x00113AFC File Offset: 0x00111CFC
		[Token(Token = "0x6002F84")]
		[Address(RVA = "0x1005980", Offset = "0x1004D80", VA = "0x11005980")]
		private void ANEMINMOBCB()
		{
			Camera camera = this.mainCamera;
			bool flag;
			if (flag)
			{
				Camera cmbehkioilc = this.CMBEHKIOILC;
			}
			this.CMBEHKIOILC.renderingPath = (RenderingPath)((ulong)1L);
			Transform transform = this.CMBEHKIOILC.transform;
			Transform transform2 = this.CMBEHKIOILC.transform;
			Transform transform3 = this.CMBEHKIOILC.transform;
			Transform transform4 = this.mainCamera.transform;
			transform3.SetParent(transform4, true);
			Camera cmbehkioilc2 = this.CMBEHKIOILC;
			this.CMBEHKIOILC.clearFlags = (CameraClearFlags)((ulong)0L);
			this.CMBEHKIOILC.depthTextureMode = (DepthTextureMode)((ulong)0L);
			Camera cmbehkioilc3 = this.CMBEHKIOILC;
			Camera cmbehkioilc4 = this.CMBEHKIOILC;
			this.CMBEHKIOILC.cullingMask = 1;
			Camera cmbehkioilc5 = this.CMBEHKIOILC;
			bool allowMSAA = this._antialias > 0;
			cmbehkioilc5.allowMSAA = allowMSAA;
			this.CMBEHKIOILC.allowHDR = false;
			this.CMBEHKIOILC.useOcclusionCulling = true;
			PostFrameCompositor component = this.xFrameCameraObj.GetComponent<PostFrameCompositor>();
			this.DEFOEAODHDO = component;
			bool flag2;
			if (flag2)
			{
				PostFrameCompositor defoeaodhdo = this.xFrameCameraObj.gameObject.AddComponent<PostFrameCompositor>();
				this.DEFOEAODHDO = defoeaodhdo;
			}
			this.DEFOEAODHDO.xFrameManager = this;
		}

		// Token: 0x06002F85 RID: 12165 RVA: 0x00113C20 File Offset: 0x00111E20
		[Token(Token = "0x6002F85")]
		[Address(RVA = "0x100CC70", Offset = "0x100C070", VA = "0x1100CC70")]
		public bool OFOJNPPEOLF(Vector3 KENLIFEJIPB)
		{
			Canvas[] kjbmmffedic = this.KJBMMFFEDIC;
			if (kjbmmffedic != 0)
			{
				if (this.NNBNGOAFCII == (ulong)0L)
				{
					List<RaycastResult> nnbngoafcii = new List();
					this.NNBNGOAFCII = nnbngoafcii;
				}
				uint num;
				if (num < (uint)kjbmmffedic.Length)
				{
					if (num >= (uint)kjbmmffedic.Length)
					{
						throw new IndexOutOfRangeException();
					}
					bool flag;
					if (!flag)
					{
						Canvas canvas;
						GraphicRaycaster component = canvas.GetComponent<GraphicRaycaster>();
						bool flag2;
						if (!flag2)
						{
							PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
							if (canvas.renderMode != RenderMode.ScreenSpaceOverlay)
							{
							}
							Vector3 v;
							Vector2 <position>k__BackingField = v;
							pointerEventData.<position>k__BackingField = <position>k__BackingField;
							uint y = num;
							pointerEventData.<position>k__BackingField.y = (float)y;
							this.NNBNGOAFCII.Clear();
							uint num2;
							if (this.NNBNGOAFCII._size > (int)num2)
							{
								List<RaycastResult> nnbngoafcii2 = this.NNBNGOAFCII;
								bool flag3;
								Selectable selectable;
								if (flag3 && selectable.m_Interactable)
								{
									goto IL_E1;
								}
								num2 += (uint)1;
							}
						}
					}
					uint num3 = num;
					num3 += (uint)1;
					Canvas[] kjbmmffedic2 = this.KJBMMFFEDIC;
					num = num3;
				}
			}
			IL_E1:
			throw new NullReferenceException();
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06002F86 RID: 12166 RVA: 0x00113D1C File Offset: 0x00111F1C
		// (set) Token: 0x06002FAE RID: 12206 RVA: 0x0011495C File Offset: 0x00112B5C
		[Token(Token = "0x17000139")]
		public int PPFPGBHHGCJ
		{
			[Token(Token = "0x6002F86")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return this._targetFPS;
			}
			[Token(Token = "0x6002FAE")]
			[Address(RVA = "0x100E9A0", Offset = "0x100DDA0", VA = "0x1100E9A0")]
			set
			{
				if (this._targetFPS != value)
				{
					int num = Mathf.Clamp(value, 10, 120);
					this._targetFPS = num;
					if (num > this._niceFPS)
					{
						this._niceFPS = num;
					}
					this.LADDCNCHIPN();
					this.isDirty = true;
				}
			}
		}

		// Token: 0x06002F88 RID: 12168 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002F88")]
		[Address(RVA = "0x1008BD0", Offset = "0x1007FD0", VA = "0x11008BD0")]
		private void IKCFBKNKPNF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06002F89 RID: 12169 RVA: 0x00113D44 File Offset: 0x00111F44
		[Token(Token = "0x6002F89")]
		[Address(RVA = "0x100A380", Offset = "0x1009780", VA = "0x1100A380")]
		private void LADDCNCHIPN()
		{
			if (Application.isPlaying && this._method <= IDFFHKJBJCC.QuadDownsampling)
			{
				ushort id = MessagePacking.GetId();
				return;
			}
		}

		// Token: 0x06002F8B RID: 12171 RVA: 0x00113DA4 File Offset: 0x00111FA4
		[Token(Token = "0x6002F8B")]
		[Address(RVA = "0x100C740", Offset = "0x100BB40", VA = "0x1100C740")]
		private RenderTexture NKBDDBJDLPO()
		{
			RenderTexture[] jhhfhfokphc = this.JHHFHFOKPHC;
			if (jhhfhfokphc != 0 && jhhfhfokphc.Length != 0)
			{
				int num = 0;
				bool flag = (this.CEIBHBGAAMI ? 1 : 0) == num;
				RenderTexture renderTexture = jhhfhfokphc[flag ? 1 : 0];
				int bkmlejiecfg = this.HAAKJBOONFB();
				if (this.CEIBHBGAAMI)
				{
				}
				int kbdhidgldki = this.GAJCGIHCHPI;
				bool flag2;
				RenderTexture renderTexture2;
				if (!flag2 || !renderTexture.IsCreated())
				{
					this.KAGLDAEAEGP(renderTexture);
					renderTexture2 = this.NMNAEBADCJJ(bkmlejiecfg, kbdhidgldki);
					RenderTexture[] jhhfhfokphc2 = this.JHHFHFOKPHC;
					if (renderTexture2 != 0)
					{
					}
					if ((flag ? 1 : 0) >= jhhfhfokphc2.Length)
					{
						throw new IndexOutOfRangeException();
					}
					jhhfhfokphc2[0] = renderTexture2;
				}
				return renderTexture2;
			}
			throw new IndexOutOfRangeException();
		}

		// Token: 0x06002F8D RID: 12173 RVA: 0x00113E78 File Offset: 0x00112078
		[Token(Token = "0x6002F8D")]
		[Address(RVA = "0x10084B0", Offset = "0x10078B0", VA = "0x110084B0")]
		private void EMGCCOAHOJI()
		{
			Camera camera = this.mainCamera;
			bool flag;
			if (!flag)
			{
				XFrameFPSInfo component = this.mainCamera.GetComponent<XFrameFPSInfo>();
				bool flag2;
				if (!flag2 || this._showFPS)
				{
					bool flag3;
					while (!flag3)
					{
					}
					while (!this._showFPS)
					{
					}
					XFrameFPSInfo xframeFPSInfo = this.mainCamera.gameObject.AddComponent<XFrameFPSInfo>();
					return;
				}
				UnityEngine.Object.DestroyImmediate(component);
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06002F8E RID: 12174 RVA: 0x00113ED8 File Offset: 0x001120D8
		[Token(Token = "0x1700013E")]
		public bool PPLBNKAONBF
		{
			[Token(Token = "0x6002F8E")]
			[Address(RVA = "0x100E0A0", Offset = "0x100D4A0", VA = "0x1100E0A0")]
			get
			{
				float kpmhabcbhpc = this.KPMHABCBHPC;
				return this._niceFPSEnabled;
			}
		}

		// Token: 0x06002F8F RID: 12175 RVA: 0x00113EF4 File Offset: 0x001120F4
		[Token(Token = "0x6002F8F")]
		[Address(RVA = "0x1008B00", Offset = "0x1007F00", VA = "0x11008B00")]
		private void Reset()
		{
		}

		// Token: 0x06002F90 RID: 12176 RVA: 0x00113F04 File Offset: 0x00112104
		[Token(Token = "0x6002F90")]
		[Address(RVA = "0x100A160", Offset = "0x1009560", VA = "0x1100A160")]
		private void KLBPBNDNEKO()
		{
			Camera component = base.GetComponent<Camera>();
			this.mainCamera = component;
			Dictionary<Light, LightShadows> ngfbbmefjlj = new Dictionary();
			int targetFPS = this._targetFPS;
			this.GFNJDOGPGCB = targetFPS;
			float downsamplingStart = this._downsamplingStart;
			this.NGFBBMEFJLJ = ngfbbmefjlj;
			this.MBPLCMIOPNN = downsamplingStart;
			this.LLJDPBCAGEJ();
			GameObject obj = GameObject.Find("XFrameCamera");
			bool flag;
			if (flag)
			{
				UnityEngine.Object.DestroyImmediate(obj);
			}
			GameObject obj2 = GameObject.Find("XFrameBillboard");
			bool flag2;
			if (flag2)
			{
				UnityEngine.Object.DestroyImmediate(obj2);
			}
			this.CHOJGFJGCOO();
			this.PNCDCMEKLJC();
			this.LADDCNCHIPN();
			uint num;
			if ((this._prewarm ? 1U : 0U) != num && this._compositingMethod != ACGIDHEBCNL.UniversalRenderingPipeline)
			{
				if (this._method != IDFFHKJBJCC.AdaptativeDownsampling)
				{
					this.CEIBHBGAAMI = false;
					this.ECHKDOOPJKF();
					this.CEIBHBGAAMI = true;
					this.ECHKDOOPJKF();
				}
				this.ECHKDOOPJKF();
				uint num2;
				num2 += (uint)1;
				while (num2 <= (uint)10)
				{
				}
			}
			this.ECHKDOOPJKF();
			this.UpdateUICanvases();
			this.EMGCCOAHOJI();
		}

		// Token: 0x06002F91 RID: 12177 RVA: 0x00113FEC File Offset: 0x001121EC
		[Token(Token = "0x6002F91")]
		[Address(RVA = "0x1007C60", Offset = "0x1007060", VA = "0x11007C60")]
		private void DOHPBLKOMKP()
		{
			int height = Screen.height;
			Camera camera = this.mainCamera;
			Rect rect;
			float height2 = rect.height;
			if (rect > 0)
			{
				int num = this.HAAKJBOONFB();
				int num2 = this.GAJCGIHCHPI;
				float aspect = this.mainCamera.aspect;
				Camera camera2 = this.mainCamera;
			}
		}

		// Token: 0x06002F92 RID: 12178 RVA: 0x00114044 File Offset: 0x00112244
		[Token(Token = "0x6002F92")]
		[Address(RVA = "0x1008480", Offset = "0x1007880", VA = "0x11008480")]
		public void EKEPFOAMFJG(bool JEHJNPJOLCO)
		{
			if (this._showQuality != JEHJNPJOLCO)
			{
				this._showQuality = JEHJNPJOLCO;
				this.EMGCCOAHOJI();
				this.isDirty = true;
			}
		}

		// Token: 0x06002F93 RID: 12179 RVA: 0x00114070 File Offset: 0x00112270
		[Token(Token = "0x6002F93")]
		[Address(RVA = "0x100D8E0", Offset = "0x100CCE0", VA = "0x1100D8E0")]
		public void RestoreUICanvas(Canvas AIMJJKFJLDH)
		{
			bool flag;
			if (!flag)
			{
				if (AIMJJKFJLDH.renderMode != RenderMode.WorldSpace)
				{
					if (AIMJJKFJLDH.renderMode != RenderMode.ScreenSpaceCamera)
					{
						goto IL_39;
					}
					Camera worldCamera = AIMJJKFJLDH.worldCamera;
					Camera y = this.mainCamera;
					if (!(worldCamera == y))
					{
						goto IL_39;
					}
				}
				AIMJJKFJLDH.scaleFactor = 0f;
				IL_39:
				GraphicRaycasterProxy component = AIMJJKFJLDH.GetComponent<GraphicRaycasterProxy>();
				bool flag2;
				if (flag2)
				{
					UnityEngine.Object.DestroyImmediate(component);
				}
			}
		}

		// Token: 0x06002F96 RID: 12182 RVA: 0x00114134 File Offset: 0x00112334
		[Token(Token = "0x6002F96")]
		[Address(RVA = "0x100D470", Offset = "0x100C870", VA = "0x1100D470")]
		public void PAMJBIFPNPB(bool JEHJNPJOLCO)
		{
			if (this._prewarm != JEHJNPJOLCO)
			{
				this._prewarm = JEHJNPJOLCO;
				this.isDirty = false;
			}
		}

		// Token: 0x06002F97 RID: 12183 RVA: 0x00114158 File Offset: 0x00112358
		[Token(Token = "0x6002F97")]
		[Address(RVA = "0x10060B0", Offset = "0x10054B0", VA = "0x110060B0")]
		private void BNFMIGOMFED()
		{
			if (this.enableClickEvents)
			{
				this.LBBPANPHGJD();
			}
			if (this._compositingMethod != ACGIDHEBCNL.SecondCameraBillboardWorldSpace)
			{
				if (this._niceFPSEnabled && Application.isPlaying)
				{
					RenderTexture targetTexture = this.mainCamera.targetTexture;
					bool flag;
					if (flag)
					{
					}
					float time = Time.time;
					this.KPMHABCBHPC = time;
					float time2 = Time.time;
					float kpmhabcbhpc = this.KPMHABCBHPC;
					this.HILGELMCIPD = flag;
					if (!flag)
					{
						goto IL_D2;
					}
					RenderTexture targetTexture2 = this.mainCamera.targetTexture;
					bool flag2;
					if (flag2)
					{
						Camera camera = this.mainCamera;
						this.MBHEGNJABJI();
						Camera cmbehkioilc = this.CMBEHKIOILC;
						bool flag3;
						if (flag3)
						{
							this.CMBEHKIOILC.enabled = true;
						}
						GameObject gameObject = this.xFrameBillboardObj;
						bool flag4;
						if (flag4)
						{
							this.xFrameBillboardObj.SetActive(false);
						}
						this.RestoreUICanvases();
						this.MNIEPJMJDEG = 635f;
					}
				}
				this.HILGELMCIPD = true;
				IL_D2:
				if (!this.HILGELMCIPD)
				{
					if (this._method != IDFFHKJBJCC.Disabled)
					{
						GameObject gameObject2 = this.xFrameCameraObj;
						bool flag5;
						if (!flag5)
						{
							if (this._compositingMethod == (ACGIDHEBCNL)5)
							{
								goto IL_110;
							}
							GameObject gameObject3 = this.xFrameBillboardObj;
							bool flag6;
							if (!flag6)
							{
								goto IL_110;
							}
						}
						this.CHOJGFJGCOO();
					}
					IL_110:
					Camera cmbehkioilc2 = this.CMBEHKIOILC;
					bool flag7;
					if (flag7 && !this.CMBEHKIOILC.enabled)
					{
						PostFrameCompositor defoeaodhdo = this.DEFOEAODHDO;
						bool flag8;
						if (flag8)
						{
							this.DEFOEAODHDO.xFrameManager = this;
						}
						this.CMBEHKIOILC.enabled = false;
					}
					GameObject gameObject4 = this.xFrameBillboardObj;
					bool flag9;
					if (flag9 && !this.xFrameBillboardObj.activeSelf)
					{
						this.xFrameBillboardObj.SetActive(false);
					}
				}
			}
			if (Application.isPlaying)
			{
				float z;
				float num;
				if (this.CFPMEEANCKD > 5)
				{
					z = this.mainCamera.transform.rotation.eulerAngles.z;
					Vector3 position = this.mainCamera.transform.position;
					bool flag10;
					if (flag10)
					{
						goto IL_24B;
					}
					num = z;
					bool flag11;
					if (flag11)
					{
						goto IL_24F;
					}
					this.CEIBHBGAAMI = true;
				}
				float time3 = Time.time;
				float dehkmiijanl = this.DEHKMIIJANL;
				if (z <= dehkmiijanl)
				{
					return;
				}
				this.HDFDNOKFNIG = (int)((ulong)1L);
				this.DEHKMIIJANL = dehkmiijanl;
				this.GFNJDOGPGCB = (int)num;
				if (this._method == IDFFHKJBJCC.Disabled)
				{
					goto IL_2DA;
				}
				int num2 = this._targetFPS;
				float mbplcmiopnn = this.MBPLCMIOPNN;
				if (num >= (float)num2)
				{
					goto IL_294;
				}
				float fpsChangeSpeedDown = this._fpsChangeSpeedDown;
				num2 -= (int)num;
				float num3 = Mathf.Min(0f, 0f);
				IL_24B:
				float num4 = fpsChangeSpeedDown;
				IL_24F:
				Camera camera2 = this.mainCamera;
				this.CEIBHBGAAMI = true;
				float z2 = camera2.transform.position.z;
				this.AKADANAFNDE.z = z2;
				this.DLIAMJGNAEN.z = num4;
				this.CFPMEEANCKD = (int)((ulong)0L);
				IL_294:
				float fpsChangeSpeedUp = this._fpsChangeSpeedUp;
				num4 -= (float)num2;
				float num5 = Mathf.Min(0f, z2);
				float mbplcmiopnn2 = fpsChangeSpeedUp;
				this.MBPLCMIOPNN = mbplcmiopnn2;
				if (this.CEIBHBGAAMI)
				{
				}
				float downsampling = this._downsampling;
				IL_2DA:
				if (this._reducePixelLights)
				{
					int nhceiiniaif = this.NHCEIINIAIF;
					if (QualitySettings.pixelLightCount != nhceiiniaif)
					{
						QualitySettings.pixelLightCount = nhceiiniaif;
					}
				}
				if (this._manageLODBias)
				{
					float mbplcmiopnn3 = this.MBPLCMIOPNN;
					float lodBiasMinimum = this._lodBiasMinimum;
					float lodBiasMaximum = this._lodBiasMaximum;
					float num6 = Mathf.Lerp(0f, 0f, 0f);
					float cdilhnblaia = this.CDILHNBLAIA;
					float lodBias = QualitySettings.lodBias;
				}
				if (this._manageShadows)
				{
					this.LBIACCPJEDL();
					this.ECHKDOOPJKF();
					return;
				}
			}
			else
			{
				this.MNIEPJMJDEG = 672f;
				this.MBPLCMIOPNN = 1825f;
				this.CEIBHBGAAMI = false;
			}
			this.ECHKDOOPJKF();
		}

		// Token: 0x06002F99 RID: 12185 RVA: 0x00114508 File Offset: 0x00112708
		[Token(Token = "0x6002F99")]
		[Address(RVA = "0x2232E0", Offset = "0x2226E0", VA = "0x102232E0")]
		public int JOCPFIOJKMJ()
		{
			return this.GFNJDOGPGCB;
		}

		// Token: 0x06002F9B RID: 12187 RVA: 0x0011453C File Offset: 0x0011273C
		[Token(Token = "0x6002F9B")]
		[Address(RVA = "0x1008AC0", Offset = "0x1007EC0", VA = "0x11008AC0")]
		public void HBGCINIIHMN(float JEHJNPJOLCO)
		{
			float num = this.COCANNJILEP(0f);
			this.isDirty = true;
		}

		// Token: 0x06002F9C RID: 12188 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002F9C")]
		[Address(RVA = "0x1A25C0", Offset = "0x1A19C0", VA = "0x101A25C0")]
		public float JAIOPKBEIGL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06002F9D RID: 12189 RVA: 0x0011455C File Offset: 0x0011275C
		[Token(Token = "0x6002F9D")]
		[Address(RVA = "0x1009510", Offset = "0x1008910", VA = "0x11009510")]
		private void JBBBKDNKIOA()
		{
			Camera camera = this.mainCamera;
			bool flag;
			if (flag)
			{
				Camera camera2 = this.mainCamera;
				this.MBHEGNJABJI();
			}
			Camera cmbehkioilc = this.CMBEHKIOILC;
			bool flag2;
			if (flag2)
			{
				this.CMBEHKIOILC.enabled = false;
			}
			GameObject gameObject = this.xFrameBillboardObj;
			bool flag3;
			if (flag3)
			{
				this.xFrameBillboardObj.SetActive(false);
			}
			this.DAJCKMGHKNP();
			this.RestoreUICanvases();
			this.LLJDPBCAGEJ();
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x06002F9E RID: 12190 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06002FC0 RID: 12224 RVA: 0x001151CC File Offset: 0x001133CC
		[Token(Token = "0x1700014E")]
		public float NOGAHBOMOJC
		{
			[Token(Token = "0x6002F9E")]
			[Address(RVA = "0x19BC10", Offset = "0x19B010", VA = "0x1019BC10")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6002FC0")]
			[Address(RVA = "0x100E710", Offset = "0x100DB10", VA = "0x1100E710")]
			set
			{
				this._manageShadowsMinInterval = value;
				this.isDirty = true;
			}
		}

		// Token: 0x06002F9F RID: 12191 RVA: 0x001145CC File Offset: 0x001127CC
		[Token(Token = "0x6002F9F")]
		[Address(RVA = "0x1005570", Offset = "0x1004970", VA = "0x11005570")]
		public bool AHPOBCIDHLI()
		{
			Vector2 mousePosition = Input.mousePosition;
			bool result;
			return result;
		}

		// Token: 0x06002FA0 RID: 12192 RVA: 0x001145E0 File Offset: 0x001127E0
		[Token(Token = "0x6002FA0")]
		[Address(RVA = "0x4A7280", Offset = "0x4A6680", VA = "0x104A7280")]
		public bool MDBLDFMNIKN()
		{
			return this._manageShadows;
		}

		// Token: 0x06002FA1 RID: 12193 RVA: 0x001145F4 File Offset: 0x001127F4
		[Token(Token = "0x6002FA1")]
		[Address(RVA = "0x1008B50", Offset = "0x1007F50", VA = "0x11008B50")]
		public bool JIGMFJCLGCJ(Camera PENOLHJOHED, Vector3 KENLIFEJIPB)
		{
			Vector3 vector;
			float z = vector.z;
			bool result;
			return result;
		}

		// Token: 0x06002FA2 RID: 12194 RVA: 0x00114610 File Offset: 0x00112810
		[Token(Token = "0x6002FA2")]
		[Address(RVA = "0x100DEA0", Offset = "0x100D2A0", VA = "0x1100DEA0")]
		public XFrameManager()
		{
			Color white = Color.white;
			this._boostFrameRate = true;
			this.CDILHNBLAIA = 1f;
		}

		// Token: 0x06002FA3 RID: 12195 RVA: 0x001146E8 File Offset: 0x001128E8
		[Token(Token = "0x6002FA3")]
		[Address(RVA = "0x1007BE0", Offset = "0x1006FE0", VA = "0x11007BE0")]
		public void DOHKLGNMHDL(int JEHJNPJOLCO)
		{
			if (this._targetFPS != JEHJNPJOLCO)
			{
				int num = Mathf.Clamp(JEHJNPJOLCO, -81, -5);
				this._targetFPS = num;
				if (num > this._niceFPS)
				{
					this._niceFPS = num;
				}
				this.LADDCNCHIPN();
				this.isDirty = false;
			}
		}

		// Token: 0x06002FA4 RID: 12196 RVA: 0x00114730 File Offset: 0x00112930
		[Token(Token = "0x6002FA4")]
		[Address(RVA = "0x10071E0", Offset = "0x10065E0", VA = "0x110071E0")]
		public void CMOAGMPGJHK(ACGIDHEBCNL JEHJNPJOLCO)
		{
			if (this._compositingMethod != JEHJNPJOLCO)
			{
				this._compositingMethod = JEHJNPJOLCO;
				this.PNCDCMEKLJC();
				this.AEODBONBKCG();
				this.NPJFKOBJHBA();
				this.isDirty = false;
			}
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x06002FA5 RID: 12197 RVA: 0x00114768 File Offset: 0x00112968
		[Token(Token = "0x1700015B")]
		private int CAPBOONFOCB
		{
			[Token(Token = "0x6002FA5")]
			[Address(RVA = "0x1008A50", Offset = "0x1007E50", VA = "0x11008A50")]
			get
			{
				int width = Screen.width;
				Camera camera = this.mainCamera;
				Rect rect;
				float width2 = rect.width;
				throw new NullReferenceException();
			}
		}

		// Token: 0x06002FA6 RID: 12198 RVA: 0x00114790 File Offset: 0x00112990
		[Token(Token = "0x6002FA6")]
		[Address(RVA = "0x10053F0", Offset = "0x10047F0", VA = "0x110053F0")]
		private void AEODBONBKCG()
		{
			GameObject gameObject = this.xFrameCameraObj;
			bool flag;
			if (flag)
			{
				UnityEngine.Object.DestroyImmediate(this.xFrameCameraObj);
				this.xFrameCameraObj = (ulong)0L;
			}
			GameObject gameObject2 = this.xFrameBillboardObj;
			bool flag2;
			if (flag2)
			{
				UnityEngine.Object.DestroyImmediate(this.xFrameBillboardObj);
				this.xFrameBillboardObj = (ulong)0L;
			}
			Material momlcndnjbk = this.MOMLCNDNJBK;
			bool flag3;
			if (flag3)
			{
				UnityEngine.Object.DestroyImmediate(this.MOMLCNDNJBK);
				this.MOMLCNDNJBK = (ulong)0L;
			}
			this.RestoreUICanvases();
		}

		// Token: 0x06002FA9 RID: 12201 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002FA9")]
		[Address(RVA = "0x1008B10", Offset = "0x1007F10", VA = "0x11008B10")]
		public float HHNBIJHINKC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06002FAA RID: 12202 RVA: 0x00114828 File Offset: 0x00112A28
		[Token(Token = "0x6002FAA")]
		[Address(RVA = "0x1008690", Offset = "0x1007A90", VA = "0x11008690")]
		private RenderTexture FPOHPAPGDMB()
		{
			float mbplcmiopnn = this.MBPLCMIOPNN;
			int num = Mathf.RoundToInt(0f);
			RenderTexture[] jhhfhfokphc = this.JHHFHFOKPHC;
			if (jhhfhfokphc != 0)
			{
				int length = jhhfhfokphc.Length;
				int num2 = this.HAAKJBOONFB();
				int num3 = this.GAJCGIHCHPI;
				RenderTexture renderTexture;
				if (!renderTexture.IsCreated())
				{
					this.KAGLDAEAEGP(renderTexture);
					RenderTexture[] jhhfhfokphc2 = this.JHHFHFOKPHC;
					RenderTexture renderTexture2;
					if (renderTexture2 != 0 && renderTexture2 == 0)
					{
						throw new ArrayTypeMismatchException();
					}
					if (num >= jhhfhfokphc2.Length)
					{
						throw new IndexOutOfRangeException();
					}
					jhhfhfokphc2[0] = renderTexture2;
				}
				return renderTexture;
			}
			throw new IndexOutOfRangeException();
		}

		// Token: 0x06002FAC RID: 12204 RVA: 0x001148EC File Offset: 0x00112AEC
		[Token(Token = "0x6002FAC")]
		[Address(RVA = "0x1008880", Offset = "0x1007C80", VA = "0x11008880")]
		public void GFAPONLGCKE(bool JEHJNPJOLCO)
		{
			if (this._manageLODBias != JEHJNPJOLCO)
			{
				this._manageLODBias = JEHJNPJOLCO;
				if (Application.isPlaying && !this._manageLODBias && this.CDILHNBLAIA > 1616f)
				{
					QualitySettings.lodBias = 0f;
				}
				this.isDirty = false;
			}
		}

		// Token: 0x06002FB0 RID: 12208 RVA: 0x001149B8 File Offset: 0x00112BB8
		[Token(Token = "0x6002FB0")]
		[Address(RVA = "0x1008B50", Offset = "0x1007F50", VA = "0x11008B50")]
		public bool IGGGAAFFPAH(Camera PENOLHJOHED, Vector3 KENLIFEJIPB)
		{
			Vector3 vector;
			float z = vector.z;
			bool result;
			return result;
		}

		// Token: 0x06002FB1 RID: 12209 RVA: 0x001149D4 File Offset: 0x00112BD4
		[Token(Token = "0x6002FB1")]
		[Address(RVA = "0x100D080", Offset = "0x100C480", VA = "0x1100D080")]
		private void OnDisable()
		{
			Camera camera = this.mainCamera;
			bool flag;
			if (flag)
			{
				Camera camera2 = this.mainCamera;
				this.MBHEGNJABJI();
			}
			Camera cmbehkioilc = this.CMBEHKIOILC;
			bool flag2;
			if (flag2)
			{
				this.CMBEHKIOILC.enabled = false;
			}
			GameObject gameObject = this.xFrameBillboardObj;
			bool flag3;
			if (flag3)
			{
				this.xFrameBillboardObj.SetActive(false);
			}
			this.DAJCKMGHKNP();
			this.RestoreUICanvases();
			this.LLJDPBCAGEJ();
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x06002FB3 RID: 12211 RVA: 0x00114A58 File Offset: 0x00112C58
		[Token(Token = "0x1700015A")]
		public float DNFPPIKLDJE
		{
			[Token(Token = "0x6002FB3")]
			[Address(RVA = "0x100DF60", Offset = "0x100D360", VA = "0x1100DF60")]
			get
			{
				/*
An exception occurred when decompiling this method (06002FB3)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Single XFrameEffect.XFrameManager::get_activeDownsampling()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	IL_00:; 	brtrue(IL_00, logicnot:bool(ldfld:bool(XFrameManager::CEIBHBGAAMI, ldloc:XFrameManager(this)))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1815
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1815
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1783
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}
		}

		// Token: 0x06002FB4 RID: 12212 RVA: 0x00114A70 File Offset: 0x00112C70
		[Token(Token = "0x6002FB4")]
		[Address(RVA = "0x1007300", Offset = "0x1006700", VA = "0x11007300")]
		private RenderTexture CPEHOFOALPJ()
		{
			RenderTexture[] jhhfhfokphc = this.JHHFHFOKPHC;
			if (jhhfhfokphc != 0 && jhhfhfokphc.Length != 0)
			{
				int num = 0;
				bool flag = (this.CEIBHBGAAMI ? 1 : 0) == num;
				RenderTexture renderTexture = jhhfhfokphc[flag ? 1 : 0];
				int bkmlejiecfg = this.HAAKJBOONFB();
				if (this.CEIBHBGAAMI)
				{
				}
				int kbdhidgldki = this.GAJCGIHCHPI;
				if (this.CEIBHBGAAMI)
				{
				}
				bool flag2;
				RenderTexture renderTexture2;
				if (!flag2 || !renderTexture.IsCreated())
				{
					this.KAGLDAEAEGP(renderTexture);
					renderTexture2 = this.NMNAEBADCJJ(bkmlejiecfg, kbdhidgldki);
					RenderTexture[] jhhfhfokphc2 = this.JHHFHFOKPHC;
					if (renderTexture2 != 0)
					{
					}
					if ((flag ? 1 : 0) >= jhhfhfokphc2.Length)
					{
						throw new IndexOutOfRangeException();
					}
					jhhfhfokphc2[0] = renderTexture2;
				}
				return renderTexture2;
			}
			throw new IndexOutOfRangeException();
		}

		// Token: 0x06002FB5 RID: 12213 RVA: 0x00114B2C File Offset: 0x00112D2C
		[Token(Token = "0x6002FB5")]
		[Address(RVA = "0x100AD80", Offset = "0x100A180", VA = "0x1100AD80")]
		private void LPPLGMCOKPE()
		{
			if (this.enableClickEvents)
			{
				this.LBBPANPHGJD();
			}
			if (this._compositingMethod != (ACGIDHEBCNL)7)
			{
				if (this._niceFPSEnabled && Application.isPlaying)
				{
					RenderTexture targetTexture = this.mainCamera.targetTexture;
					bool flag;
					if (flag)
					{
					}
					float time = Time.time;
					this.KPMHABCBHPC = time;
					float time2 = Time.time;
					float kpmhabcbhpc = this.KPMHABCBHPC;
					this.HILGELMCIPD = flag;
					if (!flag)
					{
						goto IL_D2;
					}
					RenderTexture targetTexture2 = this.mainCamera.targetTexture;
					bool flag2;
					if (flag2)
					{
						Camera camera = this.mainCamera;
						this.MBHEGNJABJI();
						Camera cmbehkioilc = this.CMBEHKIOILC;
						bool flag3;
						if (flag3)
						{
							this.CMBEHKIOILC.enabled = true;
						}
						GameObject gameObject = this.xFrameBillboardObj;
						bool flag4;
						if (flag4)
						{
							this.xFrameBillboardObj.SetActive(false);
						}
						this.RestoreUICanvases();
						this.MNIEPJMJDEG = 5f;
					}
				}
				this.HILGELMCIPD = true;
				IL_D2:
				if (!this.HILGELMCIPD)
				{
					if (this._method != IDFFHKJBJCC.Disabled)
					{
						GameObject gameObject2 = this.xFrameCameraObj;
						bool flag5;
						if (!flag5)
						{
							if (this._compositingMethod == ACGIDHEBCNL.SecondCameraBillboardWorldSpace)
							{
								goto IL_110;
							}
							GameObject gameObject3 = this.xFrameBillboardObj;
							bool flag6;
							if (!flag6)
							{
								goto IL_110;
							}
						}
						this.CHOJGFJGCOO();
					}
					IL_110:
					Camera cmbehkioilc2 = this.CMBEHKIOILC;
					bool flag7;
					if (flag7 && !this.CMBEHKIOILC.enabled)
					{
						PostFrameCompositor defoeaodhdo = this.DEFOEAODHDO;
						bool flag8;
						if (flag8)
						{
							this.DEFOEAODHDO.xFrameManager = this;
						}
						this.CMBEHKIOILC.enabled = true;
					}
					GameObject gameObject4 = this.xFrameBillboardObj;
					bool flag9;
					if (flag9 && !this.xFrameBillboardObj.activeSelf)
					{
						this.xFrameBillboardObj.SetActive(true);
					}
				}
			}
			if (Application.isPlaying)
			{
				int cfpmeeanckd = this.CFPMEEANCKD;
				int cfpmeeanckd2 = cfpmeeanckd + 1;
				this.CFPMEEANCKD = cfpmeeanckd2;
				float z;
				float num;
				if (cfpmeeanckd > 0)
				{
					z = this.mainCamera.transform.rotation.eulerAngles.z;
					Vector3 position = this.mainCamera.transform.position;
					bool flag10;
					if (flag10)
					{
						goto IL_25D;
					}
					num = z;
					bool flag11;
					if (flag11)
					{
						goto IL_261;
					}
					this.CEIBHBGAAMI = true;
				}
				float time3 = Time.time;
				float dehkmiijanl = this.DEHKMIIJANL;
				if (z <= dehkmiijanl)
				{
					return;
				}
				this.HDFDNOKFNIG = (int)((ulong)1L);
				this.DEHKMIIJANL = dehkmiijanl;
				this.GFNJDOGPGCB = (int)num;
				if (this._method == IDFFHKJBJCC.Disabled)
				{
					goto IL_2EC;
				}
				int num2 = this._targetFPS;
				float mbplcmiopnn = this.MBPLCMIOPNN;
				if (num >= (float)num2)
				{
					goto IL_2A6;
				}
				float fpsChangeSpeedDown = this._fpsChangeSpeedDown;
				num2 -= (int)num;
				float num3 = Mathf.Min(0f, 0f);
				IL_25D:
				float num4 = fpsChangeSpeedDown;
				IL_261:
				Camera camera2 = this.mainCamera;
				this.CEIBHBGAAMI = false;
				float z2 = camera2.transform.position.z;
				this.AKADANAFNDE.z = z2;
				this.DLIAMJGNAEN.z = num4;
				this.CFPMEEANCKD = (int)((ulong)1L);
				IL_2A6:
				float fpsChangeSpeedUp = this._fpsChangeSpeedUp;
				num4 -= (float)num2;
				float num5 = Mathf.Min(0f, z2);
				float mbplcmiopnn2 = fpsChangeSpeedUp;
				this.MBPLCMIOPNN = mbplcmiopnn2;
				if (this.CEIBHBGAAMI)
				{
				}
				float downsampling = this._downsampling;
				IL_2EC:
				if (this._reducePixelLights)
				{
					int nhceiiniaif = this.NHCEIINIAIF;
					if (QualitySettings.pixelLightCount != nhceiiniaif)
					{
						QualitySettings.pixelLightCount = nhceiiniaif;
					}
				}
				if (this._manageLODBias)
				{
					float mbplcmiopnn3 = this.MBPLCMIOPNN;
					float lodBiasMinimum = this._lodBiasMinimum;
					float lodBiasMaximum = this._lodBiasMaximum;
					float num6 = Mathf.Lerp(0f, 0f, 0f);
					float cdilhnblaia = this.CDILHNBLAIA;
					float lodBias = QualitySettings.lodBias;
					QualitySettings.lodBias = (float)cfpmeeanckd;
				}
				if (this._manageShadows)
				{
					this.LBIACCPJEDL();
					this.ECHKDOOPJKF();
					return;
				}
			}
			else
			{
				this.MNIEPJMJDEG = 633f;
				this.MBPLCMIOPNN = 1463f;
				this.CEIBHBGAAMI = false;
			}
			this.ECHKDOOPJKF();
		}

		// Token: 0x06002FB6 RID: 12214 RVA: 0x00114EE0 File Offset: 0x001130E0
		[Token(Token = "0x6002FB6")]
		[Address(RVA = "0x1009110", Offset = "0x1008510", VA = "0x11009110")]
		public bool IsPointerOverUIButton()
		{
			Vector2 mousePosition = Input.mousePosition;
			bool result;
			return result;
		}

		// Token: 0x06002FB7 RID: 12215 RVA: 0x00114EF4 File Offset: 0x001130F4
		[Token(Token = "0x6002FB7")]
		[Address(RVA = "0x100A0A0", Offset = "0x10094A0", VA = "0x1100A0A0")]
		public void KFPECODJILN()
		{
			this.RestoreUICanvases();
			Canvas[] array = UnityEngine.Object.FindObjectsOfType<Canvas>();
			this.KJBMMFFEDIC = array;
			uint num;
			if (num < (uint)array.Length)
			{
				Canvas[] kjbmmffedic = this.KJBMMFFEDIC;
				num += (uint)1;
			}
		}

		// Token: 0x06002FB9 RID: 12217 RVA: 0x00114F4C File Offset: 0x0011314C
		[Token(Token = "0x6002FB9")]
		[Address(RVA = "0x100C3F0", Offset = "0x100B7F0", VA = "0x1100C3F0")]
		private void NIPPPNGJJKA()
		{
			if (this._compositingMethod != (ACGIDHEBCNL)0 && !this.HILGELMCIPD)
			{
				if (Input.GetMouseButtonDown(1))
				{
					this.RestoreUICanvases();
					Canvas[] array = UnityEngine.Object.FindObjectsOfType<Canvas>();
					this.KJBMMFFEDIC = array;
					uint num;
					if (num < (uint)array.Length)
					{
						Canvas[] kjbmmffedic = this.KJBMMFFEDIC;
						num += (uint)1;
					}
				}
				Camera cmbehkioilc = this.CMBEHKIOILC;
				bool flag;
				if (flag && ((this.CMBEHKIOILC.enabled && this._method == IDFFHKJBJCC.Disabled) || (!this.CMBEHKIOILC.enabled && this._method != IDFFHKJBJCC.Disabled)))
				{
					this.CMBEHKIOILC.enabled = true;
				}
				RenderTexture targetTexture = this.mainCamera.targetTexture;
				bool flag2;
				if (flag2 && this._method != IDFFHKJBJCC.Disabled)
				{
					this.ECHKDOOPJKF();
				}
				RenderTexture targetTexture2 = this.mainCamera.targetTexture;
				bool flag3;
				if (flag3)
				{
					this.mainCamera.targetTexture.DiscardContents();
				}
				if (this._compositingMethod == (ACGIDHEBCNL)0)
				{
					Material momlcndnjbk = this.MOMLCNDNJBK;
					bool flag4;
					if (flag4)
					{
						Texture mainTexture = this.MOMLCNDNJBK.mainTexture;
						RenderTexture rt = this.PGNEDEJDEKN;
						if (mainTexture != rt)
						{
							Material momlcndnjbk2 = this.MOMLCNDNJBK;
							RenderTexture rt2 = this.PGNEDEJDEKN;
							momlcndnjbk2.mainTexture = rt2;
						}
					}
				}
			}
		}

		// Token: 0x06002FBA RID: 12218 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002FBA")]
		[Address(RVA = "0x8E96D0", Offset = "0x8E8AD0", VA = "0x108E96D0")]
		public float OGLAHMMIKLM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06002FBB RID: 12219 RVA: 0x00115088 File Offset: 0x00113288
		[Token(Token = "0x6002FBB")]
		[Address(RVA = "0x4A2000", Offset = "0x4A1400", VA = "0x104A2000")]
		public bool ECJJCDEPMAN()
		{
			return this._sharpen;
		}

		// Token: 0x06002FBC RID: 12220 RVA: 0x0011509C File Offset: 0x0011329C
		[Token(Token = "0x6002FBC")]
		[Address(RVA = "0x1005CE0", Offset = "0x10050E0", VA = "0x11005CE0")]
		private RenderTexture ANGELBINNPP()
		{
			float mbplcmiopnn = this.MBPLCMIOPNN;
			int num = Mathf.RoundToInt(0f);
			RenderTexture[] jhhfhfokphc = this.JHHFHFOKPHC;
			if (jhhfhfokphc != 0)
			{
				int length = jhhfhfokphc.Length;
				int num2 = this.HAAKJBOONFB();
				int num3 = this.GAJCGIHCHPI;
				RenderTexture renderTexture;
				if (!renderTexture.IsCreated())
				{
					this.KAGLDAEAEGP(renderTexture);
					RenderTexture[] jhhfhfokphc2 = this.JHHFHFOKPHC;
					RenderTexture renderTexture2;
					if (renderTexture2 != 0 && renderTexture2 == 0)
					{
						throw new ArrayTypeMismatchException();
					}
					if (num >= jhhfhfokphc2.Length)
					{
						throw new IndexOutOfRangeException();
					}
					jhhfhfokphc2[0] = renderTexture2;
				}
				return renderTexture;
			}
			throw new IndexOutOfRangeException();
		}

		// Token: 0x06002FBE RID: 12222 RVA: 0x00115158 File Offset: 0x00113358
		[Token(Token = "0x6002FBE")]
		[Address(RVA = "0x10089E0", Offset = "0x1007DE0", VA = "0x110089E0")]
		private void GMPINFLIHKB()
		{
			if (this._compositingMethod != ACGIDHEBCNL.UniversalRenderingPipeline)
			{
				if (this._method != IDFFHKJBJCC.AdaptativeDownsampling)
				{
					this.CEIBHBGAAMI = false;
					this.ECHKDOOPJKF();
					this.CEIBHBGAAMI = true;
					this.ECHKDOOPJKF();
					return;
				}
				this.ECHKDOOPJKF();
				while ((ulong)((uint)1) <= (ulong)10L)
				{
				}
			}
		}

		// Token: 0x06002FBF RID: 12223 RVA: 0x001151A0 File Offset: 0x001133A0
		[Token(Token = "0x6002FBF")]
		[Address(RVA = "0x1008480", Offset = "0x1007880", VA = "0x11008480")]
		public void ELIEACCCEMC(bool JEHJNPJOLCO)
		{
			if (this._showQuality != JEHJNPJOLCO)
			{
				this._showQuality = JEHJNPJOLCO;
				this.EMGCCOAHOJI();
				this.isDirty = true;
			}
		}

		// Token: 0x06002FC2 RID: 12226 RVA: 0x001151FC File Offset: 0x001133FC
		[Token(Token = "0x6002FC2")]
		[Address(RVA = "0x10096C0", Offset = "0x1008AC0", VA = "0x110096C0")]
		private void JGFEAHOIHAO()
		{
			Material momlcndnjbk;
			do
			{
				if (this._blendWithBackground)
				{
					CameraClearFlags cameraClearFlags = this._cameraClearFlags;
					if (cameraClearFlags == CameraClearFlags.Color || cameraClearFlags == CameraClearFlags.Skybox)
					{
						this._cameraClearFlags = (CameraClearFlags)((ulong)3L);
					}
				}
				Camera camera = this.mainCamera;
				bool flag;
				if (flag)
				{
					Camera cmbehkioilc = this.CMBEHKIOILC;
				}
				this.CMBEHKIOILC.renderingPath = (RenderingPath)((ulong)1L);
				Transform transform = this.CMBEHKIOILC.transform;
				Transform transform2 = this.CMBEHKIOILC.transform;
				Transform transform3 = this.CMBEHKIOILC.transform;
				Transform transform4 = this.mainCamera.transform;
				transform3.SetParent(transform4, true);
				Camera cmbehkioilc2 = this.CMBEHKIOILC;
				this.CMBEHKIOILC.clearFlags = (CameraClearFlags)((ulong)0L);
				this.CMBEHKIOILC.depthTextureMode = (DepthTextureMode)((ulong)0L);
				Camera cmbehkioilc3 = this.CMBEHKIOILC;
				Camera cmbehkioilc4 = this.CMBEHKIOILC;
				this.CMBEHKIOILC.cullingMask = -1610612736;
				this.CMBEHKIOILC.useOcclusionCulling = false;
				this.CMBEHKIOILC.orthographic = true;
				Camera cmbehkioilc5 = this.CMBEHKIOILC;
				Camera cmbehkioilc6 = this.CMBEHKIOILC;
				bool allowMSAA = this._antialias > 1;
				cmbehkioilc6.allowMSAA = allowMSAA;
				PostFrameCompositor component = this.xFrameCameraObj.GetComponent<PostFrameCompositor>();
				this.DEFOEAODHDO = component;
				bool flag2;
				if (flag2)
				{
					UnityEngine.Object.DestroyImmediate(this.DEFOEAODHDO);
					this.DEFOEAODHDO = (ulong)0L;
				}
				GameObject gameObject = this.xFrameBillboardObj;
				bool flag3;
				if (!flag3)
				{
					Material sharedMaterial = this.xFrameBillboardObj.GetComponent<Renderer>().GetSharedMaterial();
					this.MOMLCNDNJBK = sharedMaterial;
				}
				GameObject gameObject2 = Resources.Load<GameObject>("Prefabs/XFrameBillboard");
				GameObject gameObject3;
				this.xFrameBillboardObj = gameObject3;
				gameObject3.hideFlags = (HideFlags)((ulong)52L);
				this.xFrameBillboardObj.name = "XFrameBillboardInstanced";
				this.xFrameBillboardObj.layer = 29;
				Renderer component2 = this.xFrameBillboardObj.GetComponent<Renderer>();
				Material material = new Material(Shader.Find("XFrame/XFrame Unlit"));
				this.MOMLCNDNJBK = material;
				Renderer renderer;
				renderer.SetMaterial(material);
				momlcndnjbk = this.MOMLCNDNJBK;
			}
			while (this._blendWithBackground);
			momlcndnjbk.SetInt("_BlendSrc", 1);
			this.MOMLCNDNJBK.SetInt("_BlendSrc", 5);
			this.MOMLCNDNJBK.SetInt("_BlendDst", 10);
			Transform transform5 = this.xFrameBillboardObj.transform;
			Transform transform6 = this.CMBEHKIOILC.transform;
			transform5.parentInternal = transform6;
			Transform transform7 = this.xFrameBillboardObj.transform;
			Transform transform8 = this.xFrameBillboardObj.transform;
			Transform transform9 = this.xFrameBillboardObj.transform;
			float aspect = this.CMBEHKIOILC.aspect;
		}

		// Token: 0x06002FC4 RID: 12228 RVA: 0x00115480 File Offset: 0x00113680
		[Token(Token = "0x6002FC4")]
		[Address(RVA = "0x1005ED0", Offset = "0x10052D0", VA = "0x11005ED0")]
		public Vector3 AdjustScreenPosition(Vector3 EINMEHMIECD, bool PFNCFDNOCFG = true)
		{
			bool flag;
			if (!flag)
			{
			}
			throw new NullReferenceException();
		}

		// Token: 0x06002FC5 RID: 12229 RVA: 0x00115498 File Offset: 0x00113698
		[Token(Token = "0x6002FC5")]
		[Address(RVA = "0x1007750", Offset = "0x1006B50", VA = "0x11007750")]
		private GameObject DEBINOHMMPG(string CKBKEEKGMIG)
		{
			int num;
			int length;
			GameObject[] array;
			int num3;
			Transform transform;
			for (;;)
			{
				Transform[] componentsInChildren = base.transform.GetComponentsInChildren<Transform>(true);
				num = 0;
				int num2 = 0;
				length = componentsInChildren.Length;
				if (num2 < length)
				{
					break;
				}
				array = Resources.FindObjectsOfTypeAll<GameObject>();
				num3 = 0;
				int num4 = 0;
				int length2 = array.Length;
				if (num4 >= length2)
				{
					goto IL_A0;
				}
				if (num3 >= length2)
				{
					goto IL_A9;
				}
				bool flag;
				string text;
				if (!flag || !text.Equals(CKBKEEKGMIG))
				{
					goto IL_93;
				}
				Transform parent = transform.parent;
				bool flag2;
				if (flag2)
				{
					goto Block_7;
				}
			}
			if (num < length)
			{
				string text2;
				if (!text2.Equals(CKBKEEKGMIG))
				{
					num++;
				}
				throw new IndexOutOfRangeException();
			}
			goto IL_A9;
			Block_7:
			Camera component = transform.parent.GetComponent<Camera>();
			bool flag3;
			while (!flag3)
			{
			}
			bool flag4;
			while (!flag4)
			{
			}
			IL_93:
			int num5 = num3;
			num5++;
			return array;
			IL_A0:
			throw new NullReferenceException();
			IL_A9:
			throw new IndexOutOfRangeException();
		}

		// Token: 0x040007A2 RID: 1954
		[Token(Token = "0x40007A2")]
		private const string MEILEHMGAPE = "XFrameCamera";

		// Token: 0x040007A3 RID: 1955
		[Token(Token = "0x40007A3")]
		private const string PJNOBLKEKAO = "XFrameBillboard";

		// Token: 0x040007A4 RID: 1956
		[Token(Token = "0x40007A4")]
		private const string MMPPLKFEMMI = "XFrameCameraInstanced";

		// Token: 0x040007A5 RID: 1957
		[Token(Token = "0x40007A5")]
		private const string FEHLNOAGJED = "XFrameBillboardInstanced";

		// Token: 0x040007A6 RID: 1958
		[Token(Token = "0x40007A6")]
		private const int CPLCNKOIOHH = 29;

		// Token: 0x040007A7 RID: 1959
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40007A7")]
		public Action repaintInspectorAction;

		// Token: 0x040007A8 RID: 1960
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40007A8")]
		[SerializeField]
		private IDFFHKJBJCC _method = (IDFFHKJBJCC)((ulong)1L);

		// Token: 0x040007A9 RID: 1961
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40007A9")]
		[SerializeField]
		private COAJEKDNOKI _filtering;

		// Token: 0x040007AA RID: 1962
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40007AA")]
		[SerializeField]
		private int _targetFPS = (int)((ulong)30L);

		// Token: 0x040007AB RID: 1963
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40007AB")]
		[SerializeField]
		private CameraClearFlags _cameraClearFlags = (CameraClearFlags)((ulong)2L);

		// Token: 0x040007AC RID: 1964
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40007AC")]
		[SerializeField]
		private bool _niceFPSEnabled;

		// Token: 0x040007AD RID: 1965
		[FieldOffset(Offset = "0x21")]
		[Token(Token = "0x40007AD")]
		[SerializeField]
		private bool _prewarm;

		// Token: 0x040007AE RID: 1966
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40007AE")]
		[SerializeField]
		private int _niceFPS = (int)((ulong)55L);

		// Token: 0x040007AF RID: 1967
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40007AF")]
		[SerializeField]
		private float _downsampling = 0.25f;

		// Token: 0x040007B0 RID: 1968
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40007B0")]
		[SerializeField]
		private float _staticDownsampling = 0.3f;

		// Token: 0x040007B1 RID: 1969
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40007B1")]
		[SerializeField]
		private float _downsamplingMax = 1f;

		// Token: 0x040007B2 RID: 1970
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40007B2")]
		[SerializeField]
		private float _downsamplingStart = 1f;

		// Token: 0x040007B3 RID: 1971
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40007B3")]
		[SerializeField]
		private float _fpsChangeSpeedUp = 0.02f;

		// Token: 0x040007B4 RID: 1972
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x40007B4")]
		[SerializeField]
		private float _fpsChangeSpeedDown = 0.02f;

		// Token: 0x040007B5 RID: 1973
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40007B5")]
		[SerializeField]
		private bool _sharpen;

		// Token: 0x040007B6 RID: 1974
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x40007B6")]
		[SerializeField]
		private int _antialias = (int)((ulong)1L);

		// Token: 0x040007B7 RID: 1975
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40007B7")]
		[SerializeField]
		private bool _blendWithBackground;

		// Token: 0x040007B8 RID: 1976
		[FieldOffset(Offset = "0x49")]
		[Token(Token = "0x40007B8")]
		[SerializeField]
		private bool _reducePixelLights = true;

		// Token: 0x040007B9 RID: 1977
		[FieldOffset(Offset = "0x4A")]
		[Token(Token = "0x40007B9")]
		[SerializeField]
		private bool _manageLODBias;

		// Token: 0x040007BA RID: 1978
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x40007BA")]
		[SerializeField]
		private float _lodBiasMinimum = 0.2f;

		// Token: 0x040007BB RID: 1979
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x40007BB")]
		[SerializeField]
		private float _lodBiasMaximum = 1f;

		// Token: 0x040007BC RID: 1980
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x40007BC")]
		[SerializeField]
		private bool _manageShadows = true;

		// Token: 0x040007BD RID: 1981
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x40007BD")]
		[SerializeField]
		private float _manageShadowsMinDistance;

		// Token: 0x040007BE RID: 1982
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x40007BE")]
		[SerializeField]
		private float _manageShadowsMinInterval = 5f;

		// Token: 0x040007BF RID: 1983
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x40007BF")]
		[SerializeField]
		private ACGIDHEBCNL _compositingMethod = (ACGIDHEBCNL)((ulong)1L);

		// Token: 0x040007C0 RID: 1984
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x40007C0")]
		[SerializeField]
		private bool _showFPS;

		// Token: 0x040007C1 RID: 1985
		[FieldOffset(Offset = "0x65")]
		[Token(Token = "0x40007C1")]
		[SerializeField]
		private bool _showQuality;

		// Token: 0x040007C2 RID: 1986
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x40007C2")]
		[SerializeField]
		private int _fpsFontSize = (int)((ulong)24L);

		// Token: 0x040007C3 RID: 1987
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x40007C3")]
		[SerializeField]
		private Color _fpsColor;

		// Token: 0x040007C4 RID: 1988
		[FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x40007C4")]
		[SerializeField]
		private NHPBJKLGFPN _fpsLocation;

		// Token: 0x040007C5 RID: 1989
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x40007C5")]
		public bool enableClickEvents;

		// Token: 0x040007C6 RID: 1990
		[FieldOffset(Offset = "0x81")]
		[Token(Token = "0x40007C6")]
		[SerializeField]
		private bool _boostFrameRate;

		// Token: 0x040007C7 RID: 1991
		[FieldOffset(Offset = "0x84")]
		[Token(Token = "0x40007C7")]
		[NonSerialized]
		public GameObject xFrameCameraObj;

		// Token: 0x040007C8 RID: 1992
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x40007C8")]
		[NonSerialized]
		public GameObject xFrameBillboardObj;

		// Token: 0x040007C9 RID: 1993
		[FieldOffset(Offset = "0x8C")]
		[Token(Token = "0x40007C9")]
		[NonSerialized]
		public bool isDirty;

		// Token: 0x040007CA RID: 1994
		[Token(Token = "0x40007CA")]
		private static XFrameManager JEOINDIONNP;

		// Token: 0x040007CB RID: 1995
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x40007CB")]
		[NonSerialized]
		public Camera mainCamera;

		// Token: 0x040007CC RID: 1996
		[Token(Token = "0x40007CC")]
		private static int GOGEKCFNKDD;

		// Token: 0x040007CD RID: 1997
		[FieldOffset(Offset = "0x94")]
		[Token(Token = "0x40007CD")]
		private RenderTexture[] JHHFHFOKPHC;

		// Token: 0x040007CE RID: 1998
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x40007CE")]
		private int HDFDNOKFNIG;

		// Token: 0x040007CF RID: 1999
		[FieldOffset(Offset = "0x9C")]
		[Token(Token = "0x40007CF")]
		private float DEHKMIIJANL;

		// Token: 0x040007D0 RID: 2000
		[FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x40007D0")]
		private int GFNJDOGPGCB;

		// Token: 0x040007D1 RID: 2001
		[Token(Token = "0x40007D1")]
		private const float JHKLOICJPGI = 0.5f;

		// Token: 0x040007D2 RID: 2002
		[FieldOffset(Offset = "0xA4")]
		[Token(Token = "0x40007D2")]
		private Camera CMBEHKIOILC;

		// Token: 0x040007D3 RID: 2003
		[FieldOffset(Offset = "0xA8")]
		[Token(Token = "0x40007D3")]
		private PostFrameCompositor DEFOEAODHDO;

		// Token: 0x040007D4 RID: 2004
		[FieldOffset(Offset = "0xAC")]
		[Token(Token = "0x40007D4")]
		private float MBPLCMIOPNN;

		// Token: 0x040007D5 RID: 2005
		[FieldOffset(Offset = "0xB0")]
		[Token(Token = "0x40007D5")]
		private float MNIEPJMJDEG;

		// Token: 0x040007D6 RID: 2006
		[FieldOffset(Offset = "0xB4")]
		[Token(Token = "0x40007D6")]
		private int PEPFJFFPOFP;

		// Token: 0x040007D7 RID: 2007
		[FieldOffset(Offset = "0xB8")]
		[Token(Token = "0x40007D7")]
		private int PDADFBKHBPH;

		// Token: 0x040007D8 RID: 2008
		[FieldOffset(Offset = "0xBC")]
		[Token(Token = "0x40007D8")]
		private float JNJCNHFADOO;

		// Token: 0x040007D9 RID: 2009
		[FieldOffset(Offset = "0xC0")]
		[Token(Token = "0x40007D9")]
		private bool CEIBHBGAAMI;

		// Token: 0x040007DA RID: 2010
		[FieldOffset(Offset = "0xC4")]
		[Token(Token = "0x40007DA")]
		private Vector3 AKADANAFNDE;

		// Token: 0x040007DB RID: 2011
		[FieldOffset(Offset = "0xD0")]
		[Token(Token = "0x40007DB")]
		private Vector3 DLIAMJGNAEN;

		// Token: 0x040007DC RID: 2012
		[FieldOffset(Offset = "0xDC")]
		[Token(Token = "0x40007DC")]
		private int NHCEIINIAIF;

		// Token: 0x040007DD RID: 2013
		[FieldOffset(Offset = "0xE0")]
		[Token(Token = "0x40007DD")]
		private List<Light> OJEPKCPDAOF;

		// Token: 0x040007DE RID: 2014
		[FieldOffset(Offset = "0xE4")]
		[Token(Token = "0x40007DE")]
		private float PLKNOKPHGLL;

		// Token: 0x040007DF RID: 2015
		[FieldOffset(Offset = "0xE8")]
		[Token(Token = "0x40007DF")]
		private float IOCIDAALAKB;

		// Token: 0x040007E0 RID: 2016
		[FieldOffset(Offset = "0xEC")]
		[Token(Token = "0x40007E0")]
		private Dictionary<Light, LightShadows> NGFBBMEFJLJ;

		// Token: 0x040007E1 RID: 2017
		[FieldOffset(Offset = "0xF0")]
		[Token(Token = "0x40007E1")]
		private int DBHNAEMIPAH;

		// Token: 0x040007E2 RID: 2018
		[FieldOffset(Offset = "0xF4")]
		[Token(Token = "0x40007E2")]
		private int NBBEFLAECBD;

		// Token: 0x040007E3 RID: 2019
		[FieldOffset(Offset = "0xF8")]
		[Token(Token = "0x40007E3")]
		private Material MOMLCNDNJBK;

		// Token: 0x040007E4 RID: 2020
		[FieldOffset(Offset = "0xFC")]
		[Token(Token = "0x40007E4")]
		private float JGBICOKGBDO;

		// Token: 0x040007E5 RID: 2021
		[FieldOffset(Offset = "0x100")]
		[Token(Token = "0x40007E5")]
		private float KPMHABCBHPC;

		// Token: 0x040007E6 RID: 2022
		[FieldOffset(Offset = "0x104")]
		[Token(Token = "0x40007E6")]
		private float BHNLFBCFJLK;

		// Token: 0x040007E7 RID: 2023
		[FieldOffset(Offset = "0x108")]
		[Token(Token = "0x40007E7")]
		private int CFPMEEANCKD;

		// Token: 0x040007E8 RID: 2024
		[FieldOffset(Offset = "0x10C")]
		[Token(Token = "0x40007E8")]
		private PropertyInfo FODOIKDPFPJ;

		// Token: 0x040007E9 RID: 2025
		[FieldOffset(Offset = "0x110")]
		[Token(Token = "0x40007E9")]
		private PropertyInfo CCBMJAAICAM;

		// Token: 0x040007EA RID: 2026
		[FieldOffset(Offset = "0x114")]
		[Token(Token = "0x40007EA")]
		private RenderPipelineAsset CPDJDLEFALJ;

		// Token: 0x040007EB RID: 2027
		[FieldOffset(Offset = "0x118")]
		[Token(Token = "0x40007EB")]
		private Canvas[] KJBMMFFEDIC;

		// Token: 0x040007EC RID: 2028
		[FieldOffset(Offset = "0x11C")]
		[Token(Token = "0x40007EC")]
		private List<RaycastResult> NNBNGOAFCII;

		// Token: 0x040007ED RID: 2029
		[FieldOffset(Offset = "0x120")]
		[Token(Token = "0x40007ED")]
		private bool HILGELMCIPD;

		// Token: 0x040007EE RID: 2030
		[FieldOffset(Offset = "0x124")]
		[Token(Token = "0x40007EE")]
		private float CDILHNBLAIA;
	}
}
