#!/usr/bin/env python3
"""SQL Injection Challenge Lab - HackSphere CTF"""
from flask import Flask, request, render_template_string
import sqlite3, os

app = Flask(__name__)
DB = "/tmp/lab.db"

def init_db():
    conn = sqlite3.connect(DB)
    c = conn.cursor()
    c.execute("CREATE TABLE IF NOT EXISTS users (id INTEGER PRIMARY KEY, username TEXT, password TEXT, role TEXT)")
    c.execute("CREATE TABLE IF NOT EXISTS secrets (id INTEGER PRIMARY KEY, flag TEXT)")
    c.execute("DELETE FROM users")
    c.execute("DELETE FROM secrets")
    c.execute("INSERT INTO users VALUES (1,'admin','sup3rs3cr3tP@ss!','admin')")
    c.execute("INSERT INTO users VALUES (2,'guest','guest123','user')")
    c.execute("INSERT INTO users VALUES (3,'john','password1','user')")
    c.execute("INSERT INTO secrets VALUES (1,'HackSphere{sql_1nj3ct10n_m4st3r}')")
    conn.commit()
    conn.close()

STYLE = """
<style>
*{margin:0;padding:0;box-sizing:border-box}
body{font-family:'Segoe UI',sans-serif;background:linear-gradient(135deg,#0a0a1a,#1a1a3e);color:#e0e0e0;min-height:100vh;display:flex;align-items:center;justify-content:center;flex-direction:column}
.container{background:rgba(255,255,255,0.05);border:1px solid rgba(255,255,255,0.1);border-radius:16px;padding:40px;max-width:480px;width:90%;backdrop-filter:blur(10px)}
h1{text-align:center;margin-bottom:8px;color:#00d4ff;font-size:24px}
h2{text-align:center;margin-bottom:24px;color:#888;font-size:14px;font-weight:normal}
input{width:100%;padding:12px 16px;margin:8px 0;border:1px solid rgba(255,255,255,0.15);border-radius:8px;background:rgba(0,0,0,0.3);color:#fff;font-size:14px}
input:focus{outline:none;border-color:#00d4ff;box-shadow:0 0 8px rgba(0,212,255,0.3)}
button{width:100%;padding:12px;margin-top:16px;border:none;border-radius:8px;background:linear-gradient(135deg,#00d4ff,#0066ff);color:#fff;font-size:16px;cursor:pointer;font-weight:600;transition:all 0.3s}
button:hover{transform:translateY(-2px);box-shadow:0 4px 20px rgba(0,212,255,0.4)}
.result{margin-top:20px;padding:16px;border-radius:8px;font-size:14px}
.success{background:rgba(0,255,100,0.1);border:1px solid rgba(0,255,100,0.3);color:#00ff64}
.error{background:rgba(255,50,50,0.1);border:1px solid rgba(255,50,50,0.3);color:#ff5050}
.hint{text-align:center;margin-top:16px;color:#666;font-size:12px}
table{width:100%;border-collapse:collapse;margin-top:12px}
th,td{padding:8px 12px;text-align:left;border-bottom:1px solid rgba(255,255,255,0.1)}
th{color:#00d4ff;font-size:13px}
td{font-size:13px;color:#ccc}
.nav{margin-bottom:20px;text-align:center}
.nav a{color:#00d4ff;text-decoration:none;margin:0 12px;font-size:14px}
.banner{color:#ff6b6b;font-size:11px;text-align:center;margin-top:12px;opacity:0.7}
</style>
"""

LOGIN_PAGE = STYLE + """
<div class="container">
<h1>🔐 SecureBank Portal</h1>
<h2>Employee Login System v2.1</h2>
<form method="POST" action="/login">
<input name="username" placeholder="Username" required>
<input name="password" type="password" placeholder="Password" required>
<button type="submit">Sign In</button>
</form>
{% if error %}<div class="result error">{{ error }}</div>{% endif %}
{% if results %}
<div class="result success">
<strong>Welcome back!</strong><br>Logged in as: {{ results[0][1] }} ({{ results[0][3] }})
</div>
{% endif %}
<div class="hint">💡 Hint: Can you bypass the login? Try common SQL injection techniques.</div>
<div class="banner">⚠️ This is a vulnerable application for educational purposes only</div>
<div class="nav" style="margin-top:16px"><a href="/search">🔍 User Search</a> | <a href="/admin">👑 Admin Panel</a></div>
</div>
"""

SEARCH_PAGE = STYLE + """
<div class="container">
<h1>🔍 User Directory</h1>
<h2>Search employees by username</h2>
<div class="nav"><a href="/">← Back to Login</a></div>
<form method="GET" action="/search">
<input name="q" placeholder="Search username..." value="{{ query }}">
<button type="submit">Search</button>
</form>
{% if results %}
<table><tr><th>ID</th><th>Username</th><th>Role</th></tr>
{% for r in results %}<tr><td>{{ r[0] }}</td><td>{{ r[1] }}</td><td>{{ r[3] }}</td></tr>{% endfor %}
</table>
{% endif %}
{% if error %}<div class="result error">{{ error }}</div>{% endif %}
<div class="hint">💡 Hint: The search might be vulnerable to UNION-based injection. What other tables exist?</div>
</div>
"""

ADMIN_PAGE = STYLE + """
<div class="container">
<h1>👑 Admin Panel</h1>
<h2>Restricted Area</h2>
<div class="nav"><a href="/">← Back to Login</a></div>
{% if flag %}
<div class="result success">🎉 <strong>FLAG FOUND!</strong><br><br><code>{{ flag }}</code></div>
{% else %}
<div class="result error">🚫 Access Denied. Admin credentials required.<br><br>You need to log in as admin first.</div>
{% endif %}
</div>
"""

@app.route("/")
def index():
    return render_template_string(LOGIN_PAGE, error=None, results=None)

@app.route("/login", methods=["POST"])
def login():
    u = request.form.get("username","")
    p = request.form.get("password","")
    conn = sqlite3.connect(DB)
    c = conn.cursor()
    # VULNERABLE: string concatenation in SQL query
    query = f"SELECT * FROM users WHERE username='{u}' AND password='{p}'"
    try:
        c.execute(query)
        rows = c.fetchall()
        conn.close()
        if rows:
            # Check if admin logged in
            if any(r[3] == 'admin' for r in rows):
                return render_template_string(ADMIN_PAGE, flag="HackSphere{sql_1nj3ct10n_m4st3r}")
            return render_template_string(LOGIN_PAGE, error=None, results=rows)
        return render_template_string(LOGIN_PAGE, error="Invalid credentials!", results=None)
    except Exception as e:
        conn.close()
        return render_template_string(LOGIN_PAGE, error=f"SQL Error: {e}", results=None)

@app.route("/search")
def search():
    q = request.args.get("q","")
    if not q:
        return render_template_string(SEARCH_PAGE, query="", results=None, error=None)
    conn = sqlite3.connect(DB)
    c = conn.cursor()
    # VULNERABLE: UNION injection possible
    query = f"SELECT * FROM users WHERE username LIKE '%{q}%'"
    try:
        c.execute(query)
        rows = c.fetchall()
        conn.close()
        return render_template_string(SEARCH_PAGE, query=q, results=rows, error=None)
    except Exception as e:
        conn.close()
        return render_template_string(SEARCH_PAGE, query=q, results=None, error=f"Error: {e}")

@app.route("/admin")
def admin():
    return render_template_string(ADMIN_PAGE, flag=None)

if __name__ == "__main__":
    init_db()
    app.run(host="0.0.0.0", port=80)
