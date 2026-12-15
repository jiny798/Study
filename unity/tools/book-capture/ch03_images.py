"""3편 이미지 가공: 계정 표시 가리기, 번호 상자, 잘라 붙이기, 여러 패널 비교, webp 저장.

실행: python -I ch03_images.py <캡처 폴더> <블로그 이미지 폴더> [<확인용 png 폴더>]
예:   python -I ch03_images.py F:/study/captures/ch03 F:/study/jiny798.github.io/assets/img/posts/unity-basics

좌표는 3편 캡처(1934x1039, 2 by 3 레이아웃)에 맞춘 값이에요. 스크립트 템플릿 장면은
첫 번째 촬영분(first/ 폴더)을 쓰고, 나머지는 다시 찍은 캡처를 써요.
"""
import sys
from pathlib import Path
from PIL import Image, ImageDraw, ImageFont

SRC = Path(sys.argv[1])
OUT = Path(sys.argv[2])
PREVIEW = Path(sys.argv[3]) if len(sys.argv) > 3 else None
OUT.mkdir(parents=True, exist_ok=True)
if PREVIEW:
    PREVIEW.mkdir(parents=True, exist_ok=True)

ACCENT = (255, 140, 0)
FONT_NUM = ImageFont.truetype(r"C:\Windows\Fonts\arialbd.ttf", 20)
FONT_KO = ImageFont.truetype(r"C:\Windows\Fonts\malgunbd.ttf", 22)
FONT_SMALL = ImageFont.truetype(r"C:\Windows\Fonts\malgunbd.ttf", 18)


def load(name):
    return Image.open(SRC / name).convert("RGB")


def mask_account(im):
    """툴바의 계정 이니셜(사용자 이름 첫 글자)을 배경색으로 지운다."""
    bg = im.getpixel((150, 62))
    ImageDraw.Draw(im).rectangle((111, 59, 133, 79), fill=bg)
    return im


def hstack(im, spans, y0, y1, gap=6):
    parts = [im.crop((a, y0, b, y1)) for a, b in spans]
    out = Image.new("RGB", (sum(p.width for p in parts) + gap * (len(parts) - 1), y1 - y0), (25, 25, 25))
    x = 0
    for part in parts:
        out.paste(part, (x, 0)); x += part.width + gap
    return out


def box(im, rect, num=None, width=3, badge="tl"):
    d = ImageDraw.Draw(im)
    d.rounded_rectangle(rect, radius=6, outline=ACCENT, width=width)
    if num is not None:
        r = 15
        if badge == "tl":
            cx, cy = rect[0] + r + 4, rect[1] + r + 4
        elif badge == "tr":
            cx, cy = rect[2] - r - 4, rect[1] + r + 4
        elif badge == "br":
            cx, cy = rect[2] - r - 8, rect[3] - r - 8
        elif badge == "right":
            cx, cy = rect[2] + r + 6, (rect[1] + rect[3]) // 2
        elif badge == "left":
            cx, cy = rect[0] - r - 6, (rect[1] + rect[3]) // 2
        elif badge == "above":
            cx, cy = (rect[0] + rect[2]) // 2, rect[1] - r - 6
        else:  # below
            cx, cy = (rect[0] + rect[2]) // 2, rect[3] + r + 6
        d.ellipse((cx - r, cy - r, cx + r, cy + r), fill=ACCENT, outline=(255, 255, 255), width=2)
        d.text((cx, cy), str(num), font=FONT_NUM, fill=(255, 255, 255), anchor="mm")
    return im


def start_mark(im, center, r=24):
    """출발 위치를 흰 점선 원으로 표시한다."""
    d = ImageDraw.Draw(im)
    cx, cy = center
    for a in range(0, 360, 30):
        d.arc((cx - r, cy - r, cx + r, cy + r), a, a + 15, fill=(255, 255, 255), width=3)
    d.text((cx, cy + r + 4), "출발", font=FONT_SMALL, fill=(255, 255, 255), anchor="mt",
           stroke_width=2, stroke_fill=(40, 40, 40))
    return im


def save(im, name, scale=1.0):
    if scale != 1.0:
        im = im.resize((int(im.width * scale), int(im.height * scale)), Image.LANCZOS)
    im.save(OUT / f"{name}.webp", "WEBP", quality=90, method=6)
    if PREVIEW:
        im.save(PREVIEW / f"{name}.png")
    print(name, im.size, (OUT / f"{name}.webp").stat().st_size // 1024, "KB")


def label_panel(im, label):
    p = Image.new("RGB", (im.width + 20, im.height + 56), (40, 40, 40))
    ImageDraw.Draw(p).text((10, 10), label, font=FONT_KO, fill=ACCENT)
    p.paste(im, (10, 46))
    return p


def row(panels, gap=20):
    out = Image.new("RGB", (sum(p.width for p in panels) + gap * (len(panels) - 1),
                            max(p.height for p in panels)), (30, 30, 30))
    x = 0
    for p in panels:
        out.paste(p, (x, 0)); x += p.width + gap
    return out


# 3-01 바닥과 플레이어 (Scene, Hierarchy, Inspector)
im = mask_account(load("01-player-setup.png"))
box(im, (990, 270, 1066, 302), 1, badge="right")     # Player > Visor
box(im, (1512, 196, 1924, 214), 2, badge="left")     # Visor Position (로컬)
box(im, (418, 292, 502, 410), 3, badge="right")      # Scene 의 플레이어
box(im, (430, 738, 492, 826), 4, badge="right")      # Game 창의 플레이어
save(im.crop((0, 88, 1934, 1012)), "3-01-player-setup", scale=0.8)

# 3-02 Shaded Wireframe 으로 본 삼각형
im = load("02b-shaded-wireframe.png")
box(im, (580, 112, 616, 137), 1, badge="below")      # Shaded Wireframe 버튼
save(im.crop((8, 106, 913, 558)), "3-02-shaded-wireframe")

# 3-03 프로젝트 템플릿으로 만든 새 스크립트 (이름 짓는 중)
im = load("first/03-template-rename.png")
box(im, (1266, 296, 1500, 316), 1, badge="below")
save(im.crop((1222, 88, 1500, 380)), "3-03-script-template", scale=1.4)

# 3-04 deltaTime 없이: 0.51초 만에 z = 190
im = load("04-v1-too-fast.png")
box(im, (1226, 210, 1493, 246), 1, badge="below")    # 190프레임 ... 로그
box(im, (1838, 196, 1924, 214), 2, badge="below")    # Position Z 190
save(im.crop((1222, 88, 1934, 403)), "3-04-v1-too-fast", scale=1.2)

# 3-05 Speed 가 Inspector 에 보여요
im = load("05-v2-speed.png")
box(im, (1500, 373, 1924, 394), 1, badge="br")
save(im.crop((1497, 88, 1934, 402)), "3-05-speed-inspector", scale=1.2)

# 3-06 돌려 놓은 플레이어: 시작 / position += (월드) / Translate (로컬)
CROP = (250, 160, 800, 540)
start = (414 - CROP[0], 454 - CROP[1])
a = load("07-rot-start.png").crop(CROP)
b = start_mark(load("08-rot-world-after.png").crop(CROP), start)
c = start_mark(load("12-rot-local-after.png").crop(CROP), start)
save(row([label_panel(a, "시작 (Y 90도, Visor는 오른쪽)"),
          label_panel(b, "position += 방향 (월드 기준)"),
          label_panel(c, "Translate(방향) (로컬 기준)")]), "3-06-world-vs-local", scale=0.8)

# 3-07 이동 도구 핸들: Global / Local
def handle(src, label):
    im = load(src)
    box(im, (106, 113, 184, 137), 1, badge="below")  # Global / Local 버튼
    box(im, (380, 290, 560, 400), 2, badge="right")  # 화살표 핸들
    return label_panel(im.crop((8, 106, 700, 520)), label)

save(row([handle("09-handle-global.png", "Global (월드 축)"),
          handle("10-handle-local.png", "Local (Player 축)")]), "3-07-handle-global-local", scale=0.8)

# 3-08 Chaser 컴포넌트 (Target 에 Player 연결)
im = load("15-chaser-inspector.png")
box(im, (1500, 444, 1924, 465), 1, badge="br")
save(im.crop((1497, 88, 1934, 506)), "3-08-chaser-inspector", scale=1.2)

# 3-09 Chaser 플레이: 따라와서 멈춤 / 플레이어가 앞으로 / 다시 따라옴
GC = (200, 640, 720, 900)
save(row([label_panel(load("16-chaser-arrived.png").crop(GC), "1. 다가와서 멈춰요"),
          label_panel(load("17-chaser-follow.png").crop(GC), "2. W로 앞으로 가면"),
          label_panel(load("18-chaser-caught.png").crop(GC), "3. 다시 따라와요")]),
     "3-09-chaser-play", scale=0.85)
