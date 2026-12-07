"""Adds to the gate-coverage model what has to be derived rather than drawn by hand.

    python -I build_gate_coverage.py http://localhost:5000 SOURCE.ideaCon TARGET.ideaCon

- CON17 gets CON16's load effects carried over: CON17 is CON16 turned in space and shifted along
  the joint-plane normal, so every loading is taken as a global force and moment in CON16's joint
  frame, turned into CON17's joint frame and written in the CON17 member's own axes. The active
  flags follow CON16. The two connections are then the same joint and must check the same.
- Copies of CON1 whose brace M3 has its forces defined other than in node: CON19 at a position
  (x = 0.2 m), CON20 in bolts, CON21 on a selected member face. Each must be rejected.

Asserts what it wrote by reading it back. stdlib only; opens and closes its own project.
"""
import json
import pathlib
import sys
import urllib.parse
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


def v(d): return [d["x"], d["y"], d["z"]]
def dot(a, b): return sum(x * y for x, y in zip(a, b))
def cross(a, b): return [a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0]]
def unit(a): n = dot(a, a) ** 0.5; return [x / n for x in a]
def comb(c, axes): return [sum(ci * ax[k] for ci, ax in zip(c, axes)) for k in range(3)]
def axes(m): p = m["position"]; return [v(p["axisX"]), v(p["axisY"]), v(p["axisZ"])]


def joint_frame(members):
	"""Chord axis, joint-plane normal (chord x M1), in-plane across the chord."""
	chord = next(m for m in members if m["isContinuous"])
	m1 = next(m for m in members if m["name"] == "M1")
	ex = axes(chord)[0]
	e1 = axes(m1)[0] if m1["connectedBy"] == "begin" else [-x for x in axes(m1)[0]]
	n = unit(cross(ex, e1))
	return [ex, n, cross(n, ex)]


def in_frame(frame, members, le):
	ax = {m["id"]: axes(m) for m in members}
	name = {m["id"]: m["name"] for m in members}
	out = {}
	for ml in le["memberLoadings"]:
		s = ml["sectionLoad"]
		f = comb((s["n"], s["vy"], s["vz"]), ax[ml["memberId"]])
		mm = comb((s["mx"], s["my"], s["mz"]), ax[ml["memberId"]])
		out[(name[ml["memberId"]], ml["position"])] = [dot(e, f) for e in frame] + [dot(e, mm) for e in frame]
	return out


def carry_loads(base, client, P, src, dst):
	S, D = f"{P}/connections/{src['id']}", f"{P}/connections/{dst['id']}"
	ms, md = call(base, "GET", f"{S}/members", client), call(base, "GET", f"{D}/members", client)
	fs, fd = joint_frame(ms), joint_frame(md)
	ax_s = {m["id"]: axes(m) for m in ms}
	ax_d = {m["name"]: axes(m) for m in md}
	id_d = {m["name"]: m["id"] for m in md}
	name_s = {m["id"]: m["name"] for m in ms}
	assert sorted(ax_d) == sorted(name_s.values()), "the two connections have the same members"

	def turn(x):
		return [sum(dot(fs[i], x) * fd[i][k] for i in range(3)) for k in range(3)]

	les_s = call(base, "GET", f"{S}/load-effects?isPercentage=false", client)
	les_d = {le["name"]: le for le in call(base, "GET", f"{D}/load-effects?isPercentage=false", client)}
	for le in les_s:
		target = les_d[le["name"]]
		loadings = []
		for ml in le["memberLoadings"]:
			s, n = ml["sectionLoad"], name_s[ml["memberId"]]
			f = turn(comb((s["n"], s["vy"], s["vz"]), ax_s[ml["memberId"]]))
			m = turn(comb((s["mx"], s["my"], s["mz"]), ax_s[ml["memberId"]]))
			a = ax_d[n]
			loadings.append({"memberId": id_d[n], "position": ml["position"], "sectionLoad": {
				"n": dot(f, a[0]), "vy": dot(f, a[1]), "vz": dot(f, a[2]),
				"mx": dot(m, a[0]), "my": dot(m, a[1]), "mz": dot(m, a[2])}})
		target.update({"memberLoadings": loadings, "active": le["active"], "isPercentage": False})
		call(base, "PUT", f"{D}/load-effects", client, target)

	md = call(base, "GET", f"{D}/members", client)
	back = {le["name"]: le for le in call(base, "GET", f"{D}/load-effects?isPercentage=false", client)}
	for le in les_s:
		got, want = in_frame(fd, md, back[le["name"]]), in_frame(fs, ms, le)
		assert back[le["name"]]["active"] == le["active"], le["name"]
		assert sorted(got) == sorted(want), (le["name"], sorted(got), sorted(want))
		for k in want:
			assert all(abs(x - y) <= 1e-6 * max(1.0, abs(x)) for x, y in zip(got[k], want[k])), (le["name"], k, got[k], want[k])
	print(f"{dst['name']}: {len(les_s)} load effects carried over from {src['name']}")


def copy_with_forces_in(base, client, P, src, name, member, forces_in, x=None):
	con = call(base, "POST", f"{P}/connections/{src['id']}/copy?name={urllib.parse.quote(name)}", client)
	C = f"{P}/connections/{con['id']}"
	m = next(m for m in call(base, "GET", f"{C}/members", client) if m["name"] == member)
	m["model"]["forcesIn"] = forces_in
	if x is not None:
		m["model"]["x"] = x
	call(base, "PUT", f"{C}/members", client, m)
	back = next(b for b in call(base, "GET", f"{C}/members", client) if b["id"] == m["id"])
	assert back["model"]["forcesIn"] == forces_in, back["model"]
	if x is not None:
		assert abs(back["model"].get("x", 0) - x) < 1e-12, back["model"]
	print(f"{name}: copy of {src['name']}, {member} forces in {forces_in}" + (f", x = {x}" if x is not None else ""))


def main():
	base, src, dst = sys.argv[1].rstrip("/"), pathlib.Path(sys.argv[2]), pathlib.Path(sys.argv[3])
	client = call(base, "GET", "/api/5/clients/connect-client", raw=True).decode().strip().strip('"')
	pid = open_project(base, client, src)["projectId"]
	P = f"/api/5/projects/{pid}"
	cons = {c["name"]: c for c in call(base, "GET", f"{P}/connections", client)}
	carry_loads(base, client, P, cons["CON16"], cons["CON17"])
	copy_with_forces_in(base, client, P, cons["CON1"], "CON19", "M3", "position", x=0.2)
	copy_with_forces_in(base, client, P, cons["CON1"], "CON20", "M3", "bolts")
	copy_with_forces_in(base, client, P, cons["CON1"], "CON21", "M3", "selectedMemberFace")
	dst.write_bytes(call(base, "GET", f"{P}/download", client, raw=True))
	call(base, "GET", f"{P}/close", client, raw=True)
	print("saved", dst)


main()
