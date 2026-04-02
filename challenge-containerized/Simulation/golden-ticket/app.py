#!/usr/bin/env python3
"""Active Directory Exploitation Sim - HackSphere CTF"""
from flask import Flask, request, render_template_string
import hashlib

app = Flask(__name__)
FLAG = "HackSphere{4ct1v3_d1r3ct0ry_pwn3d}"

# Simulated Kerberos TGS ticket hash (crackable: Password123)
KERBEROS_HASH = "$krb5tgs$23$*svc_sql$CYBERCORP.LOCAL$MSSQL/sql01.cybercorp.local*$a1b2c3d4e5f6a1b2c3d4e5f6$8f14e45fceea167a5a36dedd11a6321a"
CRACKED_PASS = "Password123"

STYLE = """
<style>
*{margin:0;padding:0;box-sizing:border-box}
body{font-family:'Courier New',monospace;background:#001529;color:#69c0ff;min-height:100vh}
.container{max-width:800px;margin:0 auto;padding:40px 20px}
h1{color:#69c0ff;font-size:24px;margin-bottom:8px}
h2{color:#446;font-size:13px;font-weight:normal;margin-bottom:24px}
.card{background:#002140;border:1px solid #003a70;border-radius:8px;padding:20px;margin-bottom:16px}
.card h3{color:#69c0ff;margin-bottom:12px;font-size:15px}
pre{background:#000d1a;padding:12px;border-radius:6px;font-size:12px;overflow-x:auto;color:#69c0ff;line-height:1.6}
input{width:100%;padding:10px;margin:8px 0;border:1px solid #003a70;border-radius:6px;background:#000d1a;color:#69c0ff;font-family:monospace}
button{padding:10px 20px;border:1px solid #69c0ff;border-radius:6px;background:transparent;color:#69c0ff;cursor:pointer;font-family:monospace;margin-top:8px}
button:hover{background:#69c0ff;color:#000}
.nav{margin-bottom:20px;display:flex;gap:8px;flex-wrap:wrap}
.nav a{color:#69c0ff;text-decoration:none;padding:6px 12px;border:1px solid #003a70;border-radius:4px;font-size:12px}
.hint{color:#334;font-size:11px;margin-top:12px}
.success{color:#52c41a;border-color:#52c41a}
code{background:#000d1a;padding:2px 6px;border-radius:3px;font-size:12px}
</style>
"""

HOME = STYLE + """
<div class="container">
<h1>🏰 Active Directory Lab — CYBERCORP.LOCAL</h1>
<h2>Domain Controller: DC01.CYBERCORP.LOCAL (10.0.1.10)</h2>
<div class="nav">
<a href="/">🏠 Overview</a>
<a href="/enum">📋 Enumeration</a>
<a href="/kerberoast">🎟️ Kerberoasting</a>
<a href="/crack">🔓 Hash Cracking</a>
<a href="/escalate">⬆️ Privilege Escalation</a>
</div>
<div class="card">
<h3>Scenario Briefing</h3>
<pre>You have initial access to the CYBERCORP.LOCAL domain as a low-privilege user.

Your mission:
1. Enumerate the domain to find service accounts
2. Perform Kerberoasting to extract TGS tickets
3. Crack the service account password
4. Use the cracked credentials for privilege escalation
5. Capture the Domain Admin flag

Current Access: CYBERCORP\\j.smith (Domain Users)
Target: Domain Admin access</pre>
</div>
</div>
"""

ENUM = STYLE + """
<div class="container">
<h1>📋 Domain Enumeration</h1>
<div class="nav"><a href="/">← Back</a></div>
<div class="card">
<h3>PS> Get-ADUser -Filter * -Properties ServicePrincipalName</h3>
<pre>DistinguishedName  : CN=Administrator,CN=Users,DC=cybercorp,DC=local
SamAccountName     : Administrator
ServicePrincipalName : {}
MemberOf           : Domain Admins

DistinguishedName  : CN=John Smith,CN=Users,DC=cybercorp,DC=local
SamAccountName     : j.smith
ServicePrincipalName : {}
MemberOf           : Domain Users

DistinguishedName  : CN=SQL Service,CN=Users,DC=cybercorp,DC=local
SamAccountName     : svc_sql                    ← Service Account!
ServicePrincipalName : {MSSQL/sql01.cybercorp.local}  ← Has SPN!
MemberOf           : Domain Admins              ← HIGH PRIVILEGE!

DistinguishedName  : CN=Web Service,CN=Users,DC=cybercorp,DC=local
SamAccountName     : svc_web
ServicePrincipalName : {HTTP/web01.cybercorp.local}
MemberOf           : Domain Users</pre>
</div>
<div class="hint">💡 svc_sql has an SPN AND is a Domain Admin! This is a Kerberoasting target.</div>
</div>
"""

KERBEROAST = STYLE + """
<div class="container">
<h1>🎟️ Kerberoasting Attack</h1>
<div class="nav"><a href="/">← Back</a></div>
<div class="card">
<h3>PS> Invoke-Kerberoast -Identity svc_sql</h3>
<pre>ServicePrincipalName : MSSQL/sql01.cybercorp.local
SamAccountName       : svc_sql
TicketHexStream      : [REDACTED]
Hash                 :

""" + KERBEROS_HASH + """</pre>
</div>
<div class="card">
<h3>Save the hash and crack it!</h3>
<pre>Save to file: echo "{{ hash }}" > svc_sql.hash
Crack with: hashcat -m 13100 svc_sql.hash rockyou.txt
Or use: john --wordlist=rockyou.txt svc_sql.hash</pre>
</div>
<div class="hint">💡 The password is common. Try "Password123", "Summer2024!", etc. Go to the Crack page to submit.</div>
</div>
"""

CRACK = STYLE + """
<div class="container">
<h1>🔓 Hash Cracking</h1>
<div class="nav"><a href="/">← Back</a></div>
<div class="card">
<h3>Enter the cracked password for svc_sql:</h3>
<form method="POST">
<input name="password" placeholder="Cracked password..." value="{{ pw }}">
<button type="submit">Verify</button>
</form>
</div>
{% if success %}
<div class="card success" style="border:1px solid #52c41a">
<pre>✅ Password cracked: {{ pw }}
Hash: """ + KERBEROS_HASH + """

svc_sql credentials confirmed! Proceed to Privilege Escalation.</pre>
</div>
{% elif error %}
<div class="card" style="border-color:#ff4d4f"><pre style="color:#ff4d4f">❌ Incorrect password. Keep cracking!</pre></div>
{% endif %}
</div>
"""

ESCALATE = STYLE + """
<div class="container">
<h1>⬆️ Privilege Escalation</h1>
<div class="nav"><a href="/">← Back</a></div>
<div class="card">
<h3>Login as svc_sql (Domain Admin)</h3>
<form method="POST">
<input name="user" placeholder="Username" value="{{ user }}">
<input name="pass" placeholder="Password" type="password">
<button type="submit">Authenticate</button>
</form>
</div>
{% if flag %}
<div class="card success" style="border:1px solid #52c41a">
<pre>
PS> whoami
CYBERCORP\\svc_sql

PS> net user svc_sql /domain | findstr "Group"
*Domain Admins*

PS> type \\\\DC01\\C$\\Users\\Administrator\\Desktop\\flag.txt
{{ flag }}

🎉 Domain Admin compromised! Challenge complete!</pre>
</div>
{% elif error %}
<div class="card" style="border-color:#ff4d4f"><pre style="color:#ff4d4f">{{ error }}</pre></div>
{% endif %}
</div>
"""

@app.route("/")
def index():
    return render_template_string(HOME)

@app.route("/enum")
def enum():
    return render_template_string(ENUM)

@app.route("/kerberoast")
def kerberoast():
    return render_template_string(KERBEROAST, hash=KERBEROS_HASH)

@app.route("/crack", methods=["GET","POST"])
def crack():
    if request.method == "POST":
        pw = request.form.get("password","")
        if pw == CRACKED_PASS:
            return render_template_string(CRACK, pw=pw, success=True, error=False)
        return render_template_string(CRACK, pw=pw, success=False, error=True)
    return render_template_string(CRACK, pw="", success=False, error=False)

@app.route("/escalate", methods=["GET","POST"])
def escalate():
    if request.method == "POST":
        user = request.form.get("user","")
        pw = request.form.get("pass","")
        if user == "svc_sql" and pw == CRACKED_PASS:
            return render_template_string(ESCALATE, user=user, flag=FLAG, error=None)
        return render_template_string(ESCALATE, user=user, flag=None, error="Access Denied — Invalid credentials")
    return render_template_string(ESCALATE, user="", flag=None, error=None)

if __name__ == "__main__":
    app.run(host="0.0.0.0", port=80)
