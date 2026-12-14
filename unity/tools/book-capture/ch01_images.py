"""1편 이미지 가공 예시: 계정 표시 가리기, 캡처 도구 흔적 지우기, 번호 상자, 잘라 붙이기, webp 저장.

실행: python -I ch01_images.py <캡처 폴더> <블로그 이미지 폴더> [<확인용 png 폴더>]
예:   python -I ch01_images.py F:/study/captures/ch01 F:/study/jiny798.github.io/assets/img/posts/unity-basics

좌표는 1편 캡처(1600x900, 1934x1039)에 맞춘 값이에요. 다음 편은 이 파일을 복사해서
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


# 1-01 허브 첫 화면 (오른쪽 위 프로필 아이콘은 미리 배경색과 회색 원으로 가려 둔 파일)
save(Image.open(SRC / "hub-projects-masked.png").convert("RGB"), "1-01-hub-projects")

# 1-02 기본 레이아웃 (1600x900)
im = remove_editor_folder(mask_account(load("01-default-layout.png")), "default")
box(im, (310, 91, 1215, 547), 1, badge="br")  # Scene
box(im, (392, 91, 448, 108), 2, badge="right")  # Game 탭
box(im, (9, 91, 305, 547), 3, badge="br")    # Hierarchy
box(im, (1219, 91, 1591, 867), 4, badge="br")  # Inspector
box(im, (9, 556, 1215, 867), 5, badge="br")   # Project
box(im, (94, 556, 168, 574), 6, badge="right")  # Console 탭
box(im, (747, 56, 852, 82), 7, badge="left")    # Play 버튼
box(im, (1445, 56, 1525, 82), 8, badge="left")  # Layout
save(im, "1-02-editor-default")

# 1-03 Input Manager 안내 줄 (버전 차이)
im = load("01-default-layout.png").crop((8, 870, 830, 892))
save(im, "1-03-input-manager-notice")

# 1-04 2 by 3 레이아웃 (1934x1039)
im = remove_editor_folder(mask_account(load("02-layout-2by3.png")), "2by3")
box(im, (9, 89, 911, 557), 1, badge="br")             # Scene
box(im, (9, 563, 911, 1007), 2, badge="br")           # Game
box(im, (915, 89, 1217, 1007), 3, badge="br")         # Hierarchy
box(im, (1223, 89, 1493, 1007), 4, badge="br")        # Project
box(im, (1498, 89, 1925, 1007), 5, badge="br")        # Inspector
box(im, (1781, 56, 1858, 82), 6, badge="left")  # 2 by 3 드롭다운
save(im, "1-04-layout-2by3", scale=0.85)

# 1-05 빈 게임 오브젝트 (Hierarchy + Inspector 위쪽)
im = load("04-script-created.png")
box(im, (975, 158, 1082, 174), 1, badge="right")  # SampleScene*
box(im, (988, 207, 1078, 222), 2, badge="right")  # HelloObject
box(im, (1500, 172, 1924, 256), 3, badge="tr")  # Transform
save(hstack(im, [(914, 1218), (1497, 1926)], 88, 300), "1-05-create-empty")

# 1-06 스크립트 선택 시 Inspector (코드 미리보기)
im = load("05-script-final.png").crop((1497, 88, 1926, 480))
save(im, "1-06-script-inspector")

# 1-07 컴포넌트로 붙인 뒤 (Hierarchy 아이콘 + Inspector)
im = load("04-script-template.png")
box(im, (1500, 264, 1924, 308), 1, badge="tr")    # Hello Unity (Script)
box(im, (988, 207, 1078, 222), 2, badge="right")  # HelloObject 아이콘
save(hstack(im, [(914, 1218), (1497, 1926)], 88, 350), "1-07-component-attached")

# 1-08 플레이 모드 + Console (전체)
im = mask_account(load("07-play-console.png"))
box(im, (916, 56, 1018, 82), 1, badge="left")     # 정지 버튼(재생 중)
box(im, (1226, 133, 1494, 167), 2, badge="below") # Console 메시지
box(im, (9, 1010, 110, 1030), 3, badge="right")      # 상태 표시줄
save(im, "1-08-play-console", scale=0.85)

# 1-09 Console 확대
im = load("07-play-console.png").crop((1222, 88, 1496, 175))
save(im, "1-09-console-zoom", scale=2.0)

# 1-10 저장 전/후 비교 (Hierarchy 씬 이름 + 창 제목)
def panel(src, label):
    full = load(src)
    title = full.crop((30, 4, 540, 27))
    hier = full.crop((914, 140, 1218, 225))
    w = max(title.width, hier.width) + 20
    p = Image.new("RGB", (w, 46 + title.height + 12 + hier.height + 10), (40, 40, 40))
    d = ImageDraw.Draw(p)
    d.text((10, 8), label, font=FONT_KO, fill=ACCENT)
    p.paste(title, (10, 44))
    p.paste(hier, (10, 44 + title.height + 12))
    return p

a, b = panel("08-before-save.png", "저장 전"), panel("09-after-save.png", "저장 후")
cmp = Image.new("RGB", (a.width + b.width + 20, max(a.height, b.height)), (30, 30, 30))
cmp.paste(a, (0, 0)); cmp.paste(b, (a.width + 20, 0))
save(cmp, "1-10-save-before-after")
