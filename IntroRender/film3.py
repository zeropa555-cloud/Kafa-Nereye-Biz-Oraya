# Kafa Nereye Biz Oraya — oyun giriş introsu v3 (EEVEE, ~57 sn, 24 fps)
# Game intro film v3 (EEVEE, ~57 s, 24 fps).
# Eski intronun dili: her cümleye tek, net bir sahne; oyundaki gerçek modeller.
# Old intro's language: one clear shot per sentence; the real in-game models.
# Kullanım / usage:  blender -b --factory-startup --python film3.py -- --set masaA --m <modeller> --cikti <klasor> [--ornek 48] [--onizle 10,200] [--cozunurluk 1920 1080]
import bpy, math, sys, os, random
from mathutils import Vector, Matrix

ARG = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
def arg(ad, n=1, vars=None):
    if ad not in ARG: return vars
    i = ARG.index(ad); return ARG[i + 1] if n == 1 else ARG[i + 1:i + 1 + n]

SET = arg("--set", vars="masaA")
M = arg("--m", vars="/tmp/i3/m/").rstrip("/\\") + os.sep
CIKTI = arg("--cikti", vars="/tmp/i3/cikti").rstrip("/\\") + os.sep
ONIZ = arg("--onizle", vars=None)
COZ = [int(v) for v in arg("--cozunurluk", 2, ["1920", "1080"])]
FPS = 24
random.seed(7)

# Çekimlerin global kare aralıkları — global frame ranges of the shots
ARALIK = {"masaA": (1, 611), "mutfak": (612, 657), "cocuk": (658, 709), "bahce": (710, 810),
          "banyo": (811, 853), "oyun": (854, 904), "cati": (905, 1035), "masaB": (1109, 1374)}
a, b = ARALIK[SET]

bpy.ops.wm.read_factory_settings(use_empty=True)
sc = bpy.context.scene; sc.render.fps = FPS

# ============================== Yardımcılar — Helpers ==============================
def lin(h):
    h = h.lstrip('#'); return tuple(((int(h[i:i + 2], 16) / 255) ** 2.2) for i in (0, 2, 4))

def mat(ad, h, rough=0.6, metal=0.0, emis=0.0, alfa=1.0):
    m = bpy.data.materials.get(ad)
    if m: return m
    m = bpy.data.materials.new(ad)
    try: m.use_nodes = True
    except Exception: pass
    p = m.node_tree.nodes.get("Principled BSDF")
    c = lin(h) if isinstance(h, str) else h
    p.inputs["Base Color"].default_value = (*c, 1); p.inputs["Roughness"].default_value = rough; p.inputs["Metallic"].default_value = metal
    if emis > 0:
        p.inputs["Emission Color"].default_value = (*c, 1); p.inputs["Emission Strength"].default_value = emis
    if alfa < 1:
        p.inputs["Alpha"].default_value = alfa
        m.surface_render_method = 'BLENDED'
    m.diffuse_color = (*c, 1)
    return m

def emis_anim(m, kareler):
    """Işıma gücünü karelere göre anahtarla — keyframe emission strength"""
    i = m.node_tree.nodes["Principled BSDF"].inputs["Emission Strength"]
    for f, v in kareler: i.default_value = v; i.keyframe_insert("default_value", frame=f)

CIZGI = 0.03                          # dünya biriminde kontur kalınlığı — outline thickness in world units
def kontur(o, kalin=None):
    """Ters kabuk kontur (oyundaki çizgi görünümü) — inverted-hull outline (the in-game ink look)"""
    if o.type != 'MESH' or not o.data.polygons: return
    if any(m.type == 'SOLIDIFY' for m in o.modifiers): return
    s = max(1e-6, o.matrix_world.to_scale()[0])
    cm = mat("Kontur", "#1C1820", 0.9)
    cm.use_backface_culling = True; cm.use_backface_culling_shadow = True
    n = len(o.material_slots)
    if n == 0: o.data.materials.append(mat("Duz", "#CCCCCC")); n = 1
    o.data.materials.append(cm)
    md = o.modifiers.new("Kontur", 'SOLIDIFY')
    md.thickness = (kalin or CIZGI) / s; md.offset = 1.0; md.use_flip_normals = True
    md.use_rim = False; md.material_offset = n; md.use_even_offset = False

def al(ad, p=(0, 0, 0), yaw=0, s=1.0, ebeveyn=None, cizgi=True, golge=True):
    once = set(bpy.data.objects)
    bpy.ops.import_scene.fbx(filepath=M + ad + ".fbx")
    yeni = [o for o in bpy.data.objects if o not in once]
    kok = bpy.data.objects.new(ad + "_kok", None); sc.collection.objects.link(kok)
    for o in yeni:
        if o.parent is None: o.parent = kok
        if o.type == 'MESH':
            for sl in o.material_slots:
                if sl.material and sl.material.name.startswith("Cizgi"):
                    sl.material.use_backface_culling = True; sl.material.use_backface_culling_shadow = True
            if not golge: o.visible_shadow = False
    kok.location = p; kok.rotation_euler = (0, 0, math.radians(yaw)); kok.scale = (s, s, s)
    if ebeveyn: kok.parent = ebeveyn
    if cizgi:
        bpy.context.view_layer.update()
        for o in yeni: kontur(o)
    return kok

def kutu(ad, p, boy, m, bevel=0.0, ebeveyn=None):
    bpy.ops.mesh.primitive_cube_add(location=p); o = bpy.context.active_object; o.name = ad
    o.scale = (boy[0] / 2, boy[1] / 2, boy[2] / 2); o.data.materials.append(m)
    if bevel or ebeveyn is None:
        bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    if bevel:
        md = o.modifiers.new("b", 'BEVEL'); md.width = bevel; md.segments = 3
    if ebeveyn: o.parent = ebeveyn
    return o

def silindir(ad, p, r, h, m, v=48, rot=(0, 0, 0)):
    bpy.ops.mesh.primitive_cylinder_add(vertices=v, radius=r, depth=h, location=p, rotation=rot); o = bpy.context.active_object; o.name = ad
    o.data.materials.append(m); bpy.ops.object.shade_smooth(); return o

def kure(ad, p, r, m, seg=24):
    bpy.ops.mesh.primitive_uv_sphere_add(radius=r, location=p, segments=seg, ring_count=seg // 2); o = bpy.context.active_object; o.name = ad
    o.data.materials.append(m); bpy.ops.object.shade_smooth(); return o

def fcs(o):
    """Blender 5 katmanlı eylem eğrileri — fcurves of layered actions"""
    ad_ = o.animation_data
    if not ad_ or not ad_.action: return []
    act = ad_.action
    if hasattr(act, "fcurves"): return list(act.fcurves)
    out = []
    for ly in act.layers:
        for st in ly.strips:
            for cb in st.channelbags: out += list(cb.fcurves)
    return out

def kf(o, f, loc=None, rot=None, scale=None):
    if loc is not None: o.location = loc; o.keyframe_insert("location", frame=f)
    if rot is not None: o.rotation_euler = [math.radians(v) for v in rot]; o.keyframe_insert("rotation_euler", frame=f)
    if scale is not None:
        o.scale = scale if isinstance(scale, (tuple, list)) else (scale, scale, scale); o.keyframe_insert("scale", frame=f)

def enerji(l, kareler):
    for f, v in kareler: l.data.energy = v; l.data.keyframe_insert("energy", frame=f)

def isik(tip, ad, p, guc, renk="#FFFFFF", boy=1.0, hedef=None, aci=50):
    d = bpy.data.lights.new(ad, tip); d.energy = guc; d.color = lin(renk)
    if tip == 'AREA': d.size = boy
    if tip == 'SPOT': d.spot_size = math.radians(aci); d.spot_blend = 0.45
    if tip in ('POINT', 'SPOT'): d.shadow_soft_size = boy
    if tip == 'SUN': d.angle = math.radians(boy)
    o = bpy.data.objects.new(ad, d); sc.collection.objects.link(o); o.location = p
    if hedef is not None:
        o.rotation_euler = (Vector(hedef) - Vector(p)).to_track_quat('-Z', 'Y').to_euler()
    return o

def sil_malzeme(kok, adlar):
    """Belirtilen malzemeli yüzleri sil — delete faces that use the given materials"""
    import bmesh
    for o in kok.children_recursive:
        if o.type != 'MESH': continue
        idx = {i for i, sl in enumerate(o.material_slots) if sl.material and sl.material.name.split('.')[0] in adlar}
        if not idx: continue
        bm = bmesh.new(); bm.from_mesh(o.data)
        bmesh.ops.delete(bm, geom=[f for f in bm.faces if f.material_index in idx], context='FACES')
        bm.to_mesh(o.data); bm.free()

def isiltili_saydam(ad, h, guc, opak):
    """Işıktan etkilenmeyen yarı saydam ışıma (huzme) — unlit semi-transparent glow (light beam)"""
    m = bpy.data.materials.new(ad); m.use_nodes = True; nt = m.node_tree
    for n in list(nt.nodes): nt.nodes.remove(n)
    out = nt.nodes.new("ShaderNodeOutputMaterial"); mix = nt.nodes.new("ShaderNodeMixShader")
    tr = nt.nodes.new("ShaderNodeBsdfTransparent"); em = nt.nodes.new("ShaderNodeEmission")
    em.inputs[0].default_value = (*lin(h), 1); em.inputs[1].default_value = guc; mix.inputs[0].default_value = opak
    nt.links.new(tr.outputs[0], mix.inputs[1]); nt.links.new(em.outputs[0], mix.inputs[2]); nt.links.new(mix.outputs[0], out.inputs[0])
    m.surface_render_method = 'BLENDED'; m.use_backface_culling = False
    return m

def yon(dx, dy):
    """+Y önlü modeli (dx,dy) yönüne çeviren yaw — yaw turning a +Y-front model toward (dx,dy)"""
    return math.degrees(math.atan2(-dx, dy))

# ---------------- Karakterler — Characters ----------------
RENK = {"Kafa": "#F6A33C", "Kulaklik": "#2B2E36", "Kas": "#5B3A24", "Yanak": "#F28C8C", "Gozbebek": "#1B1B22",
        "Cizgi": "#15151C", "Beden": "#4F86E0", "Karin": "#F3EFE6", "BedenKoyu": "#3963B4", "Ayakkabi": "#E24C4C",
        "Taban": "#F3EFE6", "Goz": "#FFFFFF", "Parlama": "#FFFFFF"}
def karakter(ad, p, yaw, kulak, s=1.0, ebeveyn=None):
    k = al("Karakter", p, yaw, s, ebeveyn, cizgi=False); k.name = ad
    for c in k.children: c.location.z += 1.008      # orijin ayak hizasına — origin to the feet
    renk = dict(RENK); renk["KulaklikRenk"] = kulak
    for o in k.children_recursive:
        if o.type != 'MESH': continue
        for i, sl in enumerate(o.material_slots):
            if sl.material is None: continue
            t = sl.material.name.split('.')[0]
            if t in renk:
                m = mat(ad + "_" + t, renk[t], 0.15 if t in ("Goz", "Parlama") else 0.5)
                if t == "Cizgi": m.use_backface_culling = True; m.use_backface_culling_shadow = True
                o.material_slots[i].material = m
    return k

def parca(k, ad):
    for o in k.children_recursive:
        if o.name.split('.')[0] == ad: return o

def yuru(k, f0, f1, adim=7, genlik=28):
    bs, bl, ks, kl, kafa = (parca(k, n) for n in ("BacakSag", "BacakSol", "KolSag", "KolSol", "Kafa"))
    n = max(1, (f1 - f0) // adim)
    for i in range(n + 1):
        f = f0 + i * adim; v = (genlik if i % 2 else -genlik) if i < n else 0
        for o, s in ((bs, 1), (bl, -1), (ks, -0.8), (kl, 0.8)):
            if o: kf(o, f, rot=(v * s, 0, 0))
        if kafa: kf(kafa, f, rot=(0, 0, (4 if i % 2 else -4) if i < n else 0))

def nefes(k, f0, f1, aci=4):
    kafa = parca(k, "Kafa")
    if kafa:
        for f in range(f0, f1, 16): kf(kafa, f, rot=(0, 0, aci if (f // 16) % 2 else -aci))

def el_salla(k, f0, f1, kol="KolSag"):
    o = parca(k, kol); yon_ = 1 if kol == "KolSag" else -1
    if not o: return
    kf(o, f0 - 4, rot=(0, 0, 0))
    for i, f in enumerate(range(f0, f1, 6)): kf(o, f, rot=(0, 0, yon_ * (150 if i % 2 else 115)))
    kf(o, f1 + 4, rot=(0, 0, 0))

def isaret_et(k, f0, f1):
    o = parca(k, "KolSag")
    if not o: return
    kf(o, f0 - 5, rot=(0, 0, 0)); kf(o, f0 + 3, rot=(0, 0, 160)); kf(o, f1, rot=(0, 0, 160)); kf(o, f1 + 6, rot=(0, 0, 0))

def it(k, f0, f1):
    """İtme pozu: iki kol önde — pushing pose: both arms forward"""
    for n in ("KolSag", "KolSol"):
        o = parca(k, n)
        if o: kf(o, f0 - 4, rot=(0, 0, 0)); kf(o, f0, rot=(-80, 0, 0)); kf(o, f1, rot=(-80, 0, 0)); kf(o, f1 + 5, rot=(0, 0, 0))

def zipla(o, f0, p0, p1, yuk, sure=12):
    p0 = Vector(p0); p1 = Vector(p1)
    for i in range(sure + 1):
        t = i / sure; kf(o, f0 + i, loc=p0.lerp(p1, t) + Vector((0, 0, yuk * 4 * t * (1 - t))))

# ---------------- Render ayarları — Render settings ----------------
sc.render.engine = 'BLENDER_EEVEE'
ev = sc.eevee
ev.taa_render_samples = int(arg("--ornek", vars="48"))
for ad_, v in (("use_shadows", True), ("use_raytracing", False), ("shadow_ray_count", 2), ("shadow_step_count", 6),
               ("use_volumetric_shadows", False), ("clamp_surface_indirect", 10.0)):
    try: setattr(ev, ad_, v)
    except Exception: pass
sc.render.resolution_x, sc.render.resolution_y = COZ
sc.render.film_transparent = False
sc.view_settings.view_transform = 'AgX'
try: sc.view_settings.look = 'AgX - Medium High Contrast'
except Exception: pass
w = bpy.data.worlds.new("Dunya"); sc.world = w
try: w.use_nodes = True
except Exception: pass
bg = w.node_tree.nodes.get("Background")
def dunya(h, guc): bg.inputs[0].default_value = (*lin(h), 1); bg.inputs[1].default_value = guc

cam_d = bpy.data.cameras.new("Kam"); cam_d.lens = 35; cam_d.clip_start = 0.05; cam_d.clip_end = 3000
cam = bpy.data.objects.new("Kam", cam_d); sc.collection.objects.link(cam); sc.camera = cam
hedef = bpy.data.objects.new("Hedef", None); sc.collection.objects.link(hedef)
tc = cam.constraints.new('TRACK_TO'); tc.target = hedef; tc.track_axis = 'TRACK_NEGATIVE_Z'; tc.up_axis = 'UP_Y'
cam_d.dof.focus_object = hedef
KESME = set()
def kam(f, p, h, lens=None, fstop=None, kesme=False):
    """Kamera anahtarı; kesme=True ise bu karede sert kesme — camera key; kesme=True makes a hard cut here"""
    kf(cam, f, loc=Vector(p)); kf(hedef, f, loc=Vector(h))
    if lens: cam_d.lens = lens; cam_d.keyframe_insert("lens", frame=f)
    if fstop is not None:
        cam_d.dof.use_dof = fstop > 0; cam_d.dof.aperture_fstop = max(fstop, 0.1)
        cam_d.dof.keyframe_insert("use_dof", frame=f); cam_d.dof.keyframe_insert("aperture_fstop", frame=f)
    if kesme: KESME.add(f)

def kamera_egrileri():
    """Çekim içinde yumuşak, kesmelerde sabit — smooth within shots, constant across cuts"""
    for o in (cam, hedef, cam_d, cam_d.dof):
        hedefler = [o]
        for x in hedefler:
            ad_ = getattr(x, "animation_data", None)
            if not ad_ or not ad_.action: continue
            for fc in fcs(x):
                pts = fc.keyframe_points
                for i, k in enumerate(pts):
                    son = pts[i + 1].co[0] if i + 1 < len(pts) else None
                    k.interpolation = 'CONSTANT' if (son is not None and int(round(son)) in KESME) else 'BEZIER'

def kurgu_bitir():
    kamera_egrileri()
    sc.frame_start = a; sc.frame_end = b
    os.makedirs(CIKTI, exist_ok=True)
    if ONIZ:
        for f in [int(v) for v in ONIZ.split(",")]:
            sc.frame_set(f); sc.render.filepath = CIKTI + "%s_%04d.png" % (SET, f)
            sc.render.image_settings.file_format = 'PNG'; bpy.ops.render.render(write_still=True)
        return
    r = sc.render; r.image_settings.media_type = 'VIDEO'; r.image_settings.file_format = 'FFMPEG'
    ff = r.ffmpeg; ff.format = 'MPEG4'; ff.codec = 'H264'; ff.constant_rate_factor = 'HIGH'
    ff.ffmpeg_preset = 'GOOD'; ff.gopsize = 12; ff.use_max_b_frames = False; ff.audio_codec = 'NONE'
    r.filepath = CIKTI + "%s_" % SET
    bpy.ops.render.render(animation=True)
    open(CIKTI + "bitti_%s.txt" % SET, "w").write("ok")

# ---------------- Oda kabuğu — Room shell ----------------
def oda(gen, der, yuk, duvar, zemin, arka_y=None, sol=True, sag=False, supurgelik="#F4EFE6"):
    arka_y = der / 2 if arka_y is None else arka_y
    kutu("Zemin", (0, arka_y - der / 2, -0.1), (gen, der, 0.2), zemin)
    kutu("DuvarArka", (0, arka_y + 0.15, yuk / 2), (gen, 0.3, yuk), duvar)
    sm = mat("Supurgelik", supurgelik, 0.5)
    kutu("SupArka", (0, arka_y - 0.12, 0.3), (gen, 0.25, 0.6), sm)
    for kenar, x in (("Sol", -gen / 2), ("Sag", gen / 2)):
        if (kenar == "Sol" and sol) or (kenar == "Sag" and sag):
            kutu("Duvar" + kenar, (x, arka_y - der / 2, yuk / 2), (0.3, der, yuk), duvar)
            kutu("Sup" + kenar, (x + (0.12 if x < 0 else -0.12), arka_y - der / 2, 0.3), (0.25, der, 0.6), sm)

def uc_isik(merkez, sicak="#FFE4C2", soguk="#BFD3FF", guc=1.0, yuk=14):
    c = Vector(merkez)
    isik('AREA', "Ana", c + Vector((-9, -12, yuk)), 3200 * guc, sicak, 6, c + Vector((0, 1, 1)))
    isik('AREA', "Dolgu", c + Vector((12, -9, 7)), 900 * guc, soguk, 9, c)
    isik('AREA', "Arka", c + Vector((4, 10, yuk + 2)), 1500 * guc, "#FFF4E0", 6, c)

def sabit_karakter_bekle(k, f0, f1): nefes(k, f0, f1)

# =========================================================================================
#   MASA SAHNESİ (masaA, masaB) — THE DESK SCENE
#   1 birim ≈ 1 cm. Kafa defterin sağ sayfasında, Beden masada. — 1 unit ≈ 1 cm. Kafa on the right page, Beden on the desk.
# =========================================================================================
if SET in ("masaA", "masaB"):
    CIZGI = 0.035
    dunya("#16214A", 0.55)
    # --- Oda — the bedroom (gece / night) ---
    ZEMIN = -75.0
    mDuvar = mat("OdaDuvar", "#2C3E73", 0.9); mZemin = mat("OdaZemin", "#6B4A35", 0.55)
    kutu("Zemin", (0, -120, ZEMIN - 1), (560, 380, 2), mZemin)
    kutu("DuvarArka", (0, 46, ZEMIN + 130), (560, 2, 260), mDuvar)
    kutu("DuvarSol", (-280, -120, ZEMIN + 130), (2, 380, 260), mDuvar)
    kutu("DuvarSag", (280, -120, ZEMIN + 130), (2, 380, 260), mDuvar)
    sm = mat("Supurgelik", "#E9E2D3", 0.5)
    kutu("SupA", (0, 44.5, ZEMIN + 5), (560, 1.2, 10), sm)
    silindir("Hali", (-10, -120, ZEMIN + 0.3), 120, 0.6, mat("Hali", "#C2566B", 0.95), 64)
    silindir("HaliIc", (-10, -120, ZEMIN + 0.65), 100, 0.2, mat("HaliIc", "#E9B04F", 0.95), 64)
    # Pencere + ay — window + moon
    kutu("GeceGok", (-30, 45.2, 52), (36, 0.5, 52), mat("GeceGok", "#2A3D80", 0.8, emis=0.8))
    kure("Ay", (-38, 44.6, 64), 5, mat("AyMat", "#FFF2CF", 0.5, emis=8))
    for i in range(14):
        kure("Yildiz%d" % i, (-46 + random.random() * 32, 44.8, 30 + random.random() * 44), 0.35, mat("Yildiz", "#FFF6D8", 0.5, emis=10), 8)
    pc = mat("PencereCerceve", "#EDE6D6", 0.5)
    for dx, dz, bx, bz in ((0, 27, 39, 2.5), (0, -27, 39, 2.5), (-19, 0, 2.5, 56), (19, 0, 2.5, 56), (0, 0, 1.5, 54), (0, 0, 37, 1.5)):
        kutu("PC", (-30 + dx, 44.2, 52 + dz), (bx, 2.2, bz), pc)
    kutu("PencereEsik", (-30, 41.5, 23.5), (44, 7, 2), pc)
    # Masa — desk
    mMasa = mat("Masa", "#B57A45", 0.45)
    kutu("MasaUst", (0, -6, -2), (96, 52, 4), mMasa, 0.4)
    for x in (-44, 44):
        for y in (-28, 16):
            kutu("MasaAyak", (x, y, (ZEMIN - 4) / 2), (4, 4, -ZEMIN - 4), mat("MasaAyak", "#8E5B32", 0.5))
    # Yatak, raf, kapı — bed, shelf, door
    al("Cocuk_Yatak", (-170, -8, ZEMIN), 0, 72, cizgi=True)
    al("Cocuk_Raf", (-170, 44, 70), 0, 72)
    kc = al("Kapi_Cerceve", (180, 44, ZEMIN), 0, 85)
    kp = al("Kapi_Panel", (180 - 0.64 * 85, 43, ZEMIN), 0, 85)
    kp.rotation_euler = (0, 0, math.radians(180 + 62))
    kutu("KapiIsik", (180, 44.2, ZEMIN + 103), (118, 0.5, 206), mat("KapiIsik", "#FFD79A", 0.4, emis=2.5))
    isik('AREA', "KapiSizinti", (180, 30, ZEMIN + 100), 120000, "#FFC983", 90, (150, -120, ZEMIN))
    # Defter + masa eşyaları — notebook + desk items
    al("Defter", (0, 0, 0), cizgi=False)
    lamba = al("Lamba", (-17, -14, 0), -58)
    for o in lamba.children_recursive:
        if o.type == 'MESH': o.visible_shadow = False
    al("Kitaplar", (-30, -4, 0), 8); al("Kalem", (12, -22, 0.0), 8); al("Kupa", (26, -8, 0), -20)
    al("Silgi", (-15, -20, 0), -20)
    bpy.context.view_layer.update()
    # Lambanın ampul noktası (Ampul malzemeli köşelerin ortası) — the lamp bulb point (centre of 'Ampul' vertices)
    pts = []
    for o in lamba.children_recursive:
        if o.type != 'MESH': continue
        idx = [i for i, sl in enumerate(o.material_slots) if sl.material and sl.material.name.startswith("Ampul")]
        for poly in o.data.polygons:
            if poly.material_index in idx: pts += [o.matrix_world @ o.data.vertices[v].co for v in poly.vertices]
    L = sum(pts, Vector()) / len(pts) if pts else Vector((-12, -11, 8.4))

    # --- Sayfa çerçevesi: sağ sayfa düzlemi — the page frame: the right page plane ---
    sayfa = bpy.data.objects.new("Sayfa", None); sc.collection.objects.link(sayfa)
    sayfa.location = (2.0, 0.714, 0); sayfa.rotation_euler = (0, 0, math.radians(-10.0))
    bpy.context.view_layer.update()
    def sp(x, z, d=-0.06): return sayfa.matrix_world @ Vector((x, d, z))
    mMur = mat("Murekkep", "#2A3352", 0.7)
    kutu("CizgiZemin", (5.6, -0.05, 1.94), (13.6, 0.04, 0.12), mMur, ebeveyn=sayfa)
    # Gölge basamakları (sayfada mürekkep gölge) — shadow steps (ink shadow on the page)
    mGolge = mat("GolgeMurekkep", "#343A5A", 0.95)
    def basamak(ad, x0, x1, tepe, f0, f1):
        g = kutu(ad, ((x0 + x1) / 2, -0.035, 2.0), (x1 - x0, 0.02, 1.0), mGolge)
        g.parent = sayfa
        bpy.ops.object.select_all(action='DESELECT')
        # Alt kenara göre büyüsün diye orijini alta taşı — origin to the bottom edge so it grows upward
        me = g.data
        for v in me.vertices: v.co.z += 0.5
        kf(g, 1, scale=(1, 1, 0.001)); kf(g, f0, scale=(1, 1, 0.001)); kf(g, f1, scale=(1, 1, tepe - 2.0))
        kutu(ad + "Ust", ((x0 + x1) / 2, -0.04, 2.0), (x1 - x0 + 0.1, 0.02, 0.12), mMur, ebeveyn=sayfa)
        ust = bpy.data.objects[ad + "Ust"]
        kf(ust, 1, loc=((x0 + x1) / 2, -0.04, 1.94)); kf(ust, f0, loc=((x0 + x1) / 2, -0.04, 1.94)); kf(ust, f1, loc=((x0 + x1) / 2, -0.04, tepe))
        for o in (g, ust):
            ust.hide_render = False
            for fc in fcs(o):
                for k in fc.keyframe_points: k.interpolation = 'LINEAR' if k.co[0] >= f0 else 'CONSTANT'
        return g
    basamak("Basamak1", 6.0, 8.4, 4.6, 432, 447)
    basamak("Basamak2", 8.4, 12.2, 7.2, 1195, 1209)
    # Sayfadaki çıkış kapısı (çizim) — the exit door drawn on the page
    kapi = bpy.data.objects.new("CizimKapi", None); sc.collection.objects.link(kapi); kapi.parent = sayfa
    kapi.location = (10.9, 0, 7.2)
    mKapi = mat("CizimKapiIc", "#FFD27A", 0.4, emis=0.6)
    ic = kutu("KapiIc", (0, -0.04, 1.3), (1.6, 0.02, 2.5), mKapi, ebeveyn=kapi)
    for nx, nz, bx, bz in ((0, 2.6, 1.9, 0.14), (-0.88, 1.3, 0.14, 2.6), (0.88, 1.3, 0.14, 2.6)):
        kutu("KapiCer", (nx, -0.05, nz), (bx, 0.02, bz), mMur, ebeveyn=kapi)
    kutu("KapiTokmak", (0.5, -0.05, 1.2), (0.18, 0.02, 0.18), mMur, ebeveyn=kapi)
    emis_anim(mKapi, [(1, 0.6), (1290, 0.6), (1330, 18), (1374, 30)])
    kapi_isik = isik('POINT', "KapiParilti", tuple(sp(10.9, 8.5, -1.5)), 0, "#FFD27A", 0.6)
    enerji(kapi_isik, [(1, 0), (1290, 0), (1330, 900), (1374, 1500)])

    # --- Karakterler — characters ---
    kafa = karakter("KAFA", (0, 0, 0), 180, "#FF6B3D", 1.0, ebeveyn=sayfa)
    kafa.scale = (1.0, 0.42, 1.0)
    KZ = 1.94 + 0.06
    def kafa_konum(f, x, z=KZ): kf(kafa, f, loc=(x, -0.28, z))
    beden = karakter("BEDEN", (-10, -22, 0), 0, "#4FA3FF", 1.0)
    def beden_konum(f, x, y, yaw): kf(beden, f, loc=(x, y, 0), rot=(0, 0, yaw))
    kutu1 = al("Kutu", (-3.0, -9.0, 1.5), 0, 3.0, golge=False)
    kutu2 = al("Kutu", (16.0, -9.5, 2.5), 0, 5.0, golge=False)

    # --- Işıklar — lights ---
    ay_isik = isik('AREA', "AyIsigi", (-30, 38, 55), 60000, "#9DB6FF", 30, (0, -6, 0))
    oda_isik = isik('AREA', "OdaIsigi", (20, -110, 120), 160000, "#FFE0B8", 90, (0, -10, -10))
    dolgu = isik('AREA', "Dolgu", (40, -60, 25), 20000, "#8C9EEA", 30, (0, -4, 4))
    P = sp(9.0, 4.5, 0)
    spot = isik('SPOT', "LambaSpot", tuple(L), 0, "#FFD9A0", 0.35, tuple(P), 40)
    ampul = kure("AmpulParilti", tuple(L), 0.9, mat("AmpulYanik", "#FFE3A8", 0.3, emis=0.01))
    ampul.visible_shadow = False
    LAMBA_AC = 341
    enerji(spot, [(1, 0), (LAMBA_AC, 0), (LAMBA_AC + 3, 26000)])
    emis_anim(ampul.data.materials[0], [(1, 0.0), (LAMBA_AC, 0.0), (LAMBA_AC + 3, 40.0)])
    enerji(oda_isik, [(1, 160000), (LAMBA_AC, 160000), (LAMBA_AC + 4, 70000), (520, 70000), (530, 160000), (1108, 160000), (1109, 70000)])
    enerji(dolgu, [(1, 20000), (LAMBA_AC, 20000), (LAMBA_AC + 4, 9000), (520, 9000), (530, 20000), (1108, 20000), (1109, 9000)])
    if SET == "masaA":
        # ------------------- S0: gece masası (1–134) — night desk -------------------
        kafa_konum(1, 0.6); beden_konum(1, -12, -11, yon(6, -5))
        kam(1, (-10, -112, 40), (0, -2, 7), 34, 0)
        kam(134, (-4, -56, 17), (1, -3, 6), 34, 0)
        # ------------------- S1a: Kafa sayfada (135–216) — Kafa on the page -------------------
        kam(135, sp(1.2, 3.4, -9.0), sp(1.6, 3.0, 0), 42, 1.2, kesme=True)
        kam(216, sp(4.4, 3.5, -8.6), sp(3.8, 3.0, 0), 42, 1.2)
        yuru(kafa, 140, 188, 7, 26); kafa_konum(140, 0.6); kafa_konum(188, 3.6)
        el_salla(kafa, 194, 214)
        # ------------------- S1b: Beden masada (217–330) — Beden on the desk -------------------
        kam(217, (-3.5, -25.5, 2.2), (-10.0, -13.5, 2.0), 32, 1.2, kesme=True)
        kam(330, (-2.0, -24.0, 2.4), (-7.0, -15.5, 2.0), 32, 1.2)
        yuru(beden, 222, 296, 8); beden_konum(222, -12, -11, yon(6, -5)); beden_konum(296, -6.0, -16.0, yon(6, -5))
        beden_konum(306, -6.0, -16.0, yon(0.5, -1)); nefes(beden, 296, 330)
        el_salla(beden, 306, 328, "KolSag")
        # ------------------- S2: lamba + gölge (331–520) — lamp + shadow -------------------
        kam(331, (-26, -42, 24), (2, -5, 3), 30, 0, kesme=True)
        kam(430, (-22, -39, 21), (3, -5, 3), 30, 0)
        d = Vector((6.5, 4.0, 0)).normalized()
        arka = Vector((-3.0, -9.0, 0)) - d * 2.3
        yuru(beden, 346, 372, 7); beden_konum(346, -6.0, -16.0, yon(arka.x + 6, arka.y + 16)); beden_konum(372, arka.x, arka.y, yon(d.x, d.y))
        it(beden, 376, 434); yuru(beden, 376, 434, 9, 18)
        son_b = arka + d * 7.6; beden_konum(376, arka.x, arka.y, yon(d.x, d.y)); beden_konum(434, son_b.x, son_b.y, yon(d.x, d.y))
        kf(kutu1, 376, loc=(-3.0, -9.0, 1.5)); son_k1 = Vector((-3.0, -9.0, 0)) + d * 7.6
        kf(kutu1, 434, loc=(son_k1.x, son_k1.y, 1.5))
        nefes(beden, 440, 611)
        kam(431, (-1.5, -23, 13.0), sp(6.4, 5.0, 0), 38, 0, kesme=True)
        kam(520, (0.5, -22, 12.5), sp(6.9, 5.2, 0), 38, 0)
        yuru(kafa, 448, 466, 6, 26); kafa_konum(448, 3.6); kafa_konum(466, 5.2)
        zipla(kafa, 468, (5.2, -0.28, KZ), (7.0, -0.28, 4.6 + 0.06), 1.4, 13)
        el_salla(kafa, 488, 516)
        # ------------------- S3: defter masadan büyük — açılış (521–611) — the reveal -------------------
        kam(521, (6, -26, 6), (3, -4, 4), 32, 0, kesme=True)
        kam(536, (6, -30, 8), (3, -4, 3), 32, 0)
        kam(611, (95, -330, 125), (-10, -30, -25), 32, 0)
        nefes(kafa, 520, 611)
    else:
        # =================== masaB: birlikte kaçış (1109–1374) — escaping together ===================
        d = Vector((6.5, 4.0, 0)).normalized()
        son_k1 = Vector((-3.0, -9.0, 0)) + d * 7.6
        kf(kutu1, 1100, loc=(son_k1.x, son_k1.y, 1.5))
        kf(kafa, 1100, loc=(7.0, -0.28, 4.66))
        for o in bpy.data.objects:
            if o.name.startswith("Basamak1"):
                for fc in fcs(o): pass
        # B1: Kafa yukarıdaki kapıyı gösterir (1109–1158) — Kafa points to the door above
        kam(1109, sp(5.6, 6.2, -9.5), sp(8.6, 6.4, 0), 40, 1.4, kesme=True)
        kam(1158, sp(6.2, 6.4, -9.0), sp(9.0, 6.6, 0), 40, 1.4)
        isaret_et(kafa, 1116, 1150)
        # B2: Beden büyük kutuyu iter, ikinci basamak, Kafa tırmanır (1159–1247) — Beden pushes, second step, Kafa climbs
        kam(1159, (26, -36, 14), sp(7.0, 4.5, 0), 32, 0, kesme=True)
        kam(1247, (22, -33, 13), sp(8.0, 5.0, 0), 32, 0)
        k2s = Vector((16.0, -9.5, 0)); k2e = Vector((11.0, -5.6, 0)); d2 = (k2e - k2s).normalized()
        b0 = Vector(son_k1) + Vector((-1.5, -3.0, 0))
        arka2 = k2s - d2 * 3.8
        beden_konum(1109, b0.x, b0.y, yon(0.3, 1)); nefes(beden, 1109, 1150)
        yuru(beden, 1150, 1170, 6); beden_konum(1150, b0.x, b0.y, yon(arka2.x - b0.x, arka2.y - b0.y))
        beden_konum(1170, arka2.x, arka2.y, yon(d2.x, d2.y))
        it(beden, 1172, 1196); yuru(beden, 1172, 1196, 8, 18)
        beden_konum(1196, arka2.x + (k2e - k2s).x, arka2.y + (k2e - k2s).y, yon(d2.x, d2.y))
        kf(kutu2, 1172, loc=(k2s.x, k2s.y, 2.5)); kf(kutu2, 1196, loc=(k2e.x, k2e.y, 2.5))
        zipla(kafa, 1211, (7.0, -0.28, 4.66), (9.6, -0.28, 7.26), 1.5, 13)
        yuru(kafa, 1228, 1242, 5, 24); kafa_konum(1228, 9.6, 7.26); kafa_konum(1242, 10.3, 7.26)
        # B3: "Kafa nereye, biz oraya." (1248–1374)
        bson = Vector((arka2.x + (k2e - k2s).x, arka2.y + (k2e - k2s).y, 0))
        yuru(beden, 1250, 1272, 7); beden_konum(1250, bson.x, bson.y, yon(1, 0.4))
        bh = Vector((14.8, -9.8, 0)); beden_konum(1272, bh.x, bh.y, yon(-0.6, -1))
        kam(1248, (8, -30, 8.5), sp(9.0, 5.2, 0), 34, 0, kesme=True)
        kam(1374, (6, -38, 10.5), sp(8.5, 5.8, 0), 34, 0)
        el_salla(kafa, 1262, 1306); el_salla(beden, 1280, 1318, "KolSag")
        # Kafa kapıya girer, Beden peşinden koşar — Kafa enters the door, Beden runs after him
        kf(kafa, 1318, loc=(10.3, -0.28, 7.26), scale=(1.0, 0.42, 1.0))
        kf(kafa, 1330, loc=(10.9, -0.1, 7.6), scale=(0.01, 0.01, 0.01))
        yuru(beden, 1326, 1374, 6); beden_konum(1326, bh.x, bh.y, yon(-1, 0)); beden_konum(1346, 7.2, -9.8, yon(-0.2, 1)); beden_konum(1374, 6.8, -5.2, yon(0, 1))
    kurgu_bitir()

# =========================================================================================
#   ODALAR — THE ROOMS  (mobilya ölçeği S, Beden 1.3) — furniture scale S, Beden 1.3
# =========================================================================================
else:
    S = 3.5; CIZGI = 0.03
    def beden_koy(p, yaw, s=1.3): return karakter("BEDEN", p, yaw, "#4FA3FF", s)
    if SET == "mutfak":
        dunya("#F4E6CF", 0.45)
        oda(44, 30, 18, mat("MutfakDuvar", "#F1D6A2", 0.85), mat("MutfakZemin", "#E7DCCB", 0.45), arka_y=7.0)
        for i in range(-21, 22, 3):
            kutu("Fayans", (i, 6.83, 10.5), (2.85, 0.05, 2.85), mat("FayansA" if (i // 3) % 2 else "FayansB", "#F7E7C6" if (i // 3) % 2 else "#EBD3A6", 0.3))
        ocak = al("Mutfak_Ocak", (0, 2.6, 0), 180, S)
        al("Mutfak_Tezgah", (-11.2, 5.0, 0), 0, S)
        al("Mutfak_Buzdolabi", (12.6, 3.5, 0), 180, S * 0.95)
        al("Mutfak_Pencere", (-11.2, 6.9, 8.2), 0, S)
        al("Mutfak_Raf", (0, 6.8, 13.0), 0, S)
        al("Mutfak_Lamba", (-4, -1, 18), 0, S * 0.8)
        # Alevler: ocağın üst yüzeyinde iki göz — flames on two burners of the stove top
        ust = 1.95 * S
        alevler = []
        for gx, gy in ((-2.7, 0.75), (2.7, 0.6)):
            al_ = al("Mutfak_Alev", (gx, gy, 4.86), 0, S * 1.2, cizgi=False)
            alevler.append(al_)
            kf(al_, a, scale=0.01); kf(al_, 618, scale=0.01); kf(al_, 622, scale=S * 1.45)
            for f in range(624, b + 2, 3): kf(al_, f, scale=(S * 1.2, S * 1.2, S * 1.2 * (0.85 + 0.35 * random.random())))
        ates = isik('POINT', "AlevIsik", (0, 0.0, 6.5), 0, "#FF9A3C", 0.8)
        enerji(ates, [(a, 0), (618, 0), (622, 2600), (b, 1800)])
        be = beden_koy((-4.6, -4.4, 0), yon(0.5, -1))
        isaret_et(be, 612, 622); nefes(be, 612, b)
        uc_isik((0, 2, 3), guc=1.0)
        kam(612, (-7.5, -18.0, 6.2), (-0.5, 0.5, 3.4), 30, 2.0)
        kam(b, (-5.5, -16.5, 6.0), (0, 0.5, 3.6), 30, 2.0)
    elif SET == "cocuk":
        dunya("#E3F1E8", 0.45)
        oda(50, 30, 18, mat("CocukDuvar", "#A9D8BD", 0.85), mat("CocukZemin", "#D9B98C", 0.5), arka_y=9.0)
        al("Cocuk_Hali", (0, -1, 0.02), 0, S, cizgi=False)
        al("Cocuk_Yatak", (-15, 5.5, 0), 0, S)
        al("Cocuk_Raf", (8, 8.9, 9), 0, S)
        al("Cocuk_SallananAt", (15, 4.0, 0), -25, S * 0.9)
        al("Cocuk_Mobil", (-4, 2, 17.5), 0, S * 0.8)
        # Ray: x boyunca — the track along x
        for k in range(-11, 8):
            if k != 2: al("Cocuk_RayParca", (k * 0.98 * S * 0.9, 0, 0.02), 90, S * 0.9, cizgi=False)
        makas = al("Cocuk_RayParca", (2 * 0.98 * S * 0.9, 0, 0.03), 90, S * 0.9, cizgi=False)
        kf(makas, a, rot=(0, 0, 90)); kf(makas, 664, rot=(0, 0, 90)); kf(makas, 670, rot=(0, 0, 72))
        tren = bpy.data.objects.new("Tren", None); sc.collection.objects.link(tren)
        for ad_, dx in (("Cocuk_TrenLokomotif", 0.0), ("Cocuk_TrenVagon", -1.45), ("Cocuk_TrenVagon", -2.7)):
            al(ad_, (dx * S, 0, 0.1 * S * 0.9), 90, S, tren)
        kf(tren, a, loc=(-22, 0, 0)); kf(tren, b, loc=(1.5, 0, 0))
        for fc in fcs(tren):
            for k in fc.keyframe_points: k.interpolation = 'LINEAR'
        kol_kok = al("Cocuk_MakasKolBaz", (8.5, -4.2, 0), 0, S)
        sap = al("Cocuk_MakasKolSap", (8.5, -4.2, 0.24 * S), 0, S)
        kf(sap, a, rot=(-35, 0, 0)); kf(sap, 662, rot=(-35, 0, 0)); kf(sap, 668, rot=(35, 0, 0))
        be = beden_koy((10.9, -5.0, 0), yon(-1, 0.25))
        it(be, 661, 668); nefes(be, 668, b)
        uc_isik((0, 0, 2), guc=1.0)
        kam(658, (-1, -19, 5.5), (4.5, 0, 1.6), 30, 2.0)
        kam(b, (1.5, -18, 5.0), (5.0, 0, 1.6), 30, 2.0)
    elif SET == "bahce":
        dunya("#1C2C5E", 1.0)
        kutu("Cim", (0, 0, -0.1), (90, 70, 0.2), mat("CimGece", "#3E7A3A", 0.9))
        al("Bahce_AlcakCit", (-4, 9, 0), 0, 2.6)
        al("Bahce_AlcakCit", (38, 9, 0), 0, 2.6)
        ay = al("Bahce_Ay", (-14, 45, 15), 0, 5, cizgi=False)
        for o in ay.children_recursive:
            if o.type == 'MESH':
                for sl in o.material_slots:
                    if sl.material and sl.material.name.startswith("BahceAy"):
                        sl.material = mat("AyIsilti" + sl.material.name[-6:], "#FFF1C9", 0.5, emis=6)
        al("Bahce_Aycicegi", (-13, 6, 0), 0, S)
        al("Bahce_Saksi_1", (5, 6.5, 0), 0, S)
        al("Bahce_KediYatagi", (9, 2.5, 0), -15, S * 0.8)
        al("Bahce_Fener", (13, 5, 0), 0, S)
        fener = isik('POINT', "FenerIsik", (13, 5, 1.8 * S), 3500, "#FFC774", 1.2)
        bm = mat("AtesBocegi", "#FFF08A", 0.4, emis=25)
        for i in range(16):
            p0 = Vector((random.uniform(-18, 18), random.uniform(-4, 12), random.uniform(1.5, 9)))
            bc = kure("Bocek%d" % i, tuple(p0), 0.09, bm, 8); bc.visible_shadow = False
            for f in range(a, b + 30, 30): kf(bc, f, loc=p0 + Vector((random.uniform(-1.2, 1.2), random.uniform(-0.6, 0.6), random.uniform(-0.6, 0.6))))
        # Kedi: gövde, 4 bacak, kuyruk — the cat: body, 4 legs, tail
        kedi = bpy.data.objects.new("Kedi", None); sc.collection.objects.link(kedi)
        al("Bahce_KediGovde", (0, 0, 0), 0, 1, kedi)
        bacaklar = [al("Bahce_KediBacak", (hx, hy, 0.42), 0, 1, kedi) for hx, hy in ((0.13, -0.42), (-0.13, -0.42), (0.13, 0.22), (-0.13, 0.22))]
        kuyruk = al("Bahce_KediKuyruk", (0, 0.42, 0.62), 0, 1, kedi)
        kedi.scale = (S * 1.05,) * 3
        kf(kedi, a, loc=(-17, -1.5, 0), rot=(0, 0, 90)); kf(kedi, 786, loc=(-1.5, -1.5, 0), rot=(0, 0, 90))
        kf(kedi, 796, loc=(-1.0, -1.5, 0), rot=(0, 0, 40)); kf(kedi, b, loc=(-1.0, -1.5, 0), rot=(0, 0, 30))
        for i, bc in enumerate(bacaklar):
            for f in range(a, 787, 5): kf(bc, f, rot=(28 if ((f - a) // 5 + i) % 2 else -28, 0, 0))
            kf(bc, 792, rot=(0, 0, 0))
        for f in range(a, b + 1, 10): kf(kuyruk, f, rot=(0, 18 if (f // 10) % 2 else -18, 0))
        be = beden_koy((8.0, -3.0, 0), yon(-0.8, -1))
        el_salla(be, 735, 765, "KolSag"); nefes(be, a, b)
        isik('SUN', "AyIsigi", (0, 0, 30), 3.5, "#B4C6FF", 2, (6, -12, 0))
        isik('AREA', "Dolgu", (-4, -22, 9), 5000, "#7C8FE0", 24, (-2, 2, 1.5))
        isik('AREA', "Kenar", (-6, 14, 9), 3000, "#C9D6FF", 14, (-4, -1, 1.5))
        kam(710, (-11, -19, 5.0), (-9, 2, 2.6), 32, 2.4)
        kam(b, (1, -18, 4.6), (1, 2, 2.6), 32, 2.4)
    elif SET == "banyo":
        dunya("#E2F2F7", 0.45)
        oda(44, 30, 18, mat("BanyoDuvar", "#BFE2EF", 0.35), mat("BanyoZemin", "#F2F3EF", 0.3), arka_y=6.5)
        for i in range(-21, 22, 2):
            for j in range(0, 18, 2):
                if (i + j) % 4 == 0: kutu("Fayans", (i, 6.33, j + 1), (1.9, 0.05, 1.9), mat("FayansB", "#D7EFF7", 0.25))
        kuvet = al("Banyo_Kuvet", (0, 3.4, 0), 0, S)
        # Modelin sabit su yüzeyini gizle; yükselen suyu biz ekleriz — hide the model's fixed water; we add rising water
        sil_malzeme(kuvet, {"OyunSu", "OyuncakBeyaz", "OyuncakSari", "OyunTuruncu", "BuyutecCerceve", "OyuncakKoyu"})
        for o in kuvet.children_recursive:
            for md in list(o.modifiers):
                if md.type == 'SOLIDIFY': o.modifiers.remove(md)
            kontur(o)
        su = kutu("Su", (0, 3.4, 1.4), (2.9 * S, 1.25 * S, 0.12), mat("SuMat", "#5EBDF0", 0.05, alfa=0.82))
        kf(su, a, loc=(0, 3.4, 1.6)); kf(su, b, loc=(0, 3.4, 4.25))
        ordek = al("Banyo_Ordek", (-2.0, 3.0, 1.7), 25, S)
        gemi = al("Banyo_KagitGemi", (2.6, 3.6, 1.7), -15, S)
        for o, x, y, z0 in ((ordek, -2.0, 3.0, 1.95), (gemi, 2.6, 3.6, 1.85)):
            kf(o, a, loc=(x, y, z0)); kf(o, b, loc=(x + 0.5, y, z0 + 2.65))
        akis = silindir("Akis", (-4.9, 3.4, 4.6), 0.18, 4.0, mat("Akis", "#9ADCFF", 0.05, alfa=0.7), 16)
        al("Banyo_Lavabo", (-14, 4.0, 0), 0, S)
        be = beden_koy((-7.4, -1.6, 0), yon(0.4, -1)); nefes(be, a, b)
        isaret_et(be, 816, 846)
        uc_isik((0, 2, 3), "#F4FAFF", "#C7E4FF", 1.0)
        kam(811, (-4.5, -14.5, 7.4), (-1.5, 2.5, 2.8), 30, 2.0)
        kam(b, (-3.5, -13.5, 7.6), (-1.0, 2.5, 3.2), 30, 2.0)
    elif SET == "oyun":
        dunya("#FBE5EE", 0.45)
        oda(44, 30, 18, mat("OyunDuvar", "#F5C3D6", 0.85), mat("OyunZemin", "#D8B489", 0.5), arka_y=8.0)
        pompa = al("Balon_Pompa", (-5.0, 0.5, 0), 0, S)
        kol = al("Balon_PompaKol", (-5.0, 0.5, 1.1 * S), 0, S)
        for i, f in enumerate(range(a, b + 1, 6)): kf(kol, f, loc=(-5.0, 0.5, (1.1 if i % 2 else 0.75) * S))
        bal = al("Balon", (-5.0 + 2.2 * S, 0.5, 0), 0, 1.0, cizgi=False)
        bpy.context.view_layer.update()
        for o in bal.children_recursive: kontur(o, 0.008)
        kf(bal, a, scale=1.0); kf(bal, b, scale=S * 1.25)
        for fc in fcs(bal):
            for k in fc.keyframe_points: k.interpolation = 'LINEAR'
        al("Oyun_Hediye", (10.5, 5.0, 0), 20, S); al("Oyun_Hediye2", (13.5, 3.5, 0), -10, S)
        al("Oyuncak_Bloklar", (-14.5, 4.0, 0), 15, S * 0.9); al("Oyun_BalonDemeti", (-17, 6.5, 0), 0, S * 0.8)
        be = beden_koy((-6.6, -1.6, 0), yon(0.6, 1))
        for i, f in enumerate(range(a, b + 1, 6)): kf(be, f, loc=(-6.6, -1.6, 0.0 if i % 2 else -0.18))
        it(be, a + 2, b - 2)
        uc_isik((0, 2, 3), guc=1.0)
        kam(854, (-6.0, -18, 6.0), (0.0, 1, 3.6), 30, 2.0)
        kam(b, (-4.5, -17, 6.5), (1.0, 1, 4.6), 30, 2.0)
    elif SET == "cati":
        dunya("#3A2C20", 0.9)
        oda(52, 34, 16, mat("CatiDuvar", "#7A5638", 0.8), mat("CatiZemin", "#5E3F28", 0.6), arka_y=11.0, sag=True, supurgelik="#4A3020")
        for x in range(-24, 25, 6): kutu("Kiris", (x, -6, 15.6), (0.8, 34, 0.8), mat("Kiris", "#4A3020", 0.7))
        perde = al("Cati_Perde", (-4, 10.6, 1.0), 0, S * 0.85)
        PW, PZ = 7.18 * S * 0.85, 1.0 + 2.2 * S * 0.85
        slaytlar = []
        for i, ad_ in enumerate(("Cati2D_SlaytOrman", "Cati2D_SlaytDeniz", "Cati2D_SlaytSehir")):
            s_ = 0.58
            sl = al(ad_, (-4, 10.35, PZ - 6 * s_), 180, s_, cizgi=False)
            slaytlar.append(sl)
            gor = [(905 + 42 * i, 905 + 42 * (i + 1) - 3)]
            if i == 2: gor = [(989, 1040)]
            for o in [sl] + list(sl.children_recursive):
                o.hide_render = True; o.keyframe_insert("hide_render", frame=a)
                for g0, g1 in gor:
                    o.hide_render = False; o.keyframe_insert("hide_render", frame=g0)
                    o.hide_render = True; o.keyframe_insert("hide_render", frame=g1 + 1)
        sehpa = al("Cati_SlaytSehpa", (7, -6, 0), 0, S)
        lens_yon = Vector((-4 - 7, 10.3 - (-6), 0))
        mak = al("Cati_SlaytMakinesi", (7, -6, 0.8 * S), yon(-lens_yon.x, -lens_yon.y), S)
        huz = al("Cati_IsikHuzmesi", (7 + 0, -6, 0.8 * S + 0.25 * S), 0, 1, cizgi=False, golge=False)
        for o in huz.children_recursive:
            if o.type == 'MESH': o.data.materials.clear(); o.data.materials.append(isiltili_saydam("Huzme", "#FFE9B8", 1.2, 0.10)); o.visible_shadow = False
        # Huzme: tepe merceğe, taban perdeye — the beam: apex at the lens, base on the screen
        bas = Vector((7, -6, 0.8 * S + 0.25 * S)); son = Vector((-4, 10.3, PZ))
        v = son - bas
        huz.rotation_euler = v.to_track_quat('-Y', 'Z').to_euler()
        huz.scale = (PW * 0.9, v.length, 6 * 0.58 * 2 * 0.95)
        isik('SPOT', "Projektor", tuple(bas + v.normalized() * 0.5), 60000, "#FFF0D0", 0.15, tuple(son), 36)
        al("Cati_Lamba", (-19, -2, 0), 0, S)
        isik('POINT', "AbajurIsik", (-19, -2, 1.6 * S), 700, "#FFB45E", 0.8)
        al("Cati_Bavul", (16, 3, 0), -20, S); al("Cati_SandikGovde", (-17, 6, 0), 10, S); al("Cati_Kitaplar", (14, -1, 0), 30, S)
        be = beden_koy((3.2, -9.5, 0), yon(-0.5, 1)); nefes(be, a, b)
        isik('AREA', "Ana", (8, -24, 16), 5000, "#FFD6A0", 10, (0, 0, 2))
        isik('AREA', "Dolgu", (-14, -18, 8), 1800, "#9CA9D9", 12, (0, 4, 3))
        kam(905, (16, -27, 9.5), (-3, 7, 5.0), 30, 0)
        kam(b, (13, -24, 8.5), (-4, 8, 5.2), 30, 0)
    kurgu_bitir()
