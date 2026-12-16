"""
Original offline 3D OBJ mesh and PCM WAV audio generator for
TN Truck Simulator - Roads of Tamil Nadu (MIT License, 2026 maniraja7806-afk).
Generates authentic Indian commercial lorry meshes, Tamil Nadu scenery meshes,
and synthesized diesel/horn/brake/rain/music WAV assets with zero external dependencies.
"""

import math
import os
import random
import struct
import wave

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))


def write_obj(path, vertices, faces, name="Mesh"):
    os.makedirs(os.path.dirname(path), exist_ok=True)
    with open(path, "w", encoding="utf-8") as f:
        f.write(f"# Original procedural mesh: {name}\n")
        f.write(f"o {name}\n")
        for x, y, z in vertices:
            f.write(f"v {x:.5f} {y:.5f} {z:.5f}\n")
        for face in faces:
            idx_str = " ".join(str(i + 1) for i in face)
            f.write(f"f {idx_str}\n")


def add_box(verts, faces, cx, cy, cz, sx, sy, sz):
    hx, hy, hz = sx * 0.5, sy * 0.5, sz * 0.5
    base = len(verts)
    pts = [
        (cx - hx, cy - hy, cz - hz),
        (cx + hx, cy - hy, cz - hz),
        (cx + hx, cy + hy, cz - hz),
        (cx - hx, cy + hy, cz - hz),
        (cx - hx, cy - hy, cz + hz),
        (cx + hx, cy - hy, cz + hz),
        (cx + hx, cy + hy, cz + hz),
        (cx - hx, cy + hy, cz + hz),
    ]
    verts.extend(pts)
    box_faces = [
        (0, 3, 2, 1),
        (4, 5, 6, 7),
        (0, 1, 5, 4),
        (2, 3, 7, 6),
        (0, 4, 7, 3),
        (1, 2, 6, 5),
    ]
    for a, b, c, d in box_faces:
        faces.append((base + a, base + b, base + c, base + d))


def generate_truck_meshes():
    # 1. Indian Lorry Cabin (short-nose / semi-forward cab + roof crown + visor)
    v, f = [], []
    add_box(v, f, 0.0, 1.55, 1.95, 2.26, 1.55, 1.75)   # main cab body
    add_box(v, f, 0.0, 1.12, 2.95, 2.10, 0.72, 0.65)   # classic Indian short nose hood
    add_box(v, f, 0.0, 2.40, 1.95, 2.14, 0.22, 1.62)   # crowned roof carrier base
    add_box(v, f, 0.0, 2.22, 2.86, 2.22, 0.14, 0.35)   # decorative sun visor
    add_box(v, f, 0.0, 0.66, 3.30, 2.34, 0.28, 0.22)   # heavy steel front bumper
    write_obj(os.path.join(ROOT, "Assets/Models/Trucks/tn_lorry_cab.obj"), v, f, "TN_Lorry_Cab")

    # 2. Ladder Chassis & Fuel Tank
    v, f = [], []
    add_box(v, f, -0.45, 0.75, -0.30, 0.18, 0.28, 6.90)
    add_box(v, f, 0.45, 0.75, -0.30, 0.18, 0.28, 6.90)
    add_box(v, f, -0.82, 0.68, 0.45, 0.45, 0.45, 1.15)  # diesel fuel tank
    add_box(v, f, 0.82, 0.68, 0.55, 0.40, 0.38, 0.75)   # battery/air tank box
    write_obj(os.path.join(ROOT, "Assets/Models/Trucks/tn_lorry_chassis.obj"), v, f, "TN_Lorry_Chassis")

    # 3. High-Rail Tamil Nadu Wooden/Steel Cargo Body
    v, f = [], []
    add_box(v, f, 0.0, 1.05, -1.35, 2.36, 0.22, 4.55)   # bed floor
    add_box(v, f, -1.12, 1.85, -1.35, 0.12, 1.42, 4.55) # left wooden/painted rail
    add_box(v, f, 1.12, 1.85, -1.35, 0.12, 1.42, 4.55)  # right rail
    add_box(v, f, 0.0, 1.85, 0.86, 2.36, 1.42, 0.12)    # headboard
    add_box(v, f, 0.0, 1.80, -3.56, 2.36, 1.32, 0.12)   # painted rear tailgate
    write_obj(os.path.join(ROOT, "Assets/Models/Trucks/tn_lorry_cargo_bed.obj"), v, f, "TN_Lorry_CargoBed")

    # 4. Heavy Commercial Wheel (cylinder along X axis)
    v, f = [], []
    segs = 16
    r_outer = 0.52
    width = 0.32
    for side_x in (-width * 0.5, width * 0.5):
        for i in range(segs):
            a = 2.0 * math.pi * i / segs
            v.append((side_x, math.cos(a) * r_outer, math.sin(a) * r_outer))
    for i in range(segs):
        ni = (i + 1) % segs
        f.append((i, ni, segs + ni, segs + i))
    # hub caps
    left_center = len(v)
    v.append((-width * 0.5, 0.0, 0.0))
    right_center = len(v)
    v.append((width * 0.5, 0.0, 0.0))
    for i in range(segs):
        ni = (i + 1) % segs
        f.append((left_center, ni, i))
        f.append((right_center, segs + i, segs + ni))
    write_obj(os.path.join(ROOT, "Assets/Models/Trucks/tn_lorry_wheel.obj"), v, f, "TN_Lorry_Wheel")


def generate_environment_meshes():
    # 1. Coconut Palm Tree (Tamil Nadu coastal/highway staple)
    v, f = [], []
    trunk_segs = 6
    trunk_h = 8.5
    for s in range(trunk_segs):
        t0 = s / trunk_segs
        t1 = (s + 1) / trunk_segs
        lean0 = math.sin(t0 * 1.4) * 0.55
        lean1 = math.sin(t1 * 1.4) * 0.55
        r = 0.24 * (1.0 - 0.45 * t0)
        add_box(v, f, (lean0 + lean1) * 0.5, (t0 + t1) * 0.5 * trunk_h, 0.0, r * 2, trunk_h / trunk_segs + 0.05, r * 2)
    top_x = math.sin(1.4) * 0.55
    for frond in range(8):
        ang = 2.0 * math.pi * frond / 8.0
        fx = top_x + math.cos(ang) * 1.65
        fz = math.sin(ang) * 1.65
        add_box(v, f, fx, trunk_h - 0.15, fz, 1.8 if abs(math.cos(ang)) > 0.5 else 0.5, 0.14, 1.8 if abs(math.sin(ang)) > 0.5 else 0.5)
    write_obj(os.path.join(ROOT, "Assets/Models/Environment/coconut_palm.obj"), v, f, "Coconut_Palm")

    # 2. Highway Toll Plaza
    v, f = [], []
    add_box(v, f, -6.5, 2.6, 0.0, 1.0, 5.2, 3.0)
    add_box(v, f, 0.0, 2.6, 0.0, 1.0, 5.2, 3.0)
    add_box(v, f, 6.5, 2.6, 0.0, 1.0, 5.2, 3.0)
    add_box(v, f, 0.0, 5.6, 0.0, 15.5, 1.1, 4.6)
    write_obj(os.path.join(ROOT, "Assets/Models/Environment/toll_plaza.obj"), v, f, "Toll_Plaza")

    # 3. Petrol Bunk Canopy & Pumps
    v, f = [], []
    add_box(v, f, 0.0, 4.8, 0.0, 10.0, 0.9, 7.0)
    add_box(v, f, -3.5, 2.4, 0.0, 0.55, 4.8, 0.55)
    add_box(v, f, 3.5, 2.4, 0.0, 0.55, 4.8, 0.55)
    add_box(v, f, 0.0, 1.05, 0.0, 2.4, 1.8, 0.9)
    write_obj(os.path.join(ROOT, "Assets/Models/Environment/petrol_bunk.obj"), v, f, "Petrol_Bunk")

    # 4. Indian NH/SH Milestone Marker
    v, f = [], []
    add_box(v, f, 0.0, 0.45, 0.0, 0.65, 0.90, 0.28)
    add_box(v, f, 0.0, 0.95, 0.0, 0.55, 0.20, 0.24)
    write_obj(os.path.join(ROOT, "Assets/Models/Environment/milestone_sign.obj"), v, f, "Milestone_Sign")


def write_wav(path, samples, sample_rate=22050):
    os.makedirs(os.path.dirname(path), exist_ok=True)
    with wave.open(path, "w") as wf:
        wf.setnchannels(1)
        wf.setsampwidth(2)
        wf.setframerate(sample_rate)
        packed = b"".join(struct.pack("<h", max(-32767, min(32767, int(s * 32767)))) for s in samples)
        wf.writeframes(packed)


def generate_audio_assets():
    sr = 22050
    rng = random.Random(42)

    # 1. Diesel Idle Loop (1.5s)
    n = int(sr * 1.5)
    idle = []
    for i in range(n):
        t = i / sr
        pulse = 0.35 * math.sin(2 * math.pi * 34 * t) + 0.20 * math.sin(2 * math.pi * 68 * t) + 0.12 * math.sin(2 * math.pi * 102 * t)
        chug = 0.65 + 0.35 * math.sin(2 * math.pi * 11.333 * t)
        idle.append(pulse * chug + 0.04 * (rng.random() * 2 - 1))
    write_wav(os.path.join(ROOT, "Assets/Audio/SFX/diesel_idle.wav"), idle, sr)

    # 2. Diesel High-RPM Rev Loop (1.5s)
    rev = []
    for i in range(n):
        t = i / sr
        pulse = 0.38 * math.sin(2 * math.pi * 88 * t) + 0.25 * math.sin(2 * math.pi * 176 * t) + 0.15 * math.sin(2 * math.pi * 264 * t)
        growl = 0.7 + 0.3 * math.sin(2 * math.pi * 29.333 * t)
        rev.append(pulse * growl + 0.06 * (rng.random() * 2 - 1))
    write_wav(os.path.join(ROOT, "Assets/Audio/SFX/diesel_rev.wav"), rev, sr)

    # 3. Authentic Dual-Tone Indian Lorry Horn (0.85s)
    horn_n = int(sr * 0.85)
    horn = []
    for i in range(horn_n):
        t = i / sr
        env = min(1.0, t / 0.04) * min(1.0, (0.85 - t) / 0.06)
        f1 = 311.13  # D#4
        f2 = 392.00  # G4
        s = (
            0.35 * math.sin(2 * math.pi * f1 * t)
            + 0.22 * math.sin(2 * math.pi * f1 * 2 * t)
            + 0.35 * math.sin(2 * math.pi * f2 * t)
            + 0.20 * math.sin(2 * math.pi * f2 * 2 * t)
        )
        horn.append(s * env * 0.75)
    write_wav(os.path.join(ROOT, "Assets/Audio/SFX/tn_horn.wav"), horn, sr)

    # 4. Air Brake Release Hiss (0.55s)
    brk_n = int(sr * 0.55)
    brk = []
    lp = 0.0
    for i in range(brk_n):
        t = i / sr
        env = math.exp(-t * 5.2) * min(1.0, t / 0.015)
        raw = rng.random() * 2 - 1
        lp = lp * 0.35 + raw * 0.65
        brk.append((raw - lp * 0.5) * env * 0.75)
    write_wav(os.path.join(ROOT, "Assets/Audio/SFX/air_brake.wav"), brk, sr)

    # 5. Indicator Relay Tick (0.12s)
    tick_n = int(sr * 0.12)
    tick = []
    for i in range(tick_n):
        t = i / sr
        env = math.exp(-t * 55.0)
        tick.append(0.7 * math.sin(2 * math.pi * 1150 * t) * env)
    write_wav(os.path.join(ROOT, "Assets/Audio/SFX/indicator_tick.wav"), tick, sr)

    # 6. Collision Thud (0.45s)
    col_n = int(sr * 0.45)
    col = []
    for i in range(col_n):
        t = i / sr
        env = math.exp(-t * 9.5)
        s = 0.6 * math.sin(2 * math.pi * (95 - 50 * t) * t) + 0.3 * (rng.random() * 2 - 1)
        col.append(s * env * 0.85)
    write_wav(os.path.join(ROOT, "Assets/Audio/SFX/collision_thud.wav"), col, sr)

    # 7. Rain Ambience Loop (2.0s)
    rain_n = int(sr * 2.0)
    rain = []
    lp = 0.0
    for i in range(rain_n):
        raw = rng.random() * 2 - 1
        lp = lp * 0.78 + raw * 0.22
        rain.append(lp * 0.45)
    write_wav(os.path.join(ROOT, "Assets/Audio/Ambience/rain_loop.wav"), rain, sr)

    # 8. Original Tamil Highway Folk-Groove Instrumental Loop (8.0s, 120 BPM)
    mus_n = int(sr * 8.0)
    # D minor pentatonic / South Indian folk groove notes (Hz)
    melody = [293.66, 349.23, 392.00, 440.00, 523.25, 440.00, 392.00, 349.23,
              293.66, 329.63, 349.23, 440.00, 392.00, 349.23, 329.63, 293.66]
    bass = [146.83, 146.83, 174.61, 196.00, 146.83, 146.83, 130.81, 146.83]
    mus = []
    for i in range(mus_n):
        t = i / sr
        step = int(t / 0.5) % len(melody)
        local_t = t % 0.5
        env_m = min(1.0, local_t / 0.02) * math.exp(-local_t * 3.8)
        f_m = melody[step]
        lead = (0.30 * math.sin(2 * math.pi * f_m * t) + 0.10 * math.sin(4 * math.pi * f_m * t)) * env_m

        b_step = int(t / 1.0) % len(bass)
        b_t = t % 1.0
        f_b = bass[b_step]
        b_env = math.exp(-b_t * 2.2)
        b_sig = 0.28 * math.sin(2 * math.pi * f_b * t) * b_env

        # parai / dholak percussive pulse every 0.25s
        p_t = t % 0.25
        kick = 0.22 * math.sin(2 * math.pi * 82 * p_t) * math.exp(-p_t * 18.0)
        mus.append((lead + b_sig + kick) * 0.7)
    write_wav(os.path.join(ROOT, "Assets/Audio/Music/tamil_highway_folk.wav"), mus, sr)


if __name__ == "__main__":
    generate_truck_meshes()
    generate_environment_meshes()
    generate_audio_assets()
    print("Generated 4 truck OBJ meshes, 4 environment OBJ meshes, and 8 WAV audio files.")
