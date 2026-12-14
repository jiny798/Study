"""2편 이미지 가공: 계정 표시 가리기, 캡처 도구 흔적 지우기, 번호 상자, 잘라 붙이기, webp 저장.

실행: python -I ch02_images.py <캡처 폴더> <블로그 이미지 폴더> [<확인용 png 폴더>]
예:   python -I ch02_images.py F:/study/captures/ch02 F:/study/jiny798.github.io/assets/img/posts/unity-basics

좌표는 2편 캡처(1934x1039, 2 by 3 레이아웃)에 맞춘 값이에요. 다음 편은 이 파일을 복사해서
chNN_images.py 로 만들고, 캡처를 확대해 보며 좌표를 새로 잡아요.
확인용 png 폴더를 주면 같은 그림을 png 로도 저장해요(webp 는 미리보기가 불편해서).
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


def load(name):
    return Image.open(SRC / name).convert("RGB")


def mask_account(im):
    """툴바의 계정 이니셜(사용자 이름 첫 글자)을 배경색으로 지운다."""
    bg = im.getpixel((150, 62))
    ImageDraw.Draw(im).rectangle((111, 59, 133, 79), fill=bg)
    return im


def remove_editor_folder(im, kind):
    """캡처 도구용 Assets/Editor 폴더 줄을 지우고 아래 줄을 당긴다."""
    if kind == "default":      # 01-default-layout (1600x900)
        x0, x1, row, end = 11, 213, 692, 788
        bg = im.getpixel((150, 795))
        tile = im.crop((301, 628, 378, 712)); im.paste(tile, (224, 628))
        ImageDraw.Draw(im).rectangle((301, 628, 378, 712), fill=im.getpixel((500, 660)))
    else:                      # 02-layout-2by3 (1934x1039)
        x0, x1, row, end = 1226, 1490, 152, 248
        bg = im.getpixel((1300, 262))
    band = im.crop((x0, row + 16, x1, end)); im.paste(band, (x0, row))
    ImageDraw.Draw(im).rectangle((x0, end - 16, x1 - 1, end), fill=bg)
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
        else:  # below
            cx, cy = (rect[0] + rect[2]) // 2, rect[3] + r + 6
        d.ellipse((cx - r, cy - r, cx + r, cy + r), fill=ACCENT, outline=(255, 255, 255), width=2)
        d.text((cx, cy), str(num), font=FONT_NUM, fill=(255, 255, 255), anchor="mm")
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


def side_by_side(a, b, gap=20):
    out = Image.new("RGB", (a.width + b.width + gap, max(a.height, b.height)), (30, 30, 30))
    out.paste(a, (0, 0)); out.paste(b, (a.width + gap, 0))
    return out


# 2-01 큐브의 컴포넌트 (Hierarchy + Inspector)
im = load("01-cube.png")
box(im, (1500, 172, 1924, 256), 1, badge="tr")       # Transform
box(im, (1500, 264, 1924, 308), 2, badge="tr")       # Mesh Filter
box(im, (1536, 316, 1858, 335), 3, badge="left")     # Mesh Renderer
box(im, (1536, 338, 1858, 357), 4, badge="right")    # Box Collider
save(hstack(im, [(914, 1218), (1497, 1926)], 88, 420), "2-01-cube-components")

# 2-02 빈 게임 오브젝트에 조립한 MyCube (머티리얼이 비어서 분홍색)
im = mask_account(load("02-mycube-raw.png"))
box(im, (988, 239, 1060, 254), 1, badge="right")     # MyCube
box(im, (492, 296, 612, 434), 2, badge="right")      # 분홍색 큐브 (Scene)
box(im, (1500, 340, 1924, 358), 3, badge="left")     # Materials 1 (비어 있음)
save(im, "2-02-mycube-magenta", scale=0.85)

# 2-03 머티리얼을 넣기 전/후 (Game 창)
a = label_panel(load("02-mycube-raw.png").crop((230, 815, 700, 975)), "머티리얼이 비어 있을 때")
b = label_panel(load("03-mycube-material.png").crop((230, 815, 700, 975)), "Default-Material을 넣은 뒤")
save(side_by_side(a, b), "2-03-material-before-after")

# 2-04 Rotator 컴포넌트 (Inspector)
im = load("04-rotator-edit.png")
box(im, (1500, 330, 1924, 395), 1, badge="br")
save(im.crop((1497, 88, 1926, 420)), "2-04-rotator-inspector")

# 2-05 플레이 중 돌아가는 MyCube
im = mask_account(load("05-rotator-play.png"))
box(im, (916, 56, 1018, 82), 1, badge="left")        # 정지 버튼(재생 중)
box(im, (1770, 215, 1838, 235), 2, badge="below")    # Rotation Y
box(im, (505, 836, 635, 968), 3, badge="right")      # Game 창의 MyCube
save(im, "2-05-rotator-play", scale=0.85)

# 2-06 MonoBehaviour 확인 (Console)
im = load("06-check-console.png")
ImageDraw.Draw(im).rectangle((1190, 88, 1221, 480), fill=(40, 40, 40))   # 왼쪽 Hierarchy 조각 지우기
box(im, (1226, 171, 1493, 398), 1, badge="left")
box(im, (1226, 401, 1493, 436), 2, badge="left")
box(im, (1226, 439, 1493, 474), 3, badge="left")
save(im.crop((1190, 88, 1496, 480)), "2-06-monobehaviour-check", scale=1.4)

# 2-07 @Managers 와 폴더 정리 (Hierarchy + Project)
im = load("07-managers-setup.png")
box(im, (988, 239, 1080, 254), 1, badge="right")     # @Managers
box(im, (1266, 183, 1362, 215), 2, badge="right")    # Scripts/Managers/Managers
box(im, (1266, 216, 1432, 263), 3, badge="right")    # Practice
save(im.crop((914, 88, 1497, 320)), "2-07-managers-setup", scale=1.2)

# 2-08 이름을 바꾸면 Find 가 실패 (Hierarchy + Console)
im = load("09-nullref.png")
box(im, (988, 239, 1070, 254), 1, badge="right")     # Managers 로 바뀐 이름
box(im, (1226, 171, 1493, 205), 2, badge="below")    # 빨간 오류
save(im.crop((914, 88, 1497, 260)), "2-08-find-nullref", scale=1.2)

# 2-09 DontDestroyOnLoad (씬에 둔 경우 / 씬에 없는 경우)
def ddol(src, label):
    im = load(src)
    box(im, (976, 238, 1114, 274), 1, badge="right")
    return label_panel(im.crop((914, 88, 1497, 285)), label)

save(side_by_side(ddol("10-ddol.png", "씬에 @Managers를 놓아 둔 경우"),
                  ddol("11-ddol-auto.png", "씬에 @Managers가 없는 경우")), "2-09-dontdestroyonload")
