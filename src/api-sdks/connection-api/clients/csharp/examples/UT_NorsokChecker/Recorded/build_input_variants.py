"""Builds the input-variants model: one joint entered in every way the model allows, each the same joint.

    python -I build_input_variants.py http://localhost:5000 GATE_COVERAGE.ideaCon TARGET.ideaCon

BASE is CON1 of the gate-coverage model (five braces cut by the chord, 15 load effects). Every other
connection is a copy of BASE with one thing entered differently. Where the change turns a member's
local axes, its eccentricity and its loads are re-expressed so that the same global offset and the
same force and moment act on the same stub. Reading back, every connection is asserted to hold
BASE's joint: the same origins, the same global eccentricities, and in every load effect the same
global force and moment on each stub. stdlib only; opens and closes its own project.
"""
import json
import math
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
def comb(c, axes): return [sum(ci * ax[k] for ci, ax in zip(c, axes)) for k in range(3)]
def axes(m): p = m["position"]; return [v(p["axisX"]), v(p["axisY"]), v(p["axisZ"])]
def ecc(m): p = m["position"]; return comb((p["offsetEx"], p["offsetEy"], p["offsetEz"]), axes(m))
def close(a, b, tol=1e-9): return all(abs(x - y) <= tol * max(1.0, abs(x)) for x, y in zip(a, b))


class Project:
	def __init__(self, base, client, pid):
		self.base, self.client, self.P = base, client, f"/api/5/projects/{pid}"

	def __call__(self, method, path, body=None, raw=False):
		return call(self.base, method, self.P + path, self.client, body, raw)

	def connections(self):
		return {c["name"]: c for c in self("GET", "/connections")}

	def members(self, cid):
		return {m["name"]: m for m in self("GET", f"/connections/{cid}/members")}

	def load_effects(self, cid):
		return self("GET", f"/connections/{cid}/load-effects?isPercentage=false")


def stub(m, position):
	"""The global direction of the stub a loading acts on: an ended member has one, a continuous one
	has its Begin stub on -x and its End stub on +x of the node."""
	x = axes(m)[0]
	if not m["isContinuous"]:
		return "stub"
	s = -1 if position == "Begin" else 1
	return tuple(round(s * c, 9) for c in x)


def global_loads(members, les):
	by_id = {m["id"]: m for m in members.values()}
	out = {}
	for le in les:
		for ml in le["memberLoadings"]:
			m, s = by_id[ml["memberId"]], ml["sectionLoad"]
			out[(le["name"], m["name"], stub(m, ml["position"]))] = (
				comb((s["n"], s["vy"], s["vz"]), axes(m)) + comb((s["mx"], s["my"], s["mz"]), axes(m)))
	return out


def re_express(prj, cid, before):
	"""After members were changed in place: put back each member's global eccentricity in its new
	axes, then write every loading in the new axes of its member, on the same stub."""
	after = prj.members(cid)
	for name, old in before.items():
		new = after[name]
		g = ecc(old)
		a = axes(new)
		new["position"].update({"offsetEx": dot(g, a[0]), "offsetEy": dot(g, a[1]), "offsetEz": dot(g, a[2])})
		prj("PUT", f"/connections/{cid}/members", new)
	after = prj.members(cid)
	old_by_id = {m["id"]: m for m in before.values()}
	for le in prj.load_effects(cid):
		loadings = []
		for ml in le["memberLoadings"]:
			old = old_by_id[ml["memberId"]]
			new = after[old["name"]]
			s = ml["sectionLoad"]
			f, mm = comb((s["n"], s["vy"], s["vz"]), axes(old)), comb((s["mx"], s["my"], s["mz"]), axes(old))
			position = ml["position"]
			if old["isContinuous"] and dot(axes(old)[0], axes(new)[0]) < 0:
				position = "End" if position == "Begin" else "Begin"   # the stub that was on -x is now on +x
			a = axes(new)
			loadings.append({"memberId": ml["memberId"], "position": position, "sectionLoad": {
				"n": dot(f, a[0]), "vy": dot(f, a[1]), "vz": dot(f, a[2]),
				"mx": dot(mm, a[0]), "my": dot(mm, a[1]), "mz": dot(mm, a[2])}})
		le.update({"memberLoadings": loadings, "isPercentage": False})
		prj("PUT", f"/connections/{cid}/load-effects", le)


def change_members(prj, cid, change):
	"""Applies change(member) to every member it returns True for, then re-expresses what it turned."""
	before = prj.members(cid)
	for m in json.loads(json.dumps(list(before.values()))):
		if change(m):
			prj("PUT", f"/connections/{cid}/members", m)
	re_express(prj, cid, before)


def direction_vector(m, x):
	m["position"].update({"definedBy": "directionVector", "axisX": dict(zip("xyz", x)), "alphaRotation": 0.0,
		"offsetEx": 0.0, "offsetEy": 0.0, "offsetEz": 0.0})


def by_end(m):
	if m["isContinuous"]:
		return False
	m["connectedBy"] = "begin" if m["connectedBy"] == "end" else "end"
	direction_vector(m, [-c for c in axes(m)[0]])
	return True


def chord_reversed(m):
	if not m["isContinuous"]:
		return False
	direction_vector(m, [-c for c in axes(m)[0]])
	return True


def roll(deg):
	def change(m):
		m["position"]["alphaRotation"] += math.radians(deg)
		return True
	return change


def defined_by(kind):
	def change(m):
		x = axes(m)[0]
		direction_vector(m, x)
		m["position"]["definedBy"] = kind
		return True
	return change


def flag(key, value):
	def change(m):
		m[key] = value
		return True
	return change


def bearing_on_chord(prj, cid):
	chord = next(m for m in prj.members(cid).values() if m["isContinuous"])
	prj("PUT", f"/connections/{cid}/members/{chord['id']}/set-bearing-member")
	assert prj.members(cid)[chord["name"]]["isBearing"], "the chord is the bearing member"


def settings(**values):
	def change(prj, cid):
		s = prj("GET", f"/connections/{cid}/load-effects/get-load-settings")
		s.update(values)
		prj("POST", f"/connections/{cid}/load-effects/set-load-settings", s)
		back = prj("GET", f"/connections/{cid}/load-effects/get-load-settings")
		assert all(back[k] == x for k, x in values.items()), back
	return change


def inactive_extra(prj, cid):
	"""A load effect switched off, three times the overload of LE9, which must change nothing."""
	le9 = next(le for le in prj.load_effects(cid) if le["name"] == "LE9")
	extra = {"name": "LE_OFF", "active": False, "isPercentage": False, "memberLoadings": [
		{**ml, "sectionLoad": {k: 3 * x for k, x in ml["sectionLoad"].items()}} for ml in le9["memberLoadings"]]}
	prj("POST", f"/connections/{cid}/load-effects", extra)
	back = next(le for le in prj.load_effects(cid) if le["name"] == "LE_OFF")
	assert not back["active"], back


def members_change(change):
	return lambda prj, cid: change_members(prj, cid, change)


VARIANTS = {
	"DIRECTION_VECTOR": members_change(defined_by("directionVector")),
	"LCS": members_change(defined_by("lcs")),
	"BRACES_BY_END": members_change(by_end),
	"CHORD_REVERSED": members_change(chord_reversed),
	"ROLL_90": members_change(roll(90)),
	"ROLL_37": members_change(roll(37)),
	"MIRROR_Y": members_change(flag("mirrorY", True)),
	"MIRROR_Z": members_change(flag("mirrorZ", True)),
	"BEARING_ON_CHORD": bearing_on_chord,
	"LOADS_IN_PERCENTAGE": settings(loadsInPercentage=True),
	"EQUILIBRIUM_OFF": settings(loadsInEquilibrium=False),
	"INACTIVE_EXTRA": inactive_extra,
}


def assert_same_joint(prj, base_id, cid, name):
	mb, mv = prj.members(base_id), prj.members(cid)
	assert sorted(mb) == sorted(mv), name
	for n, b in mb.items():
		x = mv[n]
		if b["isContinuous"]:
			d = [p - q for p, q in zip(v(x["position"]["origin"]), v(b["position"]["origin"]))]
			assert abs(abs(dot(axes(x)[0], axes(b)[0])) - 1) < 1e-9, (name, n, "chord on the same line")
			assert close([d[k] - dot(d, axes(b)[0]) * axes(b)[0][k] for k in range(3)], [0, 0, 0]), (name, n, "chord axis line")
		else:
			assert close(v(x["position"]["origin"]), v(b["position"]["origin"])), (name, n, "origin")
			assert abs(abs(dot(axes(x)[0], axes(b)[0])) - 1) < 1e-9, (name, n, "axis line")
		assert close(ecc(x), ecc(b)), (name, n, "global eccentricity")
	lb = {k: x for k, x in global_loads(mb, prj.load_effects(base_id)).items()}
	lv = {k: x for k, x in global_loads(mv, [le for le in prj.load_effects(cid) if le["active"]]).items()}
	assert sorted(lb) == sorted(lv), (name, sorted(set(lb) ^ set(lv))[:4])
	for k in lb:
		assert close(lv[k], lb[k], 1e-6), (name, k, lb[k], lv[k])
	active = [le["name"] for le in prj.load_effects(cid) if le["active"]]
	assert active == [le["name"] for le in prj.load_effects(base_id) if le["active"]], (name, active)


def main():
	base, src, dst = sys.argv[1].rstrip("/"), pathlib.Path(sys.argv[2]), pathlib.Path(sys.argv[3])
	client = call(base, "GET", "/api/5/clients/connect-client", raw=True).decode().strip().strip('"')
	prj = Project(base, client, open_project(base, client, src)["projectId"])
	try:
		cons = prj.connections()
		base_con = prj("POST", f"/connections/{cons['CON1']['id']}/copy?name=BASE")
		for c in cons.values():
			prj("DELETE", f"/connections/{c['id']}")
		assert list(prj.connections()) == ["BASE"], prj.connections()
		for name, make in VARIANTS.items():
			c = prj("POST", f"/connections/{base_con['id']}/copy?name={urllib.parse.quote(name)}")
			make(prj, c["id"])
			assert_same_joint(prj, base_con["id"], c["id"], name)
			print(f"{name}: the same joint as BASE")
		dst.write_bytes(prj("GET", "/download", raw=True))
		print("saved", dst)
	finally:
		prj("GET", "/close", raw=True)


main()
