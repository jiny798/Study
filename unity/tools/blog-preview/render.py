"""블로그 글 간이 미리보기 (Ruby/Jekyll 이 없을 때 대용).

Chirpy 글에서 쓰는 문법(제목, 목록, 표, 코드 상자 + {: file=...}, prompt 상자, 그림 + _캡션_)만
간단히 HTML 로 바꿔요. 실제 사이트와 똑같지는 않으니 그림 경로, 순서, 캡션 확인용으로만 써요.

1) python -I render.py <글.md> <블로그 저장소> <출력.html>
2) python -I server.py <출력.html> <블로그 저장소> 4801
   → http://localhost:4801 에서 / 는 미리보기, /assets/... 는 블로그 저장소 파일
"""
import html
import re
import sys
from pathlib import Path

src = Path(sys.argv[1])
site_root = Path(sys.argv[2])
out = Path(sys.argv[3])

text = src.read_text(encoding="utf-8")
_, fm, body = text.split("---", 2)
meta = dict(re.findall(r'^(\w+):\s*"?(.*?)"?\s*$', fm, re.M))


def inline(s):
    s = html.escape(s, quote=False)
    s = re.sub(r"`([^`]+)`", lambda m: f"<code>{m.group(1)}</code>", s)
    s = re.sub(r"\*\*(.+?)\*\*", r"<strong>\1</strong>", s)
    s = re.sub(r"\[([^\]]+)\]\(([^)]+)\)", r'<a href="\2">\1</a>', s)
    return s


def img_src(p):
    return p


def render(lines):
    outp, i = [], 0
    while i < len(lines):
        ln = lines[i]
        if not ln.strip():
            i += 1; continue
        if ln.startswith("```"):
            lang = ln[3:].strip(); j = i + 1; code = []
            while not lines[j].startswith("```"):
                code.append(lines[j]); j += 1
            j += 1; fname = ""
            if j < len(lines) and lines[j].startswith("{: file="):
                fname = re.search(r'file="([^"]+)"', lines[j]).group(1); j += 1
            head = f'<div class="code-head">{html.escape(fname or lang)}</div>'
            outp.append(f'<div class="code">{head}<pre>{html.escape(chr(10).join(code))}</pre></div>')
            i = j; continue
        if ln.startswith(">"):
            j = i; inner = []
            while j < len(lines) and lines[j].startswith(">"):
                inner.append(lines[j][1:].removeprefix(" ")); j += 1
            cls = ""
            if j < len(lines) and lines[j].startswith("{: .prompt-"):
                cls = re.search(r"prompt-(\w+)", lines[j]).group(1); j += 1
            outp.append(f'<blockquote class="prompt {cls}">{render(inner)}</blockquote>')
            i = j; continue
        if ln.startswith("#"):
            n = len(ln) - len(ln.lstrip("#"))
            outp.append(f"<h{n}>{inline(ln[n:].strip())}</h{n}>"); i += 1; continue
        if ln.startswith("!["):
            m = re.match(r"!\[([^\]]*)\]\(([^)]+)\)", ln)
            cap = ""
            if i + 1 < len(lines) and lines[i + 1].startswith("_") and lines[i + 1].rstrip().endswith("_"):
                cap = f'<figcaption>{inline(lines[i + 1].strip()[1:-1])}</figcaption>'; i += 1
            outp.append(f'<figure><img src="{img_src(m.group(2))}" alt="{html.escape(m.group(1))}">{cap}</figure>')
            i += 1; continue
        if ln.startswith("|"):
            rows = []
            while i < len(lines) and lines[i].startswith("|"):
                cells = [c.strip() for c in lines[i].strip().strip("|").split("|")]
                if not all(set(c) <= set("-: ") for c in cells):
                    rows.append(cells)
                i += 1
            h = "".join(f"<th>{inline(c)}</th>" for c in rows[0])
            b = "".join("<tr>" + "".join(f"<td>{inline(c)}</td>" for c in r) + "</tr>" for r in rows[1:])
            outp.append(f"<table><thead><tr>{h}</tr></thead><tbody>{b}</tbody></table>"); continue
        m = re.match(r"^(\d+\.|-) ", ln)
        if m:
            tag = "ol" if m.group(1) != "-" else "ul"; items = []
            while i < len(lines) and (re.match(r"^(\d+\.|-) ", lines[i]) or lines[i].startswith("   ")):
                if lines[i].startswith("   "):
                    items[-1][1].append(lines[i].strip()); i += 1; continue
                items.append([re.sub(r"^(\d+\.|-) ", "", lines[i]), []]); i += 1
            lis = []
            for t, sub in items:
                subh = ""
                if sub:
                    subh = "<ul>" + "".join(f"<li>{inline(re.sub(r'^- ', '', x))}</li>" for x in sub) + "</ul>"
                lis.append(f"<li>{inline(t)}{subh}</li>")
            outp.append(f"<{tag}>{''.join(lis)}</{tag}>"); continue
        para = []
        while i < len(lines) and lines[i].strip() and not re.match(r"^(#|```|>|!\[|\||\d+\. |- )", lines[i]):
            para.append(lines[i]); i += 1
        outp.append(f"<p>{inline(' '.join(para))}</p>")
    return "\n".join(outp)


css = """
body{font-family:'Malgun Gothic',sans-serif;background:#1b1b1e;color:#d0d0d0;margin:0}
main{max-width:820px;margin:0 auto;padding:32px 24px 80px;line-height:1.8;font-size:16px}
h1{font-size:1.9em;color:#eee;line-height:1.4} h2{margin-top:2.4em;border-bottom:1px solid #333;padding-bottom:.3em;color:#eee}
h3{margin-top:1.8em;color:#e0e0e0} a{color:#8ab4f8} strong{color:#f0f0f0}
code{background:#2b2b2f;padding:1px 5px;border-radius:4px;font-family:Consolas,monospace;font-size:.9em;color:#f2a6a6}
.code{background:#151518;border:1px solid #333;border-radius:8px;margin:1em 0;overflow:hidden}
.code-head{background:#232327;color:#aaa;font-size:.8em;padding:4px 12px;font-family:Consolas,monospace}
pre{margin:0;padding:12px 16px;overflow-x:auto;font-family:Consolas,monospace;font-size:14px;line-height:1.55;color:#e6e6e6}
blockquote.prompt{margin:1.2em 0;padding:.6em 1em;border-left:5px solid #888;border-radius:6px;background:#26262a}
blockquote.info{border-color:#4a90d9;background:#1f2a36} blockquote.tip{border-color:#2fa86a;background:#1d2f26}
blockquote.warning{border-color:#e0a030;background:#332a1a} blockquote.danger{border-color:#d9534f;background:#361e1e}
blockquote p{margin:.4em 0} figure{margin:1.2em 0;text-align:center} img{max-width:100%;border-radius:6px}
figcaption{font-size:.88em;color:#999;font-style:italic;margin-top:.4em}
table{border-collapse:collapse;margin:1em 0} th,td{border:1px solid #3a3a3a;padding:6px 14px} th{background:#2a2a2e}
.meta{color:#888;font-size:.9em} .desc{color:#aaa;font-size:.95em}
"""
page = f"""<!DOCTYPE html><html lang="ko"><head><meta charset="utf-8">
<title>{html.escape(meta.get('title',''))}</title><style>{css}</style></head><body><main>
<h1>{html.escape(meta.get('title',''))}</h1>
<p class="meta">{html.escape(meta.get('date',''))} · {html.escape(meta.get('categories',''))}</p>
<p class="desc">{html.escape(meta.get('description',''))}</p>
{render(body.strip().split(chr(10)))}
</main></body></html>"""
out.write_text(page, encoding="utf-8")
print("wrote", out)
