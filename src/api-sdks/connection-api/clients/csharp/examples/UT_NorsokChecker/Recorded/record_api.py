"""Records the raw v5 responses the NorsokChecker reading path needs, for the four benchmark models.

Not run by the test suite. Re-run it against a Connection REST API service to refresh the files:

    python -I record_api.py http://localhost:54791 2026-12-03

Names after the date restrict the run to those models. A NAME=ABSOLUTE_PATH argument records one more
model from an .ideaCon file outside the repository (the file is not copied), e.g.

    python -I record_api.py http://localhost:54791 2026-12-03 QUICK_TEST=C:/work/quick_test.ideaCon

stdlib only. The bodies are stored byte for byte as the service sent them, so the replay
(RecordedApiServer) makes the real 26.1 client deserialize exactly what the service answered.
It opens and closes its own projects only, never starts or stops a service.
"""
import json
import pathlib
import sys
import urllib.parse
import urllib.request
import uuid

HERE = pathlib.Path(__file__).resolve().parent
EXAMPLES = HERE.parent.parent
SCRIPTS = EXAMPLES / "NorsokChecker" / "reference" / "verification_scripts"
OUT = HERE.parent / "TestData" / "recorded"

MODELS = {
	"K_CONNECTION": "NORSOK CHAPTER 6.4 K AND KT-JOINTS/K_CONNECTION.ideaCon",
	"X_CONNECTION": "NORSOK CHAPTER 6.4 X CONNECTION/X_CONNECTION.ideaCon",
	"TY_CONNECTION": "NORSOK CHAPTER 6.4 T_Y CONNECTION/TY_CONNECTION.ideaCon",
	"TY_CONNECTION_UNIT_TEST": "NORSOK CHAPTER 6.4 T_Y CONNECTION/NORSOK_TY_CONNECTIONS_UNIT_TESTS/TY_CONNECTION_UNIT_TEST.ideaCon",
}


def get(base, path, client_id=None):
	req = urllib.request.Request(base + path)
	if client_id:
		req.add_header("ClientId", client_id)
	with urllib.request.urlopen(req, timeout=300) as r:
		return r.read()


def open_project(base, client_id, file_path):
	boundary = uuid.uuid4().hex
	content = file_path.read_bytes()
	body = (
		f"--{boundary}\r\nContent-Disposition: form-data; name=\"ideaConFile\"; filename=\"{file_path.name}\"\r\n"
		"Content-Type: application/octet-stream\r\n\r\n"
	).encode() + content + f"\r\n--{boundary}--\r\n".encode()
	req = urllib.request.Request(base + "/api/5/projects/open", data=body, method="POST")
	req.add_header("ClientId", client_id)
	req.add_header("Content-Type", f"multipart/form-data; boundary={boundary}")
	with urllib.request.urlopen(req, timeout=300) as r:
		return json.loads(r.read())


def main():
	base = sys.argv[1].rstrip("/")
	date = sys.argv[2]
	models = dict(MODELS)
	only = set()
	for arg in sys.argv[3:]:
		name, sep, path = arg.partition("=")
		if sep:
			models[name] = pathlib.Path(path)
		only.add(name)
	version = get(base, "/api/5/clients/idea-service-version").decode().strip().strip('"')
	client_id = get(base, "/api/5/clients/connect-client").decode().strip().strip('"')

	for model, rel in models.items():
		if only and model not in only:
			continue
		src = rel if isinstance(rel, pathlib.Path) else SCRIPTS / rel
		project = open_project(base, client_id, src)
		pid = project["projectId"]
		pfx = f"/api/5/projects/{pid}"
		folder = OUT / model
		folder.mkdir(parents=True, exist_ok=True)
		entries = []

		def record(route, query=""):
			url = pfx + route + (f"?{query}" if query else "")
			body = get(base, url, client_id)
			name = (route.strip("/").replace("/", "_") + (f"__{query}" if query else "")) + ".json"
			(folder / name).write_bytes(body)
			entries.append({"endpoint": "GET /api/5/projects/{projectId}" + route
				+ (f"?{query}" if query else ""), "file": name})
			return json.loads(body)

		try:
			connections = record("/connections")
			for con in connections:
				cid = con["id"]
				record(f"/connections/{cid}/members")
				record(f"/connections/{cid}/load-effects", "isPercentage=false")
				record(f"/connections/{cid}/load-effects/get-load-settings")
			sections = record("/materials/cross-sections")
			for cs in sections:
				record(f"/materials/cross-sections/{cs['id']}/geometry")
			record("/materials/steel")
		finally:
			get(base, f"/api/5/projects/{pid}/close", client_id)

		(OUT / model / "manifest.json").write_text(json.dumps({
			"model": model,
			"source": rel.name + " (not in the repository)" if isinstance(rel, pathlib.Path)
				else "NorsokChecker/reference/verification_scripts/" + rel,
			"serviceVersion": version,
			"recorded": date,
			"entries": entries,
		}, indent=2), encoding="utf-8")
		print(model, len(entries), "responses from", version)


main()
