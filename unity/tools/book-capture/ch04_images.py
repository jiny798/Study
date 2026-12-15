"""4편 이미지 가공: 계정 표시 가리기, 번호 상자, 잘라 붙이기, 여러 패널 비교, webp 저장.

실행: python -I ch04_images.py <캡처 폴더> <블로그 이미지 폴더> [<확인용 png 폴더>]
예:   python -I ch04_images.py F:/study/captures/ch04 F:/study/jiny798.github.io/assets/img/posts/unity-basics

좌표는 4편 캡처(1934x1039, 2 by 3 레이아웃)에 맞춘 값이에요.
키 입력이 없는 장면(보통 Inspector, 짐벌 락, Package Manager)은 첫 번째 촬영분(first/)을 쓰고,
키 입력이 필요한 장면은 다시 찍은 캡처를 써요.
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


def start_mark(im, center, r=22):
    """출발 위치를 흰 점선 원으로 표시한다."""
    d = ImageDraw.Draw(im)
    cx, cy = center
    for a in range(0, 360, 30):
        d.arc((cx - r, cy - r, cx + r, cy + r), a, a + 15, fill=(255, 255, 255), width=3)
    d.text((cx, cy - r - 4), "출발", font=FONT_SMALL, fill=(255, 255, 255), anchor="mb",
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


# 4-01 같은 회전을 두 가지로: 보통 Inspector(오일러 각) / Debug Inspector(쿼터니언)
a = load("first/01-rot-normal.png")
box(a, (1503, 214, 1926, 237))                        # Rotation (0, 90, 0)
b = load("02-rot-debug.png")
box(b, (1500, 262, 1928, 362))                        # Local Rotation x y z w
save(row([label_panel(a.crop((1497, 88, 1934, 300)), "보통 모드: 오일러 각"),
          label_panel(b.crop((1497, 88, 1934, 420)), "Debug 모드: 쿼터니언")]),
     "4-01-euler-vs-quaternion", scale=1.1)

# 4-02 짐벌 락: (90, 30, 0)을 넣었는데 Inspector에는 (90, 0, -30)
im = load("first/03-gimbal-a.png")
box(im, (1503, 214, 1926, 237))
save(row([label_panel(im.crop((220, 170, 760, 480)), "X를 90도 돌린 플레이어"),
          label_panel(im.crop((1497, 88, 1934, 300)), "Inspector에 보이는 값")]),
     "4-02-gimbal-lock", scale=1.0)

# 4-03 위에서 본 이동: 시작 / Translate (로컬 기준) / position += (월드 기준)
CROP = (300, 200, 700, 520)
start = (414 - CROP[0], 320 - CROP[1])
s0 = load("06-top-start.png").crop(CROP)
s1 = start_mark(load("07-r1-translate.png").crop(CROP), start)
s2 = start_mark(load("08-r2-position.png").crop(CROP), start)
save(row([label_panel(s0, "시작 (앞은 +Z)"),
          label_panel(s1, "D: Translate"),
          label_panel(s2, "D: position +=")]), "4-03-translate-vs-position", scale=1.0)

# 4-04 최종 플레이: DontDestroyOnLoad 아래 @Managers, 이동 로그
im = mask_account(load("10-final-play.png"))
box(im, (968, 268, 1212, 305), 1, badge="below")     # DontDestroyOnLoad > @Managers
box(im, (1226, 208, 1494, 358), 2, badge="below")    # 이동/회전 로그
save(im.crop((0, 88, 1934, 1012)), "4-04-final-play", scale=0.8)

# 4-05 Package Manager: 기본 내장된 Input System 6.7.0
im = load("first/11-package-manager.png")
# 촬영용 임시 패키지(Packages - Other 줄과 그 항목)는 목록에서 잘라 내요
X0, X1 = 234, 533
part = im.crop((X0, 210, X1, 528))
bg = im.getpixel((380, 500))
ImageDraw.Draw(im).rectangle((X0, 162, X1, 528), fill=bg)
im.paste(part, (X0, 162))
box(im, (236, 210, 530, 234))                             # Packages - Unity > Input System 6.7.0
box(im, (540, 136, 905, 198))                            # 이름, 버전, 만든 곳
save(im.crop((0, 88, 910, 560)), "4-05-package-manager", scale=1.0)
