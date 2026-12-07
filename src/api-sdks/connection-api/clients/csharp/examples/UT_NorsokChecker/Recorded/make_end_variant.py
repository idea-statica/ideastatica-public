"""Builds the End-connected twin of a model: every ended member connected by its Begin is turned
into one connected by its End that occupies the SAME place and carries the SAME action on the node.

    python -I make_end_variant.py http://localhost:5000 SOURCE.ideaCon TARGET.ideaCon

The *_END recordings come from the K, X and TY reference models run through it, then record_api.py.

For each such member: connectedBy "end", axisX reversed (so the body stays on the same side of the
node), eccentricity re-expressed in the new local frame (same global offset), and in every load
effect its loading re-expressed in the new local frame (same global force and moment vectors).
Asserts the resolved origin is unchanged. stdlib only; opens and closes its own project.
"""
import json
import pathlib
import sys
import urllib.request
import uuid


def call(base, method, path, client=None, body=None, raw=False):
	data = None if body is None else json.dumps(body).encode()
	req = urllib.request.Request(base + path, data=data, method=method)
	if client:
		req.add_header("ClientId", client)
	if data is not None:
		req.add_header("Content-Type", "application/json")
	with urllib.request.urlopen(req, timeout=300) as r:
		b = r.read()
	return b if raw else (json.loads(b) if b else None)


def open_project(base, client, path):
	boundary = uuid.uuid4().hex
	body = (f"--{boundary}\r\nContent-Disposition: form-data; name=\"ideaConFile\"; filename=\"{path.name}\"\r\n"
		"Content-Type: application/octet-stream\r\n\r\n").encode() + path.read_bytes() + f"\r\n--{boundary}--\r\n".encode()
	req = urllib.request.Request(base + "/api/5/projects/open", data=body, method="POST")
	req.add_header("ClientId", client)
	req.add_header("Content-Type", f"multipart/form-data; boundary={boundary}")
	with urllib.request.urlopen(req, timeout=300) as r:
		return json.loads(r.read())


def v(d): return (d["x"], d["y"], d["z"])
def dot(a, b): return sum(x * y for x, y in zip(a, b))
def comb(c, axes): return tuple(sum(ci * ax[k] for ci, ax in zip(c, axes)) for k in range(3))
def close(a, b, tol=1e-9): return all(abs(x - y) <= tol for x, y in zip(a, b))


def main():
	base, src, dst = sys.argv[1].rstrip("/"), pathlib.Path(sys.argv[2]), pathlib.Path(sys.argv[3])
	client = call(base, "GET", "/api/5/clients/connect-client", raw=True).decode().strip().strip('"')
	pid = open_project(base, client, src)["projectId"]
	P = f"/api/5/projects/{pid}"
	for con in call(base, "GET", f"{P}/connections", client):
		C = f"{P}/connections/{con['id']}"
		les = call(base, "GET", f"{C}/load-effects?isPercentage=false", client)
		frames = {}
		for m in call(base, "GET", f"{C}/members", client):
			if m["isContinuous"] or m["connectedBy"] != "begin":
				continue
			pos = m["position"]
			old = [v(pos["axisX"]), v(pos["axisY"]), v(pos["axisZ"])]
			ecc = comb((pos["offsetEx"], pos["offsetEy"], pos["offsetEz"]), old)
			origin = v(pos["origin"])
			m["connectedBy"] = "end"
			pos.update({"definedBy": "directionVector", "axisX": dict(zip("xyz", (-c for c in old[0]))),
				"alphaRotation": 0.0, "offsetEx": 0.0, "offsetEy": 0.0, "offsetEz": 0.0})
			call(base, "PUT", f"{C}/members", client, m)
			m = next(x for x in call(base, "GET", f"{C}/members", client) if x["id"] == m["id"])
			pos = m["position"]
			new = [v(pos["axisX"]), v(pos["axisY"]), v(pos["axisZ"])]
			assert m["connectedBy"] == "end" and close(new[0], tuple(-c for c in old[0]), 1e-9), m
			pos.update({"offsetEx": dot(ecc, new[0]), "offsetEy": dot(ecc, new[1]), "offsetEz": dot(ecc, new[2])})
			call(base, "PUT", f"{C}/members", client, m)
			m = next(x for x in call(base, "GET", f"{C}/members", client) if x["id"] == m["id"])
			assert close(v(m["position"]["origin"]), origin, 1e-9), (m["name"], m["position"]["origin"], origin)
			frames[m["id"]] = (old, new)
			print(f"{con['name']} {m['name']}: end, axisX {old[0]} -> {new[0]}, origin kept {origin}")

		after = call(base, "GET", f"{C}/load-effects?isPercentage=false", client)
		for le_old, le_new in zip(les, after):
			assert le_old["id"] == le_new["id"]
			for ml in le_new["memberLoadings"]:
				if ml["memberId"] not in frames:
					continue
				old, new = frames[ml["memberId"]]
				src_ml = [x for x in le_old["memberLoadings"] if x["memberId"] == ml["memberId"]]
				assert len(src_ml) == 1, src_ml
				s = src_ml[0]["sectionLoad"]
				F = comb((s["n"], s["vy"], s["vz"]), old)
				M = comb((s["mx"], s["my"], s["mz"]), old)
				ml["sectionLoad"] = {"n": dot(F, new[0]), "vy": dot(F, new[1]), "vz": dot(F, new[2]),
					"mx": dot(M, new[0]), "my": dot(M, new[1]), "mz": dot(M, new[2])}
			le_new["isPercentage"] = False
			call(base, "PUT", f"{C}/load-effects", client, le_new)
		print(f"{con['name']}: {len(after)} load effects rewritten")

	dst.write_bytes(call(base, "GET", f"{P}/download", client, raw=True))
	call(base, "GET", f"{P}/close", client, raw=True)
	print("saved", dst)


main()
