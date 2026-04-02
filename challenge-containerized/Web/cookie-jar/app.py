#!/usr/bin/env python3
"""XSS Challenge Lab - HackSphere CTF"""
from flask import Flask, request, render_template_string, make_response
import html

app = Flask(__name__)
guestbook = []

STYLE = """
<style>
*{margin:0;padding:0;box-sizing:border-box}
body{font-family:'Segoe UI',sans-serif;background:linear-gradient(135deg,#0a0a1a,#1a1a3e);color:#e0e0e0;min-height:100vh}
.container{max-width:700px;margin:0 auto;padding:40px 20px}
h1{text-align:center;margin-bottom:8px;color:#ff6b6b;font-size:28px}
h2{text-align:center;margin-bottom:24px;color:#888;font-size:14px;font-weight:normal}
.card{background:rgba(255,255,255,0.05);border:1px solid rgba(255,255,255,0.1);border-radius:12px;padding:24px;margin-bottom:16px}
input,textarea{width:100%;padding:12px;margin:6px 0;border:1px solid rgba(255,255,255,0.15);border-radius:8px;background:rgba(0,0,0,0.3);color:#fff;font-size:14px}
textarea{height:80px;resize:vertical}
button{width:100%;padding:12px;margin-top:12px;border:none;border-radius:8px;background:linear-gradient(135deg,#ff6b6b,#ee2244);color:#fff;font-size:16px;cursor:pointer;font-weight:600}
.msg{padding:16px;margin:8px 0;border-radius:8px;background:rgba(255,255,255,0.03);border-left:3px solid #ff6b6b}
.msg .author{color:#ff6b6b;font-weight:600;font-size:13px}
.msg .text{margin-top:6px;font-size:14px;color:#ccc}
.nav{text-align:center;margin-bottom:20px}
.nav a{color:#ff6b6b;text-decoration:none;margin:0 12px;font-size:14px}
.hint{text-align:center;color:#555;font-size:12px;margin-top:16px}
.flag-box{background:rgba(0,255,100,0.1);border:1px solid rgba(0,255,100,0.3);color:#00ff64;padding:20px;border-radius:12px;text-align:center;margin-top:20px}
code{background:rgba(0,0,0,0.3);padding:4px 8px;border-radius:4px;font-size:15px}
</style>
"""

HOME = STYLE + """
<div class="container">
<h1>📝 GuestBook Pro</h1>
<h2>Share your thoughts with the community</h2>
<div class="nav"><a href="/">📝 Guestbook</a> | <a href="/reflected?name=Guest">🔍 Greeting</a> | <a href="/admin">👑 Admin</a></div>
<div class="card">
<form method="POST" action="/post">
<input name="author" placeholder="Your name" required>
<textarea name="message" placeholder="Write your message..." required></textarea>
<button type="submit">Post Message</button>
</form>
</div>
<h2 style="text-align:left;color:#ff6b6b;margin:20px 0 12px">Messages ({{ count }})</h2>
{% for m in messages %}
<div class="msg"><div class="author">{{ m.author }}</div><div class="text">{{ m.text }}</div></div>
{% endfor %}
<div class="hint">💡 Hint: Messages aren't sanitized. Can you inject a script that steals the admin cookie?<br>
Try: <code>&lt;script&gt;document.location='/steal?c='+document.cookie&lt;/script&gt;</code></div>
</div>
"""

REFLECTED = STYLE + """
<div class="container">
<div class="card">
<h1>👋 Welcome!</h1>
<div class="nav" style="margin-top:12px"><a href="/">← Back to Guestbook</a></div>
<p style="margin-top:16px;font-size:18px;text-align:center">Hello, """ + "{{ name }}" + """!</p>
<div class="hint" style="margin-top:20px">💡 Hint: The name parameter is reflected without sanitization. Try reflected XSS in the URL.</div>
</div></div>
"""

ADMIN = STYLE + """
<div class="container">
<div class="card">
<h1>👑 Admin Panel</h1>
<div class="nav" style="margin-top:12px"><a href="/">← Back</a></div>
{% if is_admin %}
<div class="flag-box">
🎉 <strong>ACCESS GRANTED!</strong><br><br>
<code>HackSphere{xss_cr0ss_s1t3_scr1pt}</code>
</div>
{% else %}
<p style="text-align:center;margin-top:16px;color:#ff5050">🚫 Access Denied. Admin cookie required.</p>
<div class="hint">💡 Hint: Set cookie <code>role=admin</code> to access this page.</div>
{% endif %}
</div></div>
"""

STEAL = STYLE + """
<div class="container"><div class="card">
<h1>🍪 Cookie Catcher</h1>
<p style="text-align:center;margin:16px 0">Captured cookies: <code>{{ cookies }}</code></p>
<div class="hint">In a real attack, these cookies would be sent to the attacker's server.</div>
</div></div>
"""

@app.route("/")
def index():
    resp = make_response(render_template_string(HOME, messages=[{"author":m[0],"text":m[1]} for m in guestbook], count=len(guestbook)))
    if "role" not in request.cookies:
        resp.set_cookie("role", "user")
        resp.set_cookie("session_id", "abc123secret")
    return resp

@app.route("/post", methods=["POST"])
def post():
    author = request.form.get("author","")
    message = request.form.get("message","")
    # VULNERABLE: No sanitization — stored XSS
    guestbook.append((author, message))
    resp = make_response(render_template_string(HOME, messages=[{"author":m[0],"text":m[1]} for m in guestbook], count=len(guestbook)))
    return resp

@app.route("/reflected")
def reflected():
    name = request.args.get("name","Guest")
    # VULNERABLE: Reflected XSS — name is rendered directly
    return render_template_string(REFLECTED, name=name)

@app.route("/admin")
def admin():
    is_admin = request.cookies.get("role") == "admin"
    return render_template_string(ADMIN, is_admin=is_admin)

@app.route("/steal")
def steal():
    c = request.args.get("c","")
    return render_template_string(STEAL, cookies=c)

if __name__ == "__main__":
    app.run(host="0.0.0.0", port=80)
