#!/usr/bin/env python3
"""API Security Testing Lab - HackSphere CTF"""
from flask import Flask, request, jsonify, render_template_string
import json

app = Flask(__name__)
FLAG = "HackSphere{4p1_s3cur1ty_bYp4ss}"

users_db = {
    1: {"id":1,"username":"admin","email":"admin@corp.local","role":"admin","api_key":"sk-admin-secret-key-2024","notes": f"Admin flag: {FLAG}"},
    2: {"id":2,"username":"john","email":"john@corp.local","role":"user","api_key":"sk-user-john-1234","notes":"Regular user"},
    3: {"id":3,"username":"jane","email":"jane@corp.local","role":"user","api_key":"sk-user-jane-5678","notes":"Regular user"},
}

STYLE = """
<style>
*{margin:0;padding:0;box-sizing:border-box}
body{font-family:'Segoe UI',sans-serif;background:#0d1117;color:#c9d1d9;min-height:100vh}
.container{max-width:800px;margin:0 auto;padding:40px 20px}
h1{color:#58a6ff;font-size:28px;margin-bottom:8px}
h2{color:#8b949e;font-size:14px;margin-bottom:24px}
.card{background:#161b22;border:1px solid #30363d;border-radius:12px;padding:20px;margin-bottom:16px}
.card h3{color:#58a6ff;margin-bottom:12px}
pre{background:#0d1117;padding:12px;border-radius:6px;font-size:12px;overflow-x:auto;color:#a5d6ff;line-height:1.6}
.nav{margin-bottom:20px;display:flex;gap:8px;flex-wrap:wrap}
.nav a{color:#58a6ff;text-decoration:none;padding:8px 16px;border:1px solid #30363d;border-radius:6px;font-size:13px}
.hint{color:#484f58;font-size:12px;margin-top:12px}
code{background:#1a1a2e;padding:2px 6px;border-radius:4px;font-size:12px;color:#ff7b72}
</style>
"""

HOME = STYLE + """
<div class="container">
<h1>📡 CyberCorp API — v2.0</h1>
<h2>RESTful API with Authentication & Authorization</h2>
<div class="nav">
<a href="/">📖 Docs</a>
<a href="/api/health">❤️ Health</a>
<a href="/api/users/2">👤 My Profile</a>
</div>
<div class="card">
<h3>API Documentation</h3>
<pre>Base URL: /api

Endpoints:
  GET  /api/health              — Health check (public)
  GET  /api/users/:id           — Get user profile
  GET  /api/users/:id/notes     — Get user notes (own only)
  POST /api/auth/login          — Login
  GET  /api/admin/users         — List all users (admin only)
  GET  /api/admin/flag          — Admin flag (admin only)

Authentication: API Key via header
  X-API-Key: sk-user-john-1234

Your account: john (ID: 2)
Your API key: sk-user-john-1234</pre>
</div>
<div class="card">
<h3>Vulnerabilities to Find:</h3>
<pre>1. 🔓 IDOR — Can you access other users' profiles?
2. 🔑 Broken Auth — Is the admin endpoint properly protected?
3. 📝 Info Disclosure — Check error messages and responses
4. 🎯 Access Control — Can you bypass admin checks?</pre>
</div>
<div class="hint">💡 Try changing user IDs, check for missing auth, look at response differences</div>
</div>
"""

@app.route("/")
def index():
    return render_template_string(HOME)

@app.route("/api/health")
def health():
    return jsonify({"status":"healthy","version":"2.0","debug_mode":True,"internal_api":"http://localhost:8080/internal"})

@app.route("/api/users/<int:user_id>")
def get_user(user_id):
    # VULNERABLE: No authentication check! IDOR vulnerability
    user = users_db.get(user_id)
    if not user:
        return jsonify({"error":"User not found"}), 404
    # Leak sensitive data
    return jsonify({"id":user["id"],"username":user["username"],"email":user["email"],"role":user["role"],"api_key":user["api_key"]})

@app.route("/api/users/<int:user_id>/notes")
def get_notes(user_id):
    # VULNERABLE: IDOR — can access any user's notes including admin
    api_key = request.headers.get("X-API-Key","")
    user = users_db.get(user_id)
    if not user:
        return jsonify({"error":"User not found"}), 404
    # Should check if api_key belongs to the requested user — but doesn't!
    return jsonify({"user_id":user_id,"notes":user["notes"]})

@app.route("/api/auth/login", methods=["POST"])
def login():
    data = request.get_json(silent=True) or {}
    username = data.get("username","")
    for uid, user in users_db.items():
        if user["username"] == username:
            return jsonify({"message":"Login successful","user_id":uid,"api_key":user["api_key"],"role":user["role"]})
    return jsonify({"error":"Invalid credentials"}), 401

@app.route("/api/admin/users")
def admin_users():
    api_key = request.headers.get("X-API-Key","")
    # VULNERABLE: Checks for admin key but also accepts empty debug mode
    if api_key == users_db[1]["api_key"] or request.args.get("debug") == "true":
        return jsonify({"users":[{"id":u["id"],"username":u["username"],"role":u["role"]} for u in users_db.values()]})
    return jsonify({"error":"Admin access required","hint":"Try X-API-Key header or check for debug parameters"}), 403

@app.route("/api/admin/flag")
def admin_flag():
    api_key = request.headers.get("X-API-Key","")
    # VULNERABLE: Can bypass by providing admin's API key (leaked via IDOR on /api/users/1)
    if api_key == users_db[1]["api_key"]:
        return jsonify({"flag":FLAG,"message":"Congratulations! You found the API security bypass!"})
    return jsonify({"error":"Forbidden — Admin API key required","status":403}), 403

if __name__ == "__main__":
    app.run(host="0.0.0.0", port=80)
