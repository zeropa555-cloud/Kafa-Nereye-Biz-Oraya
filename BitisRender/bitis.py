# Kafa Nereye Biz Oraya — bitiş filmi (EEVEE, 24 fps): ortak 30 sn + yıldıza göre 10 sn'lik üç kapanış (buluşma, birleşme, altın)
# Ending film (EEVEE, 24 fps): a 30 s shared part + three 10 s closings by stars (meeting, merging, gold). Helpers come from the intro v3.
# Eski intronun dili: her cümleye tek, net bir sahne; oyundaki gerçek modeller.
# Old intro's language: one clear shot per sentence; the real in-game models.
# Kullanım / usage:  blender -b --factory-startup --python bitis.py -- --set ortak|bulusma|birlesme|altin --m <modeller> --ani <anı resimleri> --cikti <klasor> [--ornek 48] [--onizle 10,200]
import bpy, math, sys, os, random
from mathutils import Vector, Matrix

ARG = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
def arg(ad, n=1, vars=None):
    if ad not in ARG: return vars
    i = ARG.index(ad); return ARG[i + 1] if n == 1 else ARG[i + 1:i + 1 + n]

SET = arg("--set", vars="ortak")
ANI = arg("--ani", vars="/tmp/son/ani/").rstrip("/\\") + os.sep
M = arg("--m", vars="/tmp/i3/m/").rstrip("/\\") + os.sep
CIKTI = arg("--cikti", vars="/tmp/i3/cikti").rstrip("/\\") + os.sep
ONIZ = arg("--onizle", vars=None)
COZ = [int(v) for v in arg("--cozunurluk", 2, ["1920", "1080"])]
FPS = 24
random.seed(7)

# Çekimlerin global kare aralıkları — global frame ranges of the shots
ARALIK = {"ortak": (1, 720), "bulusma": (721, 960), "birlesme": (721, 960), "altin": (721, 960)}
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
if True:   # Masa sahnesi, sabah — the desk scene, in the morning
    CIZGI = 0.035
    dunya("#F3C9A2", 0.75)
    # --- Oda — the bedroom (gece / night) ---
    ZEMIN = -75.0
    mDuvar = mat("OdaDuvar", "#6F86C2", 0.9); mZemin = mat("OdaZemin", "#6B4A35", 0.55)
    kutu("Zemin", (0, -120, ZEMIN - 1), (560, 380, 2), mZemin)
    kutu("DuvarArka", (0, 46, ZEMIN + 130), (560, 2, 260), mDuvar)
    kutu("DuvarSol", (-280, -120, ZEMIN + 130), (2, 380, 260), mDuvar)
    kutu("DuvarSag", (280, -120, ZEMIN + 130), (2, 380, 260), mDuvar)
    sm = mat("Supurgelik", "#E9E2D3", 0.5)
    kutu("SupA", (0, 44.5, ZEMIN + 5), (560, 1.2, 10), sm)
    silindir("Hali", (-10, -120, ZEMIN + 0.3), 120, 0.6, mat("Hali", "#C2566B", 0.95), 64)
    silindir("HaliIc", (-10, -120, ZEMIN + 0.65), 100, 0.2, mat("HaliIc", "#E9B04F", 0.95), 64)
    # Pencere + ay — window + moon
    kutu("GeceGok", (-30, 45.2, 52), (36, 0.5, 52), mat("SabahGok", "#FFC08A", 0.8, emis=2.2))   # Gün doğumu — sunrise
    kure("Gunes", (-34, 44.6, 34), 7, mat("GunesMat", "#FFE7A6", 0.5, emis=16))
    for i in range(14):
        kure("Yildiz%d" % i, (-46 + random.random() * 32, 44.8, 30 + random.random() * 44), 0.0001, mat("Yildiz", "#FFF6D8", 0.5, emis=10), 8)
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
    # Sayfadaki çıkış kapısı (çizim) — the exit door drawn on the page
    kapi = bpy.data.objects.new("CizimKapi", None); sc.collection.objects.link(kapi); kapi.parent = sayfa
    kapi.location = (9.6, 0, 1.94)
    mKapi = mat("CizimKapiIc", "#FFD27A", 0.4, emis=0.6)
    ic = kutu("KapiIc", (0, -0.04, 1.3), (1.6, 0.02, 2.5), mKapi, ebeveyn=kapi)
    for nx, nz, bx, bz in ((0, 2.6, 1.9, 0.14), (-0.88, 1.3, 0.14, 2.6), (0.88, 1.3, 0.14, 2.6)):
        kutu("KapiCer", (nx, -0.05, nz), (bx, 0.02, bz), mMur, ebeveyn=kapi)
    kutu("KapiTokmak", (0.5, -0.05, 1.2), (0.18, 0.02, 0.18), mMur, ebeveyn=kapi)
    emis_anim(mKapi, [(1, 0.6), (100, 0.6), (140, 10), (168, 30), (190, 4)])
    kapi_isik = isik('POINT', "KapiParilti", tuple(sp(9.6, 3.2, -1.5)), 0, "#FFD27A", 0.6)
    enerji(kapi_isik, [(1, 0), (100, 0), (150, 900), (172, 2400), (196, 150)])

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
    ay_isik = isik('AREA', "GunesIsigi", (-30, 38, 40), 150000, "#FFC48A", 30, (0, -6, 0))
    oda_isik = isik('AREA', "OdaIsigi", (20, -110, 120), 170000, "#FFE6C8", 90, (0, -10, -10))
    dolgu = isik('AREA', "Dolgu", (40, -60, 25), 22000, "#C9D4FF", 30, (0, -4, 4))
    P = sp(9.0, 4.5, 0)
    spot = isik('SPOT', "LambaSpot", tuple(L), 0, "#FFD9A0", 0.35, tuple(P), 40)
    ampul = kure("AmpulParilti", tuple(L), 0.9, mat("AmpulYanik", "#FFE3A8", 0.3, emis=0.01))
    ampul.visible_shadow = False
    LAMBA_AC = 99999   # Sabah: lamba kapalı — morning: the lamp is off
    enerji(spot, [(1, 0), (LAMBA_AC, 0), (LAMBA_AC + 3, 26000)])
    emis_anim(ampul.data.materials[0], [(1, 0.0), (LAMBA_AC, 0.0), (LAMBA_AC + 3, 40.0)])

    # =====================================================================================
    #   BİTİŞ KURGUSU — THE ENDING EDIT
    #   ortak (1–720): A sabah geniş plan · B KAFA sayfadan çıkar · C uçuşan anı sayfaları · D buluşma
    #   kapanışlar (721–960): bulusma / birlesme / altin
    #   shared (1–720): A wide morning · B KAFA steps out of the page · C flying memory pages · D the meeting
    #   closings (721–960): meeting / merging / gold
    # =====================================================================================
    KAFA_KULAK, BEDEN_KULAK = "#FF6B3D", "#4FA3FF"
    bpy.context.view_layer.update()

    def boy_olc(k):
        """Karakterin dünya yüksekliği — the character's world height"""
        zs = []
        for o in k.children_recursive:
            if o.type == 'MESH':
                zs += [(o.matrix_world @ Vector(c)).z for c in o.bound_box]
        return (max(zs) - min(zs)) if zs else 2.6
    H = boy_olc(beden)

    # Sayfadan çıkan 3D KAFA (gerçek boyda) — the 3D KAFA that steps out of the page (full size)
    kafa3 = karakter("KAFA3D", (0, 0, 0), 0, KAFA_KULAK, 1.0)
    kapi_onu = sp(9.6, KZ, -0.4)                    # Çizim kapının önü — in front of the drawn door
    Q = sp(9.6, 0.0, -7.0); Q.z = 0.0               # KAFA'nın masaya indiği yer — where KAFA lands on the desk
    B0 = Vector((-6.0, -16.0, 0.0))                 # BEDEN'in sabah yeri (lambadan ve silgiden uzak) — BEDEN's morning spot (clear of the lamp and eraser)
    kutu1.location = (-26.0, -2.0, 1.5); kutu2.location = (24.0, -2.0, 2.5)   # Kutular buluşma yolundan çekilir — the boxes move off the meeting path
    if "Silgi_kok" in bpy.data.objects: bpy.data.objects["Silgi_kok"].location = (-34.0, -10.0, 0.0)
    if "Kalem_kok" in bpy.data.objects: bpy.data.objects["Kalem_kok"].location = (30.0, -4.0, 0.0)   # Kalem de buluşma planlarının önünden çekilir — the pencil too   # Silgi kapanış planlarından çekilir — the eraser leaves the closing shots
    MP = (Q + B0) / 2; MP.z = 0.0                     # Buluşma noktası — the meeting point
    KQ = MP + Vector((1.7, 0, 0)); BQ = MP + Vector((-1.7, 0, 0))
    def kafa3_konum(f, p, yaw, s=1.0): kf(kafa3, f, loc=tuple(p), rot=(0, 0, yaw), scale=s)
    def beden_yer(f, p, yaw): kf(beden, f, loc=(p.x, p.y, p.z), rot=(0, 0, yaw))

    # Parıltı küresi (sayfadan çıkış ve birleşme anı) — a glow sphere (the step-out and merge moments)
    mParilti = isiltili_saydam("Parilti", "#FFE2A0", 18.0, 0.85)
    parilti = kure("Parilti", (0, 0, -50), 1.0, mParilti, 32); parilti.visible_shadow = False
    patlama = isik('POINT', "Patlama", (0, 0, -50), 0, "#FFE0A0", 2.0)
    def parla(f0, p, r, guc=6000, sure=12):
        kf(parilti, f0 - 1, loc=tuple(p), scale=0.001); kf(parilti, f0 + sure // 3, loc=tuple(p), scale=r); kf(parilti, f0 + sure, loc=tuple(p), scale=0.001)
        kf(patlama, f0 - 1, loc=tuple(p)); enerji(patlama, [(f0 - 1, 0), (f0 + 2, guc), (f0 + sure + 6, 0)])

    def konfeti(f0, merkez, n, renkler, yuk=10.0, yay=9.0, sure=110, yildiz=False, tohum=3):
        """Balistik konfeti / yıldız yağmuru (anahtarlı) — ballistic confetti / star rain (keyframed)"""
        rnd = random.Random(tohum)
        for i in range(n):
            renk = rnd.choice(renkler)
            m = mat("Konfeti_" + renk, renk, 0.4, emis=1.5 if yildiz else 0.3)
            if yildiz:
                bpy.ops.mesh.primitive_cone_add(vertices=5, radius1=0.45, radius2=0.0, depth=0.18, location=(0, 0, -60))
            else:
                bpy.ops.mesh.primitive_plane_add(size=0.45, location=(0, 0, -60))
            o = bpy.context.active_object; o.name = "Konfeti"; o.data.materials.append(m); o.visible_shadow = False
            p0 = Vector(merkez) + (Vector((rnd.uniform(-6, 6), rnd.uniform(-4, 4), rnd.uniform(14, 24))) if yildiz else Vector((0, 0, 0)))
            v = Vector((rnd.uniform(-1, 1), rnd.uniform(-1, 1), 0)).normalized() * rnd.uniform(0.3, 1) * yay
            v.z = (rnd.uniform(-2, 0) if yildiz else rnd.uniform(0.6, 1.0) * yuk)
            g = -9.0 if not yildiz else -2.5
            bas = f0 + (rnd.randint(0, 50) if yildiz else rnd.randint(0, 3))
            rx, ry, rz = rnd.uniform(-720, 720), rnd.uniform(-720, 720), rnd.uniform(-720, 720)
            kf(o, bas - 1, loc=(0, 0, -60), scale=0.001)
            for j in range(0, sure + 1, 3):
                t = j / FPS; p = p0 + v * t + Vector((0, 0, 0.5 * g * t * t))
                if p.z < 0.05 and not yildiz: p.z = 0.05
                kf(o, bas + j, loc=tuple(p), rot=(rx * t, ry * t, rz * t), scale=1.0 if p.z > -0.5 else 0.001)

    # ---------------- A: sabah, geniş plan (1–96) — morning, wide shot ----------------
    kam(1, (-58, -150, 58), (0, -6, 8), 30, 0)
    kam(96, (-6, -48, 16), sp(6.0, 4.0, 0), 34, 0)
    kafa_konum(1, 3.0); nefes(kafa, 1, 110)
    beden_yer(1, B0, yon(1, 1)); nefes(beden, 1, 480)
    kafa3_konum(1, kapi_onu, yon(0, -1), 0.001)

    # ---------------- B: KAFA kapıdan geçip sayfadan çıkar (97–240) — KAFA steps through the door and out of the page ----------------
    kam(97, sp(4.4, 3.6, -10.0), sp(6.0, 3.2, 0), 42, 1.2, kesme=True)
    kam(170, sp(6.8, 3.4, -8.6), sp(7.8, 3.0, 0), 42, 1.2)
    yuru(kafa, 108, 150, 7, 26); kafa_konum(108, 3.0); kafa_konum(150, 8.6)
    kf(kafa, 152, loc=(8.6, -0.28, KZ), scale=(1.0, 0.42, 1.0))
    kf(kafa, 166, loc=(9.6, -0.1, KZ + 0.8), scale=(0.01, 0.01, 0.01))     # Çizim KAFA kapıya girer — the drawn KAFA enters the door
    # Dışarıdan: kapı parlar, gerçek KAFA sayfadan fırlar ve masaya iner — from outside: the door flares, the real KAFA pops out and lands on the desk
    kam(171, (Q.x + 4.0, Q.y - 13.0, 4.2), sp(9.6, 2.4, 0), 34, 1.6, kesme=True)
    kam(240, (Q.x + 2.0, Q.y - 9.5, 3.0), (Q.x, Q.y, 1.6), 34, 1.6)
    parla(172, sp(9.6, 3.2, -0.6), 1.6, 9000, 14)
    kafa3_konum(172, kapi_onu, yon(0, -1), 0.001)
    kafa3_konum(180, kapi_onu + Vector((0, -1.5, 0.8)), yon(0, -1), 1.0)
    zipla(kafa3, 181, kapi_onu + Vector((0, -1.5, 0.8)), Q, 2.2, 14)
    kf(kafa3, 195, scale=(1.08, 1.08, 0.88)); kf(kafa3, 199, scale=(1, 1, 1))   # İnişte basıklık — squash on landing
    kf(kafa3, 205, rot=(0, 0, yon(0, -1)))
    for n, z in (("KolSag", 60), ("KolSol", -60)):                            # Ellerine bakar — looks at his hands
        o = parca(kafa3, n)
        if o: kf(o, 204, rot=(0, 0, 0)); kf(o, 212, rot=(-70, 0, z * 0.3)); kf(o, 232, rot=(-70, 0, z * 0.3)); kf(o, 240, rot=(0, 0, 0))
    kf(kafa3, 222, rot=(0, 0, yon(-0.6, -1))); kf(kafa3, 236, rot=(0, 0, yon(0.6, -1)))

    # ---------------- C: uçuşan anı sayfaları (241–480) — flying memory pages ----------------
    kam(241, (0, -46, 15), (1, -10, 13), 35, 0, kesme=True)
    kam(480, (2.5, -44, 15.5), (1, -10, 13), 35, 0)
    kf(kafa3, 241, loc=tuple(Q), rot=(0, 0, yon(0, 1)))                       # KAFA sayfalara bakar — KAFA watches the pages
    anilar = ["masaA_0500", "mutfak_0640", "cocuk_0705", "banyo_0852", "oyun_0903", "bahce_0805", "cati_1000"]
    Dp = Vector((1.0, -28.0, 13.0))
    beyaz = isiltili_saydam("SayfaKenar", "#F3EEE0", 1.0, 1.0)   # Kâğıt kenarı da ışıksız — the paper border unlit too
    for i, ad_ in enumerate(anilar):
        yol = ANI + ad_ + ".png"
        # Işıksız malzeme: odanın güçlü sabah ışığı resmi soldurmasın — an unlit material so the strong morning light doesn't wash the picture out
        m = bpy.data.materials.new("Ani_" + ad_); m.use_nodes = True
        nt = m.node_tree
        for n_ in list(nt.nodes): nt.nodes.remove(n_)
        cikis = nt.nodes.new("ShaderNodeOutputMaterial"); em = nt.nodes.new("ShaderNodeEmission"); tx = nt.nodes.new("ShaderNodeTexImage")
        if os.path.exists(yol): tx.image = bpy.data.images.load(yol)
        em.inputs[1].default_value = 1.0
        nt.links.new(tx.outputs[0], em.inputs[0]); nt.links.new(em.outputs[0], cikis.inputs[0])
        bpy.ops.mesh.primitive_plane_add(size=1, location=(0, 0, -80)); s_ = bpy.context.active_object; s_.name = "AniSayfa%d" % i
        s_.scale = (16.0, 9.0, 1); bpy.ops.object.transform_apply(location=False, rotation=False, scale=True); s_.data.materials.append(m)
        kenar = kutu("AniKenar%d" % i, (0, 0, -0.06), (16.9, 9.9, 0.08), beyaz, ebeveyn=s_)
        s_.visible_shadow = False
        s0 = 241 + i * 34 - 8
        yan = 1 if i % 2 == 0 else -1
        n0 = sp(5.0 + random.uniform(-2, 2), 5.0 + random.uniform(-1, 2), -0.5)
        kf(s_, s0 - 1, loc=(0, 0, -80), scale=0.001)
        kf(s_, s0, loc=tuple(n0), rot=(90 + random.uniform(-30, 30), random.uniform(-40, 40), random.uniform(-30, 30)), scale=0.2)
        kf(s_, s0 + 14, loc=tuple(Dp + Vector((yan * 0.6, 0, 0.3))), rot=(90 + yan * 4, 0, yan * 3), scale=1.0)
        kf(s_, s0 + 30, loc=tuple(Dp + Vector((-yan * 0.4, 0, 0.0))), rot=(90 - yan * 3, 0, -yan * 2), scale=1.0)
        kf(s_, s0 + 44, loc=tuple(Dp + Vector((yan * 32, 6, 9))), rot=(90 + yan * 50, yan * 30, yan * 70), scale=0.9)
        kf(s_, s0 + 45, scale=0.001)

    # ---------------- D: buluşma (481–720) — the meeting ----------------
    kam(481, (MP.x + 1.0, MP.y - 17.0, 5.0), (MP.x, MP.y + 1, 1.8), 30, 0, kesme=True)
    kam(560, (MP.x, MP.y - 14.0, 4.2), (MP.x, MP.y + 1, 1.8), 30, 0)
    kf(kafa3, 481, loc=tuple(Q), rot=(0, 0, yon(0, 1)))
    kf(kafa3, 492, rot=(0, 0, yon(B0.x - Q.x, B0.y - Q.y)))                    # BEDEN'i görür — sees BEDEN
    beden_yer(486, B0, yon(1, 1)); beden_yer(496, B0, yon(Q.x - B0.x, Q.y - B0.y))
    yuru(kafa3, 500, 548, 5, 34); kf(kafa3, 500, loc=tuple(Q)); kf(kafa3, 548, loc=tuple(KQ))
    yuru(beden, 498, 548, 5, 34); beden_yer(498, B0, yon(Q.x - B0.x, Q.y - B0.y)); beden_yer(548, BQ, yon(1, 0))
    kf(kafa3, 548, rot=(0, 0, yon(-1, 0)))
    kam(561, MP + Vector((0, -11.5, 3.6)), MP + Vector((0, 0, 2.2)), 36, 1.4, kesme=True)
    kam(640, MP + Vector((2.0, -9.8, 3.2)), MP + Vector((0, 0, 2.1)), 36, 1.4)
    zipla(kafa3, 572, KQ, KQ, 1.3, 12); zipla(beden, 574, BQ, BQ, 1.3, 12)
    zipla(kafa3, 598, KQ, KQ, 1.0, 11); zipla(beden, 600, BQ, BQ, 1.0, 11)
    nefes(kafa3, 612, 720); nefes(beden, 612, 720)
    kam(641, MP + Vector((-8.5, -8.0, 4.2)), MP + Vector((0, 0, 2.0)), 34, 1.2, kesme=True)
    kam(680, MP + Vector((0, -11.0, 4.5)), MP + Vector((0, 0, 2.0)), 34, 1.2)
    kam(720, MP + Vector((6.0, -8.5, 4.2)), MP + Vector((0, 0, 2.0)), 34, 1.2)
    kf(kafa3, 655, rot=(0, 0, yon(-1, 0))); kf(kafa3, 665, rot=(0, 0, yon(0, -1)))    # İkisi kameraya döner — both turn to camera
    beden_yer(657, BQ, yon(1, 0)); beden_yer(667, BQ, yon(0, -1))

    # ============================ KAPANIŞLAR (721–960) — CLOSINGS ============================
    if SET == "bulusma":
        # Çak bir beşlik, el sallama, kamera sabaha doğru geri çekilir — a high five, waving, the camera pulls back into the morning
        kam(721, MP + Vector((0, -9.5, 3.4)), MP + Vector((0, 0, 2.3)), 38, 1.4, kesme=True)
        kam(790, MP + Vector((0, -11.5, 4.0)), MP + Vector((0, 0, 2.3)), 38, 1.4)
        kf(kafa3, 722, rot=(0, 0, yon(0, -1))); kf(kafa3, 730, rot=(0, 0, yon(-1, 0)))
        beden_yer(722, BQ, yon(0, -1)); beden_yer(730, BQ, yon(1, 0))
        ks, bs = parca(kafa3, "KolSag"), parca(beden, "KolSag")
        for o in (ks, bs):
            if o: kf(o, 734, rot=(0, 0, 0)); kf(o, 744, rot=(0, 0, 150)); kf(o, 748, rot=(0, 0, 165)); kf(o, 760, rot=(0, 0, 0))
        parla(746, MP + Vector((0, 0, H * 1.05)), 0.4, 1500, 10)
        konfeti(746, MP + Vector((0, 0, H * 1.05)), 26, ["#FFD54A", "#FF8A5C", "#7FD3FF"], yuk=6, yay=5, sure=60, tohum=11)
        kf(kafa3, 768, rot=(0, 0, yon(-1, 0))); kf(kafa3, 776, rot=(0, 0, yon(0, -1)))
        beden_yer(768, BQ, yon(1, 0)); beden_yer(776, BQ, yon(0, -1))
        el_salla(kafa3, 782, 866); el_salla(beden, 788, 872, "KolSag")
        kam(960, (62, -175, 84), (0, -12, 6), 30, 0)
    else:
        # KAFA BEDEN'in üstüne atlar, ışık patlaması, tek beden olurlar — KAFA jumps onto BEDEN, a burst of light, they become one
        bir = karakter("BIRLESIK", (0, 0, 0), 0, "#B07CFF", 1.0)
        kf(bir, 720, loc=tuple(BQ), rot=(0, 0, yon(0, -1)), scale=0.001)
        kam(721, MP + Vector((-1.0, -10.5, 3.6)), MP + Vector((-1.0, 0, 2.4)), 36, 1.3, kesme=True)
        kam(790, MP + Vector((-2.0, -12.0, 4.4)), BQ + Vector((0, 0, 2.6)), 36, 1.3)
        kf(kafa3, 722, rot=(0, 0, yon(0, -1))); kf(kafa3, 732, rot=(0, 0, yon(-1, 0)))
        beden_yer(722, BQ, yon(0, -1)); beden_yer(734, BQ, yon(0, -1))
        kf(kafa3, 738, loc=tuple(KQ), scale=(1, 1, 1)); kf(kafa3, 744, loc=tuple(KQ), scale=(1.08, 1.08, 0.82))   # Çömelir — crouches
        kf(kafa3, 748, scale=(1, 1, 1))
        zipla(kafa3, 748, KQ, BQ + Vector((0, 0, H * 0.7)), 3.4, 16)
        kf(kafa3, 764, scale=(1, 1, 1)); kf(kafa3, 768, scale=(0.001, 0.001, 0.001))
        kf(beden, 764, scale=(1, 1, 1)); kf(beden, 768, scale=(0.001, 0.001, 0.001))
        parla(765, BQ + Vector((0, 0, H * 0.6)), 1.7, 12000, 16)
        kf(bir, 766, loc=tuple(BQ), scale=0.001); kf(bir, 772, scale=1.32); kf(bir, 778, scale=1.08); kf(bir, 784, scale=1.15)
        konfeti(767, BQ + Vector((0, 0, H * 0.8)), 110, ["#FFD54A", "#FF6B3D", "#4FA3FF", "#B07CFF", "#5BD08A", "#FF8AB8"], yuk=12, yay=10, sure=150, tohum=5)
        kf(bir, 790, rot=(0, 0, yon(0, -1))); kf(bir, 836, rot=(0, 0, yon(0, -1) + 360))   # Kendi etrafında döner — spins around
        for n, z in (("KolSag", 150), ("KolSol", -150)):
            o = parca(bir, n)
            if o: kf(o, 838, rot=(0, 0, 0)); kf(o, 846, rot=(0, 0, z)); kf(o, 900, rot=(0, 0, z)); kf(o, 908, rot=(0, 0, 0))
        zipla(bir, 850, BQ, BQ, 1.4, 12)
        if SET == "birlesme":
            kam(791, BQ + Vector((0, -8.0, 3.2)), BQ + Vector((0, 0, 2.6)), 34, 1.2, kesme=True)
            kam(960, BQ + Vector((3.5, -14.0, 5.5)), BQ + Vector((0, 0, 2.6)), 34, 1.2)
            el_salla(bir, 912, 958, "KolSag")
        else:
            # Altın son: altına dönüşür, taç, yıldız yağmuru — gold ending: turns gold, a crown, a rain of stars
            kam(791, BQ + Vector((0, -7.5, 2.0)), BQ + Vector((0, 0, 2.8)), 32, 1.2, kesme=True)
            kam(880, BQ + Vector((0, -8.5, 1.4)), BQ + Vector((0, 0, 3.1)), 30, 1.2)
            kam(960, BQ + Vector((-4, -12.5, 2.2)), BQ + Vector((0, 0, 3.4)), 30, 1.2)
            altin = lin("#F2C14E")
            islenen = set()   # Paylaşılan malzeme bir kez anahtarlanır — a shared material is keyed only once
            for o in bir.children_recursive:
                if o.type != 'MESH': continue
                for sl in o.material_slots:
                    m = sl.material
                    if not m or m.name in islenen or not m.node_tree or any(t in m.name for t in ("Goz", "Parlama", "Gozbebek", "Cizgi", "Kontur")): continue
                    islenen.add(m.name)
                    pb = m.node_tree.nodes.get("Principled BSDF")
                    if not pb: continue
                    bc, me, ro = pb.inputs["Base Color"], pb.inputs["Metallic"], pb.inputs["Roughness"]
                    bc.keyframe_insert("default_value", frame=846); me.keyframe_insert("default_value", frame=846); ro.keyframe_insert("default_value", frame=846)
                    bc.default_value = (*altin, 1); me.default_value = 1.0; ro.default_value = 0.22
                    bc.keyframe_insert("default_value", frame=884); me.keyframe_insert("default_value", frame=884); ro.keyframe_insert("default_value", frame=884)
            parla(866, BQ + Vector((0, 0, H * 0.6)), 1.4, 8000, 14)
            # Taç: başın üstünde altın halka, sivri uçlar ve taşlar — the crown: a gold band, spikes and gems on the head
            tac = bpy.data.objects.new("Tac", None); sc.collection.objects.link(tac)
            mAltin = mat("TacAltin", "#F7C948", 0.2, metal=1.0); mTas = mat("TacTas", "#E8344E", 0.15, emis=1.2); mTas2 = mat("TacTas2", "#3FA7FF", 0.15, emis=1.2)
            halka_ = silindir("TacHalka", (0, 0, 0.18), 0.62, 0.36, mAltin, 40); halka_.parent = tac
            for k in range(8):
                a_ = k * math.pi / 4
                bpy.ops.mesh.primitive_cone_add(vertices=8, radius1=0.17, radius2=0.0, depth=0.5, location=(0.6 * math.cos(a_), 0.6 * math.sin(a_), 0.6))
                c_ = bpy.context.active_object; c_.data.materials.append(mAltin); c_.parent = tac
                kure("TacTop", (0.6 * math.cos(a_), 0.6 * math.sin(a_), 0.86), 0.07, mAltin, 12).parent = tac
                kure("TacTas", (0.64 * math.cos(a_ + 0.39), 0.64 * math.sin(a_ + 0.39), 0.18), 0.09, mTas if k % 2 else mTas2, 12).parent = tac
            tepe = BQ + Vector((0, 0, H * 1.1))
            kf(tac, 1, loc=tuple(tepe + Vector((0, 0, 30))), scale=0.001)
            kf(tac, 878, loc=tuple(tepe + Vector((0, 0, 6))), scale=1.0)
            kf(tac, 890, loc=tuple(tepe), scale=1.25); kf(tac, 896, scale=1.0)
            zipla(bir, 900, BQ, BQ, 1.0, 10)
            kf(tac, 900, loc=tuple(tepe)); kf(tac, 905, loc=tuple(tepe + Vector((0, 0, 1.0)))); kf(tac, 910, loc=tuple(tepe))
            konfeti(888, BQ + Vector((0, 0, 0)), 70, ["#FFD54A", "#FFE9A0", "#FFC23A"], sure=80, yildiz=True, tohum=9)
            isik('AREA', "AltinIsik", tuple(BQ + Vector((0, -6, 9))), 0, "#FFD27A", 8, tuple(BQ + Vector((0, 0, 2))))
            enerji(bpy.data.objects["AltinIsik"], [(1, 0), (846, 0), (884, 26000), (960, 30000)])
    kurgu_bitir()
