"""미리보기 서버: / 는 미리보기 HTML, /assets/... 는 블로그 저장소의 파일을 보낸다."""
import http.server
import sys
from pathlib import Path

PAGE = Path(sys.argv[1])
SITE = Path(sys.argv[2])
PORT = int(sys.argv[3])


class Handler(http.server.SimpleHTTPRequestHandler):
    def translate_path(self, path):
        path = path.split("?", 1)[0]
        if path in ("/", "/index.html"):
            return str(PAGE)
        return str(SITE / path.lstrip("/"))


http.server.ThreadingHTTPServer(("127.0.0.1", PORT), Handler).serve_forever()
