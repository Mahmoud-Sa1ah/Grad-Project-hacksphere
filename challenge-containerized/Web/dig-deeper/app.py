#!/usr/bin/env python3
"""OSINT Investigation Lab - HackSphere CTF"""
from flask import Flask, request, render_template_string
import base64

app = Flask(__name__)

FLAG = "HackSphere{0s1nt_1nv3st1g4t0r}"
ENCODED_FLAG = base64.b64encode(FLAG.encode()).decode()

STYLE = """
<style>
*{margin:0;padding:0;box-sizing:border-box}
body{font-family:'Segoe UI',sans-serif;background:#0d1117;color:#c9d1d9;min-height:100vh}
.container{max-width:800px;margin:0 auto;padding:40px 20px}
h1{color:#58a6ff;font-size:28px;margin-bottom:8px}
h2{color:#8b949e;font-size:14px;font-weight:normal;margin-bottom:24px}
.card{background:#161b22;border:1px solid #30363d;border-radius:12px;padding:24px;margin-bottom:16px}
.card h3{color:#58a6ff;margin-bottom:12px;font-size:16px}
p{line-height:1.6;font-size:14px;color:#8b949e;margin-bottom:12px}
a{color:#58a6ff;text-decoration:none}
.nav{margin-bottom:20px;display:flex;gap:16px}
.nav a{padding:8px 16px;border:1px solid #30363d;border-radius:6px;font-size:13px}
.nav a:hover{background:#21262d}
.profile-img{width:120px;height:120px;border-radius:50%;background:linear-gradient(135deg,#1a1a3e,#2d333b);display:flex;align-items:center;justify-content:center;font-size:48px;margin:0 auto 16px}
.hint{color:#484f58;font-size:12px;margin-top:12px}
.employee{display:flex;gap:16px;align-items:center;padding:12px;border-bottom:1px solid #21262d}
.employee:last-child{border-bottom:none}
.emp-info{flex:1}
.emp-name{color:#c9d1d9;font-weight:600}
.emp-role{color:#8b949e;font-size:13px}
code{background:#1a1a2e;padding:2px 6px;border-radius:4px;font-size:13px;color:#ff7b72}
.flag-box{background:rgba(0,255,100,0.1);border:1px solid rgba(0,255,100,0.3);color:#3fb950;padding:20px;border-radius:12px;text-align:center;margin-top:20px}
</style>
"""

HOME = STYLE + """
<!-- OSINT Challenge: Look everywhere! Check source, headers, robots.txt, sitemap... -->
<!-- Developer Note: Admin portal moved to /secret-admin-panel-2024 -->
<div class="container">
<h1>🏢 CyberCorp Industries</h1>
<h2>Leading Innovation in Cybersecurity Solutions Since 2019</h2>
<div class="nav">
<a href="/">🏠 Home</a>
<a href="/about">👥 About Us</a>
<a href="/team">📋 Our Team</a>
<a href="/contact">📧 Contact</a>
<a href="/careers">💼 Careers</a>
</div>
<div class="card">
<h3>Welcome to CyberCorp</h3>
<p>We are a leading cybersecurity firm providing cutting-edge solutions for enterprise security.
Our team of experts works tirelessly to protect organizations worldwide.</p>
<p>Founded by <strong>Sarah Mitchell</strong>, CyberCorp has grown to serve over 500 clients globally.</p>
</div>
<div class="card">
<h3>Our Services</h3>
<p>• Penetration Testing &nbsp;&nbsp; • Security Auditing &nbsp;&nbsp; • Incident Response</p>
<p>• Threat Intelligence &nbsp;&nbsp; • Compliance &nbsp;&nbsp; • Training</p>
</div>
<!-- TODO: Remove debug endpoint before production deployment -->
<!-- API Key: CC-2024-INTERNAL-xK9mP2nQ -->
</div>
"""

ABOUT = STYLE + """
<div class="container">
<h1>About CyberCorp</h1>
<div class="nav"><a href="/">← Home</a></div>
<div class="card">
<div class="profile-img">👩‍💼</div>
<h3 style="text-align:center">Sarah Mitchell — CEO & Founder</h3>
<p style="text-align:center">sarah.mitchell@cybercorp-industries.com</p>
<p>Sarah founded CyberCorp after 15 years at the NSA. She holds a PhD in Computer Science from MIT.
Her Twitter handle is @sarah_cyber_ceo and she frequently speaks at DEF CON.</p>
<!-- Sarah's backup codes: TOTP-BACKUP-7291-4853-1064 -->
</div>
</div>
"""

TEAM = STYLE + """
<div class="container">
<h1>Our Team</h1>
<div class="nav"><a href="/">← Home</a></div>
<div class="card">
<div class="employee"><div>👨‍💻</div><div class="emp-info"><div class="emp-name">Alex Kovacs — Lead Pentester</div><div class="emp-role">alex.k@cybercorp-industries.com | GitHub: @alexk-sec</div></div></div>
<div class="employee"><div>👩‍💻</div><div class="emp-info"><div class="emp-name">Maria Santos — Security Analyst</div><div class="emp-role">m.santos@cybercorp-industries.com | LinkedIn: mariasantos-cyber</div></div></div>
<div class="employee"><div>🧑‍💻</div><div class="emp-info"><div class="emp-name">James Park — DevSecOps</div><div class="emp-role">j.park@cybercorp-industries.com | GitLab: jpark-devsec</div></div></div>
</div>
</div>
"""

ROBOTS = """User-agent: *
Disallow: /secret-admin-panel-2024
Disallow: /internal-docs/
Disallow: /api/debug/

# Sitemap: /sitemap.xml
# Note: Admin moved to new path for security
"""

SITEMAP = """<?xml version="1.0" encoding="UTF-8"?>
<urlset xmlns="http://www.sitemaps.org/schemas/sitemap/0.9">
<url><loc>/</loc></url>
<url><loc>/about</loc></url>
<url><loc>/team</loc></url>
<url><loc>/contact</loc></url>
<url><loc>/secret-admin-panel-2024</loc></url>
<url><loc>/internal-docs/config</loc></url>
</urlset>
"""

SECRET_ADMIN = STYLE + """
<div class="container">
<h1>🔐 Internal Admin Panel</h1>
<div class="nav"><a href="/">← Home</a></div>
<div class="card">
<h3>System Configuration</h3>
<p>Server: Ubuntu 22.04 LTS</p>
<p>Internal IP: 10.0.1.50</p>
<p>Database: PostgreSQL 15</p>
<p>Backup Location: /mnt/backups/cybercorp/</p>
<p style="margin-top:16px"><strong>Encoded System Flag:</strong></p>
<p><code>""" + ENCODED_FLAG + """</code></p>
<div class="hint">💡 This looks like base64 encoding...</div>
</div>
</div>
"""

@app.route("/")
def index():
    return render_template_string(HOME)

@app.route("/about")
def about():
    return render_template_string(ABOUT)

@app.route("/team")
def team():
    return render_template_string(TEAM)

@app.route("/contact")
def contact():
    return render_template_string(STYLE + '<div class="container"><h1>Contact Us</h1><div class="nav"><a href="/">← Home</a></div><div class="card"><p>📧 info@cybercorp-industries.com</p><p>📞 +1 (555) 0142</p><p>📍 123 Cyber Lane, Silicon Valley, CA</p></div></div>')

@app.route("/careers")
def careers():
    return render_template_string(STYLE + '<div class="container"><h1>Careers</h1><div class="nav"><a href="/">← Home</a></div><div class="card"><p>No current openings. Check back soon!</p><!-- HR Portal: /hr-portal?token=expired --></div></div>')

@app.route("/robots.txt")
def robots():
    return ROBOTS, 200, {"Content-Type": "text/plain"}

@app.route("/sitemap.xml")
def sitemap():
    return SITEMAP, 200, {"Content-Type": "application/xml"}

@app.route("/secret-admin-panel-2024")
def secret_admin():
    return render_template_string(SECRET_ADMIN)

@app.route("/internal-docs/config")
def internal_config():
    return render_template_string(STYLE + '<div class="container"><h1>Internal Docs</h1><div class="card"><p>DB Pass: Cyb3rC0rp_2024!</p><p>Flag location: Check admin panel</p></div></div>')

if __name__ == "__main__":
    app.run(host="0.0.0.0", port=80)
